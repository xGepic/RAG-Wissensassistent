# 08: Testset Dev-Split (~30 Testfälle)

**What to build:** Ca. 30 Dev-**Testfälle** über das vollständige Korpus, geschichtet nach Fragenart und **Merkmal**. Ein LLM entwirft Fragen pro Dokument, jede wird von Hand geprüft. Ein Teil ist komplett von Hand geschrieben (Tippfehler, Umgangssprache). Auf diesem Split wird iteriert.

**Blocked by:** 02 (Testset-Format und Eval-Konsole), 06 (Nextcloud-Handbuch importieren), 07 (Synthetische Richtlinien)

**Status:** ready-for-agent

- [ ] ~30 Dev-Testfälle, alle drei Fragenarten vertreten, verbotene und unbeantwortbare getrennt gelabelt
- [ ] Jedes Merkmal kommt mindestens einmal vor, inkl. Fälle mit mehreren Dokumenten und „knapp daneben“
- [ ] Verbotene Testfälle nennen die Schlüsselfakten, die nicht auftauchen dürfen
- [ ] Jeder Testfall ist von Hand geprüft
- [ ] Ein Eval-Lauf auf dem Dev-Split läuft durch
