// Step U1126: the banks between the meadows. A wall of a terrace was one sheet of orange rock with the grain of a board, the same from the beach to the jungle, and most of what one sees of the village
// between its lawns. Now it is earth: dark right under the turf, then loam in lighter and darker beds, with round stones stuck in it, large ones here and there and gravel along some of the beds.
#ifndef TERRAMIR_BANK
#define TERRAMIR_BANK
// round stones in a lattice of cells, cut by the ground wherever it passes: how far from the nearest one (1 at its rim), which way from its middle, what it is like
float Cobbles(float3 q,float many,out float3 to,out float4 own)
{
 float3 base=floor(q-.5); float best=9.; to=float3(0.,1.,0.); own=.5;
 for(int k=0;k<8;k++)
 {
  float3 o=base+float3(k%2,(k/2)%2,k/4); float4 luck=Luck(o.xz+o.y*float2(17.3,41.7)); if(frac(luck.x*7.31+luck.w*3.17)>many) continue;
  float3 r=q-o-.5-(luck.xyz-.5)*.52; float d=length(r)/(.15+.31*luck.w*luck.w); if(d<best) { best=d; to=r; own=luck; }
 }
 return best;
}
// p: the place; grain: the picture of the rock (about 1); under: how near to the turf's edge above, 0 to 1; lobe, blade, macro: noises of the ground (0 to 1, 0 to 1, about 0); pixel: how wide a dot of the screen is there
float3 Bank(float3 p,float grain,float under,float lobe,float blade,float macro,float pixel)
{
 float bed=p.y*5.2+macro*2.4+(lobe-.5)*.9, lying=noise452(float2(bed,(p.x-p.z)*.23+3.)), thin=.5+.5*sin(p.y*31.+(lobe-.5)*7.+macro*9.);
 float3 loam=lerp(float3(.235,.128,.060),float3(.470,.292,.150),smoothstep(.30,.68,lying)); loam*=(.62+.38*grain)*(.90+.20*blade)*(1.-.20*thin*thin*(1.-smoothstep(.012,.035,pixel)));
 loam=lerp(loam,float3(.095,.054,.030)*(.8+.4*blade),smoothstep(.62,.97,under+(blade-.5)*.24)*.80);      // the dark earth the turf grows in
 float clear=1.-smoothstep(.022,.060,pixel); float3 to; float4 own; float3 warp=float3(lobe-.5,(blade-.5)*.4,.5-lobe)*.16;
 UNITY_BRANCH if(clear>.01)
 {
  float d=Cobbles(float3(p.x*.77+p.z*.51+p.y*.38,p.y*1.18-p.x*.31,p.z*.79-p.x*.55+p.y*.23)*8.9+warp,.10+.62*smoothstep(.52,.70,lying),to,own), soft=max(pixel*14.,.05), on=1.-smoothstep(1.-soft,1.+soft*.4,d); float3 look=to/max(length(to),.001);
  loam*=1.-.42*(1.-smoothstep(.95,1.45,d))*clear; float3 pebble=lerp(float3(.36,.30,.235),float3(.50,.44,.355),own.x)*(.78+.34*look.y+.16*(look.x-look.z))*(.7+.3*grain); loam=lerp(loam,pebble,on*clear);
 }
 {
  float d=Cobbles(float3(p.x*.83+p.z*.49,p.y*1.3+p.x*.22,p.z*.85-p.x*.47)*2.9+warp,.56,to,own)+(blade-.5)*.14, soft=max(pixel*5.,.022), on=1.-smoothstep(1.-soft,1.+soft*.3,d); float3 look=to/max(length(to),.001);
  float3 rock=lerp(lerp(float3(.315,.290,.255),float3(.430,.375,.300),own.x),float3(.350,.255,.190),smoothstep(.72,.90,own.y))*(.80+.36*look.y+.20*(look.x-look.z)*.7)*(.55+.45*grain)*(1.-.22*smoothstep(.72,1.,d));
  loam*=1.-.46*(1.-smoothstep(.94,1.30,d+look.y*.16)); loam=lerp(loam,rock,on);
 }
 return loam;
}
#endif
