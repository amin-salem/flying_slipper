Shader "Tehran/Street"
{
    Properties {
        _MainTex("Base", 2D) = "white" {}
        _Tint("Tint", Color) = (1,1,1,1)
        _Sky("Unlit", Float) = 0
    }
    SubShader {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Cull Off
        Pass {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                half _Sky;
            CBUFFER_END
            struct Vertex {float3 pos:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0; half4 col:COLOR;};
            struct Data {float4 clip:SV_POSITION; float3 world:TEXCOORD0; half3 normal:TEXCOORD1; float2 uv:TEXCOORD2; half3 color:COLOR;};
            Data vert(Vertex v) {
                Data o;
                o.world = TransformObjectToWorld(v.pos);
                o.clip = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(v.normal);
                o.uv=v.uv;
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
                float dist=distance(i.world,_WorldSpaceCameraPos);
                return half4(lerp(rgb,half3(1,.84,.68),.85*smoothstep(14,66,dist)),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}
