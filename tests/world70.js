// v70: the coaching inn (travellers from the trade ship walk from the pier, sit at the table, go in at night, the evening fiddle, +3 places)
// and the stable (a horse in the paddock, the cart takes materials to a construction site and comes back, building is a quarter faster);
// a new deed, two notebook rows, the panel lines, survives a reload
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const only = process.env.ONLY ? process.env.ONLY.split(',') : null;
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { if (only && !only.includes(nm)) continue; const pg = await run('world70-' + nm, w, h, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet', 'ship']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const look = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; if (yaw != null) G.cam.yaw = yaw; if (pitch != null) G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = n => page.screenshot({ path: SP + 'v70-' + nm + '-' + n + '.png' });
    const I = () => g(() => window.__game.inn70), C = () => g(() => window.__game.stable70);
    await hide(); await g(() => { const G = window.__game; G.setSeason(0.4); G.setEve(0); G.weather('clear', 999); }); await page.waitForTimeout(900);
    console.log(nm, 'lock inn:', JSON.stringify(await g(() => window.__game.lock('inn'))), '| lock stable:', JSON.stringify(await g(() => window.__game.lock('stable'))));
    const place = (kind, x0, z0) => g(([kind, x0, z0]) => { const G = window.__game; G.give(80, 80, 80, 0);
      for (let r = 2; r < 22; r++) for (let j = Math.round(z0) - r; j <= Math.round(z0) + r; j++) for (let i = Math.round(x0) - r; i <= Math.round(x0) + r; i++) { if (Math.max(Math.abs(i - x0), Math.abs(j - z0)) < r - 1) continue; if (G.buildAt(kind, i, j)) return [i, j]; } return null; }, [kind, x0, z0]);
    // the old valley of this save is built up, so the new buildings go to the Southern land across a new bridge
    await g(() => { [1, 2, 3].forEach(k => window.__game.revealLand(k, true)); }); const br = await g(() => window.__game.landBridge(1)); const m = br.match(/at (\d+),(\d+)->(\d+),(\d+)/);
    if (m) console.log(nm, 'bridge to the Southern land:', await g(a => window.__game.bridgeTo(...a) || 'ok', m.slice(1).map(Number))); await g(() => window.__game.sim(3));
    console.log(nm, 'lock stable after the land opens:', JSON.stringify(await g(() => window.__game.lock('stable'))));
    const pop0 = (await I()).pop;
    const pi = await place('inn', 17, 30); console.log(nm, 'inn placed at', pi, '| toast:', await toast());
    await g(() => { window.__game.finishB('inn'); window.__game.sim(1); });
    const ps = await place('stable', 23, 26); console.log(nm, 'stable placed at', ps);
    await g(() => { window.__game.finishB('stable'); window.__game.sim(1); }); await page.waitForTimeout(600);
    console.log(nm, 'inn:', JSON.stringify(await I()), '| places', pop0, '->', (await I()).pop, '| deed 25:', JSON.stringify(await g(() => window.__game.deeds[24])), '| toast:', await toast());
    console.log(nm, 'stable:', JSON.stringify(await C()));
    if (!pi || !ps) return;
    const ix = pi[0] + 1, iz = pi[1] + 1, sx = ps[0] + 1, sz = ps[1] + 1;
    // the first travellers come out of the inn's door and sit down at the table
    await g(() => { window.__game.festEnd(); window.__game.innSpawn(); window.__game.life70(3); window.__game.innSpawn(); window.__game.life70(12); });
    console.log(nm, 'guests at the table:', JSON.stringify(await I()), JSON.stringify(await g(() => window.__game.gst70)));
    await look(ix, iz + .6, 9, .3, .5); await hide(); await page.waitForTimeout(1500); await shot('inn');
    if (nm === 'l') { await look(ix, iz, 9, 2.7, .45); await page.waitForTimeout(1000); await shot('inn-back'); }
    // the trade ship docks: the guests leave for the pier, new travellers come off the ship and walk to the inn
    console.log(nm, 'ship:', await g(() => window.__game.shipNow()));
    await g(() => window.__game.life70(.5)); console.log(nm, 'ship docked:', JSON.stringify(await I()), JSON.stringify(await g(() => window.__game.gst70)));
    if (nm === 'l') { await g(() => window.__game.life70(14)); const q = await g(() => window.__game.gst70); const wk = q.find(x => x[2] === 'go' && !x[6]) || q[0];
      if (wk) { await look(wk[0], wk[1], 8, .4, .55); await page.waitForTimeout(1200); await shot('travellers'); console.log('travellers on the way:', JSON.stringify(q)); } }
    for (let q = 0; q < 16; q++) { await g(() => window.__game.life70(10)); const s = await I(); if (s.arrived >= 2 && s.leaving === 0) break; }
    console.log(nm, 'after the walk:', JSON.stringify(await I()), JSON.stringify(await g(() => window.__game.gst70)));
    // the evening: the fiddle; then the night: everybody goes in
    await look(ix, iz + .6, 8, .25, .45); await g(() => window.__game.setEve(.5)); await page.waitForTimeout(4000); await g(() => { window.__game.innTuneNow(); window.__game.life70(1); }); await page.waitForTimeout(800);
    console.log(nm, 'evening:', JSON.stringify(await I())); await shot('evening');
    await g(() => window.__game.setEve(.85)); await page.waitForTimeout(4000); await g(() => window.__game.life70(14)); console.log(nm, 'night:', JSON.stringify(await I()), 'eve', await g(() => window.__game.eve));
    if (nm === 'l') { await page.waitForTimeout(800); await shot('night'); }
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(4000); await g(() => window.__game.life70(30)); console.log(nm, 'morning:', JSON.stringify(await I()), 'eve', await g(() => window.__game.eve));
    // the stable: the horse in the paddock; a house goes up nearby and the cart takes it materials
    await look(sx, sz + .5, 9, .35, .5); await page.waitForTimeout(1200); await shot('stable');
    const ph = await place('house', sx + 6, sz + 3); console.log(nm, 'house site at', ph);
    await g(() => { window.__game.cartGo(); window.__game.life70(.2); }); console.log(nm, 'cart sets off:', JSON.stringify(await C()));
    if (nm === 'l') { await g(() => window.__game.life70(3)); const c = await C(); await look(c.xz[0], c.xz[1], 7, .5, .5); await page.waitForTimeout(900); await shot('cart'); }
    for (let q = 0; q < 12; q++) { await g(() => window.__game.life70(2)); if ((await C()).cart === 'site') break; } console.log(nm, 'at the site:', JSON.stringify(await C()));
    if (nm === 'l') { const c = await C(); await look(c.xz[0], c.xz[1], 8, 1.2, .5); await page.waitForTimeout(900); await shot('cart-site'); }
    for (let q = 0; q < 20; q++) { await g(() => window.__game.life70(2)); if ((await C()).cart === 'home') break; } console.log(nm, 'back home:', JSON.stringify(await C()));
    if (nm !== 'l') { await hide(); await look(sx, sz, 10, .3, .6); await page.waitForTimeout(600); const p = await g(([x, z]) => window.__game.project(x, z), [sx, sz - .8]); await page.mouse.click(p[0], p[1]); await page.waitForTimeout(500); await shot('stable-panel');
      console.log(nm, 'panel:', await g(() => document.getElementById('pInfo').textContent)); return; }
    // the notebook rows and a reload
    console.log('notebook:', await g(() => window.__game.obs.total), '| seen inn/stable:', await g(() => { const s = window.__game.obs.seen; return ['inn', 'stable'].map(k => k + ':' + s.includes(k)).join(' '); }));
    console.log('panels:', await g(() => window.__game.panelInfo('inn')), '|', await g(() => window.__game.panelInfo('stable')));
    await g(() => window.__game.save()); await page.reload(); await page.waitForTimeout(8000);
    console.log('after reload:', JSON.stringify(await I()), JSON.stringify(await C()), '| buildings:', await g(() => window.__game.buildings.filter(b => b.t === 'inn' || b.t === 'stable').map(b => b.t + ' ' + b.i + ',' + b.j + (b.done ? ' done' : '')).join(', ')));
  }); await pg.close(); }
};
