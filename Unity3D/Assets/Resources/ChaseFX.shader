Shader "Tehran/ChaseFX" {
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
  Pass {
   Blend SrcAlpha OneMinusSrcAlpha
   ZWrite Off
   Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct Input { float3 pos:POSITION; half4 color:COLOR; float3 uv:TEXCOORD0; };
   struct Vary { float4 clip:SV_POSITION; half4 tint:COLOR; float3 uv:TEXCOORD0; };
   Vary vert(Input v){
       Vary o;
       o.clip=TransformObjectToHClip(v.pos);
       o.tint=v.color;
       o.uv=v.uv;
       return o;
   }
   half4 frag(Vary v):SV_Target {
       float2 p=v.uv.xy;
       half r=dot(p,p);
       half a=saturate(1-r);
       half mask=a*a;
       if(v.uv.z>2.5)mask=1-smoothstep(.72,1,r+abs(p.y)*.45);
       else if(v.uv.z>1.5)mask=saturate(1-abs(r-.74)*8);
       else if(v.uv.z>.5)mask=a*saturate(1-abs(p.x*p.y)*19);
       return half4(v.tint.rgb,mask*v.tint.a);
   }
   ENDHLSL
  }
 }
}
