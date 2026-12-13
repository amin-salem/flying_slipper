using System.Collections.Generic;
using UnityEngine;

// Standalone Unity lab scene. Add this to an empty GameObject in a URP scene.
// Import Resources/*.glb as prefabs with Unity glTFast.
public sealed class AlleyTrial : MonoBehaviour
{
    class Event {
        public string kind;
        public float at;
        public int lane;
        public Transform model;
        public bool resolved;
    }
    readonly List<Event> events = new List<Event>();
    readonly Dictionary<string, Transform> joints = new Dictionary<string, Transform>();
    readonly Transform[] sections = new Transform[7];
    Camera view;
    Transform kid;
    float distance, elapsed, jump, crouch, magnet;
    int lane, coins, hearts = 3;
    bool shield, stopped;
    Vector2 start;
    string warning = "";
    Transform Spawn(string id) {
        var prefab = Resources.Load<GameObject>(id);
        if (!prefab) throw new System.InvalidOperationException("Import GLB prefab first: "+id);
        return Instantiate(prefab,transform).transform;
    }
    void Add(string id, int track, float at) {
        var model=Spawn(id=="high"||id=="low"||id=="bounce"?"slipper":id);
        model.gameObject.SetActive(false);
        events.Add(new Event{kind=id,lane=track,at=at,model=model});
    }
    void Start() {
        view=Camera.main;
        if(!view) view=new GameObject("Trial Camera").AddComponent<Camera>();
        view.fieldOfView=54;
        view.farClipPlane=95;
        view.clearFlags=CameraClearFlags.SolidColor;
        view.backgroundColor=new Color(.56f,.82f,1);
        RenderSettings.fog=true;
        RenderSettings.fogMode=FogMode.ExponentialSquared;
        RenderSettings.fogDensity=.029f;
        RenderSettings.fogColor=new Color(.99f,.94f,.87f);
        kid=Spawn("Ali");
        foreach(var joint in kid.GetComponentsInChildren<Transform>()) joints[joint.name]=joint;
        if(joints.TryGetValue("Head",out var head)&&head.forward.z<0)
            kid.Rotate(0,180,0);
        for(int i=0;i<sections.Length;i++)sections[i]=Spawn("Alley"+i%4);
        string[] obstacles={"pot","books","tray","ball","laundry"};
        int[] tracks={0,1,-1,0,1,0,-1,1,0,-1};
        string[] types={"bounce","low","high"};
        for(int j=0;j<10;j++) {
            float d=78*j;
            Add(obstacles[j%5],tracks[j],d+30);
            if(j>4&&j!=9)Add("pot",tracks[j]==1?0:1,d+30);
            for(int i=0;i<6;i++) Add("coin",tracks[j]==1?-1:1,d+16+i*2.7f);
            if(j>0)Add(types[j%3],0,d+61);
            if(j==0||j==4||j==7)Add("shield",0,d+48);
            if(j==1||j==5)Add("magnet",0,d+9);
            for(int i=0;i<4;i++)Add("coin",0,d+67+i*2);
        }
    }
    void SetAngle(string part,float angle) {
        if(joints.TryGetValue(part,out var t)) t.localRotation=Quaternion.Euler(angle,0,0);
    }
    void Update() {
        if(stopped)return;
        float dt=Time.deltaTime;
        elapsed+=dt;
        float speed=8+elapsed*.065f;
        distance+=dt*speed;
        Vector2 gesture=Vector2.zero;
        if(Input.GetMouseButtonDown(0))start=Input.mousePosition;
        if(Input.GetMouseButtonUp(0))gesture=(Vector2)Input.mousePosition-start;
        bool side=Mathf.Abs(gesture.x)>Mathf.Abs(gesture.y);
        if(Input.GetKeyDown(KeyCode.LeftArrow)||(side&&gesture.x < -18))lane--;
        if(Input.GetKeyDown(KeyCode.RightArrow)||(side&&gesture.x > 18))lane++;
        lane=Mathf.Clamp(lane,-1,1);
        if((Input.GetKeyDown(KeyCode.UpArrow)||(!side&&gesture.y>18))&&jump<=0){jump=.86f;crouch=0;}
        if(Input.GetKeyDown(KeyCode.DownArrow)||(!side&&gesture.y< -18)){jump=0;crouch=.72f;}
        jump=Mathf.Max(0,jump-dt);crouch-=dt;magnet-=dt;
        float x=Mathf.MoveTowards(kid.position.x,2*lane,dt*11.5f);
        float y=jump*(.86f-jump)*8.4f/(.86f*.86f);
        kid.position=new Vector3(x,y-(crouch>0?.69f:0),0);
        for(int s=-1;s<=1;s+=2) {
            float v=Mathf.Sin(distance*1.72f)*s;
            SetAngle("Thigh"+s,crouch>0?79:jump>0?s*48:v*50+12);
            SetAngle("Shin"+s,crouch>0?-10:jump>0?-57:v*26-28);
            SetAngle("Arm"+s,-53*v-28);
            SetAngle("Forearm"+s,75);
        }
        SetAngle("Spine",crouch>0?-36:9);
        view.transform.position=new Vector3(x*.56f,3.52f+y*.14f,-6.53f);
        view.transform.LookAt(new Vector3(x*.41f,1.83f,4));
        for(int i=0;i<7;i++) sections[i].position=Vector3.forward*(66-(distance+156-i*12)%84);
        warning="";
        foreach(var e in events) {
            if(e.resolved)continue;
            float dz=e.at-distance,t=dz/speed;
            if(dz>49)continue;
            string k=e.kind;
            bool attack=k=="low"||k=="high"||k=="bounce";
            float dx=Mathf.Abs(x-e.lane*2);
            var p=new Vector3(e.lane*2,0,dz);
            e.model.gameObject.SetActive(!attack||t<.79f);
            if(k=="coin"||k=="shield"||k=="magnet"){
                p.y=1;
                if(magnet>0&&k=="coin")p=Vector3.Lerp(p,new Vector3(x,y+1,0),1-dz/6);
                if(dz<=0&&(dx<1||magnet>0&&k=="coin")){
                    if(k=="coin")coins++;
                    if(k=="shield")shield=true;
                    if(k=="magnet")magnet=8;
                }
            }else{
                if(attack){
                    if(t<1.6f)warning=k=="high"?"STAY LOW":k=="bounce"&&t>.48f?"WAIT":"JUMP";
                    p=new Vector3(x-1.6f*t,k=="high"?2.62f:k=="low"?.36f:.32f+Mathf.Abs(Mathf.Sin(t*6.54f))*1.28f,-5*t);
                    e.model.Rotate(0,dt*800,0);
                }
                if(k=="laundry"&&t<1.38f)warning="SLIDE";
                if(dz<=0){
                    bool hit=attack?(k=="high"?y>.32f:y<.65f):k=="laundry"?crouch<=0:dx<.84f&&y<1;
                    if(hit){if(shield)shield=false;else hearts--;}
                }
            }
            e.model.position=p;
            if(dz<=0){e.model.gameObject.SetActive(false);e.resolved=true;}
        }
        stopped=hearts<=0||distance>=780;
    }
    void OnGUI(){
        GUI.matrix=Matrix4x4.Scale(Vector3.one*Screen.width/400f);
        GUI.Box(new Rect(30,32,340,36),$"{(int)distance} m     {coins} coins     {hearts} lives     {warning}");
        if(stopped && GUI.Button(new Rect(100,190,200,60),"Replay")){
            distance=elapsed=jump=crouch=magnet=0;lane=coins=0;hearts=3;shield=stopped=false;
            kid.position=Vector3.zero;
            foreach(var e in events){e.resolved=false;e.model.gameObject.SetActive(false);}
        }
    }
}
