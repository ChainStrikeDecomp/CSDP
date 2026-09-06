// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable

Shader "UP/02_Char_baseDissolve_float"
{
	Properties
	{
		[Header(Ambient)] _MainTex ("Ambient Texture (RGB Channel)", 2D) = "white" {}
		_ColorStrength ("Ambient Intensity", Float) = 1
		_TintColor ("Ambient Color", Color) = (1,1,1,1)
		[Header(Specular)] _SpecTex ("Spec,Gloss,Aniso Texture (RGB Channel)", 2D) = "white" {}
		_Fresnel ("Fresnel Value", Float) = 1
		_SpecularColor ("Specular Color", Color) = (1,1,1,1)
		_AnisoDirection ("Aniso Texture", 2D) = "black" {}
		_AnisoOffset ("Anisotropic Offset", Range(-1, 1)) = 0
		_AnisoTick ("Anisotropic Thickness", Range(0.008, 0.03)) = 0.008
		_HairSpecularColor ("Anisotropic Color", Color) = (1,1,1,1)
		[Header(Emission to Spec Texture)] _EmiValR ("R Emission Intensity", Float) = 1
		[HDR] _EmiColorR ("   Emission Color", Color) = (0,0,0,1)
		_EmiValG ("G Emission Intensity", Float) = 1
		[HDR] _EmiColorG ("   Emission Color", Color) = (0,0,0,1)
		_EmiValB ("B Emission Intensity", Float) = 1
		[HDR] _EmiColorB ("   Emission Color", Color) = (0,0,0,1)
		[Header(BRDF)] _ThidTex ("Body Texture (Gray)", 2D) = "white" {}
		_BRDFTex ("BRDF (Gray)", 2D) = "white" {}
		_BRDFColor ("BRDF Color", Color) = (1,1,1,1)
		[Header(Rim)] _RimTex ("Rim Texture (Gray)", 2D) = "black" {}
		_OutRimColor ("Rim Color", Color) = (0.5,0.5,0.5,1)
		_RimColor ("State Color", Color) = (0,0,0,1)
		_DamageRimColor ("Damage Color", Color) = (0,0,0,1)
		_BgRimTex ("BG Rim Texture (Gray)", 2D) = "white" {}
		_BgRimheight ("BG Rim height", Range(-1, 1)) = 0
		[Header(Shadow)] _ShadowPower ("Shadow Power", Range(0, 1)) = 1
		_ShadowInput ("Don't Touch", Range(0, 1)) = 0.4
		_ShadowlengthX ("Shadow length(Left/Right)", Range(-1, 1)) = 0
		_ShadowlengthY ("Shadow length(Up/Down)", Range(-1, 1)) = 0
		_Shadowheight ("Shadow height", Float) = 0
		[Header(Dissolve)] _DissolveMap ("Dissolve Texture", 2D) = "white" {}
		_DissolveVal ("Dissolve Value", Range(0, 1)) = 0
		_LineWidth ("Line Width", Range(0, 1)) = 0.05
		_LineColor ("Line Color", Color) = (1,1,1,1)
		[Header(Dont Touch)] _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
	}
	SubShader
	{
		LOD 1000
		Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
		Pass
		{
			LOD 1000
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }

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
				float vs_TEXCOORD3 : TEXCOORD3;
				float3 vs_TEXCOORD1 : TEXCOORD1;
				float3 vs_TEXCOORD2 : TEXCOORD2;
				float3 vs_TEXCOORD4 : TEXCOORD4;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			float4 _TintColor;
			float _ColorStrength;
			float4 _SpecularColor;
			float4 _HairSpecularColor;
			float _Fresnel;
			float _AnisoOffset;
			float _AnisoTick;
			float4 _EmiColorR;
			float4 _EmiColorG;
			float4 _EmiColorB;
			float _EmiValR;
			float _EmiValG;
			float _EmiValB;
			float4 _BRDFColor;
			float4 _OutRimColor;
			float _BgRimheight;
			float4 _LineColor;
			float _DissolveVal;
			float _LineWidth;
			float _Dimmed;
			sampler2D _MainTex;
			sampler2D _SpecTex;
			sampler2D _ThidTex;
			sampler2D _DissolveMap;
			sampler2D _AnisoDirection;
			sampler2D _BRDFTex;
			sampler2D _BgRimTex;
			sampler2D _RimTex;
			float4 u_xlat0;
			float u_xlat10_0;
			int u_xlati0;
			float4 u_xlat1;
			float u_xlat10_1;
			float4 u_xlat2;
			float3 u_xlat10_2;
			float3 u_xlat3;
			float3 u_xlat4;
			float3 u_xlat10_4;
			float u_xlat5;
			float u_xlat6;
			float3 u_xlat6_3;
			float3 u_xlat10_6;
			float3 u_xlat8;
			float3 u_xlat10_8;
			float u_xlat10;
			float u_xlatb10;
			float u_xlat16;
			float u_xlat10_16;
			float u_xlat17;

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
				o.vs_TEXCOORD4.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat0.xyz;
				u_xlat0 = u_xlat1.yyyy * unity_MatrixVP_t[1];
				u_xlat0 = unity_MatrixVP_t[0] * u_xlat1.xxxx + u_xlat0;
				u_xlat0 = unity_MatrixVP_t[2] * u_xlat1.zzzz + u_xlat0;
				o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat1.wwww + u_xlat0;
				o.vs_NORMAL0.xyz = i.in_NORMAL0.xyz;
				u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
				u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
				u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
				u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
				u_xlat6 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat6 = rsqrt(u_xlat6);
				u_xlat1.xyz = u_xlat0.xyz * float3(u_xlat6, u_xlat6, u_xlat6) + unity_WorldToObject_t[1].xyz;
				u_xlat0.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0.xyz;
				u_xlat6 = dot(u_xlat1.xyz, u_xlat1.xyz);
				u_xlat6 = rsqrt(u_xlat6);
				u_xlat1.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat1.xyz;
				u_xlat6 = dot(u_xlat0.xyz, u_xlat1.xyz);
				o.vs_TEXCOORD2.xyz = u_xlat1.xyz;
				o.vs_TEXCOORD1.xyz = u_xlat0.xyz;
				u_xlat0.x = (-u_xlat6) + 1.0;
				u_xlat2 = u_xlat0.x * u_xlat0.x;
				u_xlat2 = u_xlat2 * u_xlat2;
				o.vs_TEXCOORD3 = u_xlat2 * u_xlat0.x;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;

				u_xlat10_0 = tex2D(_DissolveMap, i.vs_TEXCOORD0.xy).x;
				u_xlat5 = u_xlat10_0 + (-_DissolveVal);
				u_xlatb10 = u_xlat5<0.0;
				u_xlat5 = u_xlat5 + 1.0;
				u_xlat5 = trunc(u_xlat5);
				if(((int(u_xlatb10) * -1))!=0){discard;}
				u_xlat10 = _LineWidth * _DissolveVal + _DissolveVal;
				u_xlat0.x = (-u_xlat10) + u_xlat10_0;
				u_xlat0.x = u_xlat0.x + 1.0;
				u_xlati0 = int(u_xlat0.x);
				u_xlati0 = (-u_xlati0) + 1;
				u_xlat0.x = float(u_xlati0);
				u_xlat0.xzw = u_xlat0.xxx * _LineColor.xyz;
				u_xlat1.x = i.vs_TEXCOORD4.x;
				u_xlat1.y = i.vs_TEXCOORD4.y + _BgRimheight;
				u_xlat10_1 = tex2D(_BgRimTex, u_xlat1.xy).x;
				u_xlat10_6.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat2.xyz = _TintColor.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
				u_xlat6_3.xyz = u_xlat10_6.xyz * u_xlat2.xyz;
				u_xlat2.xyz = (-_BRDFColor.xyz) + float3(1.0, 1.0, 1.0);
				u_xlat17 = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat17 = rsqrt(u_xlat17);
				u_xlat3.xyz = float3(u_xlat17, u_xlat17, u_xlat17) * i.vs_NORMAL0.xyz;
				u_xlat3.x = dot(u_xlat3.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
				u_xlat8.x = u_xlat3.x * 0.5 + 0.49000001;
				u_xlat10_8.xyz = tex2D(_BRDFTex, u_xlat8.xx).xyz;
				u_xlat2.xyz = u_xlat10_8.xyz * u_xlat2.xyz + _BRDFColor.xyz;
				u_xlat2.xyz = u_xlat2.xyz + float3(-1.0, -1.0, -1.0);
				u_xlat10_8.x = tex2D(_ThidTex, i.vs_TEXCOORD0.xy).x;
				u_xlat2.xyz = u_xlat10_8.xxx * u_xlat2.xyz + float3(1.0, 1.0, 1.0);
				u_xlat6_3.xyz = u_xlat6_3.xyz * u_xlat2.xyz;
				u_xlat1.xyz = float3(u_xlat10_1, u_xlat10_1, u_xlat10_1) * u_xlat6_3.xyz;
				u_xlat1.xyz = clamp(u_xlat1.xyz, 0.0, 1.0);
				u_xlat10_16 = tex2D(_AnisoDirection, i.vs_TEXCOORD0.xy).x;
				u_xlat2.xyz = i.vs_NORMAL0.xyz * float3(u_xlat17, u_xlat17, u_xlat17) + float3(u_xlat10_16, u_xlat10_16, u_xlat10_16);
				u_xlat16 = dot(u_xlat2.xyz, i.vs_TEXCOORD2.xyz);
				u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
				u_xlat16 = u_xlat16 + _AnisoOffset;
				u_xlat16 = u_xlat16 * _AnisoTick;
				u_xlat16 = u_xlat16 * 180.0;
				u_xlat16 = sin(u_xlat16);
				u_xlat16 = max(u_xlat16, 0.0);
				u_xlat16 = log2(u_xlat16);
				u_xlat10_2.xyz = tex2D(_SpecTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat17 = u_xlat10_2.y * 128.0;
				u_xlat16 = u_xlat16 * u_xlat17;
				u_xlat16 = exp2(u_xlat16);
				u_xlat16 = u_xlat10_2.z * u_xlat16;
				u_xlat16 = u_xlat16 * _Fresnel;
				u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
				u_xlat8.xyz = float3(u_xlat16, u_xlat16, u_xlat16) * _HairSpecularColor.xyz;
				u_xlat16 = log2(u_xlat3.x);
				u_xlat10_4.xyz = tex2D(_RimTex, u_xlat3.xx).xyz;
				u_xlat16 = u_xlat16 * u_xlat17;
				u_xlat16 = exp2(u_xlat16);
				u_xlat16 = u_xlat10_2.x * u_xlat16;
				u_xlat16 = u_xlat16 * _Fresnel;
				u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
				u_xlat3.xyz = float3(u_xlat16, u_xlat16, u_xlat16) * _SpecularColor.xyz + u_xlat8.xyz;
				u_xlat1.xyz = u_xlat1.xyz + u_xlat3.xyz;
				u_xlat1.xyz = u_xlat10_4.xyz * _OutRimColor.xyz + u_xlat1.xyz;
				u_xlat3.xyz = u_xlat10_2.yyy * _EmiColorG.xyz;
				u_xlat3.xyz = u_xlat3.xyz * float3(_EmiValG, _EmiValG, _EmiValG);
				u_xlat2.xyw = u_xlat10_2.xxx * _EmiColorR.xyz;
				u_xlat4.xyz = u_xlat10_2.zzz * _EmiColorB.xyz;
				u_xlat2.xyz = u_xlat2.xyw * float3(_EmiValR, _EmiValR, _EmiValR) + u_xlat3.xyz;
				u_xlat2.xyz = u_xlat4.xyz * float3(_EmiValB, _EmiValB, _EmiValB) + u_xlat2.xyz;
				u_xlat1.xyz = u_xlat1.xyz + u_xlat2.xyz;
				u_xlat0.xyz = u_xlat0.xzw * float3(u_xlat5, u_xlat5, u_xlat5) + u_xlat1.xyz;
				u_xlat0.w = 1.0;
				result = u_xlat0 * float4(_Dimmed, _Dimmed, _Dimmed, _Dimmed);
				return result;
			}

			ENDCG
		}
		Pass
		{
			LOD 1000
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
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

			float _Shadowheight;
			float _ShadowlengthX;
			float _ShadowlengthY;
			float4 u_xlat1;
			float3 u_xlat2;
			float _ShadowPower;
			float _ShadowInput;
			float _DissolveVal;
			float4 u_xlat0;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
				u_xlat0.z = 1.0;
				u_xlat0.w = _ShadowlengthY;
				u_xlat0.xy = (-float2(_Shadowheight, _ShadowlengthX));
				u_xlat1.x = dot(u_xlat0.yzzw, u_xlat0.yzzw);
				u_xlat1.x = rsqrt(u_xlat1.x);
				u_xlat2.xyz = u_xlat0.yzw * u_xlat1.xxx;
				u_xlat1.xyz = i.in_POSITION0.yyy * unity_ObjectToWorld_t[1].xyz;
				u_xlat1.xyz = unity_ObjectToWorld_t[0].xyz * i.in_POSITION0.xxx + u_xlat1.xyz;
				u_xlat1.xyz = unity_ObjectToWorld_t[2].xyz * i.in_POSITION0.zzz + u_xlat1.xyz;
				u_xlat1.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat1.xyz;
				u_xlat0.x = u_xlat0.x + u_xlat1.y;
				u_xlat0.x = u_xlat0.x / u_xlat2.y;
				u_xlat0.xy = (-u_xlat2.xz) * u_xlat0.xx + u_xlat1.xz;
				u_xlat1 = unity_MatrixVP_t[1] * float4(_Shadowheight, _Shadowheight, _Shadowheight, _Shadowheight);
				u_xlat1 = unity_MatrixVP_t[0] * u_xlat0.xxxx + u_xlat1;
				u_xlat0 = unity_MatrixVP_t[2] * u_xlat0.yyyy + u_xlat1;
				o.vs_POSITION = u_xlat0 + unity_MatrixVP_t[3];
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat0 = _ShadowPower + (-_DissolveVal);
				result.w = u_xlat0 * _ShadowInput;
				result.xyz = float3(0.0, 0.0, 0.0);
				return result;
			}

			ENDCG
		}
	}
	SubShader
	{
		LOD 990
		Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
		Pass
		{
			LOD 990
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }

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
			float u_xlat6;
			float4 _TintColor;
			float _ColorStrength;
			float4 _BRDFColor;
			float4 _OutRimColor;
			float _BgRimheight;
			float4 _LineColor;
			float _DissolveVal;
			float _LineWidth;
			float _Dimmed;
			sampler2D _MainTex;
			sampler2D _ThidTex;
			sampler2D _DissolveMap;
			sampler2D _BRDFTex;
			sampler2D _BgRimTex;
			sampler2D _RimTex;
			float4 u_xlat0;
			float u_xlat10_0;
			int u_xlati0;
			float4 u_xlat1;
			float3 u_xlat2;
			float3 u_xlat10_2;
			float3 u_xlat3;
			float3 u_xlat10_3;
			float u_xlat4;
			float3 u_xlat10_5;
			float u_xlat8;
			float u_xlatb8;
			float u_xlat12;
			float u_xlat10_12;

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
				o.vs_TEXCOORD2.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat0.xyz;
				u_xlat0 = u_xlat1.yyyy * unity_MatrixVP_t[1];
				u_xlat0 = unity_MatrixVP_t[0] * u_xlat1.xxxx + u_xlat0;
				u_xlat0 = unity_MatrixVP_t[2] * u_xlat1.zzzz + u_xlat0;
				o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat1.wwww + u_xlat0;
				o.vs_NORMAL0.xyz = i.in_NORMAL0.xyz;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
				u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
				u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
				u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
				u_xlat6 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat6 = rsqrt(u_xlat6);
				o.vs_TEXCOORD1.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0.xyz;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;

				u_xlat10_0 = tex2D(_DissolveMap, i.vs_TEXCOORD0.xy).x;
				u_xlat4 = u_xlat10_0 + (-_DissolveVal);
				u_xlatb8 = u_xlat4<0.0;
				u_xlat4 = u_xlat4 + 1.0;
				u_xlat4 = trunc(u_xlat4);
				if(((int(u_xlatb8) * -1))!=0){discard;}
				u_xlat8 = _LineWidth * _DissolveVal + _DissolveVal;
				u_xlat0.x = (-u_xlat8) + u_xlat10_0;
				u_xlat0.x = u_xlat0.x + 1.0;
				u_xlati0 = int(u_xlat0.x);
				u_xlati0 = (-u_xlati0) + 1;
				u_xlat0.x = float(u_xlati0);
				u_xlat0.xzw = u_xlat0.xxx * _LineColor.xyz;
				u_xlat0.xyz = float3(u_xlat4, u_xlat4, u_xlat4) * u_xlat0.xzw;
				u_xlat12 = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat12 = rsqrt(u_xlat12);
				u_xlat1.xyz = float3(u_xlat12, u_xlat12, u_xlat12) * i.vs_NORMAL0.xyz;
				u_xlat12 = dot(u_xlat1.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
				u_xlat1.x = u_xlat12 * 0.5 + 0.49000001;
				u_xlat10_5.xyz = tex2D(_RimTex, float2(u_xlat12, u_xlat12)).xyz;
				u_xlat10_2.xyz = tex2D(_BRDFTex, u_xlat1.xx).xyz;
				u_xlat3.xyz = (-_BRDFColor.xyz) + float3(1.0, 1.0, 1.0);
				u_xlat2.xyz = u_xlat10_2.xyz * u_xlat3.xyz + _BRDFColor.xyz;
				u_xlat2.xyz = u_xlat2.xyz + float3(-1.0, -1.0, -1.0);
				u_xlat10_12 = tex2D(_ThidTex, i.vs_TEXCOORD0.xy).x;
				u_xlat2.xyz = float3(u_xlat10_12, u_xlat10_12, u_xlat10_12) * u_xlat2.xyz + float3(1.0, 1.0, 1.0);
				u_xlat10_3.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat2.xyz = u_xlat2.xyz * u_xlat10_3.xyz;
				u_xlat3.x = i.vs_TEXCOORD2.x;
				u_xlat3.y = i.vs_TEXCOORD2.y + _BgRimheight;
				u_xlat10_12 = tex2D(_BgRimTex, u_xlat3.xy).x;
				u_xlat2.xyz = float3(u_xlat10_12, u_xlat10_12, u_xlat10_12) * u_xlat2.xyz;
				u_xlat2.xyz = clamp(u_xlat2.xyz, 0.0, 1.0);
				u_xlat1.xyz = u_xlat10_5.xyz * _OutRimColor.xyz + u_xlat2.xyz;
				u_xlat2.xyz = _TintColor.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
				u_xlat0.xyz = u_xlat1.xyz * u_xlat2.xyz + u_xlat0.xyz;
				u_xlat0.w = 1.0;
				result = u_xlat0 * float4(_Dimmed, _Dimmed, _Dimmed, _Dimmed);
				return result;
			}

			ENDCG
		}
	}
	SubShader
	{
		LOD 900
		Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
		Pass
		{
			LOD 900
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }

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
				float vs_TEXCOORD3 : TEXCOORD3;
				float3 vs_TEXCOORD1 : TEXCOORD1;
				float3 vs_TEXCOORD2 : TEXCOORD2;
				float3 vs_TEXCOORD4 : TEXCOORD4;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			float u_xlatb2;
			float u_xlatb9;
			float4 _TintColor;
			float _ColorStrength;
			float4 _SpecularColor;
			float4 _HairSpecularColor;
			float _Fresnel;
			float _AnisoOffset;
			float _AnisoTick;
			float4 _EmiColorR;
			float4 _EmiColorG;
			float4 _EmiColorB;
			float _EmiValR;
			float _EmiValG;
			float _EmiValB;
			float4 _BRDFColor;
			float4 _OutRimColor;
			float _BgRimheight;
			float4 _LineColor;
			float _DissolveVal;
			float _LineWidth;
			float _Dimmed;
			sampler2D _MainTex;
			sampler2D _SpecTex;
			sampler2D _ThidTex;
			sampler2D _DissolveMap;
			sampler2D _AnisoDirection;
			sampler2D _BRDFTex;
			sampler2D _BgRimTex;
			sampler2D _RimTex;
			float4 u_xlat0;
			float u_xlat10_0;
			int u_xlati0;
			float4 u_xlat1;
			float u_xlat10_1;
			float4 u_xlat2;
			float4 u_xlat10_2;
			float3 u_xlat3;
			float3 u_xlat10_3;
			float3 u_xlat4;
			float3 u_xlat10_4;
			float3 u_xlat5;
			float u_xlat6;
			float3 u_xlat7;
			float3 u_xlat8;
			float u_xlat9;
			float3 u_xlat9_3;
			float u_xlat12;
			float u_xlatb12;
			float u_xlat14;
			float u_xlat10_14;
			float u_xlat19;
			float u_xlat10_19;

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
				u_xlat2 = u_xlat1.yyyy * unity_MatrixVP_t[1];
				u_xlat2 = unity_MatrixVP_t[0] * u_xlat1.xxxx + u_xlat2;
				u_xlat2 = unity_MatrixVP_t[2] * u_xlat1.zzzz + u_xlat2;
				u_xlat1 = unity_MatrixVP_t[3] * u_xlat1.wwww + u_xlat2;
				u_xlatb9 = u_xlat0.y<0.0;
				u_xlatb2 = -5.0<u_xlat0.y;
				u_xlatb9 = u_xlatb9 && u_xlatb2;
				u_xlat2 = u_xlat0.zzzz * unity_MatrixVP_t[2];
				u_xlat2 = unity_MatrixVP_t[0] * u_xlat0.xxxx + u_xlat2;
				o.vs_TEXCOORD4.xyz = u_xlat0.xyz;
				u_xlat2 = u_xlat2 + unity_MatrixVP_t[3];
				o.vs_POSITION = (bool(u_xlatb9)) ? u_xlat2 : u_xlat1;
				o.vs_NORMAL0.xyz = i.in_NORMAL0.xyz;
				u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
				u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
				u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
				u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
				u_xlat9 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat9 = rsqrt(u_xlat9);
				u_xlat1.xyz = u_xlat0.xyz * float3(u_xlat9, u_xlat9, u_xlat9) + unity_WorldToObject_t[1].xyz;
				u_xlat0.xyz = float3(u_xlat9, u_xlat9, u_xlat9) * u_xlat0.xyz;
				u_xlat9 = dot(u_xlat1.xyz, u_xlat1.xyz);
				u_xlat9 = rsqrt(u_xlat9);
				u_xlat1.xyz = float3(u_xlat9, u_xlat9, u_xlat9) * u_xlat1.xyz;
				u_xlat9 = dot(u_xlat0.xyz, u_xlat1.xyz);
				o.vs_TEXCOORD2.xyz = u_xlat1.xyz;
				o.vs_TEXCOORD1.xyz = u_xlat0.xyz;
				u_xlat0.x = (-u_xlat9) + 1.0;
				u_xlat3 = u_xlat0.x * u_xlat0.x;
				u_xlat3 = u_xlat3 * u_xlat3;
				o.vs_TEXCOORD3 = u_xlat3 * u_xlat0.x;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;

				u_xlat10_0 = tex2D(_DissolveMap, i.vs_TEXCOORD0.xy).x;
				u_xlat6 = u_xlat10_0 + (-_DissolveVal);
				u_xlatb12 = u_xlat6<0.0;
				u_xlat6 = u_xlat6 + 1.0;
				u_xlat6 = trunc(u_xlat6);
				if(((int(u_xlatb12) * -1))!=0){discard;}
				u_xlat12 = _LineWidth * _DissolveVal + _DissolveVal;
				u_xlat0.x = (-u_xlat12) + u_xlat10_0;
				u_xlat0.x = u_xlat0.x + 1.0;
				u_xlati0 = int(u_xlat0.x);
				u_xlati0 = (-u_xlati0) + 1;
				u_xlat0.x = float(u_xlati0);
				u_xlat0.xzw = u_xlat0.xxx * _LineColor.xyz;
				u_xlat1.x = i.vs_TEXCOORD4.x;
				u_xlat1.y = i.vs_TEXCOORD4.y + _BgRimheight;
				u_xlat10_1 = tex2D(_BgRimTex, u_xlat1.xy).x;
				u_xlat7.xyz = (-_BRDFColor.xyz) + float3(1.0, 1.0, 1.0);
				u_xlat2.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat2.x = rsqrt(u_xlat2.x);
				u_xlat8.xyz = u_xlat2.xxx * i.vs_NORMAL0.xyz;
				u_xlat8.x = dot(u_xlat8.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
				u_xlat14 = u_xlat8.x * 0.5 + 0.49000001;
				u_xlat10_3.xyz = tex2D(_BRDFTex, float2(u_xlat14, u_xlat14)).xyz;
				u_xlat7.xyz = u_xlat10_3.xyz * u_xlat7.xyz + _BRDFColor.xyz;
				u_xlat7.xyz = u_xlat7.xyz + float3(-1.0, -1.0, -1.0);
				u_xlat10_14 = tex2D(_ThidTex, i.vs_TEXCOORD0.xy).x;
				u_xlat7.xyz = float3(u_xlat10_14, u_xlat10_14, u_xlat10_14) * u_xlat7.xyz + float3(1.0, 1.0, 1.0);
				u_xlat10_3.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat7.xyz = u_xlat7.xyz * u_xlat10_3.xyz;
				u_xlat1.xyz = float3(u_xlat10_1, u_xlat10_1, u_xlat10_1) * u_xlat7.xyz;
				u_xlat1.xyz = clamp(u_xlat1.xyz, 0.0, 1.0);
				u_xlat10_19 = tex2D(_AnisoDirection, i.vs_TEXCOORD0.xy).x;
				u_xlat2.xzw = i.vs_NORMAL0.xyz * u_xlat2.xxx + float3(u_xlat10_19, u_xlat10_19, u_xlat10_19);
				u_xlat19 = dot(u_xlat2.xzw, i.vs_TEXCOORD2.xyz);
				u_xlat19 = clamp(u_xlat19, 0.0, 1.0);
				u_xlat19 = u_xlat19 + _AnisoOffset;
				u_xlat19 = u_xlat19 * _AnisoTick;
				u_xlat19 = u_xlat19 * 180.0;
				u_xlat19 = sin(u_xlat19);
				u_xlat19 = max(u_xlat19, 0.0);
				u_xlat19 = log2(u_xlat19);
				u_xlat10_2.xzw = tex2D(_SpecTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat3.x = u_xlat10_2.z * 128.0;
				u_xlat19 = u_xlat19 * u_xlat3.x;
				u_xlat19 = exp2(u_xlat19);
				u_xlat19 = u_xlat10_2.w * u_xlat19;
				u_xlat19 = u_xlat19 * _Fresnel;
				u_xlat19 = clamp(u_xlat19, 0.0, 1.0);
				u_xlat9_3.xyz = float3(u_xlat19, u_xlat19, u_xlat19) * _HairSpecularColor.xyz;
				u_xlat19 = log2(u_xlat8.x);
				u_xlat10_4.xyz = tex2D(_RimTex, u_xlat8.xx).xyz;
				u_xlat19 = u_xlat19 * u_xlat3.x;
				u_xlat19 = exp2(u_xlat19);
				u_xlat19 = u_xlat10_2.x * u_xlat19;
				u_xlat19 = u_xlat19 * _Fresnel;
				u_xlat19 = clamp(u_xlat19, 0.0, 1.0);
				u_xlat3.xyz = float3(u_xlat19, u_xlat19, u_xlat19) * _SpecularColor.xyz + u_xlat9_3.xyz;
				u_xlat1.xyz = u_xlat1.xyz + u_xlat3.xyz;
				u_xlat1.xyz = u_xlat10_4.xyz * _OutRimColor.xyz + u_xlat1.xyz;
				u_xlat3.xyz = _TintColor.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
				u_xlat4.xyz = u_xlat10_2.zzz * _EmiColorG.xyz;
				u_xlat4.xyz = u_xlat4.xyz * float3(_EmiValG, _EmiValG, _EmiValG);
				u_xlat2.xyz = u_xlat10_2.xxx * _EmiColorR.xyz;
				u_xlat5.xyz = u_xlat10_2.www * _EmiColorB.xyz;
				u_xlat2.xyz = u_xlat2.xyz * float3(_EmiValR, _EmiValR, _EmiValR) + u_xlat4.xyz;
				u_xlat2.xyz = u_xlat5.xyz * float3(_EmiValB, _EmiValB, _EmiValB) + u_xlat2.xyz;
				u_xlat1.xyz = u_xlat1.xyz * u_xlat3.xyz + u_xlat2.xyz;
				u_xlat0.xyz = u_xlat0.xzw * float3(u_xlat6, u_xlat6, u_xlat6) + u_xlat1.xyz;
				u_xlat0.w = 1.0;
				result = u_xlat0 * float4(_Dimmed, _Dimmed, _Dimmed, _Dimmed);
				return result;
			}

			ENDCG
		}
		Pass
		{
			LOD 900
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
			Cull Front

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

			float u_xlatb0;
			float4 u_xlat1;
			float u_xlatb3;
			float _ColorStrength;
			float4 _TintColor;
			float4 _LineColor;
			float _Dimmed;
			float _DissolveVal;
			float _LineWidth;
			sampler2D _MainTex;
			sampler2D _DissolveMap;
			float4 u_xlat0;
			float u_xlat10_0;
			int u_xlati0;
			float3 u_xlat10_1;
			float4 u_xlat2;
			float u_xlat3;
			float u_xlat6;
			float u_xlatb6;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
				u_xlat0.xyz = i.in_POSITION0.yyy * unity_ObjectToWorld_t[1].xyz;
				u_xlat0.xyz = unity_ObjectToWorld_t[0].xyz * i.in_POSITION0.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_ObjectToWorld_t[2].xyz * i.in_POSITION0.zzz + u_xlat0.xyz;
				u_xlat0.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat0.xyz;
				u_xlat1 = u_xlat0.xxxx * unity_MatrixVP_t[0];
				u_xlat2 = unity_MatrixVP_t[1] * (-u_xlat0.yyyy) + u_xlat1;
				u_xlat1 = unity_MatrixVP_t[2] * u_xlat0.zzzz + u_xlat1;
				u_xlat1 = u_xlat1 + unity_MatrixVP_t[3];
				u_xlat2 = unity_MatrixVP_t[2] * u_xlat0.zzzz + u_xlat2;
				u_xlat2 = u_xlat2 + unity_MatrixVP_t[3];
				u_xlatb0 = 0.0<(-u_xlat0.y);
				u_xlatb3 = (-u_xlat0.y)<5.0;
				u_xlatb0 = u_xlatb3 && u_xlatb0;
				o.vs_POSITION = (bool(u_xlatb0)) ? u_xlat1 : u_xlat2;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;

				u_xlat10_0 = tex2D(_DissolveMap, i.vs_TEXCOORD0.xy).x;
				u_xlat3 = u_xlat10_0 + (-_DissolveVal);
				u_xlatb6 = u_xlat3<0.0;
				u_xlat3 = u_xlat3 + 1.0;
				u_xlat3 = trunc(u_xlat3);
				if(((int(u_xlatb6) * -1))!=0){discard;}
				u_xlat6 = _LineWidth * _DissolveVal + _DissolveVal;
				u_xlat0.x = (-u_xlat6) + u_xlat10_0;
				u_xlat0.x = u_xlat0.x + 1.0;
				u_xlati0 = int(u_xlat0.x);
				u_xlati0 = (-u_xlati0) + 1;
				u_xlat0.x = float(u_xlati0);
				u_xlat0.xzw = u_xlat0.xxx * _LineColor.xyz;
				u_xlat0.xyz = float3(u_xlat3, u_xlat3, u_xlat3) * u_xlat0.xzw;
				u_xlat10_1.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat2.xyz = float3(_ColorStrength, _ColorStrength, _ColorStrength) * _TintColor.xyz;
				u_xlat0.xyz = u_xlat10_1.xyz * u_xlat2.xyz + u_xlat0.xyz;
				u_xlat0.xyz = u_xlat0.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				u_xlat0.w = _Dimmed;
				result = u_xlat0 * float4(0.5, 0.800000012, 0.699999988, 1.0);
				return result;
			}

			ENDCG
		}
		Pass
		{
			LOD 900
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" }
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

			float _Shadowheight;
			float _ShadowlengthX;
			float _ShadowlengthY;
			float4 u_xlat1;
			float3 u_xlat2;
			float _ShadowPower;
			float _ShadowInput;
			float _DissolveVal;
			float4 u_xlat0;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
				u_xlat0.z = 1.0;
				u_xlat0.w = _ShadowlengthY;
				u_xlat0.xy = (-float2(_Shadowheight, _ShadowlengthX));
				u_xlat1.x = dot(u_xlat0.yzzw, u_xlat0.yzzw);
				u_xlat1.x = rsqrt(u_xlat1.x);
				u_xlat2.xyz = u_xlat0.yzw * u_xlat1.xxx;
				u_xlat1.xyz = i.in_POSITION0.yyy * unity_ObjectToWorld_t[1].xyz;
				u_xlat1.xyz = unity_ObjectToWorld_t[0].xyz * i.in_POSITION0.xxx + u_xlat1.xyz;
				u_xlat1.xyz = unity_ObjectToWorld_t[2].xyz * i.in_POSITION0.zzz + u_xlat1.xyz;
				u_xlat1.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat1.xyz;
				u_xlat0.x = u_xlat0.x + u_xlat1.y;
				u_xlat0.x = u_xlat0.x / u_xlat2.y;
				u_xlat0.xy = (-u_xlat2.xz) * u_xlat0.xx + u_xlat1.xz;
				u_xlat1 = unity_MatrixVP_t[1] * float4(_Shadowheight, _Shadowheight, _Shadowheight, _Shadowheight);
				u_xlat1 = unity_MatrixVP_t[0] * u_xlat0.xxxx + u_xlat1;
				u_xlat0 = unity_MatrixVP_t[2] * u_xlat0.yyyy + u_xlat1;
				o.vs_POSITION = u_xlat0 + unity_MatrixVP_t[3];
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat0 = _ShadowPower + (-_DissolveVal);
				result.w = u_xlat0 * _ShadowInput;
				result.xyz = float3(0.0, 0.0, 0.0);
				return result;
			}

			ENDCG
		}
	}
}
