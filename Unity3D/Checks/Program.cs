using Tehran;
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Collections.Generic;

static void Require(bool good,string message){if(!good)throw new Exception(message);}
foreach(var fps in new[]{12,30,60,120}){
    var r=new Run(powers:false);
    void To(double d){while(r.Distance<d){Require(r.Alive,"unexpected loss "+r.Distance);r.Advance(1.0/fps);}}
    void Lane(int n){while(n!=r.Lane)r.Input(n>r.Lane?Move.Right:Move.Left);}
    for(int i=0;i<30;i++){
        int d=64*i;var route=new Course(r.Seed,i);int s=route.Entry;
        Lane(s);To(d+21-.4*r.Speed);r.Input(Move.Jump);To(d+24.5);Lane(route.Middle);
        To(d+36);Lane(route.Exit);
        if(route.JumpAgain){To(d+43-.4*r.Speed);r.Input(Move.Jump);}
        To(d+47);Lane(0);To(d+59);r.Input(Move.Slide);To(d+64);
        Require(r.Hearts==3&&r.Clears==3*(i+1)&&r.Coins==30*(i+1),"route "+fps+" "+i+" coins "+r.Coins+" clears "+r.Clears);
    }
    Console.WriteLine($"{fps} Hz: {r.Distance:F1} m, {r.Coins} coins, {r.Clears} clears, {r.Hearts} hearts");
}
var game=new Run(powers:false);game.Input(Move.Jump);game.Advance(.74);game.Input(Move.Jump);game.Advance(.1);
Require(game.Y>0&&game.JumpTime<.1,"landing buffer");
game.Pause(true);double at=game.Distance;game.Advance(20);Require(at==game.Distance,"pause");
game.Pause(false);game.Input(Move.Slide);game.Advance(.18);Require(game.Y==0&&game.Slide>0,"drop");
game.Advance(90);Require(!game.Alive,"unattended run should end");
var aliPNG=File.ReadAllBytes("../Art/Ali/AliPaint.png");
Require(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(aliPNG))==
    "C0979BEB5AA230AB768C79BD3E6E4739F2B0B3EC391BA75367E871F655AD622B","Ali artwork changed");
foreach(string path in new[]{"Art/Ali/Ali","Art/Family/Mum","Art/Family/Dad","Art/Family/Slipper","Art/Alley/Tehran","Unity3D/Assets/Resources/pot","Unity3D/Assets/Resources/coin","Unity3D/Assets/Resources/ball"}){
    string file="../"+path+".glb";
    byte[] bytes;
    if(File.Exists(file+".gz")){
        using var s=new GZipStream(File.OpenRead(file+".gz"),CompressionMode.Decompress);
        using var m=new MemoryStream();s.CopyTo(m);bytes=m.ToArray();
    }else bytes=File.ReadAllBytes(file);
    var glb=new Glb(bytes);var doc=glb.Doc;int count=0;
    if(path=="Art/Alley/Tehran"){
        var names=doc["nodes"].Select(n=>(string)n["name"]).ToList();
        foreach(var side in new[]{-1,1})for(int h=0;h<8;h++)
            Require(names.Count(n=>n==$"House {side} • {h}")==1,"missing facade");
        Require(names.Contains("Plane tree 1")&&names.Contains("Plane tree 1 canopy"),"menu tree");
        Require(names.Count(n=>n.EndsWith(" canopy"))>=8,"wind nodes");
    }
    foreach(var mesh in doc["meshes"])foreach(var p in mesh["primitives"]){
        var a=p["attributes"];int n=glb.Read(a["POSITION"]).Length/3;
        Require(glb.Read(a["NORMAL"]).Length==3*n&&glb.Read(p["indices"]).All(x=>x>=0&&x<n),file);
        if(a["COLOR_0"]!=null)Require(glb.Read(a["COLOR_0"]).Length==3*n,file);
        if(a["JOINTS_0"]!=null){
            int joints=doc["skins"][0]["joints"].Count();
            Require(glb.Read(a["JOINTS_0"]).All(x=>x<joints)&&glb.Read(a["WEIGHTS_0"]).Length==4*n,file);
        }
        int actor=Array.IndexOf(new[]{"Art/Ali/Ali","Art/Family/Mum","Art/Family/Dad"},path);
        if(actor>=0&&(string)doc["materials"][(int)p["material"]]["name"]=="Paint"){
            var uv=glb.Read(a["TEXCOORD_0"]);var xyz=glb.Read(a["POSITION"]);
            int lids=0,hair=0,cloth=0,brow=0,smile=0;
            for(int j=0;j<n;j++){
                var d=CharacterMotion.At(actor,uv[2*j],uv[2*j+1],xyz[3*j],xyz[3*j+1],-xyz[3*j+2]);
                Require(Math.Abs(d.Lid)<.08&&Math.Abs(d.Fold)<.004,"deformation range");
                if(Math.Abs(d.Lid)>.002)lids++;
                if(d.Hair>.25)hair++;
                if(d.Cloth>.25)cloth++;
                if(d.Brow>.002)brow++;
                if(d.Smile>.002)smile++;
            }
            Console.WriteLine($"{path}: eyelids {lids}, brows {brow}, smile {smile}, hair {hair}, cloth {cloth}");
            Require(lids>20&&brow>8&&smile>5&&cloth>100&&(actor==1||hair>50),"missing character region");
            if(actor==0)Require(doc["nodes"].Count(t=>((string)t["name"]).StartsWith("Digit"))==8,"finger rig");
        }
        count+=n;
    }
    if(doc["animations"]!=null)foreach(var a in doc["animations"][0]["samplers"]){
        var times=glb.Read(a["input"]);Require(times.Length>=2&&times.Last()>0&&((string)a["interpolation"] is "LINEAR" or "STEP"),file);
        Require(glb.Read(a["output"]).All(float.IsFinite),file);
    }
    if(doc["images"]!=null)Require(glb.Picture().Length>1000,file);
    Console.WriteLine($"{file} {count} vertices");
}
var close=new Run(powers:false);
int calls=0;
close.Signal+=c=>{if(c==Cue.Close)calls++;};
close.Input(Move.Right);
while((21-close.Distance)/close.Speed>.095)close.Advance(1.0/240);
close.Input(Move.Jump);close.Advance(.24);
Require(close.Hearts==3&&calls==1&&close.Near==1,"single close-call reward");
var fast=new Run(powers:false);fast.Input(Move.Right);fast.Advance(.16);
Require(Math.Abs(fast.X-Run.Width)<.001,"lane timing");
fast.Input(Move.Jump);fast.Input(Move.Left);fast.Advance(.2);
Require(fast.Y>0&&Math.Abs(fast.X)<.001,"midair switch");
Console.WriteLine("Buffered jump, drop, pause, loss, near miss and midair steering passed");
var chase=new Run(powers:false);
chase.Input(Move.Right);chase.Advance(2.25);
Require(chase.Pursuit==1,"close opening");
chase.Input(Move.Jump);chase.Advance(1);
Require(chase.Pursuit>0&&chase.Pursuit<1,"falling back");
chase.Input(Move.Left);chase.Input(Move.Left);chase.Advance(1.7);
Require(chase.Hearts==3&&chase.Pursuit==0,"escape");
chase.Input(Move.Jump);chase.Advance(1.2);
Require(chase.Hearts==2&&chase.Pursuit==1,"catch up");
Console.WriteLine("Family pursuit passed");
var motion=new Run(powers:false);
motion.Input(Move.Right);motion.Advance(.132);
Require(Math.Abs(motion.X-Run.Width)<.001,"130ms turn");
motion.Input(Move.Left);motion.Advance(1.55);
Require(motion.Stumble>.8f&&motion.Speed<6.2f,"impact slowdown");
motion.Advance(.5);Require(motion.Speed>7.6f,"recovery");
int ends=0;motion.Signal+=cue=>{if(cue==Cue.Lost)ends++;};
while(motion.Alive)motion.Advance(.01);
double stop=motion.Distance;motion.Advance(.65);
Require(motion.Capturing&&motion.Distance==stop&&ends==0,"capture");
motion.Advance(5);Require(!motion.Capturing&&ends==1&&motion.Distance==stop,"one finish");
Console.WriteLine("Phase 8 movement and capture passed");
Require(MobileProfile.Select(-1,2048,1024)==0&&MobileProfile.Select(-1,4096,1024)==1&&MobileProfile.Select(-1,8192,2048)==2,"hardware defaults");
for(int j=0;j<3;j++){
    Require(MobileProfile.Select(j,8192,4096)==j,"remember choice");
    var samples=Enumerable.Range(0,600).Select(k=>CharacterMotion.Blink(k/100f,j)).ToArray();
    Require(samples.Max()>.9f&&samples.Min()==0&&samples.Count(f=>f>.1f)<50,"blink duration");
}
Console.WriteLine("Graphics defaults, overrides and blink timing passed");
var layouts=new HashSet<string>();
for(int section=-1;section<1000;section++){
    for(int side=0;side<2;side++){
        var row=Enumerable.Range(0,8).Select(h=>StreetPlan.Slot(section,side,h)).ToList();
        Require(row.Distinct().Count()==8&&row.Min()==0&&row.Max()==7,"frontage overlap");
        if(section==0)Require(row.SequenceEqual(Enumerable.Range(0,8)),"opening block changed");
        layouts.Add(string.Join(",",row));
    }
    Require(StreetPlan.Line(section,0)>=10&&StreetPlan.Line(section,1)<54,"line at seam");
}
Require(layouts.Count>=16,"street variety");
Require(StreetPlan.Fade(0)==0&&StreetPlan.Fade(.5f)==1&&StreetPlan.Fade(1)==0,"scene transition");
Console.WriteLine($"{layouts.Count} street orders, canopy bindings, football mesh and transition timing passed");

