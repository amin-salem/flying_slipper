using UnityEngine;
namespace Tehran {
public sealed partial class ChaseGame {
    Transform yard,ball,pool,rope,branch,emblem;
    readonly Transform[] fish=new Transform[3],tails=new Transform[3];
    float launch=-1;
    const float LaunchTime=.72f;
    static Transform Group(string label,Transform parent,Vector3 position){
        var t=new GameObject(label).transform;
        t.SetParent(parent,false);t.localPosition=position;return t;
    }
    static Transform Oval(Transform parent,Material material,Vector3 position,Vector3 size){
        var go=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Discard(go.GetComponent<Collider>());
        go.transform.SetParent(parent,false);go.transform.localPosition=position;go.transform.localScale=size;
        go.GetComponent<Renderer>().sharedMaterial=material;
        return go.transform;
    }
    void BuildYard(){
        yard=Group("Grandmother's courtyard",transform,Vector3.zero);
        DressYard();
        emblem=Instantiate(props[0],yard);
        emblem.name="Flying slipper emblem";
        foreach(var r in emblem.GetComponentsInChildren<Renderer>()){
            r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.receiveShadows=false;
        }
        var facade=Instantiate(blocks[0].houses[0,4],yard);
        facade.localPosition=V(0,0,4.8f);facade.localRotation=Quaternion.identity;
        var tree=Instantiate(System.Array.Find(road[0].GetComponentsInChildren<Transform>(),t=>t.name=="Plane tree 1"),yard);
        tree.localPosition=V(-2.2f,0,2.7f);tree.localScale=Vector3.one;
        branch=System.Array.Find(tree.GetComponentsInChildren<Transform>(),t=>t.name=="Plane tree 1 canopy");
        rope=Instantiate(blocks[0].lines[0],yard);rope.localPosition=V(0,3.06f,3.4f);
        for(int i=0;i<5;i++){
            var planter=Instantiate(pot,yard);planter.gameObject.SetActive(true);
            planter.localPosition=V((i%2==0?1:-1)*(1.36f+i*.21f),0,.38f+i*.66f);
            planter.localScale=Vector3.one*(.56f+.09f*(i%3));
        }
        ball=new Cast("ball",yard).Root;ball.localPosition=V(-.49f,.008f,-.27f);
        ball.localScale=Vector3.one*.45f;
        pool=Group("Fountain",yard,V(.92f,0,-.17f));
        var water=Cast.Paint(Color.white);water.SetFloat("_Water",1);
        var blue=Cast.Paint(new Color(.03f,.32f,.53f));
        var orange=Cast.Paint(new Color(1,.32f,.024f));
        var disk=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Discard(disk.GetComponent<Collider>());disk.transform.SetParent(pool,false);
        disk.transform.localPosition=V(0,.15f,0);disk.transform.localScale=V(1.43f,.008f,1.43f);
        disk.GetComponent<Renderer>().sharedMaterial=water;
        var border=Group("Mosaic surround",pool,Vector3.zero);
        for(int i=0;i<16;i++){
            float a=i*Mathf.PI/8;
            var tile=Group("Glazed tile",border,V(.73f*Mathf.Sin(a),0,.73f*Mathf.Cos(a)));
            tile.localRotation=Quaternion.Euler(0,22.5f*i,0);
            Box(tile,i%2==0?teal:blue,V(0,.105f,0),V(.292f,.21f,.1f));
            Box(tile,linen,V(0,.215f,0),V(.307f,.029f,.135f));
            Box(tile,gold,V(0,.11f,.052f),V(.078f,.078f,.009f)).localRotation=Quaternion.Euler(0,0,45);
        }
        BatchTrim(border);
        for(int i=0;i<fish.Length;i++){
            var f=fish[i]=Group("Goldfish",pool,Vector3.zero);
            Oval(f,orange,Vector3.zero,V(.075f,.038f,.166f));
            Oval(f,linen,V(0,.014f,.018f),V(.061f,.012f,.026f));
            tails[i]=Group("Fins",f,V(0,0,-.064f));
            for(int side=-1;side<=1;side+=2){
                Oval(tails[i],scarlet,V(.021f*side,0,-.03f),V(.045f,.017f,.089f)).localRotation=Quaternion.Euler(0,-side*29,0);
                Oval(f,ink,V(.023f*side,.011f,.051f),Vector3.one*.014f);
            }
        }
        Box(pool,teal,V(0,.244f,0),V(.12f,.18f,.12f));
        Oval(pool,linen,V(0,.337f,0),V(.33f,.068f,.33f));
        for(int i=0;i<9;i++)drops[i]=Oval(pool,water,Vector3.zero,Vector3.one*.033f);
    }
    readonly Transform[] drops=new Transform[9];
    void YardMotion(float t){
        Wind(rope,t);
        branch.localPosition=V(.055f*Mathf.Sin(t*1.7f),0,0);
        for(int i=0;i<fish.Length;i++){
            float a=t*(.61f+i*.12f)+i*2.09f;
            float radius=.32f+i*.114f;
            fish[i].localPosition=V(radius*Mathf.Sin(a),.16f,radius*Mathf.Cos(a));
            fish[i].localRotation=Quaternion.Euler(0,a*Mathf.Rad2Deg+90,0);
            tails[i].localRotation=Quaternion.Euler(0,22*Mathf.Sin(t*12+i),0);
        }
        for(int i=0;i<drops.Length;i++){
            float u=Mathf.Repeat(t*1.43f+i*.235f,1);
            drops[i].localPosition=V(.22f*u*Mathf.Sin(i*2.4f),.36f+.88f*u*(1-u)-.2f*u,.22f*u*Mathf.Cos(i*2.4f));
        }
    }
    // Place the ankle on the ball or paving using actual bone lengths.
    void RestLeg(int j,Vector3 target){
        var upper=ali[legs[j]];var knee=ali[calves[j]];var foot=ali[j==0?"Foot-1":"Foot1"];
        Vector3 delta=target-upper.position;
        float a=Vector3.Distance(knee.position,upper.position),b=Vector3.Distance(foot.position,knee.position);
        float d=Mathf.Clamp(delta.magnitude,Mathf.Abs(a-b)+.0001f,a+b-.0001f);
        var axis=delta.normalized;
        var pole=Vector3.ProjectOnPlane(V(j==0?-.44f:.16f,0,-1),axis).normalized;
        float along=(a*a+d*d-b*b)/(2*d);
        var joint=axis*along+pole*Mathf.Sqrt(Mathf.Max(0,a*a-along*along));
        upper.rotation=Quaternion.FromToRotation(knee.position-upper.position,joint)*upper.rotation;
        knee.rotation=Quaternion.FromToRotation(foot.position-knee.position,target-knee.position)*knee.rotation;
        foot.rotation=Quaternion.Euler(0,j==0?12:-9,0)*flatFeet[j];
    }
    void MenuPose(float time){
        YardMotion(time);
        ali.Root.position=V(-.19f,0,0);
        ali.Root.rotation=Quaternion.Euler(0,-8,-3);
        var hip=ali["Root"];hip.localPosition=V(0,.65f,0);
        RestLeg(0,ball.position+V(.006f,.497f,.062f));
        RestLeg(1,V(-.032f,.164f,.032f));
        Aim(ali["Chest"],V(.03f,1,-.05f),1);
        Aim(ali["Head"],V(.08f,1,-.09f),.7f);
        for(int j=0;j<2;j++){
            float side=j==0?-1:1;
            Aim(ali[arms[j]],V(side*.69f,-1,.12f),1);
            Aim(ali[j==0?"Lower-1":"Lower1"],V(-side*.65f,-.53f,.8f),1);
        }
        float swagger=.5f+.5f*Mathf.Sin(time*1.52f);
        ali["Chest"].Rotate(-1.5f*swagger,4*swagger,-1.7f*swagger);
        ali["Head"].Rotate(2*swagger,-6*swagger,2*swagger);
        float beat=Mathf.Sin(time*2.7f);
        if(previewRunner==1)ali["Head"].Rotate(6*beat,10*beat,0);
        if(previewRunner==2)ali["Chest"].Rotate(-3,9*beat,-4);
        if(previewRunner==3)ali["Head"].Rotate(7*Mathf.Sin(5*time),-4,9*beat);
        if(previewRunner==4)ali["Chest"].Rotate(4,13*beat,5*beat);
        float push=launch<0?0:Ease(launch,0,.5f);
        view.transform.position=V(.109f*Mathf.Sin(time*.63f),1.78f,-5.22f+.4f*push+.052f*Mathf.Cos(time*.7f));
        view.transform.rotation=Quaternion.Euler(8.7f,-1.02f*Mathf.Sin(time*.63f),0);
        float fit=2*Mathf.Atan(.166f/Mathf.Max(.28f,view.aspect))*Mathf.Rad2Deg;
        view.fieldOfView=Mathf.Max(41,fit)-2*push;
        float settle=1-Motion.Ease(0,1.42f,Time.unscaledTime-arrived);
        view.transform.position+=V(.48f*settle,.32f*settle,-.7f*settle);
        view.transform.rotation*=Quaternion.Euler(2*settle,-4*settle,0);
        if(dressing){
            ali.Root.rotation=Quaternion.Euler(0,-8+Mathf.Sin(time*1.6f)*22,-3);
            float turn=Locker.Reveal(Time.unscaledTime-pickedAt);
            ali.Root.Rotate(0,42*(1-turn),0);
            view.transform.position=V(-.17f,1.49f,-4.14f);
            view.transform.rotation=Quaternion.Euler(7.5f,0,0);
        }
        emblem.gameObject.SetActive(false);
    }
}
}
