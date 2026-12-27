# Steam-Freundesrunde

## Soll – vom Nutzer editierbar

- STM-01 · Die private x64-ZIP startet bei laufendem Steam. Nur dieses Testprofil verwendet die Beispiel-ID 480. Das Menü nennt fehlenden Client, fehlende Bibliothek, falsche ID und fehlendes Overlay. Ein Fehlschlag lässt das lokale Mikrofonmenü erreichbar.
- STM-02 · Zwei befreundete Konten betreten genau eine Lobby mit zwei Plätzen. Einladung, vollständige Lobby-ID mit oder ohne `SCF-` und der Startparameter `+connect_lobby` führen zum selben Beitritt. Keine öffentliche Suche. Abbrechen und erneut versuchen muss möglich sein.
- STM-03 · Nur der zweite Spieler der passenden Lobby darf Nachrichten schicken. Beide bestätigen erst die Sitzung. Der Host simuliert beide Kämpfer. Ein Gast kann in der Lobby ersetzt werden. Wenn der Host verschwindet, endet die Sitzung. Sprache bleibt lokal.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| STM-01 | teilweise umgesetzt | Der entpackte Player initialisierte Steam 480 und erstellte eine private Lobby. Das Overlay war deaktiviert. | Erfolgsfall mit aktivem Overlay und zweitem Konto siehe [Testing](Testing.md). |
| STM-02 | teilweise umgesetzt | Codeformat, Startparameter und Ablehnung von fremden Lobbydaten im C#-Test geprüft. | Einladung, Beitritt und volle Lobby mit getrennten Konten noch offen. |
| STM-03 | implementiert, ungeprüft | Nur der festgestellte Mitspieler erhält einen Nachrichtenkanal. Kein Wechsel der Hostrolle. | Reale Relay-Verbindung und Abbrüche noch offen. |

## Technische Umsetzung

