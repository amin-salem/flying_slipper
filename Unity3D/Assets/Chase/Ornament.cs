using UnityEngine;
using static Tehran.StreetMesh;

namespace Tehran {
public sealed partial class ChaseGame {
    // All coordinates are in the export's facade space. The street is along -Z.
    static readonly Color lapis=Paint(0x123974).linear, enamel=Paint(0x0d999c).linear,
        sand=Paint(0xffe6b2).linear, brass=Paint(0xe4a341).linear, iron=Paint(0x293039).linear;
    // Shaded courtyard seating and suspended lanterns share one static mesh.
    void DressYard(){
        var m=new StreetMesh();
        var ruby=Paint(0xa32a37).linear;
        for(int s=-1;s<=1;s+=2){
            float x=1.88f*s;
            m.Box(cedar,V(x,.35f,2.52f),V(1.47f,.12f,.78f));
            m.Box(ruby,V(x,.45f,2.52f),V(1.49f,.11f,.8f));
            for(int j=-1;j<=1;j+=2){
                for(int k=-1;k<=1;k+=2)
                    m.Box(cedar,V(x+j*.64f,.16f,2.52f+k*.32f),V(.106f,.32f,.11f));
                m.Box(j==s?lapis:enamel,V(x+j*.34f,.716f,2.71f),V(.648f,.46f,.19f),-12);
                m.Box(sand,V(x+j*.34f,.716f,2.59f),V(.21f,.21f,.034f),0,45);
                m.Box(ruby,V(x+j*.34f,.716f,2.56f),V(.121f,.121f,.04f),0,45);
            }
            for(int j=-6;j<=6;j++){
                m.Box(sand,V(x+j*.11f,.415f,2.106f),V(.018f,.15f,.018f));
                m.Box(j%2==0?enamel:brass,V(x+j*.11f,.448f,2.11f),V(.065f,.065f,.024f),0,45);
            }
            Planter(m,s*1.52f,0,1.72f,s);
            Lantern(m,x,2.48f,3.38f);
            m.Rod(iron,V(x,2.77f,3.38f),V(x,3.06f,3.38f),.021f);
        }
        // Turquoise and lapis bands lead the eye from the gate to the pool.
        for(int s=-1;s<=1;s+=2)for(int j=0;j<20;j++){
            float z=j*.29f-2.85f;
            m.Box(j%2==0?lapis:enamel,V(s*1.8f,.012f,z),V(.29f,.02f,.286f));
            m.Box(sand,V(s*1.8f,.026f,z),V(.148f,.012f,.148f),0,0);
            m.Box(brass,V(s*1.8f,.035f,z),V(.087f,.011f,.087f));
        }
        var finish=Cast.Paint(Color.white);finish.SetFloat("_Street",1);
        ShowMesh(yard,m.Bake("Takht and courtyard tiles"),Vector3.zero,finish);
    }
    void DressStreet(){
        var glaze=Cast.Paint(Color.white);
        glaze.SetFloat("_Street",1);
        glaze.SetFloat("_Metal",.65f);
        foreach(var house in road[0].GetComponentsInChildren<Transform>()){
            if(!house.name.StartsWith("House ")||!int.TryParse(house.name.Substring(house.name.Length-1),out int id)||id>=8)continue;
            int side=house.name.StartsWith("House -")?-1:1;
            int sign=Cinematics.WindowSign(side,id);
            var m=new StreetMesh();
            float window=sign*1.41f,gate=-sign*1.69f;
            void Inlay(float x,float y,float z,float r,Color color){
                // An eight-pointed khatam rosette, in three layers above its backing.
                for(int i=0;i<2;i++)m.Box(color,V(x,y,z-i*.002f),V(r,r,.012f),0,i*45);
                m.Box(sand,V(x,y,z-.006f),V(.58f*r,.58f*r,.009f),0,45);
                m.Box(lapis,V(x,y,z-.012f),V(.3f*r,.3f*r,.008f));
            }
            if(Cinematics.Gate(side,id)){
                // Bronze door knockers flanking the centre stile.
                for(int j=-1;j<=1;j+=2){
                    float cx=gate+j*.19f;
                    m.Box(iron,V(cx,1.15f,-.255f),V(.124f,.185f,.035f));
                    for(int k=0;k<10;k++){
                        Vector3 Point(float a)=>V(cx+.062f*Mathf.Cos(a),1.12f+.078f*Mathf.Sin(a),-.301f);
                        m.Rod(brass,Point(k*.628319f),Point((k+1)*.628319f),.023f);
                    }
                    m.Orb(brass,V(cx,1.19f,-.281f),V(.071f,.072f,.084f));
                }
                var panel=(id+side)%3==0?lapis:enamel;
                m.Box(lapis,V(gate,2.636f,-.21f),V(2.62f,.35f,.036f));
                for(int i=-5;i<=5;i++)
                    Inlay(gate+i*.239f,2.64f,-.236f,.157f,i%2==0?enamel:brass);
                for(int s=-1;s<=1;s+=2){
                    float x=gate+s*.65f;
                    for(int t=-1;t<=1;t+=2){
                        m.Box(panel,V(x+t*.532f,1.37f,-.214f),V(.058f,2.05f,.036f));
                        m.Box(panel,V(x,1.37f+t*1.02f,-.22f),V(1.12f,.064f,.044f));
                        m.Box(panel,V(x,1.37f,-.221f),V(.61f,.042f,.032f),0,t*45);
                    }
                    Inlay(x,1.37f,-.248f,.273f,brass);
                }
                // Shallow brick voussoirs and a brass lantern on a forged bracket.
                for(int j=-7;j<=7;j++)
                    m.Box(j%2==0?Paint(0xc67c4e).linear:Paint(0xe4a16d).linear,
                        V(gate+j*.195f,2.922f,-.17f),V(.181f,.129f,.226f),0,-j*1.6f);
                float lamp=gate+sign*1.48f;
                m.Rod(iron,V(lamp,2.45f,-.32f),V(lamp,2.45f,-.67f),.041f);
                m.Box(iron,V(lamp,2.39f,-.595f),V(.22f,.13f,.22f),0,0,.32f);
                m.Box(Paint(0xffcb71).linear,V(lamp,2.24f,-.595f),V(.154f,.208f,.15f));
                m.Box(iron,V(lamp,2.112f,-.595f),V(.18f,.05f,.18f));
                for(int s=-1;s<=1;s+=2)m.Rod(iron,V(lamp+s*.075f,2.12f,-.675f),V(lamp+s*.075f,2.36f,-.675f),.014f);
            }
            if((id+side+1)%3==0){
                for(int i=-5;i<=5;i++){
                    var stripe=i%2==0?sand:(side==1?enamel:Paint(0xc33427).linear);
                    m.Box(stripe,V(window+.18f*i,2.86f,-.58f),V(.18f,.042f,.92f),-16);
                    m.Box(stripe,V(window+.18f*i,2.661f,-1.02f),V(.18f,.16f,.034f),0,0,1.03f);
                }
            }else{
                // Faceted ivy leaves and clusters of red geranium petals.
                for(int i=0;i<4;i++){
                    float x=window-.74f+.47f*i;
                    for(int j=0;j<7;j++){
                        float dy=.085f*j;
                        float dx=.065f*Mathf.Sin(2*j+id+i);
                        var c=V(x+dx,3.04f-dy*(.7f+.18f*i),-.49f-.024f*i);
                        m.Rod(Paint(0x386126).linear,c,c+V(-dx,.102f,0),.014f);
                        m.Leaf(Paint((j+i)%2==0?0x569225:0x92ad30).linear,c,j%2==0?1:-1);
                        if(j==1||j==4)for(int petal=0;petal<5;petal++){
                            float a=petal*1.25664f;
                            m.Leaf(petal%2==0?Paint(0xff3420).linear:Paint(0xd41623).linear,
                                c+V(0,0,-.055f),1,.54f,a);
                        }
                    }
                }
            }
            ShowMesh(house,m.Bake("Enamel, lanterns and window trim"),Vector3.zero,glaze);
        }
    }

