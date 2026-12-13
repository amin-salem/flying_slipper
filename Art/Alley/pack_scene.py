import os,bpy
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene
bpy.ops.import_scene.gltf(filepath=os.path.abspath('Tehran.glb'))
print('Environment meshes',len(bpy.data.meshes))
for o in bpy.data.objects:
 if o.type=='MESH' and o.name.startswith('Paving'):print('Road bounds',o.dimensions[:])
sc.render.fps=60
bpy.ops.import_scene.gltf(filepath=os.path.abspath('../Ali/Ali.glb'))
for ob in sc.objects:
 if ob.type=='ARMATURE':
  ob.rotation_euler.z=3.14159265
  ob.keyframe_insert('location',frame=0);ob.location.y=60;ob.keyframe_insert('location',frame=2000)
  for c in ob.animation_data.action.fcurves:
   if c.data_path=='location':
    for k in c.keyframe_points:k.interpolation='LINEAR'
   else:c.modifiers.new('CYCLES')
sc.frame_start=0;sc.frame_end=2000;sc.frame_set(9)
bpy.ops.object.camera_add(location=(0,-4.67,2.18),rotation=(1.5008,0,0))
cam=bpy.context.object;sc.camera=cam;cam.data.lens=40.43
cam.keyframe_insert('location',frame=0);cam.location.y=60-4.67;cam.keyframe_insert('location',frame=2000)
for c in cam.animation_data.action.fcurves:
 for k in c.keyframe_points:k.interpolation='LINEAR'
sc.render.resolution_x=540;sc.render.resolution_y=960
bpy.ops.object.light_add(type='SUN',rotation=(.25,.36,.15));bpy.context.object.data.energy=3
sc.world=bpy.data.worlds.new('Afternoon');sc.world.color=(.57,.71,.87)
bpy.ops.mesh.primitive_plane_add(size=1,location=(-14.5,110,17.4),rotation=(1.570796,0,0))
o=bpy.context.object;o.name='Alborz backdrop';o.scale=(114,57,1)
m=bpy.data.materials.new('Tehran skyline');m.use_nodes=True;n=m.node_tree.nodes;t=n.new('ShaderNodeTexImage');t.image=bpy.data.images.load(os.path.abspath('sky.png'));em=n.new('ShaderNodeEmission')
m.node_tree.links.new(t.outputs[0],em.inputs[0]);m.node_tree.links.new(em.outputs[0],n.get('Material Output').inputs[0]);o.data.materials.append(m)
sc.frame_set(4)
bpy.ops.file.pack_all()
bpy.ops.wm.save_as_mainfile(filepath=os.path.abspath('Tehran.blend'),compress=True)
