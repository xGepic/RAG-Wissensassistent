---
id: nextcloud-desktop-usage
titel: "Verwenden des Synchronisierungsclients"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Verwenden des Synchronisierungsclients

Der Nextcloud Desktop Client bleibt im Hintergrund und ist als Symbol in der Taskleiste (Windows, KDE), der Menüleiste (macOS) oder im Benachrichtigungsbereich (Linux) sichtbar.


Die Statusanzeige zeigt Ihnen über Icons den aktuellen Status Ihrer Synchronisierung an. Der grüne Kreis mit dem weißen Häkchen zeigt Ihnen an, dass Ihre Synchronisierung aktuell ist und Sie mit Ihrem Nextcloud-Server verbunden sind.


Das blaue Symbol mit den weißen Halbkreisen bedeutet, dass die Synchronisierung läuft.


Das graue Symbol mit den parallelen Linien zeigt an, dass Ihre Synchronisierung angehalten wurde. (Höchstwahrscheinlich von Ihnen.)


Das graue Symbol mit drei weißen Punkten bedeutet, dass Ihr Synchronisierungsclient die Verbindung zu Ihrem Nextcloud-Server verloren hat.


Wenn Sie einen gelben Kreis mit dem Zeichen „!“ sehen, handelt es sich um das Informationssymbol. Klicken Sie darauf, um zu sehen, was es Ihnen zu sagen hat.


Der rote Kreis mit dem weißen „x“ weist auf einen Konfigurationsfehler hin, beispielsweise eine falsche Anmeldung oder Server-URL.

## Taskleistensymbol

Ein Rechtsklick auf das Taskleistensymbol öffnet ein Menü für den schnellen Zugriff auf mehrere Vorgänge.


Dieses Menü bietet die folgenden Optionen:

* Hauptdialog öffnen
* Synchronisierung pausieren/fortsetzen
* Einstellungen
* Nextcloud verlassen, abmelden und den Client schließen

Ein Linksklick auf Ihr Taskleistensymbol öffnet den Hauptdialog des Desktop-Clients.


Die Hauptdialoge zeigen aktuelle Aktivitäten, Fehler und Serverbenachrichtigungen.

Durch einen Klick auf den Hauptdialog und anschließendem Klick auf den Avatar des Benutzers können die Einstellungen geöffnet werden.

## Konfigurieren der Nextcloud-Kontoeinstellungen


Oben im Fenster befinden sich Registerkarten für jedes konfigurierte Synchronisierungskonto und zwei weitere für allgemeine und Netzwerkeinstellungen. Auf Ihren Kontoregisterkarten stehen Ihnen die folgenden Funktionen zur Verfügung:

* Verbindungsstatus, der Ihre Benutzernamen, sowie, mit welchem ​​Nextcloud-Server Sie verbunden sind, anzeigt.
* Verwendeter und verfügbarer Speicherplatz auf dem Server.
* Aktueller Synchronisierungsstatus.
* Schaltfläche **Ordnersynchronisierungsverbindung hinzufügen**.

Die kleine Schaltfläche mit den drei Punkten (das Überlaufmenü) rechts neben der Synchronisierungsstatusleiste bietet zusätzliche Optionen:

* Ordner öffnen
* Wählen Sie, was synchronisiert werden soll (dies wird nur angezeigt, wenn Ihr Dateibaum reduziert ist, und erweitert den Dateibaum)
* Syncronisierungung pausieren / fortsetzen
* Ordnersynchronisierungsverbindung entfernen
* Verfügbarkeit (Nur verfügbar, wenn die Unterstützung virtueller Dateien aktiviert ist)
* Virtuelle Dateiunterstützung aktivieren/Virtuelle Dateiunterstützung deaktivieren

**Ordner öffnen** öffnet Ihren lokalen Nextcloud-Synchronisierungsordner.

**Synchronisierung anhalten** pausiert Synchronisierungsvorgänge, ohne Änderungen an Ihrem Konto vorzunehmen. Die Aktualisierung von Datei- und Ordnerlisten wird fortgesetzt, ohne dass Dateien heruntergeladen oder aktualisiert werden. Um alle Synchronisierungsaktivitäten zu stoppen, verwenden Sie **Verbindung zur Ordnersynchronisierung entfernen**.


