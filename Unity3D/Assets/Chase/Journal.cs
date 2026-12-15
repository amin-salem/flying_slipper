using UnityEngine;
namespace Tehran {
public sealed partial class ChaseGame {
    Season journal;
    bool book;
    int tab,lastBonus;
    Material hat;
    readonly System.Collections.Generic.Dictionary<Material,Color> slipperPaint=new System.Collections.Generic.Dictionary<Material,Color>();
    static readonly string[] tasks={"ﻪﻧﺍﺯﻭﺭ ﻪﯾﺪﻫ","ﻪﮑﺳ ﻥﺩﺮﮐ ﻊﻤﺟ","ﺮﺘﻣ ﻪﺑ ﻥﺪﯾﻭﺩ","ﻊﻧﺎﻣ ﺯﺍ ﺭﻮﺒﻋ",
        "ﻪﻘﺑﺎﺴﻣ ﺞﻨﭘ","ﺮﺘﻣ ﺪﺼﻧﺎﭘ ﻭ ﺭﺍﺰﻫ","ﺞﻨﭘ ﺢﻄﺳ","ﻞﺼﻓ ﺖﻓﺎﺴﻣ"};
    static readonly string[] pages={"ﻪﻧﺍﺯﻭﺭ","ﺎﻫ‌ﻥﺎﺸﻧ","ﯽﯾﺎﭙﻣﺩ","ﺖﺑﺎﻗﺭ","ﻩﺭﺍﻮﻨﺸﺟ"};
    static readonly string[] eventsFa={"ﺭﺎﻬﺑ ﻦﺸﺟ","ﻥﺎﺘﺴﺑﺎﺗ","ﻥﺍﺰﯾﺭ‌ﮒﺮﺑ","ﺍﺪﻠﯾ"};
    void LoadJournal(){
        journal=JsonUtility.FromJson<Season>(PlayerPrefs.GetString("season.v1","{}"))??new Season();
        journal.pairs|=1;
        journal.Refresh(System.DateTime.UtcNow);
        foreach(var root in new[]{props[0],shots[0],emblem})
            foreach(var surface in root.GetComponentsInChildren<Renderer>(true))
            {
                // Cast creates private runtime materials. Keep each original pigment
                // for the hand prop, flying copy and courtyard emblem.
                var paint=surface.sharedMaterial;
                slipperPaint[paint]=paint.GetColor("_Tint");
            }
        PaintPair();
    }
    void PaintPair(){
        int pick=journal.selected;
        foreach(var pair in slipperPaint){
            Color original=pair.Value;
            bool sole=original.b>original.r&&original.b>original.g;
            Color tint=pick>0&&pick<dyes.Length&&sole
                ?Color.Lerp(original,dyes[pick]*original.maxColorComponent,.8f):original;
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
    int festivalDay,festivalPrize,festivalTheme;
    static readonly string[] challenges={"ﺭﻭﺩ ﮏﯾ ﺭﺩ ﻪﮑﺳ","ﺭﻭﺩ ﮏﯾ ﺭﺩ ﺮﺘﻣ","ﻖﻓﻮﻣ ﺭﻮﺒﻋ","ﯽﭘﺎﯿﭘ ﻪﮑﺳ"};
    static readonly string[] districtNames={"ﺪﻨﺑﺭﺩ","ﺭﺍﺯ‌ﻪﻟﻻ"};
    string FestivalText(){
        int n=Season.EventValue(festivalTheme,(int)run.Distance,run.Coins,run.Clears,run.LongestChain);
        int goal=Season.EventGoal(festivalTheme);
        return challenges[festivalTheme]+"   "+Digits(Mathf.Min(n,goal))+" / "+Digits(goal);
    }
    void FestivalCard(float y,float h){
        int theme=journal.season%4;
        bool paid=journal.festivalPaid==journal.day;
        float unit=h/8;
        Letter(new Rect(24,y,352,unit),eventsFa[theme],24,honey);
        Letter(new Rect(24,y+unit,352,unit),districtNames[1]+"  •  "+districtNames[0],19,cream);
        Letter(new Rect(24,y+unit*2,352,unit),Digits(journal.FestivalGoal)+"  "+challenges[theme],19,honey);
        Letter(new Rect(24,y+unit*3,352,unit),"ﯽﮑﻤﮐ ﺕﺭﺪﻗ ﻥﻭﺪﺑ   •   "+Digits(journal.festivalBest)+"  "+Labels.Best,15,cream);
        Round(new Rect(47,y+unit*4,306,7),sea,3);
        if(journal.festivalBest>0)Round(new Rect(47,y+unit*4,306*Mathf.Clamp01((float)journal.festivalBest/journal.FestivalGoal),7),honey,3);
        Letter(new Rect(20,y+unit*4.4f,360,unit),paid?"ﯽﺘﻓﺮﮔ ﺍﺭ ﺯﻭﺮﻣﺍ ﻩﺰﯾﺎﺟ":"ﻪﻧﺍﺯﻭﺭ ﻩﺰﯾﺎﺟ   •   "+Digits(25)+" ﻕﻭﺪﻨﺻ ﮏﯾ ﻭ ﻪﮑﺳ",17,honey);
        if(Tile(new Rect(64,y+unit*6,272,unit*1.25f),paid?"ﻩﺭﺎﺑﻭﺩ ﻦﯾﺮﻤﺗ":"ﺶﻟﺎﭼ ﻉﻭﺮﺷ",20,red)){
            ClosePanel();race=null;festivalMode=true;Begin();
        }
    }
    void CompleteRun(){
        journal.Refresh(System.DateTime.UtcNow);
        int level=journal.Level;
        journal.Finish((int)run.Distance,run.Coins,run.Clears);
        lastBonus=journal.Level-level;
        festivalPrize=run.Festival?journal.FestivalReward(festivalDay,
            journal.FestivalProgress((int)run.Distance,run.Coins,run.Clears,run.LongestChain)):0;
        for(int n=0;n<festivalPrize;n++)locker.Earn();
        SaveLocker();
        EndRace();
    }
    void JournalView(float top,float bottom){
        float h=Mathf.Min(492,bottom-top-76),y=top+62+(bottom-top-h-76)*.5f;
        Card(new Rect(10,y,380,h));
        for(int i=0;i<pages.Length;i++)
            if(Tile(new Rect(312-73*i,y+9,68,40),pages[i],13,tab==i?red:sea)){
                tab=i;noticeUntil=0;
            }
        y+=62;h-=70;
        if(tab==3){LeagueView(y,h);return;}
        journal.Refresh(System.DateTime.UtcNow);
        if(tab==4){FestivalCard(y,h);return;}
        Letter(new Rect(23,y,354,32),Digits(journal.Level)+" ﺢﻄﺳ   •   "+Digits(journal.xp)+" ﻪﺑﺮﺠﺗ   •   "+Digits(journal.boxes)+" ﻕﻭﺪﻨﺻ",17,honey);
        int floor=journal.Level-1;
        Round(new Rect(35,y+36,330,6),sea,3);
        Round(new Rect(35,y+36,330*Mathf.Clamp01((journal.xp-100*floor*floor)/(100f*(2*floor+1))),6),honey,3);
        if(tab==2){
            Letter(new Rect(21,y+55,358,48),"ﺎﻫ‌ﯽﯾﺎﭙﻣﺩ ﻪﻋﻮﻤﺠﻣ",23,cream);
            for(int i=0;i<5;i++){
                bool owned=(journal.pairs&(1<<i))!=0;
                Rect r=new Rect(30+i*69,y+111,63,85);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none)&&owned){journal.selected=i;PaintPair();SaveLocker();}
                Round(r,journal.selected==i?honey:sea,14);
                Round(new Rect(r.x+15,r.y+10,33,66),owned?(i==0?navy:dyes[i]):navy,16);
                Round(new Rect(r.x+12,r.y+27,39,20),owned?cream:Color.gray,6);
                if(!owned)Letter(r,"ﻞﻔﻗ",13,navy);
            }
            Letter(new Rect(20,y+195,360,34),"ﺩﺭﺍﺩ ﻩﺰﯾﺎﺟ ﻕﻭﺪﻨﺻ ﮏﯾ ﺢﻄﺳ ﺮﻫ",16,cream);
        }else{
            float row=(h-108)/4;
            for(int j=0;j<4;j++){
                int i=j+tab*4;
                float a=y+50+j*row;
                bool taken=journal.Taken(i);
                int goal=journal.Goal(i),n=Mathf.Min(goal,journal.Current(i));
                if(j%2==0)Round(new Rect(19,a,362,row-2),lagoon,12);
                if(i!=0){
                    Round(new Rect(125,a+row-10,81,4),sea,2);
                    if(n>0||taken)Round(new Rect(125,a+row-10,taken?81:81f*n/goal,4),honey,2);
                }
                Letter(new Rect(217,a,155,row),i==7?eventsFa[journal.season%4]:tasks[i],16,cream);
                Letter(new Rect(120,a,98,row),i==0?Digits(journal.streak)+" ﺯﻭﺭ":Digits(taken?goal:n)+" / "+Digits(goal),15,honey);
                if(taken)Letter(new Rect(22,a,95,row),"ﺪﺷ ﺖﻓﺎﯾﺭﺩ",15,cream);
                else if(n>=goal){
                    if(Tile(new Rect(25,a+3,88,row-11),"+"+Digits(journal.Reward(i)),16,red))Deposit(journal.Claim(i));
                }else Letter(new Rect(22,a,95,row),Digits(journal.Reward(i))+" "+Labels.Coins,14,honey);
            }
        }
        if(journal.boxes>0){
            if(Tile(new Rect(73,y+h-51,254,39),"ﻕﻭﺪﻨﺻ ﻥﺩﺮﮐ ﺯﺎﺑ",17,red)){
                int amount=journal.Open(Random.Range(0,100));PaintPair();Deposit(amount);tab=2;
            }
        }else Letter(new Rect(20,y+h-51,360,42),"ﺮﯿﮕﺑ ﺍﺭ ﻪﯾﺪﻫ ﻭ ﺖﯾﺭﻮﻣﺄﻣ ﻪﺳ ،ﻕﻭﺪﻨﺻ ﯼﺍﺮﺑ",15,cream);
    }
}
}
