using UnityEngine;
namespace Tehran {
public sealed partial class ChaseGame {
    Season journal;
    static readonly string[] trialTitles={"ﻪﮑﺳ ﯼﺭﻭﺁ‌ﻊﻤﺟ","ﺮﺘﻣ ﻪﺑ ﺖﻓﺎﺴﻣ","ﻊﻧﺎﻣ ﺯﺍ ﺭﻮﺒﻋ","ﻪﮑﺳ ﻩﺮﯿﺠﻧﺯ","ﻢﻟﺎﺳ ﺮﺒﻧﺎﯿﻣ"};
    bool book;
    int tab,lastBonus;
    Material hat;
    readonly System.Collections.Generic.Dictionary<Material,Color> slipperPaint=new System.Collections.Generic.Dictionary<Material,Color>();
    static readonly string[] tasks={"ﻪﻧﺍﺯﻭﺭ ﻪﯾﺪﻫ","ﻪﮑﺳ ﻥﺩﺮﮐ ﻊﻤﺟ","ﺮﺘﻣ ﻪﺑ ﻥﺪﯾﻭﺩ","ﻊﻧﺎﻣ ﺯﺍ ﺭﻮﺒﻋ",
        "ﻪﻘﺑﺎﺴﻣ ﺞﻨﭘ","ﺮﺘﻣ ﺪﺼﻧﺎﭘ ﻭ ﺭﺍﺰﻫ","ﺞﻨﭘ ﺢﻄﺳ","ﻞﺼﻓ ﺖﻓﺎﺴﻣ"};
    static readonly string[] pages={"ﻪﻧﺍﺯﻭﺭ","ﺎﻫ‌ﻥﺎﺸﻧ","ﯽﯾﺎﭙﻣﺩ","ﺖﺑﺎﻗﺭ","ﻩﺭﺍﻮﻨﺸﺟ"};
    static readonly string[] eventsFa={"ﺭﺎﻬﺑ ﻦﺸﺟ","ﻥﺎﺘﺴﺑﺎﺗ","ﻥﺍﺰﯾﺭ‌ﮒﺮﺑ","ﺍﺪﻠﯾ"};
    void LoadJournal(){
        foreach(string key in new[]{"season.v1","season.backup"}){
            if(!PlayerPrefs.HasKey(key))continue;
            try{journal=JsonUtility.FromJson<Season>(PlayerPrefs.GetString(key));}
            catch(System.ArgumentException){Debug.LogWarning("Invalid season data in "+key);}
            if(journal!=null)break;
        }
        journal??=new Season();
        journal.Restore();journal.pairs|=1;
        journal.Refresh(System.DateTime.UtcNow);
        foreach(var root in new[]{props[0],shots[0],emblem})
            foreach(var surface in root.GetComponentsInChildren<Renderer>(true))
            {
                // Cast creates private runtime materials. Keep each original pigment
                // for the hand prop, flying copy and courtyard emblem.
                var paint=surface.sharedMaterial;
                slipperPaint[paint]=paint.GetColor("_Tint");
            }
        RestoreLook();PaintPair();
    }
    void PaintPair(){
        int pick=journal.selected;
        foreach(var pair in slipperPaint){
            Color original=pair.Value;
            bool sole=original.b>original.r&&original.b>original.g;
            Color tint=pick>0&&pick<dyes.Length&&sole
                ?Color.Lerp(original,dyes[pick]*original.maxColorComponent,.8f):original;
            if(sole&&journal.Wearing(locker.Runner))tint=honey*original.maxColorComponent;
            tint.a=original.a;
            pair.Key.SetColor("_Tint",tint);
        }
    }
    void Deposit(int amount){
        for(int i=0;i<amount;i++)locker.Earn();
        SaveLocker();
        if(amount>0){sounds.PlayOneShot(bank["Chime"],.4f);notice="+"+Digits(amount)+" "+Labels.Coins;noticeUntil=Time.unscaledTime+1;Award(notice);}
    }
    bool festivalMode;
    int festivalDay,festivalPrize,festivalTheme,festivalGoal,holiday;
    static readonly string[] celebrations={"","ﺯﻭﺭﻮﻧ","ﺍﺪﻠﯾ ﺐﺷ","ﻥﺎﻀﻣﺭ ﻩﺎﻣ"};
    static readonly string[] challenges={"ﺭﻭﺩ ﮏﯾ ﺭﺩ ﻪﮑﺳ","ﺭﻭﺩ ﮏﯾ ﺭﺩ ﺮﺘﻣ","ﻖﻓﻮﻣ ﺭﻮﺒﻋ","ﯽﭘﺎﯿﭘ ﻪﮑﺳ"};
    static readonly string[] districtNames={"ﺪﻨﺑﺭﺩ","ﺭﺍﺯ‌ﻪﻟﻻ"};
    string FestivalText(){
        int n=Season.EventValue(festivalTheme,(int)run.Distance,run.Coins,run.Clears,run.LongestChain);
        int goal=festivalGoal;
        return challenges[festivalTheme]+"   "+Digits(Mathf.Min(n,goal))+" / "+Digits(goal);
    }
    void FestivalCard(float y,float h){
        int theme=journal.Theme;
        bool paid=journal.festivalPaid==journal.day;
        float unit=h/8;
        PaperText(new Rect(24,y,352,unit),journal.Holiday==0?eventsFa[theme]:celebrations[journal.Holiday],24,honey);
        PaperText(new Rect(24,y+unit,352,unit),Digits(Mathf.Min(3,journal.festivalWins))+" / ۳   •   ﻕﻭﺪﻨﺻ ﻭﺩ ،ﯽﮕﺘﻔﻫ ﺩﺮﺑ ﻪﺳ",19,cream);
        PaperText(new Rect(24,y+unit*2,352,unit),Digits(journal.FestivalGoal)+"  "+challenges[theme],19,honey);
        PaperText(new Rect(24,y+unit*3,352,unit),"ﯽﮑﻤﮐ ﺕﺭﺪﻗ ﻥﻭﺪﺑ   •   "+Digits(journal.festivalBest)+"  "+Labels.Best,15,cream);
        Round(new Rect(47,y+unit*4,306,7),sea,3);
        if(journal.festivalBest>0)Round(new Rect(47,y+unit*4,306*Mathf.Clamp01((float)journal.festivalBest/journal.FestivalGoal),7),honey,3);
        PaperText(new Rect(20,y+unit*4.4f,360,unit),paid?"ﯽﺘﻓﺮﮔ ﺍﺭ ﺯﻭﺮﻣﺍ ﻩﺰﯾﺎﺟ":"ﻪﻧﺍﺯﻭﺭ ﻩﺰﯾﺎﺟ   •   "+Digits(journal.Prize)+" ﻕﻭﺪﻨﺻ ﮏﯾ ﻭ ﻪﮑﺳ",17,honey);
        for(int i=1;i<=3;i++){
            float x=82+(i-1)*118;
            bool earned=(journal.keepsakes&(1<<(i-1)))!=0;
            if(earned)EmblemAt(flowerStamp,x-40,y+unit*5.88f,19);
            PaperText(new Rect(x-37,y+unit*5.45f,89,unit*.85f),celebrations[i],13,earned?honey:cream);
        }
        if(Tile(new Rect(64,y+unit*6.48f,272,unit*1.16f),paid?"ﻩﺭﺎﺑﻭﺩ ﻦﯾﺮﻤﺗ":"ﺶﻟﺎﭼ ﻉﻭﺮﺷ",20,red)){
            ClosePanel();race=null;festivalMode=true;Begin();
        }
    }
    void CompleteRun(){
        journal.Refresh(System.DateTime.UtcNow);
        int level=journal.Level;
        journal.Finish((int)run.Distance,run.Coins,run.Clears);
        lastBonus=journal.Level-level;
        newBoxes=journal.Train(locker.Runner,run);
        int beforeTravel=journal.boxes;
        journal.Travel(run);
        newBoxes+=journal.boxes-beforeTravel;
        festivalPrize=run.Festival?journal.FestivalReward(festivalDay,
            journal.FestivalProgress((int)run.Distance,run.Coins,run.Clears,run.LongestChain)):0;
        for(int n=0;n<festivalPrize;n++)locker.Earn();
        SaveLocker();
        EndRace();
    }
    int newBoxes,profileRunner;
    bool profilePage;
    static readonly string[] stampNames={"ﻪﭼﻮﮐ","ﺭﺍﺯﺎﺑ","ﻡﺎﺑ","ﻍﺎﺑ","ﻥﺎﺑﺎﯿﺧ","ﺪﻨﺑﺭﺩ","ﺭﺍﺯ ﻪﻟﻻ","ﻥﺎﺷﺎﮐ","ﺩﺰﯾ"};
    static readonly string[] medalNames={"ﻩﺮﯿﺠﻧﺯ ۲۴","ﺭﺍﻮﯾﺩ ﯼﻭﺭ","ﺐﯾﺮﻓ ﻭﺩ","ﻪﻠﺤﻣ ﺖﻔﻫ"};
    void ProfileCard(float y,float height){
        float u=height/10;
        for(int i=0;i<Locker.Runners;i++)
            if(Tile(new Rect(25+i*71,y,66,u*.9f),runnerNames[i],15,profileRunner==i?red:sea))profileRunner=i;
        int tier=journal.Tier(profileRunner),xp=journal.mastery[profileRunner];
        PaperText(new Rect(26,y+u,348,u),Digits(xp)+" / "+Digits(900)+"   •   "+Digits(tier)+" ﺕﺭﺎﻬﻣ",18,honey);
        Round(new Rect(43,y+u*2,314,6),sea,3);
        if(xp>0)Round(new Rect(43,y+u*2,314*xp/900f,6),honey,3);
        string[] labels={"ﯽﻧﻻﻮﻃ ﻩﺮﯿﺠﻧﺯ","ﯼﻮﻗ ﯼﺎﺑﺮﻨﻫﺁ","ﺮﺗﺩﻭﺯ ﺵﺮﭘ"};
        int[] limits={120,400,900};
        for(int j=0;j<3;j++)
            PaperText(new Rect(24+j*118,y+u*2.35f,115,u),labels[j]+" "+Digits(limits[j]),13,tier>j?honey:cream);
        PaperText(new Rect(20,y+u*3.5f,360,u),"ﺮﯿﮕﺑ ﺍﺭ ﻪﻠﺤﻣ ﺮﻫ ﮒﺭﺰﺑ ﻪﮑﺳ",17,cream);
        for(int i=0;i<stampNames.Length;i++){
            float x=44+39*i;
            bool found=(journal.stamps&(1<<i))!=0;
            Round(new Rect(x-18,y+u*4.6f,36,36),found?honey:sea,18);
            if(found)EmblemAt(flowerStamp,x,y+u*4.6f+18,28);
            PaperText(new Rect(x-25,y+u*4.6f+37,50,24),stampNames[i],11,cream);
        }
        for(int j=0;j<4;j++){
            Rect r=new Rect(32+j%2*171,y+u*(6.55f+j/2),165,u*.92f);
            Round(r,(journal.medals&(1<<j))!=0?honey:paperRow,10);
            PaperText(r,medalNames[j],15,cream);
        }
        if(Tile(new Rect(70,y+u*8.92f,260,u),"ﺎﻫ ﻥﺎﺸﻧ ﻪﺑ ﺖﺸﮔﺯﺎﺑ",16,sea))profilePage=false;
    }
    void JournalView(float top,float bottom){
        float y=top+66,h=Mathf.Min(tab==0||tab==4?666:573,bottom-y-14);
        if(tab==2)h=Mathf.Min(335,h);
        Card(new Rect(16,y,368,h));
        if(tab==3){LeagueView(y+18,h-33);return;}
        journal.Refresh(System.DateTime.UtcNow);
        if(tab==0||tab==4){
            Round(new Rect(34,y+19,332,54),paperRow,14);
            if(Segment(new Rect(202,y+22,160,45),pages[0],tab==0))tab=0;
            if(Segment(new Rect(38,y+22,160,45),pages[4],tab==4))tab=4;
            if(tab==4){FestivalCard(y+83,h-100);return;}
            float banner=Mathf.Min(108,h*.16f);
            Ribbon(new Rect(34,y+81,332,banner),7,"ﻁﺎﯿﺣ ﺭﺩ ﺯﻭﺮﻣﺍ","ﻕﻭﺪﻨﺻ ﮏﯾ ،ﻪﯾﺪﻫ ﻭ ﺖﯾﺭﻮﻣﺄﻣ ﻪﺳ");
            float a=y+banner+92,row=(h-banner-192)/4;
            for(int i=0;i<4;i++){
                float mid=a+row*.5f;
                bool taken=journal.Taken(i);
                int goal=journal.Goal(i),n=Mathf.Min(goal,journal.Current(i));
                if(i==0)Symbol(3,335,mid,53);else Prize(i==1?0:i==2?3:2,335,mid,51);
                Right(new Rect(122,mid-30,173,29),tasks[i],17,navy);
                Right(new Rect(122,mid-1,173,28),i==0?Labels.Coins+" "+Digits(journal.Reward(i)):
                    Digits(n)+" / "+Digits(goal),14,sea);
                if(i>0)Meter(new Rect(37,a+row-10,258,8),(float)n/goal);
                var action=new Rect(34,mid-24,80,43);
                if(taken)Letter(action,"ﺪﺷ ﺖﻓﺎﯾﺭﺩ",15,sea);
                else if(n>=goal){
                    if(Tile(action,"ﺖﻓﺎﯾﺭﺩ",16,sea))Deposit(journal.Claim(i));
                }else Letter(action,Labels.Coins+" "+Digits(journal.Reward(i)),14,sea);
                a+=row;
                Round(new Rect(34,a-1,332,1),paperRow,0);
            }
            if(journal.boxes>0){
                if(Tile(new Rect(50,y+h-68,300,45),"ﻕﻭﺪﻨﺻ ﻥﺩﺮﮐ ﺯﺎﺑ",18,red)){
                    int amount=journal.Open(Random.Range(0,100));PaintPair();Deposit(amount);tab=2;
                }
            }else if(GUI.Button(new Rect(55,y+h-69,290,51),GUIContent.none,GUIStyle.none))ClosePanel();
            else Letter(new Rect(55,y+h-69,290,51),"ﻁﺎﯿﺣ ﻪﺑ ﺖﺸﮔﺯﺎﺑ",17,sea);
            return;
        }
        y+=16;h-=31;
        if(tab==1&&profilePage){ProfileCard(y,h);return;}
        PaperText(new Rect(23,y,354,32),Digits(journal.Level)+" ﺢﻄﺳ   •   "+Digits(journal.xp)+" ﻪﺑﺮﺠﺗ   •   "+Digits(journal.boxes)+" ﻕﻭﺪﻨﺻ",17,honey);
        int floor=journal.Level-1;
        Round(new Rect(35,y+36,330,6),sea,3);
        Round(new Rect(35,y+36,330*Mathf.Clamp01((journal.xp-100*floor*floor)/(100f*(2*floor+1))),6),honey,3);
        if(tab==2){
            PaperText(new Rect(21,y+55,358,48),"ﺎﻫ‌ﯽﯾﺎﭙﻣﺩ ﻪﻋﻮﻤﺠﻣ",23,cream);
            for(int i=0;i<5;i++){
                bool owned=(journal.pairs&(1<<i))!=0;
                Rect r=new Rect(30+i*69,y+111,63,85);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none)&&owned){journal.selected=i;PaintPair();SaveLocker();}
                Round(r,journal.selected==i?honey:paperRow,14);
                var oldColor=GUI.color;
                GUI.color=owned?(i==0?Color.white:Color.Lerp(Color.white,dyes[i],.67f)):new Color(.44f,.45f,.48f,.5f);
                Prize(4,r.center.x,r.center.y-6,58);GUI.color=oldColor;
                PaperText(new Rect(r.x,r.y+58,63,24),owned?styles[i]:"ﻞﻔﻗ",12,navy);
            }
            int hero=locker.Runner;
            PaperText(new Rect(20,y+198,360,30),Digits(journal.trials[hero])+" / "+Digits(Season.GoalFor(hero))+"   •   "+trialTitles[hero],16,honey);
            if(journal.Rare(hero)){
                if(Tile(new Rect(40,y+231,320,38),journal.Wearing(hero)?"ﯽﻟﻮﻤﻌﻣ ﺱﺎﺒﻟ ﻪﺑ ﺖﺸﮔﺯﺎﺑ":"ﯽﯾﻼﻃ ﯽﯾﺎﭙﻣﺩ ﻭ ﻩﺭﺎﺘﺳ ﺱﺎﺒﻟ",15,sea)){
                    journal.wear^=1<<hero;RestoreLook();PaintPair();SaveLocker();
                }
            }else PaperText(new Rect(20,y+231,360,30),"ﯽﯾﻼﻃ ﯽﯾﺎﭙﻣﺩ ﻭ ﻩﺭﺎﺘﺳ ﺱﺎﺒﻟ :ﺖﯾﺭﻮﻣﺄﻣ ﻩﺰﯾﺎﺟ",15,cream);
        }else{
            float row=(h-108)/4;
            for(int j=0;j<4;j++){
                int i=j+tab*4;
                float a=y+50+j*row;
                bool taken=journal.Taken(i);
                int goal=journal.Goal(i),n=Mathf.Min(goal,journal.Current(i));
                if(j%2==0)Round(new Rect(19,a,362,row-2),paperRow,12);
                if(i!=0){
                    Round(new Rect(125,a+row-10,81,4),sea,2);
                    if(n>0||taken)Round(new Rect(125,a+row-10,taken?81:81f*n/goal,4),honey,2);
                }
                PaperText(new Rect(217,a,155,row),i==7?eventsFa[journal.season%4]:tasks[i],16,cream);
                PaperText(new Rect(120,a,98,row),i==0?Digits(journal.streak)+" ﺯﻭﺭ":Digits(taken?goal:n)+" / "+Digits(goal),15,honey);
                if(taken)PaperText(new Rect(22,a,95,row),"ﺪﺷ ﺖﻓﺎﯾﺭﺩ",15,cream);
                else if(n>=goal){
                    if(Tile(new Rect(25,a+3,88,row-11),"+"+Digits(journal.Reward(i)),16,red))Deposit(journal.Claim(i));
                }else PaperText(new Rect(22,a,95,row),Digits(journal.Reward(i))+" "+Labels.Coins,14,honey);
            }
        }
        if(tab==1){
            if(Tile(new Rect(49,y+h-51,302,40),"ﺎﻫ ﻪﻠﺤﻣ ﻪﻋﻮﻤﺠﻣ ﻭ ﺕﺭﺎﻬﻣ",17,red)){
                profileRunner=locker.Runner;profilePage=true;
            }
        }
    }
}
}
