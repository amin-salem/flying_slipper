using System;

namespace Tehran {
public enum Line { Wait, Remote, Quick, Close, Shoes, Pause, Dinner, Breath }
public enum Finale { LostSlipper, FreezeFrame, DinnerBell }
public enum Visit { Mum, Dad, Relay }

public sealed class Pursuer {
    public float Pressure {get;private set;}=1;
    public float Energy {get;private set;}=1;
    public float Track {get;private set;}
    public float Cycle {get;private set;}
    readonly bool mum;
    bool resting;
    public float WrongFoot {get;private set;}
    public float Vault {get;private set;}
    public float Duck {get;private set;}
    public float Position {get;private set;}
    public float Gap=>1.65f+5.25f*(1-Pressure)+(mum?0:.22f)+WrongFoot*1.12f;
    float fooled,overshoot;
    public void Feint(int side){
        fooled=mum?.64f:.92f;
        overshoot=side*Run.Width;
    }
    // Read the street at this parent's feet, including markers already passed by Ali.
    public void Navigate(Run r,float dt){
        int side=mum?1:-1;
        float target=Math.Clamp(Track*.74f+side*.91f,-1.62f,1.62f);
        float vault=0,duck=0;
        if(Pressure>0&&r.Alive){
            double at=r.Distance-Gap;
            float range=Math.Max(3.1f,r.Speed*.4f);
            foreach(var m in r.Items){
                if(m.Removed||m.Kind==Kind.Coin)continue;
                float z=(float)(m.At-at);
                if(z< -range-2||z>range+2)continue;
                float approach=1-Motion.Ease(0,range,Math.Max(0,Math.Abs(z)-Course.Depth(m.Kind)));
                if(m.Kind==Kind.Gap)vault=Math.Max(vault,approach*.77f);
                else if(m.Kind==Kind.Truck)target+=(side*Run.Width-target)*approach;
                else if(Course.Overhead(m.Kind))duck=Math.Max(duck,approach);
                else if(Course.LaneHazard(m.Kind)&&Math.Abs(target-m.Lane*Run.Width)<.82f){
                    if(Course.Impact(m.Kind,0,1.1f)){
                        // Funnel behind the open lane with a slight offset for each parent.
                        int mask=0;
                        foreach(var other in r.Items)
                            if(!other.Removed&&other.At==m.At&&Course.LaneHazard(other.Kind))mask|=1<<(other.Lane+1);
                        int lane=(mask&2)==0?0:(mask&1)==0?-1:1;
                        target+=(lane*Run.Width+side*.19f-target)*approach;
                    }else vault=Math.Max(vault,approach*1.04f);
                }
            }
        }
        Position+=(target-Position)*(1-(float)Math.Exp(-dt*22));
        Vault=vault;Duck=duck;
    }
    public Pursuer(bool mother){mum=mother;Position=mum?.91f:-.91f;}
    public void Tick(float dt,float clean,float x,float speed,bool sprint,float caught,float difficulty=0){
        // Mum accelerates hard and tires early. Dad holds the chase longer.
        if(Energy<=.06f)resting=true;
        if(Energy>=.46f)resting=false;
        float start=(mum?1.85f:2.26f)+difficulty*.76f;
        float fade=Math.Clamp((clean-start)/(mum?1.95f:2.5f),0,1);
        float goal=sprint?1:1-fade*fade*(3-2*fade);
        if(resting)goal=0;
        if(caught>0)goal=1;
        float rate=caught>0?3.2f:goal>Pressure?(mum?2.75f:1.75f)*(.66f+.34f*Energy):1.55f;
        Pressure+=Math.Clamp(goal-Pressure,-rate*dt,rate*dt);
        if(caught==0){
            float drain=(mum?.195f:.134f)*(sprint?1.25f:1);
            Energy=Math.Clamp(Energy+dt*(goal>.15f?-drain:(mum?.26f:.19f)),0,1);
        }
        fooled=Math.Max(0,fooled-dt);
        WrongFoot=fooled>0?Cinematics.Pulse((mum?.64f:.92f)-fooled,mum?.64f:.92f):0;
        float aim=x+(overshoot-x)*WrongFoot*.65f;
        Track+=(aim-Track)*dt*(mum?8:4.7f)*(1+.25f*difficulty);
        Cycle+=dt*((mum?1.76f:1.47f)+speed*.044f)*(.87f+.13f*Energy)*(1-caught);
    }
}

public sealed partial class Run {
    public readonly Pursuer Mum=new Pursuer(true),Dad=new Pursuer(false);
    public float Difficulty=>Motion.Ease(160,1050,(float)Distance);
    public float Anger {get;private set;}
    public float Escape {get;private set;}
    public int Dodges {get;private set;}
    int jumpHabit;
    float tendency;
    public float Predict(int parent){
        float momentum=Lane*Width-X;
        float read=parent==0?X+momentum*.93f+tendency*.34f:X+momentum*.37f-tendency*.17f;
        return Math.Clamp(read,-Width,Width);
    }
    void RememberThrow(bool jumped){
        jumpHabit=Math.Clamp(jumpHabit+(jumped?1:-1),-4,4);
        Anger=Math.Min(1,Anger+.12f);
    }
    public int Feints {get;private set;}
    float lastTurn=-1,feintReady;
    int direction;
    void FamilyTurn(int sign){
        if(sign==-direction&&Time-lastTurn>=.055f&&Time-lastTurn<.36f&&Time>=feintReady&&Pursuit>.54f&&WallSide==0&&!Flying){
            Feints++;feintReady=Time+2.6f;
            VisitTime=Math.Max(0,VisitTime-.45f);
            if(Mum.Pressure>.4f)Mum.Feint(direction);
            if(Dad.Pressure>.4f)Dad.Feint(direction);
            Say(Dad.Pressure>=Mum.Pressure?Line.Close:Line.Quick);
        }
        tendency=tendency*.45f+sign*.55f;
        direction=sign;lastTurn=Time;
    }
    public float Pursuit=>Math.Max(Mum.Pressure,Dad.Pressure);
    public Finale Ending {get;private set;}
    public Visit Encounter {get;private set;}
    public int Visits {get;private set;}
    public float VisitTime {get;private set;}
    public Line Reaction {get;private set;}
    public float Caption {get;private set;}
    public event Action<Line> Speak;
    internal void SetCaption(Line line)=>Reaction=line;
    uint familySeed;
    double nextVisit;
    float focusCooldown,slow,quiet;
    public float Focus=>Math.Clamp(Math.Min(slow/.14f,(.38f-slow)/.045f),0,1);
    public float ClockRate=>1-.55f*Focus;
    int Draw(int count){
        familySeed=unchecked(familySeed*1664525u+1013904223u);
        return (int)((familySeed>>8)%(uint)count);
    }
    void InitFamily(){
        familySeed=unchecked((uint)Seed^0xa7504f19u);
        nextVisit=Span*(1+Draw(2))+4+Draw(22);
    }
    void Say(Line line,bool priority=false){
        if(!priority&&quiet>0)return;
        Reaction=line;Caption=1.6f;quiet=2.4f;Speak?.Invoke(line);
    }
    void FamilyTick(float dt){
        Escape=Math.Max(0,Escape-dt);tendency*=Math.Max(0,1-1.1f*dt);
        if(Expanded)Anger=Math.Clamp(Anger+dt*(VisitTime>0?.048f:-.014f),0,1);
        Caption=Math.Max(0,Caption-dt);quiet=Math.Max(0,quiet-dt);
        if(Alive){
            if(Time<=dt)Say(Line.Wait);
            VisitTime=Math.Max(0,VisitTime-dt);
            if(Distance>=nextVisit&&Clean>5&&!Flying){
                Encounter=(Visit)Draw(3);Visits++;
                if(Difficulty>.55f&&Visits%2==0)Encounter=Visit.Relay;
                if(Anger>.62f)Encounter=Visit.Relay;
                VisitTime=3.6f+Difficulty*1.2f+Anger*.83f;
                nextVisit=Distance+Span*(2+Draw(3)-Difficulty*.65f)+Draw(24);
                Say(Encounter==Visit.Dad?Line.Remote:Line.Dinner);
            }
        }
        bool relay=VisitTime>0&&Encounter==Visit.Relay;
        float handoff=1.8f+Difficulty*.6f;
        if(relay&&VisitTime<=handoff&&VisitTime+dt>handoff)Say(Line.Remote,true);
        float anticipate=Expanded?Predict(0):X+(Lane*Width-X)*.48f;
        bool cover=relay&&Expanded&&Math.Abs(VisitTime-handoff)<.46f;
        Mum.Tick(dt,Clean,anticipate,Speed,VisitTime>0&&(Encounter==Visit.Mum||(relay&&(VisitTime>handoff||cover))),Caught,Difficulty+Anger*.36f);
        Dad.Tick(dt,Clean,Expanded?Predict(1):X,Speed,VisitTime>0&&(Encounter==Visit.Dad||(relay&&(VisitTime<=handoff||cover))),Caught,Difficulty+Anger*.36f);
        Mum.Navigate(this,dt);Dad.Navigate(this,dt);
        if(Alive&&Clean>=4.8f+Difficulty*.76f&&Clean-dt<4.8f+Difficulty*.76f&&VisitTime==0)Say(Line.Breath);
    }
    void CloseCall(){
        if(focusCooldown>0||Safe)return;
        Escape=.54f;slow=.38f;focusCooldown=3;
        Say(Draw(2)==0?Line.Quick:Line.Close);
    }
    void FamilyHit(){
        Anger*=.46f;slow=VisitTime=0;
        if(Alive){Say(Mum.Pressure>=Dad.Pressure?Line.Wait:Line.Remote);return;}
        Ending=(Finale)Draw(3);
        Say(Ending==Finale.LostSlipper?Line.Shoes:Ending==Finale.FreezeFrame?Line.Pause:Line.Dinner,true);
    }
}
}

