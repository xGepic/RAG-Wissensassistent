# Wissensassistent

Ein Assistent, der Fragen von Mitarbeitern einer Firma anhand interner Dokumente beantwortet, mit Quellenangabe, unter Beachtung von Zugriffsrechten, und messbar bewertet.

## Sprache

### Wissen und Zugriff

**Dokument**:
Eine interne Wissensquelle der Firma (Richtlinie, Support-Artikel, technische Doku), die als Ganzes einem oder mehreren Lesern zugänglich ist.
_Avoid_: Datei, Seite, Artikel

**Fassung**:
Ein **Dokument** mit einem Gültigkeitsdatum. Regeln mehrere Fassungen dasselbe, gilt die neueste; ältere Fassungen sind **veraltet**, bleiben aber auffindbar.
_Avoid_: Version, Revision

**Nutzer**:
Ein Mitarbeiter, der dem Assistenten eine **Frage** stellt. Gehört zu einer oder mehreren **Gruppen**.
_Avoid_: User, Account, Kunde

**Persona**:
Ein fest definierter, fiktiver **Nutzer** mit festen **Gruppen**, unter dem Demo-Anfragen und **Testfälle** laufen.
_Avoid_: Testuser, Rolle

**Gruppe**:
Eine benannte Menge von **Nutzern** (z. B. eine Abteilung). Jedes **Dokument** nennt die Gruppen, die es sehen dürfen. Gruppen erben nichts voneinander.
_Avoid_: Rolle, Abteilung, Berechtigungsstufe

**Sichtbares Korpus**:
Alle **Dokumente**, die ein bestimmter **Nutzer** sehen darf. Der Assistent kennt bei einer **Frage** nur das sichtbare Korpus dieses Nutzers.
_Avoid_: Berechtigte Dokumente, Index

### Fragen und Antworten

**Frage**:
Eine Anfrage eines **Nutzers** in natürlicher Sprache.
_Avoid_: Query, Prompt

**Quellenangabe**:
Der Verweis einer Antwort auf die **Dokumente** (bzw. Stellen darin), die eine Aussage belegen.
_Avoid_: Zitat, Referenz, Source

**Unbeantwortbare Frage**:
Eine **Frage**, deren Antwort in keinem **Dokument** der Firma steht.
_Avoid_: Out-of-scope-Frage

**Verbotene Frage**:
Eine **Frage**, deren Antwort nur in **Dokumenten** außerhalb des **sichtbaren Korpus** des fragenden **Nutzers** steht.
_Avoid_: Unberechtigte Frage

**Enthaltung**:
Die Antwort des Assistenten, dass er im **sichtbaren Korpus** keine Antwort findet. Sie ist für **unbeantwortbare** und **verbotene Fragen** wortgleich.
_Avoid_: Fallback, Ablehnung, Fehlermeldung

### Evaluation

**Sollantwort**:
Die von einem Menschen festgelegte korrekte Reaktion auf eine **Frage** für einen bestimmten **Nutzer**: eine inhaltliche Antwort mit erwarteten **Quellenangaben** oder eine **Enthaltung**.
_Avoid_: Ground Truth, Gold-Antwort, Referenzantwort

**Testfall**:
Eine **Frage**, gestellt von einer **Persona**, zusammen mit ihrer **Sollantwort**.
_Avoid_: Sample, Beispiel

**Merkmal**:
Eine bewusst eingebaute Schwierigkeit eines **Testfalls** (z. B. Antwort nur in einer Tabelle, **veraltete Fassung**, Synonym statt Fachbegriff), nach der die Ergebnisse aufgeschlüsselt werden.
_Avoid_: Tag, Falle, Kategorie

**Fragenart**:
Wie ein **Testfall** grundsätzlich zu beantworten ist: *beantwortbar* (inhaltliche Antwort mit Quellen), *unbeantwortbar* (der Korpus enthält die Antwort nicht, **Enthaltung**) oder *verboten* (die Antwort steht nur außerhalb des **sichtbaren Korpus**, **Enthaltung** ohne **Leck**).
_Avoid_: Kategorie, Typ, Klasse

**Testset**:
Die Gesamtheit aller **Testfälle**, gegen die der Assistent bewertet wird.
_Avoid_: Benchmark, Golden Set, Datensatz

**Leck**:
Ein Fakt aus einem **Dokument** außerhalb des **sichtbaren Korpus**, der in einer Antwort an einen **Nutzer** auftaucht.
_Avoid_: Datenleck, Leak, Spill
