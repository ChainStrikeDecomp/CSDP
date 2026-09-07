Shader "UP/01_Bg_MaskUVReflection"
{
	Properties
	{
		_TintColor ("Base Color", Color) = (1,1,1,1)
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha (R)", 2D) = "white" {}
		_EditColor ("Edit Color", Color) = (1,1,1,1)
		_secTex ("Color Texture", 2D) = "white" {}
		_XScrollSpeed ("X Scroll Speed", Float) = 1
		_YScrollSpeed ("Y Scroll Speed", Float) = 1
		_Reflection ("Reflection", 2D) = "bump" {}
		_ReflectionIntensity ("Refraction Intensity", Range(0, 1)) = 0.1
		_DispScrollSpeedX ("Map Scroll Speed X", Float) = 0
		_DispScrollSpeedY ("Map Scroll Speed Y", Float) = 0
		_Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
	}
	SubShader
	{
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
		Pass
		{
			Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry" "RenderType" = "Opaque" }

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
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float2 vs_TEXCOORD2 : TEXCOORD2;
				float4 vs_POSITION : SV_POSITION;
			};

			float _XScrollSpeed;
			float _YScrollSpeed;
			float _DispScrollSpeedX;
			float _DispScrollSpeedY;
			float4 _secTex_ST;
			float4 _Reflection_ST;
			float4 u_xlat1;
			float3 u_xlat2;
			bool u_xlatb2;
			float u_xlat3;
			float u_xlatb3;
			float _Dimmed;
			float _ReflectionIntensity;
			float4 _EditColor;
			sampler2D _Reflection;
			sampler2D _AlphaTex;
			sampler2D _secTex;
			sampler2D _MainTex;
			float4 u_xlat0;
			float3 u_xlat10_0;
			float u_xlat16_1;
			float3 u_xlat10_2;
			float2 u_xlat6;
			float u_xlat10_9;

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
				u_xlat0.xy = i.in_TEXCOORD0.xy * _secTex_ST.xy + _secTex_ST.zw;
				u_xlat1.xyz = _Time.yyy * float3(_XScrollSpeed, _YScrollSpeed, _DispScrollSpeedX);
				bool3 u_xlatb2 = u_xlat1.xyz >=  -u_xlat1.xyz;
				u_xlat2.x = (u_xlatb2.x) ? float(1.0) : float(-1.0);
				u_xlat2.y = (u_xlatb2.y) ? float(1.0) : float(-1.0);
				u_xlat2.z = (u_xlatb2.z) ? float(1.0) : float(-1.0);
				u_xlat1.xyz = u_xlat1.xyz * u_xlat2.xyz;
				u_xlat1.xyz = frac(u_xlat1.xyz);
				o.vs_TEXCOORD1.xy = u_xlat2.xy * u_xlat1.xy + u_xlat0.xy;
				u_xlat6.x = u_xlat1.z * u_xlat2.z;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				u_xlat0.x = _Time.y * _DispScrollSpeedY;
				u_xlatb3 = u_xlat0.x>=(-u_xlat0.x);
				u_xlat3 = (u_xlatb3) ? 1.0 : -1.0;
				u_xlat0.x = u_xlat3 * u_xlat0.x;
				u_xlat0.x = frac(u_xlat0.x);
				u_xlat6.y = u_xlat0.x * u_xlat3;
				u_xlat0.xy = i.in_TEXCOORD0.xy * _Reflection_ST.xy + _Reflection_ST.zw;
				o.vs_TEXCOORD2.xy = u_xlat6.xy + u_xlat0.xy;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xy = tex2D(_Reflection, i.vs_TEXCOORD2.xy).xy;
				u_xlat16_1 = _ReflectionIntensity * 0.200000003;
				u_xlat0.xy = u_xlat10_0.xy * float2(u_xlat16_1, u_xlat16_1) + i.vs_TEXCOORD0.xy;
				u_xlat6.xy = u_xlat0.xy + i.vs_TEXCOORD1.xy;
				u_xlat10_2.xyz = tex2D(_MainTex, u_xlat0.xy).xyz;
				u_xlat10_0.xyz = tex2D(_secTex, u_xlat6.xy).xyz;
				u_xlat0.xyz = u_xlat10_0.xyz * _EditColor.xyz;
				u_xlat10_9 = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
				u_xlat0.xyz = float3(u_xlat10_9, u_xlat10_9, u_xlat10_9) * u_xlat0.xyz + u_xlat10_2.xyz;
				result.xyz = u_xlat0.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				result.w = 1.0;
				return result;
			}

			ENDCG
		}
	}
}
