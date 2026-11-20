// v71: the Big Island. A save of versions 67-70 (70x44, three lands open) loads into the 70x62 map and gets the terem ruin on the hidden
// island; the shipyard's fourth voyage opens it; a bridge from the Southern land; the terem is restored (+3 comfort); three houses on the
// island finish the new deed; wisent graze on the meadow, the cranes dance at the lake; a reload keeps everything
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  const only = process.env.ONLY ? process.env.ONLY.split(',') : null;
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { if (only && !only.includes(nm)) continue; const pg = await run('world71-' + nm, w, h, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(8000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet', 'ship']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const look = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; if (yaw != null) G.cam.yaw = yaw; if (pitch != null) G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = n => page.screenshot({ path: SP + 'v71-' + nm + '-' + n + '.png' });
    const L = () => g(() => window.__game.life71);
    await hide(); await g(() => { const G = window.__game; G.setSeason(0.4); G.setEve(0); G.weather('clear', 999); }); await page.waitForTimeout(900);
    console.log(nm, 'map', await g(() => window.__game.W + 'x' + window.__game.H), 'foundX', await g(() => window.__game.foundX), 'life71', JSON.stringify(await L()));
    const tr = (await L()).terem; if (tr) console.log(nm, 'terem ruin hidden under clouds:', await g(c => window.__game.hiddenAt(c), tr.j * 70 + tr.i));
    // the shipyard and the fourth voyage
    await g(() => window.__game.give(120, 120, 120, 120));
    const sp = await g(() => window.__game.spot('shipyard')); const ok = await g(sp => { const [i, j] = sp.split(',').map(Number); return window.__game.buildAt('shipyard', i, j); }, sp);
    await g(() => { window.__game.finishB('shipyard'); window.__game.sim(1); }); console.log(nm, 'shipyard at', sp, ok);
    const r = await g(() => window.__game.voyStart(4)); console.log(nm, 'voyage 4:', r, await g(() => window.__game.voy), '|', await toast());
    for (let q = 0; q < 60; q++) { await g(() => window.__game.voySim(2)); const v = await g(() => window.__game.voy); if (q === 6 && nm === 'l') { const xz = v.split(' at ')[1].split(',').map(Number); await look(xz[0], xz[1], 14, .5); await page.waitForTimeout(800); await shot('ship'); } if (v.startsWith('land')) break; }
    console.log(nm, 'arrived:', await g(() => window.__game.voy), 'foundX', await g(() => window.__game.foundX), '|', await toast());
    for (let q = 0; q < 60; q++) { await g(() => window.__game.voySim(2)); if ((await g(() => window.__game.voy)).startsWith('none')) break; }
    await page.waitForTimeout(2500); console.log(nm, 'toast after:', await toast(), '| deeds 26-27', JSON.stringify((await g(() => window.__game.deeds)).slice(25)));
    await hide(); await look(35, 52.5, 46, 0, 1.0); await page.waitForTimeout(1500); await shot('isle');
    // a bridge from the Southern land
    const br = await g(() => window.__game.landBridge(4)); console.log(nm, 'bridges to the island:', br.slice(0, 160)); const m = br.match(/at (\d+),(\d+)->(\d+),(\d+)/);
    if (m) console.log(nm, 'bridge:', await g(a => window.__game.bridgeTo(...a) || 'ok', m.slice(1).map(Number))); await g(() => window.__game.sim(2));
    // restore the terem
    const c0 = await g(() => window.__game.comfortInfo);
    console.log(nm, 'restore terem:', await g(() => window.__game.restore('terem')), '|', await toast()); await g(() => { window.__game.finishB('terem'); window.__game.sim(1); });
    await page.waitForTimeout(500); console.log(nm, 'terem now', JSON.stringify((await L()).terem), 'comfort', c0, '->', await g(() => window.__game.comfortInfo), '|', await toast());
    const t2 = (await L()).terem; if (t2) { await hide(); await look(t2.i + 1, t2.j + 1.4, 10, .35, .55); await page.waitForTimeout(1500); await shot('terem'); }
    // three houses on the island
    const place = (kind, x0, z0) => g(([kind, x0, z0]) => { const G = window.__game; G.give(40, 40, 40, 0);
      for (let r = 2; r < 18; r++) for (let j = Math.round(z0) - r; j <= Math.round(z0) + r; j++) for (let i = Math.round(x0) - r; i <= Math.round(x0) + r; i++) { if (Math.max(Math.abs(i - x0), Math.abs(j - z0)) < r - 1) continue; if (G.regionXA[j * 70 + i] !== 4) continue; if (G.buildAt(kind, i, j)) return [i, j]; } return null; }, [kind, x0, z0]);
    for (const x of [26, 30, 41]) { const p = await place('house', x, 53); await g(() => { window.__game.finishB('house'); window.__game.sim(.5); }); console.log(nm, 'house at', p); }
    await page.waitForTimeout(800); console.log(nm, 'deeds 26-27', JSON.stringify((await g(() => window.__game.deeds)).slice(25)), '|', await toast());
    // wisent on the meadow
    await hide(); await look(30, 54, 22, .3, .7); await g(() => { window.__game.festEnd && window.__game.festEnd(); }); await page.waitForTimeout(4000);
    let li = await L(); console.log(nm, 'wisent:', JSON.stringify(li));
    if (li.xz.length) { const [x, z] = li.xz[0]; await look(x, z, 10, .5, .5); await page.waitForTimeout(2500); await shot('bison'); }
    await g(() => window.__game.life71sim(60)); li = await L(); console.log(nm, 'after 60 s:', li.moves, 'moves', JSON.stringify(li.xz));
    // the cranes dance at the lake in spring
    await look(50.5, 52.6, 12, .4, .55); await page.waitForTimeout(3000); li = await L(); console.log(nm, 'cranes:', li.crnK, li.cranes, li.dance);
    await g(() => window.__game.craneDance()); await page.waitForTimeout(400); li = await L(); console.log(nm, 'dance', li.dance, 'dances', li.dances);
    if (li.cranes) { const d = await g(() => window.__game.life71); await page.waitForTimeout(1200); await shot('cranes'); console.log(nm, 'wings out:', (await L()).wings); }
    await page.waitForTimeout(4000); console.log(nm, 'notebook', await g(() => window.__game.obsN || ''), '| chron', await g(() => window.__game.chronKeys ? '' : ''));
    // summer: the cranes stay; autumn: gone
    await g(() => window.__game.setSeason(2.4)); await page.waitForTimeout(3500); li = await L(); console.log(nm, 'autumn cranes:', li.crnK, li.cranes);
    // save and reload
    await g(() => window.__game.save()); await page.reload(); await page.waitForTimeout(8000);
    console.log(nm, 'after reload: map', await g(() => window.__game.W + 'x' + window.__game.H), 'foundX', await g(() => window.__game.foundX), 'terem', JSON.stringify((await L()).terem), 'comfort', await g(() => window.__game.comfortInfo), 'deeds', JSON.stringify((await g(() => window.__game.deeds)).slice(22)));
  }); await pg.close(); }
};
