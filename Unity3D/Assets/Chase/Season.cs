using System;
using System.Collections.Generic;
namespace Tehran {
[Serializable]
public class Season {
    public int day,streak,daily,coins,meters,clears,total,plays,xp,awards,boxes,pairs=1,selected,season,eventMeters;
    public int[] mastery=new int[Locker.Runners];
    public int stamps,medals;
    public int week,weekBest,weekFlags,wear,festivalWins,travelFlags;
    public void Travel(Run r){
        if(!r.Expanded)return;
        // A stamp at the end of each new route once per week.
        int next=travelFlags|((r.Stamps>>7)&3);
        if(next==3&&travelFlags!=3)boxes++;
        travelFlags=next;
    }
    public int[] trials=new int[Locker.Runners];
    public static int GoalFor(int runner)=>runner switch{0=>80,1=>450,2=>20,3=>15,_=>3};
    public bool Rare(int runner)=>trials[runner]>=GoalFor(runner);
    public bool Wearing(int runner)=>Rare(runner)&&(wear&(1<<runner))!=0;
    public int Cup(int distance){
        weekBest=Math.Max(weekBest,distance);
        int count=0;
        for(int i=0;i<3;i++){
            int flag=1<<i;
            if(distance<(i==0?100:i==1?250:500)||(weekFlags&flag)!=0)continue;
            weekFlags|=flag;count++;
        }
        boxes+=count;
        return count;
    }
    public void Restore(){
        if(trials==null||trials.Length!=Locker.Runners)Array.Resize(ref trials,Locker.Runners);
        if(mastery==null||mastery.Length!=Locker.Runners)Array.Resize(ref mastery,Locker.Runners);
        for(int i=0;i<mastery.Length;i++)mastery[i]=Math.Clamp(mastery[i],0,900);
        stamps&=511;medals&=15;
    }
    public int Tier(int runner)=>mastery[runner]>=900?3:mastery[runner]>=400?2:mastery[runner]>=120?1:0;
    public int Train(int runner,Run r){
        Restore();
        bool owned=Rare(runner);
        if(r.Expanded){
            int earnedNow=runner switch{0=>r.Coins,1=>(int)r.Distance,2=>r.Clears,3=>r.LongestChain,_=>r.Shortcuts};
            trials[runner]=Math.Min(GoalFor(runner),runner==3?Math.Max(earnedNow,trials[runner]):trials[runner]+earnedNow);
        }
        int old=Tier(runner),before=medals;
        mastery[runner]=Math.Min(900,mastery[runner]+(int)(r.Distance/4)+r.Coins+r.Clears*3);
        stamps|=r.Stamps;
        if(r.LongestChain>=24)medals|=1;
        if(r.WallClears>0)medals|=2;
        if(r.Feints>=2)medals|=4;
        if((stamps&127)==127)medals|=8;
        int earned=Tier(runner)-old+(!owned&&Rare(runner)?1:0);
        for(int i=0;i<4;i++)if(((medals^before)&(1<<i))!=0)earned++;
        boxes+=earned;
        return earned;
    }
    public int festivalPaid,festivalBest,keepsakes;
    [NonSerialized] int cachedDay=-1,holiday;
    // Game windows use Tehran civil dates. HijriCalendar is tabular, not a local sighting.
    public static int Celebration(DateTime local){
        if(local.Year<1900||local.Year>2200)return 0;
        var solar=new System.Globalization.PersianCalendar();
        int month=solar.GetMonth(local),date=solar.GetDayOfMonth(local);
        if(month==1&&date<=13)return 1;
        if(month==9&&date>=24)return 2;
        return new System.Globalization.HijriCalendar{HijriAdjustment=0}.GetMonth(local)==9?3:0;
    }
    public int Holiday{
        get{
            if(cachedDay!=day){
                cachedDay=day;
                holiday=day>0&&day<3652059?Celebration(new DateTime((long)day*TimeSpan.TicksPerDay)):0;
            }
            return holiday;
        }
    }
    public int Theme=>Holiday switch{1=>0,2=>3,3=>2,_=>season%4};
    public int Prize=>Holiday==0?25:40;
    public int FestivalGoal=>Holiday switch{1=>50,2=>36,3=>9,_=>EventGoal(Theme)};
    public static int EventGoal(int theme)=>theme switch{0=>35,1=>140,2=>6,_=>45};
    public int FestivalProgress(int distance,int gold,int passes,int combo)=>EventValue(Theme,distance,gold,passes,combo);
    public static int EventValue(int theme,int distance,int gold,int passes,int combo)=>theme switch{
        0=>gold,1=>distance,2=>passes,_=>combo};
    public int FestivalReward(int started,int value){
        if(started!=day||day<=0)return 0;
        festivalBest=Math.Max(festivalBest,value);
        if(festivalPaid==day||value<FestivalGoal)return 0;
        festivalPaid=day;boxes++;
        if(++festivalWins==3)boxes+=2;
        if(Holiday>0)keepsakes|=1<<(Holiday-1);
        return Prize;
    }
    public int Level=>1+(int)Math.Sqrt(xp/100.0);
    public static int Day(DateTime utc)=>(int)(utc.AddMinutes(210).Ticks/TimeSpan.TicksPerDay);
    public void Refresh(DateTime utc){
        int today=Day(utc);
        int currentWeek=(today+2)/7;
        if(currentWeek>week){week=currentWeek;weekBest=weekFlags=festivalWins=travelFlags=0;}
        if(today<=day)return;
        if(today>day+1||(daily&1)==0)streak=0;
        day=today;festivalBest=0;daily=coins=meters=clears=0;
        var date=utc.AddMinutes(210).AddDays(-79);
        int quarter=date.Year*4+(date.Month-1)/3;
        if(quarter!=season){season=quarter;eventMeters=0;}
    }
    public int Current(int i)=>i switch{1=>coins,2=>meters,3=>clears,4=>plays,5=>total,6=>Level,7=>eventMeters,_=>1};
    public int Goal(int i)=>i switch{1=>20+day%3*5,2=>120+day%4*30,3=>4+day%3,4=>5,5=>1500,6=>5,7=>2500,_=>1};
    public bool Taken(int i)=>i<4?(daily&(1<<i))!=0:i==7?eventMeters<0:(awards&(1<<i))!=0;
    public int Reward(int i)=>i==0?5+streak%7*2:i<4?5+i*3:20;
    public int Claim(int i){
        if(i<0||i>7||Taken(i)||Current(i)<Goal(i))return 0;
        int value=Reward(i);
        if(i==0&&++streak%7==0)boxes++;
        if(i<4)daily|=1<<i;
        else if(i==7)eventMeters=-1;
        else awards|=1<<i;
        if((i<=3&&daily==15)||i>=4)boxes++;
        return value;
    }
    public void Finish(int distance,int gold,int passes){
        int before=Level;
        plays++;total+=distance;meters+=distance;coins+=gold;clears+=passes;
        if(eventMeters>=0)eventMeters+=distance;
        xp+=distance/3+gold+passes*4;
        boxes+=Level-before;
    }
    public int Open(int roll){
        if(boxes<=0||roll<0||roll>=100)return 0;
        boxes--;
        for(int j=0;j<4;j++){
            int index=1+(roll+j)%4;
            if((pairs&(1<<index))!=0)continue;
            pairs|=1<<index;selected=index;return 5;
        }
        return 10+roll%16;
    }
}
public sealed class RaceTrack {
    public readonly List<int> Samples=new List<int>();
    public double Elapsed;
    public const int Limit=12000;
    public void Tick(Run r,double dt){
        Elapsed+=dt;
        if(Samples.Count>=Limit||Elapsed+1e-8<(Samples.Count+1)*.2)return;
        int pose=(int)Math.Round((r.X+Run.Width)*10)*10+(r.Slide>0?9:(int)Math.Round(r.Y*5));
        Samples.Add((int)(r.Distance*10)*1000+pose);
    }
    public static float Margin(int[] trace,double seconds,double distance){
        if(trace==null||trace.Length==0)return 0;
        double frame=Math.Clamp(seconds*5,0,trace.Length);
        int n=(int)frame;
        int a=n==0?0:trace[n-1]/1000,b=n==trace.Length?a:trace[n]/1000;
        return (float)(distance-(a+(b-a)*(frame-n))*.1);
    }
    public static float X(int sample)=>(sample%1000/10-13)*.1f;
    public static float Y(int sample)=>sample%10==9?0:sample%10*.2f;
}
}