// Discover the open lane from the actual spawned markers, independently of Course.
foreach(int rate in new[]{12,30,60,120}){
    var testRoll=new Run(powers:false);
    testRoll.Input(Move.Slide);
    float previous=0,peak=0;
    for(int f=0;f<rate;f++){
        testRoll.Advance(1d/rate);
        Require(testRoll.Body.Turn>=previous&&testRoll.Body.Turn<=1,"roll reversal");
        previous=testRoll.Body.Turn;
        peak=Math.Max(peak,testRoll.Body.RollWeight);
    }
    Require(previous==1&&peak>.99f&&testRoll.Body.RollWeight==0,"roll recovery");
    var dive=new Run(powers:false);
    dive.Input(Move.Jump);dive.Advance(.31);dive.Input(Move.Slide);dive.Advance(.26);
    Require(dive.Body.RollWeight==0,"airborne slide");
}
Console.WriteLine("Phase 41 shoulder roll and dive passed");
for(int meter=0;meter<1536;meter++){
    float weather=Journey.Rain(meter);
    Require(weather>=0&&weather<=1&&Math.Abs(Journey.Rain(meter+1)-weather)<.05,"rain continuity");
    if(Journey.At(meter/64)==District.Bazaar)Require(weather==0,"covered bazaar");
}
for(int i=0;i<7;i++)for(int z=-45;z<=64;z++)
    Require(Journey.Walk(i,z)>0&&Journey.Walk(i,z)<64,"pedestrian crossing boundary");
Console.WriteLine("Phase 42 weather and sidewalk paths passed");
{
    var lateral=new Run(arcade:true);
    foreach(var item in lateral.Items)item.Done=true;
    var aimTest=Put(lateral,0,Kind.Low,6);
    lateral.Advance(.05);
    Require(aimTest.Locked&&aimTest.Warned,"telegraph");
    lateral.Input(Move.Left);lateral.Advance(.68);
    Require(aimTest.Aim==0&&lateral.Hearts==3&&lateral.Dodges==1,"evade locked throw");
    Require(!new Run(arcade:true,powers:false).Expanded,"competitive isolation");
    Console.WriteLine("Phase 45 locked aim and lateral escape passed");
    foreach(int hz in new[]{24,30,60,90,120})
    foreach(int parentId in new[]{0,1})
    foreach(Kind throwKind in new[]{Kind.Low,Kind.High})
    foreach(int action in new[]{0,1,2,3,4}){
        var testThrow=new Run(arcade:true);
        foreach(var item in testThrow.Items)item.Done=true;
        var targetThrow=Put(testThrow,0,throwKind,11);
        targetThrow.Parent=parentId;
        while((targetThrow.At-testThrow.Distance)/testThrow.Speed>Run.ActionLead(throwKind))
            testThrow.Advance(1d/hz);
        Require(targetThrow.Locked&&targetThrow.Aim==0,"aim before prompt");
        if(action==1)testThrow.Input(Move.Jump);
        if(action==2)testThrow.Input(Move.Slide);
        if(action==3)testThrow.Input(Move.Left);
        if(action==4)testThrow.Input(Move.Right);
        testThrow.Advance(.88);
        bool safe=action>=3||(throwKind==Kind.Low?action==1:action!=1);
        Require(targetThrow.Done&&testThrow.Hearts==(safe?3:2),"throw timing "+hz+" "+action+" "+throwKind);
    }
    Console.WriteLine("100 throw scenarios passed for both parents at 24–120 Hz");
}
foreach(int hz in new[]{12,30,60,120})for(int routeSeed=1;routeSeed<=8;routeSeed++){
    var pathRun=new Run(routeSeed,arcade:true);
    void DriveTo(double mark){
        while(pathRun.Distance<mark){Require(pathRun.Alive,"branch loss");pathRun.Advance(1d/hz);}
    }
    void PickLane(int dest){
        for(int j=0;j<2&&pathRun.Lane!=dest;j++)pathRun.Input(dest>pathRun.Lane?Move.Right:Move.Left);
    }
    for(int segment=0;segment<12;segment++){
        foreach(var drop in pathRun.Drops)drop.Done=true;
        int offset=segment*64,edge=new Course(routeSeed,segment).Entry;
        PickLane(edge);DriveTo(offset+7);pathRun.Input(edge<0?Move.Left:Move.Right);
        Require(pathRun.OnBranch,"branch entrance");
        DriveTo(offset+21-.4*pathRun.Speed);pathRun.Input(Move.Jump);DriveTo(offset+37.1);
        Require(pathRun.Shortcuts==segment+1&&pathRun.BranchCoins==8*(segment+1),"shortcut prize");
        if(pathRun.Items.Any(m=>m.At==offset+43&&m.Kind==Kind.Low)){
            DriveTo(offset+43-.38*pathRun.Speed);pathRun.Input(Move.Jump);
        }
        DriveTo(offset+47);PickLane(0);DriveTo(offset+59);pathRun.Input(Move.Slide);DriveTo(offset+64);
        Require(pathRun.Hearts==3,$"branch damage {hz}/{routeSeed}/{segment}");
        Require(float.IsFinite(pathRun.Body.Brace)&&Math.Abs(pathRun.Body.Recoil)<2,"landing and impact response");
    }
}
Console.WriteLine("Phase 46 384 clean shortcut sections at 12, 30, 60 and 120 Hz");
{
    var album=new Season{trials=null};
    album.Restore();
    var monday=new DateTime(2026,12,14,12,0,0,DateTimeKind.Utc);
    album.Refresh(monday);
    Require(album.Cup(250)==2&&album.Cup(249)==0&&album.Cup(500)==1,"cup repeats");
    album.Refresh(monday.AddDays(7));
    Require(album.weekBest==0&&album.Cup(100)==1,"week boundary");
    var collector=new Run(arcade:true){Coins=80};
    album.Train(0,collector);
    Require(album.Rare(0)&&!album.Rare(1),"independent trials");
    Console.WriteLine("Phase 48 old saves, runner unlock and weekly awards passed");
}
for(int hero=0;hero<Locker.Runners;hero++){
    var recharge=new Run(42,arcade:true,runner:hero,mastery:3);
    var perkSlot=Run.Signature(hero);
    foreach(var item in recharge.Items)item.Done=true;
    foreach(var pickup in recharge.Drops)pickup.Done=true;
    recharge.Coins=30;
    Require(!recharge.UseSkill(),"stack starter");
    recharge.Advance(5.1);recharge.Pause(true);
    Require(!recharge.UseSkill(),"paused skill");
    recharge.Pause(false);
    Require(recharge.UseSkill()&&recharge.Charge==0&&recharge.Left(perkSlot)==5.5f&&recharge.Collected(perkSlot)==0,"recharge "+hero);
    Require(!recharge.UseSkill()&&!new Run(arcade:true,powers:false,runner:hero){Coins=99}.UseSkill(),"no repeat or competitive perk");
}
{
    var buffered=new Run(19,arcade:true);
    foreach(var item in buffered.Items)item.Done=true;
    foreach(var pickup in buffered.Drops)pickup.Done=true;
    buffered.Input(Move.Right);
    while(buffered.Distance<6)buffered.Advance(.01);
    buffered.Input(Move.Right);
    while(buffered.Distance<35)buffered.Advance(.01);
    buffered.Input(Move.Left);
    Require(buffered.OnBranch&&buffered.Lane==1,"respect deck");
    buffered.Advance(.18);
    Require(buffered.Lane==0,"exit input retained");
    var traveler=new Season();
    var openingDay=new DateTime(2026,12,12,10,0,0,DateTimeKind.Utc);
    for(int visit=0;visit<3;visit++){
        traveler.Refresh(openingDay.AddDays(visit));
        Require(traveler.FestivalReward(traveler.day,999)>0&&traveler.FestivalReward(traveler.day,999)==0,"unique win");
    }
    Require(traveler.festivalWins==3&&traveler.boxes==5,"weekly festival bonus");
    traveler.Refresh(openingDay.AddDays(7));
    Require(traveler.festivalWins==0,"reset weekly wins");
    Require(Journey.RoseWind(608)==1&&Journey.RoseWind(511)==0,"rose wind interval");
}
Console.WriteLine("Phase 58 five runner recharges, weekly reward and competitive rules passed");
var seen=new HashSet<Kind>();
var orders=new HashSet<string>();
Require(Run.ActionSign(Kind.Low)==1&&Run.ActionSign(Kind.Gap)==1&&Run.ActionSign(Kind.High)==2&&
    Run.ActionSign(Kind.Rug)==3&&Run.ActionSign(Kind.Laundry)==3&&Run.ActionSign(Kind.Truck)==3&&Run.ActionSign(Kind.Pot)==0,"cue mapping");
