// v58 close-ups: the rain barrel in the rain and while watering, the samovar table with two neighbours, the fish rack fresh and dried, snails, hopscotch, grasshoppers, the frozen barrel
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const pg = await run('look58', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; const t = document.getElementById('toast'); if (t) t.style.display = 'none'; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const clip = (c) => ({ x: Math.max(0, Math.min(844 - 240, c[0] - 120)), y: Math.max(0, Math.min(390 - 190, c[1] - 110)), width: 240, height: 190 });
    const snap = async (n, p, dy) => { const c = await g(([p, dy]) => window.__game.scr(p[0] + .5, window.__game.cellY(Math.floor(p[0] + .5), Math.floor(p[1] + .5)) + (dy || 0), p[1] + .5), [p, dy]); await page.screenshot({ path: SP + 'l58-' + n + '.png', clip: clip(c) }); };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['rainbarrel', 'samovar', 'fishrack']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 3, 15 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    const at = k => spots.find(q => q[2] === k);
    await g(() => window.__game.weather('rain', 999)); await page.waitForTimeout(8000); await look(at('rainbarrel'), 9); await page.waitForTimeout(1000); await snap('rain', at('rainbarrel'), .3);
    await g(() => window.__game.weather('clear', 999)); await page.waitForTimeout(6000);
    { const p = await g(() => window.__game.snailXY()); if (p) { await look(p, 9); await page.waitForTimeout(1500); const q = await g(() => window.__game.snailXY()); await snap('snail', q || p, .05); } }
    await g(() => { const G = window.__game; G.barrelFill(.8); G.restNow(71, 1); G.restNow(72, 2); G.restNow(73, 1); });
    for (let q = 0; q < 16; q++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(300); const a = await g(() => [window.__game.barrels.pouring, window.__game.tea.sitters, window.__game.racks.fish]); if (a[0] && a[1] >= 2 && a[2] >= 3) break; }
    await page.waitForTimeout(2500); await look(at('rainbarrel'), 9); await page.waitForTimeout(700); await snap('water', at('rainbarrel'), .3);
    await look(at('samovar'), 9); await page.waitForTimeout(1500); await snap('tea', at('samovar'), .3);
    await look(at('fishrack'), 9); await page.waitForTimeout(700); await snap('rack', at('fishrack'), .4);
    await g(() => { window.__game.sim(30); window.__game.rackAge(200); }); await page.waitForTimeout(1000); await snap('rack-dry', at('fishrack'), .4);
    { let n = 0; for (let k = 0; k < 6 && n < 2; k++) { n += await g(() => window.__game.hopNow()); await g(() => window.__game.kidSim(4)); } for (let k = 0; k < 14; k++) { await g(() => window.__game.kidSim(3)); await page.waitForTimeout(300); const q = await g(() => window.__game.hopscotch); if (q.shown && q.kids) break; }
      const p = await g(() => window.__game.hopXY()); if (p) { await look(p, 9); await page.waitForTimeout(600); await snap('hop', p, .1); } }
    { await look(at('samovar'), 9); await page.waitForTimeout(4000); const p = await g(() => window.__game.hopperXY()); if (p) { await look(p, 9); await page.waitForTimeout(300); const q = await g(() => window.__game.hopperXY()); await snap('grass', q || p, .05); } }
    await g(() => window.__game.setSeason(3.4)); await page.waitForTimeout(7000); await look(at('rainbarrel'), 9); await page.waitForTimeout(700); await snap('ice', at('rainbarrel'), .3);
    console.log('look58', JSON.stringify(await g(() => ({ b: window.__game.barrels, t: window.__game.tea, r: window.__game.racks, h: window.__game.hopscotch, g: window.__game.hoppers, s: window.__game.snails }))));
  }); await pg.close();
};
