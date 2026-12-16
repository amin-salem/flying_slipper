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
    Texture2D menuArt;
    void Surface(int id,Rect r,float edge=0){
        if(Event.current.type!=EventType.Repaint)return;
        float x=id%6/6f,y=1-id/6*.5f;
        void Slice(Rect target,float u,float v,float w,float h){
            GUI.DrawTextureWithTexCoords(target,menuArt,new Rect(x+u/6,y-(v+h)*.5f,w/6,h*.5f));
        }
        if(edge==0){Slice(r,.006f,.006f,.988f,.988f);return;}
        float e=Mathf.Min(edge,Mathf.Min(r.width,r.height)*.49f);
        for(int i=0;i<3;i++)for(int j=0;j<3;j++)
            Slice(new Rect(i==0?r.x:i==1?r.x+e:r.xMax-e,j==0?r.y:j==1?r.y+e:r.yMax-e,
                    i==1?r.width-2*e:e,j==1?r.height-2*e:e),
                i==0?.003f:i==1?.15f:.85f,j==0?.003f:j==1?.15f:.85f,
                i==1?.7f:.147f,j==1?.7f:.147f);
    }
    void Pill(Rect r){
        float e=r.height/2;
        Round(Shift(r,0,4),navy,e);
        Round(r,new Color32(121,204,229,255),e);
        Surface(9,new Rect(r.x+1,r.y+1,r.width-2,r.height-2),e);
    }
    void Letter(Rect r,string value,int size,Color color){
        if(Event.current.type!=EventType.Repaint||string.IsNullOrEmpty(value))return;
        var saved=GUI.matrix;
        float k=Mathf.Clamp(Screen.width/400f,1,4);
        GUI.matrix=saved*Matrix4x4.Scale(new Vector3(1/k,1/k,1));
        lettering.fontSize=Mathf.RoundToInt(size*k);
        lettering.normal.textColor=color;
        var content=new GUIContent(value);
        float width=lettering.CalcSize(content).x;
        if(width>r.width*k)lettering.fontSize=Mathf.Max(1,Mathf.FloorToInt(lettering.fontSize*r.width*k/width));
        GUI.Label(new Rect(r.x*k,r.y*k,r.width*k,r.height*k),content,lettering);
        GUI.matrix=saved;
    }
    void Right(Rect r,string value,int size,Color color){
        lettering.alignment=TextAnchor.MiddleRight;
        Letter(r,value,size,color);
        lettering.alignment=TextAnchor.MiddleCenter;
    }
    void Meter(Rect r,float fill){
        Round(r,new Color32(204,214,210,255),4);
        float w=r.width*Mathf.Clamp01(fill);
        if(w>0)Round(new Rect(r.xMax-w,r.y,w,r.height),new Color32(0,163,150,255),4);
    }
    void Ribbon(Rect r,int icon,string title,string hint){
        Surface(10,r,16);
        Symbol(icon,r.xMax-44,r.center.y,Mathf.Min(76,r.height-8));
        Right(new Rect(r.x+9,r.center.y-34,r.width-100,38),title,21,new Color32(255,224,140,255));
        Right(new Rect(r.x+9,r.center.y+3,r.width-100,31),hint,14,Color.white);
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
        if(primary){
            float radius=Mathf.Min(23,r.height*.38f);
            Round(Shift(r,0,pressed?3:8),new Color32(98,44,22,255),radius);
            Round(Shift(r,0,pressed?2:5),new Color32(188,82,15,255),radius);
            Round(r,new Color32(255,246,172,255),radius);
            Surface(7,new Rect(r.x+2,r.y+4,r.width-4,r.height-6),radius-2);
            Letter(Shift(r,0,1.5f),label,size,cream);
        }else{
            Round(Shift(r,0,3),new Color32(0,74,86,255),12);
            Surface(8,r,12);
        }
        Letter(r,label,size,primary?new Color32(80,36,8,255):Color.white);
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
    bool ToggleRow(float y,float height,string label,bool active){
        var r=new Rect(34,y,332,height);
        Right(r,label,17,navy);
        Round(new Rect(34,r.center.y-15,52,30),active?new Color32(0,131,123,255):new Color32(119,137,151,255),15);
        Round(new Rect(active?59:37,r.center.y-12,24,24),Color.white,12);
        Round(new Rect(34,r.yMax-1,332,1),paperRow,0);
        return GUI.Button(r,GUIContent.none,GUIStyle.none);
    }
    bool Segment(Rect r,string title,bool active){
        if(active)return Tile(r,title,15,sea);
        Letter(r,title,15,navy);
        return GUI.Button(r,GUIContent.none,GUIStyle.none);
    }
    void Symbol(int index,float x,float y,float size){
        if(Event.current.type!=EventType.Repaint||size<=0)return;
        GUI.DrawTextureWithTexCoords(new Rect(x-size/2,y-size/2,size,size),symbolArt,
            new Rect((index%3)/3f,(2-index/3)/3f,1f/3,1f/3));
    }
    bool sensitive,stableCamera,privacyPage;
    void SettingsPanel(float top,float bottom){
        float y=top+66,h=Mathf.Min(674,bottom-y-14);
        if(privacyPage){
            Card(new Rect(16,y,368,stats==null?243:467));
            Ribbon(new Rect(34,y+16,332,106),4,"ﯽﺻﻮﺼﺧ ﻢﯾﺮﺣ","ﻝﺎﺳﺭﺍ ﻥﻭﺪﺑ ،ﯽﺷﻮﮔ ﯼﻭﺭ ﻂﻘﻓ");
            BetaPanel(y+139);return;
        }
        Card(new Rect(16,y,368,h));
        float row=(h-294)/8;
        Right(new Rect(35,y+6,330,34),"ﺮﯾﻮﺼﺗ",17,sea);
        Round(new Rect(34,y+41,332,53),paperRow,14);
        for(int i=0;i<3;i++)
            if(Segment(new Rect(256-i*109,y+44,106,45),MobileProfile.All[i].Label,preset==i)){
                ApplyProfile(i);PlayerPrefs.SetInt("graphics",preset);PlayerPrefs.Save();
            }
        Round(new Rect(34,y+101,332,53),paperRow,14);
        for(int i=0;i<2;i++)
            if(Segment(new Rect(202-i*164,y+104,160,45),i==0?"ﻢﯾﺮﻓ ۶۰ ﻥﺍﻭﺭ":"ﻢﯾﺮﻓ ۳۰ ﻑﺮﺼﻣ‌ﻢﮐ",saver==(i==1))){
                saver=i==1;PlayerPrefs.SetInt("eco30",saver?1:0);PlayerPrefs.Save();
            }
        Right(new Rect(35,y+155,330,34),"ﺍﺪﺻ",17,sea);
        float a=y+188;
        AudioToggle(row,a,"ﯽﻘﯿﺳﻮﻣ","scoreOn",ref scoreOn);
        AudioToggle(row,a+row,"ﻂﯿﺤﻣ ﯼﺍﺪﺻ","ambientOn",ref ambientOn);
        if(recordedLines.Count>0)AudioToggle(row,a+row*2,"ﺭﺩﺎﻣ ﻭ ﺭﺪﭘ ﯼﺍﺪﺻ","dialogueOn",ref dialogueOn);
        else Right(new Rect(34,a+row*2,332,row),"ﺲﯾﻮﻧﺮﯾﺯ ﻂﻘﻓ  •  ﻮﮔﻭﺖﻔﮔ",15,sea);
        AudioToggle(row,a+row*3,"ﯽﺗﻮﺻ ﯼﺎﻫ‌ﻩﻮﻠﺟ","fxOn",ref fxOn);
        AudioToggle(row,a+row*4,"ﯽﺗﻮﺻ ﯼﺎﻤﻨﻫﺍﺭ","guideOn",ref guideOn);
        Right(new Rect(35,a+row*5,330,34),"ﯼﺯﺎﺑ ﻝﺮﺘﻨﮐ",17,sea);
        a+=34+row*5;
        if(ToggleRow(a,row,"ﯽﺷﻮﮔ ﺵﺯﺮﻟ",buzz))ToggleBuzz();
        if(ToggleRow(a+row,row,"ﻡﺍﺭﺁ ﻦﯿﺑﺭﻭﺩ",stableCamera)){
            stableCamera=!stableCamera;PlayerPrefs.SetInt("steady",stableCamera?1:0);PlayerPrefs.Save();
        }
        if(ToggleRow(a+row*2,row,"ﺱﺎﺴﺣ ﺲﻤﻟ",sensitive)){
            sensitive=!sensitive;PlayerPrefs.SetInt("quickSwipe",sensitive?1:0);PlayerPrefs.Save();
        }
        if(Tile(new Rect(34,y+h-62,160,44),"ﯽﺻﻮﺼﺧ ﻢﯾﺮﺣ",15,sea))privacyPage=true;
        if(Tile(new Rect(206,y+h-62,160,44),"ﯼﺯﺎﺑ ﯼﺎﻤﻨﻫﺍﺭ",15,sea)){help=true;helpStep=0;}
    }
    static readonly Color paperIvory=new Color32(255,246,221,255),paperRow=new Color32(235,231,207,255);
    void PaperText(Rect r,string value,int size,Color tone){
        Letter(r,value,size,tone==honey?new Color32(0,100,107,255):navy);
    }
    bool overview,help,exitQuestion,fromReport;
    int purchase=-1,helpStep;
    bool fitting;
    void MenuBack(){
        if(fitting){fitting=false;return;}
        if(clubPage!=ScreenPage.Closed){BackClub();return;}
        if(purchase>=0){purchase=-1;return;}
        if(help){help=false;return;}
        if(privacyPage){privacyPage=false;return;}
        if(confirm!=""){confirm="";return;}
        bool showReport=fromReport;
        ClosePanel();
        overview=showReport;
    }
    void Backdrop(float height){
        int n=locker.Runner-1;
        var uv=n<0?new Rect(0,0,1,1):new Rect((n%2)*.5f,n<2?.5f:0,.5f,.5f);
        var area=new Rect(0,0,400,height);
        GUI.DrawTextureWithTexCoords(area,n<0?poster:families,uv);
        Surface(11,area);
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
        Surface(10,new Rect(30,y+14,340,80),15);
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
    bool Shortcut(float x,float y,int symbol,string title){
        var r=new Rect(x,y,89,46);
        if(GUI.Button(r,GUIContent.none,GUIStyle.none)){
            if(tap&&fxOn)sounds.PlayOneShot(tap,.22f);
            return true;
        }
        Round(r,new Color32(100,185,203,255),23);
        Round(new Rect(x+1,y+1,87,44),new Color32(8,38,65,247),22);
        Symbol(symbol,x+69,y+23,30);
        Letter(new Rect(x+5,y,50,46),title,14,cream);
        return false;
    }
    void DrawMenu(float top,float bottom){
        float height=Mathf.Max(bottom,Screen.height*400f/Screen.width);
        if(Directing){EpisodeOverlay(top,bottom);return;}
        if(fitting){
            Badge(new Rect(87,top+6,226,47),runnerNames[previewRunner],21);
            Badge(new Rect(50,bottom-154,300,42),"ﯼﺯﺎﺑ ﺭﺩ ﺱﺎﺒﻟ ﺶﯾﺎﻤﻧﺶﯿﭘ",17);
            if(Tile(new Rect(55,bottom-92,290,60),"ﺎﻫﺱﺎﺒﻟ ﻪﺑ ﺖﺸﮔﺯﺎﺑ",21,red))fitting=false;
            return;
        }
        if(Panel){
            Round(new Rect(0,0,400,height),new Color32(0,35,56,255),0);
            Surface(10,new Rect(-200,-120,800,height+300));
            Surface(11,new Rect(0,-height*.85f,400,height*1.85f));
            top+=Mathf.Clamp((bottom-top)*.12f-78,0,32);
            Symbol(6,72,top+14,34);
            Right(new Rect(6,top-8,50,44),Digits(locker.Balance),16,honey);
            var back=new Rect(338,top-9,46,46);
            if(GUI.Button(back,GUIContent.none,GUIStyle.none)){MenuBack();return;}
            Pill(back);
            Letter(back,">",24,Color.white);
            string heading=purchase>=0?"ﺪﯾﺮﺧ":help?"ﺎﻤﻨﻫﺍﺭ":overview?"ﻪﻣﺎﻧﺭﺎﮐ":records?"ﺎﻫﺩﺭﻮﮐﺭ":dressing?dock[0]:
                upgrades?dock[1]:options?"ﺕﺎﻤﯿﻈﻨﺗ":travelPage?"ﺮﻔﺳ ﯼﺎﻫﺮﻬﻣ":chestPage?"ﻩﺰﯾﺎﺟ ﻕﻭﺪﻨﺻ":pages[tab];
            if(clubPage!=ScreenPage.Closed)heading=clubTitles[(int)clubPage];
            if(privacyPage)heading="ﯽﺻﻮﺼﺧ ﻢﯾﺮﺣ";
            if(book&&(tab==0||tab==4))heading=dock[2];
            if(book&&tab==1&&profilePage)heading="ﺕﺭﺎﻬﻣ";
            Letter(new Rect(99,top-7,222,48),heading,24,navy);
            Letter(new Rect(99,top-10,222,48),heading,24,Color.white);
            if(clubPage!=ScreenPage.Closed){ClubView(top,bottom);return;}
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
                Surface(10,new Rect(28,y+12,344,72),16);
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
        Backdrop(height);
        float span=bottom-top,head=top+6;
        Pill(new Rect(16,head,46,46));
        Symbol(0,39,head+23,37);
        if(GUI.Button(new Rect(16,head,46,46),GUIContent.none,GUIStyle.none)){options=true;return;}
        Pill(new Rect(108,head,108,46));
        Symbol(6,186,head+23,34);
        Letter(new Rect(114,head,53,46),Digits(locker.Balance),19,honey);
        Pill(new Rect(262,head,122,46));
        if(GUI.Button(new Rect(262,head,122,46),GUIContent.none,GUIStyle.none)){overview=true;return;}
        Symbol(4,353,head+23,39);
        Letter(new Rect(271,head+3,64,28),Digits(journal.Level)+"  ﺢﻄﺳ",15,Color.white);
        int levelBase=journal.Level-1;
        float xp=Mathf.Clamp01((journal.xp-100*levelBase*levelBase)/(100f*(2*levelBase+1)));
        Round(new Rect(277,head+31,52,5),navy,2);
        if(xp>0)Round(new Rect(329-52*xp,head+31,52*xp,5),new Color32(67,240,212,255),2);
        var layout=new MenuMetrics(span);float w=layout.Logo;
        GUI.DrawTexture(new Rect(200-w/2,top+layout.LogoY+2*Mathf.Sin(Time.unscaledTime*1.6f),w,w/2),titleArt);
        float dockH=layout.Dock,dockY=bottom-dockH;
        float playH=layout.Play,playY=top+layout.PlayY;
        var tag=new Rect(117,top+layout.RunnerY,166,48);
        if(GUI.Button(tag,GUIContent.none,GUIStyle.none)){dressing=true;entered=Time.unscaledTime;return;}
        Round(tag,new Color32(132,193,211,255),24);
        Round(new Rect(118,tag.y+1,164,46),new Color32(8,38,65,255),23);
        int slot=(int)Run.Signature(locker.Runner);
        Prize(slot,257,tag.center.y,33);
        Letter(new Rect(125,tag.y,113,48),powerNames[slot]+"  •  "+runnerNames[locker.Runner],16,Color.white);
        if(Shortcut(15,tag.y+1,7,"ﻩﺎﮕﺷﺎﺑ")){OpenClub(ScreenPage.Hub);return;}
        if(Shortcut(296,tag.y+1,1,"ﺯﻭﺭ ﺶﻟﺎﭼ")){OpenClub(ScreenPage.Daily);return;}
        var play=new Rect(56,playY,288,playH);
        if(Tile(play,"ﯼﺯﺎﺑ ﻉﻭﺮﺷ     ",27,red)){Begin();return;}
        for(int i=0;i<16;i++)Round(new Rect(256+i,play.center.y-10+i*.625f,1.1f,20-i*1.25f),new Color32(112,46,5,255),0);
        Round(new Rect(0,dockY+40,400,height-dockY-40),new Color32(6,35,66,255),0);
        Round(new Rect(0,dockY,400,dockH+40),new Color32(87,199,197,255),28);
        Round(new Rect(0,dockY+2,400,dockH+40),navy,28);
        Surface(9,new Rect(0,dockY+6,400,dockH+35),28);
        for(int i=0;i<4;i++){
            float x=341-i*94;
            if(GUI.Button(new Rect(x-47,dockY,94,dockH),GUIContent.none,GUIStyle.none)){
                entered=Time.unscaledTime;
                if(i==0)dressing=true;else if(i==1)upgrades=true;else OpenBook(i==2?0:3);
                return;
            }
            Symbol(dockArt[i],x,dockY+dockH*.38f,dockH*.54f);
            Letter(new Rect(x-47,dockY+dockH*.63f,94,26),dock[i],15,Color.white);
            if(i==2&&ClaimReady()){
                Round(new Rect(x+14,dockY+9,20,20),cream,10);
                Round(new Rect(x+15,dockY+10,18,18),red,9);
                Letter(new Rect(x+14,dockY+9,20,20),"!",13,cream);
            }
        }
    }
    bool ClaimReady(){
        for(int i=0;i<4;i++)if(!journal.Taken(i)&&journal.Current(i)>=journal.Goal(i))return true;
        return journal.boxes>0;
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
        Surface(5,new Rect(35,y+16,330,135));
        Prize(helpStep<3?3:4,200,y+78,100);
        Letter(new Rect(25,y+157,350,55),instructions[helpStep],17,navy);
        for(int i=0;i<instructions.Length;i++)Round(new Rect(248-21*i,y+214,10,10),i==helpStep?sea:honey,5);
        if(Tile(new Rect(70,y+237,260,41),helpStep==5?"ﻡﺪﯿﻤﻬﻓ":"ﯼﺪﻌﺑ",20,red)){
            if(++helpStep==6){help=false;helpStep=0;}
        }
        if(Tile(new Rect(70,y+284,260,40),"ﺕﺎﮐﺮﺣ ﻦﯾﺮﻤﺗ",17,sea))Teach(true);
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
        Surface(10,new Rect(29,y+14,342,80),16);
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