Require(Run.ArcadePace(0)>Run.Pace(0)&&Run.ArcadePace(200)>Run.ArcadePace(100)&&Run.ArcadePace(3000)<15.51f,"pace");
Require(Enumerable.Range(0,5).Select(Run.Signature).Distinct().Count()==5,"distinct perks");
for(int id=0;id<5;id++){
    var start=new Run(arcade:true,runner:id);
    var perk=Run.Signature(id);
    Require(start.Left(perk)==5&&start.Collected(perk)==0&&!new Run(powers:false,runner:id).Active(perk)&&!new Run(festival:true,runner:id).Active(perk),"starter isolation");
}
foreach(bool arcade in new[]{false,true})
foreach(bool enabled in new[]{false,true}){
int picked=0;
for(int seed=1;seed<=64;seed++){
    var sim=new Run(seed,Enumerable.Repeat(seed%3==0?8:seed%3==1?3:0,Run.PowerCount).ToArray(),enabled,arcade:arcade,runner:arcade?seed%5:-1);
    sim.Picked+=_=>picked++;
    int fps=new[]{12,30,60,120}[(seed-1)%4];
    void Until(double target){
        while(sim.Distance<target){
            Require(sim.Alive,$"route lost {seed} at {sim.Distance}");
            sim.Advance(1d/fps);
        }
    }
    void Steer(int lane){
        while(sim.Lane!=lane){
            sim.Input(lane>sim.Lane?Move.Right:Move.Left);
            // Allow time for an actual second swipe across two lanes.
            if(sim.Lane!=lane)sim.Advance(.15);
        }
    }
    for(int block=0;block<48;block++){
        int origin=block*64;
        var markers=sim.Items.Where(m=>m.At>=origin&&m.At<origin+64).ToArray();
        Require(markers.Length==Run.Count,"pooled block count");
        foreach(var m in markers)seen.Add(m.Kind);
        var obstacles=markers.Where(m=>Course.LaneHazard(m.Kind)).ToArray();
        Require(obstacles.Length==6,"two obstacles per row");
        if(block%3==1){
            Require(obstacles.Select(m=>m.Kind).Distinct().Count()==6,"traffic bag");
            orders.Add(string.Join(",",obstacles.Select(m=>m.Kind)));
        }
        int Safe(int at)=>Enumerable.Range(-1,3).Single(l=>!obstacles.Any(m=>m.At==origin+at&&m.Lane==l));
        Steer(Safe(11));Until(origin+21-.4*sim.Speed);sim.Input(Move.Jump);
        Until(origin+24);Steer(Safe(32));Until(origin+35);
        Steer(markers.Single(m=>m.Kind==Kind.Coin&&m.At==origin+38).Lane);
        if(markers.Any(m=>m.At==origin+43&&m.Kind==Kind.Low)){
            Until(origin+43-.4*sim.Speed);sim.Input(Move.Jump);
        }
        Until(origin+47);Steer(Safe(56));Until(origin+59);sim.Input(Move.Slide);
        Until(origin+64);
        Require(sim.Hearts==3&&sim.Clears==3*(block+1),$"blocked route seed {seed}, block {block}");
    }
}
Require(orders.Count>200&&seen.Count==Enum.GetValues<Kind>().Length,"pattern variety and coverage");
Require(picked==(enabled?3072:0),"pickup count "+picked);
Console.WriteLine($"{picked} pickups, 64 seeds, 3072 sections, {orders.Count} traffic permutations, all obstacle types, no damage");
}
// Isolate each collision using the real input, fixed substeps and invulnerability logic.
static Run Probe(Kind kind,double at=3){
    var r=new Run(powers:false);
    foreach(var item in r.Items)item.Done=true;
    var m=r.Items[0];m.Kind=kind;m.At=at;m.Done=false;m.Lane=0;
    return r;
}
foreach(var kind in seen.Where(k=>Course.LaneHazard(k)||k==Kind.Gap||Course.Overhead(k))){
    var fail=Probe(kind);fail.Advance(.75);
    Require(fail.Hearts==2,"missed collision "+kind);
    var pass=Probe(kind);
    pass.Input(Course.Overhead(kind)?Move.Slide:kind is Kind.Gap or Kind.Cart or Kind.Barrier or Kind.Pot or Kind.Crate or Kind.Drums?Move.Jump:Move.Right);
    pass.Advance(.75);
    Require(pass.Hearts==3,"false positive "+kind);
}
var rear=Probe(Kind.Paykan);rear.Input(Move.Left);rear.Advance(.4);rear.Input(Move.Right);rear.Advance(.2);
Require(rear.Hearts==2,"side impact after front bumper");
var shortJump=Probe(Kind.Gap,5.9);shortJump.Input(Move.Jump);shortJump.Advance(1);
Require(shortJump.Hearts==2,"landing inside the gap");
Require(Course.Relative(Kind.Motorcycle,5)>Course.Relative(Kind.Bike,5)&&Course.Relative(Kind.Bike,5)>5,"traffic approach");
Require(Course.Floor(131)==0&&Course.Floor(138)==2.45f&&Course.Floor(174)==2.45f&&Course.Floor(182)==0,"roof profile");
Console.WriteLine("Individual collisions, side impact, short jump, traffic speeds and roof heights passed");

// Exercise real pickup crossings in an empty lane, without test-only grant APIs.
static Run Powered(Power p,int count=0){
    var r=new Run((int)p,Enumerable.Repeat(count,Run.PowerCount).ToArray());
    foreach(var item in r.Items)item.Done=true;
    foreach(var d in r.Drops)d.Done=true;
    var drop=r.Drops[0];drop.Done=false;drop.At=.6;drop.Lane=0;
    int countEvents=0;
    void CheckFirst(Power type){Require(type==p,"wrong rotation");countEvents++;}
    r.Picked+=CheckFirst;
    r.Advance(.09);
    Require(r.Active(p)&&countEvents==1,"pickup "+p);
    r.Picked-=CheckFirst;
    return r;
}
static Marker Put(Run r,int index,Kind k,double z,int lane=0){
    var m=r.Items[index];m.Done=false;m.Kind=k;m.At=z;m.Lane=lane;return m;
}
foreach(var p in Enum.GetValues<Power>()){
    var one=Powered(p);var two=Powered(p,2);var three=Powered(p,7);
    Require(one.Level(p)==1&&two.Level(p)==2&&three.Level(p)==3,"level "+p);
    Require(two.Duration(p)==one.Duration(p)*1.25f&&three.Duration(p)==one.Duration(p)*1.5f,"upgrade "+p);
    float left=one.Left(p);one.Pause(true);one.Advance(3);Require(one.Left(p)==left,"pause "+p);
    one.Pause(false);one.Advance(left+.05);Require(!one.Active(p),"expiry "+p);
    Require(!new Run().Active(p),"restart "+p);
}
var magnet=Powered(Power.Magnet);
Put(magnet,0,Kind.Coin,4,-1).Lift=1.34f;Put(magnet,1,Kind.Coin,4,1);
magnet.Advance(.7);Require(magnet.Coins==2,"magnet adjacent lanes and height");
var balloon=Powered(Power.Balloon);Put(balloon,0,Kind.Gap,8);Put(balloon,1,Kind.Laundry,16);
balloon.Input(Move.Jump);balloon.Input(Move.Right);balloon.Advance(1);
Require(balloon.Altitude>2.6f&&balloon.Y==0&&balloon.Lane==1,"flight steering");
balloon.Advance(3);Require(balloon.Altitude==0&&balloon.Guard>0&&balloon.Hearts==3&&balloon.Slip==0,"landing");
var pillow=Powered(Power.Cushion);Put(pillow,0,Kind.Low,3);Put(pillow,1,Kind.Paykan,14);
pillow.Advance(2);Require(pillow.Hearts==2&&pillow.Blocked==1&&!pillow.Active(Power.Cushion),"single shield");
var speed=Powered(Power.Skates);speed.Advance(1);Require(speed.Distance>9.5,"boost");
var gold=Powered(Power.Slipper);Put(gold,0,Kind.Rug,4);Put(gold,1,Kind.Motorcycle,16);Put(gold,2,Kind.Gap,24);
gold.Advance(4);Require(gold.Hearts==3&&gold.Slip==0&&gold.Flash==0,"invincibility");
var star=Powered(Power.Star);var plain=Powered(Power.Cushion);
foreach(var r in new[]{star,plain}){Put(r,0,Kind.Coin,4);Put(r,1,Kind.High,7);r.Advance(1);}
Require(star.Score==plain.Score*2&&star.Coins==1,"double score only");
var kick=Powered(Power.Football);var vendor=Put(kick,0,Kind.Vendor,8,1);var cart=Put(kick,1,Kind.Cart,12);
kick.Advance(.2);Require(kick.Target==cart&&!cart.Done,"kick selection");
kick.Advance(1.6);Require(kick.Goals==1&&cart.Removed&&!vendor.Removed&&kick.Hearts==3,"kick impact");
Console.WriteLine("Seven powers passed pickup, effects, pause, expiry, reset and three levels");
var overlap=Powered(Power.Cushion);
var extra=overlap.Drops[1];extra.Type=Power.Slipper;extra.Lane=0;extra.At=2;extra.Done=false;
Put(overlap,0,Kind.Low,4);Put(overlap,1,Kind.Low,55);
overlap.Advance(1);Require(overlap.Blocked==0&&overlap.Active(Power.Cushion),"slipper before shield");
overlap.Advance(6.5);Require(overlap.Blocked==1&&overlap.Hearts==3,"reserve shield after slipper");
var pull=Powered(Power.Magnet);
pull.Advance(7.7);Put(pull,0,Kind.Coin,pull.Distance+4,1);Put(pull,1,Kind.Coin,pull.Distance+10,1);
pull.Advance(1.5);Require(pull.Coins==1&&!pull.Active(Power.Magnet),"finish only existing pulls");
var skipped=new Run();skipped.Advance(2);Require(skipped.Drops[0].Done&&skipped.Collected(Power.Magnet)==0,"missed pickup");
Console.WriteLine("Overlapping protection, late magnet pulls and missed pickups passed");

