# 03: Vektor- und Hybridsuche

**What to build:** Neben BM25 gibt es eine exakte Vektorsuche (ohne ANN-Index) und eine hybride Suche, die beide per Reciprocal Rank Fusion kombiniert. Embeddings kommen über die schmale LLM-Anbindung von Ollama (bge-m3 als Start, qwen3-embedding:4b zum Vergleich). Suchmodus (BM25, Vektor, hybrid) und Embedding-Modell sind pro Eval-Lauf wählbar. Der Rechtefilter steht in **beiden** Abfragen vor dem Ranking.

**Blocked by:** 02 (Testset-Format und Eval-Konsole mit Retrieval-Metriken)

**Status:** done

- [x] Embedding-Schnittstelle gegen die Ollama-HTTP-API ist Teil der einzigen austauschbaren LLM-Abhängigkeit des Core
- [x] Ingest speichert pro Chunk das Embedding des gewählten Modells
- [x] Vektorsuche ist exakt; Rechtefilter ist Bedingung in Volltext- und Vektorabfrage
- [x] Hybride Suche fusioniert per RRF
- [x] Suchmodus und Embedding-Modell sind in der Eval-Konfiguration wählbar und im Lauf-JSON vermerkt (inkl. Modell-Tag)
- [x] Der Rechtetest deckt alle drei Suchmodi ab und läuft in CI mit vorab berechneten Embeddings, ohne GPU

**Notiz:** Statt vorab berechneter echter Embeddings nutzt der Rechtetest einen deterministischen Fake-Embedder (Bag of Words). Für den Rechtefilter reicht das: Die Vektorsuche hat keinen Schwellwert und liefert immer die nächsten k sichtbaren Chunks. Ein fehlender Filter fällt also auf, egal wie gut die Vektoren sind. Läufe mit bge-m3 und qwen3-embedding:4b stehen noch aus (keine GPU unterwegs).
