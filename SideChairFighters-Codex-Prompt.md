# Side Chair Fighters · Codex-Masterprompt für die spielbare Steam-Demo

**Auftrag für die erste Ausführung**  
Arbeite direkt im geöffneten Unity-Projekt. Implementiere eine vollständige private Windows-Demo für zwei Freunde an zwei PCs. Der Auftrag umfasst den Code, spielbare Szenen, Prefabs, Daten, Sprache, Steam-Anbindung, Tests, Dokumentation und einen verteilbaren Freundestest-Build. Gehe nach einer kurzen Bestandsaufnahme direkt in die Umsetzung. Arbeite alle Meilensteine ab, soweit die vorhandenen Werkzeuge es erlauben. Ein lokaler Kampf ist ein Zwischentest. Das Abnahmeziel ist eine echte Online-Partie.

**Gültigkeit**  
Dieser Auftrag ersetzt die frühere Fassung mit einem gemeinsamen Mikrofon und Farbrufen. Er ist der Ausgangspunkt für die erste Demo. Übertrage die dauerhaft gültigen Regeln in `AGENTS.md` und die fachlichen Anforderungen in die Bereichsdokumente. Nach der ersten Einrichtung gelten der aktuelle Nutzerauftrag und die gepflegten Bereichsdokumente für die weitere Arbeit. Spiele diese historische Erstfassung bei späteren Änderungen nicht erneut über das Projekt.

## 1. Was ich mit einem Freund spielen will

Wir entpacken dieselbe ZIP auf zwei Windows-PCs, sind mit unterschiedlichen, befreundeten Steam-Konten angemeldet und starten beide `SideChairFighters.exe`. Mein Freund braucht dafür weder Unity noch ein Entwicklerkonto oder eine separat eingerichtete Spracherkennung.

Ich klicke auf **Freundesrunde erstellen**, dann auf **Freund einladen**. Mein Freund nimmt die Steam-Einladung an. Wir sehen einander in der Lobby, testen kurz unsere Mikrofone, wählen unsere Figuren und drücken **Bereit**. Nach einem gemeinsamen Countdown stehen zwei tollpatschige Kämpfer im Ring.

Ich rufe „Gib ihm aufs Maul!“. Mein Kämpfer macht einen schweren Schlag. Zeitgleich ruft mein Freund „Block ab!“. Seine Figur reißt die Handschuhe hoch. Als ich „Greif ihn!“ rufe, streckt meine Figur beide Arme aus und erwischt ihn vielleicht an der Schulter. Mein Freund ruft „Reiß dich los!“. Später ruft einer „Kick ihn!“ und ein schlecht getimter Tritt bringt den eigenen Kämpfer ins Wanken. Wir sehen denselben Treffer, denselben Sturz und schließlich denselben Sieger. Mit **Revanche** stehen wir wieder im Ring.

**Diese Spielprobe bestimmt die Prioritäten.** Der Spaß entsteht aus verständlichen Befehlen, ehrlichen physischen Versuchen und überraschenden Folgen. Der Spieler soll erkennen können, ob der Zuruf missverstanden wurde, sein Kämpfer erschöpft war oder der Gegner tatsächlich ausgewichen ist.

### Verbindliche Grenzen der ersten Demo

- Zwei Menschen, zwei PCs, ein eigener Kämpfer und ein lokales Mikrofon pro Person. Gleichzeitig sprechen ist erlaubt. Kein Farbwort, Name oder Aktivierungswort vor dem Befehl.
- Angriffe entstehen ausschließlich durch Spielerbefehle. Erlaubte Automatik sind Balance, Blickrichtung, kurze nötige Schritte, Rückkehr zur Grundhaltung und Aufstehen. Keine selbst gewählten Angriffe oder Taktiken.
- Lokale deutsche Spracherkennung mit kleinem Modell. Keine laufenden Tokenkosten, Sprachdienste, Cloud-LLMs oder eigenen Gameserver. Steam wird für die Online-Verbindung benutzt. Das Mikrofon funktioniert nach Installation auch ohne Netz im lokalen Test.
- Die Demo enthält Schläge, Tritt, kurzes Greifen, Lösen, Deckung und Bewegung. Komplexe Würfe, Kimura, Bodenkampf, Karriere, Ranglisten, Store, Matchmaking mit Fremden, Zuschauer und ein vollständiger Skillbaum bleiben für später.
- Kein integrierter Sprachchat als Voraussetzung. Der Freund soll über das Spiel keine Aufnahme, Transkription oder unbestätigten Befehle des Gegners empfangen. Wer miteinander reden will, kann separat einen Anruf nutzen.

## 2. Bestehendes Projekt und Arbeitsweise

1. Lies die gültigen `AGENTS.md`, den Git-Status, die Startdokumentation, `ProjectSettings/ProjectVersion.txt` und die Paketkonfiguration. Stelle fest, welche Szenen, Tests und Systeme bereits existieren. Respektiere Benutzeränderungen, bestehende GUIDs und gespeicherte Editor-Einstellungen.
2. Verwende Unity mit C# und Windows x64 als erstes Ziel. Bleibe bei der vorhandenen Projektversion. Für ein leeres Projekt wähle eine lokal verfügbare stabile Unity-6-Version mit passendem Windows-Build-Support, vorzugsweise LTS und URP. Prüfe die Kompatibilität der nativen Bibliotheken früh. Dokumentiere konkrete Versionen. Kein stiller Editorwechsel.
3. Arbeite ausschließlich in Side Chair Fighters. ToiletHunter dient als Referenz für den Testablauf. Es ist keine Laufzeit- oder Build-Abhängigkeit. Übernimm weder seine Projektkennung noch Spielinhalte, Build-Metadaten oder Konfigurationen ungeprüft.
4. Übernimm die Integrationsarbeit selbst. Lege Szenen, Komponenten, Prefabs, Kollisionsschichten, Daten und Referenzen tatsächlich an. Liefere ein wiederholbares `Side Chair Fighters > Setup / Validate Demo` für fehlende eigene Inhalte und Prüfungen. Zweimaliges Ausführen erzeugt keine Duplikate. Erhalte manuell angepasste Werte, Prefabs, UI, Materialien und Szenen.
5. Versioniere Quellcode, eigene Assets, benötigte `.meta`-Dateien, Paketstände und Projektkonfiguration. Ignoriere lokale Caches, Logs, Zugangsdaten, temporäre Dateien und Builds. Verwende dokumentierte und für die Weitergabe geeignete Bibliotheken, Modelle und Assets mit Herkunft und Lizenzhinweisen.
6. Erstelle lokale Build-Artefakte. Kein Versand an Freunde, keine echten Einladungen durch den Entwicklungsagenten ohne Auftrag, kein Steam-Upload und kein Push ohne Auftrag. Die fertige Einladungsfunktion wird vom Spieler ausgelöst.
7. Wenn Unity, Windows-Module, Downloads, Steam, ein zweiter PC oder ein Mikrofon fehlen, behebe, was in der Umgebung möglich ist. Setze unabhängige Teile fort. Kennzeichne präzise, welche Abnahme noch aussteht und wie sie reproduziert wird. Ein Testadapter ist keine fertige Produktintegration.

## 3. Projektstruktur und Abhängigkeiten

Halte die Ordner flach und die Zuständigkeiten erkennbar. Passe vorhandene sinnvolle Konventionen an. Erstelle Ordner erst, wenn sie Inhalt haben.

~~~text
AGENTS.md
README.md
Docs/
  INDEX.md                 STATUS.md              CHANGELOG.md
  GameDesign.md            Architecture.md        MenuAndLobby.md
  Steam.md                 Networking.md          Voice.md
  Commands.md              Moves.md               Combat.md
  Fighters.md              Ragdolls.md            ArenaAndCamera.md
  MatchFlow.md             HUDAndAudio.md         BuildAndDelivery.md
  Testing.md               Documentation.md
