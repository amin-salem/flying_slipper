using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

namespace Tehran {
public sealed partial class ChaseGame : MonoBehaviour {
    Run run;
    Cast ali;
    readonly Grounding[,] feet=new Grounding[3,2];
    readonly Quaternion[] flatFeet=new Quaternion[2];
    Transform sky, pot, coin;
    readonly Transform[] road = new Transform[3], coinPool = new Transform[Run.Count*3];
    int visibleCoins;
    static void Visible(Transform node,bool show){
        var go=node.gameObject;
        if(go.activeSelf!=show)go.SetActive(show);
    }
    readonly Cast[] parents=new Cast[2];
    readonly Transform[] props=new Transform[2], shots=new Transform[2];
    readonly string[] legs={"Leg-1","Leg1"}, arms={"Upper-1","Upper1"}, calves={"Calf-1","Calf1"};
    public Camera view;
    AudioSource sounds, music, voice;
    readonly Dictionary<Line,AudioClip> phrases=new Dictionary<Line,AudioClip>();
    static readonly string[] subtitles={
        "!ﻢﻨﯿﺒﺑ ﺎﺴﯾﺍﻭ !ﯽﻠﻋ",
        "؟ﻮﮐ ﻝﺮﺘﻨﮐ !ﯽﻠﻋ",
        "!ﻥﻮﻄﯿﺷ ﯼﺍ",
        "!ﺩﻮﺑ ﮏﯾﺩﺰﻧ !ﺥﺁ",
        "؟ﻮﮐ ﻢﯿﯾﺎﭙﻣﺩ",
        "!ﻒﻗﻮﺗ ﻭﺭ ﻥﺰﺑ",
        "!ﺪﺷ ﺩﺮﺳ ﻡﺎﺷ !ﯽﻠﻋ",
        "!ﻡﺭﺍﺪﻧ ﺲﻔﻧ !ﯼﺍﻭ"
    };
    readonly float[] dialogue=new float[256];
    float speech;
    readonly HashSet<Line> recordedLines=new HashSet<Line>();
    readonly Dictionary<Line,AudioClip> alternateLines=new Dictionary<Line,AudioClip>();
    void Speak(Line line){
        line=Run.Address(line,locker.Runner);
        run.SetCaption(line);
        readings[(int)line]++;
        voice.pitch=recordedLines.Contains(line)?1:Run.Inflection(line,0,readings[(int)line]);
        speech=0;
        voice.Stop();
        voice.clip=(readings[(int)line]%2==0&&alternateLines.TryGetValue(line,out var take))?take:phrases[line];
        if(!voice.clip||!dialogueOn||!recordedLines.Contains(line))return;
        voice.panStereo=(int)line%2==0?.12f:-.12f;
        voice.Play();
    }
    readonly Dictionary<Cue,AudioClip> clips=new Dictionary<Cue,AudioClip>();
    bool ready=true, tracking, buzz=true;
    Vector2 origin;
    float touchStart,travel;
    Move? gesture;
    readonly float[] coinTimes=new float[5];
    readonly Vector3[] coinOrigins=new Vector3[5];
    int finger,best;
    float sparkle=-1,close=-1;
    Vector3 burst;
    string warning;
    Material gold, scarlet, teal, ink;
    GUIStyle text,button;
    static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);

