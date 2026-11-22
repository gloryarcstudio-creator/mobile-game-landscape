// v83: a crocodile in the jungle: lurks in a pond (eyes above water), climbs a bank, basks with open jaws, snaps, slides back.
// Green valley: none. DPR=2 close-ups.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life83-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = () => g(() => JSON.stringify(window.__game.croc83));
      const shot = n => page.screenshot({ path: SP + 'v83-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 250 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setBiome('jungle'); G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.reedsNow(); });
      await lookAt(20, 14, 24, .4, .6); await page.waitForTimeout(3000); await g(() => window.__game.crocNow());
      await until(() => window.__game.croc83.st === 'lurk'); const R = JSON.parse(await S()); console.log(nm, 'lurk', JSON.stringify(R));
      await lookAt(R.at[0], R.at[1], 7, .4, .7); await page.waitForTimeout(1500); await shot('lurk');
      await g(() => window.__game.crocBask()); await until(() => window.__game.croc83.st === 'bask'); await lookAt(R.g[0], R.g[1], 7, .4 + Math.PI / 4, .6); await page.waitForTimeout(2500); console.log(nm, 'bask', await S()); await shot('bask');
      await until(() => window.__game.croc83.snaps > 0); console.log(nm, 'snap', await S());
      await until(() => window.__game.croc83.st === 'lurk'); console.log(nm, 'back in', await S(), 'chron', await g(() => (window.__game.chron || []).toString().includes('крокодил')));
      await g(() => window.__game.setBiome('meadow')); await page.waitForTimeout(2000); console.log(nm, 'meadow', await S());
    }); await pg.close(); }
};
