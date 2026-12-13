import bpy,bmesh,math,os
from math import sin,cos,pi,exp,sqrt
from mathutils import Vector
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene
sc.render.fps=30
scale=.002
def xyz(p):return Vector(((p[0]-373)*scale,-p[1]*scale,(850-p[2])*scale))
ref=bpy.data.images.load(os.path.abspath('Turnaround.webp'));ref.pack()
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
bones={'Root':((373,0,510),(373,0,460),None),'Chest':((373,0,460),(373,0,310),'Root'),'Head':((373,0,310),(373,0,100),'Chest')}
for s in [-1,1]:
 q=str(s);X=lambda a:373+s*a
 for name,a,b,parent in [('Upper',(65,0,345),(149,0,415),'Chest'),('Lower',(149,0,415),(190,4,457),'Upper'+q),('Hand',(190,4,457),(230,10,506),'Lower'+q),('Leg',(42,0,522),(65,8,629),'Root'),('Calf',(65,8,629),(81,0,766),'Leg'+q),('Foot',(81,0,766),(102,100,812),'Calf'+q)]:
  bones[name+q]=((X(a[0]),*a[1:]),(X(b[0]),*b[1:]),parent)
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
     uv.append((u/1774,1-v/887))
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
 if label in ['Jersey','Joggers','Upper','Sole']:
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
def face(x,f,y,a,i):
 if cos(a)>0:
  f+=17*G(x,y,373,202,15,12)+6*G(x,y,370,189,12,24)+5*G(x,y,370,232,44,18)
  for xx,yy in [(325,190),(401,177)]:
   f+=5*G(x,y,xx,yy,21,19)-5*G(x,y,xx,yy-3,31,30)+5*G(x,y,xx,yy+30,31,16)
 return x,f,y-19*max(0,(y-234)/50)*max(0,1-cos(a))
def facial(x,f,y,a,i,j):
 if cos(a)<-.08 and y<220:return (1410+(x-362)*.55,min(222,y))
 if cos(a)<.02 or y>248 and abs(x-370)>55:return (371+(x-370)*.21,251+min(11,(y-218)*.18))
 return (limit(x,288 if y>215 else 284,441 if y>208 else 446),limit(y,95,274))
rows=[(60,350,-4,2,2),(84,351,-2,64,78),(105,355,-1,88,91),(135,359,3,95,100),(155,362,7,96,103),(175,364,8,94,105),(195,366,9,92,107),(211,368,11,90,108),(225,369,13,87,108),(240,370,15,82,104),(252,370,18,77,97),(263,370,22,65,88),(273,371,28,51,75),(279,372,31,33,60),(282,372,35,15,40),(283,372,36,.1,.1)]
dense=[]
for a,b in zip(rows,rows[1:]):
 n=math.ceil((b[0]-a[0])/4)
 for j in range(n):dense.append([x+(y-x)*j/n for x,y in zip(a,b)])
rings('Cheeks nose and chin',dense+[rows[-1]],'Head',facial,N=88,deform=face)
for s in [-1,1]:
 x=277 if s<0 else 456;y=250 if s<0 else 223
 ell('Ear',(x,11,y),(29,27,29),'Head','Paint',lambda X,F,Y,a,i,j:(x+(X-x)*.69+(F-11)*.12,y+(Y-y)*.79),24)
rings('Neck',[(251,372,12,28,30),(288,372,6,25,26),(308,373,6,30,30),(326,373,2,36,31)],['Head',(276,319,'Chest')],lambda x,f,y,*_:(372+(x-372)*.76,limit(y,284,305)))
# Hair cap has a raised forehead and a low nape.
def cap(x,f,y,a,i):return x,f,y-(max(0,cos(a))**.45)*max(0,y-76)*.88
def scalp(x,f,y,a,i,j):
 if cos(a)>.05:return (limit(349+(x-349)*.57,289,410),limit(y,74,96))
 return (limit(1410+(x-350)*.65,1340,1480),limit(y*.68+42,87,224))
