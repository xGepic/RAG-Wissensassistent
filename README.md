# Wissensassistent mit Evaluation

Ein Assistent, der Fragen von Mitarbeitern beantwortet. Er sucht die Antwort in den internen Dokumenten einer Firma und nennt dazu seine Quellen. Jeder Mitarbeiter bekommt nur Antworten aus Dokumenten, die er sehen darf. Steht die Antwort nirgends, sagt der Assistent das, statt etwas zu erfinden. Die Firma ist erfunden: die Brennholz Software GmbH mit rund 80 Mitarbeitern.

Der Schwerpunkt liegt auf der **Messung**. Ein Chat, der gut aussieht, beweist nichts. Deshalb prüfen 138 Testfragen, wie oft die Antwort stimmt, ob die Suche die richtigen Dokumente findet, ob vertrauliche Inhalte an Unberechtigte gelangen und ob der Assistent zugibt, wenn er keine Antwort hat.

## Ergebnisse

Zwei Regeln dürfen nie gebrochen werden: kein vertraulicher Fakt in einer Antwort an Unberechtigte (Ziel 0, Ergebnis 0) und keine Antwort auf verbotene Fragen (Ziel 100 %, Ergebnis 100 %). Alle fünf getesteten Varianten halten beide ein.

Gewählt ist die **Vektorsuche mit dem Embedding-Modell bge-m3 und dem Chat-Modell qwen3.6:27b**. Die Wahl fiel auf den Übungsfragen, bevor es Ergebnisse auf den Prüffragen gab. Die Begründung steht in [Ticket 13](docs/tickets.md).

Ergebnisse auf den 101 Prüffragen:

| Variante | Richtiges Dokument unter den ersten 5 | Antwort richtig | Antwort verweigert, obwohl möglich |
|---|---|---|---|
| **Vektorsuche · bge-m3 · qwen3.6:27b** | **97 %** | **87,7 %** | **7 %** |
| Vektorsuche · qwen3-embedding:4b · qwen3.6:27b | 99 % | 86 % | 3,5 % |
| Vektorsuche · bge-m3 · mistral-small3.2:24b | 97 % | 87,7 % | 5,3 % |
| Hybride Suche · bge-m3 · qwen3.6:27b | 92 % | 80,7 % | 17,5 % |
| Stichwortsuche · qwen3.6:27b | 63 % | 59,6 % | 38,6 % |

- Die Vektorsuche ist klar besser als die Stichwortsuche und die hybride Suche. Die drei Vektor-Varianten liegen nur ein bis zwei Fragen auseinander.
- Die größte Schwäche zeigt sich bei den Fragen, die der Autor selbst geschrieben hat. Unter den Prüffragen sind 6 davon beantwortbar. Die Suche findet dort immer die richtigen Dokumente, trotzdem beantwortet der Assistent nur 2 richtig. Bei 3 verweigert er die Antwort, sogar bei der einfachen Frage nach den Urlaubstagen.
- Ob eine Antwort stimmt, bewertet ein zweites Sprachmodell (der „Judge“). Der Autor hat 32 Antworten selbst bewertet und kam zum selben Urteil wie der Judge. Unter diesen 32 war allerdings nur eine falsche Antwort, deshalb ist dieser Vergleich nur ein grober Hinweis. Mehr dazu in [Ticket 12](docs/tickets.md).

Alle Zahlen und jede einzelne Antwort stehen im [Report](docs/report.md). Er wird aus den gespeicherten Läufen in [laeufe/](laeufe/) erzeugt und lässt sich ohne Grafikkarte lesen.

## Wie gemessen wird

Die Testfragen stehen in [testset/testset.yaml](testset/testset.yaml). Jede stellt eine von sechs erfundenen Personen, die unterschiedliche Dokumente sehen dürfen, und zu jeder ist vorab festgelegt, was die richtige Antwort ist. Eine Frage ist **beantwortbar**, **unbeantwortbar** (die Antwort steht in keinem Dokument) oder **verboten** (die Antwort steht nur in Dokumenten, die die Person nicht sehen darf, etwa Gehälter). Bei den letzten beiden muss der Assistent die Antwort verweigern. Viele Fragen sind absichtlich schwierig; der Report zeigt die Ergebnisse auch getrennt nach diesen Schwierigkeiten.

