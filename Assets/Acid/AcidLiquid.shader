Shader "Industrial/AcidLiquid" {
 Properties{_Deep("Deep green",Color)=(.012,.045,.009,1) _Light("Surface green",Color)=(.045,.14,.018,1)}
 SubShader{Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"} Pass{Tags{"LightMode"="UniversalForwardOnly"} Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 CBUFFER_START(UnityPerMaterial) float4 _Deep,_Light; CBUFFER_END
 struct A{float4 p:POSITION;};struct V{float4 p:SV_POSITION;float3 w:TEXCOORD0;};
 float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
 float noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
 float height(float2 p){float t=_Time.y;return sin(dot(p,float2(1.7,.8))+t*.55)*.012+sin(dot(p,float2(-.9,2.1))-t*.43)*.008+sin(dot(p,float2(3.2,-1.8))+t*.7)*.003;}
 V vert(A a){V o;o.w=TransformObjectToWorld(a.p.xyz);o.w.y+=height(o.w.xz);o.p=TransformWorldToHClip(o.w);return o;}
 half4 frag(V i):SV_Target{
 float2 p=i.w.xz;float t=_Time.y;
 float a=dot(p,float2(1.7,.8))+t*.55,b=dot(p,float2(-.9,2.1))-t*.43,c=dot(p,float2(3.2,-1.8))+t*.7;
 float2 derivative=cos(a)*float2(1.7,.8)*.012+cos(b)*float2(-.9,2.1)*.008+cos(c)*float2(3.2,-1.8)*.003;
 float3 n=normalize(float3(-derivative.x*2.2,1,-derivative.y*2.2));
 float2 flow=p*.8+float2(t*.012,-t*.008);float cloud=noise(flow+noise(flow*.6)*.8)*.65+noise(flow*2.7)*.35;
 float3 albedo=lerp(_Deep.rgb,_Light.rgb,smoothstep(.15,.85,cloud));
 Light l=GetMainLight(TransformWorldToShadowCoord(i.w));float3 v=GetWorldSpaceNormalizeViewDir(i.w);
 float fresnel=.025+.18*pow(1-saturate(dot(n,v)),5);
 float3 reflection=GlossyEnvironmentReflection(reflect(-v,n),i.w,.2,1);
 float sheen=pow(saturate(dot(n,normalize(l.direction+v))),90)*.09;
 float3 color=albedo*(.75+max(SampleSH(n),.1)+l.color*saturate(dot(n,l.direction))*l.shadowAttenuation*.55);
 color=lerp(color,reflection,fresnel)+l.color*sheen*l.shadowAttenuation;
 return half4(color,1);}
 ENDHLSL }} }

