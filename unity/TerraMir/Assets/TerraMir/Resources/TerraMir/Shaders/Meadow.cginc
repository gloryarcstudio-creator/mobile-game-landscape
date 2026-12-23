// Step U739: the green of the meadows, for the ground (Land.shader) and the blades of grass on it (Lawn.shader): dry sunny patches, deep clover, and small tufts between them.
// Core/Lawn.cs has the same noise, so that grass stands thick where the ground is deep green.
#ifndef TERRAMIR_MEADOW
#define TERRAMIR_MEADOW
float hash452(float2 p) { p=frac(p*float2(.1031,.11369)); p+=dot(p,p.yx+19.19);return frac(p.x*p.y); }
float noise452(float2 p)
{
 float2 i=floor(p),f=frac(p); f=f*f*(3.-2.*f);
 return lerp(lerp(hash452(i),hash452(i+float2(1,0)),f.x),lerp(hash452(i+float2(0,1)),hash452(i+1.),f.x),f.y);
}
// uv: the place in the world, x and z; wood: how much of the forest's darker green
float3 Meadow(float2 uv,float wood)
{
 float patches=noise452(uv*.34+7.3)*.62+noise452(uv*.91+float2(3.1,19.7))*.38, tuft=noise452(uv*2.7+float2(41.,5.));
 return lerp(float3(1.02,1.11,.96),float3(.68,1.08,1.10),wood)*lerp(float3(.98,.80,1.35),float3(1.88,1.03,1.45),smoothstep(.22,.78,patches))*(.90+.20*tuft);
}
#endif
