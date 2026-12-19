---
id: nextcloud-groupware-contacts
titel: "Verwenden der Kontakte-App"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Verwenden der Kontakte-App

Die Kontakte-App ist in Nextcloud 35 standardmäßig nicht aktiviert und muss separat aus unserem App Store installiert werden.

The Nextcloud Contacts app is similar to other mobile contact applications, but
with more functionality.
This section covers the basic features that will help you maintain your address book
in the application.

Im Folgenden erfahren Sie, wie Sie Kontakte hinzufügen, bearbeiten oder entfernen, ein Kontaktbild hochladen und Ihre Adressbücher verwalten können.

## Kontakte hinzufügen

Wenn Sie zum ersten Mal auf die Kontakte-App zugreifen, wird das Systemadressbuch mit allen Benutzern der Instanz, die Sie sehen dürfen, sowie einem leeren Standardadressbuch verfügbar:


Um Kontakte in Ihr Adressbuch einzupflegen, können Sie eine der folgenden Vorgehensweisen wählen:

* So importieren Sie Kontakte mithilfe einer VCF-Datei (Virtual Contact File/vCard)
* Kontakte manuell hinzufügen

Der schnellste Weg, um einen Kontakt hinzuzufügen, ist mithilfe einer VCF-Datei (Virtual Contact File/vCard).

### Virtuelle Kontakte importieren

So importieren Sie Kontakte mithilfe einer VCF / vCard-Datei:

1. An **Import contacts** button is shown when you have no contacts yet.
2. Am unteren Rand der linken Seitenleiste finden Sie die Schaltfläche „Einstellungen“, neben dem Zahnradsymbol:
   > ![Kontakteinstellungsschaltfläche](images/contact_bottombar.png)
3. Klicken Sie auf die Zahnradschaltfläche. Die Schaltfläche „Importieren“ der Kontakte-App wird angezeigt:
   > ![Feld zum Hochladen der Kontakte](images/contact_uploadbutton.png)

#### NOTE
Die Kontakte-App unterstützt nur den Import von vCards Version 3.0 und 4.0.

1. Klicken Sie auf die Schaltfläche „Importieren“ und laden Sie Ihre VCF/vCard-Datei hoch.

Nach Abschluss des Imports wird Ihr neuer Kontakt in Ihrem Adressbuch angezeigt.

### Kontakte manuell hinzufügen

Wenn Sie keine virtuellen Kontakte importieren können, können Sie mit der Kontakte-App neue Kontakte über **+ Neuer Kontakt** hinzufügen.

Einen neuen Kontakt erstellen:

1. Auf  `+Neuer Kontakt` klicken.

   Die Konfiguration „Ansicht bearbeiten“ wird im Feld „Anwendungsansicht“ geöffnet:

> ![image](images/contact_new.png)
1. Geben Sie die neuen Kontaktinformationen an und klicken Sie dann auf Speichern.
2. Der Ansichtsmodus wird mit den von Ihnen hinzugefügten Daten angezeigt

> ![image](images/contact_view_mode.png)

### Kontaktinformationen bearbeiten oder entfernen

Mit der Kontakte-App können Sie Kontaktinformationen bearbeiten oder entfernen.

So bearbeiten oder entfernen Sie Kontaktinformationen:

1. Navigieren Sie zu dem Kontakt, den Sie ändern möchten.
2. Wählen Sie die Informationen in dem Feld aus, das Sie bearbeiten oder entfernen möchten.
3. Nehmen Sie Ihre Änderungen vor oder klicken Sie auf den Papierkorb.

Änderungen oder Löschungen, die Sie an Kontaktinformationen vorgenommen haben, werden sofort übertragen.

Nicht alle Kontakte können von Ihnen bearbeitet werden. Im Systemadressbuch können Sie nur Ihre eigenen, nicht aber die Daten der anderen Benutzer ändern. Ihre eigenen Daten können auch in den [Benutzereinstellungen](../userpreferences.md) geändert werden.

### Kontaktbild

Um ein Bild für Ihren neuen Kontakt hinzuzufügen, klicken Sie auf den Button „Neues Bild hinzufügen“:


Nachdem Sie ein Kontaktbild festgelegt haben, sieht es so aus:


Wenn Sie das Bild austauschen, entfernen, in voller Größe ansehen oder herunterladen wollen, klicken Sie auf das Kontakt-Bild. Die folgenden Optionen werden angezeigt:


Wenn die Administration in den Groupware-Einstellungen Aktualisierungen aus sozialen Medien zulässt, können Benutzer Kontaktbilder auch direkt aus sozialen Netzwerken abrufen. In diesem Fall muss der Kontakt einen Benutzernamen im Bereich Soziale Medien hinterlegt haben. Jeder Eintrag eines unterstützten sozialen Netzwerks fügt einen Download-Eintrag für das jeweilige Netzwerk hinzu. Aktuell werden folgende soziale Netzwerke unterstützt:

