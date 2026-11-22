// v88 close-ups: the blizzard from the usual distance and in portrait.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]]) {
    const pg = await run('look88-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.5); G.setEve(0); G.cam.tx = 20; G.cam.tz = 14; G.cam.dist = 20; G.cam.yaw = .4; G.cam.pitch = .5; G.applyCam(); G.blizzardNow(); G.weather('rain', 999); });
      await page.waitForFunction(() => window.__game.blizzard88.k > .9, null, { timeout: 150000, polling: 500 }).catch(() => console.log('timeout'));
      console.log(nm, JSON.stringify(await g(() => window.__game.blizzard88))); await page.screenshot({ path: SP + 'v88-look-' + nm + '.png' });
    }); await pg.close(); }
};
