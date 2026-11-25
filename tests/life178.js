// v178: a comet hangs in the night sky (once a year, two nights); idle residents near the view stop and look up at it.
// Forced with cometNow() at night (setEve(.8)); the camera stays at (16,16), pitch .45, so the sky part of the screen is visible.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life178-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '178'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.comet178)));
      const shot = n => page.screenshot({ path: SP + 'v178-' + nm + '-' + n + '.png' });
      const follow = d => g(([d]) => { const G = window.__game, R = G.comet178; if (R.c >= 0) { G.cam.tx = R.ctr[0]; G.cam.tz = R.ctr[1]; G.cam.dist = d; G.cam.pitch = .55; G.applyCam(); } }, [d]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 100 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.8); G.setEve(.95); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      await g(() => { const G = window.__game; G.cam.tx = 16; G.cam.tz = 16; G.cam.dist = 14; G.cam.pitch = .45; G.applyCam(); }); await page.waitForTimeout(1500);
      R = await S(); console.log(nm, 'auto', JSON.stringify(R)); if (!R.on) console.log(nm, 'now', await g(() => window.__game.cometNow()));
      await until(() => window.__game.comet178.k > .8, 120000); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'sky', JSON.stringify(R)); await shot('sky');
      await g(() => { const G = window.__game; G.cam.yaw += .35; G.applyCam(); }); await page.waitForTimeout(2500); R = await S(); console.log(nm, 'turn', JSON.stringify(R)); await shot('turn');
      await g(() => { const G = window.__game; G.cam.yaw -= .35; G.cam.pitch = .6; G.cam.dist = 10; G.applyCam(); }); await page.waitForTimeout(2500); R = await S(); console.log(nm, 'gaze', JSON.stringify(R)); await shot('gaze');
      await g(() => window.__game.setEve(0)); await until(() => !window.__game.comet178.night, 120000); R = await S(); console.log(nm, 'day', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/комета[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('comet178')));
    }); await pg.close(); }
};
