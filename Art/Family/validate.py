import bpy, os, numpy as np
for name in ['Mum','Dad','Slipper']:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene=bpy.context.scene
    scene.render.fps=30
    bpy.ops.import_scene.gltf(filepath=os.path.abspath(name+'.glb'))
    mesh=next(o for o in scene.objects if o.type=='MESH')
    print(name,len(mesh.data.vertices),'vertices')
    assert len(mesh.data.vertices)>500
    if name=='Slipper':
        assert len(mesh.data.materials)>=4
        continue
    arm=next(o for o in scene.objects if o.type=='ARMATURE')
    assert len(arm.data.bones)==15
    assert any(i.size[0]==1536 for i in bpy.data.images)
    assert mesh.find_armature()==arm
    def verts(frame):
        scene.frame_set(frame)
        obj=mesh.evaluated_get(bpy.context.evaluated_depsgraph_get())
        a=np.empty(3*len(obj.data.vertices),dtype='f')
        obj.data.vertices.foreach_get('co',a)
        return a.reshape(-1,3)
    print(bpy.data.actions[0].frame_range[:])
    v=[verts(i) for i in range(91)]
    err=abs(v[0]-v[-1]).max()
    print('Closure',err,'motion',abs(v[0]-v[39]).max())
    assert err<.0001 and abs(v[0]-v[39]).max()>.3
    assert all(np.isfinite(a).all() for a in v)
