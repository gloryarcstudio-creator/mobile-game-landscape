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
// Step U1129: the walls of the crags. They were one soft brown sheet; now they are courses of the same limestone, thick ones and thin ones, broken into blocks by joints that stand anywhere, no two courses alike.
// Every block is lighter at its upper rim and darker below, and here and there moss sits on a course. p: the place; bend: a noise that makes the courses crooked (about 0); rough: a fine noise, 0 to 1
float3 Cliff(float3 p,float bend,float rough,float grain,float3 moss,float pixel)
{
 float v=p.y*4.3+bend*2.1+(rough-.5)*.22; v+=.42*sin(v*1.7+.6)+.22*sin(v*4.3+1.); float course=floor(v), f=v-course;
 float4 bed=Luck(float2(course*3.+11.,course+5.)); float size=lerp(.75,1.7,bed.x); float2 q=p.xz*size+bed.yz*17.+float2(rough-.5,.5-rough)*.16+bend*.35, cell=floor(q); float a=9., b=9.; float4 own=0, next=0;
 for(int k=0;k<9;k++) { float2 o=float2(k%3-1,k/3-1); float4 luck=Luck(cell+o+course*7.); float2 r=o+.08+.84*luck.xy-(q-cell); float d=dot(r,r); if(d<a) { b=a; next=own; a=d; own=luck; } else if(d<b) { b=d; next=luck; } }
 // a joint runs through the whole course between some of the blocks, and dies away half way up between others
 float joint=(sqrt(b)-sqrt(a))*.5/size, inner=smoothstep(.0,.14,joint), reach=frac(own.w*3.1+next.w*3.1); joint+=.05*smoothstep(reach*1.5-.35,reach*1.5+.05,f)*step(reach,.93)+.2*step(.62,reach);
 float lower=f/4.3, upper=(1.-f)/4.3, soft=clamp(pixel*1.6,.0022,max(pixel*1.2,.007)), wide=.002+.009*rough;
 float open=1.-smoothstep(wide-soft*.6,wide+soft,min(joint,min(lower,upper)+.004)), clear=1.-smoothstep(.035,.10,pixel);
 float3 stone=lerp(lerp(float3(.345,.322,.285),float3(.430,.372,.285),own.z*.45+bed.w*.55),float3(.330,.335,.330),.6*smoothstep(.70,.85,bed.z))*(.84+.20*own.w+.14*bed.y)*lerp(1.,grain,1.1);
 stone*=1.+clear*(.30*smoothstep(.060,.0,upper)-.30*smoothstep(.095,.0,lower)-.04);
 stone=lerp(stone,moss,clear*.80*smoothstep(.04,-.02,upper+.06-(.06+.07*own.x)*inner+(rough-.5)*.07)*smoothstep(.50,.62,bed.y*.5+own.y*.5));
 return stone*(1.-.50*open*clear);
}
#endif
