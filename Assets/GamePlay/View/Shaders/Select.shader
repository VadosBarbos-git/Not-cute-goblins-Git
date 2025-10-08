 Shader "Custom/Select"
{
    Properties
    {
        _MainTex ("Base (RGB)", 2D) = "white" {}
        _OutLineSpread ("Outline Spread", Range(0,0.012)) = 0.007
        _OutlineColor ("Outline Color", Color) = (1,1,1,1) // Цвет обводки
        _Color ("Tint", Color) = (1,1,1,1) // Цвет спрайта
        [MaterialToggle] PixelSnap ("Pixel snap", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Fog { Mode Off }
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile DUMMY PIXELSNAP_ON
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                half2 texcoord  : TEXCOORD0;
            };

            sampler2D _MainTex;
            float _OutLineSpread;
            fixed4 _Color;
            fixed4 _OutlineColor;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;
                #ifdef PIXELSNAP_ON
                OUT.vertex = UnityPixelSnap (OUT.vertex);
                #endif

                return OUT;
            }

            fixed4 frag(v2f IN) : COLOR
            {
                // Проверяем, есть ли пиксели спрайта
                fixed4 spriteColor = tex2D(_MainTex, IN.texcoord) * IN.color;

                // Проверяем, есть ли пиксели вокруг (обводка)
                float alphaAround = 0.0;
                alphaAround += tex2D(_MainTex, IN.texcoord + float2(_OutLineSpread,  _OutLineSpread)).a;
                alphaAround += tex2D(_MainTex, IN.texcoord - float2(_OutLineSpread,  _OutLineSpread)).a;
                alphaAround += tex2D(_MainTex, IN.texcoord + float2(-_OutLineSpread, _OutLineSpread)).a;
                alphaAround += tex2D(_MainTex, IN.texcoord - float2(-_OutLineSpread, _OutLineSpread)).a;

                // Если сам спрайт видим, показываем его
                if (spriteColor.a > 0.1f)
                {
                    return spriteColor;
                }

                // Если пиксели вокруг есть, рисуем обводку
                if (alphaAround > 0.1f)
                {
                    return _OutlineColor*4;
                }

                // Прозрачный фон
                return fixed4(0, 0, 0, 0);
            }
            ENDCG
        }
    }
    Fallback Off
}
