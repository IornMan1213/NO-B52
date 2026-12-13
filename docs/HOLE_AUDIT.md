# B-52J hole audit (13 Dec 2026)

Asked for: search the whole model for holes, gaps, missing faces, flipped normals and open edges. This is what was
found, how, how sure each finding is, and what is fixed. **Nothing in the shipped model has been changed yet**: two
fix attempts were made and both were withdrawn (below), so every finding is still open.

## Method

The game culls back faces on every B-52 material (the aircraft shader's default; the cockpit materials set
`_Cull: 2`), so anywhere the first surface you look at faces away from you, the game draws nothing there and you see
through to whatever lies behind it.

- **See-through scan** (`tools/hole_scan/seethrough.py`): the shipped `unity/Mods/B52/B52.fbx`, 200 view directions
  around the aircraft, a ray every 6 cm (226 million rays; the distant model, 120 directions every 10 cm). Each ray
  goes on through glass and back faces to the first front face, as the game draws it. A spot counts when a back face
  is the first surface and the drawn surface behind it is more than 25 cm deeper (or there is none), and as a pinhole
  when a ray passes through the outline untouched while its four neighbours hit. Hits are grouped per part into
  regions (`cluster.py`).
- **Topology** (`loops.py`): per part, open edges, open loops (size and place), non-manifold edges, and edges whose two
  faces wind opposite ways (a face turned inside out).
- **Evidence**: Blender renders of the worst regions (`render.py`, `closeup.py`): back faces magenta (left) or
  transparent as the game draws them (right); then in-game screenshots of each suspect (`tests/ingame/b52_hole_audit.txt`).
- Spot checks with vertical ray probes and height maps (`probe.py`, `hmap.py`).

Evidence images: `docs/images/hole_audit/` (`sheet_diag.png` and `sheet_game.png`: the 24 worst regions;
`sheet_ingame.png`: the in-game shots).

## Findings

| # | Where | What | Seen in game? | Severity | Status |
|---|---|---|---|---|---|
| H1 | Rows on top of both wing roots running on into the inner wing (x ±2.2 to ±9.9 m, y 11.2 to 6.9); along both tailplane hinge lines, top and underside (stabiliser and elevator, x ±1.3 to ±7.9); one row across each elevator's top | The source model's **vortex generators**, sunk into the skin: thin blades about 7.5 cm long whose tops sit flush with the skin and whose 10 cm height is buried in the wing, with hairline slits beside them. In game: rows of dark dashes (`b52_ha_hstabR_below.png`, the wing-root shots in `sheet_ingame.png`). | Yes, up close | Medium: reads as holes from a few metres | Open: needs a decision (below) |
| H2 | All 8 engines, at the fan cowl exit (y ≈ 11.9 inner pods, 6.5 outer) | The fan duct (`nozzle_*`, tools/blender_fans.py) starts at the exit measured on top only; the cowl's exit is not square, so round most of the ring the duct's last few cm stand outside the cowl, and their back faces are culled: a dark band with a saw-toothed edge (`b52_ha_eng1L_rear34.png`). A dark ring there is right (the fan exit annulus); the teeth are not. | Yes | Low-medium | Open: a per-direction exit was tried and made the scan worse (the cowls of each pod's two engines merge and the duct went very short there); withdrawn |
| H3 | Both elevator hinge lines, top and underside | A see-through hairline between stabiliser and elevator. Real aircraft have a hinge gap; this one shows sky. | Faint | Low | Open |
| H4 | Left outer wing `wing2_L`, underside behind the outer pod (around x −16.8, y −2.1, z 0.44) | A see-through patch the right wing does not have (four times worse on the distant model). Rechecked: the 142 opposite-wound edges first blamed are mostly (117) inside the outboard spoiler wells, which the spoiler code builds two-sided on purpose; they sit in `wing2_L` only because the left wing is split at a different span (`wing1_L` ends at x −15.6, `wing1_R` at +18.7). The patch itself is unexplained. | Not caught in the shots taken | Low-medium | Open: look at the patch face by face |
| H5 | Wheel wells: outriggers (`wellBox_OR/OL`, x ±19 to ±22), main rear wells (`wellBox_RR/RL`, walls at x ±1.46) | Well walls facing the wrong way: with the gear down you see through them. | Outrigger well looked fine from below | Low-medium | Open |
| H6 | Distant model (beyond ~1 km): cockpit section, `wing2_L`, wing roots, elevators | The same faults decimated, plus larger patches; under a pixel at the switch distance. | No | Low | Open |
| H7 | Nose top just ahead of the windscreen | The cockpit's inner lining (`cp_skin`) stands about 2 cm out through the outer skin. Invisible (its outside faces are culled), but anything drawing it two-sided would show it. | No | Low | Open |
| H8 | Cockpit window frames | The frames' inner walls face inward: thin outlines seen through the glass from outside. | Faint | Low | Open |
| H9 | `spoilers_R` | 84 non-manifold edges against 8 on `spoilers_L` (the aero surface, hidden in game). | n/a | Low | Open |

Also seen, not holes: the wing parts are split at different spans left and right (`wing1_L` ends at x −15.6,
`wing1_R` at +18.7), so the damage model's wing joints are not symmetric.

## False alarms (checked and cleared)

- **The top of the nose.** The first scan (any back face first) flagged a 1.5 x 3 m patch: it is H7, the lining
  standing proud of a whole outer skin. In game the nose is clean (`b52_ha_nose_above_front.png`).
- **Bullet holes on the nose** in `b52_lf_dmg0_nose.png`: that shot is the skin at 0 hit points (`skinhp 0`), the most
  damaged stage, not an undamaged aircraft.
- **The engines' turbine recess** (y 8.7 / 3.3): built two-sided on purpose (coincident faces both ways); the scanner
  hits the back copy and steps past the front one. A known limit of the scanner (below), not a hole.

## Decision needed (H1)

Real B-52s carry vortex generator rows on the wings and tail, so the detail belongs; it is modelled sunk into the skin.
Options: (a) raise each blade to stand about 5 cm proud and make it two-sided, closing the slits (faithful, some
work); (b) remove the blades and close the slits (plain skin, simplest); (c) leave them. Recommendation: (a).

## Fix attempts withdrawn (13 Dec)

1. Delete the "slot walls" and fill the mouths: there are no mouths, the blades are buried in whole skin; it either
   removed nothing useful or (first version) removed flap and spoiler-cove geometry. Caught by open-edge counts.
2. Lay a plain-skin plate over each row: the blades sit flush with the skin, so a plate at the skin's height covers
   nothing, and its edges added new hairlines. Caught by close-up renders.

## Limits of the scanner

- Coincident two-sided faces read as holes (the turbine recess), and the topology check counts them as inside-out
  edges (the spoiler wells).
- Static pose only: gear down, flaps up, bay closed, spoilers flush. Flaps down, bay open and the spoilers up are not
  scanned.
- The depth threshold (25 cm) hides overlaps closer than that by design; a real hairline crack between two parts with
  less than 25 cm behind it is missed too.
