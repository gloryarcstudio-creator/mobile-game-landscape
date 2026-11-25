// v135: late autumn, a resident lights a raked leaf heap; a flame flickers, then the heap smoulders and smokes downwind. Forced with leafSmokeNow().
// DPR=2 close-ups cropped around the heap (scr from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life135-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '134'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.leafsmoke135)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v135-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v135-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); console.log(nm, n, JSON.stringify(R)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(2.5); G.setEve(0); G.weather('clear', 999); G.windSet(1.0, .45); });
      let ok = 0; for (let k = 0; k < 60 && !ok; k++) { await page.waitForTimeout(2000); ok = await g(() => window.__game.leafSmokeNow()); }
      let R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      const [px, pz] = R.pos; await lookAt(px, pz, 9, .6, .5);
      await until(() => window.__game.leafsmoke135.st === 'light' && window.__game.leafsmoke135.e > 1.2, 90000); await shot('light');
      await until(() => window.__game.leafsmoke135.st === 'burn' && window.__game.leafsmoke135.e > 3, 30000); await shot('flame');
      await lookAt(px, pz, 9, 2.4, .4); await until(() => window.__game.leafsmoke135.e > 6, 30000); await shot('flame2');
      await lookAt(px, pz, 11, .6, .45); await until(() => window.__game.leafsmoke135.e > 18, 60000); await shot('smoke');
      await g(() => window.__game.setEve(.55)); await until(() => window.__game.leafsmoke135.e > 26, 60000); await lookAt(px, pz, 9, 1.5, .45); await page.waitForTimeout(300); await shot('dusk');
      await until(() => window.__game.leafsmoke135.st === 'off', 240000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/листьев[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('leafsmoke135')));
    }); await pg.close(); }
};
