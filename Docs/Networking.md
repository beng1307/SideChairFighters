# Spielverkehr und Synchronisation

## Soll – vom Nutzer editierbar

- NET-001 · Beide PCs bestätigen Sitzung, Rolle, Build, Protokoll und Inhalte. Die Sitzung akzeptiert nur den erwarteten Teilnehmer. Ladebestätigung vor gemeinsamem Start.
- NET-002 · Der Host simuliert beide Körper. Gast und Host dürfen nur eine bekannte Aktion für die eigene Figur beantragen. Pro Befehl maximal ein Versuch und ein Ausdauerabzug. Keine alten Tritte nach einer Revanche.
- NET-003 · Der Gast zeigt zeitlich geglättete vollständige Posen einschließlich freier X/Z-Bewegung und gedrehter Körper. Verlorene Zustandsbilder dürfen keine Hand dauerhaft versetzen. Wichtige Ereignisse werden zuverlässig und einmalig verarbeitet. Beide Seiten bekommen denselben Sieger.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| NET-001 | teilweise geprüft | Beidseitiger Handshake und Ladebestätigung in zwei lokalen Prozessen. Falsche Rollen und Kennungen im PlayMode abgewiesen. | Internetstrecke mit zwei Steam-Konten offen. |
| NET-002 | geprüft im PlayMode | Gastschlag, Duplikat, veralteter Befehl, falsche Sitzung und drei Revanchen. | Keine Auswertung realer Internetlatenzen. |
| NET-003 | teilweise geprüft | Veraltete Bilder werden ignoriert. Gemeinsames Ergebnis bei simuliertem Verlust. | Sichtprüfung des Griffs bei echtem Paketverlust offen. |

## Technische Umsetzung

[ILink und DemoVersion](../My%20project/Assets/SideChairFighters/Scripts/Networking/ILink.cs) trennen [Steam](Steam.md) und [lokalen Testtransport](../My%20project/Assets/SideChairFighters/Scripts/Networking/LoopbackLink.cs). Die Verbindung bestimmt den fremden Platz. Der Host empfängt ausschließlich die Wünsche des Gasts. Gastpakete können weder Gesundheit noch Treffermeldungen setzen. Eine lokale Eingabe geht durch denselben CommandGate und FightWorld.TryMove. [MatchSession](../My%20project/Assets/SideChairFighters/Scripts/Match/MatchSession.cs) besitzt die Runde und deren Befehlszähler. Der Gast sendet keine geplanten Aktionen an andere Spieler als den prüfenden Host. Mikrofonton und erkannter Text bleiben lokal.

[Protokoll 3](../My%20project/Assets/SideChairFighters/Scripts/Networking/Protocol.cs) nutzt Little Endian, höchstens 1024 Byte, die vier Bytes SCF1, ein Versionsbyte, ein Typbyte, eine 64-Bit-Sitzung und eine 32-Bit-Runde. [Empfänger](../My%20project/Assets/SideChairFighters/Scripts/Match/MatchMessages.cs) prüfen Länge und Rollen vor Zustandsänderungen. Je Sekunde höchstens 128 eingehende Nachrichten, darunter zwölf Gastbefehle. Gastbefehle älter als 30 oder mehr als acht Physikticks in der Zukunft werden verworfen. Ausbleibende Lebenszeichen beenden die Sitzung nach 15 s, eine ausstehende Ladebestätigung spätestens nach 20 s.

