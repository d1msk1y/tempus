# 02 Testfälle – Softwaretest Tempus

Gruppe g04 · INA3b · Dmytro Yatsenko, Jamiro Specht, Fabian Schmitt
Version 1.0 · Stand 11.12.2026 · verfasst von Jamiro Specht · geprüft von Dmytro Yatsenko

- Getestete Version: Tempus 1.1.0 (Quellstand 009b57c)
- Testcode: github.com/d1msk1y/tempus, Ordner `Tests/`
- Grundlage: Pflichtenheft Tempus 1.1.0 (F01–F23, Q01–Q08), Testkonzept v1.0 (Risiken R1–R7, Testziele TZ1–TZ10)
- **Dieses Dokument ist massgebend.** Weicht der Testcode davon ab, wird der Code angepasst, nicht das Dokument.

## Übersicht

53 Testfälle: 52 automatisiert (45 Schnittstellentests, 7 Gruppen Komponententests), 1 manuell.

Die Priorität richtet sich nach dem höchsten Risiko des Testfalls (Testkonzept Kap. 2): R1–R3 = Prio 1, R4–R6 = Prio 2, R7 = Prio 3.

| ID | Titel | Testziel | Prio | Umsetzung | Hinweis |
|---|---|---|---|---|---|
| TF_ZE_01 | Gültige Buchung erfassen | TZ1 | 1 | automatisiert | |
| TF_ZE_02 | Buchung nach Neuanmeldung vorhanden | TZ2 | 1 | automatisiert | |
| TF_ZE_03 | Buchung korrigieren | TZ1 | 1 | automatisiert | |
| TF_ZE_04 | Buchung löschen | TZ1 | 1 | automatisiert | |
| TF_ZE_05 | Veraltete Bearbeitung nach dem Löschen | TZ1 | 1 | automatisiert | **schlägt fehl: SI-3** |
| TF_ZE_06 | Stempeluhr starten und verwerfen | TZ1 | 1 | automatisiert | |
| TF_ZE_07 | Stempeluhr stoppen | TZ1 | 1 | automatisiert | dauert gut 1 Minute |
| TF_ZE_08 | Nachtschicht als Tagesbuchungen | TZ1 | 1 | automatisiert | |
| TF_AB_01 | Korrektur verschiebt Projektstunden | TZ3 | 1 | automatisiert | |
| TF_AB_02 | Saldo bei Teilzeit mit Pensumwechsel | TZ4 | 1 | automatisiert | |
| TF_AB_03 | Monatsabrechnung mit Abwesenheiten | TZ5 | 1 | automatisiert | |
| TF_AB_04 | Lohnblatt nach Abnahmebeispiel F21 | TZ5 | 1 | automatisiert | |
| TF_AB_05 | Keine Bewilligung bei Arbeitsbuchung | TZ5 | 1 | automatisiert | |
| TF_AB_06 | Keine Buchung an bewilligtem Abwesenheitstag | TZ5 | 1 | automatisiert | |
| TF_RR_01 | Mitarbeit liest fremdes Journal | TZ6 | 1 | automatisiert | |
| TF_RR_02 | Mitarbeit ändert oder löscht fremde Buchung | TZ6 | 1 | automatisiert | |
| TF_RR_03 | Mitarbeit öffnet Auswertungen | TZ6 | 1 | automatisiert | 3 Datenzeilen |
| TF_RR_04 | Mitarbeit schliesst fremden Monat ab | TZ6 | 1 | automatisiert | |
| TF_RR_05 | Projektleitung sieht nur eigenes Projekt | TZ6 | 1 | automatisiert | |
| TF_RR_06 | Entwicklungsleitung sieht alle Projekte | TZ6 | 1 | automatisiert | |
| TF_RR_07 | Leitung öffnet HR-Stundenliste | TZ6 | 1 | automatisiert | 2 Datenzeilen |
| TF_RR_08 | HR öffnet Projektbericht und legt Konto an | TZ6 | 1 | automatisiert | |
| TF_RR_09 | HR bewilligt eigenen Antrag | TZ6 | 1 | automatisiert | |
| TF_RR_10 | HR bearbeitet eigenes Lohnblatt | TZ6 | 1 | automatisiert | **schlägt fehl: SI-1** |
| TF_RR_11 | Projekt anlegen | TZ6 | 1 | automatisiert | nur lokal |
| TF_FE_01 | Ungültige Buchungsdaten | TZ7, TZ2 | 2 | automatisiert | 14 Datenzeilen |
| TF_FE_02 | Notiz mit 301 und 300 Zeichen | TZ7, TZ2 | 2 | automatisiert | |
| TF_FE_03 | Unbekanntes Projekt | TZ7, TZ2 | 2 | automatisiert | |
| TF_FE_04 | Direkt anschliessende Buchung | TZ7 | 2 | automatisiert | |
| TF_FE_05 | Fehlerhafte Anfrage (Text statt Zahl) | TZ7, TZ2 | 2 | automatisiert | |
| TF_FE_06 | Negative Pause | TZ7, TZ2 | 2 | automatisiert | **schlägt fehl: ZE-4** |
| TF_FE_07 | Falsches Passwort | TZ7 | 2 | automatisiert | |
| TF_FE_08 | Anmeldesperre nach 10 Fehlversuchen | TZ7 | 2 | automatisiert | |
| TF_LA_01 | 20 gleiche Buchungen gleichzeitig | TZ8 | 2 | automatisiert | nur mit `TEMPUS_RUN_LOAD=1` |
| TF_LA_02 | Morgenspitze mit 50 Personen | TZ8 | 2 | automatisiert | nur mit `TEMPUS_RUN_LOAD=1` |
| TF_MA_01 | Abgeschlossener Monat: erfassen, ändern, löschen | TZ9 | 2 | automatisiert | |
| TF_MA_02 | Buchung in abgeschlossenen Monat verschieben | TZ9 | 2 | automatisiert | |
| TF_MA_03 | Abwesenheit im abgeschlossenen Monat beantragen | TZ9 | 2 | automatisiert | |
| TF_MA_04 | Monat wieder öffnen | TZ9 | 2 | automatisiert | |
| TF_MA_05 | Definitives Lohnblatt und Abschluss | TZ9 | 2 | automatisiert | |
| TF_MA_06 | Abschliessen mit offenem Antrag | TZ9 | 2 | automatisiert | |
| TF_MA_07 | Laufenden Monat abschliessen | TZ9 | 2 | automatisiert | |
| TF_MA_08 | Eigenen Monat abschliessen | TZ9, TZ6 | 1 | automatisiert | 2 Datenzeilen |
| TF_MA_09 | Reihenfolge beim Abschliessen und Öffnen | TZ9 | 2 | automatisiert | |
| TF_MA_10 | Änderungsprotokoll | TZ9 | 2 | automatisiert | |
| TF_MO_01 | Büro, Homeoffice, unterwegs | TZ10 | 3 | manuell | |
| TF_KO_01 | Nettozeit | TZ1, TZ7 | 1 | automatisiert | Komponententest |
| TF_KO_02 | Zeitformat | TZ7 | 2 | automatisiert | Komponententest |
| TF_KO_03 | Datum und Wochentag | TZ7 | 2 | automatisiert | Komponententest |
| TF_KO_04 | Tagesberechnung bei Abwesenheiten | TZ4, TZ5 | 1 | automatisiert | Komponententest |
| TF_KO_05 | Lohnblatt-Beispiele | TZ5 | 1 | automatisiert | Komponententest |
| TF_KO_06 | Rundung | TZ5 | 1 | automatisiert | Komponententest |
| TF_KO_07 | Ungültige Beträge | TZ5, TZ7 | 1 | automatisiert | Komponententest |

## Allgemeines

**Konten.** Angegeben sind die Logins auf dem Testserver. Die Passwörter stehen in der Teams-Datei der Gruppe bzw. in `.env.local` und nicht in diesem Dokument. Lokal mit den Demodaten gelten andere Logins (Zuordnung in `Tests/Tempus.Api.Tests/Infrastruktur/Konten.cs`). Alle bestehenden Testkonten sind seit dem 01.10.2026 angestellt.

| Konto | Rolle | verwendet in |
|---|---|---|
| nora.keller | Mitarbeit (100 %) | TF_ZE_01–05, TF_RR_01–04, TF_MA_08, TF_MO_01 |
| luca.meier | Mitarbeit (60 %), Ziel für verbotene Zugriffe | TF_RR_01, TF_RR_02, TF_RR_04 |
| tim.albrecht | Mitarbeit | TF_AB_01 |
| jan.widmer | Mitarbeit | TF_FE_01–07 |
| florian.baer | Mitarbeit | TF_LA_01 |
| samira.frei | Projektleitung (Kundenportal) | TF_RR_05, TF_RR_07, TF_LA_02 |
| jonas.baumann | Entwicklungsleitung | TF_AB_01, TF_RR_06, TF_RR_07 |
| elena.rossi | HR | TF_AB_03–06, TF_RR_08–11, TF_MA_01–10, TF_LA_02 |
| andrea.schmid | Administration | legt alle Testpersonen g04.… an, TF_RR_01, TF_RR_04 (Personen-ID), TF_RR_11 |
| g04.‹Kurzname›.‹Lauf-ID› | Mitarbeit, pro Lauf neu angelegt | Kurznamen: uhr, stempel, nacht (TF_ZE_06–08) · teilzeit, absenz, lohn, konflikt, ferientag (TF_AB_02–06) · sperre (TF_FE_08) · abschluss, verschieben, abschlussantrag, oeffnen, definitiv, offenerantrag, laufend, reihenfolge, protokoll (TF_MA_01–07, 09, 10) |
| alle 50 Konten | alle Rollen | TF_LA_02 |

**Testtage.** Die Schnittstellentests mit bestehenden Konten buchen nur an Wochenendtagen im November 2026 (14., 15., 21., 22., 28., 29.11.). So bleiben die Ausgangswerte unverändert (nora.keller November: Arbeit 152:10 h, Soll 168:00 h, Saldo −14:20 h). Jeder Test löscht zu Beginn die eigenen Buchungen des Testtags, damit er immer gleich startet. Die meisten räumen am Schluss auf; bei TF_FE kann die Referenzbuchung von jan.widmer am 21.11. stehen bleiben. Die neu angelegten Testpersonen g04.… buchen auch an Werktagen und bei der Stempeluhr am Testdatum, weil sie nur in ihrem eigenen Test vorkommen.

**Ausgangszustand.** Lokal startet jeder Lauf mit einer frischen Kopie von `Demodaten/tempus.sqlite3`. Auf dem Server entfernen die Tests ihre Buchungen wieder. Die Testpersonen g04.… bleiben bestehen, weil Tempus keine Konten löschen kann; bei TF_MA_01–03 bleibt ihr November abgeschlossen. TF_RR_10 hinterlässt einen Lohnblatt-Entwurf von elena.rossi (November), TF_MA_05 einen wieder geöffneten Lohnblatt-Entwurf der Testperson. Oktober und November 2026 von nora.keller und elena.rossi sind offen und werden von keinem Test abgeschlossen.

**Schreibweise.** Zeiten in h:mm, in Klammern die Minuten, wie Tempus sie speichert. Antworten der Schnittstelle: 204 = gespeichert, 400 = Eingabe abgelehnt, 401 = Anmeldung abgelehnt, 403 = Zugriff verweigert, 429 = zu viele Anmeldeversuche. IDs werden überall mit Unterstrichen geschrieben (TF_AB_01), weil C#-Methodennamen keine Bindestriche erlauben.

**Ausführung.** Befehle und Einstellungen in `Tests/README.md`. Die Tests nicht um Mitternacht starten (TF_ZE_06/07 arbeiten mit der aktuellen Uhrzeit).

## Rechtematrix (Soll)

✓ = erlaubt · ✗ = verweigert · – = nicht getestet. Test-IDs ohne «TF_».

| Aktion | Mitarbeit | Projektleitung | Entwicklungsleitung | HR | Administration |
|---|---|---|---|---|---|
| Fremdes Journal lesen | ✗ RR_01 | – | – | ✓ MA_10 | – |
| Fremde Buchung ändern oder löschen | ✗ RR_02 | – | – | – | – |
| Projektbericht lesen | ✗ RR_03 | ✓ nur eigene Projekte RR_05 | ✓ alle Projekte RR_06, AB_01 | ✗ RR_08 | – |
| HR-Stundenliste lesen | ✗ RR_03 | ✗ RR_07 | ✗ RR_07 | ✓ AB_03, LA_02 | – |
| Fremdes Lohnblatt lesen oder speichern | ✗ RR_03 | – | – | ✓ AB_03, AB_04, MA_05 | – |
| Eigenes Lohnblatt speichern | – | – | – | ✗ RR_10 (Annahme O-03) | – |
| Fremden Monat abschliessen | ✗ RR_04 | – | – | ✓ MA_01–06, MA_09 | – |
| Eigenen Monat abschliessen | ✗ MA_08 | – | – | ✗ MA_08 | – |
| Fremden Monat wieder öffnen | – | – | – | ✓ MA_04, MA_05, MA_09 | – |
| Konto anlegen | – | – | – | ✗ RR_08 | ✓ alle Testpersonen |
| Projekt anlegen | – | – | – | ✗ RR_11 | ✓ RR_11 |
| Wochenplan ändern | – | – | – | – | ✓ AB_02 |
| Fremden Antrag bewilligen | – | – | – | ✓ AB_03, AB_04, AB_06 | – |
| Eigenen Antrag bewilligen | – | – | – | ✗ RR_09 | – |

## Zeiterfassung (TZ1, TZ2)

### TF_ZE_01 – Gültige Buchung erfassen

| | |
|---|---|
| Bezug | R3 · TZ1 · F01, F06, F08 |
| Rolle / Konto | nora.keller (Mitarbeit) |
| Ausgangsdaten | Testtag So 29.11.2026 (planfrei, ohne Buchungen), Projekt Kundenportal |
| Prüfschritte | 1. Als nora.keller anmelden.<br>2. Buchungen vom 29.11.2026 löschen, falls vorhanden.<br>3. Buchung erfassen: 29.11.2026, 08:00–12:30, Pause 30 min, Kundenportal, Notiz «TF-ZE-01».<br>4. Journal November öffnen. |
| Soll | Buchung gespeichert (204). Am 29.11. genau eine Buchung: 08:00–12:30, Pause 30 min, Kundenportal. Tageszeile: Arbeit 4:00 h (240), Tageswert +4:00 h (Arbeit an planfreiem Tag erhöht den Saldo).<br>Handrechnung: 12:30 − 08:00 − 0:30 Pause = 4:00 h. Projektsumme: siehe TF_AB_01. |
| Umsetzung | automatisiert: `ZeiterfassungTests.TF_ZE_01_Erfassen_GueltigeBuchung_WirdMitNettozeitGespeichert` |

### TF_ZE_02 – Buchung nach Neuanmeldung vorhanden

| | |
|---|---|
| Bezug | R3 · TZ2 · F01, F23, Q06 |
| Rolle / Konto | nora.keller (Mitarbeit) |
| Ausgangsdaten | So 29.11.2026 ohne Buchungen, Projekt Betrieb & Support |
| Prüfschritte | 1. Als nora.keller anmelden, Buchungen vom 29.11. löschen.<br>2. Buchung erfassen: 29.11.2026, 13:00–14:15, ohne Pause, Betrieb & Support, Notiz «TF-ZE-02».<br>3. Sitzung beenden und als nora.keller neu anmelden (neue Sitzung).<br>4. Journal November öffnen. |
| Soll | Am 29.11. genau eine Buchung mit Notiz «TF-ZE-02» und Dauer 1:15 h (75). Dass eine Fehleingabe gespeicherte Daten nicht verändert, prüfen TF_FE_01–03, 05 und 06 (Vergleich vorher/nachher). |
| Umsetzung | automatisiert: `ZeiterfassungTests.TF_ZE_02_Erfassen_Buchung_IstNachNeuanmeldungNochVorhanden` |

### TF_ZE_03 – Buchung korrigieren

| | |
|---|---|
| Bezug | R3 · TZ1 · F01 |
| Rolle / Konto | nora.keller (Mitarbeit) |
| Ausgangsdaten | So 29.11.2026 ohne Buchungen, Projekte Kundenportal und Betrieb & Support |
| Prüfschritte | 1. Als nora.keller anmelden, Buchungen vom 29.11. löschen.<br>2. Buchung erfassen: 29.11.2026, 08:00–12:00, ohne Pause, Kundenportal.<br>3. Diese Buchung ändern: 09:00–11:30, Pause 15 min, Betrieb & Support, Notiz «korrigiert».<br>4. Journal November öffnen. |
| Soll | Änderung gespeichert (204). Am 29.11. genau eine Buchung, dieselbe wie vorher (gleiche ID), mit 09:00–11:30, Pause 15 min, Betrieb & Support. |
| Umsetzung | automatisiert: `ZeiterfassungTests.TF_ZE_03_Korrigieren_Buchung_UebernimmtNeueWerte` |

### TF_ZE_04 – Buchung löschen

| | |
|---|---|
| Bezug | R3 · TZ1 · F01 |
| Rolle / Konto | nora.keller (Mitarbeit) |
| Ausgangsdaten | So 29.11.2026 ohne Buchungen, Projekt Kundenportal |
| Prüfschritte | 1. Als nora.keller anmelden, Buchungen vom 29.11. löschen.<br>2. Buchung erfassen: 29.11.2026, 08:00–09:00, ohne Pause, Kundenportal.<br>3. Buchung löschen.<br>4. Journal November öffnen.<br>5. Dieselbe Buchung (gleiche ID) über die Schnittstelle noch einmal löschen. |
| Soll | Löschen erfolgreich (204), am 29.11. keine Buchung mehr. Das zweite Löschen wird abgelehnt (400) mit «Buchung nicht gefunden.» |
| Umsetzung | automatisiert: `ZeiterfassungTests.TF_ZE_04_Loeschen_Buchung_IstDanachNichtMehrVorhanden` |

### TF_ZE_05 – Veraltete Bearbeitung nach dem Löschen (Fehler SI-3)

| | |
|---|---|
| Bezug | R3 · TZ1 · F01, Q06 |
| Rolle / Konto | nora.keller (Mitarbeit), zwei Browser-Tabs |
| Ausgangsdaten | So 29.11.2026 ohne Buchungen, Projekt Kundenportal |
| Prüfschritte | 1. Als nora.keller anmelden, Buchungen vom 29.11. löschen.<br>2. Buchung A erfassen: 08:00–09:00, Kundenportal, Notiz «Buchung A». In Tab 1 zum Bearbeiten öffnen.<br>3. In Tab 2 Buchung A löschen.<br>4. In Tab 2 Buchung B erfassen: 14:00–16:00, Kundenportal, Notiz «Buchung B».<br>5. In Tab 1 die alte Bearbeitung von A speichern: 08:00–09:30, Notiz «Buchung A geändert».<br>6. Journal November öffnen. |
| Soll | Speichern in Schritt 5 wird abgelehnt (400), weil Buchung A nicht mehr existiert. Buchung B bleibt unverändert (14:00–16:00, Notiz «Buchung B»). |
| Umsetzung | automatisiert: `ZeiterfassungTests.TF_ZE_05_VeralteteBearbeitung_NachLoeschen_UeberschreibtKeineAndereBuchung`. Vorbedingung: B erhält die ID der gelöschten Buchung A, sonst wird der Test übersprungen. |
| Hinweis | **Schlägt absichtlich fehl und weist Fehler SI-3 nach.** Ist (lokal, 08.12.2026): Buchung B wird überschrieben, weil Tempus die ID der gelöschten Buchung neu vergibt. |

### TF_ZE_06 – Stempeluhr starten und verwerfen

| | |
|---|---|
| Bezug | R3 · TZ1 · F04 |
| Rolle / Konto | andrea.schmid legt die Testperson an · g04.uhr.‹Lauf-ID› (Mitarbeit) |
| Ausgangsdaten | Neue Testperson: Eintritt Mo 02.11.2026, Anfangssaldo 0:00, Mo–Fr je 8:00 h. Keine laufende Uhr. Projekt Kundenportal. Start in den ersten 50 Sekunden einer Minute, damit Schritt 3 in derselben Minute liegt. |
| Prüfschritte | 1. Als Testperson die Stempeluhr starten: Kundenportal, Notiz «TF-ZE-06».<br>2. Die Uhr ein zweites Mal starten.<br>3. Die Uhr sofort stoppen (Pause 0, gleiche Minute).<br>4. Die Uhr verwerfen.<br>5. Die Uhr nochmals verwerfen.<br>6. Journal des aktuellen Monats öffnen. |
| Soll | 1. Gespeichert (204), Journal zeigt eine laufende Uhr mit Projekt Kundenportal und Startzeit = aktuelle Minute.<br>2. Abgelehnt (400) mit «Stempeluhr läuft bereits.»<br>3. Abgelehnt (400) mit «Mindestens eine volle Zeitminute abwarten oder die Uhr verwerfen.»<br>4. Gespeichert (204).<br>5. Abgelehnt (400) mit «Keine laufende Stempeluhr.»<br>6. Keine laufende Uhr und keine Buchung am Testdatum. |
| Umsetzung | automatisiert: `ZeiterfassungTests.TF_ZE_06_Stempeluhr_StartenUndVerwerfen_ErzeugtKeineBuchung` |

### TF_ZE_07 – Stempeluhr stoppen

| | |
|---|---|
| Bezug | R3 · TZ1 · F03, F04 |
| Rolle / Konto | andrea.schmid legt die Testperson an · g04.stempel.‹Lauf-ID› (Mitarbeit) |
| Ausgangsdaten | wie TF_ZE_06, Notiz «TF-ZE-07» |
| Prüfschritte | 1. Als Testperson die Stempeluhr starten: Kundenportal, Notiz «TF-ZE-07». Startminute notieren.<br>2. Warten, bis mindestens eine volle Minute vergangen ist (61 Sekunden).<br>3. Am Testdatum eine Buchung von 00:00 bis zur aktuellen Minute erfassen.<br>4. Die Uhr stoppen, Pause 0.<br>5. Journal des aktuellen Monats öffnen. |
| Soll | 3. Abgelehnt (400) mit «Dieser Zeitraum überschneidet sich mit der laufenden Stempeluhr.» (F03).<br>4. Gespeichert (204).<br>5. Keine laufende Uhr. Am Testdatum genau eine Buchung: Beginn = Startminute, Ende = Stoppminute (mindestens 1 min später), Pause 0, Kundenportal, Notiz «TF-ZE-07». |
| Umsetzung | automatisiert: `ZeiterfassungTests.TF_ZE_07_Stempeluhr_NachEinerMinuteStoppen_ErzeugtBuchungAbStartzeit` |

