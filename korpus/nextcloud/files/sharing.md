---
id: nextcloud-files-sharing
titel: "File sharing"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# File sharing

Nextcloud-Benutzer können Dateien und Ordner freigeben. Mögliche Ziele sind:

* Öffentliche Links
* Benutzer
* Gruppen
* Kreise
* Talk Unterhaltungen
* Benutzer oder Gruppen auf Federated-Nextcloud-Servern

#### NOTE
Einige Optionen sind aufgrund der administrativen Konfiguration möglicherweise nicht verfügbar. Siehe Administrationsdokumentation <https://docs.nextcloud.com/server/latest/admin_manual/configuration_files/file_sharing_configuration.html> \_ für Details.

## Öffentliche Link-Freigaben

Sie können Dateien und Ordner über öffentliche Links freigeben.

Ein zufälliger 15-stelliger Token wird erstellt. Der Link sieht dann folgendermaßen aus: `https: //cloud.example.com/s/yxcFKRWBJqYYzp4`.

Für öffentliche *Ordner*-Freigaben stehen eine Reihe von Optionen zur Verfügung:

* **Schreibgeschützt** um das Anzeigen und Herunterladen zu ermöglichen
* **Hochladen und Bearbeiten erlauben**
* Mit **File drop** kann der Empfänger nur Dateien in einen Ordner hochladen, ohne die Dateien zu sehen, die sich bereits in diesem Ordner befinden.
* **Download verbergen** versteckt die Download-Buttons und die Rechtsklick-Optionen des Browsers um dem Empfänger das Herunterladen zu erschweren.
* **Passwortgeschützt**
* **Ablaufdatum setzen** deaktiviert die Freigabe automatisch
* **Notiz an Empfänger**
* **Freigabe aufheben** um die Freigabe rückgängig zu machen
* **Weiteren Link hinzufügen**, um mehrere öffentliche Links mit unterschiedlichen Rechten zu erstellen

Für öffentliche *Datei*-Freigaben können Sie die Bearbeitung der Datei mit einer der Nextcloud-Lösungen für kollaborative Bearbeitung erlauben:


#### NOTE
Password protection and file expiration are also propagated using Federated File Sharing
since Nextcloud 22.

## Interne Freigaben mit Benutzern und Gruppen

Bei der Freigabe für Benutzer, Gruppen, Kreise oder Mitglieder einer Talk-Unterhaltung sind die Rechte für die Dateien oder Ordnerinhalte einstellbar:


Als Empfänger einer Freigabe können Sie konfigurieren, ob Sie alle eingehenden Freigaben automatisch annehmen und zu Ihrem Stammordner hinzufügen lassen wollen, oder ob Sie jedes Mal gefragt werden wollen, ob Sie die Freigabe annehmen oder ablehnen wollen.


Um die Akzeptanzeinstellung anzupassen, gehen Sie zu **Einstellungen** > **Persönlich** > **Freigabe**:


#### WARNING
Wenn der Eigentümer eine freigegebene Datei oder einen freigegebenen Ordner umbenennt, wird der neue Name auf der Empfängerseite nicht angezeigt. Dies ist erforderlich, um zu verhindern, dass vorhandene Dateien oder Ordner auf der Empfängerseite überschrieben werden.

## Andere mit Zugriff

Um herauszufinden, ob eine Datei oder ein Ordner durch Freigabe einer übergeordneten Ordnerhierarchieebene für andere zugänglich ist, klicken Sie auf **Andere mit Zugriff** in der Registerkarte „Teilen“:


Die Liste zeigt alle Benutzer, Gruppen, Chats usw., auf die das aktuelle Objekt durch Freigabe eines übergeordneten Ordners in der Hierarchie Zugriff erhalten hat:


Klicken Sie auf die drei Punkte um:

* Wer die Freigabe erstellt hat
* Wo die Freigabe initiiert wurde (klicken Sie, um zu dem Ordner zu navigieren, sofern Sie dort Zugriff haben)
* die ursprüngliche Freigabe aufzuheben (nur für den Eigentümer der Freigabe möglich)

#### NOTE
Diese Informationen sind nur für den Eigentümer einer Datei / eines Ordners sichtbar oder für Empfänger mit dem Recht zum Weiterteilen.

# Federated shares

Federated-Freigaben ermöglichen es Ihnen, auf Dateifreigaben von entfernten Nextcloud-Servern zuzugreifen und somit ihre eigene Cloud aus unterschiedlichen Nextcloud-Servern zu erstellen. Sie können direkte Freigabelinks für Benutzer auf anderen Nextcloud-Servern erstellen.

## Creating a new federation share

Federated-Teilen ist standardmäßig aktiviert. Befolgen Sie diese Schritte, um eine neue Freigabe mit anderen Nextcloud- oder ownCloud-Servern zu erstellen:

Gehen Sie auf die Seite `Dateien` und klicken Sie auf das Teilen-Symbol bei der Datei oder dem Ordner, den Sie freigeben möchten. Geben Sie in der Seitenleiste den Benutzernamen und die URL des entfernten Benutzers in dieser Form ein: `<username>@<nc-server-url>`. In diesem Beispiel ist das `bob@cloud.example.com`:


Der Empfänger der Freigabe erhält in seiner Nextcloud eine Benachrichtigung, mit der er die eingehende Freigabe entweder annehmen oder ablehnen kann:


## Eine öffentliche Freigabe Ihrer Nextcloud hinzufügen

Nextcloud public link share pages offer an option to add that file or folder as a federated share
into your own Nextcloud instance.
Enter your `<username>@<nc-server-url>` as shown for outbound shares above:
