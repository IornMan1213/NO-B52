#!/usr/bin/env bash
# Shared settings for the build and install scripts (source it; don't run it). Works on Linux and on Windows under
# Git Bash / MSYS. Override any path with an environment variable of the same name:
#   BLENDER, UNITY            the tools (UNITY defaults to the Hub's editor of the project's own Unity version)
#   B52_UNITY_PROJECT       the Blueprinter Editor Unity project the B-52 is built in (its own variable, so a
#                           BLUEPRINTER_PROJECT set for other mods never points this build at their project).
#                           Game 0.35 on: a Unity 6 project (6000.3.28f1); game 0.34 and older: Unity 2022.3.62f2.
#   NO_GAME_DIR               the Nuclear Option install folder (the one holding NuclearOption.exe)

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

case "$(uname -s)" in
  MINGW*|MSYS*|CYGWIN*) IS_WIN=1 ;;
  *) IS_WIN=0 ;;
esac

if [[ $IS_WIN == 1 ]]; then
  BLENDER="${BLENDER:-/c/Program Files/Blender Foundation/Blender 5.2/blender.exe}"
  B52_UNITY_PROJECT="${B52_UNITY_PROJECT:-$HOME/BlueprinterProject/Blueprinter-Editor}"
  NO_GAME_DIR="${NO_GAME_DIR:-/c/Program Files (x86)/Steam/steamapps/common/Nuclear Option}"
else
  BLENDER="${BLENDER:-$(command -v blender || echo blender)}"
  # the Unity 6 project (game 0.35 on) where there is one, else the 2022.3 one
  if [[ -z "${B52_UNITY_PROJECT:-}" && -d "$HOME/NuclearOption/Blueprinter-Unity6/Assets" ]]; then
    B52_UNITY_PROJECT="$HOME/NuclearOption/Blueprinter-Unity6"
  fi
  B52_UNITY_PROJECT="${B52_UNITY_PROJECT:-$HOME/NuclearOption/Blueprinter-B52}"
  NO_GAME_DIR="${NO_GAME_DIR:-$HOME/.steam/steam/steamapps/common/Nuclear Option}"
fi
# The project's Unity version (ProjectSettings/ProjectVersion.txt), and the Hub's editor of that version.
UNITY_VERSION="$(sed -n 's/^m_EditorVersion: //p' "$B52_UNITY_PROJECT/ProjectSettings/ProjectVersion.txt" 2>/dev/null | tr -d '\r')"
UNITY_VERSION="${UNITY_VERSION:-2022.3.62f2}"
if [[ $IS_WIN == 1 ]]; then UNITY="${UNITY:-/c/Program Files/Unity/Hub/Editor/$UNITY_VERSION/Editor/Unity.exe}"
else UNITY="${UNITY:-$HOME/Unity/Hub/Editor/$UNITY_VERSION/Editor/Unity}"; fi
unity6() { [[ "$UNITY_VERSION" == 6* ]]; }
PYTHON="${PYTHON:-$(command -v python3 || command -v python)}"
LOGS="$ROOT/build/logs"

# Native path for tools that don't understand MSYS paths (Unity, Blender, dotnet on Windows).
winpath() { if [[ $IS_WIN == 1 ]]; then cygpath -w "$1"; else printf '%s\n' "$1"; fi; }

# The mod version: the VERSION file, the one place it's set. The plugin's project reads it directly; the Unity builder
# gets it from B52_VERSION.
mod_version() { tr -d ' \r\n' < "$ROOT/VERSION"; }
export B52_VERSION="$(mod_version)"
# The game folder as the editor sees it (a Windows path on Windows), for BatchSetup.
export B52_GAME_DIR="$(winpath "$NO_GAME_DIR")"

game_running() {
  if [[ $IS_WIN == 1 ]]; then tasklist 2>/dev/null | grep -qi "NuclearOption.exe"
  else pgrep -f "NuclearOption\.(exe|x86_64)" >/dev/null 2>&1; fi   # under Proton, or the native Linux build
}

# link_dir <target> <link>: make <link> point at <target> (a junction on Windows, a symlink elsewhere).
link_dir() {
  local target="$1" link="$2"
  [[ -e "$link" || -L "$link" ]] && return 0
  mkdir -p "$(dirname "$link")"
  if [[ $IS_WIN == 1 ]]; then cmd //c mklink //J "$(winpath "$link")" "$(winpath "$target")" >/dev/null
  else ln -s "$target" "$link"; fi
}

