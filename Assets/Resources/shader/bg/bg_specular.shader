// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable
// Upgrade NOTE: commented out 'float4 unity_LightmapST', a built-in variable
// Upgrade NOTE: commented out 'sampler2D unity_Lightmap', a built-in variable
// Upgrade NOTE: replaced tex2D unity_Lightmap with UNITY_SAMPLE_TEX2D

Shader "UP/01_Bg_Specular"
{
	Properties
	{
		_TintColor ("Tint Color", Color) = (1,1,1,1)
		_MainTex ("Main Texture", 2D) = "white" {}
		_SpecTex ("Aniso Texture (1 Channel)", 2D) = "white" {}
		_Fresnel ("Fresnel Value", Float) = 1
		_AnisoOffset ("Anisotropic Offset", Range(-1, 1)) = 0
		_AnisoTick ("Anisotropic Thickness", Range(0.008, 0.03)) = 0.008
		_HairSpecularColor ("Anisotropic Color", Color) = (1,1,1,1)
		_Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
	}
	SubShader
	{
		Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
		Pass
		{
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" "SHADOWSUPPORT" = "true" }

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fwdbase

			#include "Lighting.cginc"
			#include "AutoLight.cginc"

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 in_POSITION0 : POSITION;
				float3 in_NORMAL0 : NORMAL0;
				float2 in_TEXCOORD0 : TEXCOORD0;
				float2 in_TEXCOORD1 : TEXCOORD1;
			};

			struct v2f
			{
				float3 vs_NORMAL0 : NORMAL0;
				float vs_TEXCOORD4 : TEXCOORD4;
				float2 vs_TEXCOORD0 : TEXCOORD0;
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float3 vs_TEXCOORD2 : TEXCOORD2;
				float3 vs_TEXCOORD3 : TEXCOORD3;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			// float4 unity_LightmapST;
			float4 u_xlat1;
			float u_xlat6;
			float4 _HairSpecularColor;
			float4 _TintColor;
			float _Dimmed;
			float _Fresnel;
			float _AnisoOffset;
			float _AnisoTick;
			sampler2D _MainTex;
			sampler2D _SpecTex;
			// sampler2D unity_Lightmap;
			float4 u_xlat0;
			float3 u_xlat16_0;
			float3 u_xlat10_0;
			float3 u_xlat16_1;
			float3 u_xlat16_2;
			float u_xlat16_4;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
				u_xlat0 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
				u_xlat0 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0;
				u_xlat0 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0;
				u_xlat0 = u_xlat0 + unity_ObjectToWorld_t[3];
				u_xlat1 = u_xlat0.yyyy * unity_MatrixVP_t[1];
				u_xlat1 = unity_MatrixVP_t[0] * u_xlat0.xxxx + u_xlat1;
				u_xlat1 = unity_MatrixVP_t[2] * u_xlat0.zzzz + u_xlat1;
				o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat0.wwww + u_xlat1;
				u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
				u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
				u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
				u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
				u_xlat6 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat6 = rsqrt(u_xlat6);
				u_xlat0.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0.xyz;
				u_xlat6 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat6 = (-u_xlat6) + 1.0;
				u_xlat1.x = u_xlat6 * u_xlat6;
				u_xlat1.x = u_xlat1.x * u_xlat1.x;
				o.vs_TEXCOORD4 = u_xlat6 * u_xlat1.x;
				o.vs_NORMAL0.xyz = i.in_NORMAL0.xyz;
				o.vs_TEXCOORD1.xy = i.in_TEXCOORD1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				o.vs_TEXCOORD2.xyz = u_xlat0.xyz;
				o.vs_TEXCOORD3.xyz = u_xlat0.xyz;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat0.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat0.x = rsqrt(u_xlat0.x);
				u_xlat0.xyz = u_xlat0.xxx * i.vs_NORMAL0.xyz;
				u_xlat0.x = dot(u_xlat0.xyz, i.vs_TEXCOORD3.xyz);
				u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
				u_xlat16_1.x = u_xlat0.x + _AnisoOffset;
				u_xlat16_1.x = u_xlat16_1.x * _AnisoTick;
				u_xlat16_1.x = u_xlat16_1.x * 180.0;
				u_xlat16_1.x = sin(u_xlat16_1.x);
				u_xlat16_1.x = max(u_xlat16_1.x, 0.0);
				u_xlat16_1.x = log2(u_xlat16_1.x);
				u_xlat10_0.x = tex2D(_SpecTex, i.vs_TEXCOORD0.xy).x;
				u_xlat16_4 = u_xlat10_0.x * 128.0;
				u_xlat16_1.x = u_xlat16_1.x * u_xlat16_4;
				u_xlat16_1.x = exp2(u_xlat16_1.x);
				u_xlat16_1.x = u_xlat10_0.x * u_xlat16_1.x;
				u_xlat16_1.x = u_xlat16_1.x * _Fresnel;
				u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
				u_xlat16_1.xyz = u_xlat16_1.xxx * _HairSpecularColor.xyz;
				u_xlat16_0.xyz = UNITY_SAMPLE_TEX2D(unity_Lightmap, i.vs_TEXCOORD1.xy).xyz;
				u_xlat16_2.xyz = u_xlat16_0.xyz * unity_Lightmap_HDR.xxx;
				u_xlat10_0.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_1.xyz = u_xlat10_0.xyz * u_xlat16_2.xyz + u_xlat16_1.xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				result.xyz = u_xlat16_1.xyz * _TintColor.xyz;
				result.w = 1.0;
				return result;
			}

			ENDCG
		}
	}
}
