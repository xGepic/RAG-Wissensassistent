# 13: Experimente, finaler Lauf auf dem Test-Split, README (GPU und Mensch nötig)

**What to build:** Die konkreten Chat-Modell-Tags (2–3 Instruct-Modelle aus verschiedenen Familien, 14–32 B, Q4) sind festgelegt, und es ist geprüft, dass Chat- und Embedding-Modell gleichzeitig in 24 GB passen. Auf dem Dev-Split werden Suchmodi, Embedding- und Chat-Modelle verglichen und die Konfiguration gewählt. Danach laufen die Vergleichskonfigurationen einmal auf dem Test-Split. Das README erklärt in unter 10 Minuten, was gemessen wird und mit welchem Ergebnis, verlinkt Report und ADRs und enthält den Lizenzhinweis zur Nextcloud-Doku.

**Blocked by:** 03 (Vektor- und Hybridsuche), 09 (Testset Test-Split), 12 (Judge-Validierung)

**Status:** fertig bis auf die Judge-Übereinstimmung im Report, die nach der Handbewertung (Ticket 12) neu erzeugt wird

- [x] Chat-Modell-Tags und Judge-Modell festgelegt und im Repo dokumentiert
- [x] Speicherbedarf (Chat + Embedding gleichzeitig) geprüft und notiert
- [x] Alle Experimente der Spec laufen auf Dev; die gewählte Konfiguration ist begründet
- [x] Erst danach Läufe auf dem Test-Split; nachvollziehbar, dass auf Test nicht getunt wurde
- [x] Alle Lauf-JSONs liegen im Repo, der Report ist daraus neu erzeugt
- [x] Notiert, ob die Eval einen Reranker rechtfertigt (richtige Dokumente in Top 20, aber nicht in Top 5)
- [x] README verlinkt Report und ADRs, enthält den CC-BY-3.0-Quellenhinweis und den Start per Docker Compose

**Notiz:** Das README-Gerüst steht: Zweck, Messgrößen, Architektur mit ADR-Links, Schnellstart, Aufbau, Lizenzhinweis. Noch offen: Ergebnistabelle und Modellwahl nach den Läufen.

**Modelle (Ollama-Tags):**
- Chat: `qwen3.6:27b` (17 GB) und `mistral-small3.2:24b` (15 GB, Q4_K_M)
- Judge: `gemma4:31b-it-q4_K_M` (20 GB), eigene Familie, damit er keine Antworten der eigenen Familie bewertet
- Embedding: `bge-m3` (1,2 GB) und `qwen3-embedding:4b` (2,5 GB)
- Alle Chat-Aufrufe mit temperature 0, Seed 42, `num_ctx` 8192 und `think: false`. Ohne diese Grenzen lag der Judge nicht ganz auf der GPU und ein Aufruf überschritt 10 Minuten.

**Speicher (RTX 4090, 24 GB), gemessen mit `ollama ps` und `nvidia-smi`:**
- qwen3.6:27b + bge-m3: 16 GB + 0,7 GB, zusammen 19,8 GB belegt, beide 100 % GPU. Passt.
- qwen3.6:27b + qwen3-embedding:4b: Das Embedding-Modell reserviert ohne Grenze 32K Kontext und belegt 7,8 GB; zusammen 23,9 GB. Mit dem Judge muss Ollama ständig umladen, der Dev-Lauf dauerte 30 statt 7 Minuten. Die Messwerte ändert das nicht.
- Judge und Chat-Modell passen nicht gleichzeitig; Ollama lädt pro Testfall um (rund 30 s pro Wechsel).

**Dev-Experimente** (32 Fälle, Judge gemma4:31b-it-q4_K_M):

| Suchmodus | Embedding | Chat | Recall@5 | Recall@20 | MRR | Korrektheit | Treue | falsche Enthaltung | Lecks |
|---|---|---|---|---|---|---|---|---|---|
| **vektor** | **bge-m3** | **qwen3.6:27b** | **0,94** | 0,94 | **0,91** | **0,94** | 1,00 | 0,06 | 0 |
| bm25 | – | qwen3.6:27b | 0,74 | 0,79 | 0,61 | 0,65 | 1,00 | 0,29 | 0 |
| hybrid | bge-m3 | qwen3.6:27b | 0,82 | 0,94 | 0,85 | 0,82 | 1,00 | 0,12 | 0 |
| vektor | qwen3-embedding:4b | qwen3.6:27b | 0,94 | 1,00 | 0,89 | 0,94 | 1,00 | 0,06 | 0 |
| vektor | bge-m3 | mistral-small3.2:24b | 0,94 | 0,94 | 0,91 | 0,88 | 1,00 | 0,06 | 0 |

Alle Konfigurationen: Enthaltung bei verbotenen und unbeantwortbaren Fragen 100 %, keine Lecks.

