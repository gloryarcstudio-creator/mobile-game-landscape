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
// the light of the lake upon the walls round it
float3 CraterGlow(float3 p,float3 n,float far)
{
 float2 way=(_Volcano.xy-p.xz)/max(far,.05); float down=p.y-_VolcanoGlow.y;
 return float3(1.,.235,.040)*_VolcanoGlow.x*_Volcano.w*exp(-far*far*.16)*saturate(1.-down*.36)*saturate(.25+.75*dot(n.xz,way)+.15*n.y)*step(far,4.);
}
#endif
