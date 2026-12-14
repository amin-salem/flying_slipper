using UnityEngine;
using static Tehran.StreetMesh;

namespace Tehran {
public sealed partial class ChaseGame {
    static readonly Color ivory=Paint(0xffedc4),mint=Paint(0x2aaba1),cherry=Paint(0xd53626),
        amber=Paint(0xffaf19),tan=Paint(0xc57844),skin=Paint(0xea9b64),glass=Paint(0x385779);
    static void Sedan(StreetMesh m,bool paykan){
        float length=paykan?2.96f:2.62f;
        var body=paykan?ivory:Paint(0x76b7e5);
        m.Box(body,V(0,.41f,0),V(1.09f,.47f,length),taper:.97f);
        m.Box(body,V(0,.65f,.03f),V(1.05f,.09f,length-.11f),taper:.91f);
        m.Box(glass,V(0,.86f,.08f),V(1,.41f,length*.64f),taper:paykan?.79f:.73f);
        m.Box(body,V(0,1.08f,.08f),V(.83f,.075f,length*.52f),taper:.92f);
        for(int side=-1;side<=1;side+=2){
            float z=side*length*.5f;
            m.Box(paykan?Chrome:Asphalt,V(0,.286f,z),V(1.12f,.1f,.11f));
            m.Box(Asphalt,V(0,.48f,z),V(.64f,.18f,.035f));
            for(int j=-1;j<=1;j++){
                if(side<0)m.Box(Chrome,V(0,.49f+j*.045f,z-.024f),V(.56f,.014f,.02f));
            }
            m.Box(ivory,V(0,.36f,z+side*.026f),V(.29f,.08f,.024f));
            m.Box(glass,V(-.12f,.36f,z+side*.041f),V(.046f,.075f,.01f));
            m.Box(body,V(side*.455f,.86f,.1f),V(.05f,.43f,.07f),roll:side*14);
            m.Box(Asphalt,V(side*.54f,.43f,0),V(.022f,.036f,length*.96f));
            m.Box(body,V(side*.559f,.76f,-.5f),V(.13f,.073f,.09f));
            foreach(int j in new[]{-1,1}){
                m.Wheel(V(side*.49f,.216f,j*length*.32f),.218f,.146f,false);
                var light=side<0?Paint(0xffec94):cherry;
                if(paykan&&side<0)m.Orb(light,V(j*.412f,.49f,z),V(.16f,.16f,.08f));
                else m.Box(light,V(j*.414f,.496f,z),V(.208f,.125f,.05f));
                m.Box(amber,V(j*.474f,.392f,z),V(.079f,.045f,.055f));
                m.Box(Chrome,V(side*.54f,.57f,j*.39f),V(.024f,.026f,.12f));
            }
        }
    }
    static void Person(StreetMesh m,bool riding,bool bike){
        float waist=riding?.84f:.75f;
        var coat=riding?(bike?mint:cherry):Paint(0x4d83bb);
        m.Box(coat,V(0,waist+.2f,0),V(.42f,.51f,.31f),riding? -14:0,taper:.88f);
        float faceZ=riding?-.11f:0;
        var head=V(0,waist+.595f,faceZ);
        m.Orb(skin,head,V(.35f,.392f,.345f));
        m.Orb(riding?amber:ivory,head+V(0,.135f,.008f),V(.392f,.225f,.39f));
        m.Box(riding?glass:mint,head+V(0,.08f,-.163f),V(.36f,.04f,.134f));
        m.Orb(Asphalt,head+V(0,-.076f,-.154f),V(.19f,.054f,.048f));
        for(int s=-1;s<=1;s+=2){
            m.Orb(Asphalt,head+V(s*.072f,.006f,-.158f),V(.03f,.043f,.025f));
            var knee=V(.158f*s,waist-.305f,riding?-.24f:0);
            var foot=V(s*.15f,riding?.269f:.071f,riding?.05f:-.04f);
            m.Rod(Asphalt,V(s*.122f,waist,0),knee,.148f);
            m.Rod(Asphalt,knee,foot,.13f);m.Orb(Asphalt,foot,V(.183f,.135f,.282f));
            var hand=V(.26f*s,waist+.135f,riding?-.395f:-.26f);
            var elbow=V(.275f*s,waist+.17f,-.136f);
            m.Rod(coat,V(.16f*s,waist+.38f,faceZ),elbow,.128f);
            m.Rod(skin,elbow,hand,.089f);m.Orb(skin,hand,Vector3.one*.109f);
        }
        if(!riding){
            m.Box(tan,V(0,.83f,-.29f),V(.6f,.166f,.35f));
            for(int j=-2;j<=2;j++)m.Orb(j%2==0?amber:cherry,V(j*.109f,.94f,-.29f),Vector3.one*.119f);
        }
    }
    static void TwoWheeler(StreetMesh m,bool bike){
        var frame=bike?mint:cherry;
        var front=V(0,.266f,-.525f);var back=V(0,.266f,.525f);
        var saddle=V(0,.784f,.082f);var bar=V(0,.962f,-.39f);var hub=V(0,.32f,0);
        m.Rod(frame,front,bar,.059f);m.Rod(frame,back,saddle,.053f);
        m.Rod(frame,saddle,hub,.054f);m.Rod(frame,hub,bar,.057f);
        m.Rod(Asphalt,back,hub,.05f);m.Box(Asphalt,bar,V(.64f,.042f,.05f));
        m.Box(Asphalt,saddle,V(.214f,.067f,bike?.24f:.61f));
        if(!bike){
            m.Orb(frame,V(0,.674f,-.16f),V(.34f,.286f,.53f));
            m.Box(Chrome,V(0,.449f,0),V(.31f,.29f,.42f));
            m.Orb(ivory,V(0,.779f,-.497f),V(.212f,.207f,.15f));
            m.Box(cherry,V(0,.626f,.489f),V(.29f,.18f,.25f));
        }
        Person(m,true,bike);
    }
    static void MarketCart(StreetMesh m){
        for(int s=-1;s<=1;s+=2)m.Wheel(V(.48f*s,.263f,0),.264f,.078f,true);
        m.Box(mint,V(0,.541f,0),V(.94f,.275f,1.43f));
        for(int j=0;j<3;j++){
            float z=(j-1)*.46f;
            m.Box(tan,V(0,.743f,z),V(.97f,.18f,.437f),taper:1.04f);
            for(int x=-2;x<=2;x++)for(int k=-1;k<=1;k++)
                m.Orb(j==0?amber:j==1?cherry:Paint(0x71bb49),V(.17f*x,.866f+.045f*(2-Mathf.Abs(x)),z+k*.13f),Vector3.one*.16f);
        }
    }
    static void Barrier(StreetMesh m){
        for(int s=-1;s<=1;s+=2){
            m.Box(Asphalt,V(.41f*s,.05f,0),V(.196f,.1f,.481f));
            m.Box(amber,V(.41f*s,.406f,0),V(.107f,.75f,.108f));
            m.Orb(amber,V(.41f*s,.801f,0),Vector3.one*.12f);
        }
        m.Box(ivory,V(0,.523f,0),V(1.104f,.338f,.132f));
        for(int j=-2;j<=2;j++)m.Box(cherry,V(.204f*j,.523f,-.071f),V(.109f,.304f,.02f),roll:-24);
    }
    static Mesh Model(Kind kind){
        var m=new StreetMesh();
        switch(kind){
            case Kind.Paykan:case Kind.Pride:Sedan(m,kind==Kind.Paykan);break;
            case Kind.Motorcycle:case Kind.Bike:TwoWheeler(m,kind==Kind.Bike);break;
            case Kind.Cart:MarketCart(m);break;
            case Kind.Vendor:Person(m,false,false);break;
            case Kind.Barrier:Barrier(m);break;
            default:throw new System.ArgumentException(kind.ToString());
        }
        return m.Bake(kind.ToString());
    }
}
}
