using UnityEngine;
using static Tehran.StreetMesh;
namespace Tehran {
public sealed partial class ChaseGame {
    // All details are batched into the existing eight-metre district meshes.
    static void Planter(StreetMesh m,float x,float y,float z,int seed){
        var red=Paint(seed%2==0?0xc92829:0xff6774).linear;
        m.Box(clay,V(x,y+.135f,z),V(.31f,.27f,.32f),0,0,1.32f);
        m.Box(cedar,V(x,y+.28f,z),V(.415f,.05f,.426f));
        for(int k=0;k<5;k++){
            float a=seed+k*2.4f;
            Vector3 flower=V(x+.16f*Mathf.Cos(a),y+.51f+.085f*Mathf.Sin(3*a),z+.16f*Mathf.Sin(a));
            m.Rod(leafGreen,V(x,y+.3f,z),flower,.016f);
            for(int j=0;j<4;j++)m.Leaf(j%2==0?leafGreen:pistachio,flower-Vector3.up*.095f,j<2?1:-1,1.07f,a+j);
            for(int j=0;j<5;j++)m.Leaf(j%2==0?red:red*.68f,flower,1,.49f,1.257f*j);
        }
    }
    static void Balcony(StreetMesh m,int s,float y,float z,int variant){
        m.Box(sand,V(s*6.28f,y,z),V(.91f,.13f,2.7f));
        m.Box(iron,V(s*5.87f,y+.72f,z),V(.064f,.07f,2.68f));
        for(int j=-5;j<=5;j++)
            m.Box(iron,V(s*5.87f,y+.37f,z+.26f*j),V(.032f,.67f,.035f));
        Planter(m,s*6.18f,y+.07f,z-.85f,variant);
        Planter(m,s*6.21f,y+.07f,z+.69f,variant+1);
    }
    static void RoofGarden(StreetMesh m,int s,int variant,float z){
        for(int k=0;k<3;k++)Planter(m,s*3.13f,2.52f,z-1.6f-k*.53f,variant+k);
        // Sheet-metal cooler with separate fins, duct and service conduit.
        Vector3 p=V(s*3.55f,3.04f,z+1.62f);
        m.Box(enamel,p,V(.92f,1,1.04f));
        m.Box(iron,p+V(0,0,-.52f),V(.79f,.84f,.03f));
        m.Box(iron,p+V(-s*.46f,0,0),V(.03f,.84f,.9f));
        for(int j=-4;j<=4;j++){
            m.Box(Chrome.linear,p+V(0,j*.087f,-.56f),V(.8f,.035f,.09f),21);
            m.Box(Chrome.linear,p+V(-s*.504f,j*.087f,0),V(.092f,.035f,.9f),0,-s*21);
        }
        m.Box(Chrome.linear,p+V(0,.52f,0),V(1.02f,.064f,1.11f));
        m.Box(iron,p+V(s*.86f,-.1f,0),V(.89f,.54f,.67f));
        m.Rod(iron,V(s*5,2.5f,z),V(s*5,5.63f,z),.042f);
        for(int j=0;j<4;j++)
            m.Rod(iron,V(s*5-.73f+j*.11f,5.5f-j*.23f,z),V(s*5+.73f-j*.11f,5.5f-j*.23f,z),.032f);
        for(int k=0;k<9;k++){
            float t=k*.125f;
            m.Box(k%2==0?lapis:enamel,V(2.706f*s,2.23f,t*7.7f+.15f),V(.053f,.255f,.37f),45);
        }
    }
    // One cloth draw per dye. Corrugate the panels in depth so folds catch light.
    void HangRugs(Transform group,int variant,Material textile){
        var vertices=new System.Collections.Generic.List<Vector3>();
        var uvs=new System.Collections.Generic.List<Vector2>();
        var indices=new System.Collections.Generic.List<int>();
        for(int j=0;j<16;j++)for(int s=-1;s<=1;s+=2){
            if(((j+(s>0?1:0))&1)!=variant)continue;
            int first=vertices.Count;
            for(int k=0;k<=20;k++){
                float u=k/20f;
                float x=s*(3.28f+.031f*Mathf.Sin(k*1.52f));
                float z=j*4+.62f+u*2.73f;
                vertices.Add(V(x,1.32f+.034f*Mathf.Cos(2*k),z));
                vertices.Add(V(x,3.91f,z));
                uvs.Add(new Vector2(u,0));uvs.Add(new Vector2(u,1));
                if(k==0)continue;
                int a=first+(k-1)*2;
                if(s<0)indices.AddRange(new[]{a,a+1,a+2,a+2,a+1,a+3});
                else indices.AddRange(new[]{a,a+2,a+1,a+2,a+3,a+1});
            }
        }
        var rug=new Mesh{name="Woven displays"};
        rug.SetVertices(vertices);rug.SetUVs(0,uvs);rug.SetTriangles(indices,0);
        rug.RecalculateNormals();rug.RecalculateBounds();
        ShowMesh(group,rug,Vector3.zero,textile);
    }
}
}
