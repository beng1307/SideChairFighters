# Ring und Kamera

## Soll – vom Nutzer editierbar

- RNG-001 · Ein heller Ring mit gepolsterten Ecken, Seilen und ruhigem Publikum bildet die Arena. Die Figuren bleiben beim Zurückweichen und beim Sturz im Ring. Der erste Schlag kann aus der Startstellung treffen.
- RNG-002 · Die leicht erhöhte Seitenansicht hält beide Kämpfer bis zum Rand und am Boden im Bild. Vordere Seile verdecken keine wichtigen Kontakte. Keine dauernden Kamerastöße.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| RNG-001 | teilweise umgesetzt | Gespeicherter Ring mit Begrenzungen. Treffer aus der Startstellung sowie Rückzug bis an den Rand im PlayMode geprüft. | Die Tests verwenden einen eigenen Boden und eine Nachbildung der Randbegrenzung. |
| RNG-002 | teilweise geprüft | Die Kamera folgt der Mitte beider Körper. Bei größerem Abstand zoomt sie heraus. | Sichtprüfung sämtlicher Stürze und Seitenverhältnisse offen. |

## Technische Umsetzung

[RingBuilder.Create](../My%20project/Assets/SideChairFighters/Editor/RingBuilder.cs) erzeugt die Arena bei fehlender Referenz für [Ring.unity](../My%20project/Assets/SideChairFighters/Scenes/Ring.unity). Der Boden liegt bei Y = 0. Die festen Seitenwände beginnen bei X = ±4 m. Zwei weitere unsichtbare Begrenzungen halten die Figuren zwischen Z = ±1,175 m. Sichtbare Seile liegen hinter den Kämpfern und an den hinteren Seiten. Die Kamera blickt von der offenen Seite aus negativer Z-Richtung in den Ring. Die Hintergrundfiguren haben keine Kollisionskörper. Der [Katalog](../My%20project/Assets/SideChairFighters/Data/Rules/FightCatalog.asset) setzt einen Startabstand von 1,36 m.

[DemoGame.LateUpdate](../My%20project/Assets/SideChairFighters/Scripts/Core/DemoGame.cs) übergibt die aktuelle Welt an [Arena.Frame](../My%20project/Assets/SideChairFighters/Scripts/Presentation/Arena.cs). Die Kamera nutzt die horizontalen Torso-Positionen beider [Ragdolls](Ragdolls.md), 33° vertikales Sichtfeld und 9° Neigung. Die Blickhöhe liegt im Kampf bei 1,18 m. Für die benötigte halbe Bildhöhe zählt der größere Wert aus 1,90 m und dem halben Abstand plus seitlichem Rand, geteilt durch das Seitenverhältnis. Die Lobby lässt mehr Platz für die Auswahl. Ab 0,92 s nach der Entscheidung zieht sich die Kamera auf 2,65 m halbe Bildhöhe zurück und richtet den Blick auf 2,15 m Höhe. So bleiben beide Figuren unter dem Ergebnisfenster sichtbar. Das Hauptmenü verschiebt den Ausschnitt, um die linke Spalte freizuhalten.

## Ändern und erweitern

Für mehr Raum hinter den Kämpfern das Feld `sideMargin` am Objekt Ring von 1,42 m z. B. auf 1,65 m erhöhen. `height` bestimmt die minimale halbe Bildhöhe. `follow` steuert die Annäherung der Kamera mit dem Standardwert 7,5 pro Sekunde. Werte positiv halten. Die gespeicherte Szene direkt ändern. Das Setup erhält eine bereits gebundene Arena. Beim Verbreitern des Rings die Kollisionswände, [Schrittgrenzen](Moves.md), Kamera und Hintergrund zusammen anpassen.

## Prüfung

Am 27.12.2026 auf Windows mit Unity 6000.7.0f1 bestanden die [PlayMode-Proben](../My%20project/Assets/SideChairFighters/Tests/PlayMode/CombatPhysicsTests.cs) für Startkontakt, Schritte, Sturz und Angriff nach mehrfachem Schritt zurück am Rand. Im 1280 × 720 großen Gastfenster waren Sieger und gestürzte Figur gemeinsam im Ergebnisbild zu erkennen. Die [Szene](../My%20project/Assets/SideChairFighters/Scenes/Ring.unity) blieb beim zweiten Setup gebunden. Im Player beide Seiten nacheinander bis an die gegenüberliegenden Wände bewegen. Danach in einer Ecke einen Sturz herbeiführen und prüfen, dass beide Köpfe, Hände und Füße erkennbar bleiben. Dieselbe Probe mit schmalerem Fenster wiederholen.

## Offene Punkte und spätere Ideen

Die Lesbarkeit auf zwei verschiedenen Bildschirmen gehört zur [Freundesprobe](Testing.md). Weitere Arenen und Zuschauerplätze sind zurückgestellt.
