// v223: titmice on a mitten. In winter a resident holds out a red mitten with seeds by a tree near the view; great tits take turns
// flying down, take a seed and fly back. Forced with titsNow().
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life223-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '223'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.tits223)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v223-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v223-' + nm + '-' + n + '.json', JSON.stringify(p || R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.3); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; for (const [cx, cz, cy] of [[16, 16, .6], [21, 28, .6], [28, 22, .6], [12, 20, .6], [10, 24, 2.2], [20, 14, .6], [30, 36, .6], [15, 35, .6]]) {
        await lookAt(cx, cz, 14, cy, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.titsNow()); console.log(nm, 'try', cx, cz, cy, ok, JSON.stringify((await S()).dbg)); if (ok === 1) { yaw = cy; break; } }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await until(() => window.__game.tits223.st === 'offer', 150000); R = await S(); await lookY(R.hand[0], R.hand[1], R.hand[2], 9, yaw, .45); await page.waitForTimeout(800); await shot('offer');
      await until(() => window.__game.tits223.birds.includes('to'), 60000); await page.waitForTimeout(1500); await shot('fly', null);
      await until(() => window.__game.tits223.birds.includes('hand'), 60000); await page.waitForTimeout(300); await shot('hand');
      await until(() => window.__game.tits223.birds.includes('hand') && window.__game.tits223.seeds <= 4, 150000); R = await S(); await lookY(R.hand[0], R.hand[1], R.hand[2], 9, yaw - .9, .4); await page.waitForTimeout(300); await shot('side');
      await until(() => window.__game.tits223.st === 'off', 240000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[Сс]иниц[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('tits223')));
      await g(() => window.__game.setSeason(.5)); await page.waitForTimeout(500); console.log(nm, 'spring', JSON.stringify(await S()));
    }); await pg.close(); }
};
