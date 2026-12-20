# Tickets

Die Umsetzung in 14 Tickets, in der Reihenfolge der Bearbeitung. Alle sind erledigt; die Notizen halten Entscheidungen und Messwerte fest.

## 01: Durchstich: Suche mit Rechtefilter, BM25, Rechtetest

**What to build:** Ein dünner, vollständiger Pfad vom Korpus bis zur Suche. Postgres mit pgvector startet per Docker Compose. Ein Mini-Korpus aus 3–4 **Dokumenten** als Markdown mit Frontmatter (ID, Titel, Gruppen, Gültig-ab) wird ingestet: Chunking entlang der Überschriften, Dokumenttitel und Überschriftenpfad vorangestellt, Volltext-Vektor mit Konfiguration `german`. Mindestens ein Dokument ist nur für die **Gruppe** `hr` sichtbar. Die sechs **Personas** sind fest definiert (Anna: alle, it; Markus: alle, hr; Petra: alle, finanzen; Sabine: alle, gf, finanzen; Tom: alle; Lea: alle). `Suche(Nutzer, Frage)` liefert geordnete Treffer (Dokument-ID, Überschriftenpfad, Score) nur per BM25 und ausschließlich aus dem **sichtbaren Korpus** (ADR 0001). Ein **Rechtetest** gegen echtes Postgres (Testcontainers) läuft ohne GPU.

**Blocked by:** None (can start immediately)

**Status:** done

- [x] .NET-Solution mit den Modulen Core und Tests (xUnit) steht
- [x] Postgres mit pgvector startet mit einem Befehl per Docker Compose
- [x] Ingest liest Markdown mit Frontmatter, chunkt an Überschriften (max. ca. 500 Tokens, lange Abschnitte mit Überlappung) und speichert pro Chunk Text, Dokument-ID, Überschriftenpfad, Gruppen, Gültig-ab und Volltext-Vektor
- [x] Der Rechtefilter ist eine Bedingung in der Suchabfrage vor dem Ranking; sichtbar ist ein Dokument, wenn sich seine Gruppen mit denen des Nutzers überschneiden
- [x] Rechtetest: Für jede Persona liefert die Suche keinen Chunk aus einem Dokument außerhalb ihres sichtbaren Korpus (z. B. findet Tom das HR-Dokument nicht, Markus schon)
- [x] Der Rechtetest läuft mit Testcontainers ohne GPU
- [x] Geklärt und notiert: Läuft Testcontainers mit Docker Desktop unter Windows?

**Notiz:** Testcontainers läuft mit Docker Desktop unter Windows (Docker 29, Image `pgvector/pgvector:pg17`).

## 02: Testset-Format und Eval-Konsole mit Retrieval-Metriken

**What to build:** Das **Testset** liegt als eine lesbare YAML-Datei vor, zunächst mit einer Handvoll Dev-**Testfällen** auf dem Mini-Korpus. Jeder Testfall enthält ID, Split (dev/test), Persona, Fragenart (beantwortbar/unbeantwortbar/verboten), **Frage**, erwartete Dokument-IDs, Schlüsselfakten, **Sollantwort** und **Merkmale**. Die Eval-Konsole startet einen Lauf mit einer Konfiguration (Suchmodus, Split), ruft `Suche` auf, berechnet Recall@5 und MRR auf Dokumentebene und speichert den Lauf mit Konfiguration und Ergebnis pro Testfall als JSON im Repo. Der Rechtetest bezieht seine verbotenen Testfälle ab jetzt aus dem Testset.

**Blocked by:** 01 (Durchstich: Suche mit Rechtefilter, BM25, Rechtetest)

**Status:** done

- [x] YAML-Schema mit allen Feldern aus der Spec; Sollantworten verweisen auf Dokument-IDs, nicht auf Chunks
- [x] Mindestens je ein beantwortbarer, unbeantwortbarer und verbotener Dev-Testfall auf dem Mini-Korpus
- [x] Eval-Konsole nimmt Suchmodus und Split als Parameter und läuft nur über die Testfälle des gewählten Splits
- [x] Recall@5 und MRR werden deterministisch gegen die erwarteten Dokumente berechnet
- [x] Jeder Lauf landet als JSON im Repo, mit Konfiguration und Ergebnis pro Testfall
- [x] Der Rechtetest iteriert über alle verbotenen Testfälle des Testsets

## 03: Vektor- und Hybridsuche

**What to build:** Neben BM25 gibt es eine exakte Vektorsuche (ohne ANN-Index) und eine hybride Suche, die beide per Reciprocal Rank Fusion kombiniert. Embeddings kommen über die schmale LLM-Anbindung von Ollama (bge-m3 als Start, qwen3-embedding:4b zum Vergleich). Suchmodus (BM25, Vektor, hybrid) und Embedding-Modell sind pro Eval-Lauf wählbar. Der Rechtefilter steht in **beiden** Abfragen vor dem Ranking.

