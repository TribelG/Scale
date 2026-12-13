Shader "Industrial/NeonHaze"
{
 Properties{[HDR]_Color("Scattering color",Color)=(.05,.2,.3,1) _Density("Density",Range(0,1))=.12}
 SubShader{Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}Pass{
 Tags{"LightMode"="UniversalForward"} Cull Front ZWrite Off ZTest Always Blend One OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
 CBUFFER_START(UnityPerMaterial) float4 _Color;float _Density; CBUFFER_END
 struct A{float4 p:POSITION;};struct V{float4 p:SV_POSITION;float3 w:TEXCOORD0;};
 V vert(A a){V o;o.w=TransformObjectToWorld(a.p.xyz);o.p=TransformWorldToHClip(o.w);return o;}
 half4 frag(V i):SV_Target{
 float3 origin=_WorldSpaceCameraPos,ray=normalize(i.w-origin);float3 ro=TransformWorldToObject(origin),rd=mul((float3x3)unity_WorldToObject,ray);
 float3 a=(-.5-ro)/(rd+1e-7),b=(.5-ro)/(rd+1e-7);float3 lo=min(a,b),hi=max(a,b);float near=max(max(lo.x,lo.y),lo.z),far=min(min(hi.x,hi.y),hi.z);near=max(near,0);
 float2 uv=GetNormalizedScreenSpaceUV(i.p);float depth=SampleSceneDepth(uv);
 #if !UNITY_REVERSED_Z
 depth=lerp(UNITY_NEAR_CLIP_VALUE,1,depth);
 #endif
 float3 surface=ComputeWorldSpacePosition(uv,depth,UNITY_MATRIX_I_VP);far=min(far,length(surface-origin));
 if(far<=near)return 0;float stepSize=(far-near)/12;float optical=0;
 for(int j=0;j<12;j++){float3 p=ro+rd*(near+(j+.5)*stepSize);float edge=saturate(1-abs(p.x)*2)*saturate(1-abs(p.z)*2);float height=saturate(p.y+.5);float mist=.8+.2*sin(p.x*11+_Time.y*.12)*sin(p.y*9+p.z*8-_Time.y*.07);optical+=pow(edge,.7)*height*mist*_Density*stepSize;}
 float alpha=1-exp(-optical);return half4(_Color.rgb*alpha,alpha);
 }
 ENDHLSL}}}
