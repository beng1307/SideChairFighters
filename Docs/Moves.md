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
- MOVE-010 · Beide Kämpfer können vorwärts, rückwärts, seitwärts und diagonal über die gesamte Ringfläche gehen. Links und rechts beziehen sich auf die eigene Blickrichtung. Beschleunigung, Bremsen, Trägheit, Bodenhaftung, Balance, Ausdauer und Profil beeinflussen die Ausführung.
- MOVE-011 · Der Kämpfer kann sein Gegenüber umkreisen, sich kontrolliert zu ihm drehen oder auf Befehl stoppen. Die selbsttätige Ausrichtung löst keine Schritte oder Angriffe aus.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| MOVE-001 bis MOVE-003 | geprüft im PlayMode | Echte Faust- und Fußkontakte im PlayMode. | Die Gerade ist 0,18 s aktiv. Verzögerung mit echten Steam-Konten offen. |
| MOVE-004 bis MOVE-008 | geprüft im PlayMode | Griff, beidseitiges Lösen, Deckung, Rückzug und erneute Annäherung im PlayMode. | Manuelle Spielprobe am Ringrand offen. |
| MOVE-009 | geprüft im PlayMode | Ein temporärer Katalog führt „Linke Gerade“ über Parser, Binärpaket und Host-Prüfung mit der linken Hand aus. | Kein gesprochener Test dieser Variante. |
| MOVE-010 | geprüft im PlayMode | Beide Figuren gingen gemeinsam in jede Ecke. Ein diagonaler Rückzug wich dem Haken aus. | Die Langzeitabstimmung mit zwei Spielern steht aus. |
| MOVE-011 | geprüft im PlayMode | Beide Figuren kreisten gleichzeitig und bremsten auf Stopp- und Drehbefehl. Zwei Bögen einer Figur führten zum Seitenwechsel. | Die Länge des Bogens ist fest, der Winkel hängt vom Abstand ab. |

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
| step.in / step.out | 0,05 / 0,28 / 0,12 | 0 | Vor oder zurück, bis zu 0,56 m |
| step.left / step.right | 0,05 / 0,28 / 0,12 | 0 | Seitwärts nach links oder rechts |
| step.in_left / step.in_right | 0,05 / 0,28 / 0,12 | 0 | Diagonal nach vorn |
| step.out_left / step.out_right | 0,05 / 0,28 / 0,12 | 0 | Diagonal zurück |
| move.circle | 0,06 / 1,36 / 0,14 | 0 | Bogen von 2,40 m nach links um das Gegenüber, kostet 12 |
| move.face | 0 / 0,34 / 0,06 | 0 | Abbremsen und aktiv zum Gegner drehen, kostenlos |
| move.stop | 0 / 0,10 / 0,06 | 0 | Abbremsen, kostenlos |

### Stand, Richtung und Drehung

Rot startet in Richtung +X, Blau in Richtung −X. Zu Beginn eines Schritts bestimmt die Blickrichtung die Vorwärtsachse. Links ist ihr Kreuzprodukt mit der Hochachse, anfangs für Rot +Z und für Blau −Z. Die Kamera kann diesen Bezug nicht verändern. Auch diagonale Schritte sind 0,56 m lang und kosten vier Ausdauer. Der Kreis folgt pro Tick einem Bogen um das aktuelle gegnerische Standziel. Bei 1,36 m Abstand zu einem ruhenden Ziel sind das rund 101°. Weitere Befehle erlauben einen Seitenwechsel.

Die tatsächliche Lage der Oberkörper bestimmt, wohin sich die Figuren drehen. Das Grundtempo beträgt 180°/s, bei `move.face` 390°/s. Beim Ausholen wird die Richtung für den [Angriff](Combat.md) festgelegt. Erst während der Erholung dreht sich die Figur wieder mit. `move.stop` und `move.face` dürfen unterbrechbare Bewegungen abbremsen. Die ursprünglichen Kosten bleiben abgezogen. Nach einem Fehlschlag ist vor dem nächsten Versuch Erholung nötig.

### Antrieb und Grenzen

