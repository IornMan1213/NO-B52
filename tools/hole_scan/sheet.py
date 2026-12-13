"""Contact sheet: blender -b --python sheet.py -- <out.png> <cols> <img1> <img2> ... (all the same size)"""
import bpy, sys
a=sys.argv[sys.argv.index('--')+1:]; out=a[0]; cols=int(a[1]); files=a[2:]
ims=[bpy.data.images.load(f) for f in files]
w,h=ims[0].size; rows=(len(ims)+cols-1)//cols
import array
big=array.array('f',[1.0])*(w*cols*h*rows*4)
for n,im in enumerate(ims):
    px=array.array('f',[0.0])*(w*h*4); im.pixels.foreach_get(px)
    cx=n%cols; cy=rows-1-n//cols
    for y in range(h):
        s=y*w*4; d=((cy*h+y)*w*cols+cx*w)*4
        big[d:d+w*4]=px[s:s+w*4]
o=bpy.data.images.new('sheet',w*cols,h*rows); o.pixels.foreach_set(big)
o.filepath_raw=out; o.file_format='PNG'; o.save()
print('SHEET',out,w*cols,h*rows)
