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
    int frames,good,bad,lastTarget;
    float elapsed;
    public int Steps {get;private set;}
    public void Reset(){Steps=0;Clear();}
    void Clear(){frames=good=bad=0;elapsed=0;}
    public bool Sample(float dt,bool running)=>Sample(dt,running?60:0);
    public bool Sample(float dt,int target){
        if(target!=lastTarget){Clear();lastTarget=target;}
        if(target<=0||!(dt>0&&dt<=.25f)){Clear();return false;}
        frames++;elapsed+=dt;
        if(elapsed<1)return false;
        float rate=frames/elapsed;
        frames=0;elapsed=0;
        good=rate>=target*.95f?good+1:0;
        bad=rate<target*.85f?bad+1:0;
        if(bad>=2&&Steps<2){Steps++;Clear();return true;}
        if(good>=12&&Steps>0){Steps--;Clear();return true;}
        return false;
    }
}
}

namespace Tehran {
// A reusable millisecond histogram. The last bin includes stalls of 500 ms or longer.
public sealed class FrameWindow {
    readonly int[] bins=new int[501];
    int target,frames;
    double elapsed;
    public int Count {get;private set;}
    public int Millis {get;private set;}
    public int P95 {get;private set;}
    public void Clear(){
        if(frames!=0)Array.Clear(bins,0,bins.Length);
        elapsed=0;frames=0;
    }
    public bool Add(float seconds,int hz){
        if(hz!=target){Clear();target=hz;}
        if(hz<=0||!(seconds>0&&seconds<=5)){Clear();return false;}
        bins[Math.Min(500,(int)Math.Ceiling(seconds*1000d))]++;
        frames++;
        elapsed+=seconds;
        if(elapsed<5)return false;
        Count=frames;Millis=(int)Math.Round(elapsed*1000);
        int rank=(frames*95+99)/100;
        for(int i=0;i<bins.Length;i++){
            rank-=bins[i];
            if(rank<=0){P95=i;break;}
        }
        Clear();
        return true;
    }
}
}
