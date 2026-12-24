# Hole scan (dev only)

Finds where the game would show through the B-52's skin (it culls back faces). See docs/HOLE_AUDIT.md for the method
and the 13 Dec findings. Run from any folder; the FBX is unity/Mods/B52/B52.fbx (or a scratch export of a test build:
`blender -b <parts.blend> --python tools/blender_export.py -- <dir>`).

    blender -b --python seethrough.py -- <fbx> out.json main 200 0.06   # ~9 min; "lod 120 0.10" for the distant model
    python3 -I cluster.py out.json 6 regions.json > clusters.txt          # regions ranked, and saved for render.py
    blender -b --python render.py -- <fbx> regions.json <dir> main 24 200 [game]   # each region from its best view
    blender -b --python closeup.py -- <fbx> out.png main <cam x,y,z> <target x,y,z> <lens mm> [game]
    blender -b --python loops.py -- <fbx> loops.json                      # open loops, non-manifold, flipped edges
    blender -b --python probe.py -- <fbx> <y,y,..> <x,x,..>               # every surface a vertical ray crosses
    blender -b --python hmap.py -- <fbx> <part> <x,y> <radius> <step> [-1 for from below]
    blender -b --python sheet.py -- <abs out.png> <cols> <images...>      # contact sheet

Renders: magenta = a back face (the game draws nothing there), cyan = sky; with `game`, back faces are transparent.
Frame: +X right, +Y forward, +Z up, metres.
