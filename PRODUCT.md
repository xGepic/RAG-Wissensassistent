# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Users

Hauptpublikum der Weboberfläche sind Portfolio-Besucher (Recruiter, Entwickler), die das Projekt ansehen: Sie wollen schnell verstehen, was der Assistent kann und wie gut er gemessen ist, und ihn dann selbst ausprobieren. In der Fiktion des Projekts fragen Mitarbeiter der erfundenen Brennholz Software GmbH (rund 80 Personen) nach internen Regeln.

## Product Purpose

Ein lokaler RAG-Wissensassistent beantwortet Fragen aus internen Firmendokumenten mit Quellenangaben, nur aus Dokumenten, die die gewählte Persona sehen darf. Steht die Antwort nirgends, verweigert er mit einem festen Satz. Schwerpunkt des Projekts ist die Messung: 138 Testfragen (37 Übung, 101 Prüfung) prüfen Korrektheit, Retrieval, Lecks und Enthaltung.

## Positioning

Nicht „ein Chat, der gut aussieht“, sondern ein gemessener Assistent: harte Grenzen (0 Lecks, 100 % Enthaltung bei verbotenen Fragen) sind belegt, Varianten (Vektor, hybrid, Stichwortsuche; Embedding- und Chat-Modelle) sind auf getrennten Prüffragen verglichen. Rechte werden vor der Suche gefiltert; die Verweigerung verrät nicht, ob ein geheimes Dokument existiert.

## Operating Context

Läuft komplett lokal: C#/.NET-API, Postgres mit pgvector per docker compose, Sprachmodelle über Ollama auf eigener GPU. Keine Cloud. Keine echte Anmeldung: Die Persona wird im UI gewählt (Anna, Markus, Petra, Sabine, Tom, Lea mit Gruppen alle/it/hr/finanzen/gf). Eval-Läufe liegen als JSON in `laeufe/`, der Report in `docs/report.md`.

## Capabilities and Constraints

- Endpunkte: `GET /api/personas`, `POST /api/fragen` (Antwort mit Verweismarken `[chunk-id]` und Quellenauszügen).
- Diagramme lesen live die gespeicherten Läufe (neuester Test-Lauf pro Konfiguration).
- Modelltext wird nie als HTML eingesetzt.
- Begriffe nach GLOSSARY.md (z. B. „Fragenart“, nie „Kategorie“). Oberfläche auf Deutsch.

## Brand Commitments

Name „Wissensassistent“, erfundene Firma „Brennholz Software GmbH“. Ton sachlich, knapp, ehrlich über Schwächen (README nennt sie offen).

## Evidence on Hand

Echte Messergebnisse in `laeufe/*.json` und `docs/report.md`. Keine Kundenstimmen, keine Nutzerzahlen; nichts davon erfinden.

## Product Principles

1. Belegen statt behaupten: jede Zahl stammt aus einem gespeicherten Lauf.
2. Schwächen zeigen: falsche Enthaltungen und schwierige Merkmale sind Teil der Geschichte.
3. Rechte sind sichtbar: Die gewählte Persona bestimmt, was der Assistent sehen darf.
4. Ausprobieren ist nah: Vom ersten Bildschirm ist der Assistent einen Klick entfernt.

## Accessibility & Inclusion

Tastaturbedienung und sichtbarer Fokus wie bisher; Live-Region für Antworten; Diagramme brauchen Textalternativen.