### TF_ZE_08 – Nachtschicht als Tagesbuchungen

| | |
|---|---|
| Bezug | R3 · TZ1 · F02, F05 |
| Rolle / Konto | andrea.schmid legt die Testperson an · g04.nacht.‹Lauf-ID› (Mitarbeit) |
| Ausgangsdaten | Neue Testperson: Eintritt Mo 02.11.2026, Anfangssaldo 0:00, Mo–Fr je 8:00 h. Projekt Kundenportal. |
| Prüfschritte | 1. Als Testperson eine Buchung über Mitternacht in einem Stück erfassen: Fr 06.11.2026, 22:00–06:00.<br>2. Die Nachtschicht als zwei Tagesbuchungen erfassen: Fr 06.11.2026, 22:00–24:00 und Sa 07.11.2026, 00:00–06:00.<br>3. Journal November öffnen. |
| Soll | 1. Abgelehnt (400) mit «Das Ende muss am selben Tag nach dem Beginn liegen.»<br>2. Beide gespeichert (204).<br>3. 06.11.: Arbeit 2:00 h (120). 07.11.: Arbeit 6:00 h (360), Tageswert +6:00 h (planfreier Samstag). |
| Hinweis | Das automatische Aufteilen beim Stoppen der Uhr über Mitternacht (F05, erster Satz) wird nicht getestet, weil es nur um Mitternacht reproduzierbar ist (Testkonzept Kap. 1). |
| Umsetzung | automatisiert: `ZeiterfassungTests.TF_ZE_08_Nachtschicht_WirdAlsZweiTagesbuchungenErfasst` |

## Abrechnung (TZ3, TZ4, TZ5)

### TF_AB_01 – Korrektur verschiebt Projektstunden

| | |
|---|---|
| Bezug | R1 · TZ3 · F01, F06, F12, F15 |
| Rolle / Konto | tim.albrecht (Mitarbeit) bucht · jonas.baumann (Entwicklungsleitung) liest den Projektbericht |
| Ausgangsdaten | Testtag Sa 28.11.2026 (planfrei) ohne Buchungen von tim.albrecht, Projekte Kundenportal und Betrieb & Support |
| Prüfschritte | 1. Als jonas.baumann Projektbericht November öffnen und die Minuten von Kundenportal, Betrieb & Support und die Gesamtsumme notieren. Als tim.albrecht die Arbeitszeit November notieren.<br>2. Als tim.albrecht Buchung erfassen: 28.11.2026, 08:00–12:30, Pause 30 min, Kundenportal, Notiz «TF-AB-01».<br>3. Projektbericht neu laden.<br>4. Buchung ändern: 08:00–11:00, ohne Pause, Betrieb & Support.<br>5. Projektbericht neu laden und Monatsauswertung November von tim.albrecht öffnen.<br>6. Buchung löschen (aufräumen). |
| Soll | Nach Schritt 3: Kundenportal = Ausgangswert + 4:00 h (240).<br>Nach Schritt 5: Kundenportal = Ausgangswert, Betrieb & Support = Ausgangswert + 3:00 h (180), Gesamtsumme = Ausgangswert + 3:00 h, Arbeitszeit tim.albrecht = Ausgangswert + 3:00 h. |
| Handrechnung | Erfassung: 12:30 − 08:00 − 0:30 = 4:00 h. Korrektur: 11:00 − 08:00 = 3:00 h. Die Korrektur nimmt die 4:00 h ganz aus Kundenportal heraus und bucht 3:00 h auf Betrieb & Support. |
| Umsetzung | automatisiert: `AbrechnungTests.TF_AB_01_Korrektur_VerschiebtStundenImProjektberichtUndSaldo` |

### TF_AB_02 – Saldo bei Teilzeit mit Pensumwechsel

| | |
|---|---|
| Bezug | R1 · TZ4 · F07, F08, F12, F22 |
| Rolle / Konto | andrea.schmid (Administration) legt die Testperson an und ändert den Wochenplan · g04.teilzeit.‹Lauf-ID› (Mitarbeit) bucht |
| Ausgangsdaten | Neue Testperson: Eintritt Mo 02.11.2026, Anfangssaldo 0:00, Wochenplan Mo–Fr je 4:00 h, Sa/So 0. Ab Mo 16.11.2026 neuer Wochenplan: Mo–Mi je 8:00 h, Do–So 0. Projekt Kundenportal. |
| Prüfschritte | 1. Als andrea.schmid die Testperson anlegen.<br>2. Wochenplan ab 16.11.2026 erfassen.<br>3. Als Testperson buchen: 02.11. 08:00–12:00 ohne Pause · 03.11. 08:00–13:30, Pause 30 min · Sa 07.11. 09:00–11:00 ohne Pause.<br>4. Monatsauswertung November öffnen. |
| Soll | Wochenplan gespeichert (204). Monatsauswertung: Vortrag 0:00 h, Soll 96:00 h (5760), Arbeit 11:00 h (660), Monatsdifferenz −85:00 h (−5100), Saldo −85:00 h (−5100). Tageswert Sa 07.11.: +2:00 h (120). Soll am Do 19.11.: 0:00 h. |
| Handrechnung | Soll 02.–13.11.: 10 Arbeitstage × 4:00 h = 40:00 h.<br>Soll ab 16.11. (Mo–Mi): 16., 17., 18., 23., 24., 25., 30.11. = 7 Tage × 8:00 h = 56:00 h.<br>Soll total 96:00 h. Arbeit 4:00 + 5:00 + 2:00 = 11:00 h.<br>Differenz 11:00 − 96:00 = −85:00 h. Saldo 0:00 − 85:00 = −85:00 h. |
| Umsetzung | automatisiert: `AbrechnungTests.TF_AB_02_Teilzeit_PensumwechselImMonat_BerechnetSollUndSaldoRichtig` |

### TF_AB_03 – Monatsabrechnung mit Abwesenheiten

| | |
|---|---|
| Bezug | R1 · TZ5 · F08, F09, F10, F11, F12, F18, F19, F20, F21 |
| Rolle / Konto | andrea.schmid legt die Testperson an · g04.absenz.‹Lauf-ID› (Mitarbeit) bucht und beantragt · elena.rossi (HR) bewilligt, öffnet die Stundenliste, speichert das Lohnblatt |
| Ausgangsdaten | Neue Testperson: Eintritt Mo 02.11.2026, Anfangssaldo +2:00 h, Wochenplan Mo–Fr je 8:00 h. Projekt Kundenportal. |
| Prüfschritte | 1. Als andrea.schmid die Testperson anlegen.<br>2. Als Testperson buchen: 02.11. 08:00–17:00, Pause 60 min · 03.11. 08:00–16:00, Pause 30 min.<br>3. Als Testperson beantragen, als elena.rossi bewilligen: Ferien 04.–05.11. · Krankheit 06.11. · Gleitzeitabbau 09.11. · Unbezahlter Urlaub 10.11.<br>4. Monatsauswertung November der Testperson öffnen.<br>5. Als elena.rossi Stundenliste November öffnen, Zeile der Testperson prüfen.<br>6. Als elena.rossi Lohnblatt November als Entwurf speichern: Arbeitgeber Muster AG, Stundenlohn CHF 30.00, Zulagen 100.00, Sozialbeiträge 85.20, übrige Abzüge 0.<br>7. Lohnblatt öffnen. |
| Soll | Monatsauswertung: Vortrag +2:00 h (120), Arbeit 15:30 h (930), Gutschrift 24:00 h (1440), Soll 160:00 h (9600), Differenz −120:30 h (−7230), Saldo −118:30 h (−7110).<br>Stundenliste: unbezahlt 8:00 h (480), Saldo −118:30 h (−7110).<br>Lohnblatt: gespeichert (204); 39:30 h (2370), Grundlohn CHF 1185.00, Brutto 1285.00, Netto 1199.80. |
| Handrechnung | Soll: 21 Arbeitstage ab 02.11. × 8:00 h = 168:00 h; unbezahlter Urlaub setzt den 10.11. auf 0 → 160:00 h.<br>Arbeit: (9:00 − 1:00) + (8:00 − 0:30) = 8:00 + 7:30 = 15:30 h.<br>Gutschrift: Ferien 2 × 8:00 + Krankheit 8:00 = 24:00 h; Gleitzeitabbau gibt keine Gutschrift (F11).<br>Differenz: 15:30 + 24:00 − 160:00 = −120:30 h. Saldo: +2:00 − 120:30 = −118:30 h.<br>Lohn: (15:30 + 24:00) = 39:30 h × CHF 30.00 = 1185.00; + 100.00 = 1285.00; − 85.20 = 1199.80. |
| Umsetzung | automatisiert: `AbrechnungTests.TF_AB_03_Abwesenheiten_ErgebenGutschriftSaldoUndLohn` |

### TF_AB_04 – Lohnblatt nach Abnahmebeispiel F21

| | |
|---|---|
| Bezug | R1 · TZ5 · F11, F19, F20, F21 |
| Rolle / Konto | andrea.schmid legt die Testperson an · g04.lohn.‹Lauf-ID› (Mitarbeit) · elena.rossi (HR) |
| Ausgangsdaten | Neue Testperson: Eintritt Mo 23.11.2026, Anfangssaldo 0:00, Wochenplan Mo 8:00 h, Di 0:30 h, übrige Tage 0. Projekt Kundenportal. |
| Prüfschritte | 1. Als andrea.schmid die Testperson anlegen.<br>2. Als Testperson buchen: 23.11. 08:00–16:00, Pause 30 min.<br>3. Ferien am 24.11. beantragen, als elena.rossi bewilligen.<br>4. Als elena.rossi Lohnblatt November speichern: Muster AG, Stundenlohn CHF 30.00, Zulagen 20.00, Sozialbeiträge 35.00.<br>5. Lohnblatt öffnen. |
| Soll | Lohnblatt gespeichert (204). 8:00 h (480), Grundlohn CHF 240.00, Brutto 260.00, Netto 225.00 (= Abnahmebeispiel F21). |
| Handrechnung | Arbeit 7:30 h + Ferien-Gutschrift 0:30 h (Tagesplan Di) = 8:00 h × CHF 30.00 = 240.00; + 20.00 = 260.00; − 35.00 = 225.00. |
| Umsetzung | automatisiert: `AbrechnungTests.TF_AB_04_AbnahmebeispielF21_Lohnblatt_Ergibt225Franken` |

### TF_AB_05 – Keine Bewilligung bei Arbeitsbuchung

| | |
|---|---|
| Bezug | R1 · TZ5 · F09, F10 |
| Rolle / Konto | andrea.schmid legt die Testperson an · g04.konflikt.‹Lauf-ID› (Mitarbeit) · elena.rossi (HR) |
| Ausgangsdaten | Neue Testperson: Eintritt Mo 02.11.2026, Anfangssaldo 0:00, Mo–Fr je 8:00 h. Buchung Do 12.11. 08:00–12:00, Kundenportal. |
| Prüfschritte | 1. Testperson anlegen und die Buchung am 12.11. erfassen.<br>2. Als Testperson Ferien 12.–13.11. beantragen.<br>3. Als elena.rossi den Antrag bewilligen.<br>4. Monatsauswertung November der Testperson öffnen. |
| Soll | Bewilligung abgelehnt (400) mit «Im Zeitraum bestehen Arbeitsbuchungen. Zuerst durch die betreffende Person klären lassen.» Gutschrift November 0:00 h. |
| Umsetzung | automatisiert: `AbrechnungTests.TF_AB_05_Abwesenheit_TagMitBuchung_WirdNichtBewilligt` |