- Instagram
- Mastodon
- Tumblr
- Diaspora
- Xing
- Telegram
- Gravatar

Social-Media-Avatare werden nur dann abgerufen, wenn sie öffentlich verfügbar sind und keine Anmeldung im jeweiligen sozialen Netzwerk erforderlich ist. In den Kontakteinstellungen auf der Kontaktseite können Sie automatische Aktualisierungen aus sozialen Medien aktivieren. Dadurch werden die Avatare wöchentlich mit den Daten der jeweiligen Social-Media-Profile aktualisiert. Die sozialen Netzwerke werden in der oben genannten Reihenfolge überprüft.

## Verwalten mehrerer Kontakte gleichzeitig

Mit der Kontakte-App können Sie mehrere Kontakte auswählen und Stapelaktionen für diese ausführen. Um mehrere Kontakte auszuwählen, klicken Sie entweder einzeln auf das Profilbild eines jeden Kontakts, oder auf das Profilbild des ersten Kontakts und dann bei gedrückter Umschalttaste auf einen weiteren Kontakt in der Liste, um alle Kontakte zwischen dem ersten und dem zweiten auszuwählen.

Dadurch wird oben in der Kontaktliste ein Menü mit verschiedenen Aktionen angezeigt, die Sie für die ausgewählten Kontakte ausführen können:


Im Stapelmodus hebt die Schaltfläche mit dem Kreuzsymbol die Auswahl aller ausgewählten Kontakte auf, während die Schaltfläche mit dem Papierkorbsymbol alle ausgewählten Kontakte löscht.

#### NOTE
Möglicherweise können Sie bestimmte Kontakte nicht ändern oder löschen, beispielsweise wenn sie sich in einem schreibgeschützten Adressbuch befinden. In diesem Fall werden entsprechende Aktionen deaktiviert.

### Zusammenführen doppelter Kontakte

Um Kontakte zusammenzuführen, wählen Sie zwei Kontakte aus und klicken Sie dann oben in der Kontaktliste auf das Symbol „Kontakte zusammenführen“. Daraufhin öffnet sich ein Dialog, der Ihnen beim Zusammenführen doppelter Kontakte hilft. Im Zusammenführungsdialog werden die Details beider Kontakte nebeneinander angezeigt, und Sie können auswählen, welche Details im zusammengeführten Kontakt erhalten bleiben sollen.

Alle Eigenschaften mit einer Radio-Schaltfläche (kreisförmig) können nur einen Wert haben, daher muss einer der beiden Werte ausgewählt werden (wie der Name des Kontakts, der nur einen Wert haben kann), während Kontrollkästchen (quadratische Schaltflächen) es Ihnen ermöglichen, beide Werte beizubehalten, falls gewünscht (wie Telefonnummern oder E-Mail-Adressen, die mehrere Werte haben können).

Wenn einer der Kontakte Teil einer oder mehrerer Gruppen ist, wird der zusammengeführte Kontakt standardmäßig allen Gruppen zugeordnet, denen die beiden Kontakte angehörten. Sie können während der Zusammenführung die Gruppen deaktivieren, wenn der zusammengeführte Kontakt nicht Teil dieser Gruppen sein soll.

#### NOTE
Derzeit können Sie jeweils nur zwei Kontakte zusammenführen. Dies gilt natürlich nur für Kontakte, die Sie bearbeiten können. Wenn die Zusammenführungsfunktion deaktiviert ist, überprüfen Sie, ob Sie Kontakte ausgewählt haben, die diesen Bedingungen entsprechen.

## Mark contacts as favorite

#### Versionadded
Added in version 8.4.

Now you can mark contacts as favorites to always find them at the top of your contacts list, without needing to search or filter.

To mark a contacts as favorite, hover over a contact, a star will show on the right. Click the star and a yellow star will appear on the contact’s avatar to confirm it’s been marked as a favorite.

To remove it form the favorite list - Hover over a favorited contact, and click the star on the right. The star will disappear and the contact will return to its alphabetical position in the list.


## Organisieren Sie Ihre Kontakte mit Kontaktgruppen

Kontaktgruppen helfen Ihnen, Ihre Kontakte in Gruppen zu organisieren.

Um eine neue Kontaktgruppe zu erstellen, klicken Sie in der linken Seitenleiste auf das Plus-Zeichen neben „Kontaktgruppen“.

#### NOTE
Kontaktgruppen müssen mindestens ein Mitglied haben, um gespeichert zu werden. Bitte beachten Sie, dass Sie Kontaktgruppen nur Kontakte aus beschreibbaren Adressbüchern hinzufügen können. Kontakte aus schreibgeschützten Adressbüchern, wie z. B. dem Systemadressbuch, können nicht hinzugefügt werden.

## Adressbücher hinzufügen und verwalten

