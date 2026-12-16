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
        float radius=r.height*.38f;
        Round(Shift(r,0,pressed?2:6),navy,radius);
        Round(r,honey,radius);
        var face=new Rect(r.x+3,r.y+3,r.width-6,r.height-6);
        Round(face,Color.Lerp(color,navy,.43f),radius-2);
        face.height-=pressed?1:4;
        Round(face,pressed?Color.Lerp(color,navy,.16f):color,radius-2);
        GUI.DrawTexture(new Rect(face.x+2,face.y+1,face.width-4,face.height-2),glaze);
        Letter(Shift(r,0,2),label,size,new Color(0,0,0,.4f));Letter(r,label,size,cream);
        return clicked;
    }
    static string Digits(int n){
        var a=n.ToString(System.Globalization.CultureInfo.InvariantCulture).ToCharArray();
        for(int i=0;i<a.Length;i++)a[i]=(char)('۰'+a[i]-'0');
        return new string(a);
    }
    float arrived,panelSince;
    int panelKey;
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
        Letter(new Rect(45,y+6,310,49),"ﺕﺎﻤﯿﻈﻨﺗ",27,honey);
        Symbol(0,66,y+31,47);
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
    void DrawMenu(float top,float bottom){
        if(lettering==null)lettering=new GUIStyle{font=text.font,alignment=TextAnchor.MiddleCenter,wordWrap=false};
        float k=Mathf.Clamp((bottom-top)/760,.68f,1);
        int key=book?1:options?2:dressing?3:upgrades?4:records?5:0;
        if(key!=panelKey){panelKey=key;panelSince=Time.unscaledTime;}
        if(Panel){
            if(!dressing)Round(new Rect(0,0,400,bottom+top),new Color(.01f,.025f,.09f,.43f),0);
            if(Tile(new Rect(14,top,111,41),"ﺖﺸﮔﺯﺎﺑ",17,sea)){ClosePanel();return;}
            Purse(267,top+2);
            float reveal=Locker.Reveal(Time.unscaledTime-panelSince);
            GUIUtility.ScaleAroundPivot(Vector2.one*(.92f+.08f*reveal),new Vector2(200,(bottom+top)/2));
            if(book){JournalView(top,bottom);return;}
            if(dressing||upgrades){Boutique(top,bottom);return;}
        }
        if(records){
            float height=Mathf.Min(440,bottom-top-80),start=(top+bottom-height+55)*.5f;
            Card(new Rect(29,start,342,height));
            Symbol(1,64,start+27,49);
            Letter(new Rect(36,start+6,328,44),Digits(best)+"   "+Labels.Best,25,honey);
            float row=(height-64)/Run.PowerCount;
            for(int i=0;i<Run.PowerCount;i++){
                float y=start+53+i*row;
                if(i%2==0)Round(new Rect(41,y+1,318,row-2),lagoon,12);
                int n=progress[i],level=Run.Rank(n);
                Prize(i,334,y+row*.5f,Mathf.Min(43,row-2));
                Letter(new Rect(188,y,129,row),powerNames[i],16,tints[i]);
                Letter(new Rect(111,y,76,row),Digits(level)+"  ﺢﻄﺳ",16,cream);
                Letter(new Rect(38,y,73,row),level==3?"ﻞﻣﺎﮐ":Digits(n)+" / "+Digits(n<3?3:8),16,honey);
            }

            return;
        }
        if(options){SettingsPanel(top,bottom);return;}
        float clock=Time.unscaledTime;
        Purse(268,top+3);
        if(Medallion(0,32,top+23,45)){options=true;return;}
        if(Tile(new Rect(69,top+4,104,37),Digits(journal.Level)+"   ﺢﻄﺳ",15,sea)){book=true;tab=1;profileRunner=locker.Runner;profilePage=true;return;}
        Symbol(4,77,top+20,46);
        float baseLevel=journal.Level-1;
        float xp=Mathf.Clamp01((journal.xp-100*baseLevel*baseLevel)/(100*(2*baseLevel+1)));
        Round(new Rect(98,top+34,62,4),navy,2);
        if(xp>0)Round(new Rect(98,top+34,62*xp,4),honey,2);
        if(Medallion(2,217,top+23,45)){upgrades=true;entered=clock;return;}
        // Keep the lower corners of the title between the two parents.
        float enter=Locker.Reveal(clock-arrived);
        float width=Mathf.Clamp((bottom-top)*.34f,170,286)*(.8f+.2f*enter);
        if(Event.current.type==EventType.Repaint){
            var matrix=GUI.matrix;
            GUIUtility.RotateAroundPivot(-2+1.3f*Mathf.Sin(clock*1.65f),new Vector2(200,top+110*k));
            GUI.DrawTexture(new Rect(200-width/2,top+47+2*Mathf.Sin(clock*2),width,width/2),titleArt);
            GUI.matrix=matrix;
        }
        float low=bottom-53*k-16+32*(1-enter);
        float badgeY=low-38*k-40;
        Badge(new Rect(118,badgeY,164,34),runnerNames[locker.Runner],17);
        Prize((int)Run.Signature(locker.Runner),138,badgeY+16,32);
        Symbol(5,262,badgeY+16,31);
        if(GUI.Button(new Rect(118,badgeY,164,34),GUIContent.none,GUIStyle.none)){dressing=true;entered=clock;return;}
        float middle=low-Mathf.Max(89,116*k);
        if(Medallion(3,40,middle,54,"ﻪﻧﺍﺯﻭﺭ")){book=true;tab=0;return;}
        if(journal.boxes>0||!journal.Taken(0)){
            Round(new Rect(53,middle-34,18,18),red,9);
            Letter(new Rect(53,middle-35,18,18),"!",15,cream);
        }
        if(Medallion(8,360,middle,54,"ﺎﻘﺗﺭﺍ")){upgrades=true;entered=clock;return;}
        if(Medallion(7,40,middle-82,54,"ﻩﺭﺍﻮﻨﺸﺟ")){book=true;tab=4;return;}
        if(Medallion(4,360,middle-82,54,"ﺖﺑﺎﻗﺭ")){book=true;tab=3;return;}
        float pulse=2*Mathf.Sin(3*clock);
        if(Event.current.type==EventType.Repaint){
            for(int j=0;j<5;j++){
                float phase=Mathf.Repeat(clock*.48f+j*.21f,1);
                float size=11*k*Mathf.Sin(phase*Mathf.PI);
                EmblemAt(flowerStamp,106+47*j,low-34*k-16*phase,size);
            }
        }
        Round(new Rect(85-pulse,low-42*k-pulse,230+pulse*2,88*k+pulse*2),new Color(1,.82f,.24f,.28f),38*k);
        if(Tile(new Rect(92,low-38*k,216,76*k),Labels.Play,(int)(39*k),red)){Begin();return;}
        EmblemAt(flowerStamp,118,low,21*k);
        EmblemAt(flowerStamp,282,low,21*k);
        if(Medallion(5,46,low-4,65,"ﺎﻫ ﻩﺪﻧﻭﺩ")){dressing=true;entered=clock;return;}
        if(Medallion(1,354,low-4,65,"ﺎﻫﺩﺭﻮﮐﺭ"))records=true;
    }
    void ToggleBuzz(){
        buzz=!buzz;PlayerPrefs.SetInt("buzz",buzz?1:0);PlayerPrefs.Save();
    }
}
}
