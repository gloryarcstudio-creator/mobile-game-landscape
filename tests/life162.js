// v162: woodcock roding: on a spring evening a woodcock flies slowly over the trees near the view, croaks and whistles, two or three passes.
// Forced with woodcockNow() at several camera spots; DPR=2 shots when the bird is near the middle of the screen (crop at its scr point).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life162-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '162'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.woodcock162)));
      const shot = n => page.screenshot({ path: SP + 'v162-' + nm + '-' + n + '.png' });
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(.6); G.setEve(.5); G.weather('clear', 999); G.cam.dist = 13; G.cam.yaw = .6; G.cam.pitch = .5; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[28, 22], [15, 35], [16, 16], [21, 28], [30, 36], [8, 30], [34, 14], [40, 30], [22, 12], [10, 24]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.woodcockNow(); }, [cx, cz]); R = await S(); console.log(nm, 'try', cx, cz, ok, R.why); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      const mid = `(() => { const R = window.__game.woodcock162; return R.scr && R.scr[0] > ${w * .3} && R.scr[0] < ${w * .7}; })()`;
      await page.waitForFunction(mid, null, { timeout: 120000, polling: 50 }).catch(() => console.log(nm, 'no mid 1')); R = await S(); console.log(nm, 'pass1', JSON.stringify(R)); await shot('pass1');
      await until(() => window.__game.woodcock162.k >= 1 && window.__game.woodcock162.vis, 120000);
      await page.waitForFunction(mid, null, { timeout: 120000, polling: 50 }).catch(() => console.log(nm, 'no mid 2')); R = await S(); console.log(nm, 'pass2', JSON.stringify(R)); await shot('pass2');
      await until(() => !window.__game.woodcock162.on, 300000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/вальдшнеп[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('woodcock162')));
    }); await pg.close(); }
};
