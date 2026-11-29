// v385: penguins on the Bird Island: waddle in single file to the sea, dive, swim porpoising and come back.
// Stepped with pngSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life385', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (x, z, d) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: .7, yaw: 0 }); G.applyCam(); }, [x, z, d || 20]);
    await view(61.4, 89);
    console.log('closed lands', await g(() => window.__game.pngSite()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    let home = null;
    for (const v of [[61.4, 89], [60, 86], [63, 91], [58, 90]]) {
      await view(v[0], v[1]); const r = await g(() => { const G = window.__game; G.iguSite(); const s = G.pngSite(); const a = G.png385; return { s, S: a.S, E: a.E, W: a.W, igu: a.igu }; });
      const di = r.S && r.igu ? Math.hypot(r.S[0] - r.igu[0], r.S[1] - r.igu[1]) : 99;
      console.log('SITE', JSON.stringify(v), JSON.stringify(r), 'dIgu', di.toFixed(2)); if (r.s === 1 && di >= 3 && !home) home = v;
    }
    console.log('finds a shore away from the iguanas', home ? 'OK' : 'FAIL');
    if (!home) return;
    await view(home[0], home[1]); await g(() => { const G = window.__game; G.iguSite(); G.pngSite(); });
    const A = await g(() => { const G = window.__game; G.pngSim(2); return G.png385; });
    console.log('APPEAR', JSON.stringify({ k: A.k, count: A.count, fl: A.flippers, ps: A.ps.map(q => [q.st, q.land]) }));
    console.log('penguins stand on the shore', A.k > .9 && A.count === 6 && A.flippers === 12 && A.ps.every(q => q.land && !q.water && q.st === 'stand') ? 'OK' : 'FAIL');
    const B = await g(() => { const G = window.__game, d0 = G.png385.dives, ok = G.pngGo(), seen = {}; let wet = 0, badLand = 0, back = false, drops = 0, file = 0;
      for (let i = 0; i < 1500; i++) { G.pngSim(.1); const a = G.png385; drops = Math.max(drops, a.drops); let ln = 0;
        for (const q of a.ps) { seen[q.st] = 1; if ((q.st === 'out' || q.st === 'back') && q.water) wet++; if ((q.st === 'line' || q.st === 'home' || q.st === 'stand') && !q.land) badLand++; if (q.st === 'line') ln++; }
        file = Math.max(file, ln); if (i > 20 && a.ps.every(q => q.st === 'stand')) { back = true; break; } }
      const a = G.png385; return { ok, seen: Object.keys(seen), wet, badLand, back, drops, file, dives: a.dives - d0, maxLeap: a.maxLeap, chron: a.chron, home: Math.max(...a.ps.map(q => q.home)) }; });
    console.log('TRIP', JSON.stringify(B));
    console.log('they waddle in single file and dive', B.ok === 1 && B.file >= 3 && B.dives === 6 && B.chron && B.badLand === 0 ? 'OK' : 'FAIL');
    console.log('swim porpoising and come home', ['out', 'back', 'hop', 'home'].every(s => B.seen.includes(s)) && B.wet > 50 && B.maxLeap > .5 && B.drops > 4 && B.back && B.home < .05 ? 'OK' : 'FAIL');
    const C = await g(() => { const G = window.__game, n0 = G.png385.trips; G.pngSim(45); return G.png385.trips - n0; });
    console.log('they go bathing by themselves', C >= 1 ? 'OK' : 'FAIL', C);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.pngSim(3); return G.png385; });
    console.log('gone in the north', N.k === 0 && N.count === 0 ? 'OK' : 'FAIL');
    await view(home[0], home[1]); await g(() => { const G = window.__game; G.pngSim(3); G.setEve(1); }); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game, ev = G.eve; G.pngSim(3); return { ev: +ev.toFixed(2), k: G.png385.k }; });
    console.log('not at night', E.ev > .8 && E.k === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    await view(home[0], home[1]); await g(() => { const G = window.__game; G.pngSim(3); for (let i = 0; i < 1500 && !G.png385.ps.every(q => q.st === 'stand'); i++) G.pngSim(.1); });
    for (const [name, pt] of [['stand', .5], ['line', .5], ['swim', .6]]) {
      const q = await g(p => { const G = window.__game;
        if (p === 'line') { G.pngGo(); for (let i = 0; i < 400 && G.png385.ps.filter(q => q.st === 'line').length < 4; i++) G.pngSim(.1); }
        if (p === 'swim') { for (let i = 0; i < 400 && G.png385.ps.filter(q => q.st === 'out' || q.st === 'back').length < 4; i++) G.pngSim(.1); }
        return G.png385; }, name);
      const sw = name === 'swim' ? q.ps.filter(x => x.st === 'out' || x.st === 'back') : [], cx = sw.length ? sw.reduce((s, x) => s + x.x, 0) / sw.length : q.S[0] + (name === 'line' ? (q.E[0] - q.S[0]) * .5 : 0), cz = sw.length ? sw.reduce((s, x) => s + x.z, 0) / sw.length : q.S[1] + (name === 'line' ? (q.E[1] - q.S[1]) * .5 : 0);
      const yaw = sw.length ? Math.atan2(-q.dir[0], -q.dir[1]) + .6 : Math.atan2(q.dir[0], q.dir[1]) + .9, y = sw.length ? q.wl : q.gy + .08;
      await aim(cx, y, cz, 9, pt, yaw); await page.waitForTimeout(500); await hideUI();
      const r = await g(() => window.__game.png385); console.log('shot', name, JSON.stringify({ st: r.ps.map(x => x.st), drops: r.drops, scr: r.scr }));
      await page.screenshot({ path: SP + 'life385-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('430 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
