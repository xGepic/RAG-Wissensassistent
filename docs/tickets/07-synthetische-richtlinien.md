# 07: Synthetische Richtlinien (20–30) mit Merkmalen

**What to build:** 20–30 Richtlinien der fiktiven Brennholz Software GmbH, von einem LLM entworfen und von Hand überarbeitet. Sie enthalten bewusst eingebaute **Merkmale**: **veraltete Fassungen** neben neueren, Fakten nur in Tabellen (z. B. Hotelobergrenzen pro Stadt), Synonyme statt Fachbegriff (z. B. „Reisekosten“ statt „Dienstreise“), Regeln nur für Festangestellte. Vertrauliches (Gehaltsbänder für `hr`, Budgetfreigaben für `gf`/`finanzen`) steht in eigenen Dokumenten, weil Rechte pro Dokument gelten.

**Blocked by:** 01 (Durchstich: Suche mit Rechtefilter, BM25, Rechtetest in CI)

**Status:** needs-review (Entwurf fertig, Prüfung durch den Autor ausstehend)

- [x] 20–30 Richtlinien als Markdown mit Frontmatter (ID, Titel, Gruppen, Gültig-ab)
- [x] Jede Gruppe (`alle`, `it`, `hr`, `finanzen`, `gf`) hat mindestens ein exklusives Dokument
- [x] Jedes Merkmal aus der Spec kommt in mindestens zwei Dokumenten vor
- [x] Mindestens eine Richtlinie existiert in zwei Fassungen mit widersprüchlicher Regel
- [x] Vertrauliche Teile sind in eigene Dokumente ausgelagert
- [ ] Alle Dokumente sind von Hand geprüft und ingesten fehlerfrei

**Notiz:** Die Entwürfe stammen von Claude und sind noch nicht von Hand geprüft. Abdeckung:
- **Exklusive Gruppen:**
  - `hr`: gehaltsbaender, bonus-zielwerte-2026
  - `it`: vpn-zugang, admin-notfallplan
  - `finanzen`: kreditorenprozess, firmenwagen-leasingraten
  - `gf`: budgetfreigaben, strategie-2027
  - `hr` und `gf` gemeinsam: personalplanung-2027
- **Veraltete Fassungen:** reisekosten-2023 gegen reisekosten (Hotel München 140 € gegen 160 €); mobiles-arbeiten-2023 gegen mobiles-arbeiten (2 gegen 3 Tage).
- **Tabellen:** 9 Dokumente.
- **Synonyme:** mobiles Arbeiten (Homeoffice), Arbeitsunfähigkeit (krank), Dienstrad (JobRad), Reisekosten (Dienstreise).
- **Nur Festangestellte:** mobiles-arbeiten, urlaub, weiterbildung, fahrradleasing, bonusregelung; Überblick für Praktikanten in praktikum.
- **Vertrauliches ausgelagert:** firmenwagen → firmenwagen-leasingraten; bonusregelung → bonus-zielwerte-2026.
- **Knapp daneben:** parken-und-anfahrt und firmenwagen erwähnen Parken und Ladesäulen, aber nicht Ladesäulen auf dem Firmenparkplatz (passt zu dev-004).
- **Mehrere Dokumente:** it-sicherheit und onboarding verweisen auf Nextcloud (Zwei-Faktor, Desktop-Client).
