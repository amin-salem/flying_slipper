using UnityEngine;
namespace Tehran {
public sealed partial class ChaseGame {
    Locker locker;
    Transform cap,phones,visor,satchel;
    static readonly string[] runnerNames={"ﯽﻠﻋ","ﺵﺭﺁ","ﺎﻤﯿﻧ","ﻥﺎﯿﮐ","ﻡﺎﺳ"};
    static readonly int[] unlockLevels={1,1,3,1,4};
    int previewRunner,previewShirt;
    bool dressing,upgrades,newRecord;
    bool Panel=>book||dressing||upgrades||options||records;
    float entered,finished,noticeUntil;
    string notice;
    static readonly Color[] dyes={new Color32(246,102,19,255),new Color32(12,169,160,255),
        new Color32(198,24,51,255),new Color32(40,78,189,255),new Color32(92,36,137,255),new Color32(6,140,83,255),new Color32(27,42,76,255)};
    static readonly string[] styles={"ﯽﺠﻧﺭﺎﻧ","ﻩﺯﻭﺮﯿﻓ","ﺭﺎﻧﺍ","ﺩﺭﻮﺟﻻ","ﻪﺸﻔﻨﺑ","ﻭﺮﺳ","ﺐﺷ"};
    void LoadLocker(){
        locker=new Locker(PlayerPrefs.GetInt("purse"),PlayerPrefs.GetInt("owned",1),
            PlayerPrefs.GetInt("runner"),PlayerPrefs.GetInt("shirt"));
        // Arash shares the running skeleton. His cap is anchored to the head joint.
        cap=Group("Arash",ali["Head"],Vector3.zero);
        var blue=hat=Cast.Paint(navy);
        Oval(cap,blue,V(-.04f,.465f,.035f),V(.658f,.394f,.647f));
        Oval(cap,teal,V(-.04f,.394f,-.21f),V(.6f,.054f,.44f));
        Oval(cap,gold,V(-.04f,.666f,.035f),Vector3.one*.052f);
        Oval(cap,gold,V(-.04f,.484f,-.286f),V(.112f,.112f,.028f));
        phones=Group("Kian",ali["Head"],Vector3.zero);
        visor=Group("Sam",ali["Head"],Vector3.zero);
        var amberBand=Cast.Paint(new Color32(255,176,26,255));
        var foam=Cast.Paint(new Color32(34,32,63,255));
        for(int s=-1;s<=1;s+=2){
            Oval(phones,foam,V(s*.264f,.149f,.022f),V(.137f,.234f,.207f));
            Oval(phones,amberBand,V(s*.316f,.15f,.022f),V(.063f,.183f,.163f));
            Oval(phones,teal,V(s*.343f,.151f,.022f),V(.026f,.112f,.102f));
        }
        for(int j=0;j<16;j++){
            float a=(j+.5f)*Mathf.PI/16;
            Box(phones,amberBand,V(.302f*Mathf.Cos(a),.16f+.442f*Mathf.Sin(a),.018f),
                V(.044f,.095f,.089f)).localRotation=Quaternion.Euler(0,0,a*Mathf.Rad2Deg);
        }
        Oval(visor,teal,V(0,.389f,.012f),V(.72f,.164f,.72f));
        Oval(visor,amberBand,V(0,.402f,-.265f),V(.658f,.043f,.454f));
        Oval(visor,scarlet,V(0,.38f,.37f),V(.22f,.13f,.106f));
        satchel=Group("Nima",ali["Chest"],Vector3.zero);
        var canvas=Cast.Paint(new Color32(143,43,32,255));
        Oval(satchel,canvas,V(0,-.071f,.156f),V(.31f,.365f,.17f));
        Oval(satchel,amberBand,V(0,-.121f,.222f),V(.237f,.16f,.072f));
        Oval(satchel,teal,V(0,.01f,.226f),V(.102f,.105f,.034f));
        for(int s=-1;s<=1;s+=2)
            Oval(satchel,canvas,V(.113f*s,.008f,.016f),V(.049f,.22f,.254f));
        RestoreLook();
    }
    void SaveLocker(){
        string snapshot=JsonUtility.ToJson(journal);
        PlayerPrefs.SetString("season.v1",snapshot);
        PlayerPrefs.SetString("season.backup",snapshot);
        PlayerPrefs.SetInt("purse",locker.Balance);PlayerPrefs.SetInt("owned",locker.Owned);
        PlayerPrefs.SetInt("runner",locker.Runner);PlayerPrefs.SetInt("shirt",locker.Shirt);
        PlayerPrefs.Save();
    }
    void RestoreLook(){
        previewRunner=locker.Runner;previewShirt=locker.Shirt;Preview();
    }
    void Preview(){
        cap.gameObject.SetActive(previewRunner==1);satchel.gameObject.SetActive(previewRunner==2);
        phones.gameObject.SetActive(previewRunner==3);
        visor.gameObject.SetActive(previewRunner==4);
        hat.SetColor("_Tint",previewRunner==2?red:navy);
        int dye=previewShirt==0&&previewRunner!=0?previewRunner:previewShirt;
        bool silk=journal!=null&&journal.Wearing(previewRunner)&&!dressing;
        ali.Dress(silk?Color.Lerp(dyes[previewRunner],lagoon,.64f):dyes[dye],silk?9:dye,previewRunner);
    }
    void ClosePanel(){
        book=false;pass=confirm="";
        options=records=dressing=upgrades=false;
        noticeUntil=0;RestoreLook();if(journal!=null)PaintPair();
    }
    void Notify(bool success){
        notice=success?"ﺪﺷ ﻡﺎﺠﻧﺍ":"ﺖﺴﯿﻧ ﯽﻓﺎﮐ ﻪﮑﺳ";
        noticeUntil=Time.unscaledTime+1.25f;
        if(success&&clips[Cue.Coin])sounds.PlayOneShot(clips[Cue.Coin],.45f);
    }
    void Card(Rect r){
        Round(Shift(r,0,6),new Color(.025f,.045f,.11f,.86f),24);
        Round(r,honey,24);Round(new Rect(r.x+2,r.y+2,r.width-4,r.height-4),lagoon,22);
        Round(new Rect(r.x+5,r.y+5,r.width-10,r.height-10),navy,19);
        if(Event.current.type==EventType.Repaint&&inlay)
            GUI.DrawTexture(new Rect(r.x+12,r.y+12,r.width-24,r.height-24),inlay);
        Round(new Rect(r.center.x-33,r.y+2,66,3),cream,1.5f);
        for(int side=-1;side<=1;side+=2){
            float x=r.center.x+side*(r.width*.5f-9);
            for(int j=0;j<3;j++)
                EmblemAt(flowerStamp,x,r.center.y+(j-1)*r.height*.31f,12);
        }
    }
    void Purse(float x,float y){
        Wallet(new Rect(x,y,119,38),locker.Balance,0);
    }
    float pickedAt;
    bool RunnerCard(int id,float y){
        float x=26+id*71;
        bool selected=id==previewRunner;
        float jump=selected?4*Cinematics.Pulse(Time.unscaledTime-pickedAt,.25f):0;
        var r=new Rect(x,y-jump,64,76);
        bool pressed=GUI.Button(r,GUIContent.none,GUIStyle.none);
        if(Event.current.type!=EventType.Repaint)return pressed;
        Round(Shift(r,0,3),lagoon,14);
        Round(r,selected?honey:sea,14);
        Round(new Rect(x+2,r.y+2,60,72),selected?red:navy,12);
        var face=id==0?new Rect(241f/1774,603f/887,258f/1774,258f/887):
            new Rect((id-1)%2*.5f+.051f,id<3?.54f:.04f,.4f,.4f);
        GUI.DrawTextureWithTexCoords(new Rect(x+9,r.y+5,46,46),id==0?ali.PortraitAtlas:portraits,face);
        Letter(new Rect(x,r.y+49,64,24),runnerNames[id],14,cream);
        if(unlockLevels[id]>journal.Level){
            Round(new Rect(x-3,r.y-1,21,21),lagoon,10);
            Letter(new Rect(x-3,r.y-1,21,21),Digits(unlockLevels[id]),13,honey);
        }
        return pressed;
    }
    void Boutique(float top,float bottom){
        float lift=26*(1-Locker.Reveal(Time.unscaledTime-entered));
        float y=bottom-193+lift;
        if(dressing){
            var power=Run.Signature(previewRunner);
            Badge(new Rect(56,top+62,288,53),"",15);
            Letter(new Rect(62,top+63,276,24),runnerNames[previewRunner]+"   •   "+powerNames[(int)power],17,honey);
            Letter(new Rect(62,top+85,276,26),Digits(36-2*journal.Tier(previewRunner))+" ﻩﺭﺎﺑﻭﺩ ﮊﺭﺎﺷ ﯼﺍﺮﺑ ﻪﮑﺳ",14,cream);
            Prize((int)power,74,top+86,49);
            Card(new Rect(13,y-36,374,218));
            for(int i=0;i<Locker.Runners;i++){
                if(RunnerCard(i,y-25)){
                    pickedAt=Time.unscaledTime;
                    // All runners can be previewed, including locked ones.
                    previewRunner=i;Preview();noticeUntil=0;
                }
            }
            for(int i=0;i<Locker.Shirts;i++){
                var swatch=new Rect(25+51*i,y+63,45,40);
                if(GUI.Button(swatch,GUIContent.none,GUIStyle.none)){previewShirt=i;Preview();noticeUntil=0;}
                Round(swatch,previewShirt==i?honey:sea,15);
                Round(new Rect(swatch.x+3,swatch.y+3,39,34),dyes[i==0?previewRunner:i],13);
                Letter(Shift(swatch,0,1),i==0?"ﯽﻠﺻﺍ":styles[i],13,navy);
                Letter(swatch,i==0?"ﯽﻠﺻﺍ":styles[i],13,Color.white);
                if(!locker.Has(i))EmblemAt(coinStamp,swatch.xMax-4,swatch.y+3,16);
            }
            bool available=journal.Level>=unlockLevels[previewRunner];
            int cost=locker.Price(previewShirt);
            string label=cost==0?"ﺏﺎﺨﺘﻧﺍ":Digits(cost)+"  "+Labels.Coins+"  •  ﺪﯾﺮﺧ";
            if(!available)Badge(new Rect(26,y+117,167,47),Digits(unlockLevels[previewRunner])+" ﺢﻄﺳ ﻪﺑ ﺯﺎﯿﻧ",15);
            else if(Tile(new Rect(26,y+117,167,47),label,17,red)){
                if(locker.Equip(previewRunner,previewShirt)){SaveLocker();ClosePanel();Notify(true);}
                else Notify(false);
            }
            if(Tile(new Rect(207,y+117,166,47),"ﺎﻘﺗﺭﺍ",18,sea)){
                ClosePanel();upgrades=true;entered=Time.unscaledTime;
            }
        }else{
            float h=Mathf.Min(508,bottom-top-79);
            y=top+66+(bottom-top-79-h)*.5f+lift;
            Card(new Rect(13,y,374,h));
            Letter(new Rect(20,y+4,360,41),"ﺎﻫﺕﺭﺪﻗ ﯼﺎﻘﺗﺭﺍ",22,honey);
            float row=(h-108)/7;
            for(int i=0;i<7;i++){
                float a=y+46+i*row;
                if(i%2==0)Round(new Rect(23,a,354,row-1),lagoon,10);
                int count=progress[i],cost=Locker.Cost(count);
                Prize(i,344,a+.48f*row,Mathf.Min(row-3,46));
                Letter(new Rect(211,a,110,row),powerNames[i],15,tints[i]);
                Letter(new Rect(137,a,78,row-7),Digits(Run.Rank(count))+" ﺢﻄﺳ",14,cream);
                for(int j=0;j<3;j++)Round(new Rect(145+j*22,a+row-9,18,4),j<Run.Rank(count)?honey:sea,2);
                var r=new Rect(25,a+2,103,row-9);
                if(cost==0)Letter(r,"ﻞﻣﺎﮐ",17,honey);
                else if(Tile(r,Digits(cost)+" "+Labels.Coins,15,sea)){
                    bool ok=locker.Upgrade(progress,i);
                    if(ok){PlayerPrefs.SetInt("pickup."+(Power)i,progress[i]);SaveLocker();}
                    Notify(ok);
                }
            }
            if(Tile(new Rect(96,y+h-54,208,39),"ﺱﺎﺒﻟ ﺪﻤﮐ",18,red)){
                ClosePanel();dressing=true;entered=Time.unscaledTime;
            }
        }
    }
    void Results(float top,float bottom){
        bool pause=run.Paused;
        float elapsed=Time.unscaledTime-finished;
        float u=pause?1:Locker.Reveal(elapsed);
        float h=Mathf.Min(358,bottom-top-24),y=(bottom+top-h)*.5f+(1-u)*40;
        Round(new Rect(0,0,400,bottom+top),new Color(.01f,.03f,.12f,.4f*u),0);
        Card(new Rect(25,y,350,h));
        Letter(new Rect(33,y+9,334,47),pause?Labels.Pause:newRecord?"ﺪﯾﺪﺟ ﺩﺭﻮﮐﺭ":Labels.Lost,28,honey);
        Symbol(pause?0:1,64,y+32,51*u);
        Symbol(4,336,y+32,51*u);
        Round(new Rect(51,y+57,298,55),lagoon,18);
        float count=pause?1:Locker.Reveal(elapsed*.44f);
        Letter(new Rect(36,y+54,328,58),Digits(Mathf.RoundToInt(run.Score*count)),42,cream);
        Letter(new Rect(35,y+111,330,31),Digits(best)+" "+Labels.Best+"    •    "+Digits((int)run.Distance)+" ﺮﺘﻣ",17,cream);
        if(!pause&&run.Expanded){
            int goal=Season.GoalFor(locker.Runner);
            float fill=journal.trials[locker.Runner]/(float)goal;
            Round(new Rect(54,y+144,292,5),lagoon,2);
            if(fill>0)Round(new Rect(54,y+144,292*fill,5),honey,2);
        }
        Purse(141,y+153);
        Letter(new Rect(43,y+152,94,38),"+"+Digits(Mathf.RoundToInt((run.Coins+run.BranchCoins)*count)),19,honey);
        if(!pause&&elapsed<1.3f){
            for(int j=0;j<16;j++){
                float a=j*2.4f,life=elapsed/1.3f;
                Round(new Rect(196+Mathf.Sin(a)*life*211,y+157+Mathf.Cos(a)*life*161+life*life*93,7,9),
                    new Color(1,.75f,.21f,1-life),4);
            }
        }
        if(pause){
            if(Tile(new Rect(40,y+h-144,151,43),MobileProfile.All[preset].Label+" • ﺖﯿﻔﯿﮐ",15,sea)){
                ApplyProfile((preset+1)%3);PlayerPrefs.SetInt("graphics",preset);PlayerPrefs.Save();
            }
            if(Tile(new Rect(209,y+h-144,151,43),buzz?Labels.BuzzOn:Labels.BuzzOff,15,sea))ToggleBuzz();
        }else if(festivalPrize>0)Letter(new Rect(35,y+h-146,330,46),"ﻩﺭﺍﻮﻨﺸﺟ ﻩﺰﯾﺎﺟ  •  "+Digits(festivalPrize)+" ﻕﻭﺪﻨﺻ ﮏﯾ ﻭ ﻪﮑﺳ",16,honey);
        else if(run.Festival)Letter(new Rect(35,y+h-146,330,46),FestivalText(),16,honey);
        else if(compared)Letter(new Rect(35,y+h-146,330,46),ghostMargin==0?"ﯼﻭﺎﺴﻣ":Digits(Mathf.Abs(ghostMargin))+(ghostMargin>0?" ﺮﺗﻮﻠﺟ ﺮﺘﻣ":" ﺮﺗ ﺐﻘﻋ ﺮﺘﻣ"),17,honey);
        else if(newBoxes>0)Letter(new Rect(35,y+h-146,330,46),Digits(newBoxes)+" ﻥﺎﺸﻧ ﻭ ﺕﺭﺎﻬﻣ ﻕﻭﺪﻨﺻ",16,honey);
        else if(lastBonus>0)Letter(new Rect(35,y+h-146,330,46),Digits(journal.Level)+" ﺪﯾﺪﺟ ﺢﻄﺳ   •   ﻩﺰﯾﺎﺟ ﻕﻭﺪﻨﺻ",17,honey);
        else Letter(new Rect(35,y+h-146,330,46),Digits(run.Clears)+" ﻖﻓﻮﻣ ﺭﻮﺒﻋ    •    "+Digits(run.Near)+" ﯽﻟﺎﺧ ﺎﺟ",16,cream);
        if(Tile(new Rect(39,y+h-80,187,57),pause?Labels.Resume:rematch!=null?"ﺐﯿﻗﺭ ﺎﺑ ﻦﯾﺮﻤﺗ":Labels.Retry,rematch!=null&&!pause?18:24,red)){
            if(!pause&&rematch!=null)race=rematch;
            Begin();return;
        }
        if(!pause&&rematch==null)Prize(8,68,y+h-52,36);
        if(Tile(new Rect(237,y+h-80,122,57),"ﻪﻧﺎﺧ",21,sea)){
            arrived=Time.unscaledTime;SaveLocker();StopAudio();HomeAudio();rematch=null;festivalMode=false;race=null;sessionTicket=null;run=new Run();ready=true;tracking=false;close=sparkle=-1;
            yard.gameObject.SetActive(true);Present();
        }
        Prize(7,259,y+h-52,34);
    }
    void Badge(Rect r,string value,int size){
        Round(Shift(r,0,3),new Color(.01f,.03f,.08f,.55f),17);
        Round(r,honey,17);
        Round(new Rect(r.x+1.6f,r.y+1.6f,r.width-3.2f,r.height-3.2f),navy,16);
        if(!string.IsNullOrEmpty(value))Letter(r,value,size,cream);
    }
}
}
