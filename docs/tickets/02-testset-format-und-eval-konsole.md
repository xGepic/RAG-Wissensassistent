# 02: Testset-Format und Eval-Konsole mit Retrieval-Metriken

**What to build:** Das **Testset** liegt als eine lesbare YAML-Datei vor, zunächst mit einer Handvoll Dev-**Testfällen** auf dem Mini-Korpus. Jeder Testfall enthält ID, Split (dev/test), Persona, Kategorie (beantwortbar/unbeantwortbar/verboten), **Frage**, erwartete Dokument-IDs, Schlüsselfakten, **Sollantwort** und **Merkmale**. Die Eval-Konsole startet einen Lauf mit einer Konfiguration (Suchmodus, Split), ruft `Suche` auf, berechnet Recall@5 und MRR auf Dokumentebene und speichert den Lauf mit Konfiguration und Ergebnis pro Testfall als JSON im Repo. Der Rechtetest bezieht seine verbotenen Testfälle ab jetzt aus dem Testset.

**Blocked by:** 01 (Durchstich: Suche mit Rechtefilter, BM25, Rechtetest in CI)

**Status:** ready-for-agent

- [ ] YAML-Schema mit allen Feldern aus der Spec; Sollantworten verweisen auf Dokument-IDs, nicht auf Chunks
- [ ] Mindestens je ein beantwortbarer, unbeantwortbarer und verbotener Dev-Testfall auf dem Mini-Korpus
- [ ] Eval-Konsole nimmt Suchmodus und Split als Parameter und läuft nur über die Testfälle des gewählten Splits
- [ ] Recall@5 und MRR werden deterministisch gegen die erwarteten Dokumente berechnet
- [ ] Jeder Lauf landet als JSON im Repo, mit Konfiguration und Ergebnis pro Testfall
- [ ] Der Rechtetest iteriert über alle verbotenen Testfälle des Testsets
