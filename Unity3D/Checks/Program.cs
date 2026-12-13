using Tehran;
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Collections.Generic;

static void Require(bool good,string message){if(!good)throw new Exception(message);}
foreach(var fps in new[]{12,30,60,120}){
    var r=new Run();
    void To(double d){while(r.Distance<d){Require(r.Alive,"unexpected loss "+r.Distance);r.Advance(1.0/fps);}}
    void Lane(int n){while(n!=r.Lane)r.Input(n>r.Lane?Move.Right:Move.Left);}
    for(int i=0;i<30;i++){
        int d=64*i,s=new[]{1,-1,-1,1,-1,1,1,-1}[i%8];
        Lane(s);To(d+21-.4*r.Speed);r.Input(Move.Jump);To(d+24.5);Lane(-s);
        To(d+36);Lane(i%3==2?0:s);
        if(i%3==1){To(d+43-.4*r.Speed);r.Input(Move.Jump);}
        To(d+47);Lane(0);To(d+59);r.Input(Move.Slide);To(d+64);
        Require(r.Hearts==3&&r.Clears==3*(i+1)&&r.Coins==30*(i+1),"route "+fps+" "+i+" coins "+r.Coins+" clears "+r.Clears);
    }
    Console.WriteLine($"{fps} Hz: {r.Distance:F1} m, {r.Coins} coins, {r.Clears} clears, {r.Hearts} hearts");
}
var game=new Run();game.Input(Move.Jump);game.Advance(.74);game.Input(Move.Jump);game.Advance(.1);
Require(game.Y>0&&game.JumpTime<.1,"landing buffer");
game.Pause(true);double at=game.Distance;game.Advance(20);Require(at==game.Distance,"pause");
game.Pause(false);game.Input(Move.Slide);game.Advance(.18);Require(game.Y==0&&game.Slide>0,"drop");
game.Advance(90);Require(!game.Alive,"unattended run should end");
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
var close=new Run();
int calls=0;
close.Signal+=c=>{if(c==Cue.Close)calls++;};
close.Input(Move.Right);
while((21-close.Distance)/close.Speed>.095)close.Advance(1.0/240);
close.Input(Move.Jump);close.Advance(.24);
Require(close.Hearts==3&&calls==1&&close.Near==1,"single close-call reward");
var fast=new Run();fast.Input(Move.Right);fast.Advance(.16);
Require(Math.Abs(fast.X-Run.Width)<.001,"lane timing");
fast.Input(Move.Jump);fast.Input(Move.Left);fast.Advance(.2);
Require(fast.Y>0&&Math.Abs(fast.X)<.001,"midair switch");
Console.WriteLine("Buffered jump, drop, pause, loss, near miss and midair steering passed");
var chase=new Run();
chase.Input(Move.Right);chase.Advance(2.25);
Require(chase.Pursuit==1,"close opening");
chase.Input(Move.Jump);chase.Advance(1);
Require(chase.Pursuit>0&&chase.Pursuit<1,"falling back");
chase.Input(Move.Left);chase.Input(Move.Left);chase.Advance(1.7);
Require(chase.Hearts==3&&chase.Pursuit==0,"escape");
chase.Input(Move.Jump);chase.Advance(1.2);
Require(chase.Hearts==2&&chase.Pursuit==1,"catch up");
Console.WriteLine("Family pursuit passed");
var motion=new Run();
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
