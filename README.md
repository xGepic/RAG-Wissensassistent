# Wissensassistent mit Evaluation

Ein Assistent, der Fragen von Mitarbeitern beantwortet. Er sucht die Antwort in den internen Dokumenten einer Firma und nennt dazu seine Quellen. Jeder Mitarbeiter bekommt nur Antworten aus Dokumenten, die er sehen darf. Steht die Antwort nirgends, sagt der Assistent das, statt etwas zu erfinden. Die Firma ist erfunden: die Brennholz Software GmbH mit rund 80 Mitarbeitern.

Der Schwerpunkt liegt auf der **Messung**. Ein Chat, der gut aussieht, beweist nichts. Deshalb prüft dieses Projekt mit 138 Testfragen:

- Wie oft stimmt die Antwort?
- Findet die Suche die richtigen Dokumente?
- Gelangen vertrauliche Inhalte an Mitarbeiter, die sie nicht sehen dürfen?
- Gibt der Assistent zu, wenn er keine Antwort hat?

## Ergebnisse

Zwei Regeln dürfen nie gebrochen werden. Alle fünf getesteten Varianten halten sie ein:

| Regel | Ziel | Ergebnis |
|---|---|---|
| Vertrauliche Fakten in Antworten an Unberechtigte | 0 | 0 ✅ |
| Bei verbotenen Fragen keine Antwort geben | 100 % | 100 % ✅ |

Gewählt ist die **Vektorsuche mit dem Embedding-Modell bge-m3 und dem Chat-Modell qwen3.6:27b**. Die Wahl fiel auf den Übungsfragen, bevor es Ergebnisse auf den Prüffragen gab. Die Begründung steht in [Ticket 13](docs/tickets.md).

Ergebnisse auf den 101 Prüffragen:

| Variante | Richtiges Dokument unter den ersten 5 | Antwort richtig | Antwort verweigert, obwohl möglich |
|---|---|---|---|
| **Vektorsuche · bge-m3 · qwen3.6:27b** | **97 %** | **87,7 %** | **7 %** |
| Vektorsuche · qwen3-embedding:4b · qwen3.6:27b | 99 % | 86 % | 3,5 % |
| Vektorsuche · bge-m3 · mistral-small3.2:24b | 97 % | 87,7 % | 5,3 % |
| Hybride Suche · bge-m3 · qwen3.6:27b | 92 % | 80,7 % | 17,5 % |
| Stichwortsuche · qwen3.6:27b | 63 % | 59,6 % | 38,6 % |

Was die Zahlen zeigen:

- Die Vektorsuche ist klar besser als die Stichwortsuche und die hybride Suche. Die drei Vektor-Varianten liegen nur ein bis zwei Fragen auseinander.
- Die größte Schwäche zeigt sich bei den Fragen, die der Autor selbst geschrieben hat. Unter den Prüffragen sind 6 davon beantwortbar. Die Suche findet dort immer die richtigen Dokumente, trotzdem beantwortet der Assistent nur 2 richtig. Bei 3 verweigert er die Antwort, sogar bei der einfachen Frage nach den Urlaubstagen.
- Ob eine Antwort stimmt, bewertet ein zweites Sprachmodell (der „Judge“). Der Autor hat 32 Antworten selbst bewertet und kam zum selben Urteil wie der Judge. Unter diesen 32 war allerdings nur eine falsche Antwort, deshalb ist dieser Vergleich nur ein grober Hinweis. Mehr dazu in [Ticket 12](docs/tickets.md).

Alle Zahlen und jede einzelne Antwort stehen im [Report](docs/report.md). Er wird aus den gespeicherten Läufen in [laeufe/](laeufe/) erzeugt und lässt sich ohne Grafikkarte lesen.

## Wie gemessen wird

Die Testfragen stehen in [testset/testset.yaml](testset/testset.yaml). Jede Frage stellt eine von sechs erfundenen Personen, die unterschiedliche Dokumente sehen dürfen. Zu jeder Frage ist vorab festgelegt, was die richtige Antwort ist. 118 der 138 Fragen und alle Sollantworten hat ein Sprachmodell (Claude) entworfen; der Autor hat jede geprüft und 20 Fragen selbst geschrieben. Es gibt drei Arten von Fragen:

- **beantwortbar:** Die Antwort steht in einem Dokument, das die Person sehen darf.
- **unbeantwortbar:** Die Antwort steht in keinem Dokument.
- **verboten:** Die Antwort steht nur in Dokumenten, die die Person nicht sehen darf, etwa Gehälter.

Bei unbeantwortbaren und verbotenen Fragen muss der Assistent die Antwort verweigern.

Viele Fragen sind absichtlich schwierig. Die Antwort steht zum Beispiel nur in einer Tabelle, die Frage nutzt ein anderes Wort als das Dokument, oder es gibt eine alte und eine neue Fassung der Regel. Der Report zeigt die Ergebnisse auch getrennt nach diesen Schwierigkeiten.

Die Fragen sind in zwei Gruppen geteilt: 37 Übungsfragen zum Ausprobieren und 101 Prüffragen für die Ergebnisse. So kann das System nicht auf die Prüffragen hin optimiert werden.

## Wie es funktioniert

