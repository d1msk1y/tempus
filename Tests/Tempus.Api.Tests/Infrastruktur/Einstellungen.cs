namespace Tempus.Api.Tests.Infrastruktur;

// Liest die Testkonfiguration aus Umgebungsvariablen oder aus der Datei .env.local im Hauptordner des Repos (neben Tempus.sln).
// .env.local enthält die Zugangsdaten des Testservers und wird NICHT eingecheckt (.gitignore).
//
//   TEMPUS_BASE_URL        leer = lokale Instanz mit Demodaten starten; sonst z. B. https://g04.ina3b.gbssg.ch
//   TEMPUS_BASIC_USER      Basic-Auth-Benutzer des Testservers
//   TEMPUS_BASIC_PASSWORD  Basic-Auth-Passwort des Testservers
//   TEMPUS_APP_PASSWORD    Passwort der 50 Anwendungskonten auf dem Testserver
//   TEMPUS_RUN_LOAD        1 = Lasttest ausführen (sonst übersprungen)
public static class Einstellungen
{
    static readonly Dictionary<string, string> Datei = DateiLesen();

    public static string? Wert(string name)
    {
        var env = Environment.GetEnvironmentVariable(name);
        if (!string.IsNullOrWhiteSpace(env)) return env.Trim();
        return Datei.TryGetValue(name, out var v) && v.Length > 0 ? v : null;
    }

    public static string? BaseUrl => Wert("TEMPUS_BASE_URL")?.TrimEnd('/');
    public static bool IstLokal => BaseUrl == null;
    public static bool LasttestAktiv => Wert("TEMPUS_RUN_LOAD") == "1";

    public static string RepoOrdner()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "Tempus.sln")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Hauptordner des Repos (Tempus.sln) nicht gefunden.");
    }

    static Dictionary<string, string> DateiLesen()
    {
        var werte = new Dictionary<string, string>();
        try
        {
            var pfad = Path.Combine(RepoOrdner(), ".env.local");
            if (!File.Exists(pfad)) return werte;
            foreach (var zeile in File.ReadAllLines(pfad))
            {
                var z = zeile.Trim();
                if (z.Length == 0 || z.StartsWith('#') || !z.Contains('=')) continue;
                var i = z.IndexOf('=');
                werte[z[..i].Trim()] = z[(i + 1)..].Trim().Trim('"');
            }
        }
        catch (InvalidOperationException) { }
        return werte;
    }
}
