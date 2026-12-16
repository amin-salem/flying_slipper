using System;
using System.IO;

namespace Tehran {
// Original six-eight piece "Koocheh". Rendered in the editor, never in the audio callback.
public static class TehranScore {
    public const int Rate=24000;
    public static readonly string[] Names={"Koocheh","Pursuit","Stone","Board","Grass","Wheel","Horn","Engine","Bird","Fountain","Wind","Chime","Laugh","Breath","Effort","Crowd","Splash","Santur","Skid","Sandal","Heel","Tile","RemoteClick","Underpass","BazaarBell","Rise","Stay","Duck","StreetAir","CourtyardWater","CoinBell","Reed","Rainfall","Thump","Whirr","Tar","Tombak","Swallow","Landing"};
    const double Tau=2*Math.PI;
    static double S(double cycles)=>Math.Sin(Tau*cycles);
    static double Env(double t,double d)=>Math.Min(1,t/.004)*Math.Min(1,(d-t)/.028);
    static readonly double[] Scale={146.832,160.12,174.614,195.998,220,233.082,261.626,293.665,320.24,349.228,391.995,440,466.164,523.251,587.33};
    static readonly int[] Tune={
        7,9,10,11,-1,10, 9,8,7,9,-1,4, 5,7,8,9,8,7, 4,-1,5,4,3,4,
        7,9,10,11,12,11, 10,9,8,7,-1,9, 8,7,5,4,3,1, 0,-1,4,7,-1,-1,
        11,12,13,14,-1,13, 12,11,10,11,10,9, 10,9,8,7,8,9, 4,-1,5,7,-1,9,
        11,10,9,10,9,8, 7,5,4,5,7,8, 9,8,7,5,4,1, 0,-1,7,-1,-1,4
    };
    public static float[] Render(string name){
        var rng=new Random(731+Array.IndexOf(Names,name));
        double Noise()=>2*rng.NextDouble()-1;
        double duration=name switch{
            "Koocheh" or "Pursuit" or "Santur"=>16,"Skid"=>.43,"Underpass"=>.76,"BazaarBell"=>1.24,"Wind" or "Fountain" or "Crowd"=>4,
            "Splash"=>.94,"Engine"=>1.65,"Bird"=>1.08,"Laugh"=>.69,"Breath"=>.55,"Effort"=>.26,
            "Tar" or "Tombak"=>16,"Swallow"=>1.08,"Landing"=>.38,"Reed"=>16,"Rainfall"=>6,"Thump"=>.37,"Whirr"=>.45,
            "Rise" or "Stay" or "Duck"=>.39,"StreetAir"=>12,"CourtyardWater"=>8,"CoinBell"=>.26,
            "Horn"=>.44,"Chime"=>.85,"Wheel"=>.36,_=>.14};
        var a=new float[(int)(Rate*duration)];
        void Mix(double start,double length,double amp,Func<double,double> wave){
            int offset=(int)Math.Round(start*Rate);
            for(int j=0;j<(int)(Rate*length);j++){
                double t=(double)j/Rate;
                a[(offset+j)%a.Length]+=(float)(amp*wave(t)*Env(t,length));
            }
        }
        void Pick(double when,int n,double amp,double octave){
            double f=Scale[n]*octave;
            Mix(when,.81,amp,t=>{
                double x=f*t;
                return Math.Exp(-5.4*t)*(.61*S(x)+.31*S(x*1.003)+.25*S(2.002*x)+
                    Math.Exp(-11*t)*(.34*S(3.008*x)+.15*S(5.015*x)+.14*Noise()));
            });
        }
        if(name=="Tar"){
            // Double course, sympathetic bass and alternating pick attacks.
            int[] answer={7,5,4,5,7,9,10,9,7,5,4,2,4,5,4,0};
            for(int j=0;j<answer.Length;j++){
                double hz=Scale[answer[j]];
                for(int k=0;k<(j%4==3?7:3);k++){
                    double strength=k==0?.51:k%2==0?.28:.19;
                    Mix(j+k*.092,.69,strength,t=>{
                        double p=hz*t+.027*Math.Exp(-61*t);
                        return Math.Exp(-7*t)*(.45*S(p)+.42*S(1.004*p)+.19*S(2.003*p)+
                            .15*S(3.008*p)+.23*S(146.832*t)+.23*Noise()*Math.Exp(-106*t));
                    });
                }
            }
        }else if(name=="Tombak"){
            for(int beat=0;beat<96;beat++){
                int accent=beat%6;
                if(accent==1||accent==4)continue;
                bool bass=accent==0||accent==3;
                double tone=bass?107:276;
                Mix(beat/6d,.32,bass?.69:.29,t=>Math.Exp(-(bass?15:28)*t)*
                    (S(tone*t-.37*Math.Exp(-60*t))+.34*S(tone*1.59*t)+.5*Noise()*Math.Exp(-72*t)));
                if(beat%12==11)for(int j=1;j<=3;j++)
                    Mix(beat/6d+j*.037,.092,.17,t=>Math.Exp(-29*t)*(Noise()+S(326*t)));
            }
        }else if(name=="Swallow"){
            for(int j=0;j<4;j++){
                double tone=1960+265*j;
                Mix(.222*j,.19,.28,t=>S(tone*t+6*S(t*4))*Math.Pow(Math.Sin(Math.PI*t/.19),2));
            }
        }else if(name=="Landing"){
            for(int j=0;j<2;j++)
                Mix(.067*j,.30,.62-j*.23,t=>Math.Exp(-22*t)*(S(142*t-122*t*t)+.52*Noise()*Math.Exp(-18*t)));
        }else if(name=="Reed"){
            // Answer the santur in the spaces between phrases. Grace notes drift
            // into pitch over the breath attack, then settle to a shallow vibrato.
            for(int j=0;j<16;j++){
                double hz=Scale[new[]{7,10,9,7,5,4,5,7}[j%8]];
                double length=j%4==3?.91:.58;
                double air=0;
                Mix(j+.045,length,.47,t=>{
                    air+=.41*(Noise()-air);
                    double p=hz*t+.21*Math.Exp(-31*t)+.042*S(5.1*t);
                    return (S(p)+.34*S(2*p)+.19*S(3*p)+.17*air)*Math.Pow(Math.Max(0,Math.Sin(Math.PI*t/length)),.62);
                });
            }
        }else if(name=="Rainfall"){
            double cloud=0;
            Mix(0,6,.22,t=>cloud+=.32*(Noise()-cloud));
            for(int i=0;i<470;i++){
                double f=440+2300*rng.NextDouble();
                Mix(6*rng.NextDouble(),.065,.11,t=>Math.Exp(-87*t)*(S(f*t*(1+.43*t))+.64*Noise()));
            }
        }else if(name=="Thump"){
            Mix(0,.37,.79,t=>Math.Exp(-16*t)*(S(126*t-105*t*t)+.48*S(201*t)+.69*Noise()*Math.Exp(-31*t)));
        }else if(name=="Whirr"){
            double air=0;
            Mix(0,.45,.68,t=>{
                air+=.24*(Noise()-air);
                return (air+.095*S(385*t-266*t*t))*Math.Pow(Math.Sin(Math.PI*t/.45),2);
            });
        }else if(name=="Rise"||name=="Duck"||name=="Stay"){
            // Ascending and descending reed-like phrases, or two muted wood taps.
            for(int j=0;j<2;j++){
                double hz=name=="Stay"?245:name=="Rise"?(j==0?530:890):(j==0?710:355);
                double decay=name=="Stay"?26:13;
                Mix(j*.125,.26,.56,t=>Math.Exp(-decay*t)*(S(hz*t)+.21*S(2.01*hz*t)+.35*Noise()*Math.Exp(-75*t)));
            }
        }else if(name=="CoinBell"){
            Mix(0,.26,.45,t=>Math.Exp(-21*t)*(S(1190*t)+.31*S(1788*t)+.16*S(3203*t)));
        }else if(name=="CourtyardWater"){
            double mid=0,baseFlow=0;
            Mix(0,duration,.39,t=>{
                mid+=.36*(Noise()-mid);baseFlow+=.09*(mid-baseFlow);
                return (mid-baseFlow)*(.61+.09*S(.5*t)+.055*S(1.875*t));
            });
            for(int j=0;j<310;j++){
                double hz=560+1200*rng.NextDouble();
                Mix(rng.NextDouble()*duration,.084,.085,t=>S(hz*t*(1+t*2))*Math.Exp(-66*t));
            }
        }else if(name=="StreetAir"){
            double slow=0,fast=0;
            Mix(0,duration,.8,t=>{
                fast+=.081*(Noise()-fast);slow+=.022*(fast-slow);
                return slow*.67+(fast-slow)*(.14+.035*S(.25*t));
            });
            for(int car=0;car<3;car++){
                double hz=74+17*car,tires=0;
                Mix(1+car*4,4,.16,t=>{
                    tires+=.22*(Noise()-tires);
                    double p=hz*t-2*t*t;
                    return (tires+.17*S(p)+.1*S(2.01*p))*Math.Pow(Math.Sin(Math.PI*t/4),4);
                });
            }
        }else if(name=="Santur"){
            // Paired hammered strings answer the lead in the second half of each bar.
            for(int i=0;i<Tune.Length;i++){
                int note=Tune[i];
                if(note<0||i%6<3)continue;
                double f=Scale[note]*2;
                Mix(i/6.0+.036,.78,i%6==3?.47:.31,t=>{
                    double x=t*f;
                    return Math.Exp(-5*t)*(.48*S(x)+.4*S(1.0028*x)+.27*S(2.007*x)
                        +Math.Exp(-30*t)*(.17*Noise()+.29*S(3.04*x)));
                });
            }
        }else if(name=="BazaarBell"){
            foreach(double onset in new[]{0,.29})
                Mix(onset,.94,.46,t=>Math.Exp(-5*t)*(S(764*t)+.56*S(1605*t)+.16*S(2709*t)));
        }else if(name=="RemoteClick"){
            foreach(double onset in new[]{0,.068})
                Mix(onset,.065,.63,t=>Math.Exp(-113*t)*(S(830*t)+.62*S(1178*t)+.6*Noise()));
        }else if(name=="Koocheh"||name=="Pursuit"){
            for(int i=0;i<Tune.Length;i++){
                double at=i/6.0;int beat=i%6,n=Tune[i];
                if(name=="Koocheh"){
                    if(n>=0){
                        Pick(at,n,beat%3==0?.58:.39,1);
                        Pick(at+.023,n,.135,2);
                        Pick(at+.252,n,.07,1);
                    }
                    if(beat==0||beat==3)Pick(at,beat==0?0:4,.53,.5);
                    if(beat==5&&i%12==11&&n>=1)Pick(at+.105,n-1,.24,1);
                }else{
                    // Low tombak strokes, finger taps and a frame-drum rattle.
                    if(beat==0||beat==3)Mix(at,.31,beat==0?.91:.71,t=>Math.Exp(-14*t)*S(93*t+1.6*(1-Math.Exp(-44*t))));
                    if(beat==2||beat==4||beat==5)Mix(at,.124,.5,t=>Math.Exp(-32*t)*(.7*S(274*t)+.4*S(425*t)+.4*Noise()));
                    for(int j=0;j<2;j++)Mix(at+j/12.0,.068,j==0?.21:.11,t=>Noise()*Math.Exp(-40*t));
                    if(n>=0&&beat%3!=0)Pick(at+.078,n,.22,2);
                }
            }
        }else if(name=="Splash"){
            double low=0;
            Mix(0,.64,.91,t=>{
                low+=.35*(Noise()-low);
                return (low+.24*S(170*t-91*t*t))*Math.Exp(-6*t);
            });
            for(int i=0;i<41;i++){
                double hz=420+1500*rng.NextDouble();
                Mix(.03+.72*rng.NextDouble(),.095,.13,t=>Math.Exp(-41*t)*S(hz*t*(1+3*t)));
            }
        }else if(name=="Laugh"||name=="Effort"){
            for(int j=0;j<(name=="Laugh"?3:1);j++){
                double pitch=name=="Laugh"?new[]{351,393,322}[j]:276;
                Mix(j*.196,.226,1-.16*j,t=>{
                    double p=pitch*(t+.005*S(t*4.4)-.45*t*t);
                    return Math.Exp(-10*t)*(.48*S(p)+.45*S(2*p)+.24*S(3*p)+.15*S(5*p)+.22*Noise());
                });
            }
        }else if(name=="Chime"){
            for(int j=0;j<3;j++)Pick(.065*j,7+2*j,.52,2);
        }else if(name=="Bird"){
            for(int j=0;j<4;j++)Mix(j*.23,.17,.55,t=>S(2050*t+5300*t*t+.48*S(t*16))*Math.Sin(Math.PI*t/.17));
        }else if(name=="Horn"){
            Mix(0,.15,.65,t=>S(385*t)+.6*S(487*t));
            Mix(.21,.21,.6,t=>S(385*t)+.6*S(487*t));
        }else{
            double low=0,mid=0;
            Mix(0,duration,1,t=>{
                double x=Noise();low+=.039*(x-low);mid+=.32*(x-mid);
                switch(name){
                    case "Skid":return (mid-low+.085*S(1120*t-490*t*t))*Math.Sin(Math.PI*t/duration)*Math.Exp(-2*t);
                    case "Sandal":return .44*Math.Exp(-44*t)*S(128*t)+(t>.039?Math.Exp(-63*(t-.039))*(mid+.3*x):0);
                    case "Heel":return Math.Exp(-31*t)*(.76*S(93*t)+.27*S(171*t)+.52*mid);
                    case "Tile":return Math.Exp(-40*t)*(.36*S(364*t)+.19*S(998*t)+.57*x);
                    case "Underpass":return Math.Sin(Math.PI*t/duration)*(low+.23*mid+.29*S(72*t-15*t*t)+.11*S(184*t));
                    case "Engine":
                        double p=96*t-14*t*t;
                        return (.52*S(p)+.22*S(2*p)+.16*S(4*p)+low+.22*mid)*Math.Sin(Math.PI*t/duration);
                    case "Fountain":return (.27*mid+.11*x)*(.76+.17*S(3*t))+.05*S(940*t+.68*S(11*t))*Math.Pow(.5+.5*S(7*t),7);
                    case "Wind":return low*(.57+.34*S(.5*t));
                    case "Crowd":return low+.26*mid+.064*S(175*t+2*S(3*t))+.05*S(267*t+3*S(2*t));
                    case "Breath":return (mid-low)*Math.Sin(Math.PI*t/duration)*Math.Exp(-1.3*t);
                    case "Wheel":return mid*.36+.18*S(138*t)+.1*S(462*t);
                    case "Grass":return mid*Math.Exp(-19*t);
                    default:
                        double f=name=="Board"?132:203;
                        return Math.Exp(-39*t)*(.64*S(f*t)+.25*S(2.7*f*t)+.65*mid+.38*x);
                }
            });
        }
        float peak=0;foreach(float x in a)peak=Math.Max(peak,Math.Abs(x));
        if(!(peak>.001f))throw new InvalidDataException(name);
        for(int i=0;i<a.Length;i++)a[i]*=.85f/peak;
        return a;
    }
    public static void Bake(string path){
        foreach(var name in Names){
            var data=Render(name);
            using var w=new BinaryWriter(File.Create(Path.Combine(path,"sound-"+name+".wav")));
            w.Write(0x46464952);w.Write(36+data.Length*2);w.Write(0x45564157);w.Write(0x20746d66);
            w.Write(16);w.Write((short)1);w.Write((short)1);w.Write(Rate);w.Write(2*Rate);
            w.Write((short)2);w.Write((short)16);w.Write(0x61746164);w.Write(data.Length*2);
            foreach(float x in data)w.Write((short)(32767*x));
        }
    }
}
}
