#!/usr/bin/env bash
# Prints the CHANGELOG.md section of a version, without its heading, for the release notes.
# Usage: changelog-section.sh <version> [changelog file]. Fails when the version has no section or it is empty.
set -euo pipefail

version="$1"
file="${2:-CHANGELOG.md}"

# From "## [<version>]" up to the next "## [" heading or the link references at the end of the file
section="$(awk -v heading="## [$version]" '
  index($0, "## [") == 1 { if (found) exit; found = (index($0, heading) == 1); next }
  /^\[[^]]+\]: / { if (found) exit }
  found { print }
' "$file")"

# Drop the blank lines around it
section="$(printf '%s\n' "$section" | sed -e '/[^[:space:]]/,$!d' | tac | sed -e '/[^[:space:]]/,$!d' | tac)"

# Join wrapped list items back into one line: GitHub release notes show every line break
section="$(printf '%s\n' "$section" | awk '
  /^[[:space:]]+[^[:space:]]/ && previous != "" { sub(/^[[:space:]]+/, ""); previous = previous " " $0; next }
  { if (started) print previous; previous = $0; started = 1 }
  END { if (started) print previous }
')"

if [ -z "$section" ]; then
  echo "$file has no entry for $version: add a \"## [$version] - <date>\" section" >&2
  exit 1
fi

printf '%s\n' "$section"
