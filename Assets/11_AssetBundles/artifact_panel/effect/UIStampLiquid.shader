Shader "UI/StampLiquidFullV8" {
Properties {
 [PerRendererData] _MainTex("Sprite",2D)="white"{}
 _Color("Tint",Color)=(1,1,1,1)
 _Shape("Soft mask",2D)="black"{}
 _MaskScale("Mask Scale",Float)=1.1
 _IdleNoise("Idle Noise (RG)",2D)="gray"{}
 _IdleStrength("Idle Strength",Float)=0
 _IdleTiling("Idle Tiling",Float)=1.5
 _IdleOffset("Idle Offset",Vector)=(0,0,0,0)
 _SpriteUVBounds("Sprite UV Bounds",Vector)=(0,0,1,1)
 _Active("Active",Float)=0
 _T("Progress",Float)=0
 _Spread("Spread",Float)=.065
 _PressAttack("Press Attack",Float)=.20
 _PressRecovery("Press Recovery End",Float)=.75
 _Depth("Depth",Float)=.32
 _Wave("Wave",Float)=.42
 _Distort("Distort",Float)=.012
 _Center("Center",Vector)=(.5,.5,0,0)
 _Inv("Inverse",Vector)=(2,0,0,2)
 _Rect("Drawing Rect",Vector)=(0,0,1,1)
 _StencilComp("Stencil Comparison",Float)=8
 _Stencil("Stencil ID",Float)=0
 _StencilOp("Stencil Operation",Float)=0
 _StencilWriteMask("Stencil Write Mask",Float)=255
 _StencilReadMask("Stencil Read Mask",Float)=255
 _ColorMask("Color Mask",Float)=15
 [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip("Alpha Clip",Float)=0
}
SubShader {
 Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
 Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
 Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha ColorMask [_ColorMask]
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
 #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
 #include "UnityCG.cginc"
 #include "UnityUI.cginc"
 struct app { float4 vertex:POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; };
 struct v2f { float4 pos:SV_POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; float2 local:TEXCOORD1; float2 clipPos:TEXCOORD2; };
 sampler2D _MainTex,_Shape,_IdleNoise; float4 _Color,_TextureSampleAdd,_ClipRect,_Center,_Inv,_Rect;
 float _Active,_T,_Spread,_Depth,_Wave,_Distort,_MaskScale;
 float _PressAttack,_PressRecovery;
 float _IdleStrength,_IdleTiling; float4 _IdleOffset,_SpriteUVBounds,_MainTex_TexelSize;
 v2f vert(app v) {
  v2f o; o.local=(v.vertex.xy-_Rect.xy)/max(_Rect.zw,float2(.001,.001));
  float t=saturate(_T); float attack=clamp(_PressAttack,.01,.95);
  float recovery=clamp(_PressRecovery,attack+.001,1.0);
  float press=smoothstep(0.0,attack,t)*(1.0-smoothstep(attack,recovery,t))*_Active;
  float2 mid=_Rect.xy+_Rect.zw*.5; v.vertex.xy+=(v.vertex.xy-mid)*_Spread*press;
  o.pos=UnityObjectToClipPos(v.vertex); o.clipPos=v.vertex.xy; o.uv=v.uv; o.color=v.color*_Color; return o;
 }
 float maskAt(float2 p) { float2 u=p+.5; float valid=step(0,u.x)*step(0,u.y)*step(u.x,1)*step(u.y,1); return tex2D(_Shape,saturate(u)).r*valid; }
 float field(float2 p,float t) {
  // Negative height follows the entire frame alpha, including the handle and holes.
  float m=maskAt(p);
  float dent=-m*_Depth*(1-smoothstep(.32,1,t));
  float scale=1.0+t*1.45;
  float wave=maskAt(p/scale)-maskAt(p/(scale+.13));
  return dent+wave*_Wave*(1-t)*(1-t);
 }
 fixed4 frag(v2f i):SV_Target {
  float4 baseCol=tex2D(_MainTex,i.uv)+_TextureSampleAdd;
  // Derivatives are evaluated outside the effect branches.
  float2 du=ddx(i.uv),dv=ddy(i.uv),lx=ddx(i.local),ly=ddy(i.local);
  float det=lx.x*ly.y-lx.y*ly.x;
  float edge=smoothstep(0,.08,min(min(i.local.x,i.local.y),min(1-i.local.x,1-i.local.y)));
  float2 localShift=float2(0,0);
  float shade=0;
  if(_IdleStrength>0) {
   float2 noise=tex2D(_IdleNoise,i.local*_IdleTiling+_IdleOffset.xy).rg*2-1;
   localShift+=noise*_IdleStrength*edge;
  }
  if(_Active>.5) {
   float2 d=i.local-_Center.xy; float2 p=float2(dot(_Inv.xy,d),dot(_Inv.zw,d));
   p/=max(_MaskScale,.001);
   float t=saturate(_T); float2 e=float2(.012,0); float h=field(p,t);
   float2 g=float2(field(p+e,t)-field(p-e,t),field(p+e.yx,t)-field(p-e.yx,t));
   localShift+=g*_Distort*edge;
   shade=clamp(h*.32+dot(g,float2(-.95,1.25)),-.35,.35);
  }
  if((_Active>.5 || _IdleStrength>0) && abs(det)>1e-10) {
   // Convert local UV displacement to sprite/atlas UV displacement.
   float2 k=float2(ly.y*localShift.x-ly.x*localShift.y,-lx.y*localShift.x+lx.x*localShift.y)/det;
   float2 shift=du*k.x+dv*k.y;
   // Stay inside this sprite's atlas rectangle, even with bilinear filtering.
   float2 halfTexel=abs(_MainTex_TexelSize.xy)*.5;
   float2 low=_SpriteUVBounds.xy+halfTexel;
   float2 high=max(low,_SpriteUVBounds.zw-halfTexel);
   float2 target=i.uv+shift;
   float2 safeUV=clamp(target,low,high);
   float4 warped=tex2D(_MainTex,safeUV)+_TextureSampleAdd;
   // Reject displaced samples near transparent or antialiased silhouette edges.
   float2 guard=abs(shift)+abs(_MainTex_TexelSize.xy)*1.5;
   float a=baseCol.a;
   a=min(a,(tex2D(_MainTex,clamp(i.uv+float2(guard.x,guard.y),low,high))+_TextureSampleAdd).a);
   a=min(a,(tex2D(_MainTex,clamp(i.uv+float2(-guard.x,guard.y),low,high))+_TextureSampleAdd).a);
   a=min(a,(tex2D(_MainTex,clamp(i.uv+float2(guard.x,-guard.y),low,high))+_TextureSampleAdd).a);
   a=min(a,(tex2D(_MainTex,clamp(i.uv-guard,low,high))+_TextureSampleAdd).a);
   float2 margin=min(i.uv-low,high-i.uv);
   float border=saturate(min(margin.x/max(guard.x,1e-6),margin.y/max(guard.y,1e-6)));
   float weight=smoothstep(.90,.995,min(a,warped.a))*smoothstep(0,1,border);
   baseCol.rgb=lerp(baseCol.rgb,warped.rgb,weight);
  }
  // Preserve original alpha and existing stamp shading.
  baseCol.rgb=shade>=0?lerp(baseCol.rgb,1-(1-baseCol.rgb)*.42,shade):baseCol.rgb*(1+shade);
  fixed4 col=baseCol*i.color;
  #ifdef UNITY_UI_CLIP_RECT
  col.a*=UnityGet2DClipping(i.clipPos,_ClipRect);
  #endif
  #ifdef UNITY_UI_ALPHACLIP
  clip(col.a-.001);
  #endif
  return col;
 }
 ENDCG
 }
}
}
