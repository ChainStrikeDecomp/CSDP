// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable
// Upgrade NOTE: commented out 'float4 unity_LightmapST', a built-in variable
// Upgrade NOTE: commented out 'sampler2D unity_Lightmap', a built-in variable
// Upgrade NOTE: replaced tex2D unity_Lightmap with UNITY_SAMPLE_TEX2D

Shader "UP/01_Bg_RimlightLightmap"
{
	Properties
	{
		_TintColor ("Base Color", Color) = (1,1,1,1)
		_OverlayColor ("Overlay Color", Color) = (0.5,0.5,0.5,1)
		_MainTex ("Main Texture (RGB Channel)", 2D) = "white" {}
		_RimTex ("Rim Texture (Gray)", 2D) = "black" {}
		_RimColor ("Rim Color", Color) = (0.5,0.5,0.5,1)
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
				float3 in_NORMAL0 : NORMAL0;
			};

			struct v2f
			{
				float2 vs_TEXCOORD0 : TEXCOORD0;
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float3 vs_TEXCOORD2 : TEXCOORD2;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			// float4 unity_LightmapST;
			float4 u_xlat1;
			float u_xlat6;
			float4 _TintColor;
			float4 _RimColor;
			float4 _OverlayColor;
			float _Dimmed;
			sampler2D _MainTex;
			sampler2D _RimTex;
			// sampler2D unity_Lightmap;
			float4 u_xlat0;
			float3 u_xlat10_0;
			float3 u_xlat16_1;
			float3 u_xlat2;
			float3 u_xlat16_2;
			float3 u_xlat16_3;
			float u_xlatb12;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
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
				u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
				u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
				u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
				u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
				u_xlat6 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat6 = rsqrt(u_xlat6);
				u_xlat0.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0.xyz;
				u_xlat6 = dot(i.in_NORMAL0.xyz, i.in_NORMAL0.xyz);
				u_xlat6 = rsqrt(u_xlat6);
				u_xlat1.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * i.in_NORMAL0.xyz;
				u_xlat0.x = dot(u_xlat1.xyz, u_xlat0.xyz);
				u_xlat0.xyz = u_xlat0.xxx;
				u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
				o.vs_TEXCOORD2.xyz = u_xlat0.xyz;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_1.xyz = (-u_xlat10_0.xyz) * _TintColor.xyz + float3(1.0, 1.0, 1.0);
				u_xlat0.xyz = u_xlat10_0.xyz * _TintColor.xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
				u_xlat2.xyz = (-_OverlayColor.xyz) + float3(1.0, 1.0, 1.0);
				u_xlat2.xyz = (-u_xlat16_1.xyz) * u_xlat2.xyz + float3(1.0, 1.0, 1.0);
				u_xlat16_1.x = dot(u_xlat0.xyz, float3(0.212599993, 0.715200007, 0.0722000003));
				u_xlat0.xyz = u_xlat0.xyz * _OverlayColor.xyz;
				u_xlat0.xyz = u_xlat0.xyz + u_xlat0.xyz;
				u_xlatb12 = u_xlat16_1.x<0.5;
				u_xlat16_1.xyz = (bool(u_xlatb12)) ? u_xlat0.xyz : u_xlat2.xyz;
				u_xlat10_0.xyz = tex2D(_RimTex, i.vs_TEXCOORD2.xx).xyz;
				u_xlat0.xyz = u_xlat10_0.xyz * _RimColor.xyz;
				u_xlat16_2.xyz = UNITY_SAMPLE_TEX2D(unity_Lightmap, i.vs_TEXCOORD1.xy).xyz;
				u_xlat16_3.xyz = u_xlat16_2.xyz * unity_Lightmap_HDR.xxx;
				u_xlat16_1.xyz = u_xlat16_1.xyz * u_xlat16_3.xyz + u_xlat0.xyz;
				u_xlat0.xyz = u_xlat16_1.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				result.xyz = u_xlat0.xyz;
				result.w = 1.0;
				return result;
			}

			ENDCG
		}
	}
}
