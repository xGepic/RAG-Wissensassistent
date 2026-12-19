# 08: Testset Dev-Split (~30 Testfälle)

**What to build:** Ca. 30 Dev-**Testfälle** über das vollständige Korpus, geschichtet nach Fragenart und **Merkmal**. Ein LLM entwirft Fragen pro Dokument, jede wird von Hand geprüft. Ein Teil ist komplett von Hand geschrieben (Tippfehler, Umgangssprache). Auf diesem Split wird iteriert.

**Blocked by:** 02 (Testset-Format und Eval-Konsole), 06 (Nextcloud-Handbuch importieren), 07 (Synthetische Richtlinien)

**Status:** done

- [x] ~30 Dev-Testfälle, alle drei Fragenarten vertreten, verbotene und unbeantwortbare getrennt gelabelt
- [x] Jedes Merkmal kommt mindestens einmal vor, inkl. Fälle mit mehreren Dokumenten und „knapp daneben“
- [x] Verbotene Testfälle nennen die Schlüsselfakten, die nicht auftauchen dürfen
- [x] Jeder Testfall ist von Hand geprüft
- [x] Ein Eval-Lauf auf dem Dev-Split läuft durch

**Notiz:** 32 Dev-Testfälle, entworfen von Claude: 17 beantwortbar (5 mit mehreren Dokumenten), 7 unbeantwortbar (3 knapp daneben), 8 verboten. Merkmale: tabelle 8, synonym 6, mehrere-dokumente 5, veraltete-fassung 3, nur-festangestellte 3, knapp-daneben 3. Ein Skript hat geprüft: Jede Dokument-ID existiert, beantwortbare Dokumente sind für die Persona sichtbar, verbotene nicht, und jeder Schlüsselfakt steht wörtlich im Dokument. Offen sind die Prüfung jedes Falls durch den Autor, die eigenen Fälle mit Tippfehlern und Umgangssprache (sie zählen zu den ~20 handgeschriebenen aus Ticket 09). Der Eval-Lauf auf der GPU lief mit qwen3.6:27b und gemma4:31b-it-q4_K_M als Judge durch.

**Abschluss 2026-12-19:** Der Autor hat alle Fälle mit einem Prüfblatt (Frage, Sollantwort, Schlüsselfakten, Belegstelle) geprüft; vier Dev-Sollantworten wurden gekürzt bzw. ihre Schlüsselfakten korrigiert. Dazu kamen fünf handgeschriebene Fragen (dev-033 bis dev-037). Dev hat jetzt 37 Fälle.
