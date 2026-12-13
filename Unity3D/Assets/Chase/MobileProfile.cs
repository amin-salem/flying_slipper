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
