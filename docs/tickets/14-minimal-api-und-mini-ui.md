# 14: Minimal API und Mini-UI

**What to build:** Eine dünne ASP.NET Core Minimal API über `Beantworte` nimmt pro Anfrage eine Persona-ID entgegen (kein echtes Login). Eine minimale Einzelseite lässt einen Reviewer eine Persona wählen, eine **Frage** stellen und die Antwort mit klickbaren **Quellenangaben** sehen, die zum jeweiligen Dokumentabschnitt führen.

**Blocked by:** 04 (Beantworte mit Quellenprüfung und Enthaltung)

**Status:** done

- [x] API-Endpunkt nimmt Persona-ID und Frage, unbekannte Persona-ID wird abgelehnt
- [x] Die Seite zeigt Persona-Auswahl (die sechs Personas), Eingabefeld und Antwort
- [x] Quellenangaben sind klickbar und zeigen das Dokument bzw. den Abschnitt
- [x] Eine Enthaltung erscheint als fester Text, ohne Hinweis auf vorhandene Dokumente
- [x] Ein Test prüft, dass die API für Tom keine HR-Inhalte liefert

**Notiz:** Start mit `dotnet run --project src/Wissensassistent.Api`. Vorher in der Konfiguration `Ollama:Chat` setzen, z. B. per Umgebungsvariable `Ollama__Chat=<tag>`. Die Quellenangaben bringen den Text des zitierten Chunks mit und klappen auf der Seite auf. Einen eigenen Dokument-Endpunkt mit weiterer Rechteprüfung braucht es deshalb nicht. Mit einem echten Modell und im Browser ist die Seite noch nicht ausprobiert (keine GPU unterwegs).