// Phase 12. Replay independent family decisions at both frame-rate extremes.
static Run EmptyStreet(int seed){
    var r=new Run(seed,powers:false);
    foreach(var item in r.Items)item.Done=true;
    return r;
}
var family=EmptyStreet(42);
var said=new List<Line>();family.Speak+=said.Add;
family.Input(Move.Right);family.Advance(.1);
Require(family.Mum.Track>family.Dad.Track&&said.SequenceEqual(new[]{Line.Wait}),"opening reaction and tracking");
family.Advance(3);
Require(family.Mum.Energy<family.Dad.Energy&&family.Mum.Pressure<family.Dad.Pressure,"independent pursuit");
float drained=family.Mum.Energy;
family.Advance(3);
Require(family.Pursuit==0&&family.Mum.Energy>drained&&said.Contains(Line.Breath),"rest and recover");
Put(family,0,Kind.Low,family.Distance+.3);
family.Advance(.32);
Require(family.Mum.Pressure>family.Dad.Pressure&&family.Dad.Pressure>0,"sprint after stumble");
var visits=new HashSet<Visit>();var endings=new HashSet<Finale>();
for(int seed=0;seed<48;seed++){
    var a=EmptyStreet(seed);var b=EmptyStreet(seed);
    foreach(var r in new[]{a,b}){
        double dt=r==a?1d/12:1d/120;
        while(r.Visits==0&&r.Distance<160)r.Advance(dt);
        Require(r.Visits==1&&r.Hearts==3,"first random encounter");
        var caption=r.Caption;
        r.Pause(true);r.Advance(5);r.Pause(false);
        Require(r.Caption==caption,"paused caption");
        r.Advance(1.1);
        Require(r.Encounter==Visit.Dad?r.Dad.Pressure>.9f:r.Mum.Pressure>.9f,"encounter leader");
        if(r.Encounter==Visit.Relay){
            r.Advance(1.7);
            Require(r.Dad.Pressure>.9f&&r.Mum.Pressure==0,"relay handoff");
        }
        visits.Add(r.Encounter);
        r.Hearts=1;
        Put(r,0,Kind.Low,r.Distance+.25);
        int lost=0;r.Signal+=cue=>{if(cue==Cue.Lost)lost++;};
        r.Advance(.1);
        Require(r.Capturing&&r.VisitTime==0&&r.Caption>0,"encounter capture");
        Require(r.Reaction==(r.Ending==Finale.LostSlipper?Line.Shoes:r.Ending==Finale.FreezeFrame?Line.Pause:Line.Dinner),"final line");
        endings.Add(r.Ending);
        r.Advance(2);Require(lost==1&&r.Pursuit==1,"capture resolves once");
    }
    Require(a.Encounter==b.Encounter&&a.Ending==b.Ending,"frame-rate independent family choices");
}
Require(visits.Count==3&&endings.Count==3,"family variants");
Require(close.ClockRate<.6f,"near miss slow motion");
float frozen=close.ClockRate;close.Pause(true);close.Advance(2);
Require(close.ClockRate==frozen,"paused focus");close.Pause(false);
close.Advance(.4);Require(close.ClockRate==1&&calls==1,"normal speed restored");
foreach(var line in Enum.GetNames<Line>()){
    var bytes=File.ReadAllBytes("../assets/sfx/family/"+line+".ogg");
    Require(bytes.Length>4000&&System.Text.Encoding.ASCII.GetString(bytes,0,4)=="OggS","missing line "+line);
}
Console.WriteLine("48 seeds at 12 and 120 Hz, 3 encounters, 3 finales, stamina, recovery, slow motion and 8 voice files passed");

// Phase 13. Sample the real painted meshes to catch changes to bind axes and UVs.
foreach(var pair in new[]{("Ali/Ali",0),("Family/Mum",1),("Family/Dad",2)}){
    var model=new Glb(File.ReadAllBytes("../Art/"+pair.Item1+".glb"));
    int jaw=0,squint=0,cloth=0,sculpt=0;
    foreach(var mesh in model.Doc["meshes"])foreach(var primitive in mesh["primitives"]){
        if((string)model.Doc["materials"][(int)primitive["material"]]["name"]!="Paint")continue;
        var a=primitive["attributes"];
        var uv=model.Read(a["TEXCOORD_0"]);var xyz=model.Read(a["POSITION"]);
        for(int i=0;i<xyz.Length/3;i++){
            int actor=pair.Item2;
            var f=CharacterMotion.Features(actor,uv[2*i]*(actor==0?1774:1536),uv[2*i+1]*(actor==0?887:1024),
                xyz[3*i],xyz[3*i+1],-xyz[3*i+2]);
            Require(Math.Abs(f.Corner)<.006&&Math.Abs(f.Jaw)<.025&&Math.Abs(f.Ripple)<.019&&f.Volume<.023,"shape bounds");
            if(f.Jaw>.002)jaw++;
            if(f.Squint>.002)squint++;
            if(Math.Abs(f.Ripple)>.002)cloth++;
            if(f.Volume>.006)sculpt++;
        }
    }
    Console.WriteLine($"{pair.Item1} jaw {jaw}, squint {squint}, cloth {cloth}, contour {sculpt}");
    Require(jaw>3&&squint>3&&cloth>3&&(pair.Item2!=0||sculpt>50),"empty expression mask");
}
foreach(int side in new[]{-1,1})for(int h=0;h<8;h++){
    int sign=Cinematics.WindowSign(side,h);
    Require(Math.Abs(sign)==1&&(!Cinematics.Gate(side,h)||Math.Abs(sign*1.41+sign*1.69)>2.7),"frontage overlap");
}
for(int i=0;i<38400;i++){
    double d=i*.01;
    float height=Cinematics.Deck(d);
    Require(Math.Abs(height-Course.Floor(d))<.15&&Math.Abs(height-Cinematics.Deck(d+.01))<.0036,"camera ramp continuity");
}
foreach(int fps in new[]{12,30,60,120}){
    float level=0;
    for(int i=0;i<fps;i++)level=Cinematics.Speech(level,.2f,1f/fps);
    Require(level>.99&&level<=1,"voice attack");
    for(int i=0;i<fps;i++)level=Cinematics.Speech(level,0,1f/fps);
    Require(level<.001,"voice release");
}
for(int i=0;i<256;i++){
    float u=i/255f;
    float pulse=Cinematics.Pulse(u,1);
    Require(pulse>=0&&pulse<=1.00001,"gesture envelope");
    float field=Cinematics.Lens(7+10*u,1+.2f*u,2*u-1,u,u,1-u);
    Require(field>=47&&field<=69,"lens bounds");
}
Console.WriteLine("Phase 13 facial, wardrobe, frontage, camera, speech and gesture tests passed");

// Phase 14. Verify shoe trajectories and state transitions independently of Unity.
foreach(float testSpeed in new[]{5.6f,7.6f,10f,12.7f,15.24f})for(int actor=0;actor<3;actor++){
    float rate=actor==0?Motion.Frequency(testSpeed):actor==1?1.76f+testSpeed*.044f:1.47f+testSpeed*.044f;
    var last=Motion.Step(0,testSpeed,rate,actor);
    int contacts=0;
    for(int sample=1;sample<=1200;sample++){
        var current=Motion.Step(sample%1200/1200f,testSpeed,rate,actor);
        Require(Math.Abs(current.Reach-last.Reach)<.012&&Math.Abs(current.Pitch-last.Pitch)<1.5&&
            Math.Abs(current.Lift-last.Lift)<.004&&current.Lift>=0,"discontinuous stride");
        if(last.Contact*current.Contact>0){
            float slip=current.Reach-last.Reach+testSpeed/(rate*1200);
            Require(Math.Abs(slip)<.00001&&current.Lift==0,"stance velocity mismatch");
            contacts++;
        }
        last=current;
    }
    Require(contacts>45,"stance missing");
}
for(int i=0;i<500;i++){
    float diff=Math.Abs(Motion.Phase(.02f*i,-1)-Motion.Phase(.02f*i,1));
    Require(Math.Abs(diff-.5)<.00001,"alternating feet");
}
foreach(int fps in new[]{12,30,60,120}){
    var r=EmptyStreet(14);
    void AdvanceFor(double span){
        while(span>1e-8){double dt=Math.Min(1.0/fps,span);r.Advance(dt);span-=dt;}
    }
    r.Input(Move.Right);AdvanceFor(.1);
    Require(r.Body.Bank>.3&&r.Body.Trail<r.Body.Bank,"lane transfer");
    r.Input(Move.Left);AdvanceFor(.14);
    Require(r.Body.Bank<0,"reverse lean");
    r.Input(Move.Jump);AdvanceFor(.43);
    Require(r.Y>1.4&&Math.Abs(r.Body.Lead)==1,"jump drive");
    AdvanceFor(.45);
    Require(r.Body.Touchdown>.75,"landing compression");
    AdvanceFor(.44);
    Require(r.Body.Look>.4,"parent glance");
    r.Input(Move.Slide);AdvanceFor(.24);
    Require(r.Body.Low>.95&&r.Body.Look<.01,"low clearance");
    float pose=r.Body.Low;r.Pause(true);AdvanceFor(.6);
    Require(r.Body.Low==pose,"paused slide");
    r.Pause(false);r.Input(Move.Jump);AdvanceFor(.16);
    Require(r.Body.Low<.02&&r.Y>.5,"slide interruption");
    r.Input(Move.Slide);AdvanceFor(.24);
    Require(r.Body.Low>.95&&r.Y==0,"air drop");
    AdvanceFor(.65);
    Put(r,0,Kind.Low,r.Distance+.24);
    AdvanceFor(.16);Require(r.Body.Impact>.6,"impact");
    AdvanceFor(.27);Require(r.Body.Recover>.6&&r.Body.Impact==0,"recovery");
    AdvanceFor(.42);Require(r.Body.Recover==0,"regained stride");
}
Console.WriteLine("Phase 14 passed 18,000 stride samples, three rigs, five speeds and transitions at 12/30/60/120 Hz");