#### NOTE
Nextcloud speichert die Mtime (Änderungszeit) von Verzeichnissen nicht, aktualisiert jedoch die Mtimes von Dateien. Eine Diskussion hierzu finden Sie unter [Falsches Ordnerdatum beim Synchronisieren](https://github.com/owncloud/core/issues/7009).

## Neue Konten hinzufügen

Sie können mehrere Nextcloud-Konten in Ihrem Desktop-Sync-Client konfigurieren. Klicken Sie einfach auf die Schaltfläche **Konto** > **Neu hinzufügen** auf einer beliebigen Kontoregisterkarte, um ein neues Konto hinzuzufügen, und folgen Sie dann dem Assistenten zur Kontoerstellung. Das neue Konto wird als neue Registerkarte im Einstellungsdialog angezeigt, wo Sie seine Einstellungen jederzeit anpassen können. Verwenden Sie **Konto** > **Entfernen**, um Konten zu löschen.

## Dateimanager-Overlay-Symbole

Der Nextcloud-Synchronisierungsclient bietet zusätzlich zu den normalen Dateimanager-Overlay-Symbole für Ihren Systemdateimanager (Explorer unter Windows, Finder auf dem Mac und Nautilus unter Linux), um den Synchronisierungsstatus Ihrer Nextcloud-Dateien anzuzeigen.

Die Overlay-Symbole ähneln den oben vorgestellten Taskleistensymbolen. Sie verhalten sich bei Dateien und Verzeichnissen je nach Synchronisierungsstatus und Fehlern unterschiedlich.

Das Overlay-Symbol einer einzelnen Datei zeigt ihren aktuellen Synchronisierungsstatus an. Wenn die Datei mit der Serverversion synchronisiert ist, wird ein grünes Häkchen angezeigt.

Wenn die Datei bei der Synchronisierung ignoriert wird, beispielsweise weil sie sich auf Ihrer Ausschlussliste befindet oder weil es sich um einen symbolischen Link handelt, wird ein Warnsymbol angezeigt.

Wenn ein Synchronisierungsfehler vorliegt oder die Datei auf der schwarzen Liste steht, wird ein auffälliges rotes X angezeigt.

Wenn die Datei auf die Synchronisierung wartet oder gerade synchronisiert wird, wird als Overlay-Symbol ein blaues Kreissymbol angezeigt.

Wenn der Client offline ist, werden keine Symbole angezeigt, um darauf hinzuweisen, dass der Ordner derzeit nicht synchronisiert ist und keine Änderungen mit dem Server synchronisiert werden.

Das Overlay-Symbol eines synchronisierten Verzeichnisses zeigt den Status der Dateien im Verzeichnis an. Wenn Synchronisierungsfehler vorliegen, wird das Verzeichnis mit einem Warnsymbol gekennzeichnet.

Wenn ein Verzeichnis ignorierte Dateien enthält, die mit Warnsymbolen gekennzeichnet sind, ändert dies nichts am Status der übergeordneten Verzeichnisse.

## Benutzerstatus festlegen

Wenn Sie die Benutzerstatus-App auf Ihrem Nextcloud-Server installiert haben, können Sie Ihren Benutzerstatus vom Desktop-Client aus festlegen. Öffnen Sie dazu das Nextcloud-Fenster. Klicken Sie dann auf Ihren Avatar und anschließend auf die drei Punkte. Im sich öffnenden Menü klicken Sie auf **Status festlegen**.


In der sich öffnenden Auswahl können Sie Ihren Online-Status festlegen, indem Sie entweder auf **Online**, **Abwesend**, **Nicht stören** oder **Unsichtbar** klicken. Sie können auch eine benutzerdefinierte Statusmeldung mit dem Textfeld unten festlegen oder eine der vordefinierten Statusmeldungen unten auswählen. Es ist auch möglich, ein benutzerdefiniertes Emoji festzulegen, indem Sie auf die Schaltfläche mit dem Emoji neben dem Texteingabefeld klicken. Zuletzt möchten Sie möglicherweise festlegen, wann Ihr Benutzerstatus gelöscht werden soll. Sie können den Zeitraum auswählen, nach dem der Benutzerstatus gelöscht wird, indem Sie auf die Schaltfläche links neben dem Text **Statusmeldung löschen nach** klicken.


Wenn Sie mit dem von Ihnen erstellten Status zufrieden sind, können Sie diesen mit der Schaltfläche **Statusmeldung setzen** aktivieren. Wenn Sie bereits einen Status gesetzt haben, können Sie diesen mit einem Klick auf die Schaltfläche **Statusmeldung löschen** wieder löschen.

## Von Ihrem Desktop aus teilen

Der Nextcloud-Desktop-Sync-Client lässt sich in Ihren Dateimanager integrieren. Finder unter macOS und Explorer unter Windows. Linux-Benutzer müssen je nach verwendetem Dateimanager ein zusätzliches Paket installieren. Verfügbar sind beispielsweise „nautilus-nextcloud“ (Ubuntu/Debian), „dolphin-nextcloud“ (Kubuntu), „nemo-nextcloud“ und „caja-nextcloud“. Sie können Freigabelinks erstellen und mit internen Nextcloud-Benutzern auf dieselbe Weise teilen wie in Ihrer Nextcloud-Weboberfläche.

In your file explorer, click on a file and in the context menu go to
**Nextcloud** and then click on **Share options** to bring up the Share
dialog.


Von diesem Dialog aus können Sie eine Datei freigeben.


## Hauptfenster

Das Fenster „Allgemein“ bietet Konfigurationsoptionen wie **Beim Systemstart starten**, **Monochrome Symbole verwenden** und **Server-Benachrichtigungen anzeigen**. Hier finden Sie die Schaltfläche **Ignorierte Dateien bearbeiten**, um den Editor für ignorierte Dateien zu starten, sowie **Vor dem Herunterladen von Ordnern, die größer als [folder size] sind, um Bestätigung bitten**.


## Verwenden des Netzwerkfensters


Im Fenster „Netzwerkeinstellungen“ können Sie die Proxy-Einstellungen des Netzwerks festlegen und die Download- und Upload-Bandbreite begrenzen.



## Verwenden des Editors für ignorierte Dateien


Möglicherweise haben Sie einige lokale Dateien oder Verzeichnisse, die Sie nicht sichern und auf dem Server speichern möchten. Um diese Dateien oder Verzeichnisse zu identifizieren und auszuschließen, können Sie den *Editor für ignorierte Dateien* (Registerkarte Allgemein) verwenden.


Der Editor ist zu Ihrer Bequemlichkeit mit einer Standardliste typischer Ignoriermuster vorbelegt. Diese Muster sind in einer Systemdatei (normalerweise `sync-exclude.lst`) enthalten, die sich im Anwendungsverzeichnis des Nextcloud-Clients befindet. Sie können diese vorbelegten Muster nicht direkt im Editor ändern. Bei Bedarf können Sie jedoch mit der Maus über ein beliebiges Muster in der Liste fahren, um den Pfad und den Dateinamen anzuzeigen, der mit diesem Muster verknüpft ist, die Datei zu suchen und die Datei `sync-exclude.lst` zu bearbeiten.

#### NOTE
Das Ändern der globalen Ausschlussdefinitionsdatei kann den Client unbrauchbar machen oder zu unerwünschtem Verhalten führen.

Jede Zeile im Editor enthält eine Ignoriermusterzeichenfolge. Beim Erstellen benutzerdefinierter Muster können Sie neben normalen Zeichen zum Definieren eines Ignoriermusters auch Platzhalterzeichen zum Abgleichen von Werten verwenden. Sie können beispielsweise ein Sternchen (`*`) verwenden, um eine beliebige Anzahl von Zeichen zu identifizieren, oder ein Fragezeichen (`?`), um ein einzelnes Zeichen zu identifizieren.

Muster, die mit einem Schrägstrich (`/`) enden, werden nur auf Verzeichniskomponenten des überprüften Pfads angewendet.

#### NOTE
Benutzerdefinierte Einträge werden derzeit vom Editor nicht auf syntaktische Korrektheit überprüft, daher werden Ihnen keine Warnungen wegen falscher Syntax angezeigt. Wenn Ihre Synchronisierung nicht wie erwartet funktioniert, überprüfen Sie Ihre Syntax.

Auf jede Musterzeichenfolge in der Liste folgt ein Kontrollkästchen. Wenn das Kontrollkästchen ein Häkchen enthält, werden alle übereinstimmenden Dateien nicht nur ignoriert, sondern auch als „flüchtige Metadaten“ betrachtet und vom Client entfernt.

Zusätzlich zum Ausschließen von Dateien und Verzeichnissen, die in dieser Liste definierte Muster verwenden:

- Der Nextcloud-Client schließt immer Dateien aus, die Zeichen enthalten, die nicht mit anderen Dateisystemen synchronisiert werden können.
- Dateien, die während einer Synchronisierung einzelne Fehler verursachen, werden dreimal entfernt. Der Client bietet jedoch die Möglichkeit, eine Synchronisierung für fehlerhafte Dateien drei weitere Male zu wiederholen.
