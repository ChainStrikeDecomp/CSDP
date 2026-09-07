Shader "UP_FX/normalReflection"
{
	Properties
	{
		_TintColor ("Tint Color", Color) = (1,1,1,1)
		_ColorStrength ("Tint Color Strength", Float) = 1
		_ReflectionIntensity ("Refraction Intensity", Range(0, 1)) = 0.1
		_DispScrollSpeedX ("Map Scroll Speed X", Float) = 0
		_DispScrollSpeedY ("Map Scroll Speed Y", Float) = 0
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_Reflection ("Reflection", 2D) = "bump" {}
		_Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
	}
	SubShader
	{
		Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
		Pass
		{
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }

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
				float4 vs_POSITION : SV_POSITION;
			};

			float _ColorStrength;
			float4 _Reflection_ST;
			float4 _TintColor;
			float4 _MainTex_ST;
			float _Dimmed;
			float4 phase0_Output0_2;
			float4 u_xlat16_0;
			float4 u_xlat1;
			float4 u_xlat16_2;
			float _ReflectionIntensity;
			sampler2D _Reflection;
			sampler2D _MainTex;
			float4 u_xlat0;
			float4 u_xlat10_0;
			float u_xlat2;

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
				u_xlat16_0 = i.in_COLOR0 * _TintColor;
				u_xlat16_0 = u_xlat16_0 + u_xlat16_0;
				u_xlat0 = u_xlat16_0 * float4(_ColorStrength, _ColorStrength, _ColorStrength, _ColorStrength);
				u_xlat16_2.x = _Dimmed;
				u_xlat16_2.w = 1.0;
				u_xlat0 = u_xlat0 * u_xlat16_2.xxxw;
				o.vs_COLOR0 = u_xlat0;
				u_xlat0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				u_xlat0.zw = i.in_TEXCOORD0.xy * _Reflection_ST.xy + _Reflection_ST.zw;
				phase0_Output0_2 = u_xlat0;
				o.vs_TEXCOORD0 = phase0_Output0_2.xy;
				o.vs_TEXCOORD1 = phase0_Output0_2.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xy = tex2D(_Reflection, i.vs_TEXCOORD1.xy).xy;
				u_xlat2 = _ReflectionIntensity * 0.200000003;
				u_xlat0.xy = u_xlat10_0.xy * float2(u_xlat2, u_xlat2) + i.vs_TEXCOORD0.xy;
				u_xlat10_0 = tex2D(_MainTex, u_xlat0.xy);
				result = u_xlat10_0 * i.vs_COLOR0;
				return result;
			}

			ENDCG
		}
	}
}
