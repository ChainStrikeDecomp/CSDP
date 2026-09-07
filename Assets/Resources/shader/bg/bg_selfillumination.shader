// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable

Shader "UP/01_Bg_selfIllumination"
{
	Properties
	{
		_Intensity ("Intensity", Float) = 1
		_TintColor ("Base Color", Color) = (1,1,1,1)
		_MainTex ("Main Texture", 2D) = "white" {}
		_outRimColor ("Rim Color", Color) = (0,0,0,1)
		_outRimPower ("Rim Power", Float) = 1
		_outRimPowerCurve ("Rim PowerCurve", Float) = 1
		_RimColor ("State Rim Color", Color) = (0,0,0,1)
		_RimPower ("State Rim Power", Float) = 1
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
				float3 in_NORMAL0 : NORMAL0;
			};

			struct v2f
			{
				float2 vs_TEXCOORD0 : TEXCOORD0;
				float3 vs_TEXCOORD1 : TEXCOORD1;
				float3 vs_TEXCOORD2 : TEXCOORD2;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			float4 u_xlat1;
			float4 u_xlat2;
			float u_xlat9;
			float4 _TintColor;
			float _Intensity;
			float3 _RimColor;
			float3 _outRimColor;
			float _RimPower;
			float _outRimPowerCurve;
			float _outRimPower;
			float _Dimmed;
			sampler2D _MainTex;
			float4 u_xlat0;
			float4 u_xlat16_0;
			float3 u_xlat10_0;
			bool u_xlatb0;
			float4 u_xlat16_1;
			float3 u_xlat16_2;
			float u_xlat16_4;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
				u_xlat0 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
				u_xlat0 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0;
				u_xlat0 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0;
				u_xlat1 = u_xlat0 + unity_ObjectToWorld_t[3];
				u_xlat0.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat0.xyz;
				u_xlat0.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
				u_xlat2 = u_xlat1.yyyy * unity_MatrixVP_t[1];
				u_xlat2 = unity_MatrixVP_t[0] * u_xlat1.xxxx + u_xlat2;
				u_xlat2 = unity_MatrixVP_t[2] * u_xlat1.zzzz + u_xlat2;
				o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat1.wwww + u_xlat2;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				u_xlat1.x = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[0].xyz);
				u_xlat1.y = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[1].xyz);
				u_xlat1.z = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[2].xyz);
				u_xlat9 = dot(u_xlat1.xyz, u_xlat1.xyz);
				u_xlat9 = rsqrt(u_xlat9);
				o.vs_TEXCOORD1.xyz = float3(u_xlat9, u_xlat9, u_xlat9) * u_xlat1.xyz;
				u_xlat9 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat9 = rsqrt(u_xlat9);
				o.vs_TEXCOORD2.xyz = float3(u_xlat9, u_xlat9, u_xlat9) * u_xlat0.xyz;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat0.x = dot(i.vs_TEXCOORD2.xyz, i.vs_TEXCOORD2.xyz);
				u_xlat0.x = rsqrt(u_xlat0.x);
				u_xlat0.xyz = u_xlat0.xxx * i.vs_TEXCOORD2.xyz;
				u_xlat0.x = dot(u_xlat0.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
				u_xlat0.x = (-u_xlat0.x) + 1.0;
				u_xlat16_1.x = log2(u_xlat0.x);
				u_xlat16_4 = u_xlat16_1.x * _RimPower;
				u_xlat16_1.x = u_xlat16_1.x * _outRimPower;
				u_xlat16_1.x = exp2(u_xlat16_1.x);
				u_xlat16_1.xzw = u_xlat16_1.xxx * _outRimColor.xyz;
				u_xlat16_4 = exp2(u_xlat16_4);
				u_xlat16_2.xyz = u_xlat16_1.xzw * float3(_outRimPowerCurve, _outRimPowerCurve, _outRimPowerCurve);
				u_xlat16_2.xyz = float3(_RimColor.x, _RimColor.y, _RimColor.z) * float3(u_xlat16_4, u_xlat16_4, u_xlat16_4) + u_xlat16_2.xyz;
				u_xlat10_0.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat0.xyz = u_xlat10_0.xyz * _TintColor.xyz;
				u_xlat16_2.xyz = u_xlat0.xyz * float3(_Intensity, _Intensity, _Intensity) + u_xlat16_2.xyz;
				u_xlat0.xyz = u_xlat0.xyz * float3(_Intensity, _Intensity, _Intensity);
				u_xlat16_1.xyz = u_xlat16_1.xzw * float3(_outRimPowerCurve, _outRimPowerCurve, _outRimPowerCurve) + u_xlat0.xyz;
				bool4 u_xlatb0 = float4(_RimColor.x, _RimColor.y, _RimColor.z, _RimColor.x) == float4(0.0, 0.0, 0.0, 0.0);
				u_xlatb0.x = u_xlatb0.y && u_xlatb0.x;
				u_xlatb0.x = u_xlatb0.z && u_xlatb0.x;
				u_xlat16_0.xyz = (u_xlatb0.x) ? u_xlat16_1.xyz : u_xlat16_2.xyz;
				u_xlat16_0.w = 1.0;
				result = u_xlat16_0 * float4(_Dimmed, _Dimmed, _Dimmed, _Dimmed);
				return result;
			}

			ENDCG
		}
	}
}
