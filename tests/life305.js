// v305: rooster fight at a farm: a strange black rooster comes, they circle, leap at each other three times, feathers fly,
// the stranger runs off and the winner crows. Forced with ptbNow(); ptbHold(st,e) + ptbStep(sec) freeze it for the shots.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life305-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '305'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.ptb305)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v305-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v305-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.5); G.setEve(.1); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); console.log(nm, 'before', JSON.stringify(await S()));
      // the test town's farm yard is split in two by houses; put its rooster in the open southern part (the north one is walled in) and send the cow grazing there to the north part
      console.log(nm, 'put', await g(() => window.__game.ptbPut(12.3, 20.5, 11.5, 17.4)));
      let ok = 0, yaw = .6;
      for (let rd = 0; rd < 16 && ok !== 1; rd++) { const tries = (await S()).ros; if (rd) await page.waitForTimeout(6000);
      for (const yw of [.6, 1.4, 2.2, 3.0, 3.8, 4.6, 5.4]) { for (const [cx, cz] of tries) { await lookAt(cx, cz, 14, yw, .55); await page.waitForTimeout(800); ok = await g(() => window.__game.ptbNow()); if (ok !== 1 && yw === .6) console.log(nm, 'fail', cx, cz, yw, JSON.stringify((await S()).dbg), JSON.stringify((await S()).br)); if (ok === 1) { yaw = yw; console.log(nm, 'try', cx, cz, yw, ok); break; } } if (ok === 1) break; } }
      if (ok !== 1) { console.log(nm, 'no site', ok, JSON.stringify(await S())); return; }
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      for (const [st, e, n] of [['come', .5, 'come'], ['come', .97, 'meet'], ['face', .3, 'face'], ['face', .5, 'feint'], ['jump', .15, 'clash1'], ['jump', .4, 'rise2'], ['jump', .817, 'clash3'], ['jump', .97, 'feathers'], ['flee', .1, 'turn'], ['flee', .5, 'run'], ['crow', .3, 'crow'], ['crow', .6, 'crow2']]) {
        const got = await g(([st, e]) => { const G = window.__game; G.ptbHold(st, e); return G.ptbStep(60); }, [st, e]); R = await S();
        if (got !== st) { console.log(nm, 'missed', st, got, JSON.stringify(R)); continue; }
        await lookY(R.M[0], R.gy + .2, R.M[1], 3.2, yaw, .45); await page.waitForTimeout(2500); await shot(n); }
      await g(() => { const G = window.__game; G.ptbHold(null); return G.ptbStep(60); }); await page.waitForTimeout(1500); console.log(nm, 'gone', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*петух[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('ptb305')));
          }); await pg.close(); }
};
