// v117: the nightingale sings on top of a bush near the view on late-spring evenings. Forced with nightingaleNow().
// DPR=2 close-ups cropped around the bird (scr = screen position from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life117-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '117'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.nightingale117)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v117-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v117-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.72); G.setEve(.55); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      const ok = await g(() => window.__game.nightingaleNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await page.waitForTimeout(500); R = await S(); await lookAt(R.pos[0], R.pos[2], 6, .6, .35); await page.waitForTimeout(150); await shot('fly');
      await until(() => window.__game.nightingale117.st === 'sing'); R = await S(); console.log(nm, 'perched', JSON.stringify(R));
      await lookAt(R.pos[0], R.pos[2], 4, .6, .3); await until(() => window.__game.nightingale117.throat > 0, 20000); await shot('sing');
      await lookAt(R.pos[0], R.pos[2], 4, 2.2, .3); await until(() => window.__game.nightingale117.throat > 0, 20000); await shot('sing2');
      await lookAt(R.pos[0], R.pos[2], 10, 1.2, .55); await page.waitForTimeout(200); await shot('wide');
      await until(() => window.__game.nightingale117.phrases >= 4, 40000); R = await S(); console.log(nm, 'phrases', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/соловей[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('nightingale117')));
      await g(() => window.__game.setEve(0)); await until(() => window.__game.nightingale117.st !== 'sing', 10000); R = await S(); console.log(nm, 'day', JSON.stringify(R));
      await until(() => !window.__game.nightingale117.on, 10000); R = await S(); console.log(nm, 'gone', JSON.stringify(R));
    }); await pg.close(); }
};
