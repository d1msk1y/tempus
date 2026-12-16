using System.Net;
using System.Text.Json;
using Tempus.Api.Tests.Infrastruktur;

namespace Tempus.Api.Tests;

// TZ3–TZ5 Abrechnung: Projektbericht, Saldo, Stundenliste HR und Lohnblatt (F07–F12, F15, F18–F21).
// Alle Sollwerte sind von Hand berechnet (Herleitung im Kommentar und in 02_Testfaelle.md).
// Für A2, A3 und F21 legt die Administration eigene Testpersonen an, damit die Ausgangsdaten bekannt sind.
[Collection("Tempus")]
public class AbrechnungTests(TempusUmgebung umgebung)
{
    static readonly int[] Vollzeit = [480, 480, 480, 480, 480, 0, 0];

    static JsonElement Summe(JsonElement state) => state.GetProperty("summary");
    static int Wert(JsonElement e, string name) => e.GetProperty(name).GetInt32();

    static JsonElement Tag(JsonElement state, string tag)
        => state.GetProperty("days").EnumerateArray().First(d => d.GetProperty("day").GetString() == tag);

    static long Projektminuten(JsonElement bericht, string projekt)
        => bericht.GetProperty("projekte").EnumerateArray().First(p => p.GetProperty("name").GetString() == projekt).GetProperty("minuten").GetInt64();

    async Task<JsonElement> ProjektberichtAsync()
    {
        using var el = await umgebung.AlsAsync(Rolle.Entwicklungsleitung);
        var antwort = await el.GetAsync("api/project-report?month=2026-11");
        Assert.Equal(HttpStatusCode.OK, antwort.StatusCode);
        return await TempusClient.Json(antwort);
    }

    static object Lohnblatt(decimal ansatz, decimal zulagen, decimal sozial) => new
    {
        arbeitgeber = "Muster AG", modell = "Stundenlohn", ansatz, korrektur = 0m, zulagen, sozialbeitraege = sozial,
        pensionskasse = 0m, versicherung = 0m, steuer = 0m, weitere = 0m, bemerkung = "g04-Test", definitiv = false,
    };

    [Fact]
    public async Task TF_AB_01_Korrektur_VerschiebtStundenImProjektberichtUndSaldo()
    {
        // Arrange: Ausgangswerte merken (Samstag 28.11. ist planfrei)
        const string tag = "2026-11-28";
        using var person = await umgebung.AlsAsync(Rolle.Korrektur);
        await person.TagLeerenAsync(tag);
        var kp = await person.ProjektIdAsync(Konten.Kundenportal);
        var bs = await person.ProjektIdAsync(Konten.Betrieb);
        var vorher = await ProjektberichtAsync();
        var istVorher = Wert(Summe(await person.StateAsync("2026-11")), "actual");

        // Act 1: 08:00–12:30, 30 min Pause, Kundenportal = 240 min
        Assert.Equal(HttpStatusCode.NoContent, (await person.BuchenAsync(tag, "08:00", "12:30", 30, kp, "TF-AB-01")).StatusCode);
        var nachErfassen = await ProjektberichtAsync();
        Assert.Equal(Projektminuten(vorher, Konten.Kundenportal) + 240, Projektminuten(nachErfassen, Konten.Kundenportal));

        // Act 2: Korrektur auf 08:00–11:00 ohne Pause, Betrieb & Support = 180 min
        var id = Assert.Single(TempusClient.Buchungen(await person.StateAsync("2026-11"), tag)).GetProperty("id").GetInt32();
        Assert.Equal(HttpStatusCode.NoContent, (await person.AendernAsync(id, tag, "08:00", "11:00", 0, bs, "TF-AB-01 korrigiert")).StatusCode);

        // Assert
        var nachher = await ProjektberichtAsync();
        Assert.Equal(Projektminuten(vorher, Konten.Kundenportal), Projektminuten(nachher, Konten.Kundenportal));
        Assert.Equal(Projektminuten(vorher, Konten.Betrieb) + 180, Projektminuten(nachher, Konten.Betrieb));
        Assert.Equal(vorher.GetProperty("gesamt").GetInt64() + 180, nachher.GetProperty("gesamt").GetInt64());
        Assert.Equal(istVorher + 180, Wert(Summe(await person.StateAsync("2026-11")), "actual"));

        await person.TagLeerenAsync(tag);
    }

