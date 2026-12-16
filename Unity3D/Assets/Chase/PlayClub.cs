using UnityEngine;
namespace Tehran {
public sealed partial class ChaseGame {
    const string ClubKey="courtyard.pass.1";
    CourtyardPass club=new CourtyardPass();
    enum ScreenPage { Closed,Hub,Stories,Episode,Daily,Album,Shop,Pass,Confirm }
    ScreenPage clubPage;
    int story=-1,chapter,challengeDay,friendMeters,offer=-1,threadDelta;
    bool dailyRun,official,storyWon,personalBest;
    float sceneStart,spotTime=-1;
    int spotDay;
    string invite="",clubHint="";
    static readonly string[] clubTitles={"","ﻪﻠﺤﻣ ﻩﺎﮕﺷﺎﺑ","ﻪﻧﺎﺧ ﯼﺎﻫﻪﺼﻗ","ﻪﺼﻗ","ﺯﻭﺮﻣﺍ ﺶﻟﺎﭼ","ﻩﺩﺍﻮﻧﺎﺧ ﻡﻮﺒﻟﺁ","ﺎﭘﺩﺭ ﻩﺎﮕﺷﻭﺮﻓ","ﻞﺼﻓ ﺭﺬﮔ","ﺪﯿﯾﺄﺗ"};
    static readonly string[] episodes={"ﻪﯾﺎﺴﻤﻫ ﻩﺮﺠﻨﭘ","ﻪﺳﺭﺪﻣ ﻪﻣﺎﻧﺭﺎﮐ","ﺖﺨﯾﺭ ﻢﻫ ﻪﺑ ﯽﻧﺎﻤﻬﻣ","ﻥﻮﯾﺰﯾﻮﻠﺗ ﻝﺮﺘﻨﮐ","ﺐﺷ ﻖﺸﻣ ﺯﺍ ﺭﺍﺮﻓ"};
    static readonly string[] setups={"!ﺖﺴﮑﺷ ﻪﺸﯿﺷ ﻭ ﺖﺷﺬﮔ ﺭﺍﻮﯾﺩ ﺯﺍ ﭖﻮﺗ","!ﺩﺮﮐ ﺍﺪﯿﭘ ﺵﺮﻓ ﺮﯾﺯ ﺍﺭ ﻪﻣﺎﻧﺭﺎﮐ ﻥﺎﻣﺎﻣ","!ﺩﺭﻮﺧ ﯼﺎﭼ ﯽﻨﯿﺳ ﻪﺑ ﺶﻟﺎﺑ","؟ﺩﻮﺑ ﯽﮐ ﺖﺳﺩ ﻝﺮﺘﻨﮐ !ﻢﯾﺪﯾﺪﻧ ﺍﺭ ﻞﮔ","!ﺩﺭﻮﺧ ﻪﺳﺭﺪﻣ ﮓﻧﺯ ﻭ ﺪﻧﺎﻣ ﯽﻟﺎﺧ ﺮﺘﻓﺩ"};
    static readonly string[] targets={"ﻭﺪﺑ ﺮﺘﻣ ۶۰","ﺮﯿﮕﺑ ﻪﮑﺳ ۱۶","ﻮﺷ ﺩﺭ ﻊﻧﺎﻣ ۵ ﺯﺍ","ﺮﯿﮕﺑ ﻢﻫ ﺮﺳ ﺖﺸﭘ ﻪﮑﺳ ۱۰","ﻭﺪﺑ ﺮﺘﻣ ۲۵۰"};
    static readonly int[] propsArt={6,5,2,4,3};
    static readonly string[] threadNames={"ﺞﻧﺭﺎﻧ","ﻩﺯﻭﺮﯿﻓ","ﺭﺎﻧﺍ","ﺩﺭﻮﺟﻻ","ﻪﺸﻔﻨﺑ"};
    void LoadClub(){
        if(PlayerPrefs.HasKey(ClubKey)){
            try{club=JsonUtility.FromJson<CourtyardPass>(PlayerPrefs.GetString(ClubKey))??new CourtyardPass();}
            catch(System.ArgumentException){Debug.LogWarning("Invalid local club save");}
        }
        ClubDate();VisitClub();
    }
    void VisitClub(){
        if(stats==null)return;
        if(stats.variant==0)stats.variant=Random.Range(1,3);
        stats.Visit(Season.Day(System.DateTime.UtcNow));SaveStats();
    }
    float checkClock;
    void CheckClubDate(){
        if(Time.unscaledTime<checkClock)return;
        checkClock=Time.unscaledTime+2;
        if(Season.Day(System.DateTime.UtcNow)>club.day){ClubDate();VisitClub();}
    }
    void ClubDate(){
        journal.Refresh(System.DateTime.UtcNow);
        if(club.day!=journal.day){friendMeters=0;invite=clubHint="";}
        club.Refresh(journal.day,journal.season);
    }
    void SaveClub(){
        PlayerPrefs.SetString(ClubKey,JsonUtility.ToJson(club));PlayerPrefs.Save();
    }
    void OpenClub(ScreenPage next){
        ClubDate();clubPage=next;sceneStart=Time.unscaledTime;clubHint="";
        if(next==ScreenPage.Shop&&stats!=null)stats.shopViews++;
    }
    void BackClub(){
        OpenClub(clubPage switch{
            ScreenPage.Hub=>ScreenPage.Closed,ScreenPage.Episode=>ScreenPage.Stories,
            ScreenPage.Confirm=>offer<0?ScreenPage.Pass:ScreenPage.Shop,_=>ScreenPage.Hub});
    }
    void PlayClub(int episode,bool daily,bool counted){
        ClubDate();
        if(counted&&!club.TakeAttempt())return;
        challengeDay=club.day;
        dailyRun=daily;official=counted;story=episode;
        if(counted)SaveClub();
        ClosePanel();Begin();
    }
    int StoryProgress()=>CourtyardPass.StoryValue(story,(int)run.Distance,run.Coins,run.Clears,run.LongestChain);
    void FinishClub(){
        ClubDate();
        int before=club.threads;
        personalBest=official&&club.Record(challengeDay,(int)run.Distance);
        storyWon=club.Finish(locker.Runner,(int)run.Distance,story,StoryProgress());
        threadDelta=club.threads-before;
        if(stats!=null){
            if(CanShowSpot)stats.eligibleResults++;
            if(dailyRun)stats.dailyRuns++;
            if(story>=0)stats.stories++;
            if(storyWon)stats.storyWins++;
            SaveStats();
        }
        SaveClub();
    }
    void ClubView(float top,float bottom){
        float y=top+66,h=Mathf.Min(610,bottom-y-14);
        Card(new Rect(16,y,368,h));
        float a=y+18,u=(h-36)/10;
        Rect Row(float i,float units=1)=>new Rect(34,a+i*u,332,u*units-8);
        void ClubLine(float i,string s,int size=16)=>Letter(Row(i),s,size,navy);
        bool ActionAt(float i,string label,bool primary=false)=>Tile(Row(i),label,17,primary?red:sea);
        if(clubPage==ScreenPage.Hub){
            Ribbon(Row(0,2),4,"ﻪﻠﺤﻣ ﻩﺎﮕﺷﺎﺑ",Digits(club.threads)+"  "+"ﯽﮕﻧﺭ ﺦﻧ");
            for(int i=0;i<5;i++){
                var next=i==0?ScreenPage.Stories:i==1?ScreenPage.Daily:i==2?ScreenPage.Album:i==3?ScreenPage.Shop:ScreenPage.Pass;
                Rect r=Row(2.12f+1.35f*i,1.3f);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none)){OpenClub(next);return;}
                Symbol(i==0?3:i==1?1:i==2?5:i==3?2:7,333,r.center.y,49);
                Right(new Rect(104,r.y,191,r.height),clubTitles[(int)next],18,navy);
                Letter(new Rect(34,r.y,65,r.height),i==0?Digits(CourtyardPass.Count(club.episodes))+" / ۵":i==4?Digits(club.stars)+"٪":"<",17,sea);
                Round(new Rect(34,r.yMax,332,1),paperRow,0);
            }
            if(ActionAt(9,"ﻁﺎﯿﺣ ﻪﺑ ﺖﺸﮔﺯﺎﺑ"))ClosePanel();
        }else if(clubPage==ScreenPage.Stories){
            Ribbon(Row(0,2),3,"ﺮﺳﺩﺭﺩ ﺞﻨﭘ","ﻦﮐ ﻡﺎﻤﺗ ﺭﻭﺩ ﮏﯾ ﺭﺩ ﺍﺭ ﻪﺼﻗ ﺮﻫ");
            for(int i=0;i<5;i++){
                Rect r=Row(2.1f+i*1.56f,1.49f);
                Prize(propsArt[i],332,r.center.y,54);
                Right(new Rect(121,r.y,172,r.height*.55f),episodes[i],17,navy);
                Right(new Rect(121,r.center.y,172,r.height*.45f),targets[i],14,sea);
                var go=new Rect(34,r.center.y-22,80,44);
                if(!club.Available(i))Letter(go,"ﻞﻔﻗ",16,navy);
                else if(Tile(go,(club.episodes&(1<<i))!=0?"ﺭﺍﺮﮑﺗ":"ﻉﻭﺮﺷ",16,sea)){
                    chapter=i;OpenClub(ScreenPage.Episode);return;
                }
            }
        }else if(clubPage==ScreenPage.Episode){
            float t=Time.unscaledTime-sceneStart;
            var stage=Row(0,4.7f);
            Surface(5,stage);
            float p=Mathf.SmoothStep(0,1,Mathf.Clamp01(t/1.35f));
            MenuFace(locker.Runner,298-175*p,stage.center.y+16-9*Mathf.Abs(Mathf.Sin(t*6)),108);
            Prize(propsArt[chapter],75+203*p,stage.center.y+38-99*4*p*(1-p),70);
            if(t>1.3f)Badge(new Rect(226,stage.center.y-70,106,38),"!ﻪﻧ ﯼﺍﻭ",17);
            ClubLine(4.85f,episodes[chapter],23);ClubLine(5.85f,setups[chapter]);
            ClubLine(6.95f,targets[chapter],18);
            ClubLine(7.85f,(club.episodes&(1<<chapter))==0?"ﯽﮕﻧﺭ ﺦﻧ ۱۰  •  ﻝﻭﺍ ﻩﺰﯾﺎﺟ":"ﯼﺍﻩﺩﺮﺑ ﺍﺭ ﻪﺼﻗ ﻦﯾﺍ");
            if(ActionAt(9,"ﻦﮐ ﺭﺍﺮﻓ",true))PlayClub(chapter,false,false);
        }else if(clubPage==ScreenPage.Daily){
            Ribbon(Row(0,2),1,"ﻪﻤﻫ ﯼﺍﺮﺑ ﻥﺎﺴﮑﯾ ﺮﯿﺴﻣ","ﯽﻠﺤﻣ ﺩﺭﻮﮐﺭ  •  ﯽﮑﻤﮐ ﺕﺭﺪﻗ ﻥﻭﺪﺑ");
            ClubLine(2,Digits(club.best)+"  "+"ﺯﻭﺮﻣﺍ ﺖﻓﺎﺴﻣ ﻦﯾﺮﺘﻬﺑ");
            ClubLine(3,Digits(3-club.attempts)+"  "+"ﻩﺪﻧﺎﻣ ﯽﻗﺎﺑ ﺖﺻﺮﻓ");
            if(club.attempts<3){
                if(ActionAt(4,"ﺯﻭﺮﻣﺍ ﺩﺭﻮﮐﺭ ﺖﺒﺛ",true)){PlayClub(-1,true,true);return;}
            }else ClubLine(4,"ﯼﺭﺍﺩ ﻩﺯﺎﺗ ﺖﺻﺮﻓ ﻪﺳ ﺍﺩﺮﻓ");
            if(ActionAt(5.2f,"ﺩﺍﺯﺁ ﻦﯾﺮﻤﺗ")){PlayClub(-1,true,false);return;}
            if(club.best>0){
                if(ActionAt(6.25f,"ﺶﻟﺎﭼ ﺪﮐ ﻭ ﺩﺭﻮﮐﺭ ﮎﺍﺮﺘﺷﺍ"))ShareBest();
            }else ClubLine(6.25f,"ﻦﮐ ﺖﺒﺛ ﺩﺭﻮﮐﺭ ﮏﯾ ﺖﺘﺳﻭﺩ ﺕﻮﻋﺩ ﯼﺍﺮﺑ");
            var input=new Rect(34,a+7.35f*u,216,44);
            Round(input,navy,12);
            invite=GUI.TextField(input,invite,24,text);
            if(Tile(new Rect(260,input.y,106,44),"ﺖﺳﻭﺩ ﺪﮐ",15,sea)){
                friendMeters=club.ReadInvite(invite);
                clubHint=friendMeters>0?Digits(friendMeters)+"  "+"ﺮﺘﻣ ﻪﺑ ﺖﺘﺳﻭﺩ ﻑﺪﻫ":"ﺖﺳﺍ ﯽﻀﻘﻨﻣ ﺎﯾ ﻩﺎﺒﺘﺷﺍ ﺪﮐ";
            }
            ClubLine(8.35f,clubHint==""?"ﻪﻓﺎﺿﺍ ﺦﻧ ۱۰  •  ﺮﺘﻣ ۱۰۰ ﯼﻻﺎﺑ ﺯﻭﺭ ﻪﺳ":clubHint,15);
            ClubLine(9.15f,Digits(Mathf.Min(3,CourtyardPass.Count(club.weekly)))+" / ۳   •   "+Digits(club.weeklyBest)+"  "+"ﻪﺘﻔﻫ ﺩﺭﻮﮐﺭ",15);
        }else if(clubPage==ScreenPage.Album){
            Ribbon(Row(0,2),5,"ﻩﺩﺍﻮﻧﺎﺧ ﻡﻮﺒﻟﺁ","ﺮﯿﮕﺑ ﺦﻧ ۵ ﻭ ﻭﺪﺑ ﺮﺘﻣ ۳۰ ﻩﺪﻧﻭﺩ ﺮﻫ ﺎﺑ");
            for(int i=0;i<5;i++){
                Rect r=Row(2+i*1.35f,1.28f);
                MenuFace(i,333,r.center.y,54);
                bool collected=(club.album&(1<<i))!=0;
                if(collected&&Event.current.type==EventType.Repaint){
                    for(int parent=0;parent<2;parent++){
                        var uv=i==0?new Rect(.5f*parent,0,.5f,1):new Rect(.25f*(i-1),.75f-parent*.25f,.25f,.25f);
                        GUI.DrawTextureWithTexCoords(new Rect(141+43*parent,r.center.y-22,39,39),i==0?parentPortrait:roster,uv);
                    }
                }
                Right(new Rect(226,r.y,65,r.height),runnerNames[i],18,navy);
                Letter(new Rect(34,r.y,95,r.height),(club.album&(1<<i))!=0?"ﻞﻣﺎﮐ":"ﺮﺘﻣ ۳۰",15,sea);
                Meter(new Rect(145,r.yMax-7,146,6),journal.mastery[i]/900f);
            }
            if(ActionAt(9,"ﻩﺪﻧﻭﺩ ﺏﺎﺨﺘﻧﺍ")){ClosePanel();dressing=true;}
        }else if(clubPage==ScreenPage.Shop){
            Ribbon(Row(0,2),2,Digits(club.threads)+"  "+"ﯽﮕﻧﺭ ﺦﻧ","ﺩﺭﺍﺩ ﺦﻧ ﮏﯾ ﯼﺮﺘﻣ ۳۰ ﺭﻭﺩ ﺮﻫ");
            for(int i=0;i<5;i++){
                var r=Row(2.1f+i*1.32f,1.27f);
                TrailSample(i,337,r.center.y);
                Right(new Rect(166,r.y,125,r.height),threadNames[i],17,navy);
                bool has=(club.owned&(1<<i))!=0;
                if(Tile(new Rect(34,r.center.y-21,118,43),has?(club.equipped==i?"ﻦﺘﺷﺍﺩﺮﺑ":"ﺏﺎﺨﺘﻧﺍ"):"ﺦﻧ"+" "+Digits(CourtyardPass.Cost(i)),16,sea)){
                    if(has){club.Select(i);SaveClub();}
                    else if(club.threads<CourtyardPass.Cost(i))clubHint="ﯼﺭﺍﺪﻧ ﯽﻓﺎﮐ ﺦﻧ";
                    else{offer=i;OpenClub(ScreenPage.Confirm);return;}
                }
            }
            ClubLine(9,clubHint==""?"ﺪﻫﺩﯽﻣ ﺮﯿﯿﻐﺗ ﺍﺭ ﻥﺪﯾﻭﺩ ﺮﻫﺎﻇ ﻂﻘﻓ ﺎﭘﺩﺭ":clubHint,15);
        }else if(clubPage==ScreenPage.Pass){
            Ribbon(Row(0,2),7,eventsFa[club.season%4],"ﺩﺭﺍﺩ ﻩﺭﺎﺘﺳ ﯼﺮﺘﻣ ۳۰ ﺭﻭﺩ ﺮﻫ");
            ClubLine(2,Digits(club.stars)+" / ۱۰۰   •   "+"ﻞﺼﻓ ﯼﺎﻫﻩﺭﺎﺘﺳ",18);
            Meter(new Rect(42,a+2.86f*u,316,10),club.stars/100f);
            for(int i=0;i<5;i++){
                float b=a+(3.35f+i*1.09f)*u;
                Right(new Rect(275,b,85,44),Digits((i+1)*20),17,navy);
                Prize(5,294,b+22,34);
                for(int j=0;j<2;j++){
                    bool paid=j==1,got=((paid?club.plus:club.free)&(1<<i))!=0;
                    var r=new Rect(154-j*120,b,112,44);
                    string label=got?"ﯽﺘﻓﺮﮔ":paid?"ﺦﻧ ۸ ﻩﮋﯾﻭ":"ﺦﻧ ۴ ﻥﺎﮕﯾﺍﺭ";
                    if(got||club.stars<(i+1)*20||paid&&!club.preview)Letter(r,label,15,sea);
                    else if(Tile(r,label,15,sea)&&club.Claim(i,paid))SaveClub();
                }
            }
            if(club.preview)ClubLine(9,"ﺖﺳﺍ ﻝﺎﻌﻓ ﯽﺸﯾﺎﻣﺯﺁ ﻩﮋﯾﻭ");
            else if(ActionAt(9,"ﺖﺧﺍﺩﺮﭘ ﻥﻭﺪﺑ • ﻩﮋﯾﻭ ﺭﺬﮔ ﺖﺴﺗ",true)){offer=-1;OpenClub(ScreenPage.Confirm);}
        }else if(clubPage==ScreenPage.Confirm){
            Ribbon(Row(0,2),2,"ﺏﺎﺨﺘﻧﺍ ﺪﯿﯾﺄﺗ","ﯽﻌﻗﺍﻭ ﻝﻮﭘ ﺖﺧﺍﺩﺮﭘ ﻥﻭﺪﺑ");
            if(offer>=0)TrailSample(offer,200,a+3.4f*u);
            else Symbol(7,200,a+3.4f*u,110);
            ClubLine(4.9f,offer<0?"ﻞﺼﻓ ﺮﺧﺁ ﺎﺗ ﯽﺸﯾﺎﻣﺯﺁ ﻩﮋﯾﻭ ﺭﺬﮔ":threadNames[offer],21);
            ClubLine(6,offer<0?"ﺭﺎﮐﺩﻮﺧ ﺪﯾﺪﻤﺗ ﻥﻭﺪﺑ":"ﺦﻧ"+" "+Digits(CourtyardPass.Cost(offer)));
            if(ActionAt(7.4f,"ﺪﯿﯾﺄﺗ",true)){
                if(offer<0)club.preview=true;
                else if(club.Select(offer)&&stats!=null)stats.cosmetics++;
                SaveClub();BackClub();return;
            }
            if(ActionAt(8.9f,"ﻑﺍﺮﺼﻧﺍ"))BackClub();
        }
    }
    void TrailSample(int i,float x,float y){
        for(int j=0;j<5;j++){
            float d=6+3*j;
            Round(new Rect(x-30+j*10,y-d*.5f+6*Mathf.Sin(j+Time.unscaledTime*5),d,d),dyes[i],d/2);
        }
    }
    readonly Transform[] sparks=new Transform[10];
    Material threadPaint;
    void Footprints(){
        bool visible=club.equipped>=0&&!ready&&run.Alive;
        if(!visible&&threadPaint==null)return;
        if(threadPaint==null){
            threadPaint=Cast.Paint(dyes[club.equipped]);
            for(int i=0;i<sparks.Length;i++)sparks[i]=Oval(transform,threadPaint,Vector3.zero,Vector3.one*.07f);
        }
        if(visible)threadPaint.SetColor("_Tint",dyes[club.equipped]);
        for(int i=0;i<sparks.Length;i++){
            var item=sparks[i];
            if(item.gameObject.activeSelf!=visible)item.gameObject.SetActive(visible);
            if(!visible)continue;
            float age=Mathf.Repeat(run.Time*2.7f+i*.1f,1);
            item.position=V(run.X+(i%2==0?1:-1)*(.1f+age*.25f),run.Ground+run.Height+.09f+.25f*Mathf.Sin(age*Mathf.PI),-.18f-age*1.35f);
            item.localScale=Vector3.one*(.115f*(1-age));
        }
    }
    void ShareBest(){
        string code=CourtyardPass.Invite(club.day,club.best);
        if(code=="")return;
        if(stats!=null)stats.shareTaps++;
        GUIUtility.systemCopyBuffer=code;
        clubHint="ﺪﺷ ﯽﭙﮐ ﺪﮐ";
#if UNITY_ANDROID && !UNITY_EDITOR
        try{
            using var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity=player.GetStatic<AndroidJavaObject>("currentActivity");
            using var intent=new AndroidJavaObject("android.content.Intent","android.intent.action.SEND");
            using var mime=intent.Call<AndroidJavaObject>("setType","text/plain");
            using var content=intent.Call<AndroidJavaObject>("putExtra","android.intent.extra.TEXT",
                "دمپایی پرنده • امروز "+Digits(club.best)+" متر فرار کردم! رکوردم رو بزن\n"+code);
            using var chooser=intent.CallStatic<AndroidJavaObject>("createChooser",intent,"دمپایی پرنده");
            activity.Call("startActivity",chooser);
        }catch(AndroidJavaException){Debug.LogWarning("Share chooser unavailable, code copied");}
#endif
    }
    string ClubResult(){
        if(dailyRun){
            if(friendMeters>0)return (int)run.Distance>friendMeters?"!ﯼﺩﺯ ﻮﻠﺟ ﺖﺘﺳﻭﺩ ﺯﺍ":Digits(friendMeters)+"  "+"ﺮﺘﻣ ﻪﺑ ﻑﺪﻫ";
            if(!official)return "ﺩﺭﻮﮐﺭ ﺖﺒﺛ ﻥﻭﺪﺑ  •  ﺩﺍﺯﺁ ﻦﯾﺮﻤﺗ";
            if(challengeDay!=club.day)return "ﺪﺷ ﻡﺎﻤﺗ ﺶﻟﺎﭼ ﻥﺎﻣﺯ";
            return personalBest?"ﺯﻭﺮﻣﺍ ﻩﺯﺎﺗ ﺩﺭﻮﮐﺭ":Digits(club.best)+"  "+"ﺯﻭﺮﻣﺍ ﺖﻓﺎﺴﻣ ﻦﯾﺮﺘﻬﺑ";
        }
        if(storyWon)return episodes[story]+"  •  "+"ﺦﻧ ۱۰ !ﯼﺩﺮﺑ";
        return Digits(Mathf.Min(StoryProgress(),CourtyardPass.Goals[story]))+" / "+Digits(CourtyardPass.Goals[story])+"  •  "+targets[story];
    }
    bool CanShowSpot=>!dailyRun&&story<0&&club.completed>=2&&club.bonusDay!=club.day;
    bool Spot(float top,float bottom){
        if(spotTime<0)return false;
        float y=(bottom+top-360)/2;
        Round(new Rect(0,0,400,Screen.height*400f/Screen.width),new Color(0,0,.1f,.72f),0);
        Card(new Rect(20,y,360,360));
        float elapsed=Time.unscaledTime-spotTime;
        Ribbon(new Rect(35,y+16,330,104),2,"ﯽﺸﯾﺎﻣﺯﺁ ﯽﻓﺮﻌﻣ","ﻪﻠﺤﻣ ﻩﺎﮕﺷﻭﺮﻓ ﺭﺩ ﯽﮕﻧﺭ ﯼﺎﭘﺩﺭ");
        TrailSample((int)elapsed%5,200,y+166);
        Meter(new Rect(55,y+209,290,9),elapsed/5);
        if(elapsed>=5){
            if(Tile(new Rect(63,y+234,274,48),"ﺦﻧ ۳ ﺖﻓﺎﯾﺭﺩ",18,red)){
                ClubDate();
                if(club.Reward(spotDay,elapsed)){
                    SaveClub();threadDelta+=3;
                    if(stats!=null){stats.bonusClaims++;SaveStats();}
                }
                spotTime=-1;return true;
            }
        }else Letter(new Rect(63,y+234,274,48),Digits(Mathf.CeilToInt(5-elapsed)),20,navy);
        if(Tile(new Rect(105,y+301,190,40),"ﻦﺘﺴﺑ",16,sea))spotTime=-1;
        return true;
    }
}
}
