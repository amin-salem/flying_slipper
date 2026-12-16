using UnityEngine;
namespace Tehran {
public sealed partial class ChaseGame {
    Texture2D inlay,glaze,coinStamp,heartStamp,flowerStamp,crestStamp;
    AudioClip tap;
    float rewardStart=-10;
    string rewardTitle;
    static readonly Color lagoon=new Color32(9,65,88,255),coral=new Color32(251,77,52,255);
    // Bake gilded icons once. Transparency at the silhouette is filtered by mipmaps.
    static Texture2D StampTexture(int w,int h,System.Func<float,float,Color> paint){
        var pixels=new Color32[w*h];
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)
            pixels[y*w+x]=paint(2*(x+.5f)/w-1,2*(y+.5f)/h-1);
        var map=new Texture2D(w,h,TextureFormat.RGBA32,true);
        map.wrapMode=TextureWrapMode.Clamp;map.filterMode=FilterMode.Trilinear;
        map.SetPixels32(pixels);map.Apply(true,true);return map;
    }
    static Color Rosette(float x,float y){
        float r=Mathf.Sqrt(x*x+y*y),a=Mathf.Atan2(y,x);
        float petal=.79f+.19f*Mathf.Cos(8*a);
        if(r>petal)return Color.clear;
        if(r<.18f)return cream;
        if(r<.32f)return red;
        if(r>petal-.08f)return honey;
        return Color.Lerp(new Color32(222,99,16,255),cream,Mathf.Clamp01(.26f+.6f*y+.28f*Mathf.Cos(a*8)));
    }
    void BuildEnamel(){
        tap=Resources.Load<AudioClip>("Staged/sfx-click");
        // Eight-pointed tilework and a curved enamel reflection for the UI.
        inlay=StampTexture(448,448,(x,y)=>{
            float u=Mathf.Repeat(4*(x+y)+.5f,1)-.5f,v=Mathf.Repeat(4*(x-y)+.5f,1)-.5f;
            float d=Mathf.Max(Mathf.Abs(u),Mathf.Abs(v));
            float e=.7071f*(Mathf.Abs(u)+Mathf.Abs(v));
            float line=Mathf.Abs(Mathf.Min(d,e)-.29f);
            float rim=Mathf.Clamp01(1-10*(1-Mathf.Max(Mathf.Abs(x),Mathf.Abs(y))));
            Color ink=Color.Lerp(navy,sea,.11f+.27f*(y+1)*.5f);
            if(line<.023f)ink=Color.Lerp(ink,honey,.15f);
            if(d<.06f)ink=Color.Lerp(ink,cream,.17f);
            ink.a=.29f+.44f*rim;
            return ink;
        });
        glaze=StampTexture(256,96,(x,y)=>{
            float edge=Mathf.Pow(Mathf.Abs(x),4)+Mathf.Pow(Mathf.Abs(y),4);
            float highlight=Mathf.Clamp01(1-Mathf.Abs(y-.65f+.27f*x*x)*7);
            return new Color(1,.96f,.79f,Mathf.Clamp01((1-edge)*11)*(.14f*Mathf.Max(0,y)+.31f*highlight));
        });
        flowerStamp=StampTexture(96,96,Rosette);
        coinStamp=StampTexture(96,96,(x,y)=>{
            float r=Mathf.Sqrt(x*x+y*y);
            if(r>1)return Color.clear;
            if(r>.91f)return y>-.2f?cream:new Color32(207,97,13,255);
            if(r>.75f)return honey;
            var flower=Rosette(x*1.52f,y*1.52f);
            return flower.a>0?flower:Color.Lerp(new Color32(183,71,7,255),honey,.4f-.5f*y);
        });
        heartStamp=StampTexture(80,80,(x,y)=>{
            float a=x*1.24f,b=y*1.24f+.14f;
            float t=a*a+b*b-1;
            if(t*t*t>a*a*b*b*b)return Color.clear;
            if((x+.4f)*(x+.4f)+(y-.54f)*(y-.54f)<.024f)return cream;
            return Color.Lerp(new Color32(158,16,46,255),coral,.7f+y*.6f);
        });
        crestStamp=StampTexture(512,224,(x,y)=>{
            float u=Mathf.Abs(x),v=Mathf.Abs(y);
            float d=Mathf.Min(.99f-Mathf.Sqrt(x*x+1.82f*y*y),.98f-v-.82f*u);
            float lobe=Mathf.Max(.73f-Mathf.Sqrt((u-.24f)*(u-.24f)*4.6f+y*y),
                .49f-Mathf.Sqrt((u-.75f)*(u-.75f)*4.3f+y*y));
            d=Mathf.Max(d,lobe);
            if(d<0)return Color.clear;
            if(d<.023f)return navy;
            if(d<.066f)return Color.Lerp(honey,cream,.52f+y*.48f);
            if(d<.098f)return navy;
            if(d<.119f)return honey;
            float weave=.018f*Mathf.Sin(160*x+80*y)*Mathf.Sin(160*x-80*y);
            return Color.Lerp(lagoon,sea,.56f+.43f*y)+new Color(weave,weave,weave,0);
        });
    }
    static void EmblemAt(Texture2D icon,float x,float y,float size){
        GUI.DrawTexture(new Rect(x-size*.5f,y-size*.5f,size,size),icon);
    }
    void Award(string title){
        rewardStart=Time.unscaledTime;rewardTitle=title;
    }
    void RewardToast(float top){
        float age=Time.unscaledTime-rewardStart;
        if(age>=1.72f||Event.current.type!=EventType.Repaint)return;
        float show=Ease(age,0,.18f)*(1-Ease(age,1.43f,1.72f));
        float y=top+48-17*(1-show);
        var original=GUI.color;
        GUI.color=new Color(1,1,1,show);
        Card(new Rect(68,y,264,49));
        EmblemAt(coinStamp,98,y+24,31+6*Cinematics.Pulse(age,.5f));
        Letter(new Rect(120,y+1,202,46),rewardTitle,17,navy);
        for(int i=0;i<8;i++){
            float u=Mathf.Clamp01(age/.88f);
            EmblemAt(flowerStamp,200+Mathf.Cos(i*2.4f)*155*u,y+22+Mathf.Sin(i*2.4f)*68*u+40*u*u,14*(1-u));
        }
        GUI.color=original;
    }
    void Wallet(Rect r,int amount,float pop){
        Badge(r,"",16);
        EmblemAt(coinStamp,r.x+20,r.center.y,28+pop*7);
        Letter(new Rect(r.x+37,r.y,r.width-42,r.height),Digits(amount),amount>=100000?14:18,honey);
    }
    void RunHeader(float top,float bottom){
        if(run.Expanded){
            int slot=(int)Run.Signature(locker.Runner);
            bool charged=run.Charge>=run.ChargeCost&&!run.Active((Power)slot);
            var buttonArea=new Rect(316,bottom-89,70,70);
            if(GUI.Button(buttonArea,GUIContent.none,GUIStyle.none)&&charged&&run.UseSkill()){
                sounds.PlayOneShot(bank["Chime"],.38f);prizeHue=tints[slot];
                sparkle=run.Time;burst=ali.Root.position+Vector3.up;
            }
            Round(Shift(buttonArea,0,4),navy,35);
            Round(buttonArea,charged?honey:lagoon,35);
            Prize(slot,351,bottom-58,48);
            Round(new Rect(330,bottom-35,42,5),navy,2);
            if(run.Charge>0)Round(new Rect(330,bottom-35,42f*run.Charge/run.ChargeCost,5),charged?sea:honey,2);
        }
        if(Tile(new Rect(12,top,48,44),"II",19,lagoon))Pause();
        if(Event.current.type!=EventType.Repaint)return;
        Badge(new Rect(133,top,121,42),"",16);
        var old=GUI.color;
        for(int i=0;i<3;i++){
            GUI.color=i<run.Hearts?old:new Color(1,1,1,.22f);
            EmblemAt(heartStamp,161+32*i,top+21,28+run.Flash*11);
        }
        GUI.color=old;
        float pulse=run.Coins==0?0:Cinematics.Pulse(run.Time-coinTimes[run.Coins%5],.26f);
        Wallet(new Rect(267,top,121,42),run.Coins+run.BranchCoins,pulse);
    }
}
}
