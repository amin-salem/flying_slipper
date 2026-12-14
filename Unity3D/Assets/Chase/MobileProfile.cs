using System;

namespace Tehran {
public readonly struct MobileProfile {
    public readonly string Name, Label;
    public readonly float Scale, Range;
    public readonly int Samples, Map;
    MobileProfile(string name,string label,float scale,int samples,int map,float range){
        Name=name;Label=label;Scale=scale;Samples=samples;Map=map;Range=range;
    }
    public static readonly MobileProfile[] All={
        new MobileProfile("Low","ﮏﺒﺳ",.72f,1,512,13),
        new MobileProfile("Medium","ﻂﺳﻮﺘﻣ",.90f,2,1024,22),
        new MobileProfile("High","ﻻﺎﺑ",1f,4,2048,32)
    };
    public static int Select(int saved,int ram,int vram){
        if(saved>=0&&saved<All.Length)return saved;
        if((ram>0&&ram<=3072)||(vram>0&&vram<768))return 0;
        return ram>=8192&&vram>=2048?2:1;
    }
}
}

namespace Tehran {
// A window of frame times prevents one expensive spawn from lowering resolution.
public sealed class FrameBudget {
    int frames,good,bad;
    float elapsed;
    public int Steps {get;private set;}
    public void Reset(){Steps=0;Clear();}
    void Clear(){frames=good=bad=0;elapsed=0;}
    public bool Sample(float dt,bool running){
        if(!running||dt<=0||dt>.25f){Clear();return false;}
        frames++;elapsed+=dt;
        if(elapsed<1)return false;
        float rate=frames/elapsed;
        frames=0;elapsed=0;
        good=rate>=57?good+1:0;
        bad=rate<49?bad+1:0;
        if(bad>=2&&Steps<2){Steps++;Clear();return true;}
        if(good>=12&&Steps>0){Steps--;Clear();return true;}
        return false;
    }
}
}
