// v379: an octopus in the southern shallows: crawls, hides in the sand colour, puffs ink and jets away.
// Stepped with osmSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life379', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (x, z, d) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: .8, yaw: 0 }); G.applyCam(); }, [x, z, d || 16]);
    await view(52.5, 89.5);
    console.log('closed lands', await g(() => window.__game.osmSite()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    let home = null;
    for (const v of [[52.5, 89.5], [61.4, 89], [9, 86], [40, 92]]) {
      await view(v[0], v[1]); const r = await g(() => { const G = window.__game, s = G.osmSite(); return { s, P: G.osm379.P, o: G.osm379.o, mzv: G.osm379.mzv }; });
      console.log('SITE', JSON.stringify(v), JSON.stringify(r)); if (r.s === 1 && !home) home = v;
    }
    console.log('finds a shallow', home ? 'OK' : 'FAIL');
    if (!home) return;
    await view(home[0], home[1]); await g(() => window.__game.osmSite());
    const A = await g(() => { const G = window.__game; G.osmSim(3); return G.osm379; });
    console.log('APPEAR', JSON.stringify(A));
    console.log('octopus appears', A.k > .9 && A.count === 1 && A.arms === 24 && A.o.ok && A.o.depth > .07 ? 'OK' : 'FAIL');
    const B = await g(() => { const G = window.__game, j0 = G.osm379.jets; let bad = 0, far = 0, crawl = 0, rest = 0, cm = 0, moved = 0, lx = null, lz = null;
      for (let q = 0; q < 140; q++) { G.osmSim(.5); const o = G.osm379.o; if (!o.ok || o.depth < .07) bad++; far = Math.max(far, o.d); if (o.st === 'crawl') crawl++; if (o.st === 'rest') rest++; cm = Math.max(cm, o.cm);
        if (lx !== null) moved += Math.hypot(o.x - lx, o.z - lz); lx = o.x; lz = o.z; }
      return { jets: G.osm379.jets - j0, bad, far: +far.toFixed(2), crawl, rest, cm, moved: +moved.toFixed(2), col: G.osm379.col }; });
    console.log('LIFE', JSON.stringify(B));
    console.log('crawls and rests in the shallow', B.bad === 0 && B.far <= 1.6 && B.crawl > 20 && B.rest > 5 && B.moved > 1 ? 'OK' : 'FAIL');
    console.log('hides in the sand colour', B.cm > .9 ? 'OK' : 'FAIL');
    console.log('jets on its own', B.jets >= 1 ? 'OK' : 'FAIL');
    const C = await g(() => { const G = window.__game; G.osmSim(Math.max(0, G.osm379.cool) + .2); const o = G.osm379.o, j0 = G.osm379.jets; Object.assign(G.cam, { tx: o.x, tz: o.z, dist: 11 }); G.applyCam(); G.osmSim(2); const j1 = G.osm379.jets; G.osmSim(2.5); return { early: j1 - j0, jets: G.osm379.jets - j0 }; });
    console.log('jets when the view comes close', C.early === 0 && C.jets === 1 ? 'OK' : 'FAIL', JSON.stringify(C));
    await view(home[0], home[1]); await g(() => window.__game.osmSim(3));
    const J = await g(() => { const G = window.__game, a = G.osm379.o, ok = G.osmJet(); G.osmSim(.3); const b = G.osm379; G.osmSim(1); const c = G.osm379;
      return { ok, st: b.o.st, j: b.o.j, ink: b.ink, col: b.col, st2: c.o.st, dist: +Math.hypot(c.o.x - a.x, c.o.z - a.z).toFixed(2), ok2: c.o.ok, ink2: c.ink, chron: c.chron }; });
    console.log('JET', JSON.stringify(J));
    console.log('puffs ink and jets away', J.ok === 1 && J.st === 'jet' && J.j > .9 && J.ink >= 12 && J.st2 === 'settle' && J.dist >= .5 && J.ok2 && J.chron ? 'OK' : 'FAIL');
    const I = await g(() => { const G = window.__game; G.osmSim(5); return G.osm379.ink; });
    console.log('ink clears', I === 0 ? 'OK' : 'FAIL', I);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40 }); G.applyCam(); G.osmSim(3); return G.osm379; });
    console.log('gone in the north', N.k === 0 && N.count === 0 && N.arms === 0 ? 'OK' : 'FAIL');
    await view(home[0], home[1]); await g(() => { const G = window.__game; G.osmSim(3); G.setEve(1); }); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game, ev = G.eve; G.osmSim(3); return { ev: +ev.toFixed(2), k: G.osm379.k }; });
    console.log('not at night', E.ev > .9 && E.k === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    await view(home[0], home[1]); await g(() => window.__game.osmSim(3));
    for (const [name, pt, prep] of [['crawl', .95, 'c'], ['rest', .95, 'r'], ['ink', .9, 'j']]) {
      const q = await g(p => { const G = window.__game; if (p === 'c') { G.osmRest(.1); G.osmSim(2); } if (p === 'r') { G.osmRest(30); G.osmSim(4); } return G.osm379; }, prep), o = q.o;
      await aim(o.x, q.wl, o.z, 9, pt, .4); await page.waitForTimeout(600);
      if (prep === 'j') await g(() => { const G = window.__game; G.osmJet(); G.osmSim(.45); });
      await page.waitForTimeout(400); await hideUI();
      const r = await g(() => window.__game.osm379); console.log('shot', name, JSON.stringify({ st: r.o.st, cm: r.o.cm, j: r.o.j, ink: r.ink, col: r.col, scr: r.scr }));
      await page.screenshot({ path: SP + 'life379-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('424 записи')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
