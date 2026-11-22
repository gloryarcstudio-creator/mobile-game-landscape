// v99: in winter a resident lays a rug on the fresh snow by a house, beats it face down, flips it face up and beats it again,
// rolls it up and carries it home; a grey print stays on the snow. Forced with rugNow(). DPR=2 close-ups of each step.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life99-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.rug99)));
      const shot = n => page.screenshot({ path: SP + 'v99-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 100 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.5); G.setEve(0); G.weather('clear', 999); });
      await lookAt(14, 16, 24, .4, .86); await page.waitForTimeout(1500);
      let ok = 0; for (let k = 0; k < 8 && !ok; k++) { ok = await g(() => window.__game.rugNow()); if (!ok) await page.waitForTimeout(1000); }
      let R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      const C = [R.cell[0] + .5 + R.d[0] * .25, R.cell[1] + .5 + R.d[1] * .25], yaw = Math.atan2(R.d[0], R.d[1]);
      await lookAt(C[0], C[1], 16, yaw, .7); await page.waitForTimeout(300); await shot('walk');
      await until(() => window.__game.rug99.st === 'lay' && window.__game.rug99.e > 1, 90000); R = await S(); console.log(nm, 'lay', JSON.stringify(R));
      await lookAt(C[0], C[1], 9, yaw + .3, .55); await shot('lay');
      await until(() => window.__game.rug99.st === 'beat1' && window.__game.rug99.e > 2.6, 30000); R = await S(); console.log(nm, 'beat1', JSON.stringify(R)); await shot('beat1');
      await until(() => window.__game.rug99.st === 'flip' && window.__game.rug99.e > 6.75, 30000); R = await S(); console.log(nm, 'flip', JSON.stringify(R)); await shot('flip');
      await until(() => window.__game.rug99.st === 'beat2' && window.__game.rug99.e > 8.4, 30000); R = await S(); console.log(nm, 'beat2', JSON.stringify(R)); await shot('beat2');
      await lookAt(C[0], C[1], 9, yaw + Math.PI / 2, .5); await page.waitForTimeout(400); await shot('side');
      await lookAt(C[0], C[1], 9, yaw + .3, .6);
      await until(() => window.__game.rug99.st === 'roll', 30000); await page.waitForTimeout(300); R = await S(); console.log(nm, 'roll', JSON.stringify(R)); await shot('roll');
      await until(() => window.__game.rug99.st === 'off', 30000); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'after', JSON.stringify(R)); await shot('after');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/ков[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('rug99')));
    }); await pg.close(); }
};
