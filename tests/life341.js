// v341: «Конец лета: яблоки и скворцы». In late summer (setSeason(1.8): summer phase .8) apples turn red and residents pick them from
// a ladder; on evenings the starling flock circles again. The save has no apple tree, so one is placed near the houses first.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life341-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '341'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a);
      const shot = async (n) => { await page.screenshot({ path: SP + 'v341-' + nm + '-' + n + '.png' }); console.log(nm, 'shot', n); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const hide = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await hide(); await g(() => { const G = window.__game; G.setSeason(1.8); G.setEve(.3); G.weather('clear', 999); });
      await page.waitForFunction(() => window.__game.time > 2, null, { timeout: 120000 }); await page.waitForTimeout(1500); await g(() => window.__game.bearLeave());
      // place an apple tree on a free cell near the middle houses
      const at = await g(() => { const G = window.__game, F = G.folk.filter(f => f.role < 0 && f.state === 'idle' && !f.rest && !f.job);
        for (const f of F) { const fi = Math.floor(f.x), fj = Math.floor(f.z); for (let r = 2; r < 5; r++) for (let j = fj - r; j <= fj + r; j++) for (let i = fi - r; i <= fi + r; i++) if (Math.max(Math.abs(i - fi), Math.abs(j - fj)) === r && G.putDecor(i, j, 'apple')) return [i, j]; } return null; });
      console.log(nm, 'tree at', JSON.stringify(at), JSON.stringify(await g(() => window.__game.apples)));
      if (!at) return;
      await lookAt(at[0] + .5, at[1] + .5, 9, .6, .5); await page.waitForTimeout(2500); await hide(); await shot('red');
      let a = null; for (let q = 0; q < 12; q++) { if (q % 3 === 0) console.log(nm, 'send', await g(() => window.__game.restNow(56, 1))); await g(() => window.__game.sim(2)); await page.waitForTimeout(400); a = await g(() => window.__game.apples); if (a.pickers) break; }
      console.log(nm, 'picking', JSON.stringify(a));
      await page.waitForTimeout(3000); await hide(); await shot('pick1'); await lookAt(at[0] + .5, at[1] + .5, 9, 2.2, .4); await page.waitForTimeout(4000); await hide(); await shot('pick2');
      for (let q = 0; q < 20; q++) { await g(() => window.__game.sim(2)); a = await g(() => window.__game.apples); if (!a.pickers) break; }
      console.log(nm, 'after', JSON.stringify(a), 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*яблок[^,]*/g)));
      // evening flock
      await g(() => { window.__game.setEve(.55); window.__game.murNow(); });
      let m = null; for (let q = 0; q < 20; q++) { await g(() => window.__game.murStep(1)); m = await g(() => window.__game.murmur); if (m.k > .8) break; }
      console.log(nm, 'murmur', JSON.stringify(m));
      { await lookAt(at[0] + .5, at[1] + .5, 26, .6, .3); await g(() => window.__game.murStep(.5)); await page.waitForTimeout(2500); await hide(); await shot('mur'); }
      console.log(nm, 'chron2', await g(() => (window.__game.chron || []).toString().match(/[^,]*скворц[^,]*/g)), 'obs', await g(() => [window.__game.obs.seen.includes('apple'), window.__game.obs.seen.includes('murmur')]));
      // early summer again: picks reset, apples green, no flock
      await g(() => { window.__game.setSeason(1.2); window.__game.setEve(.3); }); await g(() => { window.__game.sim(3); window.__game.murStep(20); }); await page.waitForTimeout(2000);
      console.log(nm, 'early', JSON.stringify(await g(() => window.__game.apples)), JSON.stringify(await g(() => window.__game.murmur)));
    }); await pg.close(); }
};
