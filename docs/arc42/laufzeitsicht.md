# Laufzeitsicht

Wie die Bausteine bei den wichtigsten Abläufen zusammenarbeiten (arc42, Kapitel 6).

## Eine Frage beantworten

Ein Mitarbeiter stellt über die Webseite eine Frage. Die Rechte greifen schon in der Datenbankabfrage, nicht erst im Prompt (ADR 0001).

```mermaid
sequenceDiagram
    actor M as Mitarbeiter
    participant W as Webseite
    participant A as Api
    participant As as Assistent
    participant S as Suche
    participant O as Ollama
    participant P as Postgres

    M->>W: Person wählen, Frage eingeben
    W->>A: POST /api/fragen (Person, Frage)
    A->>A: Person suchen, Frage prüfen (nicht leer, höchstens 2.000 Zeichen)
    A->>As: Beantworte(Nutzer, Frage)
    As->>S: Suche(Nutzer, Frage, k = 5)
    S->>O: Embedding der Frage (bge-m3)
    O-->>S: Vektor
    S->>P: ähnlichste Chunks, nur aus den Gruppen des Nutzers
    P-->>S: 5 Treffer
    S-->>As: Treffer
    As->>O: Chat mit Treffern, Gültig-ab-Datum und JSON-Schema
    O-->>As: JSON (enthaltung, antwort, quellen)
    As->>As: JSON und jede Quellenangabe prüfen
    alt gültige Antwort mit Belegen aus den Treffern
        As-->>A: Text und Quellen
    else Enthaltung, kaputtes JSON oder fremde Quelle
        As-->>A: fester Enthaltungstext, keine Quellen
    end
    A-->>W: Antwort mit Quellenauszügen
    W-->>M: Antwort, Quellen zum Aufklappen
```

Eine verbotene und eine unbeantwortbare Frage enden beide im selben festen Text. Die Antwort verrät so nicht, ob es ein geheimes Dokument gibt.

## Dokumente einlesen

Der Autor baut den Index neu auf, zum Beispiel nach einer Änderung im Korpus.

```mermaid
sequenceDiagram
    actor Au as Autor
    participant E as Eval (ingest)
    participant K as Korpus und Chunker
    participant O as Ollama
    participant P as Postgres

    Au->>E: ingest --embedding bge-m3
    E->>K: Markdown-Dateien lesen und prüfen
    K-->>E: Dokumente, zerlegt in Chunks
    loop je Embedding-Modell, in Stapeln zu 32 Chunks
        E->>O: Embeddings berechnen
        O-->>E: Vektoren
    end
    E->>P: Schema anlegen, falls nötig
    E->>P: in einer Transaktion: alles löschen, Chunks und Embeddings schreiben
    E-->>Au: Anzahl Dokumente und Embedding-Modelle
```

## Messlauf und Report

Ein Messlauf stellt alle Fragen eines Splits und speichert das Ergebnis. Der Report entsteht danach allein aus den gespeicherten Läufen.

```mermaid
sequenceDiagram
    actor Au as Autor
    participant E as Eval
    participant T as Testset
    participant S as Suche
    participant As as Assistent
    participant J as Judge
    participant O as Ollama
    participant L as laeufe/
    participant R as Report

    Au->>E: lauf --split test --modus vektor --chat ... --judge ...
    E->>E: Judge aus anderer Modellfamilie als das Chat-Modell?
    E->>T: Testfälle laden und prüfen
    loop je Testfall des Splits
        E->>S: Suche(Persona, Frage, k = 20)
        S-->>E: Treffer für Recall@5, Recall@20 und MRR
        E->>As: Beantworte(Persona, Frage)
        As-->>E: Antwort
        opt mit --judge
            E->>J: Testfall und Antwort bewerten
            opt Antwort ist keine Enthaltung
                J->>O: Chat mit Rubrik und JSON-Schema
                O-->>J: Urteil
            end
            J-->>E: korrekt, treu, Quellenpräzision, Leck
        end
        E->>E: Leck-Prüfung Stufe 1 bei verbotenen Fragen
    end
    E->>L: Lauf als JSON speichern
    Au->>E: report
    E->>L: alle Läufe laden
    E->>R: neuester Lauf je Konfiguration, nur Test-Split
    R-->>Au: docs/report.md
```
