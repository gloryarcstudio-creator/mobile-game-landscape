// v61 close-ups: gorodki (bat in the air, skittles flying), the puppet theatre with children, the loom with a runner and a roll, camels, mountain goats, ice floes
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const pg = await run('look61', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'worldSheet']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; const t = document.getElementById('toast'); if (t) t.style.display = 'none'; });
    const look = (p, d, pitch) => g(([p, d, pitch]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; if (pitch) G.cam.pitch = pitch; G.applyCam(); }, [p, d, pitch]);
    const clip = (c) => ({ x: Math.max(0, Math.min(844 - 240, c[0] - 120)), y: Math.max(0, Math.min(390 - 190, c[1] - 110)), width: 240, height: 190 });
    const snap = async (n, p, dy) => { const c = await g(([p, dy]) => window.__game.scr(p[0] + .5, window.__game.cellY(Math.floor(p[0] + .5), Math.floor(p[1] + .5)) + (dy || 0), p[1] + .5), [p, dy]); await page.screenshot({ path: SP + 'l61-' + n + '.png', clip: clip(c) }); };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['gorodki', 'puppet', 'loom']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 3, 15 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    const at = k => spots.find(q => q[2] === k);
    await g(() => { const G = window.__game; G.restNow(77, 1); G.restNow(78, 3); G.restNow(79, 1); });
    for (let q = 0; q < 16; q++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(300); const a = await g(() => [window.__game.gorodki.players, window.__game.puppets.masters, window.__game.looms.weavers]); if (a[0] && a[1] && a[2]) break; }
    await look(at('gorodki'), 9); for (let k = 0; k < 40; k++) { await page.waitForTimeout(150); const b = await g(() => window.__game.gorodki.bat[0]); if (b === 2) break; } await snap('gor-throw', at('gorodki'), .2);
    for (let k = 0; k < 20; k++) { await page.waitForTimeout(100); const b = await g(() => window.__game.gorodki.bat[0]); if (b === 3) break; } await page.waitForTimeout(150); await snap('gor-hit', at('gorodki'), .2);
    await page.waitForTimeout(2600); await snap('gor-setup', at('gorodki'), .2);
    { let n = 0; for (let k = 0; k < 6 && n < 3; k++) { n += await g(() => window.__game.pupKids()); await g(() => window.__game.kidSim(4)); } for (let k = 0; k < 12; k++) { await g(() => window.__game.kidSim(3)); await page.waitForTimeout(300); const q = await g(() => window.__game.puppets); if (q.kids >= 2) break; } }
    { const r = await g(p => window.__game.decRotAt(p[0], p[1]), at('puppet')); for (const [n, y] of [['pup-a', r], ['pup-b', r + Math.PI]]) { await g(y => { window.__game.cam.yaw = y; }, y); await look(at('puppet'), 9); await page.waitForTimeout(1300); await snap(n, at('puppet'), .5); } await g(() => { window.__game.cam.yaw = .5; }); }
    await look(at('loom'), 9); await page.waitForTimeout(600); await snap('loom-a', at('loom'), .4);
    for (let k = 0; k < 40; k++) { await page.waitForTimeout(700); const q = await g(() => window.__game.looms); if (q.woven[0] >= 9 || q.rugs) break; } await snap('loom-b', at('loom'), .4);
    for (let k = 0; k < 40; k++) { await page.waitForTimeout(700); const q = await g(() => window.__game.looms); if (q.rugs) break; if (!q.weavers) await g(() => window.__game.restNow(79, 1)); } await page.waitForTimeout(500); await snap('loom-c', at('loom'), .4);
    for (const [k, kind, d] of [['sand', 'camel', 10], ['rock', 'ibex', 9]]) {
      await g(k => window.__game.setBiome(k), k); await look(at('gorodki'), 12); await page.waitForTimeout(7000);
      const p = await g(k => window.__game.life61XY(k), kind); if (p) { await look(p, d); await page.waitForTimeout(2500); const q = await g(k => window.__game.life61XY(k), kind); await snap('life-' + kind, q || p, .3); await page.waitForTimeout(2500); const r = await g(k => window.__game.life61XY(k), kind); await snap('life-' + kind + '2', r || p, .3); } }
    await g(() => window.__game.setBiome('meadow')); await page.waitForTimeout(1500);
    await g(() => window.__game.setSeason(0.08)); const hb = await g(() => [window.__game.buildings[0].i, window.__game.buildings[0].j]); await look(hb, 16); await page.waitForTimeout(6000);
    { const p = await g(() => window.__game.life61XY('floe')); if (p) { await look([hb[0], hb[1] + 4], 18); await page.waitForTimeout(1500); await page.screenshot({ path: SP + 'l61-floes.png' }); } }
    console.log('look61', JSON.stringify(await g(() => ({ g: window.__game.gorodki, p: window.__game.puppets, l: window.__game.looms, x: window.__game.life61 }))));
  }); await pg.close();
};
