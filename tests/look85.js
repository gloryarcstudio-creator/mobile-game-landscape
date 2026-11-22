// v85 close-ups: swans with cygnets, the heart pose, feeding (upending), flying off. DPR=2.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  const pg = await run('look85', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(7000);
    const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.swan85)));
    const shot = n => page.screenshot({ path: SP + 'v85-look-' + n + '.png' });
    const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 250 }).catch(() => console.log('timeout', cond.toString().slice(6, 90)));
    await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.8); G.setEve(0); G.weather('clear', 999); });
    await lookAt(20, 14, 26, .4, .6); await page.waitForTimeout(2500); await g(() => window.__game.swanNow());
    await until(() => window.__game.swan85.st === 'arrive'); let R = await S(); await lookAt(R.c[0], R.c[1], 9, .4, .3); await until(() => window.__game.swan85.u > .7); await shot('fly-in');
    await until(() => window.__game.swan85.st === 'swim'); await page.waitForTimeout(9000); R = await S(); await lookAt(R.a[0], R.a[1], 9, .4, .45); console.log('swim', JSON.stringify(R)); await shot('swim');
    await g(() => window.__game.swanAct('heart')); await until(() => window.__game.swan85.ap > .28); R = await S(); await lookAt((R.a[0] + R.b[0]) / 2, (R.a[1] + R.b[1]) / 2, 9, .4, .4); console.log('heart', JSON.stringify(R)); await shot('heart');
    await until(() => window.__game.swan85.act === ''); await g(() => window.__game.swanAct('feed')); await until(() => window.__game.swan85.ap > 1); R = await S(); await lookAt(R.a[0], R.a[1], 9, .4, .45); console.log('feed', JSON.stringify(R)); await shot('feed');
    await until(() => window.__game.swan85.act === ''); await g(() => window.__game.swanLeave()); await until(() => window.__game.swan85.u > .15); R = await S(); await lookAt(R.a[0], R.a[1], 10, .4, .35); console.log('leave', JSON.stringify(R)); await shot('leave');
  }); await pg.close();
};
