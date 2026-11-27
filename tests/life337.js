// v337: «Ёжик, грибы и туман летом». Mushrooms after a summer rain, the hedgehog on a summer evening, mist over the ponds on a calm summer evening.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life337-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '337'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a);
      const shot = async (n, scr) => { await page.screenshot({ path: SP + 'v337-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v337-' + nm + '-' + n + '.json', JSON.stringify(scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(scr)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 100 }).then(() => true).catch(() => { console.log(nm, 'timeout', cond.toString().slice(6, 120)); return false; });
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.15); G.weather('rain', 999); G.windSet(0, .2); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); await g(() => window.__game.bearLeave());
      await lookAt(20, 26, 14, .6, .55);
      await until(() => window.__game.mush337.rain, 180000); console.log(nm, 'rain', JSON.stringify(await g(() => window.__game.mush337)));
      await g(() => window.__game.weather('clear', 999));
      await until(() => window.__game.mush337.m.filter(q => q[2] > .9).length >= 3, 240000); let M = await g(() => window.__game.mush337); console.log(nm, 'mush', JSON.stringify(M));
      if (M.m.length) { const q = M.m[0]; await lookAt(q[0], q[1], 9, .6, .45); await page.waitForTimeout(2500); M = await g(() => window.__game.mush337); await shot('mush', M.m[0].slice(3)); }
      await g(() => { const G = window.__game; G.setEve(.5); G.windSet(0, .2); G.hogNow(); }); await lookAt(20, 26, 14, .6, .55);
      const okH = await until(() => window.__game.hog337.some(q => q.g > .9), 120000); let H = await g(() => window.__game.hog337); console.log(nm, 'hog', okH, JSON.stringify(H));
      if (H.length) { await lookAt(H[0].x, H[0].z, 9, .6, .45); await page.waitForTimeout(2000); H = await g(() => window.__game.hog337); if (H.length) await shot('hog', H[0].scr); }
      const okM = await until(() => window.__game.mist.k > .6, 180000); console.log(nm, 'mist', okM, JSON.stringify(await g(() => window.__game.mist)));
      await lookAt(20, 26, 20, .6, .5); await page.waitForTimeout(2500); await shot('mist');
      await g(() => window.__game.windSet(0, .8)); await page.waitForTimeout(8000); console.log(nm, 'windy', JSON.stringify(await g(() => window.__game.mist)));
      console.log(nm, 'notebook', await g(() => window.__game.obs.seen.filter(k => ['hog', 'mushroom', 'mist'].includes(k)).join(',')));
    }); await pg.close(); }
};
