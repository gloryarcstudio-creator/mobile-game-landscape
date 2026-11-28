// v348: the old apiary on the Far land: an old save gets the ruin on land 5; bridge, restore; bees fly around the hives; gatherers +1 food
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life348', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const cam = (tx, tz, dist, pitch, yaw) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, [tx, tz, dist, pitch, yaw || 0]);
    // 1. a real v344 save: the apiary ruin appears on the (still clouded) far land, appended after the old buildings
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8'), s0 = JSON.parse(save);
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const A = await g(() => { const G = window.__game; return JSON.stringify({ a: G.apb348, b: G.buildings.map(b => b.t).join(','), ruins: G.lands68.ruins.map(r => r.t + ':' + r.land + ':' + r.ruin + ':' + r.vis).join(' ') }); });
    console.log('OLD SAVE', A); const a = JSON.parse(A);
    const sameB = a.b === s0.b.map(x => x.t).concat(['apiary']).join(',');
    console.log('ruin on land 5', a.a.b && a.a.b.land === 5 && a.a.b.ruin && sameB ? 'OK' : 'FAIL', 'old buildings kept', sameB);
    const d0 = await g(() => { const G = window.__game; return G.apbDeposit(); });
    // 2. the far land opens: the ruin close-up
    await g(() => { const G = window.__game; G.revealLand(5, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.give(400, 400, 400, 300); G.festEnd(); });
    const rb = await g(() => window.__game.apb348.b);
    await cam(rb.i + 1, rb.j + 1, 8.5, .6, .5); await page.waitForTimeout(2500); await hideUI(); await page.screenshot({ path: SP + 'life348-ruin.png' });
    // 3. bridges (main → Big Island if needed → far land), restore
    const br = await g(() => { const G = window.__game, out = []; for (const k of [4, 5]) { const s = G.landBridge(k), m = s.match(/at (\d+),(\d+)->(\d+),(\d+)/); out.push(k + ': ' + s); if (m) out.push(' built ' + G.bridgeTo(+m[1], +m[2], +m[3], +m[4])); G.sim(.2); } return out.join(' | '); });
    console.log('BRIDGES', br);
    const R = await g(() => { const G = window.__game, ok = G.restore('apiary'), fin = G.apbFinish(); G.sim(1); G.festEnd(); return JSON.stringify({ ok, fin, a: G.apb348 }); });
    console.log('RESTORE', R); const r = JSON.parse(R); console.log('restored', r.ok && r.a.works ? 'OK' : 'FAIL');
    const d1 = await g(() => { const G = window.__game; return G.apbDeposit(); });
    console.log('DEPOSIT before', d0, 'after', d1, d1 === d0 + 1 ? 'OK' : 'FAIL');
    // 4. bees: by day, the camera close
    await cam(rb.i + 1.2, rb.j + 1.2, 6, .62, .45); await page.waitForTimeout(2000);
    const S = []; for (let q = 0; q < 4; q++) { S.push(await g(() => window.__game.apb348)); await page.waitForTimeout(2500); }
    const cx = rb.i + 1, cz = rb.j + 1; let far = 0, low = 0, moved = 0;
    S.forEach((s, q) => { s.last.forEach((p, k) => { if (Math.hypot(p[0] - cx, p[2] - cz) > 5) far++; if (p[1] < -1) low++; if (q && S[q - 1].last[k] && Math.hypot(p[0] - S[q - 1].last[k][0], p[2] - S[q - 1].last[k][2]) > .05) moved++; }); });
    console.log('BEES', JSON.stringify({ why: S[0].why, n: S[0].n, fl: S[0].fl, far, low, moved, buzz: S[3].buzzes }), S[0].n >= 24 && S[0].fl >= 15 && far === 0 && low === 0 && moved > 6 ? 'OK' : 'FAIL');
    await hideUI(); await page.screenshot({ path: SP + 'life348-apiary.png' });
    await cam(rb.i + 1.4, rb.j + .4, 9, .32, .15); await page.waitForTimeout(1800); await hideUI(); await page.screenshot({ path: SP + 'life348-hives.png' });
    // 5. away or at night: no bees
    await cam(rb.i + 30, rb.j - 20, 30, .9); await page.waitForTimeout(1200); const n1 = await g(() => window.__game.apb348.n);
    await cam(rb.i + 1.2, rb.j + 1.2, 6, .62, .45); await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500); const n2 = await g(() => window.__game.apb348.n); await g(() => window.__game.setEve(0));
    console.log('hidden away/night', n1 === 0 && n2 === 0 ? 'OK' : 'FAIL', n1, n2);
    console.log('help count', await g(() => document.body.innerHTML.includes('397 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
