"""The free (CC-BY 4.0) Sketchfab weapon models, made ready for the B-52 (WP8). Run after tools/blender_weapons.py: its
models for these weapons are replaced.

    python3 tools/fetch_weapon_models.py                                  (downloads to ~/Downloads/NO-B52-models)
    blender -b --python tools/blender_weapon_imports.py -- <downloads dir> <out dir>   (unity/Mods/B52/WeaponModels)

Each model is turned nose to +Y and top up (+Z) (as tools/blender_weapons.py: B52Weapons.SwapModel turns them to Unity's forward), scaled to the real weapon's length, centred on the middle of its
length, its parts joined, and written as <code>.fbx with a "flight" mesh and, where the wings fold for carriage, a
"stowed" one. A model with its own texture keeps it (<code>_tex.jpg); one with only material colours gets a small
texture of those colours (<code>_tex.png), each face's UVs in its colour's cell. The credits go to CREDITS.txt there.
"""
import bpy, bmesh, math, os, shutil, sys, zipfile
from mathutils import Vector, Matrix

args = sys.argv[sys.argv.index('--') + 1:]
SRC = os.path.expanduser(args[0] if args else '~/Downloads/NO-B52-models')
OUT = args[1] if len(args) > 1 else os.path.join(os.path.dirname(__file__), '..', 'unity', 'Mods', 'B52', 'WeaponModels')
WORK = os.path.join(OUT, '_unpacked_tmp')

# code: (zip, yaw to turn the nose to +Y (deg), real length m, wings: 'add' (model has none: flight gets the ALCM's),
#        'fold' (model's are out: the stowed mesh drops everything wider than the body), None; max faces; also used for)
MODELS = {
    'GBU31':   ('GBU31',   0,   3.88, None,  6000,  []),
    'GBU12':   ('GBU12',   0,   3.27, None,  7000,  []),
    'AGM86B':  ('AGM86B',  0,   6.32, 'add', 8000,  ['AGM86C']),
    'AGM154':  ('AGM154',  0,   4.06, None,  4000,  []),
    'AGM158A': ('AGM158A', -90, 4.27, 'fold', 8000, ['AGM158B', 'AGM158C']),
}


def import_zip(name):
    d = os.path.join(WORK, name)
    shutil.rmtree(d, ignore_errors=True); os.makedirs(d)
    with zipfile.ZipFile(os.path.join(SRC, name + '.zip')) as z: z.extractall(d)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=os.path.join(d, 'scene.gltf'))
    return d


def joined():
    ms = [o for o in bpy.data.objects if o.type == 'MESH']
    for o in bpy.data.objects: o.select_set(o in ms)
    bpy.context.view_layer.objects.active = ms[0]
    if len(ms) > 1: bpy.ops.object.join()
    o = bpy.context.view_layer.objects.active
    o.parent = None
    o.data.transform(o.matrix_world); o.matrix_world = Matrix.Identity(4)
    return o


def texture_of(o):
    """The model's base-colour image, if its material has one."""
    for m in o.data.materials:
        if m and m.use_nodes:
            for n in m.node_tree.nodes:
                if n.type == 'TEX_IMAGE' and n.image and 'base' in n.image.name.lower(): return n.image
    return None


