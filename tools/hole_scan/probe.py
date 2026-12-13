import bpy, sys
from mathutils import Vector
from mathutils.bvhtree import BVHTree
a=sys.argv[sys.argv.index('--')+1:]
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=a[0])
dg=bpy.context.evaluated_depsgraph_get()
V,P,O=[],[],[]
for o in bpy.data.objects:
    if o.type!='MESH' or o.name.endswith(('_struct','_LoD')): continue
    ev=o.evaluated_get(dg); m=ev.to_mesh(); b=len(V); V+=[o.matrix_world@v.co for v in m.vertices]
    sl=[s.material.name if s.material else '' for s in o.material_slots]
    for p in m.polygons: P.append([b+i for i in p.vertices]); O.append(f"{o.name}/{sl[p.material_index] if p.material_index<len(sl) else ''}#{p.index}")
    ev.to_mesh_clear()
bvh=BVHTree.FromPolygons(V,P)
for y in [float(t) for t in a[1].split(',')]:
    for x in [float(t) for t in a[2].split(',')]:
        o=Vector((x,y,10)); d=Vector((0,0,-1)); out=[]
        while True:
            loc,n,i,dist=bvh.ray_cast(o,d,30)
            if loc is None: break
            out.append(f"{O[i]} z{loc.z:.2f} {'OUT' if n.dot(d)<0 else 'back'}")
            o=loc+d*1e-3
            if len(out)>8: break
        print(f'PROBE x{x} y{y}:', ' | '.join(out))
