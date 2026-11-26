// v225: splashing in the shallows. On hot summer days two kids wade in at a low bank and splash each other in turn.
// Forced with splashNow() (sends up to two kids home -> play).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life225-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '225'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.splash225)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v225-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v225-' + nm + '-' + n + '.json', JSON.stringify(p || R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.45); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let n = 0; for (let k = 0; k < 12 && n < 2; k++) { n += await g(() => window.__game.splashNow()); await page.waitForTimeout(400); }
      let R = await S(); console.log(nm, 'sent', n, JSON.stringify(R)); if (!n) return;
      await until(() => window.__game.splash225.kids.filter(k => k[0] === 'play').length >= Math.min(2, window.__game.splash225.kids.length) && window.__game.splash225.kids.length > 0, 240000);
      R = await S(); console.log(nm, 'playing', JSON.stringify(R)); const yaw = R.wa + .5;
      await lookY(R.at[0], R.at[1] + .1, R.at[2], 9, yaw, .4); await page.waitForTimeout(500);
      await until(() => window.__game.splash225.drops > 6, 60000); await page.waitForTimeout(700); await shot('fling');
      await page.waitForTimeout(1800); await shot('fling2');
      await lookY(R.at[0], R.at[1] + .1, R.at[2], 9, yaw - 1.1, .45); await until(() => window.__game.splash225.drops > 6, 60000); await page.waitForTimeout(250); await shot('side');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/брызгал[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('splash225')));
      await g(() => window.__game.setSeason(2.5)); await until(() => window.__game.splash225.kids.every(k => k[0] !== 'play'), 120000); console.log(nm, 'autumn', JSON.stringify(await S()));
    }); await pg.close(); }
};
