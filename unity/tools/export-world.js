// Exports the starting world of the HTML5 prototype for the Unity project:
//   heights, rock and land numbers per cell, which lands are open, the start camera,
//   the island/east/far-shore masks behind hidden(), the cloud puffs (buildClouds) and land centres, and reference values the Unity tests compare against:
//   ground heights (the prototype's own sampleY), ground colours (tCol), hidden(c), nearCoast73(c) and the earthCost73 table.
//   Also the objects (obj: trees, boulders, bushes...), paths (pathM) and buried caches (secret), as cell, value pairs.
//   Next to it: meshes.json (tree, bush and boulder meshes with their first instance matrices), Textures/twig.png, leaf.png,
//   buildings.bytes (the hall and the ruins of a new game, their meshes and places), harbour.bytes (the harbour)
//   restored.bytes (each ruin as it looks restored, and the old mill's sails), decormesh.bytes and decor.json (the decorations), critters.bytes (the hens, the rooster), firemesh.bytes (the fire pit's flames, the accordion), pastimemesh.bytes (axes, telescope tube), tablemesh.bytes (checkers pieces, steam puff), rackmesh.bytes (fish, chime tube), craftmesh.bytes (pottery and spinning wheels), smithmesh.bytes (anvil, grindstone), benchmesh.bytes (workbench), weavemesh.bytes (loom, basket), sweepmesh.bytes (well sweep), archerymesh.bytes (archery), studiomesh.bytes (easel, greenhouse), stagemesh.bytes (balalaika, gazebo lantern), gorodkimesh.bytes (skittle, bat), puppetmesh.bytes (Petrushka, bear), ovenmesh.bytes (peel, oven glow, loaf, smoke puff), storymesh.bytes (book, page, lamp), wheelmesh.bytes (water wheel, drop), fishmesh.bytes (jumping fish, splash ring, fishing rod), playmesh.bytes (carousel top, seesaw beam), penmesh.bytes (goat, rope, rabbits), ridemesh.bytes (rocking horse, swing boat), stridemesh.bytes (giant strides' cap and rope, stilt), ringmesh.bytes (ring toss rings), umbmesh.bytes (the umbrella in its seven colours), barrelmesh.bytes (the watering can), creammesh.bytes (the ice-cream cart's umbrella, cone and scoops), netmesh.bytes (the butterfly net, the jump rope, the hoop and its stick, the spinning top, the paper plane, the ball), shipmesh.bytes (the shipyard's ship, the trade ship and the marker over it).
// Usage, from the repository root (needs the tests/ packages: cd tests && npm i):
//   node unity/tools/export-world.js [prototype/landscape.html] [unity/TerraMir/Assets/TerraMir/Resources/TerraMir/world.json]
const path = require('path');
const fs = require('fs');
const root = path.join(__dirname, '..', '..');
const req = m => { try { return require(m); } catch (e) { return require(path.join(root, 'tests', 'node_modules', m)); } };
const { chromium } = req('playwright');
const src = process.argv[2] || path.join(root, 'prototype', 'landscape.html');
const out = process.argv[3] || path.join(root, 'unity', 'TerraMir', 'Assets', 'TerraMir', 'Resources', 'TerraMir', 'world.json');

const i32 = v => { const b = Buffer.alloc(4); b.writeInt32LE(v); return b; };
const f32 = a => { const b = Buffer.alloc(a.length * 4); a.forEach((v, k) => b.writeFloatLE(v, k * 4)); return b; };

