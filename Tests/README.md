# Tempus – automatisierte Tests (Gruppe g04)

M450 / M306 · Dmytro Yatsenko, Jamiro Specht, Fabian Schmitt

Zwei Testprojekte (xUnit, .NET 10):

| Projekt | Was wird getestet | Braucht Server? |
|---|---|---|
| `Tempus.Core.Tests` | Komponententests: Nettozeit, Zeit-/Datumsformat, Tagesberechnung bei Abwesenheiten, Lohnberechnung inkl. Rundung (Grenzwerte, Äquivalenzklassen, Entscheidungstabelle) | nein |
| `Tempus.Api.Tests` | Schnittstellentests über HTTP: Zeiterfassung inkl. Stempeluhr, Abrechnung, Monatsabschluss, Rollenrechte, Fehleingaben, gleichzeitige Nutzung | ja (lokal oder Testserver) |

Die Testfall-IDs in den Methodennamen (z. B. `TF_AB_03`) sind dieselben wie im Testkonzept ([Endabgabe](../Abgabe/M450_Endabgabe_INA3b_Gruppe4.pdf), Kap. 3) und in `02_Testfaelle.md`. Massgebend ist `02_Testfaelle.md`.

## Voraussetzungen

- .NET SDK 10
- Die Testprojekte liegen im Tempus-Repo unter `Tests/` und sind in `Tempus.sln` eingetragen. Alle Befehle im Hauptordner des Repos ausführen.

## 1. Lokal ausführen (Standard)

```bash
dotnet build
```

```bash
dotnet test
```

Ohne weitere Einstellungen kopiert der Test `Demodaten/tempus.sqlite3` in einen temporären Ordner und startet Tempus darauf auf einem freien Port. Jeder Lauf beginnt also mit denselben Daten, und die Demodaten selbst werden nie verändert.

Lasttests (50 Konten gleichzeitig und ein Wettlauf mit 20 gleichen Buchungen) laufen nur, wenn man sie ausdrücklich einschaltet:

```bash
TEMPUS_RUN_LOAD=1 dotnet test --filter "FullyQualifiedName~LastTests" --logger "console;verbosity=detailed"
```

## 2. Gegen den Testserver ausführen

Im Hauptordner des Repos die Datei `.env.example` nach `.env.local` kopieren und die Zugangsdaten aus der Teams-Datei eintragen. **`.env.local` wird nicht eingecheckt und nicht weitergegeben** (`.env.*` steht in der `.gitignore` des Repos).

```
TEMPUS_BASE_URL=https://g04.ina3b.gbssg.ch
TEMPUS_BASIC_USER=...
TEMPUS_BASIC_PASSWORD=...
TEMPUS_APP_PASSWORD=...
```

Danach wie oben `dotnet test`. Die Tests verwenden auf dem Server diese Konten:

| Zweck | Konto |
|---|---|
| Zeiterfassung | nora.keller |
| fremde Person (Rechte) | luca.meier |
| Korrektur Projektbericht | tim.albrecht |
| Fehleingaben | jan.widmer |
| Wettlauf | florian.baer |
| Projektleitung | samira.frei |
| Entwicklungsleitung | jonas.baumann |
| HR | elena.rossi |
| Administration | andrea.schmid |

Für Stempeluhr, Abrechnung, Anmeldesperre und Monatsabschluss legt die Administration pro Lauf eigene Testpersonen an (`g04.uhr.<Lauf-ID>`, `g04.teilzeit.…`, `g04.absenz.…`, `g04.sperre.…`, `g04.abschluss.…` usw., insgesamt 18 pro Lauf), damit Soll und Saldo von Hand berechnet werden können und Abschlüsse oder Sperren keine echten Konten treffen. Konten lassen sich in Tempus nicht löschen; die Testpersonen bleiben deshalb auf dem Server.

Die Tests räumen ihre Buchungen selbst wieder auf. Mit bestehenden Konten verwenden sie nur Wochenendtage im November 2026 (14., 15., 21., 22., 28., 29.11.), damit die bekannten Baselines (z. B. nora.keller November 152:10 / −14:20) nicht verändert werden. Ausnahme: TF_RR_10 speichert als Fehlernachweis einen Lohnblatt-Entwurf für elena.rossi im November. TF_RR_11 (Projekt anlegen) läuft nur lokal, weil sich Projekte nicht löschen lassen.

Die Tests nicht um Mitternacht starten: TF_ZE_06/07 arbeiten mit der Stempeluhr und der aktuellen Uhrzeit (TF_ZE_07 wartet gut eine Minute).

Lasttest auf dem Server nur nach Absprache in der Gruppe (alle 50 Konten werden gleichzeitig angemeldet).

## Erwartete Ergebnisse

Stand 12.12.2026, lokal mit Tempus 1.1.0 (009b57c):

- `Tempus.Core.Tests`: 59 bestanden
- `Tempus.Api.Tests`: 57 bestanden, 3 fehlgeschlagen, 2 übersprungen (Last)
- mit `TEMPUS_RUN_LOAD=1`: 59 bestanden, 3 fehlgeschlagen

Die 3 fehlschlagenden Tests sind **absichtlich** so geschrieben, dass sie das erwartete Verhalten prüfen. Sie weisen gefundene Fehler nach:

| Test | Fehler | Kurzbeschreibung |
|---|---|---|
| `TF_ZE_05_VeralteteBearbeitung_…` | SI-3 | Veraltete Bearbeitung überschreibt eine andere Buchung (gelöschte ID wird neu vergeben) |
| `TF_RR_10_HR_EigenesLohnblattBearbeiten_Wird403` | SI-1 | HR kann das eigene Lohnblatt bearbeiten |
| `TF_FE_06_Buchung_NegativePause_MeldungNenntUrsache` | ZE-4 | Negative Pause → irreführende Meldung «Pause muss kürzer …» |

## Ergebnisse als Nachweis speichern

```bash
dotnet test --logger "trx;LogFileName=ergebnis.trx" --results-directory Tests/Ergebnisse
```

Die `.trx`-Datei kann in Visual Studio / Rider geöffnet werden und kommt mit Datum in den Ordner `Ergebnisse` des Abgabeordners.
