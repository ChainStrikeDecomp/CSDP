Shader "UP/01_Bg_nolihgtUV"
{
	Properties
	{
		_TintColor ("Tint Color", Color) = (1,1,1,1)
		_UvTex ("UV (RGB)", 2D) = "white" {}
		_XScrollSpeed ("X Scroll Speed", Float) = 1
		_YScrollSpeed ("Y Scroll Speed", Float) = 1
		_Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
	}
	SubShader
	{
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
		Pass
		{
			Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
			ZWrite Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 in_POSITION0 : POSITION;
				float2 in_TEXCOORD0 : TEXCOORD0;
				float4 in_COLOR0 : COLOR0;
			};

			struct v2f
			{
				float2 vs_TEXCOORD0 : TEXCOORD0;
				float4 vs_COLOR0 : COLOR0;
				float4 vs_POSITION : SV_POSITION;
			};

			float4 _TintColor;
			float _XScrollSpeed;
			float _YScrollSpeed;
			float4 _UvTex_ST;
			float4 u_xlat1;
			float2 u_xlat4;
			bool u_xlatb4;
			float _Dimmed;
			sampler2D _UvTex;
			float4 u_xlat0;
			float3 u_xlat10_0;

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
				u_xlat0.xy = _Time.yy * float2(_XScrollSpeed, _YScrollSpeed);
				bool2 u_xlatb4 = u_xlat0.xy >=  -u_xlat0.xy;
				u_xlat4.x = (u_xlatb4.x) ? float(1.0) : float(-1.0);
				u_xlat4.y = (u_xlatb4.y) ? float(1.0) : float(-1.0);
				u_xlat0.xy = u_xlat4.xy * u_xlat0.xy;
				u_xlat0.xy = frac(u_xlat0.xy);
				u_xlat1.xy = i.in_TEXCOORD0.xy * _UvTex_ST.xy + _UvTex_ST.zw;
				u_xlat0.xy = u_xlat4.xy * u_xlat0.xy + u_xlat1.xy;
				o.vs_TEXCOORD0.xy = u_xlat0.xy;
				o.vs_COLOR0 = i.in_COLOR0 * _TintColor;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xyz = tex2D(_UvTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat0.xyz = u_xlat10_0.xyz * i.vs_COLOR0.xyz;
				result.xyz = u_xlat0.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				result.w = 1.0;
				return result;
			}

			ENDCG
		}
	}
}
