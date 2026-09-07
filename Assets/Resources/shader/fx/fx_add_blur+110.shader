Shader "UP_FX/add_blur+110"
{
	Properties
	{
		_TintColor ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
		_ColorStrength ("Color Strength", Float) = 1
		_MainTex ("Base Texture (RGB)", 2D) = "white" {}
		_DistortionTex ("Distortion Texture", 2D) = "white" {}
		_BlurFactor ("Blur factor", Float) = 0
		_Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
	}
	SubShader
	{
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent+110" "RenderType" = "Transparent" }
		Pass
		{
			Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent+110" "RenderType" = "Transparent" }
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
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float4 vs_POSITION : SV_POSITION;
			};

			float4 _TintColor;
			float _ColorStrength;
			float _Dimmed;
			float4 _MainTex_ST;
			float4 _DistortionTex_ST;
			float4 phase0_Output0_2;
			float _BlurFactor;
			sampler2D _MainTex;
			sampler2D _DistortionTex;
			float4 u_xlat0;
			float4 u_xlat16_0;
			float4 u_xlat10_0;
			float4 u_xlat1;
			float4 u_xlat16_1;
			float4 u_xlat10_1;
			float4 u_xlat2;
			float4 u_xlat10_2;
			float4 u_xlat10_3;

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
				u_xlat1.xyz = u_xlat16_0.xyz + u_xlat16_0.xyz;
				u_xlat0.w = u_xlat16_0.w * 2.0;
				u_xlat0.xyz = u_xlat1.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				o.vs_COLOR0 = u_xlat0;
				u_xlat0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				u_xlat0.zw = i.in_TEXCOORD0.xy * _DistortionTex_ST.xy + _DistortionTex_ST.zw;
				phase0_Output0_2 = u_xlat0;
				o.vs_TEXCOORD0 = phase0_Output0_2.xy;
				o.vs_TEXCOORD1 = phase0_Output0_2.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.x = tex2D(_DistortionTex, i.vs_TEXCOORD1.xy).z;
				u_xlat0.x = u_xlat10_0.x * _BlurFactor;
				u_xlat16_1 = u_xlat0.xxxx * float4(0.0500000007, 0.0500000007, -0.0500000007, -0.0500000007) + i.vs_TEXCOORD0.xyxy;
				u_xlat16_0 = u_xlat0.xxxx * float4(0.075000003, 0.075000003, -0.075000003, -0.075000003) + i.vs_TEXCOORD0.xyxy;
				u_xlat10_2 = tex2D(_MainTex, u_xlat16_1.xw);
				u_xlat2 = u_xlat10_2 * float4(0.112499997, 0.112499997, 0.112499997, 0.112499997);
				u_xlat10_3 = tex2D(_MainTex, u_xlat16_1.xy);
				u_xlat2 = u_xlat10_3 * float4(0.112499997, 0.112499997, 0.112499997, 0.112499997) + u_xlat2;
				u_xlat10_3 = tex2D(_MainTex, u_xlat16_1.zw);
				u_xlat10_1 = tex2D(_MainTex, u_xlat16_1.zy);
				u_xlat2 = u_xlat10_3 * float4(0.112499997, 0.112499997, 0.112499997, 0.112499997) + u_xlat2;
				u_xlat1 = u_xlat10_1 * float4(0.112499997, 0.112499997, 0.112499997, 0.112499997) + u_xlat2;
				u_xlat10_2 = tex2D(_MainTex, u_xlat16_0.xy);
				u_xlat1 = u_xlat10_2 * float4(0.0562499985, 0.0562499985, 0.0562499985, 0.0562499985) + u_xlat1;
				u_xlat10_2 = tex2D(_MainTex, u_xlat16_0.xw);
				u_xlat1 = u_xlat10_2 * float4(0.0562499985, 0.0562499985, 0.0562499985, 0.0562499985) + u_xlat1;
				u_xlat10_2 = tex2D(_MainTex, u_xlat16_0.zw);
				u_xlat10_0 = tex2D(_MainTex, u_xlat16_0.zy);
				u_xlat1 = u_xlat10_2 * float4(0.0562499985, 0.0562499985, 0.0562499985, 0.0562499985) + u_xlat1;
				u_xlat0 = u_xlat10_0 * float4(0.0562499985, 0.0562499985, 0.0562499985, 0.0562499985) + u_xlat1;
				u_xlat16_0 = u_xlat0 * i.vs_COLOR0;
				result = u_xlat16_0 + u_xlat16_0;
				return result;
			}

			ENDCG
		}
	}
}
