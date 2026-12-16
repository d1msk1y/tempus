using System.Net;
using Tempus.Api.Tests.Infrastruktur;

namespace Tempus.Api.Tests;

// TZ1/TZ2 Zeiterfassung: Buchung erfassen, korrigieren, löschen, nach Neuanmeldung vorhanden (F01, F06, F08).
// Testtag: Sonntag 29.11.2026 (planfrei, in den Demodaten leer).
[Collection("Tempus")]
public class ZeiterfassungTests(TempusUmgebung umgebung)
{
    const string Tag = "2026-11-29";

    [Fact]
    public async Task TF_ZE_01_Erfassen_GueltigeBuchung_WirdMitNettozeitGespeichert()
    {
        // Arrange
        using var nora = await umgebung.AlsAsync(Rolle.Mitarbeit);
        await nora.TagLeerenAsync(Tag);
        var projekt = await nora.ProjektIdAsync(Konten.Kundenportal);

        // Act: 08:00–12:30 mit 30 min Pause
        var antwort = await nora.BuchenAsync(Tag, "08:00", "12:30", 30, projekt, "TF-ZE-01");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, antwort.StatusCode);
        var state = await nora.StateAsync("2026-11");
        var buchung = Assert.Single(TempusClient.Buchungen(state, Tag));
        Assert.Equal(480, buchung.GetProperty("fromMin").GetInt32());
        Assert.Equal(750, buchung.GetProperty("toMin").GetInt32());
        Assert.Equal(30, buchung.GetProperty("pause").GetInt32());
        Assert.Equal(Konten.Kundenportal, buchung.GetProperty("project").GetString());
        // Tageszeile: planfreier Tag, 4 h Arbeit = +4 h
        var tageszeile = state.GetProperty("days").EnumerateArray().First(d => d.GetProperty("day").GetString() == Tag);
        Assert.Equal(240, tageszeile.GetProperty("arbeit").GetInt32());
        Assert.Equal(240, tageszeile.GetProperty("delta").GetInt32());

