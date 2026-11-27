// v323: whitecaps. In a strong wind white crests run downwind on open water and break into foam.
// Forced with brkNow(); brkHold(true) + brkStep(sec) freeze the caps for the close-ups; brkSpot() finds open water near the view.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life323-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '323'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.brk323)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v323-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v323-' + nm + '-' + n + '.json', JSON.stringify([w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(2.3); G.setEve(.3); G.weather('clear', 999); G.windSet(1.2, .95); });
      await page.waitForTimeout(1500); console.log(nm, 'before', JSON.stringify(await S()));
      await lookAt(30, 30, 14, .6, .55); await page.waitForTimeout(600); const sp = await g(() => window.__game.brkSpot()); console.log(nm, 'spot', sp); if (!sp) return;
      await lookAt(sp[0], sp[1], 14, .6, .55); await page.waitForTimeout(800); const ok = await g(() => window.__game.brkNow()); console.log(nm, 'now', ok);
      await g(() => { const G = window.__game; G.brkStep(4); G.brkHold(true); }); console.log(nm, 'start', JSON.stringify(await S()));
      for (const [d, n] of [[14, 'mid'], [9, 'near'], [24, 'far']]) { await lookAt(sp[0], sp[1], d, .6, .55); await page.waitForTimeout(2500); await shot(n); }
      await g(() => window.__game.brkHold(false)); await lookAt(sp[0], sp[1], 14, .6, .55); await page.waitForTimeout(6000); await shot('live');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*барашки[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('brk323')));
      await g(() => { const G = window.__game; G.windSet(1.2, .2); return G.brkStep(66); }); console.log(nm, 'calm', JSON.stringify(await S()));
    }); await pg.close(); }
};
