# Deutsche Zurufe

## Soll – vom Nutzer editierbar

- CMD-001 · Eine vollständige Äußerung darf höchstens eine der folgenden Aktionen anfordern. Ein Name, eine Farbe oder ein Weckwort ist überflüssig.
- CMD-002 · Die längste vollständige Formulierung hat Vorrang. „Greif ihn“ fordert einen Griff an, „Greif ihn an“ einen Schlag. Ein kurzes Zögern nach „Gib ihm“ darf den Haken nicht in eine Gerade verwandeln.
- CMD-003 · Verneinungen, Alternativen, widersprüchliche Rufe und Gesprächsfetzen verwerfen. Großschreibung, Satzzeichen, Umlaute, ß, „auf's“, „auf das“ und wenige Füllwörter zulassen.
- CMD-004 · Neue Synonyme gehören in die Sprachdatei. Österreichische Varianten wie „Hau eam ane rein“ und „Gib eam aufs Maul“ erst nach einem Hörtest aufnehmen.

| Aktion | Move-ID | Abzunehmende Rufe |
|---|---|---|
| Gerade | `punch.quick` | Schlag ihn, Schlag zu, Hau zu, Box ihn, Hau ihn, Gib ihm, Greif ihn an, Schlag ihm ins Gesicht |
| Haken | `punch.heavy` | Gib ihm aufs Maul, Hau ihm eine rein, Hau ihm aufs Maul, Hau fest zu, Schlag hart zu, Gib ihm eine, Zieh durch, Haken |
| Frontkick | `kick.front` | Kick ihn, Kick, Tritt ihn, Tritt zu, Gib ihm einen Kick, Tritt ihm in den Bauch |
| Griff | `grab.short` | Greif ihn, Pack ihn, Schnapp ihn dir, Pack ihn dir, Halt ihn fest, Greif zu |
| Loslassen oder befreien | `grab.release` | Lass los, Loslassen, Lass ihn los, Befrei dich, Reiß dich los |
| Deckung | `guard.high` | Block, Block ab, Deckung, Schütz dich, Hände hoch, Deck dich |
| Vor | `step.in` | Geh ran, Näher ran, Geh vor, Vorwärts, Geh zu ihm |
| Zurück | `step.out` | Zurück, Geh zurück, Abstand, Geh weg, Weich zurück |

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| CMD-001 | geprüft im EditMode und mit synthetischen Signalen | Alle 49 Rufe erreichen die passende ID. | Echte Mikrofone und Sprecher offen. |
| CMD-002 | geprüft im EditMode | Der Parser erhält nur das abgeschlossene Segment. Das längste vollständige Wortmuster gewinnt. | Bei langen Pausen kann ein zweiter Ruf entstehen. |
| CMD-003 | geprüft im EditMode und in 21 synthetischen Negativfällen | Unbekannte Wörter, Verneinungen und mehrere Befehle im selben Segment liefern keine ID. | Spontane Gespräche mit offenem Mikrofon offen. |
| CMD-004 | teilweise umgesetzt | Sprachdaten und Bewegungscode sind getrennt. | Für Dialekt fehlen noch Hörproben. |

## Technische Umsetzung

[Commands.txt](../My%20project/Assets/SideChairFighters/Data/Languages/de/Commands.txt) ist das UTF-8-Textasset der Szene. [GermanCommands](../My%20project/Assets/SideChairFighters/Scripts/Commands/GermanCommands.cs) prüft beim Laden je Zeile eine eindeutige ID und mindestens einen eindeutigen Alias. Eine ID hat zwei durch einen Punkt getrennte Bestandteile und höchstens 32 Zeichen. Jeder Teil beginnt mit einem Kleinbuchstaben, danach sind auch Ziffern und Unterstriche erlaubt. [DemoSetup.ValidateData](../My%20project/Assets/SideChairFighters/Editor/DemoSetup.cs) gleicht die IDs mit dem [Move-Katalog](Moves.md) ab.

Der Parser zerlegt höchstens 120 Zeichen in Wörter. Er prüft Ausschlusswörter wie „nicht“, „oder“, „und“ und den Vosk-Platzhalter `[unk]`. Bis zu drei Füllwörter aus „bitte“, „jetzt“, „mal“, „komm“, „äh“, „ähm“, „hey“, „doch“ entfallen. Anschließend muss die gesamte verbleibende Folge mit höchstens acht Wörtern passen. So verdrängt bei „Gib ihm einen Kick“ die vollständige Formulierung sowohl „Gib ihm“ als auch „Kick“. Für den Vergleich sind ß und ss gleichwertig. Das akustische Modell erhält die ursprüngliche Schreibweise mit ß.

[DemoGame.Parse](../My%20project/Assets/SideChairFighters/Scripts/Core/DemoGame.cs) liest das Ergebnis. Im Mikrofontest erscheint die erkannte Aktion lokal. In der aktiven Runde durchläuft die ID den [Host](Networking.md). Der Parser entscheidet weder über Ausdauer noch über Treffer.

## Ändern und erweitern

Für ein weiteres Synonym am Ende der passenden Zeile in der Sprachdatei einen senkrechten Strich und den vollständigen Zuruf ergänzen, etwa `|Geh näher` bei `step.in`. Einen positiven und einen ähnlich klingenden negativen Fall in [VoiceTests](../My%20project/Assets/SideChairFighters/Tests/EditMode/VoiceTests.cs) aufnehmen. Setup und die [akustische Prüfung](Voice.md) wiederholen. Die Sprachdatei neu in den Player bauen. Für eine neue Technik zuerst [Moves](Moves.md) lesen. Die nur im Test angelegte `punch.jab_left` gehört nicht in den ausgelieferten Katalog.

## Prüfung

Am 27.12.2026 liefen unter Unity 6000.7.0f1 auf Windows die 43 EditMode-Fälle der Klasse `SCF.Tests.VoiceTests` erfolgreich, darunter alle 49 Rufe als Tabellen, Schreibweisen, Störsätze, doppelte Aliase, Segmentgrenzen und die isolierte „Linke Gerade“. Im Entwicklungsmodus das Textfeld mit „Greif ihn“, „Greif ihn an“, „Gib ihm aufs Maul“, „Nicht schlagen“ und „Kick oder Schlag“ prüfen. Erwartet sind Griff, Gerade, Haken und zweimal keine Aktion. Die Bedienung mit echten Mikrofonen bleibt Teil der [Zwei-PC-Abnahme](Testing.md).

## Offene Punkte und spätere Ideen

Die kleine Grammatik kann Alltagswörter mit sehr kurzen Rufen verwechseln. Bei jeder neuen Formulierung die Negativfälle erneut sprechen. Dialektvarianten und weitere Sprachen sind zurückgestellt.
