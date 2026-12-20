---
version: 1
slug: "src-wissensassistent-api-wwwroot-index-html"
primary_target: "src/Wissensassistent.Api/wwwroot/index.html"
related_targets: []
---

# Startseite und Assistent (index.html)

Modus: Persuade (Hero, Ergebnisse) mit Operate-Teil (Assistent). Code-led, keine Bildgenerierung.
Publikum: Portfolio-Besucher. Aufgabe: verstehen, was gemessen wurde, dann selbst fragen. Eine Seite, scrollen.
Daten: GET /api/laeufe liefert den neuesten Test-Lauf pro Konfiguration.

## Direction contract

THESIS: Der Wissensassistent als Modul einer Unternehmensanwendung im Fluent-2-Stil (Dynamics-365-Anmutung, ohne Microsoft-Marken). Verweigert die zentrierte KI-Landingpage mit Verlauf und Glow.
OWN-WORLD: Grauer App-Grund #faf9f8, weiße Karten mit Fluent-Schattenstufe 2/4, Akzent #0f6cbd, Text #242424, Erfolg #107c10, Gefahr #c50f1f. Segoe UI Variable. Dunkle App-Leiste, Navigationsleiste links, Befehlsleiste, Pivot-Reiter, Datenraster, KPI-Kacheln.
STORY: Besucher sieht sofort: lokaler Assistent, Rechte zuerst, 0 Lecks, 87,7 % richtig. Er vergleicht Varianten in Diagrammen, sieht Schwächen nach Merkmal, öffnet den Assistenten, wählt eine Persona und fragt.
FIRST VIEWPORT: App-Leiste oben, Navigationsleiste links. Start-Banner (Kernsatz groß, Primärknopf „Assistent öffnen“, Zweitknopf „Ergebnisse ansehen“), rechts im Banner eine Mini-Vorschau einer Antwort mit Quellenmarke. Darunter vier KPI-Kacheln, angeschnitten die erste Diagrammkarte.
FORM: Fluent-2-Business-App; vom Nutzer gepinnt. seed: none (pinned) — „Ich hätte gerne einen microsoft dynamics look“. Signatur: Diagramme als SVG-Karten mit Tooltip-freien Direktbeschriftungen; Pivot zwischen Antwort- und Suchmetriken.
FINISH: unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance
