# Prüfungen und Abnahme mit zwei PCs

## Soll – vom Nutzer editierbar

- QA-001 · Daten und Regeln automatisiert prüfen. Reale Physik, Gasteingaben und Revanchen getrennt von Sprache und Steam testen.
- QA-002 · Das ausgepackte Windows-Spiel mit zwei Prozessen, schwankender Laufzeit und Paketverlust prüfen. Gleiche Wertung und frischer Neustart.
- QA-003 · Mit echten Mikrofonen pro Person mindestens 16 von 20 richtigen Kernrufen ohne Dopplung erreichen. Ziel ist eine typische Zeit unter einer Sekunde vom Rufende bis zur sichtbaren Reaktion.
- QA-004 · Zwei befreundete Steam-Konten spielen mit derselben ZIP, Einladung, Code, Rollentausch, gleichzeitigem Sprechen, Revanche und Verbindungsabbruch. Erst danach gilt der Freundestest als bestanden.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| QA-001 | geprüft | 158 EditMode- und 65 PlayMode-Fälle bestanden, einschließlich nativer Sprachbibliothek, Codeformat, Setup, Kontakt und Abbruch. | Kein Beleg für akustisches Spielgefühl. |
| QA-002 | geprüft auf einem PC | Zwei entpackte Windows-Player mit lokalem Testtransport meldeten beide neun Treffer, Sieg für Blau und erreichten die Revanche. | Keine reale Internetverbindung zwischen Spielern. |
| QA-003 | teilweise geprüft | Synthetische Windows-Stimmen, 71/71 deutsche und 46/46 englische Rufe richtig. Pro Sprache 21/21 Negativfälle verworfen und 20/20 Pegelvarianten erkannt. | Keine echte Stimme am Mikrofon gemessen. |
| QA-004 | offen | Im Vorgänger funktionierten mit einem Konto Steam-Start, Erstellung einer privaten Zweierlobby, Prüfung des Codes und Verlassen. | Overlay nicht aktiv. Kein zweites Konto. Keine echte Einladung oder gemeinsame Partie durchgeführt. |

## Technische Umsetzung

[EditMode](../My%20project/Assets/SideChairFighters/Tests/EditMode/) prüft den Katalog, Modifikatoren, gleiche Profile, Regeneration, Erschöpfung, deutsche und englische Befehle, Spracharbeit im Hintergrund, Steam-IDs, Nachrichten, zweimaliges Setup und die Depotsperre. [PlayMode](../My%20project/Assets/SideChairFighters/Tests/PlayMode/) führt den PhysX-Solver mit 20 ms pro Schritt aus. Enthalten sind 30 s Leerlauf, beide Schlagseiten, Fußkontakt, Luftschlag, Deckung, mehrere Collider, Sturz, Aufstehen, beide Griffseiten, Griffabbruch, gleichzeitige Griffe und K. o., Seilgrenze und eine zusätzliche Testgerade. Gekoppelte Endpunkte prüfen unter anderem Paketduplikate, veraltete Runden und drei Revanchen.

Der [Spielertest](../Tools/Validation/players.py) öffnet zwei getrennte EXE-Prozesse. [PlayerProbe](../My%20project/Assets/SideChairFighters/Scripts/Core/PlayerProbe.cs) erzeugt ausschließlich mit expliziten lokalen Testparametern eine Gast-Eingabefolge. Sie verwendet die reguläre Serialisierung und den Host. Nach der ersten Geraden lässt die Probe den Gast kreisen und einen Schritt nach rechts machen. Danach wechseln sich Schritte zum Gegner und Haken ab. Die [synthetische Audioprobe](../Tools/Voice/VoiceProbe.cs) verwendet dieselben Erkennungs- und Parserquellen. Die echte Mikrofonkette bleibt ein eigener Test.

## Ändern und erweitern

Für eine neue Aktion jeweils Positiv-, Negativ-, Daten- und Physikfälle hinzufügen. Bei Protokolländerungen zusätzlich gekürzte, alte und doppelte Pakete sowie die Senderrolle testen. Die Transportbedingungen stehen in [Networking](Networking.md). Für einen manuellen lokalen Durchlauf die EXE mit `-scf-host` und in einem zweiten Prozess mit `-scf-guest` starten. Optional beiden `-scf-noise` mitgeben. Im Hauptmenü und in der Lobby bezeichnet die Statuszeile den Testtransport. Mit `-scf-dev` sind Eingabehilfen auch für eine bewusst gestartete Steam-Diagnose sichtbar. Ziffern 1 bis 8 lösen Gerade, Haken, Kick, Griff, Lösen, Deckung, Schritt vor und Schritt zurück aus. W/A/S/D entsprechen Vor, Links, Zurück, Rechts aus Kämpfersicht. Für eine Diagonale beide Tasten innerhalb von 85 ms drücken. Q, E und X testen Kreisen, Ausrichten und Stoppen. Das Textfeld mit „Ruf testen“ prüft den Parser. F1, F2 und beim Host F3 schalten die [Diagnose](HUDAndAudio.md) um. Die normale Online-Partie startet ohne diese Hilfen. Für die Probe ohne zweiten Prozess [Training am PC](../README.md) verwenden.