rings('Hair mass',[(39,344,-27,1,1),(54,344,-27,74,87),(88,344,-26,105,117),(125,346,-24,119,124),(171,348,-23,120,119),(208,351,-20,113,102),(237,355,-25,92,81),(260,359,-27,66,70),(282,364,-33,34,41),(289,368,-32,1,1)],'Head',scalp,N=48,deform=cap)
def lock(pts,kind):
 if kind=='front' and min(p[2] for p in pts)<44: kind='tuft'
 if kind=='front' and min(p[0] for p in pts)<225:kind='side'
 if kind=='front' and max(p[0] for p in pts)>455:kind='side' 
 def uv(x,f,y,a,i,j):
  t=i/(3*(len(pts)-1))
  if kind=='front' and 290<pts[1][0]<400:return (limit(x,291,426),limit(y,75,106))
  if kind=='back' and 76<pts[1][2]<204:return (limit(1410+.69*(x-350),1337,1471),limit(y,79,224))
  return (1424+29*sin(2*pi*j)+13*sin(t*pi),125+59*t+5*cos(2*pi*j))
 tube('Sculpted curl',pts,'Head','Paint',uv,10,3)
for path in [
[(361,37,96,20),(335,42,61,27),(310,33,37,14),(282,21,36,1)],
[(358,21,105,26),(385,15,68,22),(391,3,43,12),(374,-2,26,1)],
[(318,48,109,24),(266,42,98,23),(237,16,82,13),(231,6,55,1)],
[(342,76,89,29),(299,94,91,23),(279,91,117,15),(282,80,149,1)],
[(389,83,81,20),(361,104,86,20),(345,118,116,12),(325,123,140,1)],
[(361,67,92,18),(404,69,67,20),(444,44,73,11),(464,28,93,1)],
[(376,79,91,13),(421,82,95,17),(448,68,115,13),(454,47,146,1)],
[(415,17,118,23),(452,13,113,20),(477,0,134,1)],
[(294,43,104,26),(251,56,131,19),(215,24,127,13),(197,18,115,1)],
[(272,19,126,21),(247,37,161,22),(217,10,167,10),(197,2,145,1)],
[(255,8,150,22),(243,5,181,20),(225,-9,195,9),(224,-15,213,1)],
[(267,44,135,21),(260,48,178,19),(275,48,211,12),(288,44,238,1)],
[(435,33,132,18),(453,32,158,15),(469,14,174,10),(467,0,194,1)]]:
 lock(path,'front')
for k in range(4):
 for l in range(11):
  a=l*.571+k*.35+1.35
  if cos(a)>.43:continue
  y=63+k*49;r=[72,107,117,99][k]
  def P(t,h,R,w):return (349+R*sin(a+t),-24+R*cos(a+t),y+h,w)
  lock([P(-.28,27,r-30,18),P(-.08,4,r-4,23),P(.18,-11 if k==0 else 5,r+6,16),P(.47,-28 if k==0 else 31,r+12,.3)],'back' if cos(a)<-.55 else 'side')
for k in range(11):
 a=k*.577
 lock([(356,-34,86,20),(355+43*sin(a),-33+42*cos(a),55,26),(355+63*sin(a+.28),-23+64*cos(a+.28),31+6*cos(a*3),17),(339+71*sin(a+.6),-31+69*cos(a+.6),27+7*cos(a*3),.2)],'tuft')
for k in range(10):
 a=k*.35+1.57
 lock([(358+60*sin(a),-28+44*cos(a),203,25),(353+87*sin(a),-27+63*cos(a),230,25),(360+79*sin(a+.18),-28+58*cos(a+.18),250,14),(363+62*sin(a+.32),-34+46*cos(a+.32),273,1)],'side')
for k in range(8):
 a=1.86+k*.368
 lock([(348+86*sin(a),-30+86*cos(a),155,18),(350+121*sin(a),-27+115*cos(a),126,23),(353+130*sin(a+.17),-23+128*cos(a+.17),111,16),(351+136*sin(a+.35),-24+127*cos(a+.35),78,.6)],'side')
