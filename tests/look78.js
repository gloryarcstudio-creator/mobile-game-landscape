// v78 close-ups from above: the beaver gnawing (chips) and carrying a branch home.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  const pg = await run('look78', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(7000);
    const g = (f, a) => page.evaluate(f, a), S = () => g(() => JSON.stringify(window.__game.beaver78));
    const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 250 }).catch(() => console.log('timeout', cond.toString().slice(6, 90)));
    await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); });
    await page.waitForTimeout(1500); await g(() => window.__game.beaverNow());
    await until(() => window.__game.beaver78.st === 'gnaw'); const G1 = JSON.parse(await S()).g; await lookAt(G1[0], G1[1], 8, .4, .8); await page.waitForTimeout(1200); console.log('gnaw', await S()); await page.screenshot({ path: SP + 'v78-look-gnaw.png' });
    await until(() => window.__game.beaver78.st === 'back'); await page.waitForTimeout(1200); const A = JSON.parse(await S()).at; await lookAt(A[0], A[1], 8, .4, .8); await page.waitForTimeout(300); console.log('carry', await S()); await page.screenshot({ path: SP + 'v78-look-carry.png' });
  }); await pg.close();
};
