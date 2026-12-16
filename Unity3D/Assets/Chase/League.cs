using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
namespace Tehran {
public sealed partial class ChaseGame {
    [System.Serializable] class BoardRow {public string code;public int meters;}
    [System.Serializable] class Reply {
        public string code,save,token,ticket;
        public int day,dailyRank,attempts;
        [System.NonSerialized] public bool ranked;
        public int revision,seed,meters,weeklyRank,overallRank;
        public string[] following,mutual;
        public int[] neighborhoods;
        public int team;
        public int[] trace;
        public BoardRow[] weekly,overall,friends,daily;
    }
    [System.Serializable] class RequestBody {
        public string username,password,save,code,ticket;
        public bool create,practice;
        public int day,ticks;
        public int[] moves;
        public int revision;
        public int[] trace;
    }
    [System.Serializable] class Snapshot {
        public int balance,owned,shirt,runner,record;
        public Season season;
        public int[] levels;
    }
    const string Service="https://flyingslippers.liara.run/v1/chase/";
    string auth="",loginName="",pass="",friendCode="",status="",confirm="";
    bool pending,manage;
    int ghostMargin;
    bool compared;
    Reply rematch;
    string RaceLabel(){
        int[] trace=race.trace;
        if(run.Ranked){
            int remaining=trace[trace.Length-1]/10000-(int)run.Distance;
            return remaining>=0?Digits(remaining)+" "+"ﺐﯿﻗﺭ ﺩﺭﻮﮐﺭ ﺎﺗ ﺮﺘﻣ":Digits(-remaining)+" "+"ﺐﯿﻗﺭ ﺯﺍ ﺮﺗﻮﻠﺟ ﺮﺘﻣ";
        }
        float delta=RaceTrack.Margin(trace,run.Track.Elapsed,run.Distance);
        int tenth=Mathf.RoundToInt(Mathf.Abs(delta)*10);
        return Digits(trace[trace.Length-1]/10000)+" ﻑﺪﻫ   •   "+Digits(tenth/10)+"٫"+Digits(tenth%10)+
            (delta<0?" ﺐﻘﻋ ﺮﺘﻣ":" ﻮﻠﺟ ﺮﺘﻣ");
    }
    int board,page;
    string unfollowCode;
    Reply hub,race;
    Cast phantom;
    string sessionTicket;
    void Send(string route,RequestBody body=null){
        if(!pending)StartCoroutine(Call(route,body));
    }
    IEnumerator Call(string route,RequestBody body){
        pending=true;status="ﻝﺎﺼﺗﺍ ﻝﺎﺣ ﺭﺩ";
        using var req=new UnityWebRequest(Service+route,body==null?"GET":"POST");
        req.timeout=12;req.redirectLimit=0;
        req.downloadHandler=new DownloadHandlerBuffer();
        if(body!=null){
            req.uploadHandler=new UploadHandlerRaw(Encoding.UTF8.GetBytes(JsonUtility.ToJson(body)));
            req.SetRequestHeader("Content-Type","application/json");
        }
        if(auth!="")req.SetRequestHeader("Authorization","Bearer "+auth);
        yield return req.SendWebRequest();
        pending=false;
        if(req.result!=UnityWebRequest.Result.Success){
            status=req.responseCode==401?"ﻖﻓﻮﻣﺎﻧ ﺩﻭﺭﻭ":req.responseCode==409?"ﻦﮐ ﯽﺳﺭﺮﺑ ﻩﺭﺎﺑﻭﺩ ،ﻞﺧﺍﺪﺗ":
                   req.responseCode==422?"ﺮﺒﺘﻌﻣﺎﻧ ﺕﺎﻋﻼﻃﺍ":"ﺖﺴﯿﻧ ﺱﺮﺘﺳﺩ ﺭﺩ ﺲﯾﻭﺮﺳ";
            if(route=="daily/start"){
                dailyBoard=null;
                if(req.responseCode==404)status="ﺪﺸﻧ ﺍﺪﯿﭘ ﻪﯾﺎﺳ";
                if(req.responseCode==409){dailyBoard=null;status="ﻦﮐ ﻩﺯﺎﺗ ﺍﺭ ﻝﻭﺪﺟ";}
            }
            if(route=="daily/finish")rankReceipt="ﺪﺸﻧ ﺪﯿﯾﺄﺗ ﺖﺒﺛ";
            if(req.responseCode==401){auth="";hub=dailyBoard=null;dailyCode="";}
            yield break;
        }
        Reply data;
        try{data=JsonUtility.FromJson<Reply>(req.downloadHandler.text);}
        catch(System.ArgumentException){data=null;}
        if(data==null){if(route=="daily/finish")rankReceipt="ﺪﺸﻧ ﺪﯿﯾﺄﺗ ﺖﺒﺛ";status="ﺮﺒﺘﻌﻣﺎﻧ ﺦﺳﺎﭘ";yield break;}
        status="";
        switch(route){
            case "session":auth=data.token;Send("hub");break;
            case "hub":hub=data;page=0;friendCode="";if(board==5)Send("daily");break;
            case "daily":
                dailyBoard=data;page=0;break;
            case "daily/start":
                if(ready&&book&&tab==3&&board==5){
                    data.ranked=true;
                    dailyBoard=null;
                    LaunchRace(data);
                }
                break;
            case "daily/finish":
                rankReceipt=Digits(data.meters)+" "+"ﺪﺷ ﺪﯿﯾﺄﺗ ﺮﺘﻣ";
                if(ready&&book&&tab==3&&board==5)Send("daily");
                break;
            case "save":hub.revision=data.revision;hub.save=body.save;status="ﺪﺷ ﻩﺮﯿﺧﺫ";break;
            case "unfollow":case "friend":board=2;Send("hub");break;
            case "start":
                if(ready&&book&&tab==3)LaunchRace(data);
                break;
            case "finish":journal.Refresh(System.DateTime.UtcNow);journal.Cup(data.meters);SaveLocker();status=Digits(data.meters)+" ﺪﺷ ﺖﺒﺛ ﺮﺘﻣ";hub=null;break;
        }
    }
    string SnapshotText()=>JsonUtility.ToJson(new Snapshot{balance=locker.Balance,owned=locker.Owned,runner=locker.Runner,
        shirt=locker.Shirt,record=best,season=journal,levels=progress});
    void DownloadSave(){
        Snapshot s;
        try{s=JsonUtility.FromJson<Snapshot>(hub.save);}catch(System.ArgumentException){s=null;}
        if(s==null||s.levels==null||s.levels.Length!=7||s.season==null||s.season.selected<0||s.season.selected>4||
           s.season.xp<0||s.season.xp>100000000||s.season.season<0||s.balance<0){status="ﺮﺒﺘﻌﻣﺎﻧ ﻩﺮﯿﺧﺫ";return;}
        journal=s.season;journal.Restore();journal.Refresh(System.DateTime.UtcNow);
        best=Mathf.Max(0,s.record);PlayerPrefs.SetInt("best",best);
        locker=new Locker(s.balance,s.owned,s.runner,s.shirt);
        for(int i=0;i<7;i++){
            progress[i]=Mathf.Clamp(s.levels[i],0,8);
            PlayerPrefs.SetInt("pickup."+(Power)i,progress[i]);
        }
        SaveLocker();RestoreLook();PaintPair();status="ﺪﺷ ﯽﺑﺎﯾﺯﺎﺑ";
    }
    void LaunchRace(Reply next){
        festivalMode=false;race=next;ClosePanel();Begin();
    }
    void Practice(){
        Reply saved=null;
        try{saved=JsonUtility.FromJson<Reply>(PlayerPrefs.GetString("localRival","{}"));}
        catch(System.ArgumentException){Debug.LogWarning("Ignoring invalid local rival");}
        if(saved==null||saved.seed==0)saved=new Reply{seed=19203};
        LaunchRace(saved);
    }
    void EndRace(){
        rematch=null;
        compared=false;
        if(run.Track==null)return;
        if(race?.trace!=null&&race.trace.Length>0){
            compared=true;
            rematch=new Reply{seed=race.seed,trace=race.trace};
            ghostMargin=(run.Track.Samples.Count>0?run.Track.Samples[run.Track.Samples.Count-1]/10000:0)-race.trace[race.trace.Length-1]/10000;
        }
        if(run.Ranked){SubmitDaily();return;}
        var samples=run.Track.Samples;
        if(samples.Count>=5&&samples.Count<RaceTrack.Limit){
            if(!string.IsNullOrEmpty(sessionTicket)){
                Send("finish",new RequestBody{ticket=sessionTicket,trace=samples.ToArray()});
            }else if(race.seed==19203&&(race.trace==null||race.trace.Length==0||samples[samples.Count-1]/1000>race.trace[race.trace.Length-1]/1000)){
                PlayerPrefs.SetString("localRival",JsonUtility.ToJson(new Reply{seed=run.Seed,trace=samples.ToArray()}));
                PlayerPrefs.Save();
            }
        }
        race=null;sessionTicket=null;
    }
    void Rival(){
        void Hide(){if(phantom!=null)Visible(phantom.Root,false);}
        if(ready||!run.Alive||run.Track==null||race?.trace==null){Hide();return;}
        float frame=(float)run.Track.Elapsed*5;
        int n=(int)frame;
        if(n>=race.trace.Length){Hide();return;}
        int a=n==0?130:race.trace[n-1],b=race.trace[n];
        float f=frame-n,d=Mathf.Lerp(a/1000,b/1000,f)*.1f,z=d-(float)run.Distance;
        float x=Mathf.Lerp(RaceTrack.X(a),RaceTrack.X(b),f);
        if(z< -3||z>32){Hide();return;}
        // Fixed-speed ghosts often occupy the same lane. Keep their pose
        // visible just beyond the player without changing the race distance.
        if(run.Ranked)z+=1.35f*Mathf.Clamp01(1-Mathf.Abs(x-run.X)/.95f);
        else if(Mathf.Abs(z)<.5f&&Mathf.Abs(x-run.X)<.38f){Hide();return;}
        if(phantom==null){
            phantom=new Cast("Ali",transform);
            var shader=Cast.Paint(Color.white);shader.SetFloat("_Ghost",1);
            foreach(var r in phantom.Root.GetComponentsInChildren<Renderer>(true)){
                r.sharedMaterial=shader;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }
        Visible(phantom.Root,true);
        phantom.Root.position=V(x,Course.Floor(d)+Mathf.Lerp(RaceTrack.Y(a),RaceTrack.Y(b),f),z);
        float lean=Mathf.Clamp((RaceTrack.X(b)-RaceTrack.X(a))*.75f,-1,1);
        phantom.Root.rotation=Quaternion.Euler(b%10==9?24:0,180+lean*9,lean*12);
        phantom.Root.localScale=V(1,b%10==9?.51f:1,1);
        phantom.Sample(Motion.Phase(d*.21f,1)*(2f/3));
    }
    static readonly string[] teams={"ﺪﻨﺑﺭﺩ","ﺭﺍﺯ ﻪﻟﻻ","ﺭﺍﺯﺎﺑ"};
    void TeamView(float y,float height){
        if(hub.neighborhoods==null||hub.neighborhoods.Length!=3){
            PaperText(new Rect(30,y+103,340,56),"ﺖﺴﯿﻧ ﺱﺮﺘﺳﺩ ﺭﺩ ﺎﻫ ﻪﻠﺤﻣ ﻝﻭﺪﺟ",17,cream);
        }else{
            float row=Mathf.Min(49,(height-199)/3);
            PaperText(new Rect(23,y+79,354,37),"ﺎﻫ ﻪﻠﺤﻣ ﯽﮕﺘﻔﻫ ﻡﺎﺟ   •   ﺮﺗﺮﺑ ﺩﺭﻮﮐﺭ ﺞﻨﭘ",16,honey);
            int peak=Mathf.Max(1,Mathf.Max(hub.neighborhoods));
            for(int j=0;j<3;j++){
                float top=y+118+j*row;
                int score=hub.neighborhoods[j];
                Round(new Rect(33,top,334,row-3),hub.team==j?honey:paperRow,10);
                PaperText(new Rect(40,top,151,row-7),Digits(score)+" ﺮﺘﻣ",16,cream);
                PaperText(new Rect(191,top,165,row-7),teams[j]+(j==hub.team?" • ﻦﻣ ﻢﯿﺗ":""),16,cream);
                if(score>0)Round(new Rect(48,top+row-9,304f*score/peak,3),honey,1);
            }
        }
        if(Tile(new Rect(56,y+height-78,288,38),"ﯽﮕﺘﻔﻫ ﻪﻘﺑﺎﺴﻣ",16,red))Send("start",new RequestBody{code=""});
    }
    void LeagueView(float y,float height){
        if(pending){PaperText(new Rect(27,y+30,347,55),status,17,honey);return;}
        if(string.IsNullOrEmpty(auth)){
            Ribbon(new Rect(34,y,332,101),1,Digits(best)+"  •  "+Labels.Best,"ﻦﮑﺸﺑ ﺍﺭ ﺕﺩﻮﺧ ﺩﺭﻮﮐﺭ");
            if(Tile(new Rect(42,y+118,316,52),PlayerPrefs.HasKey("localRival")?"ﻡﺩﻮﺧ ﺩﺭﻮﮐﺭ ﺎﺑ ﻪﻘﺑﺎﺴﻣ":"ﻦﯾﺮﻤﺗ ﻝﻭﺍ ﺭﻭﺩ",19,red)){Practice();return;}
            Round(new Rect(34,y+198,332,1),paperRow,0);
            PaperText(new Rect(20,y+216,360,32),"ﻦﯾﻼﻧﺁ ﺏﺎﺴﺣ",20,honey);
            PaperText(new Rect(227,y+263,140,44),"ﯽﺴﯿﻠﮕﻧﺍ ﻡﺎﻧ",15,cream);
            Round(new Rect(35,y+263,185,44),navy,12);
            loginName=GUI.TextField(new Rect(35,y+263,185,44),loginName,16,text);
            PaperText(new Rect(227,y+321,140,44),"ﺭﻮﺒﻋ ﺰﻣﺭ",15,cream);
            Round(new Rect(35,y+321,185,44),navy,12);
            pass=GUI.PasswordField(new Rect(35,y+321,185,44),pass,'*',64,text);
            for(int i=0;i<2;i++)if(Tile(new Rect(34+i*174,y+389,158,46),i==0?"ﺩﻭﺭﻭ":"ﺏﺎﺴﺣ ﺖﺧﺎﺳ",17,sea)){
                Send("session",new RequestBody{username=loginName.Trim(),password=pass,create=i==1});pass="";
            }
        }else if(hub==null&&confirm==""){
            if(Tile(new Rect(60,y+40,280,48),"ﯽﻧﺎﺳﺭﺯﻭﺭ‌ﻪﺑ",17,sea))Send("hub");
            if(Tile(new Rect(60,y+106,280,48),"ﺏﺎﺴﺣ ﺯﺍ ﺝﻭﺮﺧ",16,sea))confirm="leave";
            if(Tile(new Rect(60,y+176,280,48),"ﻦﯾﻼﻓﺁ ﻦﯾﺮﻤﺗ",16,red))Practice();
        }else if(confirm!=""){
            PaperText(new Rect(20,y+26,360,58),confirm=="leave"?"؟ﯼﻮﺷ ﺝﺭﺎﺧ ﺏﺎﺴﺣ ﺯﺍ":confirm=="remove"?"؟ﯽﻨﮐ ﻑﺬﺣ ﺍﺭ ﺖﺘﺳﻭﺩ":confirm=="up"?"؟ﯼﺮﺑﺍ ﻩﺮﯿﺧﺫ ﯽﻨﯾﺰﮕﯾﺎﺟ":"؟ﯽﺷﻮﮔ ﺖﻓﺮﺸﯿﭘ ﯽﻨﯾﺰﮕﯾﺎﺟ",18,honey);
            if(Tile(new Rect(35,y+99,150,46),"ﺪﯿﯾﺄﺗ",17,red)){
                if(confirm=="up")Send("save",new RequestBody{revision=hub.revision,save=SnapshotText()});
                else if(confirm=="remove")Send("unfollow",new RequestBody{code=unfollowCode});
                else if(confirm=="leave"){auth="";hub=dailyBoard=null;dailyCode="";status="";board=page=0;manage=false;}
                else DownloadSave();
                confirm="";
            }
            if(Tile(new Rect(210,y+99,150,46),"ﻮﻐﻟ",17,sea))confirm="";
        }else{
            PaperText(new Rect(26,y,200,34),hub.code+"   ﻦﻣ ﺪﮐ",17,honey);
            int myRank=board==0?hub.weeklyRank:board==1?hub.overallRank:0;
            if(myRank>0)PaperText(new Rect(184,y,64,32),"#"+Digits(myRank),14,cream);
            if(Tile(new Rect(248,y,110,31),"ﯼﺯﺎﺳ‌ﻩﺯﺎﺗ",13,sea))Send(board==5?"daily":"hub");
            string[] headings={"ﯽﮕﺘﻔﻫ","ﯽﻧﺎﻬﺟ","ﻥﺎﺘﺳﻭﺩ","ﺏﺎﺴﺣ","ﻪﻠﺤﻣ","ﺯﻭﺮﻣﺍ"};
            for(int i=0;i<6;i++)if(Tile(new Rect(24+i*59,y+43,56,35),headings[i],13,board==i?red:sea)){board=i;page=0;manage=false;status="";if(board==5){dailyBoard=null;Send("daily");return;}}
            if(board==5)DailyView(y,height);
            else if(board==4)TeamView(y,height);
            else if(board==3){
                if(Tile(new Rect(37,y+95,150,40),"ﯼﺮﺑﺍ ﻩﺮﯿﺧﺫ",15,sea))confirm="up";
                if(!string.IsNullOrEmpty(hub.save)&&Tile(new Rect(209,y+95,150,40),"ﯽﺑﺎﯾﺯﺎﺑ",15,sea))confirm="down";
                if(Tile(new Rect(75,y+152,250,42),"ﺏﺎﺴﺣ ﺯﺍ ﺝﻭﺮﺧ",16,red))confirm="leave";
            }else{
                float start=y+88;
                if(board==0){
                    journal.Refresh(System.DateTime.UtcNow);
                    PaperText(new Rect(22,start,356,32),Digits(journal.weekBest)+" ﺮﺘﻣ ۵۰۰ ﻭ ۲۵۰ ،۱۰۰ ﺭﺩ ﻕﻭﺪﻨﺻ  •  ﺮﺘﻣ",15,honey);
                    Round(new Rect(44,start+32,312,5),lagoon,2);
                    if(journal.weekBest>0)Round(new Rect(44,start+32,312*Mathf.Clamp01(journal.weekBest/500f),5),honey,2);
                    for(int j=0;j<3;j++){
                        float x=j==0?106:j==1?200:356;
                        if((journal.weekFlags&(1<<j))!=0)EmblemAt(flowerStamp,x,start+34,16);
                        else Round(new Rect(x-4,start+30,8,8),cream,4);
                    }
                    start+=49;
                }
                if(board==2){
                    friendCode=GUI.TextField(new Rect(28,start,141,34),friendCode,12,text);
                    if(Tile(new Rect(175,start,100,33),"ﺪﮐ ﺎﺑ ﻥﺩﻭﺰﻓﺍ",14,sea))Send("friend",new RequestBody{code=friendCode});
                    if(hub.following!=null&&Tile(new Rect(280,start,91,33),manage?"ﺖﺑﺎﻗﺭ":"ﺖﺳﺮﻬﻓ",14,sea)){
                        manage=!manage;page=0;
                    }
                    start+=45;
                }
                var rows=board==0?hub.weekly:board==1?hub.overall:hub.friends;
                int visible=Mathf.Clamp((int)((height-(start-y)-88)/39),1,6);
                if(board==2&&manage&&hub.following!=null){
                    var list=hub.following;
                    if(list.Length==0)PaperText(new Rect(30,start,340,36),"ﺖﺳﺍ ﯽﻟﺎﺧ ﺖﺳﺮﻬﻓ",15,cream);
                    for(int j=0;j<visible&&page+j<list.Length;j++){
                        string code=list[page+j];
                        bool both=hub.mutual!=null&&System.Array.IndexOf(hub.mutual,code)>=0;
                        PaperText(new Rect(27,start+j*39,212,32),code+(both?"  •  ﻪﻓﺮﻃﻭﺩ":""),15,cream);
                        if(Tile(new Rect(250,start+j*39,112,32),"ﻑﺬﺣ",14,red)){unfollowCode=code;confirm="remove";}
                    }
                    if(list.Length>visible&&Tile(new Rect(95,y+height-78,210,38),"ﯼﺪﻌﺑ",15,sea))
                        page=page+visible<list.Length?page+visible:0;
                    return;
                }
                if(rows==null)rows=new BoardRow[0];
                if(rows.Length==0)PaperText(new Rect(27,start,340,36),"ﻩﺪﺸﻧ ﺖﺒﺛ ﯼﺩﺭﻮﮐﺭ ﺯﻮﻨﻫ",15,cream);
                for(int j=0;j<visible&&page+j<rows.Length;j++){
                    var row=rows[page+j];
                    string label=Digits(page+j+1)+"   "+row.code+"    "+Digits(row.meters)+" ﺮﺘﻣ";
                    Rect r=new Rect(30,start+j*39,336,32);
                    if(board==1)PaperText(r,label,15,cream);
                    else if(Tile(r,label+"    •   ﺖﺑﺎﻗﺭ",14,sea))Send("start",new RequestBody{code=row.code});
                }
                if(Tile(new Rect(30,y+height-78,205,38),"ﯽﮕﺘﻔﻫ ﻪﻘﺑﺎﺴﻣ",16,red))Send("start",new RequestBody{code=""});
                if(rows.Length>visible&&Tile(new Rect(247,y+height-78,115,38),"ﯼﺪﻌﺑ",15,sea))
                    page=page+visible<rows.Length?page+visible:0;
            }
        }
        PaperText(new Rect(18,y+height-33,364,31),status,14,honey);
    }
}
}
