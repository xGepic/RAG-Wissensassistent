---
id: nextcloud-groupware-sync-kde
titel: "Synchronisierung mit KDE Kontakt"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Synchronisierung mit KDE Kontakt

KOrganizer, Kalender und KAddressBook können Ihre Kalender, Kontakte sowie Aufgaben mit einem Nextcloud-Server synchronisieren.

Führen Sie die folgenden Schritte aus, je nachdem, ob Sie KOrganizer oder Kalender verwenden:

In KOrganizer:

1. Open KOrganizer and in the **Calendar** list on the left right-click and choose `Add Calendar`:

1. In der angezeigten Liste von Quellen `DAV groupware resource` auswählen:


In Kalendar:

1. Öffnen Sie Kalendar und öffnen Sie in der Menüleiste die Einstellungen und wählen Sie dann `Kalenderquellen` -> `Kalender hinzufügen`:

1. In der angezeigten Liste von Quellen `DAV groupware resource` auswählen:


In KOrganizer und Kalendar:

1. Enter your username. As password, you need to generate an app-password/token ([Learn more](../session_management.md#managing-devices)):

1. Wählen Sie `Nextcloud` als Groupware-Server-Option:

1. Tragen Sie die URL des Nextcloud-Servers und, falls notwendig, den Installationspfad ein (alles nach dem ersten /, zum Beispiel `mynextcloud` in `https://exampe.com/mynextcloud`). Dann auf Weiter klicken:

1. Sie können jetzt die Verbindung testen, was bei der ersten Verbindung etwas dauern kann. Wenn es nicht funktioniert, können Sie zurückgehen und es mit anderen Einstellungen ausprobieren.

1. Wählen Sie einen Namen für diese Quelle, zum Beispiel `Arbeit` oder `Zuhause`. Standardmäßig werden CalDAV (Kalender) und CardDAV (Kontakte) synchronisiert:


#### NOTE
Sie können ein manuelles Aktualisierungsintervall für Ihre Kalender und Kontakte festlegen. Standardmäßig liegt dieses Intervall bei 5 Minuten und sollte für die meisten Szenarien geeignet sein. Wenn Sie einen neuen Termin erstellen, wird dieser unmittelbar mit Nextcloud synchronisiert. Wenn Sie dies ändern möchten, um Energie zu sparen oder Ihr mobiles Datenkontingent zu schonen, können Sie die Einstellung so ändern, dass Sie eine Aktualisierung über einen Rechtsklick auf das entsprechende Element in der Kalenderliste anstoßen können.

1. Nach einigen Sekunden bis Minuten, je nach Internetverbindung, finden Sie Ihre Kalender und Kontakte in den KDE-Kontakt-Anwendungen KOrganizer, Kalender und KAddressBook sowie im Plasma-Kalender-Applet:
