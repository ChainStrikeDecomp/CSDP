
Shader "UP/01_Bg_dragonWaterwave"
{
    Properties
    {
		_TintColor("_TintColor", Color) = (1, 1, 1, 1)
		_MainTex("_MainTex", 2D) = "" {}
		_AlphaMask("_AlphaMask", 2D) = "" {}
		_MaskIntensity("_MaskIntensity", Range(0, 1)) = 0
		_TintSubColor("_TintSubColor", Color) = (1, 1, 1, 1)
		_SubTex("_SubTex", 2D) = "" {}
		_SubAlphaMask("_SubAlphaMask", 2D) = "" {}
		_SubMaskIntensity("_SubMaskIntensity", Range(0, 1)) = 0
		_Refraction("_Refraction", 2D) = "" {}
		_RefractionIntensity("_RefractionIntensity", Range(0, 1)) = 0
		_DispScrollSpeedX("_DispScrollSpeedX", Float) = 1.0
		_DispScrollSpeedY("_DispScrollSpeedY", Float) = 1.0
		_PhaseOffset("_PhaseOffset", Range(0, 1)) = 0
		_Speed("_Speed", Range(0, 10)) = 0
		_Depth("_Depth", Range(0, 1)) = 0
		_XDrift("_XDrift", Range(0, 2)) = 0
		_ZDrift("_ZDrift", Range(0, 2)) = 0
		_Scale("_Scale", Range(0.1, 10)) = 0.1
		_Curve("_Curve", Range(0, 1)) = 0
		_Variation("_Variation", Range(0, 1)) = 0
		_Size("_Size", Range(0, 1)) = 0
		_Limited("_Limited", Range(0, 10)) = 0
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
    