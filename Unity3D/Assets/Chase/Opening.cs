using UnityEngine;
namespace Tehran {
public sealed partial class ChaseGame {
    float opening=-1,lastOpening=-1;
    bool seenOpening;
    static readonly Vector3 BallStart=new Vector3(-.49f,.008f,-.27f);
    void RollOpening(){
        opening=0;seenOpening=true;
        sounds.volume=.8f;
        music.volume=.19f;music.Play();
    }
    void EndOpening(){
        lastOpening=opening;opening=-1;
        ball.localPosition=BallStart;ball.localRotation=Quaternion.identity;
        launch=0;
    }
    void OpeningTick(){
        float before=opening;
        opening+=Mathf.Min(.1f,Time.unscaledDeltaTime);
        bool skip=Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.Space)||
            Input.GetMouseButtonDown(0)||(Input.touchCount>0&&Input.GetTouch(0).phase==TouchPhase.Began);
        if(skip&&before>.12f){EndOpening();return;}
        bool Cross(float t)=>before<t&&opening>=t;
        if(Cross(Cinematics.KickAt))sounds.PlayOneShot(bank["Kick"],.74f);
        if(Cross(Cinematics.SplashAt))streetFx.PlayOneShot(bank["Splash"],.69f);
        if(Cross(1.37f)){
            voice.pitch=1;voice.panStereo=-.18f;voice.volume=.89f;
            voice.clip=phrases[Line.Close];
            if(dialogueOn&&recordedLines.Contains(Line.Close))voice.Play();
            else sounds.PlayOneShot(bank["RemoteClick"],.36f);
            music.volume=.08f;
        }
        if(Cross(2.15f))runnerFx.PlayOneShot(bank["Skid"],.29f);
        if(opening>=Cinematics.OpeningLength)EndOpening();
    }
    void OpeningPose(float t){
        emblem.gameObject.SetActive(false);
        float flight=Cinematics.BallFraction(t);
        float entry=t-Cinematics.SplashAt;
        float back=Ease(t,.05f,.37f),kick=Ease(t,.37f,.65f);
        float plant=Ease(t,.65f,1.05f);
        float worry=Ease(t,1.13f,1.52f),bolt=Ease(t,2.1f,2.69f);
        float flinch=Cinematics.Pulse(entry,.63f);
        Vector3 landing=V(.65f,.077f,-.48f);
        ball.localPosition=Vector3.Lerp(BallStart,landing,flight)+Vector3.up*Cinematics.BallRise(t);
        ball.localRotation=Quaternion.Euler(0,flight*248,0);
        if(entry>=0&&entry<.71f){
            for(int j=0;j<drops.Length;j++){
                float u=Mathf.Clamp01(entry/(.46f+.06f*(j%5)));
                float a=j*2.4f;
                drops[j].position=landing+V(.52f*u*Mathf.Sin(a),.09f+(2.6f+j*.19f)*u*(1-u),.52f*u*Mathf.Cos(a));
            }
        }
        var foot=BallStart+V(.006f,.497f,.062f);
        foot+=V(-.14f,-.23f,-.035f)*back+V(.63f,.19f,-.02f)*kick;
        RestLeg(0,Vector3.Lerp(foot,V(-.34f,.164f,-.012f),plant));
        float shrug=Cinematics.Pulse(t-1.6f,.71f);
        ali["Chest"].Rotate(-7*back+13*kick-12*bolt,-16*flight+34*worry,-8*flinch);
        ali["Head"].Rotate(17*flight-26*worry,-26*flight+71*worry-52*bolt,11*shrug);
        for(int i=0;i<2;i++){
            int side=i==0?-1:1;
            Aim(ali[arms[i]],V(side,.05f,.18f),.62f*(kick-plant)+shrug*.77f);
            Aim(ali[i==0?"Lower-1":"Lower1"],V(.23f*side,.71f,.42f),shrug);
            var adult=parents[i];
            float surprise=Cinematics.Pulse(entry-.09f*i,.82f);
            adult["Chest"].Rotate(-14*surprise+8*worry,0,side*6*surprise);
            adult["Head"].Rotate(13*flight-16*worry,side*(15*flight-32*worry),side*8*surprise);
            adult[i==0?"Arm-1":"Arm1"].Rotate(Vector3.right,(-26*surprise-14*bolt),Space.World);
            adult.Express(t,.7f*surprise,t,0,i==1?speech:0,.35f*worry);
        }
        float wide=Ease(t,.46f,1.42f);
        float push=Ease(t,1.74f,2.68f);
        view.transform.position=V(-.44f+.83f*flight-.47f*push,1.12f+.65f*wide,-3.18f-2.22f*wide+1.79f*push);
        Vector3 focus=Vector3.Lerp(V(-.24f,.61f,0),V(.1f,1.09f,.15f),wide);
        focus.x+=.39f*flight*(1-wide)-.28f*push;
        focus.y+=.23f*push;
        view.transform.LookAt(focus);
        view.fieldOfView=Mathf.Max(40,2*Mathf.Atan(.18f/Mathf.Max(.28f,view.aspect))*Mathf.Rad2Deg);
    }
}
}