(async () => {
  let body = fs.readFileSync(src, 'utf8');
  const hook = 'window.__game={';
  if (body.split(hook).length !== 2) throw new Error('debug hook not found once in ' + src);
  body = body.replace(hook, hook + ' __exp(){ return {W,H,version:VERSION,heights:Array.from(heights),rock:Array.from(rock),region:Array.from(regionX),curY:Array.from(curY),' +
    'open:[0,1,2,3,4,5,6,7,8].map(k=>k===0||landOpen(k)?1:0),cam:{tx:cam.tx,tz:cam.tz,yaw:cam.yaw,pitch:cam.pitch,dist:cam.dist},' +
    'puffs:puffs.flatMap(p=>[+p.x.toFixed(4),+p.y.toFixed(4),+p.z.toFixed(4),+p.s.toFixed(4),+p.ph.toFixed(5),p.b,p.bank?1:0]),landC:[0,1,2,3,4,5,6,7,8].flatMap(k=>k?[LANDS[k].cx,LANDS[k].cz]:[0,0]),' +
    'base:Array.from(baseH),rb:Array.from(regionB),rc:Array.from(regionC),rd:Array.from(regionD),found:found?1:0,foundC:foundC?1:0,foundD:foundD?1:0,' +
    'hidden:Array.from({length:N},(_,c)=>hidden(c)?1:0),near:Array.from({length:N},(_,c)=>nearCoast73(c)?1:0),bridges:bridges.length,' +
    'costs:(()=>{ const o=[]; for(let a=MINL;a<=MAXL;a++) for(let b=MINL;b<=MAXL;b++) o.push(earthCost73(a,b)); return o; })(),' +
    'obj:Array.from(obj).flatMap((v,c)=>v?[c,v]:[]),bld:Array.from(bld).flatMap((v,c)=>v?[c,v]:[]),path:Array.from(pathM).flatMap((v,c)=>v?[c,v]:[]),secret:Array.from(secret).flatMap((v,c)=>v?[c,v]:[]),nx:NX,biome}; }, __sy(x,z){ return sampleY(x,z); },' +
    ' __col(vs){ return vs.flatMap(v=>[v,+tCol[v*3].toFixed(6),+tCol[v*3+1].toFixed(6),+tCol[v*3+2].toFixed(6)]); },' +
    // tree, bush and boulder meshes (the prototype builds them in code), their first instance matrices, and the leaf textures
    ' __meshes(){ const r=v=>+v.toFixed(5), geo=g=>{ const a=g.attributes, n=a.position.count, f=(at,k)=>at?Array.from(at.array).map(r):[];' +
    '   return {n, pos:f(a.position), nor:f(a.normal), col:f(a.color), twig:f(a.twig118), idx:g.index?Array.from(g.index.array):Array.from({length:n},(_,k)=>k)}; };' +
    '   const list=["birch","fir","snow","rock","sand","jungle"].map(k=>[k,bayTrees[k].geometry,bayTrees[k]]).concat([["meadow",treeMesh.geometry,treeMesh],["blossom",orchMesh.geometry,orchMesh],["boulder",rockMesh.geometry,rockMesh],["bush",bushMesh.geometry,bushMesh],' +
    '     ["folkBody",bodyGeo,{count:0,instanceMatrix:{array:[]}}],["folkHead",headGeo,{count:0,instanceMatrix:{array:[]}}],["folkBlob",blobGeo,{count:0,instanceMatrix:{array:[]}}],["folkPack",packGeo,{count:0,instanceMatrix:{array:[]}}],' +
    '     ["bushEmpty",bushEMesh.geometry,{count:0,instanceMatrix:{array:[]}}],["mark",markMesh.geometry,{count:0,instanceMatrix:{array:[]}}],' +
    '     ["bld_house_v0",GEO.bay_cottage1_v0,{count:0,instanceMatrix:{array:[]}}],["bld_house_v1",GEO.bay_cottage1_v1,{count:0,instanceMatrix:{array:[]}}],["bld_house_v2",GEO.bay_cottage1_v2,{count:0,instanceMatrix:{array:[]}}],' +
    '     ["bld_house2_v0",GEO.bay_cottage2_v0,{count:0,instanceMatrix:{array:[]}}],["bld_house2_v1",GEO.bay_cottage2_v1,{count:0,instanceMatrix:{array:[]}}],["bld_house2_v2",GEO.bay_cottage2_v2,{count:0,instanceMatrix:{array:[]}}],' +
    '     ["bld_lumber",GEO.lumber,{count:0,instanceMatrix:{array:[]}}],["bld_gather",GEO.gather,{count:0,instanceMatrix:{array:[]}}],["bld_lumber2",GEO.lumber2,{count:0,instanceMatrix:{array:[]}}],["bld_gather2",GEO.gather2,{count:0,instanceMatrix:{array:[]}}],["bld_pier",GEO.pier,{count:0,instanceMatrix:{array:[]}}],["bld_sawmill",GEO.sawmill,{count:0,instanceMatrix:{array:[]}}],["bld_sawmill2",GEO.sawmill2,{count:0,instanceMatrix:{array:[]}}],["bld_explorer",GEO.explorer,{count:0,instanceMatrix:{array:[]}}],["bld_quarry",GEO.quarry,{count:0,instanceMatrix:{array:[]}}],["bld_quarry2",GEO.quarry2,{count:0,instanceMatrix:{array:[]}}],["bld_fisher",GEO.fisher,{count:0,instanceMatrix:{array:[]}}],["bld_fisher2",GEO.fisher2,{count:0,instanceMatrix:{array:[]}}],["bld_farm",GEO.farm,{count:0,instanceMatrix:{array:[]}}],["bld_farm2",GEO.farm2,{count:0,instanceMatrix:{array:[]}}],["bld_store",GEO.store,{count:0,instanceMatrix:{array:[]}}],["bld_store2",GEO.store2,{count:0,instanceMatrix:{array:[]}}],["bld_market",GEO.market,{count:0,instanceMatrix:{array:[]}}],["bld_market2",GEO.market2,{count:0,instanceMatrix:{array:[]}}],["bld_bakery",GEO.bakery,{count:0,instanceMatrix:{array:[]}}],["bld_tools",GEO.tools,{count:0,instanceMatrix:{array:[]}}],["bld_carpenter",GEO.carpenter,{count:0,instanceMatrix:{array:[]}}],["bld_weaver",GEO.weaver,{count:0,instanceMatrix:{array:[]}}],["bld_office",GEO.bay_stone2,{count:0,instanceMatrix:{array:[]}}],["bld_shipyard",GEO.shipyard,{count:0,instanceMatrix:{array:[]}}],["bld_museum",GEO.museum,{count:0,instanceMatrix:{array:[]}}],["bld_windmill",GEO.windmill,{count:0,instanceMatrix:{array:[]}}],["bld_inn",GEO.inn,{count:0,instanceMatrix:{array:[]}}],["gst_body",gstBodyM.geometry,{count:0,instanceMatrix:{array:[]}}],["gst_head",GEO.gst70,{count:0,instanceMatrix:{array:[]}}],["gst_fid",GEO.fid70,{count:0,instanceMatrix:{array:[]}}],["gst_blob",blob70.geometry,{count:0,instanceMatrix:{array:[]}}],["bld_stable",GEO.stable,{count:0,instanceMatrix:{array:[]}}],["stb_hb0",((g,c)=>{const q=g.clone(),C=new THREE.Color(c),a=q.attributes.color;for(let k=0;k<a.count;k++)a.setXYZ(k,a.getX(k)*C.r,a.getY(k)*C.g,a.getZ(k)*C.b);return q;})(hrsB.geometry,0xb07040),{count:0,instanceMatrix:{array:[]}}],["stb_hh0",((g,c)=>{const q=g.clone(),C=new THREE.Color(c),a=q.attributes.color;for(let k=0;k<a.count;k++)a.setXYZ(k,a.getX(k)*C.r,a.getY(k)*C.g,a.getZ(k)*C.b);return q;})(hrsH.geometry,0xb07040),{count:0,instanceMatrix:{array:[]}}],["stb_hb1",((g,c)=>{const q=g.clone(),C=new THREE.Color(c),a=q.attributes.color;for(let k=0;k<a.count;k++)a.setXYZ(k,a.getX(k)*C.r,a.getY(k)*C.g,a.getZ(k)*C.b);return q;})(hrsB.geometry,0x5e3c26),{count:0,instanceMatrix:{array:[]}}],["stb_hh1",((g,c)=>{const q=g.clone(),C=new THREE.Color(c),a=q.attributes.color;for(let k=0;k<a.count;k++)a.setXYZ(k,a.getX(k)*C.r,a.getY(k)*C.g,a.getZ(k)*C.b);return q;})(hrsH.geometry,0x5e3c26),{count:0,instanceMatrix:{array:[]}}],["crt_body",GEO.crt70,{count:0,instanceMatrix:{array:[]}}],["crt_wheel",GEO.crtW70,{count:0,instanceMatrix:{array:[]}}],["crt_load",GEO.crtL70,{count:0,instanceMatrix:{array:[]}}],["crt_hay",GEO.crtH70,{count:0,instanceMatrix:{array:[]}}],["hrl_puff",hrlPf.geometry,{count:0,instanceMatrix:{array:[]}}],["bld_nhall",GEO.nhall,{count:0,instanceMatrix:{array:[]}}],["bld_boats",GEO.boats,{count:0,instanceMatrix:{array:[]}}],["rw_hull0",GEO.rwHull73[0],{count:0,instanceMatrix:{array:[]}}],["rw_rower0",GEO.rwRower73[0],{count:0,instanceMatrix:{array:[]}}],["rw_hull1",GEO.rwHull73[1],{count:0,instanceMatrix:{array:[]}}],["rw_rower1",GEO.rwRower73[1],{count:0,instanceMatrix:{array:[]}}],["rw_hull2",GEO.rwHull73[2],{count:0,instanceMatrix:{array:[]}}],["rw_rower2",GEO.rwRower73[2],{count:0,instanceMatrix:{array:[]}}],["rw_oar",GEO.rwOar73,{count:0,instanceMatrix:{array:[]}}],["acc_body",GEO.acc72,{count:0,instanceMatrix:{array:[]}}],["acc_bel",GEO.accB72,{count:0,instanceMatrix:{array:[]}}],["acc_end",GEO.accE72,{count:0,instanceMatrix:{array:[]}}],["nh_flag",NH_FLAG,{count:0,instanceMatrix:{array:[]}}],["wm_cap",GEO.wmCap,{count:0,instanceMatrix:{array:[]}}],["wm_sails",GEO.wmSails,{count:0,instanceMatrix:{array:[]}}],["bld_school",GEO.school,{count:0,instanceMatrix:{array:[]}}],["sch_crown",(()=>{const g=GEO.schCrown.clone(),c=new THREE.Color(0x86b552),a=g.attributes.color;for(let q=0;q<a.count;q++)a.setXYZ(q,a.getX(q)*c.r,a.getY(q)*c.g,a.getZ(q)*c.b);return g;})(),{count:0,instanceMatrix:{array:[]}}],["sch_bell",schBellM.geometry,{count:0,instanceMatrix:{array:[]}}],["scaffold",scaffoldGeo,{count:0,instanceMatrix:{array:[]}}]]);' +
    '   return list.map(([name,g,m])=>({name, ...geo(g), count:m.count, first:Array.from(m.instanceMatrix.array.slice(0,16*Math.min(m.count,12))).map(r)})); },' +
    // buildings of a new game (the hall and the ruins): one flat-shaded, vertex-coloured mesh each, not indexed
    ' __blds(){ return buildings.map((b,q)=>{ const e=bldMeshes[q], g=e.m.geometry; e.m.updateMatrixWorld(true);' +
    '   if(g.index) throw new Error("indexed building mesh "+b.t); if(e.m.material!==matFlat) throw new Error("building "+b.t+" is not matFlat");' +
    '   return {t:b.t,i:b.i,j:b.j,ruin:!!b.ruin,visible:e.m.visible,m:Array.from(e.m.matrixWorld.elements),pos:Array.from(g.attributes.position.array),col:Array.from(g.attributes.color.array)}; }); },' +
    // the harbour scene of Glory's Terra-Mir file (v265): its matFlat meshes as they stand in a new game
    // (the boats bob, so harbour.bytes differs a little from one export to the next)
    ' __bay(){ const o=[]; bayScene.updateMatrixWorld(true); bayScene.traverse(m=>{ if(!m.isMesh||m.material!==matFlat||m.geometry.index) return; let v=m.visible; for(let p=m.parent;p;p=p.parent) v=v&&p.visible;' +
    '   o.push({t:"harbour"+o.length,i:-1,j:-1,ruin:false,visible:v,m:Array.from(m.matrixWorld.elements),pos:Array.from(m.geometry.attributes.position.array),col:Array.from(m.geometry.attributes.color.array)}); }); return o; },' +
    // the restored ruins (restoreRuin: e.m.geometry = GEO[b.t] where the ruin stood) and the old mill's sails (bladesGeo, placeBlades)
    ' __restored(){ const o=[]; buildings.forEach((b,q)=>{ if(!B[b.t].restore) return; const e=bldMeshes[q], g=GEO[b.t]; e.m.updateMatrixWorld(true);' +
    '   if(!g||g.index||!g.attributes.color) throw new Error("no flat coloured mesh for the restored "+b.t);' +
    '   o.push({t:b.t,i:b.i,j:b.j,ruin:false,visible:e.m.visible,m:Array.from(e.m.matrixWorld.elements),pos:Array.from(g.attributes.position.array),col:Array.from(g.attributes.color.array)}); });' +
    '   if(bladesGeo.index) throw new Error("indexed sails");' +
    '   o.push({t:"blades",i:-1,j:-1,ruin:false,visible:false,m:[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1],pos:Array.from(bladesGeo.attributes.position.array),col:Array.from(bladesGeo.attributes.color.array)}); return o; },' +
    // the decorations (step U42): DECOR (names, costs, t, descriptions), DECOR_GROUPS and NEW_DEC for decor.json, and for
    // decormesh.bytes the whole look of each one that is not a rare (DECOR_MESH[t], moving parts at rest), the fence post and rail
    ' __decor(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], ks=Object.keys(DECOR), one=(t,g)=>{ if(!g||g.index||!g.attributes.color) throw new Error("no flat coloured mesh for decor "+t);' +
    '   return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos:Array.from(g.attributes.position.array),col:Array.from(g.attributes.color.array)}; };' +
    // and, for the kinds whose moving parts are drawn by their own views (steps U51-U59), the bare look refreshObjects places
    // (bare_<t>: DECOn_MESH without those parts), so that they are not drawn twice (step U60)
    '   const BARE={57:DECO12_MESH[1],58:DECO12_MESH[2],54:DECO11_MESH[1],60:DECO13_MESH[1],59:DECO13_MESH[0],62:DECO14_MESH[0],64:DECO14_MESH[2],67:DECO15_MESH[2],69:DECO16_MESH[1],73:DECO17_MESH[2],74:DECO18_MESH[0],76:DECO18_MESH[2],77:DECO19_MESH[0],78:DECO19_MESH[1],79:DECO19_MESH[2],80:DECO20_MESH[0],84:DECO21_MESH[1],85:DECO21_MESH[2],86:DECO22_MESH[0],88:DECO22_MESH[2],91:DECO23_MESH[2]};' +
    '   const meshes=ks.filter(k=>!DECOR[k].rare&&DECOR[k].t!==14).map(k=>one("dec_"+DECOR[k].t,DECOR_MESH[DECOR[k].t].geometry)).concat([one("dec_14",fenceMesh.geometry),one("dec_rail",railMesh.geometry)],Object.keys(BARE).map(t=>one("bare_"+t,BARE[t].geometry)));' +
    '   return {kinds:ks.map(k=>{ const d=DECOR[k]; return {k,name:d.name,desc:d.desc||"",wood:d.wood|0,planks:d.planks|0,stone:d.stone|0,t:d.t,rare:!!d.rare}; }),' +
    '     groups:DECOR_GROUPS.map(g=>({name:g[0],keys:g[1].slice()})),fresh:NEW_DEC.slice(),meshes}; },' +
    // the farm's animals (step U45): henMesh's merged look, front +z, feet at y 0; the rooster (step U46) and its wing
    // (roWingM's box in its Lambert colour, hinged at its top edge); the turkey, its fan and its wing (step U47); the hare
    // (hareMesh: white, tinted per instance, step U144); the deer and the first one's antlers (step U145);
    // the cat and its tail (white, tinted per instance, step U146); the sheep (step U147); the duck (step U148); the dove (step U149); the squirrel (step U150); the swallow (step U151); the heron and its wings (step U152)
    ' __critters(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g)=>{ if(!g||g.index||!g.attributes.color) throw new Error("no flat coloured mesh for "+t);' +
    '   return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos:Array.from(g.attributes.position.array),col:Array.from(g.attributes.color.array)}; };' +
    '   return [one("hen",henMesh.geometry),one("rooster",roMesh.geometry),one("rooster_wing",merge([{geo:roWingM.geometry,color:0x8e3622}])),' +
    '     one("turkey",tkMesh.geometry),one("turkey_fan",tkFan.geometry),one("turkey_wing",merge([{geo:tkWing.geometry,color:0x5c4532}])),one("hare",hareMesh.geometry),one("deer",deerMesh.geometry),one("deer_antlers",antlerMesh.geometry),one("cat",catMesh.geometry),one("cat_tail",catTail.geometry),one("sheep",sheepMesh.geometry),one("duck",duckMesh.geometry),one("dove",pigMesh.geometry),one("squirrel",sqMesh.geometry),one("swallow",swMesh.geometry),one("heron",heronMesh.geometry),one("heron_wings",heronWing.geometry),one("dragonfly",dfMesh.geometry),one("dragonfly_wings",dfWing.geometry),one("woodpecker",wpMesh.geometry),one("woodpecker_wings",wpWing.geometry),one("gull",gullMesh.geometry),one("gull_wings",gullWing.geometry),one("lily",lilyMesh.geometry),one("frog",frogMesh.geometry),one("stork",storkStand.geometry),one("stork_flying",storkFly.geometry),one("owl",owlMesh.geometry),one("owl_eyes",owlEye.geometry),one("bat",batMesh.geometry),one("hedgehog",hogMesh.geometry),one("hedgehog_apple",merge([{geo:new THREE.IcosahedronGeometry(.032,1),m:M4(0,0,0),color:0xd9453c}])),one("fox",foxMesh.geometry),one("fox_mouse",foxMs336.geometry),one("dog",dogMesh.geometry),one("dog_tail",dogTail.geometry),one("grasshopper",grsM.geometry),one("snail",snlM.geometry),one("bee",beeMesh.geometry),one("mushroom",mushMesh.geometry),one("fly_agaric",amaMesh.geometry),one("sky_bird",birdMesh.geometry),one("feeder_bird",fbMesh.geometry),one("duckling",dlMesh.geometry),one("dolphin",dlpM.geometry),one("beaver",bvM.geometry),one("beaver_branch",bvBrM.geometry),one("beaver_lodge",bvLodgeM.geometry),one("beaver_chip",merge([{geo:new THREE.BoxGeometry(.022,.008,.014),m:M4(0,0,0),color:0xe2c08a}])),one("reed",rdM.geometry),one("swan",snM.geometry),one("cygnet",snCM.geometry),one("swan_fly",snFM.geometry),one("swan_wing",snWM.geometry),one("crow",cwM.geometry),one("crow_wing",cwWM.geometry),one("bear",brM.geometry),one("boar_sow",bbSowM.geometry),one("boar_pig",bbPigM.geometry),one("boar_dirt",merge([{geo:new THREE.BoxGeometry(.035,.03,.035),m:M4(0,0,0),color:0x5b4330}])),one("boar_patch",merge([{geo:new THREE.CircleGeometry(.14,8).rotateX(-Math.PI/2),m:M4(0,0,0),color:0x4b3828}])),one("cow",cowM.geometry),one("cow_tail",cowTailM.geometry),one("cuckoo",ckBody.geometry),one("cuckoo_wing",ckWing.geometry),one("lark",lkM.geometry),one("lark_wing",lkWing.geometry),one("magpie",mpM.geometry),one("magpie_wing",mpWing.geometry),one("magpie_coin",mpCoin.geometry),one("magpie_spark",merge([BX(.09,.008,.008,0,0,0,0xfffbe0),BX(.008,.09,.008,0,0,0,0xfffbe0)])),one("nightingale",ngM.geometry),one("nightingale_throat",ngThroat.geometry),one("nightingale_wing",ngWing.geometry),one("otter",otM.geometry),one("otter_fish",otFish.geometry),one("kestrel",ksM.geometry),one("kestrel_tail",ksTail.geometry),one("kestrel_wing_l",ksWL.geometry),one("kestrel_wing_r",ksWR.geometry),one("kestrel_vole",ksVole.geometry),one("blackbird",drM.geometry),one("blackbird_wing",drWing.geometry),one("blackbird_worm",merge([{geo:drWorm.geometry,color:0xd07a84}])),one("kingfisher",kgM.geometry),one("kingfisher_wing",kgW.geometry),one("kingfisher_fish",kgFish.geometry),one("kingfisher_twig",kgTwig.geometry),one("wagtail",wgM.geometry),one("wagtail_tail",wgTail.geometry),one("wagtail_wing",wgWing.geometry),one("wagtail_midge",merge([{geo:wgMidge.geometry,color:0x2a2a2a}])),one("oriole",ivBody.geometry),one("oriole_wing",ivWing.geometry),one("hoopoe",udM.geometry),one("hoopoe_crest",udCrest.geometry),one("hoopoe_wing",udWing.geometry),one("hoopoe_grub",merge([{geo:udGrub.geometry,color:0xf2ead8}])),one("crab",krBody.geometry),one("crab_claw",krClaw.geometry),one("cormorant",bkM.geometry),one("cormorant_wing",bkWing.geometry),one("cormorant_fish",bkFish.geometry),one("sparrow",vbBody.geometry),one("sparrow_wing",vbWing.geometry),one("sparrow_puff",merge([{geo:vbPuff.geometry,color:0xcdb282}])),one("sparrow_patch",merge([[0,0,1,1],[.42,.2,.7,.8],[-.4,-.18,.66,.9],[.08,-.42,.55,.7],[-.2,.4,.5,.8]].map(p=>({geo:new THREE.CircleGeometry(1,16).rotateX(-Math.PI/2),m:M4(p[0],0,p[1],p[2],1,p[2]*p[3]),color:0xb89a68})))),one("lapwing",lwM.geometry),one("lapwing_wing",lwWing.geometry),one("pheasant",fzM.geometry),one("pheasant_wing",fzWing.geometry),one("strider",vdmM.geometry),one("tern",trnBody.geometry),one("tern_wing",trnWing.geometry),one("tern_fish",merge([{geo:trnFish.geometry,color:0xd4dde3}])),one("tern_drop",merge([{geo:trnDrop.geometry,color:0xf2fbff}])),one("osprey",ospBody.geometry),one("osprey_wing",ospWing.geometry),one("osprey_feet",ospFeet.geometry),one("osprey_fish",ospFish.geometry),one("osprey_drop",merge([{geo:ospDrop.geometry,color:0xf2fbff}])),one("puddler",glbBody.geometry),...GLB_COL.map((col,k)=>one("puddler_wing"+k,(()=>{ const p=glbGeo.attributes.position.array, q=[]; for(let i=0;i<p.length;i+=9){ for(let j=0;j<9;j++) q.push(p[i+j]); q.push(p[i],p[i+1],p[i+2],p[i+6],p[i+7],p[i+8],p[i+3],p[i+4],p[i+5]); } const g=new THREE.BufferGeometry(); g.setAttribute("position",new THREE.Float32BufferAttribute(q,3)); g.computeVertexNormals(); return merge([{geo:g,color:col}]); })())),one("raccoon",entBody.geometry),one("raccoon_head",entHead.geometry),one("raccoon_tail",entTail.geometry),one("raccoon_leg",entLeg.geometry),one("raccoon_food",entFood.geometry),one("raccoon_drop",merge([{geo:entDrop.geometry,color:0xf2fbff}])),one("kite",vrkKite.geometry),one("kite_wing",vrkKW.geometry),one("mob_crow",vrkCrow.geometry),one("mob_crow_wing",vrkCW.geometry),one("souslik",susBody.geometry),one("souslik_mound",susHole.geometry),one("hunt_sparrow",kvrBird.geometry),one("hunt_sparrow_wing",kvrBW.geometry),one("grebe",chgBody.geometry),one("grebe_head",chgHead.geometry),one("grebe_weed",chgWeed.geometry),one("grebe_drop",merge([{geo:chgDrop.geometry,color:0xf2fbff}])),one("swim_moose",lswB.geometry),one("swim_moose_head",lswH.geometry),one("swim_moose_antlers",lswA.geometry),one("swim_moose_drop",merge([{geo:lswDrop.geometry,color:0xe2f4ff}])),one("swim_dog",kpsDog.geometry),one("swim_dog_tail",kpsTail.geometry),one("swim_dog_drop",merge([{geo:kpsDrop.geometry,color:0xd8ecf8}])),one("tease_magpie_wing",mgdW.geometry),one("tease_bone",mgdBone.geometry),one("roe_doe",kslDoe.geometry),one("roe_fawn",kslFawn.geometry),one("roe_rump",kslRump.geometry),one("roe_neck",kslNeck.geometry),one("roe_head",kslHead.geometry),one("roe_leg",kslLeg.geometry),one("pelican",plkBody.geometry),one("pelican_head",plkHead.geometry),one("pelican_pouch",merge([{geo:plkPouch.geometry,color:0xf09a52}])),one("pelican_wing",plkWing.geometry),one("pelican_fish",merge([{geo:plkFish.geometry,color:0xcdd7de}])),one("pelican_drop",merge([{geo:plkDrop.geometry,color:0xf2fbff}])),one("dabble_feet",merge([{geo:dtpFeet.geometry,color:0xf0a13c}])),one("dabble_drop",merge([{geo:dtpDrop.geometry,color:0xe2f3ff}])),one("loon",gagBody.geometry),one("loon_head",gagHead.geometry),one("loon_wing",gagWing.geometry),one("loon_drop",merge([{geo:gagDrop.geometry,color:0xf2fbff}])),one("coot",lysB.geometry),one("coot_wing_r",lysWR.geometry),one("coot_wing_l",lysWL.geometry),one("coot_feet",lysFt.geometry),one("coot_drop",merge([{geo:lysDr.geometry,color:0xdfefff}])),one("turtle",crpB.geometry),one("turtle_head",crpH.geometry),one("turtle_leg",crpL.geometry),one("turtle_log",crpLog.geometry),one("turtle_drop",merge([{geo:crpDr.geometry,color:0xdfefff}])),one("peacock",pvlB.geometry),one("peacock_feather",pvlF.geometry),one("peahen",pvlH.geometry),one("peahen_head",pvlN.geometry),one("stick_dog",sbkDog.geometry),one("stick_dog_tail",sbkTail.geometry),one("lgk_duck",lgkB.geometry),one("lgk_wing_r",lgkWR.geometry),one("lgk_wing_l",lgkWL.geometry),one("lgk_twig",lgkS.geometry),one("lgk_frog",lgkF.geometry),one("lgk_sac",merge([{geo:lgkSac.geometry,color:0xe9eec0}])),one("lgk_drop",merge([{geo:lgkDr.geometry,color:0xdfefff}])),one("tch_cloud",tchC.geometry),one("tch_streak",merge([{geo:tchR.geometry,color:0xd6e4f0}])),one("tch_veil",merge([{geo:tchVl.geometry,color:0xaab6c2}])),one("tch_ring",merge([{geo:tchG.geometry,color:0xffffff}])),one("pyl_cloud",merge([{geo:pylCloud.geometry,color:0xead566}])),one("pyl_speck",merge([{geo:pylSpeck.geometry,color:0xe6cf4e}])),one("bog_core",merge([{geo:bogK.geometry,color:0xffffff}])),(o=>{ const P=o.pos.slice(), C=o.col.slice(); for(let k=0;k<o.pos.length;k+=9) for(const v of [0,2,1]){ for(let e=0;e<3;e++){ P.push(o.pos[k+v*3+e]); C.push(o.col[k+v*3+e]); } } o.pos=P; o.col=C; return o; })(one("vsm_seg",merge([{geo:vsmSeg.geometry,color:0xc4ccd2}]))),one("vsm_streak",merge([{geo:vsmStreak.geometry,color:0xffffff}])),one("vsm_cloud",merge([{geo:vsmCloud.geometry,color:0x89929a}])),one("vsm_spray",merge([{geo:vsmSpray.geometry,color:0xf4fbff}])),one("vsm_ring",merge([{geo:vsmRing.geometry,color:0xf2fbff}])),one("mdz_bell",mdzBell.geometry),one("mdz_arm",mdzArm.geometry),one("tph_air",merge([{geo:tphAir.geometry,color:0xffffff}])),one("tph_ground",merge([{geo:tphGr.geometry,color:0xf4f4ec}])),one("ppz_body",ppzM.geometry),one("ppz_wing",ppzWing.geometry),one("ppz_seed",ppzSeed.geometry),one("ppz_flake",ppzFlake.geometry),one("kz_body",kzM.geometry),one("kz_throat",kzThroat.geometry),one("kz_wing",kzWing.geometry),one("kz_moth",kzMoth.geometry),one("brd_body",brdM.geometry),one("brd_head",brdHd.geometry),one("brd_cheek",brdCk.geometry),one("brd_tail",brdTl.geometry),one("brd_seed",brdSeedM.geometry),one("brd_stump",brdStump.geometry),one("brd_hole",brdHole.geometry),one("sov_body",sovM.geometry),one("sov_head",sovH.geometry),one("sov_branch",sovB.geometry),one("sov_wing",sovW.geometry),one("sov_prey",sovP.geometry),one("bgv_hole",bgvHole.geometry),one("bgv_body",bgvBody.geometry),one("bgv_wing",bgvWing.geometry),one("bgv_wing_l",bgvWingL.geometry),one("sdp_body",sdpM.geometry),one("sdp_wing",sdpWing.geometry),one("sdp_foam",merge([{geo:sdpFoam.geometry,color:0xffffff}])),one("ggl_body",gglM.geometry),one("ggl_wing",gglW.geometry),one("ggl_duckling",gglD.geometry),one("ggl_hole",gglHole.geometry),one("pfn_body",pfnM.geometry),one("pfn_wing",pfnW.geometry),one("pfn_fish",pfnF.geometry),one("pfn_hole",pfnHole.geometry),one("ltg_body",ltgBody.geometry),one("ltg_wing",merge([{geo:ltgWing.geometry,color:0xb2a28b},{geo:ltgWing.geometry.clone().rotateZ(Math.PI).translate(0,-.012,0),color:0xb2a28b}])),one("ltg_hole",ltgHole.geometry),one("sf_body",sfM.geometry),one("woodcock",vdM.geometry),one("woodcock_wing_l",vdWL.geometry),one("woodcock_wing_r",vdWR.geometry),one("chafer",zhM.geometry),one("chafer_wing",merge([{geo:zhW.geometry,color:0xe6e2ee},{geo:zhW.geometry.clone().translate(-.016,0,.002).rotateZ(Math.PI).translate(.016,0,-.002),color:0xe6e2ee}])),one("snake_bead",uzBody.geometry),one("snake_head",uzHead.geometry),one("snake_tongue",uzTongue.geometry),one("bittern_legs",vpLegs.geometry),one("bittern_body",vpBody.geometry),one("bittern_neck",vpNeck.geometry),one("bittern_wing",vpWing.geometry),one("bittern_ring",merge([{geo:vpRing.geometry,color:0xffffff}])),one("badger",bdgM.geometry),one("badger_sett",bdgSettM.geometry),one("lynx",lxM.geometry),one("lynx_leg",lxLeg.geometry),one("thistle",thPlant.geometry),one("thistle_head",thHead.geometry),one("thistle_seed",thSeed.geometry),one("goldfinch",gfB.geometry),one("goldfinch_wing_l",gfWL.geometry),one("goldfinch_wing_r",gfWR.geometry),one("goldfinch_down",merge([{geo:gfFluff.geometry,color:0xffffff}])),one("dew_bead",merge([{geo:rsaBead.geometry,color:0xffffff}])),one("dew_glint",rsaGlint.geometry),one("sun_streak",merge([{geo:grdM.geometry,color:0xffffff}])),one("monarch",mnrB.geometry),one("monarch_wing_r",mnrW.geometry),one("monarch_wing_l",mnrL.geometry),one("albatross",albB.geometry),one("albatross_wing",albW.geometry),one("surf_drop",merge([{geo:prbD.geometry,color:0xffffff}])),one("surf_foam",merge([{geo:prbF.geometry,color:0xf4f8fa}])),one("manta",mntB.geometry),one("manta_fin",mntW.geometry),one("manta_drop",merge([{geo:mntD.geometry,color:0xffffff}])),one("flying_fish",lrbB.geometry),one("flying_fish_fin",lrbF.geometry),one("flying_fish_drop",merge([{geo:lrbD.geometry,color:0xffffff}])),one("starfish",mzvS.geometry),one("anemone",mzvA.geometry),one("lotus_pad",ltsPad.geometry),one("lotus_cup",ltsCup.geometry),one("lotus_stalk",ltsStk.geometry),one("lotus_petal",ltsPet.geometry),one("lotus_pod",ltsRec.geometry),one("lotus_drop",merge([{geo:ltsDrop.geometry,color:0xe8f6ff}])),one("capybara",cpbB.geometry),one("capybara_head",cpbH.geometry),one("capybara_bird",cpbBd.geometry),one("capybara_wing_r",cpbBR.geometry),one("capybara_wing_l",cpbBL.geometry),one("bustard",drfB.geometry),one("bustard_puff",drfP.geometry),one("rhea",rhaB.geometry),one("rhea_leg",rhaL.geometry),one("rhea_chick",rhaC.geometry),one("octopus",osmB.geometry),one("octopus_arm",osmA.geometry),one("octopus_ink",osmI.geometry),one("brook_foam",merge([{geo:new THREE.IcosahedronGeometry(.06,0),m:M4(0,0,0),color:0xf4f8fa}])),one("gey_rim",geyR.geometry),one("gey_col",geyC.geometry),one("gey_drop",geyD.geometry),one("gey_steam",geyS.geometry),one("kvl_tuft",kvlG.geometry),one("tts_shell",ttsB.geometry),one("tts_head",ttsH.geometry),one("tts_leg",ttsL.geometry),one("igu_body",iguB.geometry),one("igu_drop",iguD.geometry),one("png_body",pngB.geometry),one("png_flipper",pngF.geometry),one("png_drop",pngD.geometry),one("ccd_skin",ccdS.geometry),one("ccd_adult",ccdA.geometry),one("ccd_wing",ccdW.geometry),one("kas_body",kasB.geometry),one("kas_fin",kasF.geometry),one("kas_spout",merge([{geo:new THREE.SphereGeometry(1,8,6),m:M4(0,0,0),color:0xffffff}])),one("wsh_front",wshB.geometry),one("wsh_jaw",wshJ.geometry),one("wsh_rear",wshR.geometry),one("wsh_tail",wshC.geometry),one("wsh_pilot",wshP.geometry),one("wsh_speck",wshK.geometry),one("frg_male",frgB.geometry),one("frg_female",frgF.geometry),one("frg_pouch",frgP.geometry),one("frg_wing_r",frgR.geometry),one("frg_wing_l",frgL.geometry),one("cnd_body",cndB.geometry),one("cnd_shadow",merge([{geo:cndS.geometry,m:M4(0,0,0),color:0xffffff}])),one("hmb_body",hmbB.geometry),one("arm_body",armB.geometry),one("arm_ball",armBall.geometry),one("arm_hole",armHole.geometry),one("arm_dirt",armDirt.geometry),one("atr_body",atrB.geometry),one("atr_leg_f",atrLF.geometry),one("atr_leg_h",atrLH.geometry),one("atr_tail",atrTail.geometry),one("atr_tongue",atrTng.geometry),one("atr_mound",atrMnd.geometry),one("atr_scar",atrScar.geometry),one("atr_bug",atrBug.geometry),one("ibs_body",ibsB.geometry),one("ibs_fly",ibsF.geometry),one("ibs_neck",ibsN.geometry),one("ibs_head",ibsH.geometry),one("ibs_wing",ibsW.geometry),one("tcn_body",tcnB.geometry),one("tcn_head",tcnH.geometry),one("tcn_wing",tcnW.geometry),one("tcn_berry",tcnBer.geometry),one("kpc_body",kpcB.geometry),one("kpc_head",kpcH.geometry),one("kpc_arm",kpcA.geometry),one("kpc_stone",kpcStone.geometry),one("kpc_anvil",kpcAnv.geometry),one("kpc_nut",kpcNut.geometry),one("kpc_shell",kpcShell.geometry),one("tpr_mother",tprB.geometry),one("tpr_calf",tprC.geometry),one("tpr_leg",tprL.geometry),one("tpr_drop",tprSp.geometry),one("nsh_body",nshB.geometry),one("nsh_head",nshH.geometry),one("nsh_tail",nshT.geometry),one("nsh_leg",nshL.geometry),one("nsh_bit",nshBit.geometry),one("ipe_flower",ipeF.geometry),one("ipe_petal",ipeP.geometry),one("ipe_carpet",ipeC.geometry),one("jgr_body",jgrBm.geometry),one("jgr_head",jgrHm.geometry),one("jgr_tail",jgrT.geometry),one("jgr_leg",jgrL.geometry),one("jgr_drop",jgrSp.geometry),one("lct_nest",lctNest.geometry),one("lct_strip",lctStrip.geometry),one("lct_ant",lctAnt.geometry),one("lct_leaf",lctLeaf.geometry),one("mcw_body",mcwBody.geometry),one("mcw_fold",mcwFold.geometry),one("mcw_wing_r",mcwWR.geometry),one("mcw_wing_l",mcwWL.geometry),one("mcw_crumb",mcwCr.geometry),one("hwl_body",hwlB.geometry),one("hwl_head",hwlH.geometry),one("hwl_jaw",hwlJ.geometry),one("hwl_tail",hwlT.geometry),one("bto_body",btoB.geometry),one("bto_puff",merge([{geo:btoP.geometry,color:0xf4f8fa}])),one("slv_body",slvB.geometry),one("slv_head",slvH.geometry),one("slv_branch",slvBr.geometry),one("syc_mound",sycM.geometry),one("syc_body",sycB.geometry),one("syc_head",sycH.geometry),one("syc_wing",sycW.geometry),one("hpy_nest",hpyN.geometry),one("hpy_body",hpyB.geometry),one("hpy_head",hpyH.geometry),one("hpy_wing",hpyW.geometry),one("hpy_chick",hpyC.geometry),one("hpy_chick_head",hpyCH.geometry),one("hpy_chick_wing",hpyCW.geometry),one("vlk_puff",vlkS.geometry),one("vlk_glow",merge([{geo:vlkG.geometry,color:0xff7a2e}])),one("krl_branch",krlBr.geometry),one("krl_brain",krlBn.geometry),one("krl_fan",krlFn.geometry),one("krl_fish",krlF.geometry),one("tkl_pool",tklP.geometry),one("tkl_steam",merge([{geo:tklS.geometry,color:0xffffff}])),one("tkl_bubble",merge([{geo:tklB.geometry,color:0xeafffc}])),one("ots_shell",otsSh.geometry),one("ots_body",otsBd.geometry),one("ots_tail",otsAb.geometry),one("lvr_crust",lvrC.geometry),one("lvr_glow",merge([{geo:lvrG.geometry,color:0xffffff}])),one("lvr_spark",merge([{geo:lvrS.geometry,color:0xffd27a}])),one("chm_branch",chmP.geometry),one("chm_body",chmB.geometry),one("chm_eye",merge([{geo:chmE.geometry,color:0x8fd06a}])),one("chm_pupil",merge([{geo:chmU.geometry,color:0x141414}])),one("chm_fly",chmF.geometry),one("chm_tongue",merge([{geo:chmTg.geometry,color:0xf27a9a}])),one("akl_body",aklB.geometry),one("akl_tail",aklT.geometry),one("akl_wake",aklW.geometry),one("vlm_seg",merge([{geo:vlmL.geometry,color:0xeadcff}])),one("vlm_flash",merge([{geo:vlmF.geometry,color:0xcbb8ff}])),one("glm_stem",glmS.geometry),one("glm_cap",glmC.geometry),one("glm_glow",merge([{geo:glmG.geometry,color:0x7dffd2}])),one("glm_ring",merge([{geo:glmR.geometry,color:0x7dffd2}])),one("glm_spore",merge([{geo:glmD.geometry,color:0xa8ffe4}])),one("fgu_body",fguB.geometry),one("fgu_spikes",fguS.geometry),one("bgm_body",bgmB.geometry),one("bgm_head",bgmH.geometry),one("bgm_jaw",bgmJ.geometry),one("bgm_drop",merge([{geo:bgmD.geometry,color:0xf2fbff}])),one("mrn_rock",mrnR.geometry),one("mrn_neck",mrnN.geometry),one("mrn_head",mrnH.geometry),one("mrn_jaw",mrnJ.geometry),one("ele_body",eleB.geometry),one("ele_ear",eleE.geometry),one("ele_leg",eleL.geometry),one("ele_trunk",eleK.geometry),one("ele_tusk",eleT.geometry),one("ele_drop",eleD.geometry),one("zbr_body",zbrB.geometry),one("zbr_head",zbrH.geometry),one("zbr_leg",zbrL.geometry),one("zbr_tail",zbrT.geometry),one("zbr_dust",zbrD.geometry),one("grf_body",grfB.geometry),one("grf_neck",grfN.geometry),one("grf_leg",grfL.geometry),one("grf_leaf",grfF.geometry),one("amf_column",amfB.geometry),one("amf_tentacle",amfT.geometry),one("amf_fish",amfF.geometry),one("srk_body",srkB.geometry),one("srk_mound",srkM.geometry),one("srk_dirt",srkD.geometry),one("krt_body",krtB.geometry),one("krt_stripe",krtS.geometry),one("krt_fin",krtF.geometry),one("krt_head",krtH.geometry),one("krt_tentacle",krtT.geometry),one("krt_ink",krtI.geometry),one("rhn_body",rhnB.geometry),one("rhn_head",rhnH.geometry),one("rhn_leg",rhnL.geometry),one("rhn_pool",rhnPool.geometry),one("rhn_bird",rhnBird.geometry),one("rhn_drop",rhnD.geometry),one("dgn_body",dgnB.geometry),one("dgn_tail",dgnT.geometry),one("dgn_blade",dgnG.geometry),one("dgn_puff",dgnD.geometry),one("dgn_spray",dgnS.geometry),one("wtg_body",wtgB.geometry),one("wtg_head",wtgH.geometry),one("wtg_leg",wtgL.geometry),one("wtg_tail",wtgT.geometry),one("wtg_burrow",wtgN.geometry),one("wtg_dust",wtgD.geometry),one("wvr_bird",wvrB.geometry),one("wvr_wing",wvrWg.geometry),one("wvr_nest",wvrN.geometry),one("wvr_grass",wvrG.geometry),one("wvr_fibre",wvrF.geometry),one("prf_body",prfB.geometry),one("prf_fin",prfFn.geometry),one("prf_chip",prfC.geometry),one("prf_sand",prfS.geometry),one("scb_body",scbB.geometry),one("scb_wing",scbWg.geometry),one("scb_ball",scbBl.geometry),one("scb_pat",scbPat.geometry),one("scb_speck",scbD.geometry),one("kkr_palm",kkrPalm.geometry.toNonIndexed()),one("kkr_body",kkrB.geometry),one("kkr_claw",kkrC.geometry),one("kkr_nut",kkrN.geometry),one("kkr_half",kkrH.geometry),one("kkr_rock",kkrR.geometry),one("kkr_bit",kkrD.geometry)]; },' +
    // the fire pit's flames (FP_FL, MeshBasicMaterial with vertex colours) and the accordion in a player's hands (accM), step U50
    ' __fire(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g)=>{ if(!g||g.index||!g.attributes.color) throw new Error("no flat coloured mesh for "+t);' +
    '   return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos:Array.from(g.attributes.position.array),col:Array.from(g.attributes.color.array)}; };' +
    '   return [one("flame",FP_FL.geometry),one("accordion",accM.geometry)]; },' +
    // the pastimes' moving parts (step U51): the axe in a chopper's hands (axeM), the axe stuck in an idle block (axeStuck),
    // the telescope's tube (telM, hinged at its middle)
    ' __pastimes(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g)=>{ if(!g||g.index||!g.attributes.color) throw new Error("no flat coloured mesh for "+t);' +
    '   return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos:Array.from(g.attributes.position.array),col:Array.from(g.attributes.color.array)}; };' +
    '   return [one("axe",axeM.geometry),one("axe_stuck",axeStuck.geometry),one("tube",telM.geometry)]; },' +
    // the checkers pieces (pieceM, white and dark by its instance colours CHK_W and CHK_B, baked in) and the samovar's steam
    // puff (teaPuffM: an icosahedron in white; its look is the material's), step U52
    ' __tables(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], g=pieceM.geometry, P=teaPuffM.geometry;' +
    '   if(!g||g.index||!g.attributes.color||!P||P.index) throw new Error("no flat mesh for the pieces or the puff");' +
    '   const tint=c=>Array.from(g.attributes.color.array).map((v,k)=>v*(k%3===0?c.r:k%3===1?c.g:c.b)), one=(t,pos,col)=>({t,i:-1,j:-1,ruin:false,visible:true,m:I,pos,col});' +
    '   const pp=Array.from(P.attributes.position.array);' +
    '   return [one("piece_w",Array.from(g.attributes.position.array),tint(CHK_W)),one("piece_b",Array.from(g.attributes.position.array),tint(CHK_B)),one("puff",pp,pp.map(()=>1))]; },' +
    // the fish on the racks (FISH_GEO: the white fish, tinted per instance, and its string, split by colour) and a wind
    // chime's tube (chimeM, a unit long, hanging down), step U53
    ' __racks(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], g=FISH_GEO, T=chimeM.geometry;' +
    '   if(!g||g.index||!g.attributes.color||!T||T.index||!T.attributes.color) throw new Error("no flat coloured mesh for the fish or the chime");' +
    '   const pos=g.attributes.position.array, col=g.attributes.color.array, body={p:[],c:[]}, str={p:[],c:[]}, one=(t,pos,col)=>({t,i:-1,j:-1,ruin:false,visible:true,m:I,pos,col});' +
    '   for(let k=0;k<pos.length;k+=9){ const o=col[k]>.99&&col[k+1]>.99&&col[k+2]>.99?body:str; for(let m=0;m<9;m++){ o.p.push(pos[k+m]); o.c.push(col[k+m]); } }' +
    '   return [one("fish",body.p,body.c),one("fish_string",str.p,str.c),one("chime",Array.from(T.attributes.position.array),Array.from(T.attributes.color.array))]; },' +
    // the pottery wheel's disc (potDisc), the clay on it (potClay), a finished jug (potDone, white: glazed per instance),
    // the spinning wheel (wheelM) and its skein (yarnM, white: coloured per instance), step U54
    ' __crafts(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g,white)=>{ if(!g||g.index||!white&&!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   const pos=Array.from(g.attributes.position.array); return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos,col:white?pos.map(()=>1):Array.from(g.attributes.color.array)}; };' +
    '   return [one("disc",potDisc.geometry),one("clay",potClay.geometry),one("jug",potDone.geometry,true),one("wheel",wheelM.geometry),one("yarn",yarnM.geometry,true)]; },' +
    // the smith's hammer (hamM), the horseshoe (shoeM) and the forge's glow box (anvGlow), both white: coloured per
    // instance), the grindstone's wheel (grWheelM) and the axe held to it (grAxeM), step U55
    ' __smithy(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0,white)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||!white&&!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   const pos=Array.from(g.attributes.position.array); return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos,col:white?pos.map(()=>1):Array.from(g.attributes.color.array)}; };' +
    '   return [one("hammer",hamM.geometry),one("shoe",shoeM.geometry,true),one("forge",anvGlow.geometry,true),one("stone",grWheelM.geometry),one("blade",grAxeM.geometry)]; },' +
    // the lit windows and door light of the evening (step U30): WIN and DOORP as they stand after hkFill, by building key
    // the workbench's plane (planeM) and a curl of shaving (shavM), step U56
    ' __bench(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos:Array.from(g.attributes.position.array),col:Array.from(g.attributes.color.array)}; };' +
    '   return [one("plane",planeM.geometry),one("shaving",shavM.geometry)]; },' +
    // the loom's beater (loomBeatM), shuttle (loomShM), a woven row (loomStM, white: coloured per instance) and a rolled
    // runner (loomRollM, white); the basket's stakes (bskStakeM), a row of willow (bskRowM, white), the rod being woven
    // (bskRodM, its material's colour) and a finished basket (bskDoneM), step U57
    ' __weave(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0,tint)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||tint===undefined&&!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   const pos=Array.from(g.attributes.position.array), k=tint===undefined?null:new THREE.Color(tint); return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos,col:k?pos.map((_,i)=>[k.r,k.g,k.b][i%3]):Array.from(g.attributes.color.array)}; };' +
    '   return [one("beater",loomBeatM.geometry),one("shuttle",loomShM.geometry),one("strip",loomStM.geometry,0xffffff),one("roll",loomRollM.geometry,0xffffff),' +
    '     one("stakes",bskStakeM.geometry),one("row",bskRowM.geometry,0xffffff),one("rod",bskRodM.geometry,0xd8b070),one("basket",bskDoneM.geometry)]; },' +
    // the well sweep's pole with its counterweight (swM) and the rope with the bucket (swRopeM), step U58
    ' __sweep(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos:Array.from(g.attributes.position.array),col:Array.from(g.attributes.color.array)}; };' +
    '   return [one("pole",swM.geometry),one("rope",swRopeM.geometry)]; },' +
    // the archer's bow (arcBowM), a half of its string (arcStrM: a unit stick, its colour) and an arrow (arcArrM), step U59
    ' __archery(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0,tint)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||tint===undefined&&!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   const pos=Array.from(g.attributes.position.array), k=tint===undefined?null:new THREE.Color(tint); return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos,col:k?pos.map((_,i)=>[k.r,k.g,k.b][i%3]):Array.from(g.attributes.color.array)}; };' +
    '   return [one("bow",arcBowM.geometry),one("string",arcStrM.geometry,0xf2ece0),one("arrow",arcArrM.geometry)]; },' +
    // the easel's painted bands (PAINT_GEO: the meadow, the hills, the sky, the sun; white, coloured per instance), the
    // painter's brush (brushM) and palette (palM); the greenhouse's glass (ghGlass), the watering can (canM) and the water
    // running from it (dropM, its colour), step U61
    ' __studio(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos:Array.from(g.attributes.position.array),col:Array.from(g.attributes.color.array)}; };' +
    '   return PAINT_GEO.map((g,k)=>one("band"+k,g)).concat([one("brush",brushM.geometry),one("palette",palM.geometry),one("glass",ghGlass.geometry),one("can",canM.geometry),one("stream",dropM.geometry)]); },' +
    // the stage's balalaika (balM) and the gazebo's lantern (gazLampM, its colour baked in) (step U62)
    ' __stage(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0,tint)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||tint===undefined&&!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   const pos=Array.from(g.attributes.position.array), k=tint===undefined?null:new THREE.Color(tint); return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos,col:k?pos.map((_,i)=>[k.r,k.g,k.b][i%3]):Array.from(g.attributes.color.array)}; };' +
    '   return [one("bal",balM.geometry),one("lamp",gazLampM.geometry,0xffd27a)]; },' +
    // gorodki's skittle (gorSkM) and bat (gorBatM) (step U63)
    ' __gorodki(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos:Array.from(g.attributes.position.array),col:Array.from(g.attributes.color.array)}; };' +
    '   return [one("skittle",gorSkM.geometry),one("bat",gorBatM.geometry)]; },' +
    // the puppet theatre's Petrushka (pupAM) and bear (pupBM) (step U64)
    ' __puppets(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos:Array.from(g.attributes.position.array),col:Array.from(g.attributes.color.array)}; };' +
    '   return [one("petrushka",pupAM.geometry),one("bear",pupBM.geometry)]; },' +
    // the outdoor oven's peel, mouth glow (white, coloured per instance) and loaf, and a smoke puff (its colour baked in) (step U65)
    ' __oven(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0,tint)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||tint===undefined&&!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   const pos=Array.from(g.attributes.position.array), k=tint===undefined?null:new THREE.Color(tint); return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos,col:k?pos.map((_,i)=>[k.r,k.g,k.b][i%3]):Array.from(g.attributes.color.array)}; };' +
    '   return [one("peel",peelM.geometry),one("glow",ovenGlow.geometry,0xffffff),one("loaf",loafM.geometry),one("smoke",smokeMesh.geometry,0xf4f3ee)]; },' +
    ' __story(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0,tint)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||tint===undefined&&!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   const pos=Array.from(g.attributes.position.array), k=tint===undefined?null:new THREE.Color(tint); return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos,col:k?pos.map((_,i)=>[k.r,k.g,k.b][i%3]):Array.from(g.attributes.color.array)}; };' +
    '   return [one("book",stBookM.geometry),one("page",stPageM.geometry,0xfbf8ee),one("lamp",stLampM.geometry,0xffd27a)]; },' +
    ' __wheel(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0,tint)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||tint===undefined&&!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   const pos=Array.from(g.attributes.position.array), k=tint===undefined?null:new THREE.Color(tint); return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos,col:k?pos.map((_,i)=>[k.r,k.g,k.b][i%3]):Array.from(g.attributes.color.array)}; };' +
    '   return [one("wheel",wwM.geometry),one("drop",wwDropM.geometry,0xdff4ff)]; },' +
    ' __fish(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0,tint)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||tint===undefined&&!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   const pos=Array.from(g.attributes.position.array), k=tint===undefined?null:new THREE.Color(tint); return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos,col:k?pos.map((_,i)=>[k.r,k.g,k.b][i%3]):Array.from(g.attributes.color.array)}; };' +
    '   return [one("fish",fjMesh.geometry),one("ring",ripples[0].m.geometry,0xffffff),one("rod",rodMesh.geometry)]; },' +
    // the playground's moving parts (step U74): the carousel's turning top with its horses, the seesaw's beam
    ' __play(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos:Array.from(g.attributes.position.array),col:Array.from(g.attributes.color.array)}; };' +
    '   return [one("cartop",carTop.geometry),one("sawbeam",sawBeam.geometry)]; },' +
    // the pens' animals (step U75): the goat's body and head, its rope (a tinted unit box), a rabbit in each of its colours
    ' __pens(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0,tint,mul)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||tint===undefined&&!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   const pos=Array.from(g.attributes.position.array), k=tint===undefined?null:new THREE.Color(tint), m=mul?[mul.r,mul.g,mul.b]:[1,1,1];' +
    '   return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos,col:k?pos.map((_,i)=>[k.r,k.g,k.b][i%3]):Array.from(g.attributes.color.array).map((v,i)=>v*m[i%3])}; };' +
    '   return [one("goatbody",goatM.geometry),one("goathead",goatHd.geometry),one("rope",ropeM.geometry,0xb09060)].concat(RAB_COL.map((c,k)=>one("rabbit"+k,rabM.geometry,undefined,c))); },' +
    // the rides (step U76): the rocking horse on its rockers, the swing boat with its hangers
    ' __rides(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos:Array.from(g.attributes.position.array),col:Array.from(g.attributes.color.array)}; };' +
    '   return [one("horse",rhM.geometry),one("boat",swbM.geometry)]; },' +
    // the giant strides' turning cap and a rope, a stilt (step U77); the rope and the stilt are unit boxes standing on y 0..1
    ' __strides(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0,tint)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||tint===undefined&&!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   const pos=Array.from(g.attributes.position.array), k=tint===undefined?null:new THREE.Color(tint); return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos,col:k?pos.map((_,i)=>[k.r,k.g,k.b][i%3]):Array.from(g.attributes.color.array)}; };' +
    '   return [one("gscap",gsCapM.geometry),one("gsrope",gsRopeM.geometry,0xd8c8a0),one("stilt",stlM.geometry,0x9a6a40)]; },' +
    // the ring toss's ring in each of its five colours (step U78)
    ' __rings(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0,tint)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g) throw new Error("no mesh for "+t);' +
    '   const pos=Array.from(g.attributes.position.array), k=new THREE.Color(tint); return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos,col:pos.map((_,i)=>[k.r,k.g,k.b][i%3])}; };' +
    '   return RT_COL.map((c,k)=>one("ring"+k,rtRingM.geometry,c)); },' +
    // the residents' umbrella in each of its seven colours (step U80): the canopy takes the colour, the stick and the tip are tinted by it
    ' __umb(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0,mul)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   const pos=Array.from(g.attributes.position.array), m=[mul.r,mul.g,mul.b]; return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos,col:Array.from(g.attributes.color.array).map((v,i)=>v*m[i%3])}; };' +
    '   return UMB_COL.map((c,k)=>one("umb"+k,umbMesh.geometry,c)); },' +
    // the ice-cream cart's umbrella, a cone and its scoop in each of the three colours (step U104)
    ' __cream(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0,tint)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||tint===undefined&&!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   const pos=Array.from(g.attributes.position.array), k=tint===undefined?null:new THREE.Color(tint); return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos,col:k?pos.map((_,i)=>[k.r,k.g,k.b][i%3]):Array.from(g.attributes.color.array)}; };' +
    '   return [one("icumb",umbM.geometry),one("cone",coneM.geometry,0xd09a50)].concat(CONE_COL.map((c,k)=>one("scoop"+k,scoopM.geometry,c))); },' +
    // the children's butterfly net (step U106), jump rope (step U107), hoop and its stick (step U109), spinning top (step U110), paper plane (step U111), ball (step U112), tag cap (step U113), blindfold (step U114), paper boat (step U118); the sandcastle's base, keep, tower, flag and bucket (step U140), the skimming stone, the kite and its tail, the chizhik's peg, stick and ring
    ' __nets(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], one=(t,g0)=>{ const g=g0&&g0.index?g0.toNonIndexed():g0; if(!g||!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos:Array.from(g.attributes.position.array),col:Array.from(g.attributes.color.array)}; },' +
    // a mesh drawn from both sides (the blindfold band, an open tube): each triangle once more the other way round
    '   two=o=>{ const P=o.pos.slice(), C=o.col.slice(); for(let k=0;k<o.pos.length;k+=9) for(const v of [0,2,1]){ for(let e=0;e<3;e++){ P.push(o.pos[k+v*3+e]); C.push(o.col[k+v*3+e]); } } o.pos=P; o.col=C; return o; };' +
    '   return [one("net",netM.geometry),one("jrope",jrM.geometry),one("hoop",hpM.geometry),one("hstick",hpStk.geometry),one("top",tpM.geometry),one("pplane",plM.geometry),one("ball",mjM.geometry),one("tgcap",tgCap.geometry),two(one("jmband",jmBand.geometry)),one("paper",paperM.geometry),one("sack",skSack.geometry),one("skline",merge([{geo:skLine.geometry,color:0xf4f2ea}])),one("rez",rezM.geometry),one("karlink",karLink.geometry),two(one("crown",karCrown.geometry)),one("shtball",shtBall.geometry),one("udobag",udoBag.geometry),one("udorope",udoRope.geometry),one("lapball",lapBall.geometry),one("lapbat",lapBat.geometry),one("lapline",lapLine.geometry),one("vybball",vybBall.geometry),one("tsg",tsgM.geometry),one("hutfl",hutFl.geometry),one("hutlf",hutLf.geometry),one("hutstk",merge([{geo:hutStk.geometry,color:0x7a5634}])),one("lshhd",lshHd.geometry),one("lshstk",lshStk.geometry),one("brzdrop",merge([{geo:brzDrop.geometry,color:0xffffff}])),one("tdpdrop",merge([{geo:tdpDrop.geometry,color:0xcfeaf2}])),two(one("tdpjar",tdpJar.geometry)),one("tdprim",merge([{geo:tdpRim.geometry,color:0xa8c8d0}])),one("tdptad",tdpTad.geometry),one("tdpwat",merge([{geo:tdpWat.geometry,color:0x7fb4c4}])),one("snfblock",snfBlock.geometry),one("snfflag",snfFlag.geometry),one("zcbase",zcBase.geometry),one("zckeep",zcKeep.geometry),one("zctow",zcTow.geometry),one("zcflag",zcFlag.geometry),one("zcbuck",zcBuck.geometry),one("stone",stoneM.geometry),one("kite",kiteMesh.geometry),one("kitetail",kiteTail.geometry),one("czpeg",czPeg.geometry),one("czstk",czStk.geometry),one("czring",czRing.geometry)]; },' +
    // the rain barrel's watering can (step U81)
    ' __barrel(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], g0=wcanM.geometry, g=g0.index?g0.toNonIndexed():g0; if(!g.attributes.color) throw new Error("no flat mesh for wcan");' +
    '   return [{t:"wcan",i:-1,j:-1,ruin:false,visible:true,m:I,pos:Array.from(g.attributes.position.array),col:Array.from(g.attributes.color.array)}]; },' +
    // the shipyard's ship (voyMesh, step U87), in its own coordinates; the view scales it by 1.35
    ' __voy(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], F=(t,mesh)=>{ const g0=mesh.geometry, g=g0.index?g0.toNonIndexed():g0; if(!g.attributes.color) throw new Error("no flat mesh for "+t);' +
    '   return {t,i:-1,j:-1,ruin:false,visible:true,m:I,pos:Array.from(g.attributes.position.array),col:Array.from(g.attributes.color.array)}; };' +
    '   return [F("ship",voyMesh),F("trade",shipMesh),F("mark",wishMesh)]; },' +
    // the forest, stone and stilt houses at levels 1 and 2 in their three variants (step U100): GEO.bay_<style><level>_v<n>
    ' __houses(){ const I=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1], out=[]; for(const s of ["forest","stone","stilt"]) for(const l of [1,2]) for(let v=0;v<3;v++){ const g0=GEO["bay_"+s+l+"_v"+v], g=g0&&g0.index?g0.toNonIndexed():g0;' +
    '   if(!g||!g.attributes.color) throw new Error("no flat mesh for bay_"+s+l+"_v"+v); out.push({t:"bld_house_"+s+l+"_v"+v,i:-1,j:-1,ruin:false,visible:true,m:I,pos:Array.from(g.attributes.position.array),col:Array.from(g.attributes.color.array)}); } return out; },' +
    ' __evening(){ return {wins:Object.keys(WIN).map(k=>({k,v:[].concat(...WIN[k])})),doors:Object.keys(DOORP).map(k=>({k,x:DOORP[k][0],z:DOORP[k][1]})),chims:Object.keys(CHIMNEY).map(k=>({k,v:CHIMNEY[k]}))}; },' +
    // the leaf surface is a DataTexture (row 0 = v 0, at the bottom of a PNG), the twig atlas a canvas (flipY, top row = v 1)
    ' __tex(){ const im=bladeTexture118.image, n=im.width, c=document.createElement("canvas"); c.width=n; c.height=im.height; const x=c.getContext("2d"), id=x.createImageData(n,im.height);' +
    '   for(let y=0;y<im.height;y++) id.data.set(im.data.subarray((im.height-1-y)*n*4,(im.height-y)*n*4),y*n*4); x.putImageData(id,0,0);' +
    '   return {twig:twigTexture118.image.toDataURL("image/png"), leaf:c.toDataURL("image/png"), hop:hopTex.image.toDataURL("image/png")}; },');   // hop: the chalked hopscotch (step U103)
  const html = '<!doctype html><html><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"></head><body>' + body + '</body></html>';
  const threeFile = (() => { try { return require.resolve('three/build/three.min.js'); } catch (e) { return path.join(root, 'tests', 'node_modules', 'three', 'build', 'three.min.js'); } })();
  const three = fs.readFileSync(threeFile, 'utf8');
  const browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const page = await browser.newPage({ viewport: { width: 1280, height: 800 } });
  const errs = [];
  page.on('pageerror', e => errs.push(e.message));
  await page.route('**/*', r => {
    const u = r.request().url();
    if (u.startsWith('http://local/')) return r.fulfill({ contentType: 'text/html', body: html });
    if (u.includes('three.min.js')) return r.fulfill({ contentType: 'application/javascript', body: three });
    return r.abort();
  });
  await page.goto('http://local/');
  await page.evaluate(() => { try { localStorage.clear(); sessionStorage.clear(); } catch (e) {} });
  await page.reload();
  await page.waitForTimeout(9000);
  const w = await page.evaluate(() => window.__game.__exp());
  let moving = 0;
  for (let c = 0; c < w.heights.length; c++) if (w.curY[c] !== Math.fround(w.heights[c] * 0.6)) moving++;
  if (moving) throw new Error(moving + ' cells are still moving; the export needs a settled world');
  // reference points: a fixed pseudo-random spread over the whole map, plus mesh vertices on a few rows
  let seed = 12345; const rnd = () => (seed = (seed * 1103515245 + 12345) % 2147483648) / 2147483648;
  const pts = [];
  for (let k = 0; k < 2400; k++) pts.push([+(0.2 + rnd() * (w.W - 0.4)).toFixed(4), +(0.2 + rnd() * (w.H - 0.4)).toFixed(4)]);
  for (const z of [12, 37.5, 61, 98.25]) for (let a = 0; a <= w.W * 7; a += 3) pts.push([a / 7, z]);
  const golden = await page.evaluate(P => { const o = []; for (const [x, z] of P) o.push(x, z, window.__game.__sy(x, z)); return o; }, pts);
  // ground colours (tCol, the vertex colours of rebuild()) at fixed vertices: the whole map, the old bay twice as dense
  if (w.biome !== 'meadow') throw new Error('the start world is not the meadow biome');
  const NZ = w.H * 7 + 1, vs = [];
  for (let k = 0; k < 2500; k++) vs.push(Math.floor(rnd() * w.nx * NZ));
  for (let k = 0; k < 2500; k++) vs.push(Math.floor(rnd() * 60 * 7) * w.nx + Math.floor(rnd() * w.nx));
  const goldenCol = await page.evaluate(V => window.__game.__col(V), vs);
  const meshes = await page.evaluate(() => window.__game.__meshes());
  const tex = await page.evaluate(() => window.__game.__tex());
  const blds = await page.evaluate(() => window.__game.__blds());
  const bay = await page.evaluate(() => window.__game.__bay());
  const restored = await page.evaluate(() => window.__game.__restored());
  const evening = await page.evaluate(() => window.__game.__evening());
  const decor = await page.evaluate(() => window.__game.__decor());
  const critters = await page.evaluate(() => window.__game.__critters());
  const fire = await page.evaluate(() => window.__game.__fire());
  const pastimes = await page.evaluate(() => window.__game.__pastimes());
  const tables = await page.evaluate(() => window.__game.__tables());
  const racks = await page.evaluate(() => window.__game.__racks());
  const crafts = await page.evaluate(() => window.__game.__crafts());
  const smithy = await page.evaluate(() => window.__game.__smithy());
  const bench = await page.evaluate(() => window.__game.__bench());
  const weave = await page.evaluate(() => window.__game.__weave());
  const sweep = await page.evaluate(() => window.__game.__sweep());
  const archery = await page.evaluate(() => window.__game.__archery());
  const studio = await page.evaluate(() => window.__game.__studio());
  const stage = await page.evaluate(() => window.__game.__stage());
  const gorodki = await page.evaluate(() => window.__game.__gorodki());
  const puppets = await page.evaluate(() => window.__game.__puppets());
  const oven = await page.evaluate(() => window.__game.__oven());
  const story = await page.evaluate(() => window.__game.__story());
  const wheel = await page.evaluate(() => window.__game.__wheel());
  const fish = await page.evaluate(() => window.__game.__fish());
  const play = await page.evaluate(() => window.__game.__play());
  const pens = await page.evaluate(() => window.__game.__pens());
  const rides = await page.evaluate(() => window.__game.__rides());
  const strides = await page.evaluate(() => window.__game.__strides());
  const rings = await page.evaluate(() => window.__game.__rings());
  const umbs = await page.evaluate(() => window.__game.__umb());
  const cream = await page.evaluate(() => window.__game.__cream());
  const nets = await page.evaluate(() => window.__game.__nets());
  const barrel = await page.evaluate(() => window.__game.__barrel());
  const voyM = await page.evaluate(() => window.__game.__voy());
  const houses = await page.evaluate(() => window.__game.__houses());
  await browser.close();
  if (errs.length) console.log('page errors:', errs.slice(0, 3));
  if (w.bridges) throw new Error('the start world has bridges; hidden() in Unity does not know them yet');
  const data = { version: w.version, w: w.W, h: w.H, heights: w.heights, rock: w.rock, region: w.region, open: w.open,
    baseH: w.base, rb: w.rb, rc: w.rc, rd: w.rd, puffs: w.puffs, landC: w.landC, found: w.found, foundC: w.foundC, foundD: w.foundD,
    obj: w.obj, bld: w.bld, path: w.path, secret: w.secret,
    goldenHidden: w.hidden, goldenNear: w.near, goldenCost: w.costs, golden, goldenCol,
    camX: w.cam.tx, camZ: w.cam.tz, camYaw: w.cam.yaw, camPitch: w.cam.pitch, camDist: w.cam.dist };
  fs.mkdirSync(path.dirname(out), { recursive: true });
  fs.writeFileSync(out, JSON.stringify(data));
  // meshes.json: { meshes: [ { name, n, pos, nor, col, twig, idx, count, first } ] }; textures: twig (sprig cards) and leaf (leaf surface)
  fs.writeFileSync(path.join(path.dirname(out), 'meshes.json'), JSON.stringify({ version: w.version, meshes }));
  const texDir = path.join(path.dirname(out), 'Textures');
  fs.mkdirSync(texDir, { recursive: true });
  for (const k of ['twig', 'leaf', 'hop']) fs.writeFileSync(path.join(texDir, k + '.png'), Buffer.from(tex[k].split(',')[1], 'base64'));
  // buildings.bytes (little-endian): "TMB1", int count; per building: int name length, UTF-8 name, int i, j, ruin, visible,
  // float[16] world matrix (column-major, prototype coordinates), int vertex count n, float[3n] positions, float[3n] colours
  // harbour.bytes: the same layout for the harbour's meshes (i = j = -1)
  const writeTMB = (file, list) => {
    const parts = [Buffer.from('TMB1'), i32(list.length)];
    for (const b of list) {
      const name = Buffer.from(b.t, 'utf8');
      parts.push(i32(name.length), name, i32(b.i), i32(b.j), i32(b.ruin ? 1 : 0), i32(b.visible ? 1 : 0), f32(b.m), i32(b.pos.length / 3), f32(b.pos), f32(b.col));
    }
    fs.writeFileSync(path.join(path.dirname(out), file), Buffer.concat(parts));
    console.log(file, list.map(b => b.t + ':' + b.pos.length / 3 + (b.visible ? '' : '(hidden)')).join(' '));
  };
  writeTMB('buildings.bytes', blds);
  writeTMB('harbour.bytes', bay);
  writeTMB('restored.bytes', restored);   // the restored ruins at their ruins' places, then the mill's sails (i = j = -1)
  writeTMB('decormesh.bytes', decor.meshes);  // dec_<t> for each decoration, dec_rail for the fence's rails (step U42), bare_<t> (step U60)
  writeTMB('firemesh.bytes', fire);            // the fire pit's flames and the accordion (step U50)
  writeTMB('pastimemesh.bytes', pastimes);     // the axes and the telescope's tube (step U51)
  writeTMB('tablemesh.bytes', tables);         // the checkers pieces and the samovar's steam puff (step U52)
  writeTMB('rackmesh.bytes', racks);           // the drying fish, its string, a wind chime's tube (step U53)
  writeTMB('craftmesh.bytes', crafts);         // the pottery wheel's disc, clay and jug, the spinning wheel and its skein (step U54)
  writeTMB('smithmesh.bytes', smithy);         // the hammer, the horseshoe, the forge's glow, the grindstone and its axe (step U55)
  writeTMB('benchmesh.bytes', bench);          // the workbench's plane and a shaving (step U56)
  writeTMB('weavemesh.bytes', weave);          // the loom's beater, shuttle, rows and runners; the basket's stakes, rows, rod and baskets (step U57)
  writeTMB('sweepmesh.bytes', sweep);          // the well sweep's pole and its rope with the bucket (step U58)
  writeTMB('archerymesh.bytes', archery);      // the bow, its string and an arrow (step U59)
  writeTMB('studiomesh.bytes', studio);        // the easel's bands, brush and palette; the greenhouse's glass, can and water (step U61)
  writeTMB('stagemesh.bytes', stage);          // the balalaika and the gazebo's lantern (step U62)
  writeTMB('gorodkimesh.bytes', gorodki);      // gorodki's skittle and bat (step U63)
  writeTMB('puppetmesh.bytes', puppets);       // the puppet theatre's Petrushka and bear (step U64)
  writeTMB('ovenmesh.bytes', oven);            // the oven's peel, glow and loaf, a smoke puff (step U65)
  writeTMB('storymesh.bytes', story);          // the storyteller's book and its turning page, the bench's lamp (step U67)
  writeTMB('wheelmesh.bytes', wheel);          // the water wheel and a drop from its paddles (step U68)
  writeTMB('fishmesh.bytes', fish);            // a jumping fish, a splash ring (step U69), the jetty fisher's rod (step U70)
  writeTMB('playmesh.bytes', play);            // the carousel's top, the seesaw's beam (step U74)
  writeTMB('penmesh.bytes', pens);             // the goat's body, head and rope, the rabbits in their four colours (step U75)
  writeTMB('ridemesh.bytes', rides);           // the rocking horse, the swing boat (step U76)
  writeTMB('stridemesh.bytes', strides);       // the giant strides' cap and rope, a stilt (step U77)
  writeTMB('ringmesh.bytes', rings);           // the ring toss's ring in its five colours (step U78)
  writeTMB('umbmesh.bytes', umbs);             // the umbrella in its seven colours (step U80)
  writeTMB('barrelmesh.bytes', barrel);        // the watering can (step U81)
  writeTMB('creammesh.bytes', cream);          // the ice-cream cart's umbrella, a cone, the scoops in three colours (step U104)
  writeTMB('netmesh.bytes', nets);            // the children's butterfly net (step U106), jump rope, hoop and stick, top, plane, ball
  writeTMB('shipmesh.bytes', voyM);            // the shipyard's ship (step U87), the trade ship and its marker (U91)
  writeTMB('housemesh.bytes', houses);         // the forest, stone and stilt houses, levels 1–2, variants 0–2 (step U100)
  writeTMB('critters.bytes', critters);       // the farm's hens (step U45), the rooster and its wing (step U46), the turkey (U47)
  // decor.json: { kinds: [ { k, name, desc, wood, planks, stone, t, rare } ], groups: [ { name, keys } ], fresh: [ keys ] }
  fs.writeFileSync(path.join(path.dirname(out), 'decor.json'), JSON.stringify({ version: w.version, kinds: decor.kinds, groups: decor.groups, fresh: decor.fresh }));
  // evening.json: { wins: [ { k, v: [x, y, z, ...] } ], doors: [ { k, x, z } ], chims: [ { k, v: [x, y, z] } ] (CHIMNEY, step U71) },
  // offsets from the building's origin (bldWorld)
  fs.writeFileSync(path.join(path.dirname(out), 'evening.json'), JSON.stringify({ version: w.version, ...evening }));
  console.log('meshes', meshes.map(m => m.name + ':' + m.n + '/' + m.count).join(' '));
  console.log('world v' + w.version, w.W + 'x' + w.H, 'golden points', golden.length / 3, '->', out);
})().catch(e => { console.error(e); process.exit(1); });