        await nora.TagLeerenAsync(Tag);
    }

    [Fact]
    public async Task TF_ZE_02_Erfassen_Buchung_IstNachNeuanmeldungNochVorhanden()
    {
        using (var nora = await umgebung.AlsAsync(Rolle.Mitarbeit))
        {
            await nora.TagLeerenAsync(Tag);
            var projekt = await nora.ProjektIdAsync(Konten.Betrieb);
            Assert.Equal(HttpStatusCode.NoContent, (await nora.BuchenAsync(Tag, "13:00", "14:15", 0, projekt, "TF-ZE-02")).StatusCode);
        }

        // neue Sitzung = neuer Cookie
        using var neu = await umgebung.AlsAsync(Rolle.Mitarbeit);
        var buchung = Assert.Single(TempusClient.Buchungen(await neu.StateAsync("2026-11"), Tag));
        Assert.Equal("TF-ZE-02", buchung.GetProperty("note").GetString());
        Assert.Equal(75, buchung.GetProperty("toMin").GetInt32() - buchung.GetProperty("fromMin").GetInt32());

        await neu.TagLeerenAsync(Tag);
    }

    [Fact]
    public async Task TF_ZE_03_Korrigieren_Buchung_UebernimmtNeueWerte()
    {
        using var nora = await umgebung.AlsAsync(Rolle.Mitarbeit);
        await nora.TagLeerenAsync(Tag);
        var kp = await nora.ProjektIdAsync(Konten.Kundenportal);
        var bs = await nora.ProjektIdAsync(Konten.Betrieb);
        await nora.BuchenAsync(Tag, "08:00", "12:00", 0, kp);
        var id = Assert.Single(TempusClient.Buchungen(await nora.StateAsync("2026-11"), Tag)).GetProperty("id").GetInt32();

        var antwort = await nora.AendernAsync(id, Tag, "09:00", "11:30", 15, bs, "korrigiert");

        Assert.Equal(HttpStatusCode.NoContent, antwort.StatusCode);
        var buchung = Assert.Single(TempusClient.Buchungen(await nora.StateAsync("2026-11"), Tag));
        Assert.Equal(id, buchung.GetProperty("id").GetInt32());
        Assert.Equal(540, buchung.GetProperty("fromMin").GetInt32());
        Assert.Equal(690, buchung.GetProperty("toMin").GetInt32());
        Assert.Equal(15, buchung.GetProperty("pause").GetInt32());
        Assert.Equal(Konten.Betrieb, buchung.GetProperty("project").GetString());

        await nora.TagLeerenAsync(Tag);
    }

    [Fact]
    public async Task TF_ZE_04_Loeschen_Buchung_IstDanachNichtMehrVorhanden()
    {
        using var nora = await umgebung.AlsAsync(Rolle.Mitarbeit);
        await nora.TagLeerenAsync(Tag);
        await nora.BuchenAsync(Tag, "08:00", "09:00", 0, await nora.ProjektIdAsync(Konten.Kundenportal));
        var id = Assert.Single(TempusClient.Buchungen(await nora.StateAsync("2026-11"), Tag)).GetProperty("id").GetInt32();

        var antwort = await nora.DeleteAsync($"api/entries/{id}");

        Assert.Equal(HttpStatusCode.NoContent, antwort.StatusCode);
        Assert.Empty(TempusClient.Buchungen(await nora.StateAsync("2026-11"), Tag));
        // zweites Löschen derselben Buchung
        var nochmals = await nora.DeleteAsync($"api/entries/{id}");
        Assert.Equal(HttpStatusCode.BadRequest, nochmals.StatusCode);
        Assert.Equal("Buchung nicht gefunden.", await TempusClient.Fehler(nochmals));
    }

    // Bekannter Fehler SI-3: Eine veraltete Bearbeitung (Browser-Tab mit alter Buchung) überschreibt
    // eine andere Buchung, weil SQLite die gelöschte ID wieder vergibt.
    // Erwartung: die Anwendung erkennt, dass die bearbeitete Buchung nicht mehr existiert.
    [SkippableFact]
    public async Task TF_ZE_05_VeralteteBearbeitung_NachLoeschen_UeberschreibtKeineAndereBuchung()
    {
        using var nora = await umgebung.AlsAsync(Rolle.Mitarbeit);
        await nora.TagLeerenAsync(Tag);
        var kp = await nora.ProjektIdAsync(Konten.Kundenportal);

        // Tab 1 öffnet Buchung A zum Bearbeiten …
        await nora.BuchenAsync(Tag, "08:00", "09:00", 0, kp, "Buchung A");
        var idA = Assert.Single(TempusClient.Buchungen(await nora.StateAsync("2026-11"), Tag)).GetProperty("id").GetInt32();
        // … Tab 2 löscht A und erfasst B
        await nora.DeleteAsync($"api/entries/{idA}");
        await nora.BuchenAsync(Tag, "14:00", "16:00", 0, kp, "Buchung B");
        var idB = Assert.Single(TempusClient.Buchungen(await nora.StateAsync("2026-11"), Tag)).GetProperty("id").GetInt32();
        Skip.If(idA != idB, $"ID wurde nicht wiederverwendet (A = {idA}, B = {idB}) – Vorbedingung nicht erfüllt.");

        // Tab 1 speichert seine veraltete Änderung an A
        var antwort = await nora.AendernAsync(idA, Tag, "08:00", "09:30", 0, kp, "Buchung A geändert");

        var buchungB = Assert.Single(TempusClient.Buchungen(await nora.StateAsync("2026-11"), Tag));
        await nora.TagLeerenAsync(Tag);
        Assert.Equal("Buchung B", buchungB.GetProperty("note").GetString());
        Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
    }

    // ---------- Stempeluhr und Nachtschicht (F04, F05) ----------
    // Eigene Testpersonen, weil die Stempeluhr am aktuellen Tag bucht.

    static readonly int[] Vollzeit = [480, 480, 480, 480, 480, 0, 0];
    static string Uhrzeit(int minuten) => $"{minuten / 60:00}:{minuten % 60:00}";
    static int Minute(DateTime zeit) => zeit.Hour * 60 + zeit.Minute;

    // Die Stempeluhr arbeitet mit der Uhr des Servers, nicht mit der des Testrechners (auf dem Testserver
    // lagen die Uhren am 16.12.2026 rund 3 Minuten auseinander). Die Serverzeit kommt aus dem Date-Header.
    static DateTime ServerZeit(HttpResponseMessage antwort)
        => (antwort.Headers.Date ?? throw new InvalidOperationException("Antwort ohne Date-Header.")).ToLocalTime().DateTime;

    static async Task<DateTime> ServerZeitAsync(TempusClient client) => ServerZeit(await client.GetAsync("api/state?month=2026-11"));

    // Wartet, falls die Serverminute fast vorbei ist, damit Start und sofortiges Stoppen in derselben Minute liegen.
    static async Task MinutenanfangAbwartenAsync(TempusClient client)
    {
        var sekunde = (await ServerZeitAsync(client)).Second;
        if (sekunde >= 50) await Task.Delay(TimeSpan.FromSeconds(62 - sekunde));
    }

    [Fact]
    public async Task TF_ZE_06_Stempeluhr_StartenUndVerwerfen_ErzeugtKeineBuchung()
    {
        var (person, _, _) = await umgebung.TestpersonAnlegenAsync("uhr", "2026-11-02", 0, Vollzeit);
        using (person)
        {
            var kp = await person.ProjektIdAsync(Konten.Kundenportal);
            await MinutenanfangAbwartenAsync(person);

            var starten = await person.PostAsync("api/timer/start", new { projectId = kp, note = "TF-ZE-06" });
            Assert.Equal(HttpStatusCode.NoContent, starten.StatusCode);
            var startZeit = ServerZeit(starten);
            var heuteMonat = startZeit.ToString("yyyy-MM");
            var uhr = (await person.StateAsync(heuteMonat)).GetProperty("timer");
            Assert.Equal(kp, uhr.GetProperty("projectId").GetInt32());
            Assert.InRange(uhr.GetProperty("fromMin").GetInt32(), Minute(startZeit) - 1, Minute(startZeit));

            var nochmals = await person.PostAsync("api/timer/start", new { projectId = kp, note = "TF-ZE-06" });
            Assert.Equal(HttpStatusCode.BadRequest, nochmals.StatusCode);
            Assert.Equal("Stempeluhr läuft bereits.", await TempusClient.Fehler(nochmals));

            var sofortStoppen = await person.PostAsync("api/timer/stop", new { pause = 0 });
            Assert.Equal(HttpStatusCode.BadRequest, sofortStoppen.StatusCode);
            Assert.Equal("Mindestens eine volle Zeitminute abwarten oder die Uhr verwerfen.", await TempusClient.Fehler(sofortStoppen));

            Assert.Equal(HttpStatusCode.NoContent, (await person.DeleteAsync("api/timer")).StatusCode);
            var nochmalsVerwerfen = await person.DeleteAsync("api/timer");
            Assert.Equal(HttpStatusCode.BadRequest, nochmalsVerwerfen.StatusCode);
            Assert.Equal("Keine laufende Stempeluhr.", await TempusClient.Fehler(nochmalsVerwerfen));

            var state = await person.StateAsync(heuteMonat);
            Assert.Equal(System.Text.Json.JsonValueKind.Null, state.GetProperty("timer").ValueKind);
            Assert.Empty(TempusClient.Buchungen(state, state.GetProperty("today").GetString()!));
        }
    }

    [Fact]
    public async Task TF_ZE_07_Stempeluhr_NachEinerMinuteStoppen_ErzeugtBuchungAbStartzeit()
    {
        var (person, _, _) = await umgebung.TestpersonAnlegenAsync("stempel", "2026-11-02", 0, Vollzeit);
        using (person)
        {
            var kp = await person.ProjektIdAsync(Konten.Kundenportal);
            var starten = await person.PostAsync("api/timer/start", new { projectId = kp, note = "TF-ZE-07" });
            Assert.Equal(HttpStatusCode.NoContent, starten.StatusCode);
            var heuteMonat = ServerZeit(starten).ToString("yyyy-MM");
            var startState = await person.StateAsync(heuteMonat);
            var heute = startState.GetProperty("today").GetString()!;
            var startMinute = startState.GetProperty("timer").GetProperty("fromMin").GetInt32();

            await Task.Delay(TimeSpan.FromSeconds(61));

            // F03: manuelle Buchung bis zur aktuellen Serverminute, überschneidet sich mit der laufenden Uhr
            var konflikt = await person.BuchenAsync(heute, "00:00", Uhrzeit(Minute(await ServerZeitAsync(person))), 0, kp);
            Assert.Equal(HttpStatusCode.BadRequest, konflikt.StatusCode);
            Assert.Equal("Dieser Zeitraum überschneidet sich mit der laufenden Stempeluhr.", await TempusClient.Fehler(konflikt));

            var stoppen = await person.PostAsync("api/timer/stop", new { pause = 0 });
            Assert.Equal(HttpStatusCode.NoContent, stoppen.StatusCode);
            var stoppMinute = Minute(ServerZeit(stoppen));

            var state = await person.StateAsync(heuteMonat);
            Assert.Equal(System.Text.Json.JsonValueKind.Null, state.GetProperty("timer").ValueKind);
            var buchung = Assert.Single(TempusClient.Buchungen(state, heute));
            Assert.Equal(startMinute, buchung.GetProperty("fromMin").GetInt32());
            Assert.InRange(buchung.GetProperty("toMin").GetInt32(), startMinute + 1, stoppMinute);
            Assert.Equal(0, buchung.GetProperty("pause").GetInt32());
            Assert.Equal(Konten.Kundenportal, buchung.GetProperty("project").GetString());
            Assert.Equal("TF-ZE-07", buchung.GetProperty("note").GetString());
        }
    }

    [Fact]
    public async Task TF_ZE_08_Nachtschicht_WirdAlsZweiTagesbuchungenErfasst()
    {
        var (person, _, _) = await umgebung.TestpersonAnlegenAsync("nacht", "2026-11-02", 0, Vollzeit);
        using (person)
        {
            var kp = await person.ProjektIdAsync(Konten.Kundenportal);

            var amStueck = await person.BuchenAsync("2026-11-06", "22:00", "06:00", 0, kp);
            Assert.Equal(HttpStatusCode.BadRequest, amStueck.StatusCode);
            Assert.Equal("Das Ende muss am selben Tag nach dem Beginn liegen.", await TempusClient.Fehler(amStueck));

            Assert.Equal(HttpStatusCode.NoContent, (await person.BuchenAsync("2026-11-06", "22:00", "24:00", 0, kp)).StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, (await person.BuchenAsync("2026-11-07", "00:00", "06:00", 0, kp)).StatusCode);

            var tage = (await person.StateAsync("2026-11")).GetProperty("days").EnumerateArray().ToDictionary(d => d.GetProperty("day").GetString()!);
            Assert.Equal(120, tage["2026-11-06"].GetProperty("arbeit").GetInt32());
            Assert.Equal(360, tage["2026-11-07"].GetProperty("arbeit").GetInt32());
            Assert.Equal(360, tage["2026-11-07"].GetProperty("delta").GetInt32());  // planfreier Samstag
        }
    }
}
