#!/usr/bin/env bash
# Install the current B-52 and Heavy Hangar builds into Nuclear Option (removes older versions first).
# The game must be closed. Usage: tools/install.sh [b52|hangar|all]  (default all). Game folder: NO_GAME_DIR (env.sh).
set -euo pipefail
source "$(dirname "$0")/env.sh"

if game_running; then echo "Close Nuclear Option first (it locks the mod files)."; exit 1; fi
P="$NO_GAME_DIR/BepInEx/plugins"
[[ -d "$P" ]] || { echo "No BepInEx plugins folder at $P (set NO_GAME_DIR, and install BepInEx 5 first)"; exit 1; }
B="$ROOT/build"
WHAT="${1:-all}"

if [[ "$WHAT" == b52 || "$WHAT" == all ]]; then
  V="$(mod_version)"
  NOBP="$B/B-52J Stratofortress_$V.nobp"
  [[ -f "$NOBP" && -f "$B/plugin/B52Systems.dll" ]] || { echo "Build $V first (bash tools/build_all.sh): missing $NOBP or the plugin"; exit 1; }
  # plugins/B52J, the folder NOMM uses for the mod id (as plugins/HeavyHangar below); move out of the old folder
  OLD="$P/B-52J_Stratofortress"
  if [[ -d "$OLD" ]]; then rm -f "$OLD"/*.nobp "$OLD"/B52Systems.dll; rmdir "$OLD" 2>/dev/null || true; fi
  G="$P/B52J"; mkdir -p "$G"
  rm -f "$G"/*.nobp "$G"/B52Systems.dll
  cp "$NOBP" "$G/"
  cp "$B/plugin/B52Systems.dll" "$G/"
  ls -la "$G"
fi
if [[ "$WHAT" == hangar || "$WHAT" == all ]] && ls "$B"/Heavy\ Hangar_*.nobp >/dev/null 2>&1; then
  H="$P/HeavyHangar"; mkdir -p "$H"
  # Two copies of Heavy Hangar (say plugins/NO-HeavyHangar from a release zip as well): Blueprinter skips the duplicate
  # and loads neither, so B-52s spawn in a stock hangar and hit its walls. Say so rather than move someone's files.
  while IFS= read -r -d '' other; do
    [[ "$(dirname "$other")" == "$H" ]] || echo "WARNING: another Heavy Hangar copy at $other: remove it, or neither loads"
  done < <(find "$P" -iname 'Heavy Hangar_*.nobp' -print0)
  rm -f "$H"/*.nobp "$H"/HeavyHangar.dll
  cp "$(ls -t "$B"/Heavy\ Hangar_*.nobp | head -1)" "$H/"
  cp "$B/plugin/HeavyHangar.dll" "$H/"
  ls -la "$H"
fi
