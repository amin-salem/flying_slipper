import bpy,bmesh,math,os
from math import sin,cos,pi,exp,sqrt
from mathutils import Vector
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene
sc.render.fps=30
import sys
name=sys.argv[-1];mum=name=="Mum";scale=.00212 if mum else .00227
def xyz(p):return Vector(((p[0]-290)*scale,-p[1]*scale,(1000-p[2])*scale))
ref=bpy.data.images.load(os.path.abspath(name+".png"));ref.pack()
mats={}
def material(name,color=None):
 m=bpy.data.materials.new(name);m.use_nodes=True
 n=m.node_tree.nodes;bs=n.get('Principled BSDF');bs.inputs['Roughness'].default_value=.77
 if color:
  bs.inputs['Base Color'].default_value=[(v/255)**2.2 for v in color]+[1]
 else:
  im=n.new('ShaderNodeTexImage');im.image=ref;im.location=(-400,190);m.node_tree.links.new(im.outputs['Color'],bs.inputs['Base Color'])
 mats[name]=m
material('Paint')
for n,c in dict(Skin=(249,170,115),Blush=(220,123,76),Hair=(54,29,21),Copper=(94,52,32),Navy=(33,31,53),Lace=(255,238,202),Rubber=(239,217,187),Red=(195,22,32),Seam=(188,66,8),Tee=(240,100,14),Sole=(160,103,71)).items():material(n,c)
def weights(b,t):
 if isinstance(b,str):return {b:1}
 w={b[0]:1}
 for lo,hi,bone in b[1:]:
  a=min(1,max(0,(t-lo)/(hi-lo)));a=a*a*(3-2*a)
  w={k:v*(1-a) for k,v in w.items()};w[bone]=a
 return w
def make(label,grid,b,paint,mat='Paint'):
 R=len(grid);N=len(grid[0]);vs=[xyz(p) for row in grid for p in row];fs=[];uv=[]
 for i in range(R-1):
  for j in range(N):
   a=i*N+j;d=i*N+(j+1)%N;fs.append((a,d,d+N,a+N))
   if paint:
    for k in fs[-1]:
     p=grid[k//N][k%N];u,v=paint(*p,(j+.5)*2*pi/N,k//N,(j+(k%N!=j))/N)
     uv.append((u/1536,1-v/1024))
 me=bpy.data.meshes.new(label);me.from_pydata(vs,[],fs);me.materials.append(mats[mat]);me.update()
 if uv:
  lay=me.uv_layers.new();lay.data.foreach_set('uv',[x for pair in uv for x in pair])
 bm=bmesh.new();bm.from_mesh(me);bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces));bm.to_mesh(me);bm.free()
 o=bpy.data.objects.new(label,me);sc.collection.objects.link(o)
 for poly in me.polygons:poly.use_smooth=True
 groups={}
 for i,row in enumerate(grid):
  for name,w in weights(b,row[0][2]).items():
   if w<=0:continue
   if name not in groups:groups[name]=o.vertex_groups.new(name=name)
   groups[name].add(list(range(i*N,i*N+N)),w,'REPLACE')
 return o
def rings(label,rows,b,paint=None,mat='Paint',N=24,deform=None):
 grid=[]
 if len(rows)>5 and N<50:
  vals=[Vector(j) for j in rows];rows=[]
  for i in range(len(vals)-1):
   a,c,d,e=vals[max(0,i-1)],vals[i],vals[i+1],vals[min(len(vals)-1,i+2)]
   rows.extend([c,(-a+9*c+9*d-e)/16])
  rows.append(vals[-1])
 for i,(y,x,f,w,d) in enumerate(rows):
  row=[]
  for j in range(N):
   a=j*pi*2/N;pt=(x+w*sin(a),f+d*cos(a),y)
   row.append(deform(*pt,a,i) if deform else pt)
  grid.append(row)
 return make(label,grid,b,paint,mat)
def ell(n,p,r,b,mat='Skin',paint=None,N=18):
 return rings(n,[(p[2]-r[2]*cos(i*pi/12),p[0],p[1],max(.01,r[0]*sin(i*pi/12)),max(.01,r[1]*sin(i*pi/12))) for i in range(13)],b,paint,mat,N)
