Shader "UP/01_Bg_dragonWaterwave"
{
	Properties
	{
		_TintColor ("Main Color", Color) = (1,1,1,1)
		_MainTex ("Base Texture (RGBA)", 2D) = "white" {}
		_AlphaMask ("Alpha mask (A)", 2D) = "white" {}
		_MaskIntensity ("Mask Intensity", Range(0, 1)) = 0
		_TintSubColor ("Sub Color", Color) = (1,1,1,1)
		_SubTex ("Sub Texture (RGBA)", 2D) = "white" {}
		_SubAlphaMask ("Alpha mask (A)", 2D) = "white" {}
		_SubMaskIntensity ("SubMask Intensity", Range(0, 1)) = 0
		_Refraction ("Refraction", 2D) = "bump" {}
		_RefractionIntensity ("Refraction Intensity", Range(0, 1)) = 0.1
		_DispScrollSpeedX ("Refraction X Scroll Speed", Float) = 0
		_DispScrollSpeedY ("Refraction Y Scroll Speed", Float) = 0
		_PhaseOffset ("PhaseOffset", Range(0, 1)) = 0
		_Speed ("Speed", Range(0, 10)) = 1
		_Depth ("Depth", Range(0, 1)) = 0.2
		_XDrift ("X Drift", Range(0, 2)) = 0.05
		_ZDrift ("Z Drift", Range(0, 2)) = 0.12
		_Scale ("Scale", Range(0.1, 10)) = 1
		_Curve ("Curve", Range(0, 1)) = 1
		_Variation ("WaveVariation", Range(0, 1)) = 0.33
		_Size ("Size", Range(0, 1)) = 1
		_Limited ("Limited", Range(0, 10)) = 0
		_Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
	}
	SubShader
	{
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent+100" "RenderType" = "Transparent" }
		Pass
		{
			Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent+100" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 in_POSITION0 : POSITION;
				float4 in_COLOR0 : COLOR0;
				float2 in_TEXCOORD0 : TEXCOORD0;
			};

			struct v2f
			{
				float4 vs_COLOR0 : COLOR0;
				float4 vs_COLOR1 : COLOR1;
				float2 vs_TEXCOORD0 : TEXCOORD0;
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float2 vs_TEXCOORD2 : TEXCOORD2;
				float2 vs_TEXCOORD3 : TEXCOORD3;
				float4 vs_POSITION : SV_POSITION;
			};

			float4 _TintColor;
			float4 _TintSubColor;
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
			float _DispScrollSpeedX;
			float _DispScrollSpeedY;
			float _Dimmed;
			float4 _MainTex_ST;
			float4 _Refraction_ST;
			float4 _SubTex_ST;
			float4 phase0_Output0_3;
			float4 u_xlat16_0;
			float4 u_xlat1;
			float4 u_xlat2;
			float u_xlatb2;
			float2 u_xlat16_3;
			float3 u_xlat5;
			float u_xlatb5;
			float u_xlat6;
			float u_xlat9;
			float u_xlat13;
			float u_xlatb13;
			float _RefractionIntensity;
			float _MaskIntensity;
			sampler2D _Refraction;
			sampler2D _MainTex;
			sampler2D _AlphaMask;
			float4 u_xlat0;
			float u_xlat10_0;
			float2 u_xlat16_1;
			float4 u_xlat10_1;
			float u_xlat16_2;
			float2 u_xlat10_3;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				u_xlat16_0.xy = float2(_PhaseOffset, _PhaseOffset) * float2(6.28000021, 3.52622008);
				u_xlat1.x = _Time.y * _Speed + u_xlat16_0.x;
				u_xlat16_0.x = i.in_POSITION0.y * _Size;
				u_xlat5.xyz = u_xlat16_0.xxx * unity_ObjectToWorld_t[1].xyz;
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
				u_xlat9 = _Time.y * u_xlat16_0.x + u_xlat16_0.y;
				u_xlat6 = dot(u_xlat5.xz, float2(_XDrift, _ZDrift));
				u_xlat9 = u_xlat6 * _Scale + u_xlat9;
				u_xlat9 = sin(u_xlat9);
				u_xlat1.x = u_xlat9 * u_xlat2.x + u_xlat1.x;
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
				u_xlat0 = u_xlat2 * u_xlat0.wwww + u_xlat1;
				o.vs_POSITION = u_xlat0;
				u_xlat16_0 = i.in_COLOR0 * _TintColor;
				u_xlat16_0.xyz = u_xlat16_0.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				o.vs_COLOR0 = u_xlat16_0 + u_xlat16_0;
				u_xlat16_0 = i.in_COLOR0 * _TintSubColor;
				u_xlat16_0.xyz = u_xlat16_0.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				o.vs_COLOR1 = u_xlat16_0 + u_xlat16_0;
				u_xlat1.x = _Time.y * _DispScrollSpeedX;
				u_xlatb5 = u_xlat1.x>=(-u_xlat1.x);
				u_xlat5.x = (u_xlatb5) ? 1.0 : -1.0;
				u_xlat1.x = u_xlat5.x * u_xlat1.x;
				u_xlat1.x = frac(u_xlat1.x);
				u_xlat1.x = u_xlat1.x * u_xlat5.x;
				u_xlat16_3.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				u_xlat13 = _Time.y * _DispScrollSpeedY;
				u_xlatb2 = u_xlat13>=(-u_xlat13);
				u_xlat2.x = (u_xlatb2) ? 1.0 : -1.0;
				u_xlat13 = u_xlat13 * u_xlat2.x;
				u_xlat13 = frac(u_xlat13);
				u_xlat1.y = u_xlat13 * u_xlat2.x;
				u_xlat0.xy = u_xlat1.xy * float2(2.0, 2.0) + u_xlat16_3.xy;
				u_xlat16_3.xy = i.in_TEXCOORD0.xy * _Refraction_ST.xy + _Refraction_ST.zw;
				u_xlat0.zw = u_xlat1.xy * float2(3.0, 3.0) + u_xlat16_3.xy;
				phase0_Output0_3 = u_xlat0;
				u_xlatb13 = u_xlat1.y>=(-u_xlat1.y);
				u_xlat13 = (u_xlatb13) ? 1.0 : -1.0;
				u_xlat5.x = u_xlat13 * u_xlat1.y;
				u_xlat5.x = frac(u_xlat5.x);
				u_xlat5.x = u_xlat5.x * u_xlat13;
				u_xlat1.z = u_xlat5.x * 5.0;
				u_xlat16_3.xy = i.in_TEXCOORD0.xy * _SubTex_ST.xy + _SubTex_ST.zw;
				u_xlat1.xy = u_xlat1.xz + u_xlat16_3.xy;
				o.vs_TEXCOORD2.xy = u_xlat1.xy;
				o.vs_TEXCOORD3.xy = i.in_TEXCOORD0.xy;
				o.vs_TEXCOORD0 = phase0_Output0_3.xy;
				o.vs_TEXCOORD1 = phase0_Output0_3.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0 = tex2D(_AlphaMask, i.vs_TEXCOORD3.xy).x;
				u_xlat0 = u_xlat10_0 + _MaskIntensity;
				u_xlat10_3.xy = tex2D(_Refraction, i.vs_TEXCOORD1.xy).xy;
				u_xlat16_1.x = _RefractionIntensity * 0.200000003;
				u_xlat16_1.xy = u_xlat10_3.xy * u_xlat16_1.xx + i.vs_TEXCOORD0.xy;
				u_xlat10_1 = tex2D(_MainTex, u_xlat16_1.xy);
				u_xlat16_2 = u_xlat0 * u_xlat10_1.w;
				result.xyz = u_xlat10_1.xyz * i.vs_COLOR0.xyz;
				result.w = u_xlat16_2 * i.vs_COLOR0.w;
				return result;
			}

			ENDCG
		}
		Pass
		{
			Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent+100" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 in_POSITION0 : POSITION;
				float4 in_COLOR0 : COLOR0;
				float2 in_TEXCOORD0 : TEXCOORD0;
			};

			struct v2f
			{
				float4 vs_COLOR0 : COLOR0;
				float4 vs_COLOR1 : COLOR1;
				float2 vs_TEXCOORD0 : TEXCOORD0;
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float2 vs_TEXCOORD2 : TEXCOORD2;
				float2 vs_TEXCOORD3 : TEXCOORD3;
				float4 vs_POSITION : SV_POSITION;
			};

			float4 _TintColor;
			float4 _TintSubColor;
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
			float _DispScrollSpeedX;
			float _DispScrollSpeedY;
			float _Dimmed;
			float4 _MainTex_ST;
			float4 _Refraction_ST;
			float4 _SubTex_ST;
			float4 phase0_Output0_3;
			float4 u_xlat16_0;
			float4 u_xlat1;
			float4 u_xlat2;
			float u_xlatb2;
			float2 u_xlat16_3;
			float3 u_xlat5;
			float u_xlatb5;
			float u_xlat6;
			float u_xlat9;
			float u_xlat13;
			float u_xlatb13;
			float _SubMaskIntensity;
			sampler2D _SubTex;
			sampler2D _SubAlphaMask;
			float4 u_xlat0;
			float u_xlat10_0;
			float4 u_xlat10_1;
			float u_xlat16_2;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				u_xlat16_0.xy = float2(_PhaseOffset, _PhaseOffset) * float2(6.28000021, 3.52622008);
				u_xlat1.x = _Time.y * _Speed + u_xlat16_0.x;
				u_xlat16_0.x = i.in_POSITION0.y * _Size;
				u_xlat5.xyz = u_xlat16_0.xxx * unity_ObjectToWorld_t[1].xyz;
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
				u_xlat9 = _Time.y * u_xlat16_0.x + u_xlat16_0.y;
				u_xlat6 = dot(u_xlat5.xz, float2(_XDrift, _ZDrift));
				u_xlat9 = u_xlat6 * _Scale + u_xlat9;
				u_xlat9 = sin(u_xlat9);
				u_xlat1.x = u_xlat9 * u_xlat2.x + u_xlat1.x;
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
				u_xlat0 = u_xlat2 * u_xlat0.wwww + u_xlat1;
				o.vs_POSITION = u_xlat0;
				u_xlat16_0 = i.in_COLOR0 * _TintColor;
				u_xlat16_0.xyz = u_xlat16_0.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				o.vs_COLOR0 = u_xlat16_0 + u_xlat16_0;
				u_xlat16_0 = i.in_COLOR0 * _TintSubColor;
				u_xlat16_0.xyz = u_xlat16_0.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				o.vs_COLOR1 = u_xlat16_0 + u_xlat16_0;
				u_xlat1.x = _Time.y * _DispScrollSpeedX;
				u_xlatb5 = u_xlat1.x>=(-u_xlat1.x);
				u_xlat5.x = (u_xlatb5) ? 1.0 : -1.0;
				u_xlat1.x = u_xlat5.x * u_xlat1.x;
				u_xlat1.x = frac(u_xlat1.x);
				u_xlat1.x = u_xlat1.x * u_xlat5.x;
				u_xlat16_3.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				u_xlat13 = _Time.y * _DispScrollSpeedY;
				u_xlatb2 = u_xlat13>=(-u_xlat13);
				u_xlat2.x = (u_xlatb2) ? 1.0 : -1.0;
				u_xlat13 = u_xlat13 * u_xlat2.x;
				u_xlat13 = frac(u_xlat13);
				u_xlat1.y = u_xlat13 * u_xlat2.x;
				u_xlat0.xy = u_xlat1.xy * float2(2.0, 2.0) + u_xlat16_3.xy;
				u_xlat16_3.xy = i.in_TEXCOORD0.xy * _Refraction_ST.xy + _Refraction_ST.zw;
				u_xlat0.zw = u_xlat1.xy * float2(3.0, 3.0) + u_xlat16_3.xy;
				phase0_Output0_3 = u_xlat0;
				u_xlatb13 = u_xlat1.y>=(-u_xlat1.y);
				u_xlat13 = (u_xlatb13) ? 1.0 : -1.0;
				u_xlat5.x = u_xlat13 * u_xlat1.y;
				u_xlat5.x = frac(u_xlat5.x);
				u_xlat5.x = u_xlat5.x * u_xlat13;
				u_xlat1.z = u_xlat5.x * 5.0;
				u_xlat16_3.xy = i.in_TEXCOORD0.xy * _SubTex_ST.xy + _SubTex_ST.zw;
				u_xlat1.xy = u_xlat1.xz + u_xlat16_3.xy;
				o.vs_TEXCOORD2.xy = u_xlat1.xy;
				o.vs_TEXCOORD3.xy = i.in_TEXCOORD0.xy;
				o.vs_TEXCOORD0 = phase0_Output0_3.xy;
				o.vs_TEXCOORD1 = phase0_Output0_3.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0 = tex2D(_SubAlphaMask, i.vs_TEXCOORD3.xy).x;
				u_xlat0 = u_xlat10_0 * _SubMaskIntensity;
				u_xlat10_1 = tex2D(_SubTex, i.vs_TEXCOORD2.xy);
				u_xlat16_2 = u_xlat0 * u_xlat10_1.w;
				result.xyz = u_xlat10_1.xyz * i.vs_COLOR1.xyz;
				result.w = u_xlat16_2 * i.vs_COLOR1.w;
				return result;
			}

			ENDCG
		}
	}
}
