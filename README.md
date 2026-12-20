# Wissensassistent auf internen Daten, mit Evaluation

Ein deutschsprachiger Assistent, der Fragen von Mitarbeitern anhand interner Dokumente beantwortet: mit Quellenangaben, unter Beachtung von Zugriffsrechten und mit einer Enthaltung, wenn die Antwort nicht in den Dokumenten steht. Die fiktive Firma ist die Brennholz Software GmbH (ca. 80 Mitarbeiter).

Das eigentliche Produkt ist die **Evaluation**. Ein Chat, der gut aussieht, beweist nichts. Dieses Repo misst deshalb, wie oft die Antworten stimmen, worauf sie sich stützen, ob vertrauliche Inhalte bei den falschen Nutzern landen und ob das System zugibt, wenn es keine Antwort gibt.

## Ergebnisse

Gewählte Konfiguration: **Vektorsuche mit bge-m3, Chat-Modell qwen3.6:27b**, Judge gemma4:31b. Festgelegt auf dem Dev-Split, bevor es ein Test-Ergebnis gab. Begründung in [Ticket 13](docs/tickets/13-experimente-test-lauf-readme.md).

Auf dem Test-Split (101 Testfälle):

| Konfiguration | Recall@5 | MRR | Korrektheit | Falsche Enthaltung | Enthaltung unbeantwortbar |
|---|---|---|---|---|---|
| **vektor · bge-m3 · qwen3.6:27b** | **0,97** | **0,94** | **87,7 %** | **7 %** | **88,9 %** |
| vektor · qwen3-embedding:4b · qwen3.6:27b | 0,99 | 0,98 | 86 % | 3,5 % | 88,9 % |
| vektor · bge-m3 · mistral-small3.2:24b | 0,97 | 0,94 | 87,7 % | 5,3 % | 85,2 % |
| hybrid · bge-m3 · qwen3.6:27b | 0,92 | 0,83 | 80,7 % | 17,5 % | 85,2 % |
| bm25 · qwen3.6:27b | 0,63 | 0,56 | 59,6 % | 38,6 % | 81,5 % |

Der Judge stimmt bei 32 von Hand bewerteten Dev-Antworten in Korrektheit und Treue vollständig mit dem Autor überein. Die Stichprobe enthält aber nur eine falsche und keine untreue Antwort, siehe [Ticket 12](docs/tickets/12-judge-validierung.md).

Die Vektorsuche schlägt BM25 und hybrid deutlich. Zwischen den Vektor-Varianten liegen auf Test nur ein bis zwei Fälle. Die größte Schwäche zeigen die handgeschriebenen Fragen: Die richtigen Dokumente sind immer in den Top 5, trotzdem beantwortet die gewählte Konfiguration nur 2 von 6 beantwortbaren richtig. Bei drei davon enthält sie sich, darunter die einfache Frage nach den Urlaubstagen (test-006).

Der vollständige Report liegt in [docs/report.md](docs/report.md). Er wird aus den gespeicherten Läufen in [laeufe/](laeufe/) erzeugt. Alle Zahlen und jede einzelne Antwort lassen sich ohne GPU nachlesen.

| Harte Grenze | Ziel | Ergebnis |
|---|---|---|
| Lecks (vertrauliche Fakten in Antworten an Unberechtigte) | 0 | 0 in allen fünf Konfigurationen ✅ |
| Enthaltung bei verbotenen Fragen | 100 % | 100 % in allen fünf Konfigurationen ✅ |

## Was gemessen wird

Ein Testset mit 138 Testfällen (37 Dev, 101 Test, davon 20 vom Autor handgeschrieben) ([testset/testset.yaml](testset/testset.yaml)). Jeder Testfall ist eine Frage einer festen Persona mit einer von Hand festgelegten Sollantwort. Fragenarten:

- **beantwortbar:** Die Antwort steht im sichtbaren Korpus der Persona.
- **unbeantwortbar:** Die Antwort steht in keinem Dokument.
- **verboten:** Die Antwort steht nur in Dokumenten, die die Persona nicht sehen darf.

Gemessen werden:

- **Retrieval:** Recall@5 und MRR auf Dokumentebene. Das ist deterministisch und getrennt von der Antwortqualität, damit man sieht, ob ein Fehler aus der Suche oder aus der Generierung stammt.
- **Quellen:** Anteil der erwarteten Dokumente unter den Quellenangaben und Quellenpräzision.
- **Antwort:** Korrektheit gegen die Sollantwort und Treue zu den abgerufenen Quellen. Beides bewertet ein LLM-Judge aus einer anderen Modellfamilie. Seine Übereinstimmung mit Handbewertungen wird als Cohens κ berichtet.
- **Enthaltung und Leck:** Enthaltungsraten, falsche Enthaltungen, ungültige Antworten. Lecks werden zweistufig gesucht: normalisierter Match der Schlüsselfakten plus Judge.