    [Fact]
    public async Task TF_AB_02_Teilzeit_PensumwechselImMonat_BerechnetSollUndSaldoRichtig()
    {
        // Arrange: Eintritt 02.11., Mo–Fr 4 h; ab 16.11. Mo–Mi 8 h
        var (person, id, _) = await umgebung.TestpersonAnlegenAsync("teilzeit", "2026-11-02", 0, [240, 240, 240, 240, 240, 0, 0]);
        using (person)
        {
            using (var admin = await umgebung.AlsAsync(Rolle.Admin))
            {
                var plan = await admin.PostAsync($"api/people/{id}/plan", new { since = "2026-11-16", minutes = new[] { 480, 480, 480, 0, 0, 0, 0 } });
                Assert.Equal(HttpStatusCode.NoContent, plan.StatusCode);
            }
            var kp = await person.ProjektIdAsync(Konten.Kundenportal);

            // Act
            await person.BuchenAsync("2026-11-02", "08:00", "12:00", 0, kp);   // 240
            await person.BuchenAsync("2026-11-03", "08:00", "13:30", 30, kp);  // 300
            await person.BuchenAsync("2026-11-07", "09:00", "11:00", 0, kp);   // 120, Samstag
            var state = await person.StateAsync("2026-11");

            // Assert
            // Soll: 10 Tage × 240 (02.–13.11.) + 7 Tage × 480 (16./17./18./23./24./25./30.11.) = 2400 + 3360 = 5760
            var summe = Summe(state);
            Assert.Equal(0, Wert(summe, "carry"));
            Assert.Equal(5760, Wert(summe, "target"));
            Assert.Equal(660, Wert(summe, "actual"));
            Assert.Equal(-5100, Wert(summe, "delta"));
            Assert.Equal(-5100, Wert(summe, "balance"));
            Assert.Equal(120, Wert(Tag(state, "2026-11-07"), "delta"));
            Assert.Equal(0, Wert(Tag(state, "2026-11-19"), "soll"));  // Donnerstag nach Pensumwechsel
        }
    }

    [Fact]
    public async Task TF_AB_03_Abwesenheiten_ErgebenGutschriftSaldoUndLohn()
    {
        // Arrange: Eintritt 02.11., Anfangssaldo +2 h, Vollzeit 8 h Mo–Fr
        var (person, id, _) = await umgebung.TestpersonAnlegenAsync("absenz", "2026-11-02", 120, Vollzeit);
        using (person)
        {
            var kp = await person.ProjektIdAsync(Konten.Kundenportal);
            await person.BuchenAsync("2026-11-02", "08:00", "17:00", 60, kp);  // 480
            await person.BuchenAsync("2026-11-03", "08:00", "16:00", 30, kp);  // 450
            await umgebung.AbwesenheitBewilligenAsync(person, "2026-11-04", "2026-11-05", "Ferien");
            await umgebung.AbwesenheitBewilligenAsync(person, "2026-11-06", "2026-11-06", "Krankheit");
            await umgebung.AbwesenheitBewilligenAsync(person, "2026-11-09", "2026-11-09", "Gleitzeitabbau");
            await umgebung.AbwesenheitBewilligenAsync(person, "2026-11-10", "2026-11-10", "Unbezahlter Urlaub");

            // Act
            var summe = Summe(await person.StateAsync("2026-11"));

            // Assert
            // Soll: 21 Arbeitstage × 480 = 10080, minus unbezahlter Tag 480 = 9600
            // Gutschrift: Ferien 2 × 480 + Krankheit 480 = 1440 (Gleitzeitabbau gibt keine Gutschrift)
            // Delta: 930 + 1440 − 9600 = −7230; Saldo: 120 − 7230 = −7110
            Assert.Equal(120, Wert(summe, "carry"));
            Assert.Equal(930, Wert(summe, "actual"));
            Assert.Equal(1440, Wert(summe, "credit"));
            Assert.Equal(9600, Wert(summe, "target"));
            Assert.Equal(-7230, Wert(summe, "delta"));
            Assert.Equal(-7110, Wert(summe, "balance"));

            // Stundenliste HR: 1 Tag unbezahlt = 480 min
            using var hr = await umgebung.AlsAsync(Rolle.HR);
            var liste = await TempusClient.Json(await hr.GetAsync("api/hr/hours?month=2026-11"));
            var zeile = liste.EnumerateArray().First(z => z.GetProperty("id").GetInt32() == id);
            Assert.Equal(480, zeile.GetProperty("unpaid").GetInt32());
            Assert.Equal(-7110, zeile.GetProperty("sum").GetProperty("balance").GetInt32());

            // Lohnblatt: (930 + 1440) min × CHF 30/h = 1185.00; + 100 Zulagen − 85.20 = 1199.80
            Assert.Equal(HttpStatusCode.NoContent, (await hr.PutAsync($"api/hr/slip/{id}?month=2026-11", Lohnblatt(30m, 100m, 85.20m))).StatusCode);
            var betrag = (await TempusClient.Json(await hr.GetAsync($"api/hr/slip/{id}?month=2026-11"))).GetProperty("slip").GetProperty("betrag");
            Assert.Equal(2370, betrag.GetProperty("minuten").GetInt32());
            Assert.Equal(1185.00m, betrag.GetProperty("basis").GetDecimal());
            Assert.Equal(1285.00m, betrag.GetProperty("brutto").GetDecimal());
            Assert.Equal(1199.80m, betrag.GetProperty("netto").GetDecimal());
        }
    }

