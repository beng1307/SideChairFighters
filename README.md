# Side Chair Fighters

Private Win64-Demo für zwei Steam-Freunde. Bruno, Flo und Toni kämpfen auf einer 8 × 8 m großen Fläche. 17 Aktionen lassen sich auf Deutsch oder Englisch ausrufen. [Beispiele und Richtungen](Docs/Commands.md). Zur [Abnahme](Docs/Testing.md), zum [Projektstand](Docs/STATUS.md) und zu den [bearbeitbaren Bereichen](Docs/INDEX.md).

## Für den Freund mit der ZIP

1. Beide die gleiche ZIP vollständig entpacken und Steam mit verschiedenen befreundeten Konten starten. Beide `SideChairFighters.exe` öffnen. „Spacewar“ ist bei der Test-ID 480 möglich.
2. Headset aufsetzen. **Mikrofon testen** öffnen, Gerät und Sprache wählen, **Aktivieren** klicken und „Schlag ihn“ oder „Punch him“ ausprobieren. Unter **Zurück** geht es ins Hauptmenü.
3. Der Host wählt **Freundesrunde erstellen** und **Freund einladen**. Der Gast nimmt im Steam-Overlay an. Bei fehlendem Overlay sendet der Host den kopierten Code privat. Der Gast wählt **Mit Code beitreten**, **Einfügen**, **Beitreten**.
4. Beide die Figur wählen und **Bereit** klicken. Ab „Los!“ kämpfen. Nach dem K. o. für eine weitere Runde beide **Revanche** anklicken. Die Kurzanleitung steht in [LIESMICH.txt](Tools/FriendTest/LIESMICH.txt).

## Sofort allein spielen

Wähle **Training am PC**, stelle die beiden Figuren ein und klicke **Training starten**. Das funktioniert in Unity und in der entpackten EXE auch ohne Mikrofon. Tab wechselt die aktive Seite. Die andere Figur hält das Gleichgewicht und wendet sich dir zu. Sie greift nur auf deinen Befehl an.

| Eingabe | Wirkung |
|---|---|
| W / S, A / D | Ein Schritt vor / zurück, links / rechts aus Sicht der Figur. Für Diagonalen gleichzeitig drücken. |
| Q / E / X | Umkreisen, zum Gegner drehen, bremsen |
| 1 / 2 / 3 | Gerade, Haken, Frontkick |
| 4 / 5 / 6 | Greifen, lösen, Deckung |
| 7 / 8 | Vor, zurück |
| F1 / F2 / F3 | Eingabehilfe, Werte, Kollisionskörper jeweils umschalten |
| Esc | Mikrofon und Ausstieg. Der Kampf läuft weiter. |

Für einen Test mit Stimme im Hauptmenü unter **Mikrofon testen** das Gerät aktivieren. Dann im Training „Geh nach links“, „Umkreis ihn“ und nach dem Ausrichten „Schlag ihn“ einzeln rufen. Im englischen Modus funktionieren „Move left“, „Circle him“ und „Punch him“.

## Vom Checkout zum ersten Test

1. Im Repository [AGENTS.md](AGENTS.md) und [Status](Docs/STATUS.md) lesen. Unity Hub mit **6000.7.0f1** und Win64-Unterstützung verwenden. Den Ordner `My project` öffnen. Native Win64-Abhängigkeiten und beide Sprachmodelle sind eingecheckt. Unity benötigt beim ersten Import Zugriff auf die Pakete.
2. In Unity **Side Chair Fighters > Setup > Validate Demo** ausführen. **Side Chair Fighters > Play Ring** öffnet [Ring.unity](My%20project/Assets/SideChairFighters/Scenes/Ring.unity) und startet das Spiel. Der normale Play-Knopf spielt die gerade geöffnete Szene, auch wenn noch SampleScene aktiv ist. Steam 480 wird im privaten Player gestartet.
3. Im Test Runner EditMode und PlayMode ausführen. Aus dem Repository-Stamm mit Python 3.9 oder neuer `python3 Tools/Validation/docs.py --self-test` ausführen.
4. **Side Chair Fighters > Build Private Windows Friend Test** erstellt in `Build/FriendTest/` die ZIP samt SHA-256. [Batchbuild](Docs/BuildAndDelivery.md) und [Zwei-Prozess-Test](Docs/Testing.md) beschreiben die automatisierten Wege. Für den Freund genügt die ZIP.

Kein integrierter Sprachchat. Das lokale Modell wertet Rufe auf dem jeweiligen PC aus. Eine Aktion gilt erst nach Bestätigung durch den Host. Der Online-Test mit zwei realen Konten bleibt offen.
