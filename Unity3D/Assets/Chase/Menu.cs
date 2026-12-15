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
        Round(new Rect(face.x+6,face.y+2,face.width-12,face.height*.3f),new Color(1,1,1,.13f),radius*.5f);
        Letter(Shift(r,0,2),label,size,new Color(0,0,0,.4f));Letter(r,label,size,cream);
        return clicked;
    }
    static string Digits(int n){
        var a=n.ToString(System.Globalization.CultureInfo.InvariantCulture).ToCharArray();
        for(int i=0;i<a.Length;i++)a[i]=(char)('۰'+a[i]-'0');
        return new string(a);
    }
    readonly Transform[] menuKeys=new Transform[3];
    // Rounded bevels in camera space with a gold lip and a deep blue base.
    static Mesh KeyMesh(float width,float height,Color face){
        var points=new System.Collections.Generic.List<Vector3>();
        var colors=new System.Collections.Generic.List<Color>();
        var triangles=new System.Collections.Generic.List<int>();
        const int steps=8,ring=steps*4;
        void Layer(float inset,float depth,Color shade){
            int start=points.Count;
            float radius=height*.36f-inset;
            for(int corner=0;corner<4;corner++){
                float x=(corner==0||corner==3?1:-1)*(width*.5f-height*.36f);
                float y=(corner<2?1:-1)*(height*.5f-height*.36f);
                for(int j=0;j<steps;j++){
                    float a=(corner+j/(steps-1f))*Mathf.PI*.5f;
                    points.Add(V(x+radius*Mathf.Cos(a),y+radius*Mathf.Sin(a),depth));
                    colors.Add(shade.linear);
                }
            }
            if(start==0)return;
            for(int j=0;j<ring;j++){
                int u=start+j,v=start+(j+1)%ring;
                triangles.AddRange(new[]{u-ring,u,v,v,v-ring,u-ring});
            }
        }
        Layer(2,9,navy);Layer(0,4,honey);Layer(1,1,honey);Layer(4,0,face);
        Layer(7,-3,face);Layer(10,-4,face);
        int last=points.Count-ring;
        for(int i=1;i<ring-1;i++)triangles.AddRange(new[]{last,last+i+1,last+i});
        var mesh=new Mesh{name="Porcelain key"};
        mesh.SetVertices(points);mesh.SetColors(colors);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();
        return mesh;
    }
    void BuildKeys(){
        var glaze=Cast.Paint(Color.white);glaze.SetFloat("_Metal",1);
        for(int i=0;i<3;i++){
            var key=menuKeys[i]=Group("Porcelain key",yard,Vector3.zero);
            key.gameObject.AddComponent<MeshFilter>().sharedMesh=i==0?KeyMesh(204,75,red):i==1?KeyMesh(78,63,sea):menuKeys[1].GetComponent<MeshFilter>().sharedMesh;
            var surface=key.gameObject.AddComponent<MeshRenderer>();
            surface.sharedMaterial=glaze;surface.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }
    static Rect KeyRect(int i,float bottom,float k){
        float y=bottom-86*k-11;
        return i==0?new Rect(98,y,204,75*k):new Rect(i==1?11:311,y+6*k,78,63*k);
    }
    void PositionKeys(){
        float unit=Screen.width/400f;
        float bottom=Screen.height/unit-Screen.safeArea.y/unit;
        float k=Mathf.Clamp((Screen.safeArea.height/unit-12)/760,.68f,1);
        float scale=.8f*2*Mathf.Tan(view.fieldOfView*Mathf.Deg2Rad*.5f)*unit/Screen.height;
        for(int i=0;i<3;i++){
            var key=menuKeys[i];
            key.gameObject.SetActive(!Panel);
            var center=KeyRect(i,bottom,k).center;
            key.position=view.ScreenToWorldPoint(V(center.x*unit,Screen.height-center.y*unit,.8f));
            key.rotation=view.transform.rotation;
            key.localScale=V(scale,scale*k,scale)*(i==0?1+.025f*Mathf.Sin(Time.time*3):1);
        }
    }
    bool MenuKey(Rect r,string value,int size){
        bool clicked=GUI.Button(r,GUIContent.none,GUIStyle.none);
        if(clicked&&tap&&fxOn)sounds.PlayOneShot(tap,.22f);
        if(Event.current.type==EventType.Repaint){
            Letter(Shift(r,0,2),value,size,navy);
            Letter(r,value,size,cream);
        }
        return clicked;
    }
    void DrawMenu(float top,float bottom){
        if(lettering==null)lettering=new GUIStyle{font=text.font,alignment=TextAnchor.MiddleCenter,wordWrap=false};
        float k=Mathf.Clamp((bottom-top)/760,.68f,1);
        if(Panel){
            if(!dressing)Round(new Rect(0,0,400,bottom+top),new Color(.01f,.025f,.09f,.43f),0);
            if(Tile(new Rect(14,top,111,41),"ﺖﺸﮔﺯﺎﺑ",17,sea)){ClosePanel();return;}
            Purse(267,top+2);
            if(book){JournalView(top,bottom);return;}
            if(dressing||upgrades){Boutique(top,bottom);return;}
        }
        if(!Panel&&Event.current.type==EventType.Repaint){
            var matrix=GUI.matrix;
            GUIUtility.RotateAroundPivot(-5+1.6f*Mathf.Sin(Time.time*2),new Vector2(200,top+74*k));
            GUI.DrawTexture(new Rect(41,top,326,145*k),crestStamp);
            EmblemAt(flowerStamp,75,top+71*k,28*k);
            EmblemAt(flowerStamp,332,top+71*k,28*k);
            Relief(new Rect(34,top+8*k,340,69*k),"ﯽﯾﺎﭙﻣﺩ",(int)(49*k),cream);
            Relief(new Rect(30,top+61*k,340,69*k),"ﻩﺪﻧﺮﭘ",(int)(53*k),honey);
            GUI.matrix=matrix;
        }
        if(records){
            float height=Mathf.Min(440,bottom-top-80),start=(top+bottom-height+55)*.5f;
            Card(new Rect(29,start,342,height));
            Letter(new Rect(36,start+6,328,44),Digits(best)+"   "+Labels.Best,25,honey);
            float row=(height-64)/Run.PowerCount;
            for(int i=0;i<Run.PowerCount;i++){
                float y=start+53+i*row;
                int n=progress[i],level=Run.Rank(n);
                Letter(new Rect(191,y,168,row),powerNames[i],18,tints[i]);
                Letter(new Rect(111,y,76,row),Digits(level)+"  ﺢﻄﺳ",16,cream);
                Letter(new Rect(38,y,73,row),Digits(n)+" / "+Digits(n<3?3:8),16,honey);
            }

            return;
        }
        if(options){
            float y=(bottom+top)*.5f-148;
            Card(new Rect(36,y,328,296));
            Letter(new Rect(48,y+7,304,42),"ﺕﺎﻤﯿﻈﻨﺗ",25,honey);
            if(Tile(new Rect(52,y+58,142,55),MobileProfile.All[preset].Label+" • ﺖﯿﻔﯿﮐ",16,sea)){
                ApplyProfile((preset+1)%3);PlayerPrefs.SetInt("graphics",preset);PlayerPrefs.Save();
            }
            if(Tile(new Rect(206,y+58,142,55),buzz?Labels.BuzzOn:Labels.BuzzOff,17,sea))ToggleBuzz();
            AudioToggle(49,y+134,"ﯽﻘﯿﺳﻮﻣ","scoreOn",ref scoreOn);
            AudioToggle(153,y+134,"ﻮﮕﺘﻔﮔ","dialogueOn",ref dialogueOn);
            AudioToggle(257,y+134,"ﺎﻫﺍﺪﺻ","fxOn",ref fxOn);
            BetaPanel(y+202);

            return;
        }
        Purse(267,top+150*k);
        if(Tile(new Rect(12,top+148*k,100,39),"ﺕﺎﻤﯿﻈﻨﺗ",16,sea)){options=true;return;}
        if(Tile(new Rect(127,top+148*k,126,39),"ﻩﺎﮕﺷﺎﺑ",17,red)){book=true;tab=0;return;}
        if(journal.boxes>0||!journal.Taken(0))EmblemAt(flowerStamp,247,top+149*k,22+2*Mathf.Sin(Time.time*4));
        if(MenuKey(KeyRect(0,bottom,k),Labels.Play,(int)(40*k)))Begin();
        if(MenuKey(KeyRect(1,bottom,k),"",16)){dressing=true;entered=Time.unscaledTime;}
        Icon(KeyRect(1,bottom,k),false);Icon(KeyRect(2,bottom,k),true);
        if(MenuKey(KeyRect(2,bottom,k),"",17))records=true;
    }
    void ToggleBuzz(){
        buzz=!buzz;PlayerPrefs.SetInt("buzz",buzz?1:0);PlayerPrefs.Save();
    }
}
}
