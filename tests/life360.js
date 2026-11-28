// v360: summer broods: ducklings, lambs, goldeneye chicks and the grebes' dance now also come in early summer
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life360', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const cam = (tx, tz, dist, pitch, yaw) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, [tx, tz, dist, pitch, yaw || 0]);
    const save = fs.readFileSync(require('path').join(__dirname, 'latesave70.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    await g(() => { const G = window.__game; G.setSeason(1.2); G.setEve(0); G.weather('clear', 999); });
    await page.waitForTimeout(1500);
    const E = await g(() => window.__game.summer360); console.log('EARLY', JSON.stringify(E));
    console.log('early summer', E.season === 1 && E.duck && E.lamb && E.grebe && E.ggl ? 'OK' : 'FAIL');
    await g(() => window.__game.setSeason(1.7)); await page.waitForTimeout(1500);
    const L = await g(() => window.__game.summer360); console.log('LATE', JSON.stringify(L));
    console.log('late summer', L.season === 1 && !L.duck && !L.lamb && !L.grebe && !L.ggl ? 'OK' : 'FAIL');
    await g(() => window.__game.setSeason(1.2));
    // ducklings follow the duck again (ducks may need a while to settle on the water)
    let E2 = E; for (let q = 0; q < 20 && !E2.ducks; q++) { await page.waitForTimeout(1000); E2 = await g(() => window.__game.summer360); }
    if (E2.ducks) { await cam(E2.duckXZ[0], E2.duckXZ[1], 9, .6, .7); await page.waitForTimeout(400); }
    if (E2.ducks) { await page.waitForTimeout(5000); await hideUI(); const D = await g(() => window.__game.summer360);
      console.log('ducklings', D.ducklings > 0 && D.dlK > .2 ? 'OK' : 'FAIL', D.ducklings, D.dlK); await cam(D.duckXZ[0], D.duckXZ[1], 7, .55, .7); await page.waitForTimeout(800); await hideUI(); await page.screenshot({ path: SP + 'life360-ducklings.png' }); }
    else console.log('ducklings', 'SKIP (no duck in this save)');
    // lambs: the scene starts in early summer and is not sent away while the summer is young; late summer ends it
    let ok = 0, R = null; for (const [cx, cz] of [[16, 16], [12, 20], [20, 14], [28, 22], [21, 28], [15, 35], [40, 30], [22, 12], [10, 24], [30, 12]]) { if (ok) break;
      await cam(cx, cz, 14, .55, .6); ok = await g(() => window.__game.lambNow()) === 1; }
    R = await g(() => window.__game.lamb184); console.log('lambs start', ok ? 'OK' : 'FAIL', R.why, R.home);
    if (ok) { await page.waitForTimeout(4000); R = await g(() => window.__game.lamb184); console.log('lambs stay in early summer', R.on && R.want && R.why === '' ? 'OK' : 'FAIL', R.why, R.sts);
      if (R.pos && R.pos[0]) await cam(R.pos[0][0], R.pos[0][1], 6, .5, .6); await page.waitForTimeout(1200); await hideUI(); await page.screenshot({ path: SP + 'life360-lambs.png' });
      await g(() => window.__game.setSeason(1.7)); for (let q = 0; q < 8; q++) { await page.waitForTimeout(500); R = await g(() => window.__game.lamb184); if (!R.on) break; }
      console.log('lambs leave in late summer (fade started)', R.why === 'want' ? 'OK' : 'FAIL', R.on, R.why); await g(() => window.__game.setSeason(1.2)); }
    console.log('rows', await g(() => { const t = document.body.innerHTML; return t.includes('В начале лета плывут цепочкой за уткой'); }) ? 'OK' : 'FAIL');
  }); await pg.close();
};
