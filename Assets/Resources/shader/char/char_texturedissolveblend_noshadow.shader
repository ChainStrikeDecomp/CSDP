// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable

Shader "UP/02_Char_textureDissolveBlend_noshadow"
{
	Properties
	{
		[Header(Ambient)] _MainTex ("Ambient Texture (RGB Channel)", 2D) = "white" {}
		_ColorStrength ("Ambient Intensity", Float) = 1
		_TintColor ("Ambient Color", Color) = (1,1,1,1)
		_SubTex ("Sub Texture (BGB Channel)", 2D) = "white" {}
		_Blend ("Blend", Range(0, 1)) = 1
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
		_BgRimheight ("BG Rim height", Range(-10, 10)) = 0
		[Header(Shadow)] _ShadowPower ("Shadow Power", Range(0, 1)) = 1
		_ShadowInput ("Don't Touch", Range(0, 1)) = 0.4
		_ShadowlengthX ("Shadow length(Left/Right)", Range(-1, 1)) = 0
		_ShadowlengthY ("Shadow length(Up/Down)", Range(-1, 1)) = 0
		_Shadowheight ("Shadow height", Float) = 0.03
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
			float u_xlat16_5;
			float u_xlat9;
			float u_xlat16_11;
			float4 _TintColor;
			float4 _SpecularColor;
			float4 _HairSpecularColor;
			float _Fresnel;
			float _AnisoOffset;
			float _AnisoTick;
			float4 _BRDFColor;
			float4 _RimColor;
			float4 _DamageRimColor;
			float4 _OutRimColor;
			float _BgRimheight;
			float _Dimmed;
			sampler2D _MainTex;
			sampler2D _SpecTex;
			sampler2D _ThidTex;
			sampler2D _AnisoDirection;
			sampler2D _BRDFTex;
			sampler2D _BgRimTex;
			sampler2D _RimTex;
			float4 u_xlat0;
			float4 u_xlat10_0;
			float4 u_xlat1;
			float3 u_xlat10_1;
			float3 u_xlat16_2;
			float3 u_xlat3;
			float3 u_xlat10_3;
			float2 u_xlat16_4;
			float u_xlat5;
			float u_xlat16_7;
			float u_xlat10;
			float u_xlat10_16;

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
				o.vs_TEXCOORD4.xyz = u_xlat0.xyz;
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
				u_xlat9 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat9 = rsqrt(u_xlat9);
				u_xlat16_2.xyz = u_xlat0.xyz * float3(u_xlat9, u_xlat9, u_xlat9) + unity_WorldToObject_t[1].xyz;
				u_xlat0.xyz = float3(u_xlat9, u_xlat9, u_xlat9) * u_xlat0.xyz;
				u_xlat16_11 = dot(u_xlat16_2.xyz, u_xlat16_2.xyz);
				u_xlat16_11 = rsqrt(u_xlat16_11);
				u_xlat16_2.xyz = float3(u_xlat16_11, u_xlat16_11, u_xlat16_11) * u_xlat16_2.xyz;
				u_xlat16_11 = dot(u_xlat0.xyz, u_xlat16_2.xyz);
				o.vs_TEXCOORD2.xyz = u_xlat16_2.xyz;
				o.vs_TEXCOORD1.xyz = u_xlat0.xyz;
				u_xlat16_2.x = (-u_xlat16_11) + 1.0;
				u_xlat16_5 = u_xlat16_2.x * u_xlat16_2.x;
				u_xlat16_5 = u_xlat16_5 * u_xlat16_5;
				o.vs_TEXCOORD3 = u_xlat16_5 * u_xlat16_2.x;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.x = tex2D(_AnisoDirection, i.vs_TEXCOORD0.xy).x;
				u_xlat5 = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat5 = rsqrt(u_xlat5);
				u_xlat0.xzw = i.vs_NORMAL0.xyz * float3(u_xlat5, u_xlat5, u_xlat5) + u_xlat10_0.xxx;
				u_xlat1.xyz = float3(u_xlat5, u_xlat5, u_xlat5) * i.vs_NORMAL0.xyz;
				u_xlat5 = dot(u_xlat1.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat5 = clamp(u_xlat5, 0.0, 1.0);
				u_xlat0.x = dot(u_xlat0.xzw, i.vs_TEXCOORD2.xyz);
				u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
				u_xlat0.x = u_xlat0.x + _AnisoOffset;
				u_xlat0.x = u_xlat0.x * _AnisoTick;
				u_xlat0.x = u_xlat0.x * 180.0;
				u_xlat0.x = sin(u_xlat0.x);
				u_xlat0.x = max(u_xlat0.x, 0.0);
				u_xlat16_2.x = log2(u_xlat0.x);
				u_xlat10_0.xzw = tex2D(_SpecTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_7 = u_xlat10_0.z * 128.0;
				u_xlat16_2.x = u_xlat16_2.x * u_xlat16_7;
				u_xlat16_2.x = exp2(u_xlat16_2.x);
				u_xlat16_2.x = u_xlat10_0.w * u_xlat16_2.x;
				u_xlat16_2.x = u_xlat16_2.x * _Fresnel;
				u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
				u_xlat1.xyz = u_xlat16_2.xxx * _HairSpecularColor.xyz;
				u_xlat10 = log2(u_xlat5);
				u_xlat10 = u_xlat10 * u_xlat16_7;
				u_xlat10 = exp2(u_xlat10);
				u_xlat0.x = u_xlat10_0.x * u_xlat10;
				u_xlat0.x = u_xlat0.x * _Fresnel;
				u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
				u_xlat0.xzw = u_xlat0.xxx * _SpecularColor.xyz + u_xlat1.xyz;
				u_xlat1.x = u_xlat5 * 0.5 + 0.49000001;
				u_xlat10_1.xyz = tex2D(_BRDFTex, u_xlat1.xx).xyz;
				u_xlat3.xyz = (-_BRDFColor.xyz) + float3(1.0, 1.0, 1.0);
				u_xlat1.xyz = u_xlat10_1.xyz * u_xlat3.xyz + _BRDFColor.xyz;
				u_xlat1.xyz = u_xlat1.xyz + float3(-1.0, -1.0, -1.0);
				u_xlat10_16 = tex2D(_ThidTex, i.vs_TEXCOORD0.xy).x;
				u_xlat1.xyz = float3(u_xlat10_16, u_xlat10_16, u_xlat10_16) * u_xlat1.xyz + float3(1.0, 1.0, 1.0);
				u_xlat10_3.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat1.xyz = u_xlat1.xyz * u_xlat10_3.xyz;
				u_xlat1.xyz = clamp(u_xlat1.xyz, 0.0, 1.0);
				u_xlat0.xzw = u_xlat0.xzw + u_xlat1.xyz;
				u_xlat10_1.xyz = tex2D(_RimTex, float2(u_xlat5, u_xlat5)).xyz;
				u_xlat5 = u_xlat5 + -0.5;
				u_xlat10_3.xyz = tex2D(_RimTex, float2(u_xlat5, u_xlat5)).xyz;
				u_xlat16_2.xyz = u_xlat10_3.xyz * _RimColor.xyz;
				u_xlat16_2.xyz = u_xlat10_1.xyz * _OutRimColor.xyz + u_xlat16_2.xyz;
				u_xlat16_2.xyz = u_xlat10_3.xyz * _DamageRimColor.xyz + u_xlat16_2.xyz;
				u_xlat0.xyz = u_xlat0.xzw + u_xlat16_2.xyz;
				u_xlat16_2.xyz = u_xlat0.xyz * _TintColor.xyz;
				u_xlat16_2.xyz = u_xlat16_2.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				u_xlat16_4.x = i.vs_TEXCOORD4.x;
				u_xlat16_4.y = i.vs_TEXCOORD4.y + _BgRimheight;
				u_xlat10_0.x = tex2D(_BgRimTex, u_xlat16_4.xy).x;
				result.xyz = u_xlat10_0.xxx * u_xlat16_2.xyz;
				result.w = 1.0;
				return result;
			}

			ENDCG
		}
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
				float3 vs_TEXCOORD1 : TEXCOORD1;
				float3 vs_TEXCOORD2 : TEXCOORD2;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			float4 u_xlat1;
			float u_xlat6;
			float4 _TintColor;
			float4 _RimColor;
			float4 _DamageRimColor;
			float4 _OutRimColor;
			float _BgRimheight;
			float4 _LineColor;
			float _LineWidth;
			float _Blend;
			sampler2D _SubTex;
			sampler2D _DissolveMap;
			sampler2D _BgRimTex;
			sampler2D _RimTex;
			float4 u_xlat0;
			float3 u_xlat10_0;
			float3 u_xlat16_1;
			float u_xlat2;
			float3 u_xlat10_2;
			float3 u_xlat16_3;
			float2 u_xlat16_4;
			float3 u_xlat10_5;
			bool u_xlatb5;
			float3 u_xlat7;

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
				o.vs_TEXCOORD2.xyz = u_xlat0.xyz;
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
				u_xlat0.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0.xyz;
				o.vs_TEXCOORD1.xyz = u_xlat0.xyz;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xyz = tex2D(_DissolveMap, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_1.xyz = u_xlat10_0.xyz + (-float3(_Blend, _Blend, _Blend));
				bool3 u_xlatb5 = u_xlat16_1.xyz <  float4(0.0, 0.0, 0.0, 0.0).xyz;
				u_xlat16_1.x = u_xlat16_1.x + 1.0;
				u_xlat2 = trunc(u_xlat16_1.x);
				u_xlatb5.x = u_xlatb5.y || u_xlatb5.x;
				u_xlatb5.x = u_xlatb5.z || u_xlatb5.x;
				if(((int(u_xlatb5.x) * -1))!=0){discard;}
				u_xlat16_1.x = _LineWidth * _Blend + _Blend;
				u_xlat16_1.x = u_xlat10_0.x + (-u_xlat16_1.x);
				u_xlat16_1.x = u_xlat16_1.x + 1.0;
				u_xlat16_1.x = trunc(u_xlat16_1.x);
				u_xlat16_1.xyz = u_xlat16_1.xxx * (-_LineColor.xyz) + _LineColor.xyz;
				u_xlat10_0.xyz = tex2D(_SubTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat7.xyz = (-u_xlat10_0.xyz) + u_xlat16_1.xyz;
				u_xlat0.xyz = u_xlat10_0.xyz + u_xlat10_0.xyz;
				u_xlat16_1.xyz = float3(u_xlat2, u_xlat2, u_xlat2) * u_xlat7.xyz + u_xlat0.xyz;
				u_xlat0.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat0.x = rsqrt(u_xlat0.x);
				u_xlat0.xyz = u_xlat0.xxx * i.vs_NORMAL0.xyz;
				u_xlat0.x = dot(u_xlat0.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat10_5.xyz = tex2D(_RimTex, u_xlat0.xx).xyz;
				u_xlat0.x = u_xlat0.x + -0.5;
				u_xlat10_2.xyz = tex2D(_RimTex, u_xlat0.xx).xyz;
				u_xlat16_1.xyz = u_xlat10_5.xyz * _OutRimColor.xyz + u_xlat16_1.xyz;
				u_xlat0.xyz = u_xlat10_5.xyz * _OutRimColor.xyz;
				u_xlat16_3.xyz = u_xlat10_2.xyz * _RimColor.xyz + u_xlat0.xyz;
				u_xlat16_3.xyz = u_xlat10_2.xyz * _DamageRimColor.xyz + u_xlat16_3.xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz * _TintColor.xyz;
				u_xlat16_4.x = i.vs_TEXCOORD2.x;
				u_xlat16_4.y = i.vs_TEXCOORD2.y + _BgRimheight;
				u_xlat10_0.x = tex2D(_BgRimTex, u_xlat16_4.xy).x;
				result.xyz = u_xlat16_1.xyz * u_xlat10_0.xxx + u_xlat16_3.xyz;
				result.w = 1.0;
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
			float4 _BRDFColor;
			float4 _RimColor;
			float4 _DamageRimColor;
			float4 _OutRimColor;
			float _BgRimheight;
			float _Dimmed;
			sampler2D _MainTex;
			sampler2D _ThidTex;
			sampler2D _BRDFTex;
			sampler2D _BgRimTex;
			sampler2D _RimTex;
			float4 u_xlat0;
			float u_xlat10_0;
			float4 u_xlat1_4;
			float u_xlat1;
			float3 u_xlat10_1;
			float3 u_xlat10_2;
			float3 u_xlat16_3;
			float2 u_xlat16_4;
			float3 u_xlat10_5;
			float3 u_xlat10_6;
			float u_xlat10_15;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
				u_xlat0 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
				u_xlat0 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0;
				u_xlat0 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0;
				u_xlat1_4 = u_xlat0 + unity_ObjectToWorld_t[3];
				u_xlat0.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat0.xyz;
				o.vs_TEXCOORD2.xyz = u_xlat0.xyz;
				u_xlat0 = u_xlat1_4.yyyy * unity_MatrixVP_t[1];
				u_xlat0 = unity_MatrixVP_t[0] * u_xlat1_4.xxxx + u_xlat0;
				u_xlat0 = unity_MatrixVP_t[2] * u_xlat1_4.zzzz + u_xlat0;
				o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat1_4.wwww + u_xlat0;
				o.vs_NORMAL0.xyz = i.in_NORMAL0.xyz;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
				u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
				u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
				u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
				u_xlat6 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat6 = rsqrt(u_xlat6);
				u_xlat0.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0.xyz;
				o.vs_TEXCOORD1.xyz = u_xlat0.xyz;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat0.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat0.x = rsqrt(u_xlat0.x);
				u_xlat0.xyz = u_xlat0.xxx * i.vs_NORMAL0.xyz;
				u_xlat0.x = dot(u_xlat0.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
				u_xlat10_5.xyz = tex2D(_RimTex, u_xlat0.xx).xyz;
				u_xlat1 = u_xlat0.x + -0.5;
				u_xlat0.x = u_xlat0.x * 0.5 + 0.49000001;
				u_xlat10_6.xyz = tex2D(_BRDFTex, u_xlat0.xx).xyz;
				u_xlat10_2.xyz = tex2D(_RimTex, float2(u_xlat1, u_xlat1)).xyz;
				u_xlat16_3.xyz = u_xlat10_2.xyz * _RimColor.xyz;
				u_xlat16_3.xyz = u_xlat10_5.xyz * _OutRimColor.xyz + u_xlat16_3.xyz;
				u_xlat16_3.xyz = u_xlat10_2.xyz * _DamageRimColor.xyz + u_xlat16_3.xyz;
				u_xlat0.xyz = (-_BRDFColor.xyz) + float3(1.0, 1.0, 1.0);
				u_xlat0.xyz = u_xlat10_6.xyz * u_xlat0.xyz + _BRDFColor.xyz;
				u_xlat0.xyz = u_xlat0.xyz + float3(-1.0, -1.0, -1.0);
				u_xlat10_15 = tex2D(_ThidTex, i.vs_TEXCOORD0.xy).x;
				u_xlat0.xyz = float3(u_xlat10_15, u_xlat10_15, u_xlat10_15) * u_xlat0.xyz + float3(1.0, 1.0, 1.0);
				u_xlat10_1.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat0.xyz = u_xlat0.xyz * u_xlat10_1.xyz;
				u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
				u_xlat0.xyz = u_xlat16_3.xyz + u_xlat0.xyz;
				u_xlat16_3.xyz = u_xlat0.xyz * _TintColor.xyz;
				u_xlat16_3.xyz = u_xlat16_3.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				u_xlat16_4.x = i.vs_TEXCOORD2.x;
				u_xlat16_4.y = i.vs_TEXCOORD2.y + _BgRimheight;
				u_xlat10_0 = tex2D(_BgRimTex, u_xlat16_4.xy).x;
				result.xyz = float3(u_xlat10_0, u_xlat10_0, u_xlat10_0) * u_xlat16_3.xyz;
				result.w = 1.0;
				return result;
			}

			ENDCG
		}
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
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			float4 u_xlat1;
			float4 _TintColor;
			float4 _RimColor;
			float4 _DamageRimColor;
			float4 _OutRimColor;
			float4 _LineColor;
			float _LineWidth;
			float _Blend;
			sampler2D _SubTex;
			sampler2D _DissolveMap;
			sampler2D _RimTex;
			float4 u_xlat0;
			float3 u_xlat10_0;
			float3 u_xlat16_1;
			float u_xlat2;
			float3 u_xlat10_2;
			float3 u_xlat16_3;
			float3 u_xlat10_4;
			bool u_xlatb4;
			float u_xlat6;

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
				u_xlat6 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat6 = rsqrt(u_xlat6);
				u_xlat0.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0.xyz;
				o.vs_TEXCOORD1.xyz = u_xlat0.xyz;
				return o;
			}

			float3 u_xlat6_3;

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;

				u_xlat10_0.xyz = tex2D(_DissolveMap, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_1.xyz = u_xlat10_0.xyz + (-float3(_Blend, _Blend, _Blend));
				bool3 u_xlatb4 = u_xlat16_1.xyz <  float4(0.0, 0.0, 0.0, 0.0).xyz;
				u_xlat16_1.x = u_xlat16_1.x + 1.0;
				u_xlat2 = trunc(u_xlat16_1.x);
				u_xlatb4.x = u_xlatb4.y || u_xlatb4.x;
				u_xlatb4.x = u_xlatb4.z || u_xlatb4.x;
				if(((int(u_xlatb4.x) * -1))!=0){discard;}
				u_xlat16_1.x = _LineWidth * _Blend + _Blend;
				u_xlat16_1.x = u_xlat10_0.x + (-u_xlat16_1.x);
				u_xlat16_1.x = u_xlat16_1.x + 1.0;
				u_xlat16_1.x = trunc(u_xlat16_1.x);
				u_xlat16_1.xyz = u_xlat16_1.xxx * (-_LineColor.xyz) + _LineColor.xyz;
				u_xlat10_0.xyz = tex2D(_SubTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat6_3.xyz = (-u_xlat10_0.xyz) + u_xlat16_1.xyz;
				u_xlat0.xyz = u_xlat10_0.xyz + u_xlat10_0.xyz;
				u_xlat16_1.xyz = float3(u_xlat2, u_xlat2, u_xlat2) * u_xlat6_3.xyz + u_xlat0.xyz;
				u_xlat0.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat0.x = rsqrt(u_xlat0.x);
				u_xlat0.xyz = u_xlat0.xxx * i.vs_NORMAL0.xyz;
				u_xlat0.x = dot(u_xlat0.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat10_4.xyz = tex2D(_RimTex, u_xlat0.xx).xyz;
				u_xlat0.x = u_xlat0.x + -0.5;
				u_xlat10_2.xyz = tex2D(_RimTex, u_xlat0.xx).xyz;
				u_xlat16_1.xyz = u_xlat10_4.xyz * _OutRimColor.xyz + u_xlat16_1.xyz;
				u_xlat0.xyz = u_xlat10_4.xyz * _OutRimColor.xyz;
				u_xlat16_3.xyz = u_xlat10_2.xyz * _RimColor.xyz + u_xlat0.xyz;
				u_xlat16_3.xyz = u_xlat10_2.xyz * _DamageRimColor.xyz + u_xlat16_3.xyz;
				result.xyz = u_xlat16_1.xyz * _TintColor.xyz + u_xlat16_3.xyz;
				result.w = 1.0;
				return result;
			}

			ENDCG
		}
	}
}
