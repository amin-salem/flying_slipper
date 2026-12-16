using System;

namespace Tehran {
public enum Move { Left, Right, Jump, Slide }
public enum Kind { Coin, Pot, Low, High, Rug, Laundry, Gap, Paykan, Pride, Motorcycle, Bike, Cart, Vendor, Barrier, Crate, Drums, Truck }
public enum Cue { Jump, Slide, Land, Coin, Hit, Close, Clear, Windup, Lost }
public sealed class Marker {
    public Kind Kind;
    public double At;
    public int Lane, Parent;
    public float Lift, Attraction,Aim;
    public bool Throw=>Kind==Tehran.Kind.Low||Kind==Tehran.Kind.High;
    public float Clearance(float x){
        float gap=Math.Abs(x-Aim);
        return Paired?Math.Min(gap,Math.Abs(x-OtherAim)):gap;
    }
    public bool Locked,Paired;
    public bool Dangerous(int lane)=>Locked&&Clearance(lane*Run.Width)<=Run.ThrowRadius;
    public bool Evaded(float x,int lane){
        // Commit a last instant swipe once the runner has moved 40 percent
        // out of the hit lane. Reversing towards danger cancels the grace.
        return Clearance(x)>Run.ThrowRadius||
            (!Dangerous(lane)&&Clearance(x)>=Run.Width*.40f);
    }
    public float OtherAim=>Aim>0?-WidthForPair:WidthForPair;
    const float WidthForPair=Run.Width;
    public bool Done, Warned, Removed;
}
public sealed partial class Run {
    // Commit the lane before the action cue. No retargeting after the wind-up.
    public const float LockLead=.92f, ThrowLead=.64f, ThrowRadius=.64f;
    public static float ActionLead(Kind kind)=>kind==Kind.High?.68f:kind==Kind.Low?.63f:.57f;
    public const float Width=1.28f, Flight=.8f;
    public const int Span=64, Count=39;
    public readonly Marker[] Items=new Marker[Count*3];
    public event Action<Cue> Signal;
    public double Distance {get; private set;}
    public float Hop, Duck, Capture;
    public float Caught => Math.Min(1,Capture/1.35f);
    public bool Capturing => !Alive && Capture<1.35f;
    public float Stumble => immune>.35f?(float)Math.Sin(Math.PI*(.88f-immune)/.53f):0;
    public static float Pace(double meters)=>(float)(7.6+6.6*(1-Math.Exp(-(meters-9*(1-Math.Exp(-meters/32)))/450)));
    public static int ActionSign(Kind kind)=>Course.Overhead(kind)?3:kind==Kind.High?2:
        kind==Kind.Low||kind==Kind.Gap?1:0;
    public static float ArcadePace(double meters)=>(float)(9.6+5.9*(1-Math.Exp(-meters/290)));
    readonly bool arcade;
    float pace=7.6f, skateSpeed=1;
    public float Speed=>Ranked?10f:pace*(1-.26f*Stumble)*skateSpeed;
    public float CameraSpeed {get;private set;}=7.6f;
    public float SkateSpeed=>skateSpeed;
    public const float ChainWindow=1.42f;
    public static Move? Swipe(float x,float y,float width,Move? previous){
        // Re-arm for a turn or reversal without repeating a held direction.
        float threshold=Math.Max(12,width*(previous.HasValue?.052f:.028f));
        if(Math.Max(Math.Abs(x),Math.Abs(y))<threshold)return null;
        Move next=Math.Abs(x)>Math.Abs(y)?(x<0?Move.Left:Move.Right):(y>0?Move.Jump:Move.Slide);
        if(previous==next)return null;
        return next;
    }
    // Once a direction fires, follow the furthest point along that axis. A
    // short reversal at the end of a long swipe can then change lanes immediately.
    public static Move? Drag(ref float originX,ref float originY,float x,float y,float width,Move? previous){
        if(previous==Move.Right)originX=Math.Max(originX,x);
        if(previous==Move.Left)originX=Math.Min(originX,x);
        if(previous==Move.Jump)originY=Math.Max(originY,y);
        if(previous==Move.Slide)originY=Math.Min(originY,y);
        float dx=x-originX,dy=y-originY;
        float major=Math.Max(Math.Abs(dx),Math.Abs(dy));
        if(major<width*.055f&&Math.Abs(Math.Abs(dx)-Math.Abs(dy))<major*.19f)return null;
        // A deliberate corner can fire sooner than a complete reversal.
        if(previous.HasValue&&major>=Math.Max(12,width*.039f)){
            var corner=Swipe(dx,dy,width,null);
            if(corner.HasValue&&((int)corner.Value<2)!=((int)previous.Value<2))return corner;
        }
        return Swipe(dx,dy,width,previous);
    }
    public static bool IsTap(float age,float travel,float width)=>age<=.27f&&travel<Math.Max(12,width*.028f);
    readonly int heroId;
    public int ChargeCost=>36-2*Mastery;
    int spentCoins;
    public int Charge=>heroId<0?0:Math.Min(ChargeCost,Coins-spentCoins);
    public bool UseSkill(){
        if(heroId<0||!Alive||Paused||Charge<ChargeCost)return false;
        int slot=(int)Signature(heroId);
        if(remaining[slot]>0)return false;
        spentCoins=Coins;
        remaining[slot]=4+.5f*Mastery;
        return true;
    }
    public int LongestChain {get;private set;}
    public int Chain {get;private set;}
    public int Multiplier=>1+Math.Min(3,Chain/6);
    public float ChainTime {get;private set;}
    int chainScore;
    public int Stamps {get;private set;}
    public int Mastery {get;private set;}
    public static bool Stamp(Marker m)=>m.Kind==Kind.Coin&&m.At%Span==50;
    void Coin(Marker m){
        if(Stamp(m))Stamps|=1<<(int)Journey.Route((int)(m.At/Span),Festival);
        Chain++;LongestChain=Math.Max(Chain,LongestChain);ChainTime=ChainWindow+(Mastery>=1?.24f:0);
        chainScore+=25*(Multiplier-1);
        Coins++;Signal?.Invoke(Cue.Coin);
    }
    void BreakChain(){Chain=0;ChainTime=0;}
    public float Clean;
    public float X, Y, CameraX, CameraY, Lean, Slide, Landing, Flash, JumpTime, Stride, Time;
    public int Lane, Coins, Near, Clears, Hearts=3;
    public int Score=>BaseScore+bonus;
    int BaseScore => (int)(Distance*10)+Coins*25+chainScore+Clears*40+Near*15+Goals*40;
    public bool Paused;
    public bool Alive => Hearts>0;
    float panVelocity,liftVelocity;
    float lateralSpeed,launchSpeed,turnSpan=1;
    float startX, turn=1, buffer, immune, fall;
    int block;
    public readonly int Seed;
    public readonly bool Festival;
    public bool Expanded=>arcade&&PowersEnabled;
    public float Ground=>Course.Floor(Distance)+BranchHeight;
    public float SectionZ=>(float)(Distance%Span);
    public int BranchSide {get;private set;}
    public int Shortcuts {get;private set;}
    public int BranchCoins {get;private set;}
    public float PrizeTime {get;private set;}
    public bool Convoy=>block%3==1;
    public bool OnBranch=>BranchSide!=0;
    public int GateSide=>Expanded&&!OnBranch&&!Flying&&WallSide==0&&SectionZ<15?
        new Course(Seed,block).Entry:0;
    Move? queuedTurn;
    double turnExpires;
    public bool AtGate=>GateSide!=0&&Lane==GateSide&&SectionZ>=4&&SectionZ<=12;
    public float BranchHeight=>OnBranch?Deck(SectionZ):0;
    public static float Deck(float z)=>1.32f*Math.Clamp((z-12)/5,0,1)
        +.82f*Motion.Ease(24,28,z)-2.14f*Math.Clamp((z-33)/4,0,1);
    public static float DriftDeck(float z)=>Math.Clamp((z-21)*.24f,-.79f,.79f);
    bool routeClean;
    void EnterBranch(){
        BranchSide=Lane;routeClean=true;
        foreach(var m in Items){
            double z=m.At-block*Span;
            if(z==21&&m.Kind==Kind.Low)m.Kind=Kind.Gap;
            if(z>=16&&z<36&&m.Kind==Kind.Coin)m.Lane=BranchSide;
        }
    }
    void ExitBranch(){
        BranchSide=0;
        if(!routeClean)return;
        Shortcuts++;BranchCoins+=8;bonus+=250;PrizeTime=1.35f;
        VisitTime=Math.Max(0,VisitTime-1.25f);
        Signal?.Invoke(Cue.Clear);
    }
    public float Slip {get; private set;}
    public RaceTrack Track;
    public readonly Motion Body=new Motion();
    public Run(int seed=0,int[] progress=null,bool powers=true,bool festival=false,int mastery=0,bool arcade=false,int runner=-1,bool ranked=false){
        Ranked=ranked;
        if(ranked)RankMoves=new System.Collections.Generic.List<int>();
        this.arcade=arcade;
        if(arcade)pace=CameraSpeed=ArcadePace(0);
        Festival=festival;
        Signal+=cue=>Body.CueAt(cue,this);
        PowersEnabled=powers&&!festival;
        if(PowersEnabled&&runner>=0&&runner<Locker.Runners)
            remaining[(int)Signature(runner)]=5;
        Mastery=PowersEnabled?Math.Clamp(mastery,0,3):0;
        if(progress!=null)for(int j=0;j<Math.Min(PowerCount,progress.Length);j++)collected[j]=Math.Clamp(progress[j],0,8);
        heroId=Expanded&&runner>=0&&runner<Locker.Runners?runner:-1;
        Seed=seed;InitFamily();
        for(int i=0;i<Items.Length;i++) Items[i]=new Marker();
        for(int i=0;i<3;i++) Fill(i);
    }
    void Fill(int i){
        var route=new Course(Seed,i);
        Place(i,route.Entry);
        int n=(i%3)*Count;
        double origin=i*Span;
        void Add(Kind k,double z,int lane=0,int parent=0,float lift=0){
            var m=Items[n++];m.At=origin+z;m.Kind=k;m.Lane=lane;
            m.Paired=m.Locked=false;m.Aim=0;m.Parent=parent;m.Lift=lift;m.Attraction=0;m.Done=m.Warned=m.Removed=false;
        }
        var district=Journey.Route(i,Festival);
        int slot=0;
        void Pair(int at,int open){
            for(int lane=-1;lane<=1;lane++){
                if(lane==open)continue;
                Kind kind=i==0||Ranked?Kind.Pot:route.Hazard(slot);
                if(district==District.Darband){
                    if(i==0)kind=slot%2==0?Kind.Crate:Kind.Drums;
                    else if(kind==Kind.Cart)kind=Kind.Crate;
                }
                if(district==District.Lalehzar&&kind==Kind.Vendor)kind=Kind.Drums;
                Add(kind,at,lane);
                slot++;
            }
        }
        Pair(11,route.Entry);Pair(32,route.Middle);Pair(56,0);
        Add(route.Roof?Kind.Gap:Kind.Low,21,0,i%2);
        bool leap=route.JumpAgain;
        if(Expanded&&i>=3&&jumpHabit>=3)leap=false;
        if(Expanded&&i>=3&&jumpHabit<=-3)leap=true;
        Add(leap?Kind.Low:Kind.High,43,0,1-i%2);
        Add(!Ranked&&i%3==1?Kind.Truck:route.Laundry?Kind.Laundry:Kind.Rug,62);
        void Row(int at,int lane,int apex=0){
            for(int j=0;j<6;j++){
                double z=at+1.48*j, u=(z-apex)/3.35;
                Add(Kind.Coin,z,lane,0,apex==0?0:(float)Math.Max(0,1.34*(1-u*u)));
            }
        }
        Row(4,route.Entry);Row(16,route.Entry,21);Row(28,route.Middle);Row(38,route.Exit,leap?43:0);Row(50,0);
    }
    // Wall contact is distance-based so skates and slow motion use the same roof.
    public int WallSide {get;private set;}
    public float WallWeight {get;private set;}
    public int WallClears {get;private set;}
    float wallStart,wallHeight,exitAt,exitHeight,exitWeight;
    bool springOff;
    float RoofZ=>(float)(Distance%Span);
    public bool CanRide=>!Ranked&&!OnBranch&&Course.Elevated(block)&&RoofZ>=23&&RoofZ<=29&&
        Lane!=0&&Math.Abs(X-Lane*Width)<.17f&&!Flying&&Slide==0&&WallSide==0;
    void Attach(){
        WallSide=Lane;wallStart=RoofZ;wallHeight=Y;exitAt=0;
        JumpTime=buffer=0;
        Signal?.Invoke(Cue.Jump);
    }
    void Detach(bool spring){
        exitAt=RoofZ;exitHeight=Y;exitWeight=WallWeight;springOff=spring;
        if(spring){Steer(0);Signal?.Invoke(Cue.Jump);}
    }
    void Ride(){
        float z=RoofZ;
        if(exitAt==0&&z>=33)Detach(false);
        if(exitAt==0){
            WallWeight=Motion.Ease(wallStart,wallStart+1.85f,z);
            Y=wallHeight+(1.24f-wallHeight)*WallWeight;
        }else{
            float t=Math.Clamp((z-exitAt)/(springOff?4.8f:2.6f),0,1);
            WallWeight=exitWeight*(1-Motion.Ease(0,.52f,t));
            Y=exitHeight*(1-t*t)+(springOff?2.45f*t*(1-t):0);
            if(t>=1){
                WallSide=0;Landing=.14f;Signal?.Invoke(Cue.Land);
                if(buffer>0)Takeoff();
            }
        }
    }
    public void Pause(bool pause){Paused=pause;buffer=0;queuedTurn=null;}
    void Takeoff(){JumpTime=.001f;fall=Slide=buffer=0;Signal?.Invoke(Cue.Jump);}
    public void Input(Move m){
        if(Paused||!Alive)return;
        if(Ranked){RankedInput(m);return;}
        if(m==Move.Left||m==Move.Right){
            if(OnBranch&&SectionZ<36){
                if(SectionZ>36-Speed*.16f){
                    queuedTurn=m;turnExpires=Distance+.21*Speed;
                }
                return;
            }
            if(AtGate&&(m==Move.Left?-1:1)==GateSide){EnterBranch();return;}
        }
        if(Flying&&(m==Move.Jump||m==Move.Slide))return;
        if(WallSide!=0){
            if(m==Move.Jump){
                if(exitAt==0)Detach(true);
                else if(RoofZ-exitAt>(springOff?4.8f:2.6f)-Speed*.14f)buffer=.17f;
                return;
            }
            if(m==Move.Slide){
                WallSide=0;WallWeight=0;JumpTime=.001f;
            }else if(exitAt==0){
                if((m==Move.Left?-1:1)==WallSide)return;
                Detach(false);
            }
        }
        if(m==Move.Jump){
            if(JumpTime==0) Takeoff();
            else if(JumpTime>=Flight-(Mastery>=3?.24f:.17f))buffer=Mastery>=3?.26f:.19f;
        }else if(m==Move.Slide){
            if(Slide>.18f)return;
            buffer=0;Slide=.78f;
            if(JumpTime>0)fall=Y;
            Signal?.Invoke(Cue.Slide);
        }else{
            int target=Math.Max(-1,Math.Min(1,Lane+(m==Move.Left?-1:1)));
            if(target!=Lane){FamilyTurn(target-Lane);Steer(target);}
            else if(CanRide)Attach();
        }
    }
    void Steer(int target){
        startX=X;Lane=target;turn=0;
        float delta=Lane*Width-startX;
        float lanes=Math.Abs(delta)/Width;
        turnSpan=(.115f-.015f*Math.Clamp((pace-8)/6,0,1))*Math.Clamp((float)Math.Sqrt(lanes),.48f,1.48f);
        // Monotone cubic with a zero arrival velocity. Keep momentum during a
        // second flick, but brake immediately if the player changes direction.
        launchSpeed=Math.Sign(delta)*Math.Clamp(lateralSpeed*Math.Sign(delta),0,3*Math.Abs(delta)/turnSpan);
    }
    void Turn(float dt){
        if(turn<1){
            float u=turn=Math.Min(1,turn+dt/turnSpan),v=1-u,delta=Lane*Width-startX;
            X=u==1?Lane*Width:startX+delta*u*u*(3-2*u)+launchSpeed*turnSpan*u*v*v;
            lateralSpeed=6*delta*u*v/turnSpan+launchSpeed*v*(1-3*u);
        }
        Lean+=(Math.Clamp(lateralSpeed/15,-1,1)-Lean)*(1-(float)Math.Exp(-21*dt));
    }
    public void Advance(double seconds){
        if(Ranked){RankedAdvance(seconds);return;}
        while(seconds>1e-8&&!Paused&&(Alive||Capturing)){
            double dt=Math.Min(seconds,1.0/120);seconds-=dt;int before=BaseScore;bool twice=Alive&&Active(Power.Star);
            // Slow the entire simulation together. The envelope uses real, unpaused time.
            float scale=ClockRate;
            slow=Math.Max(0,slow-(float)dt);focusCooldown=Math.Max(0,focusCooldown-(float)dt);
            Step((float)dt*scale);
            if(Alive)Track?.Tick(this,dt);
            Body.Tick(this,(float)dt*scale);
            if(twice)bonus+=BaseScore-before;
        }
    }
    void Step(float dt){
        if(Capturing){
            Capture+=dt;Time+=dt;Flash=Math.Max(0,Flash-dt);immune-=dt;
            FamilyTick(dt);
            Y=Math.Max(0,Y-dt*5);CameraX+=(X-CameraX)*dt*8;CameraY*=1-dt*9;
            if(!Capturing)Signal?.Invoke(Cue.Lost);
            return;
        }
        double previousDistance=Distance;
        float priorY=Y,priorX=X,priorSlide=Slide;
        pace=arcade?ArcadePace(Distance):Pace(Distance);
        skateSpeed+=Math.Clamp(Boost-skateSpeed,-dt*.72f,dt*1.85f);
        CameraSpeed+=(Speed-CameraSpeed)*(1-(float)Math.Exp(-dt*9));
        if(Chain>0&&(ChainTime-=dt)<=0)BreakChain();
        Time+=dt;
        if(Ranked)Distance=++RankTicks/6d;else Distance+=Speed*dt;
        Slip=Math.Max(0,Slip-dt);
        Clean+=dt;
        if(Distance>=(block+1)*Span){block++;if(block>=2)Fill(block+1);}
        PrizeTime=Math.Max(0,PrizeTime-dt);
        if(queuedTurn.HasValue&&SectionZ>=36){
            var nextTurn=queuedTurn.Value;queuedTurn=null;
            if(Distance<=turnExpires)Input(nextTurn);
        }
        if(OnBranch&&SectionZ>=37)ExitBranch();
        Turn(dt);
        Cinematics.Follow(ref CameraX,ref panVelocity,X,20,dt);
        Slide=Math.Max(0,Slide-dt);Landing=Math.Max(0,Landing-dt);
        Flash=Math.Max(0,Flash-dt);immune-=dt;buffer-=dt;
        TickPowers(dt);FamilyTick(dt);
        if(WallSide!=0){
            Ride();
            if(previousDistance<block*Span+32.3&&RoofZ>=32.3f&&WallWeight>.8f){
                WallClears++;bonus+=100;Signal?.Invoke(Cue.Clear);
            }
        }else if(JumpTime>0){
            JumpTime+=dt;
            float u=JumpTime/Flight;
            Y=6*u*(1-u)*(1+.065f*4*u*(1-u));
            if(Slide>0)Y=fall*Math.Max(0,(Slide-.64f)/.14f);
            if(Y<=0){JumpTime=Y=0;Landing=.14f;Signal?.Invoke(Cue.Land);if(buffer>0)Takeoff();}
        }
        Hop+=(Y-Hop)*dt*6;Duck+=((Slide>.1f?1:0)-Duck)*dt*7;
        Cinematics.Follow(ref CameraY,ref liftVelocity,Y,17,dt);
        Stride+=dt*(1.38f+Speed*.076f)*(1-.59f*Y*(1-WallWeight));
        foreach(var m in Items){
            if(m.Done)continue;
            double dz=m.At-Distance;
            if(dz>18)continue;
            float dx=Math.Abs(X-m.Lane*Width);
            if(m.Kind==Kind.Coin){
                // Finish a pull already in progress even if its timer runs out.
                if(m.Attraction==0&&Pull>0&&dz<=Pull)m.Attraction=Pull;
                if(dz<-.5)m.Done=true;
                else if(dz<.55&&(m.Attraction>0||(Flying&&dx<.59f))){
                    m.Done=true;Coin(m);
                }
                else if(dz<.5&&dx<.59f&&Math.Abs(Y-m.Lift)<1.07f){
                    m.Done=true;Coin(m);
                }
                continue;
            }
            if(Ranked){RankedGate(m,dz);if(!Alive)return;continue;}
            bool obstacle=Course.LaneHazard(m.Kind);
            if(OnBranch&&obstacle&&m.At-block*Span==32){
                if(dz<0)m.Done=true;
                continue;
            }
            if(Expanded&&m.Throw&&!m.Locked&&dz<=Speed*LockLead){
                m.Locked=true;m.Aim=Width*(float)Math.Round(Predict(m.Parent)/Width);
                // Both throws share one height, so one correct gesture always clears them.
                m.Paired=Anger>=.58f||(Encounter==Visit.Relay&&VisitTime>0);
            }
            if(!m.Warned&&!obstacle&&dz<Speed*1.35&&(!Expanded||m.Locked||(m.Kind!=Kind.Low&&m.Kind!=Kind.High))){
                m.Warned=true;Signal?.Invoke(Cue.Windup);
            }
            bool hit=false,near=false;
            if(obstacle){
                float at=Course.Relative(m.Kind,(float)dz),depth=Course.Depth(m.Kind);
                if(at>depth)continue;
                float last=Course.Relative(m.Kind,(float)(m.At-previousDistance));
                float a=Math.Clamp((last-depth)/(last-at),0,1);
                float b=Math.Clamp((last+depth)/(last-at),0,1);
                hit=Course.Sweep(m.Kind,priorX-m.Lane*Width,X-m.Lane*Width,priorY,Y,a,b);
                if(!hit&&at>-depth)continue;
                near=!hit&&dx<Course.HalfWidth(m.Kind)+.19f&&Y<1;
            }else if(m.Kind==Kind.Truck){
                // Test the complete undercarriage, including a late lane change.
                float half=Course.Depth(m.Kind);
                if(dz>half)continue;
                float step=(float)(Distance-previousDistance);
                float from=Math.Clamp(1+((float)dz-half)/step,0,1);
                float to=Math.Clamp(1+((float)dz+half)/step,0,1);
                hit=Course.TruckHit(priorX,X,priorY,Y,priorSlide,Slide,from,to);
                if(!hit&&dz> -half)continue;
                near=!hit&&dx<.39f&&Slide<.14f;
            }else if(m.Kind==Kind.Gap){
                // Validate the entire two-metre opening, including early landings.
                if(OnBranch&&Convoy)dz+=DriftDeck(SectionZ);
                if(dz>1)continue;
                hit=Y<.08f;
                if(!hit&&dz> -1)continue;
                near=!hit&&Y<.48f;
            }else{
                if(dz>0)continue;
                float fraction=Math.Clamp((float)((m.At-previousDistance)/(Distance-previousDistance)),0,1);
                float height=priorY+(Y-priorY)*fraction;
                float slide=priorSlide+(Slide-priorSlide)*fraction;
                if(m.Locked){
                    float contactX=priorX+(X-priorX)*fraction;
                    RememberThrow(height>.38f);
                    if(m.Evaded(contactX,Lane)){
                        m.Done=true;Clears++;Dodges++;Escape=.54f;
                        Signal?.Invoke(Cue.Clear);
                        continue;
                    }
                }
                switch(m.Kind){
                    case Kind.Low: hit=height<.44f;near=!hit&&height<.78f;break;
                    case Kind.High: hit=height>.38f;near=!hit&&height>.14f;break;
                    case Kind.Rug: case Kind.Laundry:
                        hit=slide<=0||height>.18f;near=!hit&&slide<.16f;break;
                }
            }
            m.Done=true;
            if(hit){
                if(OnBranch)routeClean=false;
                if(Absorb()){if(!obstacle)Clears++;continue;}
                if(m.Kind==Kind.Gap)Slip=.36f;
                BreakChain();Hearts--;Clean=0;immune=.88f;Flash=.32f;FamilyHit();Signal?.Invoke(Cue.Hit);
                if(!Alive){buffer=0;return;}
            }else{
                if(!obstacle)Clears++;
                if(near){Near++;CloseCall();Signal?.Invoke(Cue.Close);}
                else if(!obstacle)Signal?.Invoke(Cue.Clear);
            }
        }
    }
}
}
