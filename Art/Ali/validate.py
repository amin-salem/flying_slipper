import bpy,os, numpy as np
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene
sc.render.fps=60
bpy.ops.import_scene.gltf(filepath=os.path.abspath('Ali.glb'))
print('FRAMES',bpy.data.actions[0].frame_range[:])
arm=next(o for o in sc.objects if o.type=='ARMATURE')
m=next(o for o in sc.objects if o.type=='MESH')
def verts(i):
 sc.frame_set(i);e=m.evaluated_get(bpy.context.evaluated_depsgraph_get())
 a=np.empty(3*len(e.data.vertices),dtype='f')
 e.data.vertices.foreach_get('co',a);return a.reshape(-1,3)
v=[verts(i) for i in range(41)]
print('CLOSURE',abs(v[0]-v[40]).max())
print('HEIGHTS',np.round([a[:,2].min() for a in v],4))
print('BONES',len(arm.data.bones))
assert len(arm.data.bones)==33 and abs(v[0]-v[40]).max()<1e-5
assert all(a[:,2].min()>=-0.0001 for a in v)
assert all(a[:,2].min()<0.001 for i,a in enumerate(v) if i%20<15)
