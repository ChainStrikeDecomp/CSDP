
Shader "UP/01_Bg_LobbyIcon"
{
    Properties
    {
		_TintColor("_TintColor", Color) = (1, 1, 1, 1)
		_MainTex("_MainTex", 2D) = "" {}
		_Fresnel("_Fresnel", Float) = 1.0
		_SpecularColor("_SpecularColor", Color) = (1, 1, 1, 1)
		_RimTex("_RimTex", 2D) = "" {}
		_OutRimColor("_OutRimColor", Color) = (1, 1, 1, 1)
		_ShadowPower("_ShadowPower", Range(0, 1)) = 0
		_ShadowInput("_ShadowInput", Range(0, 1)) = 0
		_ShadowlengthX("_ShadowlengthX", Float) = 1.0
		_ShadowlengthXSize("_ShadowlengthXSize", Range(0, 2)) = 0
		_ShadowlengthXPos("_ShadowlengthXPos", Float) = 1.0
		_ShadowlengthY("_ShadowlengthY", Float) = 1.0
		_ShadowlengthYSize("_ShadowlengthYSize", Range(0, 2)) = 0
		_ShadowlengthYPos("_ShadowlengthYPos", Float) = 1.0
		_Shadowheight("_Shadowheight", Float) = 1.0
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
    