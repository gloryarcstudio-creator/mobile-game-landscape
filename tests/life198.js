// v198: the juggler. A resident juggles three balls in a cascade on a lawn near the houses, watchers gather round, he bows, they clap.
// Forced with jugglerNow() in summer near the village; DPR=2 close-ups of the cascade, the watchers and the bow.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life198-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '198'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.juggler198)));
      const shot = n => page.screenshot({ path: SP + 'v198-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const snap = async n => { const R = await S(); fs.writeFileSync(SP + 'v198-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); await shot(n); return R; };
      const until = (cond, ms, arg) => page.waitForFunction(cond, arg === undefined ? null : arg, { timeout: ms || 60000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 110)));
      const look = async (d, p) => { const R = await S(); await lookAt(R.at[0], R.at[1], d, R.face, p); };
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(.1); G.weather('clear', 999); G.cam.tx = 16; G.cam.tz = 16; G.cam.dist = 10; G.cam.yaw = .6; G.cam.pitch = .45; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 16], [12, 18], [10, 14], [20, 14], [14, 22], [8, 20]]) { if (ok === 1) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.jugglerNow(); }, [cx, cz]); console.log(nm, 'try', cx, cz, ok); }
      if (ok !== 1) return;
      R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await until(() => window.__game.juggler198.st === 'play' && window.__game.juggler198.throws >= 6, 120000); await look(3.6, .6); await page.waitForTimeout(300); R = await snap('play'); console.log(nm, 'play', JSON.stringify(R));
      await page.waitForTimeout(700); R = await snap('play2'); console.log(nm, 'play2', JSON.stringify(R));
      await until(() => window.__game.juggler198.watch.filter(x => x === 'a').length >= 2 || window.__game.juggler198.st !== 'play', 60000); await page.waitForTimeout(1500); await look(5, .6); R = await snap('watch'); console.log(nm, 'watch', JSON.stringify(R));
      await until(() => window.__game.juggler198.st === 'bow', 90000); await page.waitForTimeout(700); R = await snap('bow'); console.log(nm, 'bow', JSON.stringify(R));
      await until(() => window.__game.juggler198.st === 'off', 30000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/жонгл[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('juggle198')));
    }); await pg.close(); }
};
