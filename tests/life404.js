// v404: a flock of scarlet macaws flies from the Far land forest to the clay bank above the sea, clings, nibbles clay, leaves.
// Stepped with mcwSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life404', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 25, tz: 86, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 20, p || .7]);
    await view();
    console.log('closed lands', await g(() => { const G = window.__game; return G.mcwSite() === 0 && G.mcw404.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(4000);
    await view();
    const A = await g(() => { const G = window.__game; G.ibsSite(); G.ibsSim(1); G.tprSim(1); G.jgrSim(1); G.mcwSite(); G.mcwSim(1); return G.mcw404; });
    console.log('SITE', JSON.stringify({ C: A.C, F: A.F, S: A.S, why: A.why, k: A.k, st: A.st }));
    const dJ = await g(() => { const G = window.__game; G.jgrSite(); const J = G.jgr402, M = G.mcw404; return J.C && M.C ? Math.hypot(J.C[0] - M.C[0], J.C[1] - M.C[1]) : 9; });
    console.log('a clay bank with seven spots and a forest tree', A.S && A.S.length === 7 && A.F && A.F[1] > A.wl + 1 && A.k === 1 && A.st === 'away' && dJ >= 4 ? 'OK' : 'FAIL', dJ);
    const B = await g(() => { const G = window.__game; G.mcwReset(); const n0 = G.mcw404.nibbles; G.mcwCome(); let sts = ['arrive'], last = 'arrive', on = 0, cr = 0, hi = 0;
      for (let q = 0; q < 1400; q++) { G.mcwSim(.05); const k = G.mcw404; if (k.st !== last) { sts.push(k.st); last = k.st; } on = Math.max(on, k.on); cr = Math.max(cr, k.crumbs); for (const a of k.a) hi = Math.max(hi, a.y - k.wl); if (k.st === 'away') break; }
      const k = G.mcw404; return { sts: sts.join('>'), nibbles: k.nibbles - n0, on, cr, hi, bad: k.bad, minSep: k.minSep, end: k.count, chron: k.chron }; });
    console.log('VISIT', JSON.stringify(B));
    console.log('they fly in, cling to the bank, nibble clay and fly off together', B.sts === 'arrive>cling>leave>away' && B.on === 7 && B.nibbles >= 30 && B.cr >= 2 && B.hi > 1 && B.bad === 0 && B.minSep >= .3 && B.end === 0 && B.chron ? 'OK' : 'FAIL');
    const R = await g(() => { const G = window.__game; const t0 = G.mcw404.trips; G.mcwSim(100); return G.mcw404.trips - t0; });
    console.log('they come again by themselves', R >= 1 ? 'OK' : 'FAIL', R);
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game; G.mcwSim(3); return { ev: +G.eve.toFixed(2), k: G.mcw404.k, c: G.mcw404.count }; });
    console.log('not at night', E.ev > .75 && E.k === 0 && E.c === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.mcwSim(6); return { k: G.mcw404.k, c: G.mcw404.count }; });
    console.log('none in the north', N.k === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    for (const name of ['cling', 'fly']) {
      await view(); const o = await g(name => { const G = window.__game; G.mcwSim(3); let n = 0; while (n++ < 3000 && G.mcw404.st !== 'away') G.mcwSim(.05); G.mcwCome();
        if (name === 'fly') G.mcwSim(1.6); else { n = 0; while (n++ < 600 && G.mcw404.st !== 'cling') G.mcwSim(.05); G.mcwSim(2); } return G.mcw404; }, name);
      const c = name === 'fly' ? o.a[5] : { x: o.C[0], y: o.wl + .3, z: o.C[1] };
      const ang = await g(() => { const S = window.__game.mcw404.S; return Math.atan2(S[0][0] - S[6][0], S[0][1] - S[6][1]); });
      for (const [suf, yaw] of name === 'fly' ? [['', 2.6]] : [['', ang + Math.PI / 2], ['b', ang - Math.PI / 2]]) {
        await aim(c.x, c.y, c.z, name === 'fly' ? 5 : 4, name === 'fly' ? .45 : .35, yaw); await page.waitForTimeout(150); await hideUI();
        const q = await g(() => window.__game.mcw404); console.log('shot', name + suf, JSON.stringify({ st: q.st, on: q.on, scr: q.scr }));
        await page.screenshot({ path: SP + 'life404-' + name + suf + '.png' }); }
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('449 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
