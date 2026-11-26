// v217: birch sap. In early spring a resident cuts a notch in a tree near the view, sets a groove and a jar; drops fall into the
// jar, and when it is full a resident comes, takes it and carries it off. Forced with sapNow(); sapHold() freezes a phase for the
// close-ups, sapFillNow() skips the slow filling.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life217-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '217'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.sap217)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v217-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v217-' + nm + '-' + n + '.json', JSON.stringify(p || R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const hold = (st, e) => g(([st, e]) => window.__game.sapHold(st, e), [st, e]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.25); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(21, 28, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; for (const [cx, cz, cy] of [[21, 28, .6], [16, 16, .6], [28, 22, .6], [12, 20, .6], [10, 24, 2.2], [20, 14, .6], [30, 36, .6], [15, 35, .6]]) {
        await lookAt(cx, cz, 14, cy, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.sapNow()); console.log(nm, 'try', cx, cz, cy, ok, JSON.stringify((await S()).dbg)); if (ok === 1) { yaw = cy; break; } }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R)); const T = R.tree, look = (d, p, dy) => lookAt(T[0], T[1], d, yaw + (dy || 0), p);
      await look(6, .45); await hold('cut', .6); await until(() => window.__game.sap217.st === 'cut' && window.__game.sap217.e >= .59, 150000); await page.waitForTimeout(800); await shot('cut');
      await hold('jar', .5); await until(() => window.__game.sap217.st === 'jar' && window.__game.sap217.e >= .49, 30000); await page.waitForTimeout(600); await shot('jar');
      await hold(null, 0); await until(() => window.__game.sap217.st === 'drip', 30000); await page.waitForTimeout(6000); await shot('drip');
      await g(() => window.__game.sapFillNow(.97)); await until(() => window.__game.sap217.st === 'go2', 30000); await hold('take', .4); await until(() => window.__game.sap217.st === 'take' && window.__game.sap217.e >= .39, 90000); await page.waitForTimeout(600); await shot('take');
      await hold(null, 0); await until(() => window.__game.sap217.st === 'left', 30000); await page.waitForTimeout(1800); await shot('carry');
      await look(7, .4, -.8); await page.waitForTimeout(400); await shot('side');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/берёзов[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('sap217')));
      await g(() => window.__game.setSeason(1.5)); await until(() => window.__game.sap217.st === 'off', 120000); console.log(nm, 'summer', JSON.stringify(await S()));
    }); await pg.close(); }
};
