# Side Chair Fighters · 3D-Demo vom 27.12.2026

**SCF-261227-02** · Unity 6000.7.0f1 · Windows x64 Mono · Protokoll 3

Die lokale Runde ist spielbar. Die Prüfung mit zwei echten Steam-Konten und Mikrofonen steht aus. Die [Kurzanleitung](../README.md) und die [Abnahmeliste](Testing.md) beschreiben die beiden Wege.

Die geprüfte ZIP liegt lokal unter `Build/FriendTest/SideChairFighters-FriendTest-SCF-261227-02-Win64.zip` (142.727.574 Byte, 231 Dateien). SHA-256 `e09deb5b4151443e45cd978045b1f0aedf000916d14323ca32346779ba953b42`. Die Inhaltskennung lautet `ring-9ac534d3542c21ccb291b05e7719f622`. Der Bildbericht liegt neben der ZIP.

## Start

- **Im Editor** den Ordner `My project` mit der angegebenen Version öffnen. **Side Chair Fighters > Play Ring** öffnet die richtige Szene. Alternativ [Ring.unity](../My%20project/Assets/SideChairFighters/Scenes/Ring.unity) laden und Play drücken. Steam 480 startet nur im privaten Windows-Player.
- **Allein** im Hauptmenü **Training am PC** wählen, die Figuren einstellen und das Training starten. Tab wechselt die Seite. W/A/S/D dienen zum Laufen, Q zum Umkreisen, E zum Ausrichten und X zum Anhalten. Mit 1–6 kämpfen. F1, F2 und F3 schalten Hilfe, Werte und Kollisionsformen um.
- **Zu zweit** dieselbe ZIP vollständig entpacken, auf beiden PCs Steam und die EXE starten. Im Mikrofontest die Sprache wählen und das Gerät aktivieren. Dann die Freundesrunde erstellen und per Einladung oder kopiertem Code verbinden. Beide wählen ihre Figur und klicken auf Bereit. Von den Sprachdaten geht nur die Move-ID an den Host.

## Änderungen und technische Entscheidungen

Pfade gelten ab [Assets/SideChairFighters](../My%20project/Assets/SideChairFighters/), soweit kein anderer Ort genannt ist.

| Bereich | Geänderte Dateien, neue Assets und Verhalten |
|---|---|
| [Figuren](Fighters.md) | FighterModel, FighterSilhouette, FighterMesh und FistPose erzeugen Bruno, Flo und Toni. Sechs aktualisierte Prefabs nutzen 38 neue Meshes unter Models. Rumpf und Kopf verformen sich gemeinsam. Shorts, Gesichter, Handbandagen, Finger und Kopfschmuck sind eigene Teile. |
| [Physik](Ragdolls.md) und [Kampf](Combat.md) | FighterProfile, FighterRig, PoseProfile, FighterState, FightWorld, FightCatalog, MoveDefinition und Data/Rules/FightCatalog.asset rechnen im X/Z-Ring. Je Figur steuern 14 Gelenke 15 Körper. Antrieb und Kontakt bleiben physikalisch. Schritt, Winkel, Bremsung, Ausdauer und Balance wirken zusammen. Angriffe halten beim Ausholen die Richtung fest, sodass Ausweichen möglich ist. |
| [Ring und Kamera](ArenaAndCamera.md) | Ring.unity, RingBuilder, Arena, DemoArt, Gym.shader und CornerPad.asset. 48 neue Materialien für Figuren und Umgebung. Der Ring misst innen 8 × 8 m. Die Kamera folgt den dargestellten Körpern, startet bei 32° Neigung und 24° Seitenwinkel und weicht erst bei längerem Überdecken aus. |
| [Eingabe](Commands.md) und [Sprache](Voice.md) | GermanCommands, VoiceInput, SpeechGate, VoiceFiles, VoskRecognizer und die Dateien in Data/Languages unterstützen 17 Aktionen mit 71 deutschen und 46 englischen Formulierungen. Zweites lokales Vosk-Modell samt Lizenzvermerk in StreamingAssets. Wiederherstellung und synthetische Probe unter Tools/Voice. |
| [Ablauf](MatchFlow.md) und [Anzeige](HUDAndAudio.md) | DemoGame, DemoMenu, MatchSession und ColliderOverlay ergänzen das Training und die abschaltbare Diagnose. Die [Netzwerkstruktur](Networking.md) bleibt erhalten. Der Host entscheidet über Versuche, Kontakte und Sieger. Die bisherigen drei Ortskomponenten und Quaternionen reichen für die neue Bewegung. |
| [Build](BuildAndDelivery.md) und [Tests](Testing.md) | DemoSetup, FriendTestBuild, Editor-Assembly, ILink mit neuer Build-Kennung, PlayerProbe, Tools/FriendTest und Tools/Validation/package.py. Neue FighterModelTests und RingSceneTests, erweiterte Sprach-, Regel-, Kontakt- und Netzwerktests. [Bereichsindex](INDEX.md), [Änderungsprotokoll](CHANGELOG.md) und README aktualisiert. |

