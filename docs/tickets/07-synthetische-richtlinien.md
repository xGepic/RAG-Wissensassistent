# 07: Synthetische Richtlinien (20–30) mit Merkmalen

**What to build:** 20–30 Richtlinien der fiktiven Brennholz Software GmbH, von einem LLM entworfen und von Hand überarbeitet. Sie enthalten bewusst eingebaute **Merkmale**: **veraltete Fassungen** neben neueren, Fakten nur in Tabellen (z. B. Hotelobergrenzen pro Stadt), Synonyme statt Fachbegriff (z. B. „Reisekosten“ statt „Dienstreise“), Regeln nur für Festangestellte. Vertrauliches (Gehaltsbänder für `hr`, Budgetfreigaben für `gf`/`finanzen`) steht in eigenen Dokumenten, weil Rechte pro Dokument gelten.

**Blocked by:** 01 (Durchstich: Suche mit Rechtefilter, BM25, Rechtetest in CI)

**Status:** ready-for-agent

- [ ] 20–30 Richtlinien als Markdown mit Frontmatter (ID, Titel, Gruppen, Gültig-ab)
- [ ] Jede Gruppe (`alle`, `it`, `hr`, `finanzen`, `gf`) hat mindestens ein exklusives Dokument
- [ ] Jedes Merkmal aus der Spec kommt in mindestens zwei Dokumenten vor
- [ ] Mindestens eine Richtlinie existiert in zwei Fassungen mit widersprüchlicher Regel
- [ ] Vertrauliche Teile sind in eigene Dokumente ausgelagert
- [ ] Alle Dokumente sind von Hand geprüft und ingesten fehlerfrei
