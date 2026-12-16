using System;
namespace Tehran {
public readonly struct MenuMetrics {
    public readonly float Logo,LogoY,Dock,Play,PlayY,RunnerY;
    public const float Minimum=662;
    public MenuMetrics(float height){
        float h=Math.Max(Minimum,height);
        Logo=Math.Min(312,h*.35f);
        LogoY=Math.Max(60,h*.087f);
        Dock=Math.Clamp(h*.126f,83,106);
        Play=Math.Clamp(h*.09f,58,79);
        PlayY=h-Dock-Play-h*.039f;
        RunnerY=PlayY-48-h*.019f;
    }
}
}
