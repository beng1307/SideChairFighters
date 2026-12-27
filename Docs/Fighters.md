# Figuren und verborgene Werte

## Soll – vom Nutzer editierbar

- FIG-001 · Bruno, Flo und Toni sind frei und doppelt wählbar. Rote und blaue Kleidung unterscheiden die Seiten. In der normalen Spielansicht erscheinen weder Werte noch Klassen oder Balken.
- FIG-002 · Jede Seite erhält einen eigenen aktuellen Zustand. Die Werte der gewählten Figur verändern spürbar das Kämpfen. Zusätzliche Modifikatoren sind begrenzt. Es gibt keine dauerhafte Progression.
- FIG-003 · Erholung beginnt nach 0,8 s Pause. Wer vor einem Angriff weniger als 25 Prozent Ausdauer hat, ist langsamer und schwächer. Die Arme sinken, die Figur atmet schneller. Angeschlagene Figuren schwanken.
- FIG-004 · Abgelehnte Versuche kosten nichts. Ein angenommener Versuch kostet einmal, auch beim Fehlschlag.
- FIG-005 · Die Figuren folgen der Vorlage „SideChairFighters-Charakterdesign.pdf“ aus allen Blickwinkeln. Gerundete Körper, schmale schwarze Augen, kurze Mundlinie, charakteristische Shorts, Hände mit Fingerringen und individuelle Accessoires gehören zum Modell. Rote und blaue Akzente auf den Handgelenkbandagen kennzeichnen die Seite und erhalten die Grundfarben der Vorlage.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| FIG-001 | teilweise umgesetzt | Jedes Profil hat zwei Seitenvarianten mit roten bzw. blauen Bändern. | Lesbarkeit bei gleicher Figur und Balance im Freundestest offen. |
| FIG-002 | geprüft im EditMode | Stärkerer Haken bei Bruno, schnellere Erholung bei Flo, getrennte Werte bei gleicher Figur und begrenzte Modifikatoren. | Langzeitabstimmung offen. |
| FIG-003 | teilweise umgesetzt | Erholungspause und Müdigkeit vor dem Abzug geprüft. Die Pose reagiert auf Ausdauer und Leben. | Die Sichtbarkeit der Ermüdung im normalen Spielbild ist noch zu beurteilen. |
| FIG-004 | geprüft im EditMode und PlayMode | Zweite Aktion in laufender Bewegung abgelehnt. Gastschlag im Testtransport einmal gewertet. | Partie über zwei Steam-Konten offen. |
| FIG-005 | geprüft im EditMode und teilweise unter Windows | Drei 3D-Modelle mit eigenen Proportionen und Kopfschmuck. Bruno und Flo im Windows-Spielbild geprüft. | Vereinfachte Stoffoberflächen, Gelenke und Griffpose. |

## Technische Umsetzung

Die Ausgangswerte für die Profile stehen im [FightCatalog](../My%20project/Assets/SideChairFighters/Data/Rules/FightCatalog.asset). Die Profil-ID im [Netzwerk](Networking.md) ist fest an das jeweilige Feld gebunden. Beim Rundenstart kopiert [FighterState](../My%20project/Assets/SideChairFighters/Scripts/Combat/FighterState.cs) die wirksamen Werte von [FighterProfile.Effective](../My%20project/Assets/SideChairFighters/Scripts/Fighters/FighterProfile.cs). Der Gast wählt nur eine vorhandene ID. Gesundheit, Ausdauer, Timer und verbrauchte Treffer gehören dem Host pro Seite.

| ID | Name | Leben | Ausdauer | Erholung je s | Schlag | Tritt | Griff | Tempo | Balance |
|---|---|---|---|---|---|---|---|---|---|
| 0 | Bruno | 120 | 85 | 9 | 1,28 | 0,95 | 1,18 | 0,85 | 1,15 |
| 1 | Flo | 90 | 125 | 16 | 0,90 | 1,18 | 0,90 | 1,18 | 0,90 |
| 2 | Toni | 100 | 100 | 13 | 1 | 1 | 1 | 1 | 1 |

