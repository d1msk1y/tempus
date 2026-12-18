# Abgabe Gruppe 4: Softwaretest Tempus

M450 Softwaretest und M306 Kleinprojekte abwickeln · Klasse INA3b · GBS St. Gallen

| | |
|---|---|
| Team | Dmytro Yatsenko (Projektleitung), Jamiro Specht (Tester), Fabian Schmitt (Tester) |
| Projekt | P306-2026-QA, Softwaretest Zeiterfassungssystem Tempus |
| Getestete Version | Tempus 1.1.0, Quellstand 009b57c |
| Stand | 18.12.2026 |

**Einstieg:** Alles Wichtige steht in der [Endabgabe (PDF)](Abgabe/M450_Endabgabe_INA3b_Gruppe4.pdf). Kapitel 1 fasst die Ergebnisse auf einer Seite zusammen.

**Ergebnis:** 53 Testfälle ausgeführt, 4 Fehler gefunden. Empfehlung: Einführung erst nach Korrektur von SI-3, SI-1 und LA-1.

## Dokumente

| Datei | Inhalt |
|---|---|
| [M450_Endabgabe_INA3b_Gruppe4.pdf](Abgabe/M450_Endabgabe_INA3b_Gruppe4.pdf) | Projektplanung, Testkonzept, Testfälle, Testprotokolle, Fehlerberichte, Abschlussbericht mit Freigabeempfehlung |
| [M450_Praesentation_INA3b_Gruppe4.pdf](Abgabe/M450_Praesentation_INA3b_Gruppe4.pdf) | Folien für die Präsentation vom 08.01.2027 |
| [Testnachweise_Testserver_INA3b_Gruppe4.pdf](Abgabe/Testnachweise_Testserver_INA3b_Gruppe4.pdf) | Lasttest und Gerätetest auf dem Testserver vom 18.12.2026, mit 8 Screenshots |
| [Fehlerberichte.pdf](Abgabe/Fehlerberichte.pdf) | Fehler SI-3, SI-1 und ZE-4 mit Ursache und Screenshots. Der später gefundene Fehler LA-1 steht in der Endabgabe, Kap. 7.3 |

## Tests

| Was | Wo |
|---|---|
| Testfallliste mit allen 53 Testfällen | [Tests/02_Testfaelle.md](Tests/02_Testfaelle.md) |
| Komponententests (Zeit und Lohn) | [Tests/Tempus.Core.Tests](Tests/Tempus.Core.Tests) |
| Schnittstellentests (Erfassung, Abrechnung, Rechte, Last) | [Tests/Tempus.Api.Tests](Tests/Tempus.Api.Tests) |
| Anleitung zum Ausführen | [Tests/README.md](Tests/README.md) |

3 Tests schlagen lokal absichtlich fehl: Sie weisen die Fehler SI-3, SI-1 und ZE-4 nach.

## Testläufe

| Lauf | Datum | Umgebung | Ergebnis | Nachweis |
|---|---|---|---|---|
| L1 | 08.12.2026 | lokal | 100 bestanden, 3 fehlgeschlagen | Endabgabe, Kap. 6 |
| L2 | 12.12.2026 | lokal | 118 bestanden, 3 fehlgeschlagen | [lokal-lauf-1.trx](Tests/Ergebnisse/lokal-lauf-1.trx) (Schnittstellentests ohne Last), Rest in [Tests/README.md](Tests/README.md) |
| L3 | 16.12.2026 | Testserver | 54 bestanden, 4 fehlgeschlagen, 4 übersprungen | [server-lauf-1.trx](Tests/Ergebnisse/server-lauf-1.trx) |
| L4 | 16.12.2026 | Testserver, Retest Zeiterfassung | 7 bestanden, 1 übersprungen | [server-lauf-2-zeiterfassung.trx](Tests/Ergebnisse/server-lauf-2-zeiterfassung.trx) |
| L5 | 18.12.2026 | Testserver, Lasttest | 1 bestanden, 1 fehlgeschlagen (LA-1) | [server-lauf-3-last.trx](Tests/Ergebnisse/server-lauf-3-last.trx) |
| L6 | 18.12.2026 | lokal, alle automatischen Tests | 118 bestanden, 3 fehlgeschlagen | [lokal-lauf-2-rechenkern.trx](Tests/Ergebnisse/lokal-lauf-2-rechenkern.trx), [lokal-lauf-2-schnittstelle.trx](Tests/Ergebnisse/lokal-lauf-2-schnittstelle.trx) |
| M1 | 18.12.2026 | Testserver, manuell auf PC, Laptop und simuliertem Smartphone | bestanden mit Einschränkungen | [Testnachweise (PDF)](Abgabe/Testnachweise_Testserver_INA3b_Gruppe4.pdf) |

## Wo steht was in der Endabgabe?

| Kriterium | Kapitel |
|---|---|
| Projektplanung, Termine, Aufwand | 2 |
| Risiken und Prioritäten | 3.2 |
| Testziele | 3.3 |
| Testmethoden | 3.5 |
| Zeiterfassung | 4.4, 4.10, 6.3 |
| Abrechnung | 4.5 |
| Rollenrechte | 4.2, 4.3, 4.6 |
| Fehleingaben | 4.7 |
| Gleichzeitige Nutzung | 3.6, 4.8, 6.4, 7.3 |
| Wiederholbarkeit | 3.7, 4, 5 |
| Ergebnisnachweis | 6, 7, 9 |
| Quellen und KI-Deklaration | 11 |

## Aufbau des Repositorys

```text
ABGABE_Gruppe4.md      diese Übersicht
Abgabe/                Dokumente als PDF
Tests/                 Testfallliste, Testcode, Anleitung
  Ergebnisse/          Testausgaben der Läufe (.trx)
  Tempus.Core.Tests/   Komponententests
  Tempus.Api.Tests/    Schnittstellentests
Tempus.Core/           getestete Anwendung
Tempus.Web/            getestete Anwendung
Demodaten/             Ausgangsdaten für die lokalen Testläufe
```

Von Gruppe 4 stammen diese Übersicht, die Ordner `Abgabe/` und `Tests/`, die Datei `.env.example`, die Einträge der Testprojekte in `Tempus.sln` und der Hinweis oben im `README.md`. Die Anwendung Tempus selbst kommt aus [gbssg-russo/tempus](https://github.com/gbssg-russo/tempus) und ist unverändert.
