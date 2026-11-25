// v142: a jay in autumn: flies to a tree top near the view, screeches, flies down with an acorn, digs, hides it under a leaf; three trips.
// Forced with jayNow(); DPR=2 close-ups around the bird (scr) or the cache spot (gscr).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life142-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '141'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.jay142)));
      const shot = async (n, key) => { const R = await S(); await page.screenshot({ path: SP + 'v142-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v142-' + nm + '-' + n + '.json', JSON.stringify(R[key || 'scr'])); console.log(nm, n, JSON.stringify(R)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(2.3); G.setEve(0); G.weather('clear', 999); });
      await lookAt(15, 35, 26, .4, .6); await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R)); // the forest south-west of the village
      console.log(nm, 'start', await g(() => window.__game.jayNow())); R = await S(); console.log(nm, 'state', JSON.stringify(R));
      await until(() => window.__game.jay142.st === 'perch', 60000); R = await S(); const tx = R.pos[0], tz = R.pos[2];
      await lookAt(tx, tz, 7, .6, .45); await page.waitForTimeout(300); await shot('perch');
      await until(() => window.__game.jay142.st === 'down', 60000); await page.waitForTimeout(500); await shot('down');
      await until(() => window.__game.jay142.st === 'dig', 60000); R = await S(); await lookAt(R.g[0], R.g[1], 6, .6, .6); await page.waitForTimeout(200); await shot('dig1');
      await page.waitForTimeout(500); await shot('dig2', 'gscr');
      await until(() => window.__game.jay142.st === 'cover', 60000); await page.waitForTimeout(300); await shot('cover', 'gscr');
      await until(() => window.__game.jay142.st === 'up', 60000); await page.waitForTimeout(300); await shot('up', 'gscr');
      await until(() => window.__game.jay142.n >= 2 && window.__game.jay142.st === 'dig', 90000); R = await S(); await lookAt(R.g[0], R.g[1], 6, 2.4, .6); await page.waitForTimeout(300); await shot('dig3');
      await until(() => !window.__game.jay142.on, 90000); await lookAt(tx, tz, 7, .6, .7); await page.waitForTimeout(500); await shot('leaves', 'gscr');
      R = await S(); console.log(nm, 'after', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[Сс]ойка[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('jay142')));
    }); await pg.close(); }
};
