// v374: pikas on the Far land carry grass to a little haystack under a rock and whistle from the rock. Stepped with pkaSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life374', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (x, z, d) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: .7, yaw: 0 }); G.applyCam(); }, [x, z, d || 20]);
    await view(28, 87.6);
    console.log('closed lands', await g(() => window.__game.pkaSite()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    let home = null;
    for (const v of [[40, 87], [28, 87.6], [15, 87.6], [8.1, 85.6], [22, 84]]) {
      await view(v[0], v[1]); const r = await g(() => { const G = window.__game, s = G.pkaSite(); return { s, a: G.pka374 }; });
      console.log('SITE', JSON.stringify(v), r.s, JSON.stringify({ R: r.a.R, rockH: r.a.rockH, G: r.a.G, H: r.a.H }));
      if (r.s === 1 && !home) home = v;
    }
    console.log('finds a rock with a meadow', home ? 'OK' : 'FAIL');
    if (!home) return;
    await view(home[0], home[1]); await g(() => window.__game.pkaSite());
    const A = await g(() => { const G = window.__game; G.pkaSim(2); const a = G.pka374, h0 = a.hay, R = a.R; let far = 0, wet = 0, other = 0, carry = 0, sit = 0;
      for (let q = 0; q < 140; q++) { G.pkaSim(.5); for (const p of G.pka374.pikas) { far = Math.max(far, Math.hypot(p.x - R[0], p.z - R[1])); if (p.wet || p.land !== 5) wet++; if (p.carry) carry++; if (p.st === 'sit') sit++; } }
      const b = G.pka374; return { k: a.k, count: a.count, h0, hay: b.hay, grown: b.grown, whistles: b.whistles, far: +far.toFixed(2), wet, carry, sit, chron: b.chron }; });
    console.log('PIKAS', JSON.stringify(A));
    console.log('pikas appear', A.k > .9 && A.count === 2 ? 'OK' : 'FAIL');
    console.log('hay grows', A.grown >= 4 && A.hay > A.h0 && A.carry > 0 ? 'OK' : 'FAIL');
    console.log('they sit and whistle', A.sit > 0 && A.whistles >= 1 ? 'OK' : 'FAIL');
    console.log('stay by the rock', A.far < 2.2 && A.wet === 0 ? 'OK' : 'FAIL');
    console.log('notebook', A.chron ? 'OK' : 'FAIL');
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40 }); G.applyCam(); G.pkaSim(3); return G.pka374; });
    console.log('gone in the north', N.k === 0 && N.count === 0 ? 'OK' : 'FAIL');
    await view(home[0], home[1]); await g(() => { const G = window.__game; G.pkaSim(3); G.setEve(1); }); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game, ev = G.eve; G.pkaSim(3); const a = G.pka374; return { ev: +ev.toFixed(2), k: a.k }; });
    console.log('not at night', E.ev > .8 && E.k === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    await view(home[0], home[1]); const B = await g(() => { const G = window.__game; G.pkaSim(3); return G.pka374; });
    const y0 = B.pikas[0].y;
    for (const [name, pt, dd, yaw, want] of [['hay', 1.0, 3, .4, 'tohay'], ['rock', .9, 3, 2.2, 'sit'], ['wide', 1.1, 7, 0, null]]) {
      if (want) await g(w => { const G = window.__game; for (let q = 0; q < 200 && !G.pka374.pikas.some(p => p.st === w); q++) G.pkaSim(.1); }, want);
      const q = await g(() => window.__game.pka374), H = q.H, y = q.pikas[0].y;
      await aim(H[0], y, H[1], (y - 1.2) / Math.sin(pt) + dd, pt, yaw); await page.waitForTimeout(1200); await hideUI();
      const r = await g(() => window.__game.pka374); console.log('shot', name, JSON.stringify({ hay: r.hay, sts: r.pikas.map(p => p.st), scr: r.scr }));
      await page.screenshot({ path: SP + 'life374-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('419 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
