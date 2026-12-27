# Aktive Ragdolls

## Soll – vom Nutzer editierbar

- RIG-001 · Beide Kämpfer stehen mit großen Köpfen, kurzen Beinen und runden Fäusten mit Fingerringen sichtbar wackelig. Ohne Befehl bleiben sie mindestens 30 s auf den Beinen und greifen nie an.
- RIG-002 · Dynamische Gliedmaßen reagieren auf Hindernisse, Boden und Gegenwehr. Eine Faust kann ihr Ziel verfehlen. Körperkontakt entscheidet über den Treffer.
- RIG-003 · Nach einem Sturz richtet sich die Figur physisch auf. Ein K. o. beendet die Haltekraft. Der Gast zeigt den Zustand des Hosts.
- RIG-004 · Eigene Modelle und Posen lassen sich austauschen, ohne den Parser, die Befehle oder die Trefferzonen zu ändern.
- RIG-005 · Körperformen, Massen, Schwerpunkt, Gelenkgrenzen und Bewegungsziele passen zu den neuen Figuren. Auch beim Drehen und Kreisen bleiben die Körper dynamisch.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| RIG-001 | geprüft im PlayMode | 1.500 Schritte mit Wackeln, Bodenkontakt, stabiler Beckenhöhe, ohne Aktion oder Schaden. | Langzeitprobe mit zwei Personen offen. |
| RIG-002 | geprüft im PlayMode | Dynamische Kontakte mit beiden Händen und Füßen. Die Erholung nach einem Fehlschlag kostet Zeit. | Unterarme und Fäuste gleiten an gegnerischen Unterarmen und Fäusten vorbei. |
| RIG-003 | geprüft im PlayMode | Sturz mit sinkendem Becken, gesperrte Eingabe, dann wieder stabiler Stand. | Gastdarstellung mit zwei echten Konten offen. |
| RIG-004 | geprüft im EditMode mit eigenen Prefabs | Die [Figuren](Fighters.md) nutzen 15 benannte Modellpunkte und ein gewichtetes Mesh für Bauch, Brust und Kopf. | Kein fremdes Modell eingebunden. |
| RIG-005 | geprüft im PlayMode | Beim gleichzeitigen Kreisen bewegten sich alle 15 Körper je Seite dynamisch, nach dem Bremsen standen beide wieder stabil. | Die gerundeten Außenformen werden angenähert. |

## Technische Umsetzung

