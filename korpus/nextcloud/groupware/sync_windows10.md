---
id: nextcloud-groupware-sync-windows10
titel: "Synchronisierung mit Windows 10"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Synchronisierung mit Windows 10


## Kalender

1. Navigieren Sie in Ihrem Browser zur Nextcloud-Kalender-App. Kopieren Sie unter „Kalendereinstellungen“ die Adresse mit „iOS/macOS CalDAV-Adresse kopieren“ in Ihre Zwischenablage.
2. Starten Sie die Windows 10-Kalender-App. Klicken Sie dann auf das Einstellungssymbol (Zahnradsymbol) und wählen Sie „Konten verwalten“.
3. Klicken Sie auf „Konto hinzufügen“ und wählen Sie „iCloud“.
4. Geben Sie eine E-Mail-Adresse, einen Benutzernamen und ein Passwort ein. Keine dieser Informationen muss gültig sein - alles wird in den folgenden Schritten geändert.
5. Klicken Sie auf „Fertig“. Es sollte eine Meldung angezeigt werden, dass die Einstellungen erfolgreich gespeichert wurden.
6. Klicken Sie im Menü „Konten verwalten“ auf das in den vorherigen Schritten erstellte iCloud-Konto und wählen Sie „Einstellungen ändern“. Klicken Sie dann auf „Mailbox-Synchronisierungseinstellungen ändern“.
7. Scrollen Sie zum unteren Ende des Dialogfelds, wählen Sie „Erweiterte Postfacheinstellungen“. Nochmals nach unten zum Ende des Dialogfelds scrollen und fügen Sie Ihre CalDAV-URL in das Feld mit der Bezeichnung „Kalenderserver (CalDAV)“ ein.
8. Klicken Sie auf „Fertig“. Geben Sie Benutzername und Passwort Ihrer Nextcloud in die entsprechenden Felder ein, ändern Sie den Kontonamen nach Belieben (z. B. „Nextcloud Kalender“) und klicken Sie auf „Speichern“.

## Kontakte

1. Repeat steps 1–7 from the [Calendar instructions](#calendar-section). If you already have set up the Calendar synchronization, you can use the same account for this.
2. From the „Advanced mailbox settings“ screen, scroll to the bottom of the dialog box and paste your CardDAV URL in the field labelled „Contacts server (CardDAV)“.
3. Ersetzen Sie den Pfad „principals“ innerhalb der URL durch „addressbooks“.
4. Klicken Sie auf „Fertig“. Geben Sie Benutzername und Passwort Ihrer Nextcloud in die entsprechenden Felder ein, ändern Sie den Kontonamen nach Belieben (z. B. „Nextcloud Kalender“) und klicken Sie auf „Speichern“.

## Troubleshooting: 2FA

**HINWEIS: Sie können Ihren Kalender nicht synchronisieren, wenn die Zwei-Faktor-Authentifizierung aktiviert ist. Führen Sie die folgenden Schritte aus, um ein App-Kennwort zu erhalten, das mit der Kalender-Client-App verwendet werden kann:**

1. Melden Sie sich in Ihrer Nextcloud an, klicken Sie auf das Benutzer-Icon und dann auf „Einstellungen“.
2. Click on „Security“, then locate a button labeled „Create new app password“. Next to this button, enter „Windows 10 Calendar app“. Then, click the button, copy and paste the password. Use this password instead of your Nextcloud password when prompted for credentials during setup, for example in Calendar step 8 or Contacts step 4.

## Troubleshooting: TLSv1.2

- For Windows 10 your Nextcloud https server [must support TLSv1.2](https://docs.microsoft.com/en-us/windows/win32/secauthn/protocols-in-tls-ssl--schannel-ssp-).  This is apparent if no connection attempts are seen on the server, and the Windows client Event Viewer will display Schannel TLS errors under „Windows Logs -> System“.

## Credits

Special thanks to this Reddit user for their post:
[https://www.reddit.com/r/Nextcloud/comments/5rcypb/using_the_windows_10_calendar_application_with/](https://www.reddit.com/r/Nextcloud/comments/5rcypb/using_the_windows_10_calendar_application_with/)