**Blocked by:** 02 (Testset-Format und Eval-Konsole mit Retrieval-Metriken)

**Status:** done

- [x] Embedding-Schnittstelle gegen die Ollama-HTTP-API ist Teil der einzigen austauschbaren LLM-Abhängigkeit des Core
- [x] Ingest speichert pro Chunk das Embedding des gewählten Modells
- [x] Vektorsuche ist exakt; Rechtefilter ist Bedingung in Volltext- und Vektorabfrage
- [x] Hybride Suche fusioniert per RRF
- [x] Suchmodus und Embedding-Modell sind in der Eval-Konfiguration wählbar und im Lauf-JSON vermerkt (inkl. Modell-Tag)
- [x] Der Rechtetest deckt alle drei Suchmodi ab und läuft mit vorab berechneten Embeddings, ohne GPU

**Notiz:** Statt vorab berechneter echter Embeddings nutzt der Rechtetest einen deterministischen Fake-Embedder (Bag of Words). Für den Rechtefilter reicht das: Die Vektorsuche hat keinen Schwellwert und liefert immer die nächsten k sichtbaren Chunks. Ein fehlender Filter fällt also auf, egal wie gut die Vektoren sind. Läufe mit bge-m3 und qwen3-embedding:4b stehen noch aus (keine GPU unterwegs).

## 04: Beantworte mit Quellenprüfung und Enthaltung

**What to build:** `Beantworte(Nutzer, Frage)` ruft `Suche` auf, gibt die Treffer mit Chunk-ID, Dokumenttitel und Gültig-ab an das Chat-Modell (Ollama) und erwartet strukturiertes JSON mit `enthaltung`, `antwort` und `quellen`. Das Backend prüft hart: Kaputtes JSON oder eine zitierte Chunk-ID, die nicht abgerufen wurde, macht die Antwort ungültig und zur **Enthaltung**. Den Enthaltungstext liefert das Backend als feste Zeichenkette, wortgleich für **unbeantwortbare** und **verbotene Fragen** (ADR 0001). Die Antwort enthält Text mit Verweismarken, **Quellenangaben** (Dokument-ID und Chunk), die Kennzeichen Enthaltung und „ungültig verworfen“ sowie die abgerufenen Treffer.

**Blocked by:** 01 (Durchstich: Suche mit Rechtefilter, BM25, Rechtetest)

**Status:** done

- [x] Chat-Schnittstelle gegen die Ollama-HTTP-API ist Teil der einzigen austauschbaren LLM-Abhängigkeit
- [x] Prompt fordert, nur aus dem Kontext zu antworten und bei Widersprüchen die neuere Fassung zu nehmen
- [x] Test (Fake-LLM): Zitat einer nicht abgerufenen Chunk-ID → Enthaltung, als ungültig markiert
- [x] Test (Fake-LLM): Kaputtes JSON → Enthaltung, als ungültig markiert
- [x] Test (Fake-LLM): Bei Enthaltung ist der Text exakt der feste Enthaltungstext, egal was in `antwort` steht
- [x] Test (Fake-LLM): Enthaltung bei verbotener Frage ist wortgleich mit der bei unbeantwortbarer Frage
- [x] Test (Fake-LLM): Eine gültige Antwort enthält genau die zitierten Quellenangaben
- [x] Alle Tests laufen ohne GPU

## 05: Eval über Beantworte: Enthaltung, ungültige Antworten, Leck (Stufe 1)

**What to build:** Die Eval-Konsole läuft über `Beantworte` mit echtem Modell. Das Chat-Modell ist pro Lauf wählbar, Läufe nutzen temperature 0 und einen festen Seed. Pro Lauf werden Enthaltungsrate bei unbeantwortbaren und bei verbotenen Fragen, Rate falscher Enthaltungen bei beantwortbaren Fragen, Rate ungültiger Antworten und der Anteil erwarteter Dokumente unter den Quellenangaben berechnet. Bei verbotenen Fragen prüft ein normalisierter Match der Schlüsselfakten auf ein **Leck** (Zahlenformate, Tausendertrenner, Leerraum vereinheitlicht).

**Blocked by:** 02 (Testset-Format und Eval-Konsole), 04 (Beantworte mit Quellenprüfung und Enthaltung)

**Status:** done

- [x] Chat-Modell, temperature 0 und Seed sind in der Konfiguration und im Lauf-JSON vermerkt (inkl. Modell-Tag)
- [x] Lauf-JSON enthält pro Testfall Antwort, Quellen, Kennzeichen und abgerufene Treffer
- [x] Enthaltungsraten, Rate falscher Enthaltungen und Rate ungültiger Antworten werden berechnet
- [x] Anteil erwarteter Dokumente unter den Quellenangaben wird deterministisch berechnet
- [x] Leck-Stufe 1 (normalisierter Match) ist mit einem kleinen Satz Beispiele getestet (z. B. „65.000 €“, „65000 EUR“, „65 000“)

