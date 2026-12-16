using System.Net;
using Tempus.Api.Tests.Infrastruktur;

namespace Tempus.Api.Tests;

// TZ7 (und TZ2) Fehleingaben: Ungültige Eingaben werden mit verständlicher Meldung abgelehnt
// und verändern keine gespeicherten Daten (Vorher/Nachher-Vergleich der Buchungen).
// Testtag: Samstag 21.11.2026 mit einer Referenzbuchung 08:00–10:00.
[Collection("Tempus")]
public class FehleingabenTests(TempusUmgebung umgebung)
{
    const string Tag = "2026-11-21";

    // Platzhalter in den Testdaten: wird beim Ausführen durch das Datum von morgen ersetzt,
    // damit der Test auch nach 2026 noch einen Tag in der Zukunft prüft.
    const string Morgen = "MORGEN";
    const string Heute = "HEUTE";

    async Task<(TempusClient Client, int Projekt, string Vorher)> VorbereitenAsync()
    {
        var client = await umgebung.AlsAsync(Rolle.Fehleingabe);
        await client.TagLeerenAsync(Tag);
        var projekt = await client.ProjektIdAsync(Konten.Kundenportal);
        Assert.Equal(HttpStatusCode.NoContent, (await client.BuchenAsync(Tag, "08:00", "10:00", 0, projekt, "Referenz")).StatusCode);
        var vorher = (await client.StateAsync("2026-11")).GetProperty("entries").GetRawText();
        return (client, projekt, vorher);
    }

    [Theory]
    [InlineData(Tag, "09:00", "11:00", 0, "Dieser Zeitraum überschneidet sich mit einer Buchung.")]           // Überschneidung
    [InlineData(Tag, "07:00", "12:00", 0, "Dieser Zeitraum überschneidet sich mit einer Buchung.")]           // umschliesst Referenz
    [InlineData(Morgen, "08:00", "09:00", 0, "Arbeitstag liegt ausserhalb des zulässigen Zeitraums.")]        // Zukunft
    [InlineData("2026-09-30", "08:00", "09:00", 0, "Arbeitstag liegt ausserhalb des zulässigen Zeitraums.")]  // vor Eintritt
    [InlineData("2026-02-30", "08:00", "09:00", 0, "Bitte ein gültiges Datum zwischen 2000 und 2099 wählen.")]
    [InlineData("21.11.2026", "08:00", "09:00", 0, "Bitte ein gültiges Datum zwischen 2000 und 2099 wählen.")]
    [InlineData(Tag, "8:00", "09:00", 0, "Zeit bitte als HH:mm eingeben.")]
    [InlineData(Tag, "12:60", "13:00", 0, "Zeit bitte als HH:mm eingeben.")]
    [InlineData(Tag, "24:00", "24:00", 0, "Zeit bitte als HH:mm eingeben.")]                                 // 24:00 nur als Ende
    [InlineData(Tag, "", "13:00", 0, "Zeit bitte als HH:mm eingeben.")]
    [InlineData(Tag, "14:00", "13:00", 0, "Das Ende muss am selben Tag nach dem Beginn liegen.")]
    [InlineData(Tag, "14:00", "14:00", 0, "Das Ende muss am selben Tag nach dem Beginn liegen.")]
    [InlineData(Tag, "12:00", "14:00", 120, "Die Pause muss kürzer als die erfasste Zeit sein.")]
    [InlineData(Heute, "00:00", "24:00", 0, "Das Ende liegt in der Zukunft.")]                               // Ende nach aktueller Uhrzeit
    public async Task TF_FE_01_Buchung_UngueltigeEingabe_WirdMitMeldungAbgelehnt(string tag, string von, string bis, int pause, string meldung)
    {
        if (tag == Morgen) tag = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
        if (tag == Heute) tag = DateTime.Today.ToString("yyyy-MM-dd");
        var (client, projekt, vorher) = await VorbereitenAsync();
        using (client)
        {
            var antwort = await client.BuchenAsync(tag, von, bis, pause, projekt);

            Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
            Assert.Equal(meldung, await TempusClient.Fehler(antwort));
            Assert.Equal(vorher, (await client.StateAsync("2026-11")).GetProperty("entries").GetRawText());
        }
    }

    [Fact]
    public async Task TF_FE_02_Buchung_NotizMit301Zeichen_WirdAbgelehnt_300Zeichen_Angenommen()
    {
        var (client, projekt, vorher) = await VorbereitenAsync();
        using (client)
        {
            var zuLang = await client.BuchenAsync(Tag, "12:00", "13:00", 0, projekt, new string('x', 301));
            Assert.Equal(HttpStatusCode.BadRequest, zuLang.StatusCode);
            Assert.Equal("Text muss zwischen 0 und 300 Zeichen lang sein.", await TempusClient.Fehler(zuLang));
            Assert.Equal(vorher, (await client.StateAsync("2026-11")).GetProperty("entries").GetRawText());

            var genau = await client.BuchenAsync(Tag, "12:00", "13:00", 0, projekt, new string('x', 300));
            Assert.Equal(HttpStatusCode.NoContent, genau.StatusCode);
            await client.TagLeerenAsync(Tag);
        }
    }

