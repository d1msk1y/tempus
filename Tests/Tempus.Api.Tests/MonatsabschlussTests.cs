using System.Net;
using Tempus.Api.Tests.Infrastruktur;

namespace Tempus.Api.Tests;

// TZ9 Monatsabschluss: Ein abgeschlossener Monat sperrt Änderungen, bis HR ihn wieder öffnet (F03, F09, F13, F14, F21).
// Jeder Test legt eine eigene Testperson an (Eintritt 02.11.2026), damit November ihr erster Monat ist
// und ohne frühere Abschlüsse abgeschlossen werden kann.
[Collection("Tempus")]
public class MonatsabschlussTests(TempusUmgebung umgebung)
{
    const string Monat = "2026-11";
    const string Gesperrt = "Der Zeitraum enthält einen abgeschlossenen Monat.";
    static readonly int[] Vollzeit = [480, 480, 480, 480, 480, 0, 0];

    Task<HttpResponseMessage> AbschliessenAsync(TempusClient hr, int personId, bool abgeschlossen = true)
        => hr.PostAsync($"api/people/{personId}/close", new { month = Monat, closed = abgeschlossen });

    static object Lohnblatt(bool definitiv) => new
    {
        arbeitgeber = "Muster AG", modell = "Stundenlohn", ansatz = 30m, korrektur = 0m, zulagen = 0m, sozialbeitraege = 0m,
        pensionskasse = 0m, versicherung = 0m, steuer = 0m, weitere = 0m, bemerkung = "TF-MA", definitiv,
    };

    [Fact]
    public async Task TF_MA_01_AbgeschlossenerMonat_BuchungErfassenAendernLoeschen_WirdAbgelehnt()
    {
        // Arrange: Person mit einer Buchung am 10.11., HR schliesst November ab
        var (person, id, _) = await umgebung.TestpersonAnlegenAsync("abschluss", "2026-11-02", 0, Vollzeit);
        using (person)
        {
            var kp = await person.ProjektIdAsync(Konten.Kundenportal);
            Assert.Equal(HttpStatusCode.NoContent, (await person.BuchenAsync("2026-11-10", "08:00", "12:00", 0, kp)).StatusCode);
            var buchungId = Assert.Single(TempusClient.Buchungen(await person.StateAsync(Monat), "2026-11-10")).GetProperty("id").GetInt32();
            using var hr = await umgebung.AlsAsync(Rolle.HR);
            Assert.Equal(HttpStatusCode.NoContent, (await AbschliessenAsync(hr, id)).StatusCode);
            var vorher = await person.StateAsync(Monat);
            Assert.True(vorher.GetProperty("closed").GetBoolean());

            // Act
            var erfassen = await person.BuchenAsync("2026-11-11", "08:00", "12:00", 0, kp);
            var aendern = await person.AendernAsync(buchungId, "2026-11-10", "08:00", "17:00", 0, kp);
            var loeschen = await person.DeleteAsync($"api/entries/{buchungId}");

            // Assert: alle drei abgelehnt mit verständlicher Meldung, Buchungen unverändert
            foreach (var antwort in new[] { erfassen, aendern, loeschen })
            {
                Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
                Assert.Equal(Gesperrt, await TempusClient.Fehler(antwort));
            }
            var nachher = await person.StateAsync(Monat);
            Assert.Equal(vorher.GetProperty("entries").GetRawText(), nachher.GetProperty("entries").GetRawText());
            Assert.Equal(vorher.GetProperty("summary").GetRawText(), nachher.GetProperty("summary").GetRawText());
        }
    }

