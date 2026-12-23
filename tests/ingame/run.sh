#!/usr/bin/env bash
# In-game tests for the B-52J (adapted from the MiG-29 Pack's). Feeds a scenario (tests/ingame/*.txt, one NODevDriver command per line) to the running game
# and prints its "[TEST]" lines; exits 1 if any check failed or the scenario did not finish.
#   tests/ingame/run.sh tests/ingame/b52_flight.txt [timeout s]
# Installs the dev-only driver (tests/ingame/NODevDriver, never shipped) into BepInEx/plugins/NODevDriverB52, launches the game
# if it is not running and waits for Blueprinter to finish loading. Launch: the native Linux build through run_bepinex.sh
# where the game folder has one (game 0.35 on), else through Steam (LAUNCH=proton: straight through Proton). A game that is
# already running may be someone else's (you playing, or another session's tests): it is only driven with ATTACH=1. Scenarios end with "say END" (and "quit" to
# close the game; or QUIT=1 tests/ingame/run.sh ...). "include <file> [args]" pulls in a shared part (spawn.txt, flight.txt).
# Needs the B-52 installed in BepInEx/plugins (tools/install.sh).
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
scenario="${1:?scenario file}"; timeout="${2:-900}"
game="${GameDir:-$HOME/.steam/steam/steamapps/common/Nuclear Option}"
bep="$game/BepInEx"; log="$bep/LogOutput.log"

# the game's process: NuclearOption.exe under Proton (listed as "NuclearOption.e"), NuclearOption.x86_64 natively ("NuclearOption.x")
game_pid() { pgrep -x "NuclearOption.e" || pgrep -x "NuclearOption.x"; }

dll="$here/NODevDriver/bin/Release/NODevDriverB52.dll"
if [ ! -f "$dll" ] || [ -n "$(find "$here/NODevDriver" -name '*.cs' -newer "$dll")" ]; then
    (cd "$here/NODevDriver" && dotnet build -c Release -nologo -v q "-p:GameDir=$game" >/dev/null)
fi
mkdir -p "$bep/plugins/NODevDriverB52"
if ! cmp -s "$dll" "$bep/plugins/NODevDriverB52/NODevDriverB52.dll"; then
    game_pid >/dev/null && echo "note: the driver changed; restart the game to load it" >&2
    cp "$dll" "$bep/plugins/NODevDriverB52/"
fi

if game_pid >/dev/null && [ "${ATTACH:-0}" != 1 ]; then
    echo "Nuclear Option is already running and this run did not start it: not driving it. Close it first, or ATTACH=1 to drive it." >&2
    exit 2
fi
if ! game_pid >/dev/null; then
    rm -f "$bep/nodev_b52_cmd.txt"   # a stale scenario would start before the menu exists
    launch="${LAUNCH:-$([ -x "$game/NuclearOption.x86_64" ] && [ ! -f "$game/NuclearOption.exe" ] && echo native || echo steam)}"
    if [ "$launch" = native ]; then
        (cd "$game" && SteamAppId=2168680 setsid ./run_bepinex.sh ./NuclearOption.x86_64 >/dev/null 2>&1 &)
    elif [ "$launch" = proton ]; then
        # Straight through Proton, beside the running Steam client rather than through it: each launch through the
        # Steam client leaves it holding about a dozen more X server connections, and when the X server runs out
        # (about 256) Wine crashes at startup and the game freezes. Long unattended test runs use this.
        si="${STEAM_ROOT:-$HOME/.steam/debian-installation}"
        proton="$(ls -d "$si/steamapps/common/Proton "* 2>/dev/null | sort -V | tail -1)"
        (cd "$game" && STEAM_COMPAT_CLIENT_INSTALL_PATH="$si" STEAM_COMPAT_DATA_PATH="$si/steamapps/compatdata/2168680" \
            SteamAppId=2168680 SteamGameId=2168680 WINEDLLOVERRIDES="winhttp=n,b" "$proton/proton" run ./NuclearOption.exe >/dev/null 2>&1 &)
    else
        steam -applaunch 2168680 >/dev/null 2>&1 &
    fi
    echo "launching Nuclear Option..."
    for _ in $(seq 60); do game_pid >/dev/null && break; sleep 2; done