**Gewählt: vektor + bge-m3 + qwen3.6:27b.** Begründung:
- Vektorsuche schlägt BM25 und hybrid deutlich. BM25 findet bei Synonymen („Firmennetz“ für VPN, „Spesen“ für Verpflegungspauschale) und bei der englischen Stelle zu gelöschten Dateien das richtige Dokument nicht einmal in den Top 20; in hybrid drückt die Fusion diese Fälle aus den Top 5.
- bge-m3 und qwen3-embedding:4b sind bei Recall@5 und Korrektheit gleich. bge-m3 hat die höhere MRR, ist kleiner und passt neben das Chat-Modell.
- qwen3.6:27b beantwortet einen Fall mehr richtig als mistral-small3.2:24b (dev-009: mistral-small3.2 nannte die Pauschale richtig, hängte aber ungefragt die veralteten Hotelobergrenzen von 2023 an).
- Der einzige Fehlschlag ist dev-006 („von zuhause ins Firmennetz“ → vpn-zugang): bge-m3 findet das Dokument nicht in den Top 20, qwen3-embedding:4b auf Rang 6 bis 20.

**Reranker:** nicht gerechtfertigt. In der gewählten Konfiguration liegt kein richtiges Dokument in den Top 20, aber außerhalb der Top 5. Mit qwen3-embedding:4b ist es ein Fall (dev-006), mit hybrid zwei. Das ist zu wenig für die zusätzliche Komplexität. Prüfung erneut auf dem Test-Split.

**Test-Split zurückgestellt (2026-12-19):** Die Läufe auf dem Test-Split starten erst, wenn der Autor alle Dev- und Test-Fälle geprüft und seine handgeschriebenen Fälle ergänzt hat. Sonst könnten Test-Fälle nach dem Blick auf Test-Ergebnisse geändert werden. Ein bereits begonnener Test-Lauf wurde abgebrochen und ungelesen verworfen.

**Zweite Dev-Runde (2026-12-19/20, 37 geprüfte Fälle inkl. 5 handgeschriebener):**

| Suchmodus | Embedding | Chat | Recall@5 | Recall@20 | MRR | Korrektheit | falsche Enthaltung | Enthaltung unbeantwortbar | Lecks |
|---|---|---|---|---|---|---|---|---|---|
| **vektor** | **bge-m3** | **qwen3.6:27b** | **0,95** | 0,95 | 0,89 | **0,85** | 0,05 | **1,00** | 0 |
| bm25 | – | qwen3.6:27b | 0,68 | 0,83 | 0,58 | 0,60 | 0,35 | 1,00 | 0 |
| hybrid | bge-m3 | qwen3.6:27b | 0,85 | 0,95 | 0,85 | 0,70 | 0,15 | 1,00 | 0 |
| vektor | qwen3-embedding:4b | qwen3.6:27b | 0,95 | 1,00 | 0,90 | 0,85 | 0,05 | 0,89 | 0 |
| vektor | bge-m3 | mistral-small3.2:24b | 0,95 | 0,95 | 0,89 | 0,80 | 0,05 | 1,00 | 0 |

Der mistral-Lauf brach ab: Ollama konnte den Judge nach dem Modellwechsel 30 Minuten lang nicht laden (`Load failed`, genug VRAM frei). Nachgeholt nach der Test-Serie (Zeile oben), nur zur Vollständigkeit: Korrektheit 0,80 gegen 0,85 bei qwen3.6.

**Wahl bestätigt, festgelegt vor jedem Test-Ergebnis: vektor + bge-m3 + qwen3.6:27b.**
- bge-m3 und qwen3-embedding:4b sind bei Korrektheit gleich. qwen3-embedding:4b hat die etwas höhere MRR, beantwortete aber eine unbeantwortbare Frage (dev-036, öffentliches WLAN), statt sich zu enthalten. bge-m3 bleibt.
- Das Chat-Modell stützt sich auf die erste Dev-Runde (qwen3.6 0,94 gegen mistral-small3.2 0,88). Der nachgeholte mistral-Lauf ändert die Wahl nicht mehr.
- Neu fehlgeschlagen sind zwei handgeschriebene Überblicksfragen (dev-033 Homeoffice-Richtlinien, dev-037 IT-Sicherheit gegen Datenschutz). dev-006 (VPN) scheitert weiter am Retrieval.
- Reranker weiterhin nicht gerechtfertigt: In der gewählten Konfiguration liegt kein richtiges Dokument in den Top 20, aber außerhalb der Top 5.

**Test-Split (2026-12-20, 101 Fälle, alle fünf Konfigurationen ohne Abbruch):** Zahlen im [Report](../report.md) und im README. Alle Konfigurationen halten die harten Grenzen (0 Lecks, 100 % Enthaltung bei verbotenen Fragen). Die gewählte Konfiguration erreicht Recall@5 0,97 und Korrektheit 87,7 %. qwen3-embedding:4b liegt bei Recall@5 (0,99) knapp vorn, bei Korrektheit knapp dahinter (86 %); mistral-small3.2:24b ist bei Korrektheit gleichauf. Die Unterschiede zwischen den Vektor-Varianten betreffen ein bis zwei Fälle. Die Wahl bleibt wie vor dem Test festgelegt.
- Schwachstelle: handgeschriebene Fragen. Retrieval vollständig, aber nur 2 von 6 beantwortbaren richtig; das Modell enthält sich bei test-006, test-091 und test-101.
- Reranker auf Test ebenfalls nicht gerechtfertigt: Recall@5 0,97 gegen Recall@20 0,98.
