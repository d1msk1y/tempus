using System.Diagnostics;
using System.Net;
using System.Text.Json;

namespace Tempus.Api.Tests.Infrastruktur;

// Gemeinsame Testumgebung für alle Schnittstellentests (einmal pro Testlauf).
// Lokal: kopiert Demodaten/tempus.sqlite3 in einen neuen Ordner und startet Tempus darauf (frischer Ausgangszustand).
// Server: verwendet TEMPUS_BASE_URL und die Zugangsdaten aus .env.local.
public sealed class TempusUmgebung : IAsyncLifetime
{
    Process? server;
    string? datenOrdner;
    readonly Dictionary<string, int> personIds = new();

    public string BaseUrl { get; private set; } = "";

    // Eindeutiger Zusatz für Testpersonen dieses Laufs, z. B. g04.absenz.1208153012
    public string LaufId { get; } = DateTime.Now.ToString("MMddHHmmss");

    public async Task InitializeAsync()
    {
        if (!Einstellungen.IstLokal) { BaseUrl = Einstellungen.BaseUrl!; return; }

        var repo = Einstellungen.RepoOrdner();
        var dll = Path.Combine(repo, "Tempus.Web", "bin", "Debug", "net10.0", "Tempus.dll");
        if (!File.Exists(dll)) await AusfuehrenAsync("dotnet", $"build \"{Path.Combine(repo, "Tempus.Web")}\"");

        datenOrdner = Path.Combine(Path.GetTempPath(), "tempus-test-" + LaufId);
        Directory.CreateDirectory(datenOrdner);
        File.Copy(Path.Combine(repo, "Demodaten", "tempus.sqlite3"), Path.Combine(datenOrdner, "tempus.sqlite3"));

        server = Process.Start(new ProcessStartInfo("dotnet", $"\"{dll}\" --Port 0 --DataDir \"{datenOrdner}\" --NoBrowser true")
        {
            RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false,
        })!;
        var start = Stopwatch.StartNew();
        while (start.Elapsed < TimeSpan.FromSeconds(60))
        {
            var zeile = await server.StandardOutput.ReadLineAsync();
            if (zeile == null) break;
            if (zeile.StartsWith("http://127.0.0.1:")) { BaseUrl = zeile.Trim(); return; }
        }
        throw new InvalidOperationException("Lokale Tempus-Instanz ist nicht gestartet: " + await server.StandardError.ReadToEndAsync());
    }

    public Task DisposeAsync()
    {
        if (server is { HasExited: false }) { server.Kill(true); server.WaitForExit(5000); }
        try { if (datenOrdner != null) Directory.Delete(datenOrdner, true); } catch (IOException) { }
        return Task.CompletedTask;
    }

    public Task<TempusClient> AlsAsync(Rolle rolle) => TempusClient.AnmeldenAsync(BaseUrl, Konten.Login(rolle), Konten.Passwort);
    public Task<TempusClient> AlsAsync(string login, string passwort) => TempusClient.AnmeldenAsync(BaseUrl, login, passwort);

    // Personen-ID über die Personenliste der Administration
    public async Task<int> PersonIdAsync(string login)
    {
        if (personIds.TryGetValue(login, out var id)) return id;
        using var admin = await AlsAsync(Rolle.Admin);
        var state = await admin.StateAsync("2026-11");
        foreach (var p in state.GetProperty("people").EnumerateArray())
            personIds[p.GetProperty("login").GetString()!] = p.GetProperty("id").GetInt32();
        return personIds.TryGetValue(login, out id) ? id : throw new InvalidOperationException($"Person {login} nicht gefunden.");
    }

    // Legt über die Administration eine eigene Testperson an (kontrollierte Ausgangsdaten für die Abrechnungstests).
    public async Task<(TempusClient Client, int Id, string Login)> TestpersonAnlegenAsync(
        string kurzname, string start, int anfangssaldo, int[] wochenplan, string rolle = "Mitarbeit")
    {
        var login = $"g04.{kurzname}.{LaufId}";
        using (var admin = await AlsAsync(Rolle.Admin))
        {
            var antwort = await admin.PostAsync("api/people", new
            {
                name = $"G04 Test {kurzname}", login, password = Konten.TestpersonPasswort, role = rolle,
                start, opening = anfangssaldo, minutes = wochenplan,
            });
            Assert.True(antwort.StatusCode == HttpStatusCode.NoContent, $"Konto {login} anlegen: {(int)antwort.StatusCode} {await TempusClient.Fehler(antwort)}");
        }
        var client = await AlsAsync(login, Konten.TestpersonPasswort);
        return (client, await client.EigeneIdAsync(), login);
    }

    // Abwesenheit als Person beantragen und durch HR bewilligen lassen. Gibt die Antrags-ID zurück.
    public async Task<int> AbwesenheitBewilligenAsync(TempusClient person, string von, string bis, string art)
    {
        var antrag = await person.PostAsync("api/absences", new { von, bis, kind = art, note = "g04-Test" });
        Assert.True(antrag.StatusCode == HttpStatusCode.NoContent, $"Antrag {art} {von}: {await TempusClient.Fehler(antrag)}");
        var state = await person.StateAsync(von[..7]);
        var id = state.GetProperty("absences").EnumerateArray().First(a => a.GetProperty("von").GetString() == von).GetProperty("id").GetInt32();

        using var hr = await AlsAsync(Rolle.HR);
        var entscheid = await hr.PutAsync($"api/absences/{id}", new { status = "Bewilligt" });
        Assert.True(entscheid.StatusCode == HttpStatusCode.NoContent, $"Bewilligung {art} {von}: {await TempusClient.Fehler(entscheid)}");
        return id;
    }

    static async Task AusfuehrenAsync(string datei, string args)
    {
        using var p = Process.Start(new ProcessStartInfo(datei, args) { UseShellExecute = false })!;
        await p.WaitForExitAsync();
        if (p.ExitCode != 0) throw new InvalidOperationException($"{datei} {args} fehlgeschlagen.");
    }

    public static string Roh(JsonElement e) => e.GetRawText();
}

[CollectionDefinition("Tempus")]
public class TempusCollection : ICollectionFixture<TempusUmgebung> { }