fi
# BepInEx starts a new log when the game starts: wait for this run's Blueprinter to finish loading
t0=$(date -d "$(ps -o lstart= -p "$(game_pid | head -1)")" +%s)
if ! { [ -f "$log" ] && [ "$(stat -c %Y "$log")" -ge "$t0" ] && grep -q "\[Plugin\] Done in" "$log"; }; then
    echo "waiting for the game to load..."
    until [ -f "$log" ] && [ "$(stat -c %Y "$log")" -ge "$t0" ] && grep -q "\[Plugin\] Done in" "$log"; do
        sleep 5; [ $(( $(date +%s) - t0 )) -gt 600 ] && { echo "the game did not finish loading in 10 min" >&2; exit 1; }
    done
    sleep 10   # the main menu builds after Blueprinter is done
fi

grep -aq "Loading \[NO Dev Driver B-52" "$log" || { echo "the dev driver is not loaded in this game session (BepInEx skipped it, or it was installed after the game started): restart the game" >&2; exit 1; }

# "include <file> [args]" lines pull in another scenario (relative to this one), its $1, $2... replaced by the args
expand() {
    local dir line i; local -a args inc_args; dir="$(dirname "$1")"; args=("${@:2}")
    while IFS= read -r line || [ -n "$line" ]; do
        if [[ "$line" =~ ^[[:space:]]*# ]]; then continue                     # a comment
        elif [[ "$line" =~ ^include[[:space:]]+([^[:space:]]+)(.*)$ ]]; then
            read -r -a inc_args <<< "${BASH_REMATCH[2]}"
            expand "$dir/${BASH_REMATCH[1]}" "${inc_args[@]}"
        else
            for i in "${!args[@]}"; do line="${line//\$$((i + 1))/${args[$i]}}"; done
            printf '%s\n' "$line"
        fi
    done < "$1"
}
# the run is fenced by its own markers, so a scenario still running from before (or its log lines) cannot be mistaken for this one
id="run$(date +%s%N)"
cmds="say RUN $id
$(expand "$scenario")
release
say DONE $id"
[ "${QUIT:-0}" = 1 ] && cmds="$cmds
quit"

[ -f "$bep/nodev_b52_cmd.txt" ] && { echo "a scenario is still waiting to start: waiting for it" >&2; while [ -f "$bep/nodev_b52_cmd.txt" ]; do sleep 2; done; }
printf '%s\n' "$cmds" > "$bep/nodev_b52_cmd.txt"
echo "running $(basename "$scenario") ($(printf '%s\n' "$cmds" | grep -cv '^\s*$') commands)..."
t0=$(date +%s)
mine() { sed -n "/\[TEST\] RUN $id/,\$p" "$log"; }
until mine | grep -q "\[TEST\] DONE $id"; do
    sleep 3
    if [ $(( $(date +%s) - t0 )) -gt "$timeout" ]; then echo "timed out after ${timeout} s" >&2; break; fi
    if ! game_pid >/dev/null; then echo "the game closed" >&2; break; fi
done
results=$(mine | grep -a "\[TEST\]\|Exception" | grep -v "\[TEST\] \(RUN\|DONE\) $id" | sed 's/^\[[^]]*\]\s*//')
echo "$results"
fails=$(echo "$results" | grep -c "\[TEST\] FAIL" || true)
ended=$(echo "$results" | grep -c "\[TEST\] END" || true)
echo "---"; echo "failed checks: $fails"
# keep this run's part of the game log (the game starts a new log every launch)
mkdir -p "$here/../../build/logs" && mine > "$here/../../build/logs/ingame_$(basename "$scenario" .txt).log"
# with QUIT=1 the scenario closes the game: wait until it is gone, so a run started right after doesn't talk to a
# game that is still shutting down
if [ "${QUIT:-0}" = 1 ]; then for _ in $(seq 60); do game_pid >/dev/null || break; sleep 2; done; fi
[ "$fails" -eq 0 ] && [ "$ended" -gt 0 ]
