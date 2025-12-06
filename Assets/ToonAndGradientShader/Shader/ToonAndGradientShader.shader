Shader "Kams_Shaders/ToonAndGradientShader"
{
    Properties
    {
        [Enum(Toon,0,Gradient,1)] _Mode ("Mode", Float) = 0 // Toggle between Toon (0) and Gradient (1)
        // Toon Shader Properties
        _Color ("Toon Color", Color) = (1,1,1,1) // Color for the character/cat
        _LightThreshold ("Light Threshold", Range(0,1)) = 0.5 // Controls light/shadow transition
        // Gradient Shader Properties
        _TopColor ("Gradient Top Color", Color) = (1,0,1,1) // Purple for the top
        _BottomColor ("Gradient Bottom Color", Color) = (0.5,0,0.5,1) // Darker purple for the bottom
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
            };

            float _Mode;
            // Toon Shader Variables
            float4 _Color;
            float _LightThreshold;
            // Gradient Shader Variables
            float4 _TopColor;
            float4 _BottomColor;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                if (_Mode == 0) // Toon Shader Mode
                {
                    // Simple lighting based on the main light direction
                    float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
                    float3 normal = normalize(i.normal);
                    float lightIntensity = dot(normal, lightDir);

                    // Apply a sharp threshold for toon shading
                    float toonShade = step(_LightThreshold, lightIntensity);
                    return _Color * toonShade;
                }
                else // Gradient Shader Mode
                {
                    // Linearly interpolate between top and bottom colors based on UV.y
                    return lerp(_BottomColor, _TopColor, i.uv.y);
                }
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}