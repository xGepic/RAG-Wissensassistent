# 09: Testset Test-Split (~90 Testfälle)

**What to build:** Das **Testset** ist vollständig mit ca. 120 Testfällen: ~70 beantwortbar (davon ~15 mit mehreren Dokumenten), ~25 unbeantwortbar (davon ~10 knapp daneben), ~25 verboten. ~90 davon bilden den Test-Split, geschichtet nach Fragenart und Merkmal. Auf dem Test-Split wird nicht getunt.

**Blocked by:** 08 (Testset Dev-Split)

**Status:** teilweise (Entwurf fertig, Prüfung durch den Autor und handgeschriebene Fälle stehen aus)

- [x] ~90 Test-Testfälle, Gesamtverteilung entspricht der Spec
- [x] Schichtung nach Fragenart und Merkmal ist nachprüfbar (z. B. Zählung pro Split)
- [ ] ~20 Testfälle insgesamt komplett von Hand geschrieben (Tippfehler, Umgangssprache)
- [ ] Jeder Testfall ist von Hand geprüft
- [x] Der Rechtetest in CI deckt alle verbotenen Testfälle beider Splits ab

**Notiz:** 88 Test-Fälle, entworfen von Claude, mit denselben automatischen Prüfungen wie in Ticket 08. Für die unbeantwortbaren Fälle wurde zusätzlich im Korpus gesucht, ob das Thema vorkommt. Zählung:

| Split | gesamt | beantwortbar | unbeantwortbar | verboten | mehrere Dokumente | knapp daneben | Tabelle | Synonym | veraltete Fassung | nur Festangestellte |
|---|---|---|---|---|---|---|---|---|---|---|
| dev | 32 | 17 | 7 | 8 | 5 | 3 | 8 | 6 | 3 | 3 |
| test | 88 | 53 | 18 | 17 | 10 | 8 | 10 | 11 | 5 | 5 |
| **gesamt** | **120** | **70** | **25** | **25** | **15** | **11** | 18 | 17 | 8 | 8 |

Keine Frage kommt in beiden Splits vor. Offen sind die ~20 handgeschriebenen Fälle des Autors (Tippfehler, Umgangssprache) und seine Prüfung jedes Falls.
