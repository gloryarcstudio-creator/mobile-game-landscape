// v141: a kid builds a sandcastle at the water's edge in summer: mound, keep, four towers, a flag; later the castle sinks away.
// Forced with castleNow(); DPR=2 close-ups around the newest castle (scr from the getter); castleAge(119) shows the sinking.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life141-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '140'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.castle141)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v141-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v141-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); console.log(nm, n, JSON.stringify(R)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      const ok = await g(() => window.__game.castleNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R));
      await until(() => window.__game.castle141.castles.length > 0 && window.__game.castle141.castles[window.__game.castle141.castles.length - 1][1] > .15, 120000); R = await S();
      const c = R.castles[R.castles.length - 1][0], cx = c % 70 + .5, cz = Math.floor(c / 70) + .5; await lookAt(cx, cz, 6, .6, .6); await page.waitForTimeout(500); await shot('b1');
      await until(() => { const C = window.__game.castle141.castles; return C.length && C[C.length - 1][1] > .5; }, 120000); await shot('b2');
      await until(() => { const C = window.__game.castle141.castles; return C.length && C[C.length - 1][1] > .8; }, 120000); await shot('b3');
      await until(() => { const C = window.__game.castle141.castles; return C.length && C[C.length - 1][1] >= 1; }, 120000); await page.waitForTimeout(600); await shot('done');
      await lookAt(cx, cz, 6, 2.4, .55); await page.waitForTimeout(700); await shot('side');
      await until(() => window.__game.castle141.kids === 0, 150000); await page.waitForTimeout(1000); await lookAt(cx, cz, 6, .6, .6); await shot('left');
      await g(() => window.__game.castleAge(124)); await page.waitForTimeout(2500); await shot('sink');
      await until(() => window.__game.castle141.castles.length === 0, 90000); R = await S(); console.log(nm, 'after', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/замок[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('castle141')));
    }); await pg.close(); }
};
