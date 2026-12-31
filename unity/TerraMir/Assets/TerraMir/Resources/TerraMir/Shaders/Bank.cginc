// Step U1126: the banks between the meadows. A wall of a terrace was one sheet of orange rock with the grain of a board, the same from the beach to the jungle, and most of what one sees of the village
// between its lawns. Now it is earth: dark right under the turf, then loam in lighter and darker beds, with round stones stuck in it, large ones here and there and gravel along some of the beds.
#ifndef TERRAMIR_BANK
#define TERRAMIR_BANK
// round stones in a lattice of cells, cut by the ground wherever it passes: how far from the nearest one (1 at its rim), the way from its middle in parts of the stone, what it is like
float Cobbles(float3 q,float many,out float3 to,out float4 own)
{
 float3 base=floor(q-.5); float best=9.; to=float3(0.,1.,0.); own=.5;
 for(int k=0;k<8;k++)
 {
  float3 o=base+float3(k%2,(k/2)%2,k/4); float4 luck=Flake(o); if(frac(luck.x*7.31+luck.w*3.17)>many) continue;
  float3 r=(q-o-.5-(luck.xyz-.5)*.52)/(.15+.31*luck.w*luck.w), a=abs(r); float d=lerp(length(r),max(a.x,max(a.y,a.z))*1.16,.62*luck.y); if(d<best) { best=d; to=r; own=luck; }      // step U1140: some are blunt blocks, before all were eggs
 }
 to/=max(1.,length(to)); return best;
}
// p: the place; grain: the picture of the rock (about 1); under: how near to the turf's edge above, 0 to 1; lobe, blade, macro: noises of the ground (0 to 1, 0 to 1, about 0); pixel: how wide a dot of the screen is there
float3 Bank(float3 p,float grain,float under,float lobe,float blade,float macro,float pixel)
{
 float bed=p.y*5.2+macro*2.4+(lobe-.5)*.9, lying=noise452(float2(bed,(p.x-p.z)*.23+3.)), thin=.5+.5*sin(p.y*31.+(lobe-.5)*7.+macro*9.);
 float3 loam=lerp(float3(.235,.128,.060),float3(.470,.292,.150),smoothstep(.30,.68,lying)); loam*=(.62+.38*grain)*(.90+.20*blade)*(1.-.20*thin*thin*(1.-smoothstep(.012,.035,pixel)));
 loam=lerp(loam,float3(.095,.054,.030)*(.8+.4*blade),smoothstep(.62,.97,under+(blade-.5)*.24)*.80);      // the dark earth the turf grows in
 float clear=1.-smoothstep(.022,.060,pixel), near=_GroundFine*(1.-smoothstep(.0042,.0100,pixel)); float3 to; float4 own; float3 warp=float3(lobe-.5,(blade-.5)*.4,.5-lobe)*.16;
 // step U1140: a step from the wall, on a walk, the loam was a smooth brown cloth. There it is crumbs of earth, grit between them, and thin roots that hang from the turf
 UNITY_BRANCH if(near>.004)
 {
  float side=p.x-p.z, d=Cobbles(float3(p.x*.81+p.z*.53,p.y*1.1-p.x*.27,p.z*.83-p.x*.51)*float3(23.,27.,23.)+warp*9.,.86,to,own), on=1.-smoothstep(.80,1.10,d);
  float crumb=lerp(.80,1.02+.24*to.y+.14*(to.x-to.z)+.26*(own.x-.5),on)*(.88+.24*noise452(float2(side*61.,p.y*67.)));
  loam*=lerp(1.,crumb,near*.9);
  float s=side*2.7+.34*sin(p.y*7.3+lobe*3.)+.10*sin(p.y*21.+side*4.), id=floor(s); float4 luck=Luck(float2(id,floor(p.x*.05)+3.)); float off=abs(s-id-.28-.44*luck.x), long_=1.-smoothstep(luck.y*.62,luck.y*.62+.10,1.-under), wide=.024*(.45+.55*saturate(1.-(1.-under)/(luck.y*.62+.05)));
  float soft=pixel*2.7; long_*=near*step(luck.z,.58); loam*=1.-.45*long_*(1.-smoothstep(wide,wide*2.4+soft,off)); loam=lerp(loam,float3(.36,.235,.135)*(.75+.5*blade),long_*(1.-smoothstep(wide*.6-soft*.5,wide+soft*.5,off)));
 }
 UNITY_BRANCH if(clear>.01)
 {
  float d=Cobbles(float3(p.x*.77+p.z*.51+p.y*.38,p.y*1.18-p.x*.31,p.z*.79-p.x*.55+p.y*.23)*8.9+warp,.10+.62*smoothstep(.52,.70,lying),to,own), soft=max(pixel*14.,.05), on=1.-smoothstep(1.-soft,1.+soft*.4,d);
  loam*=1.-.42*(1.-smoothstep(.95,1.45,d))*clear; float3 pebble=lerp(float3(.36,.30,.235),float3(.50,.44,.355),own.x)*(.78+.34*to.y+.16*(to.x-to.z))*(.7+.3*grain)*(1.-.20*smoothstep(.70,1.,d)); loam=lerp(loam,pebble,on*clear);
 }
 {
  float d=Cobbles(float3(p.x*.83+p.z*.49,p.y*1.3+p.x*.22,p.z*.85-p.x*.47)*2.9+warp,.56,to,own)+(blade-.5)*.14, soft=max(pixel*5.,.022), on=1.-smoothstep(1.-soft,1.+soft*.3,d);
  float3 rock=lerp(lerp(float3(.315,.290,.255),float3(.430,.375,.300),own.x),float3(.350,.255,.190),smoothstep(.72,.90,own.y))*(.84+.36*to.y+.14*(to.x-to.z))*(.55+.45*grain)*(1.-.26*smoothstep(.72,1.,d));
  UNITY_BRANCH if(near*on>.004) rock*=lerp(1.,Facets(to*2.1+own.xyz*17.+warp*4.,pixel*17.),near*.75)*lerp(1.,.86+.28*noise452(float2((p.x-p.z)*83.,p.y*79.)),near);
  loam*=1.-.46*(1.-smoothstep(.94,1.30,d+to.y*.16)); loam=lerp(loam,rock,on);
 }
 return loam;
}
// step U1186: what hangs down a wall or grows at its foot was a flat green stain. Now it lies in tufts, one row over the other like the straw of a roof: dark at the root, light at the tip. How light it is, about 1
float Swags(float3 p,float lobe,float blade)
{
 float2 q=float2(1.35*p.x-.65*p.z,-p.y)*float2(5.4,4.6); q.y+=lobe*.9+noise452(float2(q.x*.62,3.))*1.1; float row=floor(q.y), v=q.y-row, a=q.x+Luck(float2(row,3.)).x, b=q.x+Luck(float2(row-1.,3.)).x, ca=floor(a), cb=floor(b), xa=a-ca-.5, xb=b-cb-.5;
 float strand=noise452(float2(q.x*8.5,q.y*.9))*.7+blade*.3; float4 mine=Luck(float2(ca,row)), above=Luck(float2(cb,row-1.)); float tip=(.38+.62*above.x)*(1.-1.7*abs(xb+(above.z-.5)*.35))+(strand-.5)*.70;      // so far the tuft of the row above hangs over this one
 return lerp(lerp(.46,1.02,smoothstep(0.,.75,v-min(0.,tip)))*(.86+.26*mine.y),lerp(1.,1.38,saturate(v*1.5))*(.86+.26*above.y),smoothstep(0.,.10,tip-v))*(.80+.40*strand);
}
#endif
