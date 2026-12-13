Shader "Hidden/Scale/MenuBackdrop"
{
 Properties{_MainTex("Source",2D)="white"{} _MenuTime("Time",Float)=0 _Aspect("Aspect",Float)=1.6 _Pointer("Pointer",Vector)=(0,0,0,0)}
 SubShader{Tags{"RenderType"="Opaque"}Pass{ZTest Always ZWrite Off Cull Off
 HLSLPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 float _MenuTime,_Aspect;float4 _Pointer;
 float roundedBox(float3 p,float3 b,float r){float3 q=abs(p)-b;return length(max(q,0))+min(max(q.x,max(q.y,q.z)),0)-r;}
 float2 rotate2(float2 p,float a){float s=sin(a),c=cos(a);return float2(c*p.x-s*p.y,s*p.x+c*p.y);}
 float3 cubeLocal(float3 p){p.y-=1.22+sin(_MenuTime*.6)*.07;p.xz=rotate2(p.xz,_MenuTime*.13+.4);p.xy=rotate2(p.xy,-.11);return p;}
 float2 world(float3 p){float2 d=float2(p.y+.55,1);float pedestal=roundedBox(p-float3(0,-.29,0),float3(1.15,.12,1.15),.07);if(pedestal<d.x)d=float2(pedestal,2);
 float cube=roundedBox(cubeLocal(p),float3(.62,.62,.62),.055);if(cube<d.x)d=float2(cube,3);
 float ring=length(float2(length(p.xz)-1.04,p.y+.13))-.015;if(ring<d.x)d=float2(ring,4);
 float wall=4.5-p.z;if(wall<d.x)d=float2(wall,5);return d;}
 float3 normalAt(float3 p){float2 e=float2(.002,0);return normalize(float3(world(p+e.xyy).x-world(p-e.xyy).x,world(p+e.yxy).x-world(p-e.yxy).x,world(p+e.yyx).x-world(p-e.yyx).x));}
 float shadow(float3 p,float3 light){float distanceToLight=length(light-p);float3 direction=(light-p)/distanceToLight;float result=1,t=.035;for(int j=0;j<14;j++){float h=world(p+direction*t).x;result=min(result,10*h/t);t+=clamp(h,.05,.6);if(t>distanceToLight||result<.01)break;}return saturate(result);}
 float3 shade(float3 p,float3 rd,float id){float3 n=normalAt(p),base=float3(.075,.105,.13),emission=0;
 if(id<1.5){float2 f=abs(frac(p.xz/2)-.5);float seam=smoothstep(.487,.499,max(f.x,f.y));base=lerp(float3(.075,.095,.11),float3(.018,.027,.035),seam);}
 else if(id<2.5){base=float3(.16,.19,.22);float edge=smoothstep(1.06,1.14,max(abs(p.x),abs(p.z)));emission=float3(.015,.38,.48)*edge*step(-.25,p.y);}
 else if(id<3.5){float3 q=cubeLocal(p),a=abs(q);float2 uv=a.x>a.y&&a.x>a.z?q.zy:a.y>a.z?q.xz:q.xy;float2 edge=abs(uv);float seam=1-smoothstep(.015,.026,abs(max(edge.x,edge.y)-.48));float inset=1-smoothstep(.36,.43,max(edge.x,edge.y));base=lerp(float3(.48,.53,.55),float3(.29,.34,.36),inset*.4);base=lerp(base,float3(.025,.055,.07),seam);float ring=1-smoothstep(.012,.024,abs(length(uv)-.22));emission=float3(.015,.42,.55)*ring;float dotCore=1-smoothstep(.035,.045,max(edge.x,edge.y));emission+=float3(.6,.22,.035)*dotCore;}
 else if(id<4.5){base=float3(.05,.2,.24);emission=float3(.03,1.1,1.5);}
 else {float seam=1-smoothstep(.006,.013,abs(frac(p.x*.35)-.5));base=float3(.025,.043,.062)*(1-seam*.55);float strip=1-smoothstep(.016,.03,abs(frac(p.x*.22)-.5));emission=float3(.015,.16,.22)*strip;}
 float3 key=float3(-3.2,5,-3.5),fill=float3(4,2.6,-1);float3 l=normalize(key-p),l2=normalize(fill-p);float s=shadow(p+n*.01,key);float ao=1;for(int k=1;k<=3;k++){float h=k*.09;ao-=max(0,h-world(p+n*h).x)*.65;}ao=saturate(ao);
 float3 color=base*(float3(.055,.085,.12)*ao+float3(.8,.95,1.1)*saturate(dot(n,l))*s+float3(.3,.18,.1)*saturate(dot(n,l2))*.6);float spec=pow(saturate(dot(n,normalize(l-rd))),55)*.32*s;color+=float3(.65,.85,1)*spec+emission;
 float fog=1-exp(-length(p-float3(4,2.8,-6))*.018);return lerp(color,float3(.025,.06,.085),fog);}
 half4 frag(v2f_img i):SV_Target{float2 uv=i.uv;float2 q=(uv-.5)*float2(_Aspect,1);q.x-=.33;
 float3 ro=float3(4+_Pointer.x*.08,2.8+_Pointer.y*.06,-6),target=float3(0,.95,0);float3 forward=normalize(target-ro),right=normalize(cross(forward,float3(0,1,0))),up=cross(right,forward);float3 rd=normalize(forward*1.65+right*q.x+up*q.y);
 float t=0,id=0;for(int j=0;j<64;j++){float2 d=world(ro+rd*t);if(d.x<.002){id=d.y;break;}t+=d.x*.85;if(t>28)break;}
 float3 color=id>0?shade(ro+rd*t,rd,id):float3(.02,.045,.065);color=1-exp(-color*1.8);
 // Left-side negative space for text, and a subtle vignette.
 color*=lerp(.18,1,smoothstep(.18,.65,uv.x));color*=1-.4*dot(uv-.5,uv-.5);
 for(int k=0;k<8;k++){float2 dotPosition=float2(frac(k*.618+.35),frac(k*.381+_MenuTime*.008));float2 delta=(uv-dotPosition)*float2(_Aspect,1);color+=float3(.05,.15,.18)*exp(-dot(delta,delta)*160000);}
 return half4(color,1);}
 ENDHLSL}}
}

