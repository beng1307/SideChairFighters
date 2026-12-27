# Deutsche und englische Zurufe

## Soll – vom Nutzer editierbar

- CMD-001 · Eine vollständige Äußerung darf höchstens eine der folgenden Aktionen anfordern. Ein Name, eine Farbe oder ein Weckwort ist überflüssig.
- CMD-002 · Die längste vollständige Formulierung hat Vorrang. „Greif ihn“ fordert einen Griff an, „Greif ihn an“ einen Schlag. Ein kurzes Zögern nach „Gib ihm“ darf den Haken nicht in eine Gerade verwandeln.
- CMD-003 · Verneinungen, Alternativen, widersprüchliche Rufe und Gesprächsfetzen verwerfen. Großschreibung, Satzzeichen, Umlaute, ß, „auf's“, „auf das“ und wenige Füllwörter zulassen.
- CMD-004 · Neue Synonyme gehören in die Sprachdatei. Österreichische Varianten wie „Hau eam ane rein“ und „Gib eam aufs Maul“ erst nach einem Hörtest aufnehmen.
- CMD-005 · Deutsche und englische Rufe sollen alle Angriffe, Griffe, Deckung und die Bewegung im Ring steuern. Links und rechts beziehen sich auf die aktuelle Kampfausrichtung der eigenen Figur. Dazu kommen Diagonalen, Umkreisen, Ausrichten und Anhalten.

| Aktion | Move-ID | Abzunehmende Rufe auf Deutsch | Abzunehmende Rufe auf Englisch |
|---|---|---|---|
| Gerade | `punch.quick` | Schlag ihn, Schlag zu, Hau zu, Box ihn, Hau ihn, Gib ihm, Greif ihn an, Schlag ihm ins Gesicht | Punch him, Hit him, Quick punch |
| Haken | `punch.heavy` | Gib ihm aufs Maul, Hau ihm eine rein, Hau ihm aufs Maul, Hau fest zu, Schlag hart zu, Gib ihm eine, Zieh durch, Haken | Heavy punch, Hit him hard, Throw a hook |
| Frontkick | `kick.front` | Kick ihn, Kick, Tritt ihn, Tritt zu, Gib ihm einen Kick, Tritt ihm in den Bauch | Kick him, Kick, Front kick |
| Griff | `grab.short` | Greif ihn, Pack ihn, Schnapp ihn dir, Pack ihn dir, Halt ihn fest, Greif zu | Grab him, Hold him |
| Loslassen oder befreien | `grab.release` | Lass los, Loslassen, Lass ihn los, Befrei dich, Reiß dich los | Let go, Release him, Break free |
| Deckung | `guard.high` | Block, Block ab, Deckung, Schütz dich, Hände hoch, Deck dich | Block, Block it, Hands up |
| Vor | `step.in` | Geh ran, Näher ran, Geh vor, Vorwärts, Geh zu ihm, Geh auf ihn zu | Move forward, Go forward, Move closer, Walk towards him |
| Zurück | `step.out` | Zurück, Geh zurück, Abstand, Geh weg, Weich zurück, Geh auf Abstand | Move back, Go back, Back away, Keep your distance |
| Links | `step.left` | Geh nach links, Geh links, Nach links | Move left, Go left, Step left |
| Rechts | `step.right` | Geh nach rechts, Geh rechts, Nach rechts | Move right, Go right, Step right |
| Vorne links | `step.in_left` | Geh nach vorne links, Geh vor links | Move forward left, Go forward left |
| Vorne rechts | `step.in_right` | Geh nach vorne rechts, Geh vor rechts | Move forward right, Go forward right |
| Hinten links | `step.out_left` | Geh nach hinten links, Geh zurück links | Move back left, Go back left |
| Hinten rechts | `step.out_right` | Geh nach hinten rechts, Geh zurück rechts | Move back right, Go back right |
| Umkreisen | `move.circle` | Umkreis ihn, Kreis um ihn | Circle him, Go around him |
| Ausrichten | `move.face` | Dreh dich zu ihm, Sieh ihn an | Face him, Turn to face him |
| Anhalten | `move.stop` | Bleib stehen, Stopp | Stop, Stand still, Stop moving |

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| CMD-001 | geprüft im EditMode und mit synthetischen Signalen | Alle bisherigen 49 deutschen Rufe bleiben erhalten. Die beiden Sprachkataloge ordnen pro vollständigem Ruf eine ID zu. | Echte Mikrofone und Sprecher offen. |
| CMD-002 | geprüft im EditMode | Der Parser erhält nur das abgeschlossene Segment. Das längste vollständige Wortmuster gewinnt. | Bei langen Pausen kann ein zweiter Ruf entstehen. |
| CMD-003 | geprüft im EditMode und in je 21 synthetischen Negativfällen pro Sprache | Unbekannte Wörter, Verneinungen und mehrere Befehle im selben Segment liefern keine ID. | Spontane Gespräche mit offenem Mikrofon offen. |
| CMD-004 | teilweise umgesetzt | Sprachdaten und Bewegungscode sind getrennt. | Für Dialekt fehlen noch Hörproben. |
| CMD-005 | geprüft mit synthetischen Windows-Stimmen | 71 deutsche und 46 englische Zurufe decken dieselben 17 Aktionen ab. | Beide Sprachen am echten Mikrofon und die Richtungen im Online-Kampf offen. |

