# Icon-Quellen und Integrationsstrategie

## Aktuelle Strategie in dieser Version

Die bereitgestellte Lösung nutzt zunächst **eingebaute Windows-Glyphen** aus `Segoe MDL2 Assets`, damit der Installer ohne zusätzliche Design- oder Paketabhängigkeiten kompilierbar bleibt.

Das ist für einen ersten professionellen Ausbau sinnvoll, weil:

- keine zusätzlichen Binärdateien verteilt werden müssen,
- das Projekt sofort in Visual Studio lauffähig bleibt,
- die Platzhalter später kontrolliert gegen SVG- oder Font-Icons ersetzt werden können.

## Empfohlene kostenlose Icon-Sammlungen für spätere Versionen

1. **Fluent UI System Icons**
   - sehr passend für einen Windows-nahen Enterprise-Stil
   - gut geeignet für Navigation, Status, Setup und Verwaltung

2. **Lucide**
   - klar, leicht, technisch und sehr gut für moderne Produkt-UIs
   - besonders gut für reduzierte, lineare Oberflächen

3. **Tabler Icons**
   - ebenfalls sehr klar und umfangreich
   - gut geeignet für komplexere Installer mit vielen Optionen

4. **Material Symbols**
   - sehr umfangreich, allerdings stilistisch weniger Windows-spezifisch

## Empfehlung für dieses Projekt

Für die nächste Ausbaustufe ist **Fluent UI System Icons** der passendste Kandidat.
Für generische technische Symbole und optionale Erweiterungen ist **Lucide** eine sehr gute Ergänzung.


## Aktueller Umsetzungsstand

Für die aktuelle Solution werden **lokale, selbst definierte Vektor-Geometrien** direkt in `Resources/Styles/Icons.xaml` verwendet. Dadurch bleibt die Build-Kette einfach, es sind keine zusätzlichen Pakete nötig und die Oberfläche ist trotzdem visuell konsistent.

Die spätere Anbindung an eine externe Open-Source-Icon-Sammlung bleibt möglich, ist aber für die aktuelle Version bewusst nicht zwingend.