[SteamLink](../My%20project/Assets/SideChairFighters/Scripts/Steam/SteamLink.cs) besitzt die Steam-Laufzeit. Eine Instanz ruft `SteamAPI.InitEx`, registriert Callbacks, startet den Relay-Zugang und verarbeitet in `Pump` die Rückmeldungen. `Leave` räumt die Sitzung auf. `Dispose` schließt am Programmende zusätzlich Callbacks und API. Im privaten Player wird das Verzeichnis der EXE während der Initialisierung als Arbeitsverzeichnis verwendet. [Valve zur Initialisierung](https://partner.steamgames.com/doc/sdk/api) und [Beispiel-ID 480](https://partner.steamgames.com/doc/sdk/api/example).

Der Host legt eine `FriendsOnly`-Lobby an. Nur „Freund einladen“ öffnet den [Steam-Einladungsdialog](https://partner.steamgames.com/doc/api/ISteamFriends#ActivateGameOverlayInviteDialog). Der Gast erhält `GameLobbyJoinRequested_t`. Auch `+connect_lobby` und kopierte Codes gehen durch `Join`. Die Anfrage läuft höchstens 15 Sekunden. Währenddessen startet keine zweite. Bei abgebrochenen Anfragen bleibt ein Rückruf zur Bereinigung später Erfolge bis zu 120 Sekunden registriert. [Steam-Lobby-API](https://partner.steamgames.com/doc/api/ISteamMatchmaking).

[SteamLobby](../My%20project/Assets/SideChairFighters/Scripts/Steam/SteamLobby.cs) verarbeitet die Lobby-ID verlustfrei als `ulong` und prüft den Steam-ID-Typ. Die Schlüssel `scf.game`, `scf.host`, `scf.protocol`, `scf.build`, `scf.content`, `scf.session` und `scf.phase` müssen zur Lobby passen. Beim Beitritt müssen beide Konten tatsächlich Mitglieder und Freunde sein, der ursprüngliche Host muss die Lobby besitzen. Nur die Phase `lobby` lässt einen Beitritt zu. Nach Verlassen durch den Gast erneuert der Host die Sitzungskennung. Ein automatisch von Steam bestimmter Ersatzbesitzer übernimmt keine Spielleitung.

[SteamChannel](../My%20project/Assets/SideChairFighters/Scripts/Steam/SteamChannel.cs) verwendet [SteamNetworkingMessages](https://partner.steamgames.com/doc/api/ISteamNetworkingMessages) auf Kanal `0x5343`. Pro Frame werden maximal 32 Nachrichten mit jeweils höchstens 1024 Byte Nutzdaten übernommen. Native Nachrichten werden vor der Übergabe an das Spiel freigegeben. Zustandsbilder dürfen ausfallen, alle anderen Nachrichten gehen zuverlässig heraus. Der [Handshake](Networking.md) folgt nach dem Lobbybeitritt. Erst dann darf „Verbunden“ angezeigt werden.

## Ändern und erweitern

Das [eingebettete Paket](../My%20project/Packages/com.rlabrecque.steamworks.net/package.json) stammt aus dem [offiziellen Tag 2025.165.0](https://github.com/rlabrecque/Steamworks.NET/tree/2025.165.0/com.rlabrecque.steamworks.net), SDK 1.65. Enthalten sind die unveränderte Runtime, Win64-Plugin mit Metadaten, Paketbeschreibung, README und [MIT-Lizenz](../My%20project/Packages/com.rlabrecque.steamworks.net/LICENSE.md). Die mitgelieferten Editorhilfen würden beim Import eine `steam_appid.txt` im Projekt anlegen und Defines ändern. Sie und die Binärdateien anderer Plattformen sind ausgelassen. Ein Update muss Wrapper und DLL zusammen austauschen und den [Verteilungshinweis](../Tools/FriendTest/Steam-NOTICE.txt) aktualisieren.

Für eine eigene Steam-App in [DemoVersion](../My%20project/Assets/SideChairFighters/Scripts/Networking/ILink.cs) die zugeteilte App-ID konfigurieren und die [Buildprüfung](BuildAndDelivery.md) beachten. Im Depot sind 480 und `steam_appid.txt` ausgeschlossen. Wenn sich der Handshake ändert, Protokollversion, Metadatenprüfung und Tests gemeinsam anpassen.

## Prüfung

27.12.2026 · Unity 6000.7.0f1 unter Windows, Stand SCF-261227-01. Das Win64-Plugin ist eine PE32+-DLL mit 319128 Byte. SHA-256 `e6d9bafb9a41e42fba7b21553db49f8719027af3f0deb23ff86cfc44d60e776d`. Die benötigten Exporte für Initialisierung, Lobby, Einladung und Nachrichten sind vorhanden. Mit Unitys Mono-Compiler gegen die importierte Steamworks-Assembly gebaut. 22 von 22 NUnit-Fällen in [SteamTests](../My%20project/Assets/SideChairFighters/Tests/EditMode/SteamTests.cs) in einem separaten Windows-Mono-Prozess direkt aufgerufen und bestanden. Dieser Test öffnet keine Lobby. Zusätzlich im entpackten Player mit einem aktiven Steam-Konto eine private Lobby erstellt, Sitzungskennung und Codeformat bestätigt und die Lobby wieder verlassen. Keine Einladung ausgelöst.

Zur Wiederholung im Unity Test Runner unter EditMode `SteamTests` wählen. Dann auf zwei Windows-PCs dieselbe ZIP vollständig entpacken. Beide Steam-Konten anmelden und beide EXE-Dateien vor der Einladung starten. „Spacewar“ ist bei 480 möglich. Der Host wählt „Freundesrunde erstellen“ und „Freund einladen“. Danach mit umgekehrten Rollen per Code wiederholen. Bei fehlendem Overlay „Mit Code beitreten“ verwenden. Getrennte Prüfschritte und reale Befunde stehen in [Testing](Testing.md).

## Offene Punkte und spätere Ideen

Die Zwei-PC-Prüfung umfasst auch doppelte Einladungsereignisse, falsche Builds, volle Lobby, Gastwechsel, Spielabbruch und eine erneute Verbindung. Für einen späteren Store-Build ist eine eigene App-ID erforderlich. Öffentliche Suche, automatischer Hostwechsel und Sprachchat bleiben außerhalb der Demo.
