using UnityEngine;
namespace Tehran {
public sealed partial class ChaseGame {
    Locker locker;
    Transform cap,phones,visor,satchel;
    static readonly string[] runnerNames={"ﯽﻠﻋ","ﺵﺭﺁ","ﺎﻤﯿﻧ","ﻥﺎﯿﮐ","ﻡﺎﺳ"};
    static readonly int[] unlockLevels={1,1,3,1,4};
    int previewRunner,previewShirt;
    bool dressing,upgrades,newRecord;
    bool Panel=>clubPage!=ScreenPage.Closed||overview||travelPage||chestPage||help||book||dressing||upgrades||options||records;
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
        var creamThread=Cast.Paint(cream);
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
        // Brim stitching, padded headband, bag straps and rear visor buckle.
        for(int j=-3;j<=3;j++){
            Oval(cap,creamThread,V(j*.051f,.393f,-.41f+.006f*j*j),V(.034f,.009f,.019f));
        }
        for(int side=-1;side<=1;side+=2){
            Oval(phones,amberBand,V(side*.36f,.15f,.022f),V(.04f,.144f,.137f));
            var strap=Box(satchel,canvas,V(side*.128f,.054f,-.072f),V(.05f,.046f,.285f));
            strap.localRotation=Quaternion.Euler(-14,0,side*9);
            Oval(visor,teal,V(side*.254f,.356f,.085f),V(.095f,.074f,.23f));
        }
        Box(visor,creamThread,V(0,.38f,.402f),V(.115f,.043f,.025f));
        // Distinct rear profiles stay visible throughout the chase.
        Oval(cap,creamThread,V(0,.449f,.337f),V(.19f,.065f,.027f));
        Box(cap,amberBand,V(.038f,.448f,.352f),V(.045f,.059f,.014f));
        Box(satchel,creamThread,V(0,-.078f,.292f),V(.123f,.068f,.012f)).localRotation=Quaternion.Euler(0,0,-13);
        for(int s=-1;s<=1;s+=2){
            Oval(phones,creamThread,V(s*.36f,.15f,.022f),V(.012f,.082f,.074f));
            var ribbon=Box(visor,scarlet,V(.056f*s,.313f,.40f),V(.052f,.175f,.021f));
            ribbon.localRotation=Quaternion.Euler(19,0,s*27);
        }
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
        hat.SetColor("_Tint",navy);
        foreach(var parent in parents)parent.FamilyLook(previewRunner);
        int dye=previewShirt==0&&previewRunner!=0?previewRunner:previewShirt;
        bool silk=journal!=null&&journal.Wearing(previewRunner)&&!dressing;
        ali.Dress(silk?Color.Lerp(dyes[previewRunner],lagoon,.64f):dyes[dye],silk?9:dye,previewRunner);
    }
    void ClosePanel(){
        fitting=false;
        if(Directing)ClearEpisode();
        clubPage=ScreenPage.Closed;privacyPage=false;purchase=-1;fromReport=overview=travelPage=chestPage=help=false;book=false;pass=confirm="";
        options=records=dressing=upgrades=false;
        noticeUntil=0;RestoreLook();if(journal!=null)PaintPair();
    }
    void Notify(bool success){
        notice=success?"ﺪﺷ ﻡﺎﺠﻧﺍ":"ﺖﺴﯿﻧ ﯽﻓﺎﮐ ﻪﮑﺳ";
        noticeUntil=Time.unscaledTime+1.25f;
        if(success&&clips[Cue.Coin])sounds.PlayOneShot(clips[Cue.Coin],.45f);
    }
    void Card(Rect r){
        Round(Shift(r,0,5),new Color32(161,106,56,255),24);
        Round(r,new Color32(255,218,132,255),24);
        Surface(6,new Rect(r.x+2,r.y+2,r.width-4,r.height-4),22);
    }
    void Purse(float x,float y){
        Wallet(new Rect(x,y,119,38),locker.Balance,0);
    }
    float pickedAt;
    void MenuFace(int id,float x,float y,float d){
        var r=new Rect(x-d/2,y-d/2,d,d);
        Round(Shift(r,0,3),new Color(.14f,.07f,.02f,.24f),d/2);
        Round(r,d>70?new Color32(255,230,150,255):Color.white,d/2);
        Surface(id,new Rect(r.x+2,r.y+2,d-4,d-4));
    }
    void Boutique(float top,float bottom){
        float y=top+66,h=Mathf.Min(dressing?604:704,bottom-y-14);
        Card(new Rect(16,y,368,h));
        if(dressing){
            int slot=(int)Run.Signature(previewRunner);
            float hero=h-392;
            Surface(5,new Rect(34,y+17,332,hero));
            float d=Mathf.Min(144,hero-49);
            MenuFace(previewRunner,200,y+17+(hero-36)*.5f,d+5*Cinematics.Pulse(Time.unscaledTime-pickedAt,.25f));
            Letter(new Rect(96,y+hero-20,208,37),runnerNames[previewRunner],22,navy);
            Letter(new Rect(96,y+hero-22,208,37),runnerNames[previewRunner],22,Color.white);
            Color dye=dyes[previewShirt==0?previewRunner:previewShirt];
            Round(new Rect(46,y+hero-47,62,54),Color.white,14);
            Round(new Rect(48,y+hero-45,58,50),dye,12);
            Symbol(5,77,y+hero-20,42);
            var look=new Rect(259,y+hero-40,94,44);
            Pill(look);Letter(look,"ﯼﺪﻌﺑﻪﺳ ﯼﺎﻤﻧ",14,cream);
            if(GUI.Button(look,GUIContent.none,GUIStyle.none)){
                fitting=true;pickedAt=Time.unscaledTime;Preview();return;
            }
            float a=y+hero+30;
            for(int i=0;i<Locker.Runners;i++){
                float x=336-i*68;
                var r=new Rect(x-30,a,60,90);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none)){
                    pickedAt=Time.unscaledTime;previewRunner=i;Preview();noticeUntil=0;
                }
                bool selected=i==previewRunner;
                if(selected)Round(r,sea,12);
                MenuFace(i,x,a+32,53);
                Letter(new Rect(x-30,a+60,60,28),runnerNames[i],15,selected?Color.white:navy);
                if(journal.Level<unlockLevels[i]){
                    Round(new Rect(x-29,a+2,23,23),navy,12);
                    Letter(new Rect(x-29,a+2,23,23),Digits(unlockLevels[i]),13,honey);
                }
            }
            Prize(slot,337,a+134,54);
            Right(new Rect(37,a+101,263,32),powerNames[slot],18,navy);
            Right(new Rect(37,a+132,263,28),"ﻩﺭﺎﺑﻭﺩ ﮊﺭﺎﺷ ﯼﺍﺮﺑ ﻪﮑﺳ  "+Digits(36-2*journal.Tier(previewRunner)),14,sea);
            Round(new Rect(35,a+166,330,1),paperRow,0);
            Right(new Rect(35,a+170,330,34),"ﯼﺯﺎﺑ ﺱﺎﺒﻟ",17,sea);
            for(int i=0;i<Locker.Shirts;i++){
                float x=344-48*i;
                var swatch=new Rect(x-24,a+205,48,48);
                if(GUI.Button(swatch,GUIContent.none,GUIStyle.none)){previewShirt=i;Preview();noticeUntil=0;}
                if(previewShirt==i)Round(new Rect(x-23,a+206,46,46),navy,23);
                Round(new Rect(x-21,a+208,42,42),Color.white,21);
                Round(new Rect(x-19,a+210,38,38),dyes[i==0?previewRunner:i],19);
                if(!locker.Has(i))Symbol(6,x+13,a+215,19);
            }
            bool available=journal.Level>=unlockLevels[previewRunner];
            int cost=locker.Price(previewShirt);
            string label=cost==0?runnerNames[previewRunner]+" ﺏﺎﺨﺘﻧﺍ":Digits(cost)+"  "+Labels.Coins+"  •  ﺪﯾﺮﺧ";
            var action=new Rect(43,y+h-87,314,55);
            if(!available)Letter(action,Digits(unlockLevels[previewRunner])+" ﺢﻄﺳ ﻪﺑ ﺯﺎﯿﻧ",19,navy);
            else if(Tile(action,label,21,red)){
                if(cost>0)purchase=7;else CompletePurchase(7);
            }
        }else{
            float banner=Mathf.Min(111,h*.16f);
            Ribbon(new Rect(34,y+17,332,banner),8,"ﺮﯿﺴﻣ ﯼﺎﻫ‌ﺕﺭﺪﻗ","ﻦﮐ ﺖﯾﻮﻘﺗ ﺍﺭ ﺎﻫ‌ﺕﺭﺪﻗ ﯼﺯﺎﺑ ﯼﺎﻫ‌ﻪﮑﺳ ﺎﺑ");
            float row=(h-banner-40)/7;
            for(int i=0;i<7;i++){
                float a=y+banner+26+i*row;
                int count=progress[i],cost=Locker.Cost(count),rank=Run.Rank(count);
                Prize(i,338,a+.48f*row,Mathf.Min(row-3,53));
                Right(new Rect(121,a,185,row*.41f),powerNames[i],17,navy);
                Right(new Rect(121,a+row*.36f,185,row*.36f),"۳ ﺯﺍ "+Digits(rank)+" ﺢﻄﺳ",14,sea);
                Meter(new Rect(121,a+row*.77f,185,8),rank/3f);
                var r=new Rect(34,a+row*.5f-23,77,45);
                if(cost==0)Letter(r,"ﻞﻣﺎﮐ",17,sea);
                else if(Tile(r,Digits(cost)+" "+Labels.Coins,14,sea))purchase=i;
                if(i<6)Round(new Rect(34,a+row-1,332,1),paperRow,0);
            }
        }
    }
    void Results(float top,float bottom){
        bool pause=run.Paused;
        float elapsed=Time.unscaledTime-finished;
        float u=pause?1:Locker.Reveal(elapsed);
        float h=Mathf.Min(pause?466:532,bottom-top-24),y=(bottom+top-h)*.5f+(1-u)*40;
        Round(new Rect(0,0,400,bottom+top),new Color(.01f,.03f,.12f,.4f*u),0);
        Card(new Rect(25,y,350,h));
        if(pause&&exitQuestion){
            Symbol(8,200,y+104,102);
            Letter(new Rect(35,y+166,330,50),"؟ﯼﻮﺷ ﺝﺭﺎﺧ ﺭﻭﺩ ﻦﯾﺍ ﺯﺍ",22,navy);
            if(Tile(new Rect(74,y+232,252,54),Labels.Resume,21,red)){exitQuestion=false;Begin();return;}
            if(Tile(new Rect(74,y+306,252,47),"ﻁﺎﯿﺣ ﻪﺑ ﺖﺸﮔﺯﺎﺑ",17,sea))GoHome();
            return;
        }
        Surface(10,new Rect(39,y+15,322,175),18);
        Symbol(pause?0:1,200,y+55,72*u);
        Letter(new Rect(33,y+89,334,40),pause?Labels.Pause:newRecord?"ﺪﯾﺪﺟ ﺩﺭﻮﮐﺭ":Labels.Lost,24,cream);
        float count=pause?1:Locker.Reveal(elapsed*.44f);
        Letter(new Rect(36,y+123,328,58),Digits(Mathf.RoundToInt(run.Score*count)),42,honey);
        PaperText(new Rect(35,y+197,330,31),Digits(best)+" "+Labels.Best+"    •    "+Digits((int)run.Distance)+" ﺮﺘﻣ",17,cream);
        if(!pause&&run.Expanded){
            int goal=Season.GoalFor(locker.Runner);
            float fill=journal.trials[locker.Runner]/(float)goal;
            Round(new Rect(54,y+234,292,5),lagoon,2);
            if(fill>0)Round(new Rect(54,y+234,292*fill,5),honey,2);
        }
        Purse(141,y+253);
        PaperText(new Rect(43,y+252,94,38),"+"+Digits(Mathf.RoundToInt((run.Coins+run.BranchCoins)*count)),19,honey);
        if(!pause&&elapsed<1.3f){
            for(int j=0;j<16;j++){
                float a=j*2.4f,life=elapsed/1.3f;
                Round(new Rect(196+Mathf.Sin(a)*life*211,y+157+Mathf.Cos(a)*life*161+life*life*93,7,9),
                    new Color(1,.75f,.21f,1-life),4);
            }
        }
        if(!pause){
            if(run.Ranked){
                if(Tile(new Rect(65,y+306,270,44),"ﻥﺎﺘﺳﻭﺩ ﺕﻮﻋﺩ ﻭ ﺯﻭﺮﻣﺍ ﻝﻭﺪﺟ",16,sea)&&!pending){GoHome();OpenDaily();return;}
            }else if(dailyRun){
                if(Tile(new Rect(65,y+306,270,44),"ﺖﺳﻭﺩ ﺕﻮﻋﺩ ﻭ ﺶﻟﺎﭼ",16,sea)){GoHome();OpenClub(ScreenPage.Daily);return;}
            }else if(story>=0){
                if(Tile(new Rect(65,y+306,270,44),"ﻪﻧﺎﺧ ﯼﺎﻫﻪﺼﻗ",16,sea)){GoHome();OpenClub(ScreenPage.Stories);return;}
            }else if(club.shortRuns>=5&&run.Distance<60){
                Letter(new Rect(45,y+306,310,44),"ﻭﺪﺑ ﺮﺘﻣ ۶۰ ﺮﺘﺸﯿﺑ ﺦﻧ ﯼﺍﺮﺑ",16,sea);
            }else if(CanShowSpot){
                bool subtle=stats!=null&&stats.variant==2;
                if(Tile(new Rect(subtle?83:53,y+306,subtle?234:294,44),"ﺦﻧ ۳  •  ﯼﺍﻪﯿﻧﺎﺛ ۵ ﯽﻓﺮﻌﻣ",subtle?14:16,sea)){
                    spotTime=Time.unscaledTime;spotDay=club.day;
                    if(stats!=null){stats.bonusViews++;SaveStats();}
                    return;
                }
            }else Letter(new Rect(45,y+306,310,44),Digits(threadDelta)+"  "+"ﺭﻭﺩ ﻦﯾﺍ ﯽﮕﻧﺭ ﺦﻧ",16,sea);
        }
        if(pause){
            if(Tile(new Rect(40,y+h-144,151,43),MobileProfile.All[preset].Label+" • ﺖﯿﻔﯿﮐ",15,sea)){
                ApplyProfile((preset+1)%3);PlayerPrefs.SetInt("graphics",preset);PlayerPrefs.Save();
            }
            if(Tile(new Rect(209,y+h-144,151,43),buzz?Labels.BuzzOn:Labels.BuzzOff,15,sea))ToggleBuzz();
        }else if(run.Ranked){
            string margin=compared?"   •   "+(ghostMargin==0?"ﯼﻭﺎﺴﻣ":Digits(Mathf.Abs(ghostMargin))+" "+(ghostMargin>0?"ﺮﺗﻮﻠﺟ ﺮﺘﻣ":"ﺮﺗﺐﻘﻋ ﺮﺘﻣ")):"";
            Letter(new Rect(35,y+h-146,330,46),rankReceipt+margin,16,sea);
        }else if(dailyRun||story>=0)Letter(new Rect(35,y+h-146,330,46),ClubResult(),17,sea);
        else if(festivalPrize>0)PaperText(new Rect(35,y+h-146,330,46),"ﻩﺭﺍﻮﻨﺸﺟ ﻩﺰﯾﺎﺟ  •  "+Digits(festivalPrize)+" ﻕﻭﺪﻨﺻ ﮏﯾ ﻭ ﻪﮑﺳ",16,honey);
        else if(run.Festival)PaperText(new Rect(35,y+h-146,330,46),FestivalText(),16,honey);
        else if(compared)PaperText(new Rect(35,y+h-146,330,46),ghostMargin==0?"ﯼﻭﺎﺴﻣ":Digits(Mathf.Abs(ghostMargin))+(ghostMargin>0?" ﺮﺗﻮﻠﺟ ﺮﺘﻣ":" ﺮﺗ ﺐﻘﻋ ﺮﺘﻣ"),17,honey);
        else if(newBoxes>0)PaperText(new Rect(35,y+h-146,330,46),Digits(newBoxes)+" ﻥﺎﺸﻧ ﻭ ﺕﺭﺎﻬﻣ ﻕﻭﺪﻨﺻ",16,honey);
        else if(lastBonus>0)PaperText(new Rect(35,y+h-146,330,46),Digits(journal.Level)+" ﺪﯾﺪﺟ ﺢﻄﺳ   •   ﻩﺰﯾﺎﺟ ﻕﻭﺪﻨﺻ",17,honey);
        else {
            int target=-1;
            for(int i=1;i<=3;i++)
                if(!journal.Taken(i)&&(target<0||journal.Current(i)*journal.Goal(target)>journal.Current(target)*journal.Goal(i)))target=i;
            if(target>=0){
                int left=journal.Goal(target)-journal.Current(target);
                string hint=left<=0?"ﻩﺰﯾﺎﺟ ﺖﻓﺎﯾﺭﺩ  •  "+dock[2]:
                    Digits(left)+"  •  "+tasks[target]+"  •  ﻩﺪﻧﺎﻣ";
                if(left<=0){
                    if(Tile(new Rect(74,y+h-143,252,37),hint,15,sea)){GoHome();OpenBook(0);return;}
                }else Letter(new Rect(35,y+h-146,330,46),hint,16,sea);
            }else Letter(new Rect(35,y+h-146,330,46),Digits(run.Clears)+" ﻖﻓﻮﻣ ﺭﻮﺒﻋ",16,sea);
        }
        if(Tile(new Rect(45,y+h-91,310,49),pause?Labels.Resume:run.Ranked?"ﻥﺎﮕﯾﺍﺭ ﻦﯾﺮﻤﺗ":dailyRun?"ﺩﺍﺯﺁ ﻦﯾﺮﻤﺗ":rematch!=null?"ﺐﯿﻗﺭ ﺎﺑ ﻦﯾﺮﻤﺗ":Labels.Retry,rematch!=null&&!pause?18:24,red)){
            if(!pause&&rematch!=null)race=rematch;
            Begin();return;
        }
        if(!pause&&rematch==null)Prize(8,84,y+h-67,36);
        if(Tile(new Rect(127,y+h-34,146,28),"ﻪﻧﺎﺧ",16,sea)){
            if(pause)exitQuestion=true;else GoHome();
        }
    }
    void GoHome(){
        story=-1;dailyRun=official=false;spotTime=-1;
        exitQuestion=false;arrived=Time.unscaledTime;SaveLocker();StopAudio();HomeAudio();
        rematch=null;festivalMode=false;race=null;sessionTicket=null;
        run=new Run();ready=true;tracking=false;close=sparkle=-1;
        yard.gameObject.SetActive(true);Present();
    }
    void Badge(Rect r,string value,int size){
        Round(Shift(r,0,3),new Color(.01f,.03f,.08f,.55f),17);
        Round(r,honey,17);
        Round(new Rect(r.x+1.6f,r.y+1.6f,r.width-3.2f,r.height-3.2f),navy,16);
        if(!string.IsNullOrEmpty(value))Letter(r,value,size,cream);
    }
}
}
