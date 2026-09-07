Shader "UP/01_Bg_base_Overlay_nolight"
{
	Properties
	{
		_TintColor ("Base Color", Color) = (0.5,0.5,0.5,1)
		_MainTex ("Main Texture", 2D) = "white" {}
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
				float2 in_TEXCOORD0 : TEXCOORD0;
			};

			struct v2f
			{
				float2 vs_TEXCOORD0 : TEXCOORD0;
				float4 vs_POSITION : SV_POSITION;
			};

			float4 u_xlat0;
			float4 u_xlat1;
			float4 _TintColor;
			float _Dimmed;
			sampler2D _MainTex;
			float3 u_xlat16_0;
			float3 u_xlat10_1;
			float u_xlatb1;
			float3 u_xlat16_2;
			float u_xlat16_9;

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
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat16_0.xyz = (-_TintColor.xyz) + float3(1.0, 1.0, 1.0);
				u_xlat10_1.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_2.xyz = (-u_xlat10_1.xyz) + float3(1.0, 1.0, 1.0);
				u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
				u_xlat16_0.xyz = (-u_xlat16_2.xyz) * u_xlat16_0.xyz + float3(1.0, 1.0, 1.0);
				u_xlat16_9 = dot(u_xlat10_1.xyz, float3(0.212599993, 0.715200007, 0.0722000003));
				u_xlat16_2.xyz = u_xlat10_1.xyz + u_xlat10_1.xyz;
				u_xlat16_2.xyz = u_xlat16_2.xyz * _TintColor.xyz;
				u_xlatb1 = u_xlat16_9<0.5;
				u_xlat16_0.xyz = (bool(u_xlatb1)) ? u_xlat16_2.xyz : u_xlat16_0.xyz;
				result.xyz = u_xlat16_0.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				result.w = 1.0;
				return result;
			}

			ENDCG
		}
	}
}
