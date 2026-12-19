---
id: nextcloud-files-federated-cloud-sharing
titel: "Using federation shares"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Using federation shares

Federation-Freigaben ermöglichen es Ihnen, auf Dateifreigaben von entfernten Nextcloud-Servern zuzugreifen und somit ihre eigene Cloud aus unterschiedlichen Nextcloud-Servern zu erstellen. Sie können direkte Freigabelinks für Benutzer auf anderen Nextcloud-Servern erstellen.

## Creating a new federation share

Federation-Freigaben sind bei neuen oder aktualisierten Nextcloud-Installationen standardmäßig aktiviert. Befolgen Sie diese Schritte, um eine neue Freigabe mit anderen Nextcloud- oder ownCloud 9+-Servern zu erstellen:

1. Gehen Sie auf Ihre `Dateien`-Seite und klicken Sie auf das **Teilen**-Symbol bei der Datei oder dem Ordner, die Sie freigeben möchten. Geben Sie in der Seitenleiste den Benutzernamen und die URL des entfernten Benutzers in dieser Form ein: `<username>@<oc-server-url>`. Das Formular bestätigt automatisch die von Ihnen eingegebene Adresse und kennzeichnet sie als „entfernt“. Klicken Sie auf die Beschriftung.
   ![image](images/direct-share-1.png)
2. When your local Nextcloud server makes a successful connection with the remote
   Nextcloud server you will see a confirmation. Your only share option is **Can edit**.

Click the **Share** button anytime to see who you have shared your file with. Remove
your linked share anytime by clicking the trash can icon. This only unlinks the
share, and does not delete any files.

## Creating a new federated cloud share via email

Verwenden Sie diese Methode, wenn Sie mit Benutzern von ownCloud 8.x oder älter teilen.

If you do not know the username or URL, you can have Nextcloud create
the link for you and email it to your recipient.


When your recipient receives your email they will have to take a number of
steps to complete the share link. First they must open the link you sent them in
a web browser, and then click the **Add to your Nextcloud** button.


Die Schaltfläche **Zu Ihrer Nextcloud hinzufügen** ändert sich zu einem Formularfeld. Der Empfänger muss die URL seines Nextcloud- oder ownCloud-Servers in dieses Feld eingeben und zur Bestätigung die Enter-Taste drücken oder das Pfeil-Symbol anklicken.


Als Nächstes sieht der Empfänger eine Bestätigungsabfrage. Hier muss auf die Schaltfläche **Entfernte Freigabe hinzufügen** gedrückt werden und der Vorgang ist abgeschlossen.

Sie können jederzeit die Freigabe über einen Klick auf das Papierkorb-Symbol entfernen. Dies entfernt lediglich die Freigabe, es werden keine Dateien gelöscht.
