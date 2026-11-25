// v138: kids bake potatoes in a small fire on a lawn in autumn: poke the fire, rake a potato out, toss it hand to hand, eat it.
// Forced with bakeNow(); DPR=2 close-ups cropped around the fire (scr from the getter); a dusk shot for the glow; then the fire dies.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life138-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '137'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.bake138)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v138-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v138-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); console.log(nm, n, JSON.stringify(R)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(2.3); G.setEve(0); G.weather('clear', 999); if (G.windSet) G.windSet(1, .3); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      const ok = await g(() => window.__game.bakeNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R));
      await until(() => window.__game.bake138.kids >= 2 && window.__game.bake138.lit > 5.5, 90000); R = await S();
      const c = R.cell, cx = c % 70 + .5, cz = Math.floor(c / 70) + .5; await lookAt(cx, cz, 7, .6, .55); await page.waitForTimeout(600); await shot('bake1');
      for (let k = 2; k <= 8; k++) { await page.waitForTimeout(900); await shot('bake' + k); }
      await lookAt(cx, cz, 7, 2.6, .5); await page.waitForTimeout(800); await shot('side1'); await page.waitForTimeout(1300); await shot('side2');
      await g(() => window.__game.setEve(.55)); await page.waitForTimeout(1500); await shot('dusk');
      await g(() => { window.__game.setEve(0); window.__game.setSeason(1.3); }); // summer: the kids go home and the fire dies down
      await until(() => window.__game.bake138.end > 1, 90000); await shot('dying');
      await until(() => window.__game.bake138.cell < 0, 120000); R = await S(); console.log(nm, 'after', JSON.stringify(R));
      console.log(nm, 'nextOk', await g(() => window.__game.bakeNow()), 'kidsLeft', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/картошк[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('bake138')));
    }); await pg.close(); }
};
