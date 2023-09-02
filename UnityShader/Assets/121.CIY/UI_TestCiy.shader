Shader "Unlit/UI_TestCiy"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _RangeNum ("Range Number", Range(0, 1)) = 0
        _Color ("Tint", Color) = (1,1,1,1)

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255

        _ColorMask ("Color Mask", Float) = 15

        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType" = "Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"
        CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            #pragma multi_compile __ UNITY_UI_CLIP_RECT
            #pragma multi_compile __ UNITY_UI_ALPHACLIP

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord  : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;float4 _MainTex_ST;
            float _RangeNum;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;
            
            //RGB to HSV
            fixed3 RGBConvertToHSV(fixed3 rgb)
            {
                float R = rgb.x,G = rgb.y,B = rgb.z;
                float3 hsv;
                float max1=max(R,max(G,B));
                float min1=min(R,min(G,B));
                if (R == max1) 
                {
                    hsv.x = (G-B)/(max1-min1);
                }
                if (G == max1) 
                {
                    hsv.x = 2 + (B-R)/(max1-min1);
                    }
                if (B == max1) 
                {
                    hsv.x = 4 + (R-G)/(max1-min1);
                    }
                hsv.x = hsv.x * 60.0;   
                if (hsv.x < 0) 
                    hsv.x = hsv.x + 360;
                hsv.z=max1;
                hsv.y=(max1-min1)/max1;
                return hsv;
            }
    
            //HSV to RGB
            fixed3 HSVConvertToRGB(fixed3 hsv)
            {
                fixed R,G,B;
                //float3 rgb;
                if( hsv.y == 0 )
                {
                    R=G=B=hsv.z;
                }
                else
                {
                    hsv.x = hsv.x/60.0; 
                    int i = (int)hsv.x;
                    fixed f = hsv.x - (fixed)i;
                    fixed a = hsv.z * ( 1 - hsv.y );
                    fixed b = hsv.z * ( 1 - hsv.y * f );
                    fixed c = hsv.z * ( 1 - hsv.y * (1 - f ) );
                    switch(i)
                    {
                        case 0: R = hsv.z; G = c; B = a;
                            break;
                        case 1: R = b; G = hsv.z; B = a; 
                            break;
                        case 2: R = a; G = hsv.z; B = c; 
                            break;
                        case 3: R = a; G = b; B = hsv.z; 
                            break;
                        case 4: R = c; G = a; B = hsv.z; 
                            break;
                        default: R = hsv.z; G = a; B = b; 
                            break;
                    }
                }
                return fixed3(R,G,B);
            } 
            
            float3 RGB2HSV(float3 c)  
            {
                float4 K = float4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);  
                float4 p = lerp(float4(c.bg, K.wz), float4(c.gb, K.xy), step(c.b, c.g));  
                float4 q = lerp(float4(p.xyw, c.r), float4(c.r, p.yzx), step(p.x, c.r));  
                float d = q.x - min(q.w, q.y);  
                float e = 1.0e-10;  
                return float3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);  
            }
            float3 HSV2RGB(float3 c)  
            {
                float4 K = float4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);  
                float3 p = abs(frac(c.xxx + K.xyz) * 6.0 - K.www);  
                return c.z * lerp(K.xxx, saturate(p - K.xxx), c.y);  
            }


            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.worldPosition = v.vertex;
                OUT.vertex = UnityObjectToClipPos(OUT.worldPosition);

                OUT.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);

                OUT.color = v.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                half4 color = (tex2D(_MainTex, IN.texcoord));

                float3 hsv = RGB2HSV(color.rgb);
                hsv.x = hsv.x + _RangeNum;
                float tmp = step(hsv.x,1);
                hsv.x = hsv.x-tmp;
                color = fixed4(HSV2RGB(hsv),1);
                #ifdef UNITY_UI_CLIP_RECT
                color.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip (color.a - 0.001);
                #endif
               
                return color;
            }
        ENDCG
        }
    }
}