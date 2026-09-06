// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable

Shader "UP/02_Char_CubeRefraction_awake"
{
	Properties
	{
		[Header(Ambient)] _MainTex ("Ambient Texture (RGB Channel)", 2D) = "white" {}
		_ColorStrength ("Ambient Intensity", Float) = 1
		_TintColor ("Ambient Color", Color) = (1,1,1,1)
		[Header(Reflection Cube)] _CubeColor ("Reflection Color", Color) = (1,1,1,1)
		_Cube ("Cube(Reflection) Map", Cube) = "" {}
		_BumpMap ("Bumpmap", 2D) = "bump" {}
		_Bumpset ("Bumpmap Offset", Range(0, 1)) = 1
		_XScrollSpeed ("BumpmapUV X", Float) = 0
		_YScrollSpeed ("BumpmapUV Y", Float) = 0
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
				float3 vs_TEXCOORD5 : TEXCOORD5;
				float3 vs_TEXCOORD6 : TEXCOORD6;
				float2 vs_TEXCOORD7 : TEXCOORD7;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			float _XScrollSpeed;
			float _YScrollSpeed;
			float4 _DissolveMap_ST;
			float4 u_xlat2;
			float2 u_xlat6;
			bool u_xlatb6;
			float u_xlat9;
			float4 _TintColor;
			float _ColorStrength;
			float4 _CubeColor;
			float _Bumpset;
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
			float4 _RimColor;
			float4 _DamageRimColor;
			float4 _OutRimColor;
			float _BgRimheight;
			float4 _LineColor;
			float _LineWidth;
			float _DissolveVal;
			float _Dimmed;
			sampler2D _MainTex;
			sampler2D _SpecTex;
			sampler2D _ThidTex;
			sampler2D _DissolveMap;
			sampler2D _AnisoDirection;
			sampler2D _BumpMap;
			sampler2D _BRDFTex;
			sampler2D _BgRimTex;
			sampler2D _RimTex;
			samplerCUBE _Cube;
			float4 u_xlat0;
			float4 u_xlat10_0;
			int u_xlati0;
			float4 u_xlat1;
			float3 u_xlat10_1;
			float3 u_xlat16_2;
			float3 u_xlat3;
			float3 u_xlat10_3;
			float3 u_xlat4;
			float3 u_xlat10_4;
			float3 u_xlat16_5;
			float3 u_xlat16_6;
			float3 u_xlat16_7;
			float u_xlat8;
			float u_xlat16_10;
			float u_xlat10_24;
			float u_xlat25;
			float u_xlat10_25;
			float u_xlat16_26;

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
				o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat1.wwww + u_xlat2;
				o.vs_NORMAL0.xyz = i.in_NORMAL0.xyz;
				u_xlat1.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
				u_xlat1.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat1.xyz;
				u_xlat1.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat1.xyz;
				u_xlat1.xyz = u_xlat1.xyz + unity_WorldToObject_t[3].xyz;
				u_xlat1.xyz = u_xlat1.xyz + (-i.in_POSITION0.xyz);
				u_xlat9 = dot(u_xlat1.xyz, u_xlat1.xyz);
				u_xlat9 = rsqrt(u_xlat9);
				u_xlat2.xyz = u_xlat1.xyz * float3(u_xlat9, u_xlat9, u_xlat9) + unity_WorldToObject_t[1].xyz;
				u_xlat1.xyz = float3(u_xlat9, u_xlat9, u_xlat9) * u_xlat1.xyz;
				u_xlat9 = dot(u_xlat2.xyz, u_xlat2.xyz);
				u_xlat9 = rsqrt(u_xlat9);
				u_xlat2.xyz = float3(u_xlat9, u_xlat9, u_xlat9) * u_xlat2.xyz;
				u_xlat9 = dot(u_xlat1.xyz, u_xlat2.xyz);
				o.vs_TEXCOORD2.xyz = u_xlat2.xyz;
				o.vs_TEXCOORD1.xyz = u_xlat1.xyz;
				u_xlat9 = (-u_xlat9) + 1.0;
				u_xlat1.x = u_xlat9 * u_xlat9;
				u_xlat1.x = u_xlat1.x * u_xlat1.x;
				o.vs_TEXCOORD3 = u_xlat9 * u_xlat1.x;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _DissolveMap_ST.xy + _DissolveMap_ST.zw;
				o.vs_TEXCOORD4.xyz = u_xlat0.xyz;
				o.vs_TEXCOORD5.xyz = u_xlat0.xyz + (-_WorldSpaceCameraPos.xyz);
				u_xlat0.x = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[0].xyz);
				u_xlat0.y = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[1].xyz);
				u_xlat0.z = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[2].xyz);
				u_xlat9 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat9 = rsqrt(u_xlat9);
				o.vs_TEXCOORD6.xyz = float3(u_xlat9, u_xlat9, u_xlat9) * u_xlat0.xyz;
				u_xlat0.xy = _Time.yy * float2(_XScrollSpeed, _YScrollSpeed);
				bool2 u_xlatb6 = u_xlat0.xy >=  -u_xlat0.xy;
				u_xlat6.x = (u_xlatb6.x) ? float(1.0) : float(-1.0);
				u_xlat6.y = (u_xlatb6.y) ? float(1.0) : float(-1.0);
				u_xlat0.xy = u_xlat6.xy * u_xlat0.xy;
				u_xlat0.xy = frac(u_xlat0.xy);
				o.vs_TEXCOORD7.xy = u_xlat6.xy * u_xlat0.xy + i.in_TEXCOORD0.xy;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.x = tex2D(_AnisoDirection, i.vs_TEXCOORD0.xy).x;
				u_xlat8 = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat8 = rsqrt(u_xlat8);
				u_xlat0.xzw = i.vs_NORMAL0.xyz * float3(u_xlat8, u_xlat8, u_xlat8) + u_xlat10_0.xxx;
				u_xlat1.xyz = float3(u_xlat8, u_xlat8, u_xlat8) * i.vs_NORMAL0.xyz;
				u_xlat8 = dot(u_xlat1.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat0.x = dot(u_xlat0.xzw, i.vs_TEXCOORD2.xyz);
				u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
				u_xlat0.x = u_xlat0.x + _AnisoOffset;
				u_xlat0.x = u_xlat0.x * _AnisoTick;
				u_xlat0.x = u_xlat0.x * 180.0;
				u_xlat0.x = sin(u_xlat0.x);
				u_xlat0.x = max(u_xlat0.x, 0.0);
				u_xlat16_2.x = log2(u_xlat0.x);
				u_xlat10_0.xzw = tex2D(_SpecTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_10 = u_xlat10_0.z * 128.0;
				u_xlat16_2.x = u_xlat16_2.x * u_xlat16_10;
				u_xlat16_2.x = exp2(u_xlat16_2.x);
				u_xlat16_2.x = u_xlat10_0.w * u_xlat16_2.x;
				u_xlat16_2.x = u_xlat16_2.x * _Fresnel;
				u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
				u_xlat1.xyz = u_xlat16_2.xxx * _HairSpecularColor.xyz;
				u_xlat25 = log2(u_xlat8);
				u_xlat25 = u_xlat25 * u_xlat16_10;
				u_xlat25 = exp2(u_xlat25);
				u_xlat25 = u_xlat10_0.x * u_xlat25;
				u_xlat25 = u_xlat25 * _Fresnel;
				u_xlat25 = clamp(u_xlat25, 0.0, 1.0);
				u_xlat1.xyz = float3(u_xlat25, u_xlat25, u_xlat25) * _SpecularColor.xyz + u_xlat1.xyz;
				u_xlat25 = u_xlat8 * 0.5 + 0.49000001;
				u_xlat10_3.xyz = tex2D(_BRDFTex, float2(u_xlat25, u_xlat25)).xyz;
				u_xlat4.xyz = (-_BRDFColor.xyz) + float3(1.0, 1.0, 1.0);
				u_xlat3.xyz = u_xlat10_3.xyz * u_xlat4.xyz + _BRDFColor.xyz;
				u_xlat3.xyz = u_xlat3.xyz + float3(-1.0, -1.0, -1.0);
				u_xlat10_25 = tex2D(_ThidTex, i.vs_TEXCOORD0.xy).x;
				u_xlat3.xyz = float3(u_xlat10_25, u_xlat10_25, u_xlat10_25) * u_xlat3.xyz + float3(1.0, 1.0, 1.0);
				u_xlat10_4.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_2.xyz = _TintColor.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
				u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat10_4.xyz;
				u_xlat3.xyz = u_xlat3.xyz * u_xlat16_2.xyz;
				u_xlat3.xyz = clamp(u_xlat3.xyz, 0.0, 1.0);
				u_xlat1.xyz = u_xlat1.xyz + u_xlat3.xyz;
				u_xlat10_3.xyz = tex2D(_RimTex, float2(u_xlat8, u_xlat8)).xyz;
				u_xlat8 = u_xlat8 + -0.5;
				u_xlat10_4.xyz = tex2D(_RimTex, float2(u_xlat8, u_xlat8)).xyz;
				u_xlat16_2.xyz = u_xlat10_4.xyz * _DamageRimColor.xyz;
				u_xlat16_5.xyz = u_xlat10_4.xyz * _RimColor.xyz;
				u_xlat16_2.xyz = u_xlat10_3.xyz * _OutRimColor.xyz + u_xlat16_2.xyz;
				u_xlat1.xyz = u_xlat1.xyz + u_xlat16_2.xyz;
				u_xlat16_2.xyz = u_xlat10_0.zzz * _EmiColorG.xyz;
				u_xlat16_2.xyz = u_xlat16_2.xyz * float3(_EmiValG, _EmiValG, _EmiValG);
				u_xlat16_6.xyz = u_xlat10_0.xxx * _EmiColorR.xyz;
				u_xlat16_7.xyz = u_xlat10_0.www * _EmiColorB.xyz;
				u_xlat16_2.xyz = u_xlat16_6.xyz * float3(_EmiValR, _EmiValR, _EmiValR) + u_xlat16_2.xyz;
				u_xlat16_2.xyz = u_xlat16_7.xyz * float3(_EmiValB, _EmiValB, _EmiValB) + u_xlat16_2.xyz;
				u_xlat16_2.xyz = u_xlat1.xyz + u_xlat16_2.xyz;
				u_xlat0.x = dot(i.vs_TEXCOORD5.xyz, i.vs_TEXCOORD6.xyz);
				u_xlat0.x = u_xlat0.x + u_xlat0.x;
				u_xlat0.xyz = i.vs_TEXCOORD6.xyz * (-u_xlat0.xxx) + i.vs_TEXCOORD5.xyz;
				u_xlat10_1.xyz = tex2D(_BumpMap, i.vs_TEXCOORD7.xy).xyz;
				u_xlat16_6.xyz = u_xlat10_1.xyz * float3(2.0, 2.0, 2.0) + float3(-1.0, -1.0, -1.0);
				u_xlat16_6.xyz = u_xlat16_6.xyz * float3(_Bumpset, _Bumpset, _Bumpset) + u_xlat0.xyz;
				u_xlat10_0.xyz = texCUBE(_Cube, u_xlat16_6.xyz).xyz;
				u_xlat16_2.xyz = u_xlat10_0.xyz * _CubeColor.xyz + u_xlat16_2.xyz;
				u_xlat10_0.x = tex2D(_DissolveMap, i.vs_TEXCOORD0.xy).x;
				u_xlat16_26 = _LineWidth * _DissolveVal + _DissolveVal;
				u_xlat16_26 = u_xlat10_0.x + (-u_xlat16_26);
				u_xlat16_26 = u_xlat16_26 + 1.0;
				u_xlati0 = int(u_xlat16_26);
				u_xlati0 = (-u_xlati0) + 1;
				u_xlat16_26 = float(u_xlati0);
				u_xlat0.xyz = float3(u_xlat16_26, u_xlat16_26, u_xlat16_26) * _LineColor.xyz + u_xlat16_2.xyz;
				u_xlat0.xyz = u_xlat0.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				u_xlat1.x = i.vs_TEXCOORD4.x;
				u_xlat1.y = i.vs_TEXCOORD4.y + _BgRimheight;
				u_xlat10_24 = tex2D(_BgRimTex, u_xlat1.xy).x;
				u_xlat0.xyz = u_xlat0.xyz * float3(u_xlat10_24, u_xlat10_24, u_xlat10_24) + u_xlat16_5.xyz;
				result.xyz = u_xlat0.xyz;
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
				float vs_TEXCOORD3 : TEXCOORD3;
				float3 vs_TEXCOORD1 : TEXCOORD1;
				float3 vs_TEXCOORD2 : TEXCOORD2;
				float3 vs_TEXCOORD4 : TEXCOORD4;
				float3 vs_TEXCOORD5 : TEXCOORD5;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			float4 _DissolveMap_ST;
			float4 u_xlat1;
			float2 u_xlat16_2;
			float u_xlat3;
			float u_xlat9;
			float4 _TintColor;
			float _ColorStrength;
			float4 _BRDFColor;
			float4 _RimColor;
			float4 _DamageRimColor;
			float4 _OutRimColor;
			float _BgRimheight;
			float4 _LineColor;
			float _LineWidth;
			float _DissolveVal;
			float _Dimmed;
			sampler2D _MainTex;
			sampler2D _ThidTex;
			sampler2D _DissolveMap;
			sampler2D _BRDFTex;
			sampler2D _BgRimTex;
			sampler2D _RimTex;
			float4 u_xlat0;
			float3 u_xlat10_0;
			float3 u_xlat16_1;
			float3 u_xlat2;
			float3 u_xlat10_2;
			float3 u_xlat10_3;
			float3 u_xlat16_4;
			float3 u_xlat5;
			float3 u_xlat10_5;
			float u_xlat10_15;
			int u_xlati15;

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
				u_xlat16_2.xy = i.in_TEXCOORD0.xy * _DissolveMap_ST.xy + _DissolveMap_ST.zw;
				o.vs_TEXCOORD0.xy = u_xlat16_2.xy;
				u_xlat0.x = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[0].xyz);
				u_xlat0.y = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[1].xyz);
				u_xlat0.z = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[2].xyz);
				u_xlat9 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat9 = rsqrt(u_xlat9);
				o.vs_TEXCOORD5.xyz = float3(u_xlat9, u_xlat9, u_xlat9) * u_xlat0.xyz;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_1.xyz = _TintColor.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
				u_xlat16_1.xyz = u_xlat10_0.xyz * u_xlat16_1.xyz;
				u_xlat0.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat0.x = rsqrt(u_xlat0.x);
				u_xlat0.xyz = u_xlat0.xxx * i.vs_NORMAL0.xyz;
				u_xlat0.x = dot(u_xlat0.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat5.x = u_xlat0.x * 0.5 + 0.49000001;
				u_xlat10_5.xyz = tex2D(_BRDFTex, u_xlat5.xx).xyz;
				u_xlat2.xyz = (-_BRDFColor.xyz) + float3(1.0, 1.0, 1.0);
				u_xlat5.xyz = u_xlat10_5.xyz * u_xlat2.xyz + _BRDFColor.xyz;
				u_xlat5.xyz = u_xlat5.xyz + float3(-1.0, -1.0, -1.0);
				u_xlat10_2.x = tex2D(_ThidTex, i.vs_TEXCOORD0.xy).x;
				u_xlat5.xyz = u_xlat10_2.xxx * u_xlat5.xyz + float3(1.0, 1.0, 1.0);
				u_xlat5.xyz = u_xlat5.xyz * u_xlat16_1.xyz;
				u_xlat5.xyz = clamp(u_xlat5.xyz, 0.0, 1.0);
				u_xlat10_2.xyz = tex2D(_RimTex, u_xlat0.xx).xyz;
				u_xlat0.x = u_xlat0.x + -0.5;
				u_xlat10_3.xyz = tex2D(_RimTex, u_xlat0.xx).xyz;
				u_xlat16_1.xyz = u_xlat10_3.xyz * _DamageRimColor.xyz;
				u_xlat16_4.xyz = u_xlat10_3.xyz * _RimColor.xyz;
				u_xlat16_1.xyz = u_xlat10_2.xyz * _OutRimColor.xyz + u_xlat16_1.xyz;
				u_xlat0.xyz = u_xlat5.xyz + u_xlat16_1.xyz;
				u_xlat10_15 = tex2D(_DissolveMap, i.vs_TEXCOORD0.xy).x;
				u_xlat16_1.x = _LineWidth * _DissolveVal + _DissolveVal;
				u_xlat16_1.x = u_xlat10_15 + (-u_xlat16_1.x);
				u_xlat16_1.x = u_xlat16_1.x + 1.0;
				u_xlati15 = int(u_xlat16_1.x);
				u_xlati15 = (-u_xlati15) + 1;
				u_xlat16_1.x = float(u_xlati15);
				u_xlat0.xyz = u_xlat16_1.xxx * _LineColor.xyz + u_xlat0.xyz;
				u_xlat0.xyz = u_xlat0.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				u_xlat2.x = i.vs_TEXCOORD4.x;
				u_xlat2.y = i.vs_TEXCOORD4.y + _BgRimheight;
				u_xlat10_15 = tex2D(_BgRimTex, u_xlat2.xy).x;
				u_xlat0.xyz = u_xlat0.xyz * float3(u_xlat10_15, u_xlat10_15, u_xlat10_15) + u_xlat16_4.xyz;
				result.xyz = u_xlat0.xyz;
				result.w = 1.0;
				return result;
			}

			ENDCG
		}
	}
}
