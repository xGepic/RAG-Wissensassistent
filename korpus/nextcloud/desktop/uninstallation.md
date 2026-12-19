---
id: nextcloud-desktop-uninstallation
titel: "Deinstallation"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Deinstallation

Sie können den Files Desktop Client sicher mit den in Ihrem Betriebssystem integrierten Tools deinstallieren.

## Allgemeine Anweisungen

In jedem Betriebssystem:

1. Sicherstellen, dass Sie den Desktop-Client beenden, bevor dieser entfernt wird.
2. *Deinstallieren* Sie den Desktop-Client.
3. You may also need to take into consideration that uninstalling the desktop client will not remove the [user’s configuration](configfile.md) file and synced data.
   > Zum Löschen von Daten (Synchronisierungsordner) empfiehlt sich die Serverfunktion [Remote-Löschen <siehe](https://nextcloud.com/de/blog/nextcloud-desktop-client-2-6-1-brings-remote-wipe-dark-mode-support-to-mac-os-x-and-more/). Diese Funktion ist auf allen Clients verfügbar.

Nachfolgend finden Sie plattformspezifische Anweisungen.

### Windows

Es gibt zwei Möglichkeiten, den Desktop-Client zu entfernen:

1. Über die Funktion Programme hinzufügen oder entfernen.
2. Sie können die Befehlszeilenoptionen von [msiexec](https://learn.microsoft.com/en-us/windows/win32/msi/standard-installer-command-line-options) verwenden:

```shell
msiexec /uninstall Nextcloud-x.y.z-x64.msi /quiet``
```

1. The [user’s configuration](configfile.md) is located at `%APPDATA%\Nextcloud\nextcloud.cfg`.

### macOS

Neben dem Löschen des Desktop-Clients aus dem Ordner *Programme* müssen Sie möglicherweise auch alle zugehörigen Daten entfernen, insbesondere wenn Sie virtuelle Dateien verwenden.

1. Um die Software einfach zu deinstallieren, können Sie dies über das [Launchpad oder den Finder tun](https://support.apple.com/en-us/102610).
2. Zur vollständigen Löschung aller zugehörigen Daten können folgende Befehle verwendet werden:

```bash
rm -rf "$HOME/Library/Application Scripts/com.nextcloud.desktopclient"*
rm -f  "$HOME/Library/Application Support/CrashReporter/Nextcloud_"*
rm -rf "$HOME/Library/Application Support/Nextcloud"
rm -rf "$HOME/Library/Caches/Nextcloud"
rm -rf "$HOME/Library/Containers/com.nextcloud.desktopclient"*
rm -rf "$HOME/Library/Group Containers/NKUJUXUJ3B.com.nextcloud.desktopclient"
rm -rf "$HOME/Library/Group Containers/com.nextcloud.desktopclient"
rm -f  "$HOME/Library/LaunchAgents/com.nextcloud.desktopclient.plist"
rm -rf "$HOME/Library/Preferences/Nextcloud"
rm -f  "$HOME/Library/Preferences/com.nextcloud.desktopclient.plist"
```

1. From version 33.0.0 the [user’s configuration](configfile.md) is located at `$HOME/Library/Containers/com.nextcloud.desktopclient/Data/Library/Preferences/Nextcloud/nextcloud.cfg`.
   On older versions it is located at `$HOME/Library/Preferences/Nextcloud/nextcloud.cfg`.

### Linux

Das hängt davon ab, wie Sie den Desktop-Client installiert haben:

1. Wenn Sie die Nextcloud AppImage-Datei verwenden, können Sie die AppImage-Datei einfach löschen.
2. Wenn Sie den Desktop-Client mit Ihrem Paketmanager installiert haben, können Sie ihn auch damit deinstallieren. Unter Ubuntu können Sie beispielsweise folgenden Befehl verwenden:

```bash
sudo apt remove nextcloud-desktop
```

1. The [user’s configuration](configfile.md) is located at  *$HOME/.config/Nextcloud/nextcloud.cfg*.
