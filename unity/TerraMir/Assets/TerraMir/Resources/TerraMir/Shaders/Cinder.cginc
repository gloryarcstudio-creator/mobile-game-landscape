// Step U972: the volcano of the Warm land (Core/Volcano): dark basalt walls, rusty near the rim, and ledges of ash with green in the lower ones. For the ground (Land.shader) and the stones on it (Stone.shader).
// _Volcano: the middle of its crater in the world (x, z), how far its ash lies, 1 where there is one; _VolcanoGlow: how much its lake lights the crater from below, and how high that lake stands.
#ifndef TERRAMIR_CINDER
#define TERRAMIR_CINDER
float4 _Volcano, _VolcanoGlow;
// how much of a place is of it: x; how far it is from the middle: y. rough: any even noise about nought
float2 Cinder(float3 p,float rough)
{
 float far=length(p.xz-_Volcano.xy), w=_Volcano.w*(1.-smoothstep(_Volcano.z*.62,_Volcano.z,far+rough*2.4))*smoothstep(1.02,1.32,p.y+rough*.4);
 return float2(w,far);
}
// grit: the light of the rock's picture, about .4; rust: 0..1
float3 Basalt(float grit,float rust) { return lerp(float3(.088,.076,.074),float3(.30,.098,.042),rust)*(.30+grit*1.75); }
// Step U1122: lava that cooled slowly stands in columns. They stand in rings round the crater, half as many again wherever they would get too wide, and lean back with the wall. Each has its own width, its own shade and
// its own breaks across; the light runs over it from one edge to the other and the joints between are dark. x: how light, y: its own number. pixel: how much of the map one point of the screen covers
float2 Columns(float3 p,float2 bend,float pixel)
{
 float2 d=p.xz-_Volcano.xy; float far=length(d), ring=floor(log2(max(far,.6)*.25)*1.7095), x=atan2(d.y,d.x)*.1591549*floor(140.*exp2(ring*.585)+.5); x+=.34*sin(x*2.3+ring)+bend.x*.55+bend.y*.10;
 float at=floor(x), g=x-at-.5, own=frac(at*.7548777+ring*.31), rim=.5-abs(g), clear_=1.-smoothstep(.045,.13,pixel);
 float across=p.y*2.3+own*7.3+g*.35*(own-.5), cut=abs(frac(across)-.5), step_=frac(own*5.7+floor(across+.5)*.37);
 float light=(.70+.42*own+.16*step_)*(1.+.80*g)*lerp(.34,1.,smoothstep(.0,.11,rim))*lerp(.60,1.,smoothstep(.012,.05,cut));
 return float2(lerp(1.,light,clear_),own);
}
// the light of the lake upon the walls round it
float3 CraterGlow(float3 p,float3 n,float far)
{
 float2 way=(_Volcano.xy-p.xz)/max(far,.05); float down=p.y-_VolcanoGlow.y;
 return float3(1.,.235,.040)*_VolcanoGlow.x*_Volcano.w*exp(-far*far*.16)*saturate(1.-down*.36)*saturate(.25+.75*dot(n.xz,way)+.15*n.y)*step(far,4.);
}
#endif
