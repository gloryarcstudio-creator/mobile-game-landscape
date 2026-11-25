// v118: an otter floats on its back at a low bank, dives, comes up with a fish, eats it on the bank, swims away. Forced with otterNow().
// DPR=2 close-ups cropped around the otter (scr = screen position from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life118-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '117'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.otter118)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v118-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v118-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      const ok = await g(() => window.__game.otterNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await page.waitForTimeout(800); R = await S(); await lookAt(R.pos[0], R.pos[2], 9, .6, .45); await until(() => window.__game.otter118.u > 3, 30000); await shot('float');
      await lookAt(R.pos[0], R.pos[2], 9, 2.2, .45); await page.waitForTimeout(300); await shot('float2');
      await until(() => window.__game.otter118.st === 'up'); R = await S(); console.log(nm, 'up', JSON.stringify(R)); await lookAt(R.pos[0], R.pos[2], 9, 1.2, .45); await page.waitForTimeout(150); await shot('up');
      await until(() => window.__game.otter118.st === 'eat' && window.__game.otter118.u > 2); R = await S(); console.log(nm, 'eat', JSON.stringify(R)); await lookAt(R.pos[0], R.pos[2], 9, .6, .4); await page.waitForTimeout(150); await shot('eat');
      await lookAt(R.pos[0], R.pos[2], 9, 2.4, .4); await page.waitForTimeout(150); await shot('eat2');
      await until(() => window.__game.otter118.st === 'away' && window.__game.otter118.u > 1.5); R = await S(); console.log(nm, 'away', JSON.stringify(R)); await lookAt(R.pos[0], R.pos[2], 9, 1.2, .45); await page.waitForTimeout(150); await shot('away');
      await until(() => !window.__game.otter118.on); R = await S(); console.log(nm, 'gone', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/выдра[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('otter118')));
    }); await pg.close(); }
};
