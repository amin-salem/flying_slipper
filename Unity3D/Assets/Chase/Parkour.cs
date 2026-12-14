using UnityEngine;
using System.Collections.Generic;
using static Tehran.StreetMesh;

namespace Tehran {
public sealed partial class ChaseGame {
    // At most two 64 m sections can touch the visible obstacle window.
    readonly Dictionary<Kind,List<Transform>> models=new Dictionary<Kind,List<Transform>>();
    readonly int[] used=new int[(int)Kind.Barrier+1];
    Material marketPaint;
    Transform Roof;
    Transform ShowMesh(Transform parent,Mesh mesh,Vector3 position){
        var node=Group(mesh.name,parent,position);
        node.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        node.gameObject.AddComponent<MeshRenderer>().sharedMaterial=marketPaint;
        return node;
    }
    void Register(Kind kind,Transform first){
        first.gameObject.SetActive(false);
        models.Add(kind,new List<Transform>{first});
    }
    void BuildMarket(Transform rug){
        marketPaint=Cast.Paint(Color.white);
        Register(Kind.Pot,pot);Register(Kind.Rug,rug);
        Register(Kind.Laundry,Instantiate(blocks[0].lines[0],transform));
        for(Kind k=Kind.Paykan;k<=Kind.Barrier;k++){
            var model=ShowMesh(transform,Model(k),Vector3.zero);
            if(k==Kind.Motorcycle||k==Kind.Bike){
                var wheel=new StreetMesh();
                wheel.Wheel(Vector3.zero,.265f,k==Kind.Bike?.055f:.112f,k==Kind.Bike);
                wheel.Box(amber,V(0,.177f,0),V(.125f,.033f,.035f));
                var mesh=wheel.Bake("Wheel");
                ShowMesh(model,mesh,V(0,.265f,-.525f));ShowMesh(model,mesh,V(0,.265f,.525f));
            }
            Register(k,model);
        }
        // Every third block occupies the same pool index, even after recycling.
        Roof=ShowMesh(road[2],Roofscape(),Vector3.zero);
        foreach(var node in road[2].GetComponentsInChildren<Transform>())
            if(node.name.StartsWith("Plane tree ")||node.name.StartsWith("Overhanging grapevine")||
               node.name=="Street lamps and overhead services")node.gameObject.SetActive(false);
    }
    static Mesh Roofscape(){
        var m=new StreetMesh();
        var brick=Paint(0xbc714d);var stone=Paint(0xe4c49c);
        void Ramp(float start,float end,float y0,float y1){
            float pitch=-Mathf.Atan2(y1-y0,end-start)*Mathf.Rad2Deg;
            float length=Mathf.Sqrt((end-start)*(end-start)+(y1-y0)*(y1-y0));
            Vector3 center=V(0,(y0+y1)/2,(start+end)/2);
            var tilt=Quaternion.Euler(pitch,0,0);
            m.Box(tan,center+tilt*V(0,-.085f,0),V(4.44f,.17f,length),pitch);
            for(int j=0;j<14;j++){
                float z=length*((j+.5f)/14-.5f);
                m.Box(j%2==0?stone:ivory,center+tilt*V(0,.002f,z),V(4.34f,.014f,length/14-.029f),pitch);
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
                m.Box(mint,V(2.17f*s,2.706f,z),V(.195f,.032f,end-start));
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
                m.Box(j%2==0?stone:ivory,V(x,2.425f,26.25f+j*.5f),V(1.22f,.05f,.487f));
        }
        for(int s=-1;s<=1;s+=2){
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
        if(kind==Kind.Laundry){
            y+=2.32f;
            t.localScale=V(.87f,1.32f,1);
            Wind(t,run.Time);
        }
        t.position=V(marker.Lane*Run.Width,y,z);
        if(kind==Kind.Motorcycle||kind==Kind.Bike){
            float angle=(float)(marker.At-run.Distance-z)*Mathf.Rad2Deg/.265f;
            for(int j=0;j<2;j++)t.GetChild(j).localRotation=Quaternion.Euler(-angle,0,0);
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