def colour_atlas(o, code):
    """No texture: a 4x4 atlas of the materials' colours, every face's UVs in its material's cell."""
    cols = []
    for m in o.data.materials:
        c = (0.6, 0.6, 0.6)
        if m and m.use_nodes and 'Principled BSDF' in m.node_tree.nodes:
            c = tuple(m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value[:3])
        elif m: c = tuple(m.diffuse_color[:3])
        cols.append(c)
    cols = (cols + [(0.6, 0.6, 0.6)] * 16)[:16]
    px = 16; img = bpy.data.images.new(code + '_tex', px, px, alpha=False); data = []
    for y in range(px):
        for x in range(px):
            r, g, b = cols[(3 - y // 4) * 4 + x // 4]; data += [r, g, b, 1.0]
    img.pixels = data; img.filepath_raw = os.path.join(OUT, code + '_tex.png'); img.file_format = 'PNG'; img.save()
    bm = bmesh.new(); bm.from_mesh(o.data); uvl = bm.loops.layers.uv.verify()
    for f in bm.faces:
        i = min(f.material_index, 15); u, v = ((i % 4) + 0.5) / 4, 1 - ((i // 4) + 0.5) / 4
        for l in f.loops: l[uvl].uv = (u, v)
    bm.to_mesh(o.data); bm.free()
    return code + '_tex.png'


def alcm_wings(o, length):
    """The ALCM's wings for the flight mesh (the model has them folded away): two swept plates, 3.66 m span."""
    bm = bmesh.new(); bm.from_mesh(o.data)
    xs = [v.co.x for v in bm.verts]; half = (max(xs) - min(xs)) / 2 * 0.9
    mid_z = sum(v.co.z for v in bm.verts) / len(bm.verts)
    uvl = bm.loops.layers.uv.verify()
    for s in (1, -1):
        y0 = 0.10 * length
        pts = [(s * half, y0, mid_z), (s * half, y0 - 0.65, mid_z), (s * 1.83, y0 - 0.65 - 0.55, mid_z), (s * 1.83, y0 - 0.55 - 0.3, mid_z)]
        t = 0.012
        top = [bm.verts.new((x, y, z + t)) for x, y, z in pts]; bot = [bm.verts.new((x, y, z - t)) for x, y, z in pts]
        fs = [bm.faces.new(top if s > 0 else list(reversed(top))), bm.faces.new(list(reversed(bot)) if s > 0 else bot)]
        for i in range(4):
            j = (i + 1) % 4
            fs.append(bm.faces.new((top[i], bot[i], bot[j], top[j]) if s > 0 else (top[j], bot[j], bot[i], top[i])))
        # the wings take the colour of the body's largest material (the first cell's colour if the atlas is used)
        ref = max(bm.faces, key=lambda f: f.calc_area() if f not in fs else 0)
        for f in fs:
            f.material_index = ref.material_index
            for l in f.loops: l[uvl].uv = ref.loops[0][uvl].uv
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(o.data); bm.free()


def fold_wings(o, radial=False):
    """The stowed mesh: faces reaching further out than the body (the wings) dropped; radial: further out in any
    direction (fins above and below too), else sideways only."""
    bm = bmesh.new(); bm.from_mesh(o.data)
    # body size: the widest point of the front third (ahead of the wings and fins), plus a little
    ys = [v.co.y for v in bm.verts]; front = max(ys) - (max(ys) - min(ys)) / 3
    fv = [v.co for v in bm.verts if v.co.y > front]
    ax = (min(c.x for c in fv) + max(c.x for c in fv)) / 2; az = (min(c.z for c in fv) + max(c.z for c in fv)) / 2   # the body's axis
    out = (lambda v: math.hypot(v.co.x - ax, v.co.z - az)) if radial else (lambda v: abs(v.co.x - ax))
    body = max(out(v) for v in bm.verts if v.co.y > front) * 1.08
    gone = [f for f in bm.faces if any(out(v) > body for v in f.verts)]
    bmesh.ops.delete(bm, geom=gone, context='FACES')
    bm.to_mesh(o.data); bm.free()
    return len(gone)


def main():
    os.makedirs(OUT, exist_ok=True)
    credits = []
    for code, (zname, yaw, length, wings, max_faces, also) in MODELS.items():
        d = import_zip(zname)
        o = joined()
        o.data.transform(Matrix.Rotation(math.radians(yaw), 4, 'Z'))
        bb = [v.co for v in o.data.vertices]
        mn = Vector([min(v[i] for v in bb) for i in range(3)]); mx = Vector([max(v[i] for v in bb) for i in range(3)])
        k = length / (mx.y - mn.y)
        o.data.transform(Matrix.Scale(k, 4) @ Matrix.Translation(-(mn + mx) / 2))
        faces0 = len(o.data.polygons)
        if faces0 > max_faces:
            mod = o.modifiers.new('dec', 'DECIMATE'); mod.ratio = max_faces / faces0
            bpy.context.view_layer.objects.active = o; bpy.ops.object.modifier_apply(modifier=mod.name)
        img = texture_of(o)
        if img:
            tex = code + '_tex' + os.path.splitext(img.filepath)[1].lower()
            shutil.copy(bpy.path.abspath(img.filepath), os.path.join(OUT, tex))
        else:
            tex = colour_atlas(o, code)
        o.data.materials.clear()
        o.name = 'flight'
        stowed = None
        if wings == 'fold':
            stowed = o.copy(); stowed.data = o.data.copy(); stowed.name = 'stowed'
            bpy.context.scene.collection.objects.link(stowed); n = fold_wings(stowed)
        elif wings == 'add':     # the ALCM: wings, tail fins and engine inlet all deploy after launch
            stowed = o.copy(); stowed.data = o.data.copy(); stowed.name = 'stowed'
            bpy.context.scene.collection.objects.link(stowed); fold_wings(stowed, radial=True); alcm_wings(o, length)
        for x in bpy.data.objects:
            if x.type == 'MESH':
                for p in x.data.polygons: p.use_smooth = True
        for c in [code] + also:
            bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, f'{c}.fbx'), use_selection=False, object_types={'MESH'},
                                     axis_forward='Y', axis_up='Z', bake_space_transform=True, apply_scale_options='FBX_SCALE_UNITS', add_leaf_bones=False,
                                     mesh_smooth_type='FACE', path_mode='STRIP', use_custom_props=False)
            if c != code: shutil.copy(os.path.join(OUT, tex), os.path.join(OUT, c + '_tex' + os.path.splitext(tex)[1]))
        lic = open(os.path.join(d, 'license.txt')).read()
        title = next((l.split(':', 1)[1].strip() for l in lic.splitlines() if 'title' in l), zname)
        author = next((l.split(':', 1)[1].strip() for l in lic.splitlines() if 'author' in l), '?')
        source = next((l.split(':', 1)[1].strip() for l in lic.splitlines() if 'source' in l), '?')
        credits.append(f'{", ".join([code] + also)}: "{title}" by {author}, {source}, CC-BY-4.0 (http://creativecommons.org/licenses/by/4.0/). '
                       f'Changes: turned, scaled to {length} m' + (f', reduced from {faces0} faces' if faces0 > max_faces else '') +
                       (', wings added for flight' if wings == 'add' else ', wings removed for the stowed version' if wings == 'fold' else '') + '.')
        print(f'IMPORTED {code}: {faces0} -> {len(o.data.polygons)} faces, x{k:.4f} to {length} m, texture {tex}'
              + (f', stowed {len(stowed.data.polygons)} faces' if stowed else ''))
    with open(os.path.join(OUT, 'CREDITS.txt'), 'w') as f:
        f.write('Weapon models from Sketchfab under CC-BY-4.0 (credit required; changed for the B-52 by '
                'tools/blender_weapon_imports.py). The other weapon models are the mod\'s own (tools/blender_weapons.py).\n\n')
        f.write('\n'.join(credits) + '\n')
    shutil.rmtree(WORK, ignore_errors=True)
    print('IMPORTS', len(MODELS))


main()
