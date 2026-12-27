# Windows-Paket und Übergabe

## Soll – vom Nutzer editierbar

- PKG-001 · Eine private ZIP für beide Windows-x64-PCs enthält Player, Steam, Offline-Modelle für Deutsch und Englisch, Lizenzen und deutsche Kurzanleitung. Nach dem Entpacken ist kein Entwicklungswerkzeug nötig.
- PKG-002 · Menü- und Batchbuild prüfen Pflichtdateien, bauen in einen frischen Ordner und testen die ZIP nach dem Entpacken. Build, Protokoll und Inhalte sind vergleichbar. Keine lokalen Entwicklerpfade in der Lieferung.
- PKG-003 · Nur das Testprofil verwendet App-ID 480. Testdatei und Testkennung sperren einen Depotexport. Kein automatischer Versand oder Upload.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| PKG-001 | geprüft auf einem Windows-PC | Win64-Mono-Paket mit 231 Dateien. Die 39 Sprachdateien entsprechen den Projektdateien. | Zweiter Rechner ohne Unity offen. |
| PKG-002 | geprüft im Batchbetrieb | Privater Player startet aus einem neuen Verzeichnis mit Leerzeichen. Metadaten stimmen mit der laufenden Version überein. | Menüeintrag und Batch teilen den Einstieg. Manuelle Bedienung des Editor-Menüs offen. |
| PKG-003 | geprüft im EditMode | Der Test lehnt die Beispiel-ID, eine fehlende ID und die Testdatei beim Depotziel ab. | Kein produktiver Export beauftragt. |

## Technische Umsetzung

[ProjectVersion](../My%20project/ProjectSettings/ProjectVersion.txt) legt Unity 6000.7.0f1 fest. [Manifest](../My%20project/Packages/manifest.json) und [Lockdatei](../My%20project/Packages/packages-lock.json) verwenden URP 17.7.0 und Input System 6.7.0. Der private Player nutzt Win64 mit Mono, [Steamworks.NET 2025.165.0](Steam.md), Vosk 0.3.45 und die [Modelle vosk-model-small-de-0.15 und vosk-model-small-en-us-0.15](Voice.md).

[DemoSetup.Run](../My%20project/Assets/SideChairFighters/Editor/DemoSetup.cs) prüft Layer 8, 50 Hz, deutsche und englische Aliase, Körperpunkte und Bibliotheken. [FriendTestBuild.Build](../My%20project/Assets/SideChairFighters/Editor/FriendTestBuild.cs) nutzt [BuildPipeline.BuildPlayer](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/BuildPipeline.BuildPlayer.html) ausschließlich mit Ring.unity. ContentStamp übernimmt den Abhängigkeitshash der Szene in die temporäre Build-Szene. Die Compileroption [PathMap](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-options/advanced#pathmap) ersetzt lokale Projektpfade in den Symbolverweisen. Die ursprünglichen Optionen werden anschließend zurückgesetzt.

Der Export prüft das Build-Ergebnis, Fehlerzahl und Arena-Shader vor dem Verpacken. Das Werkzeug erstellt einen eigenen Ordner unter `Build/Players/`, ergänzt Testdatei, build-info.json, [LIESMICH](../Tools/FriendTest/LIESMICH.txt) und [Steam-Lizenzen](../Tools/FriendTest/Steam-NOTICE.txt). Modell- und Sprachlizenzen liegen in StreamingAssets. Nach Kontrolle der komprimierten Unity-Daten in data.unity3d prüft es die entpackte ZIP erneut. Frühere gleichnamige lokale ZIPs werden in den neuen Arbeitsordner verschoben. Nur das Ergebnis in `Build/FriendTest/` mit passender Prüfsumme weitergeben.

## Ändern und erweitern

Für die nächste Verteilung Build in [DemoVersion](../My%20project/Assets/SideChairFighters/Scripts/Networking/ILink.cs) eindeutig erhöhen. Bei Nachrichtenänderungen zusätzlich Protocol erhöhen. Eigene Steam-ID erst nach Zuteilung konfigurieren. Ein regulärer Build mit Test-ID wird absichtlich gesperrt. Der private Build erzeugt steam_appid.txt neben der EXE. Keine Datei im Projektstamm anlegen.

In Unity **Side Chair Fighters > Setup > Validate Demo** und **Side Chair Fighters > Build Private Windows Friend Test**. Alternativ bei geschlossenem Projekt aus dem Repository-Stamm in PowerShell ausführen.

~~~powershell
$unity = "$env:ProgramFiles\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe"
$project = (Resolve-Path '.\My project').Path
New-Item -ItemType Directory -Force Build | Out-Null
& $unity -batchmode -nographics -quit -projectPath $project -executeMethod SCF.FriendTestBuild.Build -logFile "$PWD\Build\FriendTest.log" | Out-Host
if ($LASTEXITCODE -ne 0) { throw 'Build fehlgeschlagen. Build/FriendTest.log prüfen.' }
~~~

## Prüfung

27.12.2026 · SCF-261227-02 · Protokoll 3 · Win64 Mono · Unity 6000.7.0f1. Build und Entpackprüfung bestanden. Im Repository-Stamm prüft `python3 Tools/Validation/package.py Build/FriendTest/SideChairFighters-FriendTest-SCF-261227-02-Win64.zip` Dateiliste, CRC, Metadaten, lokale Pfade, Sprachdateien und SHA-256. Die Prüfsumme steht zusätzlich neben der ZIP und in [STATUS](STATUS.md). Weitere Playerproben unter [Testing](Testing.md).

## Offene Punkte und spätere Ideen

Das Paket ist für private Tests vorgesehen. Die Installation auf einem zweiten PC, mögliche Windows-Warnungen beim Download sowie eine komplette Steam-Partie bleiben zu prüfen. Keine Signierung oder Veröffentlichung durchgeführt.