Phasendauern werden durch das [wirksame Tempo](Fighters.md) geteilt und auf ganze Physikschritte aufgerundet. Bei Bewegung senkt Müdigkeit das Tempo auf 73 Prozent. Gleichgewichtsverlust kann das Bewegungstempo um bis zu 25 Prozent und die Drehgeschwindigkeit um bis zu 30 Prozent verringern. Die Geschwindigkeitskurve steigt zunächst linear an und flacht am Ende durch Bremsen ab. Pro Tick integriert der Host den Weg beider Standziele, bevor er den nach innen gerichteten Anteil bei Annäherung unter 1,17 m begrenzt. Die Standziele bleiben in X und Z innerhalb von ±3,49 m. Die [Ringgrenzen](ArenaAndCamera.md) fangen die tatsächlichen Körper ab.

Der Standpunkt ist das Ziel der [Ragdoll-Federn](Ragdolls.md). Die dynamischen Körper folgen mit Trägheit und Reibung. Die Füße heben abwechselnd ab und schwingen in Bewegungsrichtung. Nur die Stellung auf der Bodenfläche wird geführt. Schwerkraft und Stürze bleiben Teil der Physik.

## Ändern und erweitern

Im [Katalog](../My%20project/Assets/SideChairFighters/Data/Rules/FightCatalog.asset) steuern `rules.turnRate`, `faceRate`, `accelerationTime` (0,08 s), `brakingTime` (0,10 s) und `gaitLength` (0,56 m) den Ablauf. Die Zeiten der Bewegungskurve gelten bei Tempo 1. `pose.footLift`, `footSwing` und `soleGrip` bestimmen Fußhebung, Ausschlag und Haftung. Für einen kürzeren Bogen `move.circle.target.z` verkleinern. Ein negatives Vorzeichen kehrt seine Richtung um. Schritte verwenden `target.x` nach vorn und `target.z` nach links, jeweils in Metern.

Für die Erweiterungsprobe im Test eine Kopie von `punch.quick` anlegen. Kennung `punch.jab_left`, Technik `Punch`, Gliedmaße `LeftHand`, Kosten 9, Schaden 7, Impuls 18, Ziel (0,94 / 1,71 / 0,07) m. Das Beispiel prüft 0,14 / 0,14 / 0,28 s und 0,12 m Annäherung. Der Zielpunkt verwendet X nach vorn, Y über dem Boden, Z als seitlichen Abstand zur Mitte. Für den temporären [Parser](Commands.md) die Zeile `punch.jab_left|Linke Gerade` verwenden. Der Test behält alle Einträge im Arbeitsspeicher. Diese Variante gehört nicht zum ausgelieferten Katalog.

Für eine beauftragte neue Variante dieselben Änderungen im Feld `moves` des Katalogs und in beiden [Sprachdateien](Commands.md) vornehmen. ID mit zwei kleingeschriebenen Teilen und Punkt, maximal 32 Zeichen. Startzustand, Körperpunkt, Zeiten und Trefferereignis validieren. Den Anzeigenamen in [DemoGame](../My%20project/Assets/SideChairFighters/Scripts/Core/DemoGame.cs) und die Inhaltsversion beider Builds prüfen. Eine neue Mechanik kann eine eigene Technik, Regel und Pose erfordern.

## Prüfung

Am 27.12.2026 unter Unity 6000.7.0f1 auf Windows im [PlayMode](../My%20project/Assets/SideChairFighters/Tests/PlayMode/CombatPhysicsTests.cs) geprüft. Die Gerade traf in allen neun Profilpaarungen zu je sechs unterschiedlichen Startzeitpunkten im Stand. Die Tests verfolgten außerdem die tatsächlichen Positionen nach dem Umkreisen, beim Anhalten, beim diagonalen Ausweichen und beim Gehen in jede Ecke. In der Testumgebung begrenzen vier Kollisionswände eine 8 × 8 m große Bodenplatte.

Im [EditMode](../My%20project/Assets/SideChairFighters/Tests/EditMode/CombatRulesTests.cs) bestanden alle 29 Regelfälle. Dazu gehören die Schrittrichtungen auf beiden Seiten, Beschleunigung, Bremsung, Drehwinkel und die Richtungssperre während eines Angriffs. Für einen Spieltest erst Blau um Rot kreisen lassen, einen zweiten Bogen anfordern und danach die Gerade auslösen. Die Zwei-PC-Probe steht in [Testing](Testing.md).

## Offene Punkte und spätere Ideen

Die Spielbalance mit zwei Personen bleibt offen. Würfe, Bodenkampf und weitere Technikfamilien bleiben außerhalb dieser Demo.
