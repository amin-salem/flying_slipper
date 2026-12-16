using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using UnityEngine;
using static Tehran.StreetMesh;

namespace Tehran {
public sealed partial class ChaseGame {
    static readonly Color ivory=Paint(0xffedc4),mint=Paint(0x2aaba1),cherry=Paint(0xd53626),
        amber=Paint(0xffaf19),tan=Paint(0xc57844),skin=Paint(0xea9b64),glass=Paint(0x385779);
    readonly Dictionary<string,Transform> details=new Dictionary<string,Transform>();

    // Baked Unity coordinates. Decode once, then pool and clone the shared meshes.
    Material displayRed,displayBlue;
    void LoadMarket(){
        var finishes=new Material[7];
        finishes[0]=Cast.Paint(Color.white);
        finishes[1]=Cast.Paint(Color.white);
        finishes[1].SetFloat("_Metal",1);
        for(int i=2;i<finishes.Length;i++){
            var textile=new Texture2D(2,2,TextureFormat.RGBA32,true);
            if(!textile.LoadImage(Resources.Load<TextAsset>("Weave"+(i-2)).bytes,true))
                throw new InvalidDataException("Invalid textile");
            textile.wrapMode=TextureWrapMode.Clamp;
            textile.anisoLevel=4;
            finishes[i]=Cast.Paint(Color.white,textile);
        }
        displayRed=finishes[2];displayBlue=finishes[5];
        var lacquer=new Material(finishes[1]);
        lacquer.SetFloat("_Metal",.82f);lacquer.SetFloat("_Lacquer",1);
        var fabric=new Material(finishes[0]);
        fabric.SetFloat("_Metal",.24f);
        var gem=new Material(finishes[0]);gem.SetFloat("_Jewel",1);
        var polished=new Material(finishes[1]);polished.SetFloat("_Jewel",1);
        for(int i=0;i<3;i++){
            using var source=new MemoryStream(Resources.Load<TextAsset>("Market"+i).bytes);
            using var gzip=new GZipStream(source,CompressionMode.Decompress);
            using var buffer=new MemoryStream();
            gzip.CopyTo(buffer);
            buffer.Position=0;
            using var reader=new BinaryReader(buffer);
            int count=reader.ReadByte();
            for(int j=0;j<count;j++){
                var label=reader.ReadString();
                var root=Group(label,transform,Vector3.zero);
                details.Add(label,root);
                int parts=reader.ReadByte();
                for(int k=0;k<parts;k++){
                    var rolling=reader.ReadBoolean();
                    var pivot=V(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
                    int slot=reader.ReadByte();
                    var finish=finishes[slot];
                    if(slot<2&&System.Enum.TryParse<Power>(label,out _))finish=slot==0?gem:polished;
                    if(slot==1&&(label=="Paykan"||label=="Pride"))finish=lacquer;
                    if(slot==0&&(label=="Rugs"||label=="Wash"))finish=fabric;
                    var part=ShowMesh(root,ReadDetail(reader,label),pivot,finish);
                    if(rolling)part.name="rolling";
                }
            }
        }
    }

    static Mesh ReadDetail(BinaryReader r,string label){
        int n=r.ReadInt32();
        var positions=new Vector3[n];
        var normals=new Vector3[n];
        var uv=new Vector2[n];
        var colors=new Color32[n];
        // Sixteen bytes per vertex, including linear RGB and signed normals.
        for(int i=0;i<n;i++){
            positions[i]=V(r.ReadInt16(),r.ReadInt16(),r.ReadInt16())/4096f;
            normals[i]=V(r.ReadSByte(),r.ReadSByte(),r.ReadSByte())/127f;
            uv[i]=new Vector2(r.ReadInt16(),r.ReadInt16())/4096f;
            colors[i]=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),255);
        }
        var indices=new int[r.ReadInt32()];
        for(int i=0;i<indices.Length;i++)indices[i]=r.ReadUInt16();
        var mesh=new Mesh{name=label,vertices=positions,normals=normals,uv=uv,colors32=colors,triangles=indices};
        mesh.UploadMeshData(true);
        return mesh;
    }
}
}
