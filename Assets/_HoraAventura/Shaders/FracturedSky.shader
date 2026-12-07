Shader "HoraAventura/FracturedSky"
{
    Properties
    {
        [NoScaleOffset] _Dulce("Dulce", 2D) = "white" {}
        [NoScaleOffset] _Helado("Helado", 2D) = "white" {}
        [NoScaleOffset] _Fuego("Fuego", 2D) = "white" {}
        [NoScaleOffset] _Noche("Nocheosfera", 2D) = "white" {}
        _Weights("Realm weights", Vector) = (1,0,0,0)
        _Horizon("Horizon", Color) = (0.45,0.55,0.65,1)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "RenderPipeline"="UniversalPipeline" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Dulce); SAMPLER(sampler_Dulce);
            TEXTURE2D(_Helado); SAMPLER(sampler_Helado);
            TEXTURE2D(_Fuego); SAMPLER(sampler_Fuego);
            TEXTURE2D(_Noche); SAMPLER(sampler_Noche);
            CBUFFER_START(UnityPerMaterial)
            float4 _Weights;
            half4 _Horizon;
            CBUFFER_END
            struct Varyings { float4 positionCS : SV_POSITION; float3 direction : TEXCOORD0; };
            Varyings Vert(float4 positionOS : POSITION)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(positionOS.xyz);
                o.direction = positionOS.xyz;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float3 dir = normalize(i.direction);
                float azimuth = atan2(dir.x, dir.z) * 0.15915494 + 0.5 + frac(_Time.y * .0035);
                float2 uv = float2(azimuth, saturate((dir.y + .08) / .96));
                float2 dx = ddx(uv), dy = ddy(uv);
                dx.x -= round(dx.x);
                dy.x -= round(dy.x);
                half3 sky = 0;
                if (_Weights.x > .001) sky += _Weights.x * SAMPLE_TEXTURE2D_GRAD(_Dulce, sampler_Dulce, uv, dx, dy).rgb;
                if (_Weights.y > .001) sky += _Weights.y * SAMPLE_TEXTURE2D_GRAD(_Helado, sampler_Helado, uv, dx, dy).rgb;
                if (_Weights.z > .001) sky += _Weights.z * SAMPLE_TEXTURE2D_GRAD(_Fuego, sampler_Fuego, uv, dx, dy).rgb;
                if (_Weights.w > .001) sky += _Weights.w * SAMPLE_TEXTURE2D_GRAD(_Noche, sampler_Noche, uv, dx, dy).rgb;
                half3 zenith = _Weights.x * half3(.24,.54,.83) + _Weights.y * half3(.045,.28,.45)
                             + _Weights.z * half3(.22,.029,.018) + _Weights.w * half3(.039,.009,.11);
                sky *= 1 + (.015 + .015 * sin(_Time.y * .64)) * saturate(dot(sky, half3(.3,.5,.2)));
                sky = lerp(sky, zenith, smoothstep(.82, .99, dir.y));
                return half4(lerp(_Horizon.rgb, sky, smoothstep(-.08, .09, dir.y)), 1);
            }
            ENDHLSL
        }
    }
}
