Shader "Tehran/Street"
{
    Properties {
        _MainTex("Base", 2D) = "white" {}
        _Tint("Tint", Color) = (1,1,1,1)
        _Lid("Closed eyelid", Float) = 0
        _Jersey("Jersey", Color) = (1,1,1,1)
        _Style("Style", Float) = 0
        _Runner("Runner", Float) = 0
        _Identity("Roster", Float) = 0
        _Household("Household", Float) = 0
        _Scowl("Scowl", Float) = 0
        _Parent("Expression", Float) = 0
        _Character("Character", Float) = 0
        _Water("Pool water", Float) = 0
        _Metal("Glazed", Float) = 0
        _Jewel("Pickup", Float) = 0
        _Street("Alley", Float) = 0
        _Masonry("Terrace", Float) = 0
        _Lacquer("Car clearcoat", Float) = 0
        _Ghost("Ghost", Float) = 0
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
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_RunnerFaces); SAMPLER(sampler_RunnerFaces);
            TEXTURE2D(_Households); SAMPLER(sampler_Households);
            TEXTURE2D(_ParentFaces); SAMPLER(sampler_ParentFaces);
            TEXTURE2D(_Mountains); SAMPLER(sampler_Mountains);
            TEXTURE2D(_ShadeMap); SAMPLER(sampler_ShadeMap);
            float _WorldOffset;
            float4 _TehranLight;
            CBUFFER_START(UnityPerMaterial)
                half4 _Tint, _Jersey;
                half _Household, _Scowl, _Identity, _Parent, _Style, _Runner, _Ghost, _Masonry, _Lacquer;
                half _Sky, _Character, _Lid, _Water, _Metal, _Street, _Jewel;
            CBUFFER_END
            half _ChaseDetail, _Sprint;
            float _AlleyTime;
            float _ChaseFloor;
            float4 _AliContact, _MumContact, _DadContact;
            half contactShade(float2 p,float4 foot){
                float2 d=(p-foot.xy)*float2(1,1.42);
                half falloff=saturate(1-dot(d,d)*foot.z);
                return foot.w*falloff*falloff;
            }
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
                if(_Ghost>.5){
                    clip(frac((i.clip.x+i.clip.y*2)*.25)-.48);
                    return half4(.06,.85,1.3,1);
                }
                half3 albedo=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).rgb*i.color;
                if(_Identity>.5){
                    // Match the eye separation and roll of the front UV island. Retain the
                    // original animated jawline, ears, hairline and side/rear islands.
                    float2 d=float2(i.uv.x,1-i.uv.y)*float2(1774,887)-float2(364,178);
                    d=float2(.985*d.x-.174*d.y,.174*d.x+.985*d.y);
                    float2 origin=_Identity<1.5?float2(320,329):_Identity<2.5?float2(945,328):
                                  _Identity<3.5?float2(328,951):float2(945,941);
                    float2 uv=(origin+d*float2(2.56,2.88))/1254;
                    half weight=1-smoothstep(.815,1,length((d-float2(0,5))/float2(92,81)));
                    half3 face=SAMPLE_TEXTURE2D(_RunnerFaces,sampler_RunnerFaces,float2(uv.x,1-uv.y)).rgb;
                    albedo=lerp(albedo,face*i.color,weight);
                }
                if(_Parent>.5){
                    // Register each face to the eye line in its original turnaround.
                    float2 xy=float2(i.uv.x,1-i.uv.y)*float2(1536,1024);
                    bool mum=_Parent<1.5;
                    float2 d=xy-(mum?float2(296,128):float2(295,105));
                    if(mum)d=float2(.973*d.x-.23*d.y,.23*d.x+.973*d.y);
                    float2 uv=d*(mum?float2(3.96,4.1):float2(3.16,3.54))+(mum?float2(462,387):float2(1331,343));
                    float2 mask=d/(mum?float2(76,76):float2(102,110));
                    mask.y-=mum?0:.14;
                    half coverage=1-smoothstep(.78,1,length(mask));
                    half3 face=SAMPLE_TEXTURE2D(_ParentFaces,sampler_ParentFaces,float2(uv.x/1774,1-uv.y/887)).rgb;
                    if(_Household>.5){
                        // Each column belongs to one family. Paired rows share the eye line.
                        float2 localUV=(mum?float2(.515,.485):float2(.51,.423))+
                            d*(mum?float2(.00535,.00565):float2(.00415,.00465));
                        float2 cellUV=(float2(_Household-1,mum?0:1)+clamp(localUV,.01,.99))*.25;
                        cellUV.y=1-cellUV.y;
                        half3 resting=SAMPLE_TEXTURE2D(_Households,sampler_Households,cellUV).rgb;
                        half3 angry=SAMPLE_TEXTURE2D(_Households,sampler_Households,cellUV-float2(0,.5)).rgb;
                        face=lerp(resting,angry,_Scowl);
                        half3 accent=_Household<1.5?half3(.09,.69,.65):
                            _Household<2.5?half3(.61,.19,.38):
                            _Household<3.5?half3(.14,.37,.87):half3(1,.57,.09);
                        half luminance=dot(albedo,half3(.30,.59,.11));
                        half fabric=saturate(i.surface.y);
                        // Preserve the weave, printed flowers and sleeve shading.
                        half3 dyed=accent*(.08+luminance*1.35);
                        half coverageCloth=mum?fabric*.69:fabric*.39;
                        albedo=lerp(albedo,dyed,coverageCloth);
                        if(!mum&&abs(_Household-3)<.3)albedo+=i.surface.x*.18;
                    }
                    albedo=lerp(albedo,face*i.color,coverage);
                }
                half dusk=_TehranLight.x, night=_TehranLight.y, rain=_TehranLight.z;
                half3 haze=lerp(lerp(half3(1,.84,.68),half3(.98,.42,.23),dusk),half3(.065,.092,.21),night);
                if(_Sky>.5){
                    half horizon=1-smoothstep(.35,.91,i.uv.y);
                    half3 evening=albedo*half3(1,.52,.45)+horizon*half3(.37,.105,.038);
                    half3 moonlit=albedo*half3(.055,.105,.28)+half3(.006,.011,.036);
                    half3 skyColor=lerp(lerp(albedo,evening,dusk),moonlit,night);
                    if(_ChaseDetail>.2 && night>.01){
                        float2 cell=i.uv*float2(172,88);
                        half seed=frac(52.982*frac(dot(floor(cell),float2(.06711,.00584))));
                        float2 dotUV=frac(cell)-.5;
                        half stars=(1-smoothstep(.018,.126,length(dotUV)))*step(.92,seed);
                        half moon=length((i.uv-float2(.56,.74))*float2(1.95,1));
                        skyColor+=half3(.94,.82,.59)*night*(1-rain)*(
                            stars*.72*smoothstep(.55,.78,i.uv.y)+1-smoothstep(.017,.019,moon)+.24*exp(-moon*29));
                    }
                    return half4(lerp(skyColor,half3(.13,.18,.27),rain*.46),1);
                }
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
                half3 n=normalize(i.normal);
                half3 ambient=lerp(half3(.37,.243,.178),half3(.59,.72,.93),n.y*.5+.5);
                half3 eye=GetWorldSpaceNormalizeViewDir(i.world);
                half fresnel=1-saturate(dot(n,eye));
                half3 reflection=reflect(-eye,n);
                half aoWall=1;
                if(_Street>.5){
                    // Fixed in alley space as the three sections recycle.
                    float2 p=float2(i.world.x+i.world.y*.46,i.world.z+_WorldOffset+i.world.y*.32);
                    half corner=saturate((abs(i.world.x)-2.15)*1.23)*saturate(1-i.world.y*1.52);
                    aoWall=1-.32*corner;
                    if(_ChaseDetail>.2){
                        half shade=SAMPLE_TEXTURE2D(_ShadeMap,sampler_ShadeMap,p/16+.004*sin(_AlleyTime*1.3+p.y)).r;
                        sun.shadowAttenuation*=1-.32*shade*saturate(1-i.world.y*.18);
                        // Small-scale relief follows the original brick and door texture.
                        float2 uv=i.uv;
                        half relief=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv+float2(.0006,.0006)).g;
                        half edgeShade=clamp(albedo.g-relief*i.color.g,-.16,.16);
                        albedo*=1+edgeShade*1.35;
                    }
                }
                // Project the lime joints in street coordinates. Each 64 m
                // repeat contains an integer number of paving slabs.
                if(_Masonry>.5 && _ChaseDetail>.2 && albedo.r>albedo.b*1.28){
                    float z=i.world.z+_WorldOffset;
                    float2 cell=abs(n.y)>.75 ? float2(i.world.x*2,z*2) :
                        float2((abs(n.x)>.6?z:i.world.x)*2.5,i.world.y*6);
                    cell.x+=.5*fmod(abs(floor(cell.y)),2);
                    float2 local=frac(cell);
                    float2 edge=min(local,1-local);
                    float2 aa=clamp(fwidth(cell),.001,.4);
                    float2 joint=smoothstep(.024-aa,.024+aa,edge);
                    half grain=frac(52.982*frac(dot(floor(cell),float2(.06711,.00584))));
                    half nearFade=1-smoothstep(7,22,i.world.z);
                    albedo*=1+nearFade*((grain-.5)*.13-.24*(1-joint.x*joint.y));
                }
                ambient*=aoWall;
                half preserve=max(_Character,_Jewel);
                ambient*=lerp(half3(1,1,1),half3(.24,.34,.62),night*(1-.64*preserve));
                ambient+=half3(.115,.058,.022)*saturate(1-i.world.y*.48)*(1-saturate(n.y));
                half3 rgb=albedo*(ambient+sun.color*saturate(dot(n,sun.direction))*sun.shadowAttenuation);
                if(_Character>.5){
                    // Limit dyes to the front, back and sleeve islands of the Ali atlas.
                    float2 atlas=float2(i.uv.x,1-i.uv.y)*float2(1774,887);
                    if(_Style>.5 && atlas.y>310 && atlas.y<515 &&
                       (abs(atlas.x-373)<95 || abs(atlas.x-1410)<64)){
                        half piping=1-smoothstep(2,3,abs(atlas.y-485));
                        if(_Style>2.5) piping=max(piping,1-smoothstep(4,5,abs(atlas.y-395)));
                        if(_Style>4.5){
                            float localX=atlas.x-(atlas.x>900?1410:373);
                            float chevron=abs(atlas.y-390+abs(localX)*.53);
                            float diamond=abs(abs(localX)+abs(atlas.y-403)-33);
                            float seam=_Style>5.5?diamond:chevron;
                            piping=max(1-smoothstep(3,5,seam),1-smoothstep(1,3,abs(seam-10)));
                        }
                        // Woven identity marks survive a change of shirt colour.
                        if(_Identity>.5){
                            float x=atlas.x-(atlas.x>900?1410:373);
                            float y=atlas.y-400;
                            float stitch=_Identity<1.5?abs(abs(x)-45):
                                _Identity<2.5?abs(abs(x)+abs(y)-35):
                                _Identity<3.5?abs(abs(y+x*.58)-12):abs(abs(y)-48);
                            piping=max(piping,1-smoothstep(2,4,stitch));
                        }
                        if(_Style>8.5){
                            float2 q=abs(float2(atlas.x-(atlas.x>900?1410:373),atlas.y-403));
                            float star=max(max(q.x,q.y),dot(q,float2(.707,.707)));
                            piping=max(piping,1-smoothstep(1,3,abs(star-43)));
                        }
                        half3 dye=lerp(_Jersey.rgb,_Style>8.5?half3(1.7,.87,.13):half3(1,.86,.54),piping);
                        rgb=dye*albedo.r*1.35*(ambient+sun.color*saturate(dot(n,sun.direction))*sun.shadowAttenuation);
                    }
                    rgb*=1-_Runner*i.surface.x*half3(.65,.53,.31);
                    if(_Identity>3.5)rgb+=i.surface.x*half3(.116,.019,.004);
                    else if(_Identity>1.5&&_Identity<2.5)rgb+=i.surface.x*half3(.055,.016,.005);
                    rgb=lerp(rgb,half3(.073,.026,.015),_Lid*i.surface.z);

                    if(_ChaseDetail>.2){
                        half strands=.5+.5*sin(atlas.x*.63+3*sin(atlas.y*.083)+atlas.y*.21);
                        half crown=saturate(n.y*.52+.48)*i.surface.x;
                        rgb+=crown*half3(.094,.042,.022)*(.5+strands)*saturate(dot(n,eye));
                        half catchlight=pow(saturate(dot(n,SafeNormalize(eye+sun.direction))),37);
                        rgb+=i.surface.z*(1-_Lid)*catchlight*half3(.57,.59,.63);
                        if(_Parent<.5){
                            half hem=1-smoothstep(1,2.4,abs(atlas.y-498));
                            half stitch=smoothstep(.15,.55,sin(atlas.x*1.14));
                            rgb+=i.surface.y*hem*(.03+.13*stitch)*half3(1,.79,.45);
                            half shoe=smoothstep(743,785,atlas.y);
                            rgb+=shoe*catchlight*half3(.34,.21,.17);
                        }
                    }
                    half sheen=saturate(dot(SafeNormalize(sun.direction+eye),n));
                    half skinMask=saturate((albedo.r-albedo.g)*3)*(1-saturate(i.surface.x+i.surface.y));
                    half wrap=saturate(.34+.66*dot(n,sun.direction));
                    rgb+=skinMask*half3(.093,.029,.012)*wrap;
                    rgb+=half3(.07,.084,.103)*pow(sheen,12)*i.surface.y;
                    half edge=1-saturate(dot(n,eye));
                    half light=saturate(dot(n,sun.direction))*sun.shadowAttenuation;
                    half gloss=pow(saturate(dot(n,SafeNormalize(eye+sun.direction))),24);
                    rgb+=half3(1,.72,.44)*(.035+.055*_ChaseDetail)*edge*edge*light;
                    rgb+=half3(.28,.155,.076)*gloss*i.surface.x*light;
                    half back=saturate(dot(-sun.direction,eye)*.5+.5);
                    rgb+=half3(.32,.147,.061)*edge*edge*edge*back*(.4+i.surface.x);
                    // Slightly cooler fill across the shadowed side of the silhouette.
                    rgb+=half3(.06,.085,.14)*edge*(1-light)*albedo;
                    float2 weaveUV=i.uv*float2(385,590);
                    half weave=sin(weaveUV.x)*sin(weaveUV.y)*saturate(1-length(fwidth(weaveUV)));
                    rgb*=1+.065*weave*i.surface.y*_ChaseDetail;
                }
                if(_Water>.5){
                    float2 p=i.world.xz;
                    float a=sin(p.x*19+_AlleyTime*1.6+sin(p.y*11));
                    float b=cos(p.y*27-_AlleyTime*1.25+a*1.8);
                    half sparkle=smoothstep(.87,1,a*b);
                    rgb=lerp(half3(.008,.23,.27),half3(.018,.68,.71),.58+.18*a+.19*b);
                    rgb+=half3(.85,1,1)*sparkle*(.6+.7*_ChaseDetail);
                }
                if((_Metal>.5||_Water>.5)&&_ChaseDetail>.2){
                    float2 envUV=float2(.5+reflection.x*.42,.49+reflection.y*.44);
                    if(_Water>.5)envUV+=.021*sin(i.world.zx*14+_AlleyTime*2);
                    half3 sky=SAMPLE_TEXTURE2D(_Mountains,sampler_Mountains,envUV).rgb;
                    half horizon=smoothstep(-.16,.22,reflection.y);
                    half3 surroundings=lerp(half3(.31,.17,.086),sky,horizon);
                    rgb=lerp(rgb,surroundings,(.055+.29*fresnel*fresnel)*max(_Water,_Metal));
                }
                if(_Lacquer>.5 && _ChaseDetail>.2){
                    half shine=pow(saturate(dot(n,SafeNormalize(eye+sun.direction))),64);
                    half glassMask=saturate((albedo.b-albedo.r)*7);
                    half strip=1-smoothstep(.02,.13,abs(reflection.y-.23));
                    rgb+=sun.color*sun.shadowAttenuation*shine*.68;
                    rgb+=half3(.52,.72,.92)*(.1+.22*glassMask)*strip*(1-.65*night);
                    rgb*=.76+.24*smoothstep(.12,.55,i.world.y-_ChaseFloor);
                }
                if(_Jewel>.5){
                    half stripe=saturate(1-abs(frac(_AlleyTime*.68+i.world.y*.51+i.world.x*.24)-.5)*13);
                    rgb+=half3(1,.66,.2)*(.16+.48*stripe*stripe+.21*fresnel);
                }
                if(_Metal>.1){
                    half3 h=SafeNormalize(GetWorldSpaceNormalizeViewDir(i.world)+sun.direction);
                    rgb+=half3(1,.83,.5)*pow(saturate(dot(h,n)),32)*sun.shadowAttenuation*_Metal;
                }
                if(abs(i.world.y-_ChaseFloor)<.17&&n.y>.65){
                    half ao=contactShade(i.world.xz,_AliContact)+contactShade(i.world.xz,_DadContact)+contactShade(i.world.xz,_MumContact);
                    if(rain>.01 && _ChaseDetail>.2 && _Character<.5){
                        // Rain-darkened stone with a broken glancing reflection.
                        float2 p=float2(i.world.x,i.world.z+_WorldOffset);
                        half wet=rain*(.44+.56*smoothstep(.22,.69,SAMPLE_TEXTURE2D(_ShadeMap,sampler_ShadeMap,p/8).r));
                        float2 ripple=.007*sin(p.yx*24+_AlleyTime*4);
                        half3 skyLight=SAMPLE_TEXTURE2D(_Mountains,sampler_Mountains,float2(.5,.46)+reflection.xy*.39+ripple).rgb;
                        half lampTrail=pow(saturate(1-abs(abs(p.x)-1.68)*2),3)*(.5+.5*sin(p.y*3.14159));
                        rgb=lerp(rgb*.81,skyLight*lerp(half3(.65,.73,.85),half3(.19,.28,.52),night),
                            wet*(.15+.46*fresnel*fresnel))+rgb*.19*(1-rain);
                        rgb+=half3(.42,.22,.07)*wet*lampTrail*(.32+night);
                    }
                    rgb*=1-saturate(ao+.23*smoothstep(2.15,3.04,abs(i.world.x)));
                }
                float dist=distance(i.world,_WorldSpaceCameraPos);
                float2 screen=GetNormalizedScreenSpaceUV(i.clip);
                half rim=smoothstep(.36,.5,abs(screen.x-.5));
                rgb*=1-.09*rim*_Sprint;
                // Warm lantern cores and lit windows stay visible past dusk.
                half lamp=saturate((albedo.r-1.08)*4)*_Street;
                rgb+=lamp*half3(1,.49,.11)*(.25+.85*night);
                // Warm reflected pools under the lamps, strongest at night.
                if(_Street>.5 && _ChaseDetail>.2){
                    float2 delta=float2(abs(i.world.x)-2.55,frac((i.world.z+_WorldOffset+2.5)/8)*8-4);
                    half pool=saturate(1-dot(delta,delta)*.115);
                    rgb+=albedo*half3(.63,.28,.09)*pool*pool*night*saturate(1-i.world.y*.24);
                }
                // Warm reflected light low on courtyard walls and a fine silhouette
                // highlight against the cooler dusk sky. Leave low quality on one sun.
                if(_ChaseDetail>.2){
                    half footing=1-smoothstep(.04,1.45,i.world.y-_ChaseFloor);
                    half localFade=1-smoothstep(7,22,dist);
                    if(_Street>.5){
                        half wallWeight=(1-abs(n.y))*footing*localFade;
                        rgb*=1-.15*wallWeight*footing;
                        rgb+=albedo*half3(.13,.062,.021)*wallWeight*(1-night)*(1-rain);
                    }
                    if(_Character>.5){
                        half rim=fresnel*fresnel*saturate(.58+.42*n.y)*localFade;
                        rgb+=lerp(half3(.114,.077,.038),half3(.06,.109,.19),night)*rim;
                    }
                }
                // Cooler skylight in recesses, luminous warm sun on the roofline.
                half key=saturate(dot(n,sun.direction))*sun.shadowAttenuation;
                rgb*=lerp(half3(.94,.985,1.055),half3(1.052,1.012,.975),key);
                half scatter=pow(saturate(dot(-eye,sun.direction)),8)*(1-night);
                rgb+=half3(.16,.085,.025)*scatter*smoothstep(6,37,dist);
                rgb*=1-.085*dot(screen-.5,screen-.5);
                haze=lerp(haze,half3(.19,.25,.37),rain*.54);
                return half4(lerp(rgb,haze,.83*smoothstep(14,65-12*rain,dist)),1);
            }
            ENDHLSL
        }
        // Local pass keeps keyword ownership on this shader through URP reloads.
        Pass {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex CastShadow
            #pragma fragment ShadowOnly
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            float3 _LightDirection;
            float3 _LightPosition;
            float4 CastShadow(float3 pos:POSITION,float3 normal:NORMAL):SV_POSITION {
                float3 w=TransformObjectToWorld(pos);
                float3 n=TransformObjectToWorldNormal(normal);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                    float3 l=normalize(_LightPosition-w);
                #else
                    float3 l=_LightDirection;
                #endif
                float4 clip=TransformWorldToHClip(ApplyShadowBias(w,n,l));
                #if UNITY_REVERSED_Z
                    clip.z=min(clip.z,clip.w*UNITY_NEAR_CLIP_VALUE);
                #else
                    clip.z=max(clip.z,clip.w*UNITY_NEAR_CLIP_VALUE);
                #endif
                return clip;
            }
            half4 ShadowOnly():SV_Target { return 0; }
            ENDHLSL
        }
    }
}
