using System.Diagnostics;
using System.Net;
using Tempus.Api.Tests.Infrastruktur;
using Xunit.Abstractions;

namespace Tempus.Api.Tests;

// TZ8 Gleichzeitige Nutzung. Nur mit TEMPUS_RUN_LOAD=1 (sonst übersprungen), weil der Morgenspitzen-Test
// alle 50 Konten verwendet. Auf dem Testserver nur nach Absprache in der Gruppe ausführen.
[Collection("Tempus")]
public class LastTests(TempusUmgebung umgebung, ITestOutputHelper ausgabe)
{
    [SkippableFact]
    public async Task TF_LA_01_Wettlauf_20GleicheBuchungenGleichzeitig_GenauEineWirdGespeichert()
    {
        Skip.IfNot(Einstellungen.LasttestAktiv, "Lasttest nicht aktiviert (TEMPUS_RUN_LOAD=1).");
        const string tag = "2026-11-22"; // Sonntag
        using var client = await umgebung.AlsAsync(Rolle.Wettlauf);
        await client.TagLeerenAsync(tag);
        var projekt = await client.ProjektIdAsync(Konten.Kundenportal);

        // 20 Anfragen gleichzeitig, alle mit überschneidendem Zeitraum (z. B. Doppelklick, zwei Tabs)
        var antworten = await Task.WhenAll(Enumerable.Range(0, 20).Select(i => client.BuchenAsync(tag, "08:00", "12:00", 0, projekt, $"Wettlauf {i}")));

        var erfolge = antworten.Count(a => a.StatusCode == HttpStatusCode.NoContent);
        var gespeichert = TempusClient.Buchungen(await client.StateAsync("2026-11"), tag).Count();
        ausgabe.WriteLine($"Erfolgreich: {erfolge}, abgelehnt: {antworten.Length - erfolge}, gespeichert: {gespeichert}");
        await client.TagLeerenAsync(tag);
        Assert.Equal(1, erfolge);
        Assert.Equal(1, gespeichert);
    }

    [SkippableFact]
    public async Task TF_LA_02_Morgenspitze_50PersonenGleichzeitig_OhneFehlerUndSchnellGenug()
    {
        Skip.IfNot(Einstellungen.LasttestAktiv, "Lasttest nicht aktiviert (TEMPUS_RUN_LOAD=1).");
        const string tag = "2026-11-14"; // Samstag
        var login = new List<long>(); var journal = new List<long>(); var buchen = new List<long>();
        var fehler = new List<string>();
        int projekt;
        using (var nora = await umgebung.AlsAsync(Rolle.Mitarbeit)) projekt = await nora.ProjektIdAsync(Konten.Kundenportal);

        async Task<T> Messen<T>(List<long> liste, Func<Task<T>> aktion)
        {
            var uhr = Stopwatch.StartNew();
            var ergebnis = await aktion();
            lock (liste) liste.Add(uhr.ElapsedMilliseconds);
            return ergebnis;
        }

        // Jede Person: anmelden, Journal laden, 30 min buchen, Journal neu laden, Buchung wieder löschen
        async Task Ablauf(string person)
        {
            try
            {
                var client = await Messen(login, () => umgebung.AlsAsync(person, Konten.Passwort));
                using (client)
                {
                    await Messen(journal, () => client.StateAsync("2026-11"));
                    var antwort = await Messen(buchen, () => client.BuchenAsync(tag, "08:00", "08:30", 0, projekt, "Morgenspitze"));
                    if (antwort.StatusCode != HttpStatusCode.NoContent)
                    {
                        var meldung = await TempusClient.Fehler(antwort);
                        lock (fehler) fehler.Add($"{person}: {(int)antwort.StatusCode} {meldung}");
                        return;
                    }
                    var state = await Messen(journal, () => client.StateAsync("2026-11"));
                    var eigene = TempusClient.Buchungen(state, tag).First(e => e.GetProperty("note").GetString() == "Morgenspitze");
                    await client.DeleteAsync($"api/entries/{eigene.GetProperty("id").GetInt32()}");
                }
            }
            catch (Exception ex) { lock (fehler) fehler.Add($"{person}: {ex.Message}"); }
        }

        var gesamt = Stopwatch.StartNew();
        await Task.WhenAll(Konten.AlleLogins.Select(Ablauf));
        gesamt.Stop();

        ausgabe.WriteLine($"Personen: {Konten.AlleLogins.Count}, Gesamtdauer: {gesamt.ElapsedMilliseconds} ms, Fehler: {fehler.Count}");
        Ausgeben("Anmeldung", login); Ausgeben("Journal laden", journal); Ausgeben("Buchung speichern", buchen);
        foreach (var f in fehler) ausgabe.WriteLine("  " + f);

        Assert.Empty(fehler);
        Assert.True(P95(login) <= 2000, $"Anmeldung p95 {P95(login)} ms > 2000 ms");
        Assert.True(P95(journal) <= 1000, $"Journal p95 {P95(journal)} ms > 1000 ms");
        Assert.True(P95(buchen) <= 1000, $"Buchen p95 {P95(buchen)} ms > 1000 ms");
    }

    static long P95(List<long> werte) => Perzentil(werte, 0.95);

    static long Perzentil(List<long> werte, double p)
    {
        if (werte.Count == 0) return 0;
        var sortiert = werte.OrderBy(x => x).ToList();
        return sortiert[(int)Math.Ceiling(p * sortiert.Count) - 1];
    }

    void Ausgeben(string name, List<long> werte)
        => ausgabe.WriteLine($"  {name,-18} n={werte.Count,3}  p50={Perzentil(werte, 0.5),5} ms  p95={P95(werte),5} ms  max={(werte.Count > 0 ? werte.Max() : 0),5} ms");
}
