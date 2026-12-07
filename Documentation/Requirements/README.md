# Anforderungen

Was ein Anwender von dieser Anwendung erwartet — beschrieben als Gherkin-Szenarien, in deutscher
Sprache, aus der Sicht dessen, der die Star-Wars-Personen ansieht und bearbeitet.

**Abgrenzung:** Hier steht *was* erwartet wird, nicht *wie* es gebaut ist. Keine Klassen, keine
Technologien, keine Dateipfade. Alles Technische — Struktur, Abläufe, Entscheidungen, bekannte
Risiken — steht in der [Architekturdokumentation](../Architecture/README.md). Wo ein Szenario eine
Einschränkung benennt, verweist es dorthin auf den Eintrag, der sie erklärt.

## Nutzergruppen

| Ordner | Tag | Blickwinkel |
| --- | --- | --- |
| [`EndUser/`](EndUser/) | `@anwender` | Startet die Anwendung, sieht die Liste und die Kennzahlen, öffnet eine Person zum Bearbeiten — und beurteilt, ob das Gezeigte stimmt |

**Es gibt bewusst nur eine Gruppe.** Die Anwendung ist ein eigenständiges Workshop-Beispiel und
keine Bibliothek: Es gibt kein Paket und keinen fremden Code, der etwas einbindet, und damit
niemanden, der das System als Entwickler beurteilen würde. Es gibt auch nichts zu verwalten — keine
Einstellungen, keine Kommandozeile, keine Datei, die die Anwendung liest —, also keine
Administration mit eigenem Maßstab. Der Tausch der Datenquelle ist ein Thema der Architektur
([Kapitel 9](../Architecture/09-architecture-decisions.md)), keine Nutzergruppe.

## Die Szenarien

### EndUser

| Datei | Thema |
| --- | --- |
| [`start-und-laden.feature`](EndUser/start-und-laden.feature) | Startbildschirm und Hauptfenster, das Füllen der Liste, die Mindestgröße, dass nur die erste Antwortseite gelesen wird |
| [`personenliste-und-kennzahlen.feature`](EndUser/personenliste-und-kennzahlen.feature) | Die Liste mit den Namen und die drei Kennzahlen der Kopfzeile samt ihren Rechenregeln |
| [`person-bearbeiten.feature`](EndUser/person-bearbeiten.feature) | Den Dialog öffnen, Werte ändern, mit „OK“ übernehmen oder mit „Abbrechen“ verwerfen |
| [`fehler-und-beenden.feature`](EndUser/fehler-und-beenden.feature) | Fehlermeldungen beim Start, beim Anzeigen und beim Beenden, das ordentliche Beenden |

## Quelle

Jedes Feature nennt, woraus es folgt: einen Eintrag des [Product Brief](../Product/README.md). Die
Zeile steht im Kommentarblock direkt über den Feature-Tags:

```
# Quelle: PB-02
@anwender @start
Funktionalität: ...
```

Mehrere Kennungen stehen durch Komma getrennt. Einen Test, der die Quelle prüft, gibt es hier nicht.

## Tags

| Tag | Bedeutung |
| --- | --- |
| `@anwender` | Nutzergruppe: wer die Anwendung benutzt |
| `@start`, `@personenliste`, `@bearbeiten`, `@fehler` | Themengebiet |
| `@wie-implementiert` | Beschreibt das heutige Verhalten, nicht das gewünschte |
| `@einschraenkung` | Bekannte Einschränkung; die Begründung steht in [Architekturkapitel 11](../Architecture/11-technical-risks-and-technical-debt.md) |

Ein Modul-Tag gibt es nicht: Die Anwendung ist ein einziges System. Kennungen je Szenario gibt es
nicht, weil es keine Rückverfolgung bis zu einem Test gibt (siehe Status).

## Herkunft aus dem Framework

Einzelnes Verhalten — die Schaltflächen des Dialogs, die Fehlermeldung eines nicht behandelten
Fehlers — liefert das Framework, auf dem die Anwendung aufbaut, nicht dieses Repo. Das Szenario
beschreibt es trotzdem, weil der Anwender es hier erlebt, und trägt einen Kommentar `# Herkunft:`
mit dem Link auf die Anforderungen des Frameworks.

## Status

**Diese Anforderungen wurden aus dem Bestand rekonstruiert**, nicht vorab geschrieben. Sie
beschreiben, was die Anwendung heute tut — einschließlich der Stellen, an denen das erkennbar nicht
das Gewollte ist. Solche Stellen tragen `@wie-implementiert`, oft zusammen mit `@einschraenkung`,
und werden nicht als Ziel ausgegeben. Wo ein Verhalten nur aus dem Code abgeleitet und nicht am
laufenden Fenster geprüft ist, sagt das ein Kommentar im Szenario.

**Die Szenarien werden nicht ausgeführt.** Es gibt keine Verknüpfung zwischen den Feature-Files und
dem Testprojekt; die vorhandenen Tests prüfen einzelne ViewModels und den Datenzugriff, nicht die
hier beschriebenen Abläufe. Welche Teile von Tests berührt werden und wo die Lücken liegen, steht in
[Architekturkapitel 10](../Architecture/10-quality-requirements.md) und im
[Testkonzept](../Testing/README.md).