    [Fact]
    public async Task TF_MA_02_AbgeschlossenerMonat_BuchungAusOffenemMonatHineinverschieben_WirdAbgelehnt()
    {
        // Buchung liegt im offenen Dezember und soll in den abgeschlossenen November verschoben werden
        var (person, id, _) = await umgebung.TestpersonAnlegenAsync("verschieben", "2026-11-02", 0, Vollzeit);
        using (person)
        {
            var kp = await person.ProjektIdAsync(Konten.Kundenportal);
            Assert.Equal(HttpStatusCode.NoContent, (await person.BuchenAsync("2026-12-01", "08:00", "09:00", 0, kp)).StatusCode);
            var buchungId = Assert.Single(TempusClient.Buchungen(await person.StateAsync("2026-12"), "2026-12-01")).GetProperty("id").GetInt32();
            using var hr = await umgebung.AlsAsync(Rolle.HR);
            Assert.Equal(HttpStatusCode.NoContent, (await AbschliessenAsync(hr, id)).StatusCode);

            var antwort = await person.AendernAsync(buchungId, "2026-11-30", "08:00", "09:00", 0, kp);

            Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
            Assert.Equal(Gesperrt, await TempusClient.Fehler(antwort));
            Assert.Single(TempusClient.Buchungen(await person.StateAsync("2026-12"), "2026-12-01"));
            Assert.Empty(TempusClient.Buchungen(await person.StateAsync(Monat), "2026-11-30"));
        }
    }

    [Fact]
    public async Task TF_MA_03_AbgeschlossenerMonat_AbwesenheitBeantragen_WirdAbgelehnt()
    {
        var (person, id, _) = await umgebung.TestpersonAnlegenAsync("abschlussantrag", "2026-11-02", 0, Vollzeit);
        using (person)
        {
            using var hr = await umgebung.AlsAsync(Rolle.HR);
            Assert.Equal(HttpStatusCode.NoContent, (await AbschliessenAsync(hr, id)).StatusCode);

            var antwort = await person.PostAsync("api/absences", new { von = "2026-11-16", bis = "2026-11-17", kind = "Ferien", note = "TF-MA-03" });

            Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
            Assert.Equal(Gesperrt, await TempusClient.Fehler(antwort));
            Assert.Empty((await person.StateAsync(Monat)).GetProperty("absences").EnumerateArray());
        }
    }

    [Fact]
    public async Task TF_MA_04_WiederOeffnen_BuchungIstWiederMoeglich()
    {
        var (person, id, _) = await umgebung.TestpersonAnlegenAsync("oeffnen", "2026-11-02", 0, Vollzeit);
        using (person)
        {
            var kp = await person.ProjektIdAsync(Konten.Kundenportal);
            using var hr = await umgebung.AlsAsync(Rolle.HR);
            Assert.Equal(HttpStatusCode.NoContent, (await AbschliessenAsync(hr, id)).StatusCode);

            // Act: HR öffnet den Monat wieder, Person bucht
            var oeffnen = await AbschliessenAsync(hr, id, abgeschlossen: false);
            var buchen = await person.BuchenAsync("2026-11-11", "08:00", "12:00", 0, kp);

            Assert.Equal(HttpStatusCode.NoContent, oeffnen.StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, buchen.StatusCode);
            var state = await person.StateAsync(Monat);
            Assert.False(state.GetProperty("closed").GetBoolean());
            Assert.Single(TempusClient.Buchungen(state, "2026-11-11"));
        }
    }