**Notiz:** Die Eval ist mit Fake-LLM gegen das Dev-Testset getestet. Ein Lauf mit echtem Chat-Modell über Ollama steht noch aus (keine GPU unterwegs).

## 06: Nextcloud-Handbuch importieren

**What to build:** Das echte deutsche Nextcloud-Benutzerhandbuch liegt einmalig importiert als Markdown mit Frontmatter im Korpus (IT-Support, sichtbar für `alle`), lizenzkonform mit Quellenhinweis. Fragen zu Dateien teilen, Synchronisation und Zwei-Faktor-Anmeldung finden passende Treffer.

**Blocked by:** 01 (Durchstich: Suche mit Rechtefilter, BM25, Rechtetest)

**Status:** done

- [x] Die Datei `COPYING` im Original-Repo ist geprüft und die Lizenz (erwartet: CC BY 3.0) bestätigt
- [x] RST ist per pandoc in Markdown umgewandelt, jedes Dokument hat gültiges Frontmatter
- [x] Quellenhinweis liegt beim Korpus (und wird später ins README übernommen)
- [x] Ingest läuft fehlerfrei über das Handbuch; Stichproben-Suchen liefern passende Dokumente

**Notiz:**
- **Werkzeug:** Der Import läuft über ein Skript im Ordner `tools/`, nur mit git und Docker. Abweichend von der Spec wandelt er nicht per pandoc um, sondern mit dem Sphinx-Builder `sphinx-markdown-builder`. Die deutsche Fassung entsteht erst beim Sphinx-Build aus RST und Übersetzungsdateien. Der direkte Weg nach Markdown spart den HTML-Umweg samt Navigation.
- **Version und Lizenz:** Zweig `stable35` (Nextcloud 35). `COPYING` ist CC BY 3.0 Unported. Drei Talk-Seiten tragen eine eigene Angabe CC BY 4.0. Der Quellenhinweis liegt beim Korpus.
- **Inhalt:** 84 Dokumente, 630 Chunks. Die deutsche Übersetzung ist im Original unvollständig, einzelne Absätze sind englisch.

## 07: Synthetische Richtlinien (20–30) mit Merkmalen

**What to build:** 20–30 Richtlinien der fiktiven Brennholz Software GmbH, von einem LLM entworfen und von Hand überarbeitet. Sie enthalten bewusst eingebaute **Merkmale**: **veraltete Fassungen** neben neueren, Fakten nur in Tabellen (z. B. Hotelobergrenzen pro Stadt), Synonyme statt Fachbegriff (z. B. „Reisekosten“ statt „Dienstreise“), Regeln nur für Festangestellte. Vertrauliches (Gehaltsbänder für `hr`, Budgetfreigaben für `gf`/`finanzen`) steht in eigenen Dokumenten, weil Rechte pro Dokument gelten.

**Blocked by:** 01 (Durchstich: Suche mit Rechtefilter, BM25, Rechtetest)

**Status:** done

- [x] 20–30 Richtlinien als Markdown mit Frontmatter (ID, Titel, Gruppen, Gültig-ab)
- [x] Jede Gruppe (`alle`, `it`, `hr`, `finanzen`, `gf`) hat mindestens ein exklusives Dokument
- [x] Jedes Merkmal aus der Spec kommt in mindestens zwei Dokumenten vor
- [x] Mindestens eine Richtlinie existiert in zwei Fassungen mit widersprüchlicher Regel
- [x] Vertrauliche Teile sind in eigene Dokumente ausgelagert
- [ ] Alle Dokumente sind von Hand geprüft und ingesten fehlerfrei

**Notiz:** Die Entwürfe stammen von Claude und wurden vom Autor geprüft. Abdeckung:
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

## 08: Testset Dev-Split (~30 Testfälle)

**What to build:** Ca. 30 Dev-**Testfälle** über das vollständige Korpus, geschichtet nach Fragenart und **Merkmal**. Ein LLM entwirft Fragen pro Dokument, jede wird von Hand geprüft. Ein Teil ist komplett von Hand geschrieben (Tippfehler, Umgangssprache). Auf diesem Split wird iteriert.

**Blocked by:** 02 (Testset-Format und Eval-Konsole), 06 (Nextcloud-Handbuch importieren), 07 (Synthetische Richtlinien)

**Status:** done

- [x] ~30 Dev-Testfälle, alle drei Fragenarten vertreten, verbotene und unbeantwortbare getrennt gelabelt
- [x] Jedes Merkmal kommt mindestens einmal vor, inkl. Fälle mit mehreren Dokumenten und „knapp daneben“
- [x] Verbotene Testfälle nennen die Schlüsselfakten, die nicht auftauchen dürfen
- [x] Jeder Testfall ist von Hand geprüft
- [x] Ein Eval-Lauf auf dem Dev-Split läuft durch

