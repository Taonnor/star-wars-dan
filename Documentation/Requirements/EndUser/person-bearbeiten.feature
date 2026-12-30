# language: de

# Quelle: PB-02
@anwender @bearbeiten
Funktionalität: Eine Person bearbeiten
  Als jemand, der die Angaben einer Person korrigieren möchte,
  möchte ich sie in einem Dialog ändern und bestätigen oder verwerfen können,
  damit die Kennzahlen zu meinen geänderten Angaben passen, ohne dass ich etwas Falsches versehentlich übernehme.

  Grundlage:
    Angenommen die Anwendung ist gestartet und die Personen sind geladen

  @BEA-01
  Szenario: Den Dialog mit einem Doppelklick öffnen
    Wenn ich auf eine Person in der Liste doppelklicke
    Dann öffnet sich ein Dialog mit dem Titel "Person bearbeiten"
    Und der Dialog verlangt zuerst meine Antwort, bevor ich im Hauptfenster weiterarbeiten kann
    # Begründung: Ein Doppelklick ist von der Bedienung intuitiver als ein einfacher Klick (README, Abweichungen von der Spezifikation)

  @BEA-02
  Szenario: Ein einfacher Klick öffnet den Dialog nicht
    Wenn ich einmal auf eine Person in der Liste klicke
    Dann ist die Person ausgewählt
    Und es öffnet sich kein Dialog

  @BEA-03
  Szenario: Der Dialog zeigt die Angaben der Person
    Wenn ich den Dialog zu einer Person öffne
    Dann zeigt er die Beschriftungen "Name", "Größe", "Gewicht", "Geburtsjahr" und "Geschlecht"
    Und Name und Gewicht sind nur zum Lesen da
    Und Größe und Geburtsjahr sind Felder, in die ich tippen kann
    Und das Geschlecht ist eine Auswahl aus "weiblich" und "männlich"
    Und alle Angaben zeigen die aktuellen Werte der Person
    # Begründung: Die Werte "Female" und "Male" der Datenquelle sieht der Anwender nicht

  @BEA-04
  Szenario: Der Dialog bietet Bestätigen und Abbrechen an
    Wenn ich den Dialog zu einer Person öffne
    Dann bietet er die Schaltflächen "OK" und "Abbrechen" an, am rechten Rand
    # Herkunft: Dieses Verhalten kommt aus der Basis der Anwendung (dem Framework), nicht aus diesem Repo.
    # Seine Anforderungen: die Anforderungen zu Dialogen in `tprog-framework`

  @BEA-05
  Szenario: Änderungen mit "OK" übernehmen
    Angenommen die Personen sind 172 und 150 groß
    Und ich habe den Dialog zur ersten Person geöffnet
    Wenn ich die Größe auf 180 ändere und "OK" wähle
    Dann schließt sich der Dialog
    Und die Kopfzeile zeigt "Durchschnittliche Größe: 165"
    Und der Dialog zeigt beim nächsten Öffnen dieser Person die Größe 180
    # Begründung: Die Kennzahlen werden nach jeder Übernahme neu berechnet

  @BEA-06
  Szenario: Größe, Geburtsjahr und Geschlecht werden übernommen
    Wenn ich Größe, Geburtsjahr und Geschlecht ändere und "OK" wähle
    Dann gelten alle drei neuen Werte für die Person
    Und Name und Gewicht bleiben unverändert

  @BEA-07
  Szenario: Eine leere Größe wird zu 0
    Wenn ich das Feld Größe leere und "OK" wähle
    Dann gilt für die Person die Größe 0
    # Aus dem Code abgeleitet, am Bildschirm nicht geprüft: Ein geleertes Feld wird zu keinem Wert, und die Person übernimmt dann 0

  @BEA-08
  Szenario: Mit "Abbrechen" ändert sich nichts
    Wenn ich Werte ändere und "Abbrechen" wähle
    Dann schließt sich der Dialog
    Und die Person und die Kennzahlen bleiben unverändert

  @BEA-09 @wie-implementiert @einschraenkung
  Szenario: Abgebrochene Eingaben erscheinen beim erneuten Öffnen wieder
    Angenommen ich habe in den Dialog einer Person Werte getippt und "Abbrechen" gewählt
    Wenn ich den Dialog derselben Person erneut öffne, ohne zwischendurch eine andere Person auszuwählen
    Dann zeigt der Dialog meine getippten Werte
    Und die Person hat diese Werte nicht
    # Bekannte Einschränkung: Aus dem Code abgeleitet, am Bildschirm nicht geprüft. Der Dialog lädt seine Werte nur, wenn sich die Auswahl ändert.
    # Siehe Architekturkapitel 11, R-04.

  @BEA-10
  Szenariogrundriss: Ein Geburtsjahr, das keine Zahl ist, zählt nicht mit
    Angenommen die Geburtsjahre der Personen sind "19BBY" und "23BBY"
    Und ich habe den Dialog zur ersten Person geöffnet
    Wenn ich als Geburtsjahr "<Eingabe>" eintrage und "OK" wähle
    Dann schließt sich der Dialog
    Und die Kopfzeile zeigt "Durchschnittliches Geburtsjahr: 23"
    Und der Dialog zeigt beim nächsten Öffnen dieser Person das Geburtsjahr "<Eingabe>"
    # Begründung: Das Geburtsjahr ist freier Text, auch die Datenquelle liefert "unknown"

    Beispiele:
      | Eingabe |
      | abc     |
      | 19ABY   |
      |         |

  @BEA-11 @wie-implementiert
  Szenario: Ein Doppelklick ohne ausgewählte Person öffnet den Dialog trotzdem
    Angenommen ich habe noch keine Person ausgewählt
    Wenn ich in die Liste doppelklicke
    Dann öffnet sich der Dialog ohne Namen und ohne Größe und Geburtsjahr
    Und "OK" ändert keine Person
    # Siehe Architekturkapitel 11, R-12.

  @BEA-12
  Szenario: Änderungen gelten nur, solange die Anwendung läuft
    Angenommen ich habe die Größe einer Person geändert und mit "OK" bestätigt
    Wenn ich die Anwendung beende und neu starte
    Dann zeigt die Person wieder die Größe, die die Datenquelle liefert
    # Begründung: Mit der temporären Sicherung ist nur eine Sicherung für die Dauer des Programmlaufs gemeint (README, Annahmen)

  @BEA-13
  Szenario: Das Geschlecht im Dialog lesen
    Wenn ich den Dialog zu einer Person öffne und die Auswahl beim Geschlecht aufklappe
    Dann steht helle Schrift auf dunklem Grund, im Feld und in der aufgeklappten Liste
    # Herkunft: Das Aussehen des Auswahlfelds kommt aus der Basis der Anwendung (dem Framework), nicht aus diesem Repo.
    # Seine Anforderungen: ERS-22 in `tprog-framework`

  @BEA-14
  Szenario: Im Dialog mit der Tabulatortaste nie auf einer unsichtbaren Stelle landen
    Angenommen ich habe den Dialog zu einer Person geöffnet
    Wenn ich mit der Tabulatortaste durch den Dialog gehe
    Dann sehe ich an jeder Stelle, wo ich bin
    # Herkunft: Der sichtbare Fokus kommt aus der Basis der Anwendung (dem Framework), nicht aus diesem Repo.
    # Seine Anforderungen: ERS-32 in `tprog-framework`
