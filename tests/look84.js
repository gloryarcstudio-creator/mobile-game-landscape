// v84 close-ups: the bear with cubs from the side, rearing, and the snowy den with z letters. DPR=2.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  const pg = await run('look84', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(7000);
    const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.bear84)));
    const shot = n => page.screenshot({ path: SP + 'v84-look-' + n + '.png' });
    const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 250 }).catch(() => console.log('timeout', cond.toString().slice(6, 90)));
    await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.2); G.setEve(0); G.weather('clear', 999); });
    await lookAt(15, 35, 26, .4, .6); await page.waitForTimeout(2500); await g(() => window.__game.bearNow());
    await until(() => window.__game.bear84.vis > .9); await page.waitForTimeout(6000);
    let R = await S(); await lookAt(R.at[0], R.at[1], 5, .4, .5); await page.waitForTimeout(150); R = await S(); await lookAt(R.at[0], R.at[1], 5, .4, .5); console.log('walk', JSON.stringify(R)); await shot('walk');
    await until(() => ['walk', 'sniff'].includes(window.__game.bear84.st)); await g(() => window.__game.bearRear()); await until(() => window.__game.bear84.rear > .9); R = await S();
    await lookAt(R.at[0], R.at[1], 5, .4, .5); console.log('rear', JSON.stringify(R)); await shot('rear');
    await g(() => { window.__game.setSeason(3.5); window.__game.bearNow(); }); await until(() => window.__game.bear84.st === 'den'); R = await S();
    await lookAt(R.den[0] + .5, R.den[1] + .5, 5, .4, .5); await page.waitForTimeout(2500); console.log('den', JSON.stringify(R)); await shot('den');
  }); await pg.close();
};
