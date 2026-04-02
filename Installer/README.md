# SASD Installer - Modernisierte Version 1.1
Installer mit einem ruhigeren, moderneren WPF-UI im Enterprise-Stil.

![SASD Repackager UI Preview](./docs/images/sasd-repackager-ui-preview.png)

## Startprojekt

Das Startprojekt innerhalb der Solution ist:

- `Installer/SasdInstaller.UI.Wpf`

## Ziel der Version 1.1

- moderneres Window-Layout mit Sidebar
- sichtbare Schrittführung
- ruhige Farbwelt in Navy/Petrol
- bessere Kartenlayouts pro Seite
- WPF-Stilkonzept mit zentralen ResourceDictionaries
- weiterhin bewusst **ohne echte Installations-Engine**

## Projekte

- `Installer/SasdInstaller.Core`
- `Installer/SasdInstaller.Parser`
- `Installer/SasdInstaller.Execution`
- `Installer/SasdInstaller.UI.Wpf`
- `tests/SasdInstaller.Tests`

## Neue UI-Dateien

- `Installer/SasdInstaller.UI.Wpf/Resources/Styles/Colors.xaml`
- `Installer/SasdInstaller.UI.Wpf/Resources/Styles/Typography.xaml`
- `Installer/SasdInstaller.UI.Wpf/Resources/Styles/Controls.xaml`
- `Installer/SasdInstaller.UI.Wpf/Resources/Styles/Layout.xaml`
- `Installer/SasdInstaller.UI.Wpf/UI_UX_Concept.md`

## Hinweise

- `SasdInstaller.UI.Wpf` bleibt das einzige Projekt mit `net8.0-windows`.
- `Core`, `Parser`, `Execution` und `Tests` bleiben bewusst auf `net8.0`.
- Die Oberfläche ist auf ruhige Führung und klare Review-Schritte ausgelegt.
