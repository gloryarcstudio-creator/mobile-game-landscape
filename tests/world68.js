// v68: the forgotten places of the new lands (old manor, mountain fortress, forest lodge) are placed in an old save, stay hidden
// under the clouds, refuse restoration without a bridge, are restored by builders and give their effects; horses, eagles, moose
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const only = process.env.ONLY ? process.env.ONLY.split(',') : null;
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { if (only && !only.includes(nm)) continue; const pg = await run('world68-' + nm, w, h, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const look = (x, z, d, yaw) => g(([x, z, d, yaw]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; if (yaw !== undefined) G.cam.yaw = yaw; G.applyCam(); }, [x, z, d, yaw]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = n => page.screenshot({ path: SP + 'v68-' + nm + '-' + n + '.png' });
    const L = () => g(() => window.__game.lands68);
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); }); await page.waitForTimeout(800);
    let s0 = await L(); console.log(nm, 'placed:', JSON.stringify(s0.ruins), 'popCap', s0.popCap, 'deeds', s0.deeds, 'clouds', s0.clouds);
    await g(() => { [1, 2, 3].forEach(k => window.__game.revealLand(k, true)); }); await page.waitForTimeout(600);
    const R = (await L()).ruins; console.log(nm, 'visible after the clouds lift:', R.map(r => r && r.t + ':' + r.vis).join(' '));
    for (const r of R) { if (!r) continue; await look(r.i + 1, r.j + 1, 11, .55); await hide(); await page.waitForTimeout(1300); await shot(r.t + '-ruin'); }
    if (nm !== 'l') { const r = R[0]; await look(r.i + 1, r.j + 1, 11, .55); await page.waitForTimeout(700); const p = await g(([x, z]) => window.__game.project(x, z), [r.i + 1, r.j + 1]); await page.mouse.click(p[0], p[1]); await page.waitForTimeout(500); await shot('manor-panel');
      console.log(nm, 'panel:', await g(() => document.getElementById('pInfo').textContent), '| button:', await g(() => { const b = document.getElementById('pAct'); return b && !b.hidden ? b.textContent : '-'; })); return; }
    // without a bridge the builders cannot get there
    await g(() => window.__game.give(150, 150, 150, 150));
    console.log('restore without a bridge:', await g(() => window.__game.restore('manor')), '|', await toast());
    // bridges, then restoration by the builders
    for (let k = 1; k <= 3; k++) { const br = await g(k => window.__game.landBridge(k), k); const m = br.match(/at (\d+),(\d+)->(\d+),(\d+)/); console.log('land', k, 'bridge:', br.slice(0, 80));
      if (m) { const a = m.slice(1).map(Number); console.log('  bridgeTo:', await g(a => window.__game.bridgeTo(...a) || 'ok', a)); await g(() => window.__game.sim(3)); } }
    for (const t of ['manor', 'fort', 'lodge']) { await g(() => window.__game.give(150, 150, 150, 150)); console.log('restore', t, ':', await g(t => window.__game.restore(t), t), '|', await toast()); }
    let st = ''; for (let q = 0; q < 70; q++) { await g(() => window.__game.sim(5)); st = (await L()).ruins.map(r => r.t + (r.ruin ? ' ruin' : r.done ? ' done' : ' ' + r.prog)).join(', '); if (!st.includes('ruin') && (await L()).ruins.every(r => r.done)) break; }
    s0 = await L(); console.log('after restoration:', st, '| popCap', s0.popCap, '| deed 23:', await g(() => window.__game.deeds[22]), '| toast:', await toast());
    await g(() => window.__game.sim(2)); await page.waitForTimeout(800);
    for (const r of s0.ruins) { for (const [n, yaw] of [['a', .55], ['b', 3.4]]) { await look(r.i + 1, r.j + 1, 10.5, yaw); await hide(); await page.waitForTimeout(1100); await shot(r.t + '-' + n); } }
    const f = s0.ruins[1]; await g(() => window.__game.setEve(1)); await look(f.i + 1, f.j + 1, 13, .55); await page.waitForTimeout(2500); console.log('fort fire at evening:', (await L()).fire); await shot('fort-evening'); await g(() => window.__game.setEve(0));
    // wild life
    await look(16, 35, 16, .5); await page.waitForTimeout(4000); s0 = await L(); console.log('horses', s0.horses, s0.hrsK); await shot('horses');
    await g(() => window.__game.herdRun()); await page.waitForTimeout(1800); s0 = await L(); console.log('herd runs', s0.hrsRuns, 'xz', JSON.stringify(s0.hrsXZ)); await shot('horses-run');
    await page.waitForTimeout(6000); s0 = await L(); console.log('after the gallop xz', JSON.stringify(s0.hrsXZ));
    await look(61, 10, 22, .5); await page.waitForTimeout(4000); s0 = await L(); console.log('eagles', s0.eagles, s0.eglK); await shot('eagles');
    await g(() => window.__game.setSeason(2.4)); await look(59.5, 33.5, 14, .5); await page.waitForTimeout(9000); await g(() => window.__game.mooseCall()); await page.waitForTimeout(1200); s0 = await L(); console.log('moose', s0.moose, s0.elkK, 'calls', s0.elkCalls); await shot('moose');
    // the restored places survive a reload
    await g(() => window.__game.save()); await page.reload(); await page.waitForTimeout(8000);
    s0 = await L(); console.log('after reload:', s0.ruins.map(r => r.t + (r.ruin ? ' ruin' : ' ok') + ' vis ' + r.vis).join(', '), 'popCap', s0.popCap);
    console.log('notebook:', JSON.stringify(await g(() => { const o = window.__game.obs; return o.total; })));
    // an old world whose only flat ground on the Mountain island is covered by a player's path still gets its fortress
    console.log('fallback place:', await g(() => { const G = window.__game, b = G.buildings, k = b.findIndex(x => x.t === 'fort'), f = b[k]; b.splice(k, 1); let n = 0;
      for (let y = f.j - 1; y <= f.j + 2; y++) for (let x = f.i - 1; x <= f.i + 2; x++) { G.pathM[y * G.W + x] = 1; n++; }
      const a = G.addNewPlaces(), f2 = G.buildings.find(x => x.t === 'fort'); let left = 0; if (f2) for (let y = f2.j - 1; y <= f2.j + 2; y++) for (let x = f2.i - 1; x <= f2.i + 2; x++) left += G.pathM[y * G.W + x];
      return 'paths ' + n + ', added ' + a + ', fort ' + (f2 ? f2.i + ',' + f2.j + ' ruin ' + f2.ruin + ', paths left under it ' + left : 'none') + ', deed ' + G.deeds[22]; }));
  }); await pg.close(); }
};
