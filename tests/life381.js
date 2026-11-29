// v381: feather grass on a meadow of the Far land: silver waves run over it with every gust.
// Stepped with kvlSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life381', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (x, z, d) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: .7, yaw: 0 }); G.applyCam(); }, [x, z, d || 20]);
    await view(28, 87.6);
    console.log('closed lands', await g(() => window.__game.kvlSite()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    let home = null;
    for (const v of [[28, 87.6], [32, 89], [20, 90], [40, 87]]) {
      await view(v[0], v[1]); const r = await g(() => { const G = window.__game, s = G.kvlSite(); return { s, C: G.kvl381.C, n: G.kvl381.n }; });
      console.log('SITE', JSON.stringify(v), JSON.stringify(r)); if (r.s === 1 && !home) home = v;
    }
    console.log('finds a meadow', home ? 'OK' : 'FAIL');
    if (!home) return;
    await view(home[0], home[1]); await g(() => window.__game.kvlSite());
    const A = await g(() => { const G = window.__game; G.kvlSim(3); return G.kvl381; });
    console.log('GROW', JSON.stringify(A));
    console.log('feather grass grows on the meadow', A.k > .9 && A.n >= 120 && A.count === A.n && A.bad === 0 && A.far <= 1.95 ? 'OK' : 'FAIL');
    const B = await g(() => { const G = window.__game; G.kvlGust(); G.kvlSim(1.2); const a = G.kvl381; G.kvlSim(2); G.kvlSim(.8); const b = G.kvl381; return { front: a.front, mid: a.maxG, after: b.maxG, gone: b.front }; });
    console.log('GUST', JSON.stringify(B));
    console.log('a gust runs over it as a silver wave', B.mid > .8 && B.after < .25 ? 'OK' : 'FAIL');
    const C = await g(() => { const G = window.__game, n0 = G.kvl381.gusts; G.kvlSim(30); return { gusts: G.kvl381.gusts - n0, chron: G.kvl381.chron }; });
    console.log('gusts come by themselves', C.gusts >= 4 && C.chron ? 'OK' : 'FAIL', JSON.stringify(C));
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40 }); G.applyCam(); G.kvlSim(3); return G.kvl381; });
    console.log('gone in the north', N.k === 0 && N.count === 0 ? 'OK' : 'FAIL');
    await view(home[0], home[1]); await g(() => { const G = window.__game; G.kvlSim(3); G.setEve(1); }); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game, ev = G.eve; G.kvlSim(3); return { ev: +ev.toFixed(2), k: G.kvl381.k }; });
    console.log('not at night', E.ev > .85 && E.k === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    await view(home[0], home[1]); await g(() => window.__game.kvlSim(3));
    const q0 = await g(() => window.__game.kvl381), C0 = q0.C, wa = q0.wind[0];
    for (const [name, pt, dd, yaw, gust] of [['wave', .5, 3, wa + Math.PI / 2, 1], ['wave2', .75, 4, wa + Math.PI, 1], ['still', .5, 3, wa + Math.PI / 2, 0]]) {
      const y = C0[2] * .6 + .2;
      await aim(C0[0], y, C0[1], Math.max(9, (y - 1.2) / Math.sin(pt) + dd), pt, yaw); await page.waitForTimeout(600);
      await g(gs => { const G = window.__game; G.kvlSim(4); if (gs) { G.kvlGust(); G.kvlSim(1.25); } }, gust); await page.waitForTimeout(300); await hideUI();
      const r = await g(() => window.__game.kvl381); console.log('shot', name, JSON.stringify({ front: r.front, maxG: r.maxG, lean: r.lean, scr: r.scr }));
      await page.screenshot({ path: SP + 'life381-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('426 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
