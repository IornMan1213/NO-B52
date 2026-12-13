"""Evidence renders: each region from its most-seen direction. Front faces grey (lit), back faces magenta (the game
culls them: see-through), glass faint blue, background cyan. blender -b --python render.py -- <fbx> <regions.json> <outdir> <main|lod> <n> <ndir>"""
import bpy, sys, json, math
from mathutils import Vector
a = sys.argv[sys.argv.index('--')+1:]
FBX, REG, OUTD, MODE, N, NDIR = a[0], a[1], a[2], a[3], int(a[4]), int(a[5])
GAME = len(a) > 6 and a[6] == 'game'
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=FBX)
INTERIOR = ('cp_', 'seat_', 'console_', 'pedals_', 'yoke', 'needle_', 'mfd_', 'adi_', 'throttle_', 'innerShell_')
names = {o.name for o in bpy.data.objects}
for o in list(bpy.data.objects):
    if o.type != 'MESH': continue
    hide = o.name.endswith('_struct') or (MODE == 'main' and o.name.endswith('_LoD')) or \
           (MODE == 'lod' and (o.name + '_LoD' in names or (o.name.startswith(INTERIOR) and not o.name.endswith('_LoD'))))
    o.hide_render = hide
def mat(name, glass=False):
    m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
    out = nt.nodes.new('ShaderNodeOutputMaterial'); geo = nt.nodes.new('ShaderNodeNewGeometry')
    mix = nt.nodes.new('ShaderNodeMixShader')
    if glass:
        front = nt.nodes.new('ShaderNodeBsdfTransparent'); front.inputs[0].default_value = (0.75, 0.85, 1, 1)
        back = nt.nodes.new('ShaderNodeBsdfTransparent'); back.inputs[0].default_value = (0.75, 0.85, 1, 1)
    else:
        front = nt.nodes.new('ShaderNodeBsdfDiffuse'); front.inputs[0].default_value = (0.55, 0.55, 0.55, 1)
        if GAME: back = nt.nodes.new('ShaderNodeBsdfTransparent')
        else: back = nt.nodes.new('ShaderNodeEmission'); back.inputs[0].default_value = (1, 0, 1, 1); back.inputs[1].default_value = 1.5
    nt.links.new(geo.outputs['Backfacing'], mix.inputs[0]); nt.links.new(front.outputs[0], mix.inputs[1])
    nt.links.new(back.outputs[0], mix.inputs[2]); nt.links.new(mix.outputs[0], out.inputs[0])
    return m
SOLID, GLASS = mat('solid'), mat('glassx', True)
for o in bpy.data.objects:
    if o.type != 'MESH': continue
    for s in o.material_slots:
        s.material = GLASS if (s.material and 'glass' in s.material.name.lower()) else SOLID
sc = bpy.context.scene; sc.render.engine = 'CYCLES'; sc.cycles.samples = 24; sc.cycles.transparent_max_bounces = 64; sc.cycles.max_bounces = 64; sc.cycles.use_denoising = False
sc.render.resolution_x, sc.render.resolution_y = 600, 400
w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True
bg = w.node_tree.nodes['Background']; bg.inputs[0].default_value = (0, 0.9, 0.9, 1); bg.inputs[1].default_value = 1.0
sun = bpy.data.lights.new('sun', 'SUN'); sun.energy = 3; sun.use_shadow = False; so = bpy.data.objects.new('sun', sun); sc.collection.objects.link(so)
so.rotation_euler = (0.6, 0.3, 0.8)
cam = bpy.data.cameras.new('cam'); cam.lens = 35; co = bpy.data.objects.new('cam', cam); sc.collection.objects.link(co); sc.camera = co
ga = math.pi * (3 - math.sqrt(5))
regs = json.load(open(REG))[:N]
for i, r in enumerate(regs):
    k = r['k']; z = 1 - 2 * (k + 0.5) / NDIR; rr = math.sqrt(1 - z * z)
    d = Vector((math.cos(ga * k) * rr, math.sin(ga * k) * rr, z)).normalized()
    c = Vector(r['c']); ext = (Vector(r['hi']) - Vector(r['lo'])).length
    dist = max(3.0, ext * 1.6)
    co.location = c - d * dist
    co.rotation_euler = (c - co.location).to_track_quat('-Z', 'Y').to_euler()
    sc.render.filepath = f"{OUTD}/{MODE}_{i:02d}_{r['part']}{'_game' if GAME else ''}.png"
    bpy.ops.render.render(write_still=True)
    print('RENDER', i, r['part'], r['c'], 'from', tuple(round(x, 2) for x in d), sc.render.filepath, flush=True)