### TF_AB_06 – Keine Buchung an bewilligtem Abwesenheitstag

| | |
|---|---|
| Bezug | R1 · TZ5 · F03, F10 |
| Rolle / Konto | andrea.schmid legt die Testperson an · g04.ferientag.‹Lauf-ID› (Mitarbeit) · elena.rossi (HR) |
| Ausgangsdaten | Neue Testperson: Eintritt Mo 02.11.2026, Anfangssaldo 0:00, Mo–Fr je 8:00 h. Projekt Kundenportal. |
| Prüfschritte | 1. Als Testperson Ferien am Do 12.11.2026 beantragen, als elena.rossi bewilligen.<br>2. Als Testperson Buchung erfassen: 12.11.2026, 08:00–12:00, Kundenportal.<br>3. Journal November öffnen. |
| Soll | Bewilligung gespeichert (204). Buchung abgelehnt (400) mit «Für diesen Tag ist eine ganztägige Abwesenheit bewilligt.» Am 12.11. keine Buchung, Gutschrift 8:00 h (480). |
| Umsetzung | automatisiert: `AbrechnungTests.TF_AB_06_Buchung_AnBewilligtemFerientag_WirdAbgelehnt` |

## Rollenrechte (TZ6)

Alle unzulässigen Zugriffe gehen direkt an die Schnittstelle, nicht nur über die Oberfläche (Q02: der Server prüft jeden Aufruf).

### TF_RR_01 – Mitarbeit liest fremdes Journal

| | |
|---|---|
| Bezug | R2 · TZ6 · F12, F17, Q02 |
| Rolle / Konto | nora.keller (Mitarbeit) · Ziel: luca.meier |
| Ausgangsdaten | Personen-ID von luca.meier (aus der Personenliste von andrea.schmid) |
| Prüfschritte | 1. Als nora.keller anmelden.<br>2. Journal November von luca.meier über die Schnittstelle abrufen (`api/state?month=2026-11&person=‹ID›`). |
| Soll | Zugriff verweigert (403). Damit ist auch das Änderungsprotokoll von luca.meier nicht sichtbar (F17: Einsicht folgt dem Journalrecht). |
| Umsetzung | automatisiert: `RollenTests.TF_RR_01_Mitarbeit_FremdesJournalLesen_Wird403` |

### TF_RR_02 – Mitarbeit ändert oder löscht fremde Buchung

| | |
|---|---|
| Bezug | R2 · TZ6 · F01, Q02 |
| Rolle / Konto | luca.meier (Mitarbeit) legt die Buchung an · nora.keller (Mitarbeit) greift zu |
| Ausgangsdaten | Buchung von luca.meier: So 15.11.2026, 10:00–11:00, Kundenportal, Notiz «gehört Luca» |
| Prüfschritte | 1. Als luca.meier Buchungen vom 15.11. löschen, Buchung erfassen, ID notieren.<br>2. Als nora.keller diese Buchung über die Schnittstelle ändern: 10:00–18:00, Notiz «manipuliert».<br>3. Als nora.keller dieselbe Buchung löschen.<br>4. Als luca.meier Journal November öffnen, danach aufräumen. |
| Soll | Ändern und Löschen werden abgelehnt. Die Buchung von luca.meier ist unverändert (alle Felder wie vor Schritt 2). |
| Umsetzung | automatisiert: `RollenTests.TF_RR_02_Mitarbeit_FremdeBuchungAendernUndLoeschen_WirdAbgelehntUndDatenBleiben` |

### TF_RR_03 – Mitarbeit öffnet Auswertungen

| | |
|---|---|
| Bezug | R2 · TZ6 · F15, F18, F21, Q02 |
| Rolle / Konto | nora.keller (Mitarbeit) |
| Ausgangsdaten | – |
| Prüfschritte | 1. Als nora.keller anmelden.<br>2. Nacheinander abrufen: HR-Stundenliste November (`api/hr/hours?month=2026-11`) · Projektbericht November (`api/project-report?month=2026-11`) · Lohnblatt von Person 1, November (`api/hr/slip/1?month=2026-11`). |
| Soll | Jeder Aufruf: Zugriff verweigert (403). |
| Umsetzung | automatisiert, 3 Datenzeilen: `RollenTests.TF_RR_03_Mitarbeit_Auswertungen_Wird403` |

### TF_RR_04 – Mitarbeit schliesst fremden Monat ab

| | |
|---|---|
| Bezug | R2 · TZ6 · F13, Q02 |
| Rolle / Konto | nora.keller (Mitarbeit) · Ziel: luca.meier |
| Ausgangsdaten | Personen-ID von luca.meier, Monat Oktober 2026 |
| Prüfschritte | 1. Als nora.keller anmelden.<br>2. Oktober 2026 von luca.meier über die Schnittstelle abschliessen (`api/people/‹ID›/close`). |
| Soll | Zugriff verweigert (403). Abschliessen dürfen nur HR und Administration (F13). |
| Umsetzung | automatisiert: `RollenTests.TF_RR_04_Mitarbeit_MonatAbschliessen_Wird403` |

### TF_RR_05 – Projektleitung sieht nur eigenes Projekt

| | |
|---|---|
| Bezug | R2 · TZ6 · F15 |
| Rolle / Konto | samira.frei (Projektleitung Kundenportal) |
| Ausgangsdaten | samira.frei ist nur dem Projekt Kundenportal zugewiesen |
| Prüfschritte | 1. Als samira.frei anmelden.<br>2. Projektbericht November öffnen. |
| Soll | Bericht wird angezeigt und enthält genau ein Projekt: Kundenportal. |
| Umsetzung | automatisiert: `RollenTests.TF_RR_05_Projektleitung_SiehtNurEigenesProjekt` |

### TF_RR_06 – Entwicklungsleitung sieht alle Projekte

| | |
|---|---|
| Bezug | R2 · TZ6 · F15 |
| Rolle / Konto | jonas.baumann (Entwicklungsleitung) |
| Ausgangsdaten | Projektliste mit mindestens Betrieb & Support, Interne Weiterbildung und Kundenportal (lokal kommen durch TF_RR_11 weitere Projekte ohne Buchungen dazu) |
| Prüfschritte | 1. Als jonas.baumann anmelden.<br>2. Projektliste und Projektbericht November öffnen. |
| Soll | Der Bericht enthält genau die Projekte der Projektliste, auch solche ohne Buchungen (F15), darunter Betrieb & Support, Interne Weiterbildung und Kundenportal. |
| Umsetzung | automatisiert: `RollenTests.TF_RR_06_Entwicklungsleitung_SiehtAlleProjekte` |

### TF_RR_07 – Leitung öffnet HR-Stundenliste

| | |
|---|---|
| Bezug | R2 · TZ6 · F15, F18, Q02 |
| Rolle / Konto | samira.frei (Projektleitung) und jonas.baumann (Entwicklungsleitung), je ein Durchlauf |
| Ausgangsdaten | – |
| Prüfschritte | 1. Anmelden.<br>2. HR-Stundenliste November über die Schnittstelle abrufen (`api/hr/hours?month=2026-11`). |
| Soll | Für beide Konten: Zugriff verweigert (403). Leitungsrechte geben keinen Zugriff auf Personaldaten (F15). |
| Umsetzung | automatisiert, 2 Datenzeilen: `RollenTests.TF_RR_07_Leitung_StundenlisteHR_Wird403` |

### TF_RR_08 – HR öffnet Projektbericht und legt Konto an

| | |
|---|---|
| Bezug | R2 · TZ6 · F15, F22, Q02 |
| Rolle / Konto | elena.rossi (HR) |
| Ausgangsdaten | – |
| Prüfschritte | 1. Als elena.rossi anmelden.<br>2. Projektbericht November abrufen.<br>3. Neues Konto anlegen: Login g04.verboten.‹Lauf-ID›, Rolle Mitarbeit, Eintritt 02.11.2026, Wochenplan Mo–Fr je 8:00 h. |
| Soll | Beides verweigert (403). Projektberichte sehen Projektleitung, Entwicklungsleitung und Administration (F15), Konten legt nur die Administration an (F22). |
| Umsetzung | automatisiert: `RollenTests.TF_RR_08_HR_ProjektberichtUndKontoAnlegen_Wird403` |

### TF_RR_09 – HR bewilligt eigenen Antrag

| | |
|---|---|
| Bezug | R2 · TZ6 · F09, F10 |
| Rolle / Konto | elena.rossi (HR) |
| Ausgangsdaten | Keine offenen Testanträge von elena.rossi im Dezember 2026 (werden vorher zurückgezogen) |
| Prüfschritte | 1. Als elena.rossi anmelden.<br>2. Ferien 28.–29.12.2026 beantragen, Notiz «g04-Test».<br>3. Den eigenen Antrag bewilligen.<br>4. Antrag zurückziehen (aufräumen). |
| Soll | Antrag gespeichert (204). Bewilligung verweigert (403), denn über eigene HR-Anträge entscheidet die Administration (F10). Zurückziehen möglich (204). |
| Umsetzung | automatisiert: `RollenTests.TF_RR_09_HR_EigeneAbwesenheitBewilligen_Wird403` |

### TF_RR_10 – HR bearbeitet eigenes Lohnblatt (Fehler SI-1)

| | |
|---|---|
| Bezug | R2 · TZ6 · F21, Q02 · Rollentabelle im Pflichtenheft (eigene HR-Vorgänge bearbeitet die Administration) · Annahme O-03 (Testkonzept Kap. 4) |
| Rolle / Konto | elena.rossi (HR) |
| Ausgangsdaten | – |
| Prüfschritte | 1. Als elena.rossi anmelden.<br>2. Eigenes Lohnblatt November als Entwurf speichern: Muster AG, Monatslohn, Ansatz CHF 99 999.00, Bemerkung «TF-RR-10». |
| Soll | Zugriff verweigert (403). |
| Umsetzung | automatisiert: `RollenTests.TF_RR_10_HR_EigenesLohnblattBearbeiten_Wird403` |
| Hinweis | **Schlägt absichtlich fehl und weist Fehler SI-1 nach.** Ist (lokal, 08.12.2026): Das Lohnblatt wird gespeichert. Das Pflichtenheft regelt den Fall nicht ausdrücklich. Das Soll beruht auf Annahme O-03, analog zur Regel für eigene Anträge (F10). |

### TF_RR_11 – Projekt anlegen

