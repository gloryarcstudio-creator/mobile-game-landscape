// v310: a duck up-ends to feed. One of the ducks near the view tips tail-up with paddling feet, rights itself, shakes and quacks.
// Forced with dtpNow(); dtpHold(st,e) + dtpStep(sec) stop the scene at a given moment for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life310-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '310'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.dtp310)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v310-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v310-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.3); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500);
      let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      for (let q = 0; q < 20 && !R.ducks.length; q++) { await page.waitForTimeout(1000); R = await S(); }
      if (!R.ducks.length) { console.log(nm, 'no ducks'); return; }
      const yaw = .6; await lookAt(R.ducks[0][0], R.ducks[0][1], 8, yaw, .5); await page.waitForTimeout(800);
      let ok = 0; for (let q = 0; q < 30 && ok !== 1; q++) { R = await S(); if (R.ducks.length) await lookAt(R.ducks[0][0], R.ducks[0][1], 8, yaw, .5); ok = await g(() => window.__game.dtpNow()); if (ok !== 1) await page.waitForTimeout(1000); } console.log(nm, 'try', ok); if (ok !== 1) return;
      R = await S(); console.log(nm, 'start', JSON.stringify(R));
      for (const [st, e, n] of [['slow', .5, 'slow'], ['tip', .8, 'tip'], ['feed', .3, 'feed'], ['feed', .7, 'feed2'], ['up', .5, 'up'], ['shake', .3, 'shake'], ['quack', .3, 'quack']]) {
        const got = await g(([st, e]) => { const G = window.__game; G.dtpHold(st, e); return G.dtpStep(30); }, [st, e]); R = await S();
        if (got !== st) { console.log(nm, 'missed', st, got, JSON.stringify(R)); continue; }
        await lookY(R.p[0], .95, R.p[1], 3.2, yaw, .36); await page.waitForTimeout(2500); await shot(n); }
      await g(() => { const G = window.__game; G.dtpHold(null); return G.dtpStep(10); }); console.log(nm, 'gone', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*Утка[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('dtp310')));
    }); await pg.close(); }
};