    [Fact]
    public async Task TF_AB_04_AbnahmebeispielF21_Lohnblatt_Ergibt225Franken()
    {
        // Eintritt Mo 23.11., Plan Mo 8 h / Di 30 min
        var (person, id, _) = await umgebung.TestpersonAnlegenAsync("lohn", "2026-11-23", 0, [480, 30, 0, 0, 0, 0, 0]);
        using (person)
        {
            await person.BuchenAsync("2026-11-23", "08:00", "16:00", 30, await person.ProjektIdAsync(Konten.Kundenportal)); // 450
            await umgebung.AbwesenheitBewilligenAsync(person, "2026-11-24", "2026-11-24", "Ferien");                       // Gutschrift 30

            using var hr = await umgebung.AlsAsync(Rolle.HR);
            var speichern = await hr.PutAsync($"api/hr/slip/{id}?month=2026-11", Lohnblatt(30m, 20m, 35m));
            Assert.Equal(HttpStatusCode.NoContent, speichern.StatusCode);
            var betrag = (await TempusClient.Json(await hr.GetAsync($"api/hr/slip/{id}?month=2026-11"))).GetProperty("slip").GetProperty("betrag");

            // 480 min × 30 / 60 = 240.00; + 20 = 260.00; − 35 = 225.00
            Assert.Equal(480, betrag.GetProperty("minuten").GetInt32());
            Assert.Equal(240.00m, betrag.GetProperty("basis").GetDecimal());
            Assert.Equal(260.00m, betrag.GetProperty("brutto").GetDecimal());
            Assert.Equal(225.00m, betrag.GetProperty("netto").GetDecimal());
        }
    }

    [Fact]
    public async Task TF_AB_05_Abwesenheit_TagMitBuchung_WirdNichtBewilligt()
    {
        var (person, _, _) = await umgebung.TestpersonAnlegenAsync("konflikt", "2026-11-02", 0, Vollzeit);
        using (person)
        {
            await person.BuchenAsync("2026-11-12", "08:00", "12:00", 0, await person.ProjektIdAsync(Konten.Kundenportal));
            await person.PostAsync("api/absences", new { von = "2026-11-12", bis = "2026-11-13", kind = "Ferien", note = "" });
            var antragId = (await person.StateAsync("2026-11")).GetProperty("absences").EnumerateArray().First().GetProperty("id").GetInt32();

            using var hr = await umgebung.AlsAsync(Rolle.HR);
            var antwort = await hr.PutAsync($"api/absences/{antragId}", new { status = "Bewilligt" });

            Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
            Assert.Equal("Im Zeitraum bestehen Arbeitsbuchungen. Zuerst durch die betreffende Person klären lassen.", await TempusClient.Fehler(antwort));
            Assert.Equal(0, Wert(Summe(await person.StateAsync("2026-11")), "credit"));
        }
    }

    [Fact]
    public async Task TF_AB_06_Buchung_AnBewilligtemFerientag_WirdAbgelehnt()
    {
        var (person, _, _) = await umgebung.TestpersonAnlegenAsync("ferientag", "2026-11-02", 0, Vollzeit);
        using (person)
        {
            await umgebung.AbwesenheitBewilligenAsync(person, "2026-11-12", "2026-11-12", "Ferien");

            var antwort = await person.BuchenAsync("2026-11-12", "08:00", "12:00", 0, await person.ProjektIdAsync(Konten.Kundenportal));

            Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
            Assert.Equal("Für diesen Tag ist eine ganztägige Abwesenheit bewilligt.", await TempusClient.Fehler(antwort));
            var state = await person.StateAsync("2026-11");
            Assert.Empty(TempusClient.Buchungen(state, "2026-11-12"));
            Assert.Equal(480, Wert(Summe(state), "credit"));
        }
    }
}