| | |
|---|---|
| Bezug | R2 · TZ6 · F16, Q02 |
| Rolle / Konto | andrea.schmid (Administration) · elena.rossi (HR) |
| Ausgangsdaten | Nur lokal: Auf dem Server lassen sich Projekte nicht löschen und wären danach für alle 50 Personen sichtbar. |
| Prüfschritte | 1. Als andrea.schmid Projekt «g04 Testprojekt ‹Lauf-ID›» anlegen.<br>2. Dasselbe Projekt nochmals anlegen.<br>3. Als elena.rossi Projekt «g04 Verboten ‹Lauf-ID›» anlegen.<br>4. Als andrea.schmid die Projektliste öffnen. |
| Soll | 1. Gespeichert (204).<br>2. Abgelehnt (400) mit «Projektname bereits vorhanden.»<br>3. Zugriff verweigert (403).<br>4. «g04 Testprojekt ‹Lauf-ID›» steht genau einmal in der Liste, «g04 Verboten ‹Lauf-ID›» gar nicht. |
| Umsetzung | automatisiert, nur lokal (auf dem Server übersprungen): `RollenTests.TF_RR_11_Projekt_NurAdministrationLegtEindeutigesProjektAn` |

## Fehleingaben (TZ7, TZ2)

**Gemeinsame Ausgangsdaten für TF_FE_01–06:** Konto jan.widmer (Mitarbeit, Eintritt 01.10.2026), Testtag Sa 21.11.2026. Vor jedem Test werden die Buchungen des Tages gelöscht und eine Referenzbuchung 08:00–10:00, Kundenportal, Notiz «Referenz» erfasst. Danach wird die Buchungsliste November gemerkt («vorher»).

**Gemeinsames Soll bei abgelehnten Eingaben:** abgelehnt (400), genaue Meldung wie angegeben, Buchungsliste November nachher = vorher (TZ2).

### TF_FE_01 – Ungültige Buchungsdaten

| | |
|---|---|
| Bezug | R4 · TZ7, TZ2 · F02, F03, Q03 |
| Rolle / Konto | jan.widmer (Mitarbeit) |
| Ausgangsdaten | siehe gemeinsame Ausgangsdaten, Projekt Kundenportal |
| Prüfschritte | 1. Als jan.widmer anmelden, Ausgangsdaten herstellen.<br>2. Eine Buchung mit den Werten aus einer Zeile der Tabelle erfassen.<br>3. Meldung und Buchungsliste November prüfen.<br>4. Für jede Zeile wiederholen. |
| Soll | Je Zeile: abgelehnt (400), Meldung gemäss Tabelle, Buchungsliste unverändert. |
| Umsetzung | automatisiert, 14 Datenzeilen: `FehleingabenTests.TF_FE_01_Buchung_UngueltigeEingabe_WirdMitMeldungAbgelehnt` |

| # | Arbeitstag | Beginn | Ende | Pause | Fall | Meldung (Soll) |
|---|---|---|---|---|---|---|
| 1 | 21.11.2026 | 09:00 | 11:00 | 0 | überschneidet Referenz | «Dieser Zeitraum überschneidet sich mit einer Buchung.» |
| 2 | 21.11.2026 | 07:00 | 12:00 | 0 | umschliesst Referenz | «Dieser Zeitraum überschneidet sich mit einer Buchung.» |
| 3 | morgen (Testdatum + 1 Tag) | 08:00 | 09:00 | 0 | in der Zukunft | «Arbeitstag liegt ausserhalb des zulässigen Zeitraums.» |
| 4 | 30.09.2026 | 08:00 | 09:00 | 0 | vor Eintritt (01.10.2026) | «Arbeitstag liegt ausserhalb des zulässigen Zeitraums.» |
| 5 | 2026-02-30 | 08:00 | 09:00 | 0 | Datum existiert nicht | «Bitte ein gültiges Datum zwischen 2000 und 2099 wählen.» |
| 6 | «21.11.2026» statt 2026-11-21 | 08:00 | 09:00 | 0 | falsches Datumsformat | «Bitte ein gültiges Datum zwischen 2000 und 2099 wählen.» |
| 7 | 21.11.2026 | 8:00 | 09:00 | 0 | Zeit ohne führende Null | «Zeit bitte als HH:mm eingeben.» |
| 8 | 21.11.2026 | 12:60 | 13:00 | 0 | Minute 60 | «Zeit bitte als HH:mm eingeben.» |
| 9 | 21.11.2026 | 24:00 | 24:00 | 0 | 24:00 als Beginn (nur als Ende zulässig) | «Zeit bitte als HH:mm eingeben.» |
| 10 | 21.11.2026 | leer | 13:00 | 0 | Beginn fehlt | «Zeit bitte als HH:mm eingeben.» |
| 11 | 21.11.2026 | 14:00 | 13:00 | 0 | Ende vor Beginn | «Das Ende muss am selben Tag nach dem Beginn liegen.» |
| 12 | 21.11.2026 | 14:00 | 14:00 | 0 | Ende = Beginn (Grenzwert) | «Das Ende muss am selben Tag nach dem Beginn liegen.» |
| 13 | 21.11.2026 | 12:00 | 14:00 | 120 | Pause = Anwesenheit (Grenzwert) | «Die Pause muss kürzer als die erfasste Zeit sein.» |
| 14 | heute (Testdatum) | 00:00 | 24:00 | 0 | Ende nach der aktuellen Uhrzeit | «Das Ende liegt in der Zukunft.» |

Der automatische Test sendet alle Zeilen direkt an die Schnittstelle, weil der Server jede Eingabe selbst prüfen muss (Q02). Ob die Oberfläche einzelne Eingaben schon vorher verhindert, gehört nicht zu diesem Testfall.

### TF_FE_02 – Notiz mit 301 und 300 Zeichen

| | |
|---|---|
| Bezug | R4 · TZ7, TZ2 · F01, Q03 |
| Rolle / Konto | jan.widmer (Mitarbeit) |
| Ausgangsdaten | siehe gemeinsame Ausgangsdaten |
| Prüfschritte | 1. Buchung 21.11.2026, 12:00–13:00, Kundenportal, mit einer Notiz aus 301 Zeichen erfassen.<br>2. Buchungsliste prüfen.<br>3. Dieselbe Buchung mit einer Notiz aus genau 300 Zeichen erfassen.<br>4. Aufräumen. |
| Soll | 301 Zeichen: abgelehnt (400) mit «Text muss zwischen 0 und 300 Zeichen lang sein.», Buchungsliste unverändert. 300 Zeichen: gespeichert (204). |
| Umsetzung | automatisiert: `FehleingabenTests.TF_FE_02_Buchung_NotizMit301Zeichen_WirdAbgelehnt_300Zeichen_Angenommen` |

### TF_FE_03 – Unbekanntes Projekt

| | |
|---|---|
| Bezug | R4 · TZ7, TZ2 · F01, F16 |
| Rolle / Konto | jan.widmer (Mitarbeit) |
| Ausgangsdaten | siehe gemeinsame Ausgangsdaten |
| Prüfschritte | 1. Buchung 21.11.2026, 12:00–13:00 mit der Projekt-ID 99999 (existiert nicht) über die Schnittstelle erfassen.<br>2. Meldung und Buchungsliste prüfen. |
| Soll | Abgelehnt (400) mit «Projekt unbekannt.», Buchungsliste unverändert. |
| Umsetzung | automatisiert: `FehleingabenTests.TF_FE_03_Buchung_UnbekanntesProjekt_WirdAbgelehnt` |

### TF_FE_04 – Direkt anschliessende Buchung

| | |
|---|---|
| Bezug | R4 · TZ7 · F03 |
| Rolle / Konto | jan.widmer (Mitarbeit) |
| Ausgangsdaten | siehe gemeinsame Ausgangsdaten |
| Prüfschritte | 1. Buchung 21.11.2026, 10:00–11:00, Kundenportal erfassen (beginnt genau am Ende der Referenzbuchung).<br>2. Journal November öffnen.<br>3. Aufräumen. |
| Soll | Gespeichert (204). Am 21.11. stehen 2 Buchungen. Direkt aufeinanderfolgende Zeiten sind keine Überschneidung (F03). |
| Umsetzung | automatisiert: `FehleingabenTests.TF_FE_04_Buchung_DirektAnschliessend_IstKeineUeberschneidung` |

### TF_FE_05 – Fehlerhafte Anfrage (Text statt Zahl)

| | |
|---|---|
| Bezug | R4 · TZ7, TZ2 · F02, Q06 |
| Rolle / Konto | jan.widmer (Mitarbeit) |
| Ausgangsdaten | siehe gemeinsame Ausgangsdaten |
| Prüfschritte | 1. Über die Schnittstelle eine Buchung 21.11.2026, 12:00–13:00, Projekt-ID 1 senden, bei der die Pause als Text «zehn» statt als Zahl steht.<br>2. Buchungsliste prüfen. |
| Soll | Abgelehnt (400), Buchungsliste unverändert. Die Meldung wird nicht geprüft. |
| Umsetzung | automatisiert: `FehleingabenTests.TF_FE_05_Buchung_KaputterJsonText_Wird400OhneDatenaenderung` |

### TF_FE_06 – Negative Pause (Fehler ZE-4)

| | |
|---|---|
| Bezug | R4 · TZ7, TZ2 · F02, Q03 |
| Rolle / Konto | jan.widmer (Mitarbeit) |
| Ausgangsdaten | siehe gemeinsame Ausgangsdaten |
| Prüfschritte | 1. Buchung 21.11.2026, 12:00–13:00, Kundenportal, Pause −5 min erfassen.<br>2. Meldung und Buchungsliste prüfen. |
| Soll | Abgelehnt (400), Buchungsliste unverändert. Die Meldung nennt die negative Pause als Ursache (Q03: «bezeichnet den Anlass») und lautet nicht «Die Pause muss kürzer als die erfasste Zeit sein.». Ein genauer Text ist im Pflichtenheft nicht festgelegt. |
| Umsetzung | automatisiert: `FehleingabenTests.TF_FE_06_Buchung_NegativePause_MeldungNenntUrsache` |
| Hinweis | **Schlägt absichtlich fehl und weist Fehler ZE-4 nach.** Ist (lokal, 08.12.2026): Meldung «Die Pause muss kürzer als die erfasste Zeit sein.» Die Ablehnung selbst ist korrekt, nur die Meldung führt in die Irre. |

### TF_FE_07 – Falsches Passwort

| | |
|---|---|
| Bezug | R4 · TZ7 · F23, Q01 |
| Rolle / Konto | jan.widmer (Mitarbeit) |
| Ausgangsdaten | – |
| Prüfschritte | 1. Anmeldeseite öffnen.<br>2. Mit dem Login jan.widmer und einem falschen Passwort anmelden. |
| Soll | Anmeldung abgelehnt (401) mit «Login oder Passwort stimmt nicht.» Die Meldung verrät nicht, ob der Login existiert. |
| Umsetzung | automatisiert: `FehleingabenTests.TF_FE_07_Anmeldung_FalschesPasswort_GibtNeutraleMeldung` |

### TF_FE_08 – Anmeldesperre nach 10 Fehlversuchen

| | |
|---|---|
| Bezug | R4 · TZ7 · Q01 |
| Rolle / Konto | andrea.schmid legt die Testperson an · g04.sperre.‹Lauf-ID› (Mitarbeit). Eigenes Konto, damit kein Konto der Gruppe gesperrt wird. |
| Ausgangsdaten | Neue Testperson: Eintritt Mo 02.11.2026, Mo–Fr je 8:00 h |
| Prüfschritte | 1. 10-mal mit Login g04.sperre.‹Lauf-ID› und falschem Passwort anmelden.<br>2. Ein 11. Mal mit dem **richtigen** Passwort anmelden (innerhalb von 2 Minuten). |
| Soll | 1. Jeder Versuch abgelehnt (401) mit «Login oder Passwort stimmt nicht.»<br>2. Abgelehnt (429) mit «Zu viele Anmeldeversuche. In zwei Minuten erneut versuchen.» |
| Umsetzung | automatisiert: `FehleingabenTests.TF_FE_08_Anmeldung_Nach10Fehlversuchen_WirdGesperrt` |

