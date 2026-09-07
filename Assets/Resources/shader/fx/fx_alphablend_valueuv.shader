Shader "UP_FX/alphablend_valueUV"
{
	Properties
	{
		[Header(Ambient)] _MainTex ("Base Texture (RGBA)", 2D) = "white" {}
		_ColorStrength ("Ambient Intensity", Float) = 1
		_TintColor ("Ambient Color", Color) = (1,1,1,1)
		_XScrollSpeed ("X Scroll Speed", Float) = 0
		_YScrollSpeed ("Y Scroll Speed", Float) = 0
		[Header(Alpha)] _AlphaTex ("Alpha Texture (1 Channel)", 2D) = "white" {}
		_AlphaXScrollSpeed ("X Scroll Speed", Float) = 0
		_AlphaYScrollSpeed ("Y Scroll Speed", Float) = 0
		[Header(Dont Touch)] _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
	}
	SubShader
	{
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass
		{
			Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
			ZWrite Off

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

			float4 _TintColor;
			float _ColorStrength;
			float _XScrollSpeed;
			float _YScrollSpeed;
			float _AlphaXScrollSpeed;
			float _AlphaYScrollSpeed;
			float _Dimmed;
			float4 _MainTex_ST;
			float4 _AlphaTex_ST;
			float4 phase0_Output0_2;
			float4 u_xlat0;
			float4 u_xlat16_0;
			float4 u_xlat1;
			float4 u_xlat16_2;
			sampler2D _MainTex;
			sampler2D _AlphaTex;
			float u_xlat10_0;
			float4 u_xlat10_1;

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
				u_xlat0 = unity_MatrixVP_t[3] * u_xlat0.wwww + u_xlat1;
				o.vs_POSITION = u_xlat0;
				u_xlat16_0 = i.in_COLOR0 * _TintColor;
				u_xlat16_0 = u_xlat16_0 * float4(_ColorStrength, _ColorStrength, _ColorStrength, _ColorStrength);
				u_xlat16_2.x = _Dimmed;
				u_xlat16_2.w = 1.0;
				o.vs_COLOR0 = u_xlat16_0 * u_xlat16_2.xxxw;
				u_xlat16_2.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				u_xlat0.xy = u_xlat16_2.xy + float2(_XScrollSpeed, _YScrollSpeed);
				u_xlat16_2.xy = i.in_TEXCOORD0.xy * _AlphaTex_ST.xy + _AlphaTex_ST.zw;
				u_xlat0.z = u_xlat16_2.x + _AlphaXScrollSpeed;
				u_xlat0.w = u_xlat16_2.y + _AlphaYScrollSpeed;
				phase0_Output0_2 = u_xlat0;
				o.vs_TEXCOORD0 = phase0_Output0_2.xy;
				o.vs_TEXCOORD1 = phase0_Output0_2.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0 = tex2D(_AlphaTex, i.vs_TEXCOORD1.xy).x;
				u_xlat10_1 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
				result.w = u_xlat10_0 * u_xlat10_1.w;
				result.xyz = u_xlat10_1.xyz;
				return result;
			}

			ENDCG
		}
	}
}
