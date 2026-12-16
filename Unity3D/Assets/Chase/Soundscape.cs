using UnityEngine;
using System.Collections.Generic;

namespace Tehran {
public sealed partial class ChaseGame {
    AudioEchoFilter courtyardEcho;
    AudioSource drums,wind,water,market,steps,runnerFx,streetFx;
    AudioSource tar,tombak,reed,rain,santur,mumSteps,dadSteps,turnFx,passFx;
    int mumPlant,dadPlant,lastFeint,lastPass,lastBell;
    AudioSource[] layers;
    readonly Dictionary<string,AudioClip> bank=new Dictionary<string,AudioClip>();
    bool scoreOn,dialogueOn,fxOn,ambientOn,guideOn;
    AudioSource airLoop,guideSource;
    int footIndex,carIndex,birdSection;
    float nextBreath,trafficTime,duck;
    readonly int[] readings=new int[8];
    AudioSource Channel(string loop=null){
        var source=gameObject.AddComponent<AudioSource>();
        source.playOnAwake=false;
        if(loop!=null){source.clip=bank[loop];source.volume=0;source.loop=true;}
        return source;
    }
    void BuildAudio(){
        foreach(string key in new[]{"Koocheh","Pursuit","Stone","Board","Grass","Wheel","Horn","Engine",
            "Bird","Fountain","Wind","Chime","Laugh","Breath","Effort","Santur","Skid","Sandal","Heel","Tile","RemoteClick","Underpass","BazaarBell","StreetAir","CourtyardWater","Rise","Stay","Duck","CoinBell","Reed","Rainfall","Whirr","Thump","Tar","Tombak","Swallow","Landing"})
            bank[key]=Resources.Load<AudioClip>("Staged/sound-"+key);
        bank["Kick"]=Resources.Load<AudioClip>("Staged/sfx-kick");
        bank["Splash"]=Resources.Load<AudioClip>("Staged/sound-Splash");
        bank["Crowd"]=Resources.Load<AudioClip>("Staged/sound-Crowd");
        music=Channel("Koocheh");drums=Channel("Pursuit");wind=Channel("Wind");
        guideSource=Channel();guideSource.priority=5;airLoop=Channel("StreetAir");
        water=Channel("CourtyardWater");market=Channel("Crowd");
        tar=Channel("Tar");tombak=Channel("Tombak");
        reed=Channel("Reed");rain=Channel("Rainfall");santur=Channel("Santur");mumSteps=Channel();dadSteps=Channel();
        turnFx=Channel();passFx=Channel();
        steps=Channel();runnerFx=Channel();streetFx=Channel();
        sounds=Channel();var calls=Group("Family calls",transform,Vector3.zero).gameObject;
        voice=calls.AddComponent<AudioSource>();voice.playOnAwake=false;
        courtyardEcho=calls.AddComponent<AudioEchoFilter>();
        courtyardEcho.delay=78;courtyardEcho.decayRatio=.21f;courtyardEcho.wetMix=.055f;
        voice.priority=8;voice.volume=.85f;
        var cut=calls.AddComponent<AudioHighPassFilter>();
        cut.cutoffFrequency=85;cut.highpassResonanceQ=1;
        layers=new[]{tar,tombak,reed,rain,guideSource,airLoop,music,drums,wind,water,market,steps,runnerFx,streetFx,sounds,voice,santur,mumSteps,dadSteps,turnFx,passFx};
        scoreOn=PlayerPrefs.GetInt("scoreOn",1)!=0;
        dialogueOn=PlayerPrefs.GetInt("dialogueOn",0)!=0;
        guideOn=PlayerPrefs.GetInt("guideOn",1)!=0;
        ambientOn=PlayerPrefs.GetInt("ambientOn",1)!=0;
        fxOn=PlayerPrefs.GetInt("fxOn",1)!=0;
        MixOptions();
    }
    void MixOptions(){
        foreach(var src in layers)
            src.mute=src==guideSource?!guideOn:src==rain||src==airLoop||src==wind||src==water||src==streetFx||src==market?!ambientOn:
                src==voice?!dialogueOn:src==tar||src==tombak||src==reed||src==music||src==drums||src==santur?!scoreOn:!fxOn;
    }
    void AudioToggle(float height,float y,string title,string key,ref bool flag){
        bool toggle=ToggleRow(y,height,title,flag);
        if(!toggle)return;
        flag=!flag;PlayerPrefs.SetInt(key,flag?1:0);PlayerPrefs.Save();MixOptions();
    }
    void StopAudio(){
        foreach(var source in layers)source.Stop();
    }
    void PauseAudio(bool paused){
        foreach(var source in layers)if(paused)source.Pause();else source.UnPause();
    }
    void StartAudio(){
        StopAudio();
        mumPlant=dadPlant=lastFeint=0;lastPass=lastBell=-1;
        footIndex=0;carIndex=-1;birdSection=-1;nextBreath=6;soundedAt=-1;trafficTime=0;duck=1;
        double start=AudioSettings.dspTime+.08;
        foreach(var source in layers)if(source.loop){source.volume=0;source.PlayScheduled(start);}
    }
    double soundedAt=-1;
    int sign;
    Marker guided;
    float signEta,nextBird;
    void Prompt(Marker marker,float eta){
        guided=marker;
        sign=0;
        if(!guideOn||marker==null||eta>(marker.Locked?Run.LockLead:Run.ActionLead(marker.Kind)))return;
        sign=Run.ActionSign(marker.Kind);
        signEta=eta;
        if(marker.Locked&&(eta>Run.ActionLead(marker.Kind)||!marker.Dangerous(run.Lane)))return;
        if(soundedAt==marker.At||run.Paused)return;
        soundedAt=marker.At;
        guideSource.PlayOneShot(bank[sign==1?"Rise":sign==2?"Stay":"Duck"],.52f);
    }
    void DrawPrompt(float top){
        if(Event.current.type!=EventType.Repaint)return;
        float time=Mathf.Clamp01(signEta/Run.ActionLead(guided.Kind));
        float y=top+64;
        Color tint=sign==1?honey:sign==2?cream:new Color32(90,240,240,255);
        if(!guided.Locked)Badge(new Rect(151,y,235,54),"",16);
        string label=sign==1?Labels.Jump:sign==2?"ﺮﭙﻧ":Labels.Slide;
        if(guided.Locked){
            bool safe=!guided.Dangerous(run.Lane);
            if(safe){label="ﻦﻣﺍ ﺮﯿﺴﻣ";tint=new Color32(90,240,205,255);}
            else if(signEta>Run.ActionLead(guided.Kind)){label="ﻩﺪﺑ ﯽﻟﺎﺧ ﺎﺟ";tint=honey;}
            Badge(new Rect(151,y,235,76),"",16);
            for(int lane=-1;lane<=1;lane++){
                bool danger=guided.Dangerous(lane);
                float left=165+(lane+1)*70;
                Round(new Rect(left,y+36,65,21),danger?red:sea,7);
                Letter(new Rect(left,y+35,65,21),danger?"×":"–",17,Color.white);
                if(run.Lane==lane)Round(new Rect(left+17,y+57,31,3),cream,1);
            }
            string propName=guided.Paired?"ﻭﺩ ﺮﻫ":guided.Parent==0?"ﯽﯾﺎﭙﻣﺩ":"ﻝﺮﺘﻨﮐ";
            Letter(new Rect(160,y+1,217,33),label+"  •  "+propName,17,tint);
            Round(new Rect(165,y+65,205,4),lagoon,2);
            Round(new Rect(165,y+65,205*Mathf.Clamp01(signEta/Run.LockLead),4),tint,2);
            return;
        }
        if(guided.Throw){
            string item=guided.Paired?"ﻭﺩ ﺮﻫ":guided.Parent==0?"ﯽﯾﺎﭙﻣﺩ":"ﻝﺮﺘﻨﮐ";
            label=label+"  •  "+item;
        }
        Letter(new Rect(161,y+2,215,37),label,19,tint);
        Round(new Rect(169,y+41,199,5),lagoon,2);
        Round(new Rect(169,y+41,199*time,5),tint,2);
    }
    void HomeAudio(){
        water.volume=.26f;water.panStereo=.21f;water.Play();
        airLoop.volume=.082f;airLoop.Play();
        music.volume=.085f;music.Play();
        nextBird=Time.unscaledTime+1.6f;
    }
    void ParentStep(Pursuer parent,AudioSource source,ref int last,bool mother){
        int plant=Mathf.FloorToInt(2*parent.Cycle+(mother?0:.43f));
        if(plant==last)return;
        last=plant;
        float gain=Run.ParentGain(parent);
        if(gain<.005f)return;
        source.panStereo=Mathf.Clamp((parent.Position-run.CameraX)*.39f,-.79f,.79f);
        source.pitch=.94f+.055f*(plant%2)+.04f*parent.Energy;
        source.PlayOneShot(bank[mother?"Sandal":"Heel"],gain*duck);
    }
    void MixStreet(){
        if(ready&&Time.unscaledTime>=nextBird){
            nextBird=Time.unscaledTime+Random.Range(6f,11f);
            streetFx.pitch=Random.Range(.86f,1.08f);streetFx.panStereo=Random.Range(-.57f,.57f);
            streetFx.PlayOneShot(bank["Bird"],.115f);
        }
        if(ready||run.Paused||(!run.Alive&&!run.Capturing))return;
        float dt=Time.unscaledDeltaTime;
        bool talking=(voice.isPlaying&&dialogueOn)||(guideSource.isPlaying&&guideOn);
        duck=Mathf.MoveTowards(duck,talking?.34f:1,dt*(talking?9:2));
        if(voice.isPlaying&&dialogueOn){
            float u=voice.time/voice.clip.length;
            voice.pitch=recordedLines.Contains(run.Reaction)?1:Run.Inflection(run.Reaction,u,readings[(int)run.Reaction]);
            bool mother=(int)run.Reaction%2==0;
            float offset=(mother?run.Mum.Position:run.Dad.Position)-run.CameraX;
            voice.panStereo=Mathf.Clamp(offset*.21f,-.42f,.42f);
            float edge=Mathf.Min(1,Mathf.Min(voice.time/.024f,(voice.clip.length-voice.time)/.074f));
            voice.volume=(.69f+.21f*run.Pursuit)*Mathf.Clamp01(edge);
        }
        int section=(int)(run.Distance/Run.Span);
        float z=(float)(run.Distance%Run.Span);
        var place=Journey.Route(section,run.Festival);
        float intensity=Run.Intensity(run.Pursuit,run.Speed,run.Focus);
        void Fade(AudioSource src,float target,float rate){
            src.volume=Mathf.MoveTowards(src.volume,target*duck,dt*rate);
        }
        float enclosure=place==District.Bazaar?.14f:place==District.Alley?.06f:0;
        float shelter=place==District.Bazaar?1:place==District.Alley?.42f:0;
        courtyardEcho.delay=Mathf.MoveTowards(courtyardEcho.delay,88-43*shelter,dt*62);
        airLoop.panStereo=Mathf.Sin(run.Time*.43f)*.16f;
        water.panStereo=Mathf.Clamp(.36f+run.CameraX*.18f,-.56f,.56f);
        market.panStereo=Mathf.Sin(run.Time*.73f)*.26f;
        courtyardEcho.wetMix=Mathf.MoveTowards(courtyardEcho.wetMix,enclosure,dt*.57f);
        float roses=Journey.RoseWind(run.Distance);
        Fade(tar,(place==District.Yazd||place==District.Kashan?.23f:run.OnBranch?.17f:.026f)*(1-run.Caught),.23f);
        Fade(tombak,(.04f+.13f*run.Anger+.09f*Mathf.Clamp01(run.Chain/24f))*(1-run.Caught),.58f);
        Fade(reed,(place==District.Garden||place==District.Darband||run.OnBranch?.145f:.028f)*(1-run.Caught),.31f);
        Fade(rain,Journey.Rain(run.Distance)*.23f,.25f);
        Fade(santur,.21f*Run.Countermelody(run.Pursuit,run.Chain,run.WallWeight,run.Focus)*(1-run.Caught),.56f);
        Fade(airLoop,place==District.Avenue?.22f:place==District.Roofs?.085f:.135f,.32f);
        Fade(music,.15f*(1-.64f*run.Caught),1.6f);
        Fade(drums,.225f*intensity*(1-run.Caught),.75f);
        Fade(water,(place==District.Garden||place==District.Darband)?.28f:.025f+.23f*roses,.34f);
        Fade(market,(place==District.Bazaar||place==District.Lalehzar)?.18f:0,.31f);
        Fade(wind,Journey.Rain(run.Distance)*.18f+(run.Flying?.24f:place==District.Roofs?.14f:.045f),.27f);
        sounds.volume=Mathf.MoveTowards(sounds.volume,talking?.38f:.78f,dt*(talking?5:1.55f));
        passFx.volume=Mathf.MoveTowards(passFx.volume,talking?.69f:1,dt*4);
        if(!run.Alive)return;
        ParentStep(run.Mum,mumSteps,ref mumPlant,true);
        ParentStep(run.Dad,dadSteps,ref dadPlant,false);
        if(lastFeint!=run.Feints){
            lastFeint=run.Feints;turnFx.panStereo=Mathf.Clamp(run.X*.42f,-.6f,.6f);
            turnFx.PlayOneShot(bank["Skid"],.36f*duck);
        }
        if(section%3==1&&lastPass!=section&&z>=62-run.Speed*.35f&&z<62){
            lastPass=section;passFx.panStereo=-run.X*.47f;
            passFx.PlayOneShot(bank["Underpass"],(run.Lane==0?.42f:.17f)*duck);
        }
        if(place==District.Bazaar&&lastBell!=section&&z>8){
            lastBell=section;passFx.panStereo=.46f;passFx.PlayOneShot(bank["BazaarBell"],.13f*duck);
        }
        int foot=Run.Footfall(run.Stride);
        if(foot!=footIndex){
            footIndex=foot;
            if(run.WallWeight>.55f){
                steps.pitch=.96f+.06f*(foot%2);steps.panStereo=.63f*run.WallSide;
                steps.PlayOneShot(bank["Tile"],.27f*duck);
            }else if(run.Y==0&&run.Altitude==0&&!run.Flying&&run.Slide==0&&run.Slip==0){
                bool skating=run.Active(Power.Skates);
                if(!skating||foot%3==0){
                    string sound=skating?"Wheel":run.OnBranch||place==District.Roofs&&z>=26&&z<38?"Board":place==District.Garden?"Grass":"Stone";
                    steps.pitch=.9f+run.Speed*.011f+(foot%2)*.052f;
                    steps.panStereo=foot%2==0?-.13f:.13f;
                    steps.PlayOneShot(bank[sound],.18f*duck);
                }
            }
        }
        if(!talking&&run.Time>=nextBreath&&!runnerFx.isPlaying&&!run.Flying){
            runnerFx.pitch=1+intensity*.09f;
            runnerFx.PlayOneShot(bank["Breath"],.04f);
            nextBreath=run.Time+Mathf.Lerp(5.2f,2.1f,intensity);
        }
        if((place==District.Alley||place==District.Garden||place==District.Kashan)&&section!=birdSection&&z>5){
            birdSection=section;streetFx.panStereo=.45f;streetFx.PlayOneShot(bank[roses>0?"Swallow":"Bird"],.16f);
        }
        if(place==District.Avenue){
            for(int j=0;j<5;j++){
                int id=section*5+j;
                if(id<=carIndex||Journey.Car(j,z)-z>9)continue;
                carIndex=id;streetFx.panStereo=j%2==0?-.53f:.53f;
                streetFx.PlayOneShot(bank["Engine"],.19f*duck);
                if(j==3)streetFx.PlayOneShot(bank["Horn"],.08f*duck);
            }
        }
        if(run.Time>=trafficTime)foreach(var m in run.Items){
            if(m.Kind!=Kind.Motorcycle||m.Done||m.Removed||m.At-run.Distance>8||m.At<=run.Distance)continue;
            trafficTime=run.Time+1.6f;streetFx.panStereo=m.Lane*.47f;
            streetFx.PlayOneShot(bank["Engine"],.17f*duck);break;
        }
    }
}
}
