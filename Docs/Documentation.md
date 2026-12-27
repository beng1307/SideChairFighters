# Arbeitsablauf für Änderungen

## Soll – vom Nutzer editierbar

- DOC-001 · Eine fachliche Hauptdatei je Bereich. Durch Änderung des Solls kann ich einen Auftrag vorbereiten. Meine Formulierung und ihre Kennung bleiben bestehen.
- DOC-002 · Vor der Umsetzung alle betroffenen Soll-Abschnitte lesen. Mit jeder Änderung Tests, Bereichsdateien, Status und Änderungsprotokoll pflegen. Die automatische Kontrolle meldet Lücken und schreibt keine Nutzertexte um.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| DOC-001 | eingerichtet | Der [Index](INDEX.md) führt zu 17 Bereichen mit einheitlichen Abschnitten. | Fachlicher Abgleich bleibt manuell. |
| DOC-002 | implementiert | Die Prüfung meldet fehlende Abschnitte, Dokumente, Links und Zuordnungen. | Ohne Basiskommit ist kein Änderungsvergleich möglich. |

## Technische Umsetzung

[AGENTS.md](../AGENTS.md) regelt Auftrag und Arbeitsweise. [docs.py](../Tools/Validation/docs.py) nutzt Python ab 3.9 und Git. Die dritte Indexspalte enthält in Backticks die Pfade ab Repository-Stamm. Ordner enden mit einem Schrägstrich. Der längste passende Pfad gilt, gleich lange passende Pfade gelten gemeinsam. Eine Meta-Datei folgt ihrem Asset. Neue Dateien einschließlich unversionierter Pfade, gelöschte Dateien und beide Namen einer Umbenennung zählen. Ohne Git-Basis läuft die Strukturprüfung mit vorhandenen Quellen. Eine absichtlich gesetzte, falsche Basis lässt die Prüfung fehlschlagen.

## Ändern und erweitern

Für eine neue Gerade im [Move-Soll](Moves.md) eine eigene Kennung, Auslöser, Kosten und erwarteten Kontakt beschreiben. Beim Auftrag „Setze die Änderungen aus der Doku um“ zuerst die Differenz zum Ist prüfen. Beim Hinzufügen eines Bereichs den Namen in AREAS und eine Tabellenzeile in INDEX ergänzen. Die Überschriften heißen „Soll – vom Nutzer editierbar“, „Ist – aktueller Stand“, „Technische Umsetzung“, „Ändern und erweitern“, „Prüfung“ und „Offene Punkte und spätere Ideen“. Die Einstufungen geplant, teilweise umgesetzt, implementiert und ungeprüft, geprüft oder blockiert jeweils mit Prüfebene angeben.

## Prüfung

Vom Repository-Stamm aus `python3 Tools/Validation/docs.py --self-test` ausführen. Die temporäre Kopie muss fehlendes Soll, ungültigen Link, unbekannten Pfad und fehlende Begleitdokumentation erkennen. Anschließend muss der echte Stand ohne Fehler durchlaufen. Regelmäßig `python3 Tools/Validation/docs.py` verwenden. Für einen bereits eingecheckten Auftrag mit Vorgänger `python3 Tools/Validation/docs.py --base HEAD~1` verwenden. Prüfergebnis vom 27.12.2026 unter [Testing](Testing.md).

## Offene Punkte und spätere Ideen

Die Prüfung bewertet weder den Inhalt des Solls noch die Qualität der Tests. Beim Umbau von Ordnern alte Pfade bis zum abgeschlossenen Vergleich im Index belassen.
