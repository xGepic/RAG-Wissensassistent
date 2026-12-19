# 12: Judge-Validierung (Mensch nötig)

**What to build:** Ca. 30 Antworten werden von Hand mit derselben Rubrik wie der Judge bewertet. Die Eval berechnet die Übereinstimmung zwischen Mensch und Judge in Prozent und als Cohens κ, und der Report zeigt beides, damit ein Reviewer die Judge-Zahlen einordnen kann.

**Blocked by:** 08 (Testset Dev-Split), 10 (LLM-Judge), 11 (Report-Generator)

**Status:** teilweise (Code fertig, Handbewertung braucht einen Dev-Lauf mit echtem Judge)

- [x] Ein Agent bereitet ~30 Antworten aus Dev-Läufen zur Handbewertung vor (Frage, Antwort, Quellen, Sollantwort, Rubrik)
- [ ] Die Handbewertungen liegen versioniert im Repo
- [x] Übereinstimmung in Prozent und Cohens κ werden berechnet (mit Test der κ-Berechnung an einem bekannten Beispiel)
- [x] Der Report enthält eine Sektion zur Judge-Übereinstimmung

**Notiz:** Ablauf daheim:
1. Einen Dev-Lauf mit `--chat` und `--judge` starten.
2. `handbewertung --lauf laeufe/<datei>.json` erzeugt `bewertungen/handbewertung.yaml` mit ~30 Antworten, Quellen und Rubrik. Das Judge-Urteil steht bewusst nicht darin. Eine vorhandene Datei wird nie überschrieben.
3. In der Datei `korrekt` und `treu` ausfüllen und committen.
4. `report` berechnet Übereinstimmung und Cohens κ.
