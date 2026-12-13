import bpy,glob,os
files=sorted(glob.glob('../Unity3D/Assets/Resources/*.glb'))
assert len(files)==16
for path in files:
 bpy.ops.wm.read_factory_settings(use_empty=True)
 bpy.ops.import_scene.gltf(filepath=os.path.abspath(path))
 meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
 assert meshes and all(len(o.data.vertices) and len(o.data.color_attributes) for o in meshes)
 print('OK',path,len(meshes),sum(len(o.data.polygons) for o in meshes))
