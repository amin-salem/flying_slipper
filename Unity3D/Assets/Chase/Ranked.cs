using System.Collections.Generic;
namespace Tehran {
public sealed partial class Run {
    // v1 protocol shared with daily_replay.py. Inputs precede each 60 Hz frame.
    public const int RankedLimit=60*64*6;
    public readonly bool Ranked;
    public int RankTicks {get; private set;}
    public readonly List<int> RankMoves;
    double remainder;
    int lastMove=-3,turnTick=-100,jumpTick=-100,slideTick=-100,lastGate=-1;
    void RankedInput(Move m){
        if(RankTicks-lastMove<3)return;
        if(m==Move.Left||m==Move.Right){
            int dir=m==Move.Left?-1:1;
            if(RankTicks-turnTick<6||System.Math.Abs(Lane+dir)>1)return;
            turnTick=RankTicks;
            FamilyTurn(dir);Steer(Lane+dir);turnSpan=.1f;launchSpeed=0;
        }else if(m==Move.Jump){
            if(RankTicks-jumpTick<48)return;
            jumpTick=RankTicks;slideTick=-100;Takeoff();
        }else if(m==Move.Slide){
            if(RankTicks-slideTick<46)return;
            slideTick=RankTicks;jumpTick=-100;Slide=.78f;
            if(JumpTime>0)fall=Y;
            Signal?.Invoke(Cue.Slide);
        }else return;
        lastMove=RankTicks;
        RankMoves.Add(RankTicks*4+(int)m);
    }
    void RankedAdvance(double seconds){
        if(Paused)return;
        remainder+=seconds;
        const double tick=1d/60;
        while(remainder+1e-10>=tick&&(Alive||Capturing)){
            remainder-=tick;
            bool playing=Alive;
            Step((float)tick);
            if(playing){
                Track?.Tick(this,tick);
                if(RankTicks==RankedLimit)Hearts=0;
            }
            Body.Tick(this,(float)tick);
        }
    }
    void RankedGate(Marker m,double dz){
        if(!m.Warned&&!Course.LaneHazard(m.Kind)&&dz<13.5){
            m.Warned=true;Signal?.Invoke(Cue.Windup);
        }
        if(dz>0)return;
        m.Done=true;
        if(lastGate==RankTicks)return; // paired lane markers count once
        lastGate=RankTicks;
        var route=new Course(Seed,(int)m.At/64);
        bool jump=RankTicks-jumpTick>=4&&RankTicks-jumpTick<=44;
        bool centered=RankTicks-turnTick>=3;
        bool safe=((int)m.At%64) switch {
            11=>centered&&Lane==route.Entry,
            21=>jump,
            32=>centered&&Lane==route.Middle,
            43=>jump==route.JumpAgain,
            56=>centered&&Lane==0,
            62=>RankTicks-slideTick>=1&&RankTicks-slideTick<=46,
            _=>true
        };
        if(safe){Clears++;Signal?.Invoke(Cue.Clear);return;}
        BreakChain();Hearts--;Clean=0;immune=.88f;Flash=.32f;FamilyHit();Signal?.Invoke(Cue.Hit);
    }
}
}

namespace Tehran {
public static class RankedInvite {
    public static string Create(int day,string code)=>"FD-"+day.ToString(System.Globalization.CultureInfo.InvariantCulture)+"-"+code;
    public static string Parse(int day,string input){
        string value=(input??"").Trim().ToUpperInvariant();
        if(value=="")return "";
        string[] fields=value.Split('-');
        string code=fields[fields.Length-1];
        if(fields.Length>1&&value!=Create(day,code))return null;
        if(code.Length<4||code.Length>12)return null;
        foreach(char c in code)if(!(c>='0'&&c<='9'||c>='A'&&c<='Z'))return null;
        return code;
    }
}
}
