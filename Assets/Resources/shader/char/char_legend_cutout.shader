// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable

Shader "UP_Char/Legend_cutout"
{
	Properties
	{
		[Header(Ambient)] _MainTex ("Ambient Texture (RGB Channel)", 2D) = "white" {}
		_ColorStrength ("Ambient Intensity", Float) = 1
		_TintColor ("Ambient Color", Color) = (1,1,1,1)
		[Header(Legend)] _MaskTex ("Mask Texture (RGB Channel)", 2D) = "white" {}
		_PattenTex ("Patten Texture (RGB Channel)", 2D) = "black" {}
		_LegendColor ("Legend Color", Color) = (1,1,1,1)
		_LegendColorStrength ("Color Intensity", Float) = 2
		_Refraction ("Refraction", 2D) = "bump" {}
		_RefractionIntensity ("Refraction Intensity", Range(0, 1)) = 0.2
		_DispScrollSpeedX ("Map Scroll Speed X", Float) = 0
		_DispScrollSpeedY ("Map Scroll Speed Y", Float) = 0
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
		[Header(BRDF and Alpha)] _ThidTex ("Body,Alpha Texture (RG Channel)", 2D) = "white" {}
		_Cutoff ("Alpha Cutout", Range(0, 1)) = 0.5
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
				float2 vs_TEXCOORD5 : TEXCOORD5;
				float2 vs_TEXCOORD6 : TEXCOORD6;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			float _DispScrollSpeedX;
			float _DispScrollSpeedY;
			float4 _PattenTex_ST;
			float4 _Refraction_ST;
			float4 u_xlat1;
			bool u_xlatb4;
			float4 _TintColor;
			float _ColorStrength;
			float4 _LegendColor;
			float _LegendColorStrength;
			float _RefractionIntensity;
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
			float _Cutoff;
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
			sampler2D _Refraction;
			sampler2D _MaskTex;
			sampler2D _PattenTex;
			float4 u_xlat0;
			float3 u_xlat10_0;
			float3 u_xlat16_1;
			float3 u_xlat2;
			float3 u_xlat10_2;
			float3 u_xlat16_3;
			float3 u_xlat4;
			float3 u_xlat16_5;
			float u_xlat6;
			float2 u_xlat6_2;
			float3 u_xlat10_6;
			float u_xlatb6;
			float u_xlat10;
			float3 u_xlat10_10;
			float u_xlat18;
			float u_xlat16_19;
			float u_xlat20;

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
				u_xlat0.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
				bool2 u_xlatb4 = u_xlat0.xy >=  -u_xlat0.xy;
				u_xlat4.x = (u_xlatb4.x) ? float(1.0) : float(-1.0);
				u_xlat4.y = (u_xlatb4.y) ? float(1.0) : float(-1.0);
				u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
				u_xlat0.xy = frac(u_xlat0.xy);
				u_xlat1.xy = i.in_TEXCOORD0.xy * _Refraction_ST.xy + _Refraction_ST.zw;
				o.vs_TEXCOORD5.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
				o.vs_TEXCOORD6.xy = i.in_TEXCOORD0.xy * _PattenTex_ST.xy + _PattenTex_ST.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xy = tex2D(_ThidTex, i.vs_TEXCOORD0.xy).xy;
				u_xlat16_1.x = u_xlat10_0.y + (-_Cutoff);
				u_xlatb6 = u_xlat16_1.x<0.0;
				if(((int(u_xlatb6) * -1))!=0){discard;}
				u_xlat10_6.xy = tex2D(_Refraction, i.vs_TEXCOORD5.xy).xy;
				u_xlat6_2.xy = u_xlat10_6.xy * float2(_RefractionIntensity, _RefractionIntensity) + i.vs_TEXCOORD6.xy;
				u_xlat10_6.xyz = tex2D(_PattenTex, u_xlat6_2.xy).xyz;
				u_xlat10_2.xyz = tex2D(_MaskTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_1.xyz = u_xlat10_6.xyz * u_xlat10_2.xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz * _LegendColor.xyz;
				u_xlat10_6.xyz = tex2D(_SpecTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_3.xyz = u_xlat10_6.xxx * _EmiColorR.xyz;
				u_xlat16_3.xyz = u_xlat16_3.xyz * float3(_EmiValR, _EmiValR, _EmiValR);
				u_xlat16_1.xyz = u_xlat16_1.xyz * float3(_LegendColorStrength, _LegendColorStrength, _LegendColorStrength) + u_xlat16_3.xyz;
				u_xlat16_3.xyz = u_xlat10_6.yyy * _EmiColorG.xyz;
				u_xlat16_1.xyz = u_xlat16_3.xyz * float3(_EmiValG, _EmiValG, _EmiValG) + u_xlat16_1.xyz;
				u_xlat16_3.xyz = u_xlat10_6.zzz * _EmiColorB.xyz;
				u_xlat16_1.xyz = u_xlat16_3.xyz * float3(_EmiValB, _EmiValB, _EmiValB) + u_xlat16_1.xyz;
				u_xlat10_2.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_3.xyz = _TintColor.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
				u_xlat16_1.xyz = u_xlat10_2.xyz * u_xlat16_3.xyz + u_xlat16_1.xyz;
				u_xlat2.xyz = (-_BRDFColor.xyz) + float3(1.0, 1.0, 1.0);
				u_xlat20 = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat20 = rsqrt(u_xlat20);
				u_xlat4.xyz = float3(u_xlat20, u_xlat20, u_xlat20) * i.vs_NORMAL0.xyz;
				u_xlat4.x = dot(u_xlat4.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
				u_xlat10 = u_xlat4.x * 0.5 + 0.49000001;
				u_xlat10_10.xyz = tex2D(_BRDFTex, float2(u_xlat10, u_xlat10)).xyz;
				u_xlat2.xyz = u_xlat10_10.xyz * u_xlat2.xyz + _BRDFColor.xyz;
				u_xlat16_3.xyz = u_xlat2.xyz + float3(-1.0, -1.0, -1.0);
				u_xlat16_3.xyz = u_xlat10_0.xxx * u_xlat16_3.xyz + float3(1.0, 1.0, 1.0);
				u_xlat16_1.xyz = u_xlat16_1.xyz * u_xlat16_3.xyz;
				u_xlat2.x = i.vs_TEXCOORD4.x;
				u_xlat2.y = i.vs_TEXCOORD4.y + _BgRimheight;
				u_xlat10_0.x = tex2D(_BgRimTex, u_xlat2.xy).x;
				u_xlat16_1.xyz = u_xlat10_0.xxx * u_xlat16_1.xyz;
				u_xlat16_1.xyz = clamp(u_xlat16_1.xyz, 0.0, 1.0);
				u_xlat0.x = log2(u_xlat4.x);
				u_xlat16_19 = u_xlat10_6.y * 128.0;
				u_xlat0.x = u_xlat0.x * u_xlat16_19;
				u_xlat0.x = exp2(u_xlat0.x);
				u_xlat0.x = u_xlat10_6.x * u_xlat0.x;
				u_xlat0.x = u_xlat0.x * _Fresnel;
				u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
				u_xlat16_1.xyz = u_xlat0.xxx * _SpecularColor.xyz + u_xlat16_1.xyz;
				u_xlat10_0.x = tex2D(_AnisoDirection, i.vs_TEXCOORD0.xy).x;
				u_xlat0.xyz = i.vs_NORMAL0.xyz * float3(u_xlat20, u_xlat20, u_xlat20) + u_xlat10_0.xxx;
				u_xlat0.x = dot(u_xlat0.xyz, i.vs_TEXCOORD2.xyz);
				u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
				u_xlat16_3.x = u_xlat0.x + _AnisoOffset;
				u_xlat16_3.x = u_xlat16_3.x * _AnisoTick;
				u_xlat16_3.x = u_xlat16_3.x * 180.0;
				u_xlat16_3.x = sin(u_xlat16_3.x);
				u_xlat16_3.x = max(u_xlat16_3.x, 0.0);
				u_xlat16_3.x = log2(u_xlat16_3.x);
				u_xlat16_19 = u_xlat16_19 * u_xlat16_3.x;
				u_xlat16_19 = exp2(u_xlat16_19);
				u_xlat16_19 = u_xlat10_6.z * u_xlat16_19;
				u_xlat16_19 = u_xlat16_19 * _Fresnel;
				u_xlat16_19 = clamp(u_xlat16_19, 0.0, 1.0);
				u_xlat16_1.xyz = float3(u_xlat16_19, u_xlat16_19, u_xlat16_19) * _HairSpecularColor.xyz + u_xlat16_1.xyz;
				u_xlat10_0.xyz = tex2D(_RimTex, u_xlat4.xx).xyz;
				u_xlat18 = u_xlat4.x + -0.5;
				u_xlat10_2.xyz = tex2D(_RimTex, float2(u_xlat18, u_xlat18)).xyz;
				u_xlat16_3.xyz = u_xlat10_2.xyz * _DamageRimColor.xyz;
				u_xlat16_5.xyz = u_xlat10_2.xyz * _RimColor.xyz;
				u_xlat16_3.xyz = u_xlat10_0.xyz * _OutRimColor.xyz + u_xlat16_3.xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz + u_xlat16_3.xyz;
				result.xyz = u_xlat16_1.xyz * float3(_Dimmed, _Dimmed, _Dimmed) + u_xlat16_5.xyz;
				result.w = 1.0;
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
				u_xlat16_0.x = (-_ShadowlengthX);
				u_xlat16_0.y = 1.0;
				u_xlat16_0.z = _ShadowlengthY;
				u_xlat16_6 = dot(u_xlat16_0.xyyz, u_xlat16_0.xyyz);
				u_xlat16_6 = rsqrt(u_xlat16_6);
				u_xlat16_0.xyz = float3(u_xlat16_6, u_xlat16_6, u_xlat16_6) * u_xlat16_0.xyz;
				u_xlat1.xyz = i.in_POSITION0.yyy * unity_ObjectToWorld_t[1].xyz;
				u_xlat1.xyz = unity_ObjectToWorld_t[0].xyz * i.in_POSITION0.xxx + u_xlat1.xyz;
				u_xlat1.xyz = unity_ObjectToWorld_t[2].xyz * i.in_POSITION0.zzz + u_xlat1.xyz;
				u_xlat1.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat1.xyz;
				u_xlat3 = u_xlat1.y + (-_Shadowheight);
				u_xlat3 = u_xlat3 / u_xlat16_0.y;
				u_xlat1.xy = (-u_xlat16_0.xz) * float2(u_xlat3, u_xlat3) + u_xlat1.xz;
				u_xlat0 = unity_MatrixVP_t[1] * float4(_Shadowheight, _Shadowheight, _Shadowheight, _Shadowheight);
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
				float2 vs_TEXCOORD3 : TEXCOORD3;
				float3 vs_TEXCOORD1 : TEXCOORD1;
				float3 vs_TEXCOORD2 : TEXCOORD2;
				float2 vs_TEXCOORD4 : TEXCOORD4;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			float _DispScrollSpeedX;
			float _DispScrollSpeedY;
			float4 _PattenTex_ST;
			float4 _Refraction_ST;
			float4 u_xlat1;
			bool u_xlatb4;
			float u_xlat6;
			float4 _TintColor;
			float _ColorStrength;
			float4 _LegendColor;
			float _LegendColorStrength;
			float _RefractionIntensity;
			float4 _BRDFColor;
			float _Cutoff;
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
			sampler2D _Refraction;
			sampler2D _MaskTex;
			sampler2D _PattenTex;
			float4 u_xlat0;
			float2 u_xlat10_0;
			float3 u_xlat16_1;
			float3 u_xlat2;
			float3 u_xlat10_2;
			float3 u_xlat16_3;
			float3 u_xlat4;
			float3 u_xlat10_4;
			float3 u_xlat5;
			float3 u_xlat10_5;
			float u_xlatb5;
			float u_xlat10;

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
				u_xlat0.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
				bool2 u_xlatb4 = u_xlat0.xy >=  -u_xlat0.xy;
				u_xlat4.x = (u_xlatb4.x) ? float(1.0) : float(-1.0);
				u_xlat4.y = (u_xlatb4.y) ? float(1.0) : float(-1.0);
				u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
				u_xlat0.xy = frac(u_xlat0.xy);
				u_xlat1.xy = i.in_TEXCOORD0.xy * _Refraction_ST.xy + _Refraction_ST.zw;
				o.vs_TEXCOORD3.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
				u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
				u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
				u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
				u_xlat6 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat6 = rsqrt(u_xlat6);
				o.vs_TEXCOORD1.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * u_xlat0.xyz;
				o.vs_TEXCOORD4.xy = i.in_TEXCOORD0.xy * _PattenTex_ST.xy + _PattenTex_ST.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xy = tex2D(_ThidTex, i.vs_TEXCOORD0.xy).xy;
				u_xlat16_1.x = u_xlat10_0.y + (-_Cutoff);
				u_xlatb5 = u_xlat16_1.x<0.0;
				if(((int(u_xlatb5) * -1))!=0){discard;}
				u_xlat10_5.xy = tex2D(_Refraction, i.vs_TEXCOORD3.xy).xy;
				u_xlat5.xy = u_xlat10_5.xy * float2(_RefractionIntensity, _RefractionIntensity) + i.vs_TEXCOORD4.xy;
				u_xlat10_5.xyz = tex2D(_PattenTex, u_xlat5.xy).xyz;
				u_xlat10_2.xyz = tex2D(_MaskTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_1.xyz = u_xlat10_5.xyz * u_xlat10_2.xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz * _LegendColor.xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz * float3(_LegendColorStrength, _LegendColorStrength, _LegendColorStrength);
				u_xlat10_5.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_3.xyz = _TintColor.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
				u_xlat16_1.xyz = u_xlat10_5.xyz * u_xlat16_3.xyz + u_xlat16_1.xyz;
				u_xlat5.x = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat5.x = rsqrt(u_xlat5.x);
				u_xlat5.xyz = u_xlat5.xxx * i.vs_NORMAL0.xyz;
				u_xlat5.x = dot(u_xlat5.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat10 = u_xlat5.x * 0.5 + 0.49000001;
				u_xlat10_2.xyz = tex2D(_BRDFTex, float2(u_xlat10, u_xlat10)).xyz;
				u_xlat4.xyz = (-_BRDFColor.xyz) + float3(1.0, 1.0, 1.0);
				u_xlat2.xyz = u_xlat10_2.xyz * u_xlat4.xyz + _BRDFColor.xyz;
				u_xlat2.xyz = u_xlat2.xyz + float3(-1.0, -1.0, -1.0);
				u_xlat0.xzw = u_xlat10_0.xxx * u_xlat2.xyz + float3(1.0, 1.0, 1.0);
				u_xlat0.xzw = u_xlat0.xzw * u_xlat16_1.xyz;
				u_xlat2.x = i.vs_TEXCOORD2.x;
				u_xlat2.y = i.vs_TEXCOORD2.y + _BgRimheight;
				u_xlat10_2.x = tex2D(_BgRimTex, u_xlat2.xy).x;
				u_xlat0.xzw = u_xlat0.xzw * u_xlat10_2.xxx;
				u_xlat0.xzw = clamp(u_xlat0.xzw, 0.0, 1.0);
				u_xlat10_2.xyz = tex2D(_RimTex, u_xlat5.xx).xyz;
				u_xlat5.x = u_xlat5.x + -0.5;
				u_xlat10_4.xyz = tex2D(_RimTex, u_xlat5.xx).xyz;
				u_xlat16_1.xyz = u_xlat10_4.xyz * _DamageRimColor.xyz;
				u_xlat16_3.xyz = u_xlat10_4.xyz * _RimColor.xyz;
				u_xlat16_1.xyz = u_xlat10_2.xyz * _OutRimColor.xyz + u_xlat16_1.xyz;
				u_xlat0.xyz = u_xlat0.xzw + u_xlat16_1.xyz;
				u_xlat16_1.xyz = u_xlat0.xyz * _TintColor.xyz;
				result.xyz = u_xlat16_1.xyz * float3(_Dimmed, _Dimmed, _Dimmed) + u_xlat16_3.xyz;
				result.w = 1.0;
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
				float2 vs_TEXCOORD5 : TEXCOORD5;
				float2 vs_TEXCOORD6 : TEXCOORD6;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			float _DispScrollSpeedX;
			float _DispScrollSpeedY;
			float4 _PattenTex_ST;
			float4 _Refraction_ST;
			float4 u_xlat1;
			bool u_xlatb4;
			float4 _TintColor;
			float _ColorStrength;
			float4 _LegendColor;
			float _LegendColorStrength;
			float _RefractionIntensity;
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
			float _Cutoff;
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
			sampler2D _Refraction;
			sampler2D _MaskTex;
			sampler2D _PattenTex;
			float4 u_xlat0;
			float3 u_xlat10_0;
			float3 u_xlat16_1;
			float3 u_xlat2;
			float3 u_xlat10_2;
			float3 u_xlat16_3;
			float3 u_xlat4;
			float3 u_xlat16_5;
			float2 u_xlat6_2;
			float u_xlat6;
			float3 u_xlat10_6;
			float u_xlatb6;
			float u_xlat10;
			float3 u_xlat10_10;
			float u_xlat18;
			float u_xlat16_19;
			float u_xlat20;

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
				u_xlat0.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
				bool2 u_xlatb4 = u_xlat0.xy >=  -u_xlat0.xy;
				u_xlat4.x = (u_xlatb4.x) ? float(1.0) : float(-1.0);
				u_xlat4.y = (u_xlatb4.y) ? float(1.0) : float(-1.0);
				u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
				u_xlat0.xy = frac(u_xlat0.xy);
				u_xlat1.xy = i.in_TEXCOORD0.xy * _Refraction_ST.xy + _Refraction_ST.zw;
				o.vs_TEXCOORD5.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
				o.vs_TEXCOORD6.xy = i.in_TEXCOORD0.xy * _PattenTex_ST.xy + _PattenTex_ST.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xy = tex2D(_ThidTex, i.vs_TEXCOORD0.xy).xy;
				u_xlat16_1.x = u_xlat10_0.y + (-_Cutoff);
				u_xlatb6 = u_xlat16_1.x<0.0;
				if(((int(u_xlatb6) * -1))!=0){discard;}
				u_xlat10_6.xy = tex2D(_Refraction, i.vs_TEXCOORD5.xy).xy;
				u_xlat6_2.xy = u_xlat10_6.xy * float2(_RefractionIntensity, _RefractionIntensity) + i.vs_TEXCOORD6.xy;
				u_xlat10_6.xyz = tex2D(_PattenTex, u_xlat6_2.xy).xyz;
				u_xlat10_2.xyz = tex2D(_MaskTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_1.xyz = u_xlat10_6.xyz * u_xlat10_2.xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz * _LegendColor.xyz;
				u_xlat10_6.xyz = tex2D(_SpecTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_3.xyz = u_xlat10_6.xxx * _EmiColorR.xyz;
				u_xlat16_3.xyz = u_xlat16_3.xyz * float3(_EmiValR, _EmiValR, _EmiValR);
				u_xlat16_1.xyz = u_xlat16_1.xyz * float3(_LegendColorStrength, _LegendColorStrength, _LegendColorStrength) + u_xlat16_3.xyz;
				u_xlat16_3.xyz = u_xlat10_6.yyy * _EmiColorG.xyz;
				u_xlat16_1.xyz = u_xlat16_3.xyz * float3(_EmiValG, _EmiValG, _EmiValG) + u_xlat16_1.xyz;
				u_xlat16_3.xyz = u_xlat10_6.zzz * _EmiColorB.xyz;
				u_xlat16_1.xyz = u_xlat16_3.xyz * float3(_EmiValB, _EmiValB, _EmiValB) + u_xlat16_1.xyz;
				u_xlat10_2.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_3.xyz = _TintColor.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
				u_xlat16_1.xyz = u_xlat10_2.xyz * u_xlat16_3.xyz + u_xlat16_1.xyz;
				u_xlat2.xyz = (-_BRDFColor.xyz) + float3(1.0, 1.0, 1.0);
				u_xlat20 = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat20 = rsqrt(u_xlat20);
				u_xlat4.xyz = float3(u_xlat20, u_xlat20, u_xlat20) * i.vs_NORMAL0.xyz;
				u_xlat4.x = dot(u_xlat4.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
				u_xlat10 = u_xlat4.x * 0.5 + 0.49000001;
				u_xlat10_10.xyz = tex2D(_BRDFTex, float2(u_xlat10, u_xlat10)).xyz;
				u_xlat2.xyz = u_xlat10_10.xyz * u_xlat2.xyz + _BRDFColor.xyz;
				u_xlat16_3.xyz = u_xlat2.xyz + float3(-1.0, -1.0, -1.0);
				u_xlat16_3.xyz = u_xlat10_0.xxx * u_xlat16_3.xyz + float3(1.0, 1.0, 1.0);
				u_xlat16_1.xyz = u_xlat16_1.xyz * u_xlat16_3.xyz;
				u_xlat2.x = i.vs_TEXCOORD4.x;
				u_xlat2.y = i.vs_TEXCOORD4.y + _BgRimheight;
				u_xlat10_0.x = tex2D(_BgRimTex, u_xlat2.xy).x;
				u_xlat16_1.xyz = u_xlat10_0.xxx * u_xlat16_1.xyz;
				u_xlat16_1.xyz = clamp(u_xlat16_1.xyz, 0.0, 1.0);
				u_xlat0.x = log2(u_xlat4.x);
				u_xlat16_19 = u_xlat10_6.y * 128.0;
				u_xlat0.x = u_xlat0.x * u_xlat16_19;
				u_xlat0.x = exp2(u_xlat0.x);
				u_xlat0.x = u_xlat10_6.x * u_xlat0.x;
				u_xlat0.x = u_xlat0.x * _Fresnel;
				u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
				u_xlat16_1.xyz = u_xlat0.xxx * _SpecularColor.xyz + u_xlat16_1.xyz;
				u_xlat10_0.x = tex2D(_AnisoDirection, i.vs_TEXCOORD0.xy).x;
				u_xlat0.xyz = i.vs_NORMAL0.xyz * float3(u_xlat20, u_xlat20, u_xlat20) + u_xlat10_0.xxx;
				u_xlat0.x = dot(u_xlat0.xyz, i.vs_TEXCOORD2.xyz);
				u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
				u_xlat16_3.x = u_xlat0.x + _AnisoOffset;
				u_xlat16_3.x = u_xlat16_3.x * _AnisoTick;
				u_xlat16_3.x = u_xlat16_3.x * 180.0;
				u_xlat16_3.x = sin(u_xlat16_3.x);
				u_xlat16_3.x = max(u_xlat16_3.x, 0.0);
				u_xlat16_3.x = log2(u_xlat16_3.x);
				u_xlat16_19 = u_xlat16_19 * u_xlat16_3.x;
				u_xlat16_19 = exp2(u_xlat16_19);
				u_xlat16_19 = u_xlat10_6.z * u_xlat16_19;
				u_xlat16_19 = u_xlat16_19 * _Fresnel;
				u_xlat16_19 = clamp(u_xlat16_19, 0.0, 1.0);
				u_xlat16_1.xyz = float3(u_xlat16_19, u_xlat16_19, u_xlat16_19) * _HairSpecularColor.xyz + u_xlat16_1.xyz;
				u_xlat10_0.xyz = tex2D(_RimTex, u_xlat4.xx).xyz;
				u_xlat18 = u_xlat4.x + -0.5;
				u_xlat10_2.xyz = tex2D(_RimTex, float2(u_xlat18, u_xlat18)).xyz;
				u_xlat16_3.xyz = u_xlat10_2.xyz * _DamageRimColor.xyz;
				u_xlat16_5.xyz = u_xlat10_2.xyz * _RimColor.xyz;
				u_xlat16_3.xyz = u_xlat10_0.xyz * _OutRimColor.xyz + u_xlat16_3.xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz + u_xlat16_3.xyz;
				result.xyz = u_xlat16_1.xyz * float3(_Dimmed, _Dimmed, _Dimmed) + u_xlat16_5.xyz;
				result.w = 1.0;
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
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float2 vs_TEXCOORD2 : TEXCOORD2;
				float4 vs_POSITION : SV_POSITION;
			};

			float _DispScrollSpeedX;
			float _DispScrollSpeedY;
			float4 _PattenTex_ST;
			float4 _Refraction_ST;
			float4 u_xlat1;
			float4 u_xlat2;
			float u_xlatb3;
			float2 u_xlat6;
			bool u_xlatb6;
			float4 _TintColor;
			float4 _LegendColor;
			float _LegendColorStrength;
			float _RefractionIntensity;
			float _Cutoff;
			float _Dimmed;
			sampler2D _MainTex;
			sampler2D _ThidTex;
			sampler2D _Refraction;
			sampler2D _MaskTex;
			sampler2D _PattenTex;
			float3 u_xlat0;
			float3 u_xlat10_0;
			float u_xlatb0;
			float3 u_xlat16_1;
			float3 u_xlat10_2;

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
				u_xlat0.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
				bool2 u_xlatb6 = u_xlat0.xy >=  -u_xlat0.xy;
				u_xlat6.x = (u_xlatb6.x) ? float(1.0) : float(-1.0);
				u_xlat6.y = (u_xlatb6.y) ? float(1.0) : float(-1.0);
				u_xlat0.xy = u_xlat6.xy * u_xlat0.xy;
				u_xlat0.xy = frac(u_xlat0.xy);
				u_xlat1.xy = i.in_TEXCOORD0.xy * _Refraction_ST.xy + _Refraction_ST.zw;
				o.vs_TEXCOORD1.xy = u_xlat6.xy * u_xlat0.xy + u_xlat1.xy;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				o.vs_TEXCOORD2.xy = i.in_TEXCOORD0.xy * _PattenTex_ST.xy + _PattenTex_ST.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.x = tex2D(_ThidTex, i.vs_TEXCOORD0.xy).y;
				u_xlat16_1.x = u_xlat10_0.x + (-_Cutoff);
				u_xlatb0 = u_xlat16_1.x<0.0;
				if(((int(u_xlatb0) * -1))!=0){discard;}
				u_xlat10_0.xy = tex2D(_Refraction, i.vs_TEXCOORD1.xy).xy;
				u_xlat0.xy = u_xlat10_0.xy * float2(_RefractionIntensity, _RefractionIntensity) + i.vs_TEXCOORD2.xy;
				u_xlat10_0.xyz = tex2D(_PattenTex, u_xlat0.xy).xyz;
				u_xlat10_2.xyz = tex2D(_MaskTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_1.xyz = u_xlat10_0.xyz * u_xlat10_2.xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz * _LegendColor.xyz;
				u_xlat10_0.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz * float3(_LegendColorStrength, _LegendColorStrength, _LegendColorStrength) + u_xlat10_0.xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz * _TintColor.xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				result.xyz = u_xlat16_1.xyz * float3(0.5, 0.800000012, 0.699999988);
				result.w = 1.0;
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
				u_xlat16_0.x = (-_ShadowlengthX);
				u_xlat16_0.y = 1.0;
				u_xlat16_0.z = _ShadowlengthY;
				u_xlat16_6 = dot(u_xlat16_0.xyyz, u_xlat16_0.xyyz);
				u_xlat16_6 = rsqrt(u_xlat16_6);
				u_xlat16_0.xyz = float3(u_xlat16_6, u_xlat16_6, u_xlat16_6) * u_xlat16_0.xyz;
				u_xlat1.xyz = i.in_POSITION0.yyy * unity_ObjectToWorld_t[1].xyz;
				u_xlat1.xyz = unity_ObjectToWorld_t[0].xyz * i.in_POSITION0.xxx + u_xlat1.xyz;
				u_xlat1.xyz = unity_ObjectToWorld_t[2].xyz * i.in_POSITION0.zzz + u_xlat1.xyz;
				u_xlat1.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat1.xyz;
				u_xlat3 = u_xlat1.y + (-_Shadowheight);
				u_xlat3 = u_xlat3 / u_xlat16_0.y;
				u_xlat1.xy = (-u_xlat16_0.xz) * float2(u_xlat3, u_xlat3) + u_xlat1.xz;
				u_xlat0 = unity_MatrixVP_t[1] * float4(_Shadowheight, _Shadowheight, _Shadowheight, _Shadowheight);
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
