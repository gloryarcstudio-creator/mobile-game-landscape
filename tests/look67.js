// v67 close-ups (DPR=2): the shipyard from two sides, its ship at sea, the clouds lifting and the three new lands
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname,'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const pg = await run('look67', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.body.classList.add('photo'); });
    const look = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; if (yaw != null) G.cam.yaw = yaw; if (pitch != null) G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    const shot = n => page.screenshot({ path: SP + 'look67-' + n + '.png' });
    await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.give(60, 60, 60, 90); });
    const ok = await g(() => window.__game.buildAt('shipyard', 20, 12)); for (let k = 0; k < 8; k++) await g(() => window.__game.sim(5)); await g(() => window.__game.finishB('shipyard')); await g(() => window.__game.sim(2));
    await hide(); await page.waitForTimeout(1500);
    for (const [n, yaw, pitch] of [['yard-a', .5, .8], ['yard-b', 2.4, .7], ['yard-c', -1.2, .9]]) { await look(21, 13, 9.5, yaw, pitch); await page.waitForTimeout(1000); await shot(n); }
    await g(() => window.__game.voyStart(2)); await g(() => window.__game.voySim(9)); let v = await g(() => window.__game.voy); let xz = v.split(' at ')[1].split(',').map(Number);
    await look(xz[0], xz[1], 9, 1.0, .55); await page.waitForTimeout(900); await shot('ship-a');
    await g(() => window.__game.voySim(14)); v = await g(() => window.__game.voy); xz = v.split(' at ')[1].split(',').map(Number); await look(xz[0], xz[1], 9, -0.4, .5); await page.waitForTimeout(900); await shot('ship-b');
    for (let q = 0; q < 40; q++) { await g(() => window.__game.voySim(2)); if ((await g(() => window.__game.voy)).startsWith('land')) break; }
    await look(60, 12, 30, .5, .86); for (const t of [1, 4, 9]) { await page.waitForTimeout(t === 1 ? 1000 : 3000); await shot('lift-' + t); }
    await g(() => { window.__game.revealLand(1); window.__game.revealLand(3); }); await page.waitForTimeout(16000);
    await look(14, 33, 14, .5, .8); await page.waitForTimeout(900); await shot('south-w');
    await look(26, 34, 14, .3, .8); await page.waitForTimeout(900); await shot('south-lake');
    await look(61, 11, 15, .5, .75); await page.waitForTimeout(900); await shot('mount');
    await look(59, 33, 14, .5, .8); await page.waitForTimeout(900); await shot('forest');
  }); await pg.close();
};