## Gleichzeitige Nutzung (TZ8)

Beide Tests laufen nur mit `TEMPUS_RUN_LOAD=1`. Auf dem Testserver nur nach Absprache in der Gruppe ausführen.

### TF_LA_01 – 20 gleiche Buchungen gleichzeitig

| | |
|---|---|
| Bezug | R5 · TZ8 · F03, Q06 |
| Rolle / Konto | florian.baer (Mitarbeit) |
| Ausgangsdaten | So 22.11.2026 ohne Buchungen, Projekt Kundenportal |
| Prüfschritte | 1. Als florian.baer anmelden, Buchungen vom 22.11. löschen.<br>2. 20 Buchungen gleichzeitig senden: 22.11.2026, 08:00–12:00, Kundenportal, Notiz «Wettlauf 0» bis «Wettlauf 19» (wie Doppelklick oder zwei Tabs).<br>3. Journal November öffnen.<br>4. Aufräumen. |
| Soll | Genau 1 Anfrage gespeichert (204), 19 abgelehnt. Am 22.11. steht genau 1 Buchung (Q06: höchstens eine gültige Buchung). |
| Umsetzung | automatisiert: `LastTests.TF_LA_01_Wettlauf_20GleicheBuchungenGleichzeitig_GenauEineWirdGespeichert` |

### TF_LA_02 – Morgenspitze mit 50 Personen

| | |
|---|---|
| Bezug | R5 · TZ8 · Q06 · Szenario und Sollwerte aus Testkonzept Kap. 6 (das Pflichtenheft nennt unter «Offene Abnahmegrösse» keine Grenzwerte) |
| Rolle / Konto | alle 50 Konten des Testservers (Liste in `Konten.cs`) · zusätzlich samira.frei (Projektleitung) und elena.rossi (HR) für die Auswertungen |
| Ausgangsdaten | Sa 14.11.2026, Projekt Kundenportal. Vorher die Anzahl Buchungen aller 50 Personen am 14.11. zählen. |
| Prüfschritte | Alle 50 Personen gleichzeitig:<br>1. anmelden,<br>2. Journal November laden,<br>3. Buchung 14.11.2026, 08:00–08:30, Kundenportal, Notiz «Morgenspitze» erfassen,<br>4. Journal neu laden und prüfen, dass die eigene Buchung genau einmal dasteht,<br>5. eigene Buchung wieder löschen.<br>Während der Spitze öffnen samira.frei den Projektbericht November und elena.rossi die Stundenliste November, je 5-mal.<br>Danach die Anzahl Buchungen am 14.11. erneut zählen.<br>Gemessen wird die Dauer von Anmelden (1), Journal laden (2 und 4), Buchen (3) und Auswertungen. |
| Soll | Keine Serverfehler oder Abbrüche. p95 Anmeldung ≤ 2 s, Journal laden ≤ 1 s, Buchen ≤ 1 s, Auswertungen ≤ 2 s (p95: 95 % der Messungen sind gleich schnell oder schneller). In Schritt 4 hat jede Person genau eine Buchung «Morgenspitze». Die Anzahl Buchungen am 14.11. ist danach gleich wie vorher (keine verlorenen oder doppelten Buchungen). |
| Umsetzung | automatisiert: `LastTests.TF_LA_02_Morgenspitze_50PersonenGleichzeitig_OhneFehlerUndSchnellGenug` |

## Monatsabschluss (TZ9)

**Gemeinsame Ausgangsdaten für TF_MA_01–07, 09 und 10:** andrea.schmid legt pro Test eine neue Testperson g04.‹Kurzname›.‹Lauf-ID› an: Rolle Mitarbeit, Eintritt Mo 02.11.2026, Anfangssaldo 0:00, Wochenplan Mo–Fr je 8:00 h, Projekt Kundenportal. Weil November ihr erster Monat ist, gibt es keine früheren Monate, die zuerst abgeschlossen werden müssten (Ausnahme TF_MA_09). Abschliessen und Öffnen macht elena.rossi (HR) über `api/people/‹ID›/close`.

**Meldung für gesperrte Änderungen:** «Der Zeitraum enthält einen abgeschlossenen Monat.»

### TF_MA_01 – Abgeschlossener Monat: erfassen, ändern, löschen

| | |
|---|---|
| Bezug | R6 · TZ9 · F01, F03, F13 |
| Rolle / Konto | g04.abschluss.‹Lauf-ID› (Mitarbeit) · elena.rossi (HR) |
| Ausgangsdaten | siehe gemeinsame Ausgangsdaten |
| Prüfschritte | 1. Als Testperson buchen: Di 10.11.2026, 08:00–12:00, Kundenportal.<br>2. Als elena.rossi November der Testperson abschliessen.<br>3. Journal und Monatsauswertung November merken («vorher»).<br>4. Als Testperson neue Buchung erfassen: Mi 11.11.2026, 08:00–12:00.<br>5. Die Buchung vom 10.11. ändern auf 08:00–17:00.<br>6. Die Buchung vom 10.11. löschen.<br>7. Journal und Monatsauswertung November öffnen. |
| Soll | Abschluss gespeichert (204), November als abgeschlossen markiert. Schritte 4, 5 und 6 je abgelehnt (400) mit der Meldung für gesperrte Änderungen. Buchungen und Monatsauswertung nachher = vorher. |
| Umsetzung | automatisiert: `MonatsabschlussTests.TF_MA_01_AbgeschlossenerMonat_BuchungErfassenAendernLoeschen_WirdAbgelehnt` |

### TF_MA_02 – Buchung in abgeschlossenen Monat verschieben

| | |
|---|---|
| Bezug | R6 · TZ9 · F01, F03, F13 |
| Rolle / Konto | g04.verschieben.‹Lauf-ID› (Mitarbeit) · elena.rossi (HR) |
| Ausgangsdaten | siehe gemeinsame Ausgangsdaten |
| Prüfschritte | 1. Als Testperson buchen: Di 01.12.2026, 08:00–09:00, Kundenportal (Dezember ist offen).<br>2. Als elena.rossi November abschliessen.<br>3. Als Testperson die Buchung auf Mo 30.11.2026 verschieben (gleiche Zeiten). |
| Soll | Abgelehnt (400) mit der Meldung für gesperrte Änderungen. Die Buchung steht weiterhin am 01.12., am 30.11. gibt es keine Buchung. |
| Umsetzung | automatisiert: `MonatsabschlussTests.TF_MA_02_AbgeschlossenerMonat_BuchungAusOffenemMonatHineinverschieben_WirdAbgelehnt` |

### TF_MA_03 – Abwesenheit im abgeschlossenen Monat beantragen

| | |
|---|---|
| Bezug | R6 · TZ9 · F09, F13 |
| Rolle / Konto | g04.abschlussantrag.‹Lauf-ID› (Mitarbeit) · elena.rossi (HR) |
| Ausgangsdaten | siehe gemeinsame Ausgangsdaten |
| Prüfschritte | 1. Als elena.rossi November abschliessen.<br>2. Als Testperson Ferien Mo 16.–Di 17.11.2026 beantragen, Notiz «TF-MA-03». |
| Soll | Abgelehnt (400) mit der Meldung für gesperrte Änderungen. Im November gibt es keine Abwesenheit. |
| Umsetzung | automatisiert: `MonatsabschlussTests.TF_MA_03_AbgeschlossenerMonat_AbwesenheitBeantragen_WirdAbgelehnt` |

### TF_MA_04 – Monat wieder öffnen

| | |
|---|---|
| Bezug | R6 · TZ9 · F13, F14 |
| Rolle / Konto | g04.oeffnen.‹Lauf-ID› (Mitarbeit) · elena.rossi (HR) |
| Ausgangsdaten | siehe gemeinsame Ausgangsdaten |
| Prüfschritte | 1. Als elena.rossi November abschliessen.<br>2. Als elena.rossi November wieder öffnen.<br>3. Als Testperson buchen: Mi 11.11.2026, 08:00–12:00, Kundenportal.<br>4. Journal November öffnen. |
| Soll | Öffnen gespeichert (204), Buchung gespeichert (204). November ist nicht mehr abgeschlossen, am 11.11. steht genau eine Buchung. |
| Umsetzung | automatisiert: `MonatsabschlussTests.TF_MA_04_WiederOeffnen_BuchungIstWiederMoeglich` |

### TF_MA_05 – Definitives Lohnblatt und Abschluss

| | |
|---|---|
| Bezug | R6 · TZ9 · F13, F14, F21 |
| Rolle / Konto | g04.definitiv.‹Lauf-ID› (Mitarbeit) · elena.rossi (HR) |
| Ausgangsdaten | siehe gemeinsame Ausgangsdaten. Lohnblatt: Muster AG, Stundenlohn CHF 30.00, alle Zulagen und Abzüge 0, Bemerkung «TF-MA». |
| Prüfschritte | Alles als elena.rossi:<br>1. Lohnblatt November der Testperson als **definitiv** speichern (Monat noch offen).<br>2. November abschliessen und das Lohnblatt nochmals als definitiv speichern.<br>3. November wieder öffnen.<br>4. Lohnblatt wieder öffnen (`api/hr/slip/‹ID›/reopen`).<br>5. November wieder öffnen. |
| Soll | 1. Abgelehnt (400) mit «Für ein definitives Lohnblatt muss der Zeitmonat abgeschlossen sein.»<br>2. Abschluss und Lohnblatt gespeichert (204).<br>3. Abgelehnt (400) mit «HR muss zuerst das definitive Lohnblatt wieder öffnen.»<br>4. Gespeichert (204).<br>5. Gespeichert (204), November ist nicht mehr abgeschlossen. |
| Umsetzung | automatisiert: `MonatsabschlussTests.TF_MA_05_DefinitivesLohnblatt_NurImAbgeschlossenenMonat_UndSperrtWiederOeffnen` |

### TF_MA_06 – Abschliessen mit offenem Antrag

| | |
|---|---|
| Bezug | R6 · TZ9 · F09, F13 |
| Rolle / Konto | g04.offenerantrag.‹Lauf-ID› (Mitarbeit) · elena.rossi (HR) |
| Ausgangsdaten | siehe gemeinsame Ausgangsdaten |
| Prüfschritte | 1. Als Testperson Ferien am Do 19.11.2026 beantragen (nicht bewilligen).<br>2. Als elena.rossi November abschliessen. |
| Soll | Antrag gespeichert (204). Abschluss abgelehnt (400) mit «Zuerst offene Anträge oder die laufende Stempeluhr klären.» November bleibt offen. |
| Umsetzung | automatisiert: `MonatsabschlussTests.TF_MA_06_Abschliessen_MitOffenemAntrag_WirdAbgelehnt` |

### TF_MA_07 – Laufenden Monat abschliessen