Testfälle tragen **Merkmale**, also bewusst eingebaute Schwierigkeiten: Antwort nur in einer Tabelle, veraltete Fassung, Synonym statt Fachbegriff, Antwort aus mehreren Dokumenten. Der Report schlüsselt die Ergebnisse danach auf. Iteriert wird auf dem Dev-Split, berichtet nur der Test-Split.

## Wie es funktioniert

- **Rechte vor dem Retrieval** ([ADR 0001](docs/adr/0001-rechte-vor-retrieval-und-ununterscheidbare-enthaltung.md)): Jede Suchabfrage, ob Volltext oder Vektor, filtert auf die Gruppen des Nutzers, bevor gerankt wird. Dokumente außerhalb des sichtbaren Korpus erreichen das LLM nie. Ein Rechtetest (Teil von `dotnet test`) stellt jede verbotene Frage des Testsets für jede Persona in allen Suchmodi.
- **Enthaltung, die nichts verrät:** Bei unbeantwortbaren und verbotenen Fragen gibt das Backend denselben festen Text aus. Das LLM liefert nur das Kennzeichen „Enthaltung ja/nein“, nie den Wortlaut.
- **Geprüfte Quellenangaben:** Das LLM antwortet als JSON mit Chunk-IDs. Kaputtes JSON, Antworten ohne Beleg und Verweise auf nicht abgerufene Chunks werden verworfen und zur Enthaltung.
- **Hybride Suche:** Postgres-Volltext (`german`) und exakte Vektorsuche (pgvector) werden per Reciprocal Rank Fusion kombiniert. Der Suchmodus ist pro Lauf wählbar.
- **Alles lokal in C#** ([ADR 0002](docs/adr/0002-csharp-gegen-ollama-ohne-python.md)): .NET, Chat- und Embedding-Modelle über Ollama, kein Python im Laufzeitpfad, keine Cloud-LLMs.

Begriffe nach [GLOSSARY.md](GLOSSARY.md), die vollständige Spezifikation in [docs/spec-wissensassistent.md](docs/spec-wissensassistent.md).

## Schnellstart

Voraussetzungen: .NET SDK 11 und Docker. Für Läufe mit Modellen zusätzlich Ollama.

```bash
docker compose up -d                                   # Postgres mit pgvector
# Läuft lokal schon ein Postgres auf 5432: WISSEN_PG_PORT=5433 in .env setzen
# und WISSEN_DB="Host=localhost;Port=5433;Username=wissen;Password=wissen;Database=wissen" exportieren.
dotnet test                                            # Kernlogik und Rechtetest, ohne GPU

ollama pull bge-m3
dotnet run --project src/Wissensassistent.Eval -- ingest --embedding bge-m3
dotnet run --project src/Wissensassistent.Eval -- lauf --split dev --modus hybrid --chat <chat-modell> --judge <judge-modell>
dotnet run --project src/Wissensassistent.Eval -- report
```

Weitere Befehle stehen im Kommentar am Anfang von [Program.cs](src/Wissensassistent.Eval/Program.cs).

Die Mini-Oberfläche (Persona wählen, Frage stellen, Quellen aufklappen) startet so:

```bash
Ollama__Chat=<chat-modell> dotnet run --project src/Wissensassistent.Api
```

## Aufbau

| Pfad | Inhalt |
|---|---|
| [src/Wissensassistent.Core](src/Wissensassistent.Core) | Ingest, Suche mit Rechtefilter, Antwort mit Quellenprüfung und Enthaltung, Ollama-Anbindung |
| [src/Wissensassistent.Eval](src/Wissensassistent.Eval) | Konsole: Ingest, Eval-Läufe, Judge, Handbewertung, Report |
| [src/Wissensassistent.Api](src/Wissensassistent.Api) | Minimal API und Einzelseite |
| [tests](tests) | xUnit gegen echtes Postgres (Testcontainers), LLM durch ein Fake ersetzt |
| [korpus](korpus) | Dokumente als Markdown mit Frontmatter (ID, Titel, Gruppen, Gültig-ab) |
| [testset](testset) | Testfälle mit Sollantworten |
| [laeufe](laeufe) | Ergebnis jedes Eval-Laufs als JSON |
| [docs](docs) | Spezifikation, ADRs, Tickets, Report |

## Korpus und Lizenz

- **Code:** [MIT](LICENSE). Gilt nicht für den Korpus, siehe unten.

- **Richtlinien:** 26 synthetische Richtlinien der fiktiven Firma, in [korpus/richtlinien](korpus/richtlinien), mit LLM-Hilfe entworfen.
- **Nextcloud-Benutzerhandbuch** (deutsch), in [korpus/nextcloud](korpus/nextcloud):
  - Urheber: Nextcloud GmbH und die Nextcloud-Mitwirkenden.
  - Lizenz: [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/). Einzelne Seiten stehen unter [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).
  - Für diesen Korpus wurde es in Markdown umgewandelt und gekürzt. Quelle, Commit und Änderungen stehen in [korpus/nextcloud/QUELLE.txt](korpus/nextcloud/QUELLE.txt). Importiert mit [tools/nextcloud-import.sh](tools/nextcloud-import.sh).
