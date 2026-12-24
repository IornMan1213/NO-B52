import bpy, bmesh, sys, json
from collections import defaultdict
a=sys.argv[sys.argv.index('--')+1:]
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=a[0])
res={}
for o in bpy.data.objects:
    if o.type!='MESH' or o.name.endswith(('_struct')): continue
    bm=bmesh.new(); bm.from_mesh(o.data); bm.transform(o.matrix_world)
    bm.verts.ensure_lookup_table()
    bnd=[e for e in bm.edges if len(e.link_faces)==1]
    nonman=sum(1 for e in bm.edges if len(e.link_faces)>2)
    # inconsistent winding: an edge whose two faces run it the same direction
    flip=0
    for e in bm.edges:
        if len(e.link_faces)==2:
            f1,f2=e.link_faces
            def dirn(f):
                vs=[v for v in f.verts]; i=vs.index(e.verts[0]); return vs[(i+1)%len(vs)]==e.verts[1]
            if dirn(f1)==dirn(f2): flip+=1
    # boundary loops
    adj=defaultdict(list)
    for e in bnd: adj[e.verts[0].index].append(e); adj[e.verts[1].index].append(e)
    seen=set(); loops=[]
    for e in bnd:
        if e.index in seen: continue
        stack=[e]; comp=[]
        while stack:
            x=stack.pop()
            if x.index in seen: continue
            seen.add(x.index); comp.append(x)
            for v in x.verts:
                for y in adj[v.index]:
                    if y.index not in seen: stack.append(y)
        per=sum(x.calc_length() for x in comp)
        vs={v.index for x in comp for v in x.verts}
        c=sum((bm.verts[i].co for i in vs), bm.verts[0].co*0)/len(vs)
        loops.append((len(comp), round(per,3), [round(c.x,2),round(c.y,2),round(c.z,2)]))
    res[o.name]=dict(faces=len(bm.faces), boundary=len(bnd), nonmanifold=nonman, flipped_edges=flip, loops=loops)
    bm.free()
json.dump(res, open(a[1],'w'))
print('LOOPS done', len(res))