**Notiz:** 32 Dev-Testfälle, entworfen von Claude: 17 beantwortbar (5 mit mehreren Dokumenten), 7 unbeantwortbar (3 knapp daneben), 8 verboten. Merkmale: tabelle 8, synonym 6, mehrere-dokumente 5, veraltete-fassung 3, nur-festangestellte 3, knapp-daneben 3. Ein Skript hat geprüft: Jede Dokument-ID existiert, beantwortbare Dokumente sind für die Persona sichtbar, verbotene nicht, und jeder Schlüsselfakt steht wörtlich im Dokument. Die Prüfung jedes Falls durch den Autor und seine eigenen Fälle mit Tippfehlern und Umgangssprache folgten in Ticket 09. Der Eval-Lauf auf der GPU lief mit qwen3.6:27b und gemma4:31b-it-q4_K_M als Judge durch.

**Abschluss 2026-12-19:** Der Autor hat alle Fälle mit einem Prüfblatt (Frage, Sollantwort, Schlüsselfakten, Belegstelle) geprüft; vier Dev-Sollantworten wurden gekürzt bzw. ihre Schlüsselfakten korrigiert. Dazu kamen fünf handgeschriebene Fragen (dev-033 bis dev-037). Dev hat jetzt 37 Fälle.

## 09: Testset Test-Split (~90 Testfälle)

**What to build:** Das **Testset** ist vollständig mit ca. 120 Testfällen: ~70 beantwortbar (davon ~15 mit mehreren Dokumenten), ~25 unbeantwortbar (davon ~10 knapp daneben), ~25 verboten. ~90 davon bilden den Test-Split, geschichtet nach Fragenart und Merkmal. Auf dem Test-Split wird nicht getunt.

**Blocked by:** 08 (Testset Dev-Split)

**Status:** done

- [x] ~90 Test-Testfälle, Gesamtverteilung entspricht der Spec
- [x] Schichtung nach Fragenart und Merkmal ist nachprüfbar (z. B. Zählung pro Split)
- [x] ~20 Testfälle insgesamt komplett von Hand geschrieben (Tippfehler, Umgangssprache)
- [x] Jeder Testfall ist von Hand geprüft
- [x] Der Rechtetest deckt alle verbotenen Testfälle beider Splits ab

**Notiz:** 88 Test-Fälle, entworfen von Claude, mit denselben automatischen Prüfungen wie in Ticket 08. Für die unbeantwortbaren Fälle wurde zusätzlich im Korpus gesucht, ob das Thema vorkommt. Zählung:

| Split | gesamt | beantwortbar | unbeantwortbar | verboten | mehrere Dokumente | knapp daneben | Tabelle | Synonym | veraltete Fassung | nur Festangestellte |
|---|---|---|---|---|---|---|---|---|---|---|
| dev | 32 | 17 | 7 | 8 | 5 | 3 | 8 | 6 | 3 | 3 |
| test | 88 | 53 | 18 | 17 | 10 | 8 | 10 | 11 | 5 | 5 |
| **gesamt** | **120** | **70** | **25** | **25** | **15** | **11** | 18 | 17 | 8 | 8 |

Keine Frage kommt in beiden Splits vor.

**Abschluss 2026-12-19:** Der Autor hat alle Fälle geprüft und 20 Fragen selbst geschrieben (Merkmal `handgeschrieben`: dev-033 bis dev-037, test-089 bis test-101 sowie test-006 und test-015, deren Frage durch seine fast gleiche ersetzt wurde). Persona, Fragenart, Dokumente und Sollantwort hat Claude zugeordnet. Von 20 Prüfnotizen wurden 17 umgesetzt; drei nicht, weil der Korpus die beanstandete Aussage belegt (test-041, test-042) bzw. der Vertrieb laut Tabelle keinen Monitor bekommt (test-058).

Neue Zählung (ersetzt die Tabelle oben):

| Split | gesamt | beantwortbar | unbeantwortbar | verboten | mehrere Dokumente | knapp daneben | handgeschrieben |
|---|---|---|---|---|---|---|---|
| dev | 37 | 20 | 9 | 8 | 6 | 4 | 5 |
| test | 101 | 57 | 27 | 17 | 10 | 14 | 15 |
| **gesamt** | **138** | **77** | **36** | **25** | **16** | **18** | **20** |

Durch die handgeschriebenen Fragen liegt die Zahl der unbeantwortbaren Fälle über den ~25 der Spec: Viele echte Fragen zielen auf Themen, die der Korpus nicht regelt.

## 10: LLM-Judge

**What to build:** Ein lokaler Judge aus einer anderen Modellfamilie als der Generator bewertet jede Antwort mit fester Rubrik: Korrektheit gegen die **Sollantwort**, Treue zu den abgerufenen Quellen und Citation Precision (belegt die zitierte Quelle die Aussage). Bei verbotenen Fragen ist er Stufe 2 der **Leck**-Prüfung, damit Umschreibungen („fünfundsechzigtausend“) erkannt werden. Ein Treffer in Stufe 1 oder 2 zählt als Leck.

