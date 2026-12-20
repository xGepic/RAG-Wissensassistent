# Verteilungssicht

Auf welcher Infrastruktur das System läuft (arc42, Kapitel 7). Alles läuft auf einem einzigen Rechner, es gibt keinen Server und keine Cloud (ADR 0002).

```mermaid
flowchart TB
    subgraph PC[Entwickler-PC: Windows, NVIDIA-Grafikkarte mit 24 GB]
        Browser([Browser])

        subgraph Dotnet[.NET 11]
            Eval[Wissensassistent.Eval<br/>Konsole]
            Tests[dotnet test]
        end

        subgraph Docker[Docker]
            Api[Container api: Wissensassistent.Api<br/>http://localhost:5147]
            PG[(Container pgvector/pgvector:pg17<br/>Port 5432, oder WISSEN_PG_PORT)]
            Vol[(Volume pgdata)]
            TC[(Testcontainer pgvector/pgvector:pg17<br/>nur während der Tests)]
        end

        Ollama[Ollama-Dienst<br/>http://localhost:11434<br/>Modelle im Ordner OLLAMA_MODELS]
        GPU[[Grafikkarte]]
        Repo[/Repo-Ordner<br/>korpus, testset, laeufe, bewertungen, docs/]
    end

    Browser -- HTTP --> Api
    Api -- SQL --> PG
    Api -- HTTP, host.docker.internal --> Ollama
    Eval -- SQL, WISSEN_DB --> PG
    Eval -- HTTP, OLLAMA_URL --> Ollama
    Eval -- Dateien --> Repo
    Tests -- SQL --> TC
    PG --- Vol
    Ollama --- GPU
```

| Element | Einstellung | Bemerkung |
|---|---|---|
| Postgres | [docker-compose.yml](../../docker-compose.yml), Port über `WISSEN_PG_PORT` in `.env` | Die Daten bleiben im Volume `pgdata`. Der Index lässt sich jederzeit mit `ingest` neu aufbauen. |
| Eval | `WISSEN_DB`, `OLLAMA_URL` | Wird von Hand gestartet. Schreibt Läufe nach `laeufe/` und den Report nach `docs/report.md`. |
| Api | [docker-compose.yml](../../docker-compose.yml) setzt Datenbank, Ollama-Adresse und Chat-Modell; übrige Werte aus [appsettings.json](../../src/Wissensassistent.Api/appsettings.json) | Startet mit `docker compose up -d` zusammen mit Postgres und erreicht die Datenbank im Docker-Netz, unabhängig von `WISSEN_PG_PORT`. Vektorsuche mit bge-m3, Chat-Modell qwen3.6:27b. Ohne Login, die Person kommt mit jeder Anfrage. |
| Tests | keine | Testcontainers startet für die Tests ein eigenes Postgres. Das Sprachmodell ist durch ein Fake ersetzt, keine Grafikkarte nötig. |
| Ollama | `OLLAMA_MODELS` | Chat-Modell (qwen3.6:27b, 17 GB) und Embedding-Modell (bge-m3, 1,2 GB) passen zusammen auf die Grafikkarte. Der Judge (gemma4:31b, 20 GB) passt nicht daneben; Ollama lädt bei Messläufen mit Judge pro Testfall um. |
