# Ring und Kamera

## Soll – vom Nutzer editierbar

- RNG-001 · Ein heller Ring mit gepolsterten Ecken, Seilen und ruhigem Publikum bildet die Arena. Die Figuren bleiben beim Zurückweichen und beim Sturz im Ring. Der erste Schlag kann aus der Startstellung treffen. Alle vier Seiten und Ecken sind erreichbar, die Fläche bleibt frei.
- RNG-002 · Die perspektivische Kamera zeigt beide Figuren aus leicht erhöhter, schräger Richtung. Stürze und Seitenwechsel bleiben lesbar. Die Kamera folgt ruhig und dreht nicht ständig mit. Vorderseile und Pfosten sollen wichtige Kontakte freigeben.
- RNG-003 · Ring und Umgebung folgen den runden Formen, warmen Farben und matten Materialien der Charakterdesign-PDF. Die Figuren bleiben der Blickfang.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| RNG-001 | geprüft im PlayMode | Vier Wände und ein Boden in der gespeicherten Szene. PhysX-Proben für Ecken, Sturz und Startkontakt. | Die Seile geben mechanisch nicht nach. |
| RNG-002 | teilweise geprüft | Perspektive und Begrenzung des Bildausschnitts für 16:9, 4:3 und 1:1 geprüft. Beide Figuren bleiben bei gegenüberliegenden Ecken im Bild. | Bei Ausrichtung genau in Blickrichtung können sich die beiden Körper kurz überdecken. |
| RNG-003 | umgesetzt | Stilisierte Turnhalle, dreifarbige Seile, gepolsterte Pfosten, weiße Kreismarkierung und Kontaktverschattung. | Keine fotografische Tiefenunschärfe und kein Stoffflaum der Illustration. |

## Technische Umsetzung

[RingBuilder.Create](../My%20project/Assets/SideChairFighters/Editor/RingBuilder.cs) erzeugt die Arena bei fehlender Bindung in [Ring.unity](../My%20project/Assets/SideChairFighters/Scenes/Ring.unity). Die innere Fläche reicht auf X und Z jeweils von −4 bis +4 m. Der Boden liegt bei Y = 0. Die vier Boxen überlappen sich außen an den Ecken. Die Höhe von −0,2 bis 3,8 m hält auch gestürzte Körper zurück. Der [Katalog](../My%20project/Assets/SideChairFighters/Data/Rules/FightCatalog.asset) begrenzt das gewünschte Standzentrum auf ±3,49 m. Der Rest bleibt für die physischen Glieder. Deko, sichtbare Seile und Polster haben keine eigenen Collider.

Die niedrige Plattform trägt eine blaue Matte mit dezenten Nähten und einem hellen Mittelkreis. Rote Eckpolster mit abgerundeten Kanten, Holz, Sandsack, Handtücher, Pokal, Lichterkette und ein abgedunkelter Zuschauerraum rahmen die [Figuren](Fighters.md) ein. Ein warmes Richtungslicht mit weichem Schatten, zwei seitliche Oberlichter und Umgebungslicht beleuchten den Ring. Die URP-Kamera glättet Kanten mit SMAA. Der [Gym-Shader](../My%20project/Assets/SideChairFighters/Materials/Gym.shader) ergänzt den Schlagschatten um weiche Kontaktflächen unter Becken und Füßen. Die andere Variante prüft pro Pixel des Seils oder Polsters den Abstand des Sichtstrahls zu den dahinterliegenden Körperpunkten. Nur störende Teile werden durchsichtig. Die Kollisionswände bleiben unverändert. In der Vorschau verschwindet das vordere Seil. Bei identischen Profilen zeigen farbige Ringe auf der Matte die Seiten an.

[DemoGame.LateUpdate](../My%20project/Assets/SideChairFighters/Scripts/Core/DemoGame.cs) übergibt die lokale oder interpolierte Welt an [Arena.Frame](../My%20project/Assets/SideChairFighters/Scripts/Presentation/Arena.cs). Die Kamera blickt im Kampf mit 32° Neigung und 24° horizontalem Winkel auf die Mitte der Torsi in der Bodenebene plus 1,24 m Höhe. Für alle 30 Punkte bestimmt Arena aus horizontalem und vertikalem Abstand zur optischen Achse, Tiefe, Seitenverhältnis und Sichtfeld die erforderliche Entfernung. Das Ziel nutzt 78 % des Bilds. Eine zweite Berechnung mit 94 % und dem tatsächlich geglätteten Zielpunkt verhindert Abschneiden bei plötzlichem Rückstoß. Der horizontale Grundwinkel bleibt fest. Stehen beide Becken länger als 0,32 s annähernd auf demselben Sichtstrahl, weicht die Kamera um höchstens 26° aus. Die Korrektur nutzt einen geglätteten Winkel relativ zum festen Grundwinkel, damit sie sich nicht aufsummiert. Bei freier Sicht geht sie zurück. Das Ergebnisfenster erhält oben mehr Platz. Hauptmenü und Lobby haben eigene Vorschaupositionen.

## Ändern und erweitern

Am Objekt Ring in der Szene stehen pitch, yaw, fieldOfView (36°), targetOffset, minDistance (7,85 m), maxDistance (22 m), follow (5,8/s), zoomSpeed (3/s), padding (0,52 m) und occlusionAngle (26°, bei 0° ganz fest) zur Verfügung. Beim Verbreitern des Rings gemeinsam die vier Wände, Standgrenze, Kameradistanz und Materialmarkierungen prüfen. Setup erhält die gebundene Arena und ihre Werte.

## Prüfung

[RingSceneTests](../My%20project/Assets/SideChairFighters/Tests/PlayMode/RingSceneTests.cs) lädt die gespeicherte Spielszene im Windows-Editor, misst alle fünf Kollisionsflächen und vergleicht vor und nach dem Framing die Körperpunkte. [CombatPhysicsTests](../My%20project/Assets/SideChairFighters/Tests/PlayMode/CombatPhysicsTests.cs) prüft Bewegungen bis in alle Ecken und Treffer nach einem Bogen. Der lokale [Spielertest](Testing.md) speichert mit `--pictures` Bilder vom Kampf und dem Positionswechsel.

## Offene Punkte und spätere Ideen

Die Lesbarkeit auf zwei verschiedenen Bildschirmen gehört zur [Freundesprobe](Testing.md). Besonders bei langem Halten am Kamerarand oder in einer Ecke auf gegenseitige Verdeckung achten. Weitere Arenen und nachgebende Seile sind zurückgestellt.