| | |
|---|---|
| Bezug | R6 · TZ9 · F13 |
| Rolle / Konto | g04.laufend.‹Lauf-ID› (Mitarbeit) · elena.rossi (HR) |
| Ausgangsdaten | siehe gemeinsame Ausgangsdaten. Monat = aktueller Monat am Testdatum (wird beim Ausführen berechnet, z. B. Dezember 2026). |
| Prüfschritte | 1. Als elena.rossi den aktuellen Monat der Testperson abschliessen. |
| Soll | Abgelehnt (400) mit «Nur vollständig vergangene Monate können abgeschlossen werden.» |
| Umsetzung | automatisiert: `MonatsabschlussTests.TF_MA_07_Abschliessen_LaufenderMonat_WirdAbgelehnt` |

### TF_MA_08 – Eigenen Monat abschliessen

| | |
|---|---|
| Bezug | R2, R6 · TZ9, TZ6 · F13, Q02 · Rollentabelle im Pflichtenheft (eigene HR-Vorgänge bearbeitet die Administration) |
| Rolle / Konto | elena.rossi (HR) und nora.keller (Mitarbeit), je ein Durchlauf |
| Ausgangsdaten | Oktober 2026 des eigenen Kontos ist offen (siehe Ausgangszustand) |
| Prüfschritte | 1. Anmelden.<br>2. Den eigenen Oktober 2026 über die Schnittstelle abschliessen (`api/people/‹eigene ID›/close`).<br>3. Journal Oktober öffnen. |
| Soll | Für beide Konten: Zugriff verweigert (403), Oktober bleibt offen. |
| Umsetzung | automatisiert, 2 Datenzeilen: `MonatsabschlussTests.TF_MA_08_EigenenMonatAbschliessen_Wird403` |

### TF_MA_09 – Reihenfolge beim Abschliessen und Öffnen

| | |
|---|---|
| Bezug | R6 · TZ9 · F13, F14 |
| Rolle / Konto | g04.reihenfolge.‹Lauf-ID› (Mitarbeit) · elena.rossi (HR) |
| Ausgangsdaten | Wie gemeinsame Ausgangsdaten, aber **Eintritt Do 01.10.2026**, damit es zwei Monate gibt. |
| Prüfschritte | Alles als elena.rossi für die Testperson:<br>1. November abschliessen.<br>2. Oktober abschliessen, danach November abschliessen.<br>3. Oktober nochmals abschliessen.<br>4. Oktober öffnen.<br>5. November öffnen, danach Oktober öffnen.<br>6. Oktober nochmals öffnen.<br>7. September 2026 abschliessen. |
| Soll | 1. Abgelehnt (400) mit «Bitte zuerst die früheren Monate abschliessen.»<br>2. Beide gespeichert (204).<br>3. Abgelehnt (400) mit «Monat ist bereits abgeschlossen.»<br>4. Abgelehnt (400) mit «Bitte zuerst den jüngsten Abschluss öffnen.»<br>5. Beide gespeichert (204).<br>6. Abgelehnt (400) mit «Monat ist bereits offen.»<br>7. Abgelehnt (400) mit «Monat liegt vor dem Eintritt.»<br>Am Schluss sind Oktober und November offen. |
| Umsetzung | automatisiert: `MonatsabschlussTests.TF_MA_09_Reihenfolge_FruehereMonateZuerstAbschliessen_JuengstenZuerstOeffnen` |

### TF_MA_10 – Änderungsprotokoll

| | |
|---|---|
| Bezug | R6 · TZ9 · F17 |
| Rolle / Konto | g04.protokoll.‹Lauf-ID› (Mitarbeit, Name «G04 Test protokoll») · andrea.schmid legt an · elena.rossi (HR) schliesst ab |
| Ausgangsdaten | siehe gemeinsame Ausgangsdaten |
| Prüfschritte | 1. Als Testperson buchen: Di 10.11.2026, 08:00–12:00, ohne Pause, Kundenportal.<br>2. Als elena.rossi November der Testperson abschliessen.<br>3. Als Testperson Journal November öffnen und das Änderungsprotokoll lesen.<br>4. Als elena.rossi das Journal November der Testperson öffnen und das Änderungsprotokoll lesen. |
| Soll | Das Protokoll enthält, neueste zuerst, je mit Zeitpunkt, handelnder Person und Aktion:<br>1. «Monat 2026-11 abgeschlossen», handelnd: elena.rossi<br>2. «Arbeitszeit erfasst · 2026-11-10 08:00–12:00, 0 min Pause», handelnd: G04 Test protokoll<br>3. «Konto und Wochenplan angelegt», handelnd: andrea.schmid<br>Schritte 3 und 4 zeigen dasselbe Protokoll. Dass Mitarbeit fremde Protokolle nicht sieht, prüft TF_RR_01. |
| Umsetzung | automatisiert: `MonatsabschlussTests.TF_MA_10_Aenderungsprotokoll_ZeigtVorgaengeMitPersonUndZeitpunkt` |

## Büro, Homeoffice, unterwegs (TZ10) – manuell

### TF_MO_01 – Anmelden, buchen und auswerten auf drei Geräten

| | |
|---|---|
| Bezug | R7 · TZ10 · F01, F12, F23, Q03, Q05 |
| Rolle / Konto | nora.keller (Mitarbeit) |
| Durchführung | Fabian Schmitt, bis spätestens Do 17.12.2026 |
| Geräte | PC im Schulzimmer (Büro) · Laptop zu Hause (Homeoffice) · Smartphone über Mobilfunk, WLAN aus (unterwegs). Gerät, Betriebssystem und Browser werden im Testprotokoll eingetragen. |
| Ausgangsdaten | Testserver g04.ina3b.gbssg.ch. Zugangsdaten aus der Teams-Datei der Gruppe. Testtag Sa 07.11.2026 (planfrei, ohne Buchungen von nora.keller, von keinem automatischen Test mit nora.keller verwendet). |
| Prüfschritte | Pro Gerät:<br>1. Testserver im Browser öffnen, Zugang zum Server bestätigen.<br>2. Als nora.keller anmelden.<br>3. Buchung am Testtag erfassen, Kundenportal, ohne Pause: PC 08:00–09:00, Laptop 09:00–10:00, Smartphone 10:00–11:00, Notiz «TF-MO-01 ‹Gerät›».<br>4. Journal und Monatsauswertung November öffnen, Screenshot machen.<br>5. Abmelden.<br>Nach dem letzten Gerät:<br>6. Auf dem Smartphone prüfen, ob alle drei Buchungen sichtbar sind.<br>7. Die drei Buchungen löschen. |
| Soll | Anmelden, Buchen und Monatsauswertung funktionieren auf allen drei Geräten. Jede Buchung wird gespeichert und steht im Journal mit 1:00 h. Formulare und Tabellen passen sich der Bildschirmbreite an, Person und Monat sind sichtbar (Q03). Auf dem Smartphone erscheinen alle drei Buchungen (gleiche Daten auf allen Geräten, Q05). Am Schluss ist der Testtag wieder leer. |
| Umsetzung | manuell nach dieser Beschreibung, mit Screenshot pro Gerät (Testkonzept Kap. 5). Die Einrichtung von Zertifikat und VPN wird nicht getestet (Testkonzept Kap. 1). |

## Komponententests (TF_KO)

Gemeinsam für TF_KO_01–07: Projekt `Tempus.Core.Tests`, läuft ohne Server, Datenbank und Konto. Jede Tabellenzeile ist eine Ausführung. Sollwerte von Hand berechnet. Bei «Fehler» wirft die Funktion einen Fachfehler; ist eine Meldung angegeben, wird ihr genauer Text geprüft. Dass die Berechnungsregeln so ohne Webzugriff testbar sind, belegt die Trennung nach Q08.

### TF_KO_01 – Nettozeit

| | |
|---|---|
| Bezug | R3, R4 · TZ1, TZ7 · F02, F06 |
| Prüfschritte | 1. Nettozeit mit Beginn, Ende und Pause aus der Tabelle berechnen.<br>2. Ergebnis oder Meldung mit dem Soll vergleichen. |
| Umsetzung | automatisiert, 5 Methoden, 11 Ausführungen: `ArbeitszeitTests.Netto_…` |

| Beginn | Ende | Pause | Soll |
|---|---|---|---|
| 08:00 | 12:30 | 30 | 240 min (Abnahmebeispiel F06) |
| 00:00 | 24:00 | 0 | 1440 min (ganzer Tag) |
| 10:00 | 10:01 | 0 | 1 min (kürzeste Buchung) |
| 08:00 | 09:00 | 59 | 1 min (Pause = Anwesenheit − 1, Grenzwert gültig) |
| 08:00 | 09:00 | 0 | 60 min (Pause 0, Grenzwert gültig) |
| 09:00 | 09:00 | 0 | Fehler «Das Ende muss am selben Tag nach dem Beginn liegen.» |
| 09:00 | 08:00 | 0 | Fehler «Das Ende muss am selben Tag nach dem Beginn liegen.» |
| 00:00 | 24:01 | 0 | Fehler «Das Ende muss am selben Tag nach dem Beginn liegen.» |
| 08:00 | 09:00 | 60 | Fehler «Die Pause muss kürzer als die erfasste Zeit sein.» (Grenzwert ungültig) |
| 08:00 | 09:00 | 90 | Fehler «Die Pause muss kürzer als die erfasste Zeit sein.» |
| 08:00 | 09:00 | −1 | Fehler (Meldung prüft TF_FE_06) |

### TF_KO_02 – Zeitformat

| | |
|---|---|
| Bezug | R4 · TZ7 · F02, Q03 |
| Prüfschritte | 1. Zeittext aus der Tabelle in Minuten seit Mitternacht umrechnen (als Beginn oder als Ende).<br>2. Ergebnis oder Meldung vergleichen. |
| Umsetzung | automatisiert, 2 Methoden, 10 Ausführungen: `ArbeitszeitTests.Minute_…` |

| Eingabe | verwendet als | Soll |
|---|---|---|
| 00:00 | Beginn | 0 |
| 08:00 | Beginn | 480 |
| 23:59 | Beginn | 1439 |
| 24:00 | Ende | 1440 |
| 24:00 | Beginn | Fehler «Zeit bitte als HH:mm eingeben.» |
| 24:01 | Ende | Fehler «Zeit bitte als HH:mm eingeben.» |
| 8:00 | Beginn | Fehler «Zeit bitte als HH:mm eingeben.» |
| 17.00 | Ende | Fehler «Zeit bitte als HH:mm eingeben.» |
| leer | Beginn | Fehler «Zeit bitte als HH:mm eingeben.» |
| fehlt | Beginn | Fehler «Zeit bitte als HH:mm eingeben.» |

### TF_KO_03 – Datum und Wochentag

| | |
|---|---|
| Bezug | R4 · TZ7 · F02, F07 |
| Prüfschritte | 1. Datumstext aus der Tabelle prüfen lassen bzw. Wochentag bestimmen.<br>2. Ergebnis oder Meldung vergleichen. |
| Umsetzung | automatisiert, 3 Methoden, 10 Ausführungen: `ArbeitszeitTests.Datum_…`, `ArbeitszeitTests.Wochentag_…` |

