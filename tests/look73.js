// v73 close-ups (use DPR=2): the boat station from the water and from the land, the boathouse, the kiosk, the boats at the jetty,
// a rowing boat from two sides, the station in winter, the catalog card (CAT=1)
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  const pg = await run('look73', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(8000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet', 'ship', 'toast']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.body.classList.add('photo'); });
    const look = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; if (yaw != null) G.cam.yaw = yaw; if (pitch != null) G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    const shot = n => page.screenshot({ path: SP + 'v73-look-' + n + '.png' });
    const BT = () => g(() => window.__game.boats73);
    await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.give(200, 200, 200, 200); }); await page.waitForTimeout(1500);
    const ys = await g(() => window.__game.spot('shipyard')); await g(ys => { const [i, j] = ys.split(',').map(Number); return window.__game.buildAt('shipyard', i, j); }, ys);
    await g(() => { window.__game.finishB('shipyard'); window.__game.sim(.5); window.__game.festEnd(); window.__game.give(200, 200, 200, 200); }); await page.waitForTimeout(800);
    if (process.env.CAT) { await g(() => { const b = [...document.querySelectorAll('button')].find(e => /Стройка/.test(e.textContent)); b && b.click(); }); await page.waitForTimeout(1200); await g(() => { const b = [...document.querySelectorAll('button')].find(e => /^Здания$/.test(e.textContent.trim())); b && b.click(); }); await page.waitForTimeout(1500);
      await g(() => { const e = [...document.querySelectorAll('#catalog *')].find(e => /Лодочная станция/.test(e.textContent) && e.children.length < 6); e && e.scrollIntoView({ block: 'center' }); }); await page.waitForTimeout(1500); await shot('catalog'); }
    await hide();
    const sp = await g(() => window.__game.spot('boats')); const [si, sj] = sp.split(',').map(Number);
    await g(([i, j]) => window.__game.buildAt('boats', i, j), [si, sj]); await g(() => { window.__game.finishB('boats'); window.__game.sim(.5); window.__game.festEnd(); }); await page.waitForTimeout(4000);
    const b = await BT(); const [X, Z] = b.xy, R = b.rot, F = [Math.sin(R), Math.cos(R)], Lx = [Math.cos(R), -Math.sin(R)]; console.log('boats at', X, Z, 'rot', R, 'spots', JSON.stringify(b.spots));
    const at = (lx, lz) => [X + Lx[0] * lx + F[0] * lz, Z + Lx[1] * lx + F[1] * lz];
    await hide(); await look(X, Z, 8, R + .45, .42); await page.waitForTimeout(2500); await shot('front');
    await look(X, Z, 8, R - .7, .36); await page.waitForTimeout(1500); await shot('front2');
    await look(X, Z, 8, R + Math.PI - .4, .45); await page.waitForTimeout(1500); await shot('back');
    let p = at(-1.05, -.9); await look(p[0], p[1], 3.6, R + .35, .22); await page.waitForTimeout(1500); await shot('boathouse');
    p = at(1.2, -1.0); await look(p[0], p[1], 3.2, R - .3, .22); await page.waitForTimeout(1500); await shot('kiosk');
    p = at(.4, 1.5); await look(p[0], p[1], 3.6, R + .6, .32); await page.waitForTimeout(1500); await shot('jetty');
    p = at(.2, -1.2); await look(p[0], p[1], 3, R + 1.3, .3); await page.waitForTimeout(1200); await shot('upturned');
    await g(() => window.__game.rowGo()); await page.waitForTimeout(1500); p = at(.4, 2.2); await look(p[0], p[1], 3.2, R + .9, .3); await page.waitForTimeout(600); await shot('backout');
    for (let q = 0; q < 6; q++) { await page.waitForTimeout(2500); const c = await BT(); if (c.st[0] === 'out' && Math.hypot(c.xz[0][0] - X, c.xz[0][1] - Z) > 3.4) break; }
    let c = await BT(); let [x, z] = c.xz[0]; console.log('boat 0', c.st[0], x, z, 'oar', JSON.stringify(c.oar[0]));
    await look(x, z, 2.6, c.brot[0] + 1.57, .3); await page.waitForTimeout(400); await shot('row-side'); await page.waitForTimeout(500); await shot('row-side2');
    c = await BT(); [x, z] = c.xz[0]; await look(x, z, 2.6, c.brot[0] + Math.PI, .45); await page.waitForTimeout(400); await shot('row-back');
    c = await BT(); [x, z] = c.xz[0]; await look(x, z, 2.6, c.brot[0] + .2, .5); await page.waitForTimeout(400); await shot('row-front');
    await g(() => window.__game.setSeason(3.4)); await page.waitForTimeout(4000); await look(X, Z, 8, R + .45, .42); await page.waitForTimeout(1500); await shot('winter');
  }); await pg.close();
};
