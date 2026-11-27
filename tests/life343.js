// v343: «Картошка в конце лета». In late summer (setSeason(1.8)) a resident digs potatoes by his house (harvestNow) and on the evening
// kids bake potatoes in a campfire (bakeNow; kidSim moves the kids). Early summer (1.2) turns both off again.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life343-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '343'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), K = async () => JSON.parse(await g(() => JSON.stringify(window.__game.harvest173))), B = async () => JSON.parse(await g(() => JSON.stringify(window.__game.bake138)));
      const hide = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      const shot = async (n) => { await hide(); await page.screenshot({ path: SP + 'v343-' + nm + '-' + n + '.png' }); console.log(nm, 'shot', n); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 100 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await hide(); await g(() => { const G = window.__game; G.setSeason(1.2); G.setEve(.1); G.weather('clear', 999); if (G.windSet) G.windSet(1, .3); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); await g(() => window.__game.bearLeave());
      console.log(nm, 'early summer ok', (await K()).ok, (await B()).ok);
      await g(() => { const G = window.__game; G.setSeason(1.8); G.setEve(.45); }); console.log(nm, 'late summer evening ok', (await K()).ok, (await B()).ok);
      await g(() => window.__game.setEve(.1)); console.log(nm, 'late summer day ok', (await K()).ok, (await B()).ok);
      // digging
      let ok = 0; for (const [cx, cz] of [[16, 16], [20, 14], [21, 28], [28, 22], [15, 35]]) { await lookAt(cx, cz, 14, .6, .55); ok = await g(() => window.__game.harvestNow()); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok === 1) {
        await until(() => window.__game.harvest173.dug >= 1 || window.__game.harvest173.st === 'off', 300000); let R = await K(); console.log(nm, 'dug', JSON.stringify(R));
        if (R.c >= 0) { await lookAt(R.ctr[0], R.ctr[1], 9, .6, .5); await page.waitForTimeout(2500); await shot('dig'); }
        console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*картошк[^,]*/g)));
      }
      // baking at dusk
      await g(() => window.__game.setEve(.45)); let n = 0; for (let k = 0; k < 4 && !n; k++) { n = await g(() => window.__game.bakeNow()); if (!n) await g(() => window.__game.kidSim(3)); }
      console.log(nm, 'bake sent', n, JSON.stringify(await B()));
      for (let k = 0; k < 15; k++) { await g(() => window.__game.kidSim(3)); const R = await B(); if (R.kids >= 2) break; }
      await until(() => window.__game.bake138.lit > 4, 300000); let R = await B(); console.log(nm, 'lit', JSON.stringify(R));
      if (R.cell >= 0) { const cx = R.cell % 70 + .5, cz = Math.floor(R.cell / 70) + .5; await lookAt(cx, cz, 8, .6, .5); await page.waitForTimeout(2500); await shot('bake'); await lookAt(cx, cz, 8, 2.6, .45); await page.waitForTimeout(2500); await shot('bake2'); }
      console.log(nm, 'chron2', await g(() => (window.__game.chron || []).toString().match(/[^,]*картошк[^,]*/g)), 'obs', await g(() => [window.__game.obs.seen.includes('harvest173'), window.__game.obs.seen.includes('bake138')]));
    }); await pg.close(); }
};
