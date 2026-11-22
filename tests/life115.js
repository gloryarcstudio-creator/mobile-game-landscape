// v115: rooks in early spring: a flock perches on tree tops near the view, caws, fetches twigs, nests grow. Forced with rookNow().
// DPR=2 close-ups cropped around the first rook (scr from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life115-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '115'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.rook115)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v115-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v115-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.15); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      const ok = await g(() => window.__game.rookNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.rook115.sit >= 3); R = await S(); console.log(nm, 'sit', JSON.stringify(R));
      await lookAt(R.pos[0], R.pos[2] - 2.5, 11, 0, .35); await page.waitForTimeout(300); await shot('sit');
      await until(() => window.__game.rook115.peck >= 1); R = await S(); console.log(nm, 'peck', JSON.stringify(R));
      await until(() => window.__game.rook115.nests.length >= 1 && window.__game.rook115.nests[0] >= .4, 150000); R = await S(); console.log(nm, 'nests', JSON.stringify(R)); await shot('nest');
      await until(() => window.__game.rook115.st === 'off', 200000); R = await S(); console.log(nm, 'done', JSON.stringify(R)); await shot('after');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/грачи[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('rook115')), 'toast', await g(() => document.getElementById('toast').textContent));
    }); await pg.close(); }
};
