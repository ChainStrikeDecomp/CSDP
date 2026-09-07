Shader "UP_FX/alphaBlendedDissolveRefraction 2Side"
{
	Properties
	{
		_TintColor ("Tint Color", Color) = (1,1,1,1)
		_ColorStrength ("Color strength", Float) = 1
		_MainTex ("Base Texture (RGBA)", 2D) = "white" {}
		_AlphaTex ("Alpha Texture (1 Channel)", 2D) = "white" {}
		_DissolveMap ("Dissolve Texture", 2D) = "white" {}
		_DissolveVal ("Dissolve Value", Range(-0.2, 1.2)) = 1.2
		_LineWidth ("Line Width", Range(0, 0.2)) = 0.1
		_LineColor ("Line Color", Color) = (1,1,1,1)
		_Refraction ("Refraction", 2D) = "bump" {}
		_RefractionIntensity ("Refraction Intensity", Range(0, 1)) = 0.1
		_DispScrollSpeedX ("Map Scroll Speed X", Float) = 0
		_DispScrollSpeedY ("Map Scroll Speed Y", Float) = 0
		_Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
	}
	SubShader
	{
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass
		{
			Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 in_POSITION0 : POSITION;
				float4 in_COLOR0 : COLOR0;
				float2 in_TEXCOORD0 : TEXCOORD0;
				float2 in_TEXCOORD1 : TEXCOORD1;
				float2 in_TEXCOORD2 : TEXCOORD2;
			};

			struct v2f
			{
				float4 vs_COLOR0 : COLOR0;
				float2 vs_TEXCOORD0 : TEXCOORD0;
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float2 vs_TEXCOORD2 : TEXCOORD2;
				float4 vs_POSITION : SV_POSITION;
			};

			float4 _MainTex_ST;
			float4 _DissolveMap_ST;
			float4 _Refraction_ST;
			float _ColorStrength;
			float _DispScrollSpeedX;
			float _DispScrollSpeedY;
			float4 _TintColor;
			float _Dimmed;
			float4 u_xlat16_0;
			float4 u_xlat1;
			float2 u_xlat7;
			bool u_xlatb7;
			float _DissolveVal;
			float _LineWidth;
			float _RefractionIntensity;
			float4 _LineColor;
			sampler2D _MainTex;
			sampler2D _Refraction;
			sampler2D _DissolveMap;
			sampler2D _AlphaTex;
			float4 u_xlat0;
			float3 u_xlat10_0;
			bool u_xlatb0;
			float3 u_xlat16_1;
			float4 u_xlat16_2;
			float4 u_xlat10_2;
			float u_xlat16_4;
			float u_xlat10_9;
			float u_xlat16_10;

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
				u_xlat16_0 = u_xlat16_0 * float4(_ColorStrength, _ColorStrength, _ColorStrength, _ColorStrength);
				u_xlat16_2.x = _Dimmed;
				u_xlat16_2.w = 1.0;
				o.vs_COLOR0 = u_xlat16_0 * u_xlat16_2.xxxw;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				o.vs_TEXCOORD1.xy = i.in_TEXCOORD1.xy * _DissolveMap_ST.xy + _DissolveMap_ST.zw;
				u_xlat1.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
				bool2 u_xlatb7 = u_xlat1.xy >=  -u_xlat1.xy;
				u_xlat7.x = (u_xlatb7.x) ? float(1.0) : float(-1.0);
				u_xlat7.y = (u_xlatb7.y) ? float(1.0) : float(-1.0);
				u_xlat1.xy = u_xlat7.xy * u_xlat1.xy;
				u_xlat1.xy = frac(u_xlat1.xy);
				u_xlat16_2.xy = i.in_TEXCOORD2.xy * _Refraction_ST.xy + _Refraction_ST.zw;
				u_xlat1.xy = u_xlat7.xy * u_xlat1.xy + u_xlat16_2.xy;
				o.vs_TEXCOORD2.xy = u_xlat1.xy;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;

				u_xlat10_0.xy = tex2D(_Refraction, i.vs_TEXCOORD2.xy).xy;
				u_xlat16_1.x = _RefractionIntensity * 0.200000003;
				u_xlat16_1.xy = u_xlat10_0.xy * u_xlat16_1.xx + i.vs_TEXCOORD1.xy;
				u_xlat10_0.xyz = tex2D(_DissolveMap, u_xlat16_1.xy).xyz;
				u_xlat10_9 = tex2D(_AlphaTex, u_xlat16_1.xy).x;
				u_xlat16_1.xyz = (-u_xlat10_0.xyz) + float3(1.0, 1.0, 1.0);
				u_xlat16_10 = max(_DissolveVal, -1.0);
				u_xlat16_10 = min(u_xlat16_10, 1.0);
				u_xlat16_10 = u_xlat16_10 + -1.0;
				u_xlat16_2.xyz = float3(u_xlat16_10, u_xlat16_10, u_xlat16_10) + u_xlat16_1.xyz;
				u_xlat16_4 = _LineWidth * (-u_xlat16_10) + (-u_xlat16_10);
				u_xlat16_1.x = (-u_xlat16_4) + u_xlat16_1.x;
				u_xlat16_1.x = u_xlat16_1.x + 0.99000001;
				u_xlat16_1.x = trunc(u_xlat16_1.x);
				u_xlat16_1.xyz = u_xlat16_1.xxx * (-_LineColor.xyz) + _LineColor.xyz;
				bool3 u_xlatb0 = u_xlat16_2.xyz <  float4(0.0, 0.0, 0.0, 0.0).xyz;
				u_xlat16_10 = u_xlat16_2.x + 0.99000001;
				u_xlat16_10 = trunc(u_xlat16_10);
				u_xlat16_1.xyz = float3(u_xlat16_10, u_xlat16_10, u_xlat16_10) * u_xlat16_1.xyz;
				u_xlatb0.x = u_xlatb0.y || u_xlatb0.x;
				u_xlatb0.x = u_xlatb0.z || u_xlatb0.x;
				if(((int(u_xlatb0.x) * -1))!=0){discard;}
				u_xlat10_2 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
				result.xyz = u_xlat10_2.xyz * i.vs_COLOR0.xyz + u_xlat16_1.xyz;
				u_xlat0 = u_xlat10_9 * u_xlat10_2.w;
				result.w = u_xlat0 * i.vs_COLOR0.w;
				return result;
			}

			ENDCG
		}
	}
}
