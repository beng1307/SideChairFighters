# Side Chair Fighters

Private deutsche Win64-Demo für zwei Steam-Freunde. Acht Zurufe, drei Figuren und ein gemeinsamer Ring. Zur [Abnahme](Docs/Testing.md), zum [Projektstand](Docs/STATUS.md) und zu den [bearbeitbaren Bereichen](Docs/INDEX.md).

## Für den Freund mit der ZIP

1. Beide die gleiche ZIP vollständig entpacken und Steam mit verschiedenen befreundeten Konten starten. Beide `SideChairFighters.exe` öffnen. „Spacewar“ ist bei der Test-ID 480 möglich.
2. Headset aufsetzen. **Mikrofon testen** öffnen, **Aktivieren** klicken und „Schlag ihn“ ausprobieren. Unter **Zurück** geht es ins Hauptmenü.
3. Der Host wählt **Freundesrunde erstellen** und **Freund einladen**. Der Gast nimmt im Steam-Overlay an. Bei fehlendem Overlay sendet der Host den kopierten Code privat. Der Gast wählt **Mit Code beitreten**, **Einfügen**, **Beitreten**.
4. Beide die Figur wählen und **Bereit** klicken. Ab „Los!“ kämpfen. Nach dem K. o. für eine weitere Runde beide **Revanche** anklicken. Alle acht Aktionen stehen in [LIESMICH.txt](Tools/FriendTest/LIESMICH.txt).

## Vom Checkout zum ersten Test

1. Im Repository [AGENTS.md](AGENTS.md) und [Status](Docs/STATUS.md) lesen. Unity Hub mit **6000.7.0f1** und Win64-Unterstützung verwenden. Den Ordner `My project` öffnen. Native Win64-Abhängigkeiten und deutsches Modell sind eingecheckt. Unity benötigt beim ersten Import Zugriff auf die Pakete.
2. In Unity **Side Chair Fighters > Setup > Validate Demo** ausführen. [Ring.unity](My%20project/Assets/SideChairFighters/Scenes/Ring.unity) öffnen und Play drücken. Das Hauptmenü und der lokale Mikrofontest sind im Editor verfügbar. Steam 480 wird im privaten Player gestartet.
3. Im Test Runner EditMode und PlayMode ausführen. Aus dem Repository-Stamm mit Python 3.9 oder neuer `python3 Tools/Validation/docs.py --self-test` ausführen.
4. **Side Chair Fighters > Build Private Windows Friend Test** erstellt in `Build/FriendTest/` die ZIP samt SHA-256. [Batchbuild](Docs/BuildAndDelivery.md) und [Zwei-Prozess-Test](Docs/Testing.md) beschreiben die automatisierten Wege. Für den Freund genügt die ZIP.

Kein integrierter Sprachchat. Das lokale Modell wertet Rufe auf dem jeweiligen PC aus. Eine Aktion gilt erst nach Bestätigung durch den Host. Der Online-Test mit zwei realen Konten bleibt offen.
