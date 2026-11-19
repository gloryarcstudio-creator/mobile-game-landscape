// v67: a late save from the old 50x24 map loads into the 70x44 map, the shipyard is built and its ship opens the new lands
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname,'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8'), S = JSON.parse(save);
  const only = process.env.ONLY ? process.env.ONLY.split(',') : null;
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { if (only && !only.includes(nm)) continue; const pg = await run('world67-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const look = (x, z, d, yaw) => g(([x, z, d, yaw]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; if (yaw !== undefined) G.cam.yaw = yaw; G.applyCam(); }, [x, z, d, yaw]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = n => page.screenshot({ path: SP + 'v67-' + nm + '-' + n + '.png' });
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); }); await page.waitForTimeout(1200);
    // the old part of the map is exactly the saved one
    const H = await g(() => window.__game.h); let bad = 0, newLand = 0; for (let c = 0; c < 1200; c++) { const i = c % 50, j = (c - i) / 50; if (H[j * 70 + i] !== S.h[c]) bad++; } for (let c = 0; c < H.length; c++) { const i = c % 70, j = (c - i) / 70; if ((i >= 50 || j >= 24) && H[c] >= 2) newLand++; }
    console.log(nm, 'old cells differing:', bad, 'new land cells:', newLand, 'foundX', await g(() => window.__game.foundX), 'tris', await g(() => window.__game.tris));
    if (nm === 'l') { await look(35, 22, 84, 0.3); await page.waitForTimeout(1500); await shot('map-closed'); }
    // the shipyard
    const sp = await g(() => window.__game.spot('shipyard')); console.log(nm, 'shipyard lock:', await g(() => window.__game.whyNot('shipyard')), 'spot', sp);
    await g(() => window.__game.give(60, 60, 30, 60));
    const ok = await g(sp => { const [i, j] = sp.split(',').map(Number); return window.__game.buildAt('shipyard', i, j); }, sp); console.log(nm, 'built:', ok);
    let bp = ''; for (let k = 0; k < 40; k++) { await g(() => window.__game.sim(5)); bp = await g(() => { const b = window.__game.buildings.find(b => b.t === 'shipyard'); return b ? (b.done ? 'done' : 'prog ' + b.prog.toFixed(2) + ' nb ' + b.nb) : 'none'; }); if (bp === 'done') break; }
    console.log(nm, 'shipyard built by residents:', bp, 'after up to', 200, 's'); await g(() => window.__game.sim(2)); await page.waitForTimeout(600);
    const [si, sj] = sp.split(',').map(Number);
    if (nm === 'l') { for (const [n, yaw] of [['yard-a', .5], ['yard-b', 2.6]]) { await look(si + 1, sj + 1, 11, yaw); await page.waitForTimeout(900); await shot(n); } }
    // voyages
    for (let k = 1; k <= 3; k++) { const r = await g(k => window.__game.voyStart(k), k); console.log(nm, 'voyage', k, r, await g(() => window.__game.voy), '|', await toast());
      for (let q = 0; q < 40; q++) { await g(() => window.__game.voySim(2)); const v = await g(() => window.__game.voy); if (q === 4 && nm === 'l' && k === 1) { const xz = v.split(' at ')[1].split(',').map(Number); await look(xz[0], xz[1], 12, .5); await page.waitForTimeout(700); await shot('ship-' + k); } if (v.startsWith('land')) break; }
      console.log(nm, ' arrived:', await g(() => window.__game.voy), 'foundX', await g(() => window.__game.foundX), '|', await toast());
      for (let q = 0; q < 40; q++) { await g(() => window.__game.voySim(2)); if ((await g(() => window.__game.voy)).startsWith('none')) break; } }
    if (nm === 'l') { await page.waitForTimeout(12000); await look(35, 22, 84, 0.3); await page.waitForTimeout(1500); await shot('map-open'); await look(20, 33, 30, .5); await page.waitForTimeout(900); await shot('south'); await look(60, 12, 26, .5); await page.waitForTimeout(900); await shot('mount'); await look(59, 33, 24, .5); await page.waitForTimeout(900); await shot('forest'); }
    console.log(nm, 'deeds:', JSON.stringify(await g(() => window.__game.deeds ? window.__game.deeds : null)));
  }); await pg.close(); }
};
