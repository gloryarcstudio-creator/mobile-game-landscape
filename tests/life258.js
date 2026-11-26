// v258: drying mushrooms. A resident threads mushrooms from a basket on a long thread by a house near the view and hangs the garland
// between two poles. Forced with mushstrNow(); mushstrHold() freezes a phase for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life258-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '258'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.mushstr258)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v258-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v258-' + nm + '-' + n + '.json', JSON.stringify(p || R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const hold = (st, e) => g(([st, e]) => window.__game.mushstrHold(st, e), [st, e]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(2.2); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; for (const [cx, cz, cy] of [[28, 22, .6], [16, 16, .6], [21, 28, .6], [12, 20, .6], [16, 16, 3.8], [10, 24, 2.2], [20, 14, .6], [28, 22, 3.8]]) {
        await lookAt(cx, cz, 14, cy, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.mushstrNow()); console.log(nm, 'try', cx, cz, cy, ok, JSON.stringify((await S()).dbg)); if (ok === 1) { yaw = cy; break; } }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await hold('thread', .3); await until(() => window.__game.mushstr258.st === 'thread' && window.__game.mushstr258.e >= .29, 150000); R = await S(); await lookY(R.at[0], R.at[1] + .25, R.at[2], 9, yaw, .42); await page.waitForTimeout(1500); await shot('thread');
      await hold('thread', .66); await until(() => window.__game.mushstr258.st === 'thread' && window.__game.mushstr258.e >= .65, 60000); await page.waitForTimeout(400); await shot('thread2');
      await hold('thread', .97); await until(() => window.__game.mushstr258.st === 'thread' && window.__game.mushstr258.e >= .96, 60000); await page.waitForTimeout(400); await shot('full');
      await hold('hang', .6); await until(() => window.__game.mushstr258.st === 'hang' && window.__game.mushstr258.e >= .59, 60000); await page.waitForTimeout(400); await shot('hang');
      await hold(null, 0); await until(() => window.__game.mushstr258.st === 'left', 30000); await page.waitForTimeout(2500); R = await S(); await shot('left'); await lookY(R.at[0], R.at[1] + .2, R.at[2], 9, yaw - .7, .45); await page.waitForTimeout(500); await shot('left2');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/гриб[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('mushstr258')));
      await lookAt(R.at[0] + 30, R.at[2], 14, yaw, .55); await until(() => window.__game.mushstr258.st === 'off', 60000); console.log(nm, 'away', JSON.stringify(await S()));
    }); await pg.close(); }
};
