Shader "Unlit/DmxTextureRenderer"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "gray"
        _SelectTexture ("Select Texture", Integer) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #define VRSL_DMX
            
            #include "UnityCG.cginc"
            #include "Packages/com.acchosen.vr-stage-lighting/Runtime/Shaders/Shared/VRSL-Defines.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };
            
            int _SelectTexture;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = fixed4(0,0,1,1);
                
                if (_SelectTexture == 0)
                {
                    fixed4 raw = tex2D(_Udon_DMXGridRenderTexture, i.uv);
                    col = raw;
                }
                else if (_SelectTexture == 1)
                {
                    fixed4 smooth = tex2D(_Udon_DMXGridRenderTextureMovement, i.uv);
                    col = smooth;
                }
                else if (_SelectTexture == 2)
                {
                    fixed4 timer = tex2D(_Udon_DMXGridSpinTimer, i.uv);
                    col = timer;
                }
                else if (_SelectTexture == 3)
                {
                    fixed4 strobe = tex2D(_Udon_DMXGridStrobeOutput, i.uv);
                    col = strobe;
                }
                return col;
            }
            ENDCG
        }
    }
}
