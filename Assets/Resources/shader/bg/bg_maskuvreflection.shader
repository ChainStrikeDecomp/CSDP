
Shader "UP/01_Bg_MaskUVReflection"
{
    Properties
    {
		_TintColor("_TintColor", Color) = (1, 1, 1, 1)
		_MainTex("_MainTex", 2D) = "" {}
		_AlphaTex("_AlphaTex", 2D) = "" {}
		_EditColor("_EditColor", Color) = (1, 1, 1, 1)
		_secTex("_secTex", 2D) = "" {}
		_XScrollSpeed("_XScrollSpeed", Float) = 1.0
		_YScrollSpeed("_YScrollSpeed", Float) = 1.0
		_Reflection("_Reflection", 2D) = "" {}
		_ReflectionIntensity("_ReflectionIntensity", Range(0, 1)) = 0
		_DispScrollSpeedX("_DispScrollSpeedX", Float) = 1.0
		_DispScrollSpeedY("_DispScrollSpeedY", Float) = 1.0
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
    