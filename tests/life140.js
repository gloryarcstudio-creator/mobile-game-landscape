// v140: a badger comes out of its sett at a forest edge at dusk, sniffs, wanders, digs, and goes back in when the dusk ends.
// Forced with badgerNow() at eve .5 in summer; DPR=2 close-ups around the badger (scr from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life140-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '139'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.badger140)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v140-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v140-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); console.log(nm, n, JSON.stringify(R)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.5); G.weather('clear', 999); });
      await lookAt(15, 35, 26, .4, .6); await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      await g(() => window.__game.badgerNow()); await until(() => window.__game.badger140.st !== 'off', 30000); R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await lookAt(R.x, R.z, 7, .4, .75); await page.waitForTimeout(300); await shot('out1'); await page.waitForTimeout(500); await shot('out2');
      await until(() => window.__game.badger140.st === 'sniff', 30000); await shot('sniff');
      await until(() => window.__game.badger140.st === 'walk', 30000); await page.waitForTimeout(1200); R = await S(); await lookAt(R.x, R.z, 7, .4, .75); await shot('walk');
      await until(() => window.__game.badger140.st === 'dig', 90000); await page.waitForTimeout(700); R = await S(); await lookAt(R.x, R.z, 7, .4 + Math.PI / 2, .7); await page.waitForTimeout(300); await shot('dig1'); await page.waitForTimeout(500); await shot('dig2');
      await g(() => window.__game.setEve(0)); await until(() => window.__game.badger140.st === 'in', 90000); R = await S(); await lookAt(R.x, R.z, 7, .4, .75); await shot('in');
      await until(() => window.__game.badger140.st === 'off', 60000); R = await S(); console.log(nm, 'after', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/барсук[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('badger140')));
      await g(() => { const G = window.__game; G.setSeason(3.5); G.setEve(.5); G.badgerNow(); }); await page.waitForTimeout(4000); console.log(nm, 'winter', JSON.stringify(await S()));
    }); await pg.close(); }
};
