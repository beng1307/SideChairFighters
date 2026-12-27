# Ablauf einer Runde

## Soll – vom Nutzer editierbar

- FLOW-001 · Zwei verbundene und bereite Spieler laden dieselbe Arena. Der Host startet erst nach Bestätigung beider Startprofile den Countdown.
- FLOW-002 · Eine Runde läuft bis zum K. o. Beidseitiges K. o. im selben Tick ist unentschieden. Für eine Revanche müssen beide stimmen. Alte Aktionen werden verworfen.
- FLOW-003 · Zurück zur Lobby erhält die Plätze. Bei Austritt oder Verbindungsverlust alle Griffe und Eingaben entfernen. Es gibt keinen Ersatzhost.
- FLOW-004 · Eine Person kann beide Figuren im lokalen Training ohne Mikrofon und ohne Netzwerk wechseln und steuern.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| FLOW-001 | geprüft im PlayMode | Bereit und Laden mit zwei Rollen, Profilwechsel und Countdown getestet. | Zweiter Rechner offen. |
| FLOW-002 | geprüft im PlayMode | Beide erhalten denselben Sieger, drei Revanchen ohne alte Tritte. Gleichzeitiges K. o. im Physiktest. | Längere Internetpartie offen. |
| FLOW-003 | teilweise geprüft | Lobbyrückkehr und Verbindungsabbruch beim Halten im gekoppelten Test. | Abbruch über Steam offen. |
| FLOW-004 | geprüft im PlayMode | Die gespeicherte Szene startet mit zwei wählbaren Plätzen. Deutsch und Englisch steuern unterschiedliche Seiten. Kein Paketversand. | Manuelle Tastaturprobe separat. |

## Technische Umsetzung

[MatchSession](../My%20project/Assets/SideChairFighters/Scripts/Match/MatchSession.cs) wechselt zwischen Home, Lobby, Loading, Countdown, Fighting und Result. Die Ringszene bleibt geladen. Load erstellt pro Runde eine neue FightWorld mit zwei Profilen und neuer Rundennummer. Die Antwort Loaded bestätigt beide Profile. Start wird auf 160 Physikticks in der Zukunft angesetzt. Die ersten 0,2 s lassen Spielraum vor dem dreisekündigen Countdown. Im Countdown stabilisiert der Host beide Figuren. Nur Fighting akzeptiert Aktionen. Finish sichert das Ergebnis. Der Körper fällt weiter. Die Ergebniswahl erscheint nach 1,55 s, damit die Gäste den Sturz sehen. Votes und Ready gehören zur Sitzung und werden beim Rundenwechsel gelöscht.

[MatchMessages](../My%20project/Assets/SideChairFighters/Scripts/Match/MatchMessages.cs) lässt nur den Host die nächste Runde eröffnen. Return und ResetWorld entfernen Kontakt und Griff samt Gastecho. [DemoGame](../My%20project/Assets/SideChairFighters/Scripts/Core/DemoGame.cs) verwirft bei Übergängen lokale Sprachsegmente und wechselt zwischen Vorschau und Kampfwelt. Siehe [Netzwerk](Networking.md) und [Mikrofon](Voice.md).

OpenTraining setzt im Hauptmenü ohne offene Lobby eine lokale Autorität. Ladebestätigung und zweiter Teilnehmer entfallen, der Countdown dauert zwei Sekunden. Beide Seiten nutzen CommandGate, dieselben [Abläufe](Combat.md) und dieselbe PhysX-Welt wie beim Online-Host. Tab wechselt die lokale Seite und leert das Spracheingabefenster. Revanche erfordert im Training nur einen Klick. Verlassen entsorgt die Körper und setzt die Seiten zurück. Eine angenommene externe Steam-Einladung mit Raumbeitritt beendet das Training.

## Ändern und erweitern

Soll der Countdown länger werden, Startversatz in Ticks, Empfängerprüfung, Countdown-Text und StartFight in NetworkPlayTests gemeinsam ändern. Bei Protokolländerungen die Versionskennung anheben. Alle Übergänge auch nach Abbruch testen.

## Prüfung

27.12.2026 · Unity 6000.7.0f1, Windows. Alle sechs [NetworkPlayTests](../My%20project/Assets/SideChairFighters/Tests/PlayMode/NetworkPlayTests.cs) bestanden. Für die verkürzte K. o.-Probe setzt der Test das Leben eines Testprofils auf eins. Die Live-Profile bleiben unverändert. Reale Abnahme nach [Testing](Testing.md).

## Offene Punkte und spätere Ideen

Entscheidend bleibt die [Steam-Prüfung](Steam.md) mit umgekehrten Rollen. Turniere und Best-of-Serien sind zurückgestellt.
