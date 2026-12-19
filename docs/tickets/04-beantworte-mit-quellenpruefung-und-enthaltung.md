# 04: Beantworte mit Quellenprüfung und Enthaltung

**What to build:** `Beantworte(Nutzer, Frage)` ruft `Suche` auf, gibt die Treffer mit Chunk-ID, Dokumenttitel und Gültig-ab an das Chat-Modell (Ollama) und erwartet strukturiertes JSON mit `enthaltung`, `antwort` und `quellen`. Das Backend prüft hart: Kaputtes JSON oder eine zitierte Chunk-ID, die nicht abgerufen wurde, macht die Antwort ungültig und zur **Enthaltung**. Den Enthaltungstext liefert das Backend als feste Zeichenkette, wortgleich für **unbeantwortbare** und **verbotene Fragen** (ADR 0001). Die Antwort enthält Text mit Verweismarken, **Quellenangaben** (Dokument-ID und Chunk), die Kennzeichen Enthaltung und „ungültig verworfen“ sowie die abgerufenen Treffer.

**Blocked by:** 01 (Durchstich: Suche mit Rechtefilter, BM25, Rechtetest in CI)

**Status:** ready-for-agent

- [ ] Chat-Schnittstelle gegen die Ollama-HTTP-API ist Teil der einzigen austauschbaren LLM-Abhängigkeit
- [ ] Prompt fordert, nur aus dem Kontext zu antworten und bei Widersprüchen die neuere Fassung zu nehmen
- [ ] Test (Fake-LLM): Zitat einer nicht abgerufenen Chunk-ID → Enthaltung, als ungültig markiert
- [ ] Test (Fake-LLM): Kaputtes JSON → Enthaltung, als ungültig markiert
- [ ] Test (Fake-LLM): Bei Enthaltung ist der Text exakt der feste Enthaltungstext, egal was in `antwort` steht
- [ ] Test (Fake-LLM): Enthaltung bei verbotener Frage ist wortgleich mit der bei unbeantwortbarer Frage
- [ ] Test (Fake-LLM): Eine gültige Antwort enthält genau die zitierten Quellenangaben
- [ ] Alle Tests laufen ohne GPU in CI
