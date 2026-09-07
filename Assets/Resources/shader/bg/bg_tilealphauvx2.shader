
Shader "UP/01_Bg_tileAlphaUvx2"
{
    Properties
    {
		_MainTex("_MainTex", 2D) = "" {}
		_TintColor("_TintColor", Color) = (1, 1, 1, 1)
		_UvTex("_UvTex", 2D) = "" {}
		_AlphaTex("_AlphaTex", 2D) = "" {}
		_Reflection("_Reflection", 2D) = "" {}
		_ReflectionIntensity("_ReflectionIntensity", Range(0, 1)) = 0
		_TintColor2("_TintColor2", Color) = (1, 1, 1, 1)
		_UvTex2("_UvTex2", 2D) = "" {}
		_AlphaTex2("_AlphaTex2", 2D) = "" {}
		_MaskTex2("_MaskTex2", 2D) = "" {}
		_Reflection2("_Reflection2", 2D) = "" {}
		_ReflectionIntensity2("_ReflectionIntensity2", Range(0, 1)) = 0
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
    