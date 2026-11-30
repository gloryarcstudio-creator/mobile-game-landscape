// Exports the starting world of the HTML5 prototype for the Unity project:
//   heights, rock and land numbers per cell, which lands are open, the start camera,
//   the island/east/far-shore masks behind hidden(), the cloud puffs (buildClouds) and land centres, and reference values the Unity tests compare against:
//   ground heights (the prototype's own sampleY), ground colours (tCol), hidden(c), nearCoast73(c) and the earthCost73 table.
//   Also the paths (pathM) and the buried caches (secret), as cell, value pairs.
// Usage, from the repository root (needs the tests/ packages: cd tests && npm i):
//   node unity/tools/export-world.js [prototype/landscape.html] [unity/TerraMir/Assets/TerraMir/Resources/TerraMir/world.json]
const path = require('path');
const fs = require('fs');
const root = path.join(__dirname, '..', '..');
const req = m => { try { return require(m); } catch (e) { return require(path.join(root, 'tests', 'node_modules', m)); } };
const { chromium } = req('playwright');
const src = process.argv[2] || path.join(root, 'prototype', 'landscape.html');
const out = process.argv[3] || path.join(root, 'unity', 'TerraMir', 'Assets', 'TerraMir', 'Resources', 'TerraMir', 'world.json');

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
    'path:Array.from(pathM).flatMap((v,c)=>v?[c,v]:[]),secret:Array.from(secret).flatMap((v,c)=>v?[c,v]:[]),nx:NX,biome}; }, __sy(x,z){ return sampleY(x,z); },' +
    ' __col(vs){ return vs.flatMap(v=>[v,+tCol[v*3].toFixed(6),+tCol[v*3+1].toFixed(6),+tCol[v*3+2].toFixed(6)]); },');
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
  await browser.close();
  if (errs.length) console.log('page errors:', errs.slice(0, 3));
  if (w.bridges) throw new Error('the start world has bridges; hidden() in Unity does not know them yet');
  const data = { version: w.version, w: w.W, h: w.H, heights: w.heights, rock: w.rock, region: w.region, open: w.open,
    baseH: w.base, rb: w.rb, rc: w.rc, rd: w.rd, puffs: w.puffs, landC: w.landC, found: w.found, foundC: w.foundC, foundD: w.foundD,
    path: w.path, secret: w.secret,
    goldenHidden: w.hidden, goldenNear: w.near, goldenCost: w.costs, golden, goldenCol,
    camX: w.cam.tx, camZ: w.cam.tz, camYaw: w.cam.yaw, camPitch: w.cam.pitch, camDist: w.cam.dist };
  fs.mkdirSync(path.dirname(out), { recursive: true });
  fs.writeFileSync(out, JSON.stringify(data));
  console.log('world v' + w.version, w.W + 'x' + w.H, 'golden points', golden.length / 3, '->', out);
})().catch(e => { console.error(e); process.exit(1); });
