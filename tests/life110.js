// v110: a cuckoo: in spring it flies to a tree top near the view and calls "ку-ку", bowing with its tail up. Forced with cuckooNow().
// DPR=2 close-ups of the cuckoo sitting and bowing on the tree top.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life110-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '110'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.cuckoo110)));
      const shot = n => page.screenshot({ path: SP + 'v110-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.5); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      const ok = await g(() => window.__game.cuckooNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.cuckoo110.st === 'sit'); R = await S(); console.log(nm, 'sit', JSON.stringify(R));
      await lookAt(R.pos[0], R.pos[2], 9, .5, .3); await page.waitForTimeout(150); await shot('sit');
      await until(() => window.__game.cuckoo110.st === 'call' && window.__game.cuckoo110.n >= 2); await page.waitForTimeout(120); R = await S(); console.log(nm, 'call', JSON.stringify(R)); await shot('call1');
      await page.waitForTimeout(260); await shot('call2');
      await lookAt(R.pos[0], R.pos[2], 9, 2.2, .3); await page.waitForTimeout(300); await shot('call3');
      await until(() => !window.__game.cuckoo110.on, 240000); R = await S(); console.log(nm, 'done', JSON.stringify(R), 'toast', await g(() => document.getElementById('toast').textContent));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/кукушка[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('cuckoo110')));
    }); await pg.close(); }
};
