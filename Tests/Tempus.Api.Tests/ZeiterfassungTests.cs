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
        Skip.If(idA != idB, "ID wurde nicht wiederverwendet (andere Buchungen dazwischen) – Vorbedingung nicht erfüllt.");

        // Tab 1 speichert seine veraltete Änderung an A
        var antwort = await nora.AendernAsync(idA, Tag, "08:00", "09:30", 0, kp, "Buchung A geändert");

        var buchungB = Assert.Single(TempusClient.Buchungen(await nora.StateAsync("2026-11"), Tag));
        await nora.TagLeerenAsync(Tag);
        Assert.Equal("Buchung B", buchungB.GetProperty("note").GetString());
        Assert.Equal(HttpStatusCode.BadRequest, antwort.StatusCode);
    }
}
