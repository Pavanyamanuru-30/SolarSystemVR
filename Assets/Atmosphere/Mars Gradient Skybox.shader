Shader "Skybox/Mars Gradient"
{
    Properties
    {
        _TopColor ("Top Color", Color) = (0.75, 0.68, 0.54, 1)
        _HorizonColor ("Horizon Color", Color) = (0.85, 0.70, 0.50, 1)
        _BottomColor ("Ground Color", Color) = (0.5, 0.25, 0.15, 1)
        _Intensity ("Intensity", Range(0, 5)) = 1.0
        _Exponent ("Gradient Exponent", Range(0.1, 10)) = 1.0
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float3 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float3 texcoord : TEXCOORD0;
            };

            half4 _TopColor;
            half4 _HorizonColor;
            half4 _BottomColor;
            half _Intensity;
            half _Exponent;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.texcoord = v.texcoord;
                return o;
            }

            half4 frag (v2f i) : SV_Target
            {
                float3 d = normalize(i.texcoord);
                
                half3 c = _BottomColor.rgb;
                
                if (d.y >= 0.0) 
                {
                    // Sky hemisphere: blend from HorizonColor to TopColor
                    float p = pow(d.y, _Exponent);
                    c = lerp(_HorizonColor.rgb, _TopColor.rgb, p);
                } 
                else 
                {
                    // Ground hemisphere: blend from BottomColor to HorizonColor
                    float p = pow(abs(d.y), _Exponent);
                    c = lerp(_HorizonColor.rgb, _BottomColor.rgb, p);
                }
                
                return half4(c * _Intensity, 1.0);
            }
            ENDCG
        }
    }
}
