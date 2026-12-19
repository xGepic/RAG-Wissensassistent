---
id: nextcloud-groupware-sync-ios
titel: "Synchronisierung mit iOS"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Synchronisierung mit iOS

## Kalender

1. Öffnen Sie die Einstellungsanwendung.
2. Apps auswählen.
3. Kalender wählen.
4. Kalender-Konten wählen.
5. Wählen Sie Konto hinzufügen.
6. Wählen Sie Andere als Kontotyp.
7. Select Add **CalDAV** account.
8. Für Server geben Sie den Domain-Namen Ihres Servers ein, z.B. `example.com`.
9. Geben Sie Ihren Benutzernamen und Ihr Passwort ein.
10. Wählen Sie Weiter.
11. Erweiterte Einstellungen öffnen
12. Geben Sie für Server den Domainnamen Ihres Servers und den Pfad ein, z. B. `beispiel.com/remote.php/dav/principals/users/benutzername/` (ersetzen Sie **beispiel.com** und **benutzername**).
13. Erweiterete Einstellungen schließen

Ihr Kalender wird jetzt in der Kalenderanwendung angezeigt.

#### NOTE
Wenn Sie eine Fehlermeldung bezüglich SSL erhalten, können Sie folgendes versuchen: Stellen Sie sicher, dass Sie im Feld `Server` entweder sowohl das Protokoll (`https://`) als auch den Port (normalerweise `443`) angeben, also `https://beispiel.com:443/remote.php/dav/auftraggeber/benutzer/benutzername/`, oder keines, wie in der Schritt-für-Schritt-Anleitung oben. In beiden Fällen versucht die Anwendung automatisch, SSL zu verwenden. Dies können Sie nach dem Speichern in den „Erweiterten Einstellungen“ des Kontos bestätigen.

#### NOTE
Beginnend mit iOS 12 ist eine SSL-Verschlüsselung zwingend notwendig. Deaktivieren Sie daher **nicht** **SSL** (Aus diesem Grund ist ein Zertifikat auf Ihrer Domain erforderlich, [https://letsencrypt.org/](https://letsencrypt.org/) genügt).

#### NOTE
If you select **CardDAV** only contact syncing will be made available.

## Kontakte

1. Öffnen Sie die Einstellungsanwendung.
2. Apps auswählen.
3. Kontakte wählen.
4. Kontakteaccount auswählen.
5. Wählen Sie Konto hinzufügen.
6. Wählen Sie Andere als Kontotyp.
7. Select Add **CardDAV** account.
8. Geben Sie für Server den Domainnamen Ihres Servers und den Pfad ein, z. B. `beispiel.com/remote.php/dav/principals/users/benutzername/` (ersetzen Sie **beispiel.com** und **benutzername**).
9. Geben Sie Ihren Benutzernamen und Ihr Passwort ein.
10. Wählen Sie Weiter.

Sie sollten Ihre Kontakte jetzt im Adressbuch Ihres iPhones vorfinden.

#### NOTE
Beginnend mit iOS 12 ist eine SSL-Verschlüsselung zwingend notwendig. Deaktivieren Sie daher **nicht** **SSL** (Aus diesem Grund ist ein Zertifikat auf Ihrer Domain erforderlich, [https://letsencrypt.org/](https://letsencrypt.org/) genügt).

#### NOTE
If you select **CalDAV** only calendar syncing will be made available.

Wenn es immer noch nicht funktioniert, lesen Sie [Troubleshooting Contacts & Calendar](https://docs.nextcloud.com/server/latest/admin_manual/issues/general_troubleshooting.html#troubleshooting-contacts-calendar) oder [\_Troubleshooting Service Discovery](https://docs.nextcloud.com/server/latest/admin_manual/issues/general_troubleshooting.html#service-discovery).