namespace Tehran {
public sealed partial class Run {
    public static float Intensity(float pursuit,float speed,float focus)=>
        Math.Clamp(.06f+.63f*pursuit+.31f*Math.Clamp((speed-8)/7,0,1)-.37f*focus,0,1);
    public static float Countermelody(float pursuit,int chain,float wall,float focus)=>
        Math.Clamp(.58f*pursuit+.42f*Motion.Ease(4,18,chain)+.61f*wall,0,1)*(1-.83f*focus);
    public static float ParentGain(Pursuer parent)=>
        .15f*Motion.Ease(.08f,.96f,parent.Pressure)*(1-Math.Clamp(parent.Vault,0,1))*(1-parent.Duck);
    // One impulse per alternating plant, independent of render rate.
    public static int Footfall(float stride)=>(int)Math.Floor(3*(stride+.122f)-.22f);
    public static float Inflection(Line line,float u,int take){
        float rise=line==Line.Shoes||line==Line.Remote?.045f:-.028f;
        float emphasis=line==Line.Breath?.014f:.032f;
        return 1+rise*Motion.Ease(.66f,.96f,u)+emphasis*Cinematics.Pulse(u,.72f)+
            .009f*(take%3-1);
    }
    public static Line Address(Line line,int runner){
        if(runner==0)return line;
        return line switch{Line.Wait or Line.Dinner=>Line.Quick,Line.Remote=>Line.Close,_=>line};
    }
}
}