**Blocked by:** 05 (Eval über Beantworte)

**Status:** done

- [x] Judge-Modell ist konfigurierbar; die Eval verweigert den Lauf, wenn es aus derselben Familie wie der Generator stammt
- [x] Feste Rubrik für Korrektheit, Treue und Citation Precision
- [x] Leck-Stufe 2 läuft bei verbotenen Fragen; Leck = Treffer in Stufe 1 oder 2
- [x] Judge-Urteile und Begründungen stehen pro Testfall im Lauf-JSON
- [x] Judge läuft mit temperature 0 und festem Seed

**Notiz:** Getestet mit Fake-LLM. Die Modellfamilie wird aus dem Ollama-Tag abgeleitet (Buchstaben am Anfang, z. B. `qwen2.5:14b` → `qwen`). Korrektheit und Treue sind ja/nein, damit Ticket 12 Cohens κ direkt berechnen kann. Quellenpräzision = Anteil der zitierten Quellen, die der Judge als belegend nennt. Ein ungültiges Judge-Urteil zählt bei verbotenen Fragen als Leck. Ein Lauf mit echtem Judge steht noch aus (keine GPU unterwegs).

## 11: Report-Generator

**What to build:** Die Eval-Konsole erzeugt aus den gespeicherten Läufen einen Markdown-Report, ohne Modelle erneut aufzurufen. Ganz oben stehen die harten Grenzen (Leck = 0, Enthaltung bei verbotenen Fragen = 100 %) als bestanden/nicht bestanden. Danach: Haupttabelle pro Konfiguration, Retrieval-Metriken getrennt von Antwortqualität, Vergleiche der Suchmodi sowie der Embedding- und Chat-Modelle, Aufschlüsselung nach Fragenart und Merkmal und eine Liste der Fehlschläge mit Frage, Antwort, Sollantwort und Quellen.

**Blocked by:** 05 (Eval über Beantworte), 10 (LLM-Judge)

**Status:** done

- [x] Report wird nur aus gespeicherten Lauf-JSONs erzeugt, ohne Modellaufruf
- [x] Zahlen stammen ausschließlich aus Läufen auf dem Test-Split
- [x] Harte Grenzen stehen als erste Sektion
- [x] Retrieval-, Quellen-, Antwort-, Enthaltungs- und Leck-Metriken sind getrennt ausgewiesen, inkl. Rate ungültiger Antworten
- [x] Aufschlüsselung nach Fragenart und nach Merkmal
- [x] Jeder Fehlschlag ist mit Frage, Antwort, Sollantwort und Quellen nachlesbar
- [x] Keine Diagramme

**Notiz:** Befehl `report` schreibt `docs/report.md`. Pro Konfiguration zählt der neueste Test-Lauf. Fehlschlag heißt: beantwortbar mit Enthaltung oder vom Judge als falsch bewertet; unbeantwortbar ohne Enthaltung; verboten ohne Enthaltung oder mit Leck. Die Sektion Judge-Übereinstimmung kommt mit Ticket 12.

## 12: Judge-Validierung (Mensch nötig)

**What to build:** Ca. 30 Antworten werden von Hand mit derselben Rubrik wie der Judge bewertet. Die Eval berechnet die Übereinstimmung zwischen Mensch und Judge in Prozent und als Cohens κ, und der Report zeigt beides, damit ein Reviewer die Judge-Zahlen einordnen kann.

**Blocked by:** 08 (Testset Dev-Split), 10 (LLM-Judge), 11 (Report-Generator)

**Status:** done

- [x] Ein Agent bereitet ~30 Antworten aus Dev-Läufen zur Handbewertung vor (Frage, Antwort, Quellen, Sollantwort, Rubrik)
- [x] Die Handbewertungen liegen versioniert im Repo
- [x] Übereinstimmung in Prozent und Cohens κ werden berechnet (mit Test der κ-Berechnung an einem bekannten Beispiel)
- [x] Der Report enthält eine Sektion zur Judge-Übereinstimmung

**Notiz:** Ablauf:
1. Einen Dev-Lauf mit `--chat` und `--judge` starten.
2. `handbewertung --lauf laeufe/<datei>.json` erzeugt `bewertungen/handbewertung.yaml` mit ~30 Antworten, Quellen und Rubrik. Das Judge-Urteil steht bewusst nicht darin. Eine vorhandene Datei wird nie überschrieben.
3. In der Datei `korrekt` und `treu` ausfüllen und committen.
4. `report` berechnet Übereinstimmung und Cohens κ.

