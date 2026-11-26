// v233: a log raft. A raftsman poles a small log raft along calm water near the view. raftNow() starts one at once.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life233-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '233'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.raft233)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v233-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v233-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.25); G.setEve(.05); G.weather('clear', 999); });
      let ok = 0;
      for (const [x, z] of [[16, 16], [22, 22], [26, 14], [12, 26], [20, 18], [30, 24]]) { await lookAt(x, z, 14, .6, .55); await page.waitForTimeout(800); for (let k = 0; k < 4 && ok !== 1; k++) ok = await g(() => window.__game.raftNow()); console.log(nm, 'try', x, z, ok); if (ok === 1) break; }
      let R = await S(); console.log(nm, 'start', JSON.stringify(R)); if (ok !== 1) return;
      await until(() => window.__game.raft233.k > .95 && window.__game.raft233.s > 1.2, 60000); R = await S();
      await lookAt(R.at[0], R.at[1], 10, R.ry + Math.PI / 2, .5); await page.waitForTimeout(150); await shot('wide');
      await until(() => { const r = window.__game.raft233; return r.u > .9 && r.u < 1.1; }, 20000); R = await S();
      await lookAt(R.at[0], R.at[1], 5, R.ry + Math.PI / 2, .45); await shot('push');
      await until(() => { const r = window.__game.raft233; return r.u > .2 && r.u < .3; }, 20000); R = await S();
      await lookAt(R.at[0], R.at[1], 5, R.ry + Math.PI * .75, .45); await shot('plant');
      await until(() => { const r = window.__game.raft233; return r.u > 1.9 && r.u < 2.1; }, 20000); R = await S();
      await lookAt(R.at[0], R.at[1], 5, R.ry + Math.PI / 2, .45); await shot('swing');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/плот[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('raft233')));
      await until(() => !window.__game.raft233.on, 90000); console.log(nm, 'end', JSON.stringify(await S()));
    }); await pg.close(); }
};
