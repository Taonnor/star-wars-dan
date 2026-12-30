# language: de

# Quelle: PB-02
@anwender @start
Funktionalität: Die Anwendung starten und die Personen laden
  Als jemand, der die Anwendung zum Ansehen der Star-Wars-Personen öffnet,
  möchte ich, dass das Fenster sofort erscheint und sich mit den Personen füllt, sobald die Datenquelle geantwortet hat,
  damit ich nicht vor einem leeren Bildschirm warten muss und sehe, dass die Anwendung arbeitet.

  Grundlage:
    Angenommen die Datenquelle der Star-Wars-Personen (SWAPI) ist erreichbar

  @STA-01
  Szenario: Die Anwendung starten
    Wenn ich die Anwendung starte
    Dann erscheint zuerst ein Startbildschirm
    Und er zeigt den Namen "StarWarsDan"
    Und das Hauptfenster erscheint mit dem Titel "StarWarsDan"
    Und der Startbildschirm schließt sich, sobald das Hauptfenster gezeichnet ist
    Und das Hauptfenster ist das aktive Fenster
    # Begründung: Der Startbildschirm schließt sich, wenn das Fenster gezeichnet ist, nicht erst, wenn die Personen geladen sind
    # Herkunft: Der Startbildschirm kommt aus der Basis der Anwendung (dem Framework), nicht aus diesem Repo.
    # Seine Anforderungen: STA-01 in `tprog-framework`

  @STA-02
  Szenario: Die Personen erscheinen, sobald die Datenquelle geantwortet hat
    Angenommen die Anwendung ist gestartet
    Wenn die Datenquelle geantwortet hat
    Dann zeigt die Liste die Namen der Personen, die sie geliefert hat
    Und die Kopfzeile zeigt die drei Kennzahlen zu diesen Personen
    # Begründung: Das Fenster erscheint zuerst und füllt sich danach, damit es sofort da ist

  @STA-03 @wie-implementiert
  Szenario: Bis die Datenquelle geantwortet hat, ist die Liste leer
    Angenommen die Anwendung ist gestartet
    Und die Datenquelle hat noch nicht geantwortet
    Dann ist die Liste leer
    Und die Kopfzeile zeigt für Größe und Geburtsjahr jeweils 0
    Und die Angabe zum Verhältnis weiblich / männlich fehlt samt Beschriftung
    # Aus dem Code abgeleitet, am Bildschirm nicht geprüft: Solange die Liste leer ist, werden die Kennzahlen nicht berechnet

  @STA-04 @wie-implementiert @einschraenkung
  Szenario: Es wird nur die erste Antwortseite der Datenquelle gelesen
    Angenommen die Datenquelle liefert ihre Personen auf mehreren Seiten
    Wenn die Anwendung die Personen lädt
    Dann zeigt die Liste nur die Personen der ersten Seite
    Und die weiteren Seiten werden nie angefordert
    # Bekannte Einschränkung: Der Verweis auf die nächste Seite wird gelesen, aber nicht verfolgt.
    # Siehe Architekturkapitel 11, R-03.

  @STA-05
  Szenario: Der Inhalt des Hauptfensters hat eine Mindestgröße
    Wenn das Hauptfenster angezeigt wird
    Dann nimmt sein Inhalt mindestens 640 mal 320 Einheiten ein
    # Nicht ermittelt: Ob sich das Fenster selbst darunter verkleinern lässt, hängt von seiner Hülle ab, die nicht aus diesem Repo stammt.
