using System.Net;
using System.Text.Json;
using Tempus.Api.Tests.Infrastruktur;

namespace Tempus.Api.Tests;

// TZ6 Rollenrechte: Jede Rolle sieht und ändert nur, was sie darf (F09, F10, F13, F15, F18, F21, F22, Q02).
// Unzulässige Aufrufe gehen direkt an die Schnittstelle, nicht nur über die Oberfläche.
[Collection("Tempus")]
public class RollenTests(TempusUmgebung umgebung)
{
    static string[] Projektnamen(JsonElement bericht)
        => bericht.GetProperty("projekte").EnumerateArray().Select(p => p.GetProperty("name").GetString()!).OrderBy(n => n).ToArray();

    [Fact]
    public async Task TF_RR_01_Mitarbeit_FremdesJournalLesen_Wird403()
    {
        using var nora = await umgebung.AlsAsync(Rolle.Mitarbeit);
        var fremdeId = await umgebung.PersonIdAsync(Konten.Login(Rolle.MitarbeitFremd));

        var antwort = await nora.GetAsync($"api/state?month=2026-11&person={fremdeId}");

        Assert.Equal(HttpStatusCode.Forbidden, antwort.StatusCode);
    }

    [Fact]
    public async Task TF_RR_02_Mitarbeit_FremdeBuchungAendernUndLoeschen_WirdAbgelehntUndDatenBleiben()
    {
        // Arrange: fremde Person legt eine Buchung an (So 15.11.)
        const string tag = "2026-11-15";
        using var luca = await umgebung.AlsAsync(Rolle.MitarbeitFremd);
        await luca.TagLeerenAsync(tag);
        var kp = await luca.ProjektIdAsync(Konten.Kundenportal);
        await luca.BuchenAsync(tag, "10:00", "11:00", 0, kp, "gehört Luca");
        var vorher = Assert.Single(TempusClient.Buchungen(await luca.StateAsync("2026-11"), tag));
        var id = vorher.GetProperty("id").GetInt32();

        // Act: Mitarbeit versucht, die ID direkt zu ändern und zu löschen
        using var nora = await umgebung.AlsAsync(Rolle.Mitarbeit);
        var aendern = await nora.AendernAsync(id, tag, "10:00", "18:00", 0, kp, "manipuliert");
        var loeschen = await nora.DeleteAsync($"api/entries/{id}");

        // Assert
        Assert.False(aendern.IsSuccessStatusCode);
        Assert.False(loeschen.IsSuccessStatusCode);
        var nachher = Assert.Single(TempusClient.Buchungen(await luca.StateAsync("2026-11"), tag));
        Assert.Equal(vorher.GetRawText(), nachher.GetRawText());

        await luca.TagLeerenAsync(tag);
    }

    [Theory]
    [InlineData("api/hr/hours?month=2026-11")]
    [InlineData("api/project-report?month=2026-11")]
    [InlineData("api/hr/slip/1?month=2026-11")]
    public async Task TF_RR_03_Mitarbeit_Auswertungen_Wird403(string pfad)
    {
        using var nora = await umgebung.AlsAsync(Rolle.Mitarbeit);

        var antwort = await nora.GetAsync(pfad);

        Assert.Equal(HttpStatusCode.Forbidden, antwort.StatusCode);
    }

    [Fact]
    public async Task TF_RR_04_Mitarbeit_MonatAbschliessen_Wird403()
    {
        using var nora = await umgebung.AlsAsync(Rolle.Mitarbeit);
        var fremdeId = await umgebung.PersonIdAsync(Konten.Login(Rolle.MitarbeitFremd));

        var antwort = await nora.PostAsync($"api/people/{fremdeId}/close", new { month = "2026-10", closed = true });

        Assert.Equal(HttpStatusCode.Forbidden, antwort.StatusCode);
    }

    [Fact]
    public async Task TF_RR_05_Projektleitung_SiehtNurEigenesProjekt()
    {
        using var samira = await umgebung.AlsAsync(Rolle.PL_Kundenportal);

        var antwort = await samira.GetAsync("api/project-report?month=2026-11");

        Assert.Equal(HttpStatusCode.OK, antwort.StatusCode);
        Assert.Equal([Konten.Kundenportal], Projektnamen(await TempusClient.Json(antwort)));
    }

    [Fact]
    public async Task TF_RR_06_Entwicklungsleitung_SiehtAlleProjekte()
    {
        using var jonas = await umgebung.AlsAsync(Rolle.Entwicklungsleitung);

        var liste = (await jonas.StateAsync("2026-11")).GetProperty("projects").EnumerateArray()
            .Select(p => p.GetProperty("name").GetString()!).OrderBy(n => n).ToArray();

        var bericht = await TempusClient.Json(await jonas.GetAsync("api/project-report?month=2026-11"));

        // Genau die Projekte der Projektliste, auch solche ohne Buchungen (F15)
        Assert.Equal(liste, Projektnamen(bericht));
        Assert.Subset(liste.ToHashSet(), new[] { Konten.Betrieb, Konten.Weiterbildung, Konten.Kundenportal }.ToHashSet());
    }

