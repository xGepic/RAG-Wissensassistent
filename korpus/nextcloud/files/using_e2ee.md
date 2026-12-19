---
id: nextcloud-files-using-e2ee
titel: "Ende-zu-Ende-Verschlüsselung verwenden"
gruppen: [alle]
gueltig_ab: 2026-12-18
---

# Ende-zu-Ende-Verschlüsselung verwenden

Wenn die serverseitige Verschlüsselung aktiviert ist, bietet Nextcloud die Möglichkeit, Ihre Dateien auf Ihren Geräten zu verschlüsseln. Dies wird als Ende-zu-Ende-Verschlüsselung (E2EE) bezeichnet, da die Dateien auf Ihrem Gerät verschlüsselt und nur dort entschlüsselt werden. Der Server erhält niemals Zugriff auf die unverschlüsselten Dateien, wodurch die Privatsphäre der Nutzer und die Datensicherheit zusätzlich geschützt werden.

## E2EE aktivieren

If your administrator has enabled the [End-to-End Encryption app](https://apps.nextcloud.com/apps/end_to_end_encryption), you can start using it from one of your devices.
Open the settings of the Nextcloud client and look for the E2EE encryption settings.

<details>
<summary>Desktop</summary>![E2EE im Desktop-Client einrichten](images/e2ee-desktop-setup.png)</details><details>
<summary>Android</summary>![E2EE unter Android einrichten](images/e2ee-android-setup.png)</details><details>
<summary>iOS</summary>![E2EE unter iOS einrichten Schritt 1](images/e2ee-ios-setup-1.png)![E2EE unter iOS einrichten Schritt 2](images/e2ee-ios-setup-2.png)![E2EE unter iOS einrichten Schritt 3](images/e2ee-ios-setup-3.png)</details><details>
<summary>Web</summary>

#### WARNING
Die Verschlüsselung eines Ordners kann nicht im Browser aktiviert werden. Dies muss über eine Client-Anwendung erfolgen, entweder auf einem Desktop- oder einem Mobilgerät.

</details><br />

## Einen Ordner verschlüsseln

#### WARNING
Die Verschlüsselung kann nur für leere Ordner aktiviert werden.

<details>
<summary>Desktop</summary>![Einen Ordner mit dem Desktop-Client verschlüsseln Schritt 1](images/e2ee-desktop-encrypt-1.png)![Einen Ordner mit dem Desktop-Client verschlüsseln Schritt 2](images/e2ee-desktop-encrypt-2.png)![Einen Ordner mit dem Desktop-Client verschlüsseln Schritt 3](images/e2ee-desktop-encrypt-3.png)</details><details>
<summary>Android</summary>![Einen Ordner auf einem Android-Gerät verschlüsseln](images/e2ee-android-encrypt.png)</details><details>
<summary>iOS</summary>![Einen Ordner auf einem iOS-Gerät verschlüsseln](images/e2ee-ios-encrypt.png)</details><details>
<summary>Web</summary>

#### WARNING
Die Verschlüsselung eines Ordners kann nicht im Browser aktiviert werden. Dies muss über eine Client-Anwendung erfolgen, entweder auf einem Desktop- oder einem Mobilgerät.

</details><br />

## Ein E2EE-Gerät hinzufügen

<details>
<summary>Desktop</summary>![Einen neuen Desktop-Client einrichten](images/e2ee-desktop-add.png)</details><details>
<summary>Android</summary>![Ein neues Android-Gerät einrichten](images/e2ee-android-add.png)</details><details>
<summary>iOS</summary>![Ein neues iOS-Gerät einrichten](images/e2ee-ios-add.png)</details><details>
<summary>Web</summary>

Aktivieren Sie zunächst die Ende-zu-Ende-Verschlüsselung (E2EE) in den persönlichen Einstellungen Ihres Browsers. Dies ist erforderlich, da E2EE im Browser weniger sicher ist und Sie dem Administrator uneingeschränkt vertrauen müssen, dass er den vom Browser ausgeführten Quellcode nicht verändert. E2EE-Ordner sind derzeit schreibgeschützt. Daher ist es nicht möglich, E2EE-Dateien über den Browser hinzuzufügen, zu entfernen, zu bearbeiten oder freizugeben.


## Das Mnemonic anzeigen

Die Mnemonik ist eine Liste von Wörtern, die zum Ver- und Entschlüsseln Ihrer Dateien verwendet wird. Es ist wichtig, diese Mnemonik sicher aufzubewahren, da sie die einzige Möglichkeit darstellt, auf Ihre Dateien zuzugreifen, falls Sie den Zugriff auf Ihr Gerät verlieren. Wenn Sie den Zugriff auf Ihre Mnemonik verlieren, verlieren Sie auch den Zugriff auf Ihre Dateien.

<details>
<summary>Desktop</summary>![Das Mnemonic im Desktop-Client anzeigen](images/e2ee-desktop-mnemonic.png)</details><details>
<summary>Android</summary>![Das Mnemonic auf einem Android-Gerät anzeigen](images/e2ee-android-mnemonic.png)</details><details>
<summary>iOS</summary>![Das Mnemonic auf einem iOS-Gerät anzeigen](images/e2ee-ios-mnemonic.png)</details><details>
<summary>Web</summary>

#### WARNING
Die Merkhilfe kann im Browser nicht angezeigt werden.

</details><br />
