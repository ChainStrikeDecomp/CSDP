// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable

Shader "UP/01_Bg_RimlightAlphablend"
{
	Properties
	{
		_TintColor ("Base Color", Color) = (1,1,1,1)
		_OverlayColor ("Overlay Color", Color) = (0.5,0.5,0.5,1)
		_MainTex ("Main Texture (RGB Channel)", 2D) = "white" {}
		_AlphaTex ("Alpha Texture (1 Channel)", 2D) = "white" {}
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
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 in_POSITION0 : POSITION;
				float3 in_NORMAL0 : NORMAL0;
				float2 in_TEXCOORD0 : TEXCOORD0;
			};

			struct v2f
			{
				float3 vs_NORMAL0 : NORMAL0;
				float2 vs_TEXCOORD0 : TEXCOORD0;
				float3 vs_TEXCOORD1 : TEXCOORD1;
				float3 vs_TEXCOORD2 : TEXCOORD2;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			float4 u_xlat1;
			float3 u_xlat16_3;
			float u_xlat12;
			float4 _TintColor;
			float4 _RimColor;
			float4 _OverlayColor;
			float _Dimmed;
			sampler2D _MainTex;
			sampler2D _AlphaTex;
			sampler2D _RimTex;
			float4 u_xlat0;
			float3 u_xlat10_0;
			float4 u_xlat16_1;
			float3 u_xlat16_2;
			float u_xlatb9;
			float u_xlat16_10;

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
				o.vs_NORMAL0.xyz = i.in_NORMAL0.xyz;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
				u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
				u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
				u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
				u_xlat12 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat12 = rsqrt(u_xlat12);
				u_xlat0.xyz = float3(u_xlat12, u_xlat12, u_xlat12) * u_xlat0.xyz;
				o.vs_TEXCOORD1.xyz = u_xlat0.xyz;
				u_xlat0.xyz = i.in_NORMAL0.yyy * unity_ObjectToWorld_t[1].xyz;
				u_xlat0.xyz = unity_ObjectToWorld_t[0].xyz * i.in_NORMAL0.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_ObjectToWorld_t[2].xyz * i.in_NORMAL0.zzz + u_xlat0.xyz;
				u_xlat16_2.x = u_xlat0.y * u_xlat0.y;
				u_xlat16_2.x = u_xlat0.x * u_xlat0.x + (-u_xlat16_2.x);
				u_xlat16_1 = u_xlat0.yzzx * u_xlat0.xyzz;
				u_xlat16_3.x = dot(unity_SHBr, u_xlat16_1);
				u_xlat16_3.y = dot(unity_SHBg, u_xlat16_1);
				u_xlat16_3.z = dot(unity_SHBb, u_xlat16_1);
				u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_3.xyz;
				u_xlat0.w = 1.0;
				u_xlat16_3.x = dot(unity_SHAr, u_xlat0);
				u_xlat16_3.y = dot(unity_SHAg, u_xlat0);
				u_xlat16_3.z = dot(unity_SHAb, u_xlat0);
				u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
				u_xlat16_2.xyz = max(u_xlat16_2.xyz, float3(0.0, 0.0, 0.0));
				u_xlat0.xyz = log2(u_xlat16_2.xyz);
				u_xlat0.xyz = u_xlat0.xyz * float3(0.416666657, 0.416666657, 0.416666657);
				u_xlat0.xyz = exp2(u_xlat0.xyz);
				u_xlat0.xyz = u_xlat0.xyz * float3(1.05499995, 1.05499995, 1.05499995) + float3(-0.0549999997, -0.0549999997, -0.0549999997);
				u_xlat0.xyz = max(u_xlat0.xyz, float3(0.0, 0.0, 0.0));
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
				u_xlat16_2.xyz = (-_OverlayColor.xyz) + float3(1.0, 1.0, 1.0);
				u_xlat16_1.xyz = (-u_xlat16_1.xyz) * u_xlat16_2.xyz + float3(1.0, 1.0, 1.0);
				u_xlat16_10 = dot(u_xlat0.xyz, float3(0.212599993, 0.715200007, 0.0722000003));
				u_xlatb9 = u_xlat16_10<0.5;
				u_xlat16_2.xyz = _OverlayColor.xyz + _OverlayColor.xyz;
				u_xlat16_2.xyz = u_xlat0.xyz * u_xlat16_2.xyz;
				u_xlat16_1.xyz = (bool(u_xlatb9)) ? u_xlat16_2.xyz : u_xlat16_1.xyz;
				u_xlat0.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat0.x = rsqrt(u_xlat0.x);
				u_xlat0.xyz = u_xlat0.xxx * i.vs_NORMAL0.xyz;
				u_xlat0.x = dot(u_xlat0.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
				u_xlat10_0.xyz = tex2D(_RimTex, u_xlat0.xx).xyz;
				u_xlat0.xyz = u_xlat10_0.xyz * _RimColor.xyz;
				result.xyz = u_xlat0.xyz * float3(_Dimmed, _Dimmed, _Dimmed) + u_xlat16_1.xyz;
				u_xlat10_0.x = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
				result.w = u_xlat10_0.x;
				return result;
			}

			ENDCG
		}
	}
}
