Shader "UP/02_Char_AlphablendRefraction_2pass"
{
	Properties
	{
		[Header(Ambient)] _MainTex ("Ambient Texture (RGB)", 2D) = "white" {}
		_ColorStrength ("Ambient Intensity", Float) = 1
		_TintColor ("Ambient Color", Color) = (1,1,1,1)
		[Header(Alpha)] _AlphaTex ("Alpha Texture (1 Channel)", 2D) = "white" {}
		[Header(Refraction)] _Refraction ("Refraction Texture", 2D) = "bump" {}
		_RefractionIntensity ("Refraction Intensity", Float) = 0.1
		_DispScrollSpeedX ("Map Scroll Speed X", Float) = 0
		_DispScrollSpeedY ("Map Scroll Speed Y", Float) = 0
		[Header(Dont Touch)] _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
	}
	SubShader
	{
		LOD 1000
		Tags { "QUEUE" = "Transparent" "RenderType" = "Opaque" }
		Pass
		{
			LOD 1000
			Tags { "QUEUE" = "Transparent" "RenderType" = "Opaque" }
			ZWrite Off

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

			float4 _TintColor;
			float _ColorStrength;
			float _Dimmed;
			float4 u_xlat1;
			float4 u_xlat16_2;
			sampler2D _MainTex;
			sampler2D _AlphaTex;
			float4 u_xlat0;
			float3 u_xlat10_0;
			float u_xlatb0;
			float u_xlat16_1;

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
				u_xlat0 = i.in_COLOR0 + i.in_COLOR0;
				u_xlat0 = u_xlat0 * _TintColor;
				u_xlat0 = u_xlat0 * float4(_ColorStrength, _ColorStrength, _ColorStrength, _ColorStrength);
				u_xlat16_2.x = _Dimmed;
				u_xlat16_2.w = 1.0;
				o.vs_COLOR0 = u_xlat0 * u_xlat16_2.xxxw;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.x = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
				u_xlat16_1 = u_xlat10_0.x + -0.5;
				u_xlatb0 = u_xlat16_1<0.0;
				if(((int(u_xlatb0) * -1))!=0){discard;}
				u_xlat10_0.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat0.xyz = u_xlat10_0.xyz * i.vs_COLOR0.xyz;
				u_xlat0.w = i.vs_COLOR0.w;
				result = u_xlat0;
				return result;
			}

			ENDCG
		}
		Pass
		{
			LOD 1000
			Tags { "QUEUE" = "Transparent" "RenderType" = "Opaque" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
			ZWrite Off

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

			float4 _TintColor;
			float _ColorStrength;
			float _DispScrollSpeedX;
			float _DispScrollSpeedY;
			float _Dimmed;
			float4 _Refraction_ST;
			float4 u_xlat1;
			float4 u_xlat16_2;
			float2 u_xlat6;
			bool u_xlatb6;
			float _RefractionIntensity;
			sampler2D _Refraction;
			sampler2D _MainTex;
			sampler2D _AlphaTex;
			float4 u_xlat0;
			float2 u_xlat10_0;
			float u_xlat16_1;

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
				u_xlat0 = i.in_COLOR0 + i.in_COLOR0;
				u_xlat0 = u_xlat0 * _TintColor;
				u_xlat0 = u_xlat0 * float4(_ColorStrength, _ColorStrength, _ColorStrength, _ColorStrength);
				u_xlat16_2.x = _Dimmed;
				u_xlat16_2.w = 1.0;
				o.vs_COLOR0 = u_xlat0 * u_xlat16_2.xxxw;
				u_xlat0.xy = _Time.yy * float2(_DispScrollSpeedX, _DispScrollSpeedY);
				bool2 u_xlatb6 = u_xlat0.xy >=  -u_xlat0.xy;
				u_xlat6.x = (u_xlatb6.x) ? float(1.0) : float(-1.0);
				u_xlat6.y = (u_xlatb6.y) ? float(1.0) : float(-1.0);
				u_xlat0.xy = u_xlat6.xy * u_xlat0.xy;
				u_xlat0.xy = frac(u_xlat0.xy);
				u_xlat1.xy = i.in_TEXCOORD0.xy * _Refraction_ST.xy + _Refraction_ST.zw;
				o.vs_TEXCOORD1.xy = u_xlat6.xy * u_xlat0.xy + u_xlat1.xy;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xy = tex2D(_Refraction, i.vs_TEXCOORD1.xy).xy;
				u_xlat16_1 = _RefractionIntensity * 0.200000003;
				u_xlat0.xy = u_xlat10_0.xy * float2(u_xlat16_1, u_xlat16_1) + i.vs_TEXCOORD0.xy;
				u_xlat0.xyz = tex2D(_MainTex, u_xlat0.xy).xyz;
				u_xlat0.w = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
				u_xlat0 = u_xlat0 * i.vs_COLOR0;
				result = u_xlat0;
				return result;
			}

			ENDCG
		}
	}
	SubShader
	{
		LOD 990
		Tags { "QUEUE" = "Transparent" "RenderType" = "Opaque" }
		Pass
		{
			LOD 990
			Tags { "QUEUE" = "Transparent" "RenderType" = "Opaque" }
			ZWrite Off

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

			float4 _TintColor;
			float _ColorStrength;
			float _Dimmed;
			float4 u_xlat1;
			float4 u_xlat16_2;
			sampler2D _MainTex;
			sampler2D _AlphaTex;
			float4 u_xlat0;
			float3 u_xlat10_0;
			float u_xlatb0;
			float u_xlat16_1;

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
				u_xlat0 = i.in_COLOR0 + i.in_COLOR0;
				u_xlat0 = u_xlat0 * _TintColor;
				u_xlat0 = u_xlat0 * float4(_ColorStrength, _ColorStrength, _ColorStrength, _ColorStrength);
				u_xlat16_2.x = _Dimmed;
				u_xlat16_2.w = 1.0;
				o.vs_COLOR0 = u_xlat0 * u_xlat16_2.xxxw;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.x = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
				u_xlat16_1 = u_xlat10_0.x + -0.5;
				u_xlatb0 = u_xlat16_1<0.0;
				if(((int(u_xlatb0) * -1))!=0){discard;}
				u_xlat10_0.xyz = tex2D(_MainTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat0.xyz = u_xlat10_0.xyz * i.vs_COLOR0.xyz;
				u_xlat0.w = i.vs_COLOR0.w;
				result = u_xlat0;
				return result;
			}

			ENDCG
		}
	}
}
