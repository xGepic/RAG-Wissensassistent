---
id: nextcloud-files-access-webdav
titel: "Zugriff auf Nextcloud-Dateien über WebDAV"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Zugriff auf Nextcloud-Dateien über WebDAV

Nextcloud fully supports the WebDAV protocol, and you can connect to and synchronize
with Nextcloud Files over WebDAV. This chapter explains how to connect Linux, macOS,
Windows, and mobile devices to your Nextcloud server.

WebDAV steht für Distributed Authoring and Versioning. Es ist eine HTTP-Erweiterung, die es einfach macht, Dateien zu erstellen, zu lesen und zu bearbeiten, die auf entfernten Webservern gehostet werden. Mit einem WebDAV-Client können Sie auf Ihre Nextcloud-Dateien (einschließlich Freigaben) unter Linux, macOS und Windows auf ähnliche Weise zugreifen, wie auf jede entfernte Netzwerkfreigabe und so synchronisiert bleiben.

Before you configure WebDAV, review the recommended way to connect client devices to
Nextcloud.

## Offizielle Nextcloud-Desktop- und Mobilclients

Der empfohlene Weg, einen Computer mit einem Nextcloud-Server zu synchronisieren, ist die Verwendung des offiziellen [Nextcloud-Sync-Clients](https://nextcloud.com/install/#install-clients). Sie können den Client so einrichten, dass er Dateien in einem beliebigen lokalen Verzeichnis speichert und SIe können auswählen, mit welchen Verzeichnissen auf dem Nextcloud-Server synchronisiert werden soll. Der Client zeigt den aktuellen Verbindungsstatus an und protokolliert alle Aktivitäten, so dass Sie immer wissen, welche Remote-Dateien auf Ihren PC heruntergeladen wurden. Weiter können Sie prüfen, ob die auf Ihrem lokalen PC erstellten und aktualisierten Dateien ordnungsgemäß mit dem Server synchronisiert wurden.

Die empfohlene Methode zur Synchronisierung von Android- und Apple iOS-Geräten ist die Verwendung der [offiziellen Nextcloud Mobile Apps](https://nextcloud.com/install/).

Um die offiziellen Nextcloud-Apps mit einem Nextcloud-Server zu verbinden, verwenden Sie dieselbe URL, die Sie für den Zugriff auf Nextcloud über Ihren Webbrowser verwenden – z. B.:

```default
https://cloud.example.com
```

Wenn Nextcloud in einem Unterverzeichnis namens „nextcloud“ installiert ist:

```default
https://example.com/nextcloud
```

## WebDAV-Clients von Drittanbietern

Wenn Sie möchten, können Sie Ihren Computer auch über einen beliebigen Drittanbieter-Client, der das WebDAV-Protokoll unterstützt (einschließlich dem, der ggf. in Ihr Betriebssystem integriert ist), mit Ihrem Nextcloud-Server verbinden.

Sie können auch WebDAV-fähige Apps von Drittanbietern verwenden, um Ihr Mobilgerät mit Nextcloud zu verbinden.

Bedenken Sie bei der Verwendung von Drittanbieter-Clients, dass diese möglicherweise nicht für die Verwendung mit Nextcloud optimiert sind oder Funktionen nicht eingebaut sind, die für Ihren Anwendungsfall wichtig sind.

Zu den mobilen Clients, die Mitglieder der Nextcloud-Community als funktionierend gemeldet haben, gehören:

* [FolderSync (Android)](https://foldersync.io/)
* [WebDAV Navigator (iPhone)](https://apps.apple.com/us/app/webdav-navigator/id382551345)

Die URL, die beim Konfigurieren von Drittanbieter-Apps für die Verbindung mit Nextcloud verwendet werden muss, ist etwas länger als die für offizielle Clients:

```default
https://cloud.example.com/remote.php/dav/files/USERNAME/
```

Wenn Nextcloud in einem Unterverzeichnis namens „nextcloud“ installiert ist:

```default
https://example.com/nextcloud/remote.php/dav/files/USERNAME/
```

#### NOTE
When using a third-party WebDAV client (including your operating system’s
built-in client), you should use an application password for login rather than your
regular password. In addition to improved security, this [increases performance significantly](https://github.com/nextcloud/server/issues/32729#issuecomment-1556667151). To
configure an application password, log in to the Nextcloud Web interface, click your avatar,
and choose *Personal settings*. Then choose *Security* in the left
sidebar and scroll to the very bottom. There you can create an app password (which can
also be revoked in the future without changing your main user password).

#### NOTE
In den folgenden Beispielen sollten Sie **example.com/nextcloud** durch die URL Ihres Nextcloud-Servers (lassen Sie den Verzeichnisteil weg, wenn die Installation im Stammverzeichnis Ihrer Domain erfolgt) und **BENUTZERNAME** durch den Benutzernamen des verbindenden Benutzers ersetzen.

You can find the WebDAV URL in **Files settings** under **WebDAV** in your Nextcloud account.


## Zugriff auf Dateien unter Linux

Sie können auf Dateien in Linux-Betriebssystemen mit den folgenden Methoden zugreifen.

### Nautilus-Dateimanager

**When you configure your Nextcloud account in the** [GNOME Control Center](../groupware/sync_gnome.md), **your files will automatically be mounted
by Nautilus as a WebDAV share, unless you deselect file access**.

Sie können Ihre Nextcloud-Dateien auch manuell einhängen. Benutzen Sie das `davs://` Protokoll, um den Nautilus-Dateimanager mit Ihrer Nextcloud-Freigabe zu verbinden:

```default
davs://example.com/nextcloud/remote.php/dav/files/USERNAME/
```

#### NOTE
Wenn die Verbindung zu Ihrem Server nicht über HTTPS gesichert ist, verwenden Sie `dav://` statt `davs://`:


#### NOTE
Die gleiche Methode funktioniert für andere Dateimanager, die GVFS verwenden, wie zum Beispiel Caja von MATE und Nemo von Cinnamon.

### Accessing files with KDE and Dolphin

1. Zu Systemeinstellungen navigieren -> Netzwerk -> Online-Konten
2. Auf „Konto hinzufügen …“ klicken
3. Nextcloud klicken
4. Geben Sie Ihre Serveradresse ein
5. Folgen Sie den Anweisungen auf dem Bildschirm, um sich anzumelden
6. Stellen Sie nach der Anmeldung sicher, dass Sie im Abschnitt „Dieses Konto verwenden für“ die Option „Speicher“ aktivieren.
7. Sie können nun auf Ihre Dateien in Dolphin unter „Netzwerk“ in der Seitenleiste zugreifen
8. (Optional) To add this location as a shortcut in the sidebar, right-click „Nextcloud Storage“, then click „Add to Places“
9. (Optional) To customize the shortcut, right-click it in the sidebar, then click „Edit…“ and customize the icon and label

## WebDAV-Speicher über die Linux-Kommandozeile einbinden

Sie können WebDAV-Speicher über die Linux-Befehlszeile einhängen. Dies ist nützlich, wenn Sie auf Nextcloud wie auf jedes andere entfernte Dateisystem zugreifen möchten. Das folgende Beispiel zeigt, wie Sie eine persönliche Freigabe erstellen und bei jeder Anmeldung an Ihrem Linux-Computer automatisch bereitstellen lassen.

1. Installieren Sie den **dav2fs**-Treiber für WebDAV-Dateisysteme. Dieser Treiber ermöglicht, freigegebene WebDAV-Verzeichnisse genau so wie andere entfernte Dateisysteme einzubinden.
   Verwenden Sie diesen Befehl für eine Installation unter Debian/Ubuntu:
   ```default
   apt-get install davfs2
   ```
2. Verwenden Sie diesen Befehl für eine Installation unter CentOS, Fedora oder openSUSE:
   ```default
   yum install davfs2
   ```
3. Fügen Sie sich selbst zur `davfs2`-Gruppe hinzu:
   ```default
   usermod -aG davfs2 <username>
   ```

#### NOTE
If the davfs2 group doesn’t exist after installing the package, you may need to create it yourself and, possibly, adjust the davfs config file to use the group after you’ve created it.

1. Erstellen Sie dann in Ihrem Home-Verzeichnis ein `nextcloud`-Verzeichnis für den Mount-Punkt und `.davfs2/` für Ihre persönliche Konfigurationsdatei:
   ```default
   mkdir ~/nextcloud
   mkdir ~/.davfs2
   ```
2. Kopieren Sie `/etc/davfs2/secrets` nach `~/.davfs2`:
   ```default
   cp  /etc/davfs2/secrets ~/.davfs2/secrets
   ```
3. Legen Sie sich als Eigentümer fest und setzen Sie die Berechtigungen nur für den Eigentümer auf Lese- und Schreibzugriff:
   ```default
   chown <linux_username>:<linux_username> ~/.davfs2/secrets
   chmod 600 ~/.davfs2/secrets
   ```
4. Fügen Sie Ihre Nextcloud-Logindaten am Ende der `secrets`-Datei ein. Verwenden Sie dabei Ihre eigene Nextcloud-Serveradresse, Ihren Benutzernamen und Ihr Passwort:
   ```default
   https://example.com/nextcloud/remote.php/dav/files/USERNAME/ <username> <password>
   or
   $PathToMountPoint $USERNAME $PASSWORD
   for example
   /home/user/nextcloud john 1234
   ```
5. Fügen Sie die Mount-Informationen zu `/etc/fstab` hinzu:
   ```default
   https://example.com/nextcloud/remote.php/dav/files/USERNAME/ /home/<linux_username>/nextcloud davfs user,rw,auto 0 0
   ```
6. Prüfen Sie jetzt, ob die Freigabe korrekt eingebunden wird und die Anmeldung funktioniert, indem Sie den folgenden Befehl eingeben. Wenn alles richtig eingerichtet ist, brauchen Sie keine Root-Rechte:
   ```default
   mount ~/nextcloud
   ```
7. Sie sollten auch in der Lage sein, das Verzeichnis wieder auszuhängen:
   ```default
   umount ~/nextcloud
   ```

Wenn Sie sich jetzt an Ihrem Linux-System anmelden, sollte Ihre Nextcloud-Freigabe jedes Mal automatisch via WebDAV in Ihr `~/nextcloud`-Verzeichnis eingehängt werden. Wenn Sie diese lieber von Hand einhängen wollen, ändern Sie `auto` in `noauto` in `/etc/fstab`.

## Bekannte Probleme

### Problem

Ressource vorübergehend nicht verfügbar

### Lösung

Wenn Sie Probleme dabei haben, eine Datei im Verzeichnis anzulegen, fügen Sie der Datei `/etc/davfs2/davfs2.conf` folgendes hinzu:

```default
use_locks 0
```

### Problem

Zertifikatswarnungen

### Lösung

Wenn Sie ein selbst signiertes Zertifikat benutzen, wird eine Warnung erscheinen. Um das zu ändern, müssen Sie `davfs2` konfigurieren, so dass Ihr Zertifikat erkannt wird. Kopieren Sie `mycertificate.pem` nach `/etc/davfs2/certs/`. Dann editieren Sie `/etc/davfs2/davfs2.conf` und kommentieren die Zeile `servercert` aus. Nun fügen Sie den Pfad Ihres Zertifikats hinzu wie in diesem Beispiel:

```default
servercert /etc/davfs2/certs/mycertificate.pem
```

## Dateizugriff mittels macOS

Auf Dateien mit macOS Finder zugreifen:

1. Wählen Sie in der oberen Menüleiste des Finders **Gehe zu > Mit Server verbinden…**:
   ![macOS Go menu with Connect to Server option highlighted](images/osx_webdav1.png)
2. Wenn das Fenster **Mit Server verbinden…** geöffnet wird, geben Sie die WebDAV-Adresse Ihres Nextcloud-Servers in das Feld **Serveradresse:** ein, z.B.:
   ```default
   https://cloud.YOURDOMAIN.com/remote.php/dav/files/USERNAME/
   ```

   ![macOS Connect to Server dialog with a Nextcloud WebDAV URL in the Server Address field](images/osx_webdav2.png)
3. Klicken Sie auf **Verbinden**. Ihr WebDAV-Server sollte auf dem Desktop als freigegebenes Laufwerk angezeigt werden.

## Dateizugriff unter Microsoft Windows

Wenn Sie die native Windows-Implementierung von WebDAV verwenden, können Sie Nextcloud mit dem Windows Explorer einem neuen Laufwerk zuordnen. Durch die Zuordnung zu einem Laufwerk können Sie auf einem Nextcloud-Server gespeicherte Dateien auf die gleiche Weise durchsuchen, wie Sie auf einem zugeordneten Netzlaufwerk gespeicherte Dateien durchsuchen würden.

Die Verwendung dieser Funktion erfordert eine Netzwerkverbindung. Wenn Sie Ihre Dateien offline ablegen möchten, verwenden Sie den Desktop-Client, um alle Dateien Ihrer Nextcloud mit einem oder mehreren Verzeichnissen Ihrer lokalen Festplatte zu synchronisieren.

#### NOTE
In Windows 10, Basic Authentication is allowed by default when HTTPS is enabled before mapping your drive.

Bei älteren Windows-Versionen müssen Sie die Verwendung der Standardauthentifizierung in der Windows-Registrierung zulassen:

* Starten Sie `regedit` und navigieren Sie zu `HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Services\WebClient\Parameters`.
* Erstellen oder bearbeiten Sie den Wert `BasicAuthLevel` (Windows Vista, 7 und 8) oder `UseBasicAuth` (Windows XP und Windows Server 2003), `DWORD` und setzen Sie seine Wert auf `1`. für SSL-Verbindungen. Ein Wert von `0` bedeutet, dass die Standardauthentifizierung deaktiviert ist, und ein Wert von `2` lässt sowohl SSL- als auch Nicht-SSL-Verbindungen zu (nicht empfohlen).
* Verlassen Sie Sie dann den Registry-Editor und starten Sie Ihren Computer neu.

### Zuordnen von Laufwerken über die Befehlszeile

Das folgende Beispiel zeigt, wie Sie mithilfe der Befehlszeile ein Laufwerk zuordnen können:

1. Öffnen Sie eine Kommandozeile in Windows.
2. Geben Sie die folgende Zeile in die Eingabeaufforderung ein, um sie dem Z-Laufwerk des Computers zuzuordnen:
   ```default
   net use Z: https://<drive_path>/remote.php/dav/files/USERNAME/ /user:youruser yourpassword
   ```

   mit <drive_path> als URL zu Ihrem Nexcloud-Server. Zum Besipiel:
   ```default
   net use Z: https://example.com/nextcloud/remote.php/dav/files/USERNAME/ /user:youruser yourpassword
   ```

   Der Computer verknüpft die Dateien Ihres Nextcloud-Kontos mit dem Laufwerksbuchstaben Z.

#### ERROR
Wenn Sie die folgende Fehlermeldung erhalten `Systemfehler 67 ist aufgetreten. Der Netzwerkname kann nicht gefunden werden.` oder häufig Verbindungsabbrüche auftreten, öffnen Sie die App **Dienste** und stellen Sie sicher, dass der Dienst `WebClient` läuft und automatisch beim Start gestartet wird.

#### NOTE
Obwohl dies nicht empfohlen wird, können Sie den Nextcloud-Server auch über HTTP bereitstellen, wobei die Verbindung unverschlüsselt bleibt.

> Wenn Sie HTTP-Verbindungen auf Geräten in einem öffentlichen Netzwerk nutzen möchten, empfehlen wir dringend die Verwendung eines VPN-Tunnels, um die nötige Sicherheit zu gewährleisten.

Eine alternative Befehlssyntax lautet:

```default
net use Z: \\example.com@ssl\nextcloud\remote.php\dav /user:youruser
yourpassword
```

### Zuordnen von Laufwerken mit Windows Explorer

So ordnen Sie ein Laufwerk mit Microsoft Windows Explorer zu:

1. Öffnen Sie den Windows Explorer an Ihrem Computer mit MS Windows.
2. Klicken Sie rechts auf **Computer** und wählen Sie **Netzlaufwerk verbinden…** aus dem Ausklapp-Menü.
3. Wählen Sie ein lokales Netzwerklaufwerk aus, dem Sie Nextcloud zuordnen möchten.
4. Geben Sie die Adresse Ihrer Nextcloud-Instanz an, gefolgt von **/remote.php/dav/files/BENUTZERNAME/**.

   Zum Beispiel:
   ```default
   https://example.com/nextcloud/remote.php/dav/files/USERNAME/
   ```

   #### NOTE
   Aktivieren Sie bei SSL-geschützten Servern **Bei der Anmeldung wiederherstellen**, um sicherzustellen, dass die Zuordnung bei nachfolgenden Neustarts bestehen bleibt. Wenn Sie sich als anderer Benutzer mit dem Nextcloud-Server verbinden möchten, aktivieren Sie **Mit anderen Anmeldeinformationen verbinden**.

   ![Windows Explorer Map Network Drive wizard with a Nextcloud WebDAV URL entered](images/explorer_webdav.png)
5. Auf `Beenden` klicken.

Windows Explorer ordnet das Netzlaufwerk zu und stellt Ihre Nextcloud-Instanz zur Verfügung.

## Zugriff auf Dateien mittels Cyberduck

[Cyberduck](https://cyberduck.io/) ist ein Open-Source-Browser für FTP, SFTP, WebDAV, OpenStack Swift und Amazon S3, der für Dateiübertragungen unter macOS und Windows entwickelt wurde.

#### NOTE
Dieses Beispiel verwendet Cyberduck in der Version 4.2.1.

Cyberduck verwenden:

1. Geben Sie einen Server ohne führende Protokollinformationen an.

   Zum Besipiel: `example.com`
2. Definieren Sie den gewünschten Port

   Welchen Port Sie wählen, hängt davon ab, ob Ihr Nextcloud-Server SSL unterstützt oder nicht. Cyberduck erfordert, dass Sie einen anderen Verbindungstyp auswählen, wenn Sie SSL verwenden möchten.

   Zum Beispiel:
   : * `80` für unverschlüsseltes WebDAV
     * `443` für sicheres WebDAV (HTTPS/SSL)
3. Verwenden Sie das Dropdown-Menü „Weitere Optionen“, um den Rest Ihrer WebDAV-URL zum Feld ‚Pfad‘ hinzuzufügen.

   Z. B.: „remote.php/dav/files/BENUTZERNAME/“.

Jetzt ermöglicht Cyberduck den Dateizugriff auf den Nextcloud-Server.

## Zugriff auf öffentliche Freigaben über WebDAV

Nextcloud bietet die Möglichkeit, anonym über WebDAV auf öffentliche Freigaben zuzugreifen.

Um auf die öffentliche Freigabe zuzugreifen, öffnen Sie:

```default
https://example.com/nextcloud/public.php/dav/$TOKEN
```

in a WebDAV client, use `$TOKEN` as the share token. For example, with a share link [https://example.com/s/kFy9Lek5sm928xP](https://example.com/s/kFy9Lek5sm928xP), `kFy9Lek5sm928xP` will be the share token.

If a password is set for the share then use `anonymous` as the username and the share password as the password.

#### NOTE
**Einstellungen** → **Verwaltung** → **Freigabe** → **Benutzern auf diesem Server erlauben, Freigaben an andere Server zu senden**. Diese Option ermöglicht auch den WebDAV-Zugriff auf öffentliche Freigaben und muss aktiviert werden, damit diese Funktion funktioniert, außer wenn cURL verwendet wird (siehe unten).

## Bekannte Probleme

### Problem

WebDAV access is very slow or times out.

### Lösung

When using a third-party WebDAV client (including your operating system’s built-in
client), you should authenticate with an **application password** rather than your
regular account password. Using a regular password carries a significant performance
penalty because Nextcloud must perform additional work to verify it on every request.
Using an application password removes this overhead and can improve transfer speeds
substantially.

To create an application password, log in to the Nextcloud web interface, click your
avatar, choose **Personal settings**, then open the **Security** section in the left
sidebar and scroll to the bottom. Create an app password there and use it in your
WebDAV client instead of your main password.

### Problem

Windows stellt keine Verbindung über HTTPS her.

### Lösung 1

Der Windows WebDAV-Client unterstützt möglicherweise keine Server Name Indication (SNI) bei verschlüsselten Verbindungen. Wenn Sie einen Fehler beim Einbinden einer SSL-verschlüsselten Nextcloud-Instanz feststellen, wenden Sie sich an Ihren Provider, um Ihremn SSL-basierten Server  eine dedizierte IP-Adresse zuzuweisen.

### Lösung 2

Der Windows WebDAV-Client unterstützt möglicherweise keine TLSv1.1- und TLSv1.2-Verbindungen. Wenn Sie Ihre Serverkonfiguration so eingeschränkt haben, dass nur TLSv1.1 und höher unterstützt werden, kann die Verbindung zu Ihrem Server fehlschlagen. Weitere Informationen finden Sie in der [WinHTTP](https://msdn.microsoft.com/en-us/library/windows/desktop/aa382925.aspx#WinHTTP_5.1_Features)-Dokumentation.

### Problem

Sie erhalten folgende Fehlermeldung: **Error 0x800700DF: Die Datei ist größer als die erlaubte Dateigröße und kann nicht gespeichert werden.**

### Lösung

Windows begrenzt die maximale Größe, die eine von oder zu einer WebDAV-Freigabe übertragene Datei haben darf. Sie können den Wert `FileSizeLimitInBytes` in `HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\WebClient\\Parameters` erhöhen, indem Sie auf **Ändern** klicken.

Um die Begrenzung auf den Maximalwert von 4 GB zu erhöhen, wählen Sie **Dezimal**, geben Sie einen Wert von `4294967295` ein und starten Sie Windows neu oder starten Sie den Dienst **WebClient** neu.

### Problem

Adding a WebDAV drive on Windows with the steps above does not display the correct
available Nextcloud space and instead shows the size and free space of the C: drive.

### Antwort

Unfortunately, this is a limitation of WebDAV itself, because it does not provide a
way for the client to retrieve available free space from the server. Windows automatically
falls back to the size and free space of the C: drive. There is no direct solution
for this limitation.

### Problem

Der Zugriff auf Ihre Dateien aus Microsoft Office über WebDAV schlägt fehl.

### Lösung

Bekannte Probleme und ihre Lösungen sind im Artikel [KB2123563](https://support.microsoft.com/kb/2123563) dokumentiert.

### Problem

Nextcloud kann unter Windows nicht mit einem selbstsignierten Zertifikat als WebDAV-Laufwerk zugeordnet werden.

### Lösung

1. Access your Nextcloud instance in your preferred Web browser.
2. Klicken Sie sich durch, bis Sie zum Zertifikatsfehler in der Browser-Statuszeile gelangen.
3. Sehen Sie sich das Zertifikat an und wählen Sie dann auf der Registerkarte “Details“ die Option ‚In Datei kopieren‘ aus.
4. Speichern Sie die Datei unter einem beliebigen Namen auf Ihrem Desktop, zum Beispiel `meineNextcloud.pem`.
5. Gehen Sie zu Startmenü > Ausführen, geben Sie MMC ein und klicken Sie auf ‚OK‘, um die Microsoft Management Console zu öffnen.
6. Gehen Sie zu Datei > Snap-In hinzufügen/entfernen.
7. Wählen Sie „Zertifikate“ aus, klicken Sie auf ‚Hinzufügen‘, wählen Sie ‚Mein Benutzerkonto‘, dann ‚Fertig stellen‘ und schließlich ‚OK‘.
8. Navigieren Sie hinab zu „Trust Root Certification Authorities“, „Certificates“.
9. Klicken Sie mit der rechten Maustaste auf „Zertifikat“, wählen Sie „Alle Aufgaben“ und „Importieren“.
10. Wählen Sie das gespeicherte Zertifikat auf dem Desktop aus.
11. Wählen Sie „Alle Zertifikate im folgenden Store platzieren“ und klicken Sie auf „Durchsuchen“.
12. Aktivieren Sie das Kontrollkästchen „Physische Speicher anzeigen“, erweitern Sie „Vertrauenswürdige Stammzertifizierungsstellen“, wählen Sie dort „Lokaler Computer“ aus, klicken Sie auf ‚OK‘ und schließen Sie den Import ab.
13. Überprüfen Sie die Liste, um sicherzustellen, dass das Zertifikat angezeigt wird. Sie müssen wahrscheinlich aktualisieren, damit es angezeigt wird.
14. MMC verlassen.

Für Firefox-Benutzer:

1. Starten Sie Ihren Browser, gehen Sie zu Anwendungsmenü > Verlauf > Aktuellen Verlauf löschen…
2. Wählen Sie ‚Alles‘ im Dropdown-Menü ‚Zu löschender Zeitraum‘ aus
3. Aktivieren Sie das Kontrollkästchen ‚Aktive Anmeldungen‘.
4. Klicken Sie auf die Schaltfläche „Jetzt löschen“.
5. Schließen Sie den Browser, öffnen Sie ihn erneut und testen Sie, ob es funktioniert.

Für Benutzer von Chrome-basierten Browsern (Chrome, Chromium, Microsoft Edge):

1. Öffnen Sie die Windows-Systemsteuerung und navigieren Sie nach unten zu „Internetoptionen“.
2. Klicken Sie auf der Registerkarte „Inhalt“ auf die Schaltfläche „SSL-Status löschen“.
3. Schließen Sie den Browser, öffnen Sie ihn erneut und testen Sie, ob es funktioniert.

## Zugriff auf Dateien mittels cURL

Da WebDAV eine Erweiterung von HTTP ist, kann cURL zum Skripten von Dateivorgängen verwendet werden.

#### NOTE
**Einstellungen** → **Verwaltung** → **Freigabe** → **Benutzern auf diesem Server erlauben, Freigaben an andere Server zu senden**. Wenn diese Option deaktiviert ist, muss die Option `--header "X-Requested-With: XMLHttpRequest"` an cURL übergeben werden.

So erstellen Sie einen Ordner mit dem aktuellen Datum als Namen:

```bash
$ curl -u user:pass -X MKCOL "https://example.com/nextcloud/remote.php/dav/files/USERNAME/$(date '+%d-%b-%Y')"
```

So laden Sie eine Datei `error.log` in dieses Verzeichnis hoch:

```bash
$ curl -u user:pass -T error.log "https://example.com/nextcloud/remote.php/dav/files/USERNAME/$(date '+%d-%b-%Y')/error.log"
```

Um eine Datei zu verschieben:

```bash
$ curl -u user:pass -X MOVE --header 'Destination: https://example.com/nextcloud/remote.php/dav/files/USERNAME/target.jpg' https://example.com/nextcloud/remote.php/dav/files/USERNAME/source.jpg
```

So erhalten Sie die Eigenschaften der Dateien im Stammverzeichnis:

```bash
$ curl -X PROPFIND -H "Depth: 1" -u user:pass https://example.com/nextcloud/remote.php/dav/files/USERNAME/ | xml_pp
<?xml version="1.0" encoding="utf-8"?>
<d:multistatus xmlns:d="DAV:" xmlns:oc="http://nextcloud.org/ns" xmlns:s="http://sabredav.org/ns">
  <d:response>
    <d:href>/nextcloud/remote.php/dav/files/USERNAME/</d:href>
    <d:propstat>
      <d:prop>
        <d:getlastmodified>Tue, 13 Oct 2015 17:07:45 GMT</d:getlastmodified>
        <d:resourcetype>
          <d:collection/>
        </d:resourcetype>
        <d:quota-used-bytes>163</d:quota-used-bytes>
        <d:quota-available-bytes>11802275840</d:quota-available-bytes>
        <d:getetag>"561d3a6139d05"</d:getetag>
      </d:prop>
      <d:status>HTTP/1.1 200 OK</d:status>
    </d:propstat>
  </d:response>
  <d:response>
    <d:href>/nextcloud/remote.php/dav/files/USERNAME/welcome.txt</d:href>
    <d:propstat>
      <d:prop>
        <d:getlastmodified>Tue, 13 Oct 2015 17:07:35 GMT</d:getlastmodified>
        <d:getcontentlength>163</d:getcontentlength>
        <d:resourcetype/>
        <d:getetag>"47465fae667b2d0fee154f5e17d1f0f1"</d:getetag>
        <d:getcontenttype>text/plain</d:getcontenttype>
      </d:prop>
      <d:status>HTTP/1.1 200 OK</d:status>
    </d:propstat>
  </d:response>
</d:multistatus>
```

## Zugriff auf Dateien mittels WinSCP

[WinSCP](https://winscp.net/eng/docs/introduction/) is a free, open-source SFTP,
FTP, WebDAV, S3, and SCP client for Windows. Its main function is file transfer
between a local and a remote computer. WinSCP also offers scripting and basic file
management functionality.

Sie können die portable Version von WinSCP [herunterladen](https://winscp.net/eng/downloads.php/) und sie unter Linux mit [Wine](https://wiki.winehq.org/Main_Page/) ausführen.

To run WinSCP on Linux, install Wine through your distribution’s package manager,
then run: `wine WinSCP.exe`.

Um sich mit Nextcloud zu verbinden:

* WinSCP starten
* Im Menü auf ‚Sitzung‘ drücken
* Die Menüoption ‚Neue Sitzung‘ drücken
* Wählen Sie im Dropdown-Menü ‚Dateiprotokoll‘ WebDAV
* Wählen Sie im Dropdown-Menü ‚Verschlüsselung‘ TLS/SSL Implizite Verschlüsselung
* Füllen Sie das Feld für den Hostnamen aus: `beispiel.de`
* Füllen Sie das Feld für den Benutzernamen aus: `NEXTCLOUDUSERNAME`
* Füllen Sie das Passwortfeld aus: `NEXTCLOUDPASSWORD`
* Die Schaltfläche ‚Erweitert …‘ drücken
* Navigieren Sie zu ‚Umgebung‘, ‚Verzeichnisse‘ auf der linken Seite
* Fülle das Feld ‚Remote-Verzeichnis‘ wie folgt aus: `/nextcloud/remote.php/dav/files/NEXTCLOUDUSERNAME/`
* Die Schaltfläche ‚OK‘ drücken
* Die Schaltfläche ‚Speichern‘ drücken
* Die gewünschten Optionen auswählen und die Taste ‚OK‘ drücken
* Die Schaltfläche ‚Anmelden‘ drücken, um sich mit Nextcloud zu verbinden

#### NOTE
If you use TOTP, use an app password. At the time of writing (2022-11-07),
WinSCP does not support TOTP with Nextcloud.
