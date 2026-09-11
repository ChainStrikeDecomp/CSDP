Shader "UP/01_Bg_alphaBlendedDissolve"
{
	Properties
	{
		_TintColor ("Tint Color", Color) = (1,1,1,1)
		_MainTex ("Base Texture (RGBA)", 2D) = "white" {}
		_AlphaTex ("Alpha Texture (1 Channel)", 2D) = "white" {}
		_DissolveMap ("Dissolve Texture", 2D) = "white" {}
		_DissolveVal ("Dissolve Value", Range(-0.2, 1.2)) = 1.2
		_LineWidth ("Line Width", Range(0, 0.2)) = 0.1
		_LineColor ("Line Color", Color) = (1,1,1,1)
		_Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
	}
	SubShader
	{
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry" "RenderType" = "Transparent" }
		Pass
		{
			Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry" "RenderType" = "Transparent" }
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
				float4 vs_POSITION : SV_POSITION;
			};

			float4 _MainTex_ST;
			float4 _DissolveMap_ST;
			float4 _TintColor;
			float _Dimmed;
			float4 u_xlat0;
			float4 u_xlat16_0;
			float4 u_xlat1;
			float4 u_xlat16_2;
			float _DissolveVal;
			float _LineWidth;
			float4 _LineColor;
			sampler2D _MainTex;
			sampler2D _DissolveMap;
			sampler2D _AlphaTex;
			float4 u_xlat10_0;
			float4 u_xlat16_1;
			float2 u_xlat16_3;
			float u_xlat6;
			float u_xlat10_6;
			float u_xlatb6;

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
				u_xlat16_2.x = _Dimmed;
				u_xlat16_2.w = 1.0;
				o.vs_COLOR0 = u_xlat16_0 * u_xlat16_2.xxxw;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				o.vs_TEXCOORD1.xy = i.in_TEXCOORD0.xy * _DissolveMap_ST.xy + _DissolveMap_ST.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;

				u_xlat10_0 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
				u_xlat16_1.x = u_xlat10_0.w;
				u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
				u_xlat16_1.x = u_xlat16_1.x + -0.5;
				u_xlatb6 = u_xlat16_1.x<0.0;
				if(((int(u_xlatb6) * -1))!=0){discard;}
				u_xlat16_1.x = _LineWidth + _DissolveVal;
				u_xlat10_6 = tex2D(_DissolveMap, i.vs_TEXCOORD1.xy).x;
				u_xlat16_1.x = (-u_xlat16_1.x) + u_xlat10_6;
				u_xlat16_1.y = u_xlat10_6 + (-_DissolveVal);
				u_xlat16_1.xy = u_xlat16_1.xy + float2(0.99000001, 0.99000001);
				u_xlat16_3.xy = trunc(u_xlat16_1.yx);
				u_xlat6 = trunc(u_xlat16_1.x);
				u_xlat6 = (-u_xlat6) + 1.0;
				u_xlat16_1.xzw = u_xlat16_3.yyy * (-_LineColor.xyz) + _LineColor.xyz;
				u_xlat16_1.xzw = (-u_xlat10_0.xyz) + u_xlat16_1.xzw;
				u_xlat16_1.xyz = u_xlat16_3.xxx * u_xlat16_1.xzw + u_xlat10_0.xyz;
				u_xlat10_0.x = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
				u_xlat16_1.w = u_xlat10_0.x * u_xlat6;
				result = u_xlat16_1 * i.vs_COLOR0;
				return result;
			}

			ENDCG
		}
	}
}
