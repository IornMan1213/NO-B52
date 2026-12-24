# The B-52's HUD and cockpit screens (plan for 0.9.3)

The user's brief (24 Dec): every screen works and has a proper use, and the HUD is the B-52's own, sharing no
icons with the Alkyon (the game's FastBomber1, the B-52's donor). 0.9.2 ships first with the game 0.35 fixes.

## What the B-52 has now (game 0.35, 0.9.2)

| Piece | Where it comes from | State |
|---|---|---|
| Damage display (StatusDisplay) | Built by B52Spec.StatusDisplay: the B-52 from above, its 28 parts, 8 fire lights | Own |
| Map and aircraft-menu icon (mapIcon) | tools/blender_icon.py | Own |
| HUD marker over the jet (friendlyIcon, hostileIcon) | The game's hudIcon_aircraft, shared by 16 aircraft | Shared |
| HUD extras (AircraftParameters.HUDExtras, 2D HUD) | SFB_HUDExtras (the Darkreach's) | Shared |
| Physical HUD (AircraftParameters.physicalHUDExtras, new in 0.35) | FastBomber1_PhysicalHUDExtras, the Alkyon's own | Alkyon |
| Tactical screen (Cockpit.tacScreenUIPrefab) | tacScreen_fastBomber1: map, 4-engine panel, the Alkyon's front profile with 6 hardpoints | Alkyon, and not shown |
| Weapon pictures (HUD weapon box, tactical screen) | Each B-52 munition keeps its game weapon's icon | Shared |
| Standby gauges (airspeed, altimeter, VSI, ADI) | B52Systems.Instruments | Own, live |
| Five displays mfd_L1, mfd_C, mfd_E, mfd_R2, mfd_R1 | Fixed pictures (CP_MFD_PFD, _TSD, _ENG) | Not live |

Facts found on 0.35:

- The physical HUD is drawn like a helmet projection (PhysicalHUDRoot: an overlay camera, collimated): each readout
  sits at a fixed offset from the reticle, authored per aircraft. The Alkyon's offsets put speed/AoA/Mach/G and
  climb/altitude below the horizon line, where the B-52's taller panel is: they float over the left gauges and the TSD.
  The Alkyon's set also has a swing-wing gauge (its fuselage and wing pictures) and an afterburner throttle gauge.
- Aircraft.SetupLocalPlayerAndUI instantiates StatusDisplay, HUDExtras (at the 2D HUD centre) and
  physicalHUDExtras (at PhysicalHUDRoot.HUDCenter; or Resources "<aircraftName>_PhysicalHUDExtras"), then
  PhysicalHUDAppManager.Initialize. PhysicalTerrainWarning needs Aircraft.cockpitWarningLights (0.9.2 adds them).
- The tactical screen: Cockpit instantiates tacScreenUIPrefab under cockpit_int; its canvas renders through its own
  camera into TacScreenRenderer (1024 x 512), which the donor's screen shows through tacScreenDisplay.mat (emission
  map). Cockpit.tacScreenRender is no longer read, so the B-52's centre display (mfd_C_screen) keeps its picture.
  The map (MainFront, 583 x 343) is the left 57% and top 67% of that texture.
- 0.35 starts a ground-spawned jet cold (BootHandler, needs TacScreenAudioSource): the tactical screen plays a boot
  video first.

## Plan

1. HUD markers: the B-52's own friendlyIcon and hostileIcon, in the game's style (white, alpha), drawn from the top view.
2. Physical HUD: B52_PhysicalHUDExtras, built from the game's widgets without the swing-wing and afterburner gauges
   (the plain PhysicalThrottleGauge), laid out for the B-52's view (readouts level with the reticle, clear of the
   panel), with the B-52's own gear icon (four trucks and the outriggers) and drag-chute icon. Same for HUDExtras.
3. Weapon pictures: each B-52 munition's icon drawn from its own model (side view, the game's style).
4. Screens, made live by the plugin (world-space canvases on each screen, layer CockpitAndExternal, about 10 Hz):
   - mfd_L1 and mfd_R1, PFD: attitude, speed and altitude tapes, heading, vertical speed.
   - mfd_E, engines: N1 of all eight, fuel flow, fuel by tank, time left.
   - mfd_R2, stores: each station's weapon and count, the selected one, bay doors, chute and crab.
   - mfd_C, TSD: the game's map, from a B-52 tactical screen (the donor's without its Alkyon panels), cropped to the map.
5. In-game check: shots of every screen and the HUD in flight, compared with the Alkyon's.
