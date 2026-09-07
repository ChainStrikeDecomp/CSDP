// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable
// Upgrade NOTE: commented out 'float4 unity_LightmapST', a built-in variable
// Upgrade NOTE: commented out 'sampler2D unity_Lightmap', a built-in variable
// Upgrade NOTE: replaced tex2D unity_Lightmap with UNITY_SAMPLE_TEX2D

Shader "UP/01_Bg_tileAlphaUvSpec"
{
	Properties
	{
		_TintColor ("Tint Color", Color) = (1,1,1,1)
		_MainTex ("Main Texture", 2D) = "white" {}
		_UvTex ("UV (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha (R)", 2D) = "white" {}
		_XScrollSpeed ("X Scroll Speed", Float) = 1
		_YScrollSpeed ("Y Scroll Speed", Float) = 1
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
			float _Dimmed;
			float _Fresnel;
			float _AnisoOffset;
			float _AnisoTick;
			sampler2D _MainTex;
			sampler2D _SpecTex;
			// sampler2D unity_Lightmap;
			float4 u_xlat0;
			float4 u_xlat16_0;
			float u_xlat10_0;
			float4 u_xlat16_1;
			float3 u_xlat16_2;
			float4 u_xlat10_2;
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
				u_xlat10_0 = tex2D(_SpecTex, i.vs_TEXCOORD0.xy).x;
				u_xlat16_4 = u_xlat10_0 * 128.0;
				u_xlat16_1.x = u_xlat16_1.x * u_xlat16_4;
				u_xlat16_1.x = exp2(u_xlat16_1.x);
				u_xlat16_1.x = u_xlat10_0 * u_xlat16_1.x;
				u_xlat16_1.x = u_xlat16_1.x * _Fresnel;
				u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
				u_xlat16_0 = u_xlat16_1.xxxx * _HairSpecularColor;
				u_xlat16_2.xyz = UNITY_SAMPLE_TEX2D(unity_Lightmap, i.vs_TEXCOORD1.xy).xyz;
				u_xlat16_1.xyz = u_xlat16_2.xyz * unity_Lightmap_HDR.xxx;
				u_xlat10_2 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
				u_xlat16_1.w = 1.0;
				u_xlat16_0 = u_xlat10_2 * u_xlat16_1 + u_xlat16_0;
				result = u_xlat16_0 * float4(_Dimmed, _Dimmed, _Dimmed, _Dimmed);
				return result;
			}

			ENDCG
		}
		Pass
		{
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
			ZWrite Off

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
				float2 in_TEXCOORD0 : TEXCOORD0;
				float4 in_COLOR0 : COLOR0;
			};

			struct v2f
			{
				float2 vs_TEXCOORD0 : TEXCOORD0;
				float4 vs_COLOR0 : COLOR0;
				float4 vs_POSITION : SV_POSITION;
			};

			float _Dimmed;
			float4 _TintColor;
			float _XScrollSpeed;
			float _YScrollSpeed;
			float4 _UvTex_ST;
			float4 u_xlat1;
			float2 u_xlat4;
			bool u_xlatb4;
			sampler2D _UvTex;
			sampler2D _AlphaTex;
			float4 u_xlat0;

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
				u_xlat0.xy = _Time.yy * float2(_XScrollSpeed, _YScrollSpeed);
				bool2 u_xlatb4 = u_xlat0.xy >=  -u_xlat0.xy;
				u_xlat4.x = (u_xlatb4.x) ? float(1.0) : float(-1.0);
				u_xlat4.y = (u_xlatb4.y) ? float(1.0) : float(-1.0);
				u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
				u_xlat0.xy = frac(u_xlat0.xy);
				u_xlat1.xy = i.in_TEXCOORD0.xy * _UvTex_ST.xy + _UvTex_ST.zw;
				o.vs_TEXCOORD0.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
				u_xlat0 = i.in_COLOR0 * _TintColor;
				o.vs_COLOR0 = u_xlat0 * float4(_Dimmed, _Dimmed, _Dimmed, _Dimmed);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat0.xyz = tex2D(_UvTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat0.w = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
				u_xlat0 = u_xlat0 * i.vs_COLOR0;
				result = u_xlat0;
				return result;
			}

			ENDCG
		}
	}
}
