# Menü und Freundeslobby

## Soll – vom Nutzer editierbar

- UI-001 · Deutscher Start mit Erstellen, Beitreten, lokalem Training, Mikrofontest mit Sprachwahl, Einstellungen, Beenden, Steam-Status und Build. Ein fehlender Dienst lässt einen neuen Versuch zu.
- UI-002 · Die Lobby zeigt zwei farbige Plätze, Steam-Namen und Vorschau. Beide dürfen dieselbe Figur wählen. Änderungen löschen die eigene Bereitschaft. Einladung, Code und Verlassen sind bedienbar.
- UI-003 · Esc öffnet Optionen zum Stummschalten und bestätigten Verlassen. Der Kampf läuft weiter. Ergebnis, Revanche und Rückkehr ohne Programmneustart sind erreichbar. Keine sichtbaren Charakterwerte außerhalb der Diagnose.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| UI-001 | implementiert | Hauptmenü mit Gerätestatus, Training und Statusleiste. Das Mikrofon beginnt ausgeschaltet. | Reale Gerätefreigabe offen. |
| UI-002 | teilweise geprüft | Beide Profilplätze und Bereit-Regeln mit gekoppelten Endpunkten geprüft. Die Lobby zeigt „Verbunden“ erst nach Handshake. | Steam-Einladung mit zweitem Konto offen. |
| UI-003 | teilweise geprüft | Gemeinsames Ergebnis und drei Revanchen im PlayMode geprüft. | Manuelle Bedienprobe für sämtliche Fenster offen. |

## Technische Umsetzung

[DemoGame](../My%20project/Assets/SideChairFighters/Scripts/Core/DemoGame.cs) hält in [Ring.unity](../My%20project/Assets/SideChairFighters/Scenes/Ring.unity) dieselbe Steam- und Mikrofoninstanz. [DemoMenu](../My%20project/Assets/SideChairFighters/Scripts/Presentation/DemoMenu.cs) zeichnet mit Unity IMGUI auf einer skalierten 1280 × 720 Fläche. Hover hebt Schaltflächen hervor. Betätigung sperrt kurz weitere Klicks. Eine offene Steam-Anfrage sperrt neue Starts bis Antwort, Abbruch oder Zeitlimit. Einfügen nutzt die Zwischenablage. [MatchSession](MatchFlow.md) verwaltet die Plätze. Die Vorschau hat keine Kollisionswertung und nutzt die gewählten [Modelle](Ragdolls.md).

„Training am PC“ erlaubt freie Wahl beider Figuren ohne Steam-Verbindung. „Training starten“ startet die [lokale Runde](MatchFlow.md). Die farbigen Markierungen und „DU“ zeigen nach Tab die aktive Seite. Im Menü „Mikrofon testen“ und in den Einstellungen schaltet die Sprachtaste zwischen Deutsch und Englisch um. Während einer Runde führt Esc über „Sprache und Gerät“ dorthin. Ein Ruf im Testfenster löst keine Attacke aus.

## Ändern und erweitern

Für eine zusätzliche Einstellung in DemoMenu.Modal einen freien Bereich reservieren, den lokalen Wert wie SCF.Volume in PlayerPrefs sichern und die Auswirkung im Spiel prüfen. Einstellungen für [Sprache](Voice.md) bleiben lokal. Eine neue Figur benötigt außerdem einen eindeutigen Profilplatz, beide Farbmodelle, Änderung der Profilgrenzen im [Protokoll](Networking.md) und eine neue Inhaltskennung.

## Prüfung

27.12.2026 · Unity 6000.7.0f1 unter Windows, SCF-261227-02. Setup zweimal und NetworkPlayTests bestanden. Mit dem Player „Mikrofon testen“, „Aktivieren“ und „Zurück“ wählen. Vor Rundenstart darf kein Testaufruf kämpfen. In der Lobby Figur wechseln, Bereit zurücknehmen und mit dem zweiten Platz vergleichen. Während der Partie Esc öffnen, den Abbruch zunächst verwerfen. Weitere Befunde und offene Schritte unter [Testing](Testing.md).

## Offene Punkte und spätere Ideen

Zwei Steam-Anzeigenamen, Overlay und tatsächliche Gerätekombinationen auf zwei Windows-PCs prüfen. Eine Controller-Steuerung ist zurückgestellt.
