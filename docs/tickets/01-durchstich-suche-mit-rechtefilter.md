# 01: Durchstich: Suche mit Rechtefilter, BM25, Rechtetest in CI

**What to build:** Ein dünner, vollständiger Pfad vom Korpus bis zur Suche. Postgres mit pgvector startet per Docker Compose. Ein Mini-Korpus aus 3–4 **Dokumenten** als Markdown mit Frontmatter (ID, Titel, Gruppen, Gültig-ab) wird ingestet: Chunking entlang der Überschriften, Dokumenttitel und Überschriftenpfad vorangestellt, Volltext-Vektor mit Konfiguration `german`. Mindestens ein Dokument ist nur für die **Gruppe** `hr` sichtbar. Die sechs **Personas** sind fest definiert (Anna: alle, it; Markus: alle, hr; Petra: alle, finanzen; Sabine: alle, gf, finanzen; Tom: alle; Lea: alle). `Suche(Nutzer, Frage)` liefert geordnete Treffer (Dokument-ID, Überschriftenpfad, Score) nur per BM25 und ausschließlich aus dem **sichtbaren Korpus** (ADR 0001). Ein **Rechtetest** gegen echtes Postgres (Testcontainers) läuft in CI ohne GPU.

**Blocked by:** None (can start immediately)

**Status:** done

- [x] .NET-Solution mit den Modulen Core und Tests (xUnit) steht
- [x] Postgres mit pgvector startet mit einem Befehl per Docker Compose
- [x] Ingest liest Markdown mit Frontmatter, chunkt an Überschriften (max. ca. 500 Tokens, lange Abschnitte mit Überlappung) und speichert pro Chunk Text, Dokument-ID, Überschriftenpfad, Gruppen, Gültig-ab und Volltext-Vektor
- [x] Der Rechtefilter ist eine Bedingung in der Suchabfrage vor dem Ranking; sichtbar ist ein Dokument, wenn sich seine Gruppen mit denen des Nutzers überschneiden
- [x] Rechtetest: Für jede Persona liefert die Suche keinen Chunk aus einem Dokument außerhalb ihres sichtbaren Korpus (z. B. findet Tom das HR-Dokument nicht, Markus schon)
- [x] Der Rechtetest läuft in CI mit Testcontainers ohne GPU
- [x] Geklärt und notiert: Läuft Testcontainers mit Docker Desktop unter Windows?

**Notiz:** Testcontainers läuft mit Docker Desktop unter Windows (Docker 29, Image `pgvector/pgvector:pg17`).
