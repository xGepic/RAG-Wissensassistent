---
id: nextcloud-session-management
titel: "Verwaltung verbundener Browser und Geräte"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Verwaltung verbundener Browser und Geräte

The personal settings page gives you an overview of the connected
browsers and devices.

## Verbundene Browser verwalten

The list of connected browsers shows which browsers have connected to your
account recently:


Sie können das Papierkorbsymbol verwenden, um alle in der Liste aufgeführten Browser zu trennen.


## Geräte verwalten

The list of connected devices shows all the devices and clients you
generated a device password for and their last activity:


Sie können das Papierkorbsymbol verwenden, um alle Geräte in der Liste zu trennen.

At the bottom of the list, you can create a new device-specific
password. You can choose a name to identify the token later. The generated
password is used for configuring the new client. Ideally, generate individual
tokens for every device you connect to your account, so you can disconnect
those individually if necessary:


#### NOTE
You only have access to the device password when creating it.
Nextcloud does not save the plain password, so enter the password on
the new client immediately.

#### NOTE
If you use [Verwendung der Zwei-Faktor-Authentifizierung](user_2fa.md) for your account, device-specific passwords
are the only way to configure clients. The server will then deny
connections from clients using your login password.

## Gerätespezifische Passwörter und Passwortänderungen

When a password changes in an external user backend, all device-specific
passwords are marked as invalid. Once you log in with the main password,
all device-specific passwords are updated and work again.
