// v376: manta rays off the southern shores leap out of the sea one after another, some flipping over, and slap back down.
// Stepped with mntHold/mntStep/mntSim.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life376', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const home = (yaw) => g(y => { const G = window.__game; Object.assign(G.cam, { tx: 52, tz: 80, dist: 24, pitch: .6, yaw: y || 0 }); G.applyCam(); }, yaw);
    await home(0);
    console.log('closed lands', await g(() => window.__game.mntNow()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    const runs = [];
    for (const yaw of [0, 1, -1, 2]) {
      await home(yaw);
      const r = await g(() => { const G = window.__game; let s = G.mntNow(); for (let k = 0; k < 4 && s !== 1; k++) s = G.mntNow(); if (s !== 1) return { s }; G.mntHold(true); const a = G.mntNow ? G.mnt376 : null, out = { s, P: a.P, starts: a.starts, flipPlan: a.flipPlan, end: a.end };
        let maxAir = 0, maxDrops = 0; for (let q = 0; q < 300 && G.mnt376.st === 'on'; q++) { G.mntStep(.05); const b = G.mnt376; maxAir = Math.max(maxAir, b.air); maxDrops = Math.max(maxDrops, b.drops); }
        const c = G.mnt376; Object.assign(out, { st: c.st, T: c.T, leaps: c.leaps, flips: c.flips, splash: c.splash, maxH: c.maxH, dry: c.dry, maxAir, maxDrops }); G.mntHold(false); return out; });
      runs.push(r); console.log('RUN', yaw, JSON.stringify(r));
    }
    const ok = runs.filter(r => r.s === 1);
    console.log('starts in the southern sea', ok.length >= 3 ? 'OK' : 'FAIL', ok.length);
    console.log('three rays leap and splash', ok.every(r => r.leaps === 3 && r.splash === 3 && r.maxDrops >= 8 && r.st === 'off') ? 'OK' : 'FAIL');
    console.log('leaps are high and over the sea', ok.every(r => r.maxH > .55 && r.maxH < 1.05 && r.dry === 0) ? 'OK' : 'FAIL');
    console.log('one after another', ok.every(r => r.maxAir <= 2 && r.starts[1] >= 1.2 && r.starts[2] - r.starts[1] >= 1.4) ? 'OK' : 'FAIL');
    console.log('some flip over', ok.reduce((a, r) => a + r.flips, 0) >= 2 && ok.every(r => r.flips === r.flipPlan) ? 'OK' : 'FAIL');
    await home(0); const N = await g(() => { const G = window.__game, n0 = G.mnt376.n; G.mntSim(120); const a = G.mnt376; return { n: a.n - n0, chron: a.chron }; });
    console.log('starts by itself', N.n >= 1 && N.chron ? 'OK' : 'FAIL', JSON.stringify(N));
    await g(() => { const G = window.__game; G.mntSim(15); G.setEve(1); }); await page.waitForTimeout(1500);
    const X = await g(() => { const G = window.__game, ev = G.eve; G.mntSim(15); const n0 = G.mnt376.n; G.mntSim(120); const n1 = G.mnt376.n; G.setEve(0); G.mntSim(15); Object.assign(G.cam, { tx: 30, tz: 40 }); G.applyCam(); const n2 = G.mnt376.n; G.mntSim(120); return { ev: +ev.toFixed(2), night: n1 - n0, far: G.mnt376.n - n2 }; });
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    console.log('not at night or in the north', X.ev > .85 && X.night === 0 && X.far === 0 ? 'OK' : 'FAIL', JSON.stringify(X));
    // shots: a ray at the top of its leap, a flip in the middle, and the splash
    await home(0); await g(() => { const G = window.__game; for (let k = 0; k < 6 && G.mntNow() !== 1; k++); G.mntHold(true); });
    for (const [name, T, dd, pt] of [['top', 1.1, 4, .3], ['next', 2.6, 4, .3], ['splash', 1.75, 10, .5]]) {
      const q = await g(T => { const G = window.__game, a = G.mnt376; let t0 = a.T; if (T < t0) { G.mntNow(); G.mntHold(true); t0 = 0; } G.mntStep(T - t0); return G.mnt376; }, T);
      const p = q.fp || [q.P[0], q.wl, q.P[1]];
      await aim(p[0], p[1], p[2], Math.max(9, (p[1] - 1.2) / Math.sin(pt) + dd), pt, q.h + Math.PI - .7); await page.waitForTimeout(1200); await hideUI();
      const r = await g(() => window.__game.mnt376); console.log('shot', name, JSON.stringify({ T: r.T, air: r.air, drops: r.drops, fp: r.fp }));
      await page.screenshot({ path: SP + 'life376-' + name + '.png' });
    }
    await g(() => window.__game.mntHold(false));
    console.log('help count', await g(() => document.body.innerHTML.includes('421 запись')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
