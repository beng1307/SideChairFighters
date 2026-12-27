# Bewegungen

## Soll – vom Nutzer editierbar

- MOVE-001 · Eine Gerade führt den rechten Handschuh schnell nach vorn. Ein erlaubter Versuch kostet 12 Ausdauer und trifft höchstens einmal. Basiswert 8 Schaden.
- MOVE-002 · Ein schwerer Haken kommt mit der linken Hand im Bogen. Kosten 26, Schaden 18.
- MOVE-003 · Der Frontkick führt einen Fuß gegen den Körper. Kosten 24, Schaden 15. Ein Lufttritt darf die Figur ins Wanken bringen.
- MOVE-004 · Beide Hände greifen vor. Ein Kontakt am Oberkörper oder Schulterbereich kann kurz festhalten. Kosten 18, kein Schaden.
- MOVE-005 · Eigener Griff oder gegnerisches Festhalten lassen sich auch mit leerer Ausdauer lösen.
- MOVE-006 · Beide Hände bilden kurz eine hohe Deckung. Kosten 8.
- MOVE-007 und MOVE-008 · Ein Schritt vor oder zurück verändert die Reichweite. Jeweils 4 Ausdauer.
- MOVE-009 · Eine zweite Schlagvariante nutzt denselben Ausführer, die Befehlsprüfung und den Nachrichtentyp. Neue deutsche Wörter bleiben in der Sprachdatei.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| MOVE-001 bis MOVE-003 | geprüft im PlayMode | Echte Handschuh- und Fußkontakte im PlayMode. | Die Gerade ist nach Messung 0,18 s aktiv. Verzögerung mit echten Steam-Konten offen. |
| MOVE-004 bis MOVE-008 | geprüft im PlayMode | Griff, beidseitiges Lösen, Deckung, Rückzug und erneute Annäherung im PlayMode. | Manuelle Spielprobe am Ringrand offen. |
| MOVE-009 | geprüft im PlayMode | Ein temporärer Katalog führt „Linke Gerade“ über Parser, Binärpaket und Host-Prüfung mit der linken Hand aus. | Kein gesprochener Test dieser Variante. |

## Technische Umsetzung

[MoveDefinition](../My%20project/Assets/SideChairFighters/Scripts/Moves/MoveDefinition.cs) enthält die stabile ID, Technik, Startzustände, Gliedmaße, Kosten, Basiswerte, Zielpunkt, Annäherung, Zeiten, Unterbrechbarkeit und Ereignis für den Kontaktton. [FightCatalog](../My%20project/Assets/SideChairFighters/Scripts/Combat/FightCatalog.cs) enthält die Ausgangswerte. Der [Katalog der Szene](../My%20project/Assets/SideChairFighters/Data/Rules/FightCatalog.asset) ist die editierbare Instanz. Die Array-Reihenfolge ist für das Netz unerheblich. [FighterState](../My%20project/Assets/SideChairFighters/Scripts/Combat/FighterState.cs) berechnet die Phasen im 50-Hz-Takt des Hosts. [Stance.Solve](../My%20project/Assets/SideChairFighters/Scripts/Physics/PoseProfile.cs) erzeugt die Zielpose. Erst [Kontakt und Regeln](Combat.md) entscheiden über die Wirkung.

| ID | Ausholen / aktiv / Erholung in s | Annäherung in m | Ziel oder Ausführung |
|---|---|---|---|
| punch.quick | 0,14 / 0,18 / 0,28 | 0,15 | Rechte Hand zur unteren Kopfhälfte |
| punch.heavy | 0,32 / 0,18 / 0,55 | 0,15 | Linke Hand mit 0,31 m Bogen |
| kick.front | 0,30 / 0,20 / 0,52 | 0,16 | Rechter Fuß auf Bauchhöhe |
| grab.short | 0,22 / 0,25 / 0,38 | 0,13 | Beide Hände auf Brusthöhe |
| grab.release | sofort | 0 | Löst die Verbindung und startet die Erholung |
| guard.high | 0,10 / 1,10 / 0,18 | 0 | Hände vor dem Kopf |
| step.in / step.out | 0,05 / 0,28 / 0,12 | 0 | Verschiebt die Standmitte um bis zu ±0,56 m |

Phasendauern werden durch das [wirksame Tempo](Fighters.md) geteilt und auf ganze Physikschritte aufgerundet. Zwischen den Standmitten bleiben mindestens 1,17 m. Die äußeren Ziele liegen bei ±3,49 m. Nach einem Fehlschlag ist vor dem nächsten Versuch Erholung nötig.

## Ändern und erweitern

Für die Erweiterungsprobe im Test eine Kopie von `punch.quick` anlegen. Kennung `punch.jab_left`, Technik `Punch`, Gliedmaße `LeftHand`, Kosten 9, Schaden 7, Impuls 18, Ziel (0,94 / 1,71 / 0,07) m. Das Beispiel prüft 0,14 / 0,14 / 0,28 s und 0,12 m Annäherung. Der Zielpunkt verwendet X nach vorn, Y über dem Boden, Z als seitlichen Abstand zur Mitte. Für den temporären [Parser](Commands.md) die Zeile `punch.jab_left|Linke Gerade` verwenden. Der Test behält alle Einträge im Arbeitsspeicher. Diese Variante gehört nicht zum ausgelieferten Katalog.

Für eine beauftragte neue Variante dieselben Änderungen im Feld `moves` des Katalogs und in [Commands.txt](../My%20project/Assets/SideChairFighters/Data/Languages/de/Commands.txt) vornehmen. ID mit zwei kleingeschriebenen Teilen und Punkt, maximal 32 Zeichen. Startzustand, Körperpunkt, Zeiten und Trefferereignis validieren. Den Anzeigenamen in [DemoGame](../My%20project/Assets/SideChairFighters/Scripts/Core/DemoGame.cs) und die Inhaltsversion beider Builds prüfen. Eine neue Mechanik kann eine eigene Technik, Regel und Pose erfordern.

## Prüfung

Am 27.12.2026 unter Unity 6000.7.0f1 auf Windows im [PlayMode](../My%20project/Assets/SideChairFighters/Tests/PlayMode/CombatPhysicsTests.cs) geprüft. Beim ersten Lauf verfehlten zwei Geraden die Wertung. Nach längerer Aktivphase und angehobener Zielpose gelangen beide Schläge. Haken, Fußkontakt, Luftschlag, Deckung, Griff und Testvariante wurden getrennt geprüft. Bei Flo war die Faust in einem Test beim Rückruf der Physik bereits zurückgeprallt. Seit die Vorwärtsgeschwindigkeit zu Schrittbeginn mitgeprüft wird, treffen alle drei Profile in sechs unterschiedlichen Standphasen. Im [EditMode](../My%20project/Assets/SideChairFighters/Tests/EditMode/CombatRulesTests.cs) bestanden zusätzlich die Fälle zu doppelten Kennungen, falscher Gliedmaße, Nullfenster und Sortierung. Die Zwei-PC-Probe steht in [Testing](Testing.md).

## Offene Punkte und spätere Ideen

Die Spielbalance mit zwei Personen bleibt offen. Würfe, Bodenkampf und weitere Technikfamilien bleiben außerhalb dieser Demo.
