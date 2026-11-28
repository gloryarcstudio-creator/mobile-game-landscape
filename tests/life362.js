// v362: common eiders: a creche of ducklings with females and drakes swims along the Bird Island shore; ducklings dive, drakes coo.
// The group is stepped with eidSim(sec); eidDive()/eidCoo() force the moments for the checks and close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life362', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 58.5, tz: 96, dist: 20, pitch: .55, yaw: 0 }); G.applyCam(); });
    const Z = await g(() => { const G = window.__game; G.eidSim(3); return G.eid362; }); console.log('closed island', Z.k === 0 && Z.drawn.every(n => n === 0) ? 'OK' : 'FAIL', Z.why);
    await g(() => { const G = window.__game; G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); });
    await page.waitForTimeout(1000);
    const A = await g(() => { const G = window.__game; G.eidSim(8); return G.eid362; }); console.log('A', JSON.stringify(Object.assign({}, A, { birds: A.birds.length })));
    console.log('shown', A.k > .9 && A.drawn.join() === '3,2,8' && A.hi - A.lo >= 5 ? 'OK' : 'FAIL');
    console.log('on the water', A.wet ? 'OK' : 'FAIL');
    // the group swims along the shore and turns back at the ends; every bird stays on the water
    const M = await g(() => { const G = window.__game, o = { dry: 0, far: 0, moved: 0 }, f0 = G.eid362.flips, g0 = G.eid362.G; let prev = g0;
      for (let q = 0; q < 240; q++) { G.eidSim(.5); const e = G.eid362; if (!e.wet) o.dry++; for (const b of e.birds) if (Math.hypot(b[0] - e.G[0], b[1] - e.G[1]) > 1.6) o.far++; o.moved += Math.hypot(e.G[0] - prev[0], e.G[1] - prev[1]); prev = e.G; }
      o.flips = G.eid362.flips - f0; o.k = G.eid362.k; return o; });
    console.log('MOVE', JSON.stringify(M)); console.log('swims and turns', M.moved > 6 && M.flips >= 1 && M.dry === 0 && M.far < 20 && M.k > .9 ? 'OK' : 'FAIL');
    const D = await g(() => { const G = window.__game; for (let q = 0; q < 30 && G.eid362.birds.some(b => b[3]); q++) G.eidSim(.2); const d0 = G.eid362.dives, n = G.eidDive(); G.eidSim(.6); const u = G.eid362.birds.filter(b => b[2] === 2 && b[3]).length; G.eidSim(2.6); const u2 = G.eid362.birds.filter(b => b[2] === 2 && b[3]).length; return { n, u, u2, dives: G.eid362.dives - d0 }; });
    console.log('ducklings dive', D.n === 8 && D.u >= 6 && D.u2 === 0 && D.dives === 1 ? 'OK' : 'FAIL', JSON.stringify(D));
    const C2 = await g(() => { const G = window.__game, c0 = G.eid362.coos; G.eidCoo(); return G.eid362.coos - c0; }); console.log('drake coos', C2 === 1 ? 'OK' : 'FAIL');
    // view moves away: fade out; back: shown again near the view
    const F = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 35, tz: 60 }); G.applyCam(); G.eidSim(10); const k1 = G.eid362.k; Object.assign(G.cam, { tx: 64, tz: 97 }); G.applyCam(); G.eidSim(12); return { k1, k2: G.eid362.k, G: G.eid362.G }; });
    console.log('fade and return', F.k1 < .05 && F.k2 > .9 ? 'OK' : 'FAIL', JSON.stringify(F));
    // close-ups from the sea side (island behind)
    for (const [name, d, p] of [['group', 6, .5], ['close', 3.2, .42]]) {
      const o = await g(() => { const G = window.__game; G.eidSim(1); return G.eid362; }); const C = o.C, yaw = Math.atan2(o.G[0] - C[0], o.G[1] - C[1]);
      if (name === 'close') await g(() => window.__game.eidCoo());
      await aim(o.G[0], .95, o.G[1], d, p, yaw); await page.waitForTimeout(name === 'close' ? 300 : 1200); await hideUI(); await page.screenshot({ path: SP + 'life362-' + name + '.png' });
      console.log('shot', name, JSON.stringify((await g(() => window.__game.eid362)).scr));
    }
    console.log('chron', await g(() => window.__game.eid362.chron) ? 'OK' : 'FAIL');
    console.log('help count', await g(() => document.body.innerHTML.includes('407 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
