// v398: capuchin monkeys in the Far land trees: they leap from crown to crown, and one climbs down to an anvil stone
// and cracks nuts with a hand-held stone. Stepped with kpcSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life398', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 28, tz: 87.6, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 20, p || .7]);
    await view();
    console.log('closed lands', await g(() => { const G = window.__game; return G.kpcSite() === 0 && G.kpc398.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(4000);
    await view();
    const A = await g(() => { const G = window.__game; G.tcnSim(1); G.kpcSite(); G.kpcSim(2); return G.kpc398; });
    console.log('SITE', JSON.stringify({ C: A.C, anv: A.anv, tcn: A.tcn, why: A.why, k: A.k, a: A.a }));
    const dT = A.tcn && A.C ? Math.hypot(A.C[0] - A.tcn[0], A.C[1] - A.tcn[1]) : 9;
    console.log('three monkeys on tree tops and an anvil stone', A.C && A.anv && A.k === 1 && A.count === 3 && new Set(A.a.map(q => q.c)).size === 3 && A.a.every(q => q.tree) && dT >= 6 ? 'OK' : 'FAIL', dT);
    const B = await g(() => { const G = window.__game; G.kpcReset(); const k0 = G.kpc398, l0 = k0.leaps, d0 = k0.downs, u0 = k0.ups, n0 = k0.nuts, b0 = k0.bangs; let sts = {}, stone = 0, shells = 0, nut = 0, far = 0;
      for (let q = 0; q < 2400; q++) { G.kpcSim(.05); const k = G.kpc398; for (const a of k.a) { sts[a.st] = 1; far = Math.max(far, Math.hypot(a.x - k.C[0], a.z - k.C[1])); } stone = Math.max(stone, k.stone); shells = Math.max(shells, k.shells); nut = Math.max(nut, k.nut); }
      const k = G.kpc398; return { leaps: k.leaps - l0, downs: k.downs - d0, ups: k.ups - u0, nuts: k.nuts - n0, bangs: k.bangs - b0, bad: k.bad, share: k.share, far, stone, shells, nut, n: k.count, sts: Object.keys(sts).join(','), chron: k.chron }; });
    console.log('LIFE', JSON.stringify(B));
    console.log('they leap between crowns', B.leaps >= 8 && B.share === 0 && B.far <= 6.5 && B.n === 3 ? 'OK' : 'FAIL');
    console.log('one climbs down, cracks nuts with a stone and climbs back', B.downs >= 2 && B.ups >= 1 && B.nuts >= 4 && B.bangs >= 12 && B.bad === 0 && B.shells >= 3 && B.nut === 1 && B.chron ? 'OK' : 'FAIL');
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game; G.kpcSim(3); return { ev: +G.eve.toFixed(2), k: G.kpc398.k, c: G.kpc398.count }; });
    console.log('not at night', E.ev > .75 && E.k === 0 && E.c === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.kpcSim(6); return { k: G.kpc398.k, c: G.kpc398.count }; });
    console.log('none in the north', N.k === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    for (const name of ['crack', 'leap']) {
      await view(); const o = await g(name => { const G = window.__game; G.kpcSim(3); let n = 0;
        if (name === 'crack') { while (n++ < 2000 && !(G.kpc398.gnd >= 0 && G.kpc398.a[G.kpc398.gnd].st === 'crack')) { if (G.kpc398.gnd < 0) for (let i = 0; i < 3; i++) if (G.kpcGround(i)) break; G.kpcSim(.05); } G.kpcSim(.9); }
        else { while (n++ < 400 && G.kpc398.a[0].st !== 'sit') G.kpcSim(.05); G.kpcLeap(0); G.kpcSim(.25); }
        return G.kpc398; }, name);
      const a = name === 'crack' ? o.a[o.gnd] : o.a[0];
      if (name === 'crack') await aim(a.x, a.y + .2, a.z, 4, .55, Math.atan2(a.x - o.C[0], a.z - o.C[1]) + 1.2); else await aim(a.x, a.y, a.z, 5, .3, Math.atan2(a.x - o.C[0], a.z - o.C[1]));
      await page.waitForTimeout(150); await hideUI();
      const q = await g(() => window.__game.kpc398); console.log('shot', name, JSON.stringify({ gnd: q.gnd, st: q.a.map(x => x.st).join(','), stone: q.stone, scr: q.scr }));
      await page.screenshot({ path: SP + 'life398-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('443 записи')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
