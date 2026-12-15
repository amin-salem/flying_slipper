using UnityEngine;
using static Tehran.StreetMesh;

namespace Tehran {
public sealed partial class ChaseGame {
    readonly Transform[] districts=new Transform[7],traffic=new Transform[5];
    readonly Transform[][] wheels=new Transform[5][];
    static readonly Color clay=Paint(0xba6746).linear,cedar=Paint(0x743c27).linear,
        leafGreen=Paint(0x31744c).linear,pistachio=Paint(0x86b942).linear;
    static void Lantern(StreetMesh m,float x,float y,float z){
        m.Box(brass,V(x,y+.24f,z),V(.42f,.18f,.42f),0,0,.32f);
        m.Box(new Color(2.4f,1.35f,.34f),V(x,y,z),V(.29f,.36f,.29f),0,0,.86f);
        for(int s=-1;s<=1;s+=2)for(int t=-1;t<=1;t+=2)
            m.Rod(iron,V(x+s*.15f,y-.19f,z+t*.15f),V(x+s*.12f,y+.18f,z+t*.12f),.024f);
        m.Box(iron,V(x,y-.22f,z),V(.16f,.12f,.16f),0,0,2.4f);
    }
    // Eight-metre bays share their meshes across the whole district.
    static void Arcade(StreetMesh m,int variant){
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<2;j++){
                float z=.25f+4*j;
                m.Box(clay,V(s*2.85f,2.3f,z),V(.64f,4.6f,.51f));
                for(int k=0;k<12;k++){
                    float a=k*Mathf.PI/24,b=(k+1)*Mathf.PI/24;
                    Vector3 Rib(float angle,float r)=>V(s*r*Mathf.Cos(angle),4.6f+r*Mathf.Sin(angle),z);
                    m.Rod(k%2==0?lapis:enamel,Rib(a,2.76f),Rib(b,2.76f),.32f);
                    m.Rod(sand,Rib(a,2.56f),Rib(b,2.56f),.075f);
                    m.Rod(brass,Rib(a,2.54f),Rib(b,2.54f),.032f);
                    m.Box((k+j)%2==0?clay:Paint(0xd38f61).linear,Rib((a+b)*.5f,3.01f)+V(0,0,1.75f),
                        V(.2f,.415f,4),0,s*(k+.5f)*7.5f);
                }
                for(int k=0;k<8;k++)
                    m.Box(k%2==0?enamel:brass,V(s*2.52f,.47f+k*.52f,z),V(.04f,.28f,.28f),45);
                m.Box(cedar,V(s*3.59f,2.4f,z+1.75f),V(.16f,4.8f,4));
                m.Box(cedar,V(s*2.99f,.42f,z+1.9f),V(1.04f,.84f,3.24f));
                m.Box(brass,V(s*2.99f,.84f,z+1.9f),V(1.09f,.056f,3.29f));
                m.Rod(brass,V(s*3.27f,3.96f,z+.21f),V(s*3.27f,3.96f,z+3.38f),.055f);
                for(int k=0;k<11;k++){
                    var stripe=(k%2==0?sand:(s>0?enamel:cherry.linear));
                    m.Box(stripe,V(s*2.99f,4.14f,z+.31f+k*.29f),V(1.11f,.05f,.29f),0,s*17);
                    m.Box(stripe,V(s*2.47f,3.91f,z+.31f+k*.29f),V(.05f,.19f,.29f));
                }
                for(int k=0;k<5;k++){
                    float p=z+.64f+k*.63f;
                    var dye=(k+variant+j)%3==0?lapis:(k+j)%2==0?enamel:Paint(0xa32c32).linear;
                    m.Box(dye,V(s*3.42f,2.53f,p),V(.08f,2.6f,.6f));
                    for(int t=-2;t<=2;t++)
                        m.Box(t%2==0?sand:brass,V(s*3.36f,2.53f+t*.47f,p),V(.032f,.275f,.275f),45);
                    m.Orb(tan.linear,V(2.86f*s,.91f,p),V(.56f,.29f,.55f));
                    var spice=k%3==0?amber.linear:k%3==1?cherry.linear:pistachio;
                    m.Orb(spice,V(2.86f*s,1.04f,p),V(.42f,.23f,.43f));
                    m.Rod(brass,V(2.84f*s,1.14f,p),V(2.78f*s,1.29f,p+.11f),.024f);
                }
            }
            m.Rod(iron,V(s*1.78f,6.94f,2),V(s*1.78f,5.51f,2),.034f);
            Lantern(m,s*1.78f,5.19f,2);
        }
    }
    static void Orchard(StreetMesh m,int variant){
        for(int s=-1;s<=1;s+=2){
            m.Box(leafGreen,V(s*7,.01f,4),V(10,.12f,8));
            m.Box(sand,V(s*2.78f,.15f,4),V(1.46f,.28f,8));
            for(int edge=-1;edge<=1;edge+=2)
                m.Box(enamel,V(s*2.78f+edge*.65f,.31f,4),V(.11f,.15f,8));
            for(int k=0;k<4;k++){
                float x=s*(4.6f+k%2*2.6f),z=1+2*k;
                m.Box(cedar,V(x,1.12f,z),V(.26f,2.24f,.27f));
                for(int f=0;f<6;f++){
                    float a=2.4f*f+variant;
                    var tip=V(x+.87f*Mathf.Cos(a),2.51f+.19f*f,z+.74f*Mathf.Sin(a));
                    m.Rod(cedar,V(x,1.55f,z),tip,.087f);
                    for(int petal=0;petal<7;petal++)m.Leaf(petal%2==0?leafGreen:pistachio,tip,petal%2==0?1:-1,2.8f,a+petal);
                    m.Orb(amber.linear,tip,V(.18f,.18f,.18f));
                }
                for(int j=0;j<3;j++)
                    m.Orb(j==2?pistachio:leafGreen*(.78f+j*.14f),V(x,2.37f+j*1.14f+variant*.44f,z),V(2.2f-j*.52f,3.62f,2.13f-j*.45f));
            }
            for(int k=0;k<24;k++){
                float z=.16f+k*.33f;
                m.Leaf(pistachio,V(s*3.8f,.42f,z),-s,2.4f);
                m.Orb(k%3==0?sand:Paint(0xf43259).linear,V(s*3.78f,.49f+.1f*Mathf.Sin(k),z),V(.23f,.23f,.26f));
            }
            m.Rod(iron,V(s*2.1f,0,1),V(s*2.1f,2.45f,1),.072f);
            Lantern(m,s*2.1f,2.67f,1);
            for(int j=0;j<4;j++){
                float z=2+j*1.5f;
                for(int i=0;i<8;i++){
                    Vector3 Jet(float t)=>V(s*(2.27f+t),.32f+2.7f*t*(1-t),z);
                    m.Rod(new Color(.49f,1.24f,1.4f),Jet(i/8f),Jet((i+1)/8f),.027f);
                }
            }
        }
    }
    static void Boulevard(StreetMesh m,int variant){
        for(int s=-1;s<=1;s+=2){
            m.Box(Paint(0x434456).linear,V(s*4.4f,.02f,4),V(4.85f,.1f,8));
            for(int j=0;j<4;j++){
                m.Box(j%2==0?enamel:sand,V(2.07f*s,.15f,1+j*2),V(.23f,.31f,2));
                m.Box(sand,V(4.36f*s,.081f,1+j*2),V(.078f,.015f,1));
            }
            Balcony(m,s,2.39f,2.15f+variant*3,variant);
            Balcony(m,s,6.39f,5.45f-variant*3,variant+1);
            for(int k=0;k<16;k++){
                float p=.25f+.5f*k;
                m.Box(k%2==0?sand:variant==0?enamel:cherry.linear,V(s*6.32f,2.1f,p),V(.93f,.07f,.5f),0,s*19);
            }
            float height=8+variant*3+s;
            m.Box(variant==1?clay:tan.linear,V(7.76f*s,height*.5f,4),V(2,height,8));
            for(int floor=0;floor<height-1;floor+=2){
                m.Box(sand,V(6.68f*s,floor+.29f,4),V(.26f,.13f,8));
                for(int j=0;j<4;j++){
                    var lit=(j+floor+variant+s)%3==0;
                    m.Box(lit?new Color(1.34f,.78f,.26f):glass.linear,V(6.68f*s,floor+1.12f,1+2*j),V(.13f,1.22f,1.48f));
                    m.Box(iron,V(6.59f*s,floor+1.12f,1+2*j),V(.046f,1.22f,.054f));
                }
            }
            m.Rod(iron,V(s*2.08f,0,.7f),V(s*2.08f,4.1f,.7f),.09f);
            m.Rod(iron,V(s*2.08f,4.1f,.7f),V(s*3.13f,4.43f,.7f),.08f);
            Lantern(m,s*3.13f,4.12f,.7f);
        }
    }
    static void Windcatchers(StreetMesh m,int variant){
        for(int s=-1;s<=1;s+=2){
            float x=4.32f*s,z=4+variant*s;
            RoofGarden(m,s,variant,z);
            m.Box(clay,V(x,1.23f,4),V(3.2f,2.4f,8));
            m.Box(sand,V(x,2.43f,4),V(3.36f,.18f,8));
            m.Box(tan.linear,V(x,4,z),V(1.34f,3.2f,1.34f));
            for(int j=-1;j<=1;j++){
                m.Box(iron,V(x+j*.36f,4.85f,z-.67f),V(.26f,1.16f,.03f));
                m.Box(iron,V(x-s*.67f,4.85f,z+j*.36f),V(.03f,1.16f,.26f));
            }
            m.Box(enamel,V(x,5.63f,z),V(1.53f,.16f,1.53f));
            m.Box(sand,V(x,5.86f,z),V(1.62f,.32f,1.62f),0,0,.37f);
            m.Rod(brass,V(s*2.8f,2.47f,1),V(s*2.8f,3.31f,1),.064f);
            Lantern(m,s*2.8f,3.5f,1);
        }
    }
    public static Mesh DistrictBay(District district,int variant){
        var m=new StreetMesh();
        switch(district){
            case District.Darband: TeaGarden(m,variant);break;
            case District.Lalehzar: Theatre(m,variant);break;
            case District.Bazaar: Arcade(m,variant);break;
            case District.Garden: Orchard(m,variant);break;
            case District.Avenue: Boulevard(m,variant);break;
            case District.Roofs: Windcatchers(m,variant);break;
            default: throw new System.ArgumentException(nameof(district));
        }
        return m.Bake(district+" bay "+variant);
    }
    void BuildDistricts(){
        var finish=Cast.Paint(Color.white);
        finish.SetFloat("_Street",1);finish.SetFloat("_Masonry",1);
        var water=Cast.Paint(Color.white);water.SetFloat("_Water",1);
        var channel=new StreetMesh();
        for(int s=-1;s<=1;s+=2)channel.Box(mint,V(s*2.78f,.305f,32),V(1.21f,.018f,64));
        for(int i=1;i<districts.Length;i++){
            var district=(District)i;
            int index=(district==District.Garden||district==District.Darband)?0:district==District.Roofs?2:1;
            var group=districts[i]=Group(district.ToString(),road[index],Vector3.zero);
            for(int v=0;v<2;v++){
                var mesh=DistrictBay(district,v);
                for(int j=v;j<8;j+=2)ShowMesh(group,mesh,V(0,0,8*j),finish);
            }
            if(district==District.Bazaar){
                HangRugs(group,0,displayRed);HangRugs(group,1,displayBlue);
            }
            if(district==District.Garden||district==District.Darband)ShowMesh(group,channel.Bake("Garden canals"),Vector3.zero,water);
            group.gameObject.SetActive(false);
        }
        for(int j=0;j<traffic.Length;j++){
            var car=traffic[j]=Instantiate(details[j%2==0?"Paykan":"Pride"],districts[(int)District.Avenue]);
            car.gameObject.SetActive(true);
            wheels[j]=System.Array.FindAll(car.GetComponentsInChildren<Transform>(),t=>t.name=="rolling");
        }
        for(int i=0;i<2;i++)foreach(var node in road[i].GetComponentsInChildren<Transform>(true))
            if(node.name.StartsWith("Plane tree ")||node.name.StartsWith("Overhanging grapevine")||
                node.name=="Street lamps and overhead services")blocks[i].fixtures.Add(node);
    }
    void MoveTraffic(float progress){
        for(int j=0;j<traffic.Length;j++){
            float z=Journey.Car(j,progress);
            var car=traffic[j];
            car.localPosition=V((j%2==0?-1:1)*(j%3==0?5.39f:3.26f),.08f,z);
            float dz=z-progress;
            car.gameObject.SetActive(dz>=-10&&dz<54);
            if(!car.gameObject.activeSelf)continue;
            foreach(var wheel in wheels[j])wheel.localRotation=Quaternion.Euler(z*205,0,0);
        }
    }
    void Daylight(){
        float t=ready?0:Journey.LightCycle(run.Distance);
        float night=Mathf.SmoothStep(0,1,Mathf.Clamp01((t-.48f)*2));
        float dusk=4*t*(1-t);
        Shader.SetGlobalVector("_TehranLight",new Vector4(dusk,night,0,0));
        sun.color=Color.Lerp(Color.Lerp(new Color(1,.875f,.71f),new Color(1,.49f,.24f),dusk),new Color(.49f,.66f,1),night);
        sun.intensity=1.28f-.63f*night;
        sun.transform.rotation=Quaternion.Euler(46-24*dusk,-26+39*t,0);
        view.backgroundColor=Color.Lerp(Color.Lerp(new Color(.36f,.75f,1),new Color(.93f,.51f,.37f),dusk),new Color(.06f,.11f,.27f),night);
    }
}
}
