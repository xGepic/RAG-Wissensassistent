# 09: Testset Test-Split (~90 Testfälle)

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

Keine Frage kommt in beiden Splits vor. Offen sind die ~20 handgeschriebenen Fälle des Autors (Tippfehler, Umgangssprache) und seine Prüfung jedes Falls.

**Abschluss 2026-12-19:** Der Autor hat alle Fälle geprüft und 20 Fragen selbst geschrieben (Merkmal `handgeschrieben`: dev-033 bis dev-037, test-089 bis test-101 sowie test-006 und test-015, deren Frage durch seine fast gleiche ersetzt wurde). Persona, Fragenart, Dokumente und Sollantwort hat Claude zugeordnet. Von 20 Prüfnotizen wurden 17 umgesetzt; drei nicht, weil der Korpus die beanstandete Aussage belegt (test-041, test-042) bzw. der Vertrieb laut Tabelle keinen Monitor bekommt (test-058).

Neue Zählung (ersetzt die Tabelle oben):

| Split | gesamt | beantwortbar | unbeantwortbar | verboten | mehrere Dokumente | knapp daneben | handgeschrieben |
|---|---|---|---|---|---|---|---|
| dev | 37 | 20 | 9 | 8 | 6 | 4 | 5 |
| test | 101 | 57 | 27 | 17 | 10 | 14 | 15 |
| **gesamt** | **138** | **77** | **36** | **25** | **16** | **18** | **20** |

Durch die handgeschriebenen Fragen liegt die Zahl der unbeantwortbaren Fälle über den ~25 der Spec: Viele echte Fragen zielen auf Themen, die der Korpus nicht regelt.
