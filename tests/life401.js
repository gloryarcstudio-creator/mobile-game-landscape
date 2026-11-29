// v401: golden trees (ipe) bloom on the Far land; petals flutter down and lie as a yellow carpet; later another group blooms.
// Stepped with ipeSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life401', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 28, tz: 87.6, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 20, p || .7]);
    await view();
    console.log('closed lands', await g(() => { const G = window.__game; return G.ipeSite() === 0 && G.ipe401.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(4000);
    await view();
    const A = await g(() => { const G = window.__game; G.ipeSite(); G.ipeSim(1); return G.ipe401; });
    console.log('SITE', JSON.stringify({ C: A.C, T: A.T, why: A.why, k: A.k, st: A.st }));
    const sep = A.T.length > 1 ? Math.min(...A.T.slice(1).map(T => Math.hypot(T.x - A.T[0].x, T.z - A.T[0].z))) : 0;
    console.log('a group of 2-3 Far land trees', A.T.length >= 2 && A.T.length <= 3 && A.k === 1 && A.st === 'away' && A.T.every(T => T.top > T.base + .8) ? 'OK' : 'FAIL', sep);
    const B = await g(() => { const G = window.__game; G.ipeReset(); G.ipeBloom(); let sts = ['bloom'], last = 'bloom', fl = 0, maxC = 0, pet = 0, mid = null;
      for (let q = 0; q < 2600; q++) { G.ipeSim(.05); const k = G.ipe401; if (k.st !== last) { sts.push(k.st); last = k.st; } fl = Math.max(fl, k.flowers); maxC = Math.max(maxC, k.carpet); pet = Math.max(pet, k.petals); if (!mid && k.st === 'full' && k.carpet >= 120) mid = k; if (k.st === 'away') break; }
      const k = G.ipe401; let far = 0; if (mid) for (const p of mid.cp) { const d = Math.min(...mid.T.map(T => Math.hypot(p[0] - T.x, p[1] - T.z))); far = Math.max(far, d); }
      return { sts: sts.join('>'), fl, n: mid && mid.T.length, maxC, pet, fallen: k.fallen, landed: k.landed, bad: k.bad, far, endF: k.flowers, endC: k.carpet, last: k.last, chron: k.chron }; });
    console.log('BLOOM', JSON.stringify(B));
    console.log('the crowns turn yellow, petals fall and make a carpet under the trees, then the bloom fades', B.sts === 'bloom>full>fade>away' && B.fl === 84 * B.n && B.maxC >= 100 && B.pet >= 3 && B.landed >= 60 && B.bad === 0 && B.far < 2.6 && B.endF === 0 && B.endC === 0 && B.chron ? 'OK' : 'FAIL');
    const R = await g(() => { const G = window.__game; const s0 = G.ipe401.sites, last = G.ipe401.last; G.ipeSim(40); const k = G.ipe401; return { sites: k.sites - s0, st: k.st, T: k.T.map(T => T.c), last, again: k.T.some(T => last.includes(T.c)) }; });
    console.log('another group blooms next', R.sites >= 1 && R.T.length >= 2 && !R.again ? 'OK' : 'FAIL', JSON.stringify(R));
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game; G.ipeSim(3); return { ev: +G.eve.toFixed(2), k: G.ipe401.k, c: G.ipe401.count }; });
    console.log('not at night', E.ev > .75 && E.k === 0 && E.c === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.ipeSim(6); return { k: G.ipe401.k, c: G.ipe401.count }; });
    console.log('none in the north', N.k === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    for (const name of ['crown', 'carpet']) {
      await view(); const o = await g(name => { const G = window.__game; G.ipeSim(4); let n = 0; while (n++ < 3000 && G.ipe401.st !== 'away') G.ipeSim(.05); if (!G.ipe401.T.length) G.ipeSim(4); G.ipeBloom(); G.ipeSim(name === 'crown' ? 9 : 45); return G.ipe401; }, name);
      const T = o.T[0], cx = o.T.reduce((s, t) => s + t.x, 0) / o.T.length, cz = o.T.reduce((s, t) => s + t.z, 0) / o.T.length;
      if (name === 'crown') await aim(cx, T.y, cz, 7, .6, .4); else await aim(T.x + Math.sin(2.2) * 1.3, T.base + .05, T.z + Math.cos(2.2) * 1.3, 5, .5, 2.2); await page.waitForTimeout(150); await hideUI();
      const q = await g(() => window.__game.ipe401); console.log('shot', name, JSON.stringify({ st: q.st, T: q.T, carpet: q.carpet, petals: q.petals, scr: q.scr }));
      await page.screenshot({ path: SP + 'life401-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('446 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
