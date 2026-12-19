---
id: nextcloud-groupware-sync-osx
titel: "Synchronisierung mit macOS"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Synchronisierung mit macOS

## Richten Sie Ihre Konten ein

In den folgenden Schritten fügen Sie **CalDAV** (Kalender) und **CardDAV** (Kontakte) zu Ihren in macOS integrierten Kalender- und Kontakte-Apps hinzu. Zum Zeitpunkt der Erstellung dieser Anleitung ist macOS in der Version 26.3.1 verfügbar.

1. Click on the **Apple** menu and select
   **System Settings…** from the dropdown menu.

1. Gehen Sie zu **Internetkonten**:

1. Klicken Sie auf das kleine blaue Symbol **aus einer Liste auswählen**.

1. Klicken Sie auf **anderes Konto hinzufügen …**

1. Wählen Sie **CalDAV-Konto** für den Kalender und **CardDAV-Konto** für die Kontakte.


#### NOTE
Kalender und Kontakte können nicht gleichzeitig eingerichtet werden. Sie müssen **separat** eingerichtet werden.

1. Wählen Sie **Manuell** als Kontotyp aus und geben Sie Ihre entsprechenden Anmeldedaten ein:

   **Benutzername**: Benutzername oder E-Mail-Adresse für Ihre Nextcloud

   **Passwort**: Entweder Ihr Passwort oder, falls Sie 2FA verwenden, Ihr generiertes App-Passwort/Token ([Learn more](../session_management.md#managing-devices)).

   **Serveradresse**: URL Ihres Nextcloud-Servers (z. B. `https://nextcloud.deinedomain.com`)

1. Klicken Sie auf **Anmelden**.

## Fehlerbehebung

- macOS unterstützt **nicht** die Synchronisierung von CalDAV / CardDAV über unverschlüsselte `http://` Verbindungen. Stellen Sie sicher, dass Sie `https://` auf Server- und Clientseite aktiviert und konfiguriert haben.
- **Selbstsignierte Zertifikate** müssen ordnungsgemäß in der macOS-Keychain eingerichtet sein.
