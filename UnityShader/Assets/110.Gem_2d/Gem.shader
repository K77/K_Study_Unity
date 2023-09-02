Shader "Unlit/Gem"
{
    Properties
    {
        //_MainTex ("_MainTex", 2D) = "white" {}
		_NormalMap1("_NormalMap1", 2D) = "white" {} 
		_NormalMap2("_NormalMap2", 2D) = "white" {} 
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



            //sampler2D _MainTex;            
            sampler2D _NormalMap1;
            sampler2D _NormalMap2;
            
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
                o.uv = float2(1-o.uv.x,o.uv.y);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
            	//fixed3 ambient = UNITY_LIGHTMODEL_AMBIENT.xyz;
            	fixed3 normal1 = -UnpackNormal(tex2D(_NormalMap1,i.uv));
                //fixed3 normal1 = tex2D(_NormalMap1, i.uv);
                fixed4 normal2 = tex2D(_NormalMap2, i.uv);
                
				fixed3 worldNormal = normalize(UnityObjectToWorldNormal(normal1));
				fixed3 worldLightDir = normalize(_WorldSpaceLightPos0.xyz);
				
				// Compute diffuse term
				fixed3 diffuse = _LightColor0.rgb * (1+dot(worldNormal, worldLightDir))*0.5;
				return float4(diffuse,1);
				//return fixed4(diffuse, col.a);
				// Get the reflect direction in world space
				fixed3 reflectDir = normalize(reflect(-worldLightDir, worldNormal));
				// Get the view direction in world space
				//fixed3 viewDir = normalize(_WorldSpaceCameraPos.xyz - i.worldPos.xyz);
				// Compute specular term
				fixed3 specular = _Specular.rgb * pow(saturate(dot(reflectDir, fixed3(0,0,1))), _Gloss);
				
				return fixed4(diffuse+specular, normal2.a*0.5);
            }
            ENDCG
        }
    }
}