    void DressMarket(){
        var finish=Cast.Paint(Color.white);
        finish.SetFloat("_Metal",.7f);
        var rack=new StreetMesh();
        for(int s=-1;s<=1;s+=2){
            for(int t=-1;t<=1;t+=2)
                rack.Rod(iron,V(.38f*s,1.1f,.1f+.36f*t),V(.38f*s,1.18f,.1f+.36f*t),.04f);
            rack.Box(Chrome,V(.425f*s,1.205f,.10f),V(.027f,.045f,1.02f));
            rack.Box(Chrome,V(0,1.17f,.1f+s*.4f),V(.89f,.028f,.036f));
        }
        // A rolled kilim tied to the roof of the Paykan.
        for(int j=0;j<21;j++){
            float z=-.273f+j*.037f;
            var c=j==2||j==18?iron:j%5==0?sand:j%2==0?lapis:Paint(0xc23421).linear;
            for(int i=0;i<12;i++){
                float a=i*Mathf.PI/6;
                rack.Box(c,V(-.18f+.13f*Mathf.Cos(a),1.32f+.13f*Mathf.Sin(a),z),V(.022f,.071f,.038f),0,a*Mathf.Rad2Deg);
            }
        }
        for(int i=0;i<3;i++)rack.Orb(i==1?sand:lapis,V(-.18f,1.32f,-.29f-i*.01f),V(.26f-.085f*i,.26f-.085f*i,.024f));
        ShowMesh(details["Paykan"],rack.Bake("Kilim and roof rack"),Vector3.zero,finish);
        var cab=new StreetMesh();
        cab.Box(iron,V(0,1.125f,-.075f),V(.44f,.039f,.173f));
        cab.Box(brass,V(0,1.194f,-.075f),V(.38f,.123f,.148f),0,0,.82f);
        for(int i=-3;i<=3;i++)
            cab.Box(iron,V(i*.043f,1.19f+(i%2==0?.019f:-.019f),-.153f),V(.043f,.039f,.009f));
        ShowMesh(details["Pride"],cab.Bake("Checker roof light"),Vector3.zero,finish);
        var scale=new StreetMesh();
        scale.Box(enamel,V(.31f,.99f,.45f),V(.25f,.12f,.25f),0,0,.74f);
        scale.Orb(iron,V(.31f,1.076f,.34f),V(.22f,.22f,.057f));
        scale.Orb(sand,V(.31f,1.076f,.326f),V(.19f,.19f,.044f));
        scale.Rod(cherry.linear,V(.31f,1.076f,.298f),V(.271f,1.14f,.298f),.012f);
        scale.Orb(Chrome,V(.31f,1.192f,.45f),V(.34f,.055f,.31f));
        scale.Orb(Paint(0xff6e11).linear,V(.31f,1.265f,.45f),Vector3.one*.124f);
        ShowMesh(details["Cart"],scale.Bake("Bazaar scales"),Vector3.zero,finish);
    }
}
}
