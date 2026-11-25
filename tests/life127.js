// v127: in rain residents near the view open coloured umbrellas tilted into the wind and fold them when it stops.
// Rain forced with weather('rain'); DPR=2 close-ups cropped around the nearest resident with an umbrella.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life127-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '117'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.umbrella127)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v127-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v127-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(2.3); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      await lookAt(11, 15, 14, .6, .6); await g(() => window.__game.weather('rain', 999));
      await until(() => window.__game.umbrella127.open >= 3, 120000); await page.waitForTimeout(1000); R = await S(); console.log(nm, 'rain', JSON.stringify(R));
      await page.screenshot({ path: SP + 'v127-' + nm + '-wide.png' });
      if (R.pos) { await lookAt(R.pos[0], R.pos[1], 9, .6, .5); await page.waitForTimeout(300); R = await shot('near'); console.log(nm, 'near', JSON.stringify(R)); }
      if (R.pos) { await lookAt(R.pos[0], R.pos[1], 9, 2.5, .5); await page.waitForTimeout(300); R = await shot('near2'); }
      await g(() => window.__game.weather('clear', 999));
      await until(() => window.__game.umbrella127.tracked === 0, 120000); R = await S(); console.log(nm, 'clear', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/зонтики[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('umbrella127')));
    }); await pg.close(); }
};
