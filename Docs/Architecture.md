# Architektur und Zuständigkeiten

## Soll – vom Nutzer editierbar

- ARC-001 · Das vorhandene Unity-Projekt bleibt auf seiner Editorversion. Fehlende eigene Inhalte lassen sich erneut anlegen. Das Setup erhält Benutzerwerte, GUIDs und fremde Szenen.
- ARC-002 · Spracherkennung, deutsche und englische Formulierungen, Netzwerkprüfung, Kampf und Darstellung sind getrennt. Nur die stabile Move-ID verlässt die lokale Eingabeverarbeitung.
- ARC-003 · Der Host besitzt den verbindlichen Zustand beider Kämpfer. Gleiche Profile dürfen nur unveränderliche Definitionen teilen. Der Gast zeigt geglättete Abbilder. Lokale Tests benutzen denselben Nachrichtenweg.
- ARC-004 · Ein Wechsel zwischen Menü, Lobby und Runde hinterlässt keine doppelten Mikrofonstreams, Callback-Registrierungen, Griffe oder alten Aktionen.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| ARC-001 | geprüft im EditMode | Zwei Setup-Durchgänge mit denselben gebundenen Assets und derselben Szene. | Weitere manuelle Anpassungen im Editor noch ungeprüft. |
| ARC-002 | teilweise umgesetzt | Lokale Erkennung und Parser liefern die Move-ID. Die Kampfregeln lassen sich ohne Steam und Mikrofon ausführen. | Die Kampfregeln liefern Ablehnungsgründe bereits als kurze deutsche Meldungen. |
| ARC-003 | geprüft im PlayMode | Gastangriff über Binärpakete, getrennte Ressourcen und gemeinsames K. o.-Ergebnis im Testtransport. | Die Übertragung über zwei echte Steam-Konten ist offen. |
| ARC-004 | teilweise umgesetzt | Neue Runden erzeugen neue Körper, Befehlssperren und Puffer. Abbruch im Griff räumt beide Testwelten auf. | Mehrere reale Mikrofon- und Steam-Verbindungswechsel noch offen. |

## Technische Umsetzung

Das Repository enthält das Unity-Projekt in `My project`. [Version](../My%20project/ProjectSettings/ProjectVersion.txt) ist 6000.7.0f1. [Pakete](../My%20project/Packages/manifest.json) und [Auflösung](../My%20project/Packages/packages-lock.json) gehören zusammen. Die URP-Vorlage bleibt erhalten. Der private [Build](BuildAndDelivery.md) enthält nur [Ring.unity](../My%20project/Assets/SideChairFighters/Scenes/Ring.unity). [DemoSetup.Run](../My%20project/Assets/SideChairFighters/Editor/DemoSetup.cs) prüft den Datenkatalog, beide Sprachdateien, die Physikschicht, den Zeitschritt und native Abhängigkeiten. `SCF` bildet die Laufzeit. `SCF.Editor`, `SCF.EditMode` und `SCF.PlayMode` bilden eigene Assemblies.

[DemoGame](../My%20project/Assets/SideChairFighters/Scripts/Core/DemoGame.cs) verbindet die Systeme in einer durchgehenden Szene. Der lokale Client baut eine einzige MatchSession auf. Das Menü wechselt Ansichten. Eine Runde lädt neue Körper mit bestätigten Profilen in den vorhandenen Ring.

