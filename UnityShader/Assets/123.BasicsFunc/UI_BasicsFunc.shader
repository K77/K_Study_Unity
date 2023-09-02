// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'
// 1、Step(a,x):如果x<a返回0；如果x>或=a返回1
// 2、Clamp(x,a,b):如果x<a返回a；如果x>b返回b；如果在a和b之间就返回x
// 3、smoothstep(min,max,x):返回的值为–2*(( x – min )/( max – min ))3 +3*(( x – min )/( max – min ))2
// 4、lerp(a,b,f):线性插值函数，返回值为（1-f）*a+b*f
// 5、三角函数sin、cos

Shader "Unlit/UI_BasicsFunc"
{
    Properties  
    {  
        _background("背景色",Color)=(0,0,0,0)  
    }
    SubShader  
    {  
        // No culling or depth  
        Cull Off ZWrite Off ZTest Always  
        CGINCLUDE  
        ENDCG  
    Pass  
    {  
        CGPROGRAM  
        #pragma vertex vert  
        #pragma fragment frag  
        #include "UnityCG.cginc"  
        float4 _background;  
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
    v2f vert(appdata v)  
    {  
        v2f o;  
        o.vertex = UnityObjectToClipPos(v.vertex);  
        o.uv = v.uv;  
        o.uv.y = 1 - o.uv.y;  
        return o;  
    }  
    // Functions  
    fixed4 frag(v2f i) : SV_Target  
    {  
        float2 r = 2.0*(i.uv - 0.5);  
        //_ScreenParams是Unity内置的变量  
        float aspectRatio = _ScreenParams.x / _ScreenParams.y;  
        r.x *= aspectRatio;  
        fixed3 pixel = _background.xyz;  
        float edge, variable, ret;  
        //将屏幕划分成五个部分  
        //第一部分  
        if (r.x < -0.6*aspectRatio)  
        {  
            variable = r.y;  
            edge = 0.2;  
            if (variable > edge)  
            {  
                ret = 1.0;  
            }  
            else  
            {  
                ret = 0;  
            }  
        }  
        else if (r.x < -0.2*aspectRatio)  
        {  
            variable = r.y;  
            edge = -0.2;  
            //step(a,x):如果x<a结果返回0，反之返回1  
            ret = step(edge, variable);  
        }  
        else if (r.x < 0.2*aspectRatio)  
        {  
            ret = 1.0 - step(0.5, r.y);  
        }  
        else if (r.x < 0.6*aspectRatio)  
        {  
            ret = 0.3 + 0.5*step(-0.4, r.y);  
        }  
        else  
        {  
            ret = step(-0.3, r.y) * (1.0 - step(0.2, r.y));  
        }  
        pixel = fixed3(ret, ret, ret);  
        return fixed4(pixel, 1.0);  
    }  
        ENDCG  
        }  
    }  
}