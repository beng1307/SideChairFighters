# Anzeige und Spielgeräusche

## Soll – vom Nutzer editierbar

- HUD-001 · Der Sprecher sieht seine erkannte Aktion sofort und erfährt den Grund einer Ablehnung. Der Gegner sieht keine ungeprüften Absichten. Beide sehen Seite, Countdown und bestätigte Ereignisse.
- HUD-002 · Im normalen Spiel keine Werte oder Balken für Kampfeigenschaften. Die Diagnose muss abschaltbar sein. Ein lokaler Mikrofonpegel und der aktuelle Mikrofonstatus bleiben erreichbar. Die Ermüdung soll an der Figur auffallen.
- HUD-003 · Glocke, Luftschlag, Deckung, Treffer, Sturz und K. o. haben deutlich verschiedene Signale. Keine Ansagen aus dem Lautsprecher und kein Treffergeräusch vor Bestätigung des Hosts.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| HUD-001 | teilweise umgesetzt | Lokale Aktionsanzeige und Rückmeldungen des Hosts sind getrennt. Das Ergebnis kommt vom Host. | Latenzwirkung über zwei echte Anschlüsse offen. |
| HUD-002 | teilweise umgesetzt | Die Anzeige enthält Namen und Mikrofonpegel. Die Arme sinken bei Müdigkeit. | Wahrnehmbarkeit bei zwei erschöpften Figuren offen. |
| HUD-003 | implementiert, ungeprüft | Acht eigenständig synthetisierte Klänge. Einstellbare Lautstärke. | Hörprobe am Headset und bei gleichzeitigem Sprechen offen. |

## Technische Umsetzung

[DemoGame.Command](../My%20project/Assets/SideChairFighters/Scripts/Core/DemoGame.cs) zeigt lokal den Namen des erkannten Moves an. Eine spätere Ablehnung wie „Außer Puste“ ersetzt die Meldung. [DemoMenu.Battle](../My%20project/Assets/SideChairFighters/Scripts/Presentation/DemoMenu.cs) zeichnet die Spielerkennungen, Rundensignale und den [Mikrofonpegel](Voice.md). Rot kennzeichnet Übersteuerung ab einem Pegel von 0,98. Die Darstellung verwendet eine zentrierte, auf 1280 × 720 bezogene Fläche. Der [Entwicklermodus](Testing.md) ergänzt Laufzeiten und Eingabehilfen. Das Training schaltet ihn automatisch frei.

Die [Kampfsimulation](Combat.md) meldet die bestätigten Ereignisse an [MatchSession](../My%20project/Assets/SideChairFighters/Scripts/Match/MatchSession.cs). Sie erreichen beide Darstellungen über `DemoGame.ScheduleEffect` und `Effect`. Der Gast wartet vor Ton und Meldung auf die sichtbare Kontaktpose, höchstens 250 ms. Die Ergebniswahl erscheint 1,55 s nach der Entscheidung oberhalb beider Körper. Eine trefferspezifische Randmarkierung erscheint kurz auf der getroffenen Seite. [RingSound](../My%20project/Assets/SideChairFighters/Scripts/Presentation/RingSound.cs) erzeugt beim Start acht einkanalige Clips mit 24 kHz. Der Luftschlag nutzt überwiegend gefiltertes Rauschen. Treffer und Sturz verwenden kurze abfallende Töne. Die Glocke folgt dem bestätigten Rundenstart. Griff und Lösen sind auch akustisch unterscheidbar. Sprache wird weder erzeugt noch übertragen.

F1 schaltet Tastaturhilfe und Testfeld um. F2 zeigt Position, Abstand in der Bodenebene, Phase und letzte lokal erkannte Move-ID. Host und Training zeigen zusätzlich Sollgeschwindigkeit und gemessene Beckengeschwindigkeit in X/Z, Blickvektor, Aktion, Kraftfaktor, Ausdauer, Leben und Balance. Auf dem Gast stammt die Phase aus dem dargestellten Netzwerkbild. F3 projiziert auf der simulierenden Seite die realen Kugeln, Kapseln und Boxen mit [ColliderOverlay](../My%20project/Assets/SideChairFighters/Scripts/Presentation/ColliderOverlay.cs). Gelb kennzeichnet die von ActiveWeapon im Kontaktfenster akzeptierten Hände und Füße. Die Ansicht erzeugt keine eigenen Collider.

## Ändern und erweitern

Die Reglerposition in den Einstellungen wird als `SCF.Volume` zwischen 0 und 1 lokal gespeichert. Ausgangswert ist 0,62. Für eine kürzere Glocke im Aufruf `Tone("bell", …)` die Dauer von 1,05 auf z. B. 0,85 s setzen. Die übrigen Parameter bestimmen Zielfrequenz in Hz, Rauschanteil von 0 bis 1 und Startfrequenz als Faktor. Bei einem neuen Kontaktgeräusch Ereigniskennung, Anzeige, Host-Auslösung und [Netzübertragung](Networking.md) gemeinsam prüfen. Rückmeldungen kurz halten und im kleinsten Zielfenster auf abgeschnittenen Text achten.

## Prüfung

Am 27.12.2026 unter Unity 6000.7.0f1 auf Windows bestätigten [Physiktests](../My%20project/Assets/SideChairFighters/Tests/PlayMode/CombatPhysicsTests.cs) die Ereignisse für Treffer, Block, Fehlschlag, Griff, Freigabe und K. o. [Netzwerktests](../My%20project/Assets/SideChairFighters/Tests/PlayMode/NetworkPlayTests.cs) prüften das gemeinsame Ergebnis beim Gastangriff. Im Windows-Spiel die Gastansicht bei 1280 × 720 anhand von Spielbildern geprüft. Die verspätete Ergebniswahl lässt den Gestürzten sichtbar. Die Hörprobe ist offen. Zur Hörprobe zuerst zurückweichen, dann schlagen, erneut annähern, blocken und einen freien Treffer zulassen. Jeweils Ton, Meldung und betroffene Seite vergleichen. Die Mikrofonprobe getrennt durchführen.

## Offene Punkte und spätere Ideen

Im [Freundestest](Testing.md) prüfen, ob der Luftschlag auch bei niedriger Lautstärke vom Block unterscheidbar bleibt und ob Spielgeräusche bei offenem Mikrofon ungewollte Aktionen auslösen. Integrierter Sprachchat gehört nicht zur Demo.
