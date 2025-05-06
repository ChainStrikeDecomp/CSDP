
Shader "UP/03_UI_AlphaMask"
{
    Properties
    {
		_MainTex("_MainTex", 2D) = "" {}
		_MaskTex("_MaskTex", 2D) = "" {}
		_Color("_Color", Color) = (1, 1, 1, 1)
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
    