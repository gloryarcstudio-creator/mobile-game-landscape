// Step U1138: rock from close by. On a walk one stands a step from the terrace's wall, and its one painted picture was drawn out over the whole screen like a cloth. There the stone is broken into flat chips, wider
// than they are high, each turned a little to the light or away from it, with a hair of a crack between some of them, and those into smaller ones. From the usual height nothing of this is reached.
#ifndef TERRAMIR_CHISEL
#define TERRAMIR_CHISEL
#include "Luck.cginc"
// how light the chip at q is, about 1; soft: how wide a dot of the screen is there, in q
float Facets(float3 q,float soft)
{
 float3 base=floor(q-.5), to=0, over=0; float a=9., b=9.; float4 own=.5, next=.5;
 for(int k=0;k<8;k++)
 {
  float3 o=base+float3(k%2,(k/2)%2,k/4); float4 luck=Flake(o); float3 r=q-o-.5-(luck.xyz-.5)*.56; float d=dot(r,r);
  if(d<a) { b=a; next=own; over=to; a=d; own=luck; to=r; } else if(d<b) { b=d; next=luck; over=r; }
 }
 float edge=sqrt(b)-sqrt(a); float3 sun=float3(.42,.92,-.36);
 float mine=dot(own.xyz-.5,sun)*.9+dot(to,sun)*.55, its=dot(next.xyz-.5,sun)*.9+dot(over,sun)*.55;
 float crack=(1.-smoothstep(.015,.045+soft*1.5,edge))*smoothstep(.52,.62,frac(own.w+next.w))/(1.+soft*6.);
 return 1.+.36*lerp((mine+its)*.5,mine,smoothstep(0.,.02+soft*1.5,edge))-.38*crack;
}
// p: the place; bend: a noise that keeps the edges from being ruled (about 0); pixel: how wide a dot of the screen is there; about 1
float Chisel(float3 p,float3 bend,float pixel)
{
 float near=_GroundFine*(1.-smoothstep(.0038,.0085,pixel)), light=1.;
 UNITY_BRANCH if(near>.004)
 {
  float3 q=float3(p.x*.88+p.z*.47,p.y*1.7+p.x*.12,p.z*.88-p.x*.47)*4.7+bend; light=lerp(1.,Facets(q,pixel*6.),near);
  float close=near*(1.-smoothstep(.0014,.0034,pixel)); UNITY_BRANCH if(close>.004) light*=lerp(1.,1.+(Facets(q*3.3+bend*1.7+5.,pixel*20.)-1.)*.62,close);
 }
 return light;
}
#endif