## Prüfung

### Automatisierte Wiederholung

Am 27.12.2026 auf einem Windows-PC mit Unity 6000.7.0f1, Win64-Mono-Player SCF-261227-02, Protokoll 3. Das Hauptprojekt war im Editor offen. Die Tests liefen auf einer isolierten Kopie aus Assets, Packages und ProjectSettings. Die Quellen, erzeugten Szenen, Prefabs, Materialien und Metadaten liegen im Hauptprojekt. Für eine Wiederholung das Projekt schließen. In PowerShell vom Repository-Stamm aus ausführen.

~~~powershell
$unity = "$env:ProgramFiles\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe"
$project = (Resolve-Path '.\My project').Path
New-Item -ItemType Directory -Force Build | Out-Null
foreach ($mode in 'EditMode','PlayMode') {
    & $unity -batchmode -nographics -projectPath $project -runTests -testPlatform $mode -testResults "$PWD\Build\$mode.xml" -logFile "$PWD\Build\$mode.log" | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "$mode fehlgeschlagen" }
}
~~~

Die aktuellen lokalen Ergebnisdateien sind `Build/ringedit3.xml` und `Build/ringplay5.xml`. Im Repository-Stamm mit Python ab 3.9 oder unter WSL ausführen. Für die Spielerprobe die ZIP zuvor nach `Build/Probe mit Leerzeichen` entpacken.

~~~text
python3 Tools/Validation/docs.py --self-test
python3 Tools/Validation/package.py Build/FriendTest/SideChairFighters-FriendTest-SCF-261227-02-Win64.zip
python3 Tools/Validation/players.py "Build/Probe mit Leerzeichen" --pictures
python3 Tools/Validation/players.py "Build/Probe mit Leerzeichen" --steam --pictures
~~~

Die zweite Spielerprobe lädt Steam und Vosk und wertet für jedes Modell eine Sekunde Stille aus. Mit zusätzlichem `--lobby` erzeugt sie kurz eine echte private Lobby und verlässt sie wieder. Sie lädt niemanden ein. Für die deutsche und die englische Teststimme unter Windows `Tools\Voice\probe.cmd "Build\Probe mit Leerzeichen\SideChairFighters_Data\StreamingAssets"` ausführen. Voraussetzungen und Grenzen unter [Voice](Voice.md).

### Tatsächliche Messungen

Am 27.12.2026 mit der ZIP SCF-261227-02 unter Windows und der Inhaltskennung aus [STATUS](STATUS.md).

- 158/158 EditMode und 65/65 PlayMode. [RingSceneTests](../My%20project/Assets/SideChairFighters/Tests/PlayMode/RingSceneTests.cs) lud Ring.unity. Geprüft wurden die vier Seiten und der Boden, Framing am Rand bei drei Seitenverhältnissen, die Kamerakorrektur bei längerer Überdeckung, Training mit beiden Sprachen und die Tastatur. Ein virtuelles Keyboard sendete W+D, Tab, Q und F1–F3 über das Input System. Der Test stellt die Eingabeoptionen danach zurück.
- Entpackte ZIP in neuem Pfad mit Leerzeichen. Paketprüfung mit 231 Dateien, 39 identischen Sprachdateien und SHA-256 bestanden. Steam und Vosk liefen im selben Player. Laden beider Modelle und je eine Sekunde eingespeiste Stille dauerten im gemeinsamen Starttest 5.433 ms. Kein fehlendes Wort. Steam meldete ein inaktives Overlay. Keine Einladung ausgelöst.
- In der lokalen Zweierprobe mit 25 bis 75 ms Verzögerung je Richtung und 2 % eingestelltem Verlust meldete der Host 426.551 gesendete Nutzbytes in 48,04 s inklusive Lobby und Revanche. 17 Zustandsbilder verworfen. Gast 5.591 Nutzbytes in 44,02 s, 806 verarbeitete Posen in Runde eins. Durchschnittliches Posenalter 120,2 ms. Beide sahen den Gastsieg nach neun gewerteten Treffern. Der erste Treffer wurde nach lokalem Kampfbeginn beim Host nach 0,34 s und beim Gast nach 0,40 s gemeldet. Die Uhren der PCs werden nicht voneinander abgezogen.
- Letzte Gaststichprobe 89,0 ms vom Absenden bis zur Antwort, 169,5 ms bis der Interpolationszeitpunkt den Entscheidungstick passierte. Dies ist eine technische Näherung für Bewegungsbeginn. Die Messung enthält weder Mikrofonerkennung noch Monitorlatenz. Im Gastfenster mit 1280 × 720 wurden Lobby, Kampf, Umkreisen, Seitenschritt und Ergebnis nach dem Sturz geprüft. Das Menü wurde beim getrennten Steam-Start geprüft. Kein Hörtest.
- Mit Microsoft Michael (de-AT) und David (en-US) 117/117 Aliase, 42/42 Negativbeispiele einschließlich Gesprächskontrollen, keine Doppelbefehle und 40/40 Pegelvarianten. In einer zweiten Probe mit der entpackten SCF.dll und SpeechWorker 117/117 Rufe und vier Negativfälle bestanden. Beide Prüfungen nutzten die Modelle der ZIP und die Sprachkataloge im Projekt. Keine echten Mikrofone. Strukturprüfung und Negativtest siehe [Documentation](Documentation.md).

