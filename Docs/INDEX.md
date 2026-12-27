# Wegweiser

[Stand und Wiedereinstieg](STATUS.md) · [Änderungen](CHANGELOG.md) · [Start](../README.md)

Pfade ab Repository-Stamm. Die längste passende Zuordnung gilt. Die gemeinsame Testanleitung steht in [Testing](Testing.md).

| Bereich | Datei | Quell- und Datenpfade | Tests | Querverweise |
|---|---|---|---|---|
| Spielidee | [GameDesign](GameDesign.md) | `My project/Assets/SideChairFighters/Scenes/` | Zwei PCs | [Combat](Combat.md) |
| Aufbau | [Architecture](Architecture.md) | `My project/Assets/SideChairFighters/Scripts/` `My project/Assets/SideChairFighters/Scripts/Core/` `My project/Assets/SideChairFighters` `My project/Assets/Scenes/` `My project/Assets/Settings/` `My project/Assets/TutorialInfo/` `My project/Assets/Readme.asset` `My project/Assets/InputSystem_Actions.inputactions` | Setup | [MatchFlow](MatchFlow.md) |
| Oberfläche | [MenuAndLobby](MenuAndLobby.md) | `My project/Assets/SideChairFighters/Scripts/Presentation/DemoMenu.cs` | Lobby | [Steam](Steam.md) |
| Steam | [Steam](Steam.md) | `My project/Assets/SideChairFighters/Scripts/Steam/` `My project/Packages/com.rlabrecque.steamworks.net/` `Tools/FriendTest/Steam-NOTICE.txt` | SteamTests | [Networking](Networking.md) |
| Protokoll | [Networking](Networking.md) | `My project/Assets/SideChairFighters/Scripts/Networking/` | NetworkTests | [MatchFlow](MatchFlow.md) |
| Spracherkennung | [Voice](Voice.md) | `My project/Assets/SideChairFighters/Scripts/Voice/` `My project/Assets/StreamingAssets/` `Tools/Voice/` | VoiceTests | [Commands](Commands.md) |
| Sprachbefehle | [Commands](Commands.md) | `My project/Assets/SideChairFighters/Scripts/Commands/` `My project/Assets/SideChairFighters/Data/Languages/` | VoiceTests | [Moves](Moves.md) |
| Aktionen | [Moves](Moves.md) | `My project/Assets/SideChairFighters/Scripts/Moves/` `My project/Assets/SideChairFighters/Data/Moves/` | Combat | [Commands](Commands.md) |
| Kontakt | [Combat](Combat.md) | `My project/Assets/SideChairFighters/Scripts/Combat/` `My project/Assets/SideChairFighters/Data/Rules/` `My project/Assets/SideChairFighters/Data/` | Combat | [Ragdolls](Ragdolls.md) |
| Figuren | [Fighters](Fighters.md) | `My project/Assets/SideChairFighters/Scripts/Fighters/` `My project/Assets/SideChairFighters/Models/` `My project/Assets/SideChairFighters/Data/Fighters/` | Combat | [Combat](Combat.md) |
| Körper | [Ragdolls](Ragdolls.md) | `My project/Assets/SideChairFighters/Scripts/Physics/` `My project/Assets/SideChairFighters/Data/Rigs/` `My project/Assets/SideChairFighters/Prefabs/` | PlayMode | [Fighters](Fighters.md) |
| Ring | [ArenaAndCamera](ArenaAndCamera.md) | `My project/Assets/SideChairFighters/Scripts/Presentation/Arena.cs` `My project/Assets/SideChairFighters/Editor/RingBuilder.cs` `My project/Assets/SideChairFighters/Materials/` | Spielbild | [Ragdolls](Ragdolls.md) |
| Ablauf | [MatchFlow](MatchFlow.md) | `My project/Assets/SideChairFighters/Scripts/Match/` | NetworkTests | [MenuAndLobby](MenuAndLobby.md) |
| Rückmeldung | [HUDAndAudio](HUDAndAudio.md) | `My project/Assets/SideChairFighters/Scripts/Presentation/` | Spielbild | [Combat](Combat.md) |
| Paket | [BuildAndDelivery](BuildAndDelivery.md) | `My project/Assets/SideChairFighters/Editor/` `My project/ProjectSettings/` `My project/Packages/` `Tools/FriendTest/` | Entpacktest | [Steam](Steam.md) |
| Abnahme | [Testing](Testing.md) | `My project/Assets/SideChairFighters/Tests/` `Tools/Validation/` | Unity Test Runner | [BuildAndDelivery](BuildAndDelivery.md) |
| Pflege | [Documentation](Documentation.md) | `Tools/Validation/docs.py` `AGENTS.md` | Negativtest | [Architecture](Architecture.md) |
