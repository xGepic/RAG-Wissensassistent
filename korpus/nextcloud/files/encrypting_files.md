---
id: nextcloud-files-encrypting-files
titel: "Verwendung serverseitiger Verschlüsselung"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Verwendung serverseitiger Verschlüsselung

Nextcloud enthält eine serverseitige Verschlüsselungs-App. Sobald diese von Ihrem Nextcloud-Administrator aktiviert wurde, werden alle Ihre Nextcloud-Datendateien automatisch auf dem Server verschlüsselt. Die Verschlüsselung gilt serverweit. Wenn sie aktiviert ist, können Sie Ihre Dateien nicht mehr unverschlüsselt lassen. Sie müssen nichts weiter tun, da Ihr Nextcloud-Login als Passwort für Ihren individuellen privaten Verschlüsselungsschlüssel dient. Melden Sie sich einfach ab und wieder an und verwalten und teilen Sie Ihre Dateien wie gewohnt. Ihr Passwort können Sie jederzeit ändern.

Der Hauptzweck besteht darin, Dateien auf entfernten Speicherdiensten, die mit Ihrem Nextcloud-Server verbunden sind, zu verschlüsseln. Dies ist eine einfache Möglichkeit, Ihre Dateien auf entfernten Speichergeräten zu schützen. Sie können Ihre entfernten Dateien wie gehabt über Nextcloud teilen, aber Sie können Ihre verschlüsselten Dateien nicht direkt über den entfernten Dienst teilen, da die Schlüssel auf Ihrem Nextcloud-Server gespeichert und niemals an externe Anbieter weitergegeben werden.