    [Fact]
    public async Task TF_MA_05_DefinitivesLohnblatt_NurImAbgeschlossenenMonat_UndSperrtWiederOeffnen()
    {
        var (person, id, _) = await umgebung.TestpersonAnlegenAsync("definitiv", "2026-11-02", 0, Vollzeit);
        using (person)
        {
            using var hr = await umgebung.AlsAsync(Rolle.HR);

            // 1. Definitives Lohnblatt im offenen Monat → abgelehnt
            var zuFrueh = await hr.PutAsync($"api/hr/slip/{id}?month={Monat}", Lohnblatt(definitiv: true));
            Assert.Equal(HttpStatusCode.BadRequest, zuFrueh.StatusCode);
            Assert.Equal("Für ein definitives Lohnblatt muss der Zeitmonat abgeschlossen sein.", await TempusClient.Fehler(zuFrueh));

            // 2. Monat abschliessen, dann definitiv speichern → erlaubt
            Assert.Equal(HttpStatusCode.NoContent, (await AbschliessenAsync(hr, id)).StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, (await hr.PutAsync($"api/hr/slip/{id}?month={Monat}", Lohnblatt(definitiv: true))).StatusCode);

            // 3. Monat öffnen, solange das Lohnblatt definitiv ist → abgelehnt
            var oeffnen = await AbschliessenAsync(hr, id, abgeschlossen: false);
            Assert.Equal(HttpStatusCode.BadRequest, oeffnen.StatusCode);
            Assert.Equal("HR muss zuerst das definitive Lohnblatt wieder öffnen.", await TempusClient.Fehler(oeffnen));

            // 4. Lohnblatt wieder öffnen, danach lässt sich auch der Monat öffnen
            Assert.Equal(HttpStatusCode.NoContent, (await hr.PostAsync($"api/hr/slip/{id}/reopen?month={Monat}")).StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, (await AbschliessenAsync(hr, id, abgeschlossen: false)).StatusCode);
            Assert.False((await person.StateAsync(Monat)).GetProperty("closed").GetBoolean());
        }
    }

    [Fact]
    public async Task TF_MA_06_Abschliessen_MitOffenemAntrag_WirdAbgelehnt()
    {
        var (person, id, _) = await umgebung.TestpersonAnlegenAsync("offenerantrag", "2026-11-02", 0, Vollzeit);
        using (person)
        {
            Assert.Equal(HttpStatusCode.NoContent,
                (await person.PostAsync("api/absences", new { von = "2026-11-19", bis = "2026-11-19", kind = "Ferien", note = "TF-MA-06" })).StatusCode);
            using var hr = await umgebung.AlsAsync(Rolle.HR);

            var antwort = await AbschliessenAsync(hr, id);

            Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
            Assert.Equal("Zuerst offene Anträge oder die laufende Stempeluhr klären.", await TempusClient.Fehler(antwort));
            Assert.False((await person.StateAsync(Monat)).GetProperty("closed").GetBoolean());
        }
    }

    [Fact]
    public async Task TF_MA_07_Abschliessen_LaufenderMonat_WirdAbgelehnt()
    {
        // Der aktuelle Monat ist noch nicht vorbei (wird beim Ausführen berechnet)
        var (person, id, _) = await umgebung.TestpersonAnlegenAsync("laufend", "2026-11-02", 0, Vollzeit);
        using (person)
        {
            using var hr = await umgebung.AlsAsync(Rolle.HR);
            var aktuell = DateTime.Today.ToString("yyyy-MM");

            var antwort = await hr.PostAsync($"api/people/{id}/close", new { month = aktuell, closed = true });

            Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
            Assert.Equal("Nur vollständig vergangene Monate können abgeschlossen werden.", await TempusClient.Fehler(antwort));
        }
    }

    [Theory]
    [InlineData(Rolle.HR)]          // HR darf den eigenen Monat nicht abschliessen
    [InlineData(Rolle.Mitarbeit)]   // Mitarbeit darf gar nicht abschliessen
    public async Task TF_MA_08_EigenenMonatAbschliessen_Wird403(Rolle rolle)
    {
        using var client = await umgebung.AlsAsync(rolle);
        var eigeneId = await client.EigeneIdAsync();

        var antwort = await client.PostAsync($"api/people/{eigeneId}/close", new { month = "2026-10", closed = true });

        Assert.Equal(HttpStatusCode.Forbidden, antwort.StatusCode);
        Assert.False((await client.StateAsync("2026-10")).GetProperty("closed").GetBoolean());
    }

    Task<HttpResponseMessage> MonatAsync(TempusClient hr, int personId, string monat, bool abgeschlossen)
        => hr.PostAsync($"api/people/{personId}/close", new { month = monat, closed = abgeschlossen });

