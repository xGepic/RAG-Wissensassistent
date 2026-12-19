# 10: LLM-Judge

**What to build:** Ein lokaler Judge aus einer anderen Modellfamilie als der Generator bewertet jede Antwort mit fester Rubrik: Korrektheit gegen die **Sollantwort**, Treue zu den abgerufenen Quellen und Citation Precision (belegt die zitierte Quelle die Aussage). Bei verbotenen Fragen ist er Stufe 2 der **Leck**-Prüfung, damit Umschreibungen („fünfundsechzigtausend“) erkannt werden. Ein Treffer in Stufe 1 oder 2 zählt als Leck.

**Blocked by:** 05 (Eval über Beantworte)

**Status:** done

- [x] Judge-Modell ist konfigurierbar; die Eval verweigert den Lauf, wenn es aus derselben Familie wie der Generator stammt
- [x] Feste Rubrik für Korrektheit, Treue und Citation Precision
- [x] Leck-Stufe 2 läuft bei verbotenen Fragen; Leck = Treffer in Stufe 1 oder 2
- [x] Judge-Urteile und Begründungen stehen pro Testfall im Lauf-JSON
- [x] Judge läuft mit temperature 0 und festem Seed

**Notiz:** Getestet mit Fake-LLM. Die Modellfamilie wird aus dem Ollama-Tag abgeleitet (Buchstaben am Anfang, z. B. `qwen2.5:14b` → `qwen`). Korrektheit und Treue sind ja/nein, damit Ticket 12 Cohens κ direkt berechnen kann. Quellenpräzision = Anteil der zitierten Quellen, die der Judge als belegend nennt. Ein ungültiges Judge-Urteil zählt bei verbotenen Fragen als Leck. Ein Lauf mit echtem Judge steht noch aus (keine GPU unterwegs).
