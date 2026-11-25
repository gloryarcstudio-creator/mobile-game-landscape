// v123: an ermine pops out of the snow near the view, bounds about, stands up to look and dives back. Forced with ermineNow().
// DPR=2 close-ups cropped around the ermine (scr = screen position from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life123-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '117'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.ermine123)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v123-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v123-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.5); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      await page.waitForTimeout(2500); const ok = await g(() => window.__game.ermineNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await lookAt(R.pos[0], R.pos[2], 9, .6, .5); await until(() => window.__game.ermine123.st === 'look' && window.__game.ermine123.u > .5); await shot('look');
      await lookAt(R.pos[0], R.pos[2], 9, 2.2, .5); await page.waitForTimeout(100); await shot('look2');
      await until(() => window.__game.ermine123.st === 'dash' && window.__game.ermine123.u > .15); R = await S(); console.log(nm, 'dash', JSON.stringify(R)); await shot('dash');
      await until(() => window.__game.ermine123.st === 'look' && window.__game.ermine123.looks >= 2 && window.__game.ermine123.u > .5); R = await S(); console.log(nm, 'look2', JSON.stringify(R)); await lookAt(R.pos[0], R.pos[2], 9, 1.2, .5); await page.waitForTimeout(100); await shot('look3');
      await until(() => window.__game.ermine123.st === 'dive', 60000); R = await S(); console.log(nm, 'dive', JSON.stringify(R)); await shot('dive');
      await until(() => !window.__game.ermine123.on, 30000); R = await S(); console.log(nm, 'gone', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/горностай[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('ermine123')));
    }); await pg.close(); }
};