for k in range(10):
 a=1.44+k*.368
 lock([(344+82*sin(a),-27+86*cos(a),110,15),(346+97*sin(a),-26+109*cos(a),86,24),(342+110*sin(a-.19),-21+110*cos(a-.19),72,14),(351+98*sin(a-.48),-24+105*cos(a-.48),51,.6)],'back')
for k in range(9):
 a=1.6+.38*k
 lock([(348+80*sin(a),-20+94*cos(a),95,19),(354+102*sin(a),-20+113*cos(a),82,23),(359+103*sin(a+.22),-10+110*cos(a+.22),58,15),(366+99*sin(a+.47),-17+106*cos(a+.47),39+9*cos(4*a),.4)],'tuft')
lock([(356,38,86,24),(342,34,52,22),(324,29,30,14),(288,14,24,.3)],'tuft')
lock([(358,29,77,21),(385,27,54,18),(393,32,31,9),(380,32,17,.4)],'tuft')
for sign in [-1,1]:
 for k in range(3):
  m=k*24
  lock([(353+sign*84,58-m,127,14),(353+sign*(98+k*6),57-m,151,18),(353+sign*(98+k*8),46-m,171,15),(353+sign*(86+k*11),40-m,193+6*k,.4)],'side')
def shirt(x,f,y,a,i,j):
 u=limit((x-373)*.79,-57,57)
 if abs(sin(a))>.87:return (371+39*f/85,limit(y,333,507))
 if cos(a)<0:return (1410+u,limit(y,313,509))
 return (373+u,limit(y,317,509))
rings('Jersey',[(304,373,1,29,30),(310,373,1,43,35),(317,373,0,62,41),(330,373,0,69,46),(361,373,1,65,52),(391,373,4,61,55),(425,373,9,66,59),(443,373,8,73,62),(451,371,9,78,64),(463,374,4,74,63),(477,371,4,77,65),(487,373,5,81,68),(493,373,5,83,71),(500,373,5,88,74),(509,373,5,89,74),(513,373,6,86,72),(514,373,6,28,44)],['Chest',(395,510,'Root')],shirt,N=38,deform=lambda x,f,y,a,i:(x,f+sin(5*a+i*.4)*min(3,i*.2),y+cos(a)*max(0,320-y)*.51))
def pants(x,f,y,a,i,j):
 offset=limit(s*(x-373),25 if y<567 else 51,80 if y<600 else 99)
 if abs(sin(a))>.59:return (887+f*.46,limit(y,546,730))
 if y>701:offset=limit(offset,59,94)
 return (373+s*offset if cos(a)>-.5 else 1408+s*limit(offset,61,89),limit(y,521,732))
