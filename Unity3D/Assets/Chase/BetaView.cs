using UnityEngine;
namespace Tehran {
public sealed partial class ChaseGame {
    const string StatsKey="beta.local.v1";
    BetaStats stats;
    void LoadStats(){
        if(!Application.isPlaying)return;
        if(PlayerPrefs.HasKey(StatsKey)){
            try{stats=JsonUtility.FromJson<BetaStats>(PlayerPrefs.GetString(StatsKey));}
            catch(System.ArgumentException){PlayerPrefs.DeleteKey(StatsKey);}
        }
        Application.lowMemory+=LowMemory;Application.logMessageReceived+=CountErrors;
    }
    void CountErrors(string ignored,string trace,LogType kind){
        if(stats!=null&&(kind==LogType.Exception||kind==LogType.Error||kind==LogType.Assert))stats.errors++;
    }
    void SaveStats(){
        if(stats==null)return;
        PlayerPrefs.SetString(StatsKey,JsonUtility.ToJson(stats));
        PlayerPrefs.Save();
    }
    void OnDestroy(){
        foreach(var icon in new[]{coinStamp,heartStamp,flowerStamp,crestStamp,inlay,glaze,menuArt,poster,families,roster,parentPortrait,titleArt,symbolArt,prizes,portraits})if(icon)Discard(icon);
        if(threadPaint)Discard(threadPaint);
        if(porcelain)Discard(porcelain);
        Application.lowMemory-=LowMemory;Application.logMessageReceived-=CountErrors;
        SaveStats();
        if(activePipeline){
            if(QualitySettings.renderPipeline==activePipeline)QualitySettings.renderPipeline=null;
            Discard(activePipeline);
        }
    }
    void BetaPanel(float y){
        string label=stats==null?"ﯽﺷﻮﮔ ﯼﻭﺭ ﻂﻘﻓ ﺭﺎﻣﺁ ﻥﺩﺮﮐ ﻝﺎﻌﻓ":"ﺭﺎﻣﺁ ﻥﺩﺮﮐ ﮎﺎﭘ ﻭ ﻥﺩﺮﮐ ﺵﻮﻣﺎﺧ";
        if(Tile(new Rect(52,y,296,39),label,15,sea)){
            if(stats==null){stats=new BetaStats();VisitClub();}
            else{stats=null;PlayerPrefs.DeleteKey(StatsKey);PlayerPrefs.Save();}
        }
        if(stats!=null){
            string report=Digits(stats.runs)+" ﺭﻭﺩ   "+Digits(stats.finished)+" ﻥﺎﯾﺎﭘ   "+Digits(stats.errors)+" ﺎﻄﺧ   "+Digits(stats.SlowPercent)+"٪ ﺪﻨﮐ";
            PaperText(new Rect(40,y+46,320,31),report,14,cream);
            string Mark(int bit)=>(stats.returns&bit)!=0?" + ":" - ";
            Letter(new Rect(32,y+86,336,39),"D1"+Mark(1)+"     D7"+Mark(2)+"     D30"+Mark(4),17,sea);
            Letter(new Rect(32,y+128,336,40),Digits(stats.replays)+" "+"ﺭﺍﺮﮑﺗ"+"   •   "+Digits(stats.dailyRuns)+" "+"ﺶﻟﺎﭼ",16,navy);
            Letter(new Rect(32,y+168,336,40),Digits(stats.storyWins)+" / "+Digits(stats.stories)+"  "+"ﻪﺼﻗ"+"   •   "+Digits(stats.shareTaps)+" "+"ﮎﺍﺮﺘﺷﺍ",16,navy);
            Letter(new Rect(32,y+208,336,40),Digits(stats.cosmetics)+" / "+Digits(stats.shopViews)+"  "+"ﺦﻧ ﺎﺑ ﺪﯾﺮﺧ"+"   •   "+Digits(stats.bonusClaims)+" / "+Digits(stats.bonusViews)+" "+"ﺵﺍﺩﺎﭘ",15,navy);
            if(Tile(new Rect(53,y+261,294,46),"ﯽﺳﺭﺮﺑ ﯼﺍﺮﺑ ﺭﺎﻣﺁ ﯽﭙﮐ",16,sea))
                GUIUtility.systemCopyBuffer=JsonUtility.ToJson(stats);
        }else PaperText(new Rect(40,y+46,320,31),"ﻝﺎﺳﺭﺍ ﻥﻭﺪﺑ ،ﺍﺮﺟﺍ ﯼﺪﻨﮐ ﻭ ﺎﻄﺧ ،ﺭﻭﺩ",14,cream);
    }
}
}