## Technische Umsetzung

Die Szene enthält zwei UTF-8-Textassets für [Deutsch](../My%20project/Assets/SideChairFighters/Data/Languages/de/Commands.txt) und [Englisch](../My%20project/Assets/SideChairFighters/Data/Languages/en/Commands.txt). [GermanCommands](../My%20project/Assets/SideChairFighters/Scripts/Commands/GermanCommands.cs) prüft beim Laden je Zeile eine eindeutige ID und mindestens einen eindeutigen Alias. Beide Dateien müssen dieselben IDs enthalten. Gleichlautende Rufe wie „Kick“ und „Block“ müssen in beiden Sprachen dieselbe Aktion bedeuten. Der lokale [Erkenner](Voice.md) lädt nur den gewählten Wortschatz. Eine ID hat zwei durch einen Punkt getrennte Bestandteile und höchstens 32 Zeichen. Jeder Teil beginnt mit einem Kleinbuchstaben, danach sind auch Ziffern und Unterstriche erlaubt. [DemoSetup.ValidateData](../My%20project/Assets/SideChairFighters/Editor/DemoSetup.cs) gleicht die IDs mit dem [Move-Katalog](Moves.md) ab.

Der Parser zerlegt höchstens 120 Zeichen in Wörter. Er prüft Ausschlusswörter wie „nicht“, „oder“, „und“, „don’t“, „never“, „or“, „and“ und den Vosk-Platzhalter `[unk]`. Bis zu drei Füllwörter aus „bitte“, „jetzt“, „mal“, „komm“, „äh“, „ähm“, „hey“, „doch“, „please“, „now“ entfallen. Anschließend muss die gesamte verbleibende Folge mit höchstens acht Wörtern passen. So verdrängt bei „Gib ihm einen Kick“ die vollständige Formulierung sowohl „Gib ihm“ als auch „Kick“. Für den Vergleich sind ß und ss gleichwertig. Das akustische Modell erhält die ursprüngliche Schreibweise mit ß.

[DemoGame.Parse](../My%20project/Assets/SideChairFighters/Scripts/Core/DemoGame.cs) liest das Ergebnis. Im Mikrofontest erscheint die erkannte Aktion lokal. In der aktiven Runde durchläuft die ID den [Host](Networking.md). Der Parser entscheidet weder über Ausdauer noch über Treffer.

## Ändern und erweitern

Für ein weiteres Synonym am Ende der passenden Zeile in der Sprachdatei einen senkrechten Strich und den vollständigen Zuruf ergänzen, etwa `|Geh näher` bei `step.in`. Einen positiven und einen ähnlich klingenden negativen Fall in [VoiceTests](../My%20project/Assets/SideChairFighters/Tests/EditMode/VoiceTests.cs) aufnehmen. Setup und die [akustische Prüfung](Voice.md) wiederholen. Die Sprachdatei neu in den Player bauen. Für eine neue Technik zuerst [Moves](Moves.md) lesen und die ID in beiden Sprachdateien ergänzen. Die nur im Test angelegte `punch.jab_left` gehört nicht in den ausgelieferten Katalog.

## Prüfung

Für den ersten Stand mit 49 deutschen Rufen liefen am 27.12.2026 unter Unity 6000.7.0f1 auf Windows die 43 EditMode-Fälle der Klasse `SCF.Tests.VoiceTests` erfolgreich, darunter alle 49 Rufe als Tabellen, Schreibweisen, Störsätze, doppelte Aliase, Segmentgrenzen und die isolierte „Linke Gerade“. Im erweiterten Windows-EditMode-Test bestanden am selben Tag alle 84 Fälle, darunter sämtliche Tabellenzeilen, Konflikte zwischen den Übersetzungen und die Trennung der Wortschätze. Die [synthetische Audioprobe](Voice.md) bestand mit beiden Sprachen, einschließlich „Geh auf Abstand“, „Umkreis ihn“, „Move forward left“ und „Stop moving“. Im Entwicklungsmodus das Textfeld mit „Greif ihn“, „Greif ihn an“, „Gib ihm aufs Maul“, „Nicht schlagen“ und „Kick oder Schlag“ prüfen. Erwartet sind Griff, Gerade, Haken und zweimal keine Aktion. Die Bedienung mit echten Mikrofonen bleibt Teil der [Zwei-PC-Abnahme](Testing.md).

## Offene Punkte und spätere Ideen

Die kleine Grammatik kann Alltagswörter mit sehr kurzen Rufen verwechseln. Bei jeder neuen Formulierung die Negativfälle erneut sprechen. Dialektvarianten und zusätzliche Sprachen über Deutsch und Englisch hinaus sind zurückgestellt.
