// Step U1116: snow that the wind has worked on. It was one white sheet from house to house. Now it lies in low drifts, long and gentle on the side of the wind and with a blue shade behind the crest, and here and there
// somebody has gone over it: a fox in one line, print before print, an elk in two rows.
#ifndef TERRAMIR_DRIFTS
#define TERRAMIR_DRIFTS
// the print of a foot in the snow: 1 in its middle, 0 beyond its rim, a little below 0 at the rim, where the snow is pressed up
float Print(float2 o,float2 half_,float soft) { float d=length(o/half_); return (1.-smoothstep(1.-soft,1.+soft,d))-.35*smoothstep(1.,1.25,d)*(1.-smoothstep(1.25,1.8,d)); }
// lane: how far apart the ways lie, dir: which way they go, two: how far to either side the feet are set, step_: how long a step is
float Track(float2 uv,float2 dir,float lane,float two,float step_,float2 half_,float seed,float pixel)
{
 float a=dot(uv,dir), b=dot(uv,float2(-dir.y,dir.x)); b+=.55*sin(a*.42+seed)+.20*sin(a*1.13+seed*2.); float row=floor(b/lane), off=b-(row+.5)*lane; float4 luck=Luck(float2(row,seed)); off+=(luck.x-.5)*lane*.5;
 float n=floor(a/step_), side=(frac(n*.5)<.25 ? -1. : 1.)*two; float on=step(.52,noise452(float2(a*.13+luck.y*50.,row*3.7+seed)))*step(luck.z,.62), soft=clamp(pixel/half_.x,.12,1.);
 return on*Print(float2(a-(n+.5)*step_,off-side),half_,soft)*saturate(half_.x*2.2/max(pixel,.001)-.35);
}
float3 Drifts(float3 powder,float2 uv,float macro,float lobe,float blade,float pixel)
{
 float a=dot(uv,float2(.83,.56)), b=dot(uv,float2(-.56,.83)), wide=noise452(float2(a*.31,b*.55)+9.), at=a*.62+wide*2.3+(lobe-.5)*.16+(blade-.5)*.05, s=frac(at), much=smoothstep(.30,.62,noise452(uv*.37+float2(61.,19.)));
 // right behind the crest the shade is deep and thins out, further on the snow climbs into the light until the next crest
 float blur=clamp(pixel*1.6,.025,.35), crisp=smoothstep(0.,blur,s), lee=(1.-smoothstep(.05,.62,s))*crisp, sunny=smoothstep(.45,1.,s)+(1.-crisp);
 float3 r=powder*lerp(1.,float3(.70,.82,.985),lee*lee*much*.85)*(1.+.075*sunny*much); r*=lerp(1.,float3(.955,.975,1.),(1.-much)*smoothstep(.35,.75,wide));
 // the finest ripples run across the wind, seen from close by
 float fine_=(1.-smoothstep(.010,.035,pixel))*(1.-much*.5); r*=1.+fine_*.035*sin(a*21.+3.*noise452(uv*1.9)*3.+(blade-.5)*2.);
 float feet=Track(uv,float2(.34,.94),4.7,.0,.25,float2(.053,.040),3.,pixel)+Track(uv,float2(.97,-.24),6.1,.100,.32,float2(.074,.054),11.,pixel);
 return r*lerp(1.,float3(.46,.60,.84),saturate(feet))*(1.+.16*saturate(-feet));
}
#endif
