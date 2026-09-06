Shader "UP/02_Char_AlphablendDissolve_2side"
{
	Properties
	{
		[Header(Ambient)] _MainTex ("Ambient Texture (RGB)", 2D) = "white" {}
		_ColorStrength ("Ambient Intensity", Float) = 1
		_TintColor ("Ambient Color", Color) = (1,1,1,1)
		[Header(Alpha)] _AlphaTex ("Alpha Texture (1 Channel)", 2D) = "white" {}
		[Header(Dissolve)] _DissolveMap ("Dissolve Texture", 2D) = "white" {}
		_DissolveVal ("Dissolve Value", Range(0, 1)) = 0
		_LineWidth ("Line Width", Range(0, 1)) = 0.05
		_LineColor ("Line Color", Color) = (1,1,1,1)
		[Header(Dont Touch)] _Dimmed ("Dimmed, Don't Touch", Range(0, 1)) = 1
	}
	SubShader
	{
		LOD 1000
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry+1100" "RenderType" = "Transparent" }
		Pass
		{
			LOD 1000
			Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry+1100" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Off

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
			float4 _MainTex_ST;
			float4 u_xlat1;
			float _DissolveVal;
			sampler2D _MainTex;
			sampler2D _AlphaTex;
			sampler2D _DissolveMap;
			float4 u_xlat0;
			float3 u_xlat10_0;
			bool u_xlatb0;
			float3 u_xlat16_1;
			float4 u_xlat10_1;
			float u_xlat16_2;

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
				u_xlat0 = i.in_COLOR0 * _TintColor;
				u_xlat0.xyz = u_xlat0.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
				o.vs_COLOR0.w = u_xlat0.w;
				o.vs_COLOR0.xyz = u_xlat0.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xyz = tex2D(_DissolveMap, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_1.xyz = u_xlat10_0.xyz + (-float3(_DissolveVal, _DissolveVal, _DissolveVal));
				bool3 u_xlatb0 = u_xlat16_1.xyz <  float4(0.0, 0.0, 0.0, 0.0).xyz;
				u_xlatb0.x = u_xlatb0.y || u_xlatb0.x;
				u_xlatb0.x = u_xlatb0.z || u_xlatb0.x;
				if(((int(u_xlatb0.x) * -1))!=0){discard;}
				u_xlat10_0.x = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
				u_xlat10_1 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
				u_xlat16_2 = u_xlat10_0.x * u_xlat10_1.w;
				u_xlat0.xyz = u_xlat10_1.xyz * i.vs_COLOR0.xyz;
				u_xlat0.w = u_xlat16_2 * i.vs_COLOR0.w;
				result = u_xlat0;
				return result;
			}

			ENDCG
		}
	}
	SubShader
	{
		LOD 990
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry+1100" "RenderType" = "Transparent" }
		Pass
		{
			LOD 990
			Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry+1100" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Off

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
			float4 _MainTex_ST;
			float4 u_xlat1;
			float _DissolveVal;
			sampler2D _MainTex;
			sampler2D _AlphaTex;
			sampler2D _DissolveMap;
			float4 u_xlat0;
			float3 u_xlat10_0;
			bool u_xlatb0;
			float3 u_xlat16_1;
			float4 u_xlat10_1;
			float u_xlat16_2;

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
				u_xlat0 = i.in_COLOR0 * _TintColor;
				u_xlat0.xyz = u_xlat0.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
				o.vs_COLOR0.w = u_xlat0.w;
				o.vs_COLOR0.xyz = u_xlat0.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xyz = tex2D(_DissolveMap, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_1.xyz = u_xlat10_0.xyz + (-float3(_DissolveVal, _DissolveVal, _DissolveVal));
				bool3 u_xlatb0 = u_xlat16_1.xyz <  float4(0.0, 0.0, 0.0, 0.0).xyz;
				u_xlatb0.x = u_xlatb0.y || u_xlatb0.x;
				u_xlatb0.x = u_xlatb0.z || u_xlatb0.x;
				if(((int(u_xlatb0.x) * -1))!=0){discard;}
				u_xlat10_0.x = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
				u_xlat10_1 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
				u_xlat16_2 = u_xlat10_0.x * u_xlat10_1.w;
				u_xlat0.xyz = u_xlat10_1.xyz * i.vs_COLOR0.xyz;
				u_xlat0.w = u_xlat16_2 * i.vs_COLOR0.w;
				result = u_xlat0;
				return result;
			}

			ENDCG
		}
	}
	SubShader
	{
		LOD 900
		Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry+1100" "RenderType" = "Transparent" }
		Pass
		{
			LOD 900
			Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry+1100" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Off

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
			float4 _MainTex_ST;
			float4 u_xlat1;
			float _DissolveVal;
			sampler2D _MainTex;
			sampler2D _AlphaTex;
			sampler2D _DissolveMap;
			float4 u_xlat0;
			float3 u_xlat10_0;
			bool u_xlatb0;
			float3 u_xlat16_1;
			float4 u_xlat10_1;
			float u_xlat16_2;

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
				u_xlat0 = i.in_COLOR0 * _TintColor;
				u_xlat0.xyz = u_xlat0.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
				o.vs_COLOR0.w = u_xlat0.w;
				o.vs_COLOR0.xyz = u_xlat0.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xyz = tex2D(_DissolveMap, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_1.xyz = u_xlat10_0.xyz + (-float3(_DissolveVal, _DissolveVal, _DissolveVal));
				bool3 u_xlatb0 = u_xlat16_1.xyz <  float4(0.0, 0.0, 0.0, 0.0).xyz;
				u_xlatb0.x = u_xlatb0.y || u_xlatb0.x;
				u_xlatb0.x = u_xlatb0.z || u_xlatb0.x;
				if(((int(u_xlatb0.x) * -1))!=0){discard;}
				u_xlat10_0.x = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
				u_xlat10_1 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
				u_xlat16_2 = u_xlat10_0.x * u_xlat10_1.w;
				u_xlat0.xyz = u_xlat10_1.xyz * i.vs_COLOR0.xyz;
				u_xlat0.w = u_xlat16_2 * i.vs_COLOR0.w;
				result = u_xlat0;
				return result;
			}

			ENDCG
		}
		Pass
		{
			LOD 900
			Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Geometry+1100" "RenderType" = "Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Off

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
			float4 _MainTex_ST;
			float4 u_xlat1;
			float _DissolveVal;
			sampler2D _MainTex;
			sampler2D _AlphaTex;
			sampler2D _DissolveMap;
			float4 u_xlat0;
			float3 u_xlat10_0;
			bool u_xlatb0;
			float3 u_xlat16_1;
			float4 u_xlat10_1;
			float u_xlat16_2;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				u_xlat0.xyz = i.in_POSITION0.yyy * unity_ObjectToWorld_t[1].xyz;
				u_xlat0.xyz = unity_ObjectToWorld_t[0].xyz * i.in_POSITION0.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_ObjectToWorld_t[2].xyz * i.in_POSITION0.zzz + u_xlat0.xyz;
				u_xlat0.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat0.xyz;
				u_xlat1 = (-u_xlat0.yyyy) * unity_MatrixVP_t[1];
				u_xlat1 = unity_MatrixVP_t[0] * u_xlat0.xxxx + u_xlat1;
				u_xlat0 = unity_MatrixVP_t[2] * u_xlat0.zzzz + u_xlat1;
				o.vs_POSITION = u_xlat0 + unity_MatrixVP_t[3];
				u_xlat0 = i.in_COLOR0 * _TintColor;
				u_xlat0.xyz = u_xlat0.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
				o.vs_COLOR0.w = u_xlat0.w;
				o.vs_COLOR0.xyz = u_xlat0.xyz * float3(_Dimmed, _Dimmed, _Dimmed);
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.xyz = tex2D(_DissolveMap, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_1.xyz = u_xlat10_0.xyz + (-float3(_DissolveVal, _DissolveVal, _DissolveVal));
				bool3 u_xlatb0 = u_xlat16_1.xyz <  float4(0.0, 0.0, 0.0, 0.0).xyz;
				u_xlatb0.x = u_xlatb0.y || u_xlatb0.x;
				u_xlatb0.x = u_xlatb0.z || u_xlatb0.x;
				if(((int(u_xlatb0.x) * -1))!=0){discard;}
				u_xlat10_0.x = tex2D(_AlphaTex, i.vs_TEXCOORD0.xy).x;
				u_xlat10_1 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
				u_xlat16_2 = u_xlat10_0.x * u_xlat10_1.w;
				u_xlat0.xyz = u_xlat10_1.xyz * i.vs_COLOR0.xyz;
				u_xlat0.w = u_xlat16_2 * i.vs_COLOR0.w;
				u_xlat0 = u_xlat0 * float4(0.5, 0.800000012, 0.699999988, 1.0);
				result = u_xlat0;
				return result;
			}

			ENDCG
		}
	}
}
