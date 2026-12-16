using UnityEngine;
namespace Tehran {
public sealed partial class ChaseGame {
using UnityEngine;
namespace Tehran {
public sealed partial class ChaseGame {
    bool Directing=>ready&&clubPage==ScreenPage.Episode;
    readonly Transform[] sets=new Transform[5],objects=new Transform[5];
    Transform brokenPane,teaGlass,bookCover;
    Material porcelain;
    float sceneBeat;
    void SetEpisode(int id){
        if(!porcelain)porcelain=Cast.Paint(new Color(1,.92f,.72f));
        if(!sets[id]){
            var root=sets[id]=Group("Episode "+id,yard,Vector3.zero);
            if(id==0){
                var frame=Group("Neighbour window",root,V(.49f,1.31f,-.46f));
                for(int s=-1;s<=1;s+=2){
                    Box(frame,teal,V(.38f*s,0,0),V(.06f,.79f,.09f));
                    Box(frame,teal,V(0,.37f*s,0),V(.82f,.06f,.09f));
                }
                Box(frame,gold,V(0,0,0),V(.034f,.71f,.05f));
                Box(frame,gold,V(0,0,0),V(.72f,.035f,.055f));
                brokenPane=Group("Cracks",frame,V(.14f,-.1f,-.05f));
                for(int j=0;j<6;j++){
                    var spoke=Group("Fracture",brokenPane,Vector3.zero);
                    spoke.localRotation=Quaternion.Euler(0,0,60*j+10);
                    Box(spoke,porcelain,V(0,.063f,0),V(.013f,.14f,.014f));
                    Box(spoke,porcelain,V(.021f,.164f,0),V(.01f,.096f,.01f)).localRotation=Quaternion.Euler(0,0,-28);
                }
                objects[id]=Instantiate(ball,root);
                objects[id].gameObject.SetActive(true);
            }else if(id==1||id==4){
                var page=objects[id]=Group("School book",root,Vector3.zero);
                Box(page,teal,Vector3.zero,V(.52f,.67f,.05f));
                Box(page,porcelain,V(0,0,-.035f),V(.48f,.63f,.033f));
                for(int j=0;j<7;j++){
                    Box(page,ink,V(.03f,.21f-.069f*j,-.056f),V(.35f,.004f,.003f));
                    if(id==1)Box(page,j==2?scarlet:teal,V(-.16f,.24f-.069f*j,-.057f),V(.057f,.036f,.007f));
                }
                if(id==4){
                    bookCover=Group("Hinge",page,V(.25f,0,-.067f));
                    Box(bookCover,scarlet,V(-.25f,0,0),V(.5f,.66f,.02f));
                    Box(bookCover,gold,V(-.25f,.12f,-.02f),V(.27f,.12f,.021f));
                }
            }else if(id==2){
                var tray=objects[id]=Group("Tea tray",root,Vector3.zero);
                Oval(tray,gold,Vector3.zero,V(.79f,.042f,.52f));
                for(int j=-1;j<=1;j++){
                    var cup=Group("Tea",tray,V(.23f*j,.03f,0));
                    if(j==1)teaGlass=cup;
                    Oval(cup,porcelain,V(0,.078f,0),V(.16f,.19f,.16f));
                    Oval(cup,ink,V(0,.149f,0),V(.13f,.017f,.13f));
                    Oval(cup,porcelain,V(.083f,.085f,0),V(.074f,.084f,.032f));
                }
            }else{
                objects[id]=Instantiate(props[1],root);
                objects[id].gameObject.SetActive(true);
                objects[id].localScale=Vector3.one*1.6f;
            }
        }
        sets[id].gameObject.SetActive(true);
        ball.gameObject.SetActive(false);sceneBeat=-1;
    }
    void ClearEpisode(){
        if(sets[chapter])sets[chapter].gameObject.SetActive(false);
        ball.gameObject.SetActive(true);
        voice.Stop();
    }
    void EpisodePose(){
        float t=Mathf.Max(0,Time.unscaledTime-sceneStart);
        bool Crossed(float at)=>sceneBeat<at&&t>=at;
        if(Crossed(.25f))sounds.PlayOneShot(bank[chapter==0?"Kick":chapter==3?"RemoteClick":"Skid"],.44f);
        if(Crossed(.93f))sounds.PlayOneShot(bank[chapter==2?"Splash":chapter==0?"Thump":"Tile"],.53f);
        if(Crossed(1.34f)&&dialogueOn){
            Line take=Run.Address(chapter==3?Line.Remote:chapter==2?Line.Close:Line.Quick,locker.Runner);
            if(recordedLines.Contains(take)){voice.clip=phrases[take];voice.pitch=1;voice.volume=.8f;voice.Play();}
        }
        sceneBeat=t;
        float fly=Mathf.Clamp01((t-.25f)/.68f),shock=Cinematics.Pulse(t-.91f,.69f);
        float reveal=Ease(t,.92f,1.58f),turnBack=Ease(t,1.52f,2.1f);
        float settle=Ease(t,2.29f,3.16f),panic=Cinematics.Pulse(t-1.6f,1.14f);
        var item=objects[chapter];
        float rise=4*fly*(1-fly);
        item.localPosition=V(.23f,1.12f+.25f*rise-.43f*reveal,-.82f);
        item.localRotation=Quaternion.Euler(-9+24*rise,18-27*fly,7*Mathf.Sin(3*t));
        if(chapter==0){
            float rebound=Ease(t,.93f,1.55f);
            item.localPosition=Vector3.Lerp(BallStart,V(.61f,1.07f,-.72f),fly)+V(-.27f*rebound,.37f*rise-rebound,.16f*rebound);
            item.localRotation=Quaternion.Euler(-380*fly,0,0);
            brokenPane.gameObject.SetActive(t>=.93f);
        }else if(chapter==2){
            item.localRotation=Quaternion.Euler(-14,0,-29*shock);
            teaGlass.localPosition=V(.23f+.31f*reveal,.03f+.25f*shock-.69f*reveal,0);
            teaGlass.localRotation=Quaternion.Euler(0,0,-96*reveal);
        }else if(chapter==3)item.localRotation=Quaternion.Euler(-14,12+360*fly,26*rise);
        else if(chapter==4)bookCover.localRotation=Quaternion.Euler(0,-153*fly,0);
        RestLeg(0,V(-.34f,.164f,-.012f)+V(.13f,.24f,-.37f)*(chapter==0?rise:0));
        ali["Chest"].Rotate(-13*shock+8*panic,29*turnBack-42*settle,7*panic);
        ali["Head"].Rotate(17*rise-18*shock,-29*fly+82*turnBack-52*settle,9*panic);
        ali.Express(t,shock+panic,4*t,.8f,.42f*panic,turnBack*.37f);
        for(int j=0;j<2;j++){
            float side=j==0?-1:1;
            Aim(ali[arms[j]],V(side,.23f,.18f),panic);
            Aim(ali[j==0?"Lower-1":"Lower1"],V(.2f*side,.89f,.44f),panic);
            var adult=parents[j];
            float scold=Cinematics.Pulse(t-1.14f-.23f*j,1.17f);
            adult["Chest"].Rotate(-11*shock+9*scold,0,side*7*scold);
            adult["Head"].Rotate(8*shock-16*scold,side*22*reveal,-side*7*scold);
            adult[j==0?"Arm-1":"Arm1"].Rotate(Vector3.right,-36*scold,Space.World);
            adult.Express(t,.76f*reveal+.24f*scold,3*t,0,(chapter==2||chapter==3?1:0)==j?speech:0,1);
        }
        float focusX=chapter==0?.33f:.17f;
        float angle=stableCamera?0:(chapter%2==0?1:-1)*.34f*turnBack;
        float distance=stableCamera?5.8f:Mathf.Lerp(2.94f,6.35f,reveal)-.92f*settle;
        view.transform.position=V(angle,1.54f+.25f*reveal,-distance);
        view.transform.LookAt(V(Mathf.Lerp(focusX,0,reveal),1.04f+.13f*reveal,.12f));
        view.fieldOfView=Mathf.Max(43,2*Mathf.Atan(.207f/Mathf.Max(.3f,view.aspect))*Mathf.Rad2Deg);
    }
    void EpisodeOverlay(float top,float bottom){
        var back=new Rect(336,top+3,47,47);
        Pill(back);Letter(back,">",24,Color.white);
        if(GUI.Button(back,GUIContent.none,GUIStyle.none)){BackClub();return;}
        Badge(new Rect(69,top+3,248,46),episodes[chapter],21);
        var panel=new Rect(16,bottom-211,368,190);
        Card(panel);
        Letter(new Rect(32,panel.y+10,336,38),setups[chapter],17,navy);
        Letter(new Rect(32,panel.y+48,336,32),targets[chapter],19,sea);
        Letter(new Rect(32,panel.y+79,336,28),(club.episodes&(1<<chapter))==0?"ﯽﮕﻧﺭ ﺦﻧ ۱۰  •  ﻝﻭﺍ ﻩﺰﯾﺎﺟ":"ﯼﺍﻩﺩﺮﺑ ﺍﺭ ﻪﺼﻗ ﻦﯾﺍ",14,navy);
        if(Tile(new Rect(43,panel.y+114,314,52),"ﻦﮐ ﺭﺍﺮﻓ",22,red))PlayClub(chapter,false,false);
    }
}
}