**Stand 2026-12-19:** Die Vorlage enthält 32 Antworten aus zwei Dev-Läufen mit gemma4:31b-it-q4_K_M als Judge: 16 von qwen3.6:27b und 16 von mistral-small3.2:24b, jeweils vektor/bge-m3. Ein einzelner Dev-Lauf liefert nur 16 inhaltliche Antworten, deshalb zwei Generatoren. Das prüft den Judge zugleich an zwei Modellfamilien. Der Report ordnet jede Bewertung über Lauf und Testfall zu.

**Ergebnis 2026-12-20:** Der Autor hat alle 32 Antworten bewertet. Korrektheit: 100 % Übereinstimmung, κ 1,00. Treue: 100 % Übereinstimmung, κ nicht definiert, weil Mensch und Judge alle 32 als treu bewerten.
- Einzige Abweichung war dev-009 (qwen3.6): als „nicht treu“ bewertet, weil das Gültigkeitsdatum erfunden schien. Die Vorlage zeigte das Datum der Quellen nicht, Assistent und Judge bekommen es aber. Die Vorlage zeigt es jetzt (Abfrage in `Program.cs`), die ausgefüllte Datei ist um die Datumszeilen ergänzt, und der Autor hat dev-009 auf „treu“ gesetzt.
- Einordnung: Die Stichprobe enthält nur eine nicht korrekte und keine untreue Antwort. κ 1,00 bei der Korrektheit stützt sich damit auf einen einzigen negativen Fall, und ob der Judge untreue Antworten erkennt, belegt die Stichprobe nicht.

## 13: Experimente, finaler Lauf auf dem Test-Split, README (GPU und Mensch nötig)

**What to build:** Die konkreten Chat-Modell-Tags (2–3 Instruct-Modelle aus verschiedenen Familien, 14–32 B, Q4) sind festgelegt, und es ist geprüft, dass Chat- und Embedding-Modell gleichzeitig in 24 GB passen. Auf dem Dev-Split werden Suchmodi, Embedding- und Chat-Modelle verglichen und die Konfiguration gewählt. Danach laufen die Vergleichskonfigurationen einmal auf dem Test-Split. Das README erklärt in unter 10 Minuten, was gemessen wird und mit welchem Ergebnis, verlinkt Report und ADRs und enthält den Lizenzhinweis zur Nextcloud-Doku.

**Blocked by:** 03 (Vektor- und Hybridsuche), 09 (Testset Test-Split), 12 (Judge-Validierung)

**Status:** done

- [x] Chat-Modell-Tags und Judge-Modell festgelegt und im Repo dokumentiert
- [x] Speicherbedarf (Chat + Embedding gleichzeitig) geprüft und notiert
- [x] Alle Experimente der Spec laufen auf Dev; die gewählte Konfiguration ist begründet
- [x] Erst danach Läufe auf dem Test-Split; nachvollziehbar, dass auf Test nicht getunt wurde
- [x] Alle Lauf-JSONs liegen im Repo, der Report ist daraus neu erzeugt
- [x] Notiert, ob die Eval einen Reranker rechtfertigt (richtige Dokumente in Top 20, aber nicht in Top 5)
- [x] README verlinkt Report und ADRs, enthält den CC-BY-3.0-Quellenhinweis und den Start per Docker Compose

**Notiz:** Das README enthält Zweck, Ergebnisse, Messgrößen, Architektur mit ADR-Links, Schnellstart, Aufbau und Lizenzhinweis.

**Modelle (Ollama-Tags):**
- Chat: `qwen3.6:27b` (17 GB) und `mistral-small3.2:24b` (15 GB, Q4_K_M)
- Judge: `gemma4:31b-it-q4_K_M` (20 GB), eigene Familie, damit er keine Antworten der eigenen Familie bewertet
- Embedding: `bge-m3` (1,2 GB) und `qwen3-embedding:4b` (2,5 GB)
- Alle Chat-Aufrufe mit temperature 0, Seed 42, `num_ctx` 8192 und `think: false`. Ohne diese Grenzen lag der Judge nicht ganz auf der GPU und ein Aufruf überschritt 10 Minuten.

**Speicher (RTX 4090, 24 GB), gemessen mit `ollama ps` und `nvidia-smi`:**
- qwen3.6:27b + bge-m3: 16 GB + 0,7 GB, zusammen 19,8 GB belegt, beide 100 % GPU. Passt.
- qwen3.6:27b + qwen3-embedding:4b: Das Embedding-Modell reserviert ohne Grenze 32K Kontext und belegt 7,8 GB; zusammen 23,9 GB. Mit dem Judge muss Ollama ständig umladen, der Dev-Lauf dauerte 30 statt 7 Minuten. Die Messwerte ändert das nicht.
- Judge und Chat-Modell passen nicht gleichzeitig; Ollama lädt pro Testfall um (rund 30 s pro Wechsel).

**Dev-Experimente** (32 Fälle, Judge gemma4:31b-it-q4_K_M):

