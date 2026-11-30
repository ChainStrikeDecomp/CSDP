
Shader "UP/02_Char_worldboss_awakeDissolve"
{
    Properties
    {
		_MainTex("_MainTex", 2D) = "" {}
		_ColorStrength("_ColorStrength", Float) = 1.0
		_TintColor("_TintColor", Color) = (1, 1, 1, 1)
		_MaskTex("_MaskTex", 2D) = "" {}
		_MaskColor("_MaskColor", Color) = (1, 1, 1, 1)
		_SpecTex("_SpecTex", 2D) = "" {}
		_Fresnel("_Fresnel", Float) = 1.0
		_SpecularColor("_SpecularColor", Color) = (1, 1, 1, 1)
		_AnisoDirection("_AnisoDirection", 2D) = "" {}
		_AnisoOffset("_AnisoOffset", Range(-1, 1)) = -1
		_AnisoTick("_AnisoTick", Range(0.008, 0.03)) = 0.008
		_HairSpecularColor("_HairSpecularColor", Color) = (1, 1, 1, 1)
		_EmiValR("_EmiValR", Float) = 1.0
		_EmiColorR("_EmiColorR", Color) = (1, 1, 1, 1)
		_EmiValG("_EmiValG", Float) = 1.0
		_EmiColorG("_EmiColorG", Color) = (1, 1, 1, 1)
		_EmiValB("_EmiValB", Float) = 1.0
		_EmiColorB("_EmiColorB", Color) = (1, 1, 1, 1)
		_ThidTex("_ThidTex", 2D) = "" {}
		_BRDFTex("_BRDFTex", 2D) = "" {}
		_BRDFColor("_BRDFColor", Color) = (1, 1, 1, 1)
		_RimTex("_RimTex", 2D) = "" {}
		_OutRimColor("_OutRimColor", Color) = (1, 1, 1, 1)
		_RimColor("_RimColor", Color) = (1, 1, 1, 1)
		_DamageRimColor("_DamageRimColor", Color) = (1, 1, 1, 1)
		_BgRimTex("_BgRimTex", 2D) = "" {}
		_BgRimheight("_BgRimheight", Range(-1, 1)) = -1
		_ShadowPower("_ShadowPower", Range(0, 1)) = 0
		_ShadowInput("_ShadowInput", Range(0, 1)) = 0
		_ShadowlengthX("_ShadowlengthX", Range(-1, 1)) = -1
		_ShadowlengthY("_ShadowlengthY", Range(-1, 1)) = -1
		_Shadowheight("_Shadowheight", Float) = 1.0
		_DissolveMap("_DissolveMap", 2D) = "" {}
		_DissolveVal("_DissolveVal", Range(0, 1)) = 0
		_LineWidth("_LineWidth", Range(0, 1)) = 0
		_LineColor("_LineColor", Color) = (1, 1, 1, 1)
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
    