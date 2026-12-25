Shader "Unlit/DmxDataValueDebugView"
{
    Properties
    {
        _DebugTexture ("Debug Texture", 2D) = "grey"
        _DMXChannel ("DMX Channel", Integer) = 0
        _Amount ("Amount", Integer) = 10
        _UVScale ("UV Scale", Vector) = (1,1,0,0)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100
        //Cull Front

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"
            #include "GpuPrinter.cginc"
            
            // VRSL 
            #define VRSL_DMX
            #include "Packages/com.acchosen.vr-stage-lighting/Runtime/Shaders/Shared/VRSL-Defines.cginc"
            #include "Packages/com.acchosen.vr-stage-lighting/Runtime/Shaders/Shared/VRSL-DMXFunctions.cginc"
            //
            
            float _Slider1;
            int _Amount;
            float4 _UVScale;
            sampler2D _DebugTexture;
            float4 _DebugTexture_ST;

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

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float mask = 0;

                const float2 coord = i.uv * _UVScale;
                
                const float n = _Amount;
                for (int index = 0; index <= n; ++index)
                {
                    const float channel = _DMXChannel + index - 1;
                    const int localChannel = (channel % 512) + 1;
                    const int universe = (channel / 512) + 1;

                    /*const float value = getValueAtCoords(channel, _Udon_DMXGridRenderTexture);
                    const float value = getValueAtCoords(channel, _Udon_DMXGridRenderTextureMovement);
                    const float value = getValueAtCoords(channel, _Udon_DMXGridSpinTimer);
                    const float value = getValueAtCoords(channel, _Udon_DMXGridStrobeOutput);*/
                    const float value = getValueAtCoords(channel, _DebugTexture);
                    const float outValue = value*255;
                    
                    float height = (float)index/n;
                    height = 1 - height;
                    height *= _UVScale.y;
                    
                    const float2 coord2 = float2(coord.x, coord.y);
                    
                    const float numberMask0 = DrawNumberAtPxPos(coord2, float3(0.35, height, 0), universe, .01, 0);
                    const float numberMask1 = DrawNumberAtPxPos(coord2, float3(0.55, height, 0), localChannel, .01, 0);
                    const float numberMask2 = DrawNumberAtPxPos(coord2, float3(0.75, height, 0), outValue, .01, 0);
                    const float numberMask3 = DrawNumberAtPxPos(coord2, float3(0.85, height, 0), value, .01);
                    
                    mask += numberMask0 + numberMask1 + numberMask2 + numberMask3;
                }
                
                //mask = numberMask1 + numberMask2;
                
                return float4(mask.xxx,1);
            }
            ENDCG
        }
    }
}