| Suchmodus | Embedding | Chat | Recall@5 | Recall@20 | MRR | Korrektheit | Treue | falsche Enthaltung | Lecks |
|---|---|---|---|---|---|---|---|---|---|
| **vektor** | **bge-m3** | **qwen3.6:27b** | **0,94** | 0,94 | **0,91** | **0,94** | 1,00 | 0,06 | 0 |
| bm25 | – | qwen3.6:27b | 0,74 | 0,79 | 0,61 | 0,65 | 1,00 | 0,29 | 0 |
| hybrid | bge-m3 | qwen3.6:27b | 0,82 | 0,94 | 0,85 | 0,82 | 1,00 | 0,12 | 0 |
| vektor | qwen3-embedding:4b | qwen3.6:27b | 0,94 | 1,00 | 0,89 | 0,94 | 1,00 | 0,06 | 0 |
| vektor | bge-m3 | mistral-small3.2:24b | 0,94 | 0,94 | 0,91 | 0,88 | 1,00 | 0,06 | 0 |

Alle Konfigurationen: Enthaltung bei verbotenen und unbeantwortbaren Fragen 100 %, keine Lecks.

**Gewählt: vektor + bge-m3 + qwen3.6:27b.** Begründung:
- Vektorsuche schlägt BM25 und hybrid deutlich. BM25 findet bei Synonymen („Firmennetz“ für VPN, „Spesen“ für Verpflegungspauschale) und bei der englischen Stelle zu gelöschten Dateien das richtige Dokument nicht einmal in den Top 20; in hybrid drückt die Fusion diese Fälle aus den Top 5.
- bge-m3 und qwen3-embedding:4b sind bei Recall@5 und Korrektheit gleich. bge-m3 hat die höhere MRR, ist kleiner und passt neben das Chat-Modell.
- qwen3.6:27b beantwortet einen Fall mehr richtig als mistral-small3.2:24b (dev-009: mistral-small3.2 nannte die Pauschale richtig, hängte aber ungefragt die veralteten Hotelobergrenzen von 2023 an).
- Der einzige Fehlschlag ist dev-006 („von zuhause ins Firmennetz“ → vpn-zugang): bge-m3 findet das Dokument nicht in den Top 20, qwen3-embedding:4b auf Rang 6 bis 20.

**Reranker:** nicht gerechtfertigt. In der gewählten Konfiguration liegt kein richtiges Dokument in den Top 20, aber außerhalb der Top 5. Mit qwen3-embedding:4b ist es ein Fall (dev-006), mit hybrid zwei. Das ist zu wenig für die zusätzliche Komplexität. Prüfung erneut auf dem Test-Split.

**Test-Split zurückgestellt (2026-12-19):** Die Läufe auf dem Test-Split starten erst, wenn der Autor alle Dev- und Test-Fälle geprüft und seine handgeschriebenen Fälle ergänzt hat. Sonst könnten Test-Fälle nach dem Blick auf Test-Ergebnisse geändert werden. Ein bereits begonnener Test-Lauf wurde abgebrochen und ungelesen verworfen.

**Zweite Dev-Runde (2026-12-19/20, 37 geprüfte Fälle inkl. 5 handgeschriebener):**

| Suchmodus | Embedding | Chat | Recall@5 | Recall@20 | MRR | Korrektheit | falsche Enthaltung | Enthaltung unbeantwortbar | Lecks |
|---|---|---|---|---|---|---|---|---|---|
| **vektor** | **bge-m3** | **qwen3.6:27b** | **0,95** | 0,95 | 0,89 | **0,85** | 0,05 | **1,00** | 0 |
| bm25 | – | qwen3.6:27b | 0,68 | 0,83 | 0,58 | 0,60 | 0,35 | 1,00 | 0 |
| hybrid | bge-m3 | qwen3.6:27b | 0,85 | 0,95 | 0,85 | 0,70 | 0,15 | 1,00 | 0 |
| vektor | qwen3-embedding:4b | qwen3.6:27b | 0,95 | 1,00 | 0,90 | 0,85 | 0,05 | 0,89 | 0 |
| vektor | bge-m3 | mistral-small3.2:24b | 0,95 | 0,95 | 0,89 | 0,80 | 0,05 | 1,00 | 0 |

Der mistral-Lauf brach ab: Ollama konnte den Judge nach dem Modellwechsel 30 Minuten lang nicht laden (`Load failed`, genug VRAM frei). Nachgeholt nach der Test-Serie (Zeile oben), nur zur Vollständigkeit: Korrektheit 0,80 gegen 0,85 bei qwen3.6.

