// v368: a brown bear fishing at a little fall of the mountain brook on the Far land: it waits on the lip, lunges at leaping trout,
// sometimes catches one and eats it. Forced with brfNow()/brfLeap(catch); brfStep(sec) steps the bear and the trout together.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life368', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 14, tz: 86, dist: 20, pitch: .6, yaw: 0 }); G.applyCam(); });
    console.log('closed land', await g(() => window.__game.brfNow()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    const A = await g(() => window.__game.frt355); console.log('SPOTS', JSON.stringify(A.spots));
    const low = A.spots.filter(s => s[3] <= .7).sort((a, b) => a[1] - b[1]); const sp = low[1] || low[0]; if (!sp) { console.log('no low fall FAIL'); return; }
    const home = () => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[2], dist: 14, pitch: .7, yaw: .9 }); G.applyCam(); }, sp); await home(); await page.waitForTimeout(400);
    const r0 = await g(() => window.__game.brfNow()); const b0 = await g(() => window.__game.brf368); console.log('start', r0 === 1 ? 'OK' : 'FAIL', r0, JSON.stringify(b0));
    if (r0 !== 1) return;
    const W = await g(() => { const G = window.__game; let k = 0; while (k++ < 200 && G.brf368.st === 'in') G.brfStep(.05); return G.brf368; });
    const lipD = Math.hypot(W.pos[0] - W.lip[0], W.pos[2] - W.lip[2]);
    console.log('wades to the lip', W.st === 'fish' && lipD > .38 && lipD < .62 && Math.abs(W.pos[1] - (W.lip[1] - .22)) < .02 ? 'OK' : 'FAIL', W.st, W.walk, lipD.toFixed(3));
    // a catch: the leap is removed at e .6 and the trout is in its jaws; then it eats and waits again
    const C = await g(() => { const G = window.__game, o = { st: [], muzzle: 9 }; G.brfLeap(true); let k = 0; while (k++ < 80 && G.brf368.st !== 'eat') { G.brfStep(.05); const b = G.brf368; o.st.push(b.st[0]); if (b.leap && b.leap.mine && b.mz) { const f = G.frt355.cur; if (f) o.muzzle = Math.min(o.muzzle, Math.hypot(f.x - b.mz[0], f.y - b.mz[1], f.z - b.mz[2])); } }
      const b = G.brf368; o.catch = { st: b.st, fish: b.fish, catches: b.catches, leaps: b.leaps, chron: b.chron, pitch: b.pitch }; let n = 0; while (n++ < 200 && G.brf368.st === 'eat') G.brfStep(.05); o.after = G.brf368.st; o.eatT = n * .05; o.st = o.st.join(''); return o; });
    console.log('CATCH', JSON.stringify(C));
    console.log('catches the trout', C.catch.st === 'eat' && C.catch.fish === 1 && C.catch.catches === 1 && C.catch.leaps === 0 && C.catch.chron ? 'OK' : 'FAIL');
    console.log('fish passes close to its jaws', C.muzzle < .2 ? 'OK' : 'FAIL', C.muzzle.toFixed(3));
    console.log('eats, then waits again', C.after === 'fish' && C.eatT > 4.5 && C.eatT < 7 ? 'OK' : 'FAIL', C.after, C.eatT.toFixed(2));
    const M = await g(() => { const G = window.__game, m0 = G.brf368.misses, ok0 = G.frt355.ok; G.brfLeap(false); let k = 0; while (k++ < 60 && (G.brf368.st !== 'fish' || G.brf368.leaps)) G.brfStep(.05); return { misses: G.brf368.misses - m0, ok: G.frt355.ok - ok0, st: G.brf368.st, lunges: G.brf368.lunges }; });
    console.log('a miss lets the trout pass', M.misses === 1 && M.ok >= 1 && M.st === 'fish' ? 'OK' : 'FAIL', JSON.stringify(M));
    const N = await g(() => { const G = window.__game, b = G.brf368, c0 = b.catches, m0 = b.misses, t0 = b.tries; let k = 0; while (k++ < 2400 && G.brf368.st !== 'off') G.brfStep(.05); const e = G.brf368; return { tries: e.tries - t0, catches: e.catches - c0, misses: e.misses - m0, st: e.st, life: e.life }; });
    console.log('fishes on its own and leaves', N.catches + N.misses >= 1 && N.st === 'off' ? 'OK' : 'FAIL', JSON.stringify(N));
    const Nn = await g(() => { const G = window.__game, n0 = G.brf368.n; for (let q = 0; q < 3600; q++) { G.brfStep(.05); if (G.brf368.n > n0) break; } return G.brf368.n - n0; }); console.log('comes back by itself', Nn === 1 ? 'OK' : 'FAIL', Nn);
    // close-ups: the trout leaping at it, the bear eating
    for (const name of ['lunge', 'eat']) {
      await home(); await page.waitForTimeout(300);
      const o = await g(nm => { const G = window.__game; G.brfHold(false); G.frtHold(null); if (G.brfNow() !== 1) return { r: G.brf368.why }; let k = 0; while (k++ < 200 && G.brf368.st === 'in') G.brfStep(.05); G.brfLeap(nm === 'eat');
        if (nm === 'lunge') { while (k++ < 300 && !(G.brf368.leap && G.brf368.leap.mine && G.brf368.leap.e > .4)) G.brfStep(.05); G.frtHold(.45); G.brfHold(true); }
        else { while (k++ < 400 && G.brf368.st !== 'eat') G.brfStep(.05); G.brfStep(1.2); G.brfHold(true); }
        return G.brf368; }, name);
      if (!o.S) { console.log('shot', name, 'FAIL', o.r); continue; }
      await aim(o.S[0], o.S[1] + .3, o.S[2], (o.S[1] + .3 - 1.2) / Math.sin(.6) + 2.8, .6, .9);
      await page.waitForTimeout(1200); await hideUI(); const q = await g(() => window.__game.brf368); console.log('shot', name, JSON.stringify({ st: q.st, fish: q.fish, leap: q.leap, scr: q.scr, pitch: q.pitch }));
      await page.screenshot({ path: SP + 'life368-' + name + '.png' });
    }
    await g(() => { const G = window.__game; G.brfHold(false); G.frtHold(null); });
    console.log('help count', await g(() => document.body.innerHTML.includes('413 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
