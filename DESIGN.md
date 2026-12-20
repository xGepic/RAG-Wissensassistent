---
name: Wissensassistent
description: Gemessener lokaler RAG-Assistent als Modul einer Fluent-2-Geschäftsanwendung
colors:
  marke: "#0f6cbd"
  marke-hover: "#115ea3"
  marke-dunkel: "#0c3b5e"
  marke-hell: "#ebf3fc"
  marke-rand: "#b4d6fa"
  balken-blau: "#2b88d8"
  leiste: "#11294a"
  leiste-text: "#c8d4e3"
  grund: "#faf9f8"
  karte: "#ffffff"
  flaeche-grau: "#f5f5f5"
  text: "#242424"
  text2: "#616161"
  linie: "#e0e0e0"
  linie2: "#f0f0f0"
  feld-rand: "#d1d1d1"
  gut: "#107c10"
  gut-hell: "#f1faf1"
  schlecht: "#c50f1f"
  schlecht-hell: "#fdf3f4"
typography:
  display:
    fontFamily: "Segoe UI Variable Display, Segoe UI, system-ui, sans-serif"
    fontSize: "40px"
    fontWeight: 600
    lineHeight: "48px"
    letterSpacing: "-0.02em"
  kennzahl:
    fontFamily: "Segoe UI Variable Display, Segoe UI, system-ui, sans-serif"
    fontSize: "32px"
    fontWeight: 600
    lineHeight: "40px"
    fontFeature: "tnum"
  display-mobil:
    fontFamily: "Segoe UI Variable Display, Segoe UI, system-ui, sans-serif"
    fontSize: "28px"
    fontWeight: 600
    lineHeight: "36px"
  headline:
    fontFamily: "Segoe UI Variable Display, Segoe UI, system-ui, sans-serif"
    fontSize: "24px"
    fontWeight: 600
    lineHeight: "32px"
  title:
    fontFamily: "Segoe UI Variable Display, Segoe UI, system-ui, sans-serif"
    fontSize: "16px"
    fontWeight: 600
    lineHeight: "22px"
  body:
    fontFamily: "Segoe UI Variable Text, Segoe UI, system-ui, sans-serif"
    fontSize: "14px"
    fontWeight: 400
    lineHeight: "20px"
  lead:
    fontFamily: "Segoe UI Variable Text, Segoe UI, system-ui, sans-serif"
    fontSize: "16px"
    fontWeight: 400
    lineHeight: "24px"
  antwort:
    fontFamily: "Segoe UI Variable Text, Segoe UI, system-ui, sans-serif"
    fontSize: "15px"
    fontWeight: 400
    lineHeight: "24px"
  label:
    fontFamily: "Segoe UI Variable Text, Segoe UI, system-ui, sans-serif"
    fontSize: "12px"
    fontWeight: 600
    lineHeight: "16px"
  mikro:
    fontFamily: "Segoe UI Variable Text, Segoe UI, system-ui, sans-serif"
    fontSize: "11px"
    fontWeight: 400
    lineHeight: "14px"
  mono:
    fontFamily: "Cascadia Mono, Consolas, ui-monospace, monospace"
    fontSize: "13px"
    fontWeight: 400
    lineHeight: "20px"
rounded:
  xs: "2px"
  sm: "4px"
  md: "8px"
  status: "11px"
  lg: "12px"
  pill: "14px"
spacing:
  xs: "4px"
  sm: "8px"
  md: "12px"
  lg: "16px"
  xl: "20px"
  2xl: "24px"
  3xl: "32px"
  4xl: "48px"
