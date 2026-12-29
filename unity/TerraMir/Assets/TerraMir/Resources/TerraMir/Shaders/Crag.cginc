// Step U1113: the ground of the crags. One yellow-green sheet with the grain of the rock lay there, turf and stone mixed half and half in every dot. Now it is slabs of grey limestone, no two alike, that lie
// in low mountain turf: here they touch with moss in the cracks, there the turf has grown over all but a few.
#ifndef TERRAMIR_CRAG
#define TERRAMIR_CRAG
// uv: the place; bend: a noise that makes the edges crooked; grown: how far the turf has come over the stones, 0 to 1; grain: the picture of the rock (about 1); rough: a fine noise that breaks the rims; pixel: how wide a dot of the screen is there
float3 Crag(float2 uv,float2 bend,float grown,float grain,float rough,float3 turf,float pixel)
{
 float2 q=uv*1.12+bend, cell=floor(q), f=q-cell, to=0; float a=9., b=9.; float4 own=0;
 for(int k=0;k<9;k++)
 {
  float2 o=float2(k%3-1,k/3-1); float4 luck=Luck(cell+o); float2 r=o+.10+.80*luck.xy-f; float d=dot(r,r);
  if(d<a) { b=a; a=d; to=r; own=luck; } else b=min(b,d);
 }
 float edge=sqrt(b)-sqrt(a), gap=lerp(.045,1.15,grown)+(rough-.5)*.13+(1.-grain)*.11, soft=max(pixel*1.3,.012), slab=smoothstep(gap-soft,gap+soft,edge);
 // the sun comes from one side: a slab is light at that rim and dark at the other, and throws a narrow shade on the turf
 float side=dot(to/max(sqrt(a),.001),float2(.62,-.78)), rim=1.-smoothstep(.0,.20,edge-gap), near=smoothstep(.16,.0,gap-edge)*(1.-slab)*(1.-smoothstep(.30,.62,gap));
 float3 stone=lerp(float3(.330,.318,.290),float3(.410,.365,.285),own.z)*(.80+.42*own.w)*lerp(1.,grain,.85)*(1.+rim*(.24*side-.05));
 stone=lerp(stone,turf*.80,.85*smoothstep(.02,-.03,edge-gap-.34*own.x*own.x+(rough-.5)*.34)*smoothstep(.45,.60,own.x));       // moss creeps over the rim of some
 return lerp(turf*(1.-near*(.34-.16*side)),stone,slab);
}
#endif
