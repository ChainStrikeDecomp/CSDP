// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable
// Upgrade NOTE: commented out 'float4 unity_LightmapST', a built-in variable
// Upgrade NOTE: commented out 'sampler2D unity_Lightmap', a built-in variable
// Upgrade NOTE: replaced tex2D unity_Lightmap with UNITY_SAMPLE_TEX2D

Shader "UP/01_Bg_Specular_BRDF"
{
	Properties
	{
		[Header(Ambient)] _MainTex ("Ambient Texture (RGB Channel)", 2D) = "white" {}
		_ColorStrength ("Ambient Intensity", Float) = 1
		_TintColor ("Ambient Color", Color) = (1,1,1,1)
		[Header(Specular)] _SpecTex ("Spec,Gloss,Aniso Texture (RGB Channel)", 2D) = "white" {}
		_Fresnel ("Fresnel Value", Float) = 1
		_SpecularColor ("Specular Color", Color) = (0,0,0,0)
		_SpecOffsetX ("Specular Offset X", Float) = 0
		_SpecOffsetY ("Specular Offset Y", Float) = 0
		_AnisoOffset ("Anisotropic Offset", Range(-1, 1)) = 0
		_AnisoTick ("Anisotropic Thickness", Range(0.008, 0.03)) = 0.008
		_HairSpecularColor ("Anisotropic Color", Color) = (0,0,0,0)
		[Header(BRDF)] _ThidTex ("BRDF Texture (Gray)", 2D) = "white" {}
		_BRDFTex ("BRDF (Gray)", 2D) = "white" {}
		_BRDFColor ("BRDF Color", Color) = (1,1,1,1)
		[Header(Rim)] _RimTex ("Rim Texture (Gray)", 2D) = "black" {}
		_OutRimColor ("Rim Color", Color) = (0.5,0.5,0.5,1)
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
			#pragma multi_compile LIGHTMAP_ON LIGHTMAP_OFF

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 in_POSITION0 : POSITION;
				float3 in_NORMAL0 : NORMAL0;
				float2 in_TEXCOORD0 : TEXCOORD0;
				float2 in_TEXCOORD1 : TEXCOORD1;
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
				float2 vs_TEXCOORD6 : TEXCOORD6;
				float4 vs_POSITION : SV_POSITION;
			};

			// float3 _WorldSpaceCameraPos;
			// float4 unity_LightmapST;
			float _SpecOffsetX;
			float _SpecOffsetY;
			float3 u_xlat2;
			float u_xlat9;
			float4 _TintColor;
			float _ColorStrength;
			float4 _SpecularColor;
			float4 _HairSpecularColor;
			float _Fresnel;
			float _AnisoOffset;
			float _AnisoTick;
			float4 _BRDFColor;
			float4 _OutRimColor;
			float _Dimmed;
			sampler2D _MainTex;
			sampler2D _SpecTex;
			sampler2D _ThidTex;
			sampler2D _BRDFTex;
			sampler2D _RimTex;
			// sampler2D unity_Lightmap;
			float4 u_xlat0;
			float3 u_xlat16_0;
			float3 u_xlat10_0;
			float4 u_xlat1;
			float3 u_xlat10_2;
			float3 u_xlat10_3;
			float3 u_xlat16_4;
			float3 u_xlat16_5;
			float u_xlat6;
			float3 u_xlat10_6;
			float u_xlat18;
			float u_xlat19;
			float u_xlat16_22;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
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
				u_xlat1.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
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
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				u_xlat1.x = i.in_POSITION0.x + _SpecOffsetX;
				u_xlat1.y = i.in_POSITION0.y + _SpecOffsetY;
				u_xlat1.z = i.in_POSITION0.z;
				u_xlat0.xyz = u_xlat0.xyz + (-u_xlat1.xyz);
				u_xlat9 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat9 = rsqrt(u_xlat9);
				o.vs_TEXCOORD5.xyz = float3(u_xlat9, u_xlat9, u_xlat9) * u_xlat0.xyz;
				o.vs_TEXCOORD6.xy = i.in_TEXCOORD1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat0.xyz = (-_BRDFColor.xyz) + float3(1.0, 1.0, 1.0);
				u_xlat18 = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat18 = rsqrt(u_xlat18);
				u_xlat1.xyz = float3(u_xlat18, u_xlat18, u_xlat18) * i.vs_NORMAL0.xyz;
				u_xlat18 = dot(u_xlat1.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat18 = clamp(u_xlat18, 0.0, 1.0);
				u_xlat19 = u_xlat18 * 0.5 + 0.49000001;
				u_xlat10_2.xyz = tex2D(_RimTex, float2(u_xlat18, u_xlat18)).xyz;
				u_xlat10_3.xyz = tex2D(_BRDFTex, float2(u_xlat19, u_xlat19)).xyz;
				u_xlat0.xyz = u_xlat10_3.xyz * u_xlat0.xyz + _BRDFColor.xyz;
				u_xlat16_4.xyz = u_xlat0.xyz + float3(-1.0, -1.0, -1.0);
				u_xlat10_0.x = tex2D(_ThidTex, i.vs_TEXCOORD0.xy).x;
				u_xlat16_4.xyz = u_xlat10_0.xxx * u_xlat16_4.xyz + float3(1.0, 1.0, 1.0);
				u_xlat10_0.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat10_0.xyz;
				u_xlat16_4.xyz = clamp(u_xlat16_4.xyz, 0.0, 1.0);
				u_xlat0.x = dot(u_xlat1.xyz, i.vs_TEXCOORD5.xyz);
				u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
				u_xlat6 = dot(u_xlat1.xyz, i.vs_TEXCOORD2.xyz);
				u_xlat6 = clamp(u_xlat6, 0.0, 1.0);
				u_xlat16_22 = u_xlat6 + _AnisoOffset;
				u_xlat16_22 = u_xlat16_22 * _AnisoTick;
				u_xlat16_22 = u_xlat16_22 * 180.0;
				u_xlat16_22 = sin(u_xlat16_22);
				u_xlat16_22 = max(u_xlat16_22, 0.0);
				u_xlat16_22 = log2(u_xlat16_22);
				u_xlat0.x = log2(u_xlat0.x);
				u_xlat10_6.xyz = tex2D(_SpecTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_5.x = u_xlat10_6.y * 128.0;
				u_xlat0.x = u_xlat0.x * u_xlat16_5.x;
				u_xlat16_22 = u_xlat16_22 * u_xlat16_5.x;
				u_xlat16_22 = exp2(u_xlat16_22);
				u_xlat16_22 = u_xlat10_6.z * u_xlat16_22;
				u_xlat16_22 = u_xlat16_22 * _Fresnel;
				u_xlat16_22 = clamp(u_xlat16_22, 0.0, 1.0);
				u_xlat0.x = exp2(u_xlat0.x);
				u_xlat0.x = u_xlat10_6.x * u_xlat0.x;
				u_xlat0.x = u_xlat0.x * _Fresnel;
				u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
				u_xlat16_4.xyz = u_xlat0.xxx * _SpecularColor.xyz + u_xlat16_4.xyz;
				u_xlat16_4.xyz = float3(u_xlat16_22, u_xlat16_22, u_xlat16_22) * _HairSpecularColor.xyz + u_xlat16_4.xyz;
				u_xlat16_4.xyz = u_xlat10_2.xyz * _OutRimColor.xyz + u_xlat16_4.xyz;
				u_xlat16_5.xyz = _TintColor.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
				u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat16_5.xyz;
				u_xlat16_0.xyz = UNITY_SAMPLE_TEX2D(unity_Lightmap, i.vs_TEXCOORD6.xy).xyz;
				u_xlat16_5.xyz = u_xlat16_0.xyz * unity_Lightmap_HDR.xxx;
				u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat16_5.xyz;
				result.xyz = u_xlat16_4.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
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
			float4 u_xlat0;
			float4 u_xlat1;
			float4 _TintColor;
			float _Dimmed;
			sampler2D _MainTex;
			// sampler2D unity_Lightmap;
			float3 u_xlat16_0;
			float3 u_xlat10_0;
			float3 u_xlat16_1;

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
				u_xlat16_0.xyz = UNITY_SAMPLE_TEX2D(unity_Lightmap, i.vs_TEXCOORD1.xy).xyz;
				u_xlat16_1.xyz = u_xlat16_0.xyz * unity_Lightmap_HDR.xxx;
				u_xlat10_0.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz * u_xlat10_0.xyz;
				u_xlat16_1.xyz = u_xlat16_1.xyz * _TintColor.xyz;
				result.xyz = u_xlat16_1.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				result.w = 1.0;
				return result;
			}

			ENDCG
		}
	}
}
