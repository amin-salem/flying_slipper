using UnityEngine;
using static Tehran.StreetMesh;
namespace Tehran {
public sealed partial class ChaseGame {
    static readonly Color ruby=Paint(0xa41f39).linear,roseGold=Paint(0xf8ac71).linear;
    static readonly Color bulb=new Color(2.1f,1.31f,.63f);
    static void TeaGarden(StreetMesh m,int variant){
        for(int s=-1;s<=1;s+=2){
            float x=4.94f*s;
            // Canal, stepped rockery, plane trees and raised carpeted tea beds.
            m.Box(iron,V(2.8f*s,.12f,4),V(1.48f,.23f,8));
            for(int j=0;j<16;j++){
                float z=.25f+.5f*j;
                m.Orb(j%3==0?clay:sand*.62f,V(2.14f*s,.22f,z),V(.42f,.42f,.56f));
                m.Orb(j%2==0?iron:cedar,V(3.43f*s,.21f,z),V(.48f,.52f,.58f));
            }
            for(int j=0;j<4;j++){
                float z=1+2*j;
                m.Orb(sand*(.26f+j*.064f),V(8*s,1.02f,z),V(4,4+j%2,3.8f));
                m.Rod(cedar,V(6.26f*s,0,z),V(5.5f*s,5.23f,z),.38f);
                m.Rod(cedar,V(5.8f*s,3.5f,z),V(3.17f*s,5.34f,z),.17f);
                for(int b=0;b<3;b++)
                    m.Orb((j+b+variant)%3==0?pistachio:leafGreen,V(s*(3.23f+1.5f*b),5.7f+.36f*b,z),V(3,2.4f,3.2f));
            }
            for(int j=0;j<2;j++){
                float z=2+4*j;
                m.Box(cedar,V(x,.36f,z),V(2.76f,.26f,3.52f));
                m.Box(ruby,V(x,.511f,z),V(2.65f,.06f,3.4f));
                for(int k=-1;k<=1;k++){
                    m.Box((k+variant)%2==0?enamel:ruby,V(5.93f*s,.81f,z+k),V(.47f,.59f,.9f),0,-s*16);
                    m.Box(roseGold,V(5.66f*s,.81f,z+k),V(.05f,.3f,.3f),45);
                    m.Box(sand,V(3.76f*s,.545f,z+k),V(.19f,.03f,.79f));
                }
                m.Box(brass,V(x,.59f,z),V(.62f,.08f,.65f));
                m.Orb(brass,V(x,.87f,z),V(.35f,.48f,.35f));
                m.Rod(brass,V(x,.81f,z),V(x-s*.34f,.93f,z),.058f);
                for(int b=-1;b<=1;b+=2){
                    m.Rod(cedar,V(s*3.59f,0,z+b*1.71f),V(s*3.59f,2.86f,z+b*1.71f),.078f);
                    m.Box(sand,V(x,.26f,z+b*1.61f),V(2.66f,.5f,.12f));
                }
                for(int k=0;k<10;k++)m.Box(k%2==0?sand:j==variant?ruby:enamel,
                    V(x,2.93f,z-1.62f+k*.36f),V(3.04f,.084f,.36f),0,s*11);
                Lantern(m,3.49f*s,2.26f,z);
            }
        }
        Festoon(m,variant);
    }
    static void Festoon(StreetMesh m,int variant){
        for(int j=0;j<16;j++){
            Vector3 Point(float u)=>V((u-8)*.5f,5.13f+.016f*(u-8)*(u-8),2+variant*3);
            m.Rod(iron,Point(j),Point(j+1),.023f);
            m.Orb(j%3==0?new Color(1.9f,.16f,.08f):bulb,Point(j)-Vector3.up*.067f,V(.105f,.134f,.105f));
        }
    }
    static void Theatre(StreetMesh m,int variant){
        for(int s=-1;s<=1;s+=2){
            var facade=variant==0?clay:lapis;
            m.Box(facade,V(5.3f*s,4,4),V(3.2f,8,8));
            m.Box(iron,V(3.03f*s,.085f,4),V(1.68f,.17f,8));
            for(int j=0;j<4;j++){
                float z=1+2*j;
                m.Box(iron,V(3.66f*s,1.61f,z),V(.11f,2.7f,1.81f));
                m.Box(j%2==0?ruby:enamel,V(3.58f*s,1.61f,z),V(.066f,2.36f,1.57f));
                m.Box(brass,V(3.53f*s,1.65f,z),V(.038f,.85f,.85f),45);
                m.Box(sand,V(3.5f*s,1.65f,z),V(.033f,.67f,.67f));
                for(int b=0;b<2;b++){
                    float y=4.46f+b*1.85f;
                    m.Box(iron,V(3.64f*s,y,z),V(.18f,1.54f,1.31f));
                    for(int t=-1;t<=1;t+=2)
                        m.Box((j+b+variant)%3==0?bulb:glass.linear,V(3.51f*s,y,z+t*.293f),V(.1f,1.37f,.54f));
                    m.Box(sand,V(3.48f*s,y-.79f,z),V(.42f,.11f,1.62f));
                }
            }
            // Streamlined cinema marquee with stepped fins and rows of bulbs.
            m.Box(cedar,V(3*s,3.14f,4),V(1.67f,.51f,7.88f));
            for(int row=-1;row<=1;row++){
                m.Box(row==0?ruby:brass,V(2.13f*s,3.14f+row*.21f,4),V(.13f,.14f,7.91f));
                if(row!=0)for(int j=0;j<22;j++)m.Box(bulb,V(s*2.045f,3.14f+row*.21f,.23f+.356f*j),V(.068f,.068f,.068f));
            }
            for(int k=-2;k<=2;k++){
                float h=4-.65f*Mathf.Abs(k);
                m.Box(k%2==0?ruby:brass,V(s*2.69f,3.4f+h/2,4+k*.24f),V(1.14f,h,.24f));
                m.Box(bulb,V(s*2.1f,3.4f+h/2,4+k*.24f),V(.07f,h-.28f,.06f));
            }
            Planter(m,s*2.62f,.17f,.71f,variant);
            Planter(m,s*2.62f,.17f,7.21f,variant+1);
        }
        Festoon(m,variant);
    }
    readonly Transform[] holidayLights=new Transform[3];
    void Decorations(){
        for(int i=0;i<holidayLights.Length;i++){
            bool active=!ready&&run.Festival&&holiday==i+1;
            if(active&&!holidayLights[i]){
                var m=new StreetMesh();
                for(int s=-1;s<=1;s+=2)for(int j=0;j<8;j++){
                    var p=V(s*2.15f,2.38f,4+8*j);
                    m.Rod(brass,p+V(0,.15f,0),p+V(s*.5f,1.05f,0),.026f);
                    if(i==0){
                        for(int k=0;k<6;k++){
                            float a=k*Mathf.PI/3;
                            m.Orb(k%2==0?roseGold:ruby,p+V(.15f*Mathf.Cos(a),.15f*Mathf.Sin(a),0),V(.18f,.18f,.1f));
                        }
                        m.Orb(bulb,p,V(.18f,.18f,.18f));
                    }else if(i==1){
                        m.Orb(ruby,p,V(.44f,.42f,.42f));
                        for(int k=-1;k<=1;k++)m.Box(brass,p+V(.062f*k,.22f,0),V(.059f,.14f,.07f),0,-k*24);
                        m.Orb(roseGold,p+V(-.065f,.08f,-.175f),V(.072f,.1f,.04f));
                    }else{
                        m.Box(bulb,p,V(.24f,.41f,.24f));
                        for(int k=-1;k<=1;k+=2){
                            m.Box(brass,p+V(0,.22f*k,0),V(.33f,.068f,.33f));
                            m.Box(lapis,p+V(.13f*k,0,-.13f),V(.032f,.41f,.032f));
                        }
                        m.Box(brass,p+V(0,.32f,0),V(.27f,.16f,.27f),0,0,.2f);
                    }
                }
                var root=holidayLights[i]=Group("Festival ornaments",transform,Vector3.zero);
                var mesh=m.Bake("Seasonal lanterns");
                var finish=Cast.Paint(Color.white);
                for(int n=0;n<2;n++)ShowMesh(root,mesh,Vector3.zero,finish);
            }
            if(!holidayLights[i])continue;
            holidayLights[i].gameObject.SetActive(active);
            if(!active)continue;
            for(int n=0;n<2;n++){
                var node=holidayLights[i].GetChild(n);
                node.gameObject.SetActive(road[n].gameObject.activeSelf);
                node.position=road[n].position+Vector3.up*(.055f*Mathf.Sin(run.Time*2));
            }
        }
    }
    void BuildFestivalProps(){
        var crate=new StreetMesh();var drums=new StreetMesh();
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<4;j++){
                crate.Box(j%2==0?clay:cedar,V(0,.1f+.137f*j,s*.32f),V(.91f,.115f,.044f));
                crate.Box(cedar,V(.44f*s,.1f+.137f*j,0),V(.045f,.115f,.64f));
            }
            for(int b=-1;b<=1;b+=2)
                crate.Box(sand,V(s*.4f,.3f,b*.35f),V(.072f,.56f,.041f));
            for(int j=0;j<5;j++)crate.Orb(j%2==0?ruby:amber.linear,V((j-2)*.17f,.589f,s*.123f),V(.192f,.22f,.211f));
            float x=s*.226f;
            for(int j=0;j<14;j++){
                float a=j*Mathf.PI/7;
                var p=V(x+.211f*Mathf.Cos(a),.432f,.211f*Mathf.Sin(a));
                drums.Box(amber.linear,p,V(.062f,.84f,.099f),0,0,1);
                for(int b=-1;b<=1;b+=2)drums.Box(sand,p+Vector3.up*(b*.19f),V(.076f,.107f,.112f));
            }
            drums.Orb(iron,V(x,.852f,0),V(.49f,.081f,.49f));
            drums.Orb(iron,V(x,.041f,0),V(.49f,.081f,.49f));
        }
        var finish=Cast.Paint(Color.white);
        Register(Kind.Crate,ShowMesh(transform,crate.Bake("Fruit crate"),Vector3.zero,finish));
        Register(Kind.Drums,ShowMesh(transform,drums.Bake("Reflective drums"),Vector3.zero,finish));
    }
}
}
