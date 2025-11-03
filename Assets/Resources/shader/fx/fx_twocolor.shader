
Shader "UP_FX/additiveTwocolor"
{
    Properties
    {
		_TintColor("_TintColor", Color) = (1, 1, 1, 1)
		_TintStrength("_TintStrength", Float) = 1.0
		_SubColor("_SubColor", Color) = (1, 1, 1, 1)
		_SubStrength("_SubStrength", Float) = 1.0
		_CutOutLightCore("_CutOutLightCore", Range(0, 1)) = 0
		_MainTex("_MainTex", 2D) = "" {}
		_AlphaTex("_AlphaTex", 2D) = "" {}
		_isToggled("_isToggled", Float) = 1.0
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
    