    [Theory]
    [InlineData(Rolle.PL_Kundenportal)]
    [InlineData(Rolle.Entwicklungsleitung)]
    public async Task TF_RR_07_Leitung_StundenlisteHR_Wird403(Rolle rolle)
    {
        using var client = await umgebung.AlsAsync(rolle);

        var antwort = await client.GetAsync("api/hr/hours?month=2026-11");

        Assert.Equal(HttpStatusCode.Forbidden, antwort.StatusCode);
    }

    [Fact]
    public async Task TF_RR_08_HR_ProjektberichtUndKontoAnlegen_Wird403()
    {
        using var hr = await umgebung.AlsAsync(Rolle.HR);

        var bericht = await hr.GetAsync("api/project-report?month=2026-11");
        var konto = await hr.PostAsync("api/people", new
        {
            name = "Darf nicht", login = $"g04.verboten.{umgebung.LaufId}", password = Konten.TestpersonPasswort,
            role = "Mitarbeit", start = "2026-11-02", opening = 0, minutes = new[] { 480, 480, 480, 480, 480, 0, 0 },
        });

        Assert.Equal(HttpStatusCode.Forbidden, bericht.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, konto.StatusCode);
    }

    [Fact]
    public async Task TF_RR_09_HR_EigeneAbwesenheitBewilligen_Wird403()
    {
        // Arrange: HR beantragt selbst Ferien (Ende Dezember, in keinem Testmonat)
        using var hr = await umgebung.AlsAsync(Rolle.HR);
        await OffeneAntraegeZurueckziehenAsync(hr, "2026-12");
        var antrag = await hr.PostAsync("api/absences", new { von = "2026-12-28", bis = "2026-12-29", kind = "Ferien", note = "g04-Test" });
        Assert.Equal(HttpStatusCode.NoContent, antrag.StatusCode);
        var id = (await hr.StateAsync("2026-12")).GetProperty("absences").EnumerateArray()
            .First(a => a.GetProperty("von").GetString() == "2026-12-28" && a.GetProperty("status").GetString() == "Beantragt").GetProperty("id").GetInt32();

        // Act
        var entscheid = await hr.PutAsync($"api/absences/{id}", new { status = "Bewilligt" });

        // Assert + Aufräumen (eigener Antrag darf zurückgezogen werden)
        Assert.Equal(HttpStatusCode.Forbidden, entscheid.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await hr.PutAsync($"api/absences/{id}", new { status = "Zurückgezogen" })).StatusCode);
    }

    // Bekannter Fehler SI-1 (Annahme O-03): HR darf das eigene Lohnblatt nicht bearbeiten –
    // analog zur Regel, dass HR die eigenen Anträge und den eigenen Monatsabschluss nicht entscheiden darf.
    [Fact]
    public async Task TF_RR_10_HR_EigenesLohnblattBearbeiten_Wird403()
    {
        using var hr = await umgebung.AlsAsync(Rolle.HR);
        var eigeneId = await hr.EigeneIdAsync();

        var antwort = await hr.PutAsync($"api/hr/slip/{eigeneId}?month=2026-11", new
        {
            arbeitgeber = "Muster AG", modell = "Monatslohn", ansatz = 99999m, korrektur = 0m, zulagen = 0m, sozialbeitraege = 0m,
            pensionskasse = 0m, versicherung = 0m, steuer = 0m, weitere = 0m, bemerkung = "TF-RR-10", definitiv = false,
        });

        Assert.Equal(HttpStatusCode.Forbidden, antwort.StatusCode);
    }

    static async Task OffeneAntraegeZurueckziehenAsync(TempusClient client, string monat)
    {
        var state = await client.StateAsync(monat);
        foreach (var a in state.GetProperty("absences").EnumerateArray().Where(a => a.GetProperty("status").GetString() == "Beantragt"
                     && a.GetProperty("note").GetString() == "g04-Test"))
            await client.PutAsync($"api/absences/{a.GetProperty("id").GetInt32()}", new { status = "Zurückgezogen" });
    }

    // Nur lokal: Projekte lassen sich in Tempus nicht löschen und wären auf dem Server für alle sichtbar.
    [SkippableFact]
    public async Task TF_RR_11_Projekt_NurAdministrationLegtEindeutigesProjektAn()
    {
        Skip.IfNot(Einstellungen.IstLokal, "Nur lokal (Projekte lassen sich auf dem Server nicht wieder löschen).");
        var name = $"g04 Testprojekt {umgebung.LaufId}";
        var verboten = $"g04 Verboten {umgebung.LaufId}";
        using var admin = await umgebung.AlsAsync(Rolle.Admin);
        using var hr = await umgebung.AlsAsync(Rolle.HR);

        var anlegen = await admin.PostAsync("api/projects", new { name });
        var doppelt = await admin.PostAsync("api/projects", new { name });
        var alsHr = await hr.PostAsync("api/projects", new { name = verboten });

        Assert.Equal(HttpStatusCode.NoContent, anlegen.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, doppelt.StatusCode);
        Assert.Equal("Projektname bereits vorhanden.", await TempusClient.Fehler(doppelt));
        Assert.Equal(HttpStatusCode.Forbidden, alsHr.StatusCode);
        var namen = (await admin.StateAsync("2026-11")).GetProperty("projects").EnumerateArray().Select(p => p.GetProperty("name").GetString()).ToList();
        Assert.Single(namen, n => n == name);
        Assert.DoesNotContain(verboten, namen);
    }
}
