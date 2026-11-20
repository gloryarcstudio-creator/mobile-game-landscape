// v71 close-ups (use DPR=2): the terem ruin, the restored terem by day and in the evening, the wisent herd, the dancing cranes
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  const pg = await run('look71', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(8000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet', 'ship', 'toast']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.body.classList.add('photo'); });
    const look = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; if (yaw != null) G.cam.yaw = yaw; if (pitch != null) G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    const shot = n => page.screenshot({ path: SP + 'v71-look-' + n + '.png' });
    const L = () => g(() => window.__game.life71);
    await g(() => { const G = window.__game; G.setSeason(0.4); G.setEve(0); G.weather('clear', 999); G.revealLand(4, true); G.give(200, 200, 200, 200); }); await page.waitForTimeout(1500);
    const t = (await L()).terem; const tx = t.i + 1, tz = t.j + 1;
    await hide(); await look(tx, tz, 9, .55, .42); await page.waitForTimeout(2500); await shot('ruin');
    const m = (await g(() => window.__game.landBridge(4))).match(/at (\d+),(\d+)->(\d+),(\d+)/); if (m) await g(a => window.__game.bridgeTo(...a), m.slice(1).map(Number));
    await g(() => { window.__game.restore('terem'); window.__game.finishB('terem'); window.__game.sim(1); window.__game.festEnd(); }); await page.waitForTimeout(1500);
    await hide(); await look(tx, tz, 9, .55, .42); await page.waitForTimeout(2500); await shot('terem');
    await look(tx, tz, 9, -.7, .36); await page.waitForTimeout(1500); await shot('terem2');
    await look(tx, tz, 9, 2.6, .42); await page.waitForTimeout(1500); await shot('terem-back');
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(2500); await look(tx, tz, 9, .55, .42); await page.waitForTimeout(1500); await shot('terem-eve');
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    // wisent
    await look(30, 54, 20, .3, .6); await page.waitForTimeout(4000); let li = await L();
    if (li.xz.length) { const [x, z] = li.xz[0]; await look(x, z, 9, .9, .38); await page.waitForTimeout(2500); await shot('bison'); await look(x, z, 9, 2.4, .3); await page.waitForTimeout(1500); await shot('bison2'); }
    // cranes
    await look(50.5, 52.6, 14, .4, .5); await page.waitForTimeout(3500); li = await L(); console.log('cranes', JSON.stringify(li.cxz), li.crnK);
    if (li.cxz.length) { const [x, z] = li.cxz[0]; await look(x, z, 9, .6, .32); await page.waitForTimeout(2000); await shot('cranes'); await g(() => window.__game.craneDance()); await page.waitForTimeout(1300); await shot('cranes-dance'); await page.waitForTimeout(700); await shot('cranes-dance2'); console.log('dance', JSON.stringify(await L())); }
  }); await pg.close();
};
