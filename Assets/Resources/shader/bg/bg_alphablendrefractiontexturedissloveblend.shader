Shader "UP/01_Bg_AlphablendRefractionTextureDissolveBlend"
{
	Properties
	{
		_TintColor ("Main Color", Color) = (1,1,1,1)
		_MainTex ("Base Texture (RGB)", 2D) = "white" {}
		_SubTex ("Base Texture (RGB)", 2D) = "white" {}
		_Blend ("Blend", Range(0, 1)) = 1
		_DissolveMap ("Dissolve Texture", 2D) = "white" {}
		_Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
	}
	SubShader
	{
		Tags { "QUEUE" = "Geometry-10" "RenderType" = "Opaque" }
		Pass
		{
			Tags { "QUEUE" = "Geometry-10" "RenderType" = "Opaque" }

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 in_POSITION0 : POSITION;
				float4 in_COLOR0 : COLOR0;
				float2 in_TEXCOORD0 : TEXCOORD0;
			};

			struct v2f
			{
				float4 vs_COLOR0 : COLOR0;
				float2 vs_TEXCOORD0 : TEXCOORD0;
				float4 vs_POSITION : SV_POSITION;
			};

			float4 _MainTex_ST;
			float4 u_xlat1;
			float _Dimmed;
			sampler2D _MainTex;
			float4 u_xlat0;
			float4 u_xlat10_0;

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
				o.vs_COLOR0 = i.in_COLOR0;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
				u_xlat0 = u_xlat10_0 * i.vs_COLOR0;
				u_xlat0 = u_xlat0 * float4(_Dimmed, _Dimmed, _Dimmed, _Dimmed);
				result = u_xlat0;
				return result;
			}

			ENDCG
		}
		Pass
		{
			Tags { "QUEUE" = "Geometry-10" "RenderType" = "Opaque" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 in_POSITION0 : POSITION;
				float4 in_COLOR0 : COLOR0;
				float2 in_TEXCOORD0 : TEXCOORD0;
			};

			struct v2f
			{
				float4 vs_COLOR0 : COLOR0;
				float2 vs_TEXCOORD0 : TEXCOORD0;
				float2 vs_TEXCOORD1 : TEXCOORD1;
				float4 vs_POSITION : SV_POSITION;
			};

			float4 _DissolveMap_ST;
			float4 u_xlat1;
			float _Dimmed;
			float _Blend;
			sampler2D _SubTex;
			sampler2D _DissolveMap;
			float4 u_xlat0;
			float4 u_xlat16_0;
			float4 u_xlat10_0;
			bool u_xlatb0;
			float3 u_xlatb1;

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
				o.vs_COLOR0 = i.in_COLOR0;
				o.vs_TEXCOORD1.xy = i.in_TEXCOORD0.xy * _DissolveMap_ST.xy + _DissolveMap_ST.zw;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0 = tex2D(_DissolveMap, i.vs_TEXCOORD1.xy);
				u_xlat16_0 = u_xlat10_0 + (-float4(_Blend, _Blend, _Blend, _Blend));
				bool4 u_xlatb0 = u_xlat16_0 <  float4(0.0, 0.0, 0.0, 0.0);
				u_xlatb1.x = u_xlatb0.z || u_xlatb0.x;
				u_xlatb1.y = u_xlatb0.w || u_xlatb0.y;
				u_xlatb1.x = u_xlatb1.y || u_xlatb1.x;
				if(((int(u_xlatb1.x) * -1))!=0){discard;}
				u_xlat10_0 = tex2D(_SubTex, i.vs_TEXCOORD0.xy);
				u_xlat0 = u_xlat10_0 * i.vs_COLOR0;
				u_xlat0 = u_xlat0 * float4(_Dimmed, _Dimmed, _Dimmed, _Dimmed);
				result = u_xlat0;
				return result;
			}

			ENDCG
		}
	}
}