def tube(label,pts,b,mat='Skin',paint=None,N=12,steps=2):
 A=[Vector(p) for p in pts];curve=[]
 for i in range(len(A)-1):
  a,c,d,e=A[max(i-1,0)],A[i],A[i+1],A[min(i+2,len(A)-1)]
  for j in range(steps):
   t=j/steps;curve.append(c+.5*t*(d-a+t*(2*a-5*c+4*d-e+t*(3*(c-d)+e-a))))
 curve.append(A[-1]);grid=[];u=Vector((0,1,0))
 for i,p in enumerate(curve):
  t=(curve[min(i+1,len(curve)-1)]-curve[max(i-1,0)]).xyz.normalized()
  if abs(t.dot(u))>.99:u=Vector((1,0,0))
  v=t.cross(u).normalized();u=v.cross(t).normalized()
  grid.append([tuple(p.xyz+p.w*(cos(j*2*pi/N)*u+sin(j*2*pi/N)*v)) for j in range(N)])
 return make(label,grid,b,paint,mat)
def limit(x,l,h):return max(l,min(h,x))
def G(x,y,a,b,w,h):return exp(-((x-a)/w)**2-((y-b)/h)**2)
from mathutils import Quaternion
material('Blue',(42,105,217));material('Lip',(18,57,145));material('Grip',(58,132,240));material('Scarlet',(230,35,39))
material('Ink',(26,31,45));material('Pearl',(195,210,220))
def at(x,f,y):return (290+x,f,y)
bones={'Root':(at(0,0,560),at(0,0,430),None),'Chest':(at(0,0,430),at(0,0,269),'Root'),'Head':(at(0,0,269),at(0,0,80),'Chest')}
for s in [-1,1]:
 q=str(s)
 for key,a,b,par in [('Arm',(107,0,313),(173,0,438),'Chest'),('Elbow',(173,0,438),(235,9,531),'Arm'+q),('Hand',(235,9,531),(249,24,598),'Elbow'+q),('Leg',(66,0,575),(85,10,742),'Root'),('Shin',(85,10,742),(99,0,932),'Leg'+q),('Foot',(99,0,932),(99,97,976),'Shin'+q)]:
  bones[key+q]=(at(s*a[0],*a[1:]),at(s*b[0],*b[1:]),par)
def shell(label,rows,b,uv,fn=None,n=36):
 rings(label,[(y,290+dx,f,w,d) for y,w,d,f,dx in rows],b,uv,N=n,deform=fn)
def headshape(x,f,y,a,i):
 if cos(a)>.05:
  if mum:
   f+=17*G(x,y,309,151,16,13)+7*G(x,y,301,182,54,38)+9*G(x,y,316,215,42,26)
  else:
   f+=26*G(x,y,296,125,29,25)+17*G(x,y,296,237,43,32)-17*G(x,y,295,187,39,24)
 return (x,f,y)
def skin(x,f,y,a,i,j):
 if mum:
  if cos(a)<.14:return (1247+min(1,(y-23)/93)*75*sin(2*pi*j*2),limit(y+29-0.16*y,60,222))
  return (limit(x,192 if y>110 else 213,381 if y>135 else 357),limit(y,38,243))
 if cos(a)<-.11:return (1233+56*sin(2*pi*j*2),limit(y,43,215))
 if abs(x-294)>67 and y>147:return (294+limit(x-294,-70,70),limit(y,151,211))
 return (limit(x,212,372),limit(y,34,264))
hs=[(24,1,1,0,-13),(33,45,47,-1,-13),(55,73,71,-2,-12),(89,92,93,-3,-9),(124,101,107,-3,-7),(159,105,112,-2,-4),(181,102,108,0,-3),(206,93,95,3,1),(225,76,86,7,5),(242,52,66,8,7),(250,1,1,10,9)] if mum else [(26,1,1,0,0),(33,35,45,-2,0),(53,61,72,-5,0),(87,75,92,-7,0),(112,80,100,-6,0),(139,87,107,-5,1),(171,91,105,-2,2),(197,87,97,0,2),(222,79,90,3,3),(242,66,80,7,3),(264,43,58,14,3),(274,1,1,17,3)]
dense=[]
for A,B in zip(hs,hs[1:]):
 for j in range(6):dense.append([(a*(6-j)+b*j)/6 for a,b in zip(A,B)])
