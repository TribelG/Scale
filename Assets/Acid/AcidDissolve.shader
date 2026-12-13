Shader "Industrial/AcidDissolve" {
 Properties{_BaseMap("Texture",2D)="white"{} _BaseColor("Color",Color)=(1,1,1,1) _Dissolve("Dissolve",Range(0,1))=0}
 SubShader{Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"} Pass{Tags{"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
 CBUFFER_START(UnityPerMaterial) float4 _BaseMap_ST,_BaseColor;float _Dissolve; CBUFFER_END
 struct A{float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;};struct V{float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;float3 local:TEXCOORD3;};
 V vert(A a){V o;o.w=TransformObjectToWorld(a.p.xyz);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(a.n);o.uv=TRANSFORM_TEX(a.uv,_BaseMap);o.local=a.p.xyz;return o;}
 half4 frag(V i):SV_Target{float grain=frac(sin(dot(floor(i.local*85),float3(12.9898,78.233,37.719)))*43758.5453);float edge=grain-_Dissolve;clip(edge);float3 color=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb*_BaseColor.rgb;Light l=GetMainLight();color*=max(SampleSH(normalize(i.n)),.15)+l.color*saturate(dot(normalize(i.n),l.direction));color+=float3(.15,.8,.02)*(1-smoothstep(0,.08,edge))*step(.001,_Dissolve);return half4(color,1);}
 ENDHLSL }} }
