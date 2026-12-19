---
id: nextcloud-files-version-control
titel: "Versionskontrolle"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Versionskontrolle

Nextcloud supports a simple version control system for files. Versioning creates
backups of files which are accessible via the Versions tab on the Details
sidebar. This tab contains the history of the file where you can roll back a
file to any previous version. A new version is saved only if at least two minutes
have passed since the last version was created. Versions are stored in `data/[user]/files_versions`.


Klicken Sie auf den runden Pfeil auf der rechten Seite, um eine bestimmte Version einer Datei wiederherzustellen. Zum Herunterladen klicken Sie auf den Zeitstempel.

The versioning app expires old versions automatically to make sure that
you don’t run out of space. This pattern is used to delete
old versions:

* Für die erste Sekunde behält Nextcloud eine Version
* In den ersten 10 Sekunden behält Nextcloud eine Version alle 2 Sekunden
* In der ersten Minute behält Nextcloud eine Version alle 10 Sekunden
* Für die erste Stunde behält Nextcloud eine Version pro Minute
* Für die ersten 24 Stunden behält Nextcloud eine Version pro Stunde
* In den ersten 30 Tagen behält Nextcloud eine Version pro Tag
* Nach den ersten 30 Tagen behält Nextcloud eine Version pro Woche

Die Versionen werden jedes Mal nach diesem Muster angepasst, wenn eine neue Version erstellt wird.

Die Versionierungs-App verwendet niemals mehr als 50% des derzeit verfügbaren freien Speicherplatzes des Benutzers. Wenn die gespeicherten Versionen dieses Limit überschreiten, löscht Nextcloud die ältesten Versionen, bis das Speicherplatzlimit wieder erreicht wird.

## Benennung einer Version

Sie können einer Version einen Namen geben.


Wenn eine Version einen Namen hat, wird sie vom automatischen Ablaufprozess ausgeschlossen.

## Löschung einer Version

Sie können eine Version auch manuell löschen, ohne den automatischen Ablaufprozess abzuwarten.