### Abnahme mit zwei echten Steam-Konten

Alle folgenden Punkte sind noch offen. Pro Durchlauf Build, Datum, Rollen und nur die Ergebnisse festhalten. Keine Sprachaufnahmen oder Transkripte sammeln.

1. Beide die gleiche ZIP auf zwei Windows-PCs vollständig entpacken, möglichst mit getrennten Internetanschlüssen. Bei Steam mit verschiedenen befreundeten Konten anmelden. Beide EXE-Dateien vor der Einladung starten. „Spacewar“ ist möglich.
2. Jeweils **Mikrofon testen**, Gerät wählen und **Aktivieren**. Für jede Person „Schlag ihn“, „Gib ihm aufs Maul“, „Greif ihn“ und „Kick ihn“ jeweils fünfmal normal und kräftig gemischt rufen. Richtig, falsch, verworfen, doppelt und Zeit vom Rufende bis zur sichtbaren Reaktion getrennt zählen. Ziel 16/20 oder besser, keine Doppelung, meist unter 1 s. Zusätzlich Stille, Gespräch, Negation, Gerätewechsel, Stummschalten und Sprechtaste prüfen. Auf Englisch wechseln und „Punch him“, „Heavy punch“, „Grab him“ und „Kick him“ testen. Die Sprache pro PC unabhängig wählen.
3. A erstellt eine Freundesrunde und klickt **Freund einladen**. B nimmt über Steam an. Beide sehen genau zwei übereinstimmende Plätze, dieselbe Version und „Verbunden“. Figur wechseln, auch dieselbe Figur wählen. Bereit muss nach Wechsel gelöscht sein.
4. Beide **Bereit** klicken. Countdown und Start müssen übereinstimmen. B ruft „Schlag ihn“, A „Block ab“, danach gleichzeitig sprechen. Nur der eigene Fighter reagiert auf die eigene Stimme. Keine alten Rufe aus dem Mikrofontest.
5. A ruft „Umkreis ihn“, B „Geh nach links“. Seitenwechsel, Diagonalen, Abbremsen, alle Ecken und die Sicht durch die vorderen Seile prüfen. A ruft „Gib ihm aufs Maul“, B „Kick ihn“. Ausweichen, Fehlschläge und echten Kontakt vergleichen. A greift, B ruft „Reiß dich los“. Beide sehen denselben Halt und die Trennung. Ohne Zahlen müssen müde Arme erkennbar sein.
6. Bis zum K. o. spielen. Beide sehen denselben Sieger. Erst einer, dann beide **Revanche** klicken. Keine alten Eingaben oder Gelenke. Danach zur Lobby zurück und beide austreten.
7. B hostet. A tritt per vollständigem kopiertem Code bei. Auch ohne Overlay prüfen. Falscher Code, volle Lobby und unpassende Build-Kennung müssen verständlich abgelehnt werden.
8. Gast während eines Griffs trennen. Abbruchhinweis und freien Platz prüfen. Neu verbinden. Host verlassen lassen. Auf beiden PCs muss ein neuer Start ohne Programmneustart möglich sein.

## Offene Punkte und spätere Ideen

Die Zwei-PC-Liste ist die verbleibende Abnahme. Eine bestandene synthetische Probe sagt nichts Verlässliches über einzelne Mikrofone, die Raumakustik oder einen gemeinsamen Steam-Kampf aus.
