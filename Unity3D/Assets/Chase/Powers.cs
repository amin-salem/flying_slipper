using System;

namespace Tehran {
public enum Power { Magnet, Balloon, Cushion, Skates, Slipper, Star, Football }

public sealed class Pickup {
    public double At;
    public Power Type;
    public int Lane;
    public bool Done;
}

public sealed partial class Run {
    public static Power Signature(int runner)=>runner switch{
        1=>Power.Skates,2=>Power.Cushion,3=>Power.Star,4=>Power.Football,_=>Power.Magnet
    };
    public const int PowerCount=7;
    static readonly float[] Seconds={8,4,12,5,6,9,6};
    readonly float[] remaining=new float[PowerCount];
    readonly int[] collected=new int[PowerCount];
    public readonly Pickup[] Drops={new Pickup(),new Pickup(),new Pickup()};
    public readonly bool PowersEnabled;
    public event Action<Power> Picked;
    public int Blocked, Goals;
    public float Altitude, Guard, BurstTime;
    public int Collected(Power p)=>collected[(int)p];
    public static int Rank(int count)=>count>=8?3:count>=3?2:1;
    public int Level(Power p)=>Rank(Collected(p));
    public float Duration(Power p)=>Seconds[(int)p]*(1+.25f*(Level(p)-1));
    public float Left(Power p)=>remaining[(int)p];
    public bool Active(Power p)=>Left(p)>0;
    public float Boost=>Active(Power.Skates)?1.16f+.02f*Level(Power.Skates):1;
    public float Pull=>Active(Power.Magnet)?4+Level(Power.Magnet)+(Mastery>=2?1:0):0;
    public bool Flying=>Active(Power.Balloon);
    public bool Safe=>Flying||Active(Power.Slipper)||Guard>0;
    public float Height=>Y+Altitude;
    int bonus;
    void Place(int section,int lane){
        var d=Drops[section%3];
        d.At=section*Span+13.6;d.Lane=lane;d.Done=!PowersEnabled;
        // A complete rotation before repetition, with a seeded starting point.
        d.Type=(Power)(((Seed&int.MaxValue)%PowerCount+section)%PowerCount);
    }
    float launchHeight;
    void Collect(Power p){
        int i=(int)p;
        collected[i]=Math.Min(8,collected[i]+1);
        remaining[i]=Duration(p);
        if(p==Power.Balloon){WallSide=0;WallWeight=0;JumpTime=Slide=buffer=fall=0;launchHeight=Altitude=Y;Y=0;}
        Picked?.Invoke(p);
    }
    public Marker Target {get;private set;}
    public float Kick {get;private set;}
    public float KickX, KickY;
    float cooldown;
    void Football(float dt){
        cooldown-=dt;
        if(Target!=null){
            Kick=Math.Min(1,Kick+dt/.36f);
            if(Kick<1)return;
            if(!Target.Done){
                Target.Done=Target.Removed=true;Goals++;
                Signal?.Invoke(Cue.Clear);
            }
            Target=null;cooldown=.25f;
        }
        if(!Active(Power.Football)||cooldown>0||Left(Power.Football)<.36f)return;
        // Prioritise Ali's lane within the nearest row. A kick opens a passage,
        // never targets pedestrians or riders, and cannot change a roof gap.
        foreach(var m in Items){
            double z=m.At-Distance;
            if(m.Done||z<Speed*.4f+2||z>19||
                !(m.Kind is Kind.Crate or Kind.Drums or Kind.Pot or Kind.Barrier or Kind.Cart or Kind.Paykan or Kind.Pride))continue;
            if(Target==null||m.At<Target.At||(m.At==Target.At&&Math.Abs(m.Lane-Lane)<Math.Abs(Target.Lane-Lane)))Target=m;
        }
        if(Target!=null){Kick=0;KickX=X;KickY=Ground+Height+.18f;}
    }
    void TickPowers(float dt){
        bool airborne=Flying;
        Guard=Math.Max(0,Guard-dt);BurstTime=Math.Max(0,BurstTime-dt);
        for(int i=0;i<PowerCount;i++)remaining[i]=Math.Max(0,remaining[i]-dt);
        if(airborne&&!Flying){Guard=.95f;Landing=.14f;}
        foreach(var d in Drops){
            if(d.Done)continue;
            double z=d.At-Distance;
            if(z<-.55)d.Done=true;
            else if(z<.55&&Math.Abs(X-d.Lane*Width)<.62f&&Y<1.2f){
                d.Done=true;Collect(d.Type);
            }
        }
        if(Flying){
            float u=Math.Clamp(Math.Min(Duration(Power.Balloon)-Left(Power.Balloon),Left(Power.Balloon))/.55f,0,1);
            float start=Left(Power.Balloon)>.55f?launchHeight:0;
            Altitude=start+(2.91f+.08f*(float)Math.Sin(Time*5)-start)*u*u*(3-2*u);
        }else Altitude=0;
        Football(dt);
    }
    bool Absorb(){
        if(Safe||immune>0)return true;
        if(!Active(Power.Cushion))return false;
        remaining[(int)Power.Cushion]=0;
        Guard=.88f;BurstTime=.42f;Blocked++;Signal?.Invoke(Cue.Clear);
        return true;
    }
}
}
