// v78: beavers. Green valley, summer: the lodge at a bank with trees; the beaver swims out (tail slap), gnaws a shore tree, carries a branch
// home, dives in. Winter: it stays in. DPR=2 gives close-ups (lodge, swim, gnaw, carry).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life78-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = () => g(() => JSON.stringify(window.__game.beaver78));
      const shot = n => page.screenshot({ path: SP + 'v78-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 90000, polling: 250 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(1500); const R = JSON.parse(await S()); console.log(nm, 'summer', JSON.stringify(R));
      if (!R.lodge) return;
      await lookAt(R.L[0], R.L[1], 11, .4, .55); await g(() => window.__game.beaverNow(true)); await page.waitForTimeout(800); console.log(nm, 'out', await S()); await shot('lodge');
      await until(() => window.__game.beaver78.slaps > 0); await page.waitForTimeout(300); console.log(nm, 'slap', await S()); await shot('slap');
      await until(() => window.__game.beaver78.st === 'gnaw'); const G1 = JSON.parse(await S()).g; await lookAt(G1[0], G1[1], 9, .4, .5); await page.waitForTimeout(1500); console.log(nm, 'gnaw', await S()); await shot('gnaw');
      await until(() => window.__game.beaver78.st === 'back'); await page.waitForTimeout(1500); const A = JSON.parse(await S()).at; await lookAt(A[0], A[1], 9, .4, .5); await page.waitForTimeout(400); console.log(nm, 'carry', await S()); await shot('carry');
      await until(() => window.__game.beaver78.sticks > 0, 180000); console.log(nm, 'home', await S(), 'chron', await g(() => (window.__game.chron || []).toString().includes('бобр')));
      await g(() => { window.__game.setSeason(3.4); }); await page.waitForTimeout(2000); await g(() => window.__game.beaverNow()); await page.waitForTimeout(3000); console.log(nm, 'winter', await S());
    }); await pg.close(); }
};