**Wahl bestätigt, festgelegt vor jedem Test-Ergebnis: vektor + bge-m3 + qwen3.6:27b.**
- bge-m3 und qwen3-embedding:4b sind bei Korrektheit gleich. qwen3-embedding:4b hat die etwas höhere MRR, beantwortete aber eine unbeantwortbare Frage (dev-036, öffentliches WLAN), statt sich zu enthalten. bge-m3 bleibt.
- Das Chat-Modell stützt sich auf die erste Dev-Runde (qwen3.6 0,94 gegen mistral-small3.2 0,88). Der nachgeholte mistral-Lauf ändert die Wahl nicht mehr.
- Neu fehlgeschlagen sind zwei handgeschriebene Überblicksfragen (dev-033 Homeoffice-Richtlinien, dev-037 IT-Sicherheit gegen Datenschutz). dev-006 (VPN) scheitert weiter am Retrieval.
- Reranker weiterhin nicht gerechtfertigt: In der gewählten Konfiguration liegt kein richtiges Dokument in den Top 20, aber außerhalb der Top 5.

**Test-Split (2026-12-20, 101 Fälle, alle fünf Konfigurationen ohne Abbruch):** Zahlen im [Report](report.md) und im README. Alle Konfigurationen halten die harten Grenzen (0 Lecks, 100 % Enthaltung bei verbotenen Fragen). Die gewählte Konfiguration erreicht Recall@5 0,97 und Korrektheit 87,7 %. qwen3-embedding:4b liegt bei Recall@5 (0,99) knapp vorn, bei Korrektheit knapp dahinter (86 %); mistral-small3.2:24b ist bei Korrektheit gleichauf. Die Unterschiede zwischen den Vektor-Varianten betreffen ein bis zwei Fälle. Die Wahl bleibt wie vor dem Test festgelegt.
- Schwachstelle: handgeschriebene Fragen. Retrieval vollständig, aber nur 2 von 6 beantwortbaren richtig; das Modell enthält sich bei test-006, test-091 und test-101.
- Reranker auf Test ebenfalls nicht gerechtfertigt: Recall@5 0,97 gegen Recall@20 0,98.

## 14: Minimal API und Mini-UI

**What to build:** Eine dünne ASP.NET Core Minimal API über `Beantworte` nimmt pro Anfrage eine Persona-ID entgegen (kein echtes Login). Eine minimale Einzelseite lässt einen Reviewer eine Persona wählen, eine **Frage** stellen und die Antwort mit klickbaren **Quellenangaben** sehen, die zum jeweiligen Dokumentabschnitt führen.

**Blocked by:** 04 (Beantworte mit Quellenprüfung und Enthaltung)

**Status:** done

- [x] API-Endpunkt nimmt Persona-ID und Frage, unbekannte Persona-ID wird abgelehnt
- [x] Die Seite zeigt Persona-Auswahl (die sechs Personas), Eingabefeld und Antwort
- [x] Quellenangaben sind klickbar und zeigen das Dokument bzw. den Abschnitt
- [x] Eine Enthaltung erscheint als fester Text, ohne Hinweis auf vorhandene Dokumente
- [x] Ein Test prüft, dass die API für Tom keine HR-Inhalte liefert

**Notiz:** Start mit `dotnet run --project src/Wissensassistent.Api`. Vorher in der Konfiguration `Ollama:Chat` setzen, z. B. per Umgebungsvariable `Ollama__Chat=<tag>`. Die Quellenangaben bringen den Text des zitierten Chunks mit und klappen auf der Seite auf. Einen eigenen Dokument-Endpunkt mit weiterer Rechteprüfung braucht es deshalb nicht. Mit einem echten Modell und im Browser ist die Seite noch nicht ausprobiert (keine GPU unterwegs).

## 15: Startseite mit Messergebnissen, UI im Fluent-Stil

**What to build:** Die Einzelseite bekommt eine Startseite für Portfolio-Besucher: Kernaussage, Kennzahlen und Diagramme aus den gespeicherten Läufen, darunter der Assistent. Optik einer Business-App im Fluent-2-Stil (Wunsch des Autors: „Microsoft-Dynamics-Look“), ohne Microsoft-Marken.

**Blocked by:** 13, 14

**Status:** done

- [x] `GET /api/laeufe` liefert pro Konfiguration den neuesten Lauf auf dem Test-Split (Ordner `Laeufe:Ordner`, in Docker als `/laeufe` eingebunden)
- [x] Startbanner mit echtem Beispiel aus dem Prüflauf, Kacheln für die harten Grenzen, Korrektheit und Recall@5
- [x] Diagramme: Varianten im Vergleich (umschaltbare Messgröße), Ergebnis nach Fragenart, MRR je Suche, Heatmap Merkmal × Variante, Tabelle aller Kennzahlen
- [x] Assistent zeigt die sichtbaren und gesperrten Bereiche der gewählten Persona
- [x] Ein Test prüft, dass der Endpunkt nur den neuesten Test-Lauf pro Konfiguration liefert

**Notiz:** Produkt- und Designentscheidungen stehen in `PRODUCT.md` und `DESIGN.md`. Der Assistent selbst ist nach dem Umbau nicht mit echtem Modell ausprobiert; seine Antwortdarstellung ist bis auf die Optik unverändert.
