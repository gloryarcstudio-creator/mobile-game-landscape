// v191: a picnic on a blanket. Three residents spread a checked blanket on a summer lawn near the view, unpack food, sit, eat and laugh.
// Forced with picnicNow() from a few camera spots in summer; DPR=2 shots of the spread, the feast (apples at the mouth) and the fold.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life191-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '191'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.picnic191)));
      const shot = n => page.screenshot({ path: SP + 'v191-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const snap = async n => { const R = await S(); fs.writeFileSync(SP + 'v191-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); await shot(n); return R; };
      const until = (cond, ms, arg) => page.waitForFunction(cond, arg === undefined ? null : arg, { timeout: ms || 60000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 110)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(.1); G.weather('clear', 999); G.cam.dist = 11; G.cam.yaw = .6; G.cam.pitch = .45; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 19], [16, 16], [12, 20], [20, 14], [21, 28], [28, 22], [22, 12], [10, 24], [30, 30], [15, 35]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.picnicNow(); }, [cx, cz]) === 1; R = await S(); console.log(nm, 'try', cx, cz, ok, R.why); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      const yaw = await g(() => window.__game.cam.yaw), cx = R.c[0], cz = R.c[1];
      await until(() => window.__game.picnic191.st === 'step', 80000); await lookAt(cx, cz, 5, yaw, .5); await page.waitForTimeout(100); R = await snap('step'); console.log(nm, 'step', JSON.stringify(R));
      await until(() => window.__game.picnic191.st === 'spread' && window.__game.picnic191.f.length && true, 20000); await page.waitForTimeout(400); R = await snap('spread'); console.log(nm, 'spread', JSON.stringify(R));
      await until(() => window.__game.picnic191.st === 'feast' && window.__game.picnic191.bites >= 1, 30000); await lookAt(cx, cz, 4, yaw, .45); await page.waitForTimeout(60); R = await snap('feast'); console.log(nm, 'feast', JSON.stringify(R));
      await until(() => window.__game.picnic191.st === 'feast' && window.__game.picnic191.bites >= 2, 30000); R = await snap('feast2'); console.log(nm, 'feast2', JSON.stringify(R));
      await until(() => window.__game.picnic191.st === 'fold', 300000); await page.waitForTimeout(500); R = await snap('fold'); console.log(nm, 'fold', JSON.stringify(R));
      await until(() => window.__game.picnic191.st === 'off', 30000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/покрывал[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('picnic191')));
    }); await pg.close(); }
};
