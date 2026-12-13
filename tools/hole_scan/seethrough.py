"""See-through scan of the B-52 as the game renders it (every material culls back faces).
Orthographic ray grids from N directions; glass is transparent (rays continue). A ray whose first opaque hit is a
back face = a spot where the game shows nothing there (see-through skin: missing faces, gaps between parts, flipped
faces). A ray that crosses the aircraft's silhouette and hits nothing while its 4 grid neighbours hit = a pinhole.
Usage: blender -b --python seethrough.py -- <fbx> <out.json> <main|lod> [ndirs] [spacing m]"""
import bpy, sys, json, math, time
from mathutils import Vector
from mathutils.bvhtree import BVHTree
a = sys.argv[sys.argv.index('--')+1:]
FBX, OUT, MODE = a[0], a[1], a[2]
NDIR = int(a[3]) if len(a) > 3 else 200
SP = float(a[4]) if len(a) > 4 else 0.12
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=FBX)
INTERIOR = ('cp_', 'seat_', 'console_', 'pedals_', 'yoke', 'needle_', 'mfd_', 'adi_', 'throttle_', 'innerShell_')
objs = [o for o in bpy.data.objects if o.type == 'MESH' and not o.name.endswith('_struct')]
names = {o.name for o in objs}
if MODE == 'lod':   # the distant model: each part's _LoD where it has one; no cockpit interior
    use = []
    for o in objs:
        if o.name.endswith('_LoD'): use.append(o)
        elif o.name + '_LoD' in names: continue
        elif o.name.startswith(INTERIOR): continue
        else: use.append(o)
else:
    use = [o for o in objs if not o.name.endswith('_LoD')]
verts, polys, owner, glass = [], [], [], []
dg = bpy.context.evaluated_depsgraph_get()
for o in use:
    ev = o.evaluated_get(dg); m = ev.to_mesh(); mw = o.matrix_world
    base = len(verts)
    verts += [mw @ v.co for v in m.vertices]
    mats = [s.material.name if s.material else '' for s in o.material_slots]
    for p in m.polygons:
        polys.append([base + i for i in p.vertices]); owner.append((o.name, p.index))
        mn = mats[p.material_index] if p.material_index < len(mats) else ''
        glass.append('glass' in mn.lower())
    ev.to_mesh_clear()
bvh = BVHTree.FromPolygons(verts, polys, epsilon=0.0)
lo = Vector((min(v.x for v in verts), min(v.y for v in verts), min(v.z for v in verts)))
hi = Vector((max(v.x for v in verts), max(v.y for v in verts), max(v.z for v in verts)))
C = (lo + hi) / 2; R = (hi - lo).length / 2 + 1
corners = [Vector((x, y, z)) for x in (lo.x, hi.x) for y in (lo.y, hi.y) for z in (lo.z, hi.z)]
print(f'{MODE}: {len(use)} objects, {len(polys)} faces, {NDIR} directions, {SP} m grid')

def trace(o, d):
    """(first surface hit, the first front-facing opaque hit = what the game draws). Glass and back faces are skipped
    for the second, as the game culls back faces and glass is see-through."""
    first = None
    while True:
        loc, n, i, dist = bvh.ray_cast(o, d, 4 * R)
        if loc is None: return first, None
        if first is None and not glass[i]: first = (loc, n, i)
        if not glass[i] and n.dot(d) < 0: return first, (loc, n, i)
        o = loc + d * 1e-3

DEPTH = 0.25   # a back face this much in front of the drawn surface counts as a hole (an overlap closer than this doesn't show)
hits, pin = [], []
t0 = time.time(); nrays = 0
ga = math.pi * (3 - math.sqrt(5))
for k in range(NDIR):
    z = 1 - 2 * (k + 0.5) / NDIR; r = math.sqrt(1 - z * z)
    d = Vector((math.cos(ga * k) * r, math.sin(ga * k) * r, z)).normalized()
    u = d.orthogonal().normalized(); v = d.cross(u).normalized()
    pu = [c.dot(u) for c in corners]; pv = [c.dot(v) for c in corners]
    nu = int((max(pu) - min(pu)) / SP) + 1; nv = int((max(pv) - min(pv)) / SP) + 1
    origin0 = C - d * 2 * R
    grid = {}
    for iu in range(nu):
        uu = min(pu) + iu * SP - C.dot(u)
        for iv in range(nv):
            vv = min(pv) + iv * SP - C.dot(v)
            o = origin0 + u * uu + v * vv
            h, vis = trace(o, d); nrays += 1
            grid[iu, iv] = h is not None
            if h and h[1].dot(d) > 0 and (vis is None or (vis[0] - h[0]).length > DEPTH):
                nm, fi = owner[h[2]]
                deep = round((vis[0] - h[0]).length, 2) if vis else -1
                hits.append((nm, fi, round(h[0].x, 2), round(h[0].y, 2), round(h[0].z, 2), k, deep))
    for (iu, iv), ok in grid.items():
        if not ok and all(grid.get(q, False) for q in ((iu+1, iv), (iu-1, iv), (iu, iv+1), (iu, iv-1))):
            o = origin0 + u * (min(pu) + iu * SP - C.dot(u)) + v * (min(pv) + iv * SP - C.dot(v))
            # where it crosses the hull: the nearest surface to the ray's mid-section
            loc, n, i, dist = bvh.find_nearest(o + d * 2 * R)
            pin.append((owner[i][0] if i is not None else '?', round(loc.x, 2), round(loc.y, 2), round(loc.z, 2), k))
    if k % 20 == 0: print(f'  dir {k}: {nrays} rays, {len(hits)} back-face hits, {len(pin)} pinholes, {time.time()-t0:.0f} s', flush=True)
json.dump({'mode': MODE, 'ndir': NDIR, 'spacing': SP, 'rays': nrays, 'hits': hits, 'pinholes': pin}, open(OUT, 'w'))
print(f'DONE {nrays} rays, {len(hits)} back-face hits, {len(pin)} pinholes, {time.time()-t0:.0f} s')