Require(Run.Pace(0)==7.6f&&Run.Pace(3000)>14&&Run.Pace(20000)<=14.21,"pace limits");
for(int d=1;d<3000;d++)
    Require(Run.Pace(d)>=Run.Pace(d-1)&&Run.Pace(d)-Run.Pace(d-1)<.015,"pace continuity");
Require(Run.Swipe(26,0,1000,null)==null&&Run.Swipe(29,0,1000,null)==Move.Right,"swipe threshold");
Require(Run.Swipe(100,0,1000,Move.Right)==null&&Run.Swipe(0,-60,1000,Move.Right)==Move.Slide,"held and chained gestures");
foreach(int hz in new[]{12,30,60,120}){
    var test=Probe(Kind.Low,30);
    test.Input(Move.Jump);test.Advance(.65);test.Input(Move.Jump);test.Input(Move.Left);
    for(double t=0;t<.17;t+=1d/hz)test.Advance(1d/hz);
    Require(test.JumpTime>0&&test.JumpTime<.14&&test.X==-Run.Width,"early jump buffer "+hz);
    var combo=Powered(Power.Star);var normal=Powered(Power.Cushion);
    foreach(var r in new[]{combo,normal}){
        for(int i=0;i<20;i++)Put(r,i,Kind.Coin,1+i*.36).Lift=0;
        for(int i=0;i<hz;i++)r.Advance(1d/hz);
        Require(r.Coins==20&&r.Multiplier==4,"combo cap");
        float left=r.ChainTime;r.Pause(true);r.Advance(2);r.Pause(false);
        Require(left==r.ChainTime,"paused combo");
    }
    Require(combo.Score==2*normal.Score&&normal.Score==(int)(10*normal.Distance)+25*(5+12+18+12),"star combo");
    normal.Advance(1.5);Require(normal.Multiplier==1&&normal.Chain==0,"combo timeout");
    Put(combo,22,Kind.Low,combo.Distance+.2);combo.Advance(.15);
    Require(combo.Hearts==2&&combo.Chain==0,"combo broken on hit");
}
foreach(Kind kind in seen.Where(Course.LaneHazard)){
    float edge=Course.HalfWidth(kind);
    Require(Course.Impact(kind,edge-.005f,0)&&!Course.Impact(kind,edge+.005f,0),"edge "+kind);
}
Console.WriteLine("Phase 15 pace, chained swipes, buffering, contacts, combos and double score passed");

var visited=new HashSet<District>();
for(int section=0;section<600;section++){
    var district=Journey.At(section);
    visited.Add(district);
    Require(Course.Elevated(section)==(district==District.Roofs),"district ramp alignment");
    Require(district==Journey.At(section+6),"district repeat");
    Require(section%3==(district switch{District.Alley or District.Garden=>0,District.Roofs=>2,_=>1}),"district pool ownership");
}
Require(visited.Count==5,"district coverage");
float prior=Journey.LightCycle(0);
for(int i=1;i<=7680;i++){
    float value=Journey.LightCycle(i*.1);
    Require(value>=0&&value<=1&&Math.Abs(value-prior)<.001,"light seam");
    prior=value;
}
Require(prior==0&&Journey.LightCycle(192)==1,"full daylight cycle");
for(int frame=-640;frame<=740;frame++){
    for(int car=0;car<5;car++){
        float z=Journey.Car(car,frame*.1f);
        Require(z>=2&&z<=62&&z<=Journey.Car(car,(frame-1)*.1f),"avenue bounds");
    }
}
Console.WriteLine("Phase 16 district pools, lighting, roof alignment and avenue traffic passed");

var account=new Locker();
Require(account.Has(0)&&account.Equip(1,0)&&account.Balance==0,"free runners");
Require(!account.Equip(0,1)&&account.Runner==1&&!account.Has(1),"failed purchase rollback");
for(int i=1;i<Locker.Shirts;i++){
    for(int coinIndex=0;coinIndex<30*i;coinIndex++)account.Earn();
    Require(account.Equip(1,i)&&account.Has(i)&&account.Balance==0,"shirt purchase");
    Require(account.Equip(0,i)&&account.Balance==0,"no repurchase");
    account=new Locker(account.Balance,account.Owned,account.Runner,account.Shirt);
    Require(account.Has(i)&&account.Shirt==i,"locker restore");
}
var ranks=new int[Run.PowerCount];
for(int i=0;i<ranks.Length;i++){
    Require(!account.Upgrade(ranks,i)&&ranks[i]==0,"no overdraft");
    for(int coinIndex=0;coinIndex<135;coinIndex++)account.Earn();
    Require(account.Upgrade(ranks,i)&&ranks[i]==3&&account.Balance==90,"tier two");
    Require(account.Upgrade(ranks,i)&&ranks[i]==8&&account.Balance==0,"tier three");
    Require(!account.Upgrade(ranks,i)&&new Run(0,ranks).Level((Power)i)==3,"max level");
}
Require(!account.Equip(0,Locker.Shirts)&&new Locker(-1,0,9,7).Shirt==0,"stored values");
Require(Locker.Reveal(0)==0&&Locker.Reveal(.1f)>0&&Locker.Reveal(.3f)==1,"reward reveal");
Console.WriteLine("Phase 17 runners, wardrobe, ownership restore, spend limits, seven upgrades and reveal passed");

foreach(string key in TehranScore.Names){
    var samples=TehranScore.Render(key);
    Require(samples.All(float.IsFinite)&&samples.Max(v=>Math.Abs(v))<.86,"clipping "+key);
    Require(samples.Average(v=>v*v)>.0001,"silent "+key);
    if(key=="Koocheh"||key=="Pursuit"||key=="Santur"||key=="Reed"||key=="Tar"||key=="Tombak")Require(samples.Length==16*TehranScore.Rate,"score synchronization");
}
foreach(var line in Enum.GetValues<Line>()){
    Require(Run.Address(line,0)==line,"Ali dialogue");
    Require(Run.Address(line,1)!=Line.Wait&&Run.Address(line,1)!=Line.Dinner&&Run.Address(line,1)!=Line.Remote,"wrong name");
    for(int tick=0;tick<=100;tick++)for(int take=0;take<3;take++){
        float f=Run.Inflection(line,tick*.01f,take);
        Require(f>.95f&&f<1.08f,"vocal range");
    }
}
foreach(int hz in new[]{12,30,60,120}){
    int last=0;
    for(int i=1;i<=hz*10;i++){
        int currentStep=Run.Footfall(i*2.7f/hz);
        Require(currentStep-last is 0 or 1,"step synchronization");last=currentStep;
    }
    Require(last==81,"stride count");
}
Require(Run.Intensity(1,14,0)>Run.Intensity(0,14,0)&&Run.Intensity(1,14,1)<Run.Intensity(1,14,0),"adaptive score");
Console.WriteLine("Phase 18 waveform levels, synchronized music, speech, steps and chase intensity passed");

