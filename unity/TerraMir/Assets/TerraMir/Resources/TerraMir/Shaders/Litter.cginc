// Step U1115: the floor of the jungle. It was one bright lawn from the shore to the crags. Under the great trees it is damp and dark in hollows now, cushions of moss stand out of it, and leaves have fallen there,
// brown, yellow and still green, with a petal of the bougainvillea among them.
#ifndef TERRAMIR_LITTER
#define TERRAMIR_LITTER
// one leaf in a cell at most (dense: cells to a step), in so many of them; pixel: how wide a dot of the screen is there
float3 Leaves(float3 ground,float2 uv,float many,float pixel,float dense)
{
 float2 q=uv*dense, id=floor(q); float4 luck=Luck(id+floor(dense*37.)); if(luck.w>many) return ground;
 float turn=luck.z*6.2832, co=cos(turn), si=sin(turn); float2 o=(q-id-.5-(luck.xy-.5)*.42)/dense; o=float2(o.x*co+o.y*si,o.y*co-o.x*si);
 float across=.62+.38*frac(luck.z*7.3), half_=.29/dense, l=o.x/half_, rim=across*.46*(1.-l*l)*(1.-.30*l), off=rim-abs(o.y)/half_, soft=max(pixel/half_*.9,.05), leaf=smoothstep(-soft*.5,soft*.5,off)*step(abs(l),1.);
 float pick=frac(luck.w*37.); float3 own=pick<.45 ? float3(.250,.125,.045) : pick<.75 ? float3(.430,.270,.055) : pick<.94 ? float3(.150,.250,.040) : float3(.66,.13,.30);
 own*=(.75+.5*luck.x)*(1.-.30*smoothstep(.10,.03,abs(o.y)/half_)*saturate(1.-pixel*dense*4.))*(o.y>0. ? 1.10 : .88);
 float shade=smoothstep(-soft-.22,.10,across*.46*(1.-l*l)-abs(o.y+half_*.16)/half_)*step(abs(l),1.05);
 return lerp(ground*(1.-.42*shade),own,leaf);
}
float3 Litter(float3 turf,float2 uv,float jungle,float lobe,float blade,float pixel)
{
 float damp=noise452(uv*.71+float2(37.,8.))*.62+noise452(uv*1.9+float2(3.,51.))*.38, hollow=smoothstep(.40,.60,damp+(blade-.5)*.10)*jungle;
 float moss=smoothstep(.56,.74,lobe+(blade-.5)*.35)*(1.-hollow)*jungle;
 turf*=lerp(1.,float3(.60,.52,.66)*(.80+.40*blade),hollow); turf*=lerp(1.,float3(1.55,1.10,.62),moss*.70);
 float fallen=jungle*(.05+.62*hollow); UNITY_BRANCH if(fallen>.01) { turf=Leaves(turf,uv,fallen,pixel,5.3); turf=Leaves(turf,uv.yx+9.1,fallen*.8,pixel,7.1); }
 return turf;
}
#endif
