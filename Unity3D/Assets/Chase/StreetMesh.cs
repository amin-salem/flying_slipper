using UnityEngine;
using System.Collections.Generic;

namespace Tehran {
// Build each prop once. Hard edges use split normals, with a single vertex-colour draw.
sealed class StreetMesh {
    readonly List<Vector3> vertices=new List<Vector3>();
    readonly List<Color> colors=new List<Color>();
    readonly List<int> indices=new List<int>();
    static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
    void Quad(Color color,Vector3 a,Vector3 b,Vector3 c,Vector3 d){
        int n=vertices.Count;
        vertices.Add(a);vertices.Add(b);vertices.Add(c);vertices.Add(d);
        for(int i=0;i<4;i++)colors.Add(color);
        indices.Add(n);indices.Add(n+1);indices.Add(n+2);
        indices.Add(n);indices.Add(n+2);indices.Add(n+3);
    }
    public void Box(Color color,Vector3 center,Vector3 size,float pitch=0,float roll=0,float taper=1){
        Quaternion q=Quaternion.Euler(pitch,0,roll);
        Vector3 P(int x,int y,int z)=>center+q*Vector3.Scale(size,V(x*(y>0?taper:1),y,z*(y>0?taper:1)))*.5f;
        var a=P(-1,-1,-1);var b=P(1,-1,-1);var c=P(1,-1,1);var d=P(-1,-1,1);
        var e=P(-1,1,-1);var f=P(1,1,-1);var g=P(1,1,1);var h=P(-1,1,1);
        Quad(color,a,b,c,d);Quad(color,e,h,g,f);Quad(color,a,e,f,b);
        Quad(color,b,f,g,c);Quad(color,c,g,h,d);Quad(color,d,h,e,a);
    }
    public void Leaf(Color c,Vector3 start,int side,float size=1,float angle=0){
        var q=Quaternion.Euler(0,0,angle*Mathf.Rad2Deg);
        Vector3 P(float x,float y,float z)=>start+q*V(x*side,y,z)*size;
        var tip=P(.124f,-.091f,-.031f);var mid=P(.065f,-.05f,-.055f);
        Quad(c,start,P(.093f,.007f,-.024f),tip,mid);
        Quad(c*.77f,start,mid,tip,P(.016f,-.084f,-.024f));
    }
    public void Orb(Color color,Vector3 center,Vector3 size){
        Vector3 Point(int i,int j){
            float a=i*Mathf.PI/5,b=j*Mathf.PI/4;
            return center+.5f*Vector3.Scale(size,V(Mathf.Cos(a)*Mathf.Cos(b),Mathf.Sin(b),Mathf.Sin(a)*Mathf.Cos(b)));
        }
        for(int i=0;i<10;i++)for(int j=-2;j<2;j++)
            Quad(color,Point(i,j),Point(i,j+1),Point(i+1,j+1),Point(i+1,j));
    }
    public void Rod(Color color,Vector3 a,Vector3 b,float width){
        Vector3 dir=(b-a).normalized;
        Vector3 u=Vector3.Cross(dir,Mathf.Abs(dir.y)>.9f?Vector3.right:Vector3.up).normalized*width*.5f;
        var v=Vector3.Cross(dir,u);
        for(int i=0;i<4;i++){
            Quad(color,a+u+v,a-u+v,b-u+v,b+u+v);
            var old=u;u=v;v=-old;
        }
    }
    public void Wheel(Vector3 center,float radius,float thickness,bool spokes){
        Vector3 P(int i,float r,float x){
            float a=i*Mathf.PI/10;
            return center+V(x*thickness*.5f,r*Mathf.Cos(a),r*Mathf.Sin(a));
        }
        float rim=radius*(spokes?.82f:.56f);
        for(int i=0;i<20;i++){
            Quad(Asphalt,P(i,radius,-1),P(i+1,radius,-1),P(i+1,radius,1),P(i,radius,1));
            foreach(int s in new[]{-1,1}){
                int j=s==1?i:i+1,k=s==1?i+1:i;
                Quad(Asphalt,P(j,rim,s),P(j,radius,s),P(k,radius,s),P(k,rim,s));
                if(!spokes)Quad(Chrome,P(j,0,s),P(j,rim,s),P(k,rim,s),P(k,0,s));
            }
            if(spokes&&i%2==0)Rod(Chrome,center,P(i,rim,0),.014f);
        }
        Orb(Asphalt,center,V(thickness+.02f,.082f,.082f));
    }
    public static Color Paint(int hex)=>new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,255);
    public static readonly Color Asphalt=Paint(0x25273b),Chrome=Paint(0xc1dbdd);
    public Mesh Bake(string name){
        var mesh=new Mesh{name=name};
        mesh.SetVertices(vertices);mesh.SetColors(colors);mesh.SetTriangles(indices,0);
        mesh.RecalculateNormals();mesh.RecalculateBounds();
        // These rigid meshes are only rendered after baking.
        if(Application.isPlaying)mesh.UploadMeshData(true);
        return mesh;
    }
}
}
