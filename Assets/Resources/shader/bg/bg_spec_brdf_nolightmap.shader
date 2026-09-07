
Shader "UP/01_Bg_Specular_BRDF_NoLightmap"
{
    Properties
    {
		_MainTex("_MainTex", 2D) = "" {}
		_ColorStrength("_ColorStrength", Float) = 1.0
		_TintColor("_TintColor", Color) = (1, 1, 1, 1)
		_SpecTex("_SpecTex", 2D) = "" {}
		_Fresnel("_Fresnel", Float) = 1.0
		_SpecularColor("_SpecularColor", Color) = (1, 1, 1, 1)
		_SpecOffsetX("_SpecOffsetX", Float) = 1.0
		_SpecOffsetY("_SpecOffsetY", Float) = 1.0
		_AnisoOffset("_AnisoOffset", Range(-1, 1)) = -1
		_AnisoTick("_AnisoTick", Range(0.008, 0.03)) = 0.008
		_HairSpecularColor("_HairSpecularColor", Color) = (1, 1, 1, 1)
		_ThidTex("_ThidTex", 2D) = "" {}
		_BRDFTex("_BRDFTex", 2D) = "" {}
		_BRDFColor("_BRDFColor", Color) = (1, 1, 1, 1)
		_RimTex("_RimTex", 2D) = "" {}
		_OutRimColor("_OutRimColor", Color) = (1, 1, 1, 1)
		_Dimmed("_Dimmed", Range(0, 1)) = 0
    }
    SubShader
    {
        Pass
        {
            CGPROGRAM

            #pragma vertex vert 
            #pragma fragment frag

            float4 vert(float4 vertexPos : POSITION) : SV_POSITION 
            {
                return UnityObjectToClipPos(vertexPos);
            }

            float4 frag(void) : COLOR
            {
                return float4(1.0, 0.0, 0.0, 1.0); 
            }

            ENDCG
        }
    }
}
    