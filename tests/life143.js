// v143: ice harvesting: a resident pulls a sledge to a frozen pond near the view, saws three ice blocks, stacks them and hauls the sledge home.
// Forced with icecutNow(); DPR=2 close-ups of the sledge on the way, the saw and the cut line, the lifted block, the loaded sledge and the haul.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life143-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '143'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.icecut143)));
      const shot = n => page.screenshot({ path: SP + 'v143-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.5); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(6000); let R = await S(); console.log(nm, 'winter', JSON.stringify(R));
      let ok = await g(() => window.__game.icecutNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await page.waitForTimeout(5000); R = await S(); console.log(nm, 'go', JSON.stringify(R)); if (R.fpos) { await lookAt(R.fpos[0], R.fpos[1], 9, .7, .5); await page.waitForTimeout(300); await shot('go'); }
      await until(() => window.__game.icecut143.st === 'park', 120000); R = await S(); console.log(nm, 'park', JSON.stringify(R)); await lookAt((R.hpos[0] + R.apos[0]) / 2, (R.hpos[1] + R.apos[1]) / 2, 9, .7, .5);
      await until(() => window.__game.icecut143.st === 'saw'); await until(() => window.__game.icecut143.cut > .6); R = await S(); console.log(nm, 'saw', JSON.stringify(R)); await shot('saw');
      await until(() => window.__game.icecut143.st === 'lift'); await page.waitForTimeout(500); R = await S(); console.log(nm, 'lift', JSON.stringify(R)); await shot('lift');
      await until(() => window.__game.icecut143.st === 'carry'); await page.waitForTimeout(600); R = await S(); console.log(nm, 'carry', JSON.stringify(R)); await shot('carry');
      await until(() => window.__game.icecut143.load >= 2, 120000); await page.waitForTimeout(400); R = await S(); console.log(nm, 'load2', JSON.stringify(R)); await shot('load2');
      await lookAt(R.apos[0], R.apos[1], 3.6, 1.3, .62); await page.waitForTimeout(300); await shot('close');
      await lookAt((R.hpos[0] + R.apos[0]) / 2, (R.hpos[1] + R.apos[1]) / 2, 9, .7, .5);
      await until(() => window.__game.icecut143.st === 'haul', 150000); await page.waitForTimeout(4000); R = await S(); console.log(nm, 'haul', JSON.stringify(R)); if (R.fpos) { await lookAt(R.fpos[0], R.fpos[1], 9, .7, .5); await page.waitForTimeout(300); } await shot('haul');
      await until(() => window.__game.icecut143.st === 'gone', 120000); R = await S(); console.log(nm, 'gone', JSON.stringify(R)); await shot('gone');
      await until(() => window.__game.icecut143.st === 'off', 30000); await page.waitForTimeout(500); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      await lookAt(R.hpos[0], R.hpos[1], 9, .7, .5); await page.waitForTimeout(300); await shot('end');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/лёд[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('icecut143')));
    }); await pg.close(); }
};
