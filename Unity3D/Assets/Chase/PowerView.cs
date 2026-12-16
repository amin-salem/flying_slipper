using UnityEngine;
using static Tehran.StreetMesh;

namespace Tehran {
public sealed partial class ChaseGame {
    readonly Transform[] pickups=new Transform[Run.PowerCount],effects=new Transform[Run.PowerCount];
    readonly int[] progress=new int[Run.PowerCount];
    static readonly string[] powerNames={"ﺎﺑﺮﻨﻫﺁ","ﮏﻨﮐﺩﺎﺑ","ﯽﺘﺸﭘ","ﺖﯿﮑﺳﺍ","ﯽﯾﻼﻃ ﯽﯾﺎﭙﻣﺩ","ﺮﺑﺍﺮﺑﻭﺩ ﺯﺎﯿﺘﻣﺍ","ﻝﺎﺒﺗﻮﻓ"};
    static readonly Color[] tints={Paint(0x55ecff),Paint(0xffcb22),Paint(0xff7970),Paint(0x67f5c2),
        Paint(0xffa732),Paint(0xffee82),Paint(0xcbbaff)};
    Transform tether;
    readonly Transform[] blades=new Transform[2],trails=new Transform[6];
    void BuildPowers(){
        tether=Box(transform,gold,Vector3.zero,Vector3.one);
        blades[0]=details["Roller"];
        blades[1]=Instantiate(blades[0],transform);
        for(int j=0;j<trails.Length;j++)trails[j]=Box(transform,gold,Vector3.zero,Vector3.one);
        for(int i=0;i<Run.PowerCount;i++){
            Power p=(Power)i;
            progress[i]=Mathf.Clamp(PlayerPrefs.GetInt("pickup."+p,0),0,8);
            Transform token=details[p.ToString()];
            pickups[i]=token;effects[i]=Instantiate(token,transform);
            token.gameObject.SetActive(false);effects[i].gameObject.SetActive(false);
        }
    }
    Color prizeHue;
    void CollectFeedback(Power p){
        prizeHue=tints[(int)p];
        progress[(int)p]=run.Collected(p);
        PlayerPrefs.SetInt("pickup."+p,run.Collected(p));
        sparkle=run.Time;burst=V(run.X,run.Ground+run.Height+.95f,0);
        if(clips[Cue.Clear])sounds.PlayOneShot(clips[Cue.Clear],.7f);
    }
    void Gear(Vector3 root,float t){
        bool visible=!ready&&run.Alive;
        bool skate=visible&&run.Active(Power.Skates);
        for(int j=0;j<2;j++){
            var frame=blades[j];frame.gameObject.SetActive(skate);
            if(!skate)continue;
            var ankle=ali[j==0?"Foot-1":"Foot1"];
            frame.rotation=ankle.rotation*Quaternion.Inverse(flatFeet[j]);
            frame.position=ankle.position+frame.rotation*V(0,-.15f,-.044f);
        }
        tether.gameObject.SetActive(visible&&run.Flying);
        if(tether.gameObject.activeSelf){
            var hand=ali["Hand1"].position;
            var point=effects[(int)Power.Balloon].TransformPoint(V(.06f,-.5f,0));
            tether.position=(hand+point)*.5f;
            tether.rotation=Quaternion.FromToRotation(Vector3.up,point-hand);
            tether.localScale=V(.013f,(point-hand).magnitude,.013f);
        }
        for(int i=0;i<trails.Length;i++){
            var trail=trails[i];
            trail.gameObject.SetActive(visible&&(skate||run.Active(Power.Slipper)));
            if(!trail.gameObject.activeSelf)continue;
            float u=Mathf.Repeat(i/6f+t*2.7f,1);
            trail.position=root+V((i%2==0?1:-1)*(.25f+u*.36f),.14f+u*(skate?.2f:1.2f),-u*1.6f);
            trail.localScale=V(.034f,.034f,skate?.63f:.12f)*(1-u);
        }
    }
    void DrawPowers(){
        float t=run.Time;
        Vector3 root=V(run.X,run.Ground+run.Height,0);
        for(int i=0;i<Run.PowerCount;i++){
            var p=(Power)i;
            var token=pickups[i];var fx=effects[i];
            Pickup drop=null;
            foreach(var d in run.Drops)if(d.Type==p&&!d.Done&&d.At-run.Distance<37)drop=d;
            bool visible=!ready&&run.Alive;
            token.gameObject.SetActive(visible&&drop!=null);
            if(token.gameObject.activeSelf){
                float spin=p==Power.Skates?56:p==Power.Slipper?-24:0;
                float deck=run.OnBranch&&drop.At-run.Distance<15?Run.Deck((float)(drop.At%Run.Span)):0;
                token.position=V(drop.Lane*Run.Width,Course.Floor(drop.At)+deck+(p==Power.Football?.54f:.87f)+.115f*Mathf.Sin(t*4),(float)(drop.At-run.Distance));
                float rhythm=t*3+i*.72f;
                float tumble=p==Power.Football?-t*152:p==Power.Skates?12*Mathf.Sin(rhythm):0;
                float pickupYaw=p==Power.Star?110*t:spin+32*Mathf.Sin(rhythm);
                token.rotation=Quaternion.Euler(tumble,pickupYaw,(p==Power.Balloon?6:14)*Mathf.Cos(rhythm));
                if(p==Power.Football)token.position+=Vector3.up*.29f-token.rotation*Vector3.up*.275f;
                token.localScale=Vector3.one*(p==Power.Football?.55f:1.13f);
            }
            fx.gameObject.SetActive(visible&&p!=Power.Skates&&(run.Active(p)||(p==Power.Cushion&&run.BurstTime>0)));
            if(!fx.gameObject.activeSelf)continue;
            Vector3 offset=Vector3.zero;
            float size=.54f,yaw=0,roll=0,pitch=0;
            switch(p){
                case Power.Magnet:
                    offset=V(-.52f,.96f+.12f*Mathf.Sin(t*9),-.22f);roll=-38+14*Mathf.Sin(t*9);break;
                case Power.Balloon:
                    offset=V(.26f*Mathf.Sin(t*3),2.03f,0);size=1.42f;roll=-13*Mathf.Sin(t*3);break;
                case Power.Cushion:
                    offset=V(.61f+.07f*Mathf.Sin(t*4),.84f,-.15f*Mathf.Cos(t*4));
                    yaw=22*Mathf.Sin(t*4);size=.68f;
                    if(run.BurstTime>0){float u=run.BurstTime/.42f;size=2.4f*u;roll=360*u;}
                    break;
                case Power.Slipper:
                    offset=V(.85f*Mathf.Cos(t*7),.67f+.44f*Mathf.Sin(t*4),.83f*Mathf.Sin(t*7));roll=t*360;size=.8f;break;
                case Power.Star:
                    offset=V(.66f,1.66f+.12f*Mathf.Sin(t*6),0);roll=-t*156;size=.72f+.12f*Mathf.Sin(t*8);break;
                case Power.Football:
                    size=.34f;pitch=t*540;
                    offset=V(-.27f,.26f*Mathf.Abs(Mathf.Sin(t*9)),.46f);
                    if(run.Target!=null){
                        var m=run.Target;float u=run.Kick;
                        var end=V(m.Lane*Run.Width,Course.Floor(m.At)+.49f,(float)(m.At-run.Distance));
                        offset=Vector3.Lerp(V(run.KickX,run.KickY,.41f),end,u)-root+Vector3.up*(4.4f*u*(1-u));
                    }
                    break;
            }
            fx.position=root+offset;fx.rotation=Quaternion.Euler(pitch,yaw,roll);fx.localScale=Vector3.one*size;
        }
        Gear(root,t);
    }
    void Timers(float top){
        if(Event.current.type!=EventType.Repaint)return;
        if(lettering==null)lettering=new GUIStyle{font=text.font,alignment=TextAnchor.MiddleCenter,wordWrap=false};
        int row=0;
        for(int i=0;i<Run.PowerCount;i++){
            var p=(Power)i;
            if(!run.Active(p))continue;
            float y=top+57+row++*36;
            Round(new Rect(6,y,142,33),navy,10);
            Prize(i,22,y+14,25);
            Letter(new Rect(33,y,113,26),Digits(Mathf.CeilToInt(run.Left(p)))+"   "+powerNames[i]+"  • "+Digits(run.Level(p)),12,cream);
            Round(new Rect(14,y+26,126*run.Left(p)/run.Duration(p),4),run.Left(p)<1?red:tints[i],2);
        }
    }
}
}
