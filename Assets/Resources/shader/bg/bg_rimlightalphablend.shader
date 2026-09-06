
Shader "UP/01_Bg_RimlightAlphablend"
{
    Properties
    {
		_TintColor("_TintColor", Color) = (1, 1, 1, 1)
		_OverlayColor("_OverlayColor", Color) = (1, 1, 1, 1)
		_MainTex("_MainTex", 2D) = "" {}
		_AlphaTex("_AlphaTex", 2D) = "" {}
		_RimTex("_RimTex", 2D) = "" {}
		_RimColor("_RimColor", Color) = (1, 1, 1, 1)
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
    