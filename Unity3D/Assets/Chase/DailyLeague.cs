using UnityEngine;
namespace Tehran {
public sealed partial class ChaseGame {
    Reply dailyBoard;
    string dailyCode="",rankReceipt="";
    bool onlyFriends;
    void OpenDaily(){
        ClosePanel();OpenBook(3);board=5;page=0;status="";
        dailyBoard=null;
        if(!string.IsNullOrEmpty(auth))Send(hub==null?"hub":"daily");
    }
    void StartDaily(bool practice){
        string code=RankedInvite.Parse(dailyBoard.day,dailyCode);
        if(code==null){status="ﺖﺳﺍ ﯽﻀﻘﻨﻣ ﺎﯾ ﻩﺎﺒﺘﺷﺍ ﺪﮐ";return;}
        Send("daily/start",new RequestBody{day=dailyBoard.day,practice=practice,code=code});
    }
    void SubmitDaily(){
        rematch=new Reply{seed=race.seed,trace=race.trace,ranked=true};
        if(compared)ghostMargin=(int)run.Distance-race.trace[race.trace.Length-1]/10000;
        if(string.IsNullOrEmpty(sessionTicket))rankReceipt="ﺩﺍﺯﺁ ﻦﯾﺮﻤﺗ";
        else{
            rankReceipt="ﯽﺳﺭﺮﺑ ﻝﺎﺣ ﺭﺩ";
            dailyBoard=null;
            Send("daily/finish",new RequestBody{ticket=sessionTicket,ticks=run.RankTicks,moves=run.RankMoves.ToArray()});
        }
        race=null;sessionTicket=null;
    }
    void DailyView(float y,float height){
        if(dailyBoard==null){
            if(Tile(new Rect(45,y+121,310,47),"ﺯﻭﺮﻣﺍ ﻝﻭﺪﺟ ﺖﻓﺎﯾﺭﺩ",17,sea))Send("daily");
            return;
        }
        var d=dailyBoard;
        string place=d.dailyRank>0?"#"+Digits(d.dailyRank)+"    "+Digits(d.meters)+" "+"ﺮﺘﻣ":"ﯼﺭﺍﺪﻧ ﻪﺒﺗﺭ ﺯﻮﻨﻫ";
        PaperText(new Rect(28,y+83,344,33),place+"   •   "+Digits(3-d.attempts)+" "+"ﻩﺪﻧﺎﻣ ﺖﺻﺮﻓ",16,honey);
        var rows=(onlyFriends?d.friends:d.daily)??System.Array.Empty<BoardRow>();
        if(Tile(new Rect(30,y+119,163,38),onlyFriends?"ﺮﺗﺮﺑ ﺮﻔﻧ ﻩﺩ ﺶﯾﺎﻤﻧ":"ﻥﺎﺘﺳﻭﺩ ﻂﻘﻓ",15,sea)){
            onlyFriends=!onlyFriends;page=0;return;
        }
        if(Tile(new Rect(203,y+119,165,38),"ﺖﺑﺎﻗﺭ ﻪﺑ ﺕﻮﻋﺩ",15,sea)){
            if(d.meters>0&&d.dailyRank>0){
                string code=RankedInvite.Create(d.day,d.code);
                ShareCode(code,"دمپایی پرنده • توی مسابقه آنلاین امروز با سایه‌ام مسابقه بده!\n"+code);
                status="ﺪﺷ ﯽﭙﮐ ﺕﻮﻋﺩ ﺪﮐ";
            }else status="ﻦﮐ ﺖﺒﺛ ﺮﺒﺘﻌﻣ ﺩﺭﻮﮐﺭ ﮏﯾ ﻝﻭﺍ";
        }
        int count=Mathf.Clamp((int)((height-355)/40),1,4);
        if(rows.Length==0)PaperText(new Rect(30,y+173,340,36),"ﻩﺪﺸﻧ ﺖﺒﺛ ﯼﺩﺭﻮﮐﺭ ﺯﻮﻨﻫ",16,cream);
        for(int i=0;i<count&&page+i<rows.Length;i++){
            var row=rows[page+i];
            string label=Digits(page+i+1)+"   "+row.code+"    "+Digits(row.meters)+" "+"ﺮﺘﻣ"+"  •  "+"ﻪﯾﺎﺳ ﺏﺎﺨﺘﻧﺍ";
            if(Tile(new Rect(30,y+164+40*i,340,36),label,14,dailyCode==row.code?red:sea)){
                dailyCode=dailyCode==row.code?"":row.code;status="";GUI.FocusControl(null);
            }
        }
        float bottom=y+height;
        if(rows.Length>count&&Tile(new Rect(32,bottom-182,105,34),"ﯼﺪﻌﺑ",14,sea))
            page=page+count<rows.Length?page+count:0;
        PaperText(new Rect(140,bottom-183,228,35),"ﻝﻭﺪﺟ ﺯﺍ ﺏﺎﺨﺘﻧﺍ ﺎﯾ ﺕﻮﻋﺩ ﺪﮐ",14,honey);
        Round(new Rect(30,bottom-141,220,41),navy,11);
        dailyCode=GUI.TextField(new Rect(30,bottom-141,220,41),dailyCode,26,text);
        if(Tile(new Rect(258,bottom-141,110,41),"ﻪﯾﺎﺳ ﻥﻭﺪﺑ",15,sea)){dailyCode="";GUI.FocusControl(null);}
        if(Tile(new Rect(30,bottom-90,155,48),"ﻥﺎﮕﯾﺍﺭ ﻦﯾﺮﻤﺗ",16,sea))StartDaily(true);
        if(d.attempts<3){
            if(Tile(new Rect(193,bottom-90,175,48),"ﺭﺍﺩﻪﺒﺗﺭ ﻉﻭﺮﺷ",17,red))StartDaily(false);
        }else PaperText(new Rect(193,bottom-90,175,48),"ﺎﯿﺑ ﻩﺭﺎﺑﻭﺩ ﺍﺩﺮﻓ",15,honey);
        if(status=="")status="ﻥﺍﺮﻬﺗ ﺐﺷﻪﻤﯿﻧ ﺎﺗ • ﺖﺻﺮﻓ ﮏﯾ ﻉﻭﺮﺷ ﺮﻫ";
    }
}
}
