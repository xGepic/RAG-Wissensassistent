#!/usr/bin/env bash
# Importiert das deutsche Nextcloud-Benutzerhandbuch einmalig als Markdown nach korpus/nextcloud (Ticket 06).
# Quelle: https://github.com/nextcloud/documentation, Lizenz CC BY 3.0 Unported (Datei COPYING im Original-Repo).
# Braucht nur git und Docker. Python (Sphinx) läuft ausschließlich im Container, nicht im Laufzeitpfad (ADR 0002).
# Aufruf aus der Repo-Wurzel: tools/nextcloud-import.sh [stable35]
set -euo pipefail

ZWEIG="${1:-stable35}"
ZIEL="$(pwd)/korpus/nextcloud"
TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT

git -c core.autocrlf=false clone -q --depth 1 --branch "$ZWEIG" https://github.com/nextcloud/documentation "$TMP/doku"
grep -q "Attribution 3.0 Unported" "$TMP/doku/COPYING" || { echo "Lizenz in COPYING ist nicht CC BY 3.0, Abbruch" >&2; exit 1; }
COMMIT=$(git -C "$TMP/doku" log -1 --format=%H)
DATUM=$(git -C "$TMP/doku" log -1 --format=%cs)

# Git Bash unter Windows: Pfad für Docker umwandeln und keine automatische Pfadkonvertierung.
export MSYS_NO_PATHCONV=1
HOST="$(cygpath -w "$TMP/doku" 2>/dev/null || echo "$TMP/doku")"

docker run --rm -v "$HOST:/doku" -w /doku/user_manual -e DATUM="$DATUM" python:3.13-slim bash -euo pipefail -c '
  pip install -q --root-user-action=ignore -r ../requirements.txt sphinx-markdown-builder
  # Nur reines CC BY ist erlaubt (kein SA/NC/ND); geprüft an den RST-Quellen, nicht erst am Markdown.
  ! grep -rhoE "SPDX-License-Identifier: [^ ]+" --include=*.rst . | grep -vE ": CC-BY-[0-9.]+$" || { echo "RST-Quelle mit anderer Lizenz als CC BY, Abbruch" >&2; exit 1; }
  # Wie das Makefile des Original-Repos: .pot -> .po, de_DE -> de, dann Sphinx mit language=de.
  sh ../build/change_file_extension.sh
  mv locale/de_DE locale/de
  sphinx-build -q -b markdown -D language=de . /doku/md

  mkdir -p /doku/korpus
  cd /doku/md
  find . -name "*.md" ! -name contents.md | sort | while read -r f; do
    rel="${f#./}"
    id="nextcloud-$(echo "${rel%.md}" | tr "/_" "--")"
    lizenz="$(grep -ho "SPDX-License-Identifier: [^ ]*" "/doku/user_manual/${rel%.md}.rst" 2>/dev/null | cut -d" " -f2 || true)"
    [ -z "$lizenz" ] || echo "$rel: $lizenz" >> /doku/korpus/LIZENZEN.txt
    inhalt="$(grep -v -e "^!\[" -e "<img" -e "^<!--.*-->$" -e "^<a id=\"[^\"]*\"></a>$" "$f")"
    titel="$(printf "%s\n" "$inhalt" | grep -m1 "^# " | sed "s/^# //; s/\\\\/\\\\\\\\/g; s/\"/\\\\\"/g")"
    # Seiten ohne Titel oder fast ohne Text (reine Inhaltsverzeichnisse) bringen der Suche nichts.
    [ -n "$titel" ] && [ "$(printf "%s\n" "$inhalt" | grep -c "[[:alpha:]]")" -ge 5 ] || continue
    mkdir -p "/doku/korpus/$(dirname "$rel")"
    printf -- "---\nid: %s\ntitel: \"%s\"\ngruppen: [alle]\ngueltig_ab: %s\n---\n\n%s\n" "$id" "$titel" "$DATUM" "$inhalt" > "/doku/korpus/$rel"
  done
  chmod -R a+rwX /doku/korpus /doku/md
'

rm -rf "$ZIEL"
mkdir -p "$ZIEL"
cp -r "$TMP/doku/korpus/." "$ZIEL/"
rm -f "$ZIEL/LIZENZEN.txt"
cat > "$ZIEL/QUELLE.txt" <<HINWEIS
Nextcloud-Benutzerhandbuch (deutsch), importiert mit tools/nextcloud-import.sh

Quelle:  https://github.com/nextcloud/documentation (Zweig $ZWEIG, Commit $COMMIT vom $DATUM)
Urheber: Nextcloud GmbH und Nextcloud-Mitwirkende; deutsche Übersetzung durch die Nextcloud-Community (Transifex)
Lizenz:  Creative Commons Namensnennung 3.0 Unported (CC BY 3.0), https://creativecommons.org/licenses/by/3.0/
Änderungen: aus RST und Übersetzungsdateien per Sphinx in Markdown umgewandelt, Bilder entfernt,
            Frontmatter (ID, Titel, Gruppen, Gültig-ab) ergänzt, Seiten ohne nennenswerten Text weggelassen.

Seiten mit eigener Lizenzangabe (SPDX) statt CC BY 3.0:
$(cat "$TMP/doku/korpus/LIZENZEN.txt" 2>/dev/null || echo "keine")
HINWEIS
echo "$(find "$ZIEL" -name '*.md' | wc -l) Dokumente nach $ZIEL importiert (Commit $COMMIT)."
