
Shader "UP_FX/blur"
{
    Properties
    {
		_blurSizeXY("_blurSizeXY", Range(0, 10)) = 0
		_RenderTex("_RenderTex", 2D) = "" {}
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
    