shell('Face',dense+hs[-1:],'Head',skin,headshape,68)
ell('Neck',at(0,0,265),(62,61,57),['Head',(244,281,'Chest')])
if mum:
 def floral(x,f,y,a,i,j):return (1245+68*sin(j*2*pi+f*.004),155+60*sin(y*.021+f*.006))
 for s in [-1,1]:
  tube('Silk trim',[(280,12,40,13),(285+s*64,41,66,14),(286+s*91,50,133,16),(294+s*93,54,182,14),(302+s*66,67,221,14),(305,92,256,11)],'Head','Paint',floral,14,4)
 shell('Scarf mantle',[(210,78,67,-11,0),(239,98,86,-7,0),(257,110,96,-4,0),(278,135,106,-3,0),(283,121,99,0,0)],['Head',(224,280,'Chest')],floral,lambda x,f,y,a,i:(x,f,y+max(0,-cos(a))**4*max(0,y-248)*2))
 ell('Knot',(305,103,257),(20,21,21),'Chest','Paint',floral)
 for s in [-1,1]:
  tube('Scarf tail',[(303,99,255,9),(305+s*23,112,291,20),(307+s*45,124,336,19),(309+s*61,128,379,11),(310+s*66,121,397,1)],'Chest','Paint',floral)
else:
 for s in [-1,1]:
  ell('Ear',at(s*94,6,171),(29,27,34),'Head','Paint',lambda x,f,y,*_:(290+s*96+(x-290-s*94)*.78,171+(y-171)*.88))
  for j in range(22):
   a=j*2.4;h=104+(j%5)*16
   ell('Curls',at(s*(75+22*sin(a)),-46+48*cos(a),h),(22,24,23),'Head','Paint',lambda x,f,y,*_:(1229+(x-290)*.51,146+(y-130)*.56),10)
  tube('Moustache',[(295,110,151,10),(295+s*27,111,151,18),(295+s*60,101,154,14),(295+s*82,81,143,7),(295+s*88,73,129,.3)],'Head','Paint',lambda x,f,y,*_:(296+s*limit(abs(x-296),14,67),limit(y,142,159)),14,4)
 ell('Nose',(297,121,124),(27,28,21),'Head','Paint',lambda x,f,y,*_:(297+.74*(x-297),124+.72*(y-124)))
def body(x,f,y,a,i,j):
 if mum:
  if y<411:return (308+limit((x-290)*.86,-89,89),limit(y,282,408)) if cos(a)>.45 else (1240+limit((x-290)*.73,-80,80),limit(y,288,407))
  if cos(a)>.56:
   w=limit(75+(y-450)*.34,77,187);return (302+limit((x-290)*.89,-w,w),min(856,y))
  if cos(a)<-.56:return (1246+(x-290)*.77,min(864,y))
  return (1242+f*.88, 597+(y-410)*.56)
 if cos(a)>.45:return (290+limit((x-290)*.88,-94,94),limit(y,274,552))
 return (1231+81*sin(j*4*pi),limit(y,291,526))
torso=['Chest',(376,533,'Root')]
if mum:
 rows=[(252,57,56,0,0),(272,109,91,0,0),(300,127,100,6,0),(350,121,114,10,0),(389,110,108,11,0),(418,93,95,6,0),(437,95,91,6,0),(469,123,118,5,0),(522,148,140,0,0),(611,172,164,1,0),(742,195,181,0,0),(852,217,201,0,0),(874,218,206,0,0),(877,209,204,0,0)]
 def pleat(x,f,y,a,i):
  r=1+max(0,y-452)*.00014*(sin(a*14)+.42*cos(a*22))
  return 290+(x-290)*r,f*r,y+max(0,y-550)*.015*cos(a*11)
 shell('Rose dress',rows,torso,body,pleat,48)
 shell('Waist tie',[(412,94,98,7,0),(416,99,101,6,0),(429,99,100,6,0),(440,102,101,7,0),(443,97,98,6,0)],torso,lambda x,f,y,*_:(290+(x-290)*.59,limit(y,422,435)))