| Eigentümer | Eingabe und Aufgabe | Ausgabe |
|---|---|---|
| [VoiceInput](../My%20project/Assets/SideChairFighters/Scripts/Voice/VoiceInput.cs) | Lokales Gerät, Ringpuffer, Segmentgrenzen, Erkennung im Hintergrund | Lokales Endergebnis an DemoGame |
| [GermanCommands](../My%20project/Assets/SideChairFighters/Scripts/Commands/GermanCommands.cs) | Deutsche und englische Wortgruppen und Ausschlüsse | Stabile Move-ID oder keine Aktion |
| [ILink](../My%20project/Assets/SideChairFighters/Scripts/Networking/ILink.cs) | SteamLink oder explizit gewählter LoopbackLink für Tests | Lobbyrolle, erwarteter Teilnehmer und Binärnachrichten |
| [MatchSession](../My%20project/Assets/SideChairFighters/Scripts/Match/MatchSession.cs) | Sitzung, [Pakete](../My%20project/Assets/SideChairFighters/Scripts/Match/MatchMessages.cs), Profilwahl, Runde, Starttick und Befehlsprüfung | Angenommene Aktion, Ablehnung, Posen, bestätigte Ereignisse und Ergebnis |
| [FightWorld](../My%20project/Assets/SideChairFighters/Scripts/Combat/FightWorld.cs) | Ein Host verarbeitet zwei FighterState-Instanzen und dynamische Körper bei 50 Hz | Kontaktfolgen und Sieger. Gäste haben nur sichtbare Modelle. |
| [PoseBuffer](../My%20project/Assets/SideChairFighters/Scripts/Networking/PoseBuffer.cs) | Vollständige Körperzustände des Hosts mit 25 Hz | Zeitlich geglättete Gastansicht |
| [DemoMenu](../My%20project/Assets/SideChairFighters/Scripts/Presentation/DemoMenu.cs), [Arena](ArenaAndCamera.md) und [RingSound](HUDAndAudio.md) | Lokaler Gerätezustand, Eingangsbestätigung und verbindliche Spielsituation | Bedienung, Kamera, Meldungen, Ton |

`Update` verarbeitet den Transport und Phasenwechsel. `VoiceInput` liefert nach dem Wechsel bereinigte lokale Ergebnisse. `FixedUpdate` führt beim Host den Spieltakt aus. Physikkontakte beider Seiten werden zusammen ausgewertet. `LateUpdate` richtet die Kamera aus. Beim Rundenwechsel gibt `ResetWorld` die alten Körper, Treffer und Ereignisbindungen frei. Beim Szenenende trennen `OnDestroy` und `Dispose` die Verbindung. `VoiceInput.OnDisable` beendet Aufnahme und Erkennungsarbeit.

Beim [Training](MatchFlow.md) betreibt dieselbe MatchSession die lokale Physik beider Figuren. Tastatur und Parser rufen Submit auf. Die Präsentation liest Weltpositionen und Drehungen der 30 Körperpunkte. Nur in der Vorschau positioniert DemoGame die kinematischen Figuren für die Menükamera. Während einer Runde berechnet der Host die Orientierung relativ zum Gegner. Kamera, persönliche Sprache und Diagnose ändern keine Netzwerkpakete.

## Ändern und erweitern

Ein weiteres Synonym gehört nur in die [passende Befehlsdatei](Commands.md) und ihre Tests. Eine [Bewegungsvariante](Moves.md) benötigt zusätzlich den Katalog und eine Kontaktprobe. Neue Nachrichtentypen gemeinsam in [Protocol](../My%20project/Assets/SideChairFighters/Scripts/Networking/Protocol.cs), Sender, Empfänger und [Netzwerktests](Networking.md) berücksichtigen. Bei inkompatiblen Änderungen Protokoll und Inhaltsversion erneuern und gleichartige Pakete bauen. Bei neuen Datendateien die Pfadzuordnung im [Index](INDEX.md) ergänzen. Wiederholtes Setup darf manuell veränderte Assets nicht zurücksetzen.

## Prüfung

Am 27.12.2026 liefen unter Unity 6000.7.0f1 auf Windows der [Setup-Test](../My%20project/Assets/SideChairFighters/Tests/EditMode/SetupTests.cs) und die [Netzwerkproben](../My%20project/Assets/SideChairFighters/Tests/PlayMode/NetworkPlayTests.cs) erfolgreich. Im Editor `Side Chair Fighters > Setup > Validate Demo` zweimal ausführen. Die Ring-Szene muss genau einmal in den Build-Einstellungen stehen. Katalog, sechs Modelle, Arena und Sprachreferenz müssen erhalten bleiben. Die getrennten Abnahmen und den letzten Paketstand führen [Testing](Testing.md) und [STATUS](STATUS.md).

## Offene Punkte und spätere Ideen

Der lokale Testtransport belegt keine Steam-Verbindung. Reale Gerätewechsel und dieselbe ZIP an zwei PCs bleiben nachzuweisen. Eine spätere zusätzliche Sprache könnte für Meldungen eigene Textschlüssel erhalten.
