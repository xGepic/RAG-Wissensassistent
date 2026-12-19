# 03: Vektor- und Hybridsuche

**What to build:** Neben BM25 gibt es eine exakte Vektorsuche (ohne ANN-Index) und eine hybride Suche, die beide per Reciprocal Rank Fusion kombiniert. Embeddings kommen über die schmale LLM-Anbindung von Ollama (bge-m3 als Start, qwen3-embedding:4b zum Vergleich). Suchmodus (BM25, Vektor, hybrid) und Embedding-Modell sind pro Eval-Lauf wählbar. Der Rechtefilter steht in **beiden** Abfragen vor dem Ranking.

**Blocked by:** 02 (Testset-Format und Eval-Konsole mit Retrieval-Metriken)

**Status:** ready-for-agent

- [ ] Embedding-Schnittstelle gegen die Ollama-HTTP-API ist Teil der einzigen austauschbaren LLM-Abhängigkeit des Core
- [ ] Ingest speichert pro Chunk das Embedding des gewählten Modells
- [ ] Vektorsuche ist exakt; Rechtefilter ist Bedingung in Volltext- und Vektorabfrage
- [ ] Hybride Suche fusioniert per RRF
- [ ] Suchmodus und Embedding-Modell sind in der Eval-Konfiguration wählbar und im Lauf-JSON vermerkt (inkl. Modell-Tag)
- [ ] Der Rechtetest deckt alle drei Suchmodi ab und läuft in CI mit vorab berechneten Embeddings, ohne GPU
