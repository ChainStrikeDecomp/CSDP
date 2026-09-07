// Upgrade NOTE: commented out 'float4 unity_LightmapST', a built-in variable
// Upgrade NOTE: commented out 'sampler2D unity_Lightmap', a built-in variable
// Upgrade NOTE: replaced tex2D unity_Lightmap with UNITY_SAMPLE_TEX2D

Shader "UP/01_Bg_changeColor"
{
	Properties
	{
		_TintColor ("Base Color", Color) = (1,1,1,1)
		_ChangeColor ("Change Color", Color) = (1,1,1,1)
		_MainTex ("Main Texture", 2D) = "white" {}
		_ChangeTex ("Alpha Texture (Gray)", 2D) = "white" {}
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

			#pragma multi_compile LIGHTMAP_ON LIGHTMAP_OFF

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 in_POSITION0 : POSITION;
				float2 in_TEXCOORD0 : TEXCOORD0;
				float2 in_TEXCOORD1 : TEXCOORD1;
			};

			struct v2f
			{
				float2 vs_TEXCOORD0 : TEXCOORD0;
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float4 vs_POSITION : SV_POSITION;
			};

			// float4 unity_LightmapST;
			float4 u_xlat1;
			float4 _TintColor;
			float4 _ChangeColor;
			float _Dimmed;
			sampler2D _ChangeTex;
			sampler2D _MainTex;
			// sampler2D unity_Lightmap;
			float4 u_xlat0;
			float u_xlat10_0;
			float3 u_xlat16_1;
			float3 u_xlat16_2;
			float3 u_xlat10_3;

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
				u_xlat0.xy = i.in_TEXCOORD1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
				o.vs_TEXCOORD1.xy = u_xlat0.xy;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0 = tex2D(_ChangeTex, i.vs_TEXCOORD0.xy).x;
				u_xlat10_3.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat0.xyz = float3(u_xlat10_0, u_xlat10_0, u_xlat10_0) * _ChangeColor.xyz + u_xlat10_3.xyz;
				u_xlat16_1.xyz = UNITY_SAMPLE_TEX2D(unity_Lightmap, i.vs_TEXCOORD1.xy).xyz;
				u_xlat16_2.xyz = u_xlat16_1.xyz * unity_Lightmap_HDR.xxx;
				u_xlat16_2.xyz = u_xlat0.xyz * u_xlat16_2.xyz;
				u_xlat16_2.xyz = u_xlat16_2.xyz * _TintColor.xyz;
				result.xyz = u_xlat16_2.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				result.w = 1.0;
				return result;
			}

			ENDCG
		}
	}
}
