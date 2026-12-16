using UnityEngine;
namespace Tehran {
public sealed partial class ChaseGame {
    GUIStyle lettering;
    bool options,records;
    static readonly Color navy=new Color32(14,40,78,255),cream=new Color32(255,244,204,255),
        honey=new Color32(255,198,54,255),sea=new Color32(0,116,136,255),red=new Color32(226,60,35,255);
    static Rect Shift(Rect r,float x,float y)=>new Rect(r.x+x,r.y+y,r.width,r.height);
    static void Round(Rect r,Color color,float radius){
        GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,radius);
    }
    void Letter(Rect r,string value,int size,Color color){
        lettering.fontSize=size;lettering.normal.textColor=color;GUI.Label(r,value,lettering);
    }
    void Relief(Rect r,string value,int size,Color fill){
        for(int i=0;i<16;i++){
            float a=i*Mathf.PI/8;
            Letter(Shift(r,4*Mathf.Sin(a),4+5*Mathf.Cos(a)),value,size,navy);
        }
        Letter(Shift(r,0,3),value,size,new Color32(162,62,20,255));
        Letter(r,value,size,fill);
    }
    bool Tile(Rect r,string label,int size,Color color){
        bool clicked=GUI.Button(r,GUIContent.none,GUIStyle.none);
        if(clicked&&tap&&fxOn)sounds.PlayOneShot(tap,.22f);
        if(Event.current.type!=EventType.Repaint)return clicked;
        bool pressed=GUIUtility.hotControl!=0&&r.Contains(Event.current.mousePosition);
        if(pressed)r=Shift(r,0,3);
        bool primary=color==red;
        float radius=Mathf.Min(21,r.height*.34f);
        Round(Shift(r,0,pressed?1:4),primary?new Color32(167,74,16,255):navy,radius);
        Round(r,primary?new Color32(255,244,174,255):new Color32(56,178,180,255),radius);
        var face=new Rect(r.x+1.6f,r.y+1.6f,r.width-3.2f,r.height-3.2f);
        Round(face,primary?new Color32(241,147,19,255):lagoon,radius-1);
        face.height-=pressed?1:3;
        Round(face,primary?honey:color,radius-1);
        if(glaze)GUI.DrawTexture(face,glaze);
        Round(new Rect(face.x+radius,face.y+1,Mathf.Max(1,face.width-2*radius),2),new Color(1,1,1,.39f),1);
        Letter(Shift(r,0,-1),label,size,primary?new Color32(87,41,9,255):Color.white);
        return clicked;
    }
    static string Digits(int n){
        var a=n.ToString(System.Globalization.CultureInfo.InvariantCulture).ToCharArray();
        for(int i=0;i<a.Length;i++)a[i]=(char)('۰'+a[i]-'0');
        return new string(a);
    }
    float arrived;
    void Prize(int index,float x,float y,float size){
        if(Event.current.type==EventType.Repaint)
            GUI.DrawTextureWithTexCoords(new Rect(x-size/2,y-size/2,size,size),prizes,
                new Rect((index%3)/3f,(2-index/3)/3f,1f/3,1f/3));
    }
    void Switch(float x,float y,string title,bool active){
        var r=new Rect(x,y,94,44);
        Round(Shift(r,0,3),new Color(.01f,.03f,.07f,.8f),13);
        Round(r,active?sea:lagoon,13);
        Round(new Rect(x+6,y+14,29,17),active?honey:navy,9);
        Round(new Rect(x+(active?20:8),y+16,13,13),cream,7);
        Letter(new Rect(x+35,y,57,44),title,14,active?cream:Color.white);
    }
    void Symbol(int index,float x,float y,float size){
        if(Event.current.type!=EventType.Repaint||size<=0)return;
        GUI.DrawTextureWithTexCoords(new Rect(x-size/2,y-size/2,size,size),symbolArt,
            new Rect((index%3)/3f,(2-index/3)/3f,1f/3,1f/3));
    }
    bool Medallion(int index,float x,float y,float d,string caption=""){
        var r=new Rect(x-d/2,y-d/2,d,d);
        bool hasLabel=caption.Length>0;
        bool clicked=GUI.Button(new Rect(r.x,r.y,d,d+(hasLabel?12:0)),GUIContent.none,GUIStyle.none);
        if(clicked&&tap&&fxOn)sounds.PlayOneShot(tap,.22f);
        if(Event.current.type!=EventType.Repaint)return clicked;
        if(GUIUtility.hotControl!=0&&r.Contains(Event.current.mousePosition))y+=3;
        Round(new Rect(r.x,y-d/2+4,d,d),navy,d*.34f);
        Round(new Rect(r.x,y-d/2,d,d),honey,d*.34f);
        Round(new Rect(r.x+2,y-d/2+2,d-4,d-4),sea,d*.32f);
        Round(new Rect(r.x+4,y-d/2+4,d-8,d-8),navy,d*.31f);
        GUI.DrawTexture(new Rect(r.x+5,y-d/2+5,d-10,d-10),glaze);
        Symbol(index,x,y-(hasLabel?6:0),d*1.07f);
        if(hasLabel){
            Round(new Rect(x-d*.57f,y+d*.29f,d*1.14f,21),navy,9);
            Letter(new Rect(x-d*.58f,y+d*.26f,d*1.16f,22),caption,13,cream);
        }
        return clicked;
    }
    bool sensitive,stableCamera;
    void SettingsPanel(float top,float bottom){
        var saved=GUI.matrix;
        float scale=Mathf.Min(1,(bottom-top-65)/529);
        float y=(bottom+top+48-529*scale)/2;
        GUIUtility.ScaleAroundPivot(new Vector2(scale,scale),new Vector2(200,y));
        Card(new Rect(18,y,364,529));
        PaperText(new Rect(126,y+6,186,49),"ﺕﺎﻤﯿﻈﻨﺗ",27,honey);
        if(Tile(new Rect(34,y+10,87,38),"ﺎﻤﻨﻫﺍﺭ",15,sea)){help=true;helpStep=0;}
        void Row(float at,string label){
            Round(new Rect(42,y+at+15,316,2),lagoon,1);
            for(int s=-1;s<=1;s+=2)EmblemAt(flowerStamp,200+s*87,y+at+15,17);
            Round(new Rect(136,y+at,128,30),navy,10);
            Letter(new Rect(141,y+at,118,30),label,16,honey);
        }
        Row(53,"ﺮﯾﻮﺼﺗ ﺖﯿﻔﯿﮐ");
        for(int i=0;i<3;i++){
            if(Tile(new Rect(47+i*104,y+87,98,42),MobileProfile.All[i].Label,16,preset==i?red:sea)){
                ApplyProfile(i);PlayerPrefs.SetInt("graphics",preset);PlayerPrefs.Save();
            }
        }
        Row(144,"ﺵﺯﺮﻟ ﻭ ﺍﺪﺻ");
        AudioToggle(49,y+181,"ﯽﻘﯿﺳﻮﻣ","scoreOn",ref scoreOn);
        AudioToggle(153,y+181,"ﻮﮕﺘﻔﮔ","dialogueOn",ref dialogueOn);
        AudioToggle(257,y+181,"ﺎﻫ ﻩﻮﻠﺟ","fxOn",ref fxOn);
        AudioToggle(49,y+239,"ﻂﯿﺤﻣ","ambientOn",ref ambientOn);
        AudioToggle(153,y+239,"ﺎﻤﻨﻫﺍﺭ","guideOn",ref guideOn);
        if(GUI.Button(new Rect(257,y+239,94,44),GUIContent.none,GUIStyle.none))ToggleBuzz();
        Switch(257,y+239,"ﺵﺯﺮﻟ",buzz);
        if(Tile(new Rect(50,y+290,300,36),saver?"ﻢﯾﺮﻓ ۳۰ • ﯼﺮﺗﺎﺑ ﯽﯾﻮﺟ‌ﻪﻓﺮﺻ":"ﻢﯾﺮﻓ ۶۰ • ﻥﺍﻭﺭ ﺖﮐﺮﺣ",15,saver?sea:lagoon)){
            saver=!saver;PlayerPrefs.SetInt("eco30",saver?1:0);PlayerPrefs.Save();
        }
        if(Tile(new Rect(45,y+333,150,40),sensitive?"ﺱﺎﺴﺣ ﺲﻤﻟ":"ﯼﺩﺎﻋ ﺲﻤﻟ",15,sensitive?sea:lagoon)){
            sensitive=!sensitive;PlayerPrefs.SetInt("quickSwipe",sensitive?1:0);PlayerPrefs.Save();
        }
        if(Tile(new Rect(205,y+333,150,40),stableCamera?"ﻡﺍﺭﺁ ﻦﯿﺑﺭﻭﺩ":"ﺎﯾﻮﭘ ﻦﯿﺑﺭﻭﺩ",15,stableCamera?sea:lagoon)){
            stableCamera=!stableCamera;PlayerPrefs.SetInt("steady",stableCamera?1:0);PlayerPrefs.Save();
        }
        Row(385,"ﯽﺻﻮﺼﺧ ﻢﯾﺮﺣ");
        BetaPanel(y+425);
        GUI.matrix=saved;
    }
    static readonly Color paperIvory=new Color32(255,246,221,255),paperRow=new Color32(235,231,207,255);
    void PaperText(Rect r,string value,int size,Color tone){
        Letter(r,value,size,tone==honey?new Color32(0,100,107,255):navy);
    }
    bool overview,help,exitQuestion,fromReport;
    int purchase=-1,helpStep;
    void MenuBack(){
        if(purchase>=0){purchase=-1;return;}
        if(help){help=false;return;}
        if(confirm!=""){confirm="";return;}
        bool showReport=fromReport;
        ClosePanel();
        overview=showReport;
    }
    void Backdrop(float height){
        int n=locker.Runner-1;
        var uv=n<0?new Rect(0,0,1,1):new Rect((n%2)*.5f,n<2?.5f:0,.5f,.5f);
        var area=new Rect(0,0,400,height);
        // Keep the faces centered on extra-tall handsets without stretching them.
        float artHeight=Mathf.Clamp(height,690,830);
        Round(area,lagoon,0);
        area.y=(height-artHeight)*.55f;area.height=artHeight;
        if(area.y>0)Round(new Rect(0,0,400,area.y+1),new Color32(0,175,229,255),0);
        GUI.DrawTextureWithTexCoords(area,n<0?poster:families,uv);
        for(int i=0;i<16;i++)
            Round(new Rect(0,height*(.60f+i*.025f),400,height*.026f),new Color(.01f,.09f,.2f,i*.052f),0);
    }
    static readonly string[] dock={"ﺎﻫﻩﺪﻧﻭﺩ","ﺎﻘﺗﺭﺍ","ﺎﻫﺖﯾﺭﻮﻣﺄﻣ","ﺖﺑﺎﻗﺭ"};
    static readonly int[] dockArt={5,8,3,1};
    static readonly string[] routes={"ﺎﻫﺩﺭﻮﮐﺭ","ﺎﻫﻥﺎﺸﻧ ﻭ ﺕﺭﺎﻬﻣ","ﻦﻣ ﯼﺎﻫﻥﺎﺸﻧ","ﺮﻔﺳ ﯼﺎﻫﺮﻬﻣ","ﯽﯾﺎﭙﻣﺩ ﻪﻋﻮﻤﺠﻣ","ﻩﺰﯾﺎﺟ ﻕﻭﺪﻨﺻ"};
    static readonly int[] routeArt={1,4,3,7,5,6};
    void OpenBook(int n,bool details=false){
        overview=false;book=true;tab=n;profilePage=details;profileRunner=locker.Runner;
    }
    void Report(float top,float bottom){
        float h=Mathf.Min(544,bottom-top-84),y=top+66;
        Card(new Rect(16,y,368,h));
        Round(new Rect(30,y+14,340,80),sea,15);
        Symbol(4,325,y+53,60);
        Letter(new Rect(39,y+18,238,38),Digits(journal.Level)+"  "+"ﺢﻄﺳ",23,honey);
        Letter(new Rect(39,y+54,238,31),Digits(journal.xp)+"  "+"ﻪﺑﺮﺠﺗ",16,cream);
        float row=(h-112)/6;
        for(int i=0;i<6;i++){
            var rect=new Rect(27,y+101+i*row,346,row);
            if(GUI.Button(rect,GUIContent.none,GUIStyle.none)){
                overview=false;fromReport=true;
                if(i==0)records=true;
                else if(i==3)travelPage=true;
                else if(i==5)chestPage=true;
                else OpenBook(i==4?2:1,i==1);
                return;
            }
            Symbol(routeArt[i],337,rect.center.y,Mathf.Min(51,row-6));
            Letter(new Rect(68,rect.y,236,row),routes[i],18,navy);
            Letter(new Rect(30,rect.y,44,row),i==5?Digits(journal.boxes):"<",19,sea);
            Round(new Rect(46,rect.yMax-1,307,1),paperRow,0);
        }
    }
    void DrawMenu(float top,float bottom){
        float height=Screen.height*400f/Screen.width;
        if(!dressing)Backdrop(height);
        if(Panel){
            if(!dressing||purchase>=0)Round(new Rect(0,0,400,height),new Color(.012f,.13f,.24f,.86f),0);
            Purse(14,top+3);
            if(Tile(new Rect(336,top,49,44),">",23,lagoon)){MenuBack();return;}
            string heading=purchase>=0?"ﺪﯾﺮﺧ":help?"ﺎﻤﻨﻫﺍﺭ":overview?"ﻪﻣﺎﻧﺭﺎﮐ":records?"ﺎﻫﺩﺭﻮﮐﺭ":dressing?dock[0]:
                upgrades?dock[1]:options?"ﺕﺎﻤﯿﻈﻨﺗ":travelPage?"ﺮﻔﺳ ﯼﺎﻫﺮﻬﻣ":chestPage?"ﻩﺰﯾﺎﺟ ﻕﻭﺪﻨﺻ":pages[tab];
            Badge(new Rect(140,top+1,183,43),heading,19);
            if(purchase>=0){PurchasePanel(top,bottom);return;}
            if(help){HelpPanel(top,bottom);return;}
            if(overview){Report(top,bottom);return;}
            if(travelPage||chestPage){Collection(top,bottom);return;}
            if(book){JournalView(top,bottom);return;}
            if(dressing||upgrades){Boutique(top,bottom);return;}
            if(options){SettingsPanel(top,bottom);return;}
            if(records){
                float h=Mathf.Min(532,bottom-top-80),y=top+65;
                Card(new Rect(16,y,368,h));
                Round(new Rect(28,y+12,344,72),sea,16);
                Symbol(1,329,y+48,54);
                Letter(new Rect(33,y+12,262,72),Digits(best)+"   "+Labels.Best,25,honey);
                float row=(h-102)/Run.PowerCount;
                for(int i=0;i<Run.PowerCount;i++){
                    float a=y+90+i*row;
                    int count=progress[i],level=Run.Rank(count);
                    Prize(i,334,a+row*.5f,Mathf.Min(47,row-4));
                    Letter(new Rect(176,a,130,row),powerNames[i],16,navy);
                    Letter(new Rect(40,a,125,row),level==3?"ﻞﻣﺎﮐ":Digits(count)+" / "+Digits(count<3?3:8),16,sea);
                }
            }
            return;
        }
        Purse(140,top+3);
        if(Medallion(0,39,top+23,46)){options=true;return;}
        if(Tile(new Rect(282,top+2,104,42),Digits(journal.Level)+"   "+"ﺢﻄﺳ",15,lagoon)){overview=true;return;}
        Symbol(4,290,top+21,39);
        int levelBase=journal.Level-1;
        float xp=Mathf.Clamp01((journal.xp-100*levelBase*levelBase)/(100f*(2*levelBase+1)));
        Round(new Rect(315,top+34,52*xp,4),new Color32(67,240,212,255),2);
        float w=Mathf.Min(284,(bottom-top)*.34f);
        GUI.DrawTexture(new Rect(200-w/2,top+56+2*Mathf.Sin(Time.unscaledTime*1.6f),w,w/2),titleArt);
        float dockY=bottom-92,playY=dockY-94;
        var tag=new Rect(94,playY-58,212,44);
        if(GUI.Button(tag,GUIContent.none,GUIStyle.none)){dressing=true;entered=Time.unscaledTime;return;}
        Badge(tag,"",16);
        int slot=(int)Run.Signature(locker.Runner);
        Prize(slot,282,tag.center.y,35);
        Letter(new Rect(105,tag.y,159,44),powerNames[slot]+"  •  "+runnerNames[locker.Runner],16,cream);
        if(Tile(new Rect(55,playY,290,72),"ﯼﺯﺎﺑ ﻉﻭﺮﺷ",30,red)){Begin();return;}
        Round(new Rect(0,dockY,400,height-dockY+24),new Color32(77,204,205,255),24);
        Round(new Rect(0,dockY+2,400,height-dockY+24),navy,24);
        for(int i=0;i<4;i++){
            float x=350-i*100;
            if(GUI.Button(new Rect(x-49,dockY,98,92),GUIContent.none,GUIStyle.none)){
                entered=Time.unscaledTime;
                if(i==0)dressing=true;else if(i==1)upgrades=true;else OpenBook(i==2?0:3);
                return;
            }
            Symbol(dockArt[i],x,dockY+34,55);
            Letter(new Rect(x-50,dockY+59,100,31),dock[i],15,cream);
            if(i==2&&(!journal.Taken(0)||journal.boxes>0)){
                Round(new Rect(x+15,dockY+8,19,19),red,10);
                Letter(new Rect(x+15,dockY+8,19,19),"!",13,cream);
            }
        }
    }
    bool travelPage,chestPage;
    void CompletePurchase(int slot){
        bool clothing=slot==7;
        bool success=clothing?journal.Level>=unlockLevels[previewRunner]&&locker.Equip(previewRunner,previewShirt):
            locker.Upgrade(progress,slot);
        purchase=-1;
        if(success){
            if(!clothing)PlayerPrefs.SetInt("pickup."+(Power)slot,progress[slot]);
            SaveLocker();
            if(clothing)ClosePanel();
        }
        Notify(success);
    }
    void PurchasePanel(float top,float bottom){
        float y=(bottom+top-310)*.5f;
        int cost=purchase==7?locker.Price(previewShirt):Locker.Cost(progress[purchase]);
        bool enough=locker.Balance>=cost;
        Card(new Rect(27,y,346,310));
        if(purchase==7)Symbol(5,200,y+56,90);else Prize(purchase,200,y+56,90);
        Letter(new Rect(35,y+105,330,38),purchase==7?styles[previewShirt]:powerNames[purchase],21,navy);
        Letter(new Rect(35,y+145,330,36),enough?Digits(cost)+"  "+Labels.Coins:"ﺖﺴﯿﻧ ﯽﻓﺎﮐ ﻪﮑﺳ",18,sea);
        if(Tile(new Rect(65,y+191,270,55),enough?"ﺪﯾﺮﺧ ﺪﯿﯾﺄﺗ":"ﺎﻫﺖﯾﺭﻮﻣﺄﻣ ﻥﺪﯾﺩ",20,red)){
            if(enough)CompletePurchase(purchase);else{ClosePanel();OpenBook(0);}
            return;
        }
        if(Tile(new Rect(137,y+258,126,37),"ﻑﺍﺮﺼﻧﺍ",15,sea))purchase=-1;
    }
    static readonly string[] instructions={"ﺶﮑﺑ ﺖﺳﺍﺭ ﺎﯾ ﭗﭼ ﻪﺑ","ﺶﮑﺑ ﻻﺎﺑ ﻪﺑ ﺵﺮﭘ ﯼﺍﺮﺑ","ﺶﮑﺑ ﻦﯿﯾﺎﭘ ﻪﺑ ﻥﺩﺭﻮﺧ ﺮﺳ ﯼﺍﺮﺑ","ﻦﮐ ﺩﺭ ﺵﺮﭘ ﺎﺑ ﺍﺭ ﻩﺎﺗﻮﮐ ﺏﺎﺗﺮﭘ","ﺮﭙﻧ ﺪﻨﻠﺑ ﺏﺎﺗﺮﭘ ﯼﺍﺮﺑ","ﻦﮐ ﺽﻮﻋ ﺍﺭ ﺕﺮﯿﺴﻣ ﯼﺮﯿﮔﻪﻧﺎﺸﻧ ﺯﺍ ﺪﻌﺑ"};
    void HelpPanel(float top,float bottom){
        float y=(top+bottom-335)*.5f;
        Card(new Rect(20,y,360,335));
        Round(new Rect(35,y+16,330,135),sea,20);
        Prize(helpStep<3?3:4,200,y+78,100);
        Letter(new Rect(25,y+157,350,55),instructions[helpStep],17,navy);
        for(int i=0;i<instructions.Length;i++)Round(new Rect(248-21*i,y+214,10,10),i==helpStep?sea:honey,5);
        if(Tile(new Rect(70,y+246,260,57),helpStep==5?"ﻡﺪﯿﻤﻬﻓ":"ﯼﺪﻌﺑ",20,red)){
            if(++helpStep==6){help=false;helpStep=0;}
        }
    }
    void Collection(float top,float bottom){
        float y=top+67;
        if(chestPage){
            Card(new Rect(22,y,356,328));
            Symbol(7,200,y+96,150);
            Letter(new Rect(28,y+180,344,46),Digits(journal.boxes)+"  "+"ﻕﻭﺪﻨﺻ",22,navy);
            if(Tile(new Rect(61,y+247,278,57),journal.boxes>0?"ﻕﻭﺪﻨﺻ ﻥﺩﺮﮐ ﺯﺎﺑ":dock[2],20,red)){
                chestPage=false;
                if(journal.boxes==0)OpenBook(0);
                else{int amount=journal.Open(Random.Range(0,100));PaintPair();Deposit(amount);OpenBook(2);}
            }
            return;
        }
        float h=Mathf.Min(508,bottom-y-10);
        Card(new Rect(15,y,370,h));
        Round(new Rect(29,y+14,342,80),sea,16);
        Symbol(7,327,y+52,62);
        Letter(new Rect(35,y+14,247,80),"ﻥﺍﺮﯾﺍ ﺭﺩ ﺮﻔﺳ",24,cream);
        float pitch=(h-168)/3;
        for(int i=0;i<stampNames.Length;i++){
            float x=313-i%3*113,a=y+109+i/3*pitch;
            bool found=(journal.stamps&(1<<i))!=0;
            Round(new Rect(x-52,a,104,pitch-7),found?new Color32(186,235,222,255):paperRow,13);
            if(found)EmblemAt(flowerStamp,x,a+pitch*.31f,Mathf.Min(52,pitch*.55f));
            else Letter(new Rect(x-48,a,96,pitch*.59f),"?",22,sea);
            Letter(new Rect(x-51,a+pitch*.55f,102,pitch*.36f),stampNames[i],14,navy);
        }
        Letter(new Rect(21,y+h-59,358,43),journal.travelFlags==3?"ﯽﺘﻓﺮﮔ ﺍﺭ ﺮﻔﺳ ﻕﻭﺪﻨﺻ":"ﺮﯿﮕﺑ ﻕﻭﺪﻨﺻ ﯼﺍﺮﺑ ﺍﺭ ﺩﺰﯾ ﻭ ﻥﺎﺷﺎﮐ ﺮﻬﻣ",16,sea);
    }
    void ToggleBuzz(){
        buzz=!buzz;PlayerPrefs.SetInt("buzz",buzz?1:0);PlayerPrefs.Save();
    }
}
}