components:
  button-primary:
    backgroundColor: "{colors.marke}"
    textColor: "{colors.karte}"
    typography: "{typography.body}"
    rounded: "{rounded.sm}"
    padding: "0 16px"
    height: "36px"
  button-primary-hover:
    backgroundColor: "{colors.marke-hover}"
  button-secondary:
    backgroundColor: "{colors.karte}"
    textColor: "{colors.text}"
    rounded: "{rounded.sm}"
    padding: "0 16px"
    height: "36px"
  button-secondary-hover:
    backgroundColor: "{colors.flaeche-grau}"
  chip:
    backgroundColor: "{colors.karte}"
    textColor: "{colors.text}"
    typography: "{typography.label}"
    rounded: "{rounded.pill}"
    padding: "0 10px"
    height: "28px"
  chip-recht-an:
    backgroundColor: "{colors.marke-hell}"
    textColor: "{colors.marke-dunkel}"
  status-ok:
    backgroundColor: "{colors.gut-hell}"
    textColor: "{colors.gut}"
    typography: "{typography.label}"
    rounded: "{rounded.status}"
    padding: "0 8px"
    height: "22px"
  status-verletzt:
    backgroundColor: "{colors.schlecht-hell}"
    textColor: "{colors.schlecht}"
  status-info:
    backgroundColor: "{colors.marke-hell}"
    textColor: "{colors.marke-dunkel}"
  karte:
    backgroundColor: "{colors.karte}"
    rounded: "{rounded.md}"
    padding: "20px"
  kpi-kachel:
    backgroundColor: "{colors.karte}"
    rounded: "{rounded.md}"
    padding: "16px 20px"
  befehlsleiste:
    padding: "0 0 16px"
  eingabe:
    backgroundColor: "{colors.karte}"
    textColor: "{colors.text}"
    rounded: "{rounded.sm}"
    padding: "6px 10px"
    height: "32px"
  verweis:
    backgroundColor: "{colors.marke-hell}"
    textColor: "{colors.marke-dunkel}"
    rounded: "{rounded.sm}"
    padding: "0 5px"
    height: "20px"
  app-leiste:
    backgroundColor: "{colors.leiste}"
    textColor: "{colors.karte}"
    padding: "0 16px"
    height: "48px"
---

# Design System: Wissensassistent

## Overview

**Creative North Star: "Das Modul im Firmenportal"**

Der Wissensassistent sieht aus wie ein Bereich einer gewachsenen Unternehmensanwendung im Fluent-2-Stil: dunkle App-Leiste oben, graue Navigationsleiste links, weiße Karten auf warmgrauem Grund, ein einziges Arbeitsblau. Die Welt ist vom Nutzer festgelegt (Dynamics-365-Anmutung, ohne Microsoft-Marken). Sie behauptet nichts über Stimmung, sie zeigt Messwerte, Rechte und Quellen so, wie eine Fachanwendung Datensätze zeigt.

Die Dichte ist die einer Business-App: 14px Fließtext, 4er-Raster, kompakte Steuerelemente (32px Felder, 36px Knöpfe), Diagramme als Karten mit direkt beschrifteten Werten. Tiefe entsteht nur aus zwei flachen Fluent-Schattenstufen; es gibt keine Verläufe, kein Glow, keine dekorativen Bilder. Farbe trägt Bedeutung: Blau für Handlung und Auswahl, Grün für eingehaltene Grenzen, Rot für Fehlschläge.

Bewusst verweigert wird die zentrierte KI-Landingpage mit Verlauf und Leuchteffekt. Auch der Startbanner ist eine Karte im App-Rahmen, kein freistehender Hero.

**Key Characteristics:**
- App-Rahmen: 48px App-Leiste, 220px Navigationsleiste, Inhalt bis 1320px.
- Weiße Karten auf #faf9f8, Schattenstufe statt Rahmen.
- Ein Akzent (Arbeitsblau), Semantikfarben nur für Messbedeutung.
- Segoe UI Variable mit Display/Text-Optik, Zahlen tabellarisch.
- Diagramme aus HTML/CSS mit direkt angeschriebenen Werten.

## Colors

Neutrale Fluent-Graustufen mit einem einzigen kräftigen Arbeitsblau und zwei Signalfarben, die nur Messbedeutung tragen.

