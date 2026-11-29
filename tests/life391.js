// v391: frigatebirds on the Bird Island: males puff red throat pouches and display, females soar and land beside them.
// Stepped with frgSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life391', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 61.4, tz: 89, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 20, p || .7]);
    await view();
    console.log('closed lands', await g(() => { const G = window.__game; return G.frgSite() === 0 && G.frg391.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2500);
    await view();
    const A = await g(() => { const G = window.__game; G.frgSim(4); return G.frg391; });
    console.log('SITE', JSON.stringify({ C: A.C, igu: A.igu, png: A.png, why: A.why, k: A.k, males: A.males }));
    const di = A.igu && A.C ? Math.hypot(A.C[0] - A.igu[0], A.C[1] - A.igu[1]) : 9, dp = A.png && A.C ? Math.hypot(A.C[0] - A.png[0], A.C[1] - A.png[1]) : 9;
    console.log('a frigatebird group on the island', A.C && A.k === 1 && A.count === 3 && A.females === 3 && A.pouch === 3 && A.wings === 6 && A.males.every(m => m.land) && di >= 3 && dp >= 3 ? 'OK' : 'FAIL', di, dp);
    const B = await g(() => { const G = window.__game, d0 = G.frg391.disp; let maxDk = 0, maxInf = 0, minFly = 9; for (let q = 0; q < 240; q++) { G.frgSim(.05); const k = G.frg391; for (const m of k.males) { maxDk = Math.max(maxDk, m.dk); maxInf = Math.max(maxInf, m.inf); } for (const f of k.fem) if (f.st === 'fly') minFly = Math.min(minFly, f.y - f.gy); }
      return { disp: G.frg391.disp - d0, maxDk, maxInf, minFly, chron: G.frg391.chron }; });
    console.log('DISPLAY', JSON.stringify(B));
    console.log('males display with swollen pouches', B.disp >= 1 && B.maxDk > .95 && B.maxInf > 1.15 && B.chron ? 'OK' : 'FAIL');
    console.log('females soar above', B.minFly > 1.1 ? 'OK' : 'FAIL', B.minFly);
    const L = await g(() => { const G = window.__game; for (let q = 0; q < 40 && !G.frg391.fem.some(f => f.st === 'fly'); q++) G.frgSim(1); const ok = G.frgLand(); const i = G.frg391.fem.findIndex(f => f.st === 'down'); G.frgSim(3.2); const k = G.frg391, f = k.fem[i];
      const dm = Math.min(...k.males.map(m => Math.hypot(m.x - f.x, m.z - f.z))), mk = Math.max(...k.males.map(m => m.dk)); G.frgSim(12); const f2 = G.frg391.fem[i]; G.frgSim(4); return { ok, st: f.st, land: f.land, dy: f.y - f.gy, dm, mk, st2: f2.st, st3: G.frg391.fem[i].st, low: G.frg391.low }; });
    console.log('LAND', JSON.stringify(L));
    console.log('a female lands beside a displaying male', L.ok === 1 && L.st === 'perch' && L.land && Math.abs(L.dy) < .05 && L.dm > .37 && L.dm < .47 && L.mk > .9 ? 'OK' : 'FAIL');
    console.log('and flies up again', ['up', 'fly'].includes(L.st2) ? 'OK' : 'FAIL', L.st2, L.st3);
    const N2 = await g(() => { const G = window.__game, l0 = G.frg391.lands; G.frgSim(45); return G.frg391.lands - l0; });
    console.log('landings by themselves', N2 >= 2 ? 'OK' : 'FAIL', N2);
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game; G.frgSim(3); return { ev: +G.eve.toFixed(2), k: G.frg391.k, c: G.frg391.count }; });
    console.log('not at night', E.ev > .75 && E.k === 0 && E.c === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.frgSim(6); return { k: G.frg391.k, c: G.frg391.count }; });
    console.log('none in the north', N.k === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    for (const name of ['display', 'perch', 'soar']) {
      await view(); const o = await g(name => { const G = window.__game; G.frgSim(4); if (name === 'display') { G.frgShow(0); G.frgSim(1); } if (name === 'perch') { for (let q = 0; q < 40 && !G.frg391.fem.some(f => f.st === 'fly'); q++) G.frgSim(1); G.frgLand(); G.frgSim(3.4); } return G.frg391; }, name);
      if (name === 'soar') await aim(o.C[0], 3, o.C[1], 9, .3, .4);
      else { const f = name === 'perch' ? o.fem.find(f => f.st === 'perch') : null, t = f || o.males[0]; await aim(t.x, 2.2, t.z, 3.5, .35, .5); }
      await page.waitForTimeout(250); await hideUI(); const q = await g(() => window.__game.frg391); console.log('shot', name, JSON.stringify({ fem: q.fem.map(f => f.st), dk: q.males.map(m => m.dk), scr: q.scr }));
      await page.screenshot({ path: SP + 'life391-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('436 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
