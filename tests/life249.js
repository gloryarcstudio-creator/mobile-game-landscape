// v249: Svyatki fortune telling with a felt boot. Forced with valNow(); valHold() freezes each phase for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life249-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '249'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.valenok249)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v249-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v249-' + nm + '-' + n + '.json', JSON.stringify(p || R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const hold = (st, e) => g(([st, e]) => window.__game.valHold(st, e), [st, e]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.15); G.setEve(.4); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(4000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; for (const [cx, cz, cy] of [[28, 22, .6], [16, 16, .6], [21, 28, .6], [12, 20, .6], [16, 16, 3.8], [10, 24, 2.2], [20, 14, .6], [28, 22, 3.8]]) {
        await lookAt(cx, cz, 14, cy, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.valNow()); console.log(nm, 'try', cx, cz, cy, ok, JSON.stringify((await S()).dbg)); if (ok === 1) { yaw = cy; break; } }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      const step = async (st, e, n, wait) => { await hold(st, e); await until(new Function('return (R=>R.st===' + JSON.stringify(st) + '&&R.e>=' + (e - .01) + ')(window.__game.valenok249)'), 150000); await page.waitForTimeout(wait || 400); await shot(n); };
      await hold('pull', .75); await until(() => window.__game.valenok249.st === 'pull' && window.__game.valenok249.e >= .74, 150000);
      R = await S(); await lookY(R.at[0], R.at[1] + .25, R.at[2], 9, yaw, .42); await page.waitForTimeout(1500); await shot('pull');
      await step('swing', .5, 'swing'); await step('throw', .2, 'up'); await step('throw', .62, 'fly'); await step('turn', .3, 'land');
      await step('look', .3, 'bend'); await step('look', .85, 'gaze'); await step('joy', .25, 'joy'); await step('pick', .75, 'pick');
      await hold(null, 0); await until(() => window.__game.valenok249.st === 'carry' && window.__game.valenok249.e > .3, 30000); await shot('carry');
      await until(() => window.__game.valenok249.st === 'off', 60000); console.log(nm, 'end', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/валенок[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('valenok249')));
      await g(() => window.__game.setSeason(0.5)); await page.waitForTimeout(1500); console.log(nm, 'spring', JSON.stringify(await S()));
    }); await pg.close(); }
};
