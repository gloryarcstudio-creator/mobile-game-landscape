// v393: hummingbirds on the Far land sip at berry bushes and open lotuses, dart between flowers and chase each other.
// Stepped with hmbSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life393', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 25, tz: 88.5, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 16, p || .6]);
    await view();
    console.log('closed lands', await g(() => { const G = window.__game; return G.hmbSite() === 0 && G.hmb393.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2500);
    await view(); await page.waitForTimeout(1000);
    const A = await g(() => { const G = window.__game; G.ltsSim(2); G.hmbSim(3); return G.hmb393; });
    console.log('SITE', JSON.stringify({ C: A.C, why: A.why, tg: A.tg, lotus: A.lotus, k: A.k }));
    console.log('hummingbirds find flowers', A.C && A.tg >= 3 && A.lotus >= 1 && A.k === 1 && A.count === 2 && A.wings === 4 ? 'OK' : 'FAIL');
    const B = await g(() => { const G = window.__game, v0 = G.hmb393.visits, d0 = G.hmb393.darts; let dMax = 0, hov = 0, same = 0, low = 9, kinds = {}; G.hmb393;
      for (let q = 0; q < 600; q++) { G.hmbSim(.05); const k = G.hmb393; for (const b of k.b) { if (b.st === 'hover' && b.dF !== null) { dMax = Math.max(dMax, b.dF); hov++; kinds[b.kind] = 1; } low = Math.min(low, b.y - b.gy); }
        if (k.b[0].st === 'hover' && k.b[1].st === 'hover' && k.b[0].tg === k.b[1].tg && k.b[0].tg >= 0) same++; }
      const k = G.hmb393; return { visits: k.visits - v0, darts: k.darts - d0, dMax, hov, same, low, kinds: Object.keys(kinds), chron: k.chron, chases: k.chases }; });
    console.log('SIP', JSON.stringify(B));
    console.log('they sip with the beak at the flower', B.hov > 100 && B.dMax < .06 && B.chron ? 'OK' : 'FAIL', B.dMax);
    console.log('dart from flower to flower', B.visits >= 4 && B.darts >= 4 ? 'OK' : 'FAIL', B.visits, B.darts);
    console.log('never two at one flower', B.same === 0 ? 'OK' : 'FAIL', B.same);
    console.log('above the ground', B.low > .1 ? 'OK' : 'FAIL', B.low);
    const C = await g(() => { const G = window.__game, c0 = G.hmb393.chases; const ok = G.hmbChase(); G.hmbSim(.8); const mid = G.hmb393; G.hmbSim(1.2); const after = G.hmb393; G.hmbSim(40); return { ok, mid: mid.chase && mid.b.every(b => b.st === 'chase'), after: !after.chase, auto: G.hmb393.chases - c0 - 1 }; });
    console.log('CHASE', JSON.stringify(C));
    console.log('they chase each other', C.ok === 1 && C.mid && C.after ? 'OK' : 'FAIL');
    console.log('chases by themselves', C.auto >= 1 ? 'OK' : 'FAIL', C.auto);
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game; G.hmbSim(3); return { ev: +G.eve.toFixed(2), k: G.hmb393.k, c: G.hmb393.count }; });
    console.log('not at night', E.ev > .8 && E.k === 0 && E.c === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.hmbSim(6); return { k: G.hmb393.k, c: G.hmb393.count }; });
    console.log('none in the north', N.k === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    for (const name of ['sip', 'sip2', 'chase']) {
      await view(); const o = await g(name => { const G = window.__game; G.ltsSim(1); G.hmbSim(4); if (name === 'chase') { G.hmbChase(); G.hmbSim(.7); } else { let n = 0; while (n++ < 200 && !(G.hmb393.b[0].st === 'hover' && G.hmb393.b[0].dF !== null && G.hmb393.b[0].kind === (name === 'sip' ? 'lotus' : 'bush'))) G.hmbSim(.05); } return G.hmb393; }, name);
      const b = o.b[0]; await aim(b.x, b.y, b.z, 6, .5, Math.atan2(23.5 - b.x, 88.8 - b.z)); await page.waitForTimeout(150); await hideUI();
      const q = await g(() => window.__game.hmb393); console.log('shot', name, JSON.stringify({ b: q.b.map(b => [b.st, b.kind]), scr: q.scr }));
      await page.screenshot({ path: SP + 'life393-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('438 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
