# Aktive Ragdolls

## Soll – vom Nutzer editierbar

- RIG-001 · Beide Kämpfer stehen mit großen Köpfen, kurzen Beinen und gepolsterten Fäusten sichtbar wackelig. Ohne Befehl bleiben sie mindestens 30 s auf den Beinen und greifen nie an.
- RIG-002 · Dynamische Gliedmaßen reagieren auf Hindernisse, Boden und Gegenwehr. Eine Faust kann ihr Ziel verfehlen. Körperkontakt entscheidet über den Treffer.
- RIG-003 · Nach einem Sturz richtet sich die Figur physisch auf. Ein K. o. beendet die Haltekraft. Der Gast zeigt den Zustand des Hosts.
- RIG-004 · Eigene Modelle und Posen lassen sich austauschen, ohne den Parser, die Befehle oder die Trefferzonen zu ändern.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| RIG-001 | geprüft im PlayMode | 1.500 Schritte mit Wackeln, Bodenkontakt, stabiler Beckenhöhe, ohne Aktion oder Schaden. | Langzeitprobe mit zwei Personen offen. |
| RIG-002 | geprüft im PlayMode | Dynamische Kontakte mit beiden Händen und Füßen. Die Erholung nach einem Fehlschlag kostet Zeit. | Unterarme und Handschuhe gleiten an gegnerischen Unterarmen und Handschuhen vorbei. |
| RIG-003 | geprüft im PlayMode | Sturz mit sinkendem Becken, gesperrte Eingabe, dann wieder stabiler Stand. | Gastdarstellung mit zwei echten Konten offen. |
| RIG-004 | implementiert, ungeprüft | Austausch über benannte Modellpunkte und Pose im Katalog. | Kein fremdes Modell eingebunden. |

## Technische Umsetzung

Der Host erstellt je Figur 15 dynamische Körper und 14 [Configurable Joints](https://docs.unity3d.com/6000.7/Documentation/Manual/class-ConfigurableJoint.html). [FighterRig](../My%20project/Assets/SideChairFighters/Scripts/Physics/FighterRig.cs) legt Massen, Achsen, Anker und Kollisionsformen einmal beim Start an. Das Becken wiegt 9 kg, der Torso 11 kg, der Kopf 5 kg, die Glieder 2 bis 5 kg. Alle eigenen Körper ignorieren einander. Im Gegnerkontakt bleiben Torso, Oberarme, Kopf und Becken für die [Wertung](Combat.md) maßgeblich. Physikschicht 8 ist `SCF Fighter`. Hände und Füße nutzen kontinuierliche dynamische Kollisionsprüfung. Die Sohlen haben 0,83 Haftreibung und 0,62 Gleitreibung.

[Stance.Solve und PoseProfile](../My%20project/Assets/SideChairFighters/Scripts/Physics/PoseProfile.cs) erzeugen eine Zielhaltung mit gebeugten Knien und Ellbogen aus zwei gleich langen Segmenten pro Gliedmaße. Die Hauptbewegungsachse der Gelenke ist lokal Z. Jede Drehachse hat eine Winkelgrenze. Slerp-Antriebe verfolgen die Zielrotation. Positionsfedern reagieren auf Positionsfehler und dämpfen Geschwindigkeit. Die Beschleunigung ist auf 240 m/s², das Antriebsmoment auf 75 Nm begrenzt. Es gibt keine laufende Positionszuweisung an die dynamischen Körper. Die Vorschau im Menü und die interpolierten Gastmodelle haben keine eigene Physik.

Die Stützkraft sinkt mit dem [Gleichgewichtsverlust](Fighters.md). Im Sturz bleibt kurz ein Prozent übrig. Dann steigt die Kraft über 1,15 s geteilt durch Balance schrittweise an. Bei K. o. fallen die Antriebe aus. Ein Rundenwechsel ersetzt die Körper vollständig.

## Ändern und erweitern

1. Im [Modellordner](../My%20project/Assets/SideChairFighters/Prefabs/) z. B. BrunoRed öffnen. Die direkten Kinder heißen Pelvis, Torso, Head sowie Upper, Fore, Hand, Thigh, Shin und Foot jeweils mit Right oder Left. Diese Namen und ihre Ausrichtung beibehalten, nur die darunterliegenden sichtbaren Geometrien und Materialien ersetzen. Keine Collider oder Rigidbodies im sichtbaren Modell anlegen.
2. Unter `models` im [FightCatalog](../My%20project/Assets/SideChairFighters/Data/Rules/FightCatalog.asset) liegen je zwei Plätze Rot und Blau in der Reihenfolge Bruno, Flo, Toni. Das Setup ergänzt fehlende Plätze mit [FighterModel](../My%20project/Assets/SideChairFighters/Scripts/Fighters/FighterModel.cs). Manuellen Austausch am zugehörigen Prefab vornehmen.
3. Für niedrigere Hände `pose.gloveHeight` von 1,53 auf 1,45 m reduzieren. Der zulässige Bereich ist 1 bis 1,85 m. Für weniger Schwanken `headBob` in Metern verkleinern. Die Schlagziele gehören zu den [Moves](Moves.md). Bei geänderter Gelenkgeometrie beide Seiten gegen Fern- und Nahziele prüfen. Andere Knochennamen oder zusätzliche Punkte ändern auch das [Paketformat](Networking.md).

## Prüfung

Im Unity Test Runner [CombatPhysicsTests](../My%20project/Assets/SideChairFighters/Tests/PlayMode/CombatPhysicsTests.cs) starten. Am 27.12.2026 unter Unity 6000.7.0f1 auf Windows bestanden u. a. Stand, Angriff aus beiden Richtungen, Sturz, Aufstehen, Ringrand und Neustarts. Der Standtest prüft Beckenhöhe 0,72 bis 1,12 m, Fußhöhe 0,065 bis 0,16 m und Bewegung des Kopfes über 3 mm. Nach Änderungen am Modell zusätzlich im normalen Kamerabild auf Lücken an Schulter, Hüfte und Hals und auf sichtbares Durchdringen achten.

## Offene Punkte und spätere Ideen

Die Schulterzone entspricht dem Oberarm. Faustparaden und Fingerkontakte sind nicht Teil dieser Fassung. Am Rand und im Griff bleibt die visuelle Abnahme über zwei Anschlüsse offen.
