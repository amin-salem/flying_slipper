using System;
namespace Tehran {
public static class StreetPlan {
    // An odd stride permutes all eight frontages without gaps or duplication.
    public static int Slot(int block,int side,int house){
        if(block==0)return house;
        uint seed=unchecked((uint)block*2654435761u+(side>0?1013904223u:0u));
        int step=1+2*(int)((seed>>29)&3);
        return (house*step+(int)(seed>>25))&7;
    }
    public static int Line(int block,int index)=>10+index*29+((block*5+index*3)&7);
    public static float Fade(float progress){
        float x=Math.Clamp(1-Math.Abs(progress-.5f)*3.2f,0,1);
        return x*x*(3-2*x);
    }
}
}