ell('Hip',(373,0,513),(74,53,43),'Root','Paint',lambda x,f,y,*_:(373+.69*(x-373),limit(y,521,540)))
for s in [-1,1]:
 q=str(s);X=lambda dx:373+s*dx
 arm=['Upper'+q,(390,434,'Lower'+q),(442,466,'Hand'+q)]
 def auv(x,f,y,a,i,j):
  tx=limit(s*(x-373),102,201)
  return (373+tx,limit(y,380+(.78*(tx-116)),405+.7*(tx-102)))
 tube('Arm',[(X(67),0,344,23),(X(111),0,382,22),(X(148),0,412,19),(X(165),4,430,16),(X(190),6,456,13),(X(196),6,464,10)],arm,'Skin',None,22,4)
 tube('Sleeve',[(X(44),0,340,26),(X(62),0,345,37),(X(92),0,370,32),(X(102),0,378,33),(X(105),0,381,33),(X(106),0,382,24)],'Upper'+q,'Paint',lambda x,f,y,*a:(X(limit(s*(x-373),60,89)),limit(y,340,378)),22,3)
 # Local hand coordinates: distal, radial (thumb side), palmar.
 D=Vector((.685*s,0,.729)).normalized()
 W=Vector((-.729*.54*s,.842,.685*.54)).normalized()
 C=Vector((-.729*.842*s,-.54,.685*.842)).normalized()
 def hand(d,w=0,c=0):return tuple(Vector((X(190),5,457))+D*d+W*w+C*c)
 h='Hand'+q
 bones[h]=(hand(0),hand(39),'Lower'+q)
 grid=[]
 for d,w,v,c in [(-10,10,9,0),(-4,13,12,0),(3,14,12,0),(11,18,12,1),(20,21,12,1),(29,21,10,0),(36,20,8,0),(40,16,6,0),(42,8,3,0),(43,.1,.1,0)]:
  grid.append([hand(d,w*sin(t*pi/10),c+v*cos(t*pi/10)+1.4*sin(t*pi/10)**2) for t in range(20)])
 make('Palm',grid,h,None,'Skin')
 ell('Thenar pad',hand(16,10,5),(10,10,11),h)
 for i,(w,length,radius) in enumerate([(15,32,5.55),(4.5,36,5.55),(-6,33,5.12),(-15.7,26,4.6)]):
  def finger(u):return hand(35-abs(w)*.16+u*length,w+w*.245*u,1+u*1.6+(6+i*1.1)*max(0,u-.28)**1.55)
  a='Digit'+str(i)+'.'+q;b='Tip'+str(i)+'.'+q
  bones[a]=(finger(0),finger(.51),h)
  bones[b]=(finger(.51),finger(1),a)
  grid=[]
  for u,m in [(-.12,.78),(.03,1),(.2,1.02),(.4,.91),(.52,.96),(.69,.86),(.82,.83),(.92,.73),(.98,.44),(1,.03)]:
   x=Vector(finger(u));grid.append([tuple(x+radius*m*(W*sin(j*pi/6)+C*cos(j*pi/6))) for j in range(12)])
  make('Digit',grid,[h,(finger(-.1)[2],finger(.22)[2],a),(finger(.38)[2],finger(.66)[2],b)],None,'Skin')
 thumb='Thumb'+q
 bones[thumb]=(hand(12,13,5),hand(40,29,18),h)
 tube('Thumb',[(*hand(d,w,c),r) for d,w,c,r in [(10,10,4,8),(17,18,8,8.7),(24,24,12,7),(33,28,16,6.6),(39,26,20,5.5),(42,25,21,.3)]],thumb,'Skin',None,12)
 leg=['Root',(505,567,'Leg'+q),(590,666,'Calf'+q),(747,790,'Foot'+q)]
 rings('Joggers',[(485,X(37),0,31,42),(512,X(39),0,40,52),(544,X(44),4,45,56),(571,X(49),4,46,57),(595,X(56),7,46,56),(617,X(62),9,46,58),(631,X(64),7,45,62),(645,X(64),7,41,57),(656,X(70),5,45,57),(675,X(75),0,50,59),(686,X(76),-2,51,60),(699,X(74),0,48,54),(707,X(75),1,42,48),(712,X(76),0,32,38),(720,X(77),0,31,37),(734,X(78),0,31,34),(739,X(79),0,29,32),(740,X(79),0,15,19)],leg,pants,N=26,deform=lambda x,f,y,a,i:(x+sin(5*a+i*.5)*2,f+cos(6*a+i*.5)*2,y+sin(a*2+i*.45)*3))
 ell('Ankle',(X(81),0,752),(22,24,41),leg)
 foot='Foot'+q
 def shoe(x,f,y,a,i,j):
  if y>=826:return (limit(880+f,842,984),limit(y,831,842))
  if cos(a)>.65:return (1323+limit(x-X(90),-26,26)*.74,limit(y,781,815))
  if cos(a)<-.65:return (1323+limit(x-X(90),-26,26)*.74,limit(y,781,815))
  return (limit(880+f*.79,845,939),limit(y,785,817))
 def toe(x,f,y,a,i):return (x+s*(f-37)*.208,f,y)
 for name,rows in [('Sole',[(814,44,74),(820,49,86),(827,49,89),(842,48,89),(847,45,86),(848,.1,.1)]),('Upper',[(759,9,13),(767,31,32),(776,37,42),(791,39,54),(804,42,70),(814,45,80),(824,46,82),(827,43,78)])]:
  rings(name,[(y,X(90),min(40,d*.43),w,d) for y,w,d in rows],foot,shoe if name=='Upper' else None,'Paint' if name=='Upper' else 'Rubber',N=28,deform=toe)
 ell('Toe cap',(X(107),100,816),(35,30,11),foot,'Rubber')
 rings('Tongue',[(759,X(87),25,17,6),(765,X(87),31,24,14),(780,X(91),46,26,17),(803,X(99),73,30,17),(812,X(104),82,26,13)],foot,None,'Red',N=20)
 for i in range(4):
  f=49+i*15;y=774+i*10
  tube('Laces',[(X(61+i*3),f-19,y+13,2),(X(73+i*3),f+4,y,2.4),(X(96+i*3),f+6,y-2,2.5),(X(110+i*3),f-19,y+12,2)],foot,'Lace',None,8)
