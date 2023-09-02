Shader "Unlit/NormalMap"
{
    Properties
    {
        _MainTex ("_MainTex", 2D) = "white" {}
		_NormalMap("_NormalMap", 2D) = "white" {} 
		
		_Diffuse ("Diffuse", Color) = (1, 1, 1, 1)
		_Specular ("Specular", Color) = (1, 1, 1, 1)
		_Gloss ("Gloss", Range(1.0, 16)) = 20
	}
    SubShader
    {
        Tags { "Queue"="Transparent"
        "RenderType"="Transparent" }
        LOD 100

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
        //ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
 //           #pragma multi_compile_fog

            #include "UnityCG.cginc"
			#include "Lighting.cginc"



            sampler2D _MainTex;            
            sampler2D _NormalMap;

			fixed4 _Diffuse;
			fixed4 _Specular;
			float _Gloss;
			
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
                o.uv = v.uv;//TRANSFORM_TEX(, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
            	fixed3 ambient = UNITY_LIGHTMODEL_AMBIENT.xyz;
                fixed3 normal = tex2D(_NormalMap, i.uv);
                fixed4 col = tex2D(_MainTex, i.uv);
                
				fixed3 worldNormal = normalize(mul(normal, (float3x3)unity_WorldToObject));
				fixed3 worldLightDir = normalize(_WorldSpaceLightPos0.xyz);
				
				// Compute diffuse term
				fixed3 diffuse = _LightColor0.rgb * (1+dot(worldNormal, worldLightDir))*0.5;
				//return fixed4(diffuse, col.a);
				// Get the reflect direction in world space
				fixed3 reflectDir = normalize(reflect(-worldLightDir, worldNormal));
				// Get the view direction in world space
				//fixed3 viewDir = normalize(_WorldSpaceCameraPos.xyz - i.worldPos.xyz);
				// Compute specular term
				fixed3 specular = _Specular.rgb * pow(saturate(dot(reflectDir, fixed3(0,0,1))), _Gloss);
				
				return fixed4(diffuse+specular, col.a*0.5);
                
                return col;
            }
            ENDCG
        }
    }
}
