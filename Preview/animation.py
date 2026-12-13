"""Run from Preview using blender -b -P animation.py."""
import bpy,math,os
from mathutils import Quaternion
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene
sc.render.fps=30
sc.frame_end=120
for who in ['Ali','Mum']:
 before=set(sc.objects)
 bpy.ops.import_scene.gltf(filepath=os.path.abspath('../Unity3D/Assets/Resources/'+who+'.glb'))
 parts={o.name.split('.')[0]:o for o in set(sc.objects)-before}
 root=parts[who]
 root.location.x=-.96 if who=='Mum' else .96
 def key(o,axis,a):
  o.rotation_mode='QUATERNION'
  o.rotation_quaternion=Quaternion(axis,a)
  o.keyframe_insert('rotation_quaternion',frame=f)
 for f in range(1,122,2):
  t=(f-1)*math.pi/10
  stride=math.sin(t)
  for s in [-1,1]:
   v=stride*s
   for name,a in [('Thigh',.88*v+.21),('Shin',-.48+.45*v),('Arm',-.92*v-.48),('Forearm',1.31)]:
    o=parts[name+str(s)]
    if who=='Ali':key(o,(1,0,0),a)
    elif name in ['Arm','Forearm']:
     a=s*(.38 if s<0 else 1.12+.35*math.sin(t*.5))
     key(o,(0,-1,0),a)
  key(parts['Head'],(0,0,1),.1*stride)
  key(parts['Spine'],(0,0,1),.14*stride if who=='Ali' else .08*math.sin(t/2))
  root.location.z=.073*abs(stride) if who=='Ali' else 0
  root.keyframe_insert('location',frame=f)
sc.frame_set(3)
bpy.ops.wm.save_as_mainfile(filepath=os.path.abspath('../../Flying-Slipper-Cast.blend'),compress=True)
