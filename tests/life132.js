// v132: black grouse lek on a lawn at the forest edge: males display, bubble, jump and spar; hens peck; all fly off. Forced with grouseNow().
// DPR=2 close-ups cropped around the lek centre (scr from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life132-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '131'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.grouse132)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v132-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v132-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); console.log(nm, n, JSON.stringify(R)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(0.3); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      await lookAt(26, 31, 14, .6, .5); await page.waitForTimeout(600); // the old save's village has no open lawn; the forest lawns lie south of it
      const ok = await g(() => window.__game.grouseNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      const [cx, cz] = R.centre; await lookAt(cx, cz, 9, 2.6, .45);
      await until(() => window.__game.grouse132.t > 1.6, 20000); await shot('in');
      await until(() => window.__game.grouse132.t > 7, 30000); await shot('lek1');
      await lookAt(cx, cz, 9, 3.6, .4); await page.waitForTimeout(400); await shot("lek2");
      await lookAt(cx, cz, 9, 4.4, .55); await page.waitForTimeout(400); await shot('lek3');
      await lookAt(cx, cz, 9, 2.6, .45);
      await until(() => window.__game.grouse132.s.includes('spar'), 60000); await shot('spar');
      await until(() => window.__game.grouse132.s.includes('jump'), 60000); await shot('jump');
      await until(() => window.__game.grouse132.t > 30, 60000); await shot('lek4');
      await g(() => window.__game.grouseOut()); await page.waitForTimeout(900); await shot('out');
      await until(() => window.__game.grouse132.st === 'off', 30000); R = await S(); console.log(nm, 'gone', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/тетерев[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('grouse132')));
    }); await pg.close(); }
};