else:
 shell('Undershirt',[(253,59,61,0,0),(264,86,75,0,0),(288,109,99,5,0),(348,119,118,15,0),(404,129,130,21,0),(466,148,149,28,0),(505,151,147,30,0),(532,145,139,27,0),(543,151,140,26,0),(558,146,136,25,0),(571,140,128,23,0),(562,112,88,0,0),(562,1,1,0,0)],torso,body)
def stripes(x,f,y,a,i,j):return (290+s*(55+abs((j*576)%144-72)),limit(y,585,900))
for s in [-1,1]:
 q=str(s);X=lambda dx:290+s*dx
 arm=['Arm'+q,(395,466,'Elbow'+q),(512,552,'Hand'+q)]
 tube('Arm',[(X(94),0,306,39),(X(122),0,329,56),(X(151),0,385,46),(X(177),1,432,44),(X(201),2,462,44),(X(235),9,529,27),(X(240),12,545,23)],arm,'Skin',None,22,4)
 if mum:
  def sleeve(x,f,y,a,i,j):return (1140+j*206,638+i*8.6)
  tube('Puffed sleeve',[(X(87),0,309,39),(X(122),0,329,57),(X(150),0,383,51),(X(180),0,425,65),(X(191),0,451,51),(X(195),0,459,48),(X(200),0,465,28)],arm,'Paint',sleeve,22,4)
 hand='Hand'+q
 ell('Palm',at(s*241,11,556),(32,30,42),hand)
 for k in range(4):
  f=34-k*15;l=[38,46,43,33][k]
  if s==(-1 if mum else 1):
   tube('Grip finger',[(X(259),f,551,10),(X(268),f,572,10),(X(261),f,590,10),(X(242),f,595,9),(X(228),f,584,7),(X(225),f,579,1)],hand,'Skin',None,12)
   continue
  tube('Finger',[(X(252),f,563,10),(X(263),f,584,9),(X(259),f,585+l*.58,8.5),(X(249),f,584+l,7),(X(245),f,586+l,1)],hand,'Skin',None,10)
 tube('Thumb',[(X(226),23,546,15),(X(214),33,561,14),(X(207),33,579,12),(X(207),31,592,1)],hand)
 leg=['Root',(539,639,'Leg'+q),(687,789,'Shin'+q),(913,950,'Foot'+q)]
 if mum:
  tube('Leg',[(X(65),0,576,54),(X(76),6,739,46),(X(90),0,882,34),(X(98),0,963,28)],leg,'Skin',None,18)
 else:
  rings('Stripe trousers',[(y,X(dx),f,w,d) for y,dx,f,w,d in [(520,66,0,58,97),(563,71,0,73,113),(615,74,0,82,121),(672,78,0,77,106),(733,86,7,66,87),(776,91,3,65,84),(815,91,1,69,76),(843,91,0,64,69),(877,98,0,67,69),(896,96,0,54,55),(923,98,0,48,52),(930,98,0,41,45)]],leg,stripes,N=32)
  ell('Ankle',at(s*99,0,934),(42,43,35),leg)
 foot='Foot'+q
 def shoe(x,f,y,*_):return ((210 if s<0 else 363)+limit((x-X(100))*.84,-42,42),limit(y,948,994)) if mum else ((162 if s<0 else 409)+limit((x-X(100))*.78,-46,46),limit(y,936,990))
 ell('Sandal',at(s*100,29,963),(56,97,33),foot,'Paint',shoe)
 rings('Outsole',[(y,X(100),30,w,d) for y,w,d in [(976,55,92),(982,59,100),(995,58,99),(999,54,95),(1000,1,1)]],foot,None,'Navy' if not mum else 'Hair')
def join(n):
 bpy.ops.object.select_all(action='SELECT');bpy.context.view_layer.objects.active=bpy.context.scene.objects[0];bpy.ops.object.join();o=bpy.context.object;o.name=n;return o
model=join(name)
rig=bpy.data.armatures.new(name+' Skeleton');o=bpy.data.objects.new(name+' Rig',rig);sc.collection.objects.link(o)
bpy.context.view_layer.objects.active=o;o.select_set(True);model.select_set(False);bpy.ops.object.mode_set(mode='EDIT')
for n,(a,b,parent) in bones.items():
 bone=rig.edit_bones.new(n);bone.head=xyz(a);bone.tail=xyz(b)
 if parent:bone.parent=rig.edit_bones[parent]
