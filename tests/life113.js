// v113 (default camera: the lark starts on the camera side of the view so it stays on screen): a skylark rises from the meadow near the view, hangs high and sings, then drops into the grass. Forced with larkNow().
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life113-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '113'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.lark113)));
      const shot = n => page.screenshot({ path: SP + 'v113-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.6); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      const ok = await g(() => window.__game.larkNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.lark113.y > 1.2); R = await S(); console.log(nm, 'up', JSON.stringify(R)); await shot('up');
      await until(() => window.__game.lark113.st === 'hang'); R = await S(); console.log(nm, 'hang', JSON.stringify(R)); console.log(nm, 'on screen at', JSON.stringify(R.scr)); await shot('hang');
      await until(() => window.__game.lark113.st === 'down', 180000); await page.waitForTimeout(600); R = await S(); console.log(nm, 'down', JSON.stringify(R)); await shot('down');
      await until(() => !window.__game.lark113.on); R = await S(); console.log(nm, 'done', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/жаворонок[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('lark113')));
    }); await pg.close(); }
};
