// The five rarities of the trade ship (statue, sundial, birdhouse, vane, vase) as the page places them -> Resources/TerraMir/raremesh.bytes, meshes dec_17 .. dec_21
// (step U697: export-world.js leaves them out of decormesh.bytes, and nothing drew them). The vane's arrow is drawn by Core/WindDecor.
// Usage, from the repository root (needs the tests/ packages): node unity/tools/export-rares.js PAGE.html [three.min.js]
const path = require('path'), fs = require('fs'), root = path.join(__dirname, '..', '..');
const req = m => { try { return require(m); } catch (e) { return require(path.join(root, 'tests', 'node_modules', m)); } };
const { chromium } = req('playwright'), hook = 'window.__game={';
const out = path.join(root, 'unity', 'TerraMir', 'Assets', 'TerraMir', 'Resources', 'TerraMir', 'raremesh.bytes');
const i32 = v => { const b = Buffer.alloc(4); b.writeInt32LE(v); return b; }, f32 = a => { const b = Buffer.alloc(a.length * 4); a.forEach((v, k) => b.writeFloatLE(v, k * 4)); return b; };
(async () => {
  let body = fs.readFileSync(process.argv[2], 'utf8'); if (body.split(hook).length !== 2) throw new Error('debug hook not found once');
  body = body.replace(hook, hook + ' __rare(){ return RARE_MESH.map((m,q)=>{ const g=m.geometry; if(g.index||!g.attributes.color) throw new Error("no flat coloured mesh "+q); return {t:"dec_"+(17+q),pos:Array.from(g.attributes.position.array),col:Array.from(g.attributes.color.array)}; }); },');
  const three = process.argv[3] || path.join(root, 'tests', 'node_modules', 'three', 'build', 'three.min.js');
  const browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), page = await browser.newPage();
  await page.route('**/*', r => { const u = r.request().url(); return u === 'http://local/' ? r.fulfill({ contentType: 'text/html', body }) : /three/.test(u) ? r.fulfill({ contentType: 'text/javascript', body: fs.readFileSync(three, 'utf8') }) : r.abort(); });
  await page.goto('http://local/'); await page.waitForFunction(() => window.__game && window.__game.__rare, null, { timeout: 90000 });
  const list = await page.evaluate(() => window.__game.__rare()); await browser.close();
  const parts = [Buffer.from('TMB1'), i32(list.length)];
  for (const b of list) { const name = Buffer.from(b.t, 'utf8'); parts.push(i32(name.length), name, i32(-1), i32(-1), i32(0), i32(1), f32([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]), i32(b.pos.length / 3), f32(b.pos), f32(b.col)); }
  fs.writeFileSync(out, Buffer.concat(parts)); console.log(list.map(b => b.t + ':' + b.pos.length / 9).join(' '));
})();
