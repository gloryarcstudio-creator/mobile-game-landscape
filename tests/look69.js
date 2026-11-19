// v69 close-ups (DPR=2): the school yard at the break, the empty yard during a lesson, the windmill sails facing the camera,
// its side with the tail pole, and both buildings in a winter evening
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const pg = await run('look69', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.body.classList.add('photo'); });
    const look = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; if (yaw != null) G.cam.yaw = yaw; if (pitch != null) G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    const shot = n => page.screenshot({ path: SP + 'look69-' + n + '.png' });
    await g(() => { const G = window.__game; G.setSeason(0.4); G.setEve(0); G.weather('clear', 999); [1, 2, 3].forEach(k => G.revealLand(k, true)); });
    const br = await g(() => window.__game.landBridge(1)); const m = br.match(/at (\d+),(\d+)->(\d+),(\d+)/); if (m) await g(a => window.__game.bridgeTo(...a), m.slice(1).map(Number)); await g(() => window.__game.sim(3));
    const place = (kind, x0, z0) => g(([kind, x0, z0]) => { const G = window.__game; G.give(80, 80, 80, 0);
      for (let r = 2; r < 22; r++) for (let j = Math.round(z0) - r; j <= Math.round(z0) + r; j++) for (let i = Math.round(x0) - r; i <= Math.round(x0) + r; i++) { if (Math.max(Math.abs(i - x0), Math.abs(j - z0)) < r - 1) continue; if (G.buildAt(kind, i, j)) return [i, j]; } return null; }, [kind, x0, z0]);
    const ps = await place('school', 17, 30); await g(() => { window.__game.finishB('school'); window.__game.sim(1); });
    const pw = await place('windmill', 22, 26); await g(() => { window.__game.finishB('windmill'); window.__game.sim(1); });
    console.log('school at', ps, '| windmill at', pw); if (!ps || !pw) return;
    await g(() => window.__game.festEnd()); for (let q = 0; q < 30; q++) { const f = await g(() => { const G = window.__game; G.kidSim(1); return G.kids.filter(k => k[2] === 'fest' || k[4] === 'fest').length; }); if (!f) break; }
    await hide(); await page.waitForTimeout(800);
    const sx = ps[0] + 1, sz = ps[1] + 1, mx = pw[0] + 1, mz = pw[1] + 1;
    // the school: children come for a lesson, then run in the yard at the break
    await g(() => { const G = window.__game; G.schoolForce(1); G.schoolPhase(5); G.schoolNow(); });
    for (let q = 0; q < 14; q++) { await g(() => { window.__game.schoolPhase(5); window.__game.kidSim(2); }); if ((await g(() => window.__game.school69)).going === 0) break; }
    await g(() => window.__game.schoolPhase(8)); await page.waitForTimeout(2500);
    await look(sx, sz + .8, 9, .15, .42); await page.waitForTimeout(1200); await shot('lesson'); console.log('lesson:', JSON.stringify(await g(() => window.__game.school69)));
    await g(() => window.__game.schoolPhase(33.6)); await page.waitForTimeout(4000); await shot('break'); console.log('break:', JSON.stringify(await g(() => window.__game.school69)));
    await look(sx + .5, sz + 1.2, 9, 1.1, .5); await page.waitForTimeout(1200); await shot('break-side');
    await g(() => window.__game.schoolPhase(49.7)); await look(sx, sz + .4, 9, .1, .32); await page.waitForTimeout(3200); await shot('porch'); console.log('porch:', JSON.stringify(await g(() => window.__game.school69)));
    await look(sx, sz, 9, 3.3, .45); await page.waitForTimeout(1200); await shot('school-back');
    // the windmill: the wind blows toward the camera's side, so the sails face us; then a side view; then a strong wind
    for (const [n, yaw, off, s] of [["front", .5, 0, .35], ["side", 2.07, -1.57, .35], ["gale", -.6, 0, .95]]) {
      await g(([a, s]) => { window.__game.windSet(a, s); window.__game.windmillSnap(); }, [yaw + off - Math.PI, s]);
      await look(mx, mz, 15, yaw, .2); await page.waitForTimeout(2500); await shot('mill-' + n); console.log('mill', n, JSON.stringify(await g(() => window.__game.windmill69)));
    }
    await g(() => window.__game.setSeason(2.4)); await page.waitForTimeout(1500); await look(sx + 1, sz + .5, 9, .6, .4); await page.waitForTimeout(1500); await shot('autumn');
    // winter evening: snow on the roofs, lit windows, the school day is over
    await g(() => { const G = window.__game; G.schoolForce(0); G.setSeason(3.4); G.setEve(.8); G.windSet(2.6, .3); G.windmillSnap(); }); await page.waitForTimeout(1500);
    await look((sx + mx) / 2, (sz + mz) / 2, 12, .4, .5); await page.waitForTimeout(2500); await shot('winter-eve');
  }); await pg.close();
};
