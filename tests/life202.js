// v202: the red deer rut. Two stags come out of the forest onto a clearing at a forest edge in autumn, bellow, walk side by side and
// clash antlers; the loser trots off. Forced with rutNow(); DPR=2 close-ups side-on.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life202-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '202'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.rut202)));
      const shot = n => page.screenshot({ path: SP + 'v202-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const snap = async n => { const R = await S(); fs.writeFileSync(SP + 'v202-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); await shot(n); return R; };
      const until = (cond, ms, arg) => page.waitForFunction(cond, arg === undefined ? null : arg, { timeout: ms || 60000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 110)));
      const YAW = .4, look = async (d, p) => { const R = await S(); if (R.c) await lookAt(R.c[0], R.c[1], d || 5, YAW, p || .55); };
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(2.3); G.setEve(.2); G.weather('clear', 999); G.bearLeave(); });
      await lookAt(34, 28, 22, YAW, .6); await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[34, 28], [26, 34], [15, 35], [20, 26], [14, 30], [30, 20], [20, 40], [30, 40]]) for (let k = 0; k < 3 && ok !== true; k++) {
        await g(() => window.__game.bearLeave()); await lookAt(cx, cz, 22, YAW, .6); await page.waitForTimeout(400); ok = await g(() => window.__game.rutNow()); console.log(nm, 'try', cx, cz, ok); }
      if (ok !== true) return;
      R = await S(); console.log(nm, 'start', JSON.stringify(R)); await look(5.5, .55);
      await until(() => window.__game.rut202.st === 'bell', 60000); await page.waitForTimeout(600); R = await snap('bell'); console.log(nm, 'bell', JSON.stringify(R));
      await until(() => window.__game.rut202.st === 'par' || window.__game.rut202.st === 'flee', 30000); await page.waitForTimeout(2500); R = await snap('par'); console.log(nm, 'par', JSON.stringify(R));
      await until(() => window.__game.rut202.st === 'push' || window.__game.rut202.st === 'flee' || window.__game.rut202.st === 'off', 60000); await page.waitForTimeout(800); await look(4.5, .5); R = await snap('push'); console.log(nm, 'push', JSON.stringify(R));
      await page.waitForTimeout(2500); R = await snap('push2'); console.log(nm, 'push2', JSON.stringify(R));
      await until(() => window.__game.rut202.st === 'end' || window.__game.rut202.st === 'flee' || window.__game.rut202.st === 'off', 150000); await page.waitForTimeout(2500); R = await snap('end'); console.log(nm, 'end', JSON.stringify(R));
      await until(() => window.__game.rut202.st === 'off', 60000); R = await S(); console.log(nm, 'after', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/олени[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('rut202')));
      await g(() => { const G = window.__game; G.setSeason(.5); }); await page.waitForTimeout(1500); console.log(nm, 'spring', await g(() => window.__game.rutNow()));
    }); await pg.close(); }
};
