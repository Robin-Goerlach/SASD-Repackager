# SASD Installer – rebuilt minimal solution

## Startprojekt
Das **Startprojekt innerhalb der Solution ist `SasdInstaller.UI.Wpf`**.

## Wichtige technische Regeln
- `SasdInstaller.UI.Wpf` targetet `net8.0-windows`
- `SasdInstaller.Core`, `SasdInstaller.Parser`, `SasdInstaller.Execution`, `SasdInstaller.Tests` targeten `net8.0`
- Projektquellen liegen unter `Installer/`
- Tests liegen unter `tests/`

## Vor dem Build in Visual Studio
1. Solution öffnen
2. NuGet-Pakete wiederherstellen
3. `SasdInstaller.UI.Wpf` als Startprojekt setzen
4. `Rebuild Solution`

## Hinweis
Diese Umgebung kann WPF hier nicht kompilieren, weil kein `dotnet` installiert ist. Die Struktur und Projektdateien wurden aber auf die von dir gemeldeten Fehler hin gezielt korrigiert.
