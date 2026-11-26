// v220: tightrope walker. A resident strings a rope between two trees near the view, walks across with a pole, nearly falls once,
// hops down, bows and takes the rope down. Forced with ropeNow(); ropeHold() freezes a phase for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life220-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '220'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.rope220)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v220-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v220-' + nm + '-' + n + '.json', JSON.stringify(p || R.scrW || R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const hold = (st, e) => g(([st, e]) => window.__game.ropeHold(st, e), [st, e]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; const TRY = []; for (const [cx, cz] of [[16, 16], [21, 28], [28, 22], [12, 20], [10, 24], [20, 14], [30, 36], [15, 35], [24, 10], [8, 30], [34, 28], [26, 40], [38, 18], [6, 14]]) for (const cy of [.6, 2.2, 3.8, 5.4]) TRY.push([cx, cz, cy]);
      for (const [cx, cz, cy] of TRY) {
        await lookAt(cx, cz, 14, cy, .55); await page.waitForTimeout(150); ok = await g(() => window.__game.ropeNow()); console.log(nm, 'try', cx, cz, cy, ok, JSON.stringify((await S()).dbg)); if (ok === 1) { yaw = cy; break; } }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R)); const M = R.mid, look = (d, p, dy) => lookAt(M[0], M[1], d, yaw + (dy || 0), p);
      await look(9, .42); await hold('tie', .7); await until(() => window.__game.rope220.st === 'tie' && window.__game.rope220.e >= .69, 150000); await page.waitForTimeout(800); await shot('tie');
      await hold(null, 0); await until(() => window.__game.rope220.st === 'walk' && window.__game.rope220.p > .3, 60000); await shot('walk');
      await until(() => window.__game.rope220.st === 'walk' && window.__game.rope220.p > .55, 60000); await page.waitForTimeout(500); await shot('scare');
      await hold('bow', .45); await until(() => window.__game.rope220.st === 'bow' && window.__game.rope220.e >= .44, 60000); await page.waitForTimeout(500); await shot('bow');
      await look(9, .35, -.8); await page.waitForTimeout(400); await shot('side');
      await hold(null, 0); await until(() => window.__game.rope220.st === 'off', 60000); console.log(nm, 'end', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/канат[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('rope220')));
      await g(() => window.__game.setSeason(3.5)); await page.waitForTimeout(1500); console.log(nm, 'winter ok', await g(() => window.__game.rope220.ok));
    }); await pg.close(); }
};