Assets/SideChairFighters/
  Scenes/                  Prefabs/               Materials/
  Audio/                   UI/
  Data/
    Fighters/              Rigs/                  Moves/
    Languages/de/          Rules/
  Scripts/
    Core/                  Match/                 Input/
    Voice/                 Commands/              Moves/
    Combat/                Fighters/              Physics/
    Steam/                 Networking/            Presentation/
  Editor/
  Tests/
    EditMode/              PlayMode/              Integration/
Assets/StreamingAssets/SideChairFighters/
Packages/
ProjectSettings/
Tools/
  FriendTest/              Validation/
~~~

### Der Weg eines Befehls

`Mikrofon → lokale Erkennung → deutsche Formulierung → Move-ID → Host-Prüfung → Bewegungsversuch → physischer Kontakt → Spielregel → Darstellung auf beiden PCs`

- Das lokale Sprachmodul kennt weder Steam noch Schaden. Der Parser kennt keine Gelenke. Die Spiellogik benötigt keine Texte, Menüobjekte oder Mikrofone.
- Der Steam-Adapter stellt Lobby- und Transportfunktionen bereit. Ein lokaler Testtransport speist denselben Nachrichtenweg. Die Kampfregeln müssen ohne Steam testbar sein.
- Der Host besitzt den verbindlichen Spielzustand. Seine eigenen Eingaben passieren dieselben Prüfungen wie die des Gastes. UI und Audio lesen bestätigte Zustände und Ereignisse. Eine lokale Eingangsbestätigung ist von einem gewerteten Treffer zu unterscheiden.
- Trenne Konfiguration, laufenden Zustand und Darstellung. Nur unveränderliche Definitionen dürfen gemeinsam genutzt werden. Lebenspunkte, Timer und aktive Trefferlisten gehören jeweils einer Figur.
- Verwende kleine, verständliche C#-Klassen mit englischen Namen und klare Modulgrenzen. Kommentare erklären ungewöhnliche Entscheidungen. Setze Assembly Definitions gezielt für Tests, Editor und wirklich getrennte Laufzeitabhängigkeiten ein. Keine zentrale Klasse für alle Systeme und kein Framework für Funktionen, die es noch nicht gibt.

## 4. Hauptmenü, Lobby und Rückkehr ins Spiel

Baue ein schlichtes, vollständig bedienbares deutsches Hauptmenü. Im Hintergrund dürfen die beiden Kämpfer im Ring herumwackeln. Sorge für klare Schrift, erkennbare Fokuszustände und lesbare Fehlermeldungen.

| Oberfläche | Sichtbar und bedienbar |
|---|---|
| Hauptmenü | Freundesrunde erstellen, Mit Code beitreten, Mikrofon testen, Einstellungen, Beenden. Steam-Status und kurze Build-Kennung am Rand. |
| Mikrofontest | Gerät wählen, aktivieren, Pegel sehen, Beispielsätze ausprobieren, erkannte Aktion lesen. Keine Kampfaktion aus dem Test übernehmen. |
| Lobby | Zwei Plätze, Steam-Anzeigenamen, Seitenfarben, Figurenvorschau, Auswahl, Bereit-Status, Einladung, Code kopieren, Verlassen. |
| Kampf | Beide Figuren, knappe Rundensignale, eigene Mikrofonanzeige, verständliche Reaktionen. Über Escape Stummschalten und Verlassen mit Bestätigung. Online nicht global pausieren. |
| Rundenende | Sieger oder Unentschieden, Revanche, zurück zur Lobby oder zum Hauptmenü. Zeige, wenn nur eine Person Revanche will. |

Halte Tasten bei laufenden Anfragen kurz gesperrt. Abbrechen, Zurück und ein erneuter Versuch müssen funktionieren. Setze den Bereit-Status nach Figurenwechsel zurück. Erst laden, wenn beide bereit sind. Der Host startet den Countdown erst, wenn beide dieselbe Arena geladen und die Startzustände bestätigt haben. Eine Partie umfasst eine Runde bis zum K. o. Beide müssen einer Revanche zustimmen. Bei Rückkehr in die Lobby bleiben beide Plätze erhalten, bis jemand explizit austritt. Beim Szenenwechsel keine doppelten Mikrofonstreams oder Steam-Callbacks erzeugen.

## 5. Steam-Freundestest nach dem Vorbild von ToiletHunter

Orientiere dich am privaten Windows-Freundestest mit Steamworks.NET, Steam-Lobby, Overlay-Einladung, direktem Lobbycode und vom Host simulierter Partie. Die folgenden Angaben genügen auch ohne Zugriff auf das Referenzprojekt.

