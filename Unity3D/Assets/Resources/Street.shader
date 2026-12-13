Shader "Tehran/Street"
{
    Properties {
        _MainTex("Base", 2D) = "white" {}
        _Tint("Tint", Color) = (1,1,1,1)
        _Lid("Closed eyelid", Float) = 0
        _Character("Character", Float) = 0
        _Sky("Unlit", Float) = 0
    }
    SubShader {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Cull Off
        Pass {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                half _Sky, _Character, _Lid;
            CBUFFER_END
            half _ChaseDetail;
            struct Vertex {float3 pos:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0; half4 col:COLOR; float3 surface:TEXCOORD1;};
            struct Data {float4 clip:SV_POSITION; float3 world:TEXCOORD0; half3 normal:TEXCOORD1; float2 uv:TEXCOORD2; half3 color:COLOR; half3 surface:TEXCOORD3;};
            Data vert(Vertex v) {
                Data o;
                o.world = TransformObjectToWorld(v.pos);
                o.clip = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(v.normal);
                o.uv=v.uv; o.surface=v.surface;
                o.color=v.col.rgb*_Tint.rgb;
                return o;
            }
            half4 frag(Data i):SV_Target {
                half3 albedo=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).rgb*i.color;
                if(_Sky>.5) return half4(albedo,1);
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
                half3 n=normalize(i.normal);
                half3 ambient=lerp(half3(.46,.32,.24),half3(.62,.72,.92),n.y*.5+.5);
                half3 rgb=albedo*(ambient+sun.color*saturate(dot(n,sun.direction))*sun.shadowAttenuation);
                if(_Character>.5){
                    rgb=lerp(rgb,half3(.073,.026,.015),_Lid*i.surface.z);
                    half3 eye=GetWorldSpaceNormalizeViewDir(i.world);
                    half edge=1-saturate(dot(n,eye));
                    half light=saturate(dot(n,sun.direction))*sun.shadowAttenuation;
                    half gloss=pow(saturate(dot(n,SafeNormalize(eye+sun.direction))),24);
                    rgb+=half3(1,.72,.44)*(.035+.055*_ChaseDetail)*edge*edge*light;
                    rgb+=half3(.28,.155,.076)*gloss*i.surface.x*light;
                    float2 weaveUV=i.uv*float2(385,590);
                    half weave=sin(weaveUV.x)*sin(weaveUV.y)*saturate(1-length(fwidth(weaveUV)));
                    rgb*=1+.065*weave*i.surface.y*_ChaseDetail;
                }
                float dist=distance(i.world,_WorldSpaceCameraPos);
                return half4(lerp(rgb,half3(1,.84,.68),.85*smoothstep(14,66,dist)),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}
