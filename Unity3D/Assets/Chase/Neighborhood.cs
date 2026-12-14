using UnityEngine;
using System.Collections.Generic;

namespace Tehran {
public sealed partial class ChaseGame {
    sealed class Block {
        public readonly Transform[,] houses=new Transform[2,8];
        public readonly Transform[] lines=new Transform[2];
        public readonly List<Transform> leaves=new List<Transform>();
        public int number=int.MinValue;
    }
    readonly Block[] blocks={new Block(),new Block(),new Block()};
    public GameObject grading;
    // Keep motion pivots separate, but submit their rigid trim once per material.
    void BatchTrim(Transform owner){
        var batches=new Dictionary<Material,List<CombineInstance>>();
        foreach(var part in owner.GetComponentsInChildren<MeshFilter>()){
            var mat=part.GetComponent<Renderer>().sharedMaterial;
            if(!batches.TryGetValue(mat,out var parts))batches[mat]=parts=new List<CombineInstance>();
            parts.Add(new CombineInstance{mesh=part.sharedMesh,transform=owner.worldToLocalMatrix*part.transform.localToWorldMatrix});
            part.gameObject.SetActive(false);part.transform.SetParent(null,false);
            Destroy(part.gameObject);
        }
        foreach(var pair in batches){
            var output=Group("Trim",owner,Vector3.zero);
            var mesh=new Mesh();mesh.CombineMeshes(pair.Value.ToArray());
            output.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            output.gameObject.AddComponent<MeshRenderer>().sharedMaterial=pair.Key;
        }
    }
    Transform Clothesline(Transform parent){
        var line=new GameObject("Courtyard laundry").transform;
        line.SetParent(parent,false);
        Box(line,ink,Vector3.zero,V(6.6f,.016f,.016f));
        for(int i=0;i<5;i++){
            float x=(i-2)*1.13f;
            var cloth=new GameObject("Cloth").transform;
            cloth.SetParent(line,false);cloth.localPosition=V(x,0,0);
            float h=i%2==0?.79f:1.04f;
            Box(cloth,i==2?scarlet:i%2==0?teal:linen,V(0,-h/2,0),V(.92f,h,.018f));
            for(int j=-1;j<=1;j+=2){
                Box(cloth,i%2==0?linen:teal,V(0,-h+.115f+.027f*j,-.012f),V(.92f,.017f,.008f));
                Box(cloth,gold,V(j*.34f,0,-.015f),V(.034f,.096f,.03f));
            }
            BatchTrim(cloth);
        }
        // Keep only the five pivots animated, including their trim.
        return line;
    }
    Material linen;
    void PrepareStreets(){
        linen=Cast.Paint(new Color(1,.92f,.74f));
        var template=Clothesline(road[0]);
        for(int i=0;i<3;i++){
            var block=blocks[i];
            foreach(var part in road[i].GetComponentsInChildren<Transform>(true)){
                if(part.name.StartsWith("House ")&&int.TryParse(part.name.Substring(part.name.Length-1),out int id)&&id<8)
                    block.houses[part.name.StartsWith("House -")?0:1,id]=part;
                if(part.name.EndsWith(" canopy"))block.leaves.Add(part);
            }
            for(int j=0;j<2;j++)block.lines[j]=i==0&&j==0?template:Instantiate(template,road[i]);
        }
    }
    void Wind(Transform line,float time){
        for(int i=1;i<line.childCount;i++)
            line.GetChild(i).localRotation=Quaternion.Euler(7+7*Mathf.Sin(2.4f*time+i)+3*Mathf.Cos(4*time-i),0,1.5f*Mathf.Sin(time+i));
    }
    void Streets(float distance,float time){
        int section=(int)run.Distance/64;
        for(int relative=-1;relative<=1;relative++){
            int number=section+relative,index=(number%3+3)%3;
            var root=road[index];var block=blocks[index];
            root.position=V(0,0,64*relative-distance);
            root.gameObject.SetActive(relative>=0||distance<10);
            if(!root.gameObject.activeSelf)continue;
            if(index==2)Roof.gameObject.SetActive(number>=0);
            if(block.number!=number){
                block.number=number;
                for(int side=0;side<2;side++)for(int h=0;h<8;h++){
                    var t=block.houses[side,h];var pos=t.localPosition;
                    pos.z=StreetPlan.Slot(number,side,h)*8;t.localPosition=pos;
                }
                for(int j=0;j<2;j++)block.lines[j].localPosition=V(0,6.35f,StreetPlan.Line(number,j));
            }
            float far=preset==0?34:52;
            foreach(var house in block.houses){
                float ahead=house.position.z;
                house.gameObject.SetActive(ahead>=-12&&ahead<far);
            }
            foreach(var leaf in block.leaves){
                float z=leaf.position.z;bool near=index!=2&&z>=-10&&z<far;
                leaf.gameObject.SetActive(near);
                if(near)leaf.localPosition=V(.055f*Mathf.Sin(time*1.7f+leaf.parent.localPosition.z),.018f*Mathf.Cos(time*2),0);
            }
            for(int j=0;j<2;j++){
                var line=block.lines[j];
                float z=line.position.z;line.gameObject.SetActive(index!=2&&z>=-8&&z<far&&(preset>0||j==0));
                if(line.gameObject.activeSelf)Wind(line,time+number+j);
            }
        }
    }
    static Vector4 Contact(Transform t,float radius,float weight){
        Vector3 pos=t.position;
        return new Vector4(pos.x,pos.z,1/(radius*radius),t.gameObject.activeInHierarchy?weight:0);
    }
    void Atmosphere(float time){
        Shader.SetGlobalFloat("_AlleyTime",time);
        Shader.SetGlobalFloat("_ChaseFloor",ready?0:run.Ground);
        Shader.SetGlobalFloat("_Sprint",ready?0:Mathf.Clamp01((run.Speed-8)/4.7f)*(1-run.Caught));
        Shader.SetGlobalVector("_AliContact",Contact(ali.Root,.43f,.48f/(1+run.Height*3)));
        Shader.SetGlobalVector("_MumContact",Contact(parents[0].Root,.55f,.39f));
        Shader.SetGlobalVector("_DadContact",Contact(parents[1].Root,.52f,.39f));
        sky.position=V(-13+view.transform.position.x*.16f,15,73);
    }
}
}
