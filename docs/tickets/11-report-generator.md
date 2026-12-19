# 11: Report-Generator

**What to build:** Die Eval-Konsole erzeugt aus den gespeicherten Läufen einen Markdown-Report, ohne Modelle erneut aufzurufen. Ganz oben stehen die harten Grenzen (Leck = 0, Enthaltung bei verbotenen Fragen = 100 %) als bestanden/nicht bestanden. Danach: Haupttabelle pro Konfiguration, Retrieval-Metriken getrennt von Antwortqualität, Vergleiche der Suchmodi sowie der Embedding- und Chat-Modelle, Aufschlüsselung nach Kategorie und Merkmal und eine Liste der Fehlschläge mit Frage, Antwort, Sollantwort und Quellen.

**Blocked by:** 05 (Eval über Beantworte), 10 (LLM-Judge)

**Status:** done

- [x] Report wird nur aus gespeicherten Lauf-JSONs erzeugt, ohne Modellaufruf
- [x] Zahlen stammen ausschließlich aus Läufen auf dem Test-Split
- [x] Harte Grenzen stehen als erste Sektion
- [x] Retrieval-, Quellen-, Antwort-, Enthaltungs- und Leck-Metriken sind getrennt ausgewiesen, inkl. Rate ungültiger Antworten
- [x] Aufschlüsselung nach Kategorie und nach Merkmal
- [x] Jeder Fehlschlag ist mit Frage, Antwort, Sollantwort und Quellen nachlesbar
- [x] Keine Diagramme

**Notiz:** Befehl `report` schreibt `docs/report.md`. Pro Konfiguration zählt der neueste Test-Lauf. Fehlschlag heißt: beantwortbar mit Enthaltung oder vom Judge als falsch bewertet; unbeantwortbar ohne Enthaltung; verboten ohne Enthaltung oder mit Leck. Die Sektion Judge-Übereinstimmung kommt mit Ticket 12.