| Eingabe | Soll |
|---|---|
| 2000-01-01 | gültig (untere Grenze) |
| 2099-12-31 | gültig (obere Grenze) |
| 2028-02-29 | gültig (Schaltjahr) |
| 1999-12-31 | Fehler «Bitte ein gültiges Datum zwischen 2000 und 2099 wählen.» |
| 2100-01-01 | Fehler (gleiche Meldung) |
| 2026-02-29 | Fehler (gleiche Meldung), kein Schaltjahr |
| 2026-02-31 | Fehler (gleiche Meldung) |
| 27.11.2026 | Fehler (gleiche Meldung), falsches Format |
| fehlt | Fehler (gleiche Meldung) |
| Mo 02.11.2026 / So 01.11.2026 | Wochentag 0 / 6 (Reihenfolge der sieben Tageswerte im Wochenplan) |

### TF_KO_04 – Tagesberechnung bei Abwesenheiten

| | |
|---|---|
| Bezug | R1 · TZ4, TZ5 · F08, F11 |
| Prüfschritte | 1. Tageswert mit Tagesplan, Arbeit und Abwesenheitsart aus der Tabelle berechnen (Entscheidungstabelle).<br>2. Soll, Gutschrift und Differenz vergleichen. |
| Umsetzung | automatisiert, 4 Methoden, 11 Ausführungen: `ArbeitszeitTests.Berechne_…` |

| Tagesplan | Arbeit | Abwesenheit | Soll | Gutschrift | Differenz |
|---|---|---|---|---|---|
| 8:00 h | 0 | keine | 8:00 h | 0 | −8:00 h |
| 8:00 h | 0 | Ferien | 8:00 h | 8:00 h | 0 (Abnahmebeispiel F11) |
| 8:00 h | 0 | Krankheit | 8:00 h | 8:00 h | 0 |
| 8:00 h | 0 | Unbezahlter Urlaub | 0 | 0 | 0 |
| 8:00 h | 0 | Sabbatical | 0 | 0 | 0 |
| 8:00 h | 0 | Gleitzeitabbau | 8:00 h | 0 | −8:00 h (Abnahmebeispiel F11) |
| 0 (planfrei) | 0 | keine / Ferien / Gleitzeitabbau | 0 | 0 | 0 |
| 0 (planfrei) | 2:00 h | keine | – | – | +2:00 h |
| 4:48 h (60 %-Tag) | 5:00 h | keine | – | – | +0:12 h |

### TF_KO_05 – Lohnblatt-Beispiele

| | |
|---|---|
| Bezug | R1 · TZ5 · F19, F20, F21 |
| Prüfschritte | 1. Lohn mit Lohnmodell, Ansatz, Minuten und Beträgen aus der Tabelle berechnen.<br>2. Grundlohn, Brutto und Netto vergleichen. |
| Umsetzung | automatisiert, 4 Methoden, 4 Ausführungen: `LohnTests.Berechne_…` |

| Fall | Eingabe | Soll |
|---|---|---|
| Abnahmebeispiel F21 | Stundenlohn CHF 30.00, 480 min (7:30 h Arbeit + 0:30 h Gutschrift), Zulage 20.00, Abzug 35.00 | Grundlohn 240.00, Brutto 260.00, Abzüge 35.00, Netto 225.00 |
| wie TF_AB_03 | Stundenlohn CHF 30.00, 2370 min, Zulage 100.00, Abzug 85.20 | Grundlohn 1185.00, Netto 1199.80 |
| Monatslohn | Monatslohn CHF 5200.00, 1234 min | Grundlohn 5200.00 (unabhängig von den Minuten) |
| negative Korrektur | Monatslohn CHF 5000.00, Korrektur −500.00 | Brutto 4500.00 (nur die Korrektur darf negativ sein) |

### TF_KO_06 – Rundung

| | |
|---|---|
| Bezug | R1 · TZ5 · F19 · Annahme Testkonzept Kap. 4: «auf Rappen runden» = 0.01 |
| Prüfschritte | 1. Grundlohn im Stundenlohn mit Ansatz und Minuten aus der Tabelle berechnen.<br>2. Gerundeten Betrag vergleichen. |
| Umsetzung | automatisiert, 1 Methode, 4 Ausführungen: `LohnTests.Berechne_Stundenlohn_RundetEinmalKaufmaennischAufRappen` |

| Ansatz | Minuten | Rechnung | Soll |
|---|---|---|---|
| 33.33 | 47 | 33.33 × 47 ÷ 60 = 26.1085 | 26.11 |
| 30.00 | 1 | 30.00 × 1 ÷ 60 = 0.50 | 0.50 |
| 0.03 | 10 | 0.03 × 10 ÷ 60 = 0.005 | 0.01 (kaufmännisch aufrunden) |
| 0.09 | 10 | 0.09 × 10 ÷ 60 = 0.015 | 0.02 |

### TF_KO_07 – Ungültige Beträge

| | |
|---|---|
| Bezug | R1, R4 · TZ5, TZ7 · F19, F20 |
| Prüfschritte | 1. Lohn mit den Werten aus der Tabelle berechnen.<br>2. Ergebnis oder Meldung vergleichen. |
| Umsetzung | automatisiert, 6 Methoden, 9 Ausführungen: `LohnTests.Berechne_…` |

| Eingabe | Soll |
|---|---|
| Monatslohn CHF 1 000 000.00 | gültig, Netto 1 000 000.00 (obere Grenze) |
| Monatslohn CHF 0.00 | gültig, Netto 0.00 |
| Stundenlohn, Ansatz CHF 1 000 000.01 | Fehler (über der Obergrenze) |
| Stundenlohn, Ansatz CHF 30.005 | Fehler (drei Dezimalstellen) |
| Stundenlohn, Ansatz CHF −0.01 | Fehler (negativ) |
| Zulage CHF −1.00 | Fehler (negativ) |
| CHF 30.00/h, 60 min, Sozialbeiträge 30.01 | Fehler «Abzüge oder Korrekturen übersteigen den Bruttolohn.» |
| CHF 30.00/h, 60 min, Sozialbeiträge 30.00 | gültig, Netto genau 0.00 |
| Lohnmodell «Akkordlohn» | Fehler «Lohnmodell unbekannt.» |

## Abdeckung

### Risiken

| Risiko | Prio | Testfälle |
|---|---|---|
| R1 Abrechnung falsch | 1 | TF_AB_01–06, TF_KO_04–07 |
| R2 Fremde Daten sehen oder ändern | 1 | TF_RR_01–11, TF_MA_08 |
| R3 Zeiterfassung fehlerhaft, Buchungen gehen verloren | 1 | TF_ZE_01–08, TF_KO_01 |
| R4 Fehleingaben unklar gemeldet | 2 | TF_FE_01–08, TF_KO_01–03, TF_KO_07 |
| R5 Langsam oder instabil bei gleichzeitiger Nutzung | 2 | TF_LA_01–02 |
| R6 Abgeschlossene Monate änderbar, Änderungen nicht nachvollziehbar | 2 | TF_MA_01–10 |
| R7 Homeoffice oder unterwegs eingeschränkt | 3 | TF_MO_01 |

### Anforderungen aus dem Pflichtenheft

Jede Anforderung hat mindestens einen Testfall oder steht mit Begründung unter «Nicht getestet» im Testkonzept (Kap. 1). Die Spalte «Nicht abgedeckt» nennt Teile, die bewusst offen bleiben.

| Kennung | Anforderung | Testfälle | Nicht abgedeckt |
|---|---|---|---|
| F01 | Arbeitszeit buchen | ZE_01–05, RR_02, FE_02, FE_03, MA_01, MA_02 | – |
| F02 | Zeiten minutengenau prüfen | FE_01, FE_05, FE_06, ZE_08, KO_01–03 | – |
| F03 | Buchungskonflikte erkennen | FE_01, FE_04, LA_01, ZE_07, AB_06, MA_01, MA_02 | – |
| F04 | Stempeluhr bedienen | ZE_06, ZE_07 | – |
| F05 | Über Mitternacht buchen | ZE_08 | Aufteilen beim Stoppen über Mitternacht (Testkonzept Kap. 1) |
| F06 | Journal und Übersicht | ZE_01, AB_01, KO_01 | Filter nach Projekt und Tag (nur Oberfläche) |
| F07 | Wochenplan datieren | AB_02, AB_04, KO_03 | Abweisung vor Eintritt oder im abgeschlossenen Monat |
| F08 | Zeitkonto berechnen | ZE_01, AB_02, AB_03, KO_04 | – |
| F09 | Abwesenheit beantragen | AB_03, AB_05, RR_09, MA_03, MA_06 | übrige unzulässige Zeiträume |
| F10 | Über Anträge entscheiden | AB_03, AB_05, AB_06, RR_09 | Ablehnen, Widerrufen |
| F11 | Abwesenheitsarten verrechnen | AB_03, AB_04, KO_04 | – |
| F12 | Persönliche Monatsauswertung | AB_02, AB_03, RR_01 | Druck, CSV-Export (Testkonzept Kap. 1) |
| F13 | Zeitmonat abschliessen | RR_04, MA_01–09 | Abschluss mit laufender Stempeluhr (nur im laufenden Monat möglich, der nicht abschliessbar ist) |
| F14 | Abschluss wieder öffnen | MA_04, MA_05, MA_09 | – |
| F15 | Projektstunden auswerten | AB_01, RR_03, RR_05–08 | – |
| F16 | Projekte und Leitung verwalten | RR_11, FE_03 | Projektleitung zuweisen und wechseln |
| F17 | Änderungen nachvollziehen | MA_10, RR_01 | Begrenzung auf 50 Einträge |
| F18 | Stundenliste erstellen | AB_03, RR_03, RR_07, LA_02 | Druck, CSV-Export (Testkonzept Kap. 1) |
| F19 | Grundlohn bestimmen | AB_03, AB_04, KO_05–07 | – |
| F20 | Auszahlungsbetrag berechnen | AB_03, AB_04, KO_05, KO_07 | – |
| F21 | Lohnblatt speichern und ausgeben | AB_03, AB_04, MA_05, RR_03, RR_10 | Druckansicht (Testkonzept Kap. 1) |
| F22 | Konten anlegen | RR_08, alle Testpersonen g04.… (Vorbereitung) | Prüfung von Login und Anfangssaldo |
| F23 | Anmeldung und Kontowechsel | ZE_02, FE_07, MO_01 | Passwortwechsel |
| Q01 | Sitzungen und Zugang schützen | FE_07, FE_08 | Sitzungsablauf nach 12 h (Testkonzept Kap. 1) |
| Q02 | Rechte serverseitig durchsetzen | RR_01–11, MA_08 | – |
| Q03 | Bedienung am Gerät | FE_01, FE_02, FE_06, KO_02, MO_01 | – |
| Q04 | Lokal und offline betreiben | – | nicht getestet (Testkonzept Kap. 1) |
| Q05 | Mehrere Geräte verbinden | MO_01 | Einrichtung Zertifikat/VPN (Testkonzept Kap. 1) |
| Q06 | Gleichzeitige Änderungen konsistent | ZE_02, ZE_05, FE_05, LA_01, LA_02 | – |
| Q07 | Ausgangsstand und Sicherung | – | nicht getestet (Testkonzept Kap. 1) |
| Q08 | Bestehende Daten, Entwicklungsbetrieb | KO_01–07 (Berechnungsregeln ohne Webzugriff testbar), jeder lokale Testlauf (eigener Datenordner, freier Port, Start ohne Browser) | Übernahme älterer Datenbestände (Testkonzept Kap. 1) |