| Nachricht | Übertragung und Wirkung |
|---|---|
| Hello, Ack | Zuverlässig. Beide senden Build, Inhaltskennung und Rolle und bestätigen. Ein Lobbyplatz allein reicht nicht. |
| Ping, Pong | Zuverlässig alle 0,5 s. Das lokale Sendesignal kommt mit dem Host-Tick zurück. Schätzung über die halbe gemessene Laufzeit. |
| Choice, Ready, Seats | Zuverlässige Profilwahl und Freigabe mit Rückbestätigung beider Plätze und Revanchewünsche. |
| Load, Loaded, Start | Zuverlässig. Neue Rundennummer, beide Profile und bestätigter Starttick. |
| Move, Reply | Zuverlässig. Sequenz, geschätzter Eingabetick, stabile ID. Rückgabe mit Sequenz, Aktionsnummer oder Ablehnung und Entscheidungstick. |
| Pose | Unzuverlässig. Vollständiges Bild aus 30 Weltposen und zwei Phasen nach jedem zweiten Host-Tick. |
| Cue, Result, Rematch, Lobby | Zuverlässig. Fortlaufende Ereignisnummer, Art, betroffene Seite und Kontaktzeitpunkt. Ergebnis und Rückkehr entscheidet der Host. |

[PoseBuffer](../My%20project/Assets/SideChairFighters/Scripts/Networking/PoseBuffer.cs) speichert höchstens acht Bilder. Jede Position hat drei vorzeichenbehaftete 16-Bit-Millimeterwerte, jede Rotation vier 16-Bit-Quaternionanteile. 18 Byte Kopf, 4 Byte Tick, 2 Byte Phasen und 420 Byte Posen ergeben 444 Byte. Bei 25 Hz sind das 11.100 Byte/s vor Transportaufwand. Der Gast zeigt das Bild sechs Ticks hinter der geschätzten Hostzeit. Positionen werden linear und Rotationen sphärisch interpoliert. Nach längerer Lücke oder großer Positionskorrektur startet der Puffer neu. Die nächste Runde erhält einen neuen Puffer. Der Gast erzeugt keine eigenen Treffer. DemoGame wartet mit bestätigten Effekten auf den zugehörigen Bildzeitpunkt, höchstens 250 ms. Die Spielregeln bleiben davon unabhängig.

SCF-261227-02 erweitert die zulässigen Zeichenketten im Katalog. Das Nachrichtenformat bleibt bei Protokoll 3. Weder Sprachwahl noch Kamera sind Teil der Pose. Die bisherige Kodierung enthält alle drei Ortskoordinaten und die Rotation jedes Körperpunkts. GuestCircleMovesBothAxesAndReplicatesRotation prüft nach einer Lücke ein vollständiges Bild mit geänderter Position und Drehung sowie die Sperre gegen einen Trainingsstart in der Online-Partie.

## Ändern und erweitern

Für ein weiteres Nachrichtenfeld beide Richtungen und Testpakete anpassen, DemoVersion.Protocol erhöhen und den Handshake mit abweichender Version testen. Eine neue Schlagvariante benötigt lediglich eine zusätzliche gültige Move-ID samt [Katalog und Pose](Moves.md). Lobby und Handshake verwenden dieselbe Inhaltskennung, die der Build aus den Abhängigkeiten der Szene ermittelt.

## Prüfung

27.12.2026 · Unity 6000.7.0f1 auf Windows. 15 [EditMode-Fälle](../My%20project/Assets/SideChairFighters/Tests/EditMode/NetworkTests.cs) und sechs [PlayMode-Fälle](../My%20project/Assets/SideChairFighters/Tests/PlayMode/NetworkPlayTests.cs) einschließlich Gastsieg und Abbruch beim Griff. Messwerte und Wiederholung in [Testing](Testing.md). Der Testtransport bindet TCP ausschließlich an 127.0.0.1, Port 39714. Bei -scf-noise wartet jede Richtung zufällig 25 bis 75 ms. Zwei Prozent der unzuverlässigen Pakete werden im Mittel verworfen. Zuverlässige Nachrichten bleiben in Reihenfolge.

## Offene Punkte und spätere Ideen

Die Schätzung nimmt annähernd symmetrische Laufzeiten an. Tests mit stark asymmetrischem Verkehr, echten Steam-Relays und langen Unterbrechungen bleiben offen. Keine Hostmigration und keine Fremdensuche.
