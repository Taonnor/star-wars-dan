# Star Wars Dan

[![Nightly](https://github.com/Taonnor/star-wars-dan/actions/workflows/nightly.yml/badge.svg)](https://github.com/Taonnor/star-wars-dan/actions/workflows/nightly.yml)

Eine WPF-Anwendung, die Personendaten aus dem Star-Wars-Universum über die öffentliche SWAPI
abruft, in einer Liste anzeigt und zum Bearbeiten in einem Dialog öffnet. Sie ist als
Workshop-Beispiel entstanden und dient der Demonstration, nicht dem Produktivbetrieb.

Der Datenzugriff ist hinter einer Abstraktion gekapselt: Die Oberfläche kennt die Quelle nur über
diese Abstraktion. Was ein Austausch der SWAPI-Anbindung sonst noch berührt, steht in
[AD-01](Documentation/Architecture/09-architecture-decisions.md#ad-01--data-access-sits-behind-ipersonprovider).
Die Anwendung baut auf
`tprog-framework` auf, das die MVVM-Grundlage, die Fenster-Shell und die Dialoge beisteuert.

## Dokumentation

| Dokument | Inhalt |
| --- | --- |
| [Product Brief](Documentation/Product/README.md) | Wozu die Anwendung da ist; die Quelle der Requirements |
| [Requirements](Documentation/Requirements/README.md) | Was die Anwendung kann, aus Sicht des Anwenders als Gherkin-Szenarien |
| [Architektur](Documentation/Architecture/README.md) | arc42: Ziele, Randbedingungen, Struktur, Laufzeitverhalten, Entscheidungen, Qualität, bekannte Risiken |
| [Testkonzept](Documentation/Testing/README.md) | Wie getestet wird und was kein Test abdeckt |
| [Bekannte Einschränkungen](Documentation/Architecture/11-technical-risks-and-technical-debt.md) | Das Register nennt sie mit Fundstelle und Schweregrad; hier steht bewusst keine Auswahl |

## Projekte

| Projekt | Inhalt |
| --- | --- |
| `TProg.StarWarsDan.App` | Startpunkt und Composition Root |
| `TProg.StarWarsDan.View` | Ansichten |
| `TProg.StarWarsDan.Mvvm` | ViewModels und die Bindungsquelle je Listeneintrag |
| `TProg.StarWarsDan.Core` | Domänenmodelle, die Berechnung der Kennzahlen und die Abstraktion des Datenzugriffs — die Naht, an der die Quelle getauscht wird |
| `TProg.StarWarsDan.Data.Swapi` | Konkrete Anbindung an die SWAPI |
| `TProg.StarWarsDan.Mvvm.Test` | Tests zu ViewModels, Domänenmodellen und Kennzahlen |
| `TProg.StarWarsDan.Data.Swapi.Test` | Tests zur Anbindung an die SWAPI |
| `TProg.StarWarsDan.Test` | Tests zu den Ansichten |

## Bauen und Testen

```
dotnet restore
dotnet format whitespace TProg.StarWarsDan.sln --verify-no-changes
dotnet build -c Debug --no-restore
dotnet test -c Debug --no-build
```

Eine Windows-Maschine ist erforderlich, weil die Anwendung auf WPF aufsetzt. Sie muss beim Testlauf
entsperrt sein: Die Tests zur Tabulatortaste brauchen ein aktives Fenster. Dieselben Schritte
laufen auf GitHub einmal je Nacht auf `main` in `Release` (`.github/workflows/nightly.yml`,
Framework-AD-38). Ein Pull Request startet dort nichts; er wird vor dem Merge lokal in `Debug` geprüft
(Framework-AD-46). Das Nightly prüft zusätzlich vor dem Restore, dass jedes Testprojekt in der Solution liegt, und
wird rot, wenn ein Testlauf null Tests ergibt. Ein neues Testprojekt braucht dafür
`<IsTestProject>true</IsTestProject>` in seiner `.csproj`.

Ein zusätzlicher Schritt für die Framework-Pakete ist nicht nötig: Sie liegen im Ordner `nuget/`
dieses Repos, und die `NuGet.config` im Wurzelverzeichnis zeigt relativ dorthin. Das Repo lässt sich
damit auf jeder Maschine wiederherstellen, ohne dass dort etwas eingerichtet sein muss.

## Lizenz

MIT — siehe [`LICENSE`](LICENSE).

---

# Hinweise zur Abgabe

*Der folgende Teil ist der ursprüngliche Inhalt dieser README aus dem Workshop-Kontext. Er
dokumentiert Entscheidungen, die sich nirgendwo sonst nachlesen lassen, und bleibt deshalb
unverändert erhalten. Nur die Laufzeitversion samt Link im letzten Abschnitt folgt der .NET-Version
des Repos.*

## Abweichungen von der Spezifikation

AK: Beim Klick auf eine Person wird ein modaler Dialog mit den folgenden Daten angezeigt.
-> Ich habe mich entschieden den Dialog über einen Doppelklick auf das Element anzuzeigen, da dies von der Bedienung intuitiver ist.

## Annahmen

- Mit der temporären Sicherung ist nur eine Sicherung gemeint, die nur für die Dauer des Programmlaufs besteht.

## Architekturhinweise

- Für den Austausch der API muss lediglich das Projekt TProg.StarWarsDan.Data.Swapi ausgetauscht werden gegen beispielsweise eine DB Implementierung.
- Für die Umsetzung des CLienten habe ich mein privates Framework verwendet. Bei Bedarf kann ich die Inhalte des Frameworks ebenfalls erläutern.

## Hinweise zum starten der Applikation ohne Visual Studio und installierten SDK

- .NET Desktop Runtime 11.0 herunterladen & installieren (https://dotnet.microsoft.com/en-us/download/dotnet/11.0)
