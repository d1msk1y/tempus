namespace Tempus.Api.Tests.Infrastruktur;

// Geschäftsrollen der Tests und die zugehörigen Testkonten (lokal: Demodaten, Server: g04).
// Jeder Test nutzt ein eigenes Konto, damit sich die Tests nicht gegenseitig beeinflussen.
public enum Rolle
{
    Mitarbeit,          // Zeiterfassung
    MitarbeitFremd,     // Ziel für unzulässige Zugriffe
    Korrektur,          // TF-AB-01
    Fehleingabe,        // TF-FE-*
    Wettlauf,           // TF-LA-03
    PL_Kundenportal,
    Entwicklungsleitung,
    HR,
    Admin,
}

public static class Konten
{
    public const string Kundenportal = "Kundenportal";
    public const string Betrieb = "Betrieb & Support";
    public const string Weiterbildung = "Interne Weiterbildung";

    public const string DemoPasswort = "Tempus-Demo26!";
    public const string TestpersonPasswort = "G04-Testlauf-2026";

    static readonly Dictionary<Rolle, (string Lokal, string Server)> Zuordnung = new()
    {
        [Rolle.Mitarbeit] = ("nora", "nora.keller"),
        [Rolle.MitarbeitFremd] = ("luca", "luca.meier"),
        [Rolle.Korrektur] = ("team20", "tim.albrecht"),
        [Rolle.Fehleingabe] = ("team30", "jan.widmer"),
        [Rolle.Wettlauf] = ("team43", "florian.baer"),
        [Rolle.PL_Kundenportal] = ("samira", "samira.frei"),
        [Rolle.Entwicklungsleitung] = ("jonas", "jonas.baumann"),
        [Rolle.HR] = ("hr", "elena.rossi"),
        [Rolle.Admin] = ("admin", "andrea.schmid"),
    };

    public static string Login(Rolle rolle) => Einstellungen.IstLokal ? Zuordnung[rolle].Lokal : Zuordnung[rolle].Server;

    public static string Passwort => Einstellungen.IstLokal
        ? DemoPasswort
        : Einstellungen.Wert("TEMPUS_APP_PASSWORD") ?? throw new InvalidOperationException("TEMPUS_APP_PASSWORD fehlt (siehe README).");

    // Alle 50 Konten für den Lasttest.
    public static IReadOnlyList<string> AlleLogins => Einstellungen.IstLokal
        ? new[] { "nora", "luca", "samira", "admin", "hr", "mara", "jonas" }.Concat(Enumerable.Range(1, 43).Select(i => $"team{i:00}")).ToList()
        : new[]
        {
            "nora.keller", "luca.meier", "samira.frei", "andrea.schmid", "elena.rossi", "mara.vogel", "jonas.baumann",
            "rafael.costa", "martina.mueller", "martina.mueller2", "stefan.meier", "stefan.meier2", "chiara.bernasconi",
            "dario.huber", "aylin.yilmaz", "silvan.brunner", "lea.morel", "noemi.gasser", "david.kuenzler",
            "valentina.bianchi", "jan.widmer", "miriam.graf", "fabian.suter", "sara.haddad", "tim.albrecht",
            "olivia.zeller", "pascal.lehmann", "elif.demir", "simon.rueegg", "laura.fontana", "benjamin.ott",
            "amelie.dubois", "tobias.faessler", "linda.ackermann", "enzo.ricci", "melanie.egger", "levin.ammann",
            "selina.buechel", "adrian.moser", "nadine.wyss", "matteo.deluca", "jasmin.hofer", "lukas.steiner",
            "ana.petrovic", "celine.favre", "nico.wenger", "vanessa.roth", "manuel.ziegler", "eva.hartmann", "florian.baer",
        };
}
