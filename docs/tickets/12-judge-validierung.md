# 12: Judge-Validierung (Mensch nötig)

**What to build:** Ca. 30 Antworten werden von Hand mit derselben Rubrik wie der Judge bewertet. Die Eval berechnet die Übereinstimmung zwischen Mensch und Judge in Prozent und als Cohens κ, und der Report zeigt beides, damit ein Reviewer die Judge-Zahlen einordnen kann.

**Blocked by:** 08 (Testset Dev-Split), 10 (LLM-Judge), 11 (Report-Generator)

**Status:** done

- [x] Ein Agent bereitet ~30 Antworten aus Dev-Läufen zur Handbewertung vor (Frage, Antwort, Quellen, Sollantwort, Rubrik)
- [x] Die Handbewertungen liegen versioniert im Repo
- [x] Übereinstimmung in Prozent und Cohens κ werden berechnet (mit Test der κ-Berechnung an einem bekannten Beispiel)
- [x] Der Report enthält eine Sektion zur Judge-Übereinstimmung

**Notiz:** Ablauf daheim:
1. Einen Dev-Lauf mit `--chat` und `--judge` starten.
2. `handbewertung --lauf laeufe/<datei>.json` erzeugt `bewertungen/handbewertung.yaml` mit ~30 Antworten, Quellen und Rubrik. Das Judge-Urteil steht bewusst nicht darin. Eine vorhandene Datei wird nie überschrieben.
3. In der Datei `korrekt` und `treu` ausfüllen und committen.
4. `report` berechnet Übereinstimmung und Cohens κ.

**Stand 2026-12-19:** Die Vorlage enthält 32 Antworten aus zwei Dev-Läufen mit gemma4:31b-it-q4_K_M als Judge: 16 von qwen3.6:27b und 16 von mistral-small3.2:24b, jeweils vektor/bge-m3. Ein einzelner Dev-Lauf liefert nur 16 inhaltliche Antworten, deshalb zwei Generatoren. Das prüft den Judge zugleich an zwei Modellfamilien. Der Report ordnet jede Bewertung über Lauf und Testfall zu.

**Ergebnis 2026-12-20:** Der Autor hat alle 32 Antworten bewertet. Korrektheit: 100 % Übereinstimmung, κ 1,00. Treue: 100 % Übereinstimmung, κ nicht definiert, weil Mensch und Judge alle 32 als treu bewerten.
- Einzige Abweichung war dev-009 (qwen3.6): als „nicht treu“ bewertet, weil das Gültigkeitsdatum erfunden schien. Die Vorlage zeigte das Datum der Quellen nicht, Assistent und Judge bekommen es aber. Die Vorlage zeigt es jetzt (Abfrage in `Program.cs`), die ausgefüllte Datei ist um die Datumszeilen ergänzt, und der Autor hat dev-009 auf „treu“ gesetzt.
- Einordnung: Die Stichprobe enthält nur eine nicht korrekte und keine untreue Antwort. κ 1,00 bei der Korrektheit stützt sich damit auf einen einzigen negativen Fall, und ob der Judge untreue Antworten erkennt, belegt die Stichprobe nicht.
