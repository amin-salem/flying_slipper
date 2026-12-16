using UnityEngine;
namespace Tehran {
public sealed partial class ChaseGame {
    const string CoachKey="coach.v1";
    static readonly Move[] lesson={Move.Right,Move.Left,Move.Jump,Move.Slide};
    static readonly string[] instructions80={
        "ﯽﻫﺪﺑ ﯽﻟﺎﺧﺎﺟ ﺎﺗ ﺶﮑﺑ ﺖﺳﺍﺭ ﻪﺑ","ﺩﺮﮔﺮﺑ ﻭ ﺶﮑﺑ ﭗﭼ ﻪﺑ","ﺶﮑﺑ ﻻﺎﺑ ﻪﺑ ﺵﺮﭘ ﯼﺍﺮﺑ","ﺶﮑﺑ ﻦﯿﯾﺎﭘ ﻪﺑ ﻥﺩﺭﻮﺧ ﺮﺳ ﯼﺍﺮﺑ"};
    int coachStep=-1;
    float coachGood,coachRetry;
    bool coachReplay;
    void Teach(bool replay){
        coachReplay=replay;coachStep=0;coachGood=coachRetry=0;tracking=false;
    }
    void LeaveCoach(){
        coachStep=-1;tracking=false;
        if(coachReplay)return;
        PlayerPrefs.SetInt(CoachKey,1);PlayerPrefs.Save();
        Begin();
    }
    void CoachTick(){
        if(Input.GetKeyDown(KeyCode.Escape)){LeaveCoach();return;}
        if(coachStep>=lesson.Length||Time.unscaledTime<coachGood)return;
        if(Input.touchCount>0){
            var t=Input.GetTouch(0);
            if(t.phase==TouchPhase.Canceled){tracking=false;return;}
            CoachDrag(t.fingerId,t.position,t.phase==TouchPhase.Began,t.phase==TouchPhase.Ended);
        }else if(Input.GetMouseButton(0)||Input.GetMouseButtonUp(0))
            CoachDrag(-1,Input.mousePosition,Input.GetMouseButtonDown(0),Input.GetMouseButtonUp(0));
    }
    void CoachDrag(int id,Vector2 point,bool down,bool up){
        if(down){tracking=true;finger=id;origin=point;}
        if(!tracking||finger!=id)return;
        var action=Run.Drag(ref origin.x,ref origin.y,point.x,point.y,Screen.width*(sensitive?.78f:1),null);
        if(action.HasValue){
            tracking=false;
            if(action==lesson[coachStep]){
                coachStep++;coachGood=Time.unscaledTime+.55f;coachRetry=0;
                if(fxOn&&clips[Cue.Coin])sounds.PlayOneShot(clips[Cue.Coin],.4f);
            }else coachRetry=Time.unscaledTime+.75f;
        }
        if(up)tracking=false;
    }
    void CoachCard(float top,float bottom){
        float y=(top+bottom-470)*.5f;
        Round(new Rect(-100,top-150,600,bottom-top+300),navy,0);
        Card(new Rect(20,y,360,470));
        bool done=coachStep==4,good=Time.unscaledTime<coachGood;
        int n=good?coachStep-1:Mathf.Min(3,coachStep);
        Letter(new Rect(26,y+16,348,49),done?"!ﯼﺍﻩﺩﺎﻣﺁ":"ﺭﺍﺮﻓ ﻦﯾﺮﻤﺗ",25,navy);
        for(int i=0;i<4;i++)Round(new Rect(284-i*76,y+70,60,7),i<coachStep?sea:honey,3);
        for(int i=-1;i<=1;i++)Round(new Rect(158+i*100,y+102,84,175),navy,20);
        float u=good?1-(coachGood-Time.unscaledTime)/.55f:Mathf.PingPong(Time.unscaledTime*1.35f,1);
        float lane=n==0?u:n==1?1-u:0;
        float lift=n==2?65*Mathf.Sin(u*Mathf.PI):n==3?-35*u:0;
        MenuFace(locker.Runner,200+100*lane,y+200-lift,n==3?66-21*u:66);
        Letter(new Rect(25,y+292,350,48),good?"!ﻦﯾﺮﻓﺁ":done?"ﯽﺘﻓﺮﮔ ﺩﺎﯾ ﺍﺭ ﺖﮐﺮﺣ ﺭﺎﻬﭼ ﺮﻫ":instructions80[n],19,navy);
        Letter(new Rect(25,y+341,350,30),Time.unscaledTime<coachRetry?"ﻦﮐ ﻥﺎﺤﺘﻣﺍ ﻩﺭﺎﺑﻭﺩ ﺍﺭ ﺖﮐﺮﺣ ﺖﻬﺟ":done?"ﺖﺳﺍ ﻪﻘﺑﺎﺴﻣ ﺖﻗﻭ":"ﺶﮑﺑ ﺖﺸﮕﻧﺍ ﻪﺤﻔﺻ ﯼﻭﺭ",15,sea);
        if(Tile(new Rect(70,y+390,260,52),done?(coachReplay?"ﺖﺸﮔﺯﺎﺑ":"ﯼﺯﺎﺑ ﻉﻭﺮﺷ"):"ﻦﯾﺮﻤﺗ ﻥﺩﺮﮐ ﺩﺭ",18,done?red:sea))LeaveCoach();
    }
}
}
