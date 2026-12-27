# Side Chair Fighters

## Soll – vom Nutzer editierbar

- GAME-001 · Zwei Freunde spielen eine Runde bis zum K. o. Jeder steuert genau eine Figur mit dem eigenen Mikrofon. Gleichzeitige deutsche oder englische Zurufe funktionieren ohne Aktivierungswort, Farbwort oder Namen.
- GAME-002 · Jede Attacke beginnt mit einem Spielerbefehl. Die tölpelhaften Figuren versuchen die Bewegung mit ihrem tatsächlichen Körper. Sie halten selbst das Gleichgewicht, schauen zum Gegner, machen nötige kleine Schritte, kehren in die Grundhaltung zurück und stehen wieder auf. Sie wählen keine eigenen Angriffe oder Taktiken. Die ganze Ringfläche steht für Seitenschritte, Diagonalen und das Umkreisen zur Verfügung.
- GAME-003 · Der Sprecher versteht den Unterschied zwischen einem missverstandenen Ruf, einer abgelehnten Aktion und einem körperlichen Fehlschlag. Beide sehen denselben Sieger und können gemeinsam eine Revanche starten.
- GAME-004 · Der Freund benötigt nur die vollständige Windows-ZIP, Steam, sein Konto und ein Mikrofon. Deutsche und englische Erkennung läuft lokal. Keine Sprachübertragung, laufenden Tokenkosten, externen Sprachdienste oder eigenen Spielserver.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| GAME-001 | teilweise umgesetzt | Zwei Plätze und unabhängige lokale Sprachverarbeitung. Der Gast steuert über den Netzwerkweg seine Seite. | Die gemeinsame Sprachprobe mit echten Konten ist offen. |
| GAME-002 | geprüft im PlayMode | 30 s ohne Angriff, Treffer in beide Richtungen, Luftschlag, Deckung, Griff, Sturz und Aufstehen. | Spielgefühl und Balance mit zwei Personen noch zu prüfen. |
| GAME-003 | teilweise umgesetzt | Lokale Eingangsbestätigung, gesonderte Ablehnung, Ereignisse und übereinstimmendes Testresultat. | Eine gemeinsame Steam-Runde steht aus. |
| GAME-004 | teilweise umgesetzt | Steam-Integration und lokale Erkennung beider Sprachen mit gebündelten Abhängigkeiten. | Letzter Paketstand in [Status](STATUS.md). Prüfung auf dem zweiten Windows-PC offen. |

## Technische Umsetzung

Die [Startszene](../My%20project/Assets/SideChairFighters/Scenes/Ring.unity) enthält Menü, Vorschau und Arena. In der [Lobby](MenuAndLobby.md) kann jeder Bruno, Flo oder Toni wählen, auch dieselbe Figur. Die [Eigenschaften](Fighters.md) bleiben im normalen Spiel verborgen. Rot und Blau kennzeichnen nur die Seiten. Der [Rundenablauf](MatchFlow.md) wartet auf beide Spieler. Der [Host](Networking.md) entscheidet für beide über zulässige Versuche und deren Folgen. 17 [Moves](Moves.md) reichen von der Geraden und dem Haken bis zu Greifen, Lösen und Schritten. [Körper](Ragdolls.md), [Kontakt](Combat.md), [Bild und Ton](HUDAndAudio.md) machen das Ergebnis sichtbar und hörbar.

Die [Charaktere](Fighters.md) und die [Turnhalle](ArenaAndCamera.md) orientieren sich an der bereitgestellten Charakterdesign-PDF. Runde Körper, schlichte Gesichter und gepolsterte Formen sollen auch bei unbeholfenen Bewegungen lesbar bleiben. Im Training am PC wechselt eine Person zwischen den beiden Seiten. Die normale Online-Partie bleibt ein Duell zweier Spieler.

## Ändern und erweitern

Für ein bestimmtes Problem im Spielgefühl die dazugehörige Soll-Zeile ergänzen. Wenn z. B. ein korrekter Ruf zu oft ins Leere geht, zuerst im Mikrofontest die ermittelte Aktion ablesen. Bei falscher Zuordnung [Sprache](Voice.md) und [Aliase](Commands.md) prüfen. Bei richtigem Move im [Katalog](../My%20project/Assets/SideChairFighters/Data/Rules/FightCatalog.asset) das aktive Zeitfenster und die Zielpose mit dem tatsächlichen Kontakt vergleichen. Anschließend wieder denselben Gegenspieler, Startabstand und dieselbe Figur verwenden. Nach einem Schritt zurück muss ein Fehlschlag möglich bleiben.

## Prüfung

Unter Unity 6000.7.0f1 auf Windows am 27.12.2026 bestätigten die [Physiktests](../My%20project/Assets/SideChairFighters/Tests/PlayMode/CombatPhysicsTests.cs) und [Netzwerkproben](../My%20project/Assets/SideChairFighters/Tests/PlayMode/NetworkPlayTests.cs) im PlayMode einzelne Versuche, Folgen, K. o., Gleichstand und Neustarts. Für die gemeinsame Abnahme zuerst „Schlag ihn“ gegen „Block ab“ rufen. Dann „Gib ihm aufs Maul“ und „Kick ihn“ ausprobieren. Zum Schluss mit „Greif ihn“ und „Reiß dich los“ einen Halt erzeugen und beenden. Beide spielen bis zum Ergebnis und bestätigen erneut. Der vollständige Ablauf mit Rollenwechsel steht in [Testing](Testing.md).

## Offene Punkte und spätere Ideen

Die gemeinsame [Steam-Probe](Steam.md), gleichzeitiges Sprechen und die Verständlichkeit der Reaktionen mit zwei Personen bleiben offen. Ein Anruf ist optional und läuft separat. Würfe, Kimura, Bodenkampf, Karriere, Ranglisten, Store, fremde Mitspieler, Zuschauer und ein vollständiger Skillbaum sind zurückgestellt.