# Merge surfaces without discarding material slots, UVs or weights.
bpy.ops.object.select_all(action='SELECT');bpy.context.view_layer.objects.active=sc.objects[0];bpy.ops.object.join();model=bpy.context.object;model.name='Ali'
rig=bpy.data.armatures.new('Ali skeleton');o=bpy.data.objects.new('Ali rig',rig);sc.collection.objects.link(o)
bpy.context.view_layer.objects.active=o;o.select_set(True);model.select_set(False);bpy.ops.object.mode_set(mode='EDIT')
for name,(a,b,parent) in bones.items():
 bone=rig.edit_bones.new(name);bone.head=xyz(a);bone.tail=xyz(b)
 if parent:bone.parent=rig.edit_bones[parent]
bpy.ops.object.mode_set(mode='OBJECT');model.parent=o;mod=model.modifiers.new('Skin','ARMATURE');mod.object=o;mod.use_deform_preserve_volume=False
for p in o.pose.bones:p.rotation_mode='QUATERNION'
from mathutils import Quaternion
X=(1,0,0);Y=(0,1,0);Z=(0,0,1)
def rot(axis,deg):return Quaternion(axis,math.radians(deg))
def rest(n):return o.data.bones[n].matrix_local.to_quaternion()
def vec(n):return xyz(bones[n][1])-xyz(bones[n][0])
def pose(n,world):
 p=o.pose.bones[n];u=rest(n)
 prev=worlds.get(bones[n][2],Quaternion())
 worlds[n]=world
 p.rotation_quaternion=u.inverted()@prev.inverted()@world@u
 if n in last and last[n].dot(p.rotation_quaternion)<0:p.rotation_quaternion.negate()
 last[n]=p.rotation_quaternion.copy()
 p.keyframe_insert('rotation_quaternion',frame=frame)
def track(keys,t):
 for i,pt in enumerate(keys[:-1]):
  if t<=keys[i+1][0]:
   a,b,c,d=keys[i-1 if i else -2],pt,keys[i+1],keys[(i+2) if i+2<len(keys) else 1]
   dt=c[0]-b[0];u=(t-b[0])/dt
   def tangent(prev,nex):return (nex[1]-prev[1])*dt/((nex[0]-prev[0])%1)
   return b[1]+(c[1]-b[1])*u*u*(3-2*u)+u*(1-u)*((1-u)*tangent(a,c)-u*tangent(b,d))
