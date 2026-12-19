# Übergabe: RAG-Wissensassistent

Geschrieben am 2026-12-19 um 11:47 (Ortszeit). Alles hier war zu diesem Zeitpunkt richtig, kann sich aber geändert haben. Prüfe den Zustand (git log, git status, Ticket-Status, laufende Container), bevor du dich darauf verlässt.

## Projekt

- **Ort:** `c:\Users\siman\source\repos\RAG Wissensassistent`
- **Repo:** Git, Branch `master`, Remote `origin` auf GitHub (xGepic/RAG-Wissensassistent). Prüfe mit `git status`, ob lokal und Remote gleich stehen.
- **Plattform:** Windows, Git Bash und PowerShell.
- **Sprache:** Der Nutzer schreibt Deutsch, Code und Doku sind deutsch.

Lies zuerst diese Dateien, sie werden hier nicht wiederholt:
- `README.md`: Überblick, Schnellstart, Aufbau
- `docs/spec-wissensassistent.md`: vollständige Spezifikation
- `GLOSSARY.md`: Fachbegriffe mit Wörtern, die zu vermeiden sind. Halte dich in Code, Tests und Doku daran.
- `docs/adr/0001-*.md` (Rechte vor dem Retrieval, feste Enthaltung) und `docs/adr/0002-*.md` (C#, Ollama, kein Python im Laufzeitpfad)
- `docs/tickets/01-…14-*.md`: eine Datei pro Ticket mit Status, Akzeptanzkriterien und einer **Notiz** zu Abweichungen und Ablauf
- `git log`: ein Commit pro Ticket, dazu Review-Korrekturen mit Begründung

## Stand der Tickets

| Status | Tickets |
|---|---|
| done | 01–06, 10, 11, 14 |
| needs-review (Prüfung durch den Nutzer) | 07 Synthetische Richtlinien. 26 Dokumente in `korpus/richtlinien`, Entwurf von Claude. |
| teilweise | 12 Judge-Validierung: Code fertig, die Handbewertung braucht einen Lauf mit GPU. 13 Experimente und README: README-Gerüst fertig, die Läufe brauchen die GPU. |
| offen | 08 Testset Dev-Split (~30 Fälle), 09 Testset Test-Split (~90 Fälle) |

76 Tests, alle grün (`dotnet test`, braucht Docker Desktop).

## Rahmenbedingungen

- **Der Nutzer ist unterwegs.** Keine GPU, und auf diesem PC dürfen **kein Ollama und keine LLMs** laufen (ausdrücklicher Wunsch). Alles mit Modellen wird mit Fakes getestet (`FakeLlm` in den Tests). Echte Läufe macht der Nutzer daheim auf der RTX 4090.
- **Docker Desktop** läuft und wird für Testcontainers und Postgres gebraucht. `docker compose up -d` startet Postgres; ein Ingest des Mini-Korpus ist gerade drin (110 Dokumente, nur BM25).
- **Testset:** `testset/testset.yaml` hat erst 7 Dev-Fälle auf dem alten Mini-Korpus.

## Nächste Schritte

1. **Ticket 08** (Dev-Split, ~30 Fälle) und danach **09**. Ich hatte empfohlen, erst nach der Durchsicht von 07 durch den Nutzer zu beginnen, weil das Testset auf dem fertigen Korpus aufbaut. Frag nach, ob 07 geprüft ist.
   - Die Fälle müssen nach Kategorie und Merkmal geschichtet sein (Spec, Abschnitt Testset).
   - Verbotene Fälle nennen ihre Schlüsselfakten.
   - Jeder Fall wird vom Nutzer von Hand geprüft. Ein Teil soll der Nutzer selbst schreiben (Tippfehler, Umgangssprache).
   - Welche Abdeckung die Richtlinien bieten, steht in der Notiz von Ticket 07.
   - Der Rechtetest liest die verbotenen Fälle automatisch aus dem Testset, mehr Fälle stärken ihn also.
2. **Zwei offene Entscheidungen des Nutzers:**
   - „Kategorie“ (beantwortbar, unbeantwortbar, verboten) steht im Glossar als Begriff, den man vermeiden soll. Entweder ins Glossar aufnehmen oder umbenennen, zum Beispiel in „Fragenart“.
   - Welche Lizenz bekommt der eigene Code?
3. **Daheim (GPU):** Ablauf in der Notiz von Ticket 12 und im README-Schnellstart. Danach die Ergebnistabelle im README füllen.
4. **CI:** Beim Schreiben war noch unklar, ob die CI auf GitHub je gelaufen ist. Unter Actions prüfen, ob Testcontainers auf dem GitHub-Runner läuft (`.github/workflows/ci.yml`, `dotnet-version: 11.0.x`).

## Was man nicht aus dem Code sieht

- **Arbeitsweise des Nutzers:** Er ruft `/mattpocock-skills:implement` auf. Erwartet wird TDD an den vereinbarten Stellen, ein Commit pro Ticket, danach `/mattpocock-skills:code-review` und die Korrekturen als eigener Commit. Commits enden mit `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
- **Stil:** Ponytail-Modus (kleinste vollständige Änderung) war aktiv. Antworten auf Deutsch, knapp.
- **Testgrenzen:** Getestet wird an `Suche(Nutzer, Frage)` (gegen echtes Postgres per Testcontainers) und `Beantworte(Nutzer, Frage)` (mit Fake-LLM). Dazu kommen reine Funktionen in der Eval: Metriken, Leck-Normalisierung, Report, Judge, κ.
- **Bekannte Grenzen, bewusst so gelassen:**
  - Der Modus „BM25“ rankt in Wahrheit mit `ts_rank_cd` von Postgres.
  - Die Modellfamilie wird per Faustregel aus dem Namen erkannt (`shortcut:`-Kommentar in `Judge.cs`).
  - Die Leck-Prüfung schlägt eher zu oft an („65.000 €“ trifft auch „165.000“).
  - Recall@k zählt die Dokumente der besten k *Chunks*.
- **Nextcloud-Import:** Der erneute Import mit `tools/nextcloud-import.sh` dauert ein paar Minuten, weil Sphinx im Docker-Container läuft. Er liefert dasselbe Ergebnis, solange der Zweig `stable35` sich nicht ändert.
- **Lauf-JSONs** vom Mini-Korpus wurden absichtlich nicht committet. Committet werden nur echte Läufe.

## Empfohlene Skills

- `mattpocock-skills:implement`: für die Tickets 08 und 09, falls der Nutzer sie anstößt
- `mattpocock-skills:tdd`: wenn noch Code entsteht
- `mattpocock-skills:code-review`: nach jedem Implement-Durchgang (zwei Achsen, Standards und Spec)
- `mattpocock-skills:domain-modeling`: für die Entscheidung „Kategorie“ gegen Glossar
- `ponytail:ponytail`: war die ganze Sitzung aktiv
