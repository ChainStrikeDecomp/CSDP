Shader "UP/01_Bg_waterReflection_WaveOverlay"
{
	Properties
	{
		[Header(Base)] _TintColor ("Base Color", Color) = (1,1,1,1)
		_OverlayColor ("Overlay Color", Color) = (0.5,0.5,0.5,1)
		_MainTex ("Main Texture", 2D) = "white" {}
		[Header(Reflection)] _Reflection ("Reflection bump Texture", 2D) = "bump" {}
		_ReflectionIntensity ("Refraction Intensity", Range(0, 1)) = 0.1
		_DispScrollSpeedX ("Map Scroll Speed X", Float) = 0
		_DispScrollSpeedY ("Map Scroll Speed Y", Float) = 0
		[Header(LightMap)] _SubTex ("LightMap Color Texutre (RGB)", 2D) = "white" {}
		_LightIntensity ("LightMap Intensity", Range(0, 1)) = 0.1
		_Color ("LightMap Color", Color) = (1,1,1,1)
		[Header(Wave)] _PhaseOffset ("PhaseOffset", Range(0, 1)) = 0
		_Speed ("Speed", Range(0, 10)) = 1
		_Depth ("Depth", Range(0, 1)) = 0.2
		_XDrift ("X Drift", Range(0, 2)) = 0.05
		_ZDrift ("Z Drift", Range(0, 2)) = 0.12
		_Scale ("Scale", Range(0.1, 10)) = 1
		_Curve ("Curve", Range(0, 1)) = 1
		_Variation ("WaveVariation", Range(0, 1)) = 0.33
		_Size ("Size", Range(0, 1)) = 1
		_Limited ("Limited", Range(0, 10)) = 0
		[Header(Dont Touch)] _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
	}
	SubShader
	{
		Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
		Pass
		{
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" "SHADOWSUPPORT" = "true" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha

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
			};

			struct v2f
			{
				float2 vs_TEXCOORD0 : TEXCOORD0;
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float2 vs_TEXCOORD2 : TEXCOORD2;
				float4 vs_POSITION : SV_POSITION;
			};

			float _DispScrollSpeedY;
			float _DispScrollSpeedX;
			float4 _SubTex_ST;
			float4 _Reflection_ST;
			float _PhaseOffset;
			float _Speed;
			float _Depth;
			float _XDrift;
			float _ZDrift;
			float _Scale;
			float _Curve;
			float _Limited;
			float _Size;
			float _Variation;
			float3 u_xlat5;
			float u_xlat6;
			float2 u_xlat9;
			bool u_xlatb9;
			float _ReflectionIntensity;
			float4 _Color;
			float4 _TintColor;
			float4 _OverlayColor;
			float _LightIntensity;
			float _Dimmed;
			sampler2D _Reflection;
			sampler2D _SubTex;
			sampler2D _MainTex;
			float4 u_xlat0;
			float4 u_xlat16_0;
			float4 u_xlat10_0;
			float4 u_xlat1;
			float4 u_xlat16_1;
			float4 u_xlat10_1;
			float4 u_xlat2;
			float u_xlatb2;
			float2 u_xlat16_3;
			float u_xlat8;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				u_xlat16_0.xy = float2(_PhaseOffset, _PhaseOffset) * float2(6.28000021, 3.52622008);
				u_xlat1.x = _Time.y * _Speed + u_xlat16_0.x;
				u_xlat5.x = i.in_POSITION0.y * _Size;
				u_xlat5.xyz = u_xlat5.xxx * unity_ObjectToWorld_t[1].xyz;
				u_xlat5.xyz = unity_ObjectToWorld_t[0].xyz * i.in_POSITION0.xxx + u_xlat5.xyz;
				u_xlat5.xyz = unity_ObjectToWorld_t[2].xyz * i.in_POSITION0.zzz + u_xlat5.xyz;
				u_xlat5.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat5.xyz;
				u_xlat1.x = u_xlat5.x * _Scale + u_xlat1.x;
				u_xlat1.x = sin(u_xlat1.x);
				u_xlat2.x = max(u_xlat5.y, _Limited);
				u_xlat2.x = u_xlat2.x * _Depth;
				u_xlat2.x = u_xlat2.x * _Curve;
				u_xlat1.x = u_xlat1.x * u_xlat2.x + u_xlat5.y;
				u_xlat16_0.x = _Speed * _Variation;
				u_xlat9.x = _Time.y * u_xlat16_0.x + u_xlat16_0.y;
				u_xlat6 = dot(u_xlat5.xz, float2(_XDrift, _ZDrift));
				u_xlat9.x = u_xlat6 * _Scale + u_xlat9.x;
				u_xlat9.x = sin(u_xlat9.x);
				u_xlat1.x = u_xlat9.x * u_xlat2.x + u_xlat1.x;
				u_xlat0 = u_xlat1.xxxx * unity_WorldToObject_t[1];
				u_xlat0 = unity_WorldToObject_t[0] * u_xlat5.xxxx + u_xlat0;
				u_xlat0 = unity_WorldToObject_t[2] * u_xlat5.zzzz + u_xlat0;
				u_xlat0 = u_xlat0 + unity_WorldToObject_t[3];
				u_xlat1 = unity_ObjectToWorld_t[1].yyyy * unity_MatrixVP_t[1];
				u_xlat1 = unity_MatrixVP_t[0] * unity_ObjectToWorld_t[1].xxxx + u_xlat1;
				u_xlat1 = unity_MatrixVP_t[2] * unity_ObjectToWorld_t[1].zzzz + u_xlat1;
				u_xlat1 = unity_MatrixVP_t[3] * unity_ObjectToWorld_t[1].wwww + u_xlat1;
				u_xlat1 = u_xlat0.yyyy * u_xlat1;
				u_xlat2 = unity_ObjectToWorld_t[0].yyyy * unity_MatrixVP_t[1];
				u_xlat2 = unity_MatrixVP_t[0] * unity_ObjectToWorld_t[0].xxxx + u_xlat2;
				u_xlat2 = unity_MatrixVP_t[2] * unity_ObjectToWorld_t[0].zzzz + u_xlat2;
				u_xlat2 = unity_MatrixVP_t[3] * unity_ObjectToWorld_t[0].wwww + u_xlat2;
				u_xlat1 = u_xlat2 * u_xlat0.xxxx + u_xlat1;
				u_xlat2 = unity_ObjectToWorld_t[2].yyyy * unity_MatrixVP_t[1];
				u_xlat2 = unity_MatrixVP_t[0] * unity_ObjectToWorld_t[2].xxxx + u_xlat2;
				u_xlat2 = unity_MatrixVP_t[2] * unity_ObjectToWorld_t[2].zzzz + u_xlat2;
				u_xlat2 = unity_MatrixVP_t[3] * unity_ObjectToWorld_t[2].wwww + u_xlat2;
				u_xlat1 = u_xlat2 * u_xlat0.zzzz + u_xlat1;
				u_xlat2 = unity_ObjectToWorld_t[3].yyyy * unity_MatrixVP_t[1];
				u_xlat2 = unity_MatrixVP_t[0] * unity_ObjectToWorld_t[3].xxxx + u_xlat2;
				u_xlat2 = unity_MatrixVP_t[2] * unity_ObjectToWorld_t[3].zzzz + u_xlat2;
				u_xlat2 = unity_MatrixVP_t[3] * unity_ObjectToWorld_t[3].wwww + u_xlat2;
				o.vs_POSITION = u_xlat2 * u_xlat0.wwww + u_xlat1;
				u_xlat1.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
				bool2 u_xlatb9 = u_xlat1.xy >=  -u_xlat1.xy;
				u_xlat9.x = (u_xlatb9.x) ? float(1.0) : float(-1.0);
				u_xlat9.y = (u_xlatb9.y) ? float(1.0) : float(-1.0);
				u_xlat1.xy = u_xlat9.xy * u_xlat1.xy;
				u_xlat1.xy = frac(u_xlat1.xy);
				u_xlat16_3.xy = i.in_TEXCOORD0.xy * _Reflection_ST.xy + _Reflection_ST.zw;
				u_xlat1.xy = u_xlat9.xy * u_xlat1.xy + u_xlat16_3.xy;
				o.vs_TEXCOORD1.xy = u_xlat1.xy;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				o.vs_TEXCOORD2.xy = i.in_TEXCOORD0.xy * _SubTex_ST.xy + _SubTex_ST.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xy = tex2D(_Reflection, i.vs_TEXCOORD1.xy).xy;
				u_xlat8 = _ReflectionIntensity * 0.200000003;
				u_xlat0.xy = u_xlat10_0.xy * float2(u_xlat8, u_xlat8) + i.vs_TEXCOORD2.xy;
				u_xlat10_0 = tex2D(_SubTex, u_xlat0.xy);
				u_xlat0 = u_xlat10_0 * float4(_LightIntensity, _LightIntensity, _LightIntensity, _LightIntensity);
				u_xlat10_1 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
				u_xlat0 = u_xlat0 * _Color + u_xlat10_1;
				u_xlat16_1 = (-u_xlat0) + float4(1.0, 1.0, 1.0, 1.0);
				u_xlat16_1 = u_xlat16_1 + u_xlat16_1;
				u_xlat2 = (-_OverlayColor) + float4(1.0, 1.0, 1.0, 1.0);
				u_xlat1 = (-u_xlat16_1) * u_xlat2 + float4(1.0, 1.0, 1.0, 1.0);
				u_xlat16_3 = dot(u_xlat0.xyz, float3(0.212599993, 0.715200007, 0.0722000003));
				u_xlat16_0 = u_xlat0 + u_xlat0;
				u_xlat0 = u_xlat16_0 * _OverlayColor;
				u_xlatb2 = u_xlat16_3<0.5;
				u_xlat16_0 = (bool(u_xlatb2)) ? u_xlat0 : u_xlat1;
				u_xlat2.x = u_xlat16_0.w * _TintColor.w;
				u_xlat0.xyz = u_xlat16_0.xyz * _TintColor.xyz;
				u_xlat0.w = u_xlat2.x * _TintColor.w;
				u_xlat0 = u_xlat0 * float4(_Dimmed, _Dimmed, _Dimmed, _Dimmed);
				result = u_xlat0;
				return result;
			}

			ENDCG
		}
	}
}
