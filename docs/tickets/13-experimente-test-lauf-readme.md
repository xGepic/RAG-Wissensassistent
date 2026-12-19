# 13: Experimente, finaler Lauf auf dem Test-Split, README (GPU und Mensch nötig)

**What to build:** Die konkreten Chat-Modell-Tags (2–3 Instruct-Modelle aus verschiedenen Familien, 14–32 B, Q4) sind festgelegt, und es ist geprüft, dass Chat- und Embedding-Modell gleichzeitig in 24 GB passen. Auf dem Dev-Split werden Suchmodi, Embedding- und Chat-Modelle verglichen und die Konfiguration gewählt. Danach laufen die Vergleichskonfigurationen einmal auf dem Test-Split. Das README erklärt in unter 10 Minuten, was gemessen wird und mit welchem Ergebnis, verlinkt Report und ADRs und enthält den Lizenzhinweis zur Nextcloud-Doku.

**Blocked by:** 03 (Vektor- und Hybridsuche), 09 (Testset Test-Split), 12 (Judge-Validierung)

**Status:** teilweise (README-Gerüst steht, Läufe brauchen die GPU)

- [ ] Chat-Modell-Tags und Judge-Modell festgelegt und im Repo dokumentiert
- [ ] Speicherbedarf (Chat + Embedding gleichzeitig) geprüft und notiert
- [ ] Alle Experimente der Spec laufen auf Dev; die gewählte Konfiguration ist begründet
- [ ] Erst danach Läufe auf dem Test-Split; nachvollziehbar, dass auf Test nicht getunt wurde
- [ ] Alle Lauf-JSONs liegen im Repo, der Report ist daraus neu erzeugt
- [ ] Notiert, ob die Eval einen Reranker rechtfertigt (richtige Dokumente in Top 20, aber nicht in Top 5)
- [ ] README verlinkt Report und ADRs, enthält den CC-BY-3.0-Quellenhinweis und den Start per Docker Compose

**Notiz:** Das README-Gerüst steht: Zweck, Messgrößen, Architektur mit ADR-Links, Schnellstart, Aufbau, Lizenzhinweis. Noch offen: Ergebnistabelle und Modellwahl nach den Läufen.
