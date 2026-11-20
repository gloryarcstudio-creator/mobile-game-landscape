// v72 close-ups (use DPR=2): the people's house by day from three sides, the flag in a breeze and in calm air, the accordion player,
// the windows at night, a festival with petals, the catalog card and the placement ghost
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  const pg = await run('look72', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(8000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet', 'ship', 'toast']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.body.classList.add('photo'); });
    const look = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; if (yaw != null) G.cam.yaw = yaw; if (pitch != null) G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    const shot = n => page.screenshot({ path: SP + 'v72-look-' + n + '.png' });
    const NH = () => g(() => window.__game.nhall72);
    await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.give(200, 200, 200, 200); }); await page.waitForTimeout(1500);
    // the catalog card
    if (process.env.CAT) { await g(() => { const b = [...document.querySelectorAll('button')].find(e => /Стройка/.test(e.textContent)); b && b.click(); }); await page.waitForTimeout(1200);
      await g(() => { const e = [...document.querySelectorAll('#catalog *')].find(e => /Народный дом/.test(e.textContent) && e.children.length < 6); e && e.scrollIntoView({ block: 'center' }); }); await page.waitForTimeout(1500); await shot('catalog'); }
    await hide();
    const sp = await g(() => window.__game.spot('nhall')); const [si, sj] = sp.split(',').map(Number);
    await g(([i, j]) => window.__game.buildAt('nhall', i, j), [si, sj]); await g(() => { window.__game.finishB('nhall'); window.__game.sim(.5); window.__game.festEnd(); window.__game.windSet(2.0, .8); }); await page.waitForTimeout(1500);
    const [X, Z] = (await NH()).xy; console.log('nhall at', X, Z);
    await hide(); await look(X, Z, 8, .5, .42); await page.waitForTimeout(2500); await shot('front');
    await look(X, Z, 8, -.6, .36); await page.waitForTimeout(1500); await shot('front2');
    await look(X, Z, 8, 2.7, .42); await page.waitForTimeout(1500); await shot('back');
    await look(X + .6, Z - .4, 4.2, .2, .22); await page.waitForTimeout(1500); await shot('porch');
    await look(X + 1.5, Z + 1, 3.4, .3, .25); await page.waitForTimeout(1200); await shot('flag');
    await g(() => window.__game.windSet(4.0, .08)); await page.waitForTimeout(1200); await shot('flag-calm');
    await g(() => { window.__game.windSet(1.2, .7); window.__game.setEve(.5); }); await page.waitForTimeout(3000);
    await look(X - 1.2, Z + .6, 2.6, .35, .2); await page.waitForTimeout(800); await shot('acc'); await page.waitForTimeout(450); await shot('acc2');
    await look(X - 1.2, Z + .6, 2.6, 1.4, .15); await page.waitForTimeout(800); await shot('acc-side');
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(2500); await look(X, Z, 9, .5, .42); await page.waitForTimeout(1500); await shot('night');
    await g(() => { window.__game.setEve(0); window.__game.fest(20); }); await page.waitForTimeout(6000); await look(X, Z + 1, 10, .4, .5); await page.waitForTimeout(1500); await shot('fest');
    await g(() => window.__game.setSeason(3.4)); await page.waitForTimeout(4000); await look(X, Z, 9, .5, .42); await page.waitForTimeout(1500); await shot('winter');
  }); await pg.close();
};
