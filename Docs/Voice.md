# Lokale Spracherkennung

## Soll – vom Nutzer editierbar

- VOI-001 · Ein lokales Mikrofon pro PC. Das Standardgerät ist vorausgewählt. Nach dem Aktivieren funktionieren freies Zurufen, Gerätewechsel, Pegelanzeige, Übersteuerungswarnung, Stummschalten und optional eine Sprechtaste.
- VOI-002 · Der entpackte Windows-Player erkennt deutsche und englische Rufe lokal. Keine Installation oder Netzverbindung für das Sprachmodul, keine Aufnahme auf Platte, keine Übertragung von Ton oder Transkripten.
- VOI-003 · Pro Äußerung genau ein stabiles Ergebnis. Der Mikrofontest und alte Runden lösen keine spätere Spielaktion aus. Getrennte Wiederholungen derselben Phrase bleiben möglich. Der Pegel beeinflusst den Schaden nicht.
- VOI-004 · Jeder Spieler spricht „Schlag ihn“, „Gib ihm aufs Maul“, „Greif ihn“ und „Kick ihn“ je fünfmal normal und kräftig gemischt. Ziel pro Person sind mindestens 16 richtige von 20, keine doppelte Ausführung und typischerweise weniger als eine Sekunde bis zur sichtbaren Reaktion.
- VOI-005 · Wer die Sprache wechselt, kann alle [Befehle](Commands.md) in der neuen Sprache rufen. Die Auswahl gilt für das eigene Mikrofon. Frühere Äußerungen dürfen dabei keine Aktion auslösen.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| VOI-001 | implementiert, ungeprüft am Mikrofon | Das Menü bietet Windows-Standard, Geräteauswahl, Aktivieren und Leertaste. Die Auswahl bleibt lokal gespeichert. | Gerätewechsel, Berechtigungen und realer Pegel offen. |
| VOI-002 | geprüft mit nativer Win64-Bibliothek und im EditMode | Vosk liest das gewählte Modell aus StreamingAssets. Synthetische Sprache wird vollständig lokal verarbeitet. | Test auf einem zweiten PC offen. |
| VOI-003 | geprüft im EditMode | Ein kurzer Zwischenraum teilt keine Äußerung. Ein Wechsel verwirft auch bereits in Arbeit befindliche Resultate. | Gleichzeitiges Sprechen zweier echter Spieler offen. |
| VOI-004 | offen für echte Sprecher | Getrennter synthetischer Test mit fünf Pegeln bestand. | Keine Mikrofonquote oder Messung bis zur sichtbaren Bewegung vorhanden. |
| VOI-005 | beide Modelle mit synthetischen Signalen geprüft | Zwei getrennte Wortschätze. Ein Sprachwechsel leert den Puffer und ersetzt die Erkennung. Die Auswahl bleibt lokal gespeichert. | Wechsel bei laufendem Mikrofon offen. |

## Technische Umsetzung

[VoiceInput](../My%20project/Assets/SideChairFighters/Scripts/Voice/VoiceInput.cs) hängt einmal am [DemoGame](../My%20project/Assets/SideChairFighters/Scripts/Core/DemoGame.cs) der Szene Ring. Das Mikrofon beginnt stumm. Deutsch ist voreingestellt. Die Auswahl unter `SCF.English` bleibt in PlayerPrefs gespeichert. Beim Sprachwechsel beendet VoiceInput die alte Erkennung samt laufendem Segment und startet ein zuvor aktives Gerät neu. Nach der Aktivierung liest der Hauptthread einen dreisekündigen Unity-Ringpuffer in 20-ms-Blöcken. Bei Rückstand über einer Sekunde oder drohendem Umlauf verwirft er veraltete Daten. Die Geräteabfrage erfolgt alle 1,5 Sekunden. Fällt die Auswahl weg, wird bei einem verfügbaren Ersatz das Standardgerät gewählt. Ohne Gerät endet die Aufnahme. Beim Stummschalten endet der Stream.

[SpeechGate](../My%20project/Assets/SideChairFighters/Scripts/Voice/SpeechGate.cs) mischt die Kanäle auf Mono, rechnet auf 16 kHz und 16-Bit-PCM um und hält 160 ms Vorlauf. Die Schwelle folgt dem Grundgeräusch. Nach 420 ms Ruhe endet ein deutscher Ruf. Englisch wartet 500 ms, damit eine Pause nach „No“ die Verneinung beim getesteten Sprecher mit dem Befehl zusammenhält. Segmente über etwa 4,5 Sekunden verwirft der Filter bis zur nächsten Pause. Bei aktivierter Sprechtaste die Leertaste vor der ersten Silbe drücken und bis zum Ende halten. Beim Loslassen wird der Ruf abgeschlossen. Ab 98 Prozent Spitzenpegel erscheint die Übersteuerungswarnung.

