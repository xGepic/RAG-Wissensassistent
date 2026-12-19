---
id: nextcloud-groupware-sync-android
titel: "Synchronisierung mit Android"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Synchronisierung mit Android

## Dateien und Hinweise

1. Installieren Sie den Nextcloud Android Client [vom Google Play Store](https://play.google.com/store/apps/details?id=com.nextcloud.client) oder [von F-Droid](https://f-droid.org/packages/com.nextcloud.client/).
2. Starten Sie die App. Es gibt zwei Wege, sie einzurichten:

   *Entweder*: Geben Sie Ihre Server-URL ein, fahren Sie fort, geben Sie Ihren Nutzernamen und Passwort ein und bestätigen Sie, um den Zugriff zu gewähren.

   *Or*: In Nextcloud’s web GUI, go to the
   [user preferences](../userpreferences.md), go to
   **Security**. Generate an App password, click „Generate QR code“ and
   tap the QR scanner icon in the Nextcloud app, point your phone’s
   camera towards the screen.

## Kontakte und Kalender

### Mit der Nextcloud Mobil-App

1. Installieren Sie [DAVx⁵ (alter Name DAVDroid)](https://www.davx5.com/download/) auf Ihrem Android-Gerät, [aus dem Google Play Store](https://play.google.com/store/apps/details?id=at.bitfire.davdroid) oder [von F-Droid](https://f-droid.org/packages/at.bitfire.davdroid/).
2. Gehen Sie in der mobilen Nextcloud-App auf **Einstellungen**/**Mehr**, tippen Sie auf „**Kalender & Kontakte synchronisieren**“.
3. Nun wird DAVx⁵ das Anmelde-Fenster desNextcloud-Webflows öffnen, in das Sie Ihre Anmeldedaten eingeben und den Zugriff zulassen müssen.
4. DAVx⁵ will open and ask you to create an account. Set the account
   name to one of your choosing, and set **Contact group method** to
   **Groups are per-contact categories**.
5. Danach wird DAVx⁵ geschlossen und die Nextcloud-App wird erneut angezeigt. Um das Setup abzuschließen, müssen Sie DAVx⁵ erneut manuell starten.
6. Auf das Symbol für das Konto tippen, das DAVx⁵ gerade erstellt hat, und DAVx⁵ bei entsprechender Aufforderung Zugriff auf Ihre Kalender und Kontakte gewähren.
7. Wenn Sie auf das Symbol für das Konto tippen, das DAVx⁵ eingerichtet hat, werden die verfügbaren Adressbücher und Kalender erkannt. Wählen Sie, welche Sie synchronisieren möchten, und schließen Sie den Vorgang ab.

### Ohne die Nextcloud Mobil-App

Wenn Sie die mobile Nextcloud-App nicht installieren möchten, sind folgende Schritte erforderlich:

1. Installieren Sie [DAVx⁵ (alter Name DAVDroid)](https://www.davx5.com/download/) auf Ihrem Android-Gerät, [aus dem Google Play Store](https://play.google.com/store/apps/details?id=at.bitfire.davdroid) oder [von F-Droid](https://f-droid.org/packages/at.bitfire.davdroid/).
2. Optional OpenTasks installieren ([Google Play Store](https://play.google.com/store/apps/details?id=org.dmfs.tasks) oder [F-Droid](https://f-droid.org/packages/org.dmfs.tasks/)).
3. Neues Konto erstellen („+“ Schaltfläche).
4. Select **Connection with URL and username** and complete the form.
   **Base URL** is the URL of your Nextcloud instance (e.g. `https://sub.example.com/remote.php/dav`),
   **Username** is your Nextcloud username, and for **Password** use a [dedicated App password](../session_management.md#managing-devices)
   instead of your account password.
5. Click **Register**.
6. In **Contact group method**, choose the option `Groups are per-contact categories`; then select
   **Create Account**.
7. Wählen Sie die Daten aus, die Sie synchronisieren möchten.
8. Gewähren Sie DAVx⁵ auf Aufforderung Zugriffsberechtigungen für Ihre Kontakte, Kalender und - sofern gewünscht - Aufgaben.

#### NOTE
Geben Sie Ihre E-Mail-Adresse als DAVx⁵-Kontoname ein (obligatorisch, wenn Sie Kalendereinladungen versenden können möchten). Wenn Ihre E-Mail-Adresse in Ihren Nextcloud-Einstellungen registriert ist und Sie Ihr Konto über die Nextcloud Mobil-App eingerichtet haben, sollte dies alles bereits der Fall sein.

#### NOTE
Using user name and password will not work if 2-Factor-Authentication
is enabled and will throw a generic „Unknown resource“ error.
Use a [dedicated App password](../session_management.md#managing-devices) instead.
If you enabled 2FA after already configuring DAVx⁵, update your DAVx⁵ account
to replace your login password with an app password.

#### TIP
DAVx⁵ listet die Kalenderabonnements auf, die über die Nextcloud Kalender-App gemacht wurden, aber Sie müssen die App [ICSx⁵ (früher bekannt als ICSDroid)](https://icsx5.bitfire.at/) auf Ihrem Android-Gerät installieren, [aus dem Google Play Store](https://play.google.com/store/apps/details?id=at.bitfire.icsdroid) oder [von F-Droid](https://f-droid.org/packages/at.bitfire.icsdroid/), um sie zu synchronisieren.
