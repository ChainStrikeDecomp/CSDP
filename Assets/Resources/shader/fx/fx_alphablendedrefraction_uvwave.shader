Shader "UP_FX/alphaBlendedRefraction_UvWave"
{
	Properties
	{
		_TintColor ("Main Color", Color) = (1,1,1,1)
		_ColorStrength ("Color strength", Float) = 1
		_MainTex ("Base Texture (RGBA)", 2D) = "white" {}
		_AlphaTex ("Alpha Texture (1 Channel)", 2D) = "white" {}
		_Refraction ("Refraction", 2D) = "bump" {}
		_RefractionIntensity ("Refraction Intensity", Range(0, 1)) = 0.1
		_DispScrollSpeedX ("Refraction X Scroll Speed", Float) = 0
		_DispScrollSpeedY ("Refraction Y Scroll Speed", Float) = 0
		_XScrollSpeed ("UV X Scroll Speed", Float) = 0
		_YScrollSpeed ("UV Y Scroll Speed", Float) = 1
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
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass
		{
			Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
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
				float2 vs_TEXCOORD0 : TEXCOORD0;
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float2 vs_TEXCOORD2 : TEXCOORD2;
				float4 vs_POSITION : SV_POSITION;
			};

			float _ColorStrength;
			float4 _TintColor;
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
			float4 _AlphaTex_ST;
			float4 phase0_Output0_2;
			float4 u_xlat0;
			float4 u_xlat1;
			float4 u_xlat2;
			float2 u_xlat16_3;
			float3 u_xlat5;
			float u_xlatb5;
			float u_xlat6;
			float u_xlat9;
			float u_xlatb13;
			float _RefractionIntensity;
			sampler2D _Refraction;
			sampler2D _MainTex;
			sampler2D _AlphaTex;
			float4 phase0_Input0_2;
			float4 u_xlat16_0;
			float4 u_xlat10_0;
			float u_xlat16_1;
			float u_xlat10_2;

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
				u_xlat16_0 = u_xlat16_0 * float4(_ColorStrength, _ColorStrength, _ColorStrength, _ColorStrength);
				u_xlat16_0.xyz = u_xlat16_0.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				o.vs_COLOR0 = u_xlat16_0 + u_xlat16_0;
				u_xlat1.x = _Time.y * _DispScrollSpeedX;
				u_xlatb5 = u_xlat1.x>=(-u_xlat1.x);
				u_xlat5.x = (u_xlatb5) ? 1.0 : -1.0;
				u_xlat1.x = u_xlat5.x * u_xlat1.x;
				u_xlat1.x = frac(u_xlat1.x);
				u_xlat5.y = _Time.y * _DispScrollSpeedY;
				u_xlatb13 = u_xlat5.y>=(-u_xlat5.y);
				u_xlat1.w = (u_xlatb13) ? 1.0 : -1.0;
				u_xlat1.xz = u_xlat1.xw * u_xlat5.xy;
				u_xlat9 = frac(u_xlat1.z);
				u_xlat1.y = u_xlat9 * u_xlat1.w;
				u_xlat16_3.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				u_xlat0.xy = u_xlat1.xy + u_xlat16_3.xy;
				u_xlat16_3.xy = i.in_TEXCOORD0.xy * _AlphaTex_ST.xy + _AlphaTex_ST.zw;
				u_xlat0.zw = u_xlat1.xy + u_xlat16_3.xy;
				phase0_Output0_2 = u_xlat0;
				u_xlat16_3.xy = i.in_TEXCOORD0.xy * _Refraction_ST.xy + _Refraction_ST.zw;
				u_xlat1.xy = u_xlat1.xy + u_xlat16_3.xy;
				o.vs_TEXCOORD2.xy = u_xlat1.xy;
				o.vs_TEXCOORD0 = phase0_Output0_2.xy;
				o.vs_TEXCOORD1 = phase0_Output0_2.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				phase0_Input0_2 = float4(i.vs_TEXCOORD0, i.vs_TEXCOORD1);
				u_xlat10_0.xy = tex2D(_Refraction, i.vs_TEXCOORD2.xy).xy;
				u_xlat16_1 = _RefractionIntensity * 0.200000003;
				u_xlat16_0 = u_xlat10_0.xyxy * float4(u_xlat16_1, u_xlat16_1, u_xlat16_1, u_xlat16_1) + phase0_Input0_2;
				u_xlat10_2 = tex2D(_AlphaTex, u_xlat16_0.zw).x;
				u_xlat10_0 = tex2D(_MainTex, u_xlat16_0.xy);
				u_xlat16_1 = u_xlat10_2 * u_xlat10_0.w;
				result.xyz = u_xlat10_0.xyz * i.vs_COLOR0.xyz;
				result.w = u_xlat16_1 * i.vs_COLOR0.w;
				return result;
			}

			ENDCG
		}
	}
}