[SpeechWorker](../My%20project/Assets/SideChairFighters/Scripts/Voice/SpeechWorker.cs) besitzt den Erkenner auf einem Hintergrundthread. Je ein wartendes Segment und ein abgeschlossenes Ergebnis sind möglich. Eine neue Generation bei `Flush()` verhindert die Weitergabe laufender alter Erkennungen. Ergebnisse, deren letzte laute Silbe über 1,5 Sekunden zurückliegt, verfallen. Bei jedem Phasenwechsel leert das Spiel die Eingabe. Im Entwicklermodus schätzt „Ton“ die Zeit zwischen dem letzten lauten Audioblock und der lokalen Ergebnisausgabe auf derselben Unity-Uhr. Die [Netzwerkzeiten](Networking.md) kommen zusätzlich hinzu.

[VoskRecognizer](../My%20project/Assets/SideChairFighters/Scripts/Voice/VoskRecognizer.cs) implementiert `ILocalRecognizer` über die [C-Schnittstelle 0.3.45](https://raw.githubusercontent.com/alphacep/vosk-api/v0.3.45/src/vosk_api.h). Das Binding lädt nur das eigene Win64-Verzeichnis und Systembibliotheken. Es prüft die Wörter des gewählten [Sprachkatalogs](Commands.md) im Modell. Die Grammatik enthält auch `[unk]`, Verneinungen und Alltagswörter als mögliche Ausgaben. Der Parser verwirft unbekannte Äußerungen. Nur die Move-ID kann in einer aktiven Runde zum Host gelangen.

## Ändern und erweitern

Die [Sprachdateien](../My%20project/Assets/StreamingAssets/SideChairFighters/Voice/) werden unverändert mitgeliefert. Die beiden [Vosk-Modelle 0.15 für Deutsch und US-Englisch](https://alphacephei.com/vosk/models) unter Apache 2.0 und die vier DLLs der [Win64-Ausgabe 0.3.45](https://pypi.org/project/vosk/0.3.45/#files) liegen samt [Lizenzhinweisen](../My%20project/Assets/StreamingAssets/SideChairFighters/Voice/Licenses/NOTICE.txt) im Repository. Falls die Originaldateien fehlen, ergänzt `python3 Tools/Voice/restore.py` aus dem Repository-Stamm sie aus den SHA-256-geprüften Archiven. Das [Skript](../Tools/Voice/restore.py) überschreibt keine Abweichungen. Bei einem Versionswechsel Archiv-Hashes, Lizenzdateien, Größen in [VoiceFiles.Validate](../My%20project/Assets/SideChairFighters/Scripts/Voice/VoiceFiles.cs) und C-Signaturen prüfen. Die deutsche Modellkonfiguration `ivector/online_cmvn.conf` ist absichtlich leer. Dieselbe Datei im englischen Modell enthält 95 Byte.

Werden zweiteilige Rufe zu früh getrennt, in SpeechGate zunächst `quietFrames` der betroffenen Sprache um zwei Blöcke erhöhen und die zusätzlichen 40 ms nachmessen. Änderungen mit lauten und leisen Stimmen, Raumgeräuschen und zwei unmittelbar wiederholten Rufen gegenprüfen. Sprachvarianten gehören in [Commands](Commands.md).

## Prüfung

Für die ursprüngliche deutsche Fassung wurde am 27.12.2026 die Wiederherstellung mit denselben Archiven zweimal ohne Abweichung ausgeführt. Unity 6000.7.0f1 auf Windows bestand alle 43 [VoiceTests](../My%20project/Assets/SideChairFighters/Tests/EditMode/VoiceTests.cs) im EditMode einschließlich nativer Modellinitialisierung, Lexikon und einer Sekunde synthetischer Stille.

Die erweiterte Fassung bestand am selben Tag 84 von 84 VoiceTests im Windows-EditMode. Die Tests laden beide Sprachkataloge und beide nativen Modelle, prüfen getrennte Pausenschwellen und widersprüchliche Übersetzungen. Das neue englische Modell wurde aus dem Archiv mit der im Wiederherstellungsskript vermerkten SHA-256-Prüfsumme eingespielt. Ein zweiter Abgleich aller 14 Modelldateien ergab keine Abweichungen.

Auf einem Windows-Entwicklungsrechner mit Unity 6000.7.0f1 und installierten deutschen und englischen Windows-Stimmen läuft im Repository-Stamm `Tools\Voice\probe.cmd`. Bei anderem Editorpfad `SCF_UNITY_EDITOR` auf dessen Ordner Editor setzen. Optional als einziges Argument den Ordner `SideChairFighters_Data\StreamingAssets` einer ausgepackten Version übergeben. Die [Probe](../Tools/Voice/VoiceProbe.cs) erzeugt kurzzeitig synthetisches PCM im Arbeitsspeicher. Sie nutzt beide Sprachkataloge aus dem Projekt und benötigt weder Mikrofon noch eine Spielverbindung.

Im ersten Stand mit Microsoft Michael (de-AT) erreichte die Win64-Probe am 27.12.2026 nach Korrektur von „Reiß“ und einer Fehlaktion bei „Danke“ alle 49 Aktionen, verwarf 21 Negativfälle und lieferte keine doppelten Segmente. Die vier synthetischen Kernrufe mit jeweils 0,25-, 0,5-, 1-, 1,5- und 2-fachem Pegel ergaben 20 von 20 Zuordnungen. Ein separater Pfad mit Umlaut und Leerzeichen erforderte die Windows-Pfadkodierung und wurde danach erfolgreich geprüft. Die synthetische Probe erfasst weder Raumakustik noch die reale Eingabelatenz.

Beim ersten entpackten Testexport SCF-261227-01 am 27.12.2026 stimmten alle 25 Sprach-, Modell- und Lizenzdateien bytegenau mit dem Projekt überein. Die externe Probe lieferte mit diesen Dateien dieselben Werte. Ein separater .NET-10-Test lud die entpackte SCF.dll und verarbeitete über SpeechWorker fünf synthetische Rufe korrekt. „Nicht schlagen“ und „Danke“ führten dabei zu keiner Aktion. Beide Prüfungen nutzten die Sprachdatei aus dem Projekt und griffen auf kein Mikrofon zu.

Die erweiterte Win64-Probe am 27.12.2026 lud beide Modelle aus dem Projekt und prüfte je eine Sekunde Stille ohne Ausgabe. Beide Lexika enthielten sämtliche Befehlswörter. Beim ersten Versuch trennte eine Pause von über 420 ms „No“ vom Folgekommando und löste eine Linksbewegung aus. Die englische Pausenschwelle beträgt deshalb 500 ms. Eine zusätzliche Probe mit der vom Editor kompilierten SCF.dll und SpeechWorker verwarf den optionalen deutschen Ruf „Geh um ihn herum“. Nach Kürzen auf „Kreis um ihn“ bestanden alle Rufe in der Hintergrundverarbeitung und die vollständige Win64-Probe ergab folgende Werte.

| Stimme | Richtige Rufe | Negativfälle verworfen | Mehrfachsegmente | Kernrufe bei fünf Pegeln |
|---|---|---|---|---|
| Microsoft Michael (de-AT) | 71/71 | 21/21 | 0 | 20/20 |
| Microsoft David (en-US) | 46/46 | 21/21 | 0 | 20/20 |

Beim entpackten Testexport SCF-261227-02 entsprachen alle 39 Sprachdateien dem Projekt. Die wiederholte Win64-Probe mit den ausgepackten Modellen erreichte dieselben Werte. Eine separate lokale .NET-10-Probe lud die ausgepackte SCF.dll und verarbeitete über SpeechWorker 117 von 117 synthetischen Rufen richtig. Sie verwarf je zwei Negativfälle pro Sprache. Beide Proben nutzten die Sprachkataloge aus dem Projekt und liefen ohne Mikrofon.

Für die [Abnahme](Testing.md) in der entpackten EXE „Mikrofon testen“ wählen, aktivieren, Pegel und Beispielrufe prüfen, einmal das Gerät wechseln und stummschalten. Mit Englisch „Punch him“, „Heavy punch“, „Grab him“ und „Kick him“ wiederholen. Die Sprache bei laufendem Mikrofon wechseln und die Auswahl nach einem Neustart kontrollieren. Beim erneuten Aktivieren und beim Rundenstart darf kein voriger Ruf reagieren. Pro Person richtige, falsche, doppelte und verworfene Aktionen sowie die Zeit bis zur sichtbaren Bewegung getrennt dokumentieren. Bei fehlendem Pegel in Windows den Mikrofonzugriff für Desktop-Apps prüfen und das Gerät neu wählen.

## Offene Punkte und spätere Ideen

Offen bleiben insbesondere die Mikrofontests beider Spieler, Gespräche bei offenem Mikrofon, laute Räume, Geräteverlust und das Online-Latenzziel. Bei Rückkopplung Headsets verwenden. Eine besonders laute Umgebung kann die Pausenerkennung beeinträchtigen. Die Sprechtaste ist dafür eine lokale Option.
