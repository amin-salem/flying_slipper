using System;
using System.Globalization;
namespace Tehran {
[Serializable]
public sealed class CourtyardPass {
    // Device-local progression only. No entitlement in this save represents a paid product.
    public int day,attempts,best,episodes,season,stars,free,plus,threads,owned,equipped=-1;
    public int rewardedDay,shortRuns;
    public int bonusDay,completed,album,weekly,week,weeklyBest;
    public bool preview;
    public static readonly int[] Goals={60,16,5,10,250};
    public static int StoryValue(int episode,int meters,int coins,int clears,int chain)=>
        episode switch {1=>coins,2=>clears,3=>chain,_=>meters};
    public int Seed=>unchecked(day*7919+149)&int.MaxValue;
    public void Refresh(int today,int quarter){
        if(today>day){day=today;attempts=best=shortRuns=0;}
        if((day+2)/7>week){week=(day+2)/7;weekly=weeklyBest=0;}
        if(quarter>season){season=quarter;stars=free=plus=0;preview=false;}
        if(equipped<0||equipped>=5||(owned&(1<<equipped))==0)equipped=-1;
    }
    public bool TakeAttempt(){
        if(attempts>=3)return false;
        attempts++;return true;
    }
    public bool Record(int started,int meters){
        if(started!=day||meters<=best)return false;
        best=meters;weeklyBest=Math.Max(meters,weeklyBest);
        int bit=1<<((day+2)%7);
        if(meters>=100&&(weekly&bit)==0){
            weekly|=bit;threads+=3;
            if(Count(weekly)==3)threads+=10;
        }
        return true;
    }
    public static int Count(int mask){
        int n=0;
        for(int i=0;i<7;i++)n+=(mask>>i)&1;
        return n;
    }
    public static string Invite(int date,int meters){
        if(date<1||meters<1||meters>999999)return "";
        // A typo check, not an authenticated score. Never grant currency for beating a code.
        return string.Format(CultureInfo.InvariantCulture,"FS-{0}-{1}-{2:D2}",date,meters,(date*17L+meters*31L)%97);
    }
    public int ReadInvite(string input){
        string code=(input??"").Trim().ToUpperInvariant();
        string[] fields=code.Split('-');
        if(fields.Length!=4||!int.TryParse(fields[2],NumberStyles.None,CultureInfo.InvariantCulture,out int meters))return 0;
        return code==Invite(day,meters)?meters:0;
    }
    public bool Available(int i)=>i>=0&&i<5&&(i==0||(episodes&(1<<(i-1)))!=0);
    public bool Finish(int runner,int meters,int episode,int value){
        if(meters>=30){
            completed++;
            // Encourage improving distance after five short runs. Story, album
            // and existing unlocks are independent of this daily allowance.
            stars=Math.Min(100,stars+Math.Min(10,1+meters/50));
            if(meters>=60||shortRuns<5){
                if(meters<60)shortRuns++;
                int bonus=day>rewardedDay?2:0;
                rewardedDay=Math.Max(day,rewardedDay);
                threads+=bonus+(meters>=300?3:meters>=120?2:1);
            }
            if(runner>=0&&runner<5&&(album&(1<<runner))==0){
                album|=1<<runner;threads+=5;
            }
        }
        if(!Available(episode)||value<Goals[episode]||(episodes&(1<<episode))!=0)return false;
        episodes|=1<<episode;threads+=10;return true;
    }
    public static int Cost(int i)=>i==0?8:i==1?13:10+5*i;
    public bool Select(int i){
        if(i<0||i>=5)return false;
        int bit=1<<i;
        if((owned&bit)==0){
            if(threads<Cost(i))return false;
            threads-=Cost(i);owned|=bit;
        }
        equipped=equipped==i?-1:i;return true;
    }
    public bool Claim(int tier,bool premium){
        if(tier<0||tier>=5||stars<(tier+1)*20||(premium&&!preview))return false;
        int bit=1<<tier;
        if(((premium?plus:free)&bit)!=0)return false;
        if(premium)plus|=bit;else free|=bit;
        threads+=premium?8:4;return true;
    }
    public bool Reward(int startDay,float seconds){
        if(day<=0||startDay!=day||day==bonusDay||!(seconds>=5))return false;
        bonusDay=day;threads+=3;return true;
    }
}
}
