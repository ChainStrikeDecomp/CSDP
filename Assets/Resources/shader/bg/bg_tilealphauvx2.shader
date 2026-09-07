// Upgrade NOTE: commented out 'float4 unity_LightmapST', a built-in variable
// Upgrade NOTE: commented out 'sampler2D unity_Lightmap', a built-in variable
// Upgrade NOTE: replaced tex2D unity_Lightmap with UNITY_SAMPLE_TEX2D

Shader "UP/01_Bg_tileAlphaUvx2"
{
	Properties
	{
		_MainTex ("Main Texture", 2D) = "white" {}
		_TintColor ("Uv Color", Color) = (0.2,0.2,0.2,1)
		_UvTex ("UV (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha", 2D) = "white" {}
		_Reflection ("Reflection bump Texture", 2D) = "bump" {}
		_ReflectionIntensity ("Refraction Intensity", Range(0, 1)) = 0.1
		_TintColor2 ("UV2 Color", Color) = (0.2,0.2,0.2,1)
		_UvTex2 ("UV2 (RGB)", 2D) = "white" {}
		_AlphaTex2 ("Alpha2", 2D) = "white" {}
		_MaskTex2 ("Mask2", 2D) = "white" {}
		_Reflection2 ("Reflection bump Texture", 2D) = "bump" {}
		_ReflectionIntensity2 ("Refraction Intensity", Range(0, 1)) = 0.1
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
				float2 in_TEXCOORD0 : TEXCOORD0;
				float2 in_TEXCOORD1 : TEXCOORD1;
			};

			struct v2f
			{
				float2 vs_TEXCOORD0 : TEXCOORD0;
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float4 vs_POSITION : SV_POSITION;
			};

			// float4 unity_LightmapST;
			float4 u_xlat0;
			float4 u_xlat1;
			float _Dimmed;
			sampler2D _MainTex;
			// sampler2D unity_Lightmap;
			float3 u_xlat16_0;
			float3 u_xlat10_0;
			float3 u_xlat16_1;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				u_xlat0 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
				u_xlat0 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0;
				u_xlat0 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0;
				u_xlat0 = u_xlat0 + unity_ObjectToWorld_t[3];
				u_xlat1 = u_xlat0.yyyy * unity_MatrixVP_t[1];
				u_xlat1 = unity_MatrixVP_t[0] * u_xlat0.xxxx + u_xlat1;
				u_xlat1 = unity_MatrixVP_t[2] * u_xlat0.zzzz + u_xlat1;
				o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat0.wwww + u_xlat1;
				u_xlat0.xy = i.in_TEXCOORD1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
				o.vs_TEXCOORD1.xy = u_xlat0.xy;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat16_0.xyz = UNITY_SAMPLE_TEX2D(unity_Lightmap, i.vs_TEXCOORD1.xy).xyz;
				u_xlat16_1.xyz = u_xlat16_0.xyz * unity_Lightmap_HDR.xxx;
				u_xlat10_0.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz * u_xlat10_0.xyz;
				result.xyz = u_xlat16_1.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				result.w = 1.0;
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
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float4 vs_COLOR0 : COLOR0;
				float4 vs_POSITION : SV_POSITION;
			};

			float _Dimmed;
			float4 _TintColor;
			float4 _UvTex_ST;
			float4 phase0_Output0_1;
			float4 u_xlat16_0;
			float4 u_xlat1;
			float _ReflectionIntensity;
			sampler2D _Reflection;
			sampler2D _UvTex;
			sampler2D _AlphaTex;
			float4 u_xlat0;
			float2 u_xlat10_0;
			float2 u_xlat16_1;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				u_xlat0 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
				u_xlat0 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0;
				u_xlat0 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0;
				u_xlat0 = u_xlat0 + unity_ObjectToWorld_t[3];
				u_xlat1 = u_xlat0.yyyy * unity_MatrixVP_t[1];
				u_xlat1 = unity_MatrixVP_t[0] * u_xlat0.xxxx + u_xlat1;
				u_xlat1 = unity_MatrixVP_t[2] * u_xlat0.zzzz + u_xlat1;
				o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat0.wwww + u_xlat1;
				u_xlat0.xy = i.in_TEXCOORD0.xy * _UvTex_ST.xy + _UvTex_ST.zw;
				u_xlat0.zw = i.in_TEXCOORD0.xy;
				phase0_Output0_1 = u_xlat0;
				u_xlat16_0 = i.in_COLOR0 * _TintColor;
				u_xlat16_0 = u_xlat16_0 * float4(_Dimmed, _Dimmed, _Dimmed, _Dimmed);
				o.vs_COLOR0 = u_xlat16_0 + u_xlat16_0;
				o.vs_TEXCOORD0 = phase0_Output0_1.xy;
				o.vs_TEXCOORD1 = phase0_Output0_1.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xy = tex2D(_Reflection, i.vs_TEXCOORD1.xy).xy;
				u_xlat16_1.x = _ReflectionIntensity * 0.200000003;
				u_xlat16_1.xy = u_xlat10_0.xy * u_xlat16_1.xx + i.vs_TEXCOORD0.xy;
				u_xlat0.xyz = tex2D(_UvTex, u_xlat16_1.xy).xyz;
				u_xlat0.w = tex2D(_AlphaTex, u_xlat16_1.xy).x;
				result = u_xlat0 * i.vs_COLOR0;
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
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float4 vs_COLOR0 : COLOR0;
				float4 vs_POSITION : SV_POSITION;
			};

			float _Dimmed;
			float4 _TintColor2;
			float4 _UvTex2_ST;
			float4 u_xlat0;
			float4 u_xlat16_0;
			float4 u_xlat1;
			float _ReflectionIntensity2;
			sampler2D _Reflection2;
			sampler2D _UvTex2;
			sampler2D _MaskTex2;
			sampler2D _AlphaTex2;
			float2 u_xlat10_0;
			float2 u_xlat16_1;
			float3 u_xlat10_2;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				u_xlat0 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
				u_xlat0 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0;
				u_xlat0 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0;
				u_xlat0 = u_xlat0 + unity_ObjectToWorld_t[3];
				u_xlat1 = u_xlat0.yyyy * unity_MatrixVP_t[1];
				u_xlat1 = unity_MatrixVP_t[0] * u_xlat0.xxxx + u_xlat1;
				u_xlat1 = unity_MatrixVP_t[2] * u_xlat0.zzzz + u_xlat1;
				o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat0.wwww + u_xlat1;
				u_xlat0.xy = i.in_TEXCOORD0.xy * _UvTex2_ST.xy + _UvTex2_ST.zw;
				o.vs_TEXCOORD0.xy = u_xlat0.xy;
				o.vs_TEXCOORD1.xy = i.in_TEXCOORD0.xy;
				u_xlat16_0 = i.in_COLOR0 * _TintColor2;
				u_xlat16_0 = u_xlat16_0 * float4(_Dimmed, _Dimmed, _Dimmed, _Dimmed);
				o.vs_COLOR0 = u_xlat16_0 + u_xlat16_0;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xy = tex2D(_Reflection2, i.vs_TEXCOORD1.xy).xy;
				u_xlat16_1.x = _ReflectionIntensity2 * 0.200000003;
				u_xlat16_1.xy = u_xlat10_0.xy * u_xlat16_1.xx + i.vs_TEXCOORD0.xy;
				u_xlat10_0.x = tex2D(_AlphaTex2, u_xlat16_1.xy).x;
				u_xlat10_2.xyz = tex2D(_UvTex2, u_xlat16_1.xy).xyz;
				result.xyz = u_xlat10_2.xyz * i.vs_COLOR0.xyz;
				u_xlat10_2.x = tex2D(_MaskTex2, i.vs_TEXCOORD1.xy).x;
				u_xlat16_1.x = u_xlat10_2.x * u_xlat10_0.x;
				result.w = u_xlat16_1.x * i.vs_COLOR0.w;
				return result;
			}

			ENDCG
		}
	}
}
