# 09: Testset Test-Split (~90 Testfälle)

**What to build:** Das **Testset** ist vollständig mit ca. 120 Testfällen: ~70 beantwortbar (davon ~15 mit mehreren Dokumenten), ~25 unbeantwortbar (davon ~10 knapp daneben), ~25 verboten. ~90 davon bilden den Test-Split, geschichtet nach Fragenart und Merkmal. Auf dem Test-Split wird nicht getunt.

**Blocked by:** 08 (Testset Dev-Split)

**Status:** ready-for-agent

- [ ] ~90 Test-Testfälle, Gesamtverteilung entspricht der Spec
- [ ] Schichtung nach Fragenart und Merkmal ist nachprüfbar (z. B. Zählung pro Split)
- [ ] ~20 Testfälle insgesamt komplett von Hand geschrieben (Tippfehler, Umgangssprache)
- [ ] Jeder Testfall ist von Hand geprüft
- [ ] Der Rechtetest in CI deckt alle verbotenen Testfälle beider Splits ab
