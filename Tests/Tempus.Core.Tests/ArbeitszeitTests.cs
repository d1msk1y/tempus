using Tempus.Core;

namespace Tempus.Core.Tests;

// Komponententests für die Zeitregeln (F02, F06, F11).
// Testdaten aus Äquivalenzklassen (gÄK/uÄK) und Grenzwertanalyse, siehe Testkonzept.
public class ArbeitszeitTests
{
    // ---------- Netto (F02, F06) ----------

    [Fact]
    public void Netto_AbnahmebeispielF06_Ergibt240Minuten()
    {
        // Arrange: 08:00–12:30 mit 30 min Pause
        int von = 8 * 60, bis = 12 * 60 + 30, pause = 30;

        // Act
        int netto = Arbeitszeit.Netto(von, bis, pause);

        // Assert
        Assert.Equal(240, netto);
    }

    [Theory]
    [InlineData(0, 1440, 0, 1440)]      // ganzer Tag 00:00–24:00 (Grenzen)
    [InlineData(600, 601, 0, 1)]        // kürzeste Buchung 1 Minute
    [InlineData(480, 540, 59, 1)]       // Pause = Anwesenheit − 1 (Grenze gültig)
    [InlineData(480, 540, 0, 60)]       // Pause 0 (Grenze gültig)
    public void Netto_GueltigeWerte_ErgibtEndeMinusBeginnMinusPause(int von, int bis, int pause, int erwartet)
    {
        Assert.Equal(erwartet, Arbeitszeit.Netto(von, bis, pause));
    }

    [Theory]
    [InlineData(540, 540, 0)]   // Ende = Beginn
    [InlineData(540, 480, 0)]   // Ende vor Beginn
    [InlineData(0, 1441, 0)]    // Ende nach 24:00
    public void Netto_EndeNichtNachBeginn_WirftFachfehlerMitMeldung(int von, int bis, int pause)
    {
        var fehler = Assert.Throws<Fachfehler>(() => Arbeitszeit.Netto(von, bis, pause));
        Assert.Equal("Das Ende muss am selben Tag nach dem Beginn liegen.", fehler.Message);
    }

    [Theory]
    [InlineData(480, 540, 60)]  // Pause = Anwesenheit (Grenze ungültig)
    [InlineData(480, 540, 90)]  // Pause > Anwesenheit
    public void Netto_PauseZuLang_WirftFachfehlerMitMeldung(int von, int bis, int pause)
    {
        var fehler = Assert.Throws<Fachfehler>(() => Arbeitszeit.Netto(von, bis, pause));
        Assert.Equal("Die Pause muss kürzer als die erfasste Zeit sein.", fehler.Message);
    }

    [Fact]
    public void Netto_NegativePause_WirdAbgewiesen()
    {
        // Pause −1 (Grenze ungültig). Abweisung ist korrekt; die Meldung prüfen wir im API-Test (Q03).
        Assert.Throws<Fachfehler>(() => Arbeitszeit.Netto(480, 540, -1));
    }

    // ---------- Minute (F02) ----------

    [Theory]
    [InlineData("00:00", false, 0)]
    [InlineData("08:00", false, 480)]
    [InlineData("23:59", false, 1439)]
    [InlineData("24:00", true, 1440)]   // 24:00 nur als Ende zulässig
    public void Minute_GueltigesFormat_ErgibtMinutenSeitMitternacht(string text, bool tagesende, int erwartet)
    {
        Assert.Equal(erwartet, Arbeitszeit.Minute(text, tagesende));
    }

    [Theory]
    [InlineData("24:00", false)]  // 24:00 als Beginn
    [InlineData("24:01", true)]
    [InlineData("8:00", false)]   // Format ohne führende Null
    [InlineData("17.00", true)]   // Punkt statt Doppelpunkt
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Minute_UngueltigesFormat_WirftFachfehler(string? text, bool tagesende)
    {
        var fehler = Assert.Throws<Fachfehler>(() => Arbeitszeit.Minute(text, tagesende));
        Assert.Equal("Zeit bitte als HH:mm eingeben.", fehler.Message);
    }

    // ---------- Datum (F02) ----------

    [Theory]
    [InlineData("2000-01-01")]
    [InlineData("2099-12-31")]
    [InlineData("2028-02-29")]  // Schaltjahr
    public void Datum_ImGueltigenBereich_WirdAngenommen(string text)
    {
        Assert.Equal(text, Arbeitszeit.Datum(text).Iso());
    }

    [Theory]
    [InlineData("1999-12-31")]
    [InlineData("2100-01-01")]
    [InlineData("2026-02-29")]  // kein Schaltjahr
    [InlineData("2026-02-31")]
    [InlineData("27.11.2026")]  // falsches Format
    [InlineData(null)]
    public void Datum_Ungueltig_WirftFachfehler(string? text)
    {
        var fehler = Assert.Throws<Fachfehler>(() => Arbeitszeit.Datum(text));
        Assert.Equal("Bitte ein gültiges Datum zwischen 2000 und 2099 wählen.", fehler.Message);
    }

    // ---------- Berechne: Entscheidungstabelle Abwesenheiten (F08, F11) ----------
    // Tagesplan 480 min (8 h), keine Arbeit.

    [Theory]
    [InlineData(null, 480, 0, -480)]
    [InlineData("Ferien", 480, 480, 0)]              // Abnahmebeispiel: Gutschrift 8 h, Differenz 0
    [InlineData("Krankheit", 480, 480, 0)]
    [InlineData("Unbezahlter Urlaub", 0, 0, 0)]
    [InlineData("Sabbatical", 0, 0, 0)]
    [InlineData("Gleitzeitabbau", 480, 0, -480)]     // Abnahmebeispiel: Differenz −8 h
    public void Berechne_AbwesenheitsartBeiPlan8h_ErgibtSollGutschriftDifferenz(string? art, int soll, int gutschrift, int differenz)
    {
        var tag = Arbeitszeit.Berechne(480, 0, art);

        Assert.Equal(soll, tag.Soll);
        Assert.Equal(gutschrift, tag.Gutschrift);
        Assert.Equal(differenz, tag.Differenz);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Ferien")]
    [InlineData("Gleitzeitabbau")]
    public void Berechne_PlanfreierTag_ErgibtKeineGutschriftUndKeinSoll(string? art)
    {
        var tag = Arbeitszeit.Berechne(0, 0, art);

        Assert.Equal(0, tag.Soll);
        Assert.Equal(0, tag.Gutschrift);
        Assert.Equal(0, tag.Differenz);
    }

    [Fact]
    public void Berechne_ArbeitAnPlanfreiemTag_ErhoehtSaldo()
    {
        // F08: «Arbeit an planfreien Tagen erhöht den Saldo»
        var tag = Arbeitszeit.Berechne(0, 120, null);

        Assert.Equal(120, tag.Differenz);
    }

    [Fact]
    public void Berechne_Teilzeittag_DifferenzIstArbeitMinusSoll()
    {
        // 60 %-Tag mit 288 min Soll, 300 min gearbeitet
        var tag = Arbeitszeit.Berechne(288, 300, null);

        Assert.Equal(12, tag.Differenz);
    }

    [Fact]
    public void Wochentag_MontagIstNull_SonntagIstSechs()
    {
        Assert.Equal(0, Arbeitszeit.Wochentag(new DateOnly(2026, 11, 2)));  // Montag
        Assert.Equal(6, Arbeitszeit.Wochentag(new DateOnly(2026, 11, 1)));  // Sonntag
    }
}