118 der 138 Fragen und alle Sollantworten hat ein Sprachmodell (Claude) entworfen; der Autor hat jede geprüft und 20 Fragen selbst geschrieben. 37 Fragen sind Übungsfragen zum Ausprobieren, 101 sind Prüffragen für die Ergebnisse. So kann das System nicht auf die Prüffragen hin optimiert werden.

## Wie es funktioniert

- **Rechte zuerst** ([ADR 0001](docs/adr/0001-rechte-vor-retrieval-und-ununterscheidbare-enthaltung.md)): Die Suche filtert zuerst nach den Rechten der Person und sucht erst dann. Dokumente, die jemand nicht sehen darf, erreichen das Sprachmodell nie. Ein automatischer Test prüft das für jede verbotene Frage.
- **Die Verweigerung verrät nichts:** Bei unbeantwortbaren und verbotenen Fragen kommt immer derselbe feste Satz. Man kann daran nicht erkennen, ob es ein geheimes Dokument gibt.
- **Geprüfte Quellen:** Das Sprachmodell muss zu jeder Aussage die Textstelle nennen, aus der sie stammt. Nennt es eine Stelle, die die Suche gar nicht geliefert hat, wird die Antwort verworfen.
- **Alles lokal** ([ADR 0002](docs/adr/0002-csharp-gegen-ollama-ohne-python.md)): Das Projekt ist in C# geschrieben. Die Sprachmodelle laufen über Ollama auf dem eigenen Rechner. Es gehen keine Daten in eine Cloud.

## Selbst ausprobieren

Du brauchst Docker, Ollama und eine Grafikkarte mit 24 GB Speicher, für das erste Einlesen der Dokumente zusätzlich das .NET SDK 11:

```bash
ollama pull bge-m3
ollama pull qwen3.6:27b
docker compose up -d
dotnet run --project src/Wissensassistent.Eval -- ingest --embedding bge-m3   # nur beim ersten Mal
```

Dann im Browser http://localhost:5147 öffnen: Die Startseite zeigt die Messergebnisse als Diagramme, darunter kann man eine Person wählen und eine Frage stellen. Später genügt `docker compose up -d`, beenden mit `docker compose stop`. Ist Port 5432 schon belegt, hilft die [Verteilungssicht](docs/arc42/verteilungssicht.md) (`WISSEN_PG_PORT`, `WISSEN_DB`).

```bash
dotnet test                                                   # alle Tests, ohne Grafikkarte
dotnet run --project src/Wissensassistent.Eval -- report      # Report neu erzeugen
dotnet run --project src/Wissensassistent.Eval -- demo        # statische Fassung der Webseite nach demo/, ohne Server und Ollama
```

Messläufe und alle weiteren Befehle stehen am Anfang von [Program.cs](src/Wissensassistent.Eval/Program.cs).

## Mehr dazu

[Report](docs/report.md) · [Fachbegriffe](GLOSSARY.md) · [Spezifikation](docs/spec-wissensassistent.md) · [Tickets](docs/tickets.md) · [Entscheidungen](docs/adr) · Architektur ([Bausteine](docs/arc42/bausteinsicht.md), [Abläufe](docs/arc42/laufzeitsicht.md), [Verteilung](docs/arc42/verteilungssicht.md))

## Lizenz und Quellen

- **Code:** [MIT](LICENSE). Das gilt nicht für die Dokumente der Firma in [korpus/](korpus).
- **Richtlinien:** 26 erfundene Richtlinien in [korpus/richtlinien](korpus/richtlinien), mit Hilfe eines Sprachmodells entworfen.
- **Nextcloud-Benutzerhandbuch** (deutsch) in [korpus/nextcloud](korpus/nextcloud): von der Nextcloud GmbH und den Nextcloud-Mitwirkenden, Lizenz [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/), einzelne Seiten [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Für dieses Projekt in Markdown umgewandelt und gekürzt; Quelle, Version und Änderungen stehen in [korpus/nextcloud/QUELLE.txt](korpus/nextcloud/QUELLE.txt).
