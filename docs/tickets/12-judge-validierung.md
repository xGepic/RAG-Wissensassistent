# 12: Judge-Validierung (Mensch nötig)

**What to build:** Ca. 30 Antworten werden von Hand mit derselben Rubrik wie der Judge bewertet. Die Eval berechnet die Übereinstimmung zwischen Mensch und Judge in Prozent und als Cohens κ, und der Report zeigt beides, damit ein Reviewer die Judge-Zahlen einordnen kann.

**Blocked by:** 08 (Testset Dev-Split), 10 (LLM-Judge), 11 (Report-Generator)

**Status:** ready-for-agent (braucht den Autor für die Handbewertung)

- [ ] Ein Agent bereitet ~30 Antworten aus Dev-Läufen zur Handbewertung vor (Frage, Antwort, Quellen, Sollantwort, Rubrik)
- [ ] Die Handbewertungen liegen versioniert im Repo
- [ ] Übereinstimmung in Prozent und Cohens κ werden berechnet (mit Test der κ-Berechnung an einem bekannten Beispiel)
- [ ] Der Report enthält eine Sektion zur Judge-Übereinstimmung
