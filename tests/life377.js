// v377: surf on the shores of the southern lands: waves run in to the beach, foam and break into spray, stronger in a storm.
// Stepped with prbSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life377', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const home = (x, z, d) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: .65, yaw: 0 }); G.applyCam(); }, [x, z, d || 22]);
    await home(61.4, 89);
    const C = await g(() => { const G = window.__game, b0 = G.prb377.breaks; G.prbSim(12); return G.prb377.breaks - b0; });
    console.log('closed lands: no surf', C === 0 ? 'OK' : 'FAIL', C);
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    const res = {};
    for (const [name, x, z] of [['bird', 61.4, 89], ['far', 9, 86], ['far2', 40, 92]]) {
      await home(x, z); const r = await g(() => { const G = window.__game, n = G.prbSpots(), a = G.prb377, b0 = a.breaks; let maxDrops = 0; for (let q = 0; q < 40; q++) { G.prbSim(.5); maxDrops = Math.max(maxDrops, G.prb377.drops); } const b = G.prb377;
        return { n, spots: a.spots, seaSide: a.seaSide, breaks: b.breaks - b0, maxDrops, maxH: b.maxH }; });
      res[name] = r; console.log('VIEW', name, JSON.stringify({ n: r.n, seaSide: r.seaSide, breaks: r.breaks, maxDrops: r.maxDrops, maxH: r.maxH, spots: r.spots.slice(0, 3) }));
    }
    console.log('finds sea shores', res.bird.n >= 3 && res.bird.seaSide && res.far.n >= 1 ? 'OK' : 'FAIL');
    console.log('waves break into foam and spray', res.bird.breaks >= 8 && res.bird.maxDrops >= 10 && res.bird.maxH > .15 && res.bird.maxH < .8 ? 'OK' : 'FAIL');
    const St = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 61.4, tz: 89, dist: 22 }); G.applyCam(); G.prbStrong(true); return 1; }); await page.waitForTimeout(500);
    const ST = await g(() => { const G = window.__game; G.prbSpots(); const b0 = G.prb377.breaks; let maxDrops = 0; for (let q = 0; q < 40; q++) { G.prbSim(.5); maxDrops = Math.max(maxDrops, G.prb377.drops); } return { breaks: G.prb377.breaks - b0, maxDrops, maxH: G.prb377.maxH }; });
    await g(() => { window.__game.prbStrong(false); });
    console.log('stronger in strong wind', ST.breaks > res.bird.breaks && ST.maxDrops > res.bird.maxDrops ? 'OK' : 'FAIL', JSON.stringify(ST));
    console.log('notebook', await g(() => window.__game.prb377.chron) ? 'OK' : 'FAIL');
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40 }); G.applyCam(); G.prbSim(6); const b0 = G.prb377.breaks; G.prbSim(20); return G.prb377.breaks - b0; });
    console.log('none in the north', N === 0 ? 'OK' : 'FAIL', N);
    await home(61.4, 89); await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game, ev = G.eve; G.prbSim(5); const b0 = G.prb377.breaks; G.prbSim(20); return { ev: +ev.toFixed(2), b: G.prb377.breaks - b0 }; });
    console.log('none at night', E.ev > .9 && E.b === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    // shots: close at a spot during a burst, and wide
    await home(61.4, 89); const S = await g(() => { const G = window.__game; G.prbSpots(); return G.prb377; });
    for (const [name, k, pt, dd] of [['close', 0, .45, 4], ['close2', 1, .45, 4], ['wide', 0, .7, 12]]) {
      const sp = S.spots[k] || S.spots[0], yaw = Math.atan2(-sp.D[0], -sp.D[1]);
      await aim(sp.E[0], S.wl + .4, sp.E[1], Math.max(9, (S.wl + .4 - 1.2) / Math.sin(pt) + dd), pt, yaw); await page.waitForTimeout(800);
      await g(() => { const G = window.__game; G.prbSpots(); for (let q = 0; q < 300 && !(G.prb377.foam >= 10 && G.prb377.drops === 0); q++) G.prbSim(.05); G.prbSim(.5); }); await page.waitForTimeout(300); await hideUI();
      const r = await g(() => window.__game.prb377); console.log('shot', name, JSON.stringify({ drops: r.drops, foam: r.foam }));
      await page.screenshot({ path: SP + 'life377-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('422 записи')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
