using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace Tehran {
public sealed class Cast {
    public readonly Transform Root;
    readonly Transform[] nodes;
    readonly int actor;
    SkinnedMeshRenderer portrait;
    Material facePaint;
    readonly List<(Transform bone,Quaternion rest,float weight,int side,int digit)> fingers=new List<(Transform,Quaternion,float,int,int)>();
    readonly Mesh[] players=new Mesh[Locker.Runners];
#if UNITY_EDITOR
    // Build bind-space geometry once in the editor. All meshes retain the original
    // weights, bone order and seven expressive shapes for the shared animator.
    public Mesh BakeRunner(int id){
        var mesh=UnityEngine.Object.Instantiate(players[0]);
        mesh.name=new[]{"Ali","Arash","Nima","Kian","Sam"}[id];
        var points=mesh.vertices;
        var masks=new List<Vector3>();mesh.GetUVs(1,masks);
        int n=points.Length;
        float width=id==1?-.10f:id==2?.115f:id==3?-.05f:.055f;
        float height=id==1?.075f:id==2?-.065f:id==3?.115f:-.03f;
        for(int j=0;j<n;j++){
            var p=points[j];
            float head=Mathf.InverseLerp(1.05f,1.18f,p.y);
            float jaw=Mathf.Clamp01(1-Mathf.Abs(p.y-1.21f)*8)*head;
            float chest=Mathf.Clamp01(1-Mathf.Abs(p.y-.91f)*4);
            float nose=Mathf.Clamp01(1-Vector2.Distance(new Vector2(p.x,p.y),new Vector2(0,1.30f))*19)*Mathf.Clamp01(-p.z*6);
            float curl=masks[j].x*(id==3?.028f*Mathf.Sin(p.x*34+p.z*6):id==2?-.038f:id==1?-.022f:.008f);
            points[j]+=new Vector3(p.x*(width*head+(id==4?.12f:-.035f)*jaw+width*chest*.65f),
                (p.y-1.26f)*head*height+curl,p.z*(width*chest+.45f*width*head)-nose*(id==2?.014f:id==3?.008f:-.004f));

            float crown=masks[j].x;
            float fringe=Mathf.Clamp01((-p.z-.06f)*5);
            float jacket=masks[j].y*Mathf.Clamp01((.25f-Mathf.Abs(p.x))*15);
            float leg=Mathf.Clamp01(1-Mathf.Abs(.46f-p.y)*4);
            var side=Mathf.Sign(p.x);
            if(id==1){ // Close-cut temples and a slim track suit
                points[j].x-=.16f*p.x*crown+.018f*side*leg;
                points[j].z-=p.z*.14f*leg;
            }else if(id==2){ // Fluffy side curls and a loose sweatshirt
                points[j].x+=.17f*p.x*crown;
                points[j].y+=.044f*crown*Mathf.Cos(21*p.x);
                points[j].z+=p.z*(.21f*jacket+.14f*leg);
            }else if(id==3){ // High asymmetric quiff above the headphones
                points[j].x+=.053f*crown*crown;
                points[j].y+=crown*(.045f+.064f*fringe+.16f*p.x);
                points[j].z+=.15f*jacket*p.z;
            }else{ // Swept-back spikes and broader jersey shoulders
                points[j].z+=.093f*crown*crown;
                points[j].y+=crown*(.025f+.036f*Mathf.Cos(36*p.x+12*p.z));
                points[j].x+=.105f*p.x*jacket;
            }
        }
        // Vary the cheek, temple and shoe silhouettes without shifting the planted soles.
        for(int j=0;j<n;j++){
            Vector3 p=points[j];
            float cheek=Mathf.Exp(-Mathf.Pow((p.y-1.265f)/.115f,2))*Mathf.Clamp01(-p.z*6);
            float brow=Mathf.Exp(-Mathf.Pow((p.y-1.41f)/.067f,2))*Mathf.Clamp01(-p.z*5);
            float shoe=Mathf.Clamp01((.21f-p.y)*9)*Mathf.Clamp01((p.y-.01f)*18);
            points[j].x+=p.x*(id==2?.13f:id==4?.045f:-.058f)*cheek;
            points[j].z-=brow*(id==3?.017f:id==1?.008f:.003f);
            points[j].z+=p.z*shoe*(id==4?.12f:id==2?.07f:-.035f);
        }
        mesh.vertices=points;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }
#endif
    public Texture PortraitAtlas=>facePaint.GetTexture("_MainTex");
    public void Trim(){
        for(int i=1;i<players.Length;i++)if(players[i]!=portrait.sharedMesh)players[i]=null;
    }
    public void Dress(Color shirt,int style,int runner){
        if(!players[runner])players[runner]=Resources.Load<Mesh>("Staged/Friend"+runner);
        if(!players[runner])throw new InvalidOperationException("Missing runner "+runner);
        if(portrait.sharedMesh!=players[runner])portrait.sharedMesh=players[runner];
        facePaint.SetColor("_Jersey",shirt);
        facePaint.SetFloat("_Style",style);
        familyIndex=runner;facePaint.SetFloat("_Identity",runner);
        facePaint.SetFloat("_Runner",runner==2?.4f:runner==3?.76f:runner==4?.24f:runner);
    }
    int familyIndex;
    public void FamilyLook(int id){
        familyIndex=id;
        facePaint.SetFloat("_Household",id);
        float build=id==1?-.06f:id==2?.09f:id==3?-.035f:id==4?.055f:0;
        // Scale only across the shoulders. Grounding and throw heights remain unchanged.
        Root.localScale=new Vector3(1+build,1,1+build*.52f);
    }
    public void Express(float time,float reaction,float motion,float release,float talk=0,float tension=0,bool tethered=false,Motion body=null){
        if(!portrait)return;
        if(actor>0){
            tension=Mathf.Max(.78f,tension);
            if(familyIndex>0)facePaint.SetFloat("_Scowl",.56f+.44f*Motion.Ease(.11f,.79f,reaction+.24f*talk));
        }
        float blink=CharacterMotion.Blink(time+familyIndex*.21f,actor);
        facePaint.SetFloat("_Lid",Mathf.SmoothStep(0,1,Mathf.InverseLerp(.58f,.95f,blink)));
        portrait.SetBlendShapeWeight(0,100*blink);
        portrait.SetBlendShapeWeight(1,100*Mathf.Clamp01(.14f+.11f*Mathf.Sin(time*2.7f)+reaction)*(1-blink));
        float character=familyIndex==1?.13f:familyIndex==2?-.18f:familyIndex==3?.08f:familyIndex==4?.17f:0;
        float smile=Mathf.Clamp01(.63f+character-.38f*reaction+.21f*Mathf.Sin(time*1.95f+actor)-.48f*tension+.12f*talk);
        portrait.SetBlendShapeWeight(2,actor==0?100*smile:0);
        float effort=body==null?0:body.Drive;
        float breath=effort*(.12f+.07f*Mathf.Sin(6.7f*time));
        float startled=body==null?(actor>0?.23f*reaction:.19f*reaction):.64f*body.Impact+.37f*body.Look+.16f*body.Lift;
        portrait.SetBlendShapeWeight(4,100*Mathf.Clamp01(talk+breath+startled));
        portrait.SetBlendShapeWeight(5,50+48*Mathf.Clamp(body==null?Mathf.Sin(motion-.75f):body.FollowShirt*1.6f,-1,1));
        float strain=actor==0?.18f*effort+.44f*startled:.13f*Mathf.Sin(time*4+actor);
        portrait.SetBlendShapeWeight(6,100*Mathf.Clamp01(tension+strain)*(1-blink));
        portrait.SetBlendShapeWeight(3,50+48*Mathf.Clamp(body==null?Mathf.Sin(motion*2+actor):body.FollowHair*1.8f,-1,1));
        foreach(var f in fingers){
            // The keyed fist is the closed limit. Stagger extension along the knuckles.
            float lag=f.digit*.17f;
            float wave=.5f+.5f*f.side*Mathf.Cos(motion-lag);
            float loosen=Mathf.Clamp01(.52f+.48f*Mathf.Sin(motion*2-lag+f.side*.73f));
            float extension=release*(1-.095f*f.digit)+(.09f+.18f*wave)*(1-tension);
            extension+=effort*(.18f-.031f*f.digit+.084f*loosen);
            extension+=.15f*startled*(1-tension);
            // Keep the thumb opposed and open the index before the little finger.
            extension=Mathf.SmoothStep(0,1,Mathf.Clamp01(extension));
            if(tethered&&f.side==1)extension=.045f;
            f.bone.localRotation=Quaternion.Slerp(f.bone.localRotation,f.rest,Mathf.Clamp01(extension*f.weight));
        }
    }
    void Sculpt(Mesh mesh){
        var points=mesh.vertices;var normal=mesh.normals;var uv=mesh.uv;
        int n=points.Length;
        var lids=new Vector3[n];var brows=new Vector3[n];var grin=new Vector3[n];
        var mouth=new Vector3[n];var hem=new Vector3[n];var squint=new Vector3[n];
        var flow=new Vector3[n];var masks=new List<Vector3>(n);
        for(int i=0;i<n;i++){
            Vector3 p=points[i];
            var d=CharacterMotion.At(actor,uv[i].x,1-uv[i].y,p.x,p.y,p.z);
            lids[i]=Vector3.up*d.Lid;
            float inner=Mathf.Clamp01(1-Mathf.Abs(p.x)*6);
            brows[i]=Vector3.up*d.Brow*(actor==0?1+.24f*Mathf.Sign(p.x):.65f-.99f*inner);
            grin[i]=new Vector3(Mathf.Sign(p.x)*.36f,1,0)*d.Smile;
            float px=uv[i].x*(actor==0?1774:1536);
            float py=(1-uv[i].y)*(actor==0?887:1024);
            var shape=CharacterMotion.Features(actor,px,py,p.x,p.y,p.z);
            mouth[i]=new Vector3(shape.Corner,-shape.Jaw,-shape.Jaw*.24f);
            squint[i]=Vector3.up*shape.Squint;
            // Preserve the painted UVs and seam positions while adding cheek and lip volume.
            points[i]+=normal[i]*(shape.Volume*(actor==0?1.14f:1.21f)+.13f*Mathf.Abs(shape.Corner));
            hem[i]=normal[i]*shape.Ripple;
            points[i]-=.5f*hem[i];
            masks.Add(new Vector3(d.Hair,d.Cloth,d.Lash));
            points[i]+=normal[i]*d.Fold;
            flow[i]=new Vector3(.003f,.009f,.006f)*d.Hair+normal[i]*(.003f*d.Cloth*Mathf.Sin(p.y*31+p.x*19));
            points[i]-=flow[i]*.5f;
        }
        mesh.vertices=points;mesh.SetUVs(1,masks);
        mesh.AddBlendShapeFrame("Blink",100,lids,null,null);
        mesh.AddBlendShapeFrame("Brow",100,brows,null,null);
        mesh.AddBlendShapeFrame("Smile",100,grin,null,null);
        mesh.AddBlendShapeFrame("FollowThrough",100,flow,null,null);
        mesh.AddBlendShapeFrame("Jaw",100,mouth,null,null);
        mesh.AddBlendShapeFrame("Cloth",100,hem,null,null);
        mesh.AddBlendShapeFrame("Squint",100,squint,null,null);
        mesh.RecalculateBounds();
    }
    readonly List<Curve> curves=new List<Curve>();
    readonly Dictionary<string,Transform> joints=new Dictionary<string,Transform>();
    public Transform this[string key]=>joints[key];
    struct Curve {public bool step; public Transform bone; public string path; public float[] times,values;}
    static Vector3 Position(float[] v,int n)=>new Vector3(v[n],v[n+1],-v[n+2]);
    static Quaternion Rotation(float[] v,int n)=>new Quaternion(-v[n],-v[n+1],v[n+2],v[n+3]);
    static Matrix4x4 Matrix(float[] a,int n){
        var m=new Matrix4x4();
        for(int i=0;i<16;i++)m[i]=a[n+i]*((i/4==2)^(i%4==2)?-1:1);
        return m;
    }
    public static Material Paint(Color color,Texture map=null){
        var m=new Material(Resources.Load<Shader>("Street"));
        m.SetColor("_Tint",color);if(map)m.SetTexture("_MainTex",map);
        return m;
    }
    // Keep the original non-power-of-two UV layout and bypass platform texture overrides.
    public static Texture2D LoadAliPaint(){
        var png=Resources.Load<TextAsset>("Staged/AliAtlas");
        if(!png)throw new FormatException("Missing AliAtlas.bytes");
        var map=new Texture2D(2,2,TextureFormat.RGBA32,true,false);
        if(!map.LoadImage(png.bytes,true)||map.width!=1774||map.height!=887)
            throw new FormatException("Ali atlas decode failed");
        if(Application.isPlaying)Resources.UnloadAsset(png);
        map.name="Ali portrait and clothing";
        map.wrapMode=TextureWrapMode.Clamp;
        map.filterMode=FilterMode.Trilinear;
        return map;
    }
    public Cast(string key,Transform parent){
        actor=key=="Ali"?0:key=="Mum"?1:key=="Dad"?2:-1;
        Root=new GameObject(key).transform;Root.SetParent(parent,false);
        var source=Resources.Load<TextAsset>("Staged/"+key);
        var bytes=source.bytes;
        if(Application.isPlaying)Resources.UnloadAsset(source);
        var data=new Glb(bytes);
        var d=data.Doc;
        Texture2D texture=null;
        if(key=="Ali")texture=LoadAliPaint();
        else if(d["images"]!=null){
            texture=new Texture2D(2,2,TextureFormat.RGBA32,true);
            if(!texture.LoadImage(data.Picture(),true))throw new FormatException(key+" image");
        }
        var materials=new List<Material>();
        foreach(var m in d["materials"]){
            var p=m["pbrMetallicRoughness"];
            var c=p["baseColorFactor"]?.ToObject<float[]>();
            materials.Add(Paint(c==null?Color.white:new Color(c[0],c[1],c[2],c[3]).gamma,
                (key=="Ali"&&(string)m["name"]=="Paint")||p["baseColorTexture"]!=null?texture:null));
        }
        if(key=="Tehran")foreach(var mat in materials)mat.SetFloat("_Street",1);
        if(key=="coin")foreach(var mat in materials){mat.SetFloat("_Metal",1);mat.SetFloat("_Jewel",1);}
        nodes=new Transform[((JArray)d["nodes"]).Count];
        for(int i=0;i<nodes.Length;i++){
            var n=d["nodes"][i];
            var t=nodes[i]=new GameObject((string)n["name"]??"Piece").transform;
            t.SetParent(Root,false);joints[t.name]=t;
            if(n["matrix"]!=null){
                var matrix=Matrix(n["matrix"].ToObject<float[]>(),0);
                t.localPosition=matrix.GetColumn(3);t.localRotation=matrix.rotation;t.localScale=matrix.lossyScale;
            }else{
                if(n["translation"]!=null)t.localPosition=Position(n["translation"].ToObject<float[]>(),0);
                if(n["rotation"]!=null)t.localRotation=Rotation(n["rotation"].ToObject<float[]>(),0);
                if(n["scale"]!=null)t.localScale=Vector3.Scale(Position(n["scale"].ToObject<float[]>(),0),new Vector3(1,1,-1));
            }
        }
        for(int i=0;i<nodes.Length;i++){
            var n=d["nodes"][i];
            string label=nodes[i].name;
            if(actor==0&&(label.StartsWith("Digit")||label.StartsWith("Tip")||label.StartsWith("Thumb"))){
                float weight=label.StartsWith("Tip")?.83f:label.StartsWith("Thumb")?.36f:.72f;
                int digit=label.StartsWith("Thumb")?0:label[label.IndexOf('.')-1]-'0';
                fingers.Add((nodes[i],nodes[i].localRotation,weight,label.EndsWith("-1")?-1:1,digit));
            }
            if(n["children"]!=null)foreach(var j in n["children"])nodes[(int)j].SetParent(nodes[i],false);
        }
        var meshes=new Dictionary<int,List<Mesh>>();
        for(int i=0;i<nodes.Length;i++){
            var n=d["nodes"][i];
            if(n["mesh"]==null)continue;
            int id=(int)n["mesh"];
            var parts=d["meshes"][id]["primitives"];
            bool fresh=!meshes.ContainsKey(id);
            if(fresh)meshes[id]=new List<Mesh>();
            int part=0;
            foreach(var p in parts){
                var go=new GameObject("Surface");go.transform.SetParent(nodes[i],false);
                if(fresh)meshes[id].Add(Build(data,p));
                Mesh mesh=meshes[id][part++];
                Renderer renderer;
                if(n["skin"]!=null){
                    var skin=d["skins"][(int)n["skin"]];
                    var bones=Array.ConvertAll(skin["joints"].ToObject<int[]>(),j=>nodes[j]);
                    var binds=data.Read(skin["inverseBindMatrices"]);
                    var poses=new Matrix4x4[bones.Length];
                    for(int j=0;j<bones.Length;j++)poses[j]=Matrix(binds,j*16);
                    mesh.bindposes=poses;
                    var r=go.AddComponent<SkinnedMeshRenderer>();
                    if(actor>=0&&(string)d["materials"][(int)p["material"]]["name"]=="Paint"){
                        Sculpt(mesh);portrait=r;if(actor==0)players[0]=mesh;
                        facePaint=materials[(int)p["material"]];
                        facePaint.SetFloat("_Character",1);facePaint.SetFloat("_Parent",actor);
                    }
                    r.bones=bones;r.sharedMesh=mesh;r.rootBone=bones[0];r.localBounds=new Bounds(Vector3.zero,Vector3.one*5);
                    renderer=r;
                }else{
                    go.AddComponent<MeshFilter>().sharedMesh=mesh;
                    renderer=go.AddComponent<MeshRenderer>();
                }
                renderer.sharedMaterial=materials[(int)p["material"]];
            }
        }
        if(d["animations"]==null)return;
        var anim=d["animations"][0];
        foreach(var channel in anim["channels"]){
            var sampler=anim["samplers"][(int)channel["sampler"]];
            var target=channel["target"];
            curves.Add(new Curve{step=(string)sampler["interpolation"]=="STEP",bone=nodes[(int)target["node"]],path=(string)target["path"],
                times=data.Read(sampler["input"]),values=data.Read(sampler["output"])});
        }
    }
    static Mesh Build(Glb data,JToken part){
        var a=part["attributes"];
        float[] Attr(string k)=>a[k]==null?null:data.Read(a[k]);
        var points=Attr("POSITION");var normal=Attr("NORMAL");var uv=Attr("TEXCOORD_0");
        var rgb=Attr("COLOR_0");var indices=Attr("JOINTS_0");var weights=Attr("WEIGHTS_0");
        int count=points.Length/3;
        var v=new Vector3[count];var ns=new Vector3[count];var colors=new Color[count];var uvs=new Vector2[count];
        var bones=weights==null?null:new BoneWeight[count];
        for(int i=0;i<count;i++){
            int k=4*i,j=i*3;
            v[i]=Position(points,j);ns[i]=Position(normal,j);
            colors[i]=rgb==null?Color.white:new Color(rgb[j],rgb[j+1],rgb[j+2]);
            if(uv!=null)uvs[i]=new Vector2(uv[i*2],1-uv[i*2+1]);
            if(bones!=null)bones[i]=new BoneWeight{
                boneIndex0=(int)indices[k],boneIndex1=(int)indices[k+1],boneIndex2=(int)indices[k+2],boneIndex3=(int)indices[k+3],
                weight0=weights[k],weight1=weights[k+1],weight2=weights[k+2],weight3=weights[k+3]};
        }
        var tris=Array.ConvertAll(data.Read(part["indices"]),f=>(int)f);
        for(int i=0;i<tris.Length;i+=3){int x=tris[i];tris[i]=tris[i+1];tris[i+1]=x;}
        var mesh=new Mesh{indexFormat=count>65534?IndexFormat.UInt32:IndexFormat.UInt16,
            vertices=v,normals=ns,colors=colors,uv=uvs,triangles=tris};
        if(bones!=null)mesh.boneWeights=bones;
        mesh.RecalculateBounds();return mesh;
    }
    public void Sample(float t){
        foreach(var c in curves){
            int b=Array.BinarySearch(c.times,t);
            b=Mathf.Clamp(b<0?~b:b,1,c.times.Length-1);
            int a=b-1;
            float f=c.step&&t<c.times[b]?0:Mathf.InverseLerp(c.times[a],c.times[b],t);
            if(c.path=="rotation")c.bone.localRotation=Quaternion.Slerp(Rotation(c.values,a*4),Rotation(c.values,b*4),f);
            else if(c.path=="scale")c.bone.localScale=Vector3.Scale(Vector3.Lerp(Position(c.values,a*3),Position(c.values,b*3),f),new Vector3(1,1,-1));
            else if(c.path=="translation")c.bone.localPosition=Vector3.Lerp(Position(c.values,a*3),Position(c.values,b*3),f);
        }
    }
}
}
