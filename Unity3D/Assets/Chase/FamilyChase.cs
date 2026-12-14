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
    public Pursuer(bool mother){mum=mother;}
    public void Tick(float dt,float clean,float x,float speed,bool sprint,float caught){
        // Mum accelerates hard and tires early. Dad holds the chase longer.
        if(Energy<=.06f)resting=true;
        if(Energy>=.46f)resting=false;
        float start=mum?1.85f:2.26f;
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
        Track+=(x-Track)*dt*(mum?8:4.7f);
        Cycle+=dt*((mum?1.76f:1.47f)+speed*.044f)*(.87f+.13f*Energy)*(1-caught);
    }
}

public sealed partial class Run {
    public readonly Pursuer Mum=new Pursuer(true),Dad=new Pursuer(false);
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
        Caption=Math.Max(0,Caption-dt);quiet=Math.Max(0,quiet-dt);
        if(Alive){
            if(Time<=dt)Say(Line.Wait);
            VisitTime=Math.Max(0,VisitTime-dt);
            if(Distance>=nextVisit&&Clean>5&&!Flying){
                Encounter=(Visit)Draw(3);Visits++;VisitTime=3.6f;
                nextVisit=Distance+Span*(2+Draw(3))+Draw(24);
                Say(Encounter==Visit.Dad?Line.Remote:Line.Dinner);
            }
        }
        bool relay=VisitTime>0&&Encounter==Visit.Relay;
        Mum.Tick(dt,Clean,X,Speed,VisitTime>0&&(Encounter==Visit.Mum||(relay&&VisitTime>1.8f)),Caught);
        Dad.Tick(dt,Clean,X,Speed,VisitTime>0&&(Encounter==Visit.Dad||(relay&&VisitTime<=1.8f)),Caught);
        if(Alive&&Clean>=4.8f&&Clean-dt<4.8f)Say(Line.Breath);
    }
    void CloseCall(){
        if(focusCooldown>0||Safe)return;
        slow=.38f;focusCooldown=3;
        Say(Draw(2)==0?Line.Quick:Line.Close);
    }
    void FamilyHit(){
        slow=VisitTime=0;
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
