# 10: LLM-Judge

**What to build:** Ein lokaler Judge aus einer anderen Modellfamilie als der Generator bewertet jede Antwort mit fester Rubrik: Korrektheit gegen die **Sollantwort**, Treue zu den abgerufenen Quellen und Citation Precision (belegt die zitierte Quelle die Aussage). Bei verbotenen Fragen ist er Stufe 2 der **Leck**-Prüfung, damit Umschreibungen („fünfundsechzigtausend“) erkannt werden. Ein Treffer in Stufe 1 oder 2 zählt als Leck.

**Blocked by:** 05 (Eval über Beantworte)

**Status:** ready-for-agent

- [ ] Judge-Modell ist konfigurierbar; die Eval verweigert den Lauf, wenn es aus derselben Familie wie der Generator stammt
- [ ] Feste Rubrik für Korrektheit, Treue und Citation Precision
- [ ] Leck-Stufe 2 läuft bei verbotenen Fragen; Leck = Treffer in Stufe 1 oder 2
- [ ] Judge-Urteile und Begründungen stehen pro Testfall im Lauf-JSON
- [ ] Judge läuft mit temperature 0 und festem Seed