var quest=new Season();
var startDay=new DateTime(2026,12,14,20,29,59,DateTimeKind.Utc);
quest.Refresh(startDay);
Require(quest.Claim(0)==5&&quest.Claim(0)==0&&quest.Claim(1)==0,"daily claim guard");
quest.Refresh(startDay.AddSeconds(1));
Require(quest.Claim(0)==7,"Tehran rollover");
quest.Refresh(startDay);
Require(quest.Claim(0)==0,"clock rollback");
quest.Finish(2500,100,80);
Require(quest.Claim(6)==0,"level gate");
quest.Finish(1200,100,40);
int boxesBefore=quest.boxes;
foreach(int id in new[]{3,2,1,7,5,6})Require(quest.Claim(id)>0&&quest.Claim(id)==0,"mission claim "+id);
Require(quest.boxes==boxesBefore+4,"daily and milestone chests");
for(int j=0;j<4;j++)Require(quest.Open(0)==5,"unique pair");
Require(quest.pairs==31&&quest.Open(95)==25,"collection complete");
quest.Refresh(startDay.AddDays(100));
Require(quest.streak==0&&quest.eventMeters==0&&quest.Taken(5),"season change");
Require(new Locker(0,1,2,0).Runner==2,"Nima");
foreach(int hz in new[]{12,30,60,120}){
    var r=EmptyStreet(42);
    r.Track=new RaceTrack();
    r.Input(Move.Right);
    for(int j=0;j<hz*5;j++)r.Advance(1d/hz);
    Require(r.Track.Samples.Count==25,"ghost frequency "+hz);
    r.Pause(true);r.Advance(3);Require(r.Track.Samples.Count==25,"ghost pause");
    int last=0;
    foreach(int v in r.Track.Samples){
        int dm=v/1000;
        Require(dm-last>=1&&dm-last<=29&&dm-last<=16+dm*.003&&v%1000<=269,"race bounds");
        Require(Math.Abs(RaceTrack.X(v)-r.X)<.06&&RaceTrack.Y(v)==0,"ghost pose");last=dm;
    }
}
Console.WriteLine("Phase 19 and 20 daily rollover, rewards, collection, race trace and pause passed");

var governor=new FrameBudget();
void Frames(int count,float hz,bool active=true){
    for(int i=0;i<count;i++)governor.Sample(1f/hz,active);
}
Frames(300,30,false);Frames(40,40);
Require(governor.Steps==0,"ignore idle and brief stutter");
Frames(240,40);Require(governor.Steps==2,"adaptive floor");
Frames(600,60);Require(governor.Steps==2,"recovery hysteresis");
Frames(960,60);Require(governor.Steps==0,"restore preset");
Console.WriteLine("Phase 21 frame governor passed");
var local=new BetaStats();
local.Frame(.016f);local.Frame(.033f);Require(local.SlowPercent==50,"slow frame ratio");
var phase59Window=new FrameWindow();
for(int i=0;i<240;i++)Require(!phase59Window.Add(1f/60,60),"short window");
for(int i=0;i<149;i++)Require(!phase59Window.Add(1f/30,30),"mixed targets");
Require(phase59Window.Add(1f/30,30)&&phase59Window.Count==150&&
    phase59Window.Millis==5000&&phase59Window.P95==34,"battery window");
local.Frame(1f/30,30);
Require(local.SlowPercent==33,"30 fps budget");
for(int i=0;i<120;i++)governor.Sample(.05f,30);
Require(governor.Steps==2,"battery quality floor");
for(int i=0;i<800;i++)governor.Sample(1f/30,30);
Require(governor.Steps==0,"battery recovery");
var phase59Route=new Run();
for(int step=0;step<6400;step++){
    double phase59Distance=64+step*.01;
    Require(phase59Route.Items.Count(m=>m.Kind==Kind.Coin&&m.At-phase59Distance>=-2&&m.At-phase59Distance<36)<=24,"coin prewarm");
}
Console.WriteLine("Phase 59 frame windows, battery adaptation and coin capacity passed");
var testStore=new TestPlatform();
var session=new StoreSession(testStore,testStore,"fixture");
Require(!session.Request("unknown",true)&&!session.Request("rewarded",false)&&
    !new StoreSession(null,null,"").Request("coins_small",true),"closed by default");
