// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable

Shader "UP/02_Char_cutoutTransparent"
{
	Properties
	{
		_TintColor ("Base Color", Color) = (0.2,0.2,0.2,1)
		_ProbePower ("LightProbe Power", Range(0, 2)) = 1
		_ShadowPower ("Shadow Power", Range(0, 1)) = 1
		_ShadowInput ("Don't Touch", Range(0, 1)) = 1
		_ShadowlengthX ("Shadow length(Left/Right)", Range(-1, 1)) = 0
		_ShadowlengthY ("Shadow length(Up/Down)", Range(-1, 1)) = 0
		_LambertValue ("Lambert", Range(0, 1)) = 0
		_WrappedValue ("Wrapped", Range(0, 1)) = 1
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_AlphaTex ("Alpha(R), Gloss(G)", 2D) = "white" {}
		_TransValue ("Transparent value", Range(0, 1)) = 0.4
		_Cutoff ("Cutoff", Range(0, 1)) = 0.7
		_SpecularColor ("SpecColor", Color) = (1,1,1,1)
		_Shininess ("Shininess", Float) = 10
		_ShininessCurve ("ShininessCurve", Float) = 1
		_OutRimColor ("Rim Color", Color) = (0,0,0,1)
		_OutRimPower ("Rim Power", Float) = 1
		_OutRimPowerCurve ("Rim PowerCurve", Float) = 1
		_DissolveMap ("Dissolve Texture", 2D) = "white" {}
		_DissolveVal ("Dissolve Value", Range(0, 1)) = 1
		_LineWidth ("Line Width", Range(0, 1)) = 0.05
		_LineColor ("Line Color", Color) = (1,1,1,1)
	}
	SubShader
	{
		LOD 1000
		Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Transparent" }
		Pass
		{
			LOD 1000
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Transparent" }
			ColorMask 0

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			#include "UnityCG.cginc"

			struct appdata
			{
				float3 in_POSITION0 : POSITION;
				float4 in_COLOR0 : COLOR0;
			};

			struct v2f
			{
				float4 vs_COLOR0 : COLOR0;
				float4 vs_POSITION : SV_POSITION;
			};

			float4 u_xlat0;
			float4 u_xlat1;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
				o.vs_COLOR0 = i.in_COLOR0;
				o.vs_COLOR0 = clamp(o.vs_COLOR0, 0.0, 1.0);
				u_xlat0 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
				u_xlat0 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0;
				u_xlat0 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0;
				u_xlat0 = u_xlat0 + unity_ObjectToWorld_t[3];
				u_xlat1 = u_xlat0.yyyy * unity_MatrixVP_t[1];
				u_xlat1 = unity_MatrixVP_t[0] * u_xlat0.xxxx + u_xlat1;
				u_xlat1 = unity_MatrixVP_t[2] * u_xlat0.zzzz + u_xlat1;
				o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat0.wwww + u_xlat1;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				result = i.vs_COLOR0;
				return result;
			}

			ENDCG
		}
		Pass
		{
			LOD 1000
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Transparent" }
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
				float4 vs_TEXCOORD0 : TEXCOORD0;
				float3 vs_TEXCOORD1 : TEXCOORD1;
				float2 vs_TEXCOORD2 : TEXCOORD2;
				float3 vs_TEXCOORD3 : TEXCOORD3;
				float3 vs_TEXCOORD4 : TEXCOORD4;
				float3 vs_TEXCOORD5 : TEXCOORD5;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			float4 _MainTex_ST;
			float _ShadowlengthX;
			float _ShadowlengthY;
			float _ProbePower;
			float4 u_xlat1;
			float4 u_xlat16_2;
			float3 u_xlat16_4;
			float u_xlat15;
			float _TransValue;
			float3 _SpecularColor;
			float3 _TintColor;
			float3 _OutRimColor;
			float _Cutoff;
			float _Shininess;
			float _ShininessCurve;
			float _OutRimPowerCurve;
			float _LambertValue;
			float _WrappedValue;
			sampler2D _MainTex;
			sampler2D _AlphaTex;
			float4 u_xlat0;
			float2 u_xlat10_0;
			float u_xlatb0;
			float3 u_xlat16_1;
			float4 u_xlat2;
			float3 u_xlat10_2;
			float3 u_xlat16_3;
			float3 u_xlat16_5;
			float u_xlat6;
			float u_xlat12;
			float u_xlat16_13;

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
				u_xlat0 = unity_ObjectToWorld_t[3] * i.in_POSITION0.wwww + u_xlat0;
				u_xlat2 = u_xlat1.yyyy * unity_MatrixVP_t[1];
				u_xlat2 = unity_MatrixVP_t[0] * u_xlat1.xxxx + u_xlat2;
				u_xlat2 = unity_MatrixVP_t[2] * u_xlat1.zzzz + u_xlat2;
				o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat1.wwww + u_xlat2;
				o.vs_TEXCOORD0 = u_xlat0;
				u_xlat0.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
				u_xlat1.x = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[0].xyz);
				u_xlat1.y = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[1].xyz);
				u_xlat1.z = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[2].xyz);
				u_xlat15 = dot(u_xlat1.xyz, u_xlat1.xyz);
				u_xlat15 = rsqrt(u_xlat15);
				o.vs_TEXCOORD1.xyz = float3(u_xlat15, u_xlat15, u_xlat15) * u_xlat1.xyz;
				o.vs_TEXCOORD2.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				u_xlat1.xyz = i.in_NORMAL0.yyy * unity_ObjectToWorld_t[1].xyz;
				u_xlat1.xyz = unity_ObjectToWorld_t[0].xyz * i.in_NORMAL0.xxx + u_xlat1.xyz;
				u_xlat1.xyz = unity_ObjectToWorld_t[2].xyz * i.in_NORMAL0.zzz + u_xlat1.xyz;
				u_xlat16_3.x = u_xlat1.y * u_xlat1.y;
				u_xlat16_3.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_3.x);
				u_xlat16_2 = u_xlat1.yzzx * u_xlat1.xyzz;
				u_xlat16_4.x = dot(unity_SHBr, u_xlat16_2);
				u_xlat16_4.y = dot(unity_SHBg, u_xlat16_2);
				u_xlat16_4.z = dot(unity_SHBb, u_xlat16_2);
				u_xlat16_3.xyz = unity_SHC.xyz * u_xlat16_3.xxx + u_xlat16_4.xyz;
				u_xlat1.w = 1.0;
				u_xlat16_4.x = dot(unity_SHAr, u_xlat1);
				u_xlat16_4.y = dot(unity_SHAg, u_xlat1);
				u_xlat16_4.z = dot(unity_SHAb, u_xlat1);
				u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
				u_xlat16_3.xyz = max(u_xlat16_3.xyz, float3(0.0, 0.0, 0.0));
				u_xlat1.xyz = log2(u_xlat16_3.xyz);
				u_xlat1.xyz = u_xlat1.xyz * float3(0.416666657, 0.416666657, 0.416666657);
				u_xlat1.xyz = exp2(u_xlat1.xyz);
				u_xlat1.xyz = u_xlat1.xyz * float3(1.05499995, 1.05499995, 1.05499995) + float3(-0.0549999997, -0.0549999997, -0.0549999997);
				u_xlat1.xyz = max(u_xlat1.xyz, float3(0.0, 0.0, 0.0));
				u_xlat1.xyz = u_xlat1.xyz * float3(_ProbePower, _ProbePower, _ProbePower);
				o.vs_TEXCOORD3.xyz = u_xlat1.xyz;
				u_xlat15 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat15 = rsqrt(u_xlat15);
				u_xlat1.xyz = float3(u_xlat15, u_xlat15, u_xlat15) * u_xlat0.xyz;
				o.vs_TEXCOORD4.xyz = u_xlat1.xyz;
				u_xlat1.x = u_xlat0.x * u_xlat15 + (-_ShadowlengthX);
				u_xlat1.y = u_xlat0.y * u_xlat15 + 1.0;
				u_xlat1.z = u_xlat0.z * u_xlat15 + _ShadowlengthY;
				u_xlat0.x = dot(u_xlat1.xyz, u_xlat1.xyz);
				u_xlat0.x = rsqrt(u_xlat0.x);
				o.vs_TEXCOORD5.xyz = u_xlat0.xxx * u_xlat1.xyz;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xy = tex2D(_AlphaTex, i.vs_TEXCOORD2.xy).xy;
				u_xlat16_1.x = u_xlat10_0.x + (-_Cutoff);
				u_xlat16_5.xyz = u_xlat10_0.yyy * float3(_SpecularColor.x, _SpecularColor.y, _SpecularColor.z);
				u_xlatb0 = u_xlat16_1.x<0.0;
				if(((int(u_xlatb0) * -1))!=0){discard;}
				u_xlat0.x = dot(i.vs_TEXCOORD1.xyz, i.vs_TEXCOORD5.xyz);
				u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
				u_xlat0.xyz = u_xlat0.xxx * u_xlat16_5.xyz;
				u_xlat12 = dot((-i.vs_TEXCOORD5.xyz), i.vs_TEXCOORD1.xyz);
				u_xlat12 = u_xlat12 + u_xlat12;
				u_xlat2.xyz = i.vs_TEXCOORD1.xyz * (-float3(u_xlat12, u_xlat12, u_xlat12)) + (-i.vs_TEXCOORD5.xyz);
				u_xlat12 = dot(u_xlat2.xyz, i.vs_TEXCOORD4.xyz);
				u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
				u_xlat12 = log2(u_xlat12);
				u_xlat12 = u_xlat12 * _Shininess;
				u_xlat12 = exp2(u_xlat12);
				u_xlat0.xyz = float3(u_xlat12, u_xlat12, u_xlat12) * u_xlat0.xyz;
				u_xlat12 = dot(i.vs_TEXCOORD1.xyz, i.vs_TEXCOORD4.xyz);
				u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
				u_xlat2.x = u_xlat12 * 0.5 + 0.5;
				u_xlat2.x = log2(u_xlat2.x);
				u_xlat2.x = u_xlat2.x * _LambertValue;
				u_xlat2.x = exp2(u_xlat2.x);
				u_xlat6 = u_xlat12 + _WrappedValue;
				u_xlat6 = clamp(u_xlat6, 0.0, 1.0);
				u_xlat12 = (-u_xlat12) + 1.0;
				u_xlat16_1.x = u_xlat12 * u_xlat12;
				u_xlat16_1.xyz = u_xlat16_1.xxx * _OutRimColor.xyz;
				u_xlat16_13 = u_xlat6 * u_xlat2.x;
				u_xlat10_2.xyz = tex2D(_MainTex, i.vs_TEXCOORD2.xy).xyz;
				u_xlat16_3.xyz = float3(u_xlat16_13, u_xlat16_13, u_xlat16_13) * u_xlat10_2.xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz * float3(_OutRimPowerCurve, _OutRimPowerCurve, _OutRimPowerCurve) + u_xlat16_3.xyz;
				u_xlat16_1.xyz = u_xlat0.xyz * float3(_ShininessCurve, _ShininessCurve, _ShininessCurve) + u_xlat16_1.xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz * i.vs_TEXCOORD3.xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz * _TintColor.xyz;
				result.xyz = u_xlat16_1.xyz * float3(5.0, 5.0, 5.0);
				result.w = _TransValue;
				return result;
			}

			ENDCG
		}
		Pass
		{
			LOD 1000
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
			Stencil {
				Comp Equal
				Pass IncrWrap
				Fail Keep
				ZFail Keep
			}

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 in_POSITION0 : POSITION;
			};

			struct v2f
			{
				float4 vs_POSITION : SV_POSITION;
			};

			float _ShadowlengthX;
			float _ShadowlengthY;
			float4 u_xlat0;
			float3 u_xlat16_0;
			float3 u_xlat1;
			float u_xlat3;
			float u_xlat16_6;
			float _ShadowPower;
			float _ShadowInput;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
				u_xlat16_0.xz = float2(_ShadowlengthX, _ShadowlengthY) * float2(-1.0, 1.0);
				u_xlat16_0.y = 1.0;
				u_xlat16_6 = dot(u_xlat16_0.xyyz, u_xlat16_0.xyyz);
				u_xlat16_6 = rsqrt(u_xlat16_6);
				u_xlat16_0.xyz = float3(u_xlat16_6, u_xlat16_6, u_xlat16_6) * u_xlat16_0.xyz;
				u_xlat1.xyz = i.in_POSITION0.yyy * unity_ObjectToWorld_t[1].xyz;
				u_xlat1.xyz = unity_ObjectToWorld_t[0].xyz * i.in_POSITION0.xxx + u_xlat1.xyz;
				u_xlat1.xyz = unity_ObjectToWorld_t[2].xyz * i.in_POSITION0.zzz + u_xlat1.xyz;
				u_xlat1.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat1.xyz;
				u_xlat3 = u_xlat1.y + -0.0299999993;
				u_xlat3 = u_xlat3 / u_xlat16_0.y;
				u_xlat1.xy = (-u_xlat16_0.xz) * float2(u_xlat3, u_xlat3) + u_xlat1.xz;
				u_xlat0 = unity_MatrixVP_t[1] * float4(0.0299999993, 0.0299999993, 0.0299999993, 0.0299999993);
				u_xlat0 = unity_MatrixVP_t[0] * u_xlat1.xxxx + u_xlat0;
				u_xlat0 = unity_MatrixVP_t[2] * u_xlat1.yyyy + u_xlat0;
				o.vs_POSITION = u_xlat0 + unity_MatrixVP_t[3];
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				result.w = _ShadowInput * _ShadowPower;
				result.xyz = float3(0.0, 0.0, 0.0);
				return result;
			}

			ENDCG
		}
	}
}
