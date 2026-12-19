# 11: Report-Generator

**What to build:** Die Eval-Konsole erzeugt aus den gespeicherten Läufen einen Markdown-Report, ohne Modelle erneut aufzurufen. Ganz oben stehen die harten Grenzen (Leck = 0, Enthaltung bei verbotenen Fragen = 100 %) als bestanden/nicht bestanden. Danach: Haupttabelle pro Konfiguration, Retrieval-Metriken getrennt von Antwortqualität, Vergleiche der Suchmodi sowie der Embedding- und Chat-Modelle, Aufschlüsselung nach Kategorie und Merkmal und eine Liste der Fehlschläge mit Frage, Antwort, Sollantwort und Quellen.

**Blocked by:** 05 (Eval über Beantworte), 10 (LLM-Judge)

**Status:** ready-for-agent

- [ ] Report wird nur aus gespeicherten Lauf-JSONs erzeugt, ohne Modellaufruf
- [ ] Zahlen stammen ausschließlich aus Läufen auf dem Test-Split
- [ ] Harte Grenzen stehen als erste Sektion
- [ ] Retrieval-, Quellen-, Antwort-, Enthaltungs- und Leck-Metriken sind getrennt ausgewiesen, inkl. Rate ungültiger Antworten
- [ ] Aufschlüsselung nach Kategorie und nach Merkmal
- [ ] Jeder Fehlschlag ist mit Frage, Antwort, Sollantwort und Quellen nachlesbar
- [ ] Keine Diagramme
