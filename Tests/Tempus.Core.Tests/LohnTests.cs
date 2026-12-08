using Tempus.Core;

namespace Tempus.Core.Tests;

// Komponententests für die Lohnberechnung (F19, F20).
// Sollwerte von Hand berechnet (nicht mit der Formel der Anwendung).
public class LohnTests
{
    static LohnEingabe Eingabe(string modell = "Stundenlohn", decimal ansatz = 30m, decimal korrektur = 0m, decimal zulagen = 0m,
        decimal sozial = 0m, decimal pk = 0m, decimal versicherung = 0m, decimal steuer = 0m, decimal weitere = 0m)
        => new("Muster AG", modell, ansatz, korrektur, zulagen, sozial, pk, versicherung, steuer, weitere, "", false);

    [Fact]
    public void Berechne_AbnahmebeispielF21_Ergibt225Franken()
    {
        // Arrange: 7 h 30 min Arbeit + 30 min Gutschrift = 480 min, CHF 30.00/h, Zulage 20, Abzug 35
        var eingabe = Eingabe(ansatz: 30.00m, zulagen: 20.00m, sozial: 35.00m);

        // Act
        var betrag = Lohn.Berechne(eingabe, 480);

        // Assert
        Assert.Equal(240.00m, betrag.Basis);
        Assert.Equal(260.00m, betrag.Brutto);
        Assert.Equal(35.00m, betrag.Abzuege);
        Assert.Equal(225.00m, betrag.Netto);
    }

    [Fact]
    public void Berechne_MonatsabrechnungTF_AB_03_Ergibt1199Franken80()
    {
        // 15:30 h Arbeit + 24:00 h Gutschrift = 2370 min × CHF 30 / 60 = 1185.00; + 100 − 85.20
        var betrag = Lohn.Berechne(Eingabe(ansatz: 30m, zulagen: 100m, sozial: 85.20m), 2370);

        Assert.Equal(1185.00m, betrag.Basis);
        Assert.Equal(1199.80m, betrag.Netto);
    }

    [Theory]
    [InlineData(33.33, 47, 26.11)]   // 33.33 × 47 / 60 = 26.1085 → 26.11
    [InlineData(30.00, 1, 0.50)]     // 0.50 genau
    [InlineData(0.03, 10, 0.01)]     // 0.005 → kaufmännisch aufrunden auf 0.01
    [InlineData(0.09, 10, 0.02)]     // 0.015 → 0.02
    public void Berechne_Stundenlohn_RundetEinmalKaufmaennischAufRappen(decimal ansatz, int minuten, decimal erwartet)
    {
        var betrag = Lohn.Berechne(Eingabe(ansatz: ansatz), minuten);

        Assert.Equal(erwartet, betrag.Basis);
    }

    [Fact]
    public void Berechne_Monatslohn_UebernimmtBetragUnabhaengigVonMinuten()
    {
        var betrag = Lohn.Berechne(Eingabe("Monatslohn", 5200m), 1234);

        Assert.Equal(5200m, betrag.Basis);
    }

    [Fact]
    public void Berechne_NegativeKorrektur_IstErlaubt()
    {
        var betrag = Lohn.Berechne(Eingabe("Monatslohn", 5000m, korrektur: -500m), 0);

        Assert.Equal(4500m, betrag.Brutto);
    }

    [Theory]
    [InlineData(1000000.00)]   // Obergrenze gültig
    [InlineData(0.00)]
    public void Berechne_AnsatzAnGueltigerGrenze_WirdAngenommen(decimal ansatz)
    {
        var betrag = Lohn.Berechne(Eingabe("Monatslohn", ansatz), 0);

        Assert.Equal(ansatz, betrag.Netto);
    }

    [Theory]
    [InlineData(1000000.01)]   // Obergrenze + 0.01
    [InlineData(30.005)]       // drei Dezimalstellen
    [InlineData(-0.01)]        // negativ (nur Korrektur darf negativ sein)
    public void Berechne_UngueltigerAnsatz_WirftFachfehler(decimal ansatz)
    {
        Assert.Throws<Fachfehler>(() => Lohn.Berechne(Eingabe(ansatz: ansatz), 60));
    }

    [Fact]
    public void Berechne_NegativeZulage_WirftFachfehler()
    {
        Assert.Throws<Fachfehler>(() => Lohn.Berechne(Eingabe(zulagen: -1m), 60));
    }

    [Fact]
    public void Berechne_AbzuegeGroesserAlsBrutto_WirftFachfehlerMitMeldung()
    {
        // Netto wäre negativ: 30.00 − 30.01
        var fehler = Assert.Throws<Fachfehler>(() => Lohn.Berechne(Eingabe(ansatz: 30m, sozial: 30.01m), 60));

        Assert.Equal("Abzüge oder Korrekturen übersteigen den Bruttolohn.", fehler.Message);
    }

    [Fact]
    public void Berechne_NettoGenauNull_IstErlaubt()
    {
        var betrag = Lohn.Berechne(Eingabe(ansatz: 30m, sozial: 30m), 60);

        Assert.Equal(0m, betrag.Netto);
    }

    [Fact]
    public void Berechne_UnbekanntesModell_WirftFachfehler()
    {
        var fehler = Assert.Throws<Fachfehler>(() => Lohn.Berechne(Eingabe("Akkordlohn"), 60));

        Assert.Equal("Lohnmodell unbekannt.", fehler.Message);
    }
}
