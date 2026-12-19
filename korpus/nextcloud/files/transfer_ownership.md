---
id: nextcloud-files-transfer-ownership
titel: "Transfer ownership"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Transfer ownership

Users can transfer the ownership of files and folders to other users. Sharing
settings and permissions for transferred files and folders will also be transferred
to the new owner.

1. Navigate to *Settings* > *Sharing*.
2. Klicken Sie im Abschnitt *Dateien* auf *Datei oder Ordner zum Übertragen auswählen*. Es öffnet sich eine Dateiauswahl, die alle Dateien und Ordner im Konto des Benutzers anzeigt.
3. Wählen Sie eine Datei oder einen Ordner aus und klicken Sie auf *Auswählen*. Der ausgewählte Datei- oder Ordnername wird angezeigt.
4. Klicken Sie auf  *Ändern*, um die Auswahl zu ändern, falls erforderlich.
5. Wählen Sie einen neuen Eigentümer, indem Sie den Namen in das Suchfeld neben „Neuer Eigentümer“ eintippen.
6. Klicken Sie auf  *Übertragen*.

   #### NOTE
   Die automatische Vervollständigung oder Auflistung des Benutzernamens kann durch die Konfiguration Ihrer Nextcloud eingeschränkt sein. Weitere Informationen finden Sie in der Administrations-Dokumentation <https://docs.nextcloud.com/server/latest/admin_manual/configuration_files/file_sharing_configuration.html> \_.
7. Der Ziel-Benutzer erhält eine Benachrichtigung mit der Anfrage, ob der Transfer bestätigt oder ablehnt werden soll.
   ![File transfer acceptance notification](images/transfer_ownership-accept.png)
8. Wenn akzeptiert, findet der Zielbenutzer die übertragenen Dateien und Ordner in seinem Stammverzeichnis in einem Ordner namens  *Übertragen von [Benutzer] am [Zeitstempel]*.
9. Der Benutzer wird durch eine Benachrichtigung über die Annahme oder Ablehnung informiert.
