# 06: Nextcloud-Handbuch importieren

**What to build:** Das echte deutsche Nextcloud-Benutzerhandbuch liegt einmalig importiert als Markdown mit Frontmatter im Korpus (IT-Support, sichtbar für `alle`), lizenzkonform mit Quellenhinweis. Fragen zu Dateien teilen, Synchronisation und Zwei-Faktor-Anmeldung finden passende Treffer.

**Blocked by:** 01 (Durchstich: Suche mit Rechtefilter, BM25, Rechtetest in CI)

**Status:** done

- [x] Die Datei `COPYING` im Original-Repo ist geprüft und die Lizenz (erwartet: CC BY 3.0) bestätigt
- [x] RST ist per pandoc in Markdown umgewandelt, jedes Dokument hat gültiges Frontmatter
- [x] Quellenhinweis liegt beim Korpus (und wird später ins README übernommen)
- [x] Ingest läuft fehlerfrei über das Handbuch; Stichproben-Suchen liefern passende Dokumente

**Notiz:**
- **Werkzeug:** Der Import läuft über ein Skript im Ordner `tools/`, nur mit git und Docker. Abweichend von der Spec wandelt er nicht per pandoc um, sondern mit dem Sphinx-Builder `sphinx-markdown-builder`. Die deutsche Fassung entsteht erst beim Sphinx-Build aus RST und Übersetzungsdateien. Der direkte Weg nach Markdown spart den HTML-Umweg samt Navigation.
- **Version und Lizenz:** Zweig `stable35` (Nextcloud 35). `COPYING` ist CC BY 3.0 Unported. Drei Talk-Seiten tragen eine eigene Angabe CC BY 4.0. Der Quellenhinweis liegt beim Korpus.
- **Inhalt:** 84 Dokumente, 630 Chunks. Die deutsche Übersetzung ist im Original unvollständig, einzelne Absätze sind englisch.
