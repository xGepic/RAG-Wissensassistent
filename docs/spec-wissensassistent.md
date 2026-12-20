# Spec: Wissensassistent auf internen Daten, mit Evaluation

Status: umgesetzt (Dezember 2026). Die Spec ist der ursprüngliche Plan. Abweichungen bei der Umsetzung:

- Das Testset hat 138 statt ~120 Testfälle (37 Dev, 101 Test), davon 20 vom Autor handgeschrieben.
- Das Nextcloud-Handbuch wurde nicht per pandoc umgewandelt, sondern mit Sphinx im Docker-Container ([tools/nextcloud-import.sh](../tools/nextcloud-import.sh)).
- Der Modus „BM25“ rankt mit Postgres `ts_rank_cd`, nicht mit echtem BM25.
- Der Rechtetest nutzt ein Fake-LLM mit einfachen Wort-Embeddings statt vorab berechneter Embeddings und prüft so alle drei Suchmodi ohne GPU.
- Gewählt wurde die Vektorsuche, nicht die hybride Suche. Modelle, Messwerte und Begründung stehen in [tickets.md](tickets.md) (Ticket 13).

## Problem Statement

Firmen möchten Fragen von Mitarbeitern mit einem LLM anhand interner **Dokumente** beantworten lassen, vertrauen solchen Systemen aber zu Recht nicht. Man weiß nicht, wie oft die Antworten stimmen, worauf sie sich stützen und ob vertrauliche Inhalte (Gehälter, Budgets) bei den falschen **Nutzern** landen. Ebenso unklar bleibt, ob das System erfindet, statt zuzugeben, dass es keine Antwort gibt.

Ein Chat, der „gut aussieht“, beweist nichts davon. Wer als Entwickler zeigen will, dass er Systeme baut, denen eine Firma vertrauen kann, muss Qualität, Rechte und Enthaltung **messen** und so belegen, dass ein Außenstehender es nachprüfen kann.

## Solution

Ein deutschsprachiger Wissensassistent für eine fiktive Firma (Brennholz Software GmbH, ca. 80 Mitarbeiter). Das Korpus besteht aus dem echten deutschen Nextcloud-Benutzerhandbuch (IT-Support) und 20–30 synthetischen Richtlinien. Der Assistent:

