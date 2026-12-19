---
id: nextcloud-userpreferences
titel: "Einstellungen vornehmen"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Einstellungen vornehmen

Als Benutzer können Sie Ihre persönlichen Einstellungen verwalten.

So greifen Sie auf Ihre Persönlichen Einstellungen zu:

1. Click your profile picture to open the menu.
   ![Nextcloud account menu showing Settings, Help, and Log out options](images/oc_personal_settings_dropdown.png)
2. Click **Settings** in the dropdown menu to open your personal settings.
   ![Nextcloud personal settings page listing profile, security, and notification options](images/personal_settings.png)

#### NOTE
Wenn Sie von der Administration sind, können Sie sowohl Benutzer als auch den Server verwalten. Diese Links werden einem Benutzer ohne Administrationsrechte nicht angezeigt.

Die Anzeige auf der Seite „Persönliche Einstellungen“ hängt von den von der Administration aktivierten Apps ab. Einige der angezeigten Funktionen beinhalten Folgendes:

* Nutzung und verfügbarer Speicherplatz
* Verwalten Sie Ihr Profilbild
* Vollständiger Name (Sie können hier einen beliebigen Namen angeben, da er sich von Ihrem Nextcloud-Anmeldenamen unterscheidet, welcher eindeutig ist und nicht geändert werden kann.)
* E-Mail-Adresse
* Liste Ihrer Gruppenmitgliedschaften
* Ändern Sie Ihr Passwort
* [Verwendung der Zwei-Faktor-Authentifizierung](user_2fa.md)
* Benutzereinstellungen
* Wählen Sie die Sprache für Ihre Nextcloud-Oberfläche
* Bevorzugten ersten Tag der Woche auswählen
* Links zu Desktop- und Mobil-Apps
* Verwalten Sie Ihre Aktivitätsanzeige und Benachrichtigungen
* Standardordner zum Speichern neuer Dokumente
* Ihre Federated-ID zum Teilen
* Links für das Teilen in Sozialen Medien
* Nextcloud-Version

#### NOTE
Available options and settings depend on your administrator’s configuration.
If you are not able to change the password or the display name in your personal settings,
please contact your administrator for help.

## Ihre Daten im globalen Adressbuch freigeben

Some administrators share their global address book with other Nextcloud instances
(so-called *Trusted Servers*) or even with the wider world.
This is helpful when two instances want to work closely together, or when people
want to use Nextcloud as a virtual telephone book for others to browse.
It also allows searching for contacts, creating shares, and much more.

You can change what personal data is shared by setting the scope of your data.
Click the lock icon to open the following dropdown next to each entry:

> ![Visibility scope dropdown on a personal information field with Private, Local, Federated, and Published options](images/userdata-scope.png)

Wenn Sie Ihre Daten auf **Privat** setzen, kann sie niemand außer Ihnen sehen.

If you set your data to **Local**, all logged-in users within your Nextcloud instance will be able to
see the information, but no one outside of it.

If you set your data to **Federated**, the trusted server(s) added by your administrator will be able
to see this data, in addition to all logged-in users.

If you set your data to **Published**, anyone can see your data. This is useful in some cases.
Someone with a public-facing role such as marketing or sales might want to share their contact
details with a wide variety of connections who might not be using Nextcloud.

## Beschränken, wer Ihre Profildaten sehen kann

If the profile is enabled by your administrator, your profile data can be read by other users and
guests. To control who can see which information, adjust the scopes mentioned above:

* **Private** will only allow you and users you have added to your phone book to see the data.
* **Local** and above will also allow guests to see your data.

To restrict the visibility further, you can prevent guests from seeing your profile data by
changing the profile visibility to logged-in users.
In your personal settings, find the profile visibility button:

> ![Profile visibility toggle button in personal settings](images/userdata-visibility-toggle.png)

This allows you to configure the visibility for each profile attribute:

> ![Visibility scope dropdown on a personal information field with Private, Local, Federated, and Published options](images/userdata-visibility.png)