bpy.ops.object.mode_set(mode='OBJECT');model.parent=o;mod=model.modifiers.new('Skin','ARMATURE');mod.object=o;mod.use_deform_preserve_volume=False
for p in o.pose.bones:p.rotation_mode='QUATERNION'
def rot(axis,deg):return Quaternion(axis,math.radians(deg))
X=(1,0,0);Y=(0,1,0);Z=(0,0,1)
def pose(n,Q):
 p=o.pose.bones[n];basis=p.bone.matrix_local.to_quaternion()
 p.rotation_quaternion=basis.inverted()@Q@basis
 p.keyframe_insert('rotation_quaternion',frame=frame)
sc.frame_start=0;sc.frame_end=90
for frame in range(91):
 t=frame*pi/45
 w=(1-cos(t))/2
 action=sin(pi*limit((frame-9)/60,0,1))**2
 wave=sin(t*3)*action
 pose('Root',Z and rot(Z,-7*action))
 pose('Chest',rot(Z,15*action)@rot(X,-5*action+2*sin(t)))
 pose('Head',rot(Y,(8 if mum else -8)*action)@rot(Z,-10*action)@rot(X,(3 if mum else -10)*action+sin(t*4)*w*3))
 for s in [-1,1]:
  q=str(s);hot=s==(-1 if mum else 1)
  raiseA=(63 if mum else 45)*action if hot else 6*w
  pose('Arm'+q,rot(X,-raiseA)@rot(Y,s*(-15*action if hot else -8*w)))
  pose('Elbow'+q,rot(X,-10-(88 if mum else 78)*action-7*wave) if hot else rot(X,-12-21*w))
  pose('Hand'+q,rot(Y,s*14*wave)@rot(X,-7*action))
o.animation_data.action.name=name+' Gesture'
def export(n):
 bpy.ops.export_scene.gltf(filepath=os.path.abspath(n+'.glb'),export_format='GLB',export_image_format='AUTO',export_animation_mode='ACTIVE_ACTIONS')
 bpy.ops.wm.save_as_mainfile(filepath=os.path.abspath(n+'.blend'),compress=True)
sc.frame_set(0);export(name)
if not mum:quit()
# Slipper's planform follows a rounded heel and widened toe box.
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
scale=.001
for label,y,r,mat in [('Sole',1000,1,'Lip'),('Cushion',993,1,'Blue'),('Footbed',979,.94,'Grip')]:
 rows=[]
 for depth,k in [(0,.001),(0,.93),(2,1),(6,1),(13 if label=='Cushion' else 8,.94),(14 if label=='Cushion' else 9,.01)]:
  row=[]
  for i in range(72):
   a=2*pi*i/72;sn=sin(a);cs=cos(a)
   row.append((290+r*k*(56+6*cs)*math.copysign(abs(sn)**.69,sn),r*k*144*math.copysign(abs(cs)**.86,cs),y-depth-7*max(0,cs)**5))
  rows.append(row)
 make(label,rows,'Prop',None,mat)
for i in range(-4,5):
 for j in range(-10,11):
  if (i/4.7)**2+(j/11.2)**2<1:ell('Grip dot',at(i*10,j*11,970-6*max(0,j/11)**5),(2.6,2.6,1.4),'Prop','Blue',N=6)
rows=[]
for i in range(41):
 a=pi*i/40;row=[]
 for j in range(20):
  b=pi*2*j/20;cs=cos(b);sn=sin(b)
  row.append((290+(60+4*cs)*cos(a),49+38*math.copysign(abs(sn)**.29,sn)-10*sin(a),983-(69+5*cs)*sin(a)))
 rows.append(row)
make('Broad red strap',rows,'Prop',None,'Scarlet')
for y in [-1,1]:
 pts=[(290+64*cos(a),49+34*y-10*sin(a),983-73*sin(a),1.3) for a in [pi*i/18 for i in range(19)]]
 tube('Piping',pts,'Prop','Red')
join('Classic slide');export('Slipper')
