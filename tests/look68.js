// v68 close-ups (DPR=2): the three restored places from low angles, the herd of horses, the moose family and the eagles over the peak
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const pg = await run('look68', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.body.classList.add('photo'); });
    const look = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; if (yaw != null) G.cam.yaw = yaw; if (pitch != null) G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    const shot = n => page.screenshot({ path: SP + 'look68-' + n + '.png' });
    await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); [1, 2, 3].forEach(k => G.revealLand(k, true)); });
    for (let k = 1; k <= 3; k++) { const br = await g(k => window.__game.landBridge(k), k); const m = br.match(/at (\d+),(\d+)->(\d+),(\d+)/); if (m) await g(a => window.__game.bridgeTo(...a), m.slice(1).map(Number)); await g(() => window.__game.sim(3)); }
    for (const t of ['manor', 'fort', 'lodge']) { await g(() => window.__game.give(150, 150, 150, 150)); console.log('restore', t, await g(t => window.__game.restore(t), t)); }
    for (let q = 0; q < 70; q++) { await g(() => window.__game.sim(5)); if ((await g(() => window.__game.lands68)).ruins.every(r => !r.ruin && r.done)) break; }
    const R = (await g(() => window.__game.lands68)).ruins; console.log('restored:', R.map(r => r.t + (r.ruin ? ' ruin' : ' ok')).join(', '));
    await hide(); await page.waitForTimeout(1500);
    for (const r of R) for (const [n, yaw, pitch] of [['a', .6, .5], ['b', 2.6, .6]]) { await look(r.i + 1, r.j + 1, 9, yaw, pitch); await page.waitForTimeout(1100); await shot(r.t + '-' + n); }
    await look(22, 31, 14, .5, .6); await page.waitForTimeout(5000); let hx = (await g(() => window.__game.lands68)).hrsXZ[0]; if (hx) { await look(hx[0], hx[1], 9, .5, .55); await page.waitForTimeout(1500); } await shot('horses');
    await look(61, 10, 16, .5, .45); await page.waitForTimeout(5000); await shot('eagles');
    await look(59.5, 33.5, 14, .5, .7); await page.waitForTimeout(7000); const e = await g(() => window.__game.lands68); console.log('moose', e.moose, e.elkK, JSON.stringify(e.elkXZ)); if (e.elkXZ[0]) { await look(e.elkXZ[1][0], e.elkXZ[1][1], 9, .5, .55); await page.waitForTimeout(2500); } await shot('moose');
    await g(() => window.__game.setEve(1)); const f = R[1]; await look(f.i + 1, f.j + 1, 10, .6, .45); await page.waitForTimeout(2500); await shot('fort-night');
  }); await pg.close();
};
