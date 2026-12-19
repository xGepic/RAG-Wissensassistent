---
id: nextcloud-groupware-sync-thunderbird
titel: "Synchronisierung mit Thunderbird"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Synchronisierung mit Thunderbird

[Thunderbird](https://www.thunderbird.net) ist ein funktionsreicher und ausgereifter E-Mail-Client, der in einen vollwertigen Personal Information Manager (PIM) umgewandelt werden kann. Seit Version 102 unterstützt es die Adressbuchsynchronisierung über CardDAV und die automatische Erkennung der auf dem Server verfügbaren Kalender und Adressbücher.

## Empfohlene Methode

Seit Thunderbird 102 werden das CardDAV- und das CalDAV-Protokoll nativ unterstützt.

### Kontakte

1. Klicken Sie in der Adressbuchansicht auf den Pfeil nach unten neben **Neues Adressbuch** und wählen Sie **CardDAV-Adressbuch hinzufügen**.
2. Geben Sie im nächsten Fenster Ihren **Benutzernamen** und **Standort** (Server-URL) ein.
3. Im nächsten Fenster werden der Benutzername und das Passwort für dieses Konto abgefragt.
4. Das vorherige Fenster wird aktualisiert und fragt Sie, welche Adressbücher Sie synchronisieren möchten.
5. Wählen Sie und klicken Sie dann auf **Fortfahren**.

Wenn Sie später ein neues Adressbuch hinzufügen möchten, können Sie alle diese Schritte wiederholen und es werden Ihnen nur die Bücher vorgeschlagen, die nicht bereits synchronisiert werden.

#### NOTE
Wenn Ihr Konto eine Zwei-Faktor-Authentifizierung verwendet, benötigen Sie für die Anmeldung anstelle Ihres normalen Passworts ein [spezielles App-Passwort](../session_management.md#managing-devices).

### Kalender

1. Gehen Sie in Thunderbird zur Kalenderansicht und wählen Sie unten im linken Seitenbereich die Schaltfläche **Neuer Kalender…** aus.
2. Wählen Sie **Im Netzwerk**:
   ![Thunderbird new calendar dialog with "On the network" option selected](images/new_calendar.png)
3. Geben Sie Ihren **Benutzernamen** und den **Ort** (URL des Servers) ein und klicken Sie dann auf **Kalender finden**.
4. Wählen Sie die Kalender aus, die Sie hinzufügen möchten, und klicken Sie auf **Abonnieren**.

Das Gleiche gilt hier: Wenn Sie später weitere Kalender hinzufügen möchten, wiederholen Sie den Vorgang einfach.

## Alternative: Verwenden des CardBook-Add-Ons (nur Kontakte)

CardBook <https://addons.thunderbird.net/de/thunderbird/addon/cardbook/> \_ ist eine erweiterte Alternative zum Adressbuch von Thunderbird, die CardDAV unterstützt.

1. Klicken Sie auf das Cardbook-Symbol in der oberen rechten Ecke von Thunderbird:
   ![CardBook icon in Thunderbird toolbar](images/cardbook_icon.png)
2. Im Adressbuch:
   - Gehen Sie zu Adressbuch > Neues Adressbuch **Remote** > Weiter
   - Wählen Sie **CardDAV**, geben Sie die Adresse Ihres Nextcloud-Servers, Ihren Benutzernamen sowie Ihr Passwort ein.

   ![CardBook new address book dialog with CardDAV option selected](images/new_addressbook.png)
3. Klicken Sie auf „Bestätigen“, klicken Sie auf Weiter, wählen Sie den Namen des Adressbuchs und klicken Sie erneut auf Weiter:
   ![CardBook dialog to enter a name for the new address book](images/addressbook_name.png)
4. When you are finished, CardBook synchronizes your address books. You can always trigger a synchronization manually by clicking the **Synchronize** button in CardBook:
   ![CardBook address book view with Synchronize button](images/synchronize_cardbook.png)
