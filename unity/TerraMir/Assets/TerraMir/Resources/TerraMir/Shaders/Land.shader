// U452: continuous world-space materials, shared by every island and every editing state.
Shader "TerraMir/Land"
{
 Properties
 {
  [NoScaleOffset] _Biomes ("Climate: jungle, rock, snow, sand", 2D) = "black" {}
  [NoScaleOffset] _Inland ("How far from the sea (Core/Turf.Dry)", 2D) = "black" {}
  _MapScale ("Inverse map size", Vector) = (.014286,.005882,0,0)
  _Grass ("Living meadow", 2D) = "white" {}
  _Rock ("Soft limestone", 2D) = "white" {}
  _Snow ("Powder snow", 2D) = "white" {}
  _Seabed ("Coastal sand", 2D) = "white" {}
  _Paving ("Flagstones", 2D) = "white" {}
  [NoScaleOffset] _Lanes ("Bricks, planks; cobbles, gravel", 2D) = "white" {}
  [NoScaleOffset] _LaneMap ("Of what the paths are", 2D) = "black" {}
  _Ink ("Terrace definition", Range(0,1)) = .25
  _Reef ("Clear water over the reef: centre, half size", Vector) = (0,0,0,0)
  _ReefClear ("How clear it is", Range(0,1)) = 0
 }
 SubShader
 {
  Tags { "RenderType"="Opaque" }
  LOD 200
  CGPROGRAM
  #pragma surface surf ThreeLambert vertex:vert fullforwardshadows addshadow
  #pragma target 3.0
  #include "ThreeLambert.cginc"
  #include "Meadow.cginc"
  #include "Cinder.cginc"
  sampler2D _Inland, _Biomes, _Grass, _Rock, _Snow, _Seabed, _Paving, _Lanes, _LaneMap;
  float4 _MapScale;
  float _Ink, _ReefClear, _GroundFine, _Terraces;
  float4 _Reef;
  struct Input { float4 color:COLOR; float layer; float paving; float3 worldPos; float3 worldNormal; };
  void vert(inout appdata_full v, out Input o)
  {
   UNITY_INITIALIZE_OUTPUT(Input,o); o.layer=v.texcoord.x; o.paving=v.texcoord.y;
  }
  // Step U857: one of the four tiles of Lanes.png (unity/tools/textures/lanes.py), each in a margin of its own pattern; kind: from 1
  float3 Lane(float2 uv,float kind)
  {
   float2 tile=float2(fmod(kind-1.,2.),1.-floor((kind-1.)*.5)), at=(tile+.0625+frac(uv)*.875)*.5, dx=ddx(uv)*.4375, dy=ddy(uv)*.4375;
   float keep=min(1.,.03/max(max(length(dx),length(dy)),1e-5));
   return tex2Dgrad(_Lanes,at,dx*keep,dy*keep).rgb;
  }
  #include "Luck.cginc"
  #include "Chisel.cginc"
  #include "Crag.cginc"
  #include "Litter.cginc"
  #include "Drifts.cginc"
  #include "Bank.cginc"
  // Step U1085: heads of flowers on the turf seen from afar, one in a cell (dense: cells to a step) at most and in so many of them, red or blue; pixel: how wide a dot of the screen is there
  float3 Posy(float3 ground,float2 uv,float3 red,float reds,float many,float pixel,float dense)
  {
   float2 q=uv*dense, id=floor(q); float4 luck=Luck(id+floor(dense*10.)); if(luck.w>many) return ground;
   float2 o=(q-id-.5-(luck.xy-.5)*.5)/dense; float wide=min(max(.045+.030*luck.z,pixel*1.25),.24/dense), off=length(o), clear=saturate(wide/(pixel*3.)-.3);
   float edge=wide*(1.-clear*.30*(.5-.5*cos(atan2(o.y,o.x)*5.+luck.w*90.))), soft=max(pixel*.8,.006);
   ground*=1.-.38*(1.-smoothstep(wide*.6,wide*1.35+soft,length(o+wide*float2(.35,.45))));
   bool blue=luck.y>reds; float3 head=(blue ? float3(.13,.21,.78) : red)*(.72+.55*luck.x)*(1.-.35*clear*smoothstep(edge,0.,off)); head=lerp(head,blue ? float3(.05,.03,.16) : float3(.03,.012,.015),clear*(1.-smoothstep(wide*.20,wide*.34,off)));
   return lerp(ground,head,1.-smoothstep(edge-soft*.5,edge+soft*.5,off));
  }
  // Step U893: where one ground gives way to another over a cell the two were mixed like mist. Here they meet in patches and tufts: rough lies about nought; a place that is all one or all the other stays so.
  float Fray(float w,float rough) { return smoothstep(0.,1.,saturate((w-.5)*2.6+.5+rough*4.*w*(1.-w))); }
  // Step U1073: the same for hard things, stone against turf and paving against the ground: the edge is broken, not soft.
  float Crisp(float w,float rough) { return smoothstep(0.,1.,saturate((w-.5)*6.+.5+rough*8.*w*(1.-w))); }
  void surf(Input IN,inout SurfaceOutput o)
  {
   float3 p=IN.worldPos, n=normalize(IN.worldNormal);
   // Coordinates stay fixed as the height changes: no swimming/stretching UVs on a pulled terrace.
   float2 uv=p.xz;
   float macro=noise452(uv*.23)-.5;
   float detail=1.-smoothstep(.10,.52,length(fwidth(uv)));
   float4 zones=tex2D(_Biomes,float2(p.x,-p.z)*_MapScale.xy);
   // A narrow mineral transition removes the lime halo at the snow line.
   float snow=smoothstep(.04,.96,zones.b);
   float frost=smoothstep(.015,.38,zones.b)*(1.-snow);
   float rock=saturate(zones.g+frost*.65);
   float jungle=zones.r*(1.-snow);
   float drySand=zones.a*(1.-snow)*(1.-rock);
   // Step U892: how steep the terrace is right here. The vertices stand a seventh of a cell apart, and where a tread is no wider than that their normals made its turf end in the teeth of a saw. The height in
   // levels (layer) and how fast it climbs (the vertex colour's alpha, LandSurface.Rise) run evenly between them, so the profile of LandShape.SampleY is worked out again for every pixel. Treads too narrow to stand on are rock.
   // step U1144: a tread is a whole number, and a hair below it was the upper end of a wall, a hair above it the foot of the next: brown dots in the grass. It is always the foot now, where one of the two tongues reaches
   float level=frac(IN.layer+.002), climb=IN.color.a*4., half_=.21+.10*smoothstep(1.,3.,climb*1.2), across=saturate((level-.5+half_)/(2.*half_));
   float slope=climb*_Terraces*(.06+.94*3.*across*(1.-across)/half_);
   float upright=lerp(n.y,1./sqrt(1.+slope*slope),step(.01,_Terraces)*smoothstep(.93,1.05,p.y));
   upright*=1.-.75*smoothstep(2.1,3.1,climb)*step(.01,_Terraces);
   float face=smoothstep(.08,.47,1.-saturate(upright));
   float3 w=pow(abs(n),4.); w/=max(.0001,w.x+w.y+w.z);
   // Step U881: on a walk the ground is a step away and one dot of its pictures would cover several of the screen. There the same pictures are laid over it once more, three times as fine, as light and
   // shade: grass, rock, sand and snow each by its own (about 1). From the usual height nothing of this is reached; a slow phone goes without (_GroundFine, IslandQuality).
   float3 dpx=ddx(p), dpy=ddy(p); float near=_GroundFine*(1.-smoothstep(.0020,.0060,min(length(dpx),length(dpy)))); float4 fine=1;
   UNITY_BRANCH if(near>.001)
   {
    float2 gx=dpx.xz, gy=dpy.xz;
    fine.x=1.+(tex2Dgrad(_Grass,float2(uv.y,-uv.x)*1.37,float2(gx.y,-gx.x)*1.37,float2(gy.y,-gy.x)*1.37).g/.506-1.)*2.2;
    fine.y=1.+((tex2Dgrad(_Rock,p.zy*1.23+.37,dpx.zy*1.23,dpy.zy*1.23).r*w.x+tex2Dgrad(_Rock,p.xz*1.23+.37,gx*1.23,gy*1.23).r*w.y+tex2Dgrad(_Rock,p.xy*1.23+.37,dpx.xy*1.23,dpy.xy*1.23).r*w.z)/.674-1.)*.85;
    fine.z=1.+(tex2Dgrad(_Seabed,uv*.97,gx*.97,gy*.97).g/.561-1.)*2.4;
    fine.w=1.+(tex2Dgrad(_Snow,uv*1.21,gx*1.21,gy*1.21).g/.771-1.)*2.4;
    fine=lerp(1.,clamp(fine,.45,1.6),near);
   }
   float3 mineral=tex2D(_Rock,p.zy*.37).rgb*w.x+tex2D(_Rock,p.xz*.37).rgb*w.y+tex2D(_Rock,p.xy*.37).rgb*w.z;
   // Different scales and rotated axes break repeat recognition, while mipmaps retain calm distance views.
   float3 turf=lerp(tex2D(_Grass,uv*.43).rgb,tex2D(_Grass,float2(-uv.y,uv.x)*.187+float2(.31,.67)).rgb,.28);
   turf=lerp(float3(.14,.49,.082),turf, .68+.32*detail);
   turf*=Meadow(uv,jungle)*fine.x;                      // step U739
   mineral*=fine.y;
   float lobe=noise452(uv*3.1+float2(11.,3.)), blade=noise452(uv*8.3);
   // Step U1113 (Crag.cginc): where the meadows end at the foot of the crags the first slabs lie in the turf, few and small, and higher up there are more and more of them.
   float grit=dot(mineral,float3(.33,.34,.33));
   float dot_=length(fwidth(uv)), hard=grit/.41;
   UNITY_BRANCH if(rock>.06 || (face>.02 && zones.b+zones.a>.05)) hard*=Chisel(p,(float3(lobe,blade,.5)-.5)*.7,min(length(dpx),length(dpy)));      // step U1138
   UNITY_BRANCH if(jungle>.02) turf=Litter(turf,uv,jungle,lobe,blade,dot_);      // step U1115
   UNITY_BRANCH if(rock>.06)
   {
    float over=lerp(smoothstep(.34,.72,noise452(uv*.62+float2(23.,4.))*.7+noise452(uv*1.7)*.3)*.62,1.,1.-smoothstep(.10,.72,rock));
    float3 alpine=turf*lerp(1.,float3(.92,.68,.98),rock)*(.88+.35*blade);
    turf=lerp(turf,Crag(uv,float2(lobe-.5,(blade-.5)*.5+macro)*.36,over,hard,blade*.6+lobe*.4,alpine,dot_),smoothstep(.06,.12,rock));
   }
   float3 stone=mineral*lerp(float3(.88,.82,.72),float3(.78,.86,.92),rock); stone=lerp(stone,grit*float3(.93,.87,.78),rock*.80);
   // A warm sediment band along the lower terraces and cooler stone on the upper headlands.
   float strata = .5+.5*sin(p.y*4.6+.7*sin(p.x*.62-p.z*.41));
   float warmCoast = (1.-smoothstep(2.1,5.5,p.y))*(1.-rock)*(1.-snow);
   stone *= lerp(float3(1,1,1),lerp(float3(1.12,.91,.77),float3(1.07,1.015,.91),strata),warmCoast*.79);
   // the turf hangs over the edge and throws a narrow shade upon the stone, and the foot of the wall is darker than its middle
   float ashore=step(.01,_Terraces)*smoothstep(.93,1.05,p.y), step_=ashore*smoothstep(.55,1.1,climb), wall_=ashore*smoothstep(.30,.65,climb);
   float brow=1.-step_*(.34*smoothstep(.70,.86,across+macro*.10)*(1.-snow)+.20*(1.-smoothstep(.0,.30,across))); stone*=brow;
   float tips = smoothstep(.18,.70,upright)*(1.-smoothstep(.76,.97,upright));
   float bare=saturate(face-tips*(.083+.083*macro));
   float tufts=((turf.g-.30)*1.9+(lobe-.5)*1.15+(blade-.5)*.75)*detail;
   // Step U1072: a wall was one brown sheet from end to end. The turf hangs down it in tongues, here longer and there shorter (what is noise on the map runs down a wall in stripes), moss grows at its foot, and
   // the stone lies in lighter and darker layers.
   float rise=max(across,1.-smoothstep(.02,.07,level));      // on a tread the level is a whole number, and a hair above it or below: both are the upper end
   float tips_=clamp(fine.x-1.,-.5,.5)*.34*face;      // step U1144: close by, the tongues end in single blades; they had the round edge of spilt paint
   float verge=wall_*(1.-rock)*(1.-snow), fringe=verge*(noise452(uv*7.1+float2(3.,17.))-.5);
   float hang=(lobe-.45-.17*rock)*1.0+fringe*.85+verge*(.10+.16*jungle)+(blade-.5)*.40-(1.-rise)*1.22+.12*smoothstep(.96,1.,rise)+tips_+verge*.24*smoothstep(.82,1.,rise), foot=(.40-lobe-.12*rock)*.85-fringe*.60+tips_+verge*(.06+.14*jungle)+(blade-.5)*.42-across*1.35, wild=step_*(1.-snow)*(1.-smoothstep(.30,.75,drySand)), grown=wild*max(smoothstep(-.025,.035,hang),smoothstep(-.03,.07,foot)*.85);
   // step U1076: on a cliff of many levels there is no tread between two walls, and the tongue that hangs down the lower one ended at the upper one like a cut rug: it goes on there as a round cushion
   foot=max(foot,lerp(-1.,(lobe-.47-.17*rock)*1.05+(blade-.5)*.40-across*1.45,smoothstep(1.2,2.2,climb))); grown=wild*max(smoothstep(-.025,.035,hang),smoothstep(-.03,.07,foot)*.85);
   stone*=1.-.30*wild*smoothstep(-.20,-.02,hang);
   float layer=noise452(float2(p.y*3.3+macro*2.6,(p.x-p.z)*.31+7.)); stone*=lerp(1.,lerp(float3(.88,.84,.83),float3(1.20,1.13,1.02),smoothstep(.22,.78,layer)),wall_);
   // step U1126 (Bank.cginc): between the meadows it is a bank of earth with stones in it; the crags, the snow and the sands have walls of their own
   float earth=wall_*(1.-smoothstep(.06,.40,rock))*(1.-smoothstep(.02,.30,snow))*(1.-smoothstep(.05,.30,drySand));
   UNITY_BRANCH if(earth>.01 && face>.02) stone=lerp(stone,Bank(p,grit/.41,rise,lobe,blade,macro,dot_)*(1.-.30*wild*smoothstep(-.20,-.02,hang)),earth);
   float cliff=wall_*smoothstep(.12,.55,rock)*(1.-smoothstep(.10,.60,snow));
   UNITY_BRANCH if(cliff>.01 && face>.02) stone=lerp(stone,Cliff(p,macro+(lobe-.5)*.30,blade,hard,turf*.80,dot_)*brow*(1.-.30*wild*smoothstep(-.20,-.02,hang)),cliff);      // step U1129
   turf*=1.-.22*grown*face;
   UNITY_BRANCH if(grown*face>.02) { float swag=lerp(1.,Swags(p,lobe,blade),1.-smoothstep(.02,.07,dot_)); turf*=lerp(float3(1.,1.,1.),lerp(.72,1.04,smoothstep(.0,.22,max(hang,foot*.85)))*swag*lerp(float3(.86,.97,1.10),float3(1.16,1.03,.80),saturate((swag-.5)*1.1)),grown*face); }      // step U1186: thin and dark at its rim, in tufts with warm tips (Bank.cginc)
   float sharp=1.-smoothstep(.03,.12,dot_);      // how near the ground is: single blades are seen (step U1127)
   bare=lerp(lerp(Fray(bare,-tufts*.55),smoothstep(.38,.62,(bare-.5)*2.6+.5-(tufts*.75+(blade-.5)*.4)*4.*bare*(1.-bare)),sharp),Crisp(bare,(dot(mineral,float3(.33,.34,.33))-.41)*1.6+(blade-.5)*.8),rock); bare*=1.-grown*.94;
   bare=lerp(bare,smoothstep(0.,1.,(bare-.5)*2.6+.5+(1.-fine.x)*1.6),near);      // the turf ends in blades, not in a mist
   float3 ground=lerp(turf,stone,bare);
   float3 powder=tex2D(_Snow,uv*.34).rgb*fine.w;
   UNITY_BRANCH if(snow>.3 && face<.5) powder=lerp(powder,Drifts(powder,uv,macro,lobe,blade,dot_),smoothstep(.3,.8,snow)*(1.-smoothstep(.1,.5,face)));      // step U1116
   // Step U1073: on a terrace's wall the snow hangs over the edge as a thick cap with a shaded rim, a drift leans at the foot, and between them stands bare stone in layers. It was a grey sheet.
   float cap=(lobe-.32)*.78+(macro+.1)*.25-(1.-rise)*1.05+.07, drift=(.50-lobe)*.62+.06-across*1.05, lying=wall_*max(smoothstep(-.015,.02,cap),smoothstep(-.03,.05,drift));
   powder=lerp(powder,float3(.53,.65,.76)*(.85+.25*mineral),face*.70*(1.-lying*.8));
   powder*=lerp(1.,float3(.70,.80,.92),lying*face*(1.-smoothstep(.0,.13,max(cap,drift*.8)))*.75);
   // Step U783: snow does not hold on a steep ledge, so the grey rock shows there, broken by the snow in its clefts.
   float crag=noise452(float2(p.x*1.1-p.z*.7,p.y*2.3+p.z*.5))-.5;
   float ledge=smoothstep(.24,.36,1.-saturate(upright)+crag*.42+(grit-.41)*.55);
   ledge=lerp(ledge,(1.-lying)*smoothstep(.06,.30,face),wall_);
   float3 frozen=float3(.64,.68,.76)*(.12+grit*.92);
   UNITY_BRANCH if(snow>.05 && wall_>.01 && face>.02) frozen=lerp(frozen,Cliff(p,macro+(lobe-.5)*.30,blade,hard,float3(.80,.87,.95),dot_)*float3(1.02,1.18,1.50)*(1.-.38*smoothstep(-.17,-.01,cap))*(1.-.18*smoothstep(-.12,-.01,drift)),wall_);      // step U1129: courses of stone here too, with snow on some of them
   powder=lerp(powder,frozen,ledge*lerp(.92,1.,wall_));
   // Step U1074: at its edge the snow lies in patches, it no longer thins out into a pale green. Step U1110: the patches were green smears on white; now the snow ends in an edge with some thickness, and the ground before it is wet and dull
   float melt=(snow-.5)*6.+.5+((lobe-.5)*1.1+(blade-.5)*.5+macro*.7)*8.*snow*(1.-snow)+(blade-.5)*.45, lies=smoothstep(.36,.64,melt);
   ground*=lerp(1.,float3(.86,.74,.62)*(1.-.30*smoothstep(-.25,.40,melt)),smoothstep(-1.9,.3,melt)*(1.-rock*.6));
   ground=lerp(ground,powder*lerp(float3(.68,.80,.94),1.,smoothstep(.45,1.15,melt)),lies);
   float3 sand=tex2D(_Seabed,uv*.26).rgb*fine.z;
   sand=lerp(sand,mineral*float3(1.02,.92,.73),face*.4);
   // Step U1075: the wind draws ripples in the sand, here clearly and there hardly; from afar, where a line would be thinner than a dot, there are none.
   float drawn=(1.-smoothstep(.018,.060,length(fwidth(uv))))*(1.-face)*smoothstep(-.22,.28,macro+(lobe-.5)*.5);
   float wave=sin(uv.x*13.+uv.y*17.+macro*16.+3.2*sin(uv.x*1.7-uv.y*1.1)+(lobe-.5)*4.5); sand*=1.+drawn*(.075*wave+.045*wave*wave-.027);
   float shore=1.-smoothstep(1.09,1.77+macro*.32,p.y);
   // Step U982: only a strip along the water is beach, further inland the lowest terrace is a meadow
   float4 inland=tex2D(_Inland,float2(p.x,-p.z)*_MapScale.xy);
   shore*=1.-smoothstep(.12,.88,inland.r)*smoothstep(1.0,1.12,p.y);
   // the grass goes out into the sand in tufts; on a wall sand and stone lie over each other as before
   // step U1127: in tufts, but the two were still half and half over a hand's breadth, like a stain. The turf ends in blades now, has some thickness and throws a narrow shade on the sand
   float edge=(shore-.5)*2.6+.5+(-tufts*1.15+(.5-blade)*.55)*4.*shore*(1.-shore), steep=smoothstep(.30,.75,face), mat=(1.-steep)*(1.-smoothstep(.3,.8,snow));
   float shade=mat*sharp*smoothstep(.50,.60,edge)*(1.-smoothstep(.60,.98,edge));
   shore=lerp(lerp(Fray(shore,-tufts),smoothstep(.40,.60,edge),sharp),shore,steep);
   // in the dry lands sand trickles over the edge of a terrace and lies at its foot, and the wall between is bare sandstone (step U1075; it was half of each everywhere)
   sand=lerp(sand,dot(sand,float3(.34,.33,.33))*float3(1.10,1.02,.92),smoothstep(.05,.5,zones.b)*.88);      // step U1116: under the snow the beach is pale too, no orange rim round a white land
   sand*=1.-.26*shade;
   // step U1130: the dry lands were turf and sand mixed half and half in every dot, an olive fog. The grass stands there in patches now, dry and yellow, thick in the hollows and in tufts at its rim, and between
   // them lies trodden earth; the walls are beds of red sandstone (Crag.cginc)
   float arid=smoothstep(.10,.45,drySand), open=arid*sharp*(1.-wall_), patchy=(drySand-.62)*1.5+.5+((noise452(uv*.62+float2(41.,7.))-.5)*1.5+(lobe-.5)*.85+(blade-.5)*.45)*smoothstep(0.,.25,drySand)*(1.-smoothstep(.85,1.,drySand)), dust=smoothstep(.40,.60,patchy);
   UNITY_BRANCH if(arid>.01)
   {
    float hay=dot(ground,float3(.20,.72,.08)), tuftd=smoothstep(.30,.70,noise452(uv*1.9+float2(3.,61.))*.6+lobe*.4);
    ground=lerp(ground,hay*lerp(float3(1.22,1.10,.30),float3(1.62,1.10,.42),tuftd)*(.86+.30*blade),smoothstep(.02,.40,drySand)*(1.-face));
    sand=lerp(sand,sand*float3(.93,.78,.60)*(.90+.22*lobe)*(1.-.20*smoothstep(.20,.40,patchy)*(1.-smoothstep(.55,.95,patchy))),open);
    float3 red=lerp(float3(1.42,1.06,.68),float3(1.86,.98,.52),smoothstep(.25,.75,layer));
    stone=lerp(stone,Cliff(p,macro+(lobe-.5)*.30,blade,hard,sand*.92/red,dot_)*red*brow,arid*wall_*step(.02,face));
   }
   float beach=shore, naked=(1.-lying)*smoothstep(.06,.30,face); shore=max(shore,lerp(drySand,dust,open)*(1.-lerp(face*.45,naked,wall_)));
   ground=lerp(ground,stone,naked*wall_*smoothstep(.10,.45,drySand));
   // Snow reaches the cold coast; only submerged snow is replaced by seabed.
   float cold=snow*smoothstep(.95,1.35,p.y); shore*=1.-Crisp(cold,(lobe-.5)*.70+(blade-.5)*.40+macro*.55);
   ground=lerp(ground,sand,shore);
   // Step U983: a field of flowers (Core/Glades) from too far for single ones. Whole flowers, never a tint: red over green is brown. Step U1085: heads of flowers, each with its petals, its heart and its shade
   // on the turf, where flat blots of colour lay; they come as those of Core/Lawn go (Lawn.cginc), and the farther they are the wider, never thinner than a dot
   float field=smoothstep(.10,.60,inland.g+inland.b)*(1.-shore)*(1.-face)*(1.-rock)*(1.-snow), tuft=noise452(uv*6.3)*.62+noise452(uv*14.+9.)*.38, away=distance(_WorldSpaceCameraPos,p), many=field*smoothstep(17.+9.*jungle,37.,away), pixel=length(fwidth(uv))*.7;
   UNITY_BRANCH if(many>.004)
   {
    float3 red=lerp(float3(.80,.050,.030),float3(.86,.20,.36),smoothstep(.3,.7,jungle));      // the torch ginger of the jungle (step U1011)
    float reds=max(inland.g/max(inland.g+inland.b,.01),step(.5,jungle)); many*=.30+.95*smoothstep(-.10,.16,macro+(lobe-.5)*.5);
    ground=Posy(ground,uv,red,reds,many,pixel,3.7); ground=Posy(ground,uv+17.3,red*1.12,reds,many*.8,pixel,4.9);
   }
   // Step U985: where the golden grass stands the ground is darker and warmer, in streaks, so that the fields are seen from afar as well
   float straw=smoothstep(.15,.75,(1.-inland.a)+(tuft-.5)*.5)*step(.004,1.-inland.a)*(1.-beach)*(1.-face)*(1.-snow)*step(.01,inland.r);
   ground=lerp(ground,lerp(float3(.33,.23,.055),float3(.62,.40,.105),smoothstep(.30,.70,tuft))*(.75+.5*fine.x),straw*.72);
   // Step U972: the volcano. Ash on the ledges, darker toward the rim, tufts of dry green in it further down; the walls are basalt in bands
   UNITY_BRANCH if(_Volcano.w>0. && length(p.xz-_Volcano.xy)<_Volcano.z*1.2)
   {
    float2 cinder=Cinder(p,noise452(uv*.83+float2(5.,31.))*.65+noise452(uv*2.9)*.35-.5);
    float bands=noise452(float2(p.y*2.1+macro*1.5,p.x*.35+p.z*.27)), rust=saturate((1.-smoothstep(1.6,4.6,cinder.y+macro*1.6))*.75+(bands-.62)*1.1);
    float2 column=Columns(p,float2(lobe-.5,blade-.5),dot_);      // step U1122
    float3 wall=Basalt(grit,saturate(rust+(column.y-.5)*.30))*brow*(.86+.30*bands)*column.x*1.18;
    float3 ash=lerp(float3(.150,.128,.120),float3(.205,.118,.082),(1.-smoothstep(1.2,3.4,cinder.y))*.8)*(.30+.70*sand.g/.40)*(.88+.30*noise452(uv*1.7+3.));
    float green=smoothstep(.50,.66,noise452(uv*1.25+float2(17.,9.)))*smoothstep(3.4,5.6,cinder.y);
    ash=lerp(ash,turf*float3(.95,.70,.62),green*.85);
    ground=lerp(ground,lerp(ash,wall,bare),cinder.x);
    o.Emission=CraterGlow(p,n,cinder.y)*(.35+grit);
   }
   float wet=1.-smoothstep(.91,1.09,p.y);
   ground*=lerp(float3(1,1,1),float3(.79,.87,.88),wet);
   // Step U1107: the surf has just run over the sand: a dark wet strip with a tongue here and there and a pale line of dried foam at its edge, breathing slowly with the water's rim.
   float tide=.968+.013*sin(_Time.y*.31+.75*p.x+.48*p.z)+(lobe-.5)*.085+(blade-.5)*.018+macro*.050-p.y, soaked=shore*(1.-rock)*(1.-snow)*step(.90,p.y);
   ground*=lerp(float3(1.,1.,1.),float3(.70,.69,.72),soaked*smoothstep(-.003,.016,tide)); ground=lerp(ground,float3(.80,.76,.66),soaked*.55*smoothstep(.46,.66,blade*.7+fine.y*.35)*smoothstep(-.012,-.002,tide)*(1.-smoothstep(-.001,.005,tide)));
   float depth=max(0.,.93-p.y);
   ground=lerp(ground,float3(.058,.253,.227),smoothstep(.5,3.8,depth)*.58);
   // Step U672: the reef's floor is pale coral sand seen through clear water, which takes the red out of it and leaves turquoise.
   float reef=_ReefClear*wet*(1.-smoothstep(2.6,6.5,length(max(abs(p.xz-_Reef.xy)-_Reef.zw,0.))));
   float3 coralSand=dot(sand,float3(.34,.46,.20))*float3(.46,1.34,1.42);
   ground=lerp(ground,coralSand*exp(-depth*float3(.55,.12,.07)),reef*.86);
   // Step U857: what the path of this cell is of; planks lie across the way and end in a line, stones lose themselves in the grass. On sand it is seen as well: before, only from the third terrace on.
   float4 way=tex2D(_LaneMap,float2(p.x,-p.z)*_MapScale.xy); float kind=floor(way.r*5.1+.5), wood=step(1.5,kind)*step(kind,2.5);
   float lane=smoothstep(lerp(.57,.66,wood),lerp(.88,.74,wood),IN.paving)*(1.-face)*smoothstep(.98,1.12,p.y);
   float3 pave=lerp(tex2D(_Paving,uv*.80).rgb,Lane((way.g>.5?uv.yx:uv)*.80,max(kind,1.)),step(.5,kind));
   lane=lerp(Crisp(lane,(dot(pave,float3(.33,.34,.33))-.42)*1.7+(blade-.5)*.7),lane,wood);      // step U1073: the paving ends in single stones with grass between them
   ground=lerp(ground,pave,lane*lerp(.93,1.,step(.5,kind)));
   float phase=frac(IN.layer), aa=clamp(fwidth(IN.layer),.015,.15);
   float lower=(1.-smoothstep(.035,.035+aa,abs(phase-.37)))*face;
   float distanceFade=1.-smoothstep(.18,.50,fwidth(IN.layer));
   ground*=1.-lower*_Ink*.16*distanceFade;
   ground*=1.+macro*.065;
   // Step U1134 (Rain.cginc): the rain makes sand, earth, paths and rock dark, the grass a little; in their hollows a thin film of water stands, which gives back the sky, and the drops draw rings on it
   float2 rained=Rained(p.xz);
   UNITY_BRANCH if(rained.x>.01 && p.y>.95)
   {
    float dull=1.-smoothstep(.02,.10,ground.g-ground.r), white=smoothstep(.45,.62,ground.b), film=smoothstep(.60,.70,noise452(uv*.71+float2(13.,71.))*.62+lobe*.38+.10*rained.x-.10)*dull*(1.-white)*(1.-smoothstep(.02,.12,face))*rained.x*(1.-lane*wood);
    ground*=lerp(float3(1.,1.,1.),lerp(float3(.93,.95,.98),float3(.66,.66,.72),dull*(1.-white)),rained.x);
    UNITY_BRANCH if(film>.01) ground=lerp(ground,lerp(ground*.70,float3(.34,.43,.50),.30+.22*blade)+float3(.24,.27,.29)*Rings(p.xz,dot_*.7,rained.y),film*.80);
   }
   // Brush preview, cells that cannot change and the red refusal flash (LandSurface.Mark, linear cSel, cBad, cFlash).
   ground=lerp(ground,float3(1.,.686,.133),saturate(IN.color.r));
   ground=lerp(ground,float3(1.,.275,.112),saturate(IN.color.g));
   ground=lerp(ground,float3(1.,.074,.047),saturate(IN.color.b));
   o.Albedo=max(.001,ground); o.Alpha=1; o.Gloss=1;
  }
  ENDCG
 }
 FallBack "Diffuse"
}
