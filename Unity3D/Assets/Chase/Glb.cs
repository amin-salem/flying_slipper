using System;
using System.Text;
using Newtonsoft.Json.Linq;

namespace Tehran {
// Reader for this repository's packed, one-buffer GLBs only.
// Keep the original data in Art. This also runs in the standalone checks.
public sealed class Glb {
    public readonly JObject Doc;
    readonly byte[] data;
    readonly int bin;
    public Glb(byte[] bytes){
        data=bytes;
        int n=BitConverter.ToInt32(bytes,12);
        bin=28+n;
        if(BitConverter.ToUInt32(bytes,0)!=0x46546c67||BitConverter.ToInt32(bytes,4)!=2||
           BitConverter.ToInt32(bytes,8)!=bytes.Length||bin>bytes.Length)throw new FormatException("Invalid GLB");
        Doc=JObject.Parse(Encoding.UTF8.GetString(bytes,20,n));
    }
    public byte[] Picture(){
        var view=Doc["bufferViews"][(int)Doc["images"][0]["bufferView"]];
        var bytes=new byte[(int)view["byteLength"]];
        Buffer.BlockCopy(data,bin+((int?)view["byteOffset"]??0),bytes,0,bytes.Length);
        return bytes;
    }
    public float[] Read(JToken id){
        var a=Doc["accessors"][(int)id];
        var v=Doc["bufferViews"][(int)a["bufferView"]];
        int type=(int)a["componentType"],count=(int)a["count"];
        int lanes=(string)a["type"] switch {
            "SCALAR"=>1,"VEC2"=>2,"VEC3"=>3,"VEC4"=>4,"MAT4"=>16,_=>throw new FormatException()
        };
        int size=type==5126?4:type==5123?2:type==5121?1:throw new FormatException();
        int stride=(int?)v["byteStride"]??size*lanes;
        int offset=bin+((int?)v["byteOffset"]??0)+((int?)a["byteOffset"]??0);
        if((long)(count-1)*stride+size*lanes+offset>data.Length)throw new FormatException();
        var values=new float[count*lanes];
        if(size==4&&stride==4*lanes)Buffer.BlockCopy(data,offset,values,0,values.Length*4);
        else for(int i=0;i<count;i++)for(int j=0;j<lanes;j++){
            int p=offset+i*stride+j*size;
            values[i*lanes+j]=size==4?BitConverter.ToSingle(data,p):size==2?BitConverter.ToUInt16(data,p):data[p];
        }
        return values;
    }
}
}
