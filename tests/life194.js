// v194: the hoopoe. A hoopoe flies onto bare ground near the view, fans its crest, probes the soil, tosses a grub and calls «уп-уп-уп».
// Forced with hoopoeNow() at (21,28), a lawn away from the busy village, in summer; DPR=2 close-ups of the crest, a probe, a call and the flight.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life194-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '194'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.hoopoe194)));
      const shot = n => page.screenshot({ path: SP + 'v194-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const snap = async n => { const R = await S(); fs.writeFileSync(SP + 'v194-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); await shot(n); return R; };
      const until = (cond, ms, arg) => page.waitForFunction(cond, arg === undefined ? null : arg, { timeout: ms || 60000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 110)));
      const follow = async () => { const R = await S(); await lookAt(R.at[0], R.at[2], 4, .6, .45); };
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(.1); G.weather('clear', 999); G.cam.tx = 21; G.cam.tz = 28; G.cam.dist = 10; G.cam.yaw = .6; G.cam.pitch = .45; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (let q = 0; q < 5 && ok !== 1; q++) { ok = await g(() => window.__game.hoopoeNow()); console.log(nm, 'try', ok); }
      if (ok !== 1) return;
      await until(() => window.__game.hoopoe194.st === 'crest', 40000); await follow(); await page.waitForTimeout(250); R = await snap('crest'); console.log(nm, 'crest', JSON.stringify(R));
      await until(() => window.__game.hoopoe194.st === 'probe', 40000); await follow(); R = await snap('probe'); console.log(nm, 'probe', JSON.stringify(R));
      await until(() => window.__game.hoopoe194.st === 'run', 40000); console.log(nm, 'call', await g(() => window.__game.hoopoeCall())); await follow(); await page.waitForTimeout(500); R = await snap('call'); console.log(nm, 'call', JSON.stringify(R));
      await until(() => window.__game.hoopoe194.st === 'toss', 90000); await follow(); await page.waitForTimeout(500); R = await snap('toss'); console.log(nm, 'toss', JSON.stringify(R));
      await until(() => window.__game.hoopoe194.st === 'out', 120000); await follow(); await page.waitForTimeout(300); R = await snap('out'); console.log(nm, 'out', JSON.stringify(R));
      await until(() => !window.__game.hoopoe194.on, 60000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/удод[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('hoopoe194')));
    }); await pg.close(); }
};