session.Request("coins_small",true);
Require(!session.Request("rewarded",true),"busy");
testStore.reply(false);Require(testStore.consumes==0,"verification failed");
session.Request("coins_small",true);testStore.reply(true);testStore.reply(true);
Require(testStore.consumes==1&&testStore.requests==2,"duplicate receipt callback");
session.Request("rewarded",true);testStore.reply(true);
Require(testStore.consumes==1&&testStore.requests==3,"rewarded proof");
session.Request("coins_small",true);session.Cancel();testStore.reply(true);
Require(testStore.consumes==1,"late callback");
Console.WriteLine("Phase 22 local diagnostics and simulated reward handoff passed");
for(int i=0;i<1000;i++){
    float u=i*.001f;
    Require(Math.Abs(Motion.Arm(u,-1)+Motion.Arm(u,1))<.00001f,"opposite arm swing");
    Require(Math.Abs(Motion.Arm(u,1)-Motion.Arm(u+1,1))<.00001f,"arm loop seam");
}
foreach(int hz in new[]{12,30,60,120}){
    var rehearsal=new Run(42,powers:false);
    float hairPeak=0,clothPeak=0;
    for(int f=0;f<hz*2;f++){
        if(f==hz/2)rehearsal.Input(Move.Jump);
        rehearsal.Advance(1d/hz);
        var pose=rehearsal.Body;
        hairPeak=Math.Max(hairPeak,Math.Abs(pose.FollowHair));
        clothPeak=Math.Max(clothPeak,Math.Abs(pose.FollowShirt));
        Require(Math.Abs(pose.WeightShift)<=1&&pose.Drive>=0&&pose.Drive<=1,"gait bounds");
    }
    Require(hairPeak>.1&&hairPeak<2&&clothPeak>.1&&clothPeak<2,"secondary motion");
    float held=rehearsal.Body.FollowHair;
    rehearsal.Pause(true);rehearsal.Advance(.4);
    Require(held==rehearsal.Body.FollowHair,"freeze secondary motion");
}
Console.WriteLine("Phase 23 arm symmetry, jump, damping and pause passed");
{
    float ox=50,oy=50;
    Require(Run.Drag(ref ox,ref oy,400,50,1000,Move.Right)==null&&ox==400,"hold");
    Require(Run.Drag(ref ox,ref oy,335,50,1000,Move.Right)==Move.Left,"reverse at fingertip");
    Require(Run.Drag(ref ox,ref oy,430,81,1000,null)==null,"ambiguous diagonal");
    Require(!Run.IsTap(.6f,1,1000)&&Run.IsTap(.18f,9,1000),"long press");
    Require(Course.Sweep(Kind.Bike,-1,1,0,0,.2f,.8f),"swept crossing");
    Require(!Course.Sweep(Kind.Bike,-1,1,0,0,.84f,1),"after rear bumper");
    Require(!Course.Sweep(Kind.Pot,0,0,0,1,.9f,1),"takeoff before pot");
    foreach(int hz in new[]{12,30,60,120}){
        float x=0,v=0;
        for(int i=0;i<hz;i++){
            Cinematics.Follow(ref x,ref v,1,20,1f/hz);
            Require(x>=0&&x<=1.00001f,"pan overshoot");
        }
        Require(Math.Abs(x-1)<.0001f,"pan convergence");
    }
}
Console.WriteLine("Phase 25 swipe reversal, taps, swept contacts and camera damping passed");
foreach(int hz in new[]{12,30,60,120}){
    float fraction=0,peak=0;
    for(int f=0;f<=hz*3;f++){
        float t=(float)f/hz;
        float u=Cinematics.BallFraction(t),bounce=Cinematics.BallRise(t);
        Require(u>=fraction&&u<=1&&float.IsFinite(bounce),"kick continuity");
        if(t<=Cinematics.KickAt)Require(u==0&&bounce==0,"windup");
        if(t>Cinematics.SplashAt)Require(u==1&&Math.Abs(bounce)<.1f,"splash");
        fraction=u;peak=Math.Max(peak,bounce);
    }
    Require(peak>.59f&&Math.Abs(Cinematics.BallRise(Cinematics.OpeningLength))<.001,"ball settles");
}
Console.WriteLine("Phase 26 courtyard trajectory and splash timing passed");
foreach(bool festival in new[]{true,false}){
    var places=new HashSet<District>();
    for(int i=0;i<120;i++){
        var district=Journey.Route(i,festival);
        places.Add(district);
        Require(Journey.Route(i+12,festival)==district,"12 section scenery cycle");
        Require(i%3==(district switch{District.Garden or District.Alley or District.Darband or District.Kashan=>0,District.Roofs or District.Yazd=>2,_=>1}),"district pool");
    }
    Require(places.Contains(District.Kashan)&&places.Contains(District.Yazd),"rose garden and desert skyline");
    Require(places.Contains(District.Darband)&&places.Contains(District.Lalehzar),"festival districts");
}
for(int theme=0;theme<4;theme++){
    var s=new Season{day=42,season=theme};
    Require(s.FestivalReward(41,999)==0&&s.FestivalReward(42,s.FestivalGoal-1)==0,"wrong day or short run");
    Require(s.FestivalReward(42,s.FestivalGoal)==25&&s.boxes==1,"prize");
    Require(s.FestivalReward(42,999)==0&&s.boxes==1&&s.festivalBest==999,"no repeat prize");
    s.Refresh(startDay);
    Require(s.festivalBest==0&&s.FestivalReward(s.day,999)==s.Prize,"next day");
}
for(int seed=1;seed<=64;seed++){
    var tour=new Run(seed,festival:true,arcade:true);
    Require(!tour.PowersEnabled&&tour.Drops.All(d=>d.Done),"power-free festival");
    void Reach(double at){while(tour.Distance<at){Require(tour.Alive,"festival route");tour.Advance(1d/60);}}
    void Change(int target){while(tour.Lane!=target)tour.Input(tour.Lane<target?Move.Right:Move.Left);}
    for(int block=0;block<3;block++){
        int d=64*block;var route=new Course(seed,block);
        Change(route.Entry);Reach(d+21-.4*tour.Speed);tour.Input(Move.Jump);Reach(d+24.5);
        Change(route.Middle);Reach(d+36);Change(route.Exit);
        if(route.JumpAgain){Reach(d+43-.4*tour.Speed);tour.Input(Move.Jump);}
        Reach(d+47);Change(0);Reach(d+59);tour.Input(Move.Slide);Reach(d+64);
    }
    Require(tour.Hearts==3,"safe festival route");
    for(int theme=0;theme<4;theme++)
        Require(Season.EventValue(theme,(int)tour.Distance,tour.Coins,tour.Clears,tour.LongestChain)>=Season.EventGoal(theme),"unreachable festival challenge "+theme);
}
Require(new Locker(0,31,2,4).Owned==31,"previous save migration");
foreach(int i in new[]{3,4}){
    var costume=new Locker(400);
    Require(costume.Equip(i,i+2),"new wardrobe");
    var saved=new Locker(costume.Balance,costume.Owned,i,i+2);
    Require(saved.Runner==i&&saved.Shirt==i+2,"new wardrobe restore");
}
Console.WriteLine("Phase 28 district pooling, 64 festival routes, four goals, daily claims and wardrobe passed");
foreach(int hz in new[]{24,30,60,90,120}){
    var flick=new Run(powers:false);
    flick.Input(Move.Left);flick.Advance(.16);
    flick.Input(Move.Right);flick.Advance(.05);
    float x0=flick.X;
    flick.Input(Move.Right);flick.Advance(.005);
    Require(flick.X>x0+.045f,"retain lateral momentum");
    flick.Input(Move.Left);float edgeX=flick.X;
    for(int i=0;i<hz/4;i++){
        flick.Advance(1d/hz);
        Require(flick.X>=edgeX&&flick.X<=0,"bounded reversal");
        edgeX=flick.X;
    }
    Require(flick.X==0,"lane settled");
}
{
    float ax=0,ay=0;
    Require(Run.Drag(ref ax,ref ay,4,42,1000,Move.Right)==Move.Jump,"short corner");
    Require(Run.Drag(ref ax,ref ay,-42,0,1000,Move.Right)==null,"reject reversal jitter");
}
Console.WriteLine("Phase 33 momentum, counter-steering and swipe corners passed");
foreach(int hz in new[]{12,30,60,120}){
    foreach(int side in new[]{-1,1}){
        var dodge=Probe(Kind.Truck);
        dodge.Input(side<0?Move.Left:Move.Right);dodge.Advance(.72);
        Require(dodge.Hearts==3&&dodge.Clears==1,"side bypass");
        for(int mode=0;mode<4;mode++){
            var roof=new Run(powers:false);
            foreach(var m in roof.Items)m.Done=true;
            void ReachRoof(double atRoof){
                while(roof.Distance<128+atRoof){
                    Require(roof.Alive,"unexpected parkour loss");
                    roof.Advance(1d/hz);
                }
            }
            Move outward=side<0?Move.Left:Move.Right;
            roof.Input(outward);roof.Input(outward);
            Require(roof.WallSide==0,"no street wall");
            ReachRoof(16);
            Put(roof,0,Kind.Gap,149);Put(roof,1,Kind.Barrier,160,side);
            ReachRoof(21-.4*roof.Speed);roof.Input(Move.Jump);
            ReachRoof(mode==3?28:24);roof.Input(outward);
            Require(roof.WallSide==side,"wall attach");
            ReachRoof(30);
            roof.Pause(true);double freeze=roof.Distance;roof.Advance(1);roof.Pause(false);
            Require(freeze==roof.Distance,"wall pause");
            if(mode==2)roof.Input(Move.Slide);
            if(mode==1){ReachRoof(32.4);roof.Input(Move.Jump);}
            ReachRoof(38);
            Require(roof.WallSide==0&&roof.Y==0&&roof.WallWeight==0,"return to bridge");
            Require(roof.Hearts==(mode==2?2:3)&&roof.WallClears==(mode==2?0:1),"wall result "+mode);
            if(mode==1)Require(roof.X==0,"spring to center");
        }
    }
}
Require(Course.TruckHit(0,1.28f,0,0,.4f,.3f,0,1),"wheel crossing");
Require(Course.TruckHit(0,0,0,0,.01f,0,0,1),"slide expired under truck");
Require(!Course.TruckHit(0,0,0,0,.01f,0,0,.5f),"slide ended after truck");
Console.WriteLine("Phase 34 wall routes, spring, drop, wheel and truck clearance passed");
foreach(int hz in new[]{12,30,60,120}){
    var trick=EmptyStreet(42);
    trick.Input(Move.Right);trick.Advance(.2);trick.Input(Move.Left);
    trick.Advance(.32);
    Require(trick.Feints==1&&trick.Mum.WrongFoot>.8f&&trick.Dad.Gap>2.3,"wrong foot both parents");
    float pose=trick.Dad.WrongFoot;trick.Pause(true);trick.Advance(.9);trick.Pause(false);
    Require(trick.Dad.WrongFoot==pose,"paused feint");
    trick.Input(Move.Right);trick.Advance(1);
    Require(trick.Feints==1&&trick.Dad.WrongFoot==0&&trick.Hearts==3,"feint cooldown and recovery");
    var follow=EmptyStreet(7);
    Put(follow,0,Kind.Gap,4);Put(follow,1,Kind.Rug,10);
    follow.Input(Move.Jump);float peak=0,crouch=0;
    for(int t=0;t<hz*2;t++){
        if(t==hz)follow.Input(Move.Slide);
        follow.Advance(1d/hz);peak=Math.Max(peak,follow.Mum.Vault);crouch=Math.Max(crouch,follow.Dad.Duck);
    }
    Require(peak>.7f&&crouch>.85f,"parents react at own position");
}
{
    var longRun=EmptyStreet(5);
    while(longRun.Distance<1100){
        foreach(var m in longRun.Items)m.Done=true;
        longRun.Advance(.1);
    }
    Require(longRun.Difficulty==1&&longRun.Visits>=4&&longRun.Hearts==3,"late chase escalation");
}
Console.WriteLine("Phase 35 feints, cooldown, obstacle reactions and escalating pursuits passed");
Require(Run.Countermelody(0,0,0,0)==0&&Run.Countermelody(1,18,1,0)==1,"layer endpoints");
Require(Run.Countermelody(1,18,1,1)<.2f&&Run.Countermelody(0,0,1,0)>.5f,"focus and wall music");
{
    var footsteps=EmptyStreet(42);
    Require(Run.ParentGain(footsteps.Mum)>.1f,"opening footsteps");
    footsteps.Advance(6);
    Require(Run.ParentGain(footsteps.Dad)==0&&Run.ParentGain(footsteps.Mum)==0,"distant footsteps silent");
}
Console.WriteLine("Phase 36 score layers and parent step levels passed");
{
    var profile=new Season{mastery=null};profile.Restore();
    Require(profile.mastery.Length==5&&profile.Tier(0)==0,"old save");
    var training=EmptyStreet(42);
    Put(training,0,Kind.Coin,50);training.Advance(6.5);
    Require(training.Stamps==1,"first district stamp");
    profile.mastery[1]=119;profile.stamps=126;
    Require(profile.Train(1,training)==2&&profile.Tier(1)==1&&profile.Tier(0)==0,"runner unlock and collector");
    Require(profile.Train(1,training)==0,"no repeat award");
    var veteran=new Run(mastery:3);veteran.Input(Move.Jump);veteran.Advance(.59);veteran.Input(Move.Jump);veteran.Advance(.24);
    Require(veteran.Y>0&&veteran.JumpTime<.1,"mastery buffer");
    Require(new Run(festival:true,mastery:3).Mastery==0&&new Run(powers:false,mastery:3).Mastery==0,"equal races");
}
Console.WriteLine("Phase 37 mastery, migration, collectibles and equal races passed");
Require(Math.Abs(RaceTrack.Margin(new[]{15000,30000},.3,2.5)-.25f)<.001f&&RaceTrack.Margin(new[]{15000},2,3)==1.5f,"ghost interpolation and finish");
Console.WriteLine("Phase 38 ghost margins passed");
{
    var eventSave=new Season();
    foreach(var item in new[]{(new DateTime(2026,3,24),1,50),(new DateTime(2026,12,19),2,36),(new DateTime(2027,2,20),3,9)}){
        eventSave.Refresh(item.Item1);
        int start=eventSave.day;
        Require(eventSave.Holiday==item.Item2&&eventSave.FestivalGoal==item.Item3,"calendar and objective");
        Require(eventSave.FestivalReward(start,item.Item3-1)==0&&eventSave.FestivalReward(start,item.Item3)==40,"holiday prize");
        Require(eventSave.FestivalReward(start,999)==0,"duplicate");
        eventSave.Refresh(item.Item1.AddDays(1));
        Require(eventSave.FestivalReward(start,999)==0,"expired attempt");
    }
    Require(eventSave.keepsakes==7&&eventSave.boxes==3,"keepsake collection");
    var normalDay=new Season();normalDay.Refresh(new DateTime(2026,7,10));
    Require(normalDay.Holiday==0&&normalDay.Prize==25,"ordinary festival");
    var edge=new Season();edge.Refresh(new DateTime(2026,12,14,20,29,59));
    Require(edge.Holiday==0,"before Yalda week");
    edge.Refresh(new DateTime(2026,12,14,20,30,0));
    Require(edge.Holiday==2,"Yalda week Tehran midnight");
}
Console.WriteLine("Phase 39 calendar, goals, keepsakes and rollover passed");
{
    var cp=new CourtyardPass();
    var utc=new DateTime(2026,12,16,20,29,59,DateTimeKind.Utc);
    int dayId=Season.Day(utc);
    cp.Refresh(dayId,8100);
    int routeSeed=cp.Seed;
    Require(cp.TakeAttempt()&&cp.TakeAttempt()&&cp.TakeAttempt()&&!cp.TakeAttempt(),"three counted starts");
    var other=new CourtyardPass();other.Refresh(dayId,8100);
    Require(other.Seed==routeSeed,"same route");
    var dailyA=new Run(routeSeed,powers:false,arcade:true);
    var dailyB=new Run(other.Seed,powers:false,arcade:true);
    for(int tick=0;tick<120;tick++){dailyA.Advance(1d/30);dailyB.Advance(1d/60);dailyB.Advance(1d/60);}
    Require(Math.Abs(dailyA.Distance-dailyB.Distance)<.1&&!dailyA.PowersEnabled,"comparable challenge");
    Require(cp.Record(dayId,123)&&!cp.Record(dayId,12)&&cp.best==123,"personal best");
    string code=CourtyardPass.Invite(dayId,123);
    Require(other.ReadInvite(code)==123&&other.ReadInvite(code+"x")==0&&other.ReadInvite(null)==0,"invite");
    Require(!cp.Reward(dayId,4.99f)&&cp.Reward(dayId,5)&&!cp.Reward(dayId,6),"promo length and daily cap");
    cp.Refresh(Season.Day(utc.AddSeconds(1)),8100);
    Require(cp.Seed!=routeSeed&&cp.attempts==0&&cp.best==0&&cp.ReadInvite(code)==0&&!cp.Record(dayId,999),"midnight");
    Require(!cp.Reward(dayId,10)&&cp.Reward(dayId+1,5),"expired promo");
    Require(!cp.Finish(0,0,1,100),"locked episode");
    for(int i=0;i<5;i++){
        int goal=CourtyardPass.Goals[i];
        Require(!cp.Finish(i,30,i,goal-1)&&cp.Finish(i,300,i,goal)&&!cp.Finish(i,30,i,goal),"story threshold and replay");
    }
    Require(cp.album==31&&cp.episodes==31&&cp.stars==45,"collection and tier");
    Require(!other.Select(4)&&!other.Claim(0,false),"insufficient");
    int wallet=cp.threads;
    Require(cp.Select(2)&&cp.equipped==2&&cp.Select(2)&&cp.equipped==-1&&cp.threads==wallet-20,"equip and remove");
    Require(cp.Claim(0,false)&&!cp.Claim(0,false)&&!cp.Claim(0,true)&&!cp.Claim(2,false),"pass claims");
    cp.preview=true;Require(cp.Claim(0,true)&&!cp.Claim(0,true),"test premium");
    cp.Refresh(dayId+2,8101);
    Require(!cp.preview&&cp.stars==0&&cp.plus==0&&cp.free==0&&cp.album==31&&cp.owned==4,"season preserves collection");
    var activity=new BetaStats();
    foreach(int offset in new[]{0,0,1,2,7,30})activity.Visit(dayId+offset);
    Require(activity.activeDays==5&&activity.returns==7,"local return windows");
    Console.WriteLine("Club episodes, daily challenges, invites, retention, cosmetics and pass checks passed");
}
{
    foreach(var phone in new[]{(320,568,32,32),(360,640,24,24),(390,844,44,34),(412,915,35,25),(432,960,38,18),(768,1024,24,24)}){
        float space=(phone.Item2-phone.Item3-phone.Item4)*400f/phone.Item1-12;
        float h=Math.Max(space,MenuMetrics.Minimum);
        var ui=new MenuMetrics(h);
        Require(ui.LogoY-2>56&&ui.LogoY+ui.Logo/2+2<ui.RunnerY,"header spacing");
        Require(ui.RunnerY+48+10<ui.PlayY&&ui.PlayY+ui.Play+10<h-ui.Dock,"play spacing");
        Require(ui.Play>=58&&ui.Dock>=83,"native targets");
    }
    foreach(int aimLane in new[]{-1,0,1})foreach(bool doubleThrow in new[]{false,true}){
        var m76=new Marker{Locked=true,Paired=doubleThrow,Aim=aimLane*Run.Width,Kind=Kind.Low};
        int free=0;
        for(int lane=-1;lane<=1;lane++){
            bool threatened=m76.Dangerous(lane);
            if(!threatened)free++;
            Require(m76.Evaded(lane*Run.Width,lane)!=threatened,"lane diagram matches collision");
        }
        Require(free==(doubleThrow?1:2),"safe lanes");
    }
    foreach(int hz in new[]{24,30,60,90,120})foreach(int direction in new[]{-1,1}){
        var test76=new Run(arcade:true);
        foreach(var item in test76.Items)item.Done=true;
        var marker76=Put(test76,0,Kind.Low,14);
        while(!marker76.Locked)test76.Advance(1d/hz);
        float startAim=marker76.Aim;
        test76.Input(direction<0?Move.Left:Move.Right);
        test76.Advance(.14);
        Require(Math.Abs(test76.Body.Plant)<1&&Math.Abs(test76.Body.CounterTilt)<1,"counter rotation");
        test76.Advance(.9);
        Require(marker76.Aim==startAim&&test76.Dodges==1&&test76.Hearts==3,"early escape remains safe");
    }
    var edge76=new Marker{Locked=true,Aim=0,Kind=Kind.Low};
    Require(edge76.Evaded(.42f*Run.Width,1)&&!edge76.Evaded(.42f*Run.Width,0)&&
        !edge76.Evaded(.2f*Run.Width,1),"swipe commitment and reversal");
    Console.WriteLine("Phase 70–76 phone layout, lane safety, timing, counterbalance and reversal checks passed");
}
{
    foreach(int hz in new[]{12,30,60,90,120}){
        var dailyRace=new Run(42,powers:false,ranked:true);
        for(int i=0;i<hz/2;i++)dailyRace.Advance(1d/hz);
        dailyRace.Input(Move.Right);dailyRace.Input(Move.Left);
        dailyRace.Paused=true;dailyRace.Advance(1);dailyRace.Paused=false;
        while(dailyRace.Alive)dailyRace.Advance(1d/hz);
        Require(dailyRace.RankTicks==336&&dailyRace.RankMoves.SequenceEqual(new[]{121}),"daily cadence");
    }
    var emptyRace=new Run(42,powers:false,ranked:true);
    emptyRace.Advance(6);
    Require(emptyRace.RankTicks==192,"three missed gates");
    var oddRace=new Run(42,powers:false,ranked:true);
    foreach(var move in new[]{121,410,1419}){
        oddRace.Advance((move/4-oddRace.RankTicks)/60d);oddRace.Input((Move)(move%4));
    }
    oddRace.Advance(10);
    Require(oddRace.RankTicks==510,"odd meter finish");
    var full=new Run(42,powers:false,ranked:true);
    for(int s=0;s<60;s++){
        var c=new Course(42,s);
        void Do(int t,Move action){
            full.Advance((s*384+t-full.RankTicks)/60d);
            full.Input(action);
        }
        Do(30,c.Entry>0?Move.Right:Move.Left);
        Do(102,Move.Jump);
        for(int j=0;j<Math.Abs(c.Middle-c.Entry);j++)Do(144+12*j,c.Middle>c.Entry?Move.Right:Move.Left);
        if(c.JumpAgain)Do(234,Move.Jump);
        if(c.Middle!=0)Do(306,c.Middle<0?Move.Right:Move.Left);
        Do(354,Move.Slide);
    }
    full.Advance(1);
    Require(full.RankTicks==Run.RankedLimit&&full.Clears==360&&!full.Alive,"daily finish");
    var pass80=new CourtyardPass();
    pass80.Refresh(21,3);
    pass80.Finish(0,29,-1,0);
    Require(pass80.threads==0,"minimum effort");
    pass80.Finish(0,30,-1,0);
    Require(pass80.threads==8&&pass80.Select(0)&&pass80.threads==0,"first color");
    for(int i=0;i<10;i++)pass80.Finish(0,30,-1,0);
    Require(pass80.threads==4&&pass80.stars==11,"short repeat cap");
    pass80.Refresh(22,3);pass80.Finish(0,300,-1,0);
    Require(pass80.threads==9&&pass80.owned==1,"new day distance bonus");
    Require(RankedInvite.Parse(21,"fd-21-83ejwu")=="83EJWU"&&RankedInvite.Parse(22,"FD-21-83EJWU")==null&&RankedInvite.Parse(21,"")==""&&RankedInvite.Parse(21,"FS-21-33-45")==null,"invitation day");
    Console.WriteLine("Daily replay, invitations and progression checks passed");
}
class TestPlatform:IRewardPlatform,IRewardLedger {
    public int consumes,requests;
    public Action<bool> reply;
    public void Purchase(string sku,Action<string> done){done("fixture");done("duplicate");}
    public void ShowRewarded(Action<string> done)=>done("completed");
    public void Consume(string receipt)=>consumes++;
    public void VerifyAndCredit(string account,string sku,string proof,Action<bool> done){requests++;reply=done;}
}
