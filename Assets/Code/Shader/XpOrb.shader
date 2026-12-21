Shader "Custom/SpriteTint"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture (greyscale)", 2D) = "white" {}
        _ShadowBrightness ("Shadow Brightness", Range(0,1)) = 0.3
        _HighlightAmount ("Highlight Amount", Range(0,1)) = 0.6
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _ShadowBrightness;
            float _HighlightAmount;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color; // SpriteRenderer.color arrives here
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 tex = tex2D(_MainTex, i.uv);
                float grey = dot(tex.rgb, float3(0.299, 0.587, 0.114));

                float3 tint = i.color.rgb;
                float3 shadow = tint * _ShadowBrightness;
                float3 highlight = lerp(tint, float3(1, 1, 1), _HighlightAmount);

                // 0 -> shadow, 0.5 -> tint, 1 -> highlight
                float3 col = grey < 0.5
                    ? lerp(shadow, tint, grey * 2.0)
                    : lerp(tint, highlight, (grey - 0.5) * 2.0);

                return fixed4(col, tex.a * i.color.a);
            }
            ENDCG
        }
    }
}