Wenn Sie auf die Schaltfläche „Einstellungen“ (Zahnrad) unten in der linken Seitenleiste klicken, gelangen Sie zu den Einstellungen der Kontakte-App. Dieses Feld zeigt alle verfügbaren Adressbücher sowie bestimmte Optionen für jedes Adressbuch an und ermöglicht es Ihnen, neue Adressbücher zu erstellen, indem Sie einfach einen Namen für das neue Adressbuch angeben.


Im Bereich „Einstellungen“ können Sie auch Adressbücher teilen, exportieren und löschen. Hier finden Sie auch die URLs für CardDAV.

#### NOTE
Kontakte in deaktivierten Adressbüchern werden in der Kontakte-App und im Kontaktmenü nicht angezeigt.

Mehr Informationen über das Synchronisieren Ihres Adressbuchs mit iOS, macOS, Thunderbird und anderen CardDAV-Clients finden Sie unter [Groupware](index.md).

## Teams

Informelle Zusammenarbeit findet innerhalb von Organisationen statt: eine mehrwöchige Veranstaltung, eine kurze Ideenfindungssitzung zwischen Mitgliedern verschiedener Einheiten, Workshops, ein Ort zum Scherzen und zur Unterstützung der Teambildung, oder einfach in sehr organischen Organisationen, in denen die formale Struktur auf einem Minimum beibehalten wird.

For all these reasons, Nextcloud supports Teams, where every user is able to create its own team, a user-defined
aggregate of accounts. Teams can be used later on to share files and folders, added to Talk conversations, like a
regular group.

#### NOTE
Teams are managed in the **Teams** app, which has its own entry in the app navigation. The Contacts app manages
teams only on servers where the Teams app’s own interface has been disabled, in which case the team views described
below appear in Contacts instead.


### Eine Team erstellen

Im linken Menü auf das + neben Teams klicken. Danach einen Teamnamen festlegen. Wenn Sie auf dem Teamkonfigurationsbildschirm landen, können Sie:

- Fügen Sie Ihrem Team Mitglieder hinzu
- Durch Klicken auf das Drei-Punkte-Menü neben einem Benutzer können Sie seine Rolle innerhalb des Teams ändern.

### Teamrollen

Teams unterstützen vier Arten von Rollen:

- Mitglied
- Moderation
- Die Administration kann Teamoptionen konfigurieren (+ Moderationsberechtigungen)
- Besitzer

**Mitglied**

Mitglied ist die Rolle mit den niedrigsten Berechtigungen. Ein Mitglied kann nur auf die mit dem Team geteilten Ressourcen zugreifen und die Mitglieder des Teams anzeigen.

**Moderator**

Zusätzlich zu den Mitgliederberechtigungen kann die Moderation Mitglieder des Teams einladen, Einladungen bestätigen und verwalten.

**Administration**

Zusätzlich zu den Moderationsberechtigungen kann die Administration Teamoptionen konfigurieren.

**Besitzer**

Zusätzlich zu den Administrationsberechtigungen kann ein Eigentümer die Teamverantwortung auf ein anderes Teammitglied übertragen. Pro Team kann es nur einen Besitzer geben.

### Mitglieder zu einem Team hinzufügen

Lokale Konten, Gruppen, E-Mail-Adressen oder andere Teams können als Mitglieder zu einem Team hinzugefügt werden. Für eine Gruppe oder ein Team gilt die Rolle für alle Mitglieder der Gruppe oder des Teams.

### Teamoptionen

Zur Konfiguration eines Teams, zur Verwaltung von Einladungen und Mitgliedschaften, der Sichtbarkeit des Teams, der Zulassung weiterer Teammitgliedschaften und des Passwortschutzes stehen Ihnen verschiedene, selbsterklärende Optionen zur Verfügung.

**Verhindern, dass Teams Mitglieder eines anderen Teams sind**

Wenn diese Option aktiviert ist, kann das Team nicht mehr direkt als Mitglied eines anderen Teams hinzugefügt werden. Diese Einschränkung gilt jedoch nur für neue direkte Hinzufügungen. Bestehende Mitgliedschaften bleiben erhalten, und vererbte Mitgliedschaften sind weiterhin möglich, wenn dieses Team zu einem übergeordneten Team gehört, das an anderer Stelle hinzugefügt wird.

### Geteilte Elemente

#### Versionadded
Added in version 5.5: Nextcloud  25 or newer


Elemente, die zwischen zwei Kontakten geteilt werden, werden in der Kontakt-App angezeigt. Dazu gehören Medien, Kalenderereignisse, Chatrooms und geteilte Deck-Karten, die alle in den Kontaktdaten sichtbar sind. Diese Funktion ist auf Kontakte beschränkt, die im Systemadressbuch aufgeführt sind. Derzeit unterstützt unser System nur geteilte Elemente zwischen zwei Kontakten.
