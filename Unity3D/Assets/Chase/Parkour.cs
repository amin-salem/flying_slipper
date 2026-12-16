using UnityEngine;
using System.Collections.Generic;
using static Tehran.StreetMesh;

namespace Tehran {
public sealed partial class ChaseGame {
    // At most two 64 m sections can touch the visible obstacle window.
    readonly Dictionary<Kind,List<Transform>> models=new Dictionary<Kind,List<Transform>>();
    readonly int[] used=new int[(int)Kind.Truck+1];

    Transform Roof;
    Transform ShowMesh(Transform parent,Mesh mesh,Vector3 position,Material finish){
        var node=Group(mesh.name,parent,position);
        node.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        node.gameObject.AddComponent<MeshRenderer>().sharedMaterial=finish;
        return node;
    }
    void Register(Kind kind,Transform first){
        first.gameObject.SetActive(false);
        models.Add(kind,new List<Transform>{first});
    }
    Transform branchRoad,trailers,terrace,gateMarker;
    void BuildBranch(){
        var finish=Cast.Paint(Color.white);
        finish.SetFloat("_Street",1);
        var roadbed=new StreetMesh();
        for(int i=0;i<50;i++){
            float z=12+i*.5f;
            if(z>=17&&z<25)continue;
            float a=Run.Deck(z),b=Run.Deck(z+.5f);
            float pitch=-Mathf.Atan2(b-a,.5f)*Mathf.Rad2Deg;
            roadbed.Box(i%2==0?lapis:enamel,V(0,(a+b)*.5f-.054f,z+.25f),
                V(i>=42?1.86f:1.26f,.11f,Mathf.Sqrt(.25f+(b-a)*(b-a))+.012f),pitch);
            for(int s=-1;s<=1;s+=2)
                roadbed.Rod(brass,V(s*.585f,a+.025f,z),V(s*.585f,b+.025f,z+.5f),.047f);
        }
        // Open ribs keep the follow camera clear inside the shortcut.
        for(int i=0;i<3;i++){
            float z=27+2.6f*i;
            for(int s=-1;s<=1;s+=2){
                roadbed.Box(cedar,V(s*.57f,Run.Deck(z)+1.04f,z),V(.078f,2.1f,.094f));
                roadbed.Box(brass,V(s*.51f,Run.Deck(z)+2.08f,z),V(.21f,.21f,.11f),0,45);
            }
        }
        branchRoad=ShowMesh(transform,roadbed.Bake("Hidden arcade"),Vector3.zero,finish);
        var bridge=new StreetMesh();
        var fleet=new StreetMesh();
        for(int s=-1;s<=1;s+=2){
            float z=21+s*2.85f;
            bridge.Box(tan.linear,V(0,1.235f,z),V(1.25f,.17f,3.7f));
            for(int i=-3;i<=3;i++)
                bridge.Box(i%2==0?enamel:lapis,V(0,1.323f,z+i*.5f),V(1.23f,.016f,.47f));
            for(int j=-4;j<=4;j++){
                fleet.Box(j%2==0?lapis:enamel,V(0,1.315f,z+j*.39f),V(1.15f,.03f,.37f));
                for(int edge=-1;edge<=1;edge+=2)
                    fleet.Box(brass,V(.632f*edge,.95f,z+j*.39f),V(.033f,.6f,.027f));
            }
            fleet.Box(iron,V(0,.52f,z),V(1.16f,.19f,3.56f));
            fleet.Box(s==1?enamel:cherry.linear,V(0,.918f,z),V(1.25f,.772f,3.63f));
            fleet.Box(glass.linear,V(0,1.09f,z-1.82f),V(1.05f,.28f,.06f));
            fleet.Box(sand,V(0,1.277f,z),V(1.29f,.06f,3.7f));
            for(int side=-1;side<=1;side+=2){
                for(int axle=-1;axle<=1;axle+=2)
                    fleet.Wheel(V(.59f*side,.35f,z+axle*1.16f),.346f,.14f,false);
                fleet.Box(bulb,V(.43f*side,.72f,z-1.84f),V(.16f,.12f,.044f));
            }
        }
        trailers=ShowMesh(branchRoad,fleet.Bake("Convoy"),Vector3.zero,finish);
        terrace=ShowMesh(branchRoad,bridge.Bake("Tile bridge"),Vector3.zero,finish);
        var arrow=new StreetMesh();
        for(int i=0;i<4;i++)for(int s=-1;s<=1;s+=2)
            arrow.Rod(bulb,V(-.25f,.06f,i*.72f+s*.27f),V(.23f,.06f,i*.72f),.087f);
        gateMarker=ShowMesh(transform,arrow.Bake("Shortcut arrows"),Vector3.zero,finish);
    }
    void ShowBranch(){
        int side=run.GateSide;
        gateMarker.gameObject.SetActive(!ready&&run.Alive&&side!=0&&run.SectionZ<12);
        gateMarker.position=V(side*Run.Width,Course.Floor(run.Distance-run.SectionZ+11.7),11.7f-run.SectionZ);
        gateMarker.rotation=Quaternion.Euler(0,side<0?180:0,0);
        branchRoad.gameObject.SetActive(!ready&&run.OnBranch);
        if(!branchRoad.gameObject.activeSelf)return;
        branchRoad.position=V(run.BranchSide*Run.Width,Course.Floor(run.Distance),-run.SectionZ);
        trailers.gameObject.SetActive(run.Convoy);terrace.gameObject.SetActive(!run.Convoy);
        trailers.localPosition=V(0,0,Run.DriftDeck(run.SectionZ));
    }
    void DressProps(){
        var gloss=Cast.Paint(Color.white);
        gloss.SetFloat("_Metal",.77f);
        foreach(string name in new[]{"Paykan","Pride","Cart","Barrier","Pot","Motorcycle","Bike"}){
            var m=new StreetMesh();
            if(name=="Paykan"||name=="Pride"){
                bool classic=name=="Paykan";
                float z=classic?-1.553f:-1.415f;
                m.Box(iron,V(0,.33f,z),V(.42f,.114f,.021f));
                m.Box(ivory.linear,V(0,.33f,z-.013f),V(.391f,.095f,.013f));
                m.Box(lapis,V(-.159f,.33f,z-.022f),V(.05f,.091f,.011f));
                for(int j=0;j<7;j++)m.Box(iron,V(-.095f+j*.041f,.33f,z-.023f),V(.017f,.034f+j%3*.009f,.009f));
                for(int s=-1;s<=1;s+=2){
                    m.Rod(iron,V(.38f*s,.74f,-.79f),V(.13f*s,.933f,-.63f),.018f);
                    m.Box(amber,V(s*.506f,.43f,z),V(.132f,.041f,.028f));
                    m.Rod(ivory.linear,V(.619f*s,.532f,z+.22f),V(.619f*s,.532f,-z-.22f),.025f);
                }
                if(classic){
                    for(int s=-1;s<=1;s+=2)m.Rod(iron,V(s*.415f,1.08f,-.55f),V(s*.415f,1.08f,.55f),.044f);
                    for(int j=-2;j<=2;j++)m.Box(brass,V(0,1.12f,j*.244f),V(.93f,.037f,.045f));
                    for(int j=0;j<3;j++){
                        float x=(j-1)*.273f;
                        m.Orb(j==1?mint:cherry.linear,V(x,1.228f,.04f),V(.27f,.24f,.89f));
                        for(int s=-1;s<=1;s+=2)m.Box(sand,V(x,1.227f,s*.218f),V(.243f,.23f,.033f));
                    }
                }
            }else if(name=="Cart"){
                for(int j=-2;j<=2;j++)for(int k=-3;k<=3;k++){
                    var fruit=V(j*.157f,.946f+.036f*Mathf.Cos(j+k),k*.173f);
                    m.Orb((j+k)%3==0?cherry.linear:amber,fruit,V(.154f,.146f,.158f));
                    m.Leaf(leafGreen,fruit+Vector3.up*.085f,j<0?-1:1,.71f);
                }
            }else if(name=="Barrier"){
                for(int s=-1;s<=1;s+=2){
                    m.Box(iron,V(s*.397f,.88f,0),V(.132f,.113f,.13f));
                    m.Orb(amber,V(s*.397f,.993f,0),V(.162f,.17f,.162f));
                }
            }else if(name=="Pot"){
                for(int j=0;j<9;j++){
                    var bud=V(.21f*Mathf.Sin(2.4f*j),.85f+.14f*Mathf.Sin(j),.202f*Mathf.Cos(2.4f*j));
                    m.Rod(leafGreen,V(0,.43f,0),bud,.022f);
                    for(int k=0;k<5;k++)m.Orb(j%3==0?ivory.linear:cherry.linear,bud+V(.049f*Mathf.Cos(1.257f*k),.048f*Mathf.Sin(1.257f*k),0),V(.073f,.074f,.041f));
                    m.Orb(amber,bud-Vector3.forward*.028f,Vector3.one*.047f);
                }
            }else{
                for(int s=-1;s<=1;s+=2){
                    m.Rod(iron,V(s*.265f,.86f,-.42f),V(s*.395f,1.11f,-.47f),.021f);
                    m.Orb(glass.linear,V(s*.397f,1.12f,-.48f),V(.147f,.09f,.052f));
                }
            }
            ShowMesh(details[name],m.Bake(name+" trim"),Vector3.zero,gloss);
        }
    }
    void BuildMarket(){
        BuildBranch();
        DressProps();
        BuildFestivalProps();
        Register(Kind.Truck,ShowMesh(transform,ServiceTruck(),Vector3.zero,Cast.Paint(Color.white)));
        Register(Kind.Pot,details["Pot"]);
        Register(Kind.Rug,details["Rugs"]);
        Register(Kind.Laundry,details["Wash"]);
        for(Kind k=Kind.Paykan;k<=Kind.Barrier;k++)Register(k,details[k.ToString()]);
        // Every third block occupies the same pool index, even after recycling.
        var finish=Cast.Paint(Color.white);
        finish.SetFloat("_Street",1);finish.SetFloat("_Masonry",1);
        Roof=ShowMesh(road[2],Roofscape(),Vector3.zero,finish);
        foreach(var node in road[2].GetComponentsInChildren<Transform>())
            if(node.name.StartsWith("Plane tree ")||node.name.StartsWith("Overhanging grapevine")||
               node.name=="Street lamps and overhead services")node.gameObject.SetActive(false);
    }
    static Mesh ServiceTruck(){
        var m=new StreetMesh();
        var blue=Paint(0x10799b).linear;
        m.Box(iron,V(0,1.14f,0),V(1.43f,.12f,2.1f));
        m.Box(blue,V(0,1.61f,.63f),V(1.42f,.84f,.81f));
        m.Box(glass,V(0,1.76f,.204f),V(1.24f,.37f,.05f));
        m.Box(ivory.linear,V(0,2.05f,.63f),V(1.46f,.075f,.87f));
        m.Box(blue,V(0,1.5f,-.41f),V(1.38f,.63f,1.24f));
        for(int i=-5;i<=5;i++)
            m.Box(enamel,V(i*.12f,1.49f,-1.043f),V(.059f,.44f,.039f));
        for(int s=-1;s<=1;s+=2){
            foreach(float z in new[]{-.68f,.68f}){
                m.Wheel(V(.632f*s,.38f,z),.38f,.195f,false);
                m.Box(iron,V(.62f*s,.88f,z),V(.12f,.47f,.15f));
                m.Box(amber,V(.62f*s,.89f,z),V(.13f,.19f,.17f));
            }
            m.Box(Chrome,V(.68f*s,1.83f,-.42f),V(.065f,.055f,1.28f));
            m.Box(cherry,V(.55f*s,1.25f,-1.077f),V(.21f,.122f,.05f));
            m.Box(bulb,V(.55f*s,2.16f,.56f),V(.18f,.15f,.2f));
            for(int j=0;j<2;j++)
                m.Rod(bulb,V(.29f*s,1.79f-j*.25f,-1.08f),V(0,1.6f-j*.25f,-1.08f),.066f);
        }
        return m.Bake("Raised blue service truck");
    }
    static Mesh Roofscape(){
        var m=new StreetMesh();
        var brick=Paint(0xbc714d).linear;var stone=Paint(0xe4c49c).linear;
        void Ramp(float start,float end,float y0,float y1){
            float pitch=-Mathf.Atan2(y1-y0,end-start)*Mathf.Rad2Deg;
            float length=Mathf.Sqrt((end-start)*(end-start)+(y1-y0)*(y1-y0));
            Vector3 center=V(0,(y0+y1)/2,(start+end)/2);
            var tilt=Quaternion.Euler(pitch,0,0);
            m.Box(tan,center+tilt*V(0,-.085f,0),V(4.44f,.17f,length),pitch);
            for(int j=0;j<14;j++){
                float z=length*((j+.5f)/14-.5f);
                m.Box(j%2==0?stone:ivory.linear,center+tilt*V(0,.002f,z),V(4.34f,.014f,length/14-.029f),pitch);
                if(j%3==0)for(int side=-1;side<=1;side+=2)
                    m.Rod(mint,center+tilt*V(side*.44f,.037f,z-.16f),center+tilt*V(0,.037f,z+.14f),.056f);
            }
            for(int side=-1;side<=1;side+=2)
                m.Box(cherry,center+tilt*V(2.16f*side,.066f,0),V(.116f,.14f,length),pitch);
        }
        void Terrace(float start,float end){
            float z=(start+end)*.5f;
            m.Box(brick,V(0,1.15f,z),V(4.4f,2.3f,end-start));
            m.Box(stone,V(0,2.375f,z),V(4.55f,.15f,end-start));
            for(int s=-1;s<=1;s+=2){
                m.Box(brick,V(2.17f*s,2.575f,z),V(.17f,.25f,end-start));
                for(float p=start+.25f;p<end;p+=.5f){
                    m.Box(enamel,V(2.08f*s,2.58f,p),V(.028f,.19f,.43f));
                    m.Box(sand,V(2.06f*s,2.58f,p),V(.021f,.118f,.118f),45);
                }
                m.Box(mint,V(2.17f*s,2.706f,z),V(.195f,.032f,end-start));
            }
            for(float q=start+.48f;q<end;q+=.96f){
                for(int s=-1;s<=1;s+=2){
                    m.Box(enamel,V(1.91f*s,2.453f,q),V(.24f,.011f,.935f));
                    m.Box(brass,V(1.91f*s,2.462f,q),V(.145f,.012f,.145f));
                }
                for(int j=-1;j<=1;j++)
                    m.Box(clay,V(j*1.28f,2.452f,q),V(1.26f,.006f,.009f));
            }
            for(int j=-2;j<=2;j++){
                m.Box(glass,V(j*.78f,1.38f,start-.02f),V(.554f,.86f,.07f));
                m.Box(mint,V(j*.78f,1.38f,start-.065f),V(.044f,.86f,.05f));
            }
        }
        Ramp(3,10,0,2.45f);Terrace(10,20);Terrace(22,26);Terrace(38,46);Ramp(46,54,2.45f,0);
        // Three causeways. Gaps between boards are narrower than a shoe.
        for(int lane=-1;lane<=1;lane++){
            float x=lane*Run.Width;
            m.Box(tan,V(x,2.328f,32),V(1.19f,.15f,12));
            for(int j=0;j<24;j++)
                m.Box(j%2==0?stone:ivory.linear,V(x,2.425f,26.25f+j*.5f),V(1.22f,.05f,.487f));
        }
        for(int s=-1;s<=1;s+=2){
            // Tiled run-up on each edge. Brass diamonds mark the spring-off point.
            m.Box(brick,V(s*2.15f,3.54f,29),V(.22f,2.18f,12));
            for(int k=0;k<24;k++){
                float z=23.25f+.5f*k;
                m.Box(k%2==0?enamel:mint,V(s*2.022f,3.72f,z),V(.045f,1.59f,.481f));
                m.Box(k>=18?amber:ivory.linear,V(s*1.99f,3.76f,z),V(.035f,.294f,.294f),45);
            }
            for(int k=0;k<5;k++){
                float z=23.5f+k;
                m.Rod(amber,V(s*1.15f,2.48f,z-.32f),V(s*1.61f,2.48f,z),.072f);
                m.Rod(amber,V(s*1.15f,2.48f,z+.32f),V(s*1.61f,2.48f,z),.072f);
            }
            for(int j=0;j<7;j++)m.Box(mint,V(s*1.98f,2.39f,26+j*2),V(.08f,1.2f,.08f));
            m.Box(amber,V(s*1.98f,2.965f,32),V(.086f,.076f,12));
            // Tank and cooling vents on the adjoining roof outside the three lanes.
            m.Box(mint,V(2.32f*s,3.04f,14),V(.71f,1.18f,1.04f));
            m.Box(Chrome,V(2.32f*s,3.64f,14),V(.76f,.06f,1.1f));
            for(int j=0;j<7;j++)m.Box(Chrome,V(2.32f*s,2.72f+j*.116f,13.47f),V(.61f,.041f,.04f));
        }
        for(int j=-5;j<=5;j++)
            m.Box(j%2==0?amber:Asphalt,V(j*.38f,2.46f,19.86f),V(.38f,.017f,.254f));
        return m.Bake("Garage roofs and footbridges");
    }
    void ShowHazard(Marker marker,float distance){
        var kind=marker.Kind;
        float z=Course.Relative(kind,distance);
        if(z>36||z< -Course.Depth(kind)-.25f)return;
        var pool=models[kind];
        int slot=used[(int)kind]++;
        if(slot==pool.Count)pool.Add(Instantiate(pool[0],transform));
        var t=pool[slot];
        t.gameObject.SetActive(true);
        float y=Course.Floor(marker.At);
        if(kind==Kind.Laundry||kind==Kind.Rug)
            t.localRotation=Quaternion.Euler(3.25f*Mathf.Sin(3*run.Time),0,0);
        t.position=V(marker.Lane*Run.Width,y,z);
        if(kind==Kind.Motorcycle||kind==Kind.Bike){
            t.localRotation=Quaternion.Euler(0,0,2.4f*Mathf.Sin(run.Time*3.1f+marker.Lane));
            float angle=(float)(marker.At-run.Distance-z)*Mathf.Rad2Deg/.265f;
            foreach(Transform child in t)if(child.name=="rolling")child.localRotation=Quaternion.Euler(-angle,0,0);
        }
    }
    void RecycleHazards(){
        foreach(var pair in models){
            int k=(int)pair.Key;
            for(int i=used[k];i<pair.Value.Count;i++)pair.Value[i].gameObject.SetActive(false);
            used[k]=0;
        }
    }
}
}
