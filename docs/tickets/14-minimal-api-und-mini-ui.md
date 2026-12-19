# 14: Minimal API und Mini-UI

**What to build:** Eine dünne ASP.NET Core Minimal API über `Beantworte` nimmt pro Anfrage eine Persona-ID entgegen (kein echtes Login). Eine minimale Einzelseite lässt einen Reviewer eine Persona wählen, eine **Frage** stellen und die Antwort mit klickbaren **Quellenangaben** sehen, die zum jeweiligen Dokumentabschnitt führen.

**Blocked by:** 04 (Beantworte mit Quellenprüfung und Enthaltung)

**Status:** ready-for-agent

- [ ] API-Endpunkt nimmt Persona-ID und Frage, unbekannte Persona-ID wird abgelehnt
- [ ] Die Seite zeigt Persona-Auswahl (die sechs Personas), Eingabefeld und Antwort
- [ ] Quellenangaben sind klickbar und zeigen das Dokument bzw. den Abschnitt
- [ ] Eine Enthaltung erscheint als fester Text, ohne Hinweis auf vorhandene Dokumente
- [ ] Ein Test prüft, dass die API für Tom keine HR-Inhalte liefert