If your Nextcloud server is not connected to any remote storage services, then
it is better to use some other form of encryption such as file-level or whole
disk encryption. Because the keys are kept on your Nextcloud server, it is
possible for your Nextcloud administrator to access your unencrypted files, and if the server is
compromised the intruder may get access to your files. (Read
[Encryption in Nextcloud](https://nextcloud.com/blog/encryption-in-nextcloud/)
to learn more.)

## Verschlüsselungs-FAQ

### Wie kann die Verschlüsselung deaktiviert werden?

Die einzige Möglichkeit, die Verschlüsselung zu deaktivieren, besteht darin, das Skript [„decrypt all“](https://docs.nextcloud.com/server/latest/admin_manual/occ_command.html#encryption-label) auszuführen, dass alle Dateien entschlüsselt und die Verschlüsselung deaktiviert.

### Ist es möglich, die Verschlüsselung mit dem Wiederherstellungsschlüssel zu deaktivieren?

Ja, *wenn* jeder Benutzer den [Wiederherstellungsschlüssel](https://docs.nextcloud.com/server/latest/admin_manual/configuration_files/encryption_configuration.html#enabling-users-file-recovery-keys) verwendet,  [„decrypt all“](https://docs.nextcloud.com/server/latest/admin_manual/occ_command.html#encryption-label) wird benutzt, um alle Dateien zu entschlüsseln.

### Kann die Verschlüsselung ohne das Passwort des Benutzers deaktiviert werden?

Wenn Sie das Passwort Ihrer Benutzer nicht kennen, oder den [file recovery key](https://docs.nextcloud.com/server/latest/admin_manual/configuration_files/encryption_configuration.html#enabling-users-file-recovery-keys), dann gibt es keine Möglichkeit, alle Dateien zu entschlüsseln. Außerdem wäre es gefährlich, es bei der Anmeldung auszuführen, da es wahrscheinlich Timeouts geben würde.

### Ist geplant, dies auf die nächste Benutzeranmeldung oder einen Hintergrundjob zu verschieben?

In diesem Fall müssten wir Ihr Anmeldekennwort in der Datenbank speichern. Dies könnte als Sicherheitsproblem angesehen werden, daher ist nichts dergleichen geplant.

### Is group sharing possible with the recovery key?

Hoffen Sie, dass es auf magische Weise funktionieren sollte, wenn Sie Benutzer zu Gruppen hinzufügen? Leider nein. Dies funktioniert nur mit dem Master-Schlüssel.

## Verschlüsselung verwenden

Die Verschlüsselung von Nextcloud ist gewissermaßen vom Typ „Einrichten und vergessen“, dennoch haben Sie einige Einstellungsmöglichkeiten.

Wenn Ihre Nextcloud-Administration zum ersten Mal Verschlüsselung aktiviert hat, müssen Sie sich abmelden und anschließend wieder anmelden, um Ihre Schlüssel zu erstellen und Ihre Dateien zu verschlüsseln. Wenn Verschlüsselung auf Ihrem Nextcloud-Server aktiviert wurde, sehen Sie ein gelbes Banner auf Ihrer Dateien-Seite, das sie darauf hinweist, sich ab- und anzumelden:


Wenn Sie sich erneut anmelden, wird dieser Vorgang - je nach Anzahl Ihrer Dateien - einige Minuten dauern, bevor Sie zu Ihrer Standard-Nextcloud-Seite weitergeleitet werden.


#### NOTE
Sie dürfen Ihr Nextcloud-Passwort niemals verlieren, da Sie dadurch den Zugriff auf Ihre Daten verlieren werden. Allerdings gibt es eine optionale Wiederherstellungsmöglichkeit, die Ihre Nextcloud-Administration aktivieren kann; Bitte sehen Sie diesbezüglich unter dem Abschnitt „Rettungsschlüssel-Passwort“ nach.

## Verschlüsselte Dateien teilen

Nur Benutzer mit privaten Schlüsseln haben Zugriff auf verschlüsselte Freigaben von Dateien und Ordnern. Benutzer, die noch keine privaten Schlüssel erstellt haben, werden keinen Zugriff auf verschlüsselte Datei-Freigaben haben; sie können Ordner und Dateinamen sehen, haben aber keine Möglichkeit, die Dateien zu öffnen oder herunterzuladen. Ihnen wird ein gelbes Banner mit dem Hinweis „Verschlüsselungs-App ist aktiviert, aber Ihre Schlüssel sind noch nicht initialisiert, bitte ab- und wieder anmelden.“ angezeigt

Besitzer von Freigaben müssen Ihre Dateien möglicherweise erneut teilen, nachdem die Verschlüsselung aktiviert wurde. Benutzer, die auf die Freigabe zugreifen wollen, werden eine Benachrichtigung sehen mit der sie aufgefordert werden, den Besitzer der Freigabe zu bitten, diese erneut mit ihnen zu teilen. Für individuelle Freigaben heben Sie die Freigabe für die Datei auf und erteilen Sie sie erneut. Gruppen-Freigaben teilen Sie einfach mit den Personen, die keinen Zugriff auf die Freigabe haben. Dadurch wird die Verschlüsselung aktualisiert, sodass der Besitzer der Freigabe die individuellen Freigaben entfernen kann.

### Wiederherstellungs-Passwort

Wenn Ihre Nextcloud-Administration die Funktion „Rettungsschlüssel“ aktiviert hat, können Sie diese Funktion für Ihr Konto nutzen. Wenn Sie Passwort-Wiederherstellung aktivieren, kann die Administration Ihre Daten mit einem speziellen Passwort lesen. Durch diese Funktion kann die Administration Ihre Dateien wiederherstellen, falls Sie Ihr Nextcloud-Passwort verlieren. Falls der Rettungsschlüssel nicht aktiviert ist, gibt es keine Möglichkeit, Ihre Dateien wiederherzustellen, wenn Sie Ihr Anmelde-Passwort verlieren.


## Dateien nicht verschlüsselt

Nur die Daten innerhalb Ihrer Dateien werden verschlüsselt, aber weder die Dateinamen noch die Ordnerstruktur. Folgende Dateien werden niemals verschlüsselt:

- Alte Dateien im Papierkorb.
- Vorschaubilder aus der Gallerie-App
- Vorschaubilder aus der Dateien-App
- Der Suchindex aus der Volltextsuche-App.
- Drittanbieter App-Daten

### Passwort für den Privaten Schlüssel ändern

Diese Option ist nur verfügbar, wenn das Passwort für die Verschlüsselung von der Administration nicht geändert wurde, sondern nur das Passwort für die Anmeldung. Dies kann passieren, wenn Ihr Nextcloud-Anbieter ein externes Benutzer-Backend verwendet (z.B. LDAP) und Ihr Anmelde-Passwort über diese Backend-Konfiguration geändert hat. In diesem Falle können Sie Ihr Verschlüsselungs-Passwort als Ihr neues Anmelde-Passwort festlegen, indem Sie Ihr altes und Ihr neues Anmelde-Passwort angeben. Die Verschlüsselungs-App funktioniert nur, wenn Anmelde-Passwort und Verschlüsselungs-Passwort identisch sind.
