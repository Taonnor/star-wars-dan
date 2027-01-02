# language: de

# Quelle: PB-02
@anwender @personenliste
Funktionalität: Die Personenliste und ihre Kennzahlen ansehen
  Als jemand, der die Star-Wars-Personen ansehen möchte,
  möchte ich die Namen in einer Liste und über der Liste drei Kennzahlen zu allen Personen sehen,
  damit ich auf einen Blick einen Überblick über den Bestand bekomme.

  Grundlage:
    Angenommen die Anwendung ist gestartet und die Personen sind geladen

  @LIS-01
  Szenario: Die Liste zeigt je Person den Namen
    Dann zeigt die Liste je Person eine Zeile mit dem Namen
    Und die Zeile zeigt keine weiteren Angaben
    Und die Zeile unter dem Mauszeiger ist farblich hervorgehoben
    Und die ausgewählte Zeile ist in einer anderen Farbe hervorgehoben
    # Herkunft: Die Hervorhebung der Zeilen kommt aus der Basis der Anwendung (dem Framework), nicht aus diesem Repo.
    # Seine Anforderungen: ERS-24 in `tprog-framework`

  @LIS-02 @wie-implementiert
  Szenario: Die Liste hat die Reihenfolge der Datenquelle
    Dann stehen die Personen in der Reihenfolge, in der die Datenquelle sie geliefert hat
    Und es gibt keine Sortierung, keine Suche und keinen Filter

  @LIS-03
  Szenario: Die Kopfzeile nennt drei Kennzahlen
    Dann zeigt die Kopfzeile über der Liste "Durchschnittliche Größe:", "Durchschnittliches Geburtsjahr:" und "Verhältnis weiblich / männlich:", jeweils mit ihrem Wert

  @LIS-04
  Szenario: Die durchschnittliche Größe ist der Mittelwert aller Größen
    Angenommen die Personen sind 172 und 150 groß
    Dann zeigt die Kopfzeile "Durchschnittliche Größe: 161"

  @LIS-05
  Szenario: Zahlen erscheinen mit Dezimalkomma
    Angenommen die Personen sind 172 und 151 groß
    Dann zeigt die Kopfzeile "Durchschnittliche Größe: 161,5"
    # Begründung: Die Oberfläche ist deutsch, die Zahlen folgen dem deutschen Format

  @LIS-06
  Szenario: Das durchschnittliche Geburtsjahr rechnet ohne die Endung BBY
    Angenommen die Geburtsjahre der Personen sind "19BBY" und "23BBY"
    Dann zeigt die Kopfzeile "Durchschnittliches Geburtsjahr: 21"

  @LIS-07
  Szenario: Unbekannte Geburtsjahre zählen nicht mit
    Angenommen die Geburtsjahre der Personen sind "19BBY", "23BBY" und "unknown"
    Dann zeigt die Kopfzeile "Durchschnittliches Geburtsjahr: 21"

  @LIS-08
  Szenario: Ein Geburtsjahr mit Nachkommastelle zählt mit seinem Wert
    Angenommen die Geburtsjahre der Personen sind "41.9BBY" und "19,1BBY"
    Dann zeigt die Kopfzeile "Durchschnittliches Geburtsjahr: 30,5"
    # Begründung: Die Datenquelle schreibt einen Punkt, der Anwender tippt ein Komma; beides gilt, unabhängig von den Regionaleinstellungen des Rechners

  @LIS-09
  Szenario: Ein fehlendes oder nicht lesbares Geburtsjahr zählt nicht mit
    Angenommen die Datenquelle liefert die Geburtsjahre "19BBY", "23BBY", "abc" und eines ist leer
    Dann zeigt die Kopfzeile "Durchschnittliches Geburtsjahr: 21"

  @LIS-10
  Szenario: Keine Person hat ein bekanntes Geburtsjahr
    Angenommen die Geburtsjahre aller Personen sind "unknown"
    Dann zeigt die Kopfzeile "Durchschnittliches Geburtsjahr: 0"

  @LIS-11
  Szenario: Das Verhältnis nennt weiblich vor männlich
    Angenommen eine Person ist weiblich und zwei sind männlich
    Dann zeigt die Kopfzeile "Verhältnis weiblich / männlich: 1:2"
    # Begründung: Die Reihenfolge der Zahlen entspricht der Beschriftung, weiblich zuerst

  @LIS-12
  Szenario: Das Verhältnis ist ein gekürzter Bruch
    Angenommen zwei Personen sind weiblich und vier sind männlich
    Dann zeigt die Kopfzeile "Verhältnis weiblich / männlich: 1:2"

  @LIS-13 @wie-implementiert @einschraenkung
  Szenario: Ein unbekanntes Geschlecht zählt als weiblich
    Angenommen die Datenquelle liefert eine Person mit dem Geschlecht "n/a"
    Dann zählt die Person im Verhältnis als weiblich
    Und der Bearbeitungsdialog zeigt für sie "weiblich"
    # Bekannte Einschränkung: Es gibt nur die Werte weiblich und männlich; alles andere wird weiblich.
    # Siehe Architekturkapitel 11, R-02.

  @LIS-14 @wie-implementiert @einschraenkung
  Szenario: Eine fehlende oder nicht lesbare Größe zählt als 0
    Angenommen die Datenquelle liefert für eine Person die Größe "unknown"
    Dann geht ihre Größe als 0 in den Mittelwert ein
    # Bekannte Einschränkung: Das Gewicht wird ebenso behandelt.
    # Siehe Architekturkapitel 11, R-05.

  @LIS-16
  Szenario: Größe und Gewicht gelten so, wie die Datenquelle sie schreibt
    Angenommen die Datenquelle liefert für eine Person die Größe "172.5" und das Gewicht "1,358"
    Dann gilt für die Person die Größe 172,5 und das Gewicht 1358
    # Begründung: Die Datenquelle trennt Nachkommastellen mit Punkt und Tausender mit Komma; das gilt unabhängig von den Regionaleinstellungen des Rechners

  @LIS-15
  Szenario: Im Hauptfenster mit der Tabulatortaste nie auf einer unsichtbaren Stelle landen
    Wenn ich mit der Tabulatortaste durch das Hauptfenster gehe
    Dann sehe ich an jeder Stelle, wo ich bin
    # Herkunft: Der sichtbare Fokus kommt aus der Basis der Anwendung (dem Framework), nicht aus diesem Repo.
    # Seine Anforderungen: ERS-32 in `tprog-framework`
