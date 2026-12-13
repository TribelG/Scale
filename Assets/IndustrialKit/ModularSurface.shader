Shader "Industrial/ModularSurface"
{
 Properties {
  _BaseColor("Panel color",Color)=(.75,.78,.78,1)
  _Accent("Indicator color",Color)=(.08,.6,.8,1)
  _PanelSize("Panel size in meters",Float)=2
  _Pattern("Pattern: panel, vent, equipment, door, board, switch, entry, exit",Float)=0
  _Metallic("Metallic",Range(0,1))=.2
  _BaseMap("Base map",2D)="white"{}
  _Cull("Cull",Float)=2
  _Cutoff("Cutoff",Float)=.5
 }
 SubShader {
 Tags {"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline"}
 Pass {
 Name "ForwardLit"
 Tags {"LightMode"="UniversalForwardOnly"}
 HLSLPROGRAM
 #pragma vertex Vert
 #pragma fragment Frag
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #pragma multi_compile _ _ADDITIONAL_LIGHTS
 #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
 #pragma multi_compile_fog
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float4 _BaseColor,_Accent; float _PanelSize,_Pattern,_Metallic,_Cutoff; float4 _BaseMap_ST;
 CBUFFER_END
 TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
 struct A {float4 positionOS:POSITION;float3 normalOS:NORMAL;};
 struct V {float4 positionCS:SV_POSITION;float3 world:TEXCOORD0;float3 normal:TEXCOORD1;float3 metric:TEXCOORD2;float3 localNormal:TEXCOORD3;float fog:TEXCOORD4;};
 V Vert(A i){V o;o.world=TransformObjectToWorld(i.positionOS.xyz);o.positionCS=TransformWorldToHClip(o.world);o.normal=TransformObjectToWorldNormal(i.normalOS);o.localNormal=i.normalOS;float3 scale=float3(length(unity_ObjectToWorld._m00_m10_m20),length(unity_ObjectToWorld._m01_m11_m21),length(unity_ObjectToWorld._m02_m12_m22));o.metric=i.positionOS.xyz*scale;o.fog=ComputeFogFactor(o.positionCS.z);return o;}
 float stripe(float v,float width){return 1-smoothstep(width,width+.008,v);}
 half4 Frag(V i):SV_Target {
 float3 n=normalize(i.normal);float3 an=abs(n);
 float2 uv=an.x>an.y&&an.x>an.z?i.world.zy:an.y>an.z?i.world.xz:i.world.xy;
 uv/=max(.25,_PanelSize);
 float3 color=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,uv).rgb*_BaseColor.rgb;
 InputData lighting=(InputData)0;
 lighting.positionWS=i.world;lighting.normalWS=n;lighting.viewDirectionWS=GetWorldSpaceNormalizeViewDir(i.world);
 lighting.shadowCoord=TransformWorldToShadowCoord(i.world);lighting.bakedGI=SampleSH(n);
 lighting.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.positionCS);lighting.shadowMask=half4(1,1,1,1);
 SurfaceData surface=(SurfaceData)0;surface.albedo=color;surface.metallic=_Metallic;surface.smoothness=.32;surface.normalTS=half3(0,0,1);surface.occlusion=1;surface.alpha=1;
 float3 result=UniversalFragmentPBR(lighting,surface).rgb;
 return half4(MixFog(result,i.fog),1);
 }
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}