## Prüfebenen

- **Unity unter Windows.** Die isolierte Testkopie und das Hauptprojekt stimmen bei allen 469 Dateien unter SideChairFighters und StreamingAssets überein. Alle 255 dortigen Asset-Kennungen sind eindeutig. 158 EditMode-Fälle einschließlich Daten-, Modell-, Sprach-, Netzwerk- und Setup-Prüfungen bestanden. 65 PlayMode-Fälle bestanden, davon 51 zu Physik und Kampf, sieben zum Netzwerk und sieben in der gespeicherten Spielszene. Unter anderem wurden neun Figurenpaarungen, Richtungswechsel, Ausweichen, die vier Ecken, drei Revanchen, Tastatur und Kamera geprüft.
- **Entpackte ZIP.** SHA-256, CRC, Dateiliste, Modellkennungen und alle 39 Sprachdateien geprüft. Zwei lokale Windows-Prozesse meldeten unter simulierter Laufzeit und Paketverlust neun Treffer, Sieg für Blau und den Start der Revanche. Ein gesonderter Player startete Steam und beide Sprachmodelle. Das Overlay war inaktiv. Im Freundestest den kopierten Code verwenden, falls das Overlay fehlt.
- **Sprache.** Die Offline-Erkennung ordnete 117 von 117 synthetisch gesprochenen Varianten richtig zu. Alle 42 Negativfälle wurden verworfen. 40 von 40 Pegelvarianten bestanden. Die Teststimmen verwendeten die beiden lokalen Modelle. Es wurde kein Mikrofon aufgezeichnet.
- **Sichtprüfung.** Im ersten Windows-Export waren Matte und Seile wegen eines fehlenden URP-Includes magenta. Die Korrektur und die weitere Kameradistanz wurden im entpackten Player geprüft. Der Export kontrolliert den Arena-Shader jetzt vor dem Verpacken. Unity meldete beim einmaligen Materialimport Fehler im Material-Postprozessor, die in den folgenden Test- und Buildläufen ausblieben.

## Grenzen und nächste Schritte

Die PDF dient als Gestaltungsreferenz. Die Umsetzung vereinfacht Stofffasern, Griffverformung, Publikum und Lichtstreuung. Finger bewegen sich optisch und haben keine einzelnen Trefferzonen. Die Ringseile sind optisch durchlässig bei Verdeckung und physikalisch feste Grenzen. Bei schnellen Kreuzungen können Figuren einander weiterhin kurz verdecken.

Als Nächstes auf zwei PCs die [Freundesprobe](Testing.md) durchführen. Zuerst pro Stimme die Erkennungsquote und Reaktionszeit messen, dann die Rollen tauschen, Verbindungsabbruch und Revanche prüfen. Anschließend anhand echter Runden Drehgeschwindigkeit und Kräfte abstimmen. Kein Versand, keine Einladung und kein Steam-Upload.
