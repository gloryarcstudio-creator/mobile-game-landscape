// v130: a kingfisher sits on a twig over the water at a low bank, dives, comes back with a fish, beats it on the twig. Forced with kingfisherNow().
// DPR=2 close-ups cropped around the bird (scr = screen position from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life130-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '129'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.kingfisher130)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v130-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v130-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      const ok = await g(() => window.__game.kingfisherNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      const T = R.tip; await lookAt(T[0], T[2], 9, .6, .45);
      await page.waitForTimeout(1200); await shot('in');
      await until(() => window.__game.kingfisher130.st === 'sit', 20000); await page.waitForTimeout(600); R = await S(); console.log(nm, 'sit', JSON.stringify(R)); await shot('sit');
      await lookAt(T[0], T[2], 9, 2.2, .4); await page.waitForTimeout(300); await shot('sit2');
      await lookAt(T[0], T[2], 9, .6, .45);
      await until(() => window.__game.kingfisher130.st === 'dive' && window.__game.kingfisher130.u > .3, 30000); await shot('dive');
      await until(() => window.__game.kingfisher130.st === 'under', 5000); R = await S(); console.log(nm, 'under', JSON.stringify(R)); await page.waitForTimeout(150); await shot('splash');
      await until(() => window.__game.kingfisher130.catches > 0 && window.__game.kingfisher130.st === 'beat' && window.__game.kingfisher130.u > .4, 60000); R = await S(); console.log(nm, 'beat', JSON.stringify(R)); await shot('beat');
      await lookAt(T[0], T[2], 9, 2.2, .4); await page.waitForTimeout(250); await shot('beat2');
      await until(() => window.__game.kingfisher130.st === 'out', 60000); R = await S(); console.log(nm, 'out', JSON.stringify(R)); await page.waitForTimeout(700); await lookAt(T[0], T[2], 11, .6, .45); await shot('out');
      await until(() => window.__game.kingfisher130.st === 'off', 20000); R = await S(); console.log(nm, 'gone', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[Зз]имородок[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('kingfisher130')));
    }); await pg.close(); }
};
