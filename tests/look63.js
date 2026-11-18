// v63 close-ups: the stage with the balalaika player and dancers, the basket maker weaving and finished baskets, two children on the
// swing boat, Ivan Kupala wreaths with candles on the pond at evening, flamingos in the shallows, marmots by their burrows
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const pg = await run('look63', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'worldSheet']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; const t = document.getElementById('toast'); if (t) t.style.display = 'none'; });
    const look = (p, d, yaw) => g(([p, d, yaw]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; if (yaw !== null && yaw !== undefined) G.cam.yaw = yaw; G.applyCam(); }, [p, d, yaw]);
    const clip = (c) => ({ x: Math.max(0, Math.min(844 - 240, c[0] - 120)), y: Math.max(0, Math.min(390 - 190, c[1] - 110)), width: 240, height: 190 });
    const snap = async (n, p, dy) => { const c = await g(([p, dy]) => window.__game.scr(p[0] + .5, window.__game.cellY(Math.floor(p[0] + .5), Math.floor(p[1] + .5)) + (dy || 0), p[1] + .5), [p, dy]); await page.screenshot({ path: SP + 'l63-' + n + '.png', clip: clip(c) }); };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['swingboat', 'basket', 'stage']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 3, 15 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    const at = k => spots.find(q => q[2] === k), rot = k => g(p => window.__game.decRotAt(p[0], p[1]), at(k));
    await g(() => { const G = window.__game; G.restNow(84, 1); G.restNow(85, 3); });
    for (let q = 0; q < 16; q++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(300); const a = await g(() => [window.__game.basket.weavers, window.__game.stage.dancers]); if (a[0] && a[1] >= 2) break; }
    { const r = await rot('stage'); await look(at('stage'), 6, r); await page.waitForTimeout(900); await snap('stage-r', at('stage'), .35); await page.waitForTimeout(700); await snap('stage-r2', at('stage'), .35);
      await look(at('stage'), 6, r + Math.PI); await page.waitForTimeout(900); await snap('stage-rp', at('stage'), .35); await look(at('stage'), 5, r + Math.PI / 2); await page.waitForTimeout(900); await snap('stage-side', at('stage'), .35); }
    { const r = await rot('basket'); await g(() => window.__game.sim(6)); await look(at('basket'), 5, r + Math.PI / 2); await page.waitForTimeout(900); await snap('bask-w', at('basket'), .2); await look(at('basket'), 5, r); await page.waitForTimeout(500); await snap('bask-w2', at('basket'), .2);
      for (let k = 0; k < 14; k++) { await g(() => window.__game.sim(2)); const b = await g(() => window.__game.basket); if (b.made >= 2) break; } await g(() => window.__game.restNow(84, 1)); await g(() => window.__game.sim(4)); await page.waitForTimeout(900); await snap('bask-done', at('basket'), .2); console.log('basket', JSON.stringify(await g(() => window.__game.basket))); }
    { let n = 0; for (let k = 0; k < 6 && n < 2; k++) { n += await g(() => window.__game.sbKids()); await g(() => window.__game.kidSim(1)); } const r = await rot('swingboat');
      for (let k = 0; k < 30; k++) { await g(() => window.__game.kidSim(.5)); await page.waitForTimeout(200); const q = await g(() => window.__game.swingboat); if (q.riders >= 2 && q.amp[0] > .3) break; }
      console.log('swing', JSON.stringify(await g(() => window.__game.swingboat))); await look(at('swingboat'), 5, r + Math.PI / 2); await page.waitForTimeout(500); await snap('swb-a', at('swingboat'), .5); await page.waitForTimeout(450); await snap('swb-b', at('swingboat'), .5); await look(at('swingboat'), 5, r); await page.waitForTimeout(300); await snap('swb-c', at('swingboat'), .5); }
    // Ivan Kupala
    await g(() => { const G = window.__game; G.setSeason(1.5); G.setEve(.72); }); await page.waitForTimeout(1200); console.log('kupala', await g(() => window.__game.kupFolkNow(5)));
    for (let k = 0; k < 6; k++) { await g(() => window.__game.sim(.8)); await page.waitForTimeout(300); } { const f = await g(() => { const G = window.__game; const L = G.folkXY ? G.folkXY() : null; return L; }); }
    for (let k = 0; k < 16; k++) { await g(() => window.__game.sim(1.5)); await page.waitForTimeout(300); const q = await g(() => window.__game.kupala); if (q.launched >= 4) break; }
    await page.waitForTimeout(5000); const kp = await g(() => window.__game.life63XY('kupala')); console.log('kupala', JSON.stringify(await g(() => window.__game.kupala)), JSON.stringify(kp));
    if (kp) { await look(kp, 6, .6); await page.waitForTimeout(1200); await snap('kup-a', kp, .05); await look(kp, 8, 2.4); await page.waitForTimeout(800); await snap('kup-b', kp, .05); await g(() => window.__game.setEve(.9)); await page.waitForTimeout(1500); await snap('kup-c', kp, .05); }
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(800);
    for (const [k, kind, d] of [['sand', 'flamingo', 5], ['rock', 'marmot', 5]]) {
      await g(k => window.__game.setBiome(k), k); await look(at('stage'), 12, .5); await page.waitForTimeout(8000);
      for (let q = 0; q < 3; q++) { const p = await g(k => window.__game.life63XY(k), kind); if (!p) break; await look(p, d, .5 + q); await page.waitForTimeout(1500); await snap('life-' + kind + q, p, .2); await page.waitForTimeout(2500); } }
    console.log('look63', JSON.stringify(await g(() => ({ b: window.__game.basket, s: window.__game.stage, w: window.__game.swingboat, k: window.__game.kupala, x: window.__game.life63 }))));
  }); await pg.close();
};
