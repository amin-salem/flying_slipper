using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
namespace Tehran {
public sealed partial class ChaseGame {
    [System.Serializable] class BoardRow {public string code;public int meters;}
    [System.Serializable] class Reply {
        public string code,save,token,ticket;
        public int revision,seed,meters;
        public int[] trace;
        public BoardRow[] weekly,overall,friends;
    }
    [System.Serializable] class RequestBody {
        public string username,password,save,code,ticket;
        public bool create;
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
    bool pending;
    int board,page;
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
            if(req.responseCode==401){auth="";hub=null;}
            yield break;
        }
        Reply data;
        try{data=JsonUtility.FromJson<Reply>(req.downloadHandler.text);}
        catch(System.ArgumentException){data=null;}
        if(data==null){status="ﺮﺒﺘﻌﻣﺎﻧ ﺦﺳﺎﭘ";yield break;}
        status="";
        switch(route){
            case "session":auth=data.token;Send("hub");break;
            case "hub":hub=data;page=0;break;
            case "save":hub.revision=data.revision;hub.save=body.save;status="ﺪﺷ ﻩﺮﯿﺧﺫ";break;
            case "friend":board=2;Send("hub");break;
            case "start":
                if(ready&&book&&tab==3)LaunchRace(data);
                break;
            case "finish":status=Digits(data.meters)+" ﺪﺷ ﺖﺒﺛ ﺮﺘﻣ";hub=null;break;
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
        var saved=JsonUtility.FromJson<Reply>(PlayerPrefs.GetString("localRival","{}"));
        if(saved==null||saved.seed==0)saved=new Reply{seed=19203};
        LaunchRace(saved);
    }
    void EndRace(){
        if(run.Track==null)return;
        var samples=run.Track.Samples;
        if(samples.Count>=5&&samples.Count<RaceTrack.Limit){
            if(!string.IsNullOrEmpty(sessionTicket)){
                Send("finish",new RequestBody{ticket=sessionTicket,trace=samples.ToArray()});
            }else if(race.trace==null||race.trace.Length==0||samples[samples.Count-1]/1000>race.trace[race.trace.Length-1]/1000){
                PlayerPrefs.SetString("localRival",JsonUtility.ToJson(new Reply{seed=run.Seed,trace=samples.ToArray()}));
                PlayerPrefs.Save();
            }
        }
        race=null;sessionTicket=null;
    }
    void Rival(){
        if(phantom!=null)phantom.Root.gameObject.SetActive(false);
        if(ready||!run.Alive||run.Track==null||race?.trace==null)return;
        float frame=(float)run.Track.Elapsed*5;
        int n=(int)frame;
        if(n>=race.trace.Length)return;
        int a=n==0?130:race.trace[n-1],b=race.trace[n];
        float f=frame-n,d=Mathf.Lerp(a/1000,b/1000,f)*.1f,z=d-(float)run.Distance;
        float x=Mathf.Lerp(RaceTrack.X(a),RaceTrack.X(b),f);
        if(z< -3||z>32||Mathf.Abs(z)<.5f&&Mathf.Abs(x-run.X)<.38f)return;
        if(phantom==null){
            phantom=new Cast("Ali",transform);
            var shader=Cast.Paint(Color.white);shader.SetFloat("_Ghost",1);
            foreach(var r in phantom.Root.GetComponentsInChildren<Renderer>(true)){
                r.sharedMaterial=shader;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }
        phantom.Root.gameObject.SetActive(true);
        phantom.Root.position=V(x,Course.Floor(d)+Mathf.Lerp(RaceTrack.Y(a),RaceTrack.Y(b),f),z);
        phantom.Root.rotation=Quaternion.Euler(0,180,0);
        phantom.Root.localScale=V(1,b%10==9?.51f:1,1);
        phantom.Sample(Motion.Phase(d*.21f,1)*(2f/3));
    }
    void LeagueView(float y,float height){
        if(pending){Letter(new Rect(27,y+30,347,55),status,17,honey);return;}
        if(string.IsNullOrEmpty(auth)){
            Letter(new Rect(20,y,360,32),"ﻦﯾﻼﻧﺁ ﺏﺎﺴﺣ",20,honey);
            Letter(new Rect(227,y+40,140,38),"ﯽﺴﯿﻠﮕﻧﺍ ﻡﺎﻧ",15,cream);
            loginName=GUI.TextField(new Rect(35,y+40,185,38),loginName,16,text);
            Letter(new Rect(227,y+87,140,38),"ﺭﻮﺒﻋ ﺰﻣﺭ",15,cream);
            pass=GUI.PasswordField(new Rect(35,y+87,185,38),pass,'*',64,text);
            for(int i=0;i<2;i++)if(Tile(new Rect(34+i*174,y+139,158,42),i==0?"ﺩﻭﺭﻭ":"ﺏﺎﺴﺣ ﺖﺧﺎﺳ",17,sea)){
                Send("session",new RequestBody{username=loginName.Trim(),password=pass,create=i==1});pass="";
            }
            if(Tile(new Rect(55,y+199,290,43),"ﻡﺩﻮﺧ ﺩﺭﻮﮐﺭ ﺎﺑ ﻪﻘﺑﺎﺴﻣ",17,red))Practice();
        }else if(hub==null){
            if(Tile(new Rect(60,y+40,280,48),"ﯽﻧﺎﺳﺭﺯﻭﺭ‌ﻪﺑ",17,sea))Send("hub");
            if(Tile(new Rect(60,y+106,280,48),"ﺏﺎﺴﺣ ﺯﺍ ﺝﻭﺮﺧ",16,red)){auth="";status="";}
        }else if(confirm!=""){
            Letter(new Rect(20,y+26,360,58),confirm=="up"?"؟ﯼﺮﺑﺍ ﻩﺮﯿﺧﺫ ﯽﻨﯾﺰﮕﯾﺎﺟ":"؟ﯽﺷﻮﮔ ﺖﻓﺮﺸﯿﭘ ﯽﻨﯾﺰﮕﯾﺎﺟ",18,honey);
            if(Tile(new Rect(35,y+99,150,46),"ﺪﯿﯾﺄﺗ",17,red)){
                if(confirm=="up")Send("save",new RequestBody{revision=hub.revision,save=SnapshotText()});
                else DownloadSave();
                confirm="";
            }
            if(Tile(new Rect(210,y+99,150,46),"ﻮﻐﻟ",17,sea))confirm="";
        }else{
            Letter(new Rect(26,y,200,34),hub.code+"   ﻦﻣ ﺪﮐ",17,honey);
            if(Tile(new Rect(237,y,120,31),"ﯼﺯﺎﺳ‌ﻩﺯﺎﺗ",13,sea))Send("hub");
            string[] headings={"ﯽﮕﺘﻔﻫ","ﯽﻧﺎﻬﺟ","ﻥﺎﺘﺳﻭﺩ","ﺏﺎﺴﺣ"};
            for(int i=0;i<4;i++)if(Tile(new Rect(24+i*89,y+43,84,33),headings[i],14,board==i?red:sea)){board=i;page=0;status="";}
            if(board==3){
                if(Tile(new Rect(37,y+95,150,40),"ﯼﺮﺑﺍ ﻩﺮﯿﺧﺫ",15,sea))confirm="up";
                if(!string.IsNullOrEmpty(hub.save)&&Tile(new Rect(209,y+95,150,40),"ﯽﺑﺎﯾﺯﺎﺑ",15,sea))confirm="down";
                if(Tile(new Rect(75,y+152,250,42),"ﺏﺎﺴﺣ ﺯﺍ ﺝﻭﺮﺧ",16,red)){auth="";hub=null;status="";}
            }else{
                float start=y+88;
                if(board==2){
                    friendCode=GUI.TextField(new Rect(32,start,170,34),friendCode,12,text);
                    if(Tile(new Rect(210,start,155,33),"ﺪﮐ ﺎﺑ ﻥﺩﻭﺰﻓﺍ",14,sea))Send("friend",new RequestBody{code=friendCode});
                    start+=45;
                }
                var rows=board==0?hub.weekly:board==1?hub.overall:hub.friends;
                int visible=Mathf.Clamp((int)((height-(start-y)-88)/39),1,6);
                if(rows.Length==0)Letter(new Rect(27,start,340,36),"ﻩﺪﺸﻧ ﺖﺒﺛ ﯼﺩﺭﻮﮐﺭ ﺯﻮﻨﻫ",15,cream);
                for(int j=0;j<visible&&page+j<rows.Length;j++){
                    var row=rows[page+j];
                    string label=row.code+"    "+Digits(row.meters)+" ﺮﺘﻣ";
                    Rect r=new Rect(30,start+j*39,336,32);
                    if(board==1)Letter(r,label,15,cream);
                    else if(Tile(r,label+"    •   ﺖﺑﺎﻗﺭ",14,sea))Send("start",new RequestBody{code=row.code});
                }
                if(Tile(new Rect(30,y+height-78,205,38),"ﯽﮕﺘﻔﻫ ﻪﻘﺑﺎﺴﻣ",16,red))Send("start",new RequestBody{code=""});
                if(rows.Length>visible&&Tile(new Rect(247,y+height-78,115,38),"ﯼﺪﻌﺑ",15,sea))
                    page=page+visible<rows.Length?page+visible:0;
            }
        }
        Letter(new Rect(18,y+height-33,364,31),status,14,honey);
    }
}
}
