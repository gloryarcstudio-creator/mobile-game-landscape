// v107: Epiphany bathing: a cross-shaped hole in the ice of a pond near the view; residents dip three times, one after another.
// Forced with epiphNow(); DPR=2 close-ups of the walk on the ice, a dip with a splash and the steam afterwards.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life107-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '107'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.epiph107)));
      const shot = n => page.screenshot({ path: SP + 'v107-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.45); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(6000); let R = await S(); console.log(nm, 'winter', JSON.stringify(R)); if (!R.ready || !R.ponds) return;
      let ok = await g(() => window.__game.epiphNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await lookAt(R.hole[0], R.hole[1], 9, .7, .42); await page.waitForTimeout(500); await shot('hole');
      await until(() => window.__game.epiph107.cur && window.__game.epiph107.cur[0] > 1, 120000); R = await S(); console.log(nm, 'walk', JSON.stringify(R)); await shot('walk');
      await until(() => window.__game.epiph107.dips >= 1); R = await S(); console.log(nm, 'dip', JSON.stringify(R)); await shot('dip');
      await until(() => window.__game.epiph107.cur && window.__game.epiph107.cur[0] > 7); R = await S(); console.log(nm, 'steam', JSON.stringify(R)); await shot('steam');
      await until(() => !window.__game.epiph107.on, 180000); R = await S(); console.log(nm, 'end', JSON.stringify(R)); await shot('end');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/прорубь[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('epiph107')));
    }); await pg.close(); }
};
