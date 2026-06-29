Shader "Universal Render Pipeline/Custom/Mars Terrain"
{
    Properties
    {
        _AerialTex ("Aerial whole-terrain texture (RGB)", 2D) = "white" {}
        
        _DetailATex ("Detail Texture A (RGB)", 2D) = "white" {}
        _DetailARepeats ("Detail A Repeat Size (meters)", Range(0.1,10000)) = 32.0
        _DetailAContrast ("Detail A Contrast", Range(0,10)) = 1.2
        
        _DetailBTex ("Detail Texture B (RGB)", 2D) = "white" {}
        _DetailBRepeats ("Detail B Repeat Size (meters)", Range(0.1,10000)) = 512.0
        _DetailBContrast ("Detail B Contrast", Range(0,10)) = 0.2
        
        _Color ("Color", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        LOD 200

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 normalWS : NORMAL;
            };

            TEXTURE2D(_AerialTex); SAMPLER(sampler_AerialTex);
            TEXTURE2D(_DetailATex); SAMPLER(sampler_DetailATex);
            TEXTURE2D(_DetailBTex); SAMPLER(sampler_DetailBTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _DetailARepeats;
                float _DetailAContrast;
                float _DetailBRepeats;
                float _DetailBContrast;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 aerial = SAMPLE_TEXTURE2D(_AerialTex, sampler_AerialTex, input.uv) * _Color;
                
                float2 detailUV = input.positionWS.xz;
                
                half4 detailA = SAMPLE_TEXTURE2D(_DetailATex, sampler_DetailATex, detailUV * (1.0 / _DetailARepeats));
                half4 detailB = SAMPLE_TEXTURE2D(_DetailBTex, sampler_DetailBTex, detailUV * (1.0 / _DetailBRepeats));

                half4 c = aerial * 
                         ((detailA * 2.0 - 1.0) * _DetailAContrast + 1.0) * 
                         ((detailB * 2.0 - 1.0) * _DetailBContrast + 1.0);

                // Fallback normal if mesh lacks them
                float3 norm = length(input.normalWS) > 0.1 ? normalize(input.normalWS) : float3(0,1,0);
                
                Light mainLight = GetMainLight();
                half NdotL = saturate(dot(norm, normalize(mainLight.direction)));
                
                half3 ambient = SampleSH(norm);
                
                half3 lighting = (mainLight.color * NdotL) + ambient;
                
                // FORCE minimum lighting to guarantee it never goes pitch black
                lighting = max(lighting, half3(0.8, 0.8, 0.8));

                return half4(c.rgb * lighting, 1.0);
            }
            ENDHLSL
        }
    }
}