# Stance lasts 36% of a stride. Roll on the toe before lifting the heel clear.
last={};sc.render.fps=60
for frame in range(0,41):
 worlds={};f=(frame%40)/40;t=f*pi*2
 wave=cos(t-.67);lift=-cos(2*(t-.97))
 root=rot(Z,-5*wave)@rot(Y,2.4*sin(t))@rot(X,2)
 pose('Root',root)
 chest=rot(Z,10*cos(t-.32))@rot(X,12-1.8*lift)@rot(Y,-2.2*sin(t-.25))
 pose('Chest',chest);pose('Head',rot(Z,2*cos(t-.65))@rot(X,1.7+.85*sin(2*t))@rot(Y,-1.3*sin(t)))
 p=o.pose.bones['Root']
 shift=Vector((.018*wave,0,-.045+.032*lift))
 p.location=rest('Root').inverted()@shift;p.keyframe_insert('location',frame=frame)
 for s in [-1,1]:
  q=str(s);u=(f+(0 if s==1 else .5))%1
  hip=xyz(bones['Root'][0])+shift+root@(xyz(bones['Leg'+q][0])-xyz(bones['Root'][0]))
  pitch=track([(0,-5),(.065,0),(.195,0),(.28,13),(.36,37),(.5,68),(.62,57),(.76,19),(.89,-6),(1,-5)],u)
  foot=rot(Z,-s*3)@rot(X,pitch)@rot(Z,s*11)
  sole=[foot@(xyz((373+s*(90+.208*(v-37)),v,847))-xyz(bones['Foot'+q][0])) for v in [-47,123]]
  low=-min(pt.z for pt in sole)
  # Extra clearance for the rounded toe and outsole beyond the two pivot samples.
  low+=[.0005,.0005,.0012,.0015,.0019,.0015,.0012,.0012,.0011,.0002,.0002,.0008,.0029,.0055,.0079,.008,.006,.003,.001,.0005][frame%20]
  reach=track([(0,.192),(.15,.012),(.29,-.156),(.36,-.194),(.48,-.325),(.57,-.27),(.72,.02),(.87,.244),(.94,.249),(1,.192)],u)
  if u<=.36:reach=.192-1.2*u+(.246+sole[1].y if pitch>0 else -.094+sole[0].y)
  clearance=track([(0,0),(.36,0),(.44,.077),(.54,.158),(.64,.169),(.77,.125),(.89,.065),(.97,.016),(1,0)],u) if u>.36 else 0
  ankle=Vector((s*(.077+.039*sin(pi*u)**2),-reach,low+max(0,clearance)))
  v=ankle-hip;L=vec('Leg'+q).length;M=vec('Calf'+q).length
  axis=v.normalized();dist=min(v.length,L+M-.0002)
  pole=Vector((.13*s,-1,0));pole=(pole-axis*axis.dot(pole)).normalized()
  along=(L*L+dist*dist-M*M)/(2*dist)
  knee=hip+axis*along+pole*sqrt(max(0,L*L-along*along))
  pose('Leg'+q,vec('Leg'+q).rotation_difference(knee-hip))
  pose('Calf'+q,vec('Calf'+q).rotation_difference(ankle-knee))
  pose('Foot'+q,foot)
  swing=cos(2*pi*u+.25)
  upper=rot(X,16+47*swing)@rot(Y,s*35)
  lower=rot(Z,-s*(7-7*swing))@rot(X,-85+9*swing)@upper
  pose('Upper'+q,upper);pose('Lower'+q,lower)
  palm=lower@rot(Y,s*1)@rot((.685*s,0,-.729),-s*32)
  pose('Hand'+q,palm)
  for i in range(4):
   a='Digit'+str(i)+'.'+q;b='Tip'+str(i)+'.'+q
   hinge=Vector((-.729*.54*s,-.842,-.685*.54)).normalized()
   curl=rot(hinge,-s*(48+4*i+3*swing))
   pose(a,palm@curl);pose(b,palm@curl@rot(hinge,-s*(60+3*i)))
  pose('Thumb'+q,palm@rot(Y,s*9)@rot((.685*s,0,-.729),s*66))
o.animation_data.action.name='Run';sc.frame_start=0;sc.frame_end=39;sc.frame_set(0)
bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.gltf(filepath=os.path.abspath('Ali.glb'),export_format='GLB',export_image_format='AUTO',export_animation_mode='ACTIVE_ACTIONS')
rig.pose_position='POSE';rig.display_type='STICK';o.hide_render=True;sc.frame_set(5)
bpy.ops.wm.save_as_mainfile(filepath=os.path.abspath('Ali.blend'),compress=True)
