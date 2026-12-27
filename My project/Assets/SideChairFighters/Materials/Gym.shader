Shader "Side Chair Fighters/Gym"
{
    Properties
    {
        _BaseColor("Color", Color) = (1,1,1,1)
        [Toggle(_CANVAS)] _IsCanvas("Canvas", Float) = 0
        [Enum(Off,0,On,1)] _ZWrite("Depth write", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite [_ZWrite]
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local_fragment _CANVAS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
            CBUFFER_END
            float4 _Fighters[30], _Anchors[6];
            float _Preview, _MirrorMatch;
            struct Varyings { float4 clip:SV_POSITION; float3 world:TEXCOORD0; half3 normal:TEXCOORD1; };
            Varyings Vert(float3 pos:POSITION, float3 normal:NORMAL)
            {
                Varyings o;
                o.world=TransformObjectToWorld(pos);
                o.clip=TransformWorldToHClip(o.world);
                o.normal=TransformObjectToWorldNormal(normal);
                return o;
            }
            half4 Frag(Varyings i):SV_Target
            {
                float3 p=i.world;
                half3 n=normalize(i.normal);
                half3 color=_BaseColor.rgb;
                half opacity=1;
                #ifdef _CANVAS
                    float2 q=p.xz;
                    float2 seam=abs(frac(q+.5)-.5);
                    float aa=max(.002,fwidth(length(q)));
                    float radius=length(q);
                    float circle=1-smoothstep(.047-aa,.047+aa,abs(radius-1.83));
                    float border=max(abs(q.x),abs(q.y));
                    float edge=1-smoothstep(.018-aa,.018+aa,abs(border-3.85));
                    color=lerp(color,half3(.94,.82,.74),max(circle,edge*.7));
                    color*=.87+.13*smoothstep(0,.01+aa,min(seam.x,seam.y));
                    color*=1-.20*smoothstep(2.8,4.35,border);
                    half grain=frac(52.982*frac(dot(i.clip.xy,float2(.06711056,.00583715))));
                    color*=.97+.06*grain;
                    // Soft contact under each foot and a broader pool under the torso.
                    [unroll] for (int j=0;j<6;j++)
                    {
                        float2 d=q-_Anchors[j].xz;
                        float r2=dot(d,d);
                        float weight=j%3==0 ? .29*exp2(-r2*3.4) :
                            .57*exp2(-r2*21)*saturate(1.28-_Anchors[j].y*2.85);
                        color*=1-weight*half3(1,.93,.73);
                        if (j%3==0)
                        {
                            half3 team=j==0 ? half3(.88,.045,.06) : half3(.03,.16,.91);
                            half stripe=1-smoothstep(.018-aa,.018+aa,abs(length(d)-.55));
                            color=lerp(color,team,stripe*_MirrorMatch);
                        }
                    }
                #else
                    // Fade only fragments lying in front of a rendered body point.
                    float3 ray=normalize(p-GetCameraPositionWS());
                    opacity=smoothstep(.8,2.65,distance(p,GetCameraPositionWS()));
                    if (_Preview>.5) opacity*=smoothstep(-3.8,-2.8,p.z);
                    [unroll] for (int j=0;j<30;j++)
                    {
                        float3 delta=_Fighters[j].xyz-p;
                        float depth=dot(delta,ray);
                        float3 lateral=delta-depth*ray;
                        float gap=length(lateral)-_Fighters[j].w;
                        float fade=smoothstep(-.05,.24,depth)* (1-smoothstep(0,.34,gap));
                        opacity=min(opacity,1-.94*fade);
                    }
                #endif
                Light light=GetMainLight(TransformWorldToShadowCoord(p));
                half3 lit=SampleSH(n)+saturate(dot(n,light.direction))*light.color*light.shadowAttenuation;
                return half4(color*lit,opacity);
            }
            ENDHLSL
        }
    }
}
