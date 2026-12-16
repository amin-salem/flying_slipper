using UnityEngine;
using static Tehran.StreetMesh;

namespace Tehran {
public sealed partial class ChaseGame {
    readonly Transform[] districts=new Transform[9],traffic=new Transform[5];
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
    static void Bookshop(StreetMesh m,int side,int variant){
        // Recessed bookstalls, a canvas blind and warm globe lamps.
        float x=side*6.37f;
        m.Box(cedar,V(x,.97f,4),V(.29f,1.79f,3.54f));
        for(int shelf=0;shelf<4;shelf++){
            float y=.29f+shelf*.39f;
            m.Box(sand,V(x-side*.15f,y,4),V(.33f,.045f,3.58f));
            for(int j=0;j<20;j++){
                float h=.21f+.035f*((shelf*7+j*3+variant)%5);
                var color=((j+shelf+variant)%5) switch {0=>enamel,1=>lapis,2=>cherry.linear,3=>sand,_=>brass};
                m.Box(color,V(x-side*.207f,y+h*.5f+.022f,2.47f+j*.16f),V(.174f,h,.132f));
            }
        }
        for(int s=-1;s<=1;s+=2){
            float z=4+s*1.72f;
            m.Box(iron,V(x-.2f*side,1.04f,z),V(.065f,1.94f,.065f));
            m.Orb(new Color(2.4f,1.53f,.49f),V(x-.31f*side,1.88f,z),Vector3.one*.234f);
        }
    }
    static void Boulevard(StreetMesh m,int variant){
        for(int s=-1;s<=1;s+=2){
            m.Box(Paint(0x434456).linear,V(s*4.4f,.02f,4),V(4.85f,.1f,8));
            for(int j=0;j<4;j++){
                m.Box(j%2==0?enamel:sand,V(2.07f*s,.15f,1+j*2),V(.23f,.31f,2));
                m.Box(sand,V(4.36f*s,.081f,1+j*2),V(.078f,.015f,1));
            }
            Bookshop(m,s,variant);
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
            // Scalloped roof parapets, shaded blue vents and recessed lattice.
            for(int k=0;k<8;k++){
                float q=k+.5f;
                m.Box(cedar,V(s*2.694f,1.36f,q),V(.084f,1.21f,.81f));
                m.Box(lapis,V(s*2.638f,1.38f,q),V(.05f,1.08f,.69f));
                for(int l=-1;l<=1;l++)
                    m.Box(enamel,V(s*2.602f,1.38f,q+l*.2f),V(.055f,1.08f,.035f));
                m.Box(sand,V(s*2.59f,1.39f,q),V(.05f,.044f,.71f));
                m.Box(sand,V(s*2.68f,2.55f,q),V(.27f,.16f,.92f),0,0,.81f);
            }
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
    // Eight metre bays. Keep the centre clear even at the crest of a ramp.
    static void RoseHouse(StreetMesh m,int variant){
        for(int s=-1;s<=1;s+=2){
            m.Box(sand,V(s*4.74f,2.4f,4),V(1.34f,4.8f,8));
            m.Box(cedar,V(s*4,4.8f,4),V(.54f,.18f,8));
            for(int j=0;j<2;j++){
                float z=2+j*4;
                m.Box(lapis,V(s*4,1.56f,z),V(.21f,3.12f,2.81f));
                for(int p=-3;p<=3;p++){
                    float a=p*.198f;
                    m.Box((p+j+variant)%2==0?enamel:cherry.linear,V(s*3.86f,1.69f,z+.365f*p),
                        V(.07f,2.54f-.077f*p*p,.325f));
                    m.Rod(brass,V(s*3.77f,2.2f,z),V(s*3.77f,2.2f+1.31f*Mathf.Cos(2*a),z+1.31f*Mathf.Sin(2*a)),.049f);
                }
                for(int k=0;k<14;k++){
                    float a=k*Mathf.PI/14,b=(k+1)*Mathf.PI/14;
                    m.Rod(k%2==0?mint:ivory.linear,V(s*3.71f,2.2f+1.47f*Mathf.Sin(a),z+1.47f*Mathf.Cos(a)),
                        V(s*3.71f,2.2f+1.47f*Mathf.Sin(b),z+1.47f*Mathf.Cos(b)),.21f);
                }
                for(int k=0;k<3;k++)m.Box(cedar,V(s*3.74f,.51f+k*.82f,z),V(.12f,.085f,2.75f));
                Lantern(m,s*3.29f,3.57f,z);
            }
            for(int j=0;j<8;j++){
                float z=.48f+j;
                m.Box(clay,V(s*2.35f,.48f,z),V(.39f,.48f,.72f),0,0,1.19f);
                for(int k=-1;k<=1;k++){
                    var bud=V(s*2.36f,.93f+.13f*Mathf.Sin(j*3+k+variant),z+k*.21f);
                    m.Rod(leafGreen,V(s*2.35f,.66f,z),bud,.044f);
                    m.Leaf(pistachio,bud,-s,1.34f);
                    m.Orb(k==0?cherry.linear:Paint(0xf66e92).linear,bud,V(.16f,.14f,.155f));
                }
            }
        }
    }
    static void DesertRoof(StreetMesh m,int variant){
        for(int s=-1;s<=1;s+=2){
            float z=4+s*(variant==0?1.4f:-1.4f);
            m.Box(clay,V(s*4.44f,1.09f,4),V(3.66f,2.18f,8));
            m.Box(sand,V(s*4.42f,2.24f,4),V(3.77f,.18f,8));
            for(int k=0;k<6;k++){
                float radius=3.12f-.074f*k*k;
                m.Box(k==4?enamel:tan.linear,V(s*4.55f,2.48f+k*.28f,z),V(radius,.31f,radius),0,0,.91f);
            }
            m.Orb(brass,V(s*4.55f,4.16f,z),V(.28f,.42f,.28f));
            float tower=8-z;
            m.Box(sand,V(s*3.27f,4.51f,tower),V(1.32f,4.8f,1.45f));
            for(int l=-2;l<=2;l++){
                m.Box(cedar,V(s*2.59f,5.87f,tower+l*.255f),V(.05f,1.75f,.15f));
                m.Box(cedar,V(s*3.27f+l*.234f,5.87f,tower-.74f),V(.14f,1.75f,.04f));
            }
            for(int k=0;k<3;k++)m.Box(k==1?mint:clay,V(s*3.27f,6.63f+k*.14f,tower),V(1.56f,.12f,1.69f));
            for(int j=0;j<8;j++){
                m.Box(sand,V(s*2.73f,2.54f,j+.5f),V(.34f,.45f,.86f),0,0,.74f);
                m.Box(lapis,V(s*2.55f,2.55f,j+.5f),V(.05f,.21f,.21f),45);
            }
        }
    }
    public static Mesh DistrictBay(District district,int variant){
        var m=new StreetMesh();
        switch(district){
            case District.Kashan: RoseHouse(m,variant);break;
            case District.Yazd: DesertRoof(m,variant);break;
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
        BuildNeighbors(Cast.Paint(Color.white));
        var channel=new StreetMesh();
        for(int s=-1;s<=1;s+=2)channel.Box(mint,V(s*2.78f,.305f,32),V(1.21f,.018f,64));
        for(int i=1;i<districts.Length;i++){
            var district=(District)i;
            int index=(district==District.Garden||district==District.Darband||district==District.Kashan)?0:(district==District.Roofs||district==District.Yazd)?2:1;
            var group=districts[i]=Group(district.ToString(),road[index],Vector3.zero);
            for(int v=0;v<2;v++){
                var mesh=DistrictBay(district,v);
                for(int j=v;j<8;j+=2)ShowMesh(group,mesh,V(0,0,8*j),finish);
            }
            if(district==District.Bazaar){
                HangRugs(group,0,displayRed);HangRugs(group,1,displayBlue);
            }
            if(district==District.Garden||district==District.Darband||district==District.Kashan)ShowMesh(group,channel.Bake("Garden canals"),Vector3.zero,water);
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
    sealed class Walker {
        public Transform body;
        public readonly Transform[] legs=new Transform[2],arms=new Transform[2];
    }
    readonly Walker[] neighbors=new Walker[7];
    void BuildNeighbors(Material fabric){
        // The walking strips are outside the three lane collision envelope.
        var limb=new StreetMesh();
        limb.Box(iron,V(0,-.31f,0),V(.136f,.62f,.16f),0,0,1.26f);
        limb.Orb(cedar,V(0,-.65f,-.046f),V(.18f,.128f,.296f));
        var leg=limb.Bake("Trouser");
        limb=new StreetMesh();
        limb.Box(sand,V(0,-.235f,0),V(.12f,.46f,.14f));
        limb.Orb(skin.linear,V(0,-.502f,0),V(.118f,.178f,.132f));
        var arm=limb.Bake("Sleeve");
        for(int i=0;i<neighbors.Length;i++){
            var pedestrian=neighbors[i]=new Walker();
            var m=new StreetMesh();
            Color coat=i%3==0?enamel:i%3==1?cherry.linear:brass;
            m.Box(coat,V(0,.27f,0),V(.385f,.57f,.31f),0,0,1.09f);
            m.Box(cedar,V(0,.063f,0),V(.4f,.063f,.32f));
            m.Orb(skin.linear,V(0,.736f,0),V(.355f,.422f,.368f));
            m.Orb(i%2==0?iron:cedar,V(0,.86f,.025f),V(.397f,.25f,.416f));
            m.Orb(skin.linear,V(0,.726f,-.19f),V(.065f,.081f,.073f));
            if(i%2==0)m.Orb(iron,V(0,.663f,-.17f),V(.18f,.045f,.055f));
            else m.Orb(coat,V(0,.943f,-.061f),V(.435f,.14f,.506f));
            for(int s=-1;s<=1;s+=2){
                m.Orb(iron,V(.076f*s,.758f,-.171f),V(.032f,.041f,.029f));
                m.Orb(skin.linear,V(.177f*s,.716f,0),V(.068f,.093f,.082f));
            }
            var root=pedestrian.body=ShowMesh(transform,m.Bake("Bookseller"),Vector3.zero,fabric);
            for(int j=0;j<2;j++){
                pedestrian.legs[j]=ShowMesh(root,leg,V(j==0?-.096f:.096f,0,0),fabric);
                pedestrian.arms[j]=ShowMesh(root,arm,V(j==0?-.231f:.231f,.498f,0),fabric);
            }
            root.gameObject.SetActive(false);
        }
    }
    void Neighbors(){
        int section=(int)(run.Distance/64);
        int next=Journey.Route(section,run.Festival)==District.Avenue?section:
            Journey.Route(section+1,run.Festival)==District.Avenue?section+1:-1;
        float progress=(float)(run.Distance-64*next);
        for(int i=0;i<neighbors.Length;i++){
            var w=neighbors[i];var root=w.body;
            float z=Journey.Walk(i,progress)-progress;
            root.gameObject.SetActive(!ready&&next>=0&&z> -6&&z<(preset==0?14:35));
            if(!root.gameObject.activeSelf)continue;
            float angle=run.Time*6.1f+i*1.89f;
            int side=i%2==0?1:-1;
            root.position=V(5.71f*side,.765f+.028f*Mathf.Cos(2*angle),z);
            root.rotation=Quaternion.Euler(0,side==1?0:180,0);
            for(int j=0;j<2;j++){
                float phase=angle+j*Mathf.PI;
                w.legs[j].localRotation=Quaternion.Euler(19*Mathf.Sin(phase),0,0);
                w.arms[j].localRotation=Quaternion.Euler(-22*Mathf.Sin(phase-.28f),0,0);
            }
        }
    }
    void MoveTraffic(float progress){
        for(int j=0;j<traffic.Length;j++){
            float z=Journey.Car(j,progress);
            var car=traffic[j];
            float lane=j%3==0?4.52f:3.14f;
            car.localPosition=V((j%2==0?-1:1)*lane,.08f,z);
            car.localRotation=Quaternion.Euler(0,Mathf.Sin(z*.32f)*1.25f,0);
            float dz=z-progress;
            car.gameObject.SetActive(dz>=-10&&dz<54);
            if(!car.gameObject.activeSelf)continue;
            foreach(var wheel in wheels[j])wheel.localRotation=Quaternion.Euler(z*205,0,0);
        }
    }
    void Daylight(){
        Neighbors();
        float t=ready?0:Journey.LightCycle(run.Distance);
        float rain=ready?0:Journey.Rain(run.Distance);
        float night=Mathf.SmoothStep(0,1,Mathf.Clamp01((t-.48f)*2));
        float dusk=4*t*(1-t);
        Shader.SetGlobalVector("_TehranLight",new Vector4(dusk,night,rain,0));
        sun.color=Color.Lerp(Color.Lerp(new Color(1,.875f,.71f),new Color(1,.49f,.24f),dusk),new Color(.49f,.66f,1),night);
        sun.intensity=(1.28f-.63f*night)*(1-.24f*rain);
        sun.shadowStrength=Mathf.Lerp(.84f,.46f,Mathf.Max(night,rain));
        sun.shadowNormalBias=Mathf.Lerp(.19f,.29f,dusk);
        sun.transform.rotation=Quaternion.Euler(46-24*dusk,-26+39*t,0);
        view.backgroundColor=Color.Lerp(Color.Lerp(new Color(.36f,.75f,1),new Color(.93f,.51f,.37f),dusk),new Color(.06f,.11f,.27f),night);
    }
}
}
