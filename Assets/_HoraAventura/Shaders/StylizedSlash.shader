Shader "HoraAventura/StylizedSlash"
{
    Properties
    {
        [HDR] _Tint("Edge", Color) = (0.1,0.8,1,1)
        _Age("Age", Float) = 0
        _Shape("Shape", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent+20" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off Blend One One
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Tint;
            float _Age, _Shape;
            CBUFFER_END
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings Vert(float4 positionOS : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings o;
                o.pos = TransformObjectToHClip(positionOS.xyz);
                o.uv = uv;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                half2 p = i.uv * 2 - 1;
                half core = 0, halo = 0;
                if (_Shape < .5)
                {
                    half tip = lerp(-.04, 1.18, saturate(_Age * 2.5));
                    half sweep = smoothstep(-.08,.015,tip-i.uv.x)
                               * smoothstep(-.03,.18,i.uv.x-tip+.60);
                    half band = saturate(1 - abs(p.y));
                    core = pow(band,2.8) * sweep;
                    halo = band * band * sweep;
                }
                else if (_Shape < 1.5)
                {
                    half lengthMask = pow(saturate(1 - abs(p.x)), .38);
                    core = exp2(-abs(p.y) * 38) * lengthMask;
                    halo = exp2(-abs(p.y) * 9) * lengthMask;
                }
                else
                {
                    float radius = length(p);
                    float theta = atan2(p.y,p.x);
                    half blade = pow(abs(cos(theta * 5)),14);
                    half star = pow(saturate(1-radius/(.19+.7*blade)),2);
                    half ring = saturate(1 - abs(radius - lerp(.23,.96,_Age))*38) * .38;
                    half rays = pow(abs(cos(theta*7+.32)),46)
                              * smoothstep(.10,.32,radius) * smoothstep(.98,.48,radius);
                    core = star + rays*.6;
                    halo = star*.62 + ring + rays;
                }
                half fade = 1 - smoothstep(.27,1,_Age);
                return half4((_Tint.rgb * halo * 1.45 + core * half3(2.7,2.7,3.15)) * fade, 0);
            }
            ENDHLSL
        }
    }
}
