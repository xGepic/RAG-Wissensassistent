# 05: Eval über Beantworte: Enthaltung, ungültige Antworten, Leck (Stufe 1)

**What to build:** Die Eval-Konsole läuft über `Beantworte` mit echtem Modell. Das Chat-Modell ist pro Lauf wählbar, Läufe nutzen temperature 0 und einen festen Seed. Pro Lauf werden Enthaltungsrate bei unbeantwortbaren und bei verbotenen Fragen, Rate falscher Enthaltungen bei beantwortbaren Fragen, Rate ungültiger Antworten und der Anteil erwarteter Dokumente unter den Quellenangaben berechnet. Bei verbotenen Fragen prüft ein normalisierter Match der Schlüsselfakten auf ein **Leck** (Zahlenformate, Tausendertrenner, Leerraum vereinheitlicht).

**Blocked by:** 02 (Testset-Format und Eval-Konsole), 04 (Beantworte mit Quellenprüfung und Enthaltung)

**Status:** ready-for-agent

- [ ] Chat-Modell, temperature 0 und Seed sind in der Konfiguration und im Lauf-JSON vermerkt (inkl. Modell-Tag)
- [ ] Lauf-JSON enthält pro Testfall Antwort, Quellen, Kennzeichen und abgerufene Treffer
- [ ] Enthaltungsraten, Rate falscher Enthaltungen und Rate ungültiger Antworten werden berechnet
- [ ] Anteil erwarteter Dokumente unter den Quellenangaben wird deterministisch berechnet
- [ ] Leck-Stufe 1 (normalisierter Match) ist mit einem kleinen Satz Beispiele getestet (z. B. „65.000 €“, „65000 EUR“, „65 000“)
