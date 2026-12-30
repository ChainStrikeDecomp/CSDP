// Upgrade NOTE: commented out 'float3 _WorldSpaceCameraPos', a built-in variable

Shader "UP/02_Char_CubeRefraction_realtime"
{
	Properties
	{
		[Header(Ambient)] _MainTex ("Ambient Texture (RGB Channel)", 2D) = "white" {}
		_PattenTex ("Patten Texture (RGB Channel)", 2D) = "white" {}
		_ColorStrength ("Ambient Intensity", Float) = 1
		_TintColor ("Ambient Color", Color) = (1,1,1,1)
		[Header(Reflection Cube)] _CubeColor ("Reflection Color", Color) = (1,1,1,1)
		_Cube ("Cube(Reflection) Map", Cube) = "" {}
		[Header(RealLight)] _LightPower ("Lihgt Power", Range(0, 10)) = 1
		[Header(Specular)] _SpecTex ("Spec,Gloss,Aniso Texture (RGB Channel)", 2D) = "white" {}
		_Fresnel ("Fresnel Value", Float) = 1
		_SpecularColor ("Specular Color", Color) = (1,1,1,1)
		_AnisoDirection ("Aniso Texture", 2D) = "black" {}
		_AnisoOffset ("Anisotropic Offset", Range(-1, 1)) = 0
		_AnisoTick ("Anisotropic Thickness", Range(0.008, 0.03)) = 0.008
		_HairSpecularColor ("Anisotropic Color", Color) = (1,1,1,1)
		[Header(BRDF)] _ThidTex ("Body Texture (Gray)", 2D) = "white" {}
		_BRDFTex ("BRDF (Gray)", 2D) = "white" {}
		_BRDFColor ("BRDF Color", Color) = (1,1,1,1)
		[Header(Rim)] _RimTex ("Rim Texture (Gray)", 2D) = "black" {}
		_OutRimColor ("Rim Color", Color) = (0.5,0.5,0.5,1)
		_RimColor ("State Color", Color) = (0,0,0,1)
		_DamageRimColor ("Damage Color", Color) = (0,0,0,1)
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
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" "SHADOWSUPPORT" = "true" }

			CGPROGRAM
			#pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase

            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"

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
				float3 vs_TEXCOORD7 : TEXCOORD7;
				float2 vs_TEXCOORD8 : TEXCOORD8;
				float4 vs_POSITION : SV_POSITION;
				#if defined(SHADOWS_SCREEN)
					float4 vs_TEXCOORD10 : TEXCOORD10;
				#endif
			};

			float4 ImmCB_0_0_0[4];
			// float3 _WorldSpaceCameraPos;
			float4 _PattenTex_ST;
			float4 _MainTex_ST;
			float3 u_xlat5;
			int u_xlati18;
			float u_xlat19;
			float u_xlatb19;
			float u_xlat20;
			float4 _CubeColor;
			float _LightPower;
			float4 _TintColor;
			float _ColorStrength;
			float4 _SpecularColor;
			float4 _HairSpecularColor;
			float _Fresnel;
			float _AnisoOffset;
			float _AnisoTick;
			float4 _BRDFColor;
			float4 _RimColor;
			float4 _OutRimColor;
			float _Dimmed;
			sampler2D _PattenTex;
			sampler2D _MainTex;
			sampler2D _SpecTex;
			sampler2D _ThidTex;
			sampler2D _AnisoDirection;
			sampler2D _BRDFTex;
			sampler2D _RimTex;
			samplerCUBE _Cube;
			float4 u_xlat0;
			float4 u_xlat10_0;
			float4 u_xlat1;
			float3 u_xlat10_1;
			float4 u_xlat2;
			float4 u_xlat16_2;
			float4 u_xlat10_2;
			float3 u_xlat3;
			float4 u_xlat10_3;
			float3 u_xlat16_4;
			float3 u_xlat16_5;
			float u_xlat6;
			float u_xlat16_8;
			float u_xlat12;
			float u_xlat18;
			float u_xlat10_19;
			float u_xlat16_22;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
				#if defined(SHADOWS_SCREEN)
                    float4x4 unity_WorldToShadow_t = transpose(unity_WorldToShadow[0]);
                #endif
				ImmCB_0_0_0[0] = float4(1.0, 0.0, 0.0, 0.0);
				ImmCB_0_0_0[1] = float4(0.0, 1.0, 0.0, 0.0);
				ImmCB_0_0_0[2] = float4(0.0, 0.0, 1.0, 0.0);
				ImmCB_0_0_0[3] = float4(0.0, 0.0, 0.0, 1.0);
				u_xlat0 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
				u_xlat0 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0;
				u_xlat0 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0;
				u_xlat1 = u_xlat0 + unity_ObjectToWorld_t[3];
				u_xlat2 = u_xlat1.yyyy * unity_MatrixVP_t[1];
				u_xlat2 = unity_MatrixVP_t[0] * u_xlat1.xxxx + u_xlat2;
				u_xlat2 = unity_MatrixVP_t[2] * u_xlat1.zzzz + u_xlat2;
				o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat1.wwww + u_xlat2;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				o.vs_TEXCOORD8.xy = i.in_TEXCOORD0.xy * _PattenTex_ST.xy + _PattenTex_ST.zw;
				u_xlat0.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat0.xyz;
				u_xlat1.x = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[0].xyz);
				u_xlat1.y = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[1].xyz);
				u_xlat1.z = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[2].xyz);
				u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
				u_xlat18 = rsqrt(u_xlat18);
				u_xlat1.xyz = float3(u_xlat18, u_xlat18, u_xlat18) * u_xlat1.xyz;
				u_xlat2.x = float(0.0);
				u_xlat2.y = float(0.0);
				u_xlat2.z = float(0.0);
				for(int u_xlati_loop_1 = 0 ; u_xlati_loop_1<4 ; u_xlati_loop_1++)
				{
					u_xlat3.x = dot(unity_4LightPosX0, ImmCB_0_0_0[u_xlati_loop_1]);
					u_xlat3.y = dot(unity_4LightPosY0, ImmCB_0_0_0[u_xlati_loop_1]);
					u_xlat3.z = dot(unity_4LightPosZ0, ImmCB_0_0_0[u_xlati_loop_1]);
					u_xlat3.xyz = (-u_xlat0.xyz) + u_xlat3.xyz;
					u_xlat19 = dot(u_xlat3.xyz, u_xlat3.xyz);
					u_xlat20 = rsqrt(u_xlat19);
					u_xlat3.xyz = float3(u_xlat20, u_xlat20, u_xlat20) * u_xlat3.xyz;
					u_xlat16_4 = dot(unity_4LightAtten0, ImmCB_0_0_0[u_xlati_loop_1]);
					u_xlat19 = u_xlat16_4 * u_xlat19 + 1.0;
					u_xlat19 = float(1.0) / u_xlat19;
					u_xlat5.xyz = float3(u_xlat19, u_xlat19, u_xlat19) * unity_LightColor[u_xlati_loop_1].xyz;
					u_xlat5.xyz = u_xlat5.xyz * _TintColor.xyz;
					u_xlat19 = dot(u_xlat1.xyz, u_xlat3.xyz);
					u_xlat19 = max(u_xlat19, 0.0);
					u_xlat2.xyz = u_xlat5.xyz * float3(u_xlat19, u_xlat19, u_xlat19) + u_xlat2.xyz;
				}
				o.vs_TEXCOORD7.xyz = u_xlat2.xyz;
				u_xlat2.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
				u_xlat2.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat2.xyz;
				u_xlat2.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat2.xyz;
				u_xlat2.xyz = u_xlat2.xyz + unity_WorldToObject_t[3].xyz;
				u_xlat2.xyz = u_xlat2.xyz + (-i.in_POSITION0.xyz);
				u_xlat18 = dot(u_xlat2.xyz, u_xlat2.xyz);
				u_xlat18 = rsqrt(u_xlat18);
				u_xlat3.xyz = float3(u_xlat18, u_xlat18, u_xlat18) * u_xlat2.xyz;
				u_xlat2.xyz = u_xlat2.xyz * float3(u_xlat18, u_xlat18, u_xlat18) + unity_WorldToObject_t[1].xyz;
				u_xlat18 = dot(u_xlat2.xyz, u_xlat2.xyz);
				u_xlat18 = rsqrt(u_xlat18);
				u_xlat2.xyz = float3(u_xlat18, u_xlat18, u_xlat18) * u_xlat2.xyz;
				u_xlat18 = dot(u_xlat3.xyz, u_xlat2.xyz);
				u_xlat18 = (-u_xlat18) + 1.0;
				u_xlat19 = u_xlat18 * u_xlat18;
				u_xlat19 = u_xlat19 * u_xlat19;
				o.vs_TEXCOORD3 = u_xlat18 * u_xlat19;
				o.vs_TEXCOORD5.xyz = u_xlat0.xyz + (-_WorldSpaceCameraPos.xyz);

				#if defined(SHADOWS_SCREEN)
					float4 u_xlat0_00 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
					u_xlat0_00 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0_00;
					u_xlat0_00 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0_00;
					u_xlat0_00 = unity_ObjectToWorld_t[3] * i.in_POSITION0.wwww + u_xlat0_00;
					float4 u_xlat5_00 = u_xlat0_00.yyyy * unity_WorldToShadow_t[1];
					u_xlat5_00 = unity_WorldToShadow_t[0] * u_xlat0_00.xxxx + u_xlat5_00;
					u_xlat5_00 = unity_WorldToShadow_t[2] * u_xlat0_00.zzzz + u_xlat5_00;
					o.vs_TEXCOORD10 = unity_WorldToShadow_t[3] * u_xlat0_00.wwww + u_xlat5_00;
				#endif

				o.vs_NORMAL0.xyz = i.in_NORMAL0.xyz;
				o.vs_TEXCOORD1.xyz = u_xlat3.xyz;
				o.vs_TEXCOORD2.xyz = u_xlat2.xyz;
				o.vs_TEXCOORD4.xyz = u_xlat0.xyz;
				o.vs_TEXCOORD6.xyz = u_xlat1.xyz;
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat10_0.x = tex2D(_AnisoDirection, i.vs_TEXCOORD0.xy).x;
				u_xlat6 = dot(i.vs_NORMAL0.xyz, i.vs_NORMAL0.xyz);
				u_xlat6 = rsqrt(u_xlat6);
				u_xlat0.xzw = i.vs_NORMAL0.xyz * float3(u_xlat6, u_xlat6, u_xlat6) + u_xlat10_0.xxx;
				u_xlat1.xyz = float3(u_xlat6, u_xlat6, u_xlat6) * i.vs_NORMAL0.xyz;
				u_xlat6 = dot(u_xlat1.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat6 = clamp(u_xlat6, 0.0, 1.0);
				u_xlat0.x = dot(u_xlat0.xzw, i.vs_TEXCOORD2.xyz);
				u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
				u_xlat0.x = u_xlat0.x + _AnisoOffset;
				u_xlat0.x = u_xlat0.x * _AnisoTick;
				u_xlat0.x = u_xlat0.x * 180.0;
				u_xlat0.x = sin(u_xlat0.x);
				u_xlat0.x = max(u_xlat0.x, 0.0);
				u_xlat16_2.x = log2(u_xlat0.x);
				u_xlat10_0.xzw = tex2D(_SpecTex, i.vs_TEXCOORD0.xy).xyz;
				u_xlat16_8 = u_xlat10_0.z * 128.0;
				u_xlat16_2.x = u_xlat16_2.x * u_xlat16_8;
				u_xlat16_2.x = exp2(u_xlat16_2.x);
				u_xlat16_2.x = u_xlat10_0.w * u_xlat16_2.x;
				u_xlat16_2.x = u_xlat16_2.x * _Fresnel;
				u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
				u_xlat1.xyz = u_xlat16_2.xxx * _HairSpecularColor.xyz;
				u_xlat12 = log2(u_xlat6);
				u_xlat12 = u_xlat12 * u_xlat16_8;
				u_xlat12 = exp2(u_xlat12);
				u_xlat0.x = u_xlat10_0.x * u_xlat12;
				u_xlat0.x = u_xlat0.x * _Fresnel;
				u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
				u_xlat0.xzw = u_xlat0.xxx * _SpecularColor.xyz + u_xlat1.xyz;
				u_xlat1.x = u_xlat6 * 0.5 + 0.49000001;
				u_xlat10_1.xyz = tex2D(_BRDFTex, u_xlat1.xx).xyz;
				u_xlat3.xyz = (-_BRDFColor.xyz) + float3(1.0, 1.0, 1.0);
				u_xlat1.xyz = u_xlat10_1.xyz * u_xlat3.xyz + _BRDFColor.xyz;
				u_xlat1.xyz = u_xlat1.xyz + float3(-1.0, -1.0, -1.0);
				u_xlat10_19 = tex2D(_ThidTex, i.vs_TEXCOORD0.xy).x;
				u_xlat1.xyz = float3(u_xlat10_19, u_xlat10_19, u_xlat10_19) * u_xlat1.xyz + float3(1.0, 1.0, 1.0);
				u_xlat10_2 = tex2D(_PattenTex, i.vs_TEXCOORD8.xy);
				u_xlat10_3 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
				u_xlat2 = u_xlat10_2 * u_xlat10_3;
				u_xlat16_4.xyz = u_xlat2.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
				u_xlat16_2.w = u_xlat2.w;
				u_xlat1.xyz = u_xlat1.xyz * u_xlat16_4.xyz;
				u_xlat1.xyz = clamp(u_xlat1.xyz, 0.0, 1.0);
				u_xlat0.xzw = u_xlat0.xzw + u_xlat1.xyz;
				u_xlat10_1.xyz = tex2D(_RimTex, float2(u_xlat6, u_xlat6)).xyz;
				u_xlat6 = u_xlat6 + -0.5;
				u_xlat10_3.xyz = tex2D(_RimTex, float2(u_xlat6, u_xlat6)).xyz;
				u_xlat0.xyz = u_xlat10_1.xyz * _OutRimColor.xyz + u_xlat0.xzw;
				u_xlat18 = dot(i.vs_TEXCOORD5.xyz, i.vs_TEXCOORD6.xyz);
				u_xlat18 = u_xlat18 + u_xlat18;
				u_xlat1.xyz = i.vs_TEXCOORD6.xyz * (-float3(u_xlat18, u_xlat18, u_xlat18)) + i.vs_TEXCOORD5.xyz;
				u_xlat10_1.xyz = texCUBE(_Cube, u_xlat1.xyz).xyz;
				u_xlat16_4.xyz = u_xlat10_1.xyz * _CubeColor.xyz + u_xlat0.xyz;
				u_xlat16_4.xyz = u_xlat10_3.xyz * _RimColor.xyz + u_xlat16_4.xyz;
				u_xlat0.x = dot(i.vs_TEXCOORD6.xyz, i.vs_TEXCOORD6.xyz);
				u_xlat0.x = rsqrt(u_xlat0.x);
				u_xlat0.xyz = u_xlat0.xxx * i.vs_TEXCOORD6.xyz;
				u_xlat16_22 = dot(_WorldSpaceLightPos0.xyz, _WorldSpaceLightPos0.xyz);
				u_xlat16_22 = rsqrt(u_xlat16_22);
				u_xlat16_5.xyz = float3(u_xlat16_22, u_xlat16_22, u_xlat16_22) * _WorldSpaceLightPos0.xyz;
				u_xlat16_22 = dot(u_xlat0.xyz, u_xlat16_5.xyz);
				u_xlat16_22 = max(u_xlat16_22, 0.0);
				u_xlat16_5.xyz = glstate_lightmodel_ambient.xyz * _TintColor.xyz;
				u_xlat16_5.xyz = u_xlat16_5.xyz * float3(_LightPower, _LightPower, _LightPower);
				u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
				u_xlat0.xyz = i.vs_TEXCOORD7.xyz * float3(3.0, 3.0, 3.0) + u_xlat16_5.xyz;
				u_xlat16_5.xyz = _LightColor0.xyz * _TintColor.xyz;
				u_xlat0.xyz = u_xlat16_5.xyz * float3(u_xlat16_22, u_xlat16_22, u_xlat16_22) + u_xlat0.xyz;
				u_xlat16_2.xyz = u_xlat0.xyz * u_xlat16_4.xyz;
				#if defined(SHADOWS_SCREEN)
					u_xlat0.x = tex2D(_ShadowMapTexture, i.vs_TEXCOORD10.xy).x;
					bool u_xlatb0 = i.vs_TEXCOORD10.z<u_xlat0.x;
					u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
					u_xlat0.x = max(u_xlat0.x, _LightShadowData.x);
					u_xlat16_2 = u_xlat0.xxxx * u_xlat16_2;
				#endif
				result = u_xlat16_2 * float4(_Dimmed, _Dimmed, _Dimmed, _Dimmed);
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
			Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" "SHADOWSUPPORT" = "true" }

			CGPROGRAM
			#pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase

            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"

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
				float vs_TEXCOORD2 : TEXCOORD2;
				float3 vs_TEXCOORD1 : TEXCOORD1;
				float3 vs_TEXCOORD3 : TEXCOORD3;
				float3 vs_TEXCOORD4 : TEXCOORD4;
				float2 vs_TEXCOORD5 : TEXCOORD5;
				#if defined(SHADOWS_SCREEN)
					float4 vs_TEXCOORD7 : TEXCOORD7;
				#endif
				float4 vs_POSITION : SV_POSITION;
			};

			float4 ImmCB_0_0_0[4];
			// float3 _WorldSpaceCameraPos;
			float4 _PattenTex_ST;
			float4 _MainTex_ST;
			float3 u_xlat3;
			float u_xlat16_4;
			float3 u_xlat5;
			float u_xlat6;
			int u_xlati18;
			float u_xlat19;
			float u_xlatb19;
			float _LightPower;
			float4 _TintColor;
			float _ColorStrength;
			float4 _SpecularColor;
			float _Fresnel;
			float4 _BRDFColor;
			float4 _RimColor;
			float4 _OutRimColor;
			float _Dimmed;
			sampler2D _PattenTex;
			sampler2D _MainTex;
			sampler2D _SpecTex;
			sampler2D _ThidTex;
			sampler2D _BRDFTex;
			sampler2D _RimTex;
			float4 u_xlat0;
			float4 u_xlat1;
			float4 u_xlat16_1;
			float4 u_xlat10_1;
			float4 u_xlat2;
			float4 u_xlat10_2;
			float3 u_xlat16_3;
			float u_xlat4;
			float3 u_xlat10_4;
			float3 u_xlat10_5;
			float3 u_xlat16_7;
			float u_xlat18;
			float u_xlat10_18;
			float u_xlat20;

			v2f vert(appdata i)
			{
				v2f o;
				float4x4 unity_ObjectToWorld_t = transpose(unity_ObjectToWorld);
				float4x4 unity_MatrixVP_t = transpose(unity_MatrixVP);
				float4x4 unity_WorldToObject_t = transpose(unity_WorldToObject);
				ImmCB_0_0_0[0] = float4(1.0, 0.0, 0.0, 0.0);
				ImmCB_0_0_0[1] = float4(0.0, 1.0, 0.0, 0.0);
				ImmCB_0_0_0[2] = float4(0.0, 0.0, 1.0, 0.0);
				ImmCB_0_0_0[3] = float4(0.0, 0.0, 0.0, 1.0);
				u_xlat0 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
				u_xlat0 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0;
				u_xlat0 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0;
				u_xlat1 = u_xlat0 + unity_ObjectToWorld_t[3];
				u_xlat2 = u_xlat1.yyyy * unity_MatrixVP_t[1];
				u_xlat2 = unity_MatrixVP_t[0] * u_xlat1.xxxx + u_xlat2;
				u_xlat2 = unity_MatrixVP_t[2] * u_xlat1.zzzz + u_xlat2;
				o.vs_POSITION = unity_MatrixVP_t[3] * u_xlat1.wwww + u_xlat2;
				o.vs_TEXCOORD0.xy = i.in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				o.vs_TEXCOORD5.xy = i.in_TEXCOORD0.xy * _PattenTex_ST.xy + _PattenTex_ST.zw;
				u_xlat1.x = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[0].xyz);
				u_xlat1.y = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[1].xyz);
				u_xlat1.z = dot(i.in_NORMAL0.xyz, unity_WorldToObject_t[2].xyz);
				u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
				u_xlat18 = rsqrt(u_xlat18);
				u_xlat1.xyz = float3(u_xlat18, u_xlat18, u_xlat18) * u_xlat1.xyz;
				u_xlat0.xyz = unity_ObjectToWorld_t[3].xyz * i.in_POSITION0.www + u_xlat0.xyz;
				u_xlat2.x = float(0.0);
				u_xlat2.y = float(0.0);
				u_xlat2.z = float(0.0);
				for(int u_xlati_loop_1 = 0 ; u_xlati_loop_1<4 ; u_xlati_loop_1++)
				{
					u_xlat3.x = dot(unity_4LightPosX0, ImmCB_0_0_0[u_xlati_loop_1]);
					u_xlat3.y = dot(unity_4LightPosY0, ImmCB_0_0_0[u_xlati_loop_1]);
					u_xlat3.z = dot(unity_4LightPosZ0, ImmCB_0_0_0[u_xlati_loop_1]);
					u_xlat3.xyz = (-u_xlat0.xyz) + u_xlat3.xyz;
					u_xlat19 = dot(u_xlat3.xyz, u_xlat3.xyz);
					u_xlat20 = rsqrt(u_xlat19);
					u_xlat3.xyz = float3(u_xlat20, u_xlat20, u_xlat20) * u_xlat3.xyz;
					u_xlat16_4 = dot(unity_4LightAtten0, ImmCB_0_0_0[u_xlati_loop_1]);
					u_xlat19 = u_xlat16_4 * u_xlat19 + 1.0;
					u_xlat19 = float(1.0) / u_xlat19;
					u_xlat5.xyz = float3(u_xlat19, u_xlat19, u_xlat19) * unity_LightColor[u_xlati_loop_1].xyz;
					u_xlat5.xyz = u_xlat5.xyz * _TintColor.xyz;
					u_xlat19 = dot(u_xlat1.xyz, u_xlat3.xyz);
					u_xlat19 = max(u_xlat19, 0.0);
					u_xlat2.xyz = u_xlat5.xyz * float3(u_xlat19, u_xlat19, u_xlat19) + u_xlat2.xyz;
				}
				o.vs_TEXCOORD4.xyz = u_xlat2.xyz;
				u_xlat0.x = dot(i.in_NORMAL0.xyz, i.in_NORMAL0.xyz);
				u_xlat0.x = rsqrt(u_xlat0.x);
				o.vs_NORMAL0.xyz = u_xlat0.xxx * i.in_NORMAL0.xyz;
				u_xlat0.xyz = _WorldSpaceCameraPos.yyy * unity_WorldToObject_t[1].xyz;
				u_xlat0.xyz = unity_WorldToObject_t[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat0.xyz;
				u_xlat0.xyz = unity_WorldToObject_t[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat0.xyz;
				u_xlat0.xyz = u_xlat0.xyz + unity_WorldToObject_t[3].xyz;
				u_xlat0.xyz = u_xlat0.xyz + (-i.in_POSITION0.xyz);
				u_xlat18 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat18 = rsqrt(u_xlat18);
				u_xlat2.xyz = float3(u_xlat18, u_xlat18, u_xlat18) * u_xlat0.xyz;
				u_xlat0.xyz = u_xlat0.xyz * float3(u_xlat18, u_xlat18, u_xlat18) + unity_WorldToObject_t[1].xyz;
				u_xlat18 = dot(u_xlat0.xyz, u_xlat0.xyz);
				u_xlat18 = rsqrt(u_xlat18);
				u_xlat0.xyz = float3(u_xlat18, u_xlat18, u_xlat18) * u_xlat0.xyz;
				u_xlat0.x = dot(u_xlat2.xyz, u_xlat0.xyz);
				u_xlat0.x = (-u_xlat0.x) + 1.0;
				u_xlat6 = u_xlat0.x * u_xlat0.x;
				u_xlat6 = u_xlat6 * u_xlat6;
				o.vs_TEXCOORD2 = u_xlat6 * u_xlat0.x;
				o.vs_TEXCOORD1.xyz = u_xlat2.xyz;
				o.vs_TEXCOORD3.xyz = u_xlat1.xyz;

				#if defined(SHADOWS_SCREEN)
					float4x4 unity_WorldToShadow_t = transpose(unity_WorldToShadow[0]);
					float4 u_xlat0_00 = i.in_POSITION0.yyyy * unity_ObjectToWorld_t[1];
					u_xlat0_00 = unity_ObjectToWorld_t[0] * i.in_POSITION0.xxxx + u_xlat0_00;
					u_xlat0_00 = unity_ObjectToWorld_t[2] * i.in_POSITION0.zzzz + u_xlat0_00;
					u_xlat0_00 = unity_ObjectToWorld_t[3] * i.in_POSITION0.wwww + u_xlat0_00;
					float4 u_xlat5_00 = u_xlat0_00.yyyy * unity_WorldToShadow_t[1];
					u_xlat5_00 = unity_WorldToShadow_t[0] * u_xlat0_00.xxxx + u_xlat5_00;
					u_xlat5_00 = unity_WorldToShadow_t[2] * u_xlat0_00.zzzz + u_xlat5_00;
					o.vs_TEXCOORD7 = unity_WorldToShadow_t[3] * u_xlat0_00.wwww + u_xlat5_00;
				#endif

				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 result;
				u_xlat0.x = dot(i.vs_TEXCOORD3.xyz, i.vs_TEXCOORD3.xyz);
				u_xlat0.x = rsqrt(u_xlat0.x);
				u_xlat0.xyz = u_xlat0.xxx * i.vs_TEXCOORD3.xyz;
				u_xlat16_1.x = dot(_WorldSpaceLightPos0.xyz, _WorldSpaceLightPos0.xyz);
				u_xlat16_1.x = rsqrt(u_xlat16_1.x);
				u_xlat16_1.xyz = u_xlat16_1.xxx * _WorldSpaceLightPos0.xyz;
				u_xlat16_1.x = dot(u_xlat0.xyz, u_xlat16_1.xyz);
				u_xlat16_1.x = max(u_xlat16_1.x, 0.0);
				u_xlat16_7.xyz = glstate_lightmodel_ambient.xyz * _TintColor.xyz;
				u_xlat16_7.xyz = u_xlat16_7.xyz * float3(_LightPower, _LightPower, _LightPower);
				u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_7.xyz;
				u_xlat0.xyz = i.vs_TEXCOORD4.xyz * float3(3.0, 3.0, 3.0) + u_xlat16_7.xyz;
				u_xlat16_7.xyz = _LightColor0.xyz * _TintColor.xyz;
				u_xlat0.xyz = u_xlat16_7.xyz * u_xlat16_1.xxx + u_xlat0.xyz;
				u_xlat10_1 = tex2D(_PattenTex, i.vs_TEXCOORD5.xy);
				u_xlat10_2 = tex2D(_MainTex, i.vs_TEXCOORD0.xy);
				u_xlat1 = u_xlat10_1 * u_xlat10_2;
				u_xlat16_3.xyz = u_xlat1.xyz * float3(_ColorStrength, _ColorStrength, _ColorStrength);
				u_xlat16_1.w = u_xlat1.w;
				u_xlat10_18 = tex2D(_ThidTex, i.vs_TEXCOORD0.xy).x;
				u_xlat2.xyz = (-_BRDFColor.xyz) + float3(1.0, 1.0, 1.0);
				u_xlat20 = dot(i.vs_NORMAL0.xyz, i.vs_TEXCOORD1.xyz);
				u_xlat20 = clamp(u_xlat20, 0.0, 1.0);
				u_xlat4 = u_xlat20 * 0.5 + 0.49000001;
				u_xlat10_4.xyz = tex2D(_BRDFTex, float2(u_xlat4, u_xlat4)).xyz;
				u_xlat2.xyz = u_xlat10_4.xyz * u_xlat2.xyz + _BRDFColor.xyz;
				u_xlat2.xyz = u_xlat2.xyz + float3(-1.0, -1.0, -1.0);
				u_xlat2.xyz = float3(u_xlat10_18, u_xlat10_18, u_xlat10_18) * u_xlat2.xyz + float3(1.0, 1.0, 1.0);
				u_xlat2.xyz = u_xlat2.xyz * u_xlat16_3.xyz;
				u_xlat2.xyz = clamp(u_xlat2.xyz, 0.0, 1.0);
				u_xlat10_4.xy = tex2D(_SpecTex, i.vs_TEXCOORD0.xy).xy;
				u_xlat16_3.x = u_xlat10_4.y * 128.0;
				u_xlat18 = log2(u_xlat20);
				u_xlat18 = u_xlat18 * u_xlat16_3.x;
				u_xlat18 = exp2(u_xlat18);
				u_xlat18 = u_xlat10_4.x * u_xlat18;
				u_xlat18 = u_xlat18 * _Fresnel;
				u_xlat18 = clamp(u_xlat18, 0.0, 1.0);
				u_xlat2.xyz = float3(u_xlat18, u_xlat18, u_xlat18) * _SpecularColor.xyz + u_xlat2.xyz;
				u_xlat10_4.xyz = tex2D(_RimTex, float2(u_xlat20, u_xlat20)).xyz;
				u_xlat18 = u_xlat20 + -0.5;
				u_xlat10_5.xyz = tex2D(_RimTex, float2(u_xlat18, u_xlat18)).xyz;
				u_xlat2.xyz = u_xlat10_4.xyz * _OutRimColor.xyz + u_xlat2.xyz;
				u_xlat16_3.xyz = u_xlat10_5.xyz * _RimColor.xyz + u_xlat2.xyz;
				u_xlat16_1.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
				#if defined(SHADOWS_SCREEN)
					u_xlat0.x = tex2D(_ShadowMapTexture, i.vs_TEXCOORD7.xy).x;
					bool u_xlatb0 = i.vs_TEXCOORD7.z<u_xlat0.x;
					u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
					u_xlat0.x = max(u_xlat0.x, _LightShadowData.x);
					u_xlat16_1 = u_xlat0.xxxx * u_xlat16_1;
				#endif
				result = u_xlat16_1 * float4(_Dimmed, _Dimmed, _Dimmed, _Dimmed);
				return result;
			}

			ENDCG
		}
	}
}