    [Fact]
    public async Task TF_FE_03_Buchung_UnbekanntesProjekt_WirdAbgelehnt()
    {
        var (client, _, vorher) = await VorbereitenAsync();
        using (client)
        {
            var antwort = await client.BuchenAsync(Tag, "12:00", "13:00", 0, 99999);

            Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
            Assert.Equal("Projekt unbekannt.", await TempusClient.Fehler(antwort));
            Assert.Equal(vorher, (await client.StateAsync("2026-11")).GetProperty("entries").GetRawText());
        }
    }

    [Fact]
    public async Task TF_FE_04_Buchung_DirektAnschliessend_IstKeineUeberschneidung()
    {
        // Grenzwert: 10:00–11:00 beginnt genau am Ende der Referenzbuchung
        var (client, projekt, _) = await VorbereitenAsync();
        using (client)
        {
            var antwort = await client.BuchenAsync(Tag, "10:00", "11:00", 0, projekt);

            Assert.Equal(HttpStatusCode.NoContent, antwort.StatusCode);
            Assert.Equal(2, TempusClient.Buchungen(await client.StateAsync("2026-11"), Tag).Count());
            await client.TagLeerenAsync(Tag);
        }
    }

    [Fact]
    public async Task TF_FE_05_Buchung_KaputterJsonText_Wird400OhneDatenaenderung()
    {
        var (client, _, vorher) = await VorbereitenAsync();
        using (client)
        {
            var antwort = await client.PostAsync("api/entries", new { day = Tag, from = "12:00", to = "13:00", pause = "zehn", projectId = 1 });

            Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
            Assert.Equal(vorher, (await client.StateAsync("2026-11")).GetProperty("entries").GetRawText());
        }
    }

    // Bekannter Fehler ZE-4 (offene Frage Q03): Bei negativer Pause meldet die Anwendung
    // «Die Pause muss kürzer als die erfasste Zeit sein.» – die Meldung nennt nicht die eigentliche Ursache.
    [Fact]
    public async Task TF_FE_06_Buchung_NegativePause_MeldungNenntUrsache()
    {
        var (client, projekt, vorher) = await VorbereitenAsync();
        using (client)
        {
            var antwort = await client.BuchenAsync(Tag, "12:00", "13:00", -5, projekt);

            Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
            Assert.Equal(vorher, (await client.StateAsync("2026-11")).GetProperty("entries").GetRawText());
            Assert.NotEqual("Die Pause muss kürzer als die erfasste Zeit sein.", await TempusClient.Fehler(antwort));
        }
    }

    [Fact]
    public async Task TF_FE_07_Anmeldung_FalschesPasswort_GibtNeutraleMeldung()
    {
        using var http = TempusClient.NeuerHttpClient(umgebung.BaseUrl);

        var antwort = await TempusClient.LoginVersuchAsync(http, Konten.Login(Rolle.Fehleingabe), "falsches-Passwort-1");

        Assert.Equal(HttpStatusCode.Unauthorized, antwort.StatusCode);
        Assert.Equal("Login oder Passwort stimmt nicht.", await TempusClient.Fehler(antwort));
    }

    [Fact]
    public async Task TF_FE_08_Anmeldung_Nach10Fehlversuchen_WirdGesperrt()
    {
        // Eigene Testperson, damit kein Konto der Gruppe gesperrt wird
        var (person, _, login) = await umgebung.TestpersonAnlegenAsync("sperre", "2026-11-02", 0, [480, 480, 480, 480, 480, 0, 0]);
        person.Dispose();
        using var http = TempusClient.NeuerHttpClient(umgebung.BaseUrl);

        for (var i = 1; i <= 10; i++)
        {
            var falsch = await TempusClient.LoginVersuchAsync(http, login, $"falsch-{i}");
            Assert.Equal(HttpStatusCode.Unauthorized, falsch.StatusCode);
            Assert.Equal("Login oder Passwort stimmt nicht.", await TempusClient.Fehler(falsch));
        }
        var richtig = await TempusClient.LoginVersuchAsync(http, login, Konten.TestpersonPasswort);

        Assert.Equal((HttpStatusCode)429, richtig.StatusCode);
        Assert.Equal("Zu viele Anmeldeversuche. In zwei Minuten erneut versuchen.", await TempusClient.Fehler(richtig));
    }
}
