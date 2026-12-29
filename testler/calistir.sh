#!/bin/sh
# Oyunsuz testler. VISE_MOD_TEST: vise-mod-test.exe, VISE_KAYNAK: VISE kaynak klasörü.
cd "$(dirname "$0")/.." || exit 2
"$VISE_MOD_TEST" scripts --tests testler --lib "$VISE_KAYNAK/scripts/lib" --natives "$VISE_KAYNAK/profiles/natives.1.0.2.1.json" "$@"
