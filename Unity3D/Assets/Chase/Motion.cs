using System;

namespace Tehran {
// Presentation only. Sampled on the same substeps as Run, including slow motion.
public sealed class Motion {
    public float Brace,Recoil,WindupLean;
    float recoilVelocity;
    public float Bank,Trail,Low,Touchdown,Recover,Look,LookSide,Impact;
    public int Lead=1;
    public float Turn,RollWeight,Lift,ReachDown;
    public float Plant,CounterTilt,Unfold;
    float tiltRate;
    // Shoulder mass follows the hips through a change in direction.
    void Transfer(Run r,float dt){
        float entry=Math.Clamp((r.Lane*Run.Width-r.X)/Run.Width,-1,1);
        Plant=Follow(Plant,entry,28,dt);
        Cinematics.Follow(ref CounterTilt,ref tiltRate,Bank,19,dt);
        Unfold=Ease(.46f,.66f,r.JumpTime)*(1-Ease(.69f,.8f,r.JumpTime))*(1-Low);
    }
    bool shoulderRoll;
    public static float RollPhase(float age)=>Ease(.095f,.63f,age);
    public float Drive,WeightShift,FollowHair,FollowShirt,StartLean;
    float hairRate,shirtRate,previousPace=7.6f;
    // Critically damped response evaluated at simulation frequency. The two
    // masses settle at different rates after a landing, turn or stumble.
    static void Spring(ref float position,ref float velocity,float goal,float omega,float dt){
        float error=position-goal,decay=(float)Math.Exp(-omega*dt);
        float b=velocity+omega*error;
        position=goal+(error+b*dt)*decay;
        velocity=(velocity-omega*b*dt)*decay;
    }
    public static float Arm(float phase,int side){
        float angle=(phase-.17f)*2*(float)Math.PI;
        return side*(float)Math.Sin(angle);
    }
    float lookAge=2,hitAge=2,landAge=2,slideAge=2;
    bool jumping;
    public static float Ease(float a,float b,float t){
        float u=Math.Clamp((t-a)/(b-a),0,1);
        return u*u*(3-2*u);
    }
    static float Follow(float a,float b,float rate,float dt)=>a+(b-a)*(1-(float)Math.Exp(-rate*dt));
    public void CueAt(Cue cue,Run r){
        if(cue==Cue.Land)landAge=0;
        if(cue==Cue.Slide){
            slideAge=0;
            shoulderRoll=r.Y<.08f&&!r.Active(Power.Skates)&&r.WallSide==0;
        }
        if(cue==Cue.Jump&&!jumping){
            Lead=Phase(r.Stride,1)<.5f?-1:1;
            jumping=true;
        }
        if(cue==Cue.Hit){hitAge=0;lookAge=2;}
        if(cue==Cue.Close&&hitAge>.7f)Glance(r);
    }
    void Glance(Run r){
        lookAge=0;
        LookSide=r.Mum.Pressure>=r.Dad.Pressure?1:-1;
    }
    public void Tick(Run r,float dt){
        if(r.JumpTime<=0)jumping=false;
        if(r.Time>=1.15f&&r.Time-dt<1.15f&&hitAge>.9f)Glance(r);
        lookAge+=dt;hitAge+=dt;landAge+=dt;slideAge+=dt;
        float speed=r.Alive?1:0;
        Bank=Follow(Bank,r.Lean*speed,24,dt);
        Trail=Follow(Trail,Bank,11,dt);
        Transfer(r,dt);
        // Continue a committed rotation through an early jump, but release the
        // arms and legs promptly. A dive from a jump keeps the feet-first slide.
        Turn=shoulderRoll?RollPhase(slideAge):0;
        RollWeight=shoulderRoll?Ease(.02f,.16f,slideAge)*(1-Ease(.54f,.72f,slideAge)):0;
        Lift=jumping?Ease(0,.12f,r.JumpTime)*(1-Ease(.18f,.42f,r.JumpTime)):0;
        ReachDown=jumping?Ease(.42f,.71f,r.JumpTime)*(1-Ease(.71f,.8f,r.JumpTime)):0;
        float down=r.Slide>0?Ease(0,.135f,slideAge)*Ease(0,.185f,r.Slide):0;
        Low=Follow(Low,down*speed,down>Low?45:32,dt);
        Touchdown=Cinematics.Pulse(landAge,.23f)*(1-Low);
        Impact=Cinematics.Pulse(hitAge,.39f);
        Recover=Cinematics.Pulse(hitAge-.22f,.48f);
        float phase=Phase(r.Stride,1);
        float contact=(float)Math.Cos((phase-.17f)*2*Math.PI);
        float load=speed*(1-Low)*(1-Ease(0,.55f,r.Height));
        float acceleration=Math.Clamp((r.Speed-previousPace)/Math.Max(dt,.0001f),-8,8);
        previousPace=r.Speed;
        StartLean=Follow(StartLean,speed*(1-Ease(.15f,.95f,r.Time))+.055f*acceleration,13,dt);
        Drive=Follow(Drive,load*(.52f+.48f*Ease(7,14,r.Speed))*(1-Impact),17,dt);
        // Prepare shoulders for contact and absorb the stop through a damped rebound.
        float descent=Ease(.46f,.74f,r.JumpTime)*(1-Low);
        Brace=Follow(Brace,Math.Max(descent,Touchdown)*(1-Impact),25,dt);
        Spring(ref Recoil,ref recoilVelocity,Impact-.35f*Recover+Touchdown*.6f,19,dt);
        float threat=0;
        if(r.Expanded)foreach(var m in r.Items){
            if(!m.Locked||m.Done||m.At<r.Distance)continue;
            threat=Math.Max(threat,1-Math.Clamp((float)(m.At-r.Distance)/(r.Speed*.72f),0,1));
        }
        WindupLean=Follow(WindupLean,threat*load,16,dt);
        WeightShift=contact*Drive;
        float bounce=2*contact*contact-1;
        float kick=Touchdown+.72f*Impact-.6f*Recover;
        Spring(ref FollowHair,ref hairRate,.66f*bounce*load+kick-.34f*StartLean,36,dt);
        Spring(ref FollowShirt,ref shirtRate,.53f*contact*load+.68f*Bank-kick,21,dt);
        Look=Ease(0,.23f,lookAge)*(1-Ease(.34f,.68f,lookAge))*(1-Low)*(1-r.Caught);
    }
    // The animation starts 0.122 seconds into a 40-frame clip recorded at 60 Hz.
    public static float Phase(float stride,int side){
        float t=(stride+.122f)*1.5f+(side<0?.5f:0);
        return t-(float)Math.Floor(t);
    }
    public static float Frequency(float speed)=>1.5f*(1.38f+.076f*speed);
    public static float Slope(double distance)=>(Course.Floor(distance+.18)-Course.Floor(distance-.18))/.36f;
    static float Cubic(float a,float b,float v0,float v1,float t,float span){
        float u=Math.Clamp(t/span,0,1);
        return a+(b-a)*u*u*(3-2*u)+span*u*(1-u)*((1-u)*v0-u*v1);
    }
    public readonly struct Foot {
        public readonly float Reach,Lift,Pitch,Contact;
        public Foot(float reach,float lift,float pitch,float contact){
            Reach=reach;Lift=lift;Pitch=pitch;Contact=contact;
        }
    }
    // During support the ankle moves opposite the belt speed. Cubic return arcs
    // preserve that velocity across heel strike and toe-off without stretching bones.
    public static Foot Step(float phase,float speed,float frequency,int actor){
        float span=actor==0?.34f:actor==1?.46f:.49f;
        float travel=Math.Max(1f,speed/frequency);
        float support=Math.Min(.32f,span/travel);
        float start=.17f-support*.5f,end=.17f+support*.5f;
        float half=.5f*support*travel;
        if(phase<start)phase+=1;
        if(phase<=end){
            float f=(phase-start)/support;
            return new Foot((.17f-phase)*travel,0,-6*(1-Ease(0,.28f,f))+17*Ease(.68f,1,f),1);
        }
        float u=(phase-end)/(1-support),v=travel*(1-support);
        float back=actor==0?-.295f:-.39f,front=actor==0?.224f:.30f;
        float reach=u<.20f?Cubic(-half,back,-v,0,u,.20f):
                    u<.88f?Cubic(back,front,0,0,u-.20f,.68f):
                    Cubic(front,half,0,-v,u-.88f,.12f);
        float lift=(actor==0?.155f:actor==1?.205f:.165f)*Ease(0,.29f,u)*(1-Ease(.29f,1,u));
        float peak=actor==0?56:actor==1?47:38;
        float pitch=17+(peak-17)*Ease(0,.25f,u)-(peak+6)*Ease(.25f,.84f,u);
        return new Foot(reach,lift,pitch,0);
    }
}
}
