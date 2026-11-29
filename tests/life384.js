// v384: a cicada leaves its nymph skin on a tree trunk of the Far land, unfolds its wings, darkens, sings and flies off.
// Stepped with ccdSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life384', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (x, z, d) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: .7, yaw: 0 }); G.applyCam(); }, [x, z, d || 18]);
    await view(28, 87.6);
    console.log('closed lands', await g(() => window.__game.ccdSite()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    let home = null;
    for (const v of [[28, 87.6], [15, 87.6], [22, 84], [40, 87]]) {
      await view(v[0], v[1]); const r = await g(() => { const G = window.__game, s = G.ccdSite(); const a = G.ccd384; return { s, c: a.c, F: a.F, tsc: a.tsc, trunkD: a.trunkD }; });
      console.log('SITE', JSON.stringify(v), JSON.stringify(r)); if (r.s === 1 && !home) home = v;
    }
    console.log('finds a tree', home ? 'OK' : 'FAIL');
    if (!home) return;
    await view(home[0], home[1]); await g(() => window.__game.ccdSite());
    const A = await g(() => { const G = window.__game, out = []; const step = (sec) => { G.ccdSim(sec); const a = G.ccd384; out.push({ T: a.T, st: a.st, u: a.u, w: a.w, dk: a.dk, shell: a.shell, adult: a.adult, wings: a.wings, songs: a.songs, chron: a.chron, cycles: a.cycles, sites: a.sites, k: a.k, tree: a.tree, trunkD: a.trunkD, tsc: a.tsc }); };
      step(2); step(5); step(8); step(6); step(17); step(3.5); step(3); step(21); return out; });
    for (const a of A) console.log('T', JSON.stringify(a));
    const [n0, e1, w1, w2, s1, f1, g1, c1] = A;
    console.log('skin clings to the trunk', n0.k > .9 && n0.shell === 1 && n0.adult === 0 && n0.st === 'nymph' && n0.tree && n0.trunkD > .06 * n0.tsc && n0.trunkD < .12 * n0.tsc ? 'OK' : 'FAIL');
    console.log('the cicada climbs out', e1.st === 'emerge' && e1.adult === 1 && e1.u > .3 && e1.u < .8 ? 'OK' : 'FAIL');
    console.log('wings unfold', w1.st === 'wings' && w1.w > .3 && w1.w < .8 && w2.w > .99 && w2.chron ? 'OK' : 'FAIL');
    console.log('darkens and sings', s1.st === 'sing' && s1.dk > .99 && s1.songs >= 2 ? 'OK' : 'FAIL');
    console.log('flies into the crown, skin stays', f1.st === 'fly' && f1.adult === 1 && g1.st === 'gone' && g1.adult === 0 && g1.shell === 1 ? 'OK' : 'FAIL');
    console.log('a new cicada later', c1.cycles === 1 && c1.sites > g1.sites ? 'OK' : 'FAIL');
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 18 }); G.applyCam(); G.ccdSim(3); return G.ccd384; });
    console.log('gone in the north', N.k === 0 && N.shell === 0 ? 'OK' : 'FAIL');
    await view(home[0], home[1]); await g(() => { const G = window.__game; G.ccdSim(3); G.setEve(1); }); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game, ev = G.eve; G.ccdSim(3); return { ev: +ev.toFixed(2), k: G.ccd384.k }; });
    console.log('not at night', E.ev > .75 && E.k === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    await view(home[0], home[1]); await g(() => { const G = window.__game; G.ccdSite(); G.ccdSim(1.5); });
    for (const [name, toT] of [['emerge', 7.6], ['wings', 15], ['sing', 37.5]]) {
      const q = await g(T => { const G = window.__game; G.ccdSim(Math.max(0, T - G.ccd384.T)); return G.ccd384; }, toT);
      await aim(q.F[0], q.F[1], q.F[2], 9, .28, q.a); await page.waitForTimeout(600); await hideUI();
      const r = await g(() => window.__game.ccd384); console.log('shot', name, JSON.stringify({ T: r.T, st: r.st, w: r.w, dk: r.dk, scr: r.scr }));
      await page.screenshot({ path: SP + 'life384-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('429 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
