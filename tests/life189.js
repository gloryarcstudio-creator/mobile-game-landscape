// v189: swifts. A screaming party of swifts races round the rooftops near the view on a summer evening, then climbs away.
// Forced with swiftNow() at (16,16) on a summer evening; DPR=2 shots of the stream over the roofs and a close-up following the leader.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life189-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '189'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.swift189)));
      const shot = n => page.screenshot({ path: SP + 'v189-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms, arg) => page.waitForFunction(cond, arg === undefined ? null : arg, { timeout: ms || 60000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 110)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(.3); G.weather('clear', 999); G.cam.tx = 16; G.cam.tz = 16; G.cam.dist = 10; G.cam.yaw = .6; G.cam.pitch = .4; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      const ok = await g(() => window.__game.swiftNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (ok !== 1) return;
      await lookAt(R.ctr[0], R.ctr[1], 9, .6, .55); await page.waitForTimeout(2500); R = await S(); console.log(nm, 'wide', JSON.stringify(R)); fs.writeFileSync(SP + 'v189-' + nm + '-wide.json', JSON.stringify(R.scr || [w / 2, h / 2])); await shot('wide');
      await page.waitForTimeout(3000); R = await S(); fs.writeFileSync(SP + 'v189-' + nm + '-wide2.json', JSON.stringify([w / 2, h / 2])); await shot('wide2');
      for (const k of [1, 2]) { R = await S(); await lookAt(R.lead[0], R.lead[2], 5, .6, .5); await page.waitForTimeout(60); R = await S(); console.log(nm, 'close', k, JSON.stringify(R.lead)); fs.writeFileSync(SP + 'v189-' + nm + '-close' + k + '.json', JSON.stringify([w / 2, h / 2])); await shot('close' + k); await page.waitForTimeout(1500); }
      await until(() => !window.__game.swift189.on, 120000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/стрижи[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('swift189')));
    }); await pg.close(); }
};
