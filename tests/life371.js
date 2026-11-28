// v371: starfish, sea anemones and a crab in the shallows of the southern lands, shown when the view is zoomed in to the shore.
// Stepped with mzvSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life371', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const home = (d) => g(d => { const G = window.__game; Object.assign(G.cam, { tx: 52.5, tz: 89.5, dist: d, pitch: .7, yaw: 0 }); G.applyCam(); }, d);
    await home(14);
    console.log('closed lands', await g(() => window.__game.mzvSite()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    await home(30); const Z = await g(() => { const G = window.__game; G.mzvSim(3); return G.mzv371; }); console.log('hidden when zoomed out', Z.k === 0 && Z.stars === 0 ? 'OK' : 'FAIL', Z.k, Z.sites);
    await home(14); const A = await g(() => { const G = window.__game; G.mzvSim(3); return G.mzv371; }); console.log('POOL', JSON.stringify(A));
    console.log('appears in the shallows', A.k === 1 && A.stars === 6 && A.anem === 3 && A.wet && A.depth[0] > .02 && A.depth[1] < .36 && A.chron ? 'OK' : 'FAIL');
    const C = await g(() => { const G = window.__game, a = G.mzv371; G.mzvSim(25); const b = G.mzv371; return { steps: b.steps - a.steps, moved: Math.hypot(b.crab[0] - a.crab[0], b.crab[1] - a.crab[1]), wet: b.wet, d: Math.hypot(b.crab[0] - b.P[0], b.crab[1] - b.P[1]) }; });
    console.log('crab scuttles about', C.steps >= 3 && C.wet && C.d < .65 ? 'OK' : 'FAIL', JSON.stringify(C));
    const F = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40 }); G.applyCam(); G.mzvSim(3); return G.mzv371; }); console.log('gone in the north', F.k === 0 && F.stars === 0 ? 'OK' : 'FAIL');
    await home(14); const B = await g(() => { const G = window.__game; G.mzvSim(3); return G.mzv371; });
    for (const [name, dd, pt] of [['pool', 2.2, 1.0], ['low', 1.6, .6]]) {
      await aim(B.P[0], B.wl, B.P[1], (B.wl - 1.2) / Math.sin(pt) + dd, pt, .3); await page.waitForTimeout(1500); await hideUI();
      const q = await g(() => window.__game.mzv371); console.log('shot', name, JSON.stringify({ k: q.k, stars: q.stars, scr: q.scr }));
      await page.screenshot({ path: SP + 'life371-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('416 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