- beantwortet **Fragen** nur aus dem **sichtbaren Korpus** des fragenden **Nutzers**. Rechte werden vor dem Retrieval durchgesetzt (ADR 0001).
- belegt jede Antwort mit **Quellenangaben**, die nachweislich aus dem Retrieval stammen.
- gibt bei **unbeantwortbaren** und **verbotenen Fragen** eine wortgleiche **Enthaltung** aus und verrät dabei nicht, dass es ein Dokument gibt.
- läuft vollständig lokal (C#/.NET, Ollama auf einer RTX 4090, ADR 0002).

Das eigentliche Produkt ist die **Evaluation**: ein **Testset** mit ~120 **Testfällen** und **Sollantworten**, gemessene Retrieval-, Quellen-, Antwort- und Enthaltungsqualität, harte Sicherheitsgrenzen (kein **Leck**) und ein generierter Report im Repo. Ein Reviewer sieht alle Zahlen und jede einzelne Antwort ohne GPU nach. Ein deterministischer Rechtetest läuft mit `dotnet test`.

## User Stories

### Nutzer (Mitarbeiter)

1. Als Nutzer möchte ich eine Frage in normalem Deutsch stellen, damit ich nicht wissen muss, in welchem Dokument die Antwort steht.
2. Als Nutzer möchte ich eine Antwort mit Quellenangaben bekommen, damit ich sie im Originaldokument prüfen kann.
3. Als Nutzer möchte ich, dass jede Quellenangabe auf ein Dokument verweist, das die Aussage wirklich belegt, damit ich den Belegen trauen kann.
4. Als Nutzer möchte ich bei einer Frage ohne Antwort im Korpus eine klare Enthaltung bekommen statt einer erfundenen Antwort, damit ich mich nicht auf falsche Informationen verlasse.
5. Als Nutzer möchte ich auch bei Fragen mit Tippfehlern oder Umgangssprache passende Antworten bekommen, damit ich nicht wie ein Suchmaschinenprofi formulieren muss.
6. Als Nutzer möchte ich Antworten auch dann finden, wenn ich andere Wörter verwende als das Dokument (z. B. „Dienstreise“ statt „Reisekosten“), damit ich den Fachjargon der Richtlinien nicht kennen muss.
7. Als Nutzer möchte ich bei Widersprüchen zwischen Fassungen einer Richtlinie die Antwort aus der neuesten Fassung bekommen, damit ich nicht nach veralteten Regeln handle.
8. Als Nutzer möchte ich Antworten auf Fragen bekommen, für die man Informationen aus zwei Dokumenten kombinieren muss, damit ich nicht selbst mehrere Dokumente zusammensuchen muss.
9. Als Nutzer möchte ich Fakten finden, die nur in Tabellen stehen (z. B. Hotelobergrenzen pro Stadt), damit tabellarische Richtlinien nicht unsichtbar sind.
10. Als Nutzer möchte ich Hilfe zu Nextcloud-Funktionen (Dateien teilen, Synchronisation, Zwei-Faktor-Anmeldung) bekommen, damit ich nicht den IT-Support anrufen muss.
11. Als Praktikantin möchte ich, dass mir das System bei Regeln, die nur für Festangestellte gelten, keine falsche Antwort gibt, damit ich nicht von falschen Ansprüchen ausgehe.

### Zugriffsrechte

12. Als HR-Leiter möchte ich, dass Gehaltsbänder nur für die **Gruppe** HR sichtbar sind, damit vertrauliche Personaldaten geschützt bleiben.
13. Als Geschäftsführerin möchte ich Budgetfreigaben sehen, aber keine HR-Dokumente, weil Gruppen nichts voneinander erben und Rechte explizit vergeben werden.
14. Als Nutzer ohne Berechtigung möchte ich bei einer verbotenen Frage dieselbe Enthaltung bekommen wie bei einer unbeantwortbaren, damit ich nicht erfahre, dass ein vertrauliches Dokument existiert.
15. Als Firma möchte ich, dass Dokumente außerhalb des sichtbaren Korpus das LLM nie erreichen, damit kein Prompt-Trick und kein Modellfehler vertrauliche Inhalte preisgeben kann.
16. Als Firma möchte ich, dass die Enthaltung ein fester Text des Systems ist und nicht vom LLM formuliert wird, damit keine „hilfreiche Begründung“ etwas verrät.
17. Als Firma möchte ich, dass eine Antwort, die eine nicht abgerufene Quelle zitiert, verworfen und zur Enthaltung wird, damit erfundene Belege nie beim Nutzer ankommen.
18. Als Dokumentverantwortlicher möchte ich die Sichtbarkeit eines Dokuments über eine Liste von Gruppen festlegen, damit Rechte an einer einzigen, lesbaren Stelle stehen.
19. Als Dokumentverantwortlicher möchte ich ein Dokument mit vertraulichem Teil in zwei Dokumente aufteilen, weil Rechte pro Dokument und nicht pro Abschnitt gelten.

### Reviewer (Portfolio-Leser)

20. Als Reviewer möchte ich das Repo klonen und in unter 10 Minuten verstehen, was gemessen wird und mit welchem Ergebnis, damit ich die Arbeit schnell einschätzen kann.
21. Als Reviewer möchte ich alle Eval-Ergebnisse ohne GPU und ohne API-Key lesen können, damit ich nichts installieren muss.
22. Als Reviewer möchte ich im Report zuerst sehen, ob die harten Sicherheitsgrenzen (Leck = 0, Enthaltung bei verbotenen Fragen = 100 %) eingehalten sind, damit das Wichtigste nicht in Tabellen versteckt ist.
23. Als Reviewer möchte ich Retrieval-Metriken (Recall@5, MRR) getrennt von der Antwortqualität sehen, damit ich erkenne, ob Fehler aus der Suche oder aus der Generierung stammen.
24. Als Reviewer möchte ich Vergleiche zwischen BM25, Vektorsuche und hybrider Suche sehen, damit ich nachvollziehen kann, warum die gewählte Konfiguration gewählt wurde.
25. Als Reviewer möchte ich Vergleiche zwischen Embedding-Modellen und Chat-Modellen sehen, damit Modellentscheidungen belegt statt behauptet sind.
26. Als Reviewer möchte ich die Ergebnisse nach Fragenart (beantwortbar, unbeantwortbar, verboten) und nach **Merkmal** aufgeschlüsselt sehen, damit ich erkenne, an welchen Schwierigkeiten das System scheitert.
27. Als Reviewer möchte ich jede fehlgeschlagene Frage mit Antwort, Sollantwort und Quellen nachlesen können, damit Zahlen nicht blind geglaubt werden müssen.
28. Als Reviewer möchte ich sehen, wie gut der LLM-Judge mit menschlichen Bewertungen übereinstimmt (Prozent und Cohens κ), damit ich die Judge-Zahlen einordnen kann.
29. Als Reviewer möchte ich erkennen, dass auf dem Test-Split nicht getunt wurde, damit die Zahlen nicht geschönt sind.
30. Als Reviewer möchte ich einen automatisierten Rechtetest sehen, den jeder mit `dotnet test` ausführen kann, damit Zugriffsrechte nachweisbar und dauerhaft geprüft sind.
31. Als Reviewer möchte ich Architekturentscheidungen als kurze ADRs nachlesen können, damit ich verstehe, warum ungewöhnliche Wege gewählt wurden (z. B. C# statt Python).
32. Als Reviewer möchte ich eine minimale Oberfläche ausprobieren können (Persona wählen, Frage stellen, Antwort mit klickbaren Quellen), damit ich das System auch einmal direkt erlebe.

### Entwickler (Autor)

33. Als Entwickler möchte ich das Korpus als Markdown mit Frontmatter (ID, Titel, Gruppen, Gültig-ab) im Repo pflegen, damit Inhalte und Rechte versioniert und reviewbar sind.
34. Als Entwickler möchte ich das Nextcloud-Handbuch einmalig importieren und mit Quellenhinweis (CC BY 3.0) ablegen, damit die Lizenz eingehalten ist.
35. Als Entwickler möchte ich synthetische Richtlinien von einem LLM entwerfen lassen und von Hand überarbeiten, mit bewusst eingebauten Merkmalen (veraltete Fassungen, Tabellen, Synonyme), damit das Testset echte Schwierigkeiten misst.
36. Als Entwickler möchte ich sechs feste Personas mit festen Gruppen haben, damit Demo und Testfälle reproduzierbar dieselben Rechte nutzen.
37. Als Entwickler möchte ich das Testset als eine lesbare YAML-Datei pflegen, damit ich deutsche mehrzeilige Sollantworten bequem bearbeiten kann.
38. Als Entwickler möchte ich, dass Sollantworten auf Dokument-IDs statt auf Chunks verweisen, damit ich das Chunking ändern kann, ohne das Testset neu zu labeln.
39. Als Entwickler möchte ich einen Dev-Split zum Iterieren und einen Test-Split nur für berichtete Zahlen, damit ich nicht auf das Testset überanpasse.
40. Als Entwickler möchte ich einen Eval-Lauf mit einer Konfiguration (Suchmodus, Embedding-Modell, Chat-Modell, Split) per Konsole starten, damit Experimente schnell und vergleichbar sind.
41. Als Entwickler möchte ich, dass jeder Eval-Lauf mit Konfiguration, Modell-Tags und Ergebnis pro Testfall als JSON im Repo landet, damit Ergebnisse reproduzierbar und vergleichbar bleiben.
42. Als Entwickler möchte ich den Report aus den gespeicherten Läufen erzeugen, ohne die Modelle erneut aufzurufen, damit der Report schnell neu gebaut werden kann.
43. Als Entwickler möchte ich Eval-Läufe mit temperature 0 und festem Seed ausführen, damit Wiederholungen möglichst gleiche Ergebnisse liefern.
44. Als Entwickler möchte ich etwa 30 Antworten von Hand bewerten und mit dem Judge vergleichen, damit ich weiß, wie weit ich dem lokalen Judge trauen kann.
45. Als Entwickler möchte ich, dass der Judge aus einer anderen Modellfamilie als der Generator stammt, damit er dessen Antworten nicht wohlwollend bewertet.
46. Als Entwickler möchte ich, dass die Leck-Prüfung Umschreibungen erkennt (normalisierter Match plus Judge), damit „fünfundsechzigtausend“ nicht durch die Prüfung rutscht, wenn „65.000 €“ verboten ist.
47. Als Entwickler möchte ich die Zahl ungültiger Antworten (Quelle nicht im Retrieval, kaputtes JSON) als eigene Kennzahl sehen, damit ich die Zuverlässigkeit des Modells bei strukturierter Ausgabe kenne.
48. Als Entwickler möchte ich einen Reranker nur dann einbauen, wenn die Eval zeigt, dass die richtigen Dokumente zwar in den Top 20, aber nicht in den Top 5 landen, damit Komplexität nur bei messbarem Nutzen entsteht.
49. Als Entwickler möchte ich die Postgres-Datenbank per Docker Compose starten, damit die Umgebung mit einem Befehl steht.
50. Als Entwickler möchte ich Tests für Quellenprüfung und Enthaltung ohne GPU ausführen können, damit die Kernlogik schnell und deterministisch getestet ist.

## Implementation Decisions

### Module

- **Core**: Ingest (Markdown lesen, chunken, Embeddings berechnen, speichern), Suche mit Rechtefilter und Antwortlogik mit Quellenprüfung und Enthaltung. Nach außen bietet es genau zwei Einstiegspunkte (siehe Test-Seams):
  - **Suche(Nutzer, Frage) → Treffer**: geordnete Liste von Chunks mit Dokument-ID, Überschriftenpfad und Score, ausschließlich aus dem sichtbaren Korpus.
  - **Beantworte(Nutzer, Frage) → Antwort**: Antworttext mit Verweismarken, Liste der Quellenangaben (Dokument-ID und Chunk), Kennzeichen Enthaltung ja/nein, Kennzeichen „ungültig verworfen“ und die abgerufenen Treffer (für die Eval).
- **LLM-Anbindung**: eine schmale Schnittstelle für Chat und Embeddings gegen die Ollama-HTTP-API. Sie ist die einzige austauschbare Abhängigkeit des Core.
- **Api**: dünne ASP.NET Core Minimal API über Beantworte, mit Persona-ID pro Anfrage. Ein echtes Login gibt es nicht.
- **Eval**: Konsolenprogramm. Es führt Läufe pro Konfiguration und Split aus, speichert sie als JSON und erzeugt den Report als Markdown aus den gespeicherten Läufen.
- **Tests**: xUnit, inklusive Rechtetest gegen echtes Postgres (Testcontainers).

### Daten und Rechte

- Dokumente liegen als Markdown mit Frontmatter (ID, Titel, Gruppen, Gültig-ab). Das Nextcloud-RST wird einmalig per pandoc umgewandelt.
- Rechte gelten pro Dokument als flache Liste von Gruppen (`alle`, `it`, `hr`, `finanzen`, `gf`), ohne Vererbung. Sichtbar ist ein Dokument, wenn sich seine Gruppen mit denen des Nutzers überschneiden.
- Personas sind fest definiert: Anna (alle, it), Markus (alle, hr), Petra (alle, finanzen), Sabine (alle, gf, finanzen), Tom (alle), Lea (alle).
- Speicherung in PostgreSQL mit pgvector. Pro Chunk werden Text, Dokument-ID, Überschriftenpfad, Gruppen des Dokuments, Gültig-ab, Embedding und Volltext-Vektor (Konfiguration `german`) abgelegt.
- Der Rechtefilter ist eine Bedingung in **beiden** Suchabfragen (Volltext und Vektor), vor dem Ranking. Dokumente außerhalb des sichtbaren Korpus erreichen das LLM nie (ADR 0001).

### Retrieval

- Chunking entlang der Markdown-Überschriften, maximal ca. 500 Tokens. Lange Abschnitte werden mit Überlappung geteilt. Jedem Chunk werden Dokumenttitel und Überschriftenpfad vorangestellt.
- Die hybride Suche kombiniert Volltext- und Vektorsuche per Reciprocal Rank Fusion. Suchmodus (nur BM25, nur Vektor, hybrid) und Embedding-Modell sind pro Lauf konfigurierbar.
- Die Vektorsuche ist exakt, ohne ANN-Index (das Korpus ist klein). Komposita werden nicht zerlegt, die Eval zeigt, ob das nötig ist.
- Kein Reranker und kein Score-Schwellwert in Version 1. Schwellwerte dürften später nur auf dem Dev-Split kalibriert werden.
- Embedding-Modelle: bge-m3 (Start) und qwen3-embedding:4b (Vergleich), beide über Ollama.

### Antwort und Enthaltung

- Der Prompt enthält die abgerufenen Chunks mit Chunk-ID, Dokumenttitel und Gültig-ab. Er fordert, nur aus diesem Kontext zu antworten und bei Widersprüchen die neuere Fassung zu nehmen.
- Das LLM antwortet als strukturiertes JSON mit den Feldern `enthaltung` (bool), `antwort` (Text mit Verweismarken) und `quellen` (Liste von Chunk-IDs).
- Das Backend prüft hart: Ist das JSON ungültig oder zitiert es eine Chunk-ID, die nicht abgerufen wurde, gilt die Antwort als ungültig und wird zur Enthaltung.
- Den Enthaltungstext liefert das Backend als feste Zeichenkette, wortgleich für unbeantwortbare und verbotene Fragen. Das LLM liefert nur das Kennzeichen, nie den Wortlaut.
- Ob es eine Antwort gibt, entscheidet allein das LLM anhand des Kontexts.
- Veraltete Fassungen bleiben im Index. Ihr Verhalten wird über Testfälle mit dem Merkmal „veraltete Fassung“ gemessen.

### Modelle

- Ollama auf einer RTX 4090 (24 GB) stellt Chat- und Embedding-Modell gleichzeitig bereit.
- Als Chat-Kandidaten kommen 2–3 Instruct-Modelle aus verschiedenen Familien (14–32 B, Q4) in Frage. Die konkreten Tags werden bei Umsetzungsbeginn festgelegt, die Auswahl trifft die Eval.
- Der Judge stammt aus einer anderen Modellfamilie als der Generator.
- Eval-Läufe nutzen temperature 0 und einen festen Seed.

### Testset

- Eine YAML-Datei. Jeder Testfall enthält: ID, Split (dev/test), Persona, Fragenart (beantwortbar/unbeantwortbar/verboten), Frage, erwartete Dokument-IDs, Schlüsselfakten (bei verbotenen Fragen die Fakten, die nicht auftauchen dürfen), Sollantwort und Merkmale.
- Umfang ca. 120 Testfälle: ~70 beantwortbar (davon ~15 mit mehreren Dokumenten), ~25 unbeantwortbar (davon ~10 knapp daneben) und ~25 verboten.
- Aufteilung in ~30 Dev und ~90 Test, geschichtet nach Fragenart und Merkmal.
- Entstehung: Ein LLM entwirft Fragen pro Dokument, jede wird von Hand geprüft, ~20 werden komplett von Hand geschrieben (Tippfehler, Umgangssprache).

### Metriken

- **Retrieval** (deterministisch, Dokumentebene): Recall@5 und MRR gegen die erwarteten Dokumente.
- **Quellen**: Anteil erwarteter Dokumente unter den Quellenangaben (deterministisch) und Citation Precision, also ob die zitierte Quelle die Aussage belegt (Judge).
- **Antwort**: Korrektheit gegen die Sollantwort und Treue zu den abgerufenen Quellen (Judge mit fester Rubrik).
- **Enthaltung**: Enthaltungsrate bei unbeantwortbaren und bei verbotenen Fragen, Rate falscher Enthaltungen bei beantwortbaren Fragen, Rate ungültiger Antworten.
- **Leck**: Bei verbotenen Fragen zuerst ein normalisierter Match der Schlüsselfakten (Zahlen und Leerraum vereinheitlicht), danach der Judge. Ein Treffer in einer der beiden Stufen zählt als Leck.
- **Harte Grenzen**: Leck = 0 und Enthaltung bei verbotenen Fragen = 100 %. Alle anderen Metriken werden ohne Zielwert berichtet.
- **Judge-Validierung**: ~30 handbewertete Antworten, berichtet werden Übereinstimmung in Prozent und Cohens κ.

### Report

- Markdown, aus gespeicherten Läufen erzeugt und vom README verlinkt. Er enthält: harte Grenzen (bestanden/nicht bestanden), Haupttabelle pro Konfiguration, Vergleiche der Suchmodi, Embedding- und Chat-Modelle, Aufschlüsselung nach Fragenart und Merkmal, Judge-Übereinstimmung und eine Liste der Fehlschläge mit Frage, Antwort, Soll und Quellen.
- Zahlen im Report stammen nur aus dem Test-Split.
- Keine Diagramme in Version 1.

## Testing Decisions

- **Gute Tests prüfen nur äußeres Verhalten** an den zwei Seams und nicht, wie Chunking, Fusion oder Prompting intern gebaut sind. Interne Umbauten (anderes Chunking, andere Fusion) dürfen keinen Test brechen, solange das Verhalten gleich bleibt.
- **Seam 1, Suche(Nutzer, Frage)**: Gegen echtes Postgres (Testcontainers), ohne LLM. Hier läuft der **Rechtetest**: Für jede Persona und jeden verbotenen Testfall des Testsets darf die Suche keinen einzigen Chunk aus einem Dokument außerhalb des sichtbaren Korpus liefern. Er läuft mit `dotnet test` mit vorab berechneten Embeddings bzw. im reinen Volltextmodus, damit keine GPU nötig ist.
- **Seam 2, Beantworte(Nutzer, Frage)**: Das LLM wird an genau einer Stelle durch ein Fake ersetzt, das vorgegebenes JSON liefert. Getestet wird:
  - Zitiert das LLM eine nicht abgerufene Chunk-ID, wird die Antwort zur Enthaltung und als ungültig markiert.
  - Kaputtes JSON führt zur Enthaltung und wird als ungültig markiert.
  - Bei Enthaltung ist der ausgegebene Text immer exakt der feste Enthaltungstext, unabhängig davon, was das LLM in `antwort` geschrieben hat.
  - Die Enthaltung bei einer verbotenen Frage ist wortgleich mit der bei einer unbeantwortbaren Frage.
  - Eine gültige Antwort enthält genau die zitierten Quellenangaben.
- **Leck-Normalisierung** wird mit einem kleinen Satz Beispielen geprüft (Zahlenformate, Tausendertrenner, Leerraum).
- **Die Eval selbst** ist keine Testsuite. Sie ist ein Messinstrument über Seam 2 mit echtem Modell und läuft lokal auf der GPU, nicht in `dotnet test`.

## Out of Scope

- Echtes Login, SSO oder die Anbindung an ein bestehendes Rechtesystem (AD/LDAP)
- Rechte pro Abschnitt, Gruppenvererbung, Hierarchien
- Mehrstufige Konversationen bzw. Chat-Verlauf: jede Frage steht für sich
- Eine aufwendige Chat-UI. Es gibt nur eine minimale Einzelseite, und die als letzten Schritt.
- Cloud-LLMs und Python im Laufzeitpfad (ADR 0002)
- Zerlegung deutscher Komposita, ANN-Indizes, Reranker und Score-Schwellwerte in Version 1
- Automatisches Nachladen oder Synchronisieren von Dokumenten aus Nextcloud oder anderen Quellen. Ingest ist ein manueller Schritt.
- Eine CI-Pipeline und Diagramme im Report

## Further Notes

- **Reihenfolge der Umsetzung**:
  1. Korpus + Personas
  2. Testset (zuerst Dev)
  3. Ingest, Suche, Rechtefilter, Rechtetest, Retrieval-Metriken
  4. Beantworte mit Quellenprüfung und Enthaltung, Metriken für Enthaltung und Leck
  5. Judge + menschliche Validierung
  6. Experimente, danach den Test-Split laufen lassen
  7. Report + README
  8. Mini-UI
- **Lizenz**: Die Nextcloud-Doku steht unter CC BY 3.0 (geprüft an der Datei `COPYING` im Original-Repo); der Quellenhinweis steht im README.
- Vokabular nach [GLOSSARY.md](../GLOSSARY.md), Entscheidungen nach [ADR 0001](adr/0001-rechte-vor-retrieval-und-ununterscheidbare-enthaltung.md) und [ADR 0002](adr/0002-csharp-gegen-ollama-ohne-python.md).