- Schlag-, Tritt- und Griffkraft werden mit 1 plus `strengthModifier` multipliziert. Der Modifikator ist auf −0,20 bis +0,20 begrenzt und standardmäßig null.
- Für Schlag und Tritt gilt Basiswert mal wirksame Kraft, für Schaden und Impuls gleichermaßen. Unter 25 Prozent eigener Maximalausdauer beim Start sinkt der Faktor auf 67 Prozent, das Tempo auf 73 Prozent. Deckung lässt bei frontalen Schlägen 30 Prozent durch. Der Griff hat seine eigene [Haltekraft](Combat.md).
- Beispiel mit Bruno und 30 Ausdauer. Er hat vor dem 26 Punkte teuren Haken mehr als 21,25 Ausdauer. Er trifft ohne Müdigkeitsabzug mit 18 × 1,28 = 23,04 Schaden. Bei Deckung bleiben 6,912. Die restlichen vier Ausdauer regenerieren nach der Pause mit neun pro Sekunde. Die Gesundheit sinkt bis null. Ausdauer bleibt zwischen null und dem Profilmaximum.
- Das Modell senkt müde die Fäuste um 0,32 m und wippt schneller. Sinkendes Leben vergrößert den Schwankwinkel. Der Gleichgewichtsverlust steigt um Schaden geteilt durch Balance, sinkt um 6 mal Balance je Sekunde und führt beim Schwellwert 24 zum Sturz. Die Dauer des Aufrichtens wird ebenfalls durch Balance geteilt.
- Müdigkeit drosselt auch das Schritttempo. Die Bewegungssteuerung skaliert das Tempo zusätzlich mit dem Gleichgewicht auf 75 bis 100 Prozent. Die Drehung und der Weg über die Ringfläche sind unter [Kampf](Combat.md) beschrieben.

### Formen und Farben

| Profil | Körper | Shorts | Erkennungsmerkmal |
|---|---|---|---|
| Bruno | Korallrot, breiter Bauch | Weinrot | Zwei gekreuzte Pflasterstreifen auf der Stirn |
| Flo | Sonnengelb, hoch und schmal | Dunkelblau | Zwei geschwungene Sprossen am Scheitel |
| Toni | Mintgrün, rund | Flieder | Cremefarbenes Stirnband mit Neigung zum Hinterkopf |

[FighterSilhouette](../My%20project/Assets/SideChairFighters/Scripts/Fighters/FighterSilhouette.cs) beschreibt Kontur, Farben, Gesichtspositionen und Bekleidung. [FighterMesh](../My%20project/Assets/SideChairFighters/Scripts/Fighters/FighterMesh.cs) formt die Flächen aus Querschnitten. Identische Scheitelpunkte teilen sich eine Normale. Der Editor speichert die 38 erzeugten Meshes unter [Models](../My%20project/Assets/SideChairFighters/Models/). Beide Seiten verwenden dieselben Formen. Für Modelle ohne gebundenes Prefab hält die Laufzeit die erzeugten Meshes gemeinsam im Speicher.

[FighterModel](../My%20project/Assets/SideChairFighters/Scripts/Fighters/FighterModel.cs) kombiniert diese Teile mit den matten Materialien. Die Rippen am elastischen Bund, die hellen Streifen der Shorts und die Handgelenkbandagen sind modelliert. Jede Hand hat drei Finger mit schwarzen Ringen und einen freien Daumen. [FistPose](../My%20project/Assets/SideChairFighters/Scripts/Fighters/FistPose.cs) dreht die Finger abhängig vom Abstand der Hand vor der Brust. Dafür reichen die vorhandenen [Körperpunkte](Ragdolls.md) auf Host und Gast. Die Finger haben keine eigenen Trefferzonen.

