using UnityEngine;
using System.Collections.Generic;

namespace Tehran {
public sealed partial class ChaseGame {
    // All translucent contact patches, particles and highlights share one dynamic mesh.
    readonly List<Vector3> fxVertices=new List<Vector3>(1024),fxUV=new List<Vector3>(1024);
    readonly List<Color> fxColors=new List<Color>(1024);
    readonly List<int> fxIndices=new List<int>(1536);
    Mesh fxMesh;
    Vector3 right,up;
    float dustAt=-1;
    Vector3 landingSpot;
    static readonly Color sparkGold=new Color(1.8f,.96f,.32f),shadow=new Color(.054f,.027f,.035f);

    void PrepareEffects(){
        fxMesh=new Mesh{name="Chase light and dust"};
        fxMesh.MarkDynamic();
        var layer=ShowMesh(transform,fxMesh,Vector3.zero,new Material(Resources.Load<Shader>("ChaseFX")));
        var renderer=layer.GetComponent<Renderer>();
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows=false;
    }
    void Stamp(Vector3 center,Vector3 a,Vector3 b,Color tint,float opacity,int shape=0){
        if(opacity<.008f)return;
        int n=fxVertices.Count;
        tint.a=Mathf.Clamp01(opacity);
        fxVertices.Add(center-a-b);fxVertices.Add(center-a+b);
        fxVertices.Add(center+a+b);fxVertices.Add(center+a-b);
        fxUV.Add(V(-1,-1,shape));fxUV.Add(V(-1,1,shape));
        fxUV.Add(V(1,1,shape));fxUV.Add(V(1,-1,shape));
        for(int i=0;i<4;i++)fxColors.Add(tint);
        fxIndices.Add(n);fxIndices.Add(n+1);fxIndices.Add(n+2);
        fxIndices.Add(n);fxIndices.Add(n+2);fxIndices.Add(n+3);
    }
    void Shine(Vector3 pos,Color c,float radius,float opacity,int shape=0){
        Stamp(pos,right*radius,up*radius,c,opacity,shape);
    }
    void ContactPatch(Vector3 pos,float width,float depth,float alpha){
        float rise=Course.Floor(run.Distance+pos.z+depth)-Course.Floor(run.Distance+pos.z-depth);
        Stamp(pos+Vector3.up*.034f,Vector3.right*width,V(0,rise*.5f,depth),shadow,alpha);
    }
    void VehicleLight(Vector3 p,float radius,float strength){
        Shine(p,sparkGold,radius,strength);
        Shine(p,Color.white,radius*.48f,strength,1);
    }
    void ObstacleEffects(Kind kind,Transform obj,float t){
        Vector3 p=obj.position;
        if(p.z>26||Course.Overhead(kind))return;
        bool car=kind==Kind.Paykan||kind==Kind.Pride;
        bool ride=kind==Kind.Motorcycle||kind==Kind.Bike;
        float width=car?.91f:ride?.38f:kind==Kind.Pot?.42f:.68f;
        ContactPatch(p,width,.25f+Course.Depth(kind)*1.32f,.64f);
        if(car){
            float length=kind==Kind.Paykan?1.46f:1.32f;
            for(int s=-1;s<=1;s+=2){
                float pulse=Mathf.Pow(Mathf.Max(0,Mathf.Cos(t*4+s)),8);
                VehicleLight(p+V(s*.357f,.507f,-length-.1f),.21f,.31f+.46f*pulse);
            }
        }else if(ride){
            VehicleLight(obj.TransformPoint(V(0,.686f,-.65f)),kind==Kind.Motorcycle?.32f:.16f,.78f);
        }else if(kind==Kind.Barrier||kind==Kind.Drums){
            for(int s=-1;s<=1;s+=2)
                VehicleLight(p+V(s*.392f,.84f,-.084f),.26f,.18f+.71f*Mathf.Pow(Mathf.Cos(t*5),4));
        }
    }
    void TokenEffects(float t){
        for(int i=0;i<pickups.Length;i++){
            var power=(Power)i;
            Color c=tints[i].linear;
            var token=pickups[i];
            if(token.gameObject.activeSelf){
                Vector3 p=token.position;
                float floor=Course.Floor(run.Distance+p.z);
                ContactPatch(V(p.x,floor,p.z),.43f,.36f,.42f);
                Shine(p,c,.76f,.45f);
                float r=.45f+.04f*Mathf.Cos(5*t);
                Stamp(V(p.x,floor+.045f,p.z),Vector3.right*r,Vector3.forward*r,c,.78f,2);
                for(int j=0;j<4;j++){
                    float a=3*t+1.57f*j;
                    Shine(p+V(r*Mathf.Cos(a),r*Mathf.Sin(a),-.13f),Color.white,.092f,.76f,1);
                }
            }
            if(!run.Active(power))continue;
            var center=ali.Root.position;
            if(power==Power.Skates){
                foreach(var blade in blades)Shine(blade.position,c,.24f,.75f);
                continue;
            }
            var fx=effects[i];
            if(!fx.gameObject.activeSelf)continue;
            Vector3 point=fx.position;
            switch(power){
                case Power.Magnet:
                    for(int j=0;j<3;j++){
                        float f=Mathf.Repeat(t*1.35f+j/3f,1);
                        Shine(point,c,1.3f-f,.58f*f,2);
                    }
                    break;
                case Power.Balloon:
                    ContactPatch(V(center.x,run.Ground,0),.8f,.72f,.28f);
                    for(int j=0;j<6;j++){
                        float u=Mathf.Repeat(t+j*.167f,1);
                        Shine(center+V(.34f*Mathf.Sin(j*8),-u*1.25f,-u),sparkGold,.061f,u*(1-u)*3,1);
                    }
                    break;
                case Power.Cushion:
                    Shine(center+Vector3.up*.87f,c,.96f+.03f*Mathf.Sin(7*t),.28f,2);
                    break;
                case Power.Football:
                    if(run.Target!=null)Stamp(point,Vector3.right*.13f,Vector3.forward*.73f,c,.6f);
                    break;
                case Power.Star:
                case Power.Slipper:
                    Shine(point,sparkGold,.62f,.35f);
                    for(int j=0;j<5;j++){
                        float a=t*4+j*1.257f;
                        Shine(point+V(.31f*Mathf.Cos(a),.31f*Mathf.Sin(a),-.09f),sparkGold,.09f,.92f,1);
                    }
                    break;
            }
        }
    }
    void Drift(float time){
        float roses=ready?0:Journey.RoseWind(run.Distance);
        int count=preset==0?6:preset==1?17:28;
        for(int i=0;i<count;i++){
            float phase=i*2.39996f;
            float age=Mathf.Repeat(phase+time*(.17f+.027f*(i%4)),1);
            float z=ready?1+2*Mathf.Sin(phase):Mathf.Repeat(i*7.37f-(float)(run.Distance%32),32)-3;
            float x=(i%2==0?1:-1)*(2.06f+.54f*Mathf.Sin(time+phase));
            x+=roses*1.58f*Mathf.Sin(phase+time*1.9f);
            float y=4.85f*(1-age)+.12f*Mathf.Sin(phase+time*3);
            float a=phase+time*2.4f;
            var axis=right*Mathf.Cos(a)+up*Mathf.Sin(a);
            var cross=up*Mathf.Cos(a)-right*Mathf.Sin(a);
            Stamp(V(x,y,z),axis*.057f,cross*(.032f*Mathf.Cos(2*a)),
                roses>.12f?new Color(1,.17f,.36f):i%4==0?new Color(.84f,.064f,.034f):new Color(.59f,.69f,.071f),
                Mathf.Clamp01(8*Mathf.Min(age,1-age))*Mathf.Clamp01((z+3)*.65f),3);
        }
    }
    void FinishEffects(float t){
        right=view.transform.right;up=view.transform.up;
        fxVertices.Clear();fxIndices.Clear();fxUV.Clear();fxColors.Clear();
        Drift(t);
        float rain=ready?0:Journey.Rain(run.Distance);
        if(rain>.01f){
            // Short oblique streaks leave the centre clear. The same rain feeds the paving shader.
            int count=(preset==0?34:preset==1?85:148)*(4-budget.Steps)/4;
            for(int j=0;j<count;j++){
                float age=Mathf.Repeat(j*.381966f+t*(1.12f+.09f*(j%5)),1);
                float x=Mathf.Repeat(j*1.7183f,7)-3.5f+.28f*age;
                float z=Mathf.Repeat(j*7.143f-(float)(run.Distance%64),16)-1;
                float y=run.Ground+6*(1-age);
                Stamp(V(x,y,z),right*.009f,V(-.016f,.141f,0),new Color(.75f,.89f,1),rain*.55f);
                if(age>.85f)Stamp(V(x,run.Ground+.024f,z),Vector3.right*.13f,Vector3.forward*.13f,
                    Color.white,rain*2*(age-.85f),2);
            }
        }
        if(!ready&&run.Alive){
            foreach(var m in run.Items){
                if(!m.Locked||m.Done)continue;
                float eta=(float)(m.At-run.Distance)/run.Speed;
                if(eta<0||eta>Run.LockLead)continue;
                Color mark=m.Parent==0?new Color(1,.24f,.06f):new Color(.14f,.79f,1);
                // Advance a pair of converging chevrons down each committed lane.
                for(int lane=-1;lane<=1;lane++){
                    if(!m.Dangerous(lane))continue;
                    float z=.29f+eta*3.2f;
                    Color laneInk=lane*Run.Width==m.Aim?mark:m.Parent==0?new Color(.14f,.79f,1):new Color(1,.24f,.06f);
                    for(int side=-1;side<=1;side+=2)
                        Stamp(V(lane*Run.Width+side*.16f,run.Ground+.058f,z),V(.16f*side,0,.14f),V(.035f,0,-.045f*side),laneInk,.93f);
                }
                Stamp(V(m.Aim,run.Ground+.045f,.06f),Vector3.right*Run.ThrowRadius,Vector3.forward*.6f,
                    mark,.58f+.29f*Mathf.Sin(eta*24),2);
                if(m.Paired)Stamp(V(m.OtherAim,run.Ground+.045f,.06f),Vector3.right*Run.ThrowRadius,Vector3.forward*.6f,
                    m.Parent==0?new Color(.14f,.79f,1):new Color(1,.24f,.06f),.78f,2);
            }
            if(preset>0){
                float wet=rain;
                for(int j=0;j<20;j++){
                    float a=2.4f*j;
                    float z=Mathf.Repeat(j*1.77f-(float)(run.Distance%32),32);
                    float x=(j%2==0?1:-1)*(2.18f+.36f*Mathf.Sin(a+t*.71f));
                    float y=Course.Floor(run.Distance+z)+.76f+.74f*Mathf.Sin(t*.53f+a);
                    Shine(V(x,y,z),sparkGold,.027f,.44f*(1-wet)*Ease(z,0,3)*(1-Ease(z,15,26)));
                }
            }
            foreach(var pair in models)
                for(int i=0;i<used[(int)pair.Key];i++)ObstacleEffects(pair.Key,pair.Value[i],t);
            for(int i=0;i<visibleCoins;i++){
                Vector3 p=coinPool[i].position;
                if(p.z>21)continue;
                float glint=Mathf.Max(0,Mathf.Cos(6*t+i*.83f));
                Shine(p,sparkGold,.32f,.29f);
                Shine(p+V(-.086f,.11f,-.104f),Color.white,.126f,glint*glint*glint,1);
            }
            TokenEffects(t);
            float u=(t-dustAt)/.32f;
            if(u>=0&&u<1)for(int j=0;j<8;j++){
                float a=j*2.4f;
                Shine(landingSpot+V((.15f+.4f*u)*Mathf.Sin(a),.07f+.21f*u,-u*run.Speed*.32f+.21f*Mathf.Cos(a)),
                    new Color(.86f,.62f,.39f),.1f+.16f*u,.46f*(1-u));
            }
            float boost=Mathf.Clamp01((run.Speed-10)/5);
            if(preset>0&&boost>0)for(int j=0;j<14;j++){
                float f=Mathf.Repeat(t*2.2f+j*.38f,1);
                Stamp(V(j%2==0?-1.98f:1.98f,run.Ground+.25f+j*.17f,6-9*f),
                    Vector3.up*.014f,Vector3.forward*(.45f+boost),sand,.28f*boost*Mathf.Sin(f*Mathf.PI));
            }
            // Keep overlapping pickups alive without allocating particle objects.
            for(int j=0;j<coinTimes.Length;j++){
                float f=(t-coinTimes[j])/.35f;
                if(f<0||f>=1)continue;
                int count=preset==0?5:8+run.Multiplier;
                for(int k=0;k<count;k++){
                    float a=6.283185f*k/count+j+.8f*f;
                    float radius=(.52f+.08f*run.Multiplier)*f*(2-f);
                    var point=coinOrigins[j]+V(Mathf.Sin(a)*radius,f*(1-.5f*f)+Mathf.Cos(a)*radius,-.26f*f);
                    Shine(point,k%3==0?Color.white:sparkGold,.126f*(1-f),1-f,1);
                }
            }
            float age=(t-sparkle)/.36f;
            if(age>=0&&age<1){
                var center=Vector3.Lerp(burst,ali.Root.position+Vector3.up,age);
                for(int j=0;j<8;j++){
                    float a=j*.785398f+.85f*age;
                    var spoke=right*Mathf.Sin(a)+up*Mathf.Cos(a);
                    Stamp(center+spoke*(.19f+.79f*age),spoke*.15f,Vector3.Cross(view.transform.forward,spoke)*.05f,
                        j%2==0?sparkGold:prizeHue,.95f*(1-age),3);
                }
            }
            if(age>=0&&age<1)for(int i=0;i<12;i++){
                float a=i*2.4f;
                var pos=burst+V(Mathf.Sin(a)*age*.72f,age*(.57f+Mathf.Cos(a)*.78f)-.36f*age*age,-.42f*age);
                Shine(pos,sparkGold,.121f*(1-age),1-age,1);
            }
        }
        fxMesh.Clear();
        fxMesh.SetVertices(fxVertices);fxMesh.SetColors(fxColors);fxMesh.SetUVs(0,fxUV);
        fxMesh.SetTriangles(fxIndices,0);
    }
}
}
