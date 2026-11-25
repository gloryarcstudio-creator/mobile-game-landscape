// v181: a white wagtail runs along the shore near the view, wags its tail and snaps midges; flies off after 10 actions.
// Forced with wagtailNow() at several camera spots; DPR=2 close-ups of a stop (tail wag), a snap and a run, cropped by the getter scr.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life181-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '181'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.wagtail181)));
      const shot = n => page.screenshot({ path: SP + 'v181-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(2500); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 19], [16, 16], [21, 28], [15, 35], [28, 22], [40, 30], [22, 12], [10, 24]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.wagtailNow(); }, [cx, cz]) === 1; console.log(nm, 'try', cx, cz, ok); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.wagtail181.st === 'stop', 60000); R = await S(); console.log(nm, 'stop', JSON.stringify(R)); await lookAt(R.pos[0], R.pos[2], 7, .6, .4); await page.waitForTimeout(250); R = await S(); fs.writeFileSync(SP + 'v181-' + nm + '-stop.json', JSON.stringify(R.scr)); await shot('stop');
      await until(() => window.__game.wagtail181.st === 'stop' && window.__game.wagtail181.mid, 90000); await page.waitForTimeout(200); R = await S(); console.log(nm, 'midge', JSON.stringify(R)); await lookAt(R.pos[0], R.pos[2], 7, 1.6, .4); await page.waitForTimeout(150); R = await S(); fs.writeFileSync(SP + 'v181-' + nm + '-midge.json', JSON.stringify(R.scr)); await shot('midge');
      await until(() => window.__game.wagtail181.st === 'snap', 30000); await page.waitForTimeout(120); R = await S(); console.log(nm, 'snap', JSON.stringify(R)); fs.writeFileSync(SP + 'v181-' + nm + '-snap.json', JSON.stringify(R.scr)); await shot('snap');
      await until(() => window.__game.wagtail181.st === 'run', 30000); R = await S(); console.log(nm, 'run', JSON.stringify(R)); fs.writeFileSync(SP + 'v181-' + nm + '-run.json', JSON.stringify(R.scr)); await shot('run');
      await until(() => !window.__game.wagtail181.on, 200000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/трясогузк[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('wagtail181')));
    }); await pg.close(); }
};
