---
id: nextcloud-files-large-file-upload
titel: "Große Dateien hochladen"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Große Dateien hochladen

Beim Hochladen von Dateien über den Web-Client ist Nextcloud beschränkt durch die Konfiguration von PHP und Apache. Standardmäßig ist PHP für Uploads von nur 2 Megabyte eingestellt. Weil diese Grenze nicht immer sinnvoll ist, empfehlen wir, dass Ihre Nextcloud-Administration die entsprechenden Variablen in Nextcloud nach oben anpasst auf Werte, die für die Benutzer geeignet sind.

Die Änderung bestimmter Nextcloud-Variablen ist nur mit Administrations-Zugang möglich. Wenn Sie höhere Upload-Obergrenzen brauchen als voreingestellt (oder von Ihrer Administration gesetzt):

* Bitten Sie Ihre Administration, diese Werte zu erhöhen.
* Refer to the [Administration Documentation](https://docs.nextcloud.com/server/latest/admin_manual/configuration_files/big_file_upload_configuration.html)
  for guidance on managing file upload size limits.