# The Unity project sees the mod sources through links, so edits in the repo are what gets built.
link_unity_sources() {
  [[ -d "$B52_UNITY_PROJECT/Assets" ]] || { echo "No Unity project at $B52_UNITY_PROJECT (set B52_UNITY_PROJECT)"; exit 1; }
  link_dir "$ROOT/unity/Mods/B52"         "$B52_UNITY_PROJECT/Assets/Blueprinter/Mods/B52"
  link_dir "$ROOT/unity/Mods/HeavyHangar" "$B52_UNITY_PROJECT/Assets/Blueprinter/Mods/HeavyHangar"
  link_dir "$ROOT/unity/B52Tools/Editor"  "$B52_UNITY_PROJECT/Assets/Editor/B52Tools"
}

# step <title> <summary-regex> <command...>
# Runs the command with its output in build/logs/<title>.log. Stops the build if it fails, showing the end of the
# log; otherwise prints the log lines matching the summary regex (empty regex: none).
step() {
  local title="$1" pattern="$2"; shift 2
  local log="$LOGS/$(echo "$title" | tr -c 'A-Za-z0-9\n' '_').log"
  mkdir -p "$LOGS"
  echo "== $title"
  if ! "$@" >"$log" 2>&1; then
    echo "!! $title failed (log: $log)"; tail -n 25 "$log"; exit 1
  fi
  local errors="${STEP_ERRORS:-Traceback|error CS[0-9]+|: error [A-Z]+[0-9]+|FAILED}"
  if grep -qE "$errors" "$log"; then
    echo "!! $title reported errors (log: $log)"; grep -E "$errors" "$log" | head -n 10; exit 1
  fi
  [[ -n "$pattern" ]] && { grep -E "$pattern" "$log" || true; }
  return 0
}

# Blueprinter keeps the game's own assemblies in Library/ScriptAssemblies, read-only, in place of the project's.
# Batch mode can't compile over them, and Blueprinter's own sync (an editor delayCall) never runs in batch mode, so:
# a compile pass with them writable, then the game's copies back, read-only. Run once before the Unity steps.
GAME_DLLS=(Assembly-CSharp.dll Assembly-CSharp-firstpass.dll)
unity_prepare() {
  local sa="$B52_UNITY_PROJECT/Library/ScriptAssemblies"
  mkdir -p "$sa"
  for f in "${GAME_DLLS[@]}"; do [[ -f "$sa/$f" ]] && chmod u+w "$sa/$f"; done
  step "Unity compile" "" unity_batch "$LOGS/unity_compile_editor.log"
  for f in "${GAME_DLLS[@]}"; do
    [[ -f "$sa/$f" ]] && chmod u+w "$sa/$f"
    cp "$B52_UNITY_PROJECT/Packages/nuclearoption/$f" "$sa/$f"
    chmod a-w "$sa/$f"
  done
}

# Unity in batch mode on the Blueprinter project; it exits non-zero when the method throws. Its log goes to a file of
# its own, so it is copied into the step's log too: step's error scan then sees compile errors and builder failures
# even when Unity exits 0 (it used to see an empty log).
unity_batch() {
  local log="$1" rc=0; shift
  "$UNITY" -batchmode -nographics -quit -projectPath "$(winpath "$B52_UNITY_PROJECT")" -logFile "$(winpath "$log")" "$@" || rc=$?
  cat "$log"
  return $rc
}
unity_run() { unity_batch "$2" -executeMethod "$1"; }

# Unity 6 clears foreign DLLs out of Library/ScriptAssemblies on every start, so without help no game component has
# a class. The project's GameCodeJob (Assets/Editor/Setup35/GameCodeJob.cs, from the Unity 6 setup in
# docs/FIELD_NOTE_nuclear-option-custom-aircraft.md) puts the game's code back, reloads the scripts and then calls
# the method in NO_JOB, which ends the editor itself (no -quit: that would quit before the reload).
unity6_job() {
  local log="$2" rc=0
  NO_JOB="$1" "$UNITY" -batchmode -nographics -projectPath "$(winpath "$B52_UNITY_PROJECT")" -logFile "$(winpath "$log")" \
    -buildTarget Win64 -executeMethod GameCodeJob.Start || rc=$?
  cat "$log"
  return $rc
}

# Blender in the background; --python-exit-code makes a script exception fail the step.
blender_run() { "$BLENDER" -b --python-exit-code 1 "$@"; }

dotnet_plugin() {
  local proj="$1"
  dotnet build "$ROOT/plugin/$proj" -c Release -o "$ROOT/build/plugin" -p:GameDir="$(winpath "$NO_GAME_DIR")"
}
