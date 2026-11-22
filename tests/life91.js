// v91: wild boars: a sow with four striped piglets roots at the forest edge (late summer, autumn), digs with earth flying and dug patches,
// a startled family runs off into the wood. DPR=2 close-ups.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life91-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = () => g(() => JSON.stringify(window.__game.boar91));
      const shot = n => page.screenshot({ path: SP + 'v91-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 250 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(2.3); G.setEve(0); G.weather('clear', 999); });
      await lookAt(15, 35, 26, .4, .6); await page.waitForTimeout(3000); await g(() => window.__game.boarNow());
      await until(() => window.__game.boar91.st !== 'off'); await until(() => window.__game.boar91.vis > .9); let R = JSON.parse(await S()); console.log(nm, 'walk', JSON.stringify(R));
      await lookAt(R.at[0], R.at[1], 7, .4, .55); await page.waitForTimeout(1200); R = JSON.parse(await S()); await lookAt(R.at[0], R.at[1], 7, .4, .55); await shot('walk');
      await until(() => window.__game.boar91.st === 'dig', 120000); await page.waitForTimeout(900); R = JSON.parse(await S()); await lookAt(R.at[0], R.at[1], 6, .4 + Math.PI / 2, .5); await page.waitForTimeout(400); console.log(nm, 'dig', await S()); await shot('dig');
      await until(() => window.__game.boar91.patch > 1, 200000); R = JSON.parse(await S()); console.log(nm, 'patch', JSON.stringify(R)); await lookAt(R.at[0], R.at[1], 7, .4, .6); await page.waitForTimeout(400); await shot('patch');
      await g(() => window.__game.boarScare()); await page.waitForTimeout(1200); R = JSON.parse(await S()); console.log(nm, 'run', JSON.stringify(R)); await lookAt(R.at[0], R.at[1], 8, .4, .6); await page.waitForTimeout(300); await shot('run');
      await until(() => window.__game.boar91.st === 'off', 120000); console.log(nm, 'gone', await S());
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/кабан[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('boar91')));
      await g(() => { const G = window.__game; G.setSeason(3.5); G.boarNow(); }); await page.waitForTimeout(5000); console.log(nm, 'winter', await S());
    }); await pg.close(); }
};