Wenn die Referenz verfügbar ist, lies gezielt die Anleitung in [Tools/FriendTest/README.txt](https://github.com/C4liburn/ToiletHunter/blob/main/Tools/FriendTest/README.txt), [SteamRoom.cs](https://github.com/C4liburn/ToiletHunter/blob/main/Assets/ToiletHunter/Scripts/SteamRoom.cs) und die [Build-Dokumentation](https://github.com/C4liburn/ToiletHunter/blob/main/Docs/BuildVersions.md). Für diesen Auftrag zählt der Ablauf mit genau zwei Spielern. Erstelle unabhängige Implementierungen und führe keine Änderungen im Referenzprojekt durch.

### 5.1 Entwicklungskonfiguration

- Verwende eine festgelegte, mit der Unity-Version getestete Ausgabe von `com.rlabrecque.steamworks.net` inklusive passender Windows-x64-Bibliothek. ToiletHunter verwendet im geprüften Stand Steamworks.NET `2025.165.0`. Prüfe die passende Paketquelle für dieses Projekt und dokumentiere die tatsächlich installierte Version.
- Für den **privaten Testbuild** verwende die gemeinsame Steam-Beispiel-ID `480`. Lege sie nur im dafür vorgesehenen Testprofil als `steam_appid.txt` neben die EXE. Beim direkten Start aus dem entpackten Ordner muss die Konfiguration auf beiden PCs gefunden werden. Steam kann den Titel „Spacewar“ anzeigen.
- Halte die spätere eigene App-ID konfigurierbar. Eine Prüfung muss verhindern, dass die Test-ID oder die Testdatei in einen produktiven Steam-Depotexport gelangt. Erfinde keine eigene App-ID. Kein Store-Eintrag ist Teil dieses Auftrags.
- Initialisiere Steam genau einmal, verarbeite Callbacks fortlaufend und schließe sauber. Zeige konkreten Status bei fehlendem Client, fehlender Bibliothek, falscher App-ID, deaktiviertem Overlay oder Initialisierungsfehler. Kein Absturz und kein stiller Wechsel in ein vermeintliches Online-Spiel.

### 5.2 Einladen und Beitreten

1. Der Host erstellt eine auf Freunde beschränkte Steam-Lobby mit genau zwei Plätzen. Speichere eigene, eindeutig benannte Lobbydaten für Spielkennung, Host, Sitzungskennung, Protokollversion, Build, Spielinhalte und aktuelle Phase.
2. „Freund einladen“ öffnet für genau diese Lobby den Steam-Einladungsdialog über `SteamFriends.ActivateGameOverlayInviteDialog` oder die entsprechende Binding-Funktion. Nimm bei laufendem Spiel `GameLobbyJoinRequested_t` entgegen und starte den echten Lobbybeitritt. Doppelte Ereignisse dürfen nur einen Beitritt auslösen.
3. Zeige zusätzlich einen kopierbaren Code aus der vollständigen Steam-Lobby-ID, etwa `SCF-<64-Bit-Lobby-ID>`. Unterstütze Einfügen und die unveränderte Ziffernfolge. Validiere das Format verlustfrei. Keine geratene Kurz-ID, die einen nicht vorhandenen Vermittlungsserver erfordern würde. Der Code ersetzt bei Bedarf die Overlay-Einladung und braucht weiterhin Steam.
4. Führe Overlay, Code und ein gegebenenfalls beim Start übergebenes `+connect_lobby` durch dieselbe Beitrittslogik. Plane den verlässlichen Test mit **beiden bereits gestarteten EXE-Dateien**. Unter der gemeinsam genutzten Beispiel-ID darf das Spiel keinen automatischen Start der richtigen lokalen EXE durch Steam voraussetzen.
5. Prüfe nach dem Beitritt die Spielkennung, Lobbyrolle, tatsächliche Mitgliedschaft, Host-Identität, freie Plätze, Phase und Kompatibilität. Geteilte App-ID bedeutet, dass auch fremde Testlobbys existieren. Bei einer falschen Lobby sauber austreten und verständlich erklären, was schiefging. Keine öffentliche Suche über alle Spacewar-Lobbys.
6. Nach erfolgreicher Verbindung bestätigt ein gegenseitiger Handshake die Sitzung. „Verbunden“ gilt erst nach erfolgreichem Datenaustausch. Ladezeiten, Timeouts und abgebrochene Einladungen dürfen die nächste Einladung nicht blockieren.

### 5.3 Spielverkehr

Nutze wie beim Referenzprojekt `SteamNetworkingMessages` und die Steam-Relay-Anbindung. Initialisiere den Relay-Zugang frühzeitig. Behandle eingehende Sitzungsanfragen und Fehlschläge, verarbeite Nachrichten begrenzt pro Frame und gib native Nachrichtenspeicher frei. Akzeptiere nur den erwarteten Teilnehmer der aktiven Lobby. Verwende eigene Kanäle und eine eigene Paketkennung. Keine manuelle Routerkonfiguration als regulärer Beitrittsweg.

Beim Austritt des Gastes in der Lobby wird dessen Platz wieder frei. Im laufenden Kampf gibt es einen klaren Abbruchhinweis. Wenn der Host verschwindet, endet die Sitzung. Eine automatische Änderung des Steam-Lobbybesitzers darf keine zweite laufende Simulation erzeugen. Schließe alte Sessions und entferne Griffe, wartende Anfragen und Restdaten. Danach muss eine neue Runde ohne Programmneustart erstellbar sein.

## 6. Netzwerk und Physik müssen dieselbe Partie zeigen

**Ein Host simuliert beide Körper.** Der Gast zeigt geglättete Abbilder der bestätigten Posen. Verlasse dich nicht auf identische PhysX-Ergebnisse zweier unabhängiger Simulationen.

| Nachricht | Inhalt und Übertragung |
|---|---|
| Sitzung, Laden, Bereit, Start | Zuverlässig. Kennung, Build, Protokoll, kompatibler Katalog, Teilnehmer, Profile und Startzeit im Takt des Hosts. |
| Spielbefehl | Zuverlässig mit kurzer Gültigkeit. Sitzung, Runde, fortlaufende Befehlsnummer, stabile Move-ID und geschätzter Eingabetick. Keine vom Gast vorgegebenen Treffer, Spielerwerte oder Kräfte. |
| Rückmeldung | Annahme mit Aktionskennung oder kurze Ablehnung wie „Zu weit weg“, „Außer Puste“ oder „Noch am Aufstehen“. Jeweils passend zur eigenen Befehlsnummer. |
| Körperzustand | Häufige, zeitlich geordnete, unzuverlässige Zustandsbilder. Neuere ersetzen veraltete. Enthalten Host-Tick, Wurzelposition, benötigte Körpertransformationen, Aktionsphase, Halt, Sturz und relevanten Rundenzustand. |
| Wichtige Ereignisse | Zuverlässig mit eindeutiger Kennung. Treffer, Beginn und Ende des Griffs, Knockdown, K. o., Ergebnis und Revanche. Ein verspätetes Ereignis dreht keinen neueren Zustand zurück. |

- Ordne den Absender anhand der Steam-Verbindung seiner Figur zu. Prüfe Nachrichtengröße, gültige IDs, Häufigkeit, Reihenfolge, Rundenzuordnung, erlaubten Zustand und Verfallszeit. Bei Wiederholung desselben Befehls gibt es maximal einen physischen Versuch und maximal einen Ausdauerabzug.
- Verwende einen festen Physiktakt, als Ausgangspunkt 50 Hz. Beginne mit etwa 20–30 Zustandsbildern pro Sekunde und einem kurzen Interpolationspuffer. Miss, wie viel Verzögerung und Datenverkehr entstehen. Passe Werte nach Tests an und dokumentiere sie. Vermeide einen eigenen Netzwerkversand pro Gelenk.
- Erfasse die für Hände, Füße, Kopf, Rumpf und Griff wichtigen Posen. Nutze kompakte, ausreichend häufig vollständige Zustände. Ein verlorenes Paket darf keine Hand dauerhaft an der falschen Position hinterlassen. Die Gastansicht erzeugt keine eigenen gewerteten Kollisionen. Interpolation nach Start, Neustart und Positionskorrekturen sauber zurücksetzen.
- Zeige dem Sprecher sofort lokal, dass sein Zuruf erkannt wurde. Ein Treffergeräusch, Schaden oder Sieg kommt erst mit Bestätigung des Hosts. Miss getrennt die Zeiten für Audioerkennung, Versand, Annahme und sichtbare Bewegung. Nutze für Zeitvergleiche nur gemeinsame oder synchronisierte Zeitbasen.
- Bei identischem Host-Tick erst die gültigen Kontakte beider Seiten sammeln, dann die Auswirkungen gemeinsam auflösen. Gleichzeitige K. o. ergeben ein Unentschieden. Für konkurrierende Griffe gilt eine gemeinsame Regel aus Abschnitt 9.
- Bei einer Revanche neue Rundenkennung setzen und alte Nachrichten ignorieren. Eine zweite Runde darf nie mit einem verzögerten Tritt der ersten beginnen.

## 7. Sprache ist die Hauptsteuerung

### 7.1 Vom Mikrofon bis zum Befehl

- Integriere frühzeitig eine echte lokale deutsche Erkennung. Prüfe zuerst Vosk mit `vosk-model-small-de-0.15` als kleinen Startkandidaten. Prüfe reale Binding-Version, native Windows-Bibliotheken, Lizenzhinweise und die Erkennung der geforderten Wörter. Wechsle bei nachgewiesenen Problemen zu einer geeigneten lokalen Alternative. Halte den Erkenner hinter einer kleinen austauschbaren Schnittstelle.
- Liefere das freigegebene Modell und alle nötigen Bibliotheken im ausgepackten Testbuild mit. Stelle benötigte Dateien reproduzierbar beim Setup oder Build bereit. Suche sie über definierte Anwendungspfade. Der Freund soll keine Python-Umgebung, API-Schlüssel, Modellinstallation oder Downloads beim ersten Kampf brauchen.
- Wähle das lokale Standardmikrofon vor, lasse es aktivieren, wechseln, testen und stummschalten. Speichere die lokale Gerätewahl und biete einen Fallback nach Gerätewechsel an. Zeige Pegel und Übersteuerung. Unterstütze nach Aktivierung freies Zurufen und optional eine Sprechtaste, etwa für einen parallelen Discord-Anruf. Lautstärke ist kein Schadensmultiplikator.
- Lies kontinuierlich aus einem Ringpuffer. Behandle Überlauf, Kanalzahl und Abtastrate. Konvertiere ins benötigte Format, erkenne kurze Sprechpausen und schütze die ersten Silben vor dem Abschneiden. Führe die Erkennung abseits der Unity-Hauptschleife aus. Übergib Ergebnisse über eine begrenzte Warteschlange.
- Verarbeite pro Äußerung genau ein stabiles Ergebnis. Teilergebnisse dürfen lokal angezeigt werden. „Gib ihm“ darf nicht vorzeitig den leichten Schlag auslösen, wenn danach „aufs Maul“ folgt. Duplikate desselben Sprachsegments unterdrücken, zwei getrennte Rufe derselben Phrase zulassen. Keine endlose Befehlswarteschlange.
- Spieleingaben nur während der aktiven Runde zulassen. Beim Stummschalten, Szenenwechsel, Verlassen, K. o. und Neustart alle alten Sprachsegmente und Teilresultate verwerfen. Ein Zuruf aus dem Mikrofontest kann keine Aktion in Runde eins auslösen.
- Keine dauerhafte Aufzeichnung. Rohdaten und Transkripte bleiben lokal. Kurzes Textfeedback nur für den eigenen Sprecher. Keine Mikrofon- oder Textinhalte in Telemetrie, Standardlogs oder Netzwerkpaketen.
- Zeige Fehler bei fehlender Berechtigung, Gerät, Modell oder Bibliothek verständlich. Das Menü, der erneute Mikrofontest und explizite Entwicklertests funktionieren weiter. Eine Ersatzsteuerung darf keinen erfolgreichen Sprachtest vortäuschen.

### 7.2 Die deutsche Sprache der ersten Demo

Die folgenden Rufe sind konkrete Testfälle. Pflege sie in einer editierbaren deutschen Befehlsdatei oder einem vergleichbaren Unity-Datenasset. Ein Synonym darf ohne Änderung der Bewegungslogik hinzukommen.

| Move-ID | Bedeutung | Beispiele |
|---|---|---|
| `punch.quick` | Schneller gerader Schlag | „Schlag ihn“, „Schlag zu“, „Hau zu“, „Box ihn“, „Hau ihn“, „Gib ihm“, „Greif ihn an“, „Schlag ihm ins Gesicht“ |
| `punch.heavy` | Schwerer Haken | „Gib ihm aufs Maul“, „Hau ihm eine rein“, „Hau ihm aufs Maul“, „Hau fest zu“, „Schlag hart zu“, „Gib ihm eine“, „Zieh durch“, „Haken“ |
| `kick.front` | Einfacher Frontkick | „Kick ihn“, „Kick“, „Tritt ihn“, „Tritt zu“, „Gib ihm einen Kick“, „Tritt ihm in den Bauch“ |
| `grab.short` | Greifen und kurz halten | „Greif ihn“, „Pack ihn“, „Schnapp ihn dir“, „Pack ihn dir“, „Halt ihn fest“, „Greif zu“ |
| `grab.release` | Loslassen oder sich befreien | „Lass los“, „Loslassen“, „Lass ihn los“, „Befrei dich“, „Reiß dich los“ |
| `guard.high` | Kurze Deckung | „Block“, „Block ab“, „Deckung“, „Schütz dich“, „Hände hoch“, „Deck dich“ |
| `step.in` | Ein Schritt nach vorne | „Geh ran“, „Näher ran“, „Geh vor“, „Vorwärts“, „Geh zu ihm“ |
| `step.out` | Ein Schritt zurück | „Zurück“, „Geh zurück“, „Abstand“, „Geh weg“, „Weich zurück“ |

- Vergleiche normalisierte Wörter und Wortgruppen. Unterstütze Umlaute, ß, Großschreibung, Satzzeichen, lockere Füllwörter und gängige Transkriptvarianten wie „aufs“, „auf's“ und „auf das“. Ergänze österreichische Varianten wie „Hau eam ane rein“ oder „Gib eam aufs Maul“ nach echten Hörtests. Dokumentiere, was das Modell tatsächlich verstanden hat.
- Werte zuerst Verneinungen und Konflikte aus. Danach hat die längste passende eindeutige Wortgruppe Vorrang. „Greif ihn“ ist ein Griff, „Greif ihn an“ ein Angriff. „Gib ihm aufs Maul“ ist genau ein schwerer Schlag. „Nicht schlagen“, „Lass das“, ein einzelnes „ihn“ und „Kick oder Schlag“ lösen nichts aus. Unbekannte lange Gespräche dürfen nicht durch einen zufälligen Worttreffer eine Aktion auslösen.
- Verwende begrenzte, getestete Fehlertoleranz. Prüfe bei eingeschränktem Erkennungswortschatz auch Stille, Verneinungen, unbekannte Wörter und Alltagsgespräche, damit eine Äußerung nicht zwangsläufig zu einem erlaubten Move wird.
- Trenne Parser-Test und Audiotest. Ein Test mit eingetipptem „Kick ihn“ belegt ausschließlich die Zuordnung der Wörter. Führe zusätzlich einen Test mit echten Sprachsignalen durch.

## 8. Modulare Moves und Kampfregeln

Baue ein gemeinsames Verzeichnis aller Bewegungen mit stabilen IDs. Die Reihenfolge im Inspector darf die Netzwerkbedeutung nicht ändern. Validierung meldet doppelte IDs, unaufgelöste Referenzen, mehrdeutige Aliase, unzulässige Zeitfenster und fehlende Körperpunkte vor dem Build.

**Eine Move-Definition** enthält ID, Bewegungsart, erlaubte Startzustände, betroffene Gliedmaßen, Zielpose oder Bewegungskurve, Reichweite, begrenzten Annäherungsschritt, Ausholen, aktives Fenster, Rückkehr, Ausdauerkosten, Schaden, Impuls, Unterbrechbarkeit und wichtige Audio- oder Effektverweise. Sprachvarianten liegen separat. Physische Ausführer für Schlag, Tritt, Griff, Deckung und Schritt nutzen einen gemeinsamen Lebenszyklus. Ähnliche Aktionen dürfen denselben Ausführer mit anderen Daten benutzen.

| Startwert | Ausdauer | Basisschaden | Ausholen / aktiv / Erholung in Sekunden |
|---|---:|---:|---|
| Gerade | 12 | 8 | 0,14 / 0,14 / 0,28 |
| Schwerer Haken | 26 | 18 | 0,32 / 0,18 / 0,55 |
| Frontkick | 24 | 15 | 0,30 / 0,20 / 0,52 |
| Griffversuch | 18 | 0 | 0,22 / 0,25 / 0,38 nach Fehlschlag oder Lösen |
| Deckung | 8 | 0 | 0,10 / 1,10 / 0,18 |
| Schritt vor oder zurück | 4 | 0 | 0,05 / 0,28 / 0,12 |

Diese Werte sind ein erster Spieltest. Justiere sie anhand des erreichbaren Körperkontakts. Setze die Aktionsphasen auf Basis des Host-Physiktakts um. Zeitfenster müssen zur tatsächlichen Bewegung der Faust oder des Fußes passen.

1. Prüfe Runde, Zustand, verfügbare Ausdauer und Gültigkeit. Ein abgelehnter Befehl kostet nichts. Ein erlaubter Versuch kostet genau einmal Ausdauer, auch wenn er ins Leere geht.
2. Erlaube einen kurzen, begrenzten Annäherungsschritt beim Angriff. Bleibt der Gegner außer Reichweite, darf der Versuch scheitern. Keine Teleportation zum Gegner. Nach einem Abstandsschritt müssen beide wieder aufeinander zugehen können.
3. Schaden erfordert echten Kontakt eines freigegebenen Handschuhs oder Fußes mit einer gültigen gegnerischen Körperzone im aktiven Fenster und eine passende Bewegung in Richtung Gegner. Keine Treffer durch Nähe, Auslösetimer, Eigenkontakt, bloßes Anlehnen, Seile oder den Boden.
4. Eine Aktionskennung kann denselben Gegner für diese Moves höchstens einmal treffen, auch wenn mehrere Collider oder Physikticks beteiligt sind. Führe Kontakt, Block, Schaden, Impuls und Ton konsistent auf dasselbe Ereignis zurück.
5. Deckung hebt beide Hände sichtbar. Beginne mit rund 70 Prozent weniger Schaden und geringerem Rückstoß bei frontal gedeckten Schlägen. Ein Griff kann die Deckung überwinden. Ein Fehlschlag erzeugt glaubhafte Erholung und kann den Angreifer ins Stolpern bringen.
6. Verwende klare Zustände wie kampfbereit, annähern, ausholen, aktiv, erholen, halten, gehalten, am Boden, aufstehen und K. o. Definiere die erlaubten Übergänge und Unterbrechungen. Ein niedriger Ausdauerstand bremst. Bei fehlender Ausdauer, Sturz oder noch laufender Aktion erhält der Sprecher sofort einen verständlichen Grund. Ein spätes Resultat löst keinen unerwarteten Folgeangriff aus.

**Erweiterungsprobe**  
Lege in einem nur für Tests geladenen Katalog eine zweite Variante der Geraden an, beispielsweise `punch.jab_left` mit „Linke Gerade“. Belege, dass sie über dieselbe Erkennung, dieselben Netzwerkregeln und den bestehenden Ausführer funktioniert. Entferne den Testeintrag aus dem Live-Katalog. Beschreibe in `Docs/Moves.md` an diesem Beispiel die genauen Schritte. Eine neue Technik mit eigener Mechanik darf einen neuen Ausführer benötigen. Eine bloße Schlagvariante braucht keinen weiteren Netzwerkbefehlstyp und keine Änderung am Mikrofoncode.

## 9. Körper, Griff und Arena

### 9.1 Aktive Ragdolls

Die Figuren sollen schon im Stand komisch aussehen. Große Köpfe, kurze Beine, ein etwas zu schwerer Oberkörper, riesige gepolsterte Fäuste, wackelnde Knie und eine selbstbewusste Pose kurz vor dem Umkippen. Erstelle originale, klar lesbare Figuren. Eine einfache stilisierte Geometrie genügt, wenn sich beide Körper glaubwürdig bewegen.

- Baue auf dem Host echte dynamische Körper für Becken, Torso, Kopf, Ober- und Unterarme, Hände, Oberschenkel, Unterschenkel und Füße. Verbinde sie über begrenzte Gelenke mit sinnvollen Achsen, Ankern und Massenverhältnissen. Nutze einstellbare Zielrotationen, Federkraft, Dämpfung und Kraftgrenzen. Vermeide kollidierende benachbarte Teile und ungültige Startüberlappungen.
- Entwickle zuerst eine ruhige Grundhaltung. Stabilisiere Becken und Rumpf, lasse Arme und Kopf nachschwingen. Dosierte Beinarbeit, Gewichtsverlagerung und kontrollierte Schritte halten den Körper über den Füßen. Die Füße brauchen Bodenkontakt und Reibung. Beschränke die Bewegung bei Bedarf auf einen schmalen Bereich einer 3D-Arena.
- Die Zielpose gibt vor, was der Kämpfer versucht. Die Physik bestimmt, was er schafft. Eine Animation darf die Pose führen, aber die dynamischen Gliedmaßen im Kampf nicht pro Frame auf vorgegebene Weltpositionen setzen. Ein blockierter Arm darf seine Zielpose verfehlen. Ein Treffer soll Kopf, Schulter oder Rumpf tatsächlich bewegen.
- Prüfe schnelle Fäuste und Füße auf Durchtunneln. Begrenze instabile Kräfte, Gelenkdehnung und maximale Korrekturen. Miss konkrete Problemfälle im Physiktakt, bevor du globale Solverwerte stark erhöhst.
- Bei Balanceverlust kurz die Haltekraft reduzieren. Nach einem echten Sturz ohne K. o. erst stabilisieren, dann physisch aufrichten. Unterbrich ungültige Aktionen. Bei null Leben die Haltekraft für den Besiegten lösen, den Körper ausfallen lassen und das Ergebnis sichern. Ein Reset ist nur bei Rundenwechsel oder als protokollierte Fehlerrettung zulässig.
- Trenne `FighterRig` mit benannten Körperpunkten, `PoseProfile`, sichtbares Modell und spielerische Werte. Der Wechsel von Handschuhen, Kopf, Körperform oder Material darf keinen Umbau der Befehle erfordern. Dokumentiere in `Docs/Ragdolls.md`, wie ein neues Modell gebunden, eine Pose justiert und die Gelenkstabilität geprüft wird.

### 9.2 Ein einfacher echter Griff

„Greif ihn!“ gehört zur Demo. Die Hände greifen sichtbar nach vorn. Nur wenn eine Hand im aktiven Fenster eine erlaubte gegnerische Oberkörper- oder Schulterzone erreicht, erstellt der Host eine kurzlebige, federnde und kraftbegrenzte Verbindung. Eine Verbindung pro Paar reicht. Keine starre Vereinigung ganzer Figuren, keine verschachtelten Griffe und kein automatischer Schaden allein durch Halten.

- Halte etwa 1,2 Sekunden, höchstens bis zur konfigurierten Grenze. Ziehe während des Haltens Ausdauer beim Greifenden ab. Die Hände und der Oberkörper reagieren auf Widerstand. Der Gegriffene kann sich mit „Befrei dich!“ oder „Reiß dich los!“ lösen. „Lass los!“ löst den eigenen Griff. Die Freigabe muss auch mit leerer Ausdauer möglich sein.
- Bei gleichzeitig gültigen Griffen im selben Tick prallen beide zurück und erholen sich. Kein gegenseitiges Festschrauben. Während des Haltens sind widersprüchliche Moves gesperrt. Ein erfolgreicher Griff endet immer mit definierter Erholung.
- Löse den Griff bei Zeitablauf, Loslassen, Befreiung, überschrittener Dehnung, Erschöpfung, Sturz, K. o., Verlassen, Verbindungsabbruch und Szenenwechsel. Eine gemeinsame, mehrfach gefahrlos aufrufbare Aufräumroutine entfernt Gelenk, Flags und Referenzen. Der Gast sieht Beginn und Ende des Halts, simuliert aber kein zweites Griffgelenk.

### 9.3 Ring, Kamera und Feedback

Erstelle einen hell beleuchteten Ring mit Boden, Eckpolstern, Seilen, zuverlässigen Begrenzungen und einem ruhigen Zuschauerhintergrund. Halte die vorderen Seile aus dem Blick auf wichtige Kontakte. Eine leicht erhöhte seitliche Kamera erfasst beide Kämpfer auch am Boden und am Rand. Die Startdistanz erlaubt, dass der erste Zuruf tatsächlich treffen kann.

Nutze kurze, unterscheidbare Geräusche für Rundenglocke, Luftschlag, Deckung, Treffer, Sturz und K. o. Ein Luftschlag darf nicht wie ein Treffer klingen. Kurze optische Akzente und Gewichtsverlagerung sollen die Wirkung vermitteln. Vermeide ständiges Kamerawackeln und zusätzliche Sprachausgabe, die das Mikrofon auslösen könnte.

## 10. Verborgene Eigenschaften und spätere Spezialisierung

Beide Spieler wählen zwischen drei Figuren anhand von Namen, Aussehen und Vorschau. Beide dürfen dieselbe Figur wählen. Rot und Blau zeigen die Seite an. Keine numerischen Werte, Sterne, Stat-Balken, Punkteverteilung oder sichtbaren Stärkeklassen im Menü, in der Lobby, im Kampf oder auf dem Ergebnisbildschirm. Nur ein ausdrücklich aktivierter Entwicklermodus darf interne Werte zeigen.

| Internes Profil | Leben | Ausdauer | Erholung/s | Schlagkraft | Trittkraft | Griffkraft | Tempo | Balance |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Bruno | 120 | 85 | 9 | 1,28 | 0,95 | 1,18 | 0,85 | 1,15 |
| Flo | 90 | 125 | 16 | 0,90 | 1,18 | 0,90 | 1,18 | 0,90 |
| Toni | 100 | 100 | 13 | 1,00 | 1,00 | 1,00 | 1,00 | 1,00 |

- Lege die Zahlen als editierbare Startprofile an. Wirkungen müssen messbar sein. Schlagkraft und Trittkraft beeinflussen ihre jeweiligen Treffer und Impulse. Griffkraft verändert die begrenzte Haltekraft. Tempo beeinflusst die Phasendauer. Balance beeinflusst das Wiedererlangen der Haltung.
- Berechne beim Rundenstart aus Basisprofil und optionalen begrenzten Modifikatoren einen eigenen Satz wirksamer Werte. Der Host wählt und validiert anhand zugelassener Profil-IDs. Kein vom Gast frei übermittelter Kraftwert. Eine spätere Spezialisierung soll an dieser Stelle ansetzen. In dieser Fassung gibt es keine dauerhafte Progression.
- Nutze als erste Regel eine Regenerationspause von 0,8 Sekunden nach Anstrengung. Unter 25 Prozent Ausdauer werden Angriffe sichtbar langsamer und schwächer. Berechne den Erschöpfungseinfluss aus dem Zustand vor dem Kostenabzug. Begrenze Ressourcen. Halte die Parameter zentral editierbar und dokumentiere die umgesetzten Formeln und Grenzwerte mit einem Rechenbeispiel.
- Mache den Zustand ohne Zahlen lesbar. Ein müder Kämpfer atmet schwer und lässt die Arme sinken. Ein angeschlagener Kämpfer steht unsicher. Bei einem abgelehnten Zuruf darf kurz „Außer Puste“ erscheinen. Zeige den eigenen erkannten Move diskret an. Der Gegner erhält keinen Blick auf die eigenen Absichten vor der Ausführung.
- Teste im Entwicklermodus mit identischen Ausgangslagen, dass Brunos Haken stärker ist, Flo schneller erholt und ein geänderter Wert im Inspector nach dem Neustart wirkt. Änderungen an einer Instanz dürfen ihren Gegner mit gleichem Profil nicht verändern.

## 11. Die Dokumentation steuert die weitere Entwicklung

**Richte diesen Ablauf gleich zu Beginn ein.** Ich möchte später beispielsweise `Docs/Moves.md` öffnen, einen weiteren Schlag unter „Soll“ beschreiben und mit einem kurzen Auftrag die Änderung umsetzen lassen. Meine Texte müssen nach der Implementierung noch lesbar sein.

### 11.1 Dauerhafte Arbeitsregel für AGENTS.md

Verankere die folgenden Regeln konkret in der Datei im Projektstamm. Ergänze vorhandene Vorgaben, ohne sie blind zu ersetzen.

> Vor jedem Arbeitsauftrag lies die gültige AGENTS.md, Docs/INDEX.md, Docs/STATUS.md und die Bereichsdateien der betroffenen Systeme. Prüfe den tatsächlichen Code, die Assets, die vorhandenen Tests und den Arbeitsstand. Lies auch bereits gespeicherte Soll-Vorgaben, die in keinem aktuellen Git-Diff auftauchen.
>
> Nutze den aktuellen ausdrücklichen Nutzerauftrag für den Umfang und die Soll-Abschnitte für die gewünschte Funktion. Ist-Stand und Technik beschreiben den belegbaren Projektzustand. Wenn der Nutzer nur das Soll editiert hat, gleiche es nicht still an den alten Code an. Wenn der Nutzer „Setze die Änderungen aus der Doku um“ sagt, ermittle die Differenzen zwischen freigegebenem Soll und Ist. Bearbeite die beauftragten Änderungen und ihre Abhängigkeiten. Zukunftsideen bleiben unangetastet.
>
> Bei einem eindeutigen neuen Wunsch aktualisiere das betroffene Soll nachvollziehbar und erhalte fremde Details. Bei widersprüchlichen Vorgaben mit wesentlichen Auswirkungen halte den Konflikt fest, arbeite an unabhängigen Punkten weiter und frage nur bei echter Blockade nach. Ein Dokumentationsauftrag allein ist kein Auftrag, alle Ideen zu implementieren.
>
> Aktualisiere bei jedem ändernden Prompt alle betroffenen Bereichsdateien, Tests, STATUS.md und einen knappen CHANGELOG-Eintrag im selben Arbeitsgang. Dazu zählen Fehlerkorrekturen, Daten, Konfigurationen, UI, Posen, neue Sprachvarianten und sämtliche Änderungen an Nachrichtenformaten. Prüfe auch die angrenzenden Bereiche. Lasse irrelevante Dateien unverändert. Reine Verständnisfragen erzeugen keine künstlichen Änderungen.
>
> Vor dem Abschluss prüfe den Diff, die Dokumentationsprüfung und die fachlich nötigen Tests. Melde kurz geänderte Bereiche, tatsächliche Testergebnisse, geänderte Dokumente und offene Probleme. Hinterlege nach jedem Meilenstein und vor geplanten Unterbrechungen einen präzisen Wiedereinstieg in STATUS.md. Berichte nie eine vermutete Funktion als bestanden.

### 11.2 Genau eine fachliche Hauptdatei je Bereich

Nutze die Bereichsdateien aus Abschnitt 3. `Docs/INDEX.md` ist eine Tabelle mit Bereich, verantwortlicher Datei, zugehörigen Quell- und Datenpfaden, Tests und Querverweisen. Die Dokumentation eines neuen Bereichs wird beim Anlegen verlinkt. Bewahre die alte Dokumentation eines vorhandenen Projekts durch gezieltes Zusammenführen. Kein doppelter Stand in verschiedenen Ordnern.

| Bereich | Was ich dort nachlesen und ändern können soll |
|---|---|
| GameDesign / Architecture | Spielgefühl, Grenzen, Abhängigkeiten, Eigentümer von Zuständen und Datenfluss. |
| MenuAndLobby / Steam / Networking | UI und Übergänge, Einladungen und App-ID, Nachrichten und Zuständigkeit des Hosts. Je Thema die eigene Datei. |
| Voice / Commands | Mikrofon und Modell getrennt von Sprache, Aliasen, Prioritäten und Ablehnungen. |
| Moves / Combat | Neue Technik einrichten, Ausführer anbinden, Kontakt, Deckung, Schaden und Griffregeln prüfen. |
| Fighters / Ragdolls | Profile und Formeln getrennt von Körperbau, Gelenken, Posen und Aufstehen. |
| ArenaAndCamera / MatchFlow / HUDAndAudio | Ring und Bildausschnitt, Rundenzustände, sichtbare und hörbare Rückmeldungen. |
| BuildAndDelivery / Testing / Documentation | Sauberen Build erstellen, reale Abnahme durchführen und den Dokumentationsablauf pflegen. |

Verwende in jeder fachlichen Datei dieselben verständlichen Überschriften. Das folgende Muster ist auszufüllen. Eckige Platzhalter gehören nicht in die fertige Dokumentation.

~~~markdown
# [Bereich]

## Soll – vom Nutzer editierbar
- [Stabile Kennung] [Konkretes gewünschtes Verhalten und beobachtbare Abnahme]
- [Was gehört jetzt dazu, was ausdrücklich erst später?]

## Ist – aktueller Stand
| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|

## Technische Umsetzung
[Verlinkte Dateien, echte Klassen und Einstiegspunkte, Datenfluss,
betroffene Szene/Prefabs, Zustandseigentümer und Wechselwirkungen]

## Ändern und erweitern
[Konkretes Beispiel, editierbare Assets oder Felder, Einheiten,
Grenzen, abhängige Systeme und nötige Tests]

## Prüfung
[Schritte, erwartetes Ergebnis, tatsächliches Ergebnis, Umgebung,
Build oder Stand, Datum und noch nicht geprüfte Fälle]

## Offene Punkte und spätere Ideen
[Fehler, Blocker und zurückgestellte Ideen klar auseinanderhalten]
~~~

Verwende für den Stand verständliche Begriffe wie **geplant**, **teilweise umgesetzt**, **implementiert, ungeprüft**, **geprüft** und **blockiert**. Hinterlege die Prüfebene. Ein bestandener Parser-Test darf den Status „Sprache im Windows-Spiel geprüft“ nicht begründen.

**Beispiel für einen späteren Nutzerwunsch in Docs/Moves.md**  
„MOVE-021 · Linke Gerade. Wenn ich ‚Linke Gerade‘ rufe, soll der linke Handschuh einen kurzen schnellen Schlag ausführen. Kostet 9 Ausdauer. Pro Versuch maximal ein Treffer.“ Behandle das hier nur als Beispiel. Wird es später beauftragt, ergänze Definition, deutsche Aliase, Körperpose, Tests und die betroffenen Dokumente. Erhalte die Kennung und meine Soll-Beschreibung. Zeige danach im Ist-Abschnitt, welche Teile wirklich funktionieren.

### 11.3 Übergreifende Dateien und automatische Kontrolle

- `README.md` führt vom frischen Checkout zum ersten Test. Ein separater, kurzer Abschnitt richtet sich an den Freund, der nur die ZIP besitzt.
- `Docs/STATUS.md` bleibt kurz. Enthalten sind spielbarer Stand, genaue Startszene, letzte erfolgreiche Prüfung samt Umgebung, offene Blocker und nächster sinnvoller Arbeitsschritt.
- `Docs/CHANGELOG.md` hält pro änderndem Auftrag Datum, beobachtbare Änderung, betroffene Bereiche, Tests und offene Punkte fest. Keine Chatprotokolle.
- Lege eine kleine ausführbare Prüfung unter `Tools/Validation/` an. Verwende eine im Projekt verfügbare Laufzeit und dokumentiere den exakten Befehl. Prüfe Index, fehlende Bereichsdateien, Pflichtabschnitte, defekte lokale Links und die Zuordnung geänderter Quell- und Datenpfade zu Dokumenten. Berücksichtige neue, umbenannte und gelöschte Dateien. Ohne Git-Basis muss zumindest die Strukturprüfung laufen.
- Zeige verständlich, welche fachlichen Dokumente bei einer Änderung noch zu prüfen sind. Fehlende Zuordnungen oder Änderungen ohne begleitende Doku dürfen nicht still verschwinden. Verändere Nutzertexte niemals automatisch durch das Prüfskript. Es prüft die Struktur. Der bearbeitende Agent prüft die fachliche Richtigkeit.
- Teste die Prüfung mit einem absichtlich fehlerhaften Beispiel in temporären Testdaten und danach im echten Projekt. Verankere den Aufruf in `AGENTS.md` und nutze vorhandene automatisierte Prüfabläufe, falls es sie gibt.

## 12. Reihenfolge der Umsetzung

Trage die Meilensteine in `Docs/STATUS.md` ein und arbeite sie in dieser Reihenfolge ab. Nach jedem Abschnitt die kleinste aussagekräftige Prüfung ausführen, Fehler beheben und den tatsächlichen Stand festhalten. Beende die Arbeit nicht nach dem Anlegen der Ordner.

| Schritt | Ergebnis, das sich ausprobieren lässt |
|---|---|
| 1 · Fundament | Projekt öffnet, Dokumentationsregeln sind aktiv, Startszene und einfaches Menü funktionieren, Build-Werkzeug findet die nötigen Abhängigkeiten. |
| 2 · Früher Techniktest | Steam-Initialisierung, Einladung, Lobbycode, Handshake und eine Testnachricht funktionieren soweit überprüfbar. Das Mikrofon erkennt auf dem Zielgerät „Schlag ihn“. Prüfe beide nativen Abhängigkeiten bereits zusammen im Windows-Player. |
| 3 · Erster echter Schlag | Ein Zuruf wird zur Move-ID, erreicht den Host, bewegt eine physische Faust und erzeugt bei Kontakt genau einen bestätigten Treffer. Beide Ansichten übernehmen das Ergebnis. Teste ausdrücklich den Gast als Angreifer. |
| 4 · Vollständiger Kampf | Ergänze die restlichen Moves, drei Figuren, Ausdauer, Deckung, Griffe, Aufstehen, K. o. und Revanche. Erprobe Störungen und Fehlerzustände. |
| 5 · Freundestest | Poliere das Menü, passe Spielgefühl und Lesbarkeit an, baue die Windows-ZIP, prüfe sie frisch entpackt und protokolliere die getrennten Abnahmen. |

Wenn die echte Steam-Gegenstelle fehlt, nutze für die Entwicklung zwei getrennte Spielinstanzen mit lokalem Testtransport. Erhalte dieselbe Serialisierung, Rollenverteilung und Host-Simulation. Mache in der Testanzeige deutlich, welcher Transport läuft. Lege für Entwickler zusätzlich Tastaturkürzel für die acht Aktionen und ein Texteingabefeld für den Parser an. Diese Hilfen verwenden dieselben Befehle wie die Sprache und sind im regulären Freundestest standardmäßig ausgeblendet.

## 13. Windows-Paket, das ich meinem Freund geben kann

Stelle einen Unity-Menüpunkt **Side Chair Fighters > Build Private Windows Friend Test** und einen dokumentierten automatisierbaren Build-Einstieg bereit. Baue in ein frisches Zielverzeichnis und erstelle `Build/FriendTest/SideChairFighters-FriendTest-<Buildkennung>-Win64.zip`. Der Build muss bei fehlenden Pflichtbestandteilen mit einer hilfreichen Meldung scheitern.

Die entpackte ZIP enthält den vollständigen Player inklusive `SideChairFighters.exe`, Datenordner, erforderlicher Unity-Laufzeitdateien, Steam- und Sprachbibliotheken, Modell, privater App-ID-Datei, Lizenzhinweisen, `build-info.json` sowie einer kurzen deutschen `LIESMICH.txt`. Die Build-Kennung in Menü, Lobby, ZIP und Metadaten stimmt überein. Metadaten nennen Build, Unity-Version, Protokoll und Inhaltsversion. Veröffentliche weder lokale Benutzernamen noch absolute Entwicklerpfade.

**LIESMICH.txt in der ZIP** erklärt auf einer Bildschirmseite, wie beide dieselbe ZIP vollständig entpacken, Steam starten, die EXE öffnen, das Mikrofon prüfen und per Einladung oder Code beitreten. Liste die acht Aktionen mit typischen Rufen auf. Erwähne die mögliche Anzeige „Spacewar“, den Start beider EXE-Dateien vor der Einladung, Headsets gegen Rückkopplung, die Revanche sowie Hilfe bei fehlendem Overlay und fehlendem Mikrofon. Füge keine internen Stats hinzu.

Prüfe das entpackte Paket aus einem anderen Verzeichnis, möglichst mit Leerzeichen im Pfad und ohne Zugriff auf den Projektordner. Die Sprachsteuerung darf nicht zufällig nur dank lokaler Entwicklerdateien funktionieren. Nenne den Pfad zur fertigen ZIP und ihre Prüfsumme, falls tatsächlich gebaut. Eine ZIP mit Quellcode ist kein spielbarer Windows-Build.

## 14. Abnahme und Nachweise

Erstelle die entsprechenden automatisierten Tests und eine kurze, nachspielbare Zwei-PC-Checkliste in `Docs/Testing.md`. Vermerke bei jedem Ergebnis, was wirklich gelaufen ist.

### A. Regeln und Daten

- Alle Beispielphrasen aus Abschnitt 7 als Tabellentests, einschließlich „Greif ihn“ gegen „Greif ihn an“, Verneinungen, Satzzeichen, Füllwörter, fremden Gesprächen, konkurrierenden Treffern im Parser und doppelten Teilergebnissen.
- Verletzte Datenregeln, ungültige IDs, zweimaliges Setup, Modifikatorgrenzen, Regeneration, Erschöpfung, gleiche Figuren auf beiden Seiten, neu hinzugefügte Schlagvariante und die Dokumentationsprüfung.
- Befehle mit falscher Sitzung, falschem Absender, alter Runde, doppelter Nummer und ungültigem Zustand verursachen keine zweite Aktion und keinen falschen Verbrauch.

### B. Tatsächliche Physik im PlayMode

- Mindestens 30 Sekunden ohne Eingabe stabil stehen, wackeln und keinen Angriff ausführen. Treffer links und rechts, Luftschlag, Deckung, Rückstoß, Sturz, Aufstehen, echter Fußkontakt und Fehlschlag nach einem Schritt zurück.
- Erzwinge Mehrfachkontakt mit mehreren Collidern. Genau eine Wertung. Prüfe, dass ein kurzer Griff durch Kontakt entsteht, aus der Ferne fehlschlägt und bei jedem Abbruchpfad ohne verwaiste Gelenke endet.
- Prüfe gleichzeitige Griffe, gleichzeitiges K. o., Kontakte am Seil, identische Profile und mindestens drei Revanchen. Keine verbliebenen Kräfte, Trefferlisten, Gelenke, Mikrofonüberreste oder verdoppelten Handler.
- Teste die Figuren im normalen Spielerbild. Keine sichtbaren Zahlen für Kraft, Ausdauer, Leben oder andere Charakterwerte. Ein Müdigkeitseffekt muss trotzdem wahrnehmbar sein.

### C. Sprache und Netzwerk getrennt messen

Teste mit echtem Mikrofon oder zulässigen Testaufnahmen in normaler und lauter Stimme. Wiederhole die vier Kernrufe „Schlag ihn“, „Gib ihm aufs Maul“, „Greif ihn“ und „Kick ihn“ je fünfmal. Notiere richtige Aktionen, Fehlaktionen, verworfene Aktionen und Zeit vom Ende des Zurufs bis zur sichtbaren Reaktion. Ziel für die erste Abstimmung sind mindestens 16 richtige Zuordnungen aus 20 pro Person, keine doppelte Ausführung und bei normaler Verbindung typischerweise eine Reaktion in unter einer Sekunde. Das sind Testziele, keine vorab bestandenen Messungen. Teste Stille, beiläufiges Reden, Gerätewechsel und Abschalten gesondert.

Simuliere im Testtransport beispielsweise 100 ms Rundlaufzeit, schwankende Verzögerung und 2 Prozent Paketverlust. Prüfe Doppelsendungen, veraltete Zustände und Verbindungsabbruch während eines Griffs. Beide Seiten müssen denselben Sieger erhalten. Miss die Glättung aus Sicht des Gastes und prüfe, ob die Hände beim Greifen nachvollziehbar am richtigen Körper bleiben.

### D. Verbindliche Abnahme mit zwei echten Steam-Konten

| Schritt | Soll-Ergebnis |
|---|---|
| Beide starten die gleiche entpackte ZIP an zwei PCs, möglichst über unterschiedliche Internetanschlüsse. | Steam ist verbunden. Beide Mikrofone erkennen lokale Rufe. Keine zusätzlichen Installationen. |
| A erstellt die Lobby und lädt B über Steam ein. | B nimmt an. Genau zwei Personen sehen dieselben Plätze und Versionen. |
| Beide wählen eine Figur und bestätigen. | Gemeinsamer Countdown und dieselbe Ausgangsstellung. |
| B ruft „Schlag ihn“, A ruft „Block ab“. Beide sprechen auch gleichzeitig. | Nur die eigenen Figuren reagieren. Beide sehen eine übereinstimmende Wertung. |
| A ruft „Gib ihm aufs Maul“, B ruft „Kick ihn“. | Verschiedene sichtbare Bewegungen mit realen Treffer- oder Fehlschlagsfolgen. |
| A ruft „Greif ihn“, B ruft „Reiß dich los“. | Kurzzeitiger physischer Halt und saubere Trennung auf beiden PCs. |
| Beide spielen bis zum K. o. und starten eine Revanche. | Gleiches Ergebnis und frische Runde ohne Programmneustart. |
| Beide verlassen die Lobby. B hostet und A tritt per kopiertem Lobbycode bei. | Der alternative Beitritt und die umgekehrten Rollen funktionieren wirklich. |
| Der Gast trennt die Verbindung während eines Griffs. Danach wird neu verbunden und der Host verlässt die Partie. | Verständlicher Abbruch ohne eingefrorene Figuren. Beide können danach eine neue Sitzung starten. |

Prüfe zusätzlich deaktiviertes Overlay, falschen Code, unpassende Build-Kennung und volle Lobby. Wenn für einen Fall kein entsprechendes Gerät oder Konto verfügbar ist, halte ihn als **offen** fest. Ein lokaler Test, eine erfolgreiche Steam-Initialisierung oder eine erstellte Lobby belegen jeweils nur ihren eigenen Teil. Die Bezeichnung „Online-Demo mit Freund erfolgreich getestet“ ist erst nach der realen gemeinsamen Partie gerechtfertigt.

## 15. Übergabe an mich

Antworte nach der Umsetzung auf Deutsch und möglichst kurz.

1. Welcher Stand ist spielbar, welche Build-Kennung und welcher Pfad gehören dazu?
2. Was müssen mein Freund und ich jeweils anklicken?
3. Welche Zurufe wurden tatsächlich mit einem Mikrofon erkannt?
4. Welche Tests liefen im Editor, im Windows-Build, über einen Testtransport und über zwei echte Steam-Konten?
5. Welche Probleme oder ungeprüften Punkte bleiben, und wo steht die konkrete Anleitung zur Prüfung?
6. In welchen Dateien ändere ich künftig neue Moves, Sprachvarianten, Kämpferwerte und Ragdoll-Verhalten?

Gib relative, tatsächlich vorhandene Projektpfade an. Richte die nächste Sitzung so ein, dass sie mit `AGENTS.md`, `Docs/INDEX.md`, `Docs/STATUS.md` und den betroffenen Bereichsdateien direkt weiterarbeiten kann.

---

### Technische Referenzen für die Umsetzung

Prüfe vor der jeweiligen Integration die tatsächlich verwendete Version. Die Projektdateien und realen Testergebnisse bestimmen den dokumentierten Stand.

- [Steamworks – Initialisierung und Entwicklungs-App-ID](https://partner.steamgames.com/doc/sdk/api)
- [Steamworks – Beispielanwendung mit App-ID 480](https://partner.steamgames.com/doc/sdk/api/example)
- [Steamworks – Einladungsdialog](https://partner.steamgames.com/doc/api/ISteamFriends#ActivateGameOverlayInviteDialog)
- [Steamworks – Lobbys, Einladungen und Beitritt](https://partner.steamgames.com/doc/api/ISteamMatchmaking)
- [Steamworks – Nachrichten zwischen Spielern](https://partner.steamgames.com/doc/api/ISteamNetworkingMessages)
- [Vosk – Offline-Erkennung](https://alphacephei.com/vosk/) und [Modellkatalog](https://alphacephei.com/vosk/models)