Der Host erstellt je Figur 15 dynamische Körper und 14 [Configurable Joints](https://docs.unity3d.com/6000.7/Documentation/Manual/class-ConfigurableJoint.html). [FighterRig](../My%20project/Assets/SideChairFighters/Scripts/Physics/FighterRig.cs) legt Massen, Achsen, Anker und Kollisionsformen einmal beim Start an. Bei Bruno und Toni wiegt das Becken 11 kg, der Torso 12 kg, der Kopf 5 kg und die Glieder je 2 bis 5 kg. Bei Flo sind alle Massen 12 Prozent geringer. Der Beckenschwerpunkt liegt 4,5 cm unter seiner Mitte. Die Winkeldämpfung beträgt 2,7.

Alle eigenen Körper ignorieren einander. Im Gegnerkontakt bleiben Torso, Oberarme, Kopf und Becken für die [Wertung](Combat.md) maßgeblich. Physikschicht 8 ist `SCF Fighter`. Hände und Füße nutzen kontinuierliche dynamische Kollisionsprüfung. Die Sohlen haben 0,83 Haftreibung und 75 Prozent davon als Gleitreibung. Füße nutzen Quader, Kopf und Fäuste Kugeln, die übrigen Körper Kapseln.

| Maße in m | Bruno | Flo | Toni |
|---|---|---|---|
| Standhöhe der Beckenmitte | 0,89 | 0,99 | 0,89 |
| Schulterhöhe | 1,52 | 1,64 | 1,52 |
| Abstand einer Schulter von der Mitte | 0,48 | 0,305 | 0,49 |
| Länge je Armsegment | 0,45 | 0,45 | 0,45 |
| Länge je Beinsegment | 0,43 | 0,47 | 0,43 |
| Kopfradius | 0,40 | 0,318 | 0,40 |
| Torsoradius | 0,44 | 0,295 | 0,44 |

[Stance.Solve, BodyShape und PoseProfile](../My%20project/Assets/SideChairFighters/Scripts/Physics/PoseProfile.cs) erzeugen eine Zielhaltung mit leicht nach außen gebeugten Knien. Die Ellbogen stehen bei den runderen Figuren weiter ab, damit sie am Bauch vorbeikommen. Die gesamte Pose dreht sich um die Hochachse entsprechend der [Blickrichtung](Moves.md). Die Füße schwingen beim Gehen um bis zu 9 cm mit und heben bis zu 11,5 cm ab. Die Hauptbewegungsachse der Gelenke ist lokal Z. Die Winkelgrenzen betragen auf dieser Achse 32° am Torso, 39° am Hals, 85° an den Handgelenken und 112° an den Fußgelenken. Auch X und Y bleiben begrenzt.

Slerp-Antriebe verfolgen die Zielrotation. Positionsfedern reagieren auf Positionsfehler und dämpfen Geschwindigkeit. Die Beschleunigung ist auf 240 m/s², das Antriebsmoment auf 75 Nm begrenzt. Es gibt keine laufende Positionszuweisung an die dynamischen Körper. Die Vorschau im Menü und die interpolierten Gastmodelle haben keine eigene Physik.

Die Stützkraft sinkt mit dem [Gleichgewichtsverlust](Fighters.md). Im Sturz bleibt kurz ein Prozent übrig. Dann steigt die Kraft über 1,15 s geteilt durch Balance schrittweise an. Bei K. o. fallen die Antriebe aus. Ein Rundenwechsel ersetzt die Körper vollständig.

## Ändern und erweitern

1. Im [Modellordner](../My%20project/Assets/SideChairFighters/Prefabs/) z. B. BrunoRed öffnen. Die direkten Kinder heißen Pelvis, Torso, Head sowie Upper, Fore, Hand, Thigh, Shin und Foot jeweils mit Right oder Left. Diese Namen und ihre Ausrichtung beibehalten. Der `SkinnedMeshRenderer` am Wurzelobjekt nutzt Pelvis, Torso und Head in dieser Reihenfolge. Die Gewichte gehen an Hüfte und Hals stufenlos ineinander über. Gesicht, Kleidung und Glieder hängen an den zugehörigen Modellpunkten. Keine Collider oder Rigidbodies im sichtbaren Modell anlegen.
2. Unter `models` im [FightCatalog](../My%20project/Assets/SideChairFighters/Data/Rules/FightCatalog.asset) liegen je zwei Plätze Rot und Blau in der Reihenfolge Bruno, Flo, Toni. Das Setup ergänzt fehlende Plätze mit [FighterModel](../My%20project/Assets/SideChairFighters/Scripts/Fighters/FighterModel.cs). Für eine eigene Variante das Prefab duplizieren und den gewünschten Katalogplatz ändern. Zusätzliche sichtbare Teile wie ein Stirnband unter Head benötigen keine Netzwerkdaten.
3. Für niedrigere Hände `pose.gloveHeight` von 1,53 auf 1,45 m reduzieren. Der zulässige Bereich ist 1 bis 1,85 m. Für weniger Schwanken `headBob` in Metern verkleinern. Die Schlagziele gehören zu den [Moves](Moves.md). Bei geänderter Gelenkgeometrie beide Seiten gegen Fern- und Nahziele prüfen. Andere Knochennamen oder zusätzliche Punkte ändern auch das [Paketformat](Networking.md).

## Prüfung

Im Unity Test Runner [CombatPhysicsTests](../My%20project/Assets/SideChairFighters/Tests/PlayMode/CombatPhysicsTests.cs) starten. Am 27.12.2026 unter Unity 6000.7.0f1 auf Windows bestanden u. a. Stand, Angriff nach einem Seitenwechsel, Sturz, Aufstehen, alle vier Ringecken und Neustarts. Der Standtest prüft Beckenhöhe 0,72 bis 1,12 m, Fußhöhe 0,065 bis 0,16 m und Bewegung des Kopfes über 3 mm. Beim gleichzeitigen Kreisen prüft der Test freie Achsen, dynamische Körper und die Beruhigung der Becken nach dem Bremsen. Nach Änderungen am Modell zusätzlich im normalen Kamerabild auf Lücken an Schulter, Hüfte und Hals und auf sichtbares Durchdringen achten.

## Offene Punkte und spätere Ideen

Die Schulterzone entspricht dem Oberarm. Faustparaden und Fingerkontakte sind nicht Teil dieser Fassung. Am Rand und im Griff bleibt die visuelle Abnahme über zwei Anschlüsse offen.
