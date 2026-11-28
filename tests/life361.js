// v361: northern gannets circle over a fish shoal off the Bird Island and plunge-dive into the sea one after another.
// Forced with gntNow()/gntDive(k); gntHold(true) + gntStep(sec) stop the scene clock for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life361', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    console.log('closed island', await g(() => window.__game.gntNow()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); Object.assign(G.cam, { tx: 61.4, tz: 92, dist: 20, pitch: .55, yaw: 0 }); G.applyCam(); });
    await page.waitForTimeout(1500);
    // one whole scene, stepped
    const R = await g(() => { const G = window.__game, WL = 0.93, out = { r: G.gntNow(), steps: 0, maxFall: 0, lowFly: 0, dryDive: 0, minCirc: 9, maxCirc: 0, sts: {} }; if (out.r !== 1) return out;
      const P = G.gnt361.P; out.P = P; out.shoalSea = G.waterAtXZ(P[0], P[1]);
      while (G.gnt361.st !== 'off' && out.steps < 2000) { G.gntStep(.05); const o = G.gnt361; if (o.st === 'off') break; out.steps++; let f = 0;
        for (const b of o.birds) { out.sts[b[3]] = (out.sts[b[3]] || 0) + 1; if (b[3] === 'fall') f++; if (b[3] === 'circ') { out.minCirc = Math.min(out.minCirc, b[1]); out.maxCirc = Math.max(out.maxCirc, b[1]); }
          if ((b[3] === 'circ' || b[3] === 'in' || b[3] === 'leave') && b[1] < WL + 1.5) out.lowFly++; if ((b[3] === 'under' || b[3] === 'sit') && !G.waterAtXZ(b[0], b[2])) out.dryDive++; }
        out.maxFall = Math.max(out.maxFall, f); out.last = o; }
      const o = G.gnt361; out.T = out.last && out.last.T; out.dives = o.dives; out.splashes = o.splashes; out.chron = o.chron; out.end = o.st; delete out.last; return out; });
    console.log('SCENE', JSON.stringify(R));
    console.log('scene runs and ends', R.r === 1 && R.end === 'off' && R.T > 36 && R.T < 60 ? 'OK' : 'FAIL');
    console.log('shoal at sea', R.shoalSea ? 'OK' : 'FAIL');
    console.log('dives', R.dives >= 10 && R.splashes === R.dives && R.maxFall <= 2 && R.chron ? 'OK' : 'FAIL', R.dives, R.splashes, R.maxFall);
    console.log('dives into water', R.dryDive === 0 ? 'OK' : 'FAIL', R.dryDive);
    console.log('flight height', R.lowFly === 0 && R.minCirc > 3 && R.maxCirc < 4.1 ? 'OK' : 'FAIL', R.lowFly, R.minCirc, R.maxCirc);
    // natural scenes while the view stays at the island
    const N = await g(() => { const G = window.__game, n0 = G.gnt361.n; for (let q = 0; q < 3000; q++) G.gntStep(.05); return G.gnt361.n - n0; }); console.log('natural', N >= 1 ? 'OK' : 'FAIL', N);
    // close-ups: circling over the shoal (from the island), a bird mid-dive and the splash (from the sea side)
    const S = await g(() => { const G = window.__game; G.gntHold(false); let k = 0; while (G.gnt361.st !== 'off' && k++ < 90) G.gntStep(1); const r = G.gntNow(); G.gntHold(true); G.gntStep(5.2); return Object.assign(G.gnt361, { r }); });
    const C = [61.4, 92], yawFrom = (x, z) => Math.atan2(C[0] - x, C[1] - z);
    await aim(S.P[0], 3.5, S.P[1], 11, .42, yawFrom(S.P[0], S.P[1])); await page.waitForTimeout(1500); await hideUI();
    console.log('shot circle', JSON.stringify((await g(() => window.__game.gnt361)).birds)); await page.screenshot({ path: SP + 'life361-circle.png' });
    const D = await g(() => { const G = window.__game, o = G.gnt361; let k = o.birds.findIndex(b => b[3] === 'circ'); if (k < 0) return { k }; const r = G.gntDive(k); G.gntStep(.75); return { k, r, o: G.gnt361 }; });
    console.log('dive forced', D.r === 1 && D.o.birds[D.k][3] === 'fall' ? 'OK' : 'FAIL', JSON.stringify(D.o && D.o.birds[D.k]));
    if (D.r === 1) { const b = D.o.birds[D.k]; await aim(b[0], b[1] - .3, b[2], 7, .35, yawFrom(b[0], b[2]) + Math.PI); await page.waitForTimeout(1500); await hideUI(); await page.screenshot({ path: SP + 'life361-dive.png' });
      const W = await g(k => { const G = window.__game; for (let q = 0; q < 40 && G.gnt361.birds[k][3] !== 'under'; q++) G.gntStep(.05); G.gntStep(.25); return G.gnt361.birds[k]; }, D.k);
      console.log('splash', W[3] === 'under' ? 'OK' : 'FAIL', JSON.stringify(W)); await aim(W[0], 1.25, W[2], 6, .4, yawFrom(W[0], W[2]) + Math.PI); await page.waitForTimeout(1500); await hideUI(); await page.screenshot({ path: SP + 'life361-splash.png' }); }
    await g(() => window.__game.gntHold(false));
    console.log('help count', await g(() => document.body.innerHTML.includes('406 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
