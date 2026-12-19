---
id: nextcloud-groupware-sync-gnome
titel: "Synchronisierung mit dem GNOME-Desktop"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Synchronisierung mit dem GNOME-Desktop

Der [GNOME-Desktop](https://www.gnome.org) verfügt über eine integrierte Unterstützung für den Kalender, die Kontakte und Aufgaben von Nextcloud, die vom Evolution Personal Information Manager (PIM) oder dem Kalender, den Aufgaben oder der Kontakte-App angezeigt werden. Ebenso lässt sich Dateien über WebDAV in den Nautilus-Dateimanager integrieren. Letzteres funktioniert nur, solange der Computer verbunden ist.

Hierzu müssen die folgenden Schritte ausgeführt werden:

1. Öffnen Sie in den GNOME-Einstellungen die Online-Konten.
2. Unter „Konto hinzufügen“ wählen Sie `Nextcloud`:
   ![GNOME Settings Online Accounts page with Nextcloud listed under available providers](images/gnome-online-accounts.png)
3. Enter your server URL, username, and password.
   If you have enabled two-factor authentication (2FA), you need to generate an application password/token, because GNOME Online Accounts
   [doesn’t support Nextcloud’s WebFlow login yet](https://gitlab.gnome.org/GNOME/gnome-online-accounts/issues/81)
   ([Learn more](../session_management.md#managing-devices)):
   ![GNOME Online Accounts dialog to add a Nextcloud account with server URL and credentials fields](images/goa-add-nextcloud-account.png)
4. In the next window, select which resources GNOME should access and
   press the **Close** button to close the dialog:
   ![GNOME Online Accounts dialog to select which Nextcloud resources to synchronize](images/goa-nextcloud-select.png)

Aufgaben,  Kalender und Kontakte aus Nextcloud sollten jetzt im Evolution PIM sowie in den Aufgaben-, Kontakt- und Kalender-Apps sichtbar sein.

Dateien werden als WebDAV-Ressource im Nautilus-Dateimanager angezeigt und sind auch in den GNOME-Dialogen zum Öffnen/Speichern von Dateien verfügbar. Dokumente sollten in die GNOME-Dokumente-App integriert werden.

Alle Nextcloud-Ressourcen sollten außerdem von überall aus durchsuchbar sein, indem Sie die Windows-Taste drücken und einen Suchbegriff eingeben.