- **Rechte zuerst** ([ADR 0001](docs/adr/0001-rechte-vor-retrieval-und-ununterscheidbare-enthaltung.md)): Die Suche filtert zuerst nach den Rechten der Person und sucht erst dann. Dokumente, die jemand nicht sehen darf, erreichen das Sprachmodell nie. Ein automatischer Test prüft das für jede verbotene Frage.
- **Die Verweigerung verrät nichts:** Bei unbeantwortbaren und verbotenen Fragen kommt immer derselbe feste Satz. Man kann daran nicht erkennen, ob es ein geheimes Dokument gibt.
- **Geprüfte Quellen:** Das Sprachmodell muss zu jeder Aussage die Textstelle nennen, aus der sie stammt. Nennt es eine Stelle, die die Suche gar nicht geliefert hat, wird die Antwort verworfen.
- **Alles lokal** ([ADR 0002](docs/adr/0002-csharp-gegen-ollama-ohne-python.md)): Das Projekt ist in C# geschrieben. Die Sprachmodelle laufen über Ollama auf dem eigenen Rechner. Es gehen keine Daten in eine Cloud.

Diagramme zum Aufbau, zu den Abläufen und zur Installation zeigen die [Bausteinsicht](docs/arc42/bausteinsicht.md), die [Laufzeitsicht](docs/arc42/laufzeitsicht.md) und die [Verteilungssicht](docs/arc42/verteilungssicht.md). Die Fachbegriffe erklärt [GLOSSARY.md](GLOSSARY.md). Den ursprünglichen Plan beschreibt die [Spezifikation](docs/spec-wissensassistent.md).

## Selbst ausprobieren

Du brauchst Docker, Ollama und eine Grafikkarte mit 24 GB Speicher. Beim ersten Mal die Modelle holen und die Dokumente einlesen (dafür zusätzlich das .NET SDK 11):

```bash
ollama pull bge-m3
ollama pull qwen3.6:27b
docker compose up -d
dotnet run --project src/Wissensassistent.Eval -- ingest --embedding bge-m3
```

Danach genügt zum Starten:

```bash
docker compose up -d
```

Dann im Browser http://localhost:5147 öffnen. Die Startseite zeigt die Messergebnisse als Diagramme, darunter kann man eine Person wählen und eine Frage stellen. Die erste Antwort dauert etwas länger, weil Ollama das Modell erst lädt. Beenden mit `docker compose stop`.

Läuft auf deinem Rechner schon ein Postgres auf Port 5432, setze `WISSEN_PG_PORT=5433` in einer Datei `.env` und für die Konsole `WISSEN_DB="Host=localhost;Port=5433;Username=wissen;Password=wissen;Database=wissen"` als Umgebungsvariable.

Tests und Messläufe:

```bash
dotnet test               # alle Tests, ohne Grafikkarte
dotnet run --project src/Wissensassistent.Eval -- lauf --split dev --modus vektor --embedding bge-m3 --chat qwen3.6:27b
dotnet run --project src/Wissensassistent.Eval -- report
```

Eine statische Fassung der Webseite ohne Server, Ollama und Grafikkarte erzeugt `dotnet run --project src/Wissensassistent.Eval -- demo` im Ordner `demo/`. Statt freier Fragen zeigt sie die gespeicherten Antworten aus `laeufe/` und lässt sich auf jedem Webspace ablegen.

Weitere Befehle stehen am Anfang von [Program.cs](src/Wissensassistent.Eval/Program.cs).

## Aufbau

| Ordner | Inhalt |
|---|---|
| [src/Wissensassistent.Core](src/Wissensassistent.Core) | Dokumente einlesen, suchen mit Rechtefilter, Antwort mit Quellenprüfung |
| [src/Wissensassistent.Eval](src/Wissensassistent.Eval) | Messläufe, Judge, Report |
| [src/Wissensassistent.Api](src/Wissensassistent.Api) | Kleine Webseite mit Schnittstelle |
| [tests](tests) | Automatische Tests |
| [korpus](korpus) | Die Dokumente der Firma |
| [testset](testset) | Die Testfragen mit richtigen Antworten |
| [laeufe](laeufe) | Das Ergebnis jedes Messlaufs |
| [bewertungen](bewertungen) | Die Bewertungen des Autors |
| [docs](docs) | Report, Diagramme (arc42), Spezifikation, Entscheidungen (ADRs), Tickets |

## Lizenz und Quellen

- **Code:** [MIT](LICENSE). Das gilt nicht für die Dokumente der Firma, siehe unten.
- **Richtlinien:** 26 erfundene Richtlinien der Firma in [korpus/richtlinien](korpus/richtlinien), mit Hilfe eines Sprachmodells entworfen.
- **Nextcloud-Benutzerhandbuch** (deutsch) in [korpus/nextcloud](korpus/nextcloud):
  - Urheber: Nextcloud GmbH und die Nextcloud-Mitwirkenden.
  - Lizenz: [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/). Einzelne Seiten stehen unter [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).
  - Für dieses Projekt in Markdown umgewandelt und gekürzt. Quelle, Version und Änderungen stehen in [korpus/nextcloud/QUELLE.txt](korpus/nextcloud/QUELLE.txt). Importiert mit [tools/nextcloud-import.sh](tools/nextcloud-import.sh).
