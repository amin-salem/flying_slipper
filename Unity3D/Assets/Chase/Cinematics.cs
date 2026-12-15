using System;

namespace Tehran {
public static class Cinematics {
    public const float KickAt=.52f,SplashAt=1.14f,OpeningLength=2.7f;
    public static float BallFraction(float t)=>Math.Clamp((t-KickAt)/(SplashAt-KickAt),0,1);
    public static float BallRise(float t){
        float u=BallFraction(t),wet=Math.Max(0,t-SplashAt);
        return 2.45f*u*(1-u)-.093f*(float)(Math.Sin(wet*18)*Math.Exp(-4*wet));
    }
    public static void Follow(ref float value,ref float velocity,float target,float rate,float dt){
        float offset=value-target,impulse=velocity+rate*offset;
        float decay=(float)Math.Exp(-rate*dt);
        value=target+(offset+impulse*dt)*decay;
        velocity=(velocity-rate*impulse*dt)*decay;
    }
    public static float Pulse(float age,float duration){
        if(age<=0||age>=duration)return 0;
        float u=age/duration;
        return 6.75f*u*(1-u)*(1-u);
    }
    // A centred look-ahead softens both ends of a ramp without camera lag.
    public static float Deck(double distance)=>
        (Course.Floor(distance-1.6)+2*Course.Floor(distance)+Course.Floor(distance+1.6))*.25f;
    public static float Lens(float speed,float boost,float lean,float focus,float trip,float caught){
        float sprint=Math.Clamp((speed-7.6f)/8.6f,0,1);
        return Math.Clamp(56+9*sprint+6*(boost-1)+Math.Abs(lean)*1.1f-3*focus-2*trip-6*caught,47,69);
    }
    public static int WindowSign(int side,int house){
        int kind=(house*3+side+1)%5;
        return house==1?-side:house==0?side:kind%2==1?-1:1;
    }
    public static bool Gate(int side,int house)=>house==1||(house*3+side+1)%5!=3;
    public static float Speech(float current,float rms,float dt){
        float target=Math.Clamp((rms-.008f)*8,0,1);
        return current+(target-current)*(1-(float)Math.Exp(-dt*(target>current?42:16)));
    }
}
}
