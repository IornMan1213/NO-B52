import bpy, sys
from mathutils import Vector
from mathutils.bvhtree import BVHTree
a=sys.argv[sys.argv.index('--')+1:]
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=a[0])
o=bpy.data.objects[a[1]]; cx,cy=[float(t) for t in a[2].split(',')]; R=float(a[3]); st=float(a[4]); sgn=float(a[5]) if len(a)>5 else 1
m=o.data; V=[o.matrix_world@v.co for v in m.vertices]
bvh=BVHTree.FromPolygons(V,[list(p.vertices) for p in m.polygons])
n=int(R/st)
print('HMAP rows=y (top=+y), cols=x; cm relative to the median; # = a wall/side face hit first')
zs={}
for j in range(n,-n-1,-1):
    for i in range(-n,n+1):
        p=Vector((cx+i*st,cy+j*st,10*sgn)); loc,nn,fi,d=bvh.ray_cast(p,Vector((0,0,-sgn)),30)
        zs[i,j]=(loc.z if loc else None, nn)
med=sorted(z for z,_ in zs.values() if z is not None)[len(zs)//2]
for j in range(n,-n-1,-1):
    row=''
    for i in range(-n,n+1):
        z,nn=zs[i,j]
        row+= '   .' if z is None else ('   #' if abs(nn.z)<0.5 else f'{(z-med)*100*sgn:+4.0f}')
    print('HMAP',f'{cy+j*st:6.2f}',row)
