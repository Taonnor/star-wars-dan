# language: de

# Quelle: PB-02
@anwender @fehler
Funktionalität: Fehler erfahren und die Anwendung beenden
  Als jemand, der die Anwendung benutzt,
  möchte ich erfahren, wenn etwas schiefgeht, und die Anwendung ordentlich beenden können,
  damit ich nicht glaube, sie liefe noch, und den Grund weitergeben kann.

  @FEH-01
  Szenario: Die Datenquelle ist beim Start nicht erreichbar
    Angenommen die Datenquelle der Star-Wars-Personen (SWAPI) ist nicht erreichbar oder antwortet mit einem Fehler
    Wenn ich die Anwendung starte
    Dann sehe ich die Meldung "Beim Starten der Anwendung ist ein Fehler aufgetreten: " mit dem Grund
    Und die Anwendung beendet sich erst, nachdem ich die Meldung geschlossen habe
    Und sie beendet sich mit dem Fehlercode -1
    # Begründung: Wenn noch kein Hauptfenster offen ist, würde das Schließen der Meldung die Anwendung sonst mit dem Code 0, also scheinbar fehlerfrei, beenden

  @FEH-02 @wie-implementiert
  Szenario: Beim Ladefehler ist das Hauptfenster schon zu sehen
    Angenommen die Datenquelle ist nicht erreichbar
    Wenn ich die Anwendung starte
    Dann ist das Hauptfenster mit leerer Liste zu sehen, während die Meldung erscheint
    # Nicht ermittelt: Ob der Startbildschirm dann noch offen ist, hängt davon ab, ob das Fenster schon gezeichnet ist.

  @FEH-03
  Szenario: Ein Fehler beim Anzeigen des Fensters
    Angenommen beim Schließen des Startbildschirms oder beim Aktivieren des Hauptfensters tritt ein Fehler auf
    Dann sehe ich die Meldung "Beim Anzeigen des Fensters ist ein Fehler aufgetreten: " mit dem Grund
    Und die Anwendung beendet sich erst, nachdem ich die Meldung geschlossen habe, mit dem Fehlercode -1

  @FEH-04
  Szenario: Ein nicht behandelter Fehler während der Arbeit
    Angenommen die Anwendung läuft
    Wenn ein Fehler auftritt, den sie nicht behandelt
    Dann sehe ich eine Fehlermeldung, die den Grund nennt
    Und sie erscheint im Aussehen der Anwendung
    # Herkunft: Dieses Verhalten kommt aus der Basis der Anwendung (dem Framework), nicht aus diesem Repo.
    # Seine Anforderungen: die Anforderungen zu unerwarteten Fehlern in `tprog-framework`
    # Nicht ermittelt: Was geschieht, bevor die Anwendung ihr Aussehen geladen hat, liegt ebenfalls dort.

  @FEH-05
  Szenario: Die Anwendung ordentlich beenden
    Wenn ich das Hauptfenster mit seiner Schließen-Schaltfläche schließe
    Dann beendet sich die Anwendung mit dem Code 0

  @FEH-06
  Szenario: Ein Fehler beim Beenden
    Angenommen beim Beenden der Anwendung tritt ein Fehler auf
    Dann sehe ich ein Meldungsfenster mit dem Titel "Fehler" und dem Fehlersymbol
    Und es nennt "Beim Beenden der Anwendung ist ein Fehler aufgetreten: " mit dem Grund
    Und es bietet die Schaltfläche "OK" an
    # Begründung: Es ist ein einfaches Meldungsfenster und nicht der Dialog der Anwendung, weil dessen Grundlage beim Beenden schon freigegeben wird
