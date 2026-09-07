Shader "UP/01_Bg_additive"
{
	Properties
	{
		_TintColor ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
		_CutOutLightCore ("CutOut Light Core", Range(0, 1)) = 0.5
		_MainTex ("Particle Texture", 2D) = "white" {}
		_Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
	}
	SubShader
	{
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass
		{
			Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
			Blend SrcAlpha One, SrcAlpha One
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
				float4 vs_POSITION : SV_POSITION;
			};

			float _Dimmed;
			float4 _MainTex_ST;
			float4 u_xlat0;
			float4 u_xlat16_2;
			float4 _TintColor;
			float _CutOutLightCore;
			sampler2D _MainTex;
			float4 u_xlat16_0;
			float4 u_xlat10_0;
			float u_xlatb0;
			float4 u_xlat1;
			float u_xlatb1;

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
				u_xlat1.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				o.vs_TEXCOORD0.xy = u_xlat1.xy;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
				u_xlatb1 = _CutOutLightCore==1.0;
				if(u_xlatb1){
					u_xlat1 = i.vs_COLOR0 + i.vs_COLOR0;
					u_xlat1 = u_xlat10_0 * u_xlat1;
					result = u_xlat1;
					return result;
				} else {
					u_xlatb0 = _CutOutLightCore<u_xlat10_0.x;
					if(u_xlatb0){
						u_xlat1 = i.vs_COLOR0 + i.vs_COLOR0;
						u_xlat1 = u_xlat1 * _TintColor.wwww;
						result = u_xlat1;
						return result;
					} else {
						u_xlat16_0 = u_xlat10_0.yyyy * i.vs_COLOR0;
						result = u_xlat16_0 * float4(3.0, 3.0, 3.0, 3.0);
						return result;
					}
				}
				return result;
			}

			ENDCG
		}
	}
}
