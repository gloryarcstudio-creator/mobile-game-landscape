// v62 close-ups: the archer drawing the bow and arrows in the target, the gazebo by day and by night, a child on the rocking horse,
// Maslenitsa (round dance, pancakes, the burning effigy), a monkey in a tree, reindeer in the snow
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const pg = await run('look62', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'worldSheet']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; const t = document.getElementById('toast'); if (t) t.style.display = 'none'; });
    const look = (p, d, yaw) => g(([p, d, yaw]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; if (yaw !== null && yaw !== undefined) G.cam.yaw = yaw; G.applyCam(); }, [p, d, yaw]);
    const clip = (c) => ({ x: Math.max(0, Math.min(844 - 240, c[0] - 120)), y: Math.max(0, Math.min(390 - 190, c[1] - 110)), width: 240, height: 190 });
    const snap = async (n, p, dy) => { const c = await g(([p, dy]) => window.__game.scr(p[0] + .5, window.__game.cellY(Math.floor(p[0] + .5), Math.floor(p[1] + .5)) + (dy || 0), p[1] + .5), [p, dy]); await page.screenshot({ path: SP + 'l62-' + n + '.png', clip: clip(c) }); };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['archery', 'gazebo', 'rockhorse']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 3, 15 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    const at = k => spots.find(q => q[2] === k), rot = k => g(p => window.__game.decRotAt(p[0], p[1]), at(k));
    await g(() => { const G = window.__game; G.restNow(80, 1); G.restNow(81, 3); });
    for (let q = 0; q < 16; q++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(300); const a = await g(() => [window.__game.archery.archers, window.__game.gazebo.sitting]); if (a[0] && a[1] >= 2) break; }
    { const r = await rot('archery'); await look(at('archery'), 6, r + Math.PI / 2); for (let k = 0; k < 60; k++) { await page.waitForTimeout(100); if (await g(() => window.__game.archery.drawn)) break; } await snap('arc-draw', at('archery'), .35);
      for (let k = 0; k < 60; k++) { await page.waitForTimeout(150); const a = await g(() => window.__game.archery.stuck[0] || 0); if (a >= 3) break; } await look(at('archery'), 5, r + .5); await page.waitForTimeout(300); await snap('arc-target', at('archery'), .35); }
    { const r = await rot('gazebo'); await look(at('gazebo'), 7, r); await page.waitForTimeout(900); await snap('gaz-day', at('gazebo'), .4); }
    { let n = 0; for (let k = 0; k < 6 && n < 1; k++) { n += await g(() => window.__game.rhKids()); await g(() => window.__game.kidSim(4)); } const r = await rot('rockhorse'); await look(at('rockhorse'), 5, r + Math.PI / 2); for (let k = 0; k < 24; k++) { await g(() => window.__game.kidSim(.5)); await page.waitForTimeout(300); const q = await g(() => window.__game.rockhorse); if (q.riders >= 1 && q.amp[0] > .15) break; }
      console.log('horse', JSON.stringify(await g(() => window.__game.rockhorse))); await page.waitForTimeout(500); await snap('horse-a', at('rockhorse'), .3); await page.waitForTimeout(420); await snap('horse-b', at('rockhorse'), .3); }
    await g(() => window.__game.setEve(.75)); await page.waitForTimeout(1500); { const r = await rot('gazebo'); await look(at('gazebo'), 7, r); await page.waitForTimeout(600); await snap('gaz-night', at('gazebo'), .4); } await g(() => window.__game.setEve(0)); await page.waitForTimeout(600);
    // Maslenitsa
    await g(() => window.__game.setSeason(3.85)); await page.waitForTimeout(2500); await g(() => window.__game.mslFolkNow(6)); await g(() => window.__game.sim(6));
    { let n = 0; for (let k = 0; k < 5 && n < 3; k++) { n += await g(() => window.__game.mslKids()); await g(() => window.__game.kidSim(4)); } for (let k = 0; k < 8; k++) { await g(() => window.__game.kidSim(2)); const q = await g(() => window.__game.maslen); if (q.kids >= 2) break; } }
    const mp = await g(() => window.__game.life62XY('msl'));
    if (mp) { await look(mp, 7, .5); await page.waitForTimeout(2000); await snap('msl-feast', mp, .5); await look(mp, 5, 2.2); await page.waitForTimeout(800); await snap('msl-feast2', mp, .5);
      await g(() => window.__game.setSeason(3.95)); await page.waitForTimeout(6000); await look(mp, 6, .5); await page.waitForTimeout(400); await snap('msl-burn', mp, .5); console.log('burn', JSON.stringify(await g(() => window.__game.maslen)));
      for (let k = 0; k < 60; k++) { await page.waitForTimeout(1000); const q = await g(() => window.__game.maslen); if (q.b >= .62) break; } await snap('msl-burn2', mp, .4); console.log('burn2', JSON.stringify(await g(() => window.__game.maslen)));
      await g(() => window.__game.setEve(.7)); await page.waitForTimeout(1500); await snap('msl-burn3', mp, .4); await g(() => window.__game.setEve(0)); }
    await g(() => window.__game.setSeason(1.4)); await page.waitForTimeout(1000);
    for (const [k, kind, d] of [['jungle', 'monkey', 5], ['snow', 'reindeer', 6]]) {
      await g(k => window.__game.setBiome(k), k); await look(at('gazebo'), 12, .5); await page.waitForTimeout(8000);
      for (let q = 0; q < 2; q++) { const p = await g(k => window.__game.life62XY(k), kind); if (!p) break; await look(p, d); await page.waitForTimeout(1500); const p2 = await g(k => window.__game.life62XY(k), kind) || p;
        const dy = kind === 'monkey' ? p2[2] - await g(p => window.__game.cellY(Math.floor(p[0] + .5), Math.floor(p[1] + .5)), p2) : .3; await snap('life-' + kind + q, p2, dy); await page.waitForTimeout(3000); } }
    console.log('look62', JSON.stringify(await g(() => ({ a: window.__game.archery, z: window.__game.gazebo, h: window.__game.rockhorse, m: window.__game.maslen, x: window.__game.life62 }))));
  }); await pg.close();
};
