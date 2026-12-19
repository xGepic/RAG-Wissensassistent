# 06: Nextcloud-Handbuch importieren

**What to build:** Das echte deutsche Nextcloud-Benutzerhandbuch liegt einmalig importiert als Markdown mit Frontmatter im Korpus (IT-Support, sichtbar für `alle`), lizenzkonform mit Quellenhinweis. Fragen zu Dateien teilen, Synchronisation und Zwei-Faktor-Anmeldung finden passende Treffer.

**Blocked by:** 01 (Durchstich: Suche mit Rechtefilter, BM25, Rechtetest in CI)

**Status:** ready-for-agent

- [ ] Die Datei `COPYING` im Original-Repo ist geprüft und die Lizenz (erwartet: CC BY 3.0) bestätigt
- [ ] RST ist per pandoc in Markdown umgewandelt, jedes Dokument hat gültiges Frontmatter
- [ ] Quellenhinweis liegt beim Korpus (und wird später ins README übernommen)
- [ ] Ingest läuft fehlerfrei über das Handbuch; Stichproben-Suchen liefern passende Dokumente
