# UI/UX-Konzept Version 1.1

## Leitidee

**Modern, ruhig, technisch-professionell, vertrauenswürdig.**

Der Installer soll nicht verspielt wirken, sondern wie ein solides Enterprise-Werkzeug. Ziel ist eine klare Schrittführung mit hochwertiger visueller Hierarchie.

## Fensterstruktur

```text
+----------------------------------------------------------------------------------+
| Sidebar (Marke + Schritte + Status) | Header + Seite + Footer                   |
|-------------------------------------|--------------------------------------------|
| Logo                                | Schritt x von y                            |
| Produktname / Version / Publisher   | Seitentitel                                |
| Kontextkarte                        | Seitenbeschreibung                         |
| 1 Willkommen                        | -----------------------------------------  |
| 2 Installationsart                  | Card 1                                     |
| 3 Zielgruppe                        | Card 2                                     |
| 4 Zielpfad                          | Card 3                                     |
| 5 Zusammenfassung                   |                                            |
| Statusblock                         | Footer: Zurück | Weiter | Abbrechen        |
+----------------------------------------------------------------------------------+
```

## Farbwelt

- Deep Navy: `#16324F`
- Navy Deep: `#10263C`
- Petrol Accent: `#1F6F78`
- Petrol Soft Surface: `#E8F4F2`
- Page Background: `#F4F7FA`
- Card Background: `#FFFFFF`
- Card Border: `#D8E1EA`
- Primary Text: `#1F2933`
- Secondary Text: `#52606D`

## Typografie

- Basisfont: `Segoe UI`
- Seitentitel: 30 pt, SemiBold
- Abschnittstitel: 17 pt, SemiBold
- Fließtext: 14 pt
- Labels: 13 pt, SemiBold
- Sidebar-Titel: 22 pt

## Page-Wireframes

### 1. Willkommen

- große Begrüßung in der Hauptfläche
- Produktkarte mit Name, Version, Hersteller
- begleitender Infohinweis
- visueller Akzent in Petrol Soft

### 2. Installationsart

- zwei große Auswahlkarten
  - Standardinstallation
  - Benutzerdefinierte Installation
- darunter Protokollierungsoptionen als eigene Karte

### 3. Zielgruppe

- zwei Auswahlkarten
  - aktueller Benutzer
  - alle Benutzer
- Hinweisbox mit Kontexttext zu Rechten und Verhalten

### 4. Zielpfad

- große Karte mit Textfeld
- erläuternder Hint unterhalb des Feldes
- zusätzliche Hinweisbox zur späteren Erweiterung (Browse, Speicherplatzprüfung)

### 5. Zusammenfassung

- vier kompakte Review-Karten
  - Produkt
  - Installationsart
  - Zielpfad
  - Protokollierung
- abschließender Hinweis, dass in Version 1.1 noch keine echte Installations-Engine läuft

## Wichtige UI-Regeln

1. Nie zu viele Farben gleichzeitig.
2. Immer viel Weißraum zwischen den Gruppen.
3. Große Entscheidungen als Karten, nicht nur als nackte RadioButtons.
4. Footer-Buttons immer konsistent an gleicher Position.
5. Sidebar dient der Orientierung, nicht der Detailsteuerung.
6. Hinweise eher inline oder als ruhige Boxen statt als hektische Popups.

## Nächste UI-Schritte nach 1.1

- echte Fehlermeldungsfläche im Content-Bereich
- Components-Seite im gleichen Card-Stil
- Database-Seite mit drei Gruppen (Verbindung, Optionen, Benutzer)
- Progress-Seite mit Hauptfortschritt + Detailprotokoll
- Finish-Seite mit Erfolg/Warnung/Fehler-Status
