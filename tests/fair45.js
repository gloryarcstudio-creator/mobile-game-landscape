// v45: the autumn fair by the hall, shooting stars to wish on, sky lanterns, the carousel, bunting and the pumpkin bed
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [["l", 844, 390], ["p", 390, 844], ["s", 667, 375]]) { const pg = await run("fair45-" + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d, yaw) => g(([p, d, yaw]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; if (yaw !== undefined) G.cam.yaw = yaw; G.applyCam(); }, [p, d, yaw]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    await hide();
    // autumn: the fair opens by the hall
    await g(() => { const G = window.__game; G.setSeason(2.5); G.setEve(0); G.weather('clear', 999); G.sim(6); });
    await page.waitForTimeout(2500);
    let fa = await g(() => window.__game.fair); console.log(nm, 'fair stalls:', JSON.stringify(fa.cells));
    for (let q = 0; q < 8 && fa.visitors.length < 2; q++) { await g(() => window.__game.sim(15)); fa = await g(() => window.__game.fair); }
    console.log(nm, 'visitors:', fa.visitors.length, JSON.stringify(fa.visitors.slice(0, 3)));
    await g(() => { const G = window.__game; G.kidsPlay(); G.kidSim(10); G.kidsPlay(); G.kidSim(6); });
    fa = await g(() => window.__game.fair);
    console.log(nm, 'kids:', JSON.stringify((await g(() => window.__game.kids)).map(k => k[2] + '/' + k[3])), '| at the fair', fa.kids);
    const st = fa.cells.find(Boolean);
    if (st) {
      const hall = await g(() => { const b = window.__game.buildings[0]; return [b.i, b.j]; });
      const cs = fa.cells.filter(Boolean), mid = [cs.reduce((a, c) => a + c[0], 0) / cs.length, cs.reduce((a, c) => a + c[1], 0) / cs.length]; await look(mid, nm === 'p' ? 13 : 10); await page.waitForTimeout(1800);
      await page.screenshot({ path: SP + 'f45-' + nm + '-fair.png' });
      if (nm === 'l') { await page.screenshot({ path: SP + 'f45-l-fair-close.png', clip: { x: 272, y: 70, width: 300, height: 240 } }); }
      // tapping a stall says what it sells
      const sc = (await g(() => window.__game.fair)).screen; const q = sc.findIndex(p => p && p[0] > 40 && p[0] < w - 40 && p[1] > 70 && p[1] < h - 90); console.log(nm, 'stall screens:', JSON.stringify(sc.map(p => p && p.map(Math.round))));
      if (q >= 0) await page.mouse.click(sc[q][0], sc[q][1]); await page.waitForTimeout(400);
      console.log(nm, 'tap stall', q, ':', await toast());
      await hide();
    }
    // new decorations near the hall
    const spots = await g(() => { const G = window.__game, L = []; for (let r = 2; r <= 7 && L.length < 3; r++) { const p = G.freeInland(10, 14, r); if (!p) continue; for (const k of ['carousel', 'bunting', 'pumpkins']) { if (L.find(x => x[2] === k)) continue; const q = G.freeInland(10, 14, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots));
    await g(() => { const G = window.__game; G.kidsPlay(); G.kidSim(10); G.kidsPlay(); G.kidSim(6); });
    console.log(nm, 'carousels:', await g(() => window.__game.carousels));
    const pk = [];
    for (const s of [0.5, 1.5, 2.5, 3.5]) { await g(v => window.__game.setSeason(v), s); await page.waitForTimeout(700); pk.push(s + ': ' + (await g(() => window.__game.carousels)).split('pumpkins ')[1]); }
    console.log(nm, 'pumpkins by season:', pk.join(' | '));
    if (nm === 'l') {
      await g(() => window.__game.setSeason(2.5)); await page.waitForTimeout(600);
      for (const p of spots) { await look(p, 7); await page.waitForTimeout(1500); await page.screenshot({ path: SP + 'f45-l-' + p[2] + '.png', clip: { x: 297, y: 95, width: 250, height: 200 } }); }
    }
    // summer evening: stars and lanterns
    await g(() => { const G = window.__game; G.setSeason(1.5); G.setEve(1); G.weather('clear', 999); });
    await look([24, 12], nm === 'p' ? 26 : 20); await page.waitForTimeout(1500);
    await g(() => window.__game.starNow()); await page.waitForTimeout(120);
    const sv = await g(() => window.__game.star); console.log(nm, 'star:', JSON.stringify(sv));
    if (sv) { await page.screenshot({ path: SP + 'f45-' + nm + '-star.png' }); await page.mouse.click(sv.screen[0], sv.screen[1]); await page.waitForTimeout(300); console.log(nm, 'tap star:', await toast(), '| n', (await g(() => window.__game.star) || {}).n); }
    let la = 0; for (let q = 0; q < 10 && la < 3; q++) { await page.waitForTimeout(1500); la = await g(() => window.__game.lanterns); }
    console.log(nm, 'lanterns:', la);
    if (la) { await page.screenshot({ path: SP + 'f45-' + nm + '-lanterns.png' }); if (nm === 'l') { await look(await g(() => window.__game.lanAt()), 8); await page.waitForTimeout(1200); await page.screenshot({ path: SP + 'f45-l-lan-close.png', clip: { x: 222, y: 45, width: 400, height: 300 } }); } }
    await g(() => window.__game.setEve(0));
    if (nm === 'l') for (const ty of ['pumpkin', 'play', 'decor']) console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty));
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-5)));
  }); await pg.close(); }
};