### Primary
- **Arbeitsblau** (marke): Primärknöpfe, aktives Nav-Symbol, Pivot-Unterstrich, Fokuslinie der Felder, Ladekreis. Hover dunkelt auf marke-hover ab.
- **Tiefes Datenblau** (marke-dunkel): Text auf hellblauen Flächen (Verweismarken, Rechte-Chips, Info-Status) und die Füllung der gewählten Variante in Balkendiagrammen.
- **Eisblau** (marke-hell) mit **Eisblau-Rand** (marke-rand): Hintergrund für ausgewählte Zeilen, Verweismarken, freigegebene Rechte, die Fragenblase; der Rand auch als Textauswahl.
- **Balkenblau** (balken-blau): Füllung nicht gewählter Varianten in Balkendiagrammen.

### Secondary
- **Nachtblaue Leiste** (leiste) mit **Leistentext** (leiste-text): ausschließlich die App-Leiste oben. Der grüne Statuspunkt darin (#6ccb5f) ist ein Einzelwert für „läuft lokal“.

### Neutral
- **Warmgrauer App-Grund** (grund): Seitenhintergrund hinter allen Karten.
- **Kartenweiß** (karte): Karten, Kacheln, Felder, Zweitknöpfe.
- **Flächengrau** (flaeche-grau): Navigationsleiste, Hover-Flächen, Vorschau-Panel, Protokoll- und Enthaltungsflächen.
- **Fluent-Schwarz** (text) und **Zweittext** (text2): Fließtext und Erläuterungen, Achsen, Beschriftungen.
- **Linie** (linie) und **Haarlinie** (linie2): Rahmen von Zweitknopf und Chips, Tabellenkopf; Zeilentrenner und Raster in Diagrammspuren.
- **Feldrand** (feld-rand): Rahmen von Auswahl und Textfeld, unten zu text2 verstärkt.

### Semantic
- **Erfolgsgrün** (gut) auf **gut-hell**: eingehaltene harte Grenzen (0 Lecks), bestandene Anteile in gestapelten Balken.
- **Gefahrenrot** (schlecht) auf **schlecht-hell**: fehlgeschlagene Anteile, Fehlerprotokoll, Statusmarke „verletzt“ an KPI-Kacheln.

### Named Rules
**The Ein-Blau Rule.** Handlung, Auswahl und Fokus sind immer Arbeitsblau; keine zweite Akzentfarbe.

**The Bedeutungsfarben Rule.** Grün und Rot erscheinen nur, wenn ein Messwert bestanden oder gescheitert ist, nie als Dekoration.

**The Blaustufen Rule.** Die Heatmap nutzt die feste sechsstufige Blauskala (#deecf9, #c7e0f4, #96c6fa, #479ef5, #0f6cbd, #0c3b5e), gestuft über 50–100 % in 10-Punkt-Schritten (unter 50 % Stufe 1, ab 90 % Stufe 6). Auf den ersten vier Stufen steht die Zahl in Textfarbe, auf den letzten zwei weiß.

## Typography

**Display Font:** Segoe UI Variable Display (mit Segoe UI, system-ui)
**Body Font:** Segoe UI Variable Text (mit Segoe UI, system-ui)
**Label/Mono Font:** Cascadia Mono (mit Consolas, ui-monospace) für Quellenauszüge

**Character:** Die Systemschrift der Plattform, die die Welt zitiert, in ihren zwei optischen Größen. Sachlich, gut lesbar bei 14px, ohne Persönlichkeitsgeste.

### Hierarchy
- **Display** (600, 40px/48px, -0.02em): nur der Kernsatz im Startbanner, max. 18ch; unter 760px **Display-mobil** (600, 28px/36px).
- **Kennzahl** (600, 32px/40px, tabellarisch): Werte in KPI-Kacheln.
- **Headline** (600, 24px/32px): Abschnittsüberschriften.
- **Title** (600, 16px/22px): Kartentitel.
- **Lead** (400, 16px/24px, max. 56ch): Einleitung im Banner.
- **Antwort** (400, 15px/24px): nur der Antworttext des Assistenten, eine Stufe ruhiger lesbar als Body.
- **Body** (400, 14px/20px): alles Übrige; Abschnittserläuterungen max. 70ch.
- **Label** (600, 12px/16px): Chips, Statusmarken, Sprecher in Blasen; Hinweise und Legenden in 12px Regular und Zweittext. Datenraster und Balkennamen in 13px.
- **Mikro** (400, 11px/14px, Zweittext): nur Achsenwerte, „x von n“ in Heatmap-Zellen und die Eisblau-Marke am Balkennamen (dort 600). Kleiner wird nichts gesetzt.

### Named Rules
**The Tabellenziffern Rule.** Jede Messzahl trägt tabellarische Ziffern, damit Spalten und Balkenwerte bündig stehen.

**The Kein-Versal Rule.** Keine Großbuchstaben-Labels und kein Sperrsatz; Beschriftungen bleiben im Satzfall wie in Fluent.

## Layout

App-Rahmen aus Grid: sticky App-Leiste (48px), darunter zwei Spalten, 220px Navigationsleiste (sticky) und Inhalt mit 24px/32px Innenabstand, max. 1320px. Eine Seite, durch Scrollen gegliedert (Start, Ergebnisse, Assistent); Ankersprünge mit 64px Scroll-Abstand.

Abstände folgen dem 4er-Raster (4, 8, 12, 16, 20, 24, 32, 48). Karten stehen im 16px-Raster, Abschnitte haben 48px Abstand. Startbanner zweispaltig (1.15fr / 1fr), KPI-Kacheln vierspaltig, Diagramme zweispaltig mit breiten Karten über die volle Zeile, Assistent mit Formular und 320px Seitenspalte.

Umbrüche: unter 1100px Banner, Diagramme und Assistent einspaltig, Kacheln zweispaltig. Unter 760px entfällt die Navigationsleiste, Kacheln einspaltig, Balkendiagramme stapeln Name und Wert über der Spur.

## Elevation & Depth

Flaches Tonsystem mit zwei Fluent-Schattenstufen. Karten trennen sich vom Grund durch Schatten, nicht durch Rahmen; innere Elemente (Antwort, Quellen, Beispiele) haben stattdessen 1px Linie.

### Shadow Vocabulary
- **Stufe 2** (`box-shadow: 0 1px 2px rgba(0,0,0,.12), 0 0 2px rgba(0,0,0,.08)`): Karten, KPI-Kacheln, aktiver Navigationspunkt.
- **Stufe 4** (`box-shadow: 0 4px 8px rgba(0,0,0,.12), 0 0 2px rgba(0,0,0,.1)`): nur der Startbanner.

### Named Rules
**The Zwei-Stufen Rule.** Nur Stufe 2 und Stufe 4; Rahmen und Schatten nie gemeinsam auf einer Karte.

## Shapes

Weiche, kleine Fluent-Rundungen: 4px für Steuerelemente (Knöpfe, Felder, Nav-Punkte, Verweismarken, Heatmap-Zellen), 8px für Karten, Kacheln und Blasen, 12px nur für den Startbanner. Chips (14px bei 28px Höhe) und Statusmarken (11px bei 22px Höhe) sind Pillen mit halber Höhe als Radius. 2px nur für kleine Flächen: Legendenfelder und der Pivot-Unterstrich. Kreise (50 %) sind eine bewusste Ausnahme außerhalb der Skala und nur für den Statuspunkt in der App-Leiste und den Ladekreis erlaubt. Balkenfüllungen sind links gerade und rechts 4px gerundet; Diagrammspuren tragen eine Viertel-Rasterung aus Haarlinien.

## Components

### Buttons
- **Shape:** sanft gerundet (4px), 36px hoch, 16px Seitenabstand, 600er Schrift, Symbol 20px links.
- **Primary:** Arbeitsblau mit weißer Schrift; Hover marke-hover.
- **Secondary:** Kartenweiß mit Linie, Hover Flächengrau.
- **Disabled:** #f0f0f0 Fläche, #bdbdbd Schrift.
- **Focus:** 2px Outline in Textfarbe, 2px Abstand (global).

### Chips
- **Style:** weiße Pille, 28px, 1px Linie, 12px Text, Symbol 16px in Arbeitsblau.
- **State:** freigegebenes Recht in Eisblau mit Eisblau-Rand und tiefem Datenblau; gesperrtes Recht gestrichelt in #707070.

### Cards / Containers
- **Corner Style:** 8px (Banner 12px).
- **Background:** Kartenweiß.
- **Shadow Strategy:** Stufe 2 (Banner Stufe 4).
- **Internal Padding:** 20px; KPI-Kacheln 16px 20px; Banner 40px.

### Inputs / Fields
- **Style:** weiß, 1px #d1d1d1 mit dunklerer Unterkante (text2), 4px Rundung, Auswahl 32px hoch.
- **Focus:** Unterkante wird 2px Arbeitsblau (Fluent-Unterstrich), keine Outline.

### Navigation
- **App-Leiste:** Nachtblau, Produktname 16px/600, Firma nach Trennlinie in Leistentext, Status rechts.
- **Navigationsleiste:** Flächengrau, Punkte 40px hoch mit Symbol; Hover #ebebeb; aktiv weiß mit Stufe 2, 600er Schrift, Symbol in Arbeitsblau.
- **Pivot:** eine einzige Zeile Textreiter (32px), die bei Platzmangel waagerecht scrollt statt umzubrechen, ohne sichtbare Scrollleiste; aktiv 600er Schrift mit 3px Unterstrich in Arbeitsblau (2px gerundet).
- **Mobil:** Navigationsleiste ausgeblendet, App-Leiste zeigt nur den Namen.

### Befehlsleiste
Kopfzeile der Assistentenkarte: Persona-Auswahl „Fragen als“ links, Zweitknopf „Neu“ rechtsbündig, 8px Abstand, unten Haarlinie mit 16px Abstand zum Formular. Der Primärknopf „Fragen“ steht nicht in der Leiste, sondern unter dem Textfeld.

### KPI-Kachel
Titel mit Symbol, Kennzahl 32px, darunter eine Statusmarke (grün „eingehalten“, rot „verletzt“, blau für Info ohne Grenze) und eine 12px-Notiz.

### Heatmap
Tabelle mit 2px Zellabstand, Zellen 36px hoch, 4px gerundet, nach der Blaustufen-Regel gefüllt. Jede Zelle trägt den Prozentwert (600, 12px) und darunter „x von n“ in Mikro. Legende darunter als Reihe der sechs Stufen (24×10px, 2px Rundung).

### Balkendiagramm
Raster aus Name (150–260px, darunter Modell und Recall@20 in 12px Zweittext), Spur und rechtsbündigem Wert (64px). Füllung Balkenblau, gewählte Variante tiefes Datenblau plus Eisblau-Marke am Namen. Breite wächst in 0.5s mit `cubic-bezier(.16,1,.3,1)`.

### Verweismarke
Kleine Zahl in Eisblau mit Eisblau-Rand, 20px hoch, 4px Rundung, im Antworttext; öffnet die zugehörige Quelle.

### Datenraster
13px, Zahlen rechtsbündig, Kopf in 600 Zweittext über Linie, Zeilen mit Haarlinie, Hover Flächengrau, gewählte Zeile Eisblau.

## Do's and Don'ts

### Do:
- **Do** jede neue Fläche als Karte im App-Rahmen bauen: Kartenweiß, 8px, Schattenstufe 2.
- **Do** Messwerte direkt am Balken oder in der Zelle anschreiben, inklusive Grundgesamtheit („x von n“); Diagramme haben keinen Hover-Tooltip.
- **Do** Arbeitsblau für die eine Hauptaktion je Bereich nutzen, alles andere als Zweitknopf.
- **Do** Symbole als 20px-Linien-SVG (1.5 Strich) aus dem vorhandenen Symbolsatz zeichnen.
- **Do** Fokus sichtbar halten: 2px Outline in Textfarbe, Felder mit blauem Unterstrich.

### Don't:
- **Don't** Verläufe, Glow oder zentrierte Hero-Kompositionen einsetzen.
- **Don't** Microsoft-Logos, -Namen oder -Marken verwenden; nur die Formensprache.
- **Don't** Grün oder Rot dekorativ oder als zweite Akzentfarbe verwenden.
- **Don't** Schatten jenseits von Stufe 2 und Stufe 4 erfinden.
