# Bausteinsicht

Aus welchen Teilen das System besteht und wie sie voneinander abhängen (arc42, Kapitel 5).

## Ebene 1: Gesamtsystem

```mermaid
flowchart LR
    Mitarbeiter([Mitarbeiter im Browser])
    Autor([Autor])

    subgraph System[Wissensassistent]
        Api[Api<br/>Webseite und Schnittstelle]
        Eval[Eval<br/>Konsole für Ingest, Messläufe, Report]
        Core[Core<br/>Einlesen, Suche, Antwort]
    end

    Postgres[(Postgres mit pgvector<br/>Chunks, Gruppen, Embeddings)]
    Ollama[Ollama<br/>Chat- und Embedding-Modelle]
    Dateien[/Dateien im Repo<br/>korpus, testset, laeufe,<br/>bewertungen, docs/report.md/]

    Mitarbeiter --> Api
    Autor --> Eval
    Api --> Core
    Eval --> Core
    Core --> Postgres
    Core --> Ollama
    Eval --> Ollama
    Eval --> Dateien
```

| Baustein | Aufgabe |
|---|---|
| **Core** | Liest die Dokumente ein, sucht mit Rechtefilter und erzeugt geprüfte Antworten. Bietet nach außen genau zwei Einstiege: `Suche` und `Beantworte`. |
| **Api** | Dünne Schicht über `Beantworte`. Liefert die Personen und beantwortet Fragen, dazu eine einzelne Webseite. |
| **Eval** | Konsolenprogramm. Liest Dokumente ein, misst das System mit dem Testset, lässt den Judge bewerten und erzeugt den Report. |
| **Postgres** | Speichert die Textstücke (Chunks) mit ihren Gruppen und Embeddings. Volltext- und Vektorsuche laufen in der Datenbank. |
| **Ollama** | Stellt die Sprachmodelle bereit: Embeddings für die Suche, Chat für Antwort und Judge. |

## Ebene 2: Core

```mermaid
flowchart TB
    Korpus[Korpus<br/>Markdown mit Frontmatter lesen und prüfen]
    Chunker[Chunker<br/>an Überschriften zerlegen]
    Ingest[Ingest<br/>Index neu aufbauen]
    Datenbank[Datenbank<br/>Verbindung und Schema]
    Suche[Suche<br/>Stichwort, Vektor, hybrid,<br/>immer mit Gruppenfilter]
    Assistent[Assistent<br/>Prompt, Antwort prüfen, Enthaltung]
    Llm[ILlm / OllamaLlm<br/>Chat und Embeddings]
    Nutzer[Nutzer, Personas, Gruppen]

    Ingest --> Korpus
    Ingest --> Chunker
    Ingest --> Datenbank
    Ingest --> Llm
    Korpus --> Nutzer
    Suche --> Datenbank
    Suche --> Llm
    Suche --> Nutzer
    Assistent --> Suche
    Assistent --> Llm
```

| Baustein | Datei | Aufgabe |
|---|---|---|
| Korpus | [Korpus.cs](../../src/Wissensassistent.Core/Korpus.cs) | Liest die Dokumente und bricht bei fehlendem Frontmatter oder unbekannter Gruppe ab. |
| Chunker | [Chunker.cs](../../src/Wissensassistent.Core/Chunker.cs) | Zerlegt ein Dokument an den Überschriften, lange Abschnitte mit Überlappung. Stellt Titel und Überschriftenpfad voran. |
| Ingest | [Ingest.cs](../../src/Wissensassistent.Core/Ingest.cs) | Berechnet die Embeddings und schreibt alle Chunks in einer Transaktion neu. |
| Datenbank | [Datenbank.cs](../../src/Wissensassistent.Core/Datenbank.cs) | Verbindung und Tabellen `chunk` und `embedding`. |
| Suche | [Suche.cs](../../src/Wissensassistent.Core/Suche.cs) | Filtert in jeder Abfrage zuerst nach den Gruppen des Nutzers (ADR 0001). Hybrid verbindet beide Listen per Reciprocal Rank Fusion. |
| Assistent | [Assistent.cs](../../src/Wissensassistent.Core/Assistent.cs) | Baut den Prompt, prüft das JSON und jede Quellenangabe. Ungültige Antworten werden zur Enthaltung mit festem Text. |
| ILlm / OllamaLlm | [Llm.cs](../../src/Wissensassistent.Core/Llm.cs) | Die einzige austauschbare Abhängigkeit. In den Tests ersetzt durch ein Fake. |
| Nutzer, Personas, Gruppen | [Nutzer.cs](../../src/Wissensassistent.Core/Nutzer.cs) | Die sechs festen Personen und die erlaubten Gruppen. |

## Ebene 2: Eval

```mermaid
flowchart TB
    Program[Program<br/>Befehle ingest, lauf,<br/>handbewertung, report]
    Testset[Testset<br/>testset.yaml lesen und prüfen]
    Evaluator[Evaluator<br/>alle Testfälle eines Splits]
    Judge[Judge<br/>bewertet mit fester Rubrik]
    Leck[Leck<br/>Schlüsselfakten im Text suchen]
    Metriken[Metriken<br/>Recall, MRR, Raten]
    LaufDatei[LaufDatei<br/>Läufe als JSON]
    Report[Report<br/>Markdown aus den Läufen]
    Judgevalidierung[Judgevalidierung<br/>Vorlage, Übereinstimmung, κ]
    Core[[Core: Suche, Assistent, Ingest]]

    Program --> Testset
    Program --> Evaluator
    Program --> LaufDatei
    Program --> Report
    Program --> Judgevalidierung
    Program --> Core
    Evaluator --> Core
    Evaluator --> Judge
    Evaluator --> Leck
    Evaluator --> Metriken
    Report --> Metriken
    Report --> Judgevalidierung
```

| Baustein | Datei | Aufgabe |
|---|---|---|
| Program | [Program.cs](../../src/Wissensassistent.Eval/Program.cs) | Liest die Befehle und Optionen. Prüft, dass der Judge aus einer anderen Modellfamilie stammt. |
| Testset | [Testset.cs](../../src/Wissensassistent.Eval/Testset.cs) | Lädt die Testfälle und bricht bei unbekannter Persona, Fragenart oder doppelter ID ab. |
| Evaluator | [Lauf.cs](../../src/Wissensassistent.Eval/Lauf.cs) | Stellt jede Frage, misst Suche und Antwort und sammelt die Ergebnisse. |
| Judge | [Judge.cs](../../src/Wissensassistent.Eval/Judge.cs) | Bewertet Korrektheit, Treue, Quellenpräzision und Leck. |
| Leck | [Leck.cs](../../src/Wissensassistent.Eval/Leck.cs) | Erste Stufe der Leck-Prüfung: vereinheitlichte Zahlen und Leerraum. |
| Metriken | [Metriken.cs](../../src/Wissensassistent.Eval/Metriken.cs) | Fasst die Ergebnisse eines Laufs zusammen. |
| LaufDatei | [LaufDatei.cs](../../src/Wissensassistent.Eval/LaufDatei.cs) | Speichert und lädt die Läufe in `laeufe/`. |
| Report | [Report.cs](../../src/Wissensassistent.Eval/Report.cs) | Erzeugt `docs/report.md`, nur aus dem Test-Split und ohne Modellaufruf. |
| Judgevalidierung | [Judgevalidierung.cs](../../src/Wissensassistent.Eval/Judgevalidierung.cs) | Vorlage für die Handbewertung und Vergleich Mensch gegen Judge. |
