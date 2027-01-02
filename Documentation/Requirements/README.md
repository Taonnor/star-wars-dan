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

Jedes Feature nennt, woraus es folgt: einen Eintrag der [Gründe](../Product/gruende.md), die aus dem
[Product Brief](../Product/README.md) gezogen sind. Die Zeile steht im Kommentarblock direkt über den Feature-Tags:

```
# Quelle: PB-02
@anwender @start
Funktionalität: ...
```

Mehrere Kennungen stehen durch Komma getrennt. Einen Test, der die Quelle prüft, gibt es hier nicht.

## Kennungen

Jedes Szenario trägt als ersten Tag eine Kennung aus dem Kürzel seiner Datei und einer
zweistelligen Nummer, etwa `@BEA-02`. Über sie finden Szenario, Test und Commit zueinander.

- Eine Kennung wird nie neu vergeben. Ein neues Szenario bekommt die Nummer nach der höchsten
  vergebenen, gleich wo es in der Datei steht; fällt eines weg, bleibt seine Nummer verbraucht.
- Ein geändertes Szenario behält seine Kennung.
- Ein Szenariogrundriss hat eine Kennung für alle seine Beispiele.
- Wer eine Kennung vergibt, zieht die Tabelle im selben Commit nach. Eine neue Datei bekommt ein
  neues Kürzel aus drei Großbuchstaben.

Einen Test, der die Kennungen gegen die Tabelle prüft, gibt es hier nicht.

| Kürzel | Datei | Höchste vergebene Nummer |
| --- | --- | --- |
| `STA` | [`EndUser/start-und-laden.feature`](EndUser/start-und-laden.feature) | 5 |
| `LIS` | [`EndUser/personenliste-und-kennzahlen.feature`](EndUser/personenliste-und-kennzahlen.feature) | 16 |
| `BEA` | [`EndUser/person-bearbeiten.feature`](EndUser/person-bearbeiten.feature) | 14 |
| `FEH` | [`EndUser/fehler-und-beenden.feature`](EndUser/fehler-und-beenden.feature) | 6 |

## Tags

| Tag | Bedeutung |
| --- | --- |
| `@STA-01` und weitere | Kennung des Szenarios, immer der erste Tag (siehe Kennungen) |
| `@anwender` | Nutzergruppe: wer die Anwendung benutzt |
| `@start`, `@personenliste`, `@bearbeiten`, `@fehler` | Themengebiet |
| `@wie-implementiert` | Beschreibt das heutige Verhalten, nicht das gewünschte |
| `@einschraenkung` | Bekannte Einschränkung; die Begründung steht in [Architekturkapitel 11](../Architecture/11-technical-risks-and-technical-debt.md) |

Ein Modul-Tag gibt es nicht: Die Anwendung ist ein einziges System.

## Herkunft aus dem Framework

Einzelnes Verhalten — die Schaltflächen des Dialogs, die Fehlermeldung eines nicht behandelten
Fehlers — liefert das Framework, auf dem die Anwendung aufbaut, nicht dieses Repo. Das Szenario
beschreibt es trotzdem, weil der Anwender es hier erlebt, und trägt einen Kommentar `# Herkunft:`,
der die Anforderungen des Frameworks nennt.

## Status

**Diese Anforderungen wurden aus dem Bestand rekonstruiert**, nicht vorab geschrieben. Sie
beschreiben, was die Anwendung heute tut — einschließlich der Stellen, an denen das erkennbar nicht
das Gewollte ist. Solche Stellen tragen `@wie-implementiert`, oft zusammen mit `@einschraenkung`,
und werden nicht als Ziel ausgegeben. Wo ein Verhalten nur aus dem Code abgeleitet und nicht am
laufenden Fenster geprüft ist, sagt das ein Kommentar im Szenario.

**Die Szenarien werden nicht ausgeführt.** Die Feature-Files sind nicht an die Testprojekte gebunden;
ein Test, der ein ganzes Szenario prüft, nennt nur dessen Kennung. Die vorhandenen Tests prüfen die
ViewModels, die Kennzahlen, das Lesen des Geburtsjahrs, den Datenzugriff und an den Ansichten den sichtbaren
Tastaturfokus, die Lesbarkeit des Geschlechts und einzelne angezeigte Angaben. Dem Bearbeiten einer Person folgen sie
weitgehend, dem Starten und Beenden kaum. Welche Teile von Tests berührt werden und wo die Lücken liegen, steht in
[Architekturkapitel 10](../Architecture/10-quality-requirements.md) und im
[Testkonzept](../Testing/README.md).
