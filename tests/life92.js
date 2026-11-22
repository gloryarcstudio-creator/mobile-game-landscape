// v92: a wedding: a couple (bride in white with a veil, groom with a hat) walks to the hall, neighbours gather, petals and hops.
// Forced with weddingNow() (the game starts one once a summer when the hall is in view). DPR=2 close-ups.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life92-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.wedding92)));
      const shot = n => page.screenshot({ path: SP + 'v92-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 250 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); });
      await lookAt(13, 14, 20, .4, .6); await page.waitForTimeout(3000);
      let n = 0; for (let k = 0; k < 8 && !n; k++) { n = await g(() => window.__game.weddingNow()); if (!n) await page.waitForTimeout(3000); }
      let R = await S(); console.log(nm, 'start', n, JSON.stringify(R));
      if (R.bride) { await lookAt(R.bride[0], R.bride[1], 6, .4, .5); await page.waitForTimeout(600); R = await S(); await lookAt(R.bride[0], R.bride[1], 6, .4, .5); await page.waitForTimeout(300); await shot('walk'); }
      await until(() => window.__game.wedding92.st === 'party', 200000); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'party', JSON.stringify(R));
      await lookAt(R.at[0], R.at[2], 9, .4, .55); await page.waitForTimeout(600); await shot('party');
      await lookAt(R.at[0], R.at[2], 9, .4 + Math.PI, .5); await page.waitForTimeout(1200); await shot('party2'); await lookAt(R.at[0], R.at[2], 9, .4 + Math.PI / 2, .5); await page.waitForTimeout(800); await shot('party3');
      await until(() => window.__game.wedding92.st === 'off', 200000); await page.waitForTimeout(3000); console.log(nm, 'after', JSON.stringify(await S()), 'chron', await g(() => (window.__game.chron || []).toString().match(/свадьб[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('wed92')));
      console.log(nm, 'again', await g(() => window.__game.weddingNow()));
    }); await pg.close(); }
};
