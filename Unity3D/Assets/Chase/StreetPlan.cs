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

namespace Tehran {
public enum District { Alley, Bazaar, Roofs, Garden, Avenue, Darband, Lalehzar, Kashan, Yazd }
public static class Journey {
    public static District At(int section)=>((section%6+6)%6) switch{
        0=>District.Alley,1=>District.Bazaar,3=>District.Garden,4=>District.Avenue,_=>District.Roofs
    };
    public static District Route(int section,bool festival){
        int slot=section%12;
        if(slot==6||(festival&&slot==0))return District.Darband;
        if(slot==7||(festival&&slot==1))return District.Lalehzar;
        if(slot==9)return District.Kashan;
        if(slot==11)return District.Yazd;
        return At(section);
    }
    public static float LightCycle(double meters){
        // Ease the lighting at noon and midnight, including the loop boundary.
        double phase=meters/(Run.Span*6);
        float t=(float)(1-System.Math.Abs(2*(phase-System.Math.Floor(phase))-1));
        return t*t*(3-2*t);
    }
    // A passing cloudbank between the first two roof crossings. Fade before
    // entering the covered bazaar and keep the first alley dry.
    public static float RoseWind(double meters){
        float section=(float)(meters/64%12);
        return Motion.Ease(8.86f,9.19f,section)*(1-Motion.Ease(9.71f,10,section));
    }
    public static float Rain(double distance){
        float section=(float)(distance/64%12);
        return Motion.Ease(2.14f,2.77f,section)*(1-Motion.Ease(4.34f,4.96f,section));
    }
    public static float Walk(int slot,float progress){
        return 6+slot*8.6f+System.Math.Clamp(progress-6-slot*8.6f,-45,15)*(slot%2==0?-.098f:.094f);
    }
    public static float Car(int slot,float progress){
        // Each car approaches within its own stretch of road, without wrapping in view.
        return 15+slot*11.5f-12*System.Math.Clamp((progress+24)/100,0,1);
    }
}
}
