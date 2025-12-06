Shader "GKCelShader/CelShader" {
	Properties {
		[Header(Main)]
		_MainTex ("Albedo", 2D) = "white" {}
		_Color ("Color Tint", Color) = (1, 1, 1, 1)
		
		[Header(Outline)]
		_OutlineWidth ("Outline Width", Range(0, 1)) = 0.1
		_OutlineColor ("Outline Color", Color) = (0, 0, 0, 1)
		
		[Header(Cel Shading)]
		_ShadowColor ("Shadow Color", Color) = (0.5, 0.5, 0.5, 1)
		_ShadowThreshold ("Shadow Threshold", Range(0, 1)) = 0.5
		_ShadowSoftness ("Shadow Softness", Range(0, 0.5)) = 0.1
		
		[Header(Specular)]
		_SpecularColor ("Specular Color", Color) = (1, 1, 1, 1)
		_SpecularSize ("Specular Size", Range(0, 1)) = 0.3
	}

	SubShader {
		Tags { "RenderType" = "Opaque" }

		// === MAIN SHADING PASS (renders first) ===
		Pass {
			Name "ForwardBase"
			Tags { "LightMode" = "ForwardBase" }
			Cull Back
			ZWrite On

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fwdbase
			#pragma multi_compile_fog

			#include "UnityCG.cginc"
			#include "Lighting.cginc"
			#include "AutoLight.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			float4 _Color;
			float4 _ShadowColor;
			float _ShadowThreshold;
			float _ShadowSoftness;
			float4 _SpecularColor;
			float _SpecularSize;

			struct v2f {
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 normal : TEXCOORD1;
				float3 worldPos : TEXCOORD2;
				float3 viewDir : TEXCOORD3;
				SHADOW_COORDS(4)
				UNITY_FOG_COORDS(5)
			};

			v2f vert(appdata_base v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.normal = UnityObjectToWorldNormal(v.normal);
				o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.viewDir = normalize(_WorldSpaceCameraPos - o.worldPos);
				TRANSFER_SHADOW(o);
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				// Sample albedo with fallback to white if missing
				fixed4 texColor = tex2D(_MainTex, i.uv);
				
				// If texture is pure magenta/pink (missing texture indicator), use white instead
				fixed4 baseColor = texColor;
				if (texColor.r > 0.9 && texColor.b > 0.9 && texColor.g < 0.1)
				{
					baseColor = fixed4(1, 1, 1, 1); // fallback to white
				}
				baseColor = baseColor * _Color;

				// Normalize vectors
				float3 normal = normalize(i.normal);
				float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
				float3 viewDir = normalize(i.viewDir);

				// Toon diffuse
				float ndotl = dot(normal, lightDir);
				float shadow = smoothstep(_ShadowThreshold - _ShadowSoftness, _ShadowThreshold + _ShadowSoftness, ndotl);
				fixed3 diffuse = lerp(_ShadowColor.rgb, fixed3(1, 1, 1), shadow);

				// Apply shadow attenuation
				float shadowAtten = SHADOW_ATTENUATION(i);
				diffuse = lerp(diffuse, fixed3(1, 1, 1), shadowAtten * 0.5);

				// Specular
				float3 halfDir = normalize(lightDir + viewDir);
				float spec = pow(max(dot(normal, halfDir), 0.0), 32.0);
				spec = smoothstep(0.4 - _SpecularSize, 0.4 + _SpecularSize, spec);
				fixed3 specular = spec * _SpecularColor.rgb;

				// Combine
				fixed4 finalColor = baseColor * float4(diffuse, 1.0) * _LightColor0;
				finalColor.rgb += specular;

				UNITY_APPLY_FOG(i.fogCoord, finalColor);
				return finalColor;
			}
			ENDCG
		}

		// === OUTLINE PASS (renders after main, using stencil or cull front) ===
		Pass {
			Name "Outline"
			Tags { "LightMode" = "Always" }
			Cull Front
			ZWrite Off
			ZTest LEqual

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			float _OutlineWidth;
			float4 _OutlineColor;

			struct v2f {
				float4 pos : SV_POSITION;
			};

			v2f vert(appdata_base v) {
				v2f o;
				float3 offset = v.vertex.xyz + normalize(v.normal) * (_OutlineWidth * 0.01);
				o.pos = UnityObjectToClipPos(offset);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				return _OutlineColor;
			}
			ENDCG
		}

		// Shadow Caster
		Pass {
			Name "ShadowCaster"
			Tags { "LightMode" = "ShadowCaster" }

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 3.0
			#pragma multi_compile_shadowcaster

			#include "UnityCG.cginc"

			struct v2f {
				V2F_SHADOW_CASTER;
			};

			v2f vert(appdata_base v) {
				v2f o;
				TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target {
				SHADOW_CASTER_FRAGMENT(i);
			}
			ENDCG
		}
	}

	Fallback "Diffuse"
}