    Transform Box(Transform owner,Material material,Vector3 position,Vector3 scale){
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
        Discard(go.GetComponent<Collider>());
        go.transform.SetParent(owner,false);go.transform.localPosition=position;go.transform.localScale=scale;
        go.GetComponent<Renderer>().sharedMaterial=material;
        return go.transform;
    }
    readonly FrameWindow window=new FrameWindow();
    readonly FrameBudget budget=new FrameBudget();
    UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset activePipeline;
    static void Discard(UnityEngine.Object target){if(Application.isPlaying)Destroy(target);else DestroyImmediate(target);}
    bool saver,reduceMemory,unloadPending;
    void LowMemory(){reduceMemory=true;}
    void Pace(){
        if(reduceMemory){
            reduceMemory=false;unloadPending=true;
            if(preset!=0)ApplyProfile(0);
            ali.Trim();
        }
        if(unloadPending&&(ready||run.Paused)){
            unloadPending=false;Resources.UnloadUnusedAssets();
        }
        bool running=Directing||fitting||opening>=0||launch>=0||(!ready&&!run.Paused&&(run.Alive||run.Capturing));

        int target=running&&!saver?60:30;
        if(Application.targetFrameRate!=target)Application.targetFrameRate=target;
        bool playing=!ready&&run.Alive&&!run.Paused&&launch<0;
        if(playing&&stats!=null){
            stats.Frame(Time.unscaledDeltaTime,target);
            if(window.Add(Time.unscaledDeltaTime,target))
                Debug.Log($"ChaseFrames target={target} frames={window.Count} ms={window.Millis} p95ms={window.P95} profile={preset} steps={budget.Steps}");
        }else window.Clear();
        if(budget.Sample(Time.unscaledDeltaTime,playing?target:0)){
            var profile=MobileProfile.All[preset];
            activePipeline.renderScale=profile.Scale-.08f*budget.Steps;
            activePipeline.shadowDistance=profile.Range*(1-.18f*budget.Steps);
        }
    }
    int preset;
    Light sun;
    void ApplyProfile(int index){
        var profile=MobileProfile.All[index];
        var pipeline=Resources.Load<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>("Staged/"+profile.Name);
        if(!pipeline)throw new System.InvalidOperationException("Run Prepare Phase 14 to generate "+profile.Name);
        preset=index;
        if(grading)grading.SetActive(index>0);
        view.allowHDR=index>0;
        var previous=activePipeline;
        activePipeline=Instantiate(pipeline);
        QualitySettings.renderPipeline=activePipeline;
        budget.Reset();
        if(previous)Discard(previous);
        sun.shadows=index==0?LightShadows.Hard:LightShadows.Soft;
        QualitySettings.skinWeights=SkinWeights.FourBones;
        Shader.SetGlobalFloat("_ChaseDetail",index*.5f);
    }
    Texture2D titleArt,symbolArt,prizes,portraits,poster,families,roster,parentPortrait;
    static Texture2D Artwork(string name){
        var file=Resources.Load<TextAsset>("Staged/"+name);
        var map=new Texture2D(2,2,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
        if(!map.LoadImage(file.bytes,true))throw new System.FormatException(name);
        Resources.UnloadAsset(file);
        return map;
    }
    System.Collections.IEnumerator Start(){
        titleArt=Artwork("Title");poster=Artwork("Courtyard");
        yield return null;
        InitializeScene();
    }
    void InitializeScene(){
        if(!titleArt)titleArt=Artwork("Title");
        if(!poster)poster=Artwork("Courtyard");
        families=Artwork("Families");roster=Artwork("ParentsRoster");
        Shader.SetGlobalTexture("_Households",roster);
        menuArt=Artwork("MenuArt");
        symbolArt=Artwork("Symbols");
        prizes=Artwork("Prizes");
        portraits=Artwork("Runners");
        Shader.SetGlobalTexture("_RunnerFaces",portraits);
        parentPortrait=Artwork("Parents");Shader.SetGlobalTexture("_ParentFaces",parentPortrait);
        sensitive=PlayerPrefs.GetInt("quickSwipe",0)!=0;
        stableCamera=PlayerPrefs.GetInt("steady",0)!=0;
        saver=PlayerPrefs.GetInt("eco30",0)!=0;LoadStats();
        QualitySettings.vSyncCount=0;Application.targetFrameRate=60;
        best=PlayerPrefs.GetInt("best",0);buzz=PlayerPrefs.GetInt("buzz",1)==1;
        if(!view)view=new GameObject("Chase camera").AddComponent<Camera>();
        view.tag="MainCamera";view.gameObject.AddComponent<AudioListener>();
        view.clearFlags=CameraClearFlags.SolidColor;view.backgroundColor=new Color(.36f,.75f,1);
        view.farClipPlane=95;view.nearClipPlane=.08f;
        sun=new GameObject("Afternoon").AddComponent<Light>();
        sun.type=LightType.Directional;sun.intensity=1.28f;sun.color=new Color(1,.875f,.71f);sun.shadowStrength=.82f;sun.shadowNormalBias=.21f;
        sun.transform.rotation=Quaternion.Euler(46,-26,0);sun.shadows=LightShadows.Soft;RenderSettings.sun=sun;
        ApplyProfile(MobileProfile.Select(PlayerPrefs.GetInt("graphics",-1),SystemInfo.systemMemorySize,SystemInfo.graphicsMemorySize));
        gold=Cast.Paint(new Color(1,.72f,.13f));scarlet=Cast.Paint(new Color(.79f,.18f,.1f));
        teal=Cast.Paint(new Color(.04f,.47f,.54f));ink=Cast.Paint(new Color(.1f,.14f,.22f));
        var mat=Cast.Paint(Color.white,Resources.Load<Texture2D>("Staged/sky"));mat.SetFloat("_Sky",1);
        sky=GameObject.CreatePrimitive(PrimitiveType.Quad).transform;
        Discard(sky.GetComponent<Collider>());
        sky.GetComponent<Renderer>().sharedMaterial=mat;sky.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        sky.localScale=V(108,54,1);sky.position=V(-10,15,73);
        road[0]=new Cast("Tehran",transform).Root;
        foreach(Transform t in road[0].GetComponentsInChildren<Transform>()){
            if(t.name=="Courtyard wall"||t.name.StartsWith("House ")&&t.name.EndsWith("• 8"))t.gameObject.SetActive(false);
            if(t.name.StartsWith("Plane tree ")&&int.TryParse(t.name.Substring(11),out _))t.localScale=V(1,1.65f,1);
            if(t.name=="Street lamps and overhead services")t.localScale=V(1,1.28f,1);
            if(t.name=="Overhanging grapevine")t.localPosition+=Vector3.up*2;
            if(t.name=="Paving • limestone"){
                // Restrict the exported oversized paving to a single 64 m repeat.
                foreach(var surface in t.GetComponentsInChildren<MeshFilter>()){
                    Bounds b=surface.sharedMesh.bounds;
                    float ratio=64.01f/b.size.z;
                    surface.transform.localScale=V(1,1,ratio);
                    surface.transform.localPosition=V(0,0,-b.min.z*ratio);
                }
            }
        }
        DressStreet();
        for(int i=1;i<3;i++)road[i]=Instantiate(road[0],transform);
        PrepareStreets();
        ali=new Cast("Ali",transform);
        for(int i=0;i<2;i++)flatFeet[i]=Quaternion.Inverse(ali.Root.rotation)*ali[i==0?"Foot-1":"Foot1"].rotation;
        parents[0]=new Cast("Mum",transform);parents[1]=new Cast("Dad",transform);
        for(int actor=0;actor<3;actor++)for(int foot=0;foot<2;foot++)
            feet[actor,foot]=new Grounding(actor==0?ali:parents[actor-1],actor,foot*2-1);
        props[0]=new Cast("Slipper",transform).Root;
        props[1]=new GameObject("Remote").transform;
        Box(props[1],ink,Vector3.zero,V(.105f,.29f,.05f));
        for(int j=0;j<6;j++)for(int k=-1;k<=1;k++)
            Box(props[1],j==0?scarlet:gold,V(k*.025f,.112f-j*.031f,-.028f),V(.018f,.016f,.009f));
        for(int i=0;i<2;i++){
            int side=i==0?-1:1;
            var hand=parents[i]["Hand"+side];
            var prop=props[i];
            prop.position=hand.position+V(side*.035f,-.086f,-.072f);
            prop.localScale=Vector3.one*(i==0?1.29f:1.12f);
            prop.SetParent(hand,true);
            parents[i].Sample(1.2f);
            prop.rotation=Quaternion.Euler(i==0?-76:6,side*-8,side*-24);
            shots[i]=Instantiate(prop,transform);shots[i].gameObject.SetActive(false);
        }
        pot=new Cast("pot",transform).Root;coin=new Cast("coin",transform).Root;
        gold.SetFloat("_Metal",1);teal.SetFloat("_Metal",1);
        BuildYard();
        pot.gameObject.SetActive(false);
        LoadMarket();
        DressMarket();
        BuildMarket();BuildDistricts();BuildPowers();LoadLocker();LoadJournal();LoadClub();
        run=new Run();
        coin.gameObject.SetActive(false);
        // Prewarm four rows. Additional capacity is allocated only if course density grows.
        for(int j=0;j<24;j++)coinPool[j]=Instantiate(coin,transform);
        PrepareEffects();
        BuildAudio();BuildEnamel();
        foreach(Line line in System.Enum.GetValues(typeof(Line))){
            phrases[line]=Resources.Load<AudioClip>("Staged/family-"+line);
            if(Resources.Load<TextAsset>("Staged/recorded-"+line))recordedLines.Add(line);
            var alternate=Resources.Load<AudioClip>("Staged/alternate-"+line);
            if(alternate)alternateLines[line]=alternate;
        }
        if(recordedLines.Count>0&&!PlayerPrefs.HasKey("dialogueOn")){dialogueOn=true;MixOptions();}
        string[] names={"jump","whoosh","land","coin","hit","nearmiss","whoosh","windup","gameover"};
        for(int i=0;i<names.Length;i++)clips[(Cue)i]=Resources.Load<AudioClip>("Staged/sfx-"+names[i]);
        arrived=Time.unscaledTime;
        if(Application.isPlaying)HomeAudio();
        Present();
    }
    int credited,seenDodges;
    float lastSidestep=-2;
    void Feedback(Cue cue){
        if(run.Dodges>seenDodges){lastSidestep=run.Time;seenDodges=run.Dodges;}
        if(cue==Cue.Clear&&run.Escape>.52f){
            passFx.panStereo=Mathf.Clamp(-run.X*.5f,-.72f,.72f);
            passFx.PlayOneShot(clips[Cue.Clear],.42f);
        }
        if(credited<run.BranchCoins){
            while(credited<run.BranchCoins){credited++;locker.Earn();}
            PlayerPrefs.SetInt("purse",locker.Balance);sounds.PlayOneShot(bank["Chime"],.36f);
        }
        if(cue==Cue.Windup){
            foreach(var m in run.Items)if(m.Locked&&!m.Done&&m.Warned&&m.At>run.Distance){
                passFx.panStereo=Mathf.Clamp((m.Aim-run.CameraX)*.36f,-.7f,.7f);
                passFx.PlayOneShot(bank[m.Parent==0?"Whirr":"RemoteClick"],.46f);
                if(m.Paired)turnFx.PlayOneShot(bank[m.Parent==0?"RemoteClick":"Whirr"],.4f);
                break;
            }
        }
        if(cue==Cue.Hit){
            passFx.panStereo=Mathf.Clamp(-run.X*.36f,-.6f,.6f);
            passFx.PlayOneShot(bank["Thump"],.48f);
        }else if(cue==Cue.Coin)sounds.PlayOneShot(bank["CoinBell"],.24f);
        else if(cue==Cue.Jump||cue==Cue.Land)sounds.PlayOneShot(bank[cue==Cue.Jump?"Skid":"Landing"],.28f);
        else if(cue!=Cue.Windup&&!(cue==Cue.Clear&&run.Escape>.52f)&&clips[cue])sounds.PlayOneShot(clips[cue],.46f);
        if(cue==Cue.Coin){
            locker.Earn();PlayerPrefs.SetInt("purse",locker.Balance);
            int slot=run.Coins%coinTimes.Length;
            coinTimes[slot]=run.Time;
            coinOrigins[slot]=V(run.X,run.Ground+.85f+run.Height,.24f);
        }
        if(cue==Cue.Land){dustAt=run.Time;landingSpot=V(run.X,run.Ground,0);}
        if(cue==Cue.Close)close=run.Time;
        if(cue==Cue.Lost){
            if(stats!=null){stats.finished++;SaveStats();}
            newRecord=run.Score>best;finished=Time.unscaledTime;
            best=Mathf.Max(best,run.Score);PlayerPrefs.SetInt("best",best);
            CompleteRun();FinishClub();
            foreach(var layer in layers)if(layer.loop)layer.Stop();
            if(newRecord)sounds.PlayOneShot(bank["Chime"],.5f);
        }
#if UNITY_ANDROID && !UNITY_EDITOR
        if(buzz&&(cue==Cue.Close||cue==Cue.Hit)){
            using var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity=player.GetStatic<AndroidJavaObject>("currentActivity");
            using var window=activity.Call<AndroidJavaObject>("getWindow");
            var decor=window.Call<AndroidJavaObject>("getDecorView");
            activity.Call("runOnUiThread",new AndroidJavaRunnable(()=>{using(decor)decor.Call<bool>("performHapticFeedback",3);}));
        }
#endif
    }
    void Begin(){
        if(launch>=0)return;
        if(ready){
            if(Panel||opening>=0)return;
            noticeUntil=0;tracking=false;
            if(race==null&&!festivalMode&&!dailyRun&&story<0&&journal.plays==0&&!PlayerPrefs.HasKey(CoachKey)){Teach(false);return;}
            if(!seenOpening&&race==null&&!festivalMode&&!dailyRun&&story<0)RollOpening();else launch=0;
            return;
        }
        StartRun();
    }
    void StartRun(){
        exitQuestion=false;lastOpening=-1;yard.gameObject.SetActive(false);
        if(ready||!run.Alive){
            if(stats!=null){
                stats.Visit(Season.Day(System.DateTime.UtcNow));stats.runs++;
                if(!ready)stats.replays++;
            }
            if(dailyRun&&!ready)official=false;
            spotTime=-1;
            sessionTicket=race?.ticket;
            festivalPrize=0;
            journal.Refresh(System.DateTime.UtcNow);
            festivalDay=journal.day;festivalTheme=journal.Theme;
            festivalGoal=journal.FestivalGoal;holiday=festivalMode?journal.Holiday:0;
            run=dailyRun?new Run(club.Seed,powers:false,arcade:true):festivalMode?new Run(festivalDay,festival:true,arcade:true):
                race==null?new Run(Random.Range(1,int.MaxValue),progress,mastery:journal.Tier(locker.Runner),arcade:true,runner:locker.Runner):new Run(race.seed,powers:false,ranked:race.ranked){Track=new RaceTrack()};
            seenDodges=0;lastSidestep=-2;credited=0;run.Picked+=CollectFeedback;run.Signal+=Feedback;run.Speak+=Speak;voice.Stop();ready=false;
            for(int i=0;i<coinTimes.Length;i++)coinTimes[i]=-1;
            dustAt=sparkle=close=-1;StartAudio();
        }else{run.Pause(false);PauseAudio(false);}
        tracking=false;
    }
    void Pause(){
        if(ready||run==null||!run.Alive||run.Paused)return;
        PlayerPrefs.Save();run.Pause(true);tracking=false;PauseAudio(true);
    }
    void OnApplicationPause(bool paused){
        if(paused){spotTime=-1;SaveStats();Pause();}
        else if(journal!=null){VisitClub();if(ready)ClubDate();}
    }
    void OnApplicationFocus(bool focus){if(!focus)Pause();}
    bool posterOnly;
    int sceneLayers;
    void Update(){
        if(run==null)return;
        Pace();
        if(ready)CheckClubDate();
        if(coachStep>=0){CoachTick();return;}
        // Keep the camera alive for IMGUI, but skip the hidden street behind the poster.
        bool covered=ready&&!fitting&&!Directing&&opening<0&&launch<0;
        if(covered!=posterOnly){
            if(covered)sceneLayers=view.cullingMask;
            view.cullingMask=covered?0:sceneLayers;
            posterOnly=covered;
        }
        if(opening>=0){OpeningTick();Present();return;}
        MixStreet();
        if(launch>=0){
            launch+=Time.unscaledDeltaTime/LaunchTime;
            if(ready&&launch>=.5f)StartRun();
            if(launch>=1)launch=-1;
            Present();return;
        }
        if(spotTime>=0){
            if(Input.GetKeyDown(KeyCode.Escape))spotTime=-1;
            return;
        }
        if(Directing||fitting)Present();
        if(ready&&Panel&&Input.GetKeyDown(KeyCode.Escape)){MenuBack();return;}
        if(run.Paused&&exitQuestion&&Input.GetKeyDown(KeyCode.Escape)){exitQuestion=false;return;}
        if(run.Capturing){run.Advance(Mathf.Min(.1f,Time.deltaTime));Present();return;}
        if(Input.GetKeyDown(KeyCode.Escape)&&(ready||!run.Alive)){Application.Quit();return;}
        if(Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.P)){
            if(run.Paused)Begin();else Pause();return;
        }
        if(ready||!run.Alive||run.Paused){
            if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space))Begin();
            return;
        }
        if(Input.GetKeyDown(KeyCode.LeftArrow))run.Input(Move.Left);
        if(Input.GetKeyDown(KeyCode.RightArrow))run.Input(Move.Right);
        if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.Space))run.Input(Move.Jump);
        if(Input.GetKeyDown(KeyCode.DownArrow))run.Input(Move.Slide);
        if(Input.touchCount>0){
            for(int j=0;j<Input.touchCount;j++){
                Touch touch=Input.GetTouch(j);
                if(touch.phase==TouchPhase.Canceled){if(finger==touch.fingerId)tracking=false;continue;}
                Pointer(touch.fingerId,touch.position,touch.phase==TouchPhase.Began,touch.phase==TouchPhase.Ended);
            }
        }else if(!Input.touchSupported||Application.isEditor)
            Pointer(-1,Input.mousePosition,Input.GetMouseButtonDown(0),Input.GetMouseButtonUp(0));
        run.Advance(Mathf.Min(.1f,Time.deltaTime));Present();
    }
    void Pointer(int id,Vector2 point,bool down,bool up){
        float unit=Screen.width/400f;
        bool skillArea=run.Expanded&&point.x>Screen.width-93*unit&&point.y<Screen.safeArea.yMin+110*unit;
        if(down&&!tracking&&!skillArea&&point.y<Screen.safeArea.yMax-Screen.width*.16f){
            touchStart=Time.unscaledTime;travel=0;origin=point;gesture=null;tracking=true;finger=id;
        }
        if(!tracking||finger!=id)return;
        Vector2 delta=point-origin;
        travel=Mathf.Max(travel,delta.magnitude);
        var move=Run.Drag(ref origin.x,ref origin.y,point.x,point.y,Screen.width*(sensitive?.78f:1),gesture);
        if(move.HasValue){
            run.Input(move.Value);
            origin=point;gesture=move;
        }else if(up&&!gesture.HasValue&&Run.IsTap(Time.unscaledTime-touchStart,travel,Screen.width))run.Input(Move.Jump);
        if(up)tracking=false;
    }
    readonly Dictionary<Transform,Quaternion>[] basePose={
        new Dictionary<Transform,Quaternion>(),new Dictionary<Transform,Quaternion>()};
    readonly Marker[] launched=new Marker[2];
    readonly Vector3[] releasePoint=new Vector3[2];
    readonly Quaternion[] releaseTurn=new Quaternion[2];
    void Family(int i){
        var actor=parents[i];var shot=shots[i];var prop=props[i];
        Marker next=null;
        foreach(var m in run.Items)
            if((m.Kind==Kind.Low||m.Kind==Kind.High)&&(m.Parent==i||m.Paired)&&m.At>run.Distance-7&&(next==null||m.At<next.At))next=m;
        float dz=next==null?100:(float)(next.At-run.Distance),eta=dz/run.Speed;
        var parent=i==0?run.Mum:run.Dad;
        float tired=1-parent.Energy;
        bool visible=ready||parent.Pressure>0;
        Visible(actor.Root,visible);
        if(!visible&&eta>Run.ThrowLead){Visible(shot,false);launched[i]=null;return;}
        int s=i==0?1:-1;
        float phase=parent.Cycle*2*Mathf.PI+i*1.35f, step=Mathf.Sin(phase);
        float stop=Ease(run.Caught,.1f,.82f), stride=1-stop;
        float x=Mathf.Lerp(parent.Position+s*.045f*step,run.X*.55f+s*.79f,stop);
        float gap=Mathf.Lerp(parent.Gap,-.38f,stop);
        float bank=Mathf.Clamp((run.X-parent.Track)*.72f,-1,1)*stride;
        float familyDrive=previewRunner==1?1.12f:previewRunner==2?.88f:previewRunner==3?1.06f:previewRunner==4?1.17f:1;
        float spring=(i==0?.069f:.048f)*(1-.28f*tired)*familyDrive;
        float hop=parent.Vault;
        float wrong=parent.WrongFoot*stride;
        float pelvis=-.105f+spring*step*step-.028f*tired-.46f*parent.Duck;
        actor.Root.position=ready?V(.91f*s,0,1.27f):V(x,Course.Floor(run.Distance-gap)+stride*(pelvis+hop),-gap);
        float yaw=Mathf.Lerp(180+11*(run.X-x),(s>0?0:360)+s*39,stop);
        actor.Root.rotation=ready?Quaternion.Euler(0,14*s,0):Quaternion.Euler(0,yaw,(i==0?2:4)*step*stride+bank*(i==0?7:4));
        float wind=run.Alive?Mathf.Clamp01((1.38f-eta)/.76f)*Mathf.Clamp01((eta+.27f)/.6f):0;
        foreach(var entry in basePose[i])entry.Key.localRotation=entry.Value;
        actor.Sample(ready?1.13f+.13f*Mathf.Sin(Time.time*2+i):.12f+wind*1.13f);
        void Pitch(string name,float radians,float gag=0){
            Transform bone=actor[name];
            basePose[i][bone]=bone.localRotation;
            bone.Rotate(actor.Root.right,-(radians*stride+gag*stop)*Mathf.Rad2Deg,Space.World);
        }
        if(ready){
            float scold=Mathf.Pow(Mathf.Max(0,Mathf.Sin(Time.time*3*familyDrive+i*2)),4);
            Pitch("Chest",.11f+.055f*scold);
            Pitch("Head",.09f+.13f*scold);
            Pitch("Arm"+(-s),-.12f-.24f*scold);
        }else{
            float beat=Mathf.Sin(Mathf.PI*Ease(run.Caught,.32f,.99f));
            bool search=run.Ending==Finale.LostSlipper;
            bool freeze=run.Ending==Finale.FreezeFrame;
            float scolding=beat*(.75f+.25f*Mathf.Cos(run.Caught*18));
            Pitch("Chest",.19f+tired*.19f+parent.Duck*.83f+wrong*.28f+.04f*Mathf.Cos(phase*2),
                search&&i==0?.58f*beat:freeze?.04f:.23f*scolding);
            Pitch("Head",.015f+.09f*tired,search?.44f*beat:.17f*scolding);
            for(int j=-1;j<=1;j+=2){
                float swing=j*step,recovery=Mathf.Max(0,j*Mathf.Cos(phase)),effort=1-.88f*wind;
                Pitch("Leg"+j,-.45f*swing-.13f-.52f*hop-.34f*parent.Duck);
                Pitch("Shin"+j,.15f+.72f*recovery+.78f*hop+.65f*parent.Duck);
                Pitch("Foot"+j,-.09f-.25f*recovery);
                bool holding=j==(i==0?-1:1);
                float gesture=freeze?(i==1&&holding?-1.35f:0):
                    search?(holding?-.27f*beat:-.67f*beat):-(.82f+.5f*scolding);
                Pitch("Arm"+j,((i==0?.55f:.38f)*familyDrive*swing+.09f)*effort,gesture);
                float bend=(i==0?.79f:.62f)+.16f*j*Mathf.Sin(phase-.42f)-.09f*tired+(holding?.13f:0);
                Pitch("Elbow"+j,-bend*effort,freeze?-.12f:-.55f);
            }
        }
        float clock=ready?Time.time:run.Time;
        float speaking=(int)run.Reaction%2==i?speech:0;
        float effortLevel=Mathf.Clamp01(tired*.7f+wind*.85f);
        float call=run.Caption>0&&(int)run.Reaction%2==i?Cinematics.Pulse(1.6f-run.Caption,1.35f):0;
        if(!ready){
            // The parents exchange a delayed sideways glance during a relay.
            if(run.Encounter==Visit.Relay&&run.VisitTime>0){
                float glance=Cinematics.Pulse(2.37f+run.Difficulty*.6f-run.VisitTime-.16f*i,.87f);
                actor["Head"].Rotate(-6*glance,-s*34*glance,s*9*glance);
                actor["Chest"].Rotate(0,-s*12*glance,0);
            }
            // Free arm cups the call. The other hand keeps the slipper or remote.
            int free=i==0?1:-1;
            // The free hand windmills when Ali doubles back. Keep the prop attached.
            actor["Chest"].Rotate(-7*wrong,s*24*wrong,-s*16*wrong);
            actor["Head"].Rotate(8*wrong,-s*42*wrong,s*9*wrong);
            actor["Arm"+free].Rotate(actor.Root.forward,free*68*wrong,Space.World);
            float wave=call*(1-wind)*(1-stop);
            actor["Arm"+free].Rotate(actor.Root.right,(i==0?43:32)*wave,Space.World);
            actor["Elbow"+free].Rotate(actor.Root.right,31*wave,Space.World);
            actor["Root"].Rotate(0,-step*(i==0?3.5f:5)*stride,0);
            actor["Chest"].Rotate(0,step*(i==0?5:8)*stride+bank*5,-bank*3);
            // Recover the throwing arm on a slower arc than the free one.
            float follow=wind*(1-Ease(eta,-.05f,.49f));
            actor[i==0?"Arm-1":"Arm1"].Rotate(actor.Root.right,-24*follow,Space.World);
            actor[i==0?"Hand-1":"Hand1"].Rotate(9*follow,0,s*7*follow);
            actor[i==0?"Hand1":"Hand-1"].Rotate(7*Mathf.Sin(phase-.65f)*stride,0,free*9*wave);
            float driveStep=Mathf.Sin(phase-.54f)*stride*(1-parent.Duck);
            float twist=wind*(i==0?-1:1);
            actor["Root"].Rotate(0,8*twist,-3*twist);
            actor["Chest"].Rotate(-4*hop-7*run.Anger,driveStep*4,-driveStep*(i==0?3:5));
            actor["Head"].Rotate(3*hop,-driveStep*4,driveStep*2);
            actor["Elbow"+free].Rotate(actor.Root.right,free*(11*driveStep-16*hop),Space.World);
            float rate=((i==0?1.76f:1.47f)+run.Speed*.044f)*(.87f+.13f*parent.Energy);
            for(int j=0;j<2;j++){
                float footPhase=Mathf.Repeat(phase/(2*Mathf.PI)+.17f+(j==0?.5f:0),1);
                feet[i+1,j].Track(run.Distance-gap,footPhase,run.Speed,rate,stride*(1-parent.Duck)*(1-Mathf.Clamp01(hop)),hop*stride);
            }
        }
        actor.Express(clock,run.Anger*.31f+wind*.72f+stop*.5f+speaking,ready?clock*1.7f:phase,0,speaking,effortLevel);
        actor["Head"].Rotate((ready?0:(i==0?1.6f:2.5f)*Mathf.Sin(2*phase-.6f)*stride)+4*speaking-6*call,ready?5*Mathf.Sin(clock*1.7f+i):Mathf.Clamp((run.X-x)*7,-11,11)*stride,0,Space.Self);
        // Mum searches the pavement while the slipper balances on Ali's head.
        if(!ready&&!run.Alive&&run.Ending==Finale.LostSlipper&&i==0&&run.Caught>.25f){
            float f=Ease(run.Caught,.25f,.76f);
            Visible(prop,false);Visible(shot,true);
            shot.position=Vector3.Lerp(prop.position,ali["Head"].position+V(0,.39f,0),f)+Vector3.up*(.86f*Mathf.Sin(f*Mathf.PI));
            shot.rotation=Quaternion.Slerp(prop.rotation,Quaternion.Euler(0,20,9),f)*Quaternion.Euler(360*f,0,0);
            shot.localScale=prop.lossyScale;return;
        }
        bool released=run.Alive&&!ready&&eta<=Run.ThrowLead&&eta>=-.18f;
        Visible(prop,!released);Visible(shot,released);
        if(!released){launched[i]=null;return;}
        // Store a world-space release pose. The prop must not move with the wrist in flight.
        if(launched[i]!=next){
            launched[i]=next;releasePoint[i]=prop.position;releaseTurn[i]=prop.rotation;
        }
        float u=1-eta/Run.ThrowLead;
        float aim=next.Locked?(i==next.Parent?next.Aim:next.OtherAim):run.X;
        var target=V(aim,run.Ground+(next.Kind==Kind.High?2.03f:.31f),0);
        float arc=i==0?.51f:.16f;
        shot.position=Vector3.LerpUnclamped(releasePoint[i],target,u)+Vector3.forward*(6*Mathf.Max(0,u-1))+Vector3.up*(Mathf.Sin(Mathf.PI*u)*arc);
        shot.rotation=releaseTurn[i]*Quaternion.Euler(i==0?-360*u:-55*u,0,i==0?360*u:90*u);
        shot.localScale=prop.lossyScale*(1+.32f*Mathf.Min(1,u));
    }
    static float Ease(float value,float from,float to)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(from,to,value));
    // Aim the joint in actor space. The glTF reader mirrors the forward axis.
    void Aim(Transform bone,Vector3 direction,float weight){
        if(weight<=0)return;
        direction.z=-direction.z;
        var target=Quaternion.FromToRotation(bone.up,ali.Root.rotation*direction)*bone.rotation;
        bone.rotation=Quaternion.Slerp(bone.rotation,target,weight);
    }
    void Present(){
        Footprints();
        float energy=0;
        if(voice.isPlaying){
            voice.GetOutputData(dialogue,0);
            for(int i=0;i<dialogue.Length;i++)energy+=dialogue[i]*dialogue[i];
        }
        speech=Cinematics.Speech(speech,Mathf.Sqrt(energy/dialogue.Length),Time.deltaTime);
        float z=(float)(run.Distance%64);
        Streets(z,ready?Time.time:run.Time);Decorations();
        var body=run.Body;
        float caught=Ease(run.Caught,.12f,.8f);
        float curl=body.RollWeight;
        float tuck=Mathf.Max(body.Low,curl)*(1-caught);
        float wall=run.WallWeight*(1-caught);
        float air=Ease(run.Height,0,.91f)*(1-tuck);
        float descent=Ease(run.JumpTime,.39f,.78f);
        float prepare=descent*air;
        float trip=body.Impact*(1-caught),recover=body.Recover*(1-caught);
        float land=body.Touchdown*(1-caught);
        float bank=body.Bank*(1-caught)*(1-.65f*tuck);
        float lag=(body.Bank-body.Trail)*(1-caught);
        float cycle=Motion.Phase(run.Stride,1)*2*Mathf.PI;
        float running=(1-tuck)*(1-air)*(1-caught);
        float skate=run.Active(Power.Skates)&&run.Alive?1:0;
        ali.Sample(ready?.122f:Motion.Phase(run.Stride,1)*(2f/3));
        float dip=run.Alive?.33f*Mathf.Sin(Mathf.PI*run.Slip/.36f):0;
        ali.Root.position=V((run.X+.22f*wall*run.WallSide)*(1-.45f*caught),run.Height+run.Ground-dip+skate*.083f,0);
        ali.Root.rotation=Quaternion.Euler(0,ready?-7:(180+7*bank+5*lag)*(1-caught),11*bank+4*lag-4*recover-run.WallSide*wall*29);
        var hip=ali["Root"];
        var local=hip.localPosition;
        float compression=.068f*land+.068f*trip+.025f*recover+.024f*Mathf.Abs(bank);
        local.y=Mathf.Lerp(Mathf.Lerp(local.y-compression,.278f,tuck),.652f,caught);
        float swingPhase=Motion.Phase(run.Stride,1);
        float counter=Motion.Arm(swingPhase,1)*body.Drive;
        local.x+=.033f*lag+.021f*trip+.016f*body.WeightShift;
        float sprint=body.Drive*(1-air)*(1-tuck);
        float pushOff=body.Plant*running*(1-wall);
        float torsion=(body.CounterTilt-bank)*running*(1-wall);
        local.x-=.036f*pushOff;
        local.y-=.034f*Mathf.Abs(pushOff);
        float style=locker.Runner==2?1.31f:locker.Runner==1?.69f:1;
        local.y+=.014f*style*sprint*Mathf.Cos(2*cycle-1.08f)-.018f*body.WeightShift*body.WeightShift;
        local.x+=.016f*style*sprint*Mathf.Sin(cycle-.45f);
        local.y-=.021f*body.Brace*(1-tuck);
        hip.localPosition=local;
        hip.Rotate(0,-5*bank+5*counter,2*body.WeightShift);
        ali["Chest"].Rotate(-7*body.StartLean-2.5f*body.Drive,-6*lag-10*counter,-4*bank+6*trip-3*body.WeightShift);
        ali["Chest"].Rotate(-5*body.Unfold-4*Mathf.Abs(pushOff),10*pushOff,-6*torsion);
        ali["Head"].Rotate(3*body.Unfold,9*pushOff,5*torsion);
        Aim(ali["Chest"],V(0,1,.85f),trip);
        Aim(ali["Chest"],V(0,1,.42f),land*.75f);
        Aim(ali["Chest"],V(0,1,-.12f),recover*.64f);
        Aim(ali["Chest"],V(0,1,.29f),prepare*.7f);
        Aim(ali["Chest"],V(.12f,.62f,-.93f),tuck);
        Aim(ali["Head"],V(0,1,.26f),tuck);
        Aim(ali["Chest"],V(.18f,.44f,.92f),curl);
        Aim(ali["Head"],V(0,-.58f,.81f),curl);
        Aim(ali["Chest"],Vector3.up,caught);
        Aim(ali["Head"],V(.22f*Mathf.Sin(8*run.Caught),1,-.12f),caught);
        for(int j=0;j<2;j++){
            int side=j==0?-1:1;
            var lower=ali[j==0?"Lower-1":"Lower1"];
            var foot=ali[j==0?"Foot-1":"Foot1"];
            void Limb(Vector3 leg,Vector3 calf,Vector3 upper,Vector3 fore,float weight){
                if(weight<=0)return;
                Aim(ali[legs[j]],leg,weight);Aim(ali[calves[j]],calf,weight);
                Aim(ali[arms[j]],upper,weight);Aim(lower,fore,weight);
            }
            bool leading=body.Lead==side;
            float drive=leading?1:-1;
            Limb(V(.14f*side,leading?-.12f:-.9f,leading?1:.27f),V(0,-1,leading?-.4f:-1.6f),
                V(side*.82f,-.55f,-drive*.75f),V(.23f*side,.09f,1),air);
            Limb(V(.09f*side,leading?.11f:-1,leading?1:-.32f),V(0,-.54f,-1),
                V(.4f*side,-.58f,-drive),V(-side*.2f,.77f-.5f*drive,1),body.Lift*.81f);
            Limb(V(.11f*side,-1,.16f+drive*.31f),V(0,-1,-.28f),
                V(.88f*side,-.81f,-.41f),V(.23f*side,-.78f,.51f),body.ReachDown);
            Limb(V(.15f*side,-1,.25f+.45f*drive),V(0,-1,-.38f),
                V(.84f*side,-.58f,-.31f),V(.44f*side,-.72f,.42f),body.Unfold*.58f*(1-tuck));
            // Outside forearm balances the turn while the inside elbow folds in.
            float brace=Mathf.Max(0,-side*pushOff);
            Aim(ali[arms[j]],V(side*.94f,-.36f,.25f),brace*.83f);
            Aim(lower,V(-side*.48f,.44f,.83f),Mathf.Max(0,side*pushOff)*.67f);
            Limb(V(.17f*side,-1,.49f+.19f*drive),V(0,-1,-.46f),V(side*.9f,-.47f,-.4f),
                V(side*.36f,-.7f,.28f),prepare);
            Limb(V(.19f*side,-1,.74f),V(0,-1,-.64f),V(side*.85f,-1,-.68f),V(side*.4f,-.78f,.5f),land*.72f);
            Limb(V(.26f*side,-1,.65f+side*.6f),V(0,-1,-.85f),V(side,-.18f,.4f),V(.45f*side,.43f,1),trip);
            Limb(V(.19f*side,-1,.35f),V(0,-1,-.49f),V(.68f*side,-1,side*.56f),V(0,-.14f,1),recover*.58f);
            Limb(V(.14f*side,.16f,1),V(0,-1,-.6f),V(.74f*side,-.58f,-.15f),V(.4f*side,-.72f,.55f),tuck);
            float skid=tuck*(1-curl);
            Limb(V(.12f*side,leading?.18f:-.36f,1),V(0,leading?-.2f:-1,leading?1:-.81f),
                V(.65f*side,-.57f,-drive*.82f),V(.3f*side,-.76f,.7f),skid*.77f);
            Limb(V(.27f*side,1,.27f),V(.06f*side,-1,-.39f),
                V(.55f*side,-.83f,.66f),V(-.22f*side,.7f,-.71f),curl);
            Limb(V(.15f*side,-1,.19f),V(0,-1,-.19f),V(.75f*side,-1,0),V(.35f*side,.85f,.67f),caught);
            if(wall>0){
                float reach=side*Mathf.Sin(cycle);
                Limb(V(run.WallSide*.24f,-.76f,.85f*reach),V(run.WallSide*.34f,-1,-.38f+.34f*reach),
                    V(side*.82f,-.27f,-reach),V(side*.25f,.19f,1),wall);
            }
            if(run.Flying&&j==1)Limb(V(.15f,-1,.27f),V(0,-1,-.56f),V(.42f,1,0),V(-.18f,1,.1f),air);
            if(run.Target!=null&&j==0)Limb(V(-.2f,-.4f,1),V(0,-.2f,1),V(-1,-.7f,-.4f),V(-.3f,-1,0),
                Mathf.Sin(run.Kick*Mathf.PI)*(1-air)*(1-tuck));
            foot.Rotate((leading?-14:13)*air*(1-descent),0,0);
            foot.rotation=Quaternion.Slerp(foot.rotation,ali.Root.rotation*flatFeet[j],Mathf.Max(caught,land*.8f));
            if(!ready){
                float kick=j==0&&run.Target!=null?Mathf.Sin(run.Kick*Mathf.PI):0;
                float plant=(1-air)*(1-caught)*(1-kick)*(1-.55f*trip)*(1-Ease(dip,0,.12f));
                feet[0,j].Track(run.Distance,Motion.Phase(run.Stride,side),run.Speed,Motion.Frequency(run.Speed),
                    plant*(1-curl),run.Height+run.BranchHeight+skate*.083f,tuck,skate);
                float swing=Motion.Arm(swingPhase,side);
                float pump=body.Drive*(1-skate)*(1-trip)*(1-land)*running;
                // Aim the elbow independently so the forearm can lead the hand.
                Aim(ali[arms[j]],V(side*(.21f+.12f*Mathf.Abs(bank)),-1,.91f*swing-.14f),.68f*pump);
                Aim(lower,V(-side*.105f,.13f+.78f*Motion.Arm(swingPhase-.048f,side),1),.72f*pump);
                ali[arms[j]].Rotate(ali.Root.right,(5*swing-9*bank*side)*running,Space.World);
                lower.Rotate(ali.Root.right,3.8f*running*side*Mathf.Sin(cycle-.52f),Space.World);
            }
        }
        float animTime=ready?Time.time:run.Time;
        float open=ready?.52f+.12f*Mathf.Sin(animTime*2):Mathf.Clamp01(.1f+air*.52f+trip*.78f+caught*.88f+tuck*.87f+land*.33f+Mathf.Abs(bank)*.2f);
        ali.Express(animTime,ready?.24f:trip+caught*.62f+air*.32f,ready?animTime*1.6f:cycle,open,.34f*trip,Mathf.Clamp01(trip+land*.6f+run.Focus*.8f),run.Flying,ready?null:body);
        float breath=ready?Mathf.Sin(animTime*2.6f):0;
        float dash=running*(1-tuck)*(1-air)*(1-caught);
        ali["Chest"].Rotate(6*body.Brace-7*body.Recoil,-11*body.WindupLean,4*body.Recoil);
        ali["Head"].Rotate(-4*body.Brace+6*body.Recoil,18*body.WindupLean,-3*body.Recoil);
        float styleLean=locker.Runner==1?5:locker.Runner==2?-2:locker.Runner==4?3:0;
        ali["Head"].Rotate(2.5f*dash*land,-3.3f*counter*dash,-2.4f*bank*dash);
        ali["Chest"].Rotate(-styleLean*dash-1.6f*breath,bank*6.5f,0);
        ali["Head"].Rotate(.9f*breath+4*body.StartLean-2*body.FollowHair,ready?Mathf.Sin(animTime*1.38f)*6:bank*7+lag*8+4*counter,body.WeightShift);
        for(int j=0;j<2;j++){
            float side=j==0?-1:1;
            var hand=ali[j==0?"Hand-1":"Hand1"];
            float swingLag=Motion.Arm(swingPhase-.13f,(int)side);
            hand.Rotate(6*body.Brace-8*body.Recoil,side*(4*body.Brace+5*swingLag*dash),side*5*body.WindupLean);
            hand.Rotate((ready?breath*3:Motion.Arm(swingPhase-.09f,(int)side)*5*running)*(1-tuck),0,side*(air*8+trip*11+tuck*17)+lag*8);
        }
        if(!run.Alive){
            float gag=Ease(run.Caught,.32f,.77f);
            if(run.Ending==Finale.FreezeFrame){
                // Dad presses pause. Ali holds a lopsided one-legged pose.
                Aim(ali[legs[1]],V(.2f,.25f,-1),gag);
                Aim(ali[arms[0]],V(-1,1,0),gag);
                ali["Chest"].Rotate(0,0,-13*gag);
            }else if(run.Ending==Finale.DinnerBell){
                float bounce=Mathf.Abs(Mathf.Sin(run.Caught*16))*gag;
                ali.Root.position+=Vector3.up*(.15f*bounce);
                for(int j=0;j<2;j++)Aim(ali[arms[j]],V(j==0?-1:1,1.3f,0),gag);
            }else ali["Head"].Rotate(-16*gag,0,11*gag);
        }
        float dodge=Cinematics.Pulse(.54f-run.Escape,.54f)*(1-air)*(1-tuck);
        float avoid=run.Lane==0?Mathf.Sign(run.X+.001f):run.Lane;
        float slipAway=0;
        foreach(var hazard in run.Items){
            if(!hazard.Locked||hazard.Done||hazard.Dangerous(run.Lane))continue;
            float seconds=(float)(hazard.At-run.Distance)/run.Speed;
            if(seconds<=0||seconds>Run.ThrowLead)continue;
            avoid=Mathf.Sign(run.Lane*Run.Width-hazard.Aim);
            slipAway=Ease(Run.ThrowLead-seconds,0,.49f)*running;
            break;
        }
        float leanAway=Mathf.Max(dodge,slipAway);
        ali["Chest"].Rotate(-6*leanAway,avoid*15*leanAway,-avoid*10*leanAway);
        ali["Head"].Rotate(8*leanAway,-avoid*22*leanAway,avoid*5*leanAway);
        if(!ready&&run.Alive){
            float sway=Mathf.Sin(cycle)*sprint*(1-wall)*(1-trip);
            switch(locker.Runner){
                case 1:ali["Chest"].Rotate(6*sprint,5*sway,0);break;
                case 2:ali["Chest"].Rotate(-2*sprint,7*sway,-5*sway);break;
                case 3:ali["Head"].Rotate(4*Mathf.Abs(sway),0,6*sway);break;
                case 4:ali["Chest"].Rotate(3*sprint,-5*sway,6*sway);break;
            }
        }
        float glance=body.Look*(1-air)*(1-trip);
        if(!ready){
            float side=body.LookSide;
            ali["Head"].Rotate(-5*glance+8*trip-4*recover,0,-5*side*glance);
            ali["Head"].Rotate(Vector3.up,side*63*glance,Space.World);
            ali["Chest"].Rotate(Vector3.up,side*24*glance,Space.World);
        }
        if(!ready&&curl>0){
            // Roll around the folded body's centre, keeping skull and pelvis clear of paving.
            Vector3 pivot=Vector3.Lerp(hip.position,ali["Head"].position,.42f);
            ali.Root.RotateAround(pivot,Vector3.right,360*body.Turn);
            float floor=run.Ground+run.Height;
            float lowest=Mathf.Min(hip.position.y-.15f,(ali["Head"].position+ali["Head"].up*.24f).y-.34f);
            for(int j=0;j<2;j++)lowest=Mathf.Min(lowest,ali[j==0?"Foot-1":"Foot1"].position.y-.16f);
            ali.Root.position+=Vector3.up*((floor-lowest)*curl);
        }
        view.fieldOfView=ready?48:Cinematics.Lens(run.CameraSpeed,run.SkateSpeed,body.Trail,run.Focus,trip,caught)-glance;
        // Settle the landing in two smooth stages without a camera kick during rolls.
        float rebound=Cinematics.Pulse(run.Time-dustAt-.07f,.23f)*(1-curl)*(1-caught);
        rebound=rebound*rebound*(3-2*rebound);
        float bump=run.Flash*Mathf.Sin(run.Time*41)*.066f+.009f*land*Mathf.Sin(run.Time*57);
        float cameraBob=.011f*Mathf.Cos(run.Stride*6*Mathf.PI)*(1-air)*(1-caught)*(1-tuck);
        if(stableCamera){cameraBob=bump=rebound=0;}
        float grade=Cinematics.Deck(run.Distance+3)-Cinematics.Deck(run.Distance);
        float deck=Mathf.Lerp(Cinematics.Deck(run.Distance),run.Ground,caught);
        deck+=run.BranchHeight*(1-caught);
        float chase=Mathf.SmoothStep(0,1,run.Pursuit/.7f);
        view.transform.position=ready?V(0,1.85f,-6.45f):V(run.CameraX*(.64f+.12f*chase-.21f*caught+.19f*wall)+bump,deck+.38f*(1-caught)+cameraBob+run.Altitude+2.55f+1.55f*chase+run.CameraY*.18f-.105f*land+.041f*rebound-2.21f*caught-.08f*trip,-5.73f-1.64f*chase+1.65f*caught);
        view.transform.rotation=Quaternion.Euler(ready?3:8.1f-3.1f*grade*(1-caught)+7.05f*chase+run.CameraY*1.5f-7.45f*caught+.82f*land-.33f*rebound,-body.Trail*.78f,body.Bank*1.23f);
        if(!ready&&stableCamera){
            var angles=view.transform.eulerAngles;
            view.transform.rotation=Quaternion.Euler(angles.x,0,0);
            view.fieldOfView=Mathf.Lerp(49,view.fieldOfView,caught);
        }
        ShowBranch();
        warning=null;
        Marker upcoming=null;
        float soonest=1.04f;
        int coinsUsed=0;
        for(int i=0;i<run.Items.Length;i++){
            Marker m=run.Items[i];float dz=(float)(m.At-run.Distance),eta=dz/run.Speed;
            if(m.Kind==Kind.Coin){
                if(ready||!run.Alive||m.Done||dz>=36||dz< -2)continue;
                var t=coinPool[coinsUsed];
                if(!t)t=coinPool[coinsUsed]=Instantiate(coin,transform);
                if(coinsUsed++>=visibleCoins)Visible(t,true);
                t.position=V(m.Lane*Run.Width,Course.Floor(m.At)+(run.OnBranch&&dz+run.SectionZ<37?Run.Deck(dz+run.SectionZ):0)+.79f+m.Lift+.05f*Mathf.Sin(run.Time*5+i),dz);
                if(m.Attraction>0||run.Flying){
                    float pull=m.Attraction>0?m.Attraction:3;
                    if(m.Attraction>0||Mathf.Abs(m.Lane*Run.Width-run.X)<.59f)
                        t.position=Vector3.Lerp(t.position,V(run.X,run.Ground+.84f+run.Height,.26f),Ease(pull-dz,0,pull-.5f));
                }
                bool stamp=Run.Stamp(m);
                t.localScale=Vector3.one*(stamp?.92f+.07f*Mathf.Sin(6*run.Time):.66f);
                t.rotation=Quaternion.Euler(0,36*Mathf.Sin(5*run.Time+i*.58f),0);
                continue;
            }
            if(ready||!run.Alive)continue;
            bool lane=Course.LaneHazard(m.Kind);
            if(m.Removed)continue;
            if(lane||(!m.Done&&Course.Overhead(m.Kind)))ShowHazard(m,dz);
            if(m.Kind==Kind.Truck&&run.Lane!=0)continue;
            if(!m.Done&&!lane&&eta>=0&&eta<soonest&&eta>Mathf.Max(run.Left(Power.Slipper),Mathf.Max(run.Guard,run.Left(Power.Balloon)))){
                upcoming=m;soonest=eta;
                warning=m.Throw?null:Course.Overhead(m.Kind)?Labels.Slide:m.Kind==Kind.High?Labels.Low:
                    m.Kind==Kind.Gap?Labels.Roof:eta>.67f?Labels.Ready:Labels.Jump;
            }
        }
        for(int j=coinsUsed;j<visibleCoins;j++)Visible(coinPool[j],false);
        visibleCoins=coinsUsed;
        Prompt(upcoming,soonest);
        if(run.CanRide)warning=run.Lane<0?"←  ﺭﺍﻮﯾﺩ":"ﺭﺍﻮﯾﺩ  →";
        if(run.WallSide!=0&&run.WallWeight>.8f)warning=Labels.Jump;
        Rival();
        DrawPowers();
        Family(0);Family(1);
        if(ready){
            ball.localPosition=BallStart;
            MenuPose(animTime);
            if(fitting){
                float spin=Time.unscaledTime-pickedAt;
                ali.Root.rotation=Quaternion.Euler(0,Mathf.SmoothStep(0,360,Mathf.Repeat(spin,5.2f)/5.2f),0);
                view.transform.position=V(-.19f,1.31f,-3.15f);
                view.transform.LookAt(V(-.19f,.83f,0));
                view.fieldOfView=47;
            }else if(Directing)EpisodePose();
            else if(opening>=0)OpeningPose(opening);
            else if(launch>=0&&lastOpening>=0)OpeningPose(lastOpening);
        }
        Atmosphere(animTime);
        FinishEffects(animTime);
        RecycleHazards();
    }
    void OnGUI(){
        if(run==null){
            GUI.color=navy;
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
            GUI.color=Color.white;
            if(poster)GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),poster,ScaleMode.ScaleAndCrop);
            if(titleArt)GUI.DrawTexture(new Rect(Screen.width*.06f,Screen.height*.09f,Screen.width*.88f,Screen.width*.44f),titleArt);
            return;
        }
        if(text==null){
            Font font=Resources.Load<Font>("Staged/Vazirmatn-Black");
            text=new GUIStyle(GUI.skin.box){font=font,fontSize=20,alignment=TextAnchor.MiddleCenter};
            text.normal.textColor=Color.white;
            button=new GUIStyle(GUI.skin.button){font=font,fontSize=21};
        }
        float w=Screen.width/400f;
        GUI.matrix=Matrix4x4.Scale(V(w,w,1));
        float top=(Screen.height-Screen.safeArea.yMax)/w+12,bottom=Screen.height/w-Screen.safeArea.y/w;
        if(opening>=0){
            if(opening>=1.37f)GUI.Label(new Rect(60,bottom-110,280,42),subtitles[(int)Line.Close]+"  •  ﺎﺑﺎﺑ",text);
            GUI.Label(new Rect(12,top,103,36),"ﺭﻮﺒﻋ",text);
            return;
        }
        if(launch>=0){
            GUI.color=new Color(1,.89f,.65f,StreetPlan.Fade(launch));
            GUI.DrawTexture(new Rect(0,0,400,Screen.height/w),Texture2D.whiteTexture);
            GUI.color=Color.white;return;
        }
        if(lettering==null)lettering=new GUIStyle{font=text.font,alignment=TextAnchor.MiddleCenter,wordWrap=false};
        if(ready){
            var prior=GUI.matrix;
            // Use the entire safe width on phones. Fit a minimum-height portrait
            // canvas on shorter screens so controls never leave the safe area.
            float fit=Mathf.Min(1,(bottom-top)/MenuMetrics.Minimum);
            if(fit<1){
                Round(new Rect(0,0,400,Screen.height/w),navy,0);
                GUIUtility.ScaleAroundPivot(new Vector2(fit,fit),new Vector2(200,top));
            }
            if(coachStep>=0){CoachCard(top,top+(bottom-top)/fit);GUI.matrix=prior;return;}
            DrawMenu(top,top+(bottom-top)/fit);
            GUI.matrix=prior;
            if(Time.unscaledTime-rewardStart<1.72f)RewardToast(top);
            else if(Time.unscaledTime<noticeUntil)Badge(new Rect(92,top+54,216,40),notice,18);
            return;
        }
        if(!run.Paused&&run.Caption>0&&(run.Alive||run.Capturing)){
            int id=(int)run.Reaction;
            var rect=new Rect(140,bottom-100,169,38);
            Round(rect,navy,14);
            Letter(rect,subtitles[id],15,cream);
        }
        if(run.Capturing)return;
        if(!run.Paused&&run.Alive&&race?.trace!=null&&race.trace.Length>0)
            Badge(new Rect(63,bottom-147,274,32),RaceLabel(),15);
        if(run.Paused||!run.Alive){
            var original=GUI.matrix;
            float fitResult=Mathf.Min(1,(bottom-top)/565);
            GUIUtility.ScaleAroundPivot(new Vector2(fitResult,fitResult),new Vector2(200,top));
            float safeBottom=top+(bottom-top)/fitResult;
            if(!Spot(top,safeBottom))Results(top,safeBottom);
            GUI.matrix=original;return;
        }
        if(dailyRun)Badge(new Rect(65,bottom-147,270,32),friendMeters>0?Digits(friendMeters)+" "+"ﺮﺘﻣ ﻪﺑ ﻑﺪﻫ":official?"ﺯﻭﺮﻣﺍ ﺶﻟﺎﭼ":"ﺩﺍﺯﺁ ﻦﯾﺮﻤﺗ",15);
        else if(story>=0&&!run.AtGate&&!run.OnBranch&&run.PrizeTime<=0)
            Badge(new Rect(65,bottom-147,270,32),targets[story]+"  •  "+Digits(StoryProgress()),15);
        RunHeader(top,bottom);
        if(run.Expanded){
            int city=(int)Journey.Route((int)(run.Distance/Run.Span),false);
            if(city>=7&&run.SectionZ<5&&!run.AtGate)
                Badge(new Rect(89,bottom-147,222,32),city==7?"ﻥﺎﺷﺎﮐ ﯼﺪﻤﺤﻣ ﻞﮔ ﻍﺎﺑ":"ﺩﺰﯾ ﯼﺎﻫ‌ﻡﺎﺑ",16);
            else if(run.PrizeTime>0)Badge(new Rect(90,bottom-147,220,32),"ﺯﺎﯿﺘﻣﺍ ۲۵۰ ﻭ ﻪﮑﺳ ۸",15);
            else if(run.AtGate)Badge(new Rect(84,bottom-147,232,32),run.GateSide<0?"←  ﺮﺒﻧﺎﯿﻣ":"ﺮﺒﻧﺎﯿﻣ  →",17);
            else if(run.OnBranch)Badge(new Rect(90,bottom-147,220,32),run.Convoy?"ﺎﻫ ﻦﯿﺷﺎﻣ ﻦﯿﺑ ﺵﺮﭘ":"ﯽﻔﺨﻣ ﺭﺬﮔ",16);
        }
        if(run.Festival)Badge(new Rect(83,bottom-147,234,32),FestivalText(),15);
        if(sign!=0)DrawPrompt(top);
        else if(run.Escape>.17f&&run.Dodges>0&&run.Time-lastSidestep<.4f)Badge(new Rect(159,top+63,226,39),"!ﯼﺩﺍﺩ ﯽﻟﺎﺧ ﺎﺟ",17);
        else if(warning!=null||run.Time-close<.5f)
            Badge(new Rect(153,top+61,234,42),warning??Labels.Close,19);
        Timers(top);
        Badge(new Rect(12,bottom-51,126,40),Digits(run.Score),19);
        if(run.Chain>0){
            Color previous=GUI.color;
            GUI.color=Color.Lerp(new Color(1,.79f,.26f),Color.white,Cinematics.Pulse(run.Time-coinTimes[run.Coins%5],.18f));
            Badge(new Rect(148,bottom-51,90,40),"×"+Digits(run.Multiplier),19);
            Round(new Rect(158,bottom-20,70*Mathf.Clamp01(run.ChainTime/(Run.ChainWindow+(run.Mastery>=1?.24f:0))),3),honey,1.5f);
            GUI.color=previous;
        }
        Badge(new Rect(12,bottom-96,126,38),Digits((int)run.Distance)+" ﺮﺘﻣ",19);
    }
}
}
