// v380: a geyser on the rocks of the Far land: steams quietly, rumbles, then throws up a column of hot water and steam.
// Stepped with geySim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life380', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (x, z, d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: 0 }); G.applyCam(); }, [x, z, d || 20, p || .7]);
    await view(40, 87);
    console.log('closed lands', await g(() => window.__game.geySite()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    const A0 = await g(() => { const G = window.__game, s = G.geySite(); return { s, g: G.gey380 }; });
    console.log('SITE', JSON.stringify(A0));
    console.log('finds a rock vent', A0.s === 1 && A0.g.rock && A0.g.region === 5 ? 'OK' : 'FAIL');
    const BR = await g(() => { const G = window.__game, b = G.brk353.cells, S = G.gey380.S; let m = 99; for (const c of b) m = Math.min(m, Math.hypot(c[0] + .5 - S[0], c[1] + .5 - S[1])); return { n: b.length, m: +m.toFixed(2) }; });
    console.log('away from the brook and spring', BR.n === 0 || BR.m >= 3 ? 'OK' : 'FAIL', JSON.stringify(BR));
    if (A0.s !== 1) return;
    const S = A0.g.S;
    await view(40, 87); const PK = await g(() => { const G = window.__game, s = G.pkaSite(); return { s, R: G.pka374.R }; });
    console.log('pikas keep off the vent', PK.s === 1 && PK.R && Math.hypot(PK.R[0] - S[0], PK.R[1] - S[1]) > .5 ? 'OK' : 'FAIL', JSON.stringify(PK));
    await view(S[0], S[1]);
    const A = await g(() => { const G = window.__game; G.geySim(3); return G.gey380; });
    console.log('QUIET', JSON.stringify(A));
    console.log('vent appears and steams', A.k > .9 && A.ring === 1 && A.st === 'quiet' && A.steam >= 1 && A.col === 0 ? 'OK' : 'FAIL');
    const B = await g(() => { const G = window.__game; G.geyReset(); G.geyErupt(); G.geySim(1); const r = G.gey380; G.geySim(1.6); const e0 = G.gey380; G.geySim(1.5); const e = G.gey380;
      return { r: r.st, e0: e0.st, st: e.st, e: e.e, h: e.h, col: e.col, drops: e.drops, steam: e.steam, maxTop: e.maxTop, chron: e.chron, erupts: e.erupts }; });
    console.log('ERUPT', JSON.stringify(B));
    console.log('rumbles then erupts', B.r === 'rumble' && B.e0 === 'erupt' && B.st === 'erupt' && B.col === 7 && B.e > .9 ? 'OK' : 'FAIL');
    console.log('tall column, drops and steam', B.maxTop > 1.3 && B.maxTop < 2.3 && B.drops >= 15 && B.steam >= 6 && B.chron ? 'OK' : 'FAIL');
    const Q = await g(() => { const G = window.__game; G.geySim(3.6); const a = G.gey380; G.geySim(3); const b = G.gey380; return { st: a.st, col: a.col, drops: b.drops, steam: b.steam }; });
    console.log('AFTER', JSON.stringify(Q));
    console.log('settles back to quiet', Q.st === 'quiet' && Q.col === 0 && Q.drops === 0 ? 'OK' : 'FAIL');
    const C = await g(() => { const G = window.__game, n0 = G.gey380.erupts; G.geySim(60); return G.gey380.erupts - n0; });
    console.log('erupts again by itself', C >= 1 ? 'OK' : 'FAIL', C);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40 }); G.applyCam(); G.geySim(3); return G.gey380; });
    console.log('gone in the north', N.k === 0 && N.ring === 0 && N.col === 0 ? 'OK' : 'FAIL');
    await view(S[0], S[1]); await g(() => { const G = window.__game; G.geySim(3); G.setEve(1); }); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game, ev = G.eve; G.geySim(3); return { ev: +ev.toFixed(2), k: G.gey380.k }; });
    console.log('not at night', E.ev > .85 && E.k === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    await view(S[0], S[1]); await g(() => window.__game.geySim(3));
    for (const [name, pt, dd, yaw, prep] of [['quiet', .7, 4, .3, 'q'], ['erupt', .38, 9, .3, 'e'], ['erupt2', .6, 6, 2.2, 'e']]) {
      await g(p => { const G = window.__game; if (p === 'q') { G.geySite(); G.geySim(4); } else { G.geyErupt(); G.geySim(2.5 + 1.2); } }, prep);
      const y = S[2] + (prep === 'e' ? .8 : .1);
      await aim(S[0], y, S[1], Math.max(9, (y - 1.2) / Math.sin(pt) + dd), pt, yaw); await page.waitForTimeout(700); await hideUI();
      const r = await g(() => window.__game.gey380); console.log('shot', name, JSON.stringify({ st: r.st, e: r.e, col: r.col, drops: r.drops, steam: r.steam, scr: r.scr }));
      await page.screenshot({ path: SP + 'life380-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('425 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