    static async Task AbgelehntAsync(HttpResponseMessage antwort, string meldung)
    {
        Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
        Assert.Equal(meldung, await TempusClient.Fehler(antwort));
    }

    [Fact]
    public async Task TF_MA_09_Reihenfolge_FruehereMonateZuerstAbschliessen_JuengstenZuerstOeffnen()
    {
        // Eintritt 01.10.2026, damit es zwei Monate gibt
        var (person, id, _) = await umgebung.TestpersonAnlegenAsync("reihenfolge", "2026-10-01", 0, Vollzeit);
        using (person)
        {
            using var hr = await umgebung.AlsAsync(Rolle.HR);

            await AbgelehntAsync(await MonatAsync(hr, id, "2026-11", true), "Bitte zuerst die früheren Monate abschliessen.");
            Assert.Equal(HttpStatusCode.NoContent, (await MonatAsync(hr, id, "2026-10", true)).StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, (await MonatAsync(hr, id, "2026-11", true)).StatusCode);
            await AbgelehntAsync(await MonatAsync(hr, id, "2026-10", true), "Monat ist bereits abgeschlossen.");
            await AbgelehntAsync(await MonatAsync(hr, id, "2026-10", false), "Bitte zuerst den jüngsten Abschluss öffnen.");
            Assert.Equal(HttpStatusCode.NoContent, (await MonatAsync(hr, id, "2026-11", false)).StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, (await MonatAsync(hr, id, "2026-10", false)).StatusCode);
            await AbgelehntAsync(await MonatAsync(hr, id, "2026-10", false), "Monat ist bereits offen.");
            await AbgelehntAsync(await MonatAsync(hr, id, "2026-09", true), "Monat liegt vor dem Eintritt.");

            Assert.False((await person.StateAsync("2026-10")).GetProperty("closed").GetBoolean());
            Assert.False((await person.StateAsync("2026-11")).GetProperty("closed").GetBoolean());
        }
    }

    [Fact]
    public async Task TF_MA_10_Aenderungsprotokoll_ZeigtVorgaengeMitPersonUndZeitpunkt()
    {
        var (person, id, _) = await umgebung.TestpersonAnlegenAsync("protokoll", "2026-11-02", 0, Vollzeit);
        using (person)
        {
            string adminName;
            using (var admin = await umgebung.AlsAsync(Rolle.Admin))
                adminName = (await admin.StateAsync(Monat)).GetProperty("actor").GetProperty("name").GetString()!;
            using var hr = await umgebung.AlsAsync(Rolle.HR);
            var hrName = (await hr.StateAsync(Monat)).GetProperty("actor").GetProperty("name").GetString()!;

            Assert.Equal(HttpStatusCode.NoContent, (await person.BuchenAsync("2026-11-10", "08:00", "12:00", 0, await person.ProjektIdAsync(Konten.Kundenportal))).StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, (await AbschliessenAsync(hr, id)).StatusCode);

            var eigenes = (await person.StateAsync(Monat)).GetProperty("audit");
            var alsHr = (await hr.StateAsync(Monat, id)).GetProperty("audit");

            var eintraege = eigenes.EnumerateArray().ToList();
            Assert.Equal(3, eintraege.Count);
            Assert.Equal(("Monat 2026-11 abgeschlossen", hrName), Eintrag(eintraege[0]));
            Assert.Equal(("Arbeitszeit erfasst · 2026-11-10 08:00–12:00, 0 min Pause", "G04 Test protokoll"), Eintrag(eintraege[1]));
            Assert.Equal(("Konto und Wochenplan angelegt", adminName), Eintrag(eintraege[2]));
            Assert.All(eintraege, e => Assert.False(string.IsNullOrEmpty(e.GetProperty("at").GetString())));
            Assert.Equal(eigenes.GetRawText(), alsHr.GetRawText());
        }

        static (string, string) Eintrag(System.Text.Json.JsonElement e)
            => (e.GetProperty("action").GetString()!, e.GetProperty("actor").GetString()!);
    }
}