## Ändern und erweitern

Für eine weitere Kleidungsvariante das gewünschte Prefab duplizieren, unter `Pelvis` die Materialien von `Shorts` und `Stripe` ersetzen und die Variante im richtigen Katalogplatz zuweisen. Gemeinsam genutzte Materialien vorher duplizieren. Für eine neue prozedurale Form die Kontur in `FighterSilhouette` ergänzen und in `FighterModel` einen eigenen Mesh-Namen vergeben. Das Setup verwendet vorhandene Meshes gleichen Namens weiter. Beim Ändern der Knochenlage die Bindepose des Körpers und die Abstände von Augen, Ohren und Mund gemeinsam prüfen.

Für kräftigere Tritte im Inspector `flo.kick` z. B. von 1,18 auf 1,22 ändern und die Runde neu starten. 15 Basisschaden ergeben dann 18,3 statt 17,7. Die Kräfte liegen über null bis 3, Tempo und Balance zwischen 0,5 und 1,5. `rules.fatigueThreshold` ist ein Anteil, `regenerationDelay` eine Zeit in Sekunden. Den Katalog und die Inhaltsversion beider Spieler synchron halten. Eine neue Figur benötigt eigene Profil-ID, Auswahl, zwei [sichtbare Modelle](Ragdolls.md), Host-Prüfung und Protokolltest.

## Prüfung

Alle sechs [FighterModelTests](../My%20project/Assets/SideChairFighters/Tests/EditMode/FighterModelTests.cs) bestanden im EditMode am 27.12.2026. Sie prüfen die sechs Prefabs, gemeinsam genutzte Meshes, Seitenfarben, Finger und Kopfschmuck. Durch Verschieben des Kopfes und erneutes Berechnen des Meshes wird geprüft, ob der Scheitel folgt, die Oberfläche sich mitbiegt und der Bund stehen bleibt. Beim Vorstrecken der Hand müssen die Finger sich zur Faust drehen.

Die Geometrie aller drei Figuren wurde in Vorder-, Schräg-, Seiten- und Rückansicht aus den gespeicherten Prefabs geprüft. Bei den 38 Meshes waren die Normalen normiert und die Gewichte der Haut gültig. Menü und Kampf der Windows-ZIP zeigten an Bruno und Flo die Gesichter, Finger, Bandagen und Shorts. Für einen eigenen Sichttest in der Lobby zusätzlich zweimal Toni wählen und beim Umkreisen die farbigen Handgelenkbänder vergleichen.

Am 27.12.2026 unter Unity 6000.7.0f1 auf Windows bestanden alle 29 [CombatRulesTests](../My%20project/Assets/SideChairFighters/Tests/EditMode/CombatRulesTests.cs). Der Wechsel von 1,28 auf 1,50 für Brunos Schlagkraft wurde am Datenobjekt geprüft. Die alte Instanz behielt ihren Wert. Der Vergleich am Inspector mit sichtbarer Reaktion im Spielerbild steht noch aus. Im [PlayMode](../My%20project/Assets/SideChairFighters/Tests/PlayMode/CombatPhysicsTests.cs) traf die Gerade in sechs verschiedenen Standphasen in allen neun Profilpaarungen.

## Offene Punkte und spätere Ideen

Die Bildvorlage zeigt textile Fasern und weiche Verformungen im Griff. Die Echtzeitmodelle vereinfachen diese Details. Finger umschließen den Gegner nur annähernd. An stark gebeugten Knien, Ellbogen und an der Hüfte können sich die gerundeten Teile überschneiden. Die Kampfhaltung hebt die Fäuste höher als in den neutralen Ansichten der Vorlage.

Verständlichkeit ohne Zahlen und Langzeitbalance mit echten Spielern prüfen. Karriere, gespeicherte Punkte und Skillbaum bleiben spätere Ideen.
