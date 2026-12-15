using System;
namespace Tehran {
public sealed class Locker {
    public int Balance {get;private set;}
    public int Owned {get;private set;}
    public int Runner {get;private set;}
    public int Shirt {get;private set;}
    public const int Shirts=7,Runners=5;
    public Locker(int balance=0,int owned=1,int runner=0,int shirt=0){
        Balance=Math.Max(0,balance);
        Owned=(owned&((1<<Shirts)-1))|1;
        Runner=runner>=0&&runner<Runners?runner:0;
        Shirt=Has(shirt)?shirt:0;
    }
    public bool Has(int i)=>i>=0&&i<Shirts&&(Owned&(1<<i))!=0;
    public void Earn(){if(Balance<int.MaxValue)Balance++;}
    public int Price(int i)=>Has(i)?0:30*i;
    public bool Equip(int runner,int shirt){
        if(runner<0||runner>=Runners||shirt<0||shirt>=Shirts||Balance<Price(shirt))return false;
        Balance-=Price(shirt);
        Owned|=1<<shirt;Runner=runner;Shirt=shirt;
        return true;
    }
    public static int Cost(int n)=>n<3?45:n<8?90:0;
    public bool Upgrade(int[] progress,int i){
        if(i<0||i>=progress.Length)return false;
        int cost=Cost(progress[i]);
        if(cost==0||Balance<cost)return false;
        Balance-=cost;
        progress[i]=progress[i]<3?3:8;
        return true;
    }
    public static float Reveal(float seconds){
        float t=Math.Clamp(seconds/.28f,0,1);
        return 1-(1-t)*(1-t)*(1-t);
    }
}
}
