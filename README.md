# B-52J Stratofortress for Nuclear Option

A flyable B-52 for [Nuclear Option](https://store.steampowered.com/app/2168680/Nuclear_Option/), built with
[Nikkorap's Blueprinter](https://github.com/nikkorap/NOBlueprinter-Releases/releases/latest). It uses real B-52H
airframe numbers with the B-52J modernisation: F130 engines, an AESA radar and a smart-weapon internal bay.

![B-52J](docs/images/hero.jpg)

## Quick start
1. Install [BepInEx 5](https://docs.bepinex.dev/articles/user_guide/installation/index.html) and
   [Blueprinter](https://github.com/nikkorap/NOBlueprinter-Releases/releases/latest) 2.2.1 or newer (game 0.35).
2. Download `B-52J-Stratofortress_<version>.zip` from [Releases](https://github.com/IornMan1213/NO-B52/releases).
3. Delete any older `B-52J Stratofortress_*.nobp` from `BepInEx/plugins` (or the old `B-52J_Stratofortress` folder),
   make a folder `Nuclear Option/BepInEx/plugins/B52J/` and extract the zip into it. You should have the `.nobp`
   and `B52Systems.dll` in that folder; the game needs both. (The zip has the same layout as the mods the NOMM mod
   manager installs, so it can install it the same way once the B-52 is listed.)
4. Recommended: [Heavy Aircraft Hangar](https://github.com/IornMan1213/NO-HeavyHangar). The B-52 is too big for
   stock hangars; Heavy Hangar adds a hangar it fits in at bases with a long runway. Without it, the B-52 spawns on
   the apron outside the hangar.

In multiplayer, every player needs the same version.

## Features
- **Flight model tuned to the real aircraft.** Ground effect near the runway, so it lifts off almost level like the
  real B-52H: at maximum takeoff weight (221 t), about 2,000 m of runway and 163 kt. Climbs above 42,000 ft and cruises at Mach 0.70-0.75. Transonic drag rise, so it can't go
  supersonic in a dive. Fly-by-wire tuned for a bomber, not a fighter.
- **Landing gear modelled on the B-52H.** Four two-wheel main trucks and two wingtip outriggers. Each truck swivels
  90° and folds flat into its own well, and the doors are cut from the skin so they close flush.
  **Crosswind crab:** turn all four trucks up to 20° to land crabbed into the wind.
- **Landing aids.** Speedbrakes (spoilers) at idle, and a 44 ft drag chute on the runway.
- **Flight deck** with pilot and co-pilot seats, working standby instruments, engine displays and the tactical map.
- **Real-world loadouts** in the internal bay and on two wing pylons: 51 Mk 82, 80 GBU-38, 24 GBU-31, 20 JASSM-ER,
  LRASM or ALCM, nuclear weapons, cluster bombs, laser-guided bombs, and **ADM-160 MALD / MALD-J decoys** that look
  like a B-52 on radar (MALD-J also jams radars near its path). Full list: [LOADOUTS.md](LOADOUTS.md).
- **Liveries and damage shading** work like stock aircraft. To paint your own, see [docs/LIVERIES.md](docs/LIVERIES.md).

![Landing gear](docs/images/gear_fold.jpg)
*Main trucks and doors down, the forward truck under the inboard pod, and a wingtip outrigger stowed flat in flight.*

![Exterior](docs/images/exterior.jpg)
*In the Heavy Aircraft Hangar, and in cruise.*

![Flight deck](docs/images/cockpit.jpg)
*The flight deck, looking down at the panel (in game).

## Flying it

| | |
|---|---|
| Speedbrakes | Throttle to idle. |
| Drag chute | On the runway at idle, hold the wheel brakes below 165 kt. It drops off below 20 kt or when you add power. |
| Crosswind crab | `[` / `]` turn the main trucks 5° left or right (up to 20°), `\` straightens them. For wind from the right, crab right and keep the nose into the wind. |
| Taxi steering | Rudder (the forward trucks steer). |
| Key card | `Shift+F1` shows or hides a card with these controls. It also appears for 10 seconds on your first B-52 flight each session. |

**Numbers to fly by**
- **Takeoff:** full power, rotate at 150 kt (pull back firmly; the nose comes up slowly) and it lifts off at about
  158-163 kt. Ground run, measured in game: about 1,450 m at the default load (180 t), 2,000 m at maximum takeoff
  weight (221 t), so use a long runway when heavy. Hands off, it lifts off level by itself at about 170 kt (180 t).
  The ground effect fades by about 30 m up, so don't pull it off early and let it settle back.
  Climb at 180 kt.
- **Approach:** about 150-165 kt, depending on weight. Flaps come out below 204 kt.
- **Flare:** from about 15 m, ease the nose up to 2-3 deg and hold it; the sink comes off within a couple of seconds
  and it settles on at well under 1 m/s (measured in game from 155 and 145 kt approaches). A full pull from 15 m stops
  the sink in under 2 s but balloons it, so ease it rather than haul it.
- **Touchdown:** about 135-145 kt. With the wheel brakes and the drag chute, it stops in about 450 m from 135 kt.

## Settings
In `BepInEx/config/com.ironman1213.b52systems.cfg` (or in-game with the BepInEx Configuration Manager):

| Setting | Default | What it does |
|---|---|---|
| `Gear.CrabLeft` / `CrabRight` / `CrabCentre` | `[` `]` `\` | Crosswind crab keys. Pick others if your keyboard layout lacks these. |
| `Interface.HelpCard` | `Shift+F1` | Shows or hides the key card. |
| `Telemetry.Enabled` | off | Writes a CSV log of your own flights to `BepInEx/B52_telemetry` for bug reports (keeps the newest 20). |
| `Physics.RigidAirframe` | on | One rigid body. Off: per-part jointed physics, with visible wing flex. |
| `Physics.GroundEffectLift` | 0.25 | Extra wing lift near the ground (ground effect), fading out by about 30 m. 0 turns it off. |
| `Debug.LogAeroCentres` | off | Logs each part's lift point when a B-52 first flies. |

## Troubleshooting
- **Two B-52s in the aircraft list, or a red error at load:** an older `.nobp` is still in `BepInEx/plugins`. Keep
  only the newest.
- **The B-52 has no spoilers, chute or crab:** `B52Systems.dll` is missing or BepInEx isn't installed.
- **It spawns outside the hangar:** that airbase has no Heavy Hangar (install it, or use a base with a long runway).
- **Can't taxi from an automatically placed Heavy Hangar to the runway:** fixed in Heavy Hangar 0.2.0 (the hangar now
  sits against a taxiway). Update Heavy Hangar; with 0.1.0 the hangar is on grass off the runway.
- **Low frame rate on a laptop:** a laptop with two graphics chips can run the game on the slow built-in one.
  Linux: set the game's Steam launch options to `prime-run %command%` (NVIDIA) or `DRI_PRIME=1 %command%` (AMD).
  Windows: Settings > System > Display > Graphics, add `NuclearOption.exe` and choose High performance.
- **Bug reports:** turn on `Telemetry.Enabled`, fly until it happens, and attach the CSV from
  `BepInEx/B52_telemetry` and `BepInEx/LogOutput.log` to an [issue](https://github.com/IornMan1213/NO-B52/issues).

## Compatibility
| B-52J | Nuclear Option | Blueprinter | BepInEx |
|---|---|---|---|
| 0.9.2 (pre-release) | 0.35 | 2.2.1 | 5.4.23.6 |
| 0.9.1 (pre-release) | 0.34.3 (also tested on 0.34.6) | 2.1.1 | 5.4.23 |
| 0.9.0 (pre-release) | 0.34.3 | 2.0.1 or newer (tested on 2.1.1) | 5.4.23 |

Changes per version: [CHANGELOG.md](CHANGELOG.md).

## Building from source
The pipeline: bohmerang's model → Blender (split into parts, gear, cockpit, texture atlas) → Unity with the
Blueprinter Editor (prefab, weapons, `.nobp`) → the BepInEx plugin. It runs on Linux or on Windows with Git Bash.

1. Download bohmerang's model from
   [Sketchfab](https://sketchfab.com/3d-models/boeing-b-52-stratofortress-38b0c64bd552431394efa8625d7f5144) and unzip
   it into `source_assets/bohmerang/source_blend/` (you get `source/B-52.blend` and `textures/`). It is not in this
   repository.
2. Set up a Blueprinter Editor Unity project for the B-52: Unity 6000.3.28f1 for game 0.35 (2022.3.62f2 built
   0.9.1 and older, for game 0.34); see
   [docs/FIELD_NOTE_nuclear-option-custom-aircraft.md](docs/FIELD_NOTE_nuclear-option-custom-aircraft.md).
3. Build, install (game closed) and package:

```bash
bash tools/build_all.sh
```

```bash
bash tools/install.sh b52
```

```bash
bash tools/package.sh
```

`tools/build_all.sh --from-fbx` skips Blender and builds from the committed `unity/Mods/B52/B52.fbx`. Paths default to
the usual install locations; override them with `BLENDER`, `UNITY`, `B52_UNITY_PROJECT` and `NO_GAME_DIR` (see
`tools/env.sh`). In-game test flights: [tests/ingame](tests/ingame/README.md).

| Path | What |
|---|---|
| `tools/` | Blender scripts, build, install and package scripts, flight-model checks |
| `unity/B52Tools/Editor/` | Unity builder (`B52Builder`), weapons (`B52Weapons`), inspection and render tools |
| `plugin/B52Systems/` | Runtime plugin: rigid airframe and mass, aero centres, gear and crab, drag chute, speedbrakes, transonic drag, MALD-J jammer, HUD readouts, telemetry |
| `plugin/HeavyHangar/`, `HANGAR.md` | Heavy Hangar sources, kept in step with [NO-HeavyHangar](https://github.com/IornMan1213/NO-HeavyHangar) for anyone building other large aircraft |
| `tests/ingame/` | Scripted in-game test flights (dev only) |

[SPEC.md](SPEC.md) has the flight-model and loadout numbers.

## Credits
- **Base 3D model:** "Boeing B-52 Stratofortress" by **bohmerang** on Sketchfab
  (https://sketchfab.com/3d-models/boeing-b-52-stratofortress-38b0c64bd552431394efa8625d7f5144), licensed
  [CC BY 4.0](http://creativecommons.org/licenses/by/4.0/).
  - Modified: split into parts, rescaled, rigged, and the exterior textures packed into one atlas.
  - Added: landing gear, gear doors and the flight deck interior.
- **Weapon models**, all on Sketchfab under [CC BY 4.0](http://creativecommons.org/licenses/by/4.0/), turned, scaled
  to the real weapon's length and reduced for the game (details in
  [unity/Mods/B52/WeaponModels/CREDITS.txt](unity/Mods/B52/WeaponModels/CREDITS.txt)):
  - GBU-31 JDAM and GBU-12 Paveway II by [xFORTUNAx](https://sketchfab.com/xFORTUNAx)
  - AGM-86 ALCM (also the CALCM) by [mahmadsaleem11111](https://sketchfab.com/mahmadsaleem11111): wings added for flight
  - AGM-154 JSOW by [RickSlash](https://sketchfab.com/RickSlash)
  - AGM-158 JASSM (also the JASSM-ER and LRASM) by [samadsamadi](https://sketchfab.com/samadsamadi)

  The other weapons are the mod's own models, built to the real dimensions by `tools/blender_weapons.py`.
- **Blueprinter** by Nikkorap.
- Built with help from Claude (AI).

## License
- **B-52 airframe model and exterior textures:** a modified version of "Boeing B-52 Stratofortress" by
  [bohmerang](https://sketchfab.com/bohmerang)
  ([original](https://sketchfab.com/3d-models/boeing-b-52-stratofortress-38b0c64bd552431394efa8625d7f5144)),
  licensed [CC BY 4.0](http://creativecommons.org/licenses/by/4.0/). The full text is in
  [LICENSES/CC-BY-4.0.txt](LICENSES/CC-BY-4.0.txt), and the changes are listed in [NOTICE](NOTICE).
- **Weapon models from Sketchfab** (listed under Credits): modified versions, licensed CC BY 4.0 by their authors.
- **Everything else** (code, scripts, plugins and original artwork): MIT, see [LICENSE](LICENSE).

Nuclear Option belongs to Shockfront Studios. This repository and its releases contain none of the game's files.
