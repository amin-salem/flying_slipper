using System;

namespace Tehran {
// Pure course rules shared by simulation, rendering and route checks.
public readonly struct Course {
    public readonly int Entry, Middle, Exit;
    public readonly bool JumpAgain, Laundry, Roof;
    readonly uint bits;
    public static bool Elevated(int section)=>section>=0&&section%3==2;
    public Course(int seed,int section){
        uint h=unchecked((uint)seed+0x9e3779b9u*(uint)(section+1));
        unchecked{
            h=(h^(h>>16))*0x7feb352du;
            h=(h^(h>>15))*0x846ca68bu;
            bits=h^(h>>16);
        }
        Roof=Elevated(section);
        Entry=section==0||(bits&1)==0?1:-1;
        // Introduce one-lane changes before mixing in full street crossings.
        Middle=section==0?-Entry:section<4||(bits&2)!=0?0:-Entry;
        Exit=section==0?1:(int)((bits>>2)%3)-1;
        JumpAgain=section>0&&((bits&16)!=0||(section>=9&&(bits&128)!=0));
        Laundry=section>0&&(bits&32)!=0;
    }
    public Kind Hazard(int slot){
        if(Roof)return slot==(int)((bits>>10)%6)||((bits>>(6+slot))&1)==0?Kind.Barrier:Kind.Pot;
        // Sample without replacement from a packed six-entry bag. No runtime allocations.
        uint bag=0x543210,rank=(bits>>8)%720;
        for(int left=6;left>0;left--){
            int index=(int)(rank%(uint)left);
            if(6-left==slot)return (Kind)((int)Kind.Paykan+((bag>>(index*4))&15));
            uint mask=(1u<<(index*4))-1;
            bag=(bag&mask)|((bag>>4)&~mask);
            rank/=(uint)left;
        }
        throw new ArgumentOutOfRangeException(nameof(slot));
    }
    public static float Floor(double distance){
        if(!Elevated((int)Math.Floor(distance/Run.Span)))return 0;
        float z=(float)(distance%Run.Span);
        return 2.45f*Math.Clamp(Math.Min((z-3)/7,(54-z)/8),0,1);
    }
    public static bool LaneHazard(Kind k)=>k==Kind.Pot||(k>=Kind.Paykan&&k<=Kind.Drums);
    public static bool Overhead(Kind k)=>k==Kind.Rug||k==Kind.Laundry||k==Kind.Truck;
    public static float Depth(Kind k)=>k switch{
        Kind.Truck=>1.08f,Kind.Paykan=>1.51f,Kind.Pride=>1.34f,Kind.Cart=>.78f,
        Kind.Bike or Kind.Motorcycle=>.83f,Kind.Vendor=>.35f,
        Kind.Crate=>.38f,Kind.Drums=>.31f,Kind.Barrier=>.19f,Kind.Pot=>.10f,_=>0
    };
    public static float Relative(Kind k,float dz){
        float approach=k==Kind.Motorcycle?.42f:k==Kind.Bike?.24f:0;
        return dz+Math.Clamp(dz,-8,12)*approach;
    }
    public static float HalfWidth(Kind k)=>k switch{
        Kind.Crate=>.55f,Kind.Drums=>.53f,Kind.Pot=>.41f,Kind.Vendor=>.46f,Kind.Bike=>.43f,Kind.Motorcycle=>.51f,
        Kind.Paykan=>.64f,Kind.Pride=>.61f,Kind.Cart=>.58f,_=>.60f
    };
    // Clip the player's swept segment to the obstacle's depth and lateral slab.
    public static bool Sweep(Kind k,float x0,float x1,float y0,float y1,float enter,float exit){
        float width=HalfWidth(k),delta=x1-x0;
        if(Math.Abs(delta)<.000001f){
            if(Math.Abs(x0)>=width)return false;
        }else{
            float left=(-width-x0)/delta,right=(width-x0)/delta;
            enter=Math.Max(enter,Math.Min(left,right));
            exit=Math.Min(exit,Math.Max(left,right));
        }
        if(exit<=enter)return false;
        return Impact(k,0,y0+(y1-y0)*(y1<y0?exit:enter));
    }
    public static bool TruckHit(float x0,float x1,float y0,float y1,float slide0,float slide1,float a,float b){
        float xa=x0+(x1-x0)*a,xb=x0+(x1-x0)*b;
        float lo=Math.Min(xa,xb),hi=Math.Max(xa,xb);
        if(lo>=.91f||hi<=-.91f||a>=b)return false;
        // The two wheel tracks are solid even during a slide.
        if(lo<-.39f||hi>.39f)return true;
        return slide0+(slide1-slide0)*b<=0||y0+(y1-y0)*(y1>y0?b:a)>.18f;
    }
    public static bool Impact(Kind k,float dx,float height){
        float clearance=k switch{Kind.Crate=>.87f,Kind.Drums=>1.01f,Kind.Pot=>.82f,Kind.Barrier=>.93f,Kind.Cart=>1.23f,_=>2f};
        return dx<HalfWidth(k)&&height<clearance;
    }
}
}
