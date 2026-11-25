// v120: a magpie hops on the ground near the view, chatters, picks up a twinkling coin and carries it to a tree top. Forced with magpieNow().
// DPR=2 close-ups cropped around the magpie (scr = screen position from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life120-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '117'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.magpie120)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v120-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v120-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      const ok = await g(() => window.__game.magpieNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await lookAt(R.cpos[0], R.cpos[1], 9, .6, .5); await until(() => window.__game.magpie120.spark > 0, 20000); { const Q = await S(); await page.screenshot({ path: SP + 'v120-' + nm + '-coin.png' }); fs.writeFileSync(SP + 'v120-' + nm + '-coin.json', JSON.stringify(Q.cscr)); }
      await until(() => window.__game.magpie120.st === 'hop' || window.__game.magpie120.st === 'ground'); await page.waitForTimeout(600); R = await S(); console.log(nm, 'ground', JSON.stringify(R)); await shot('ground');
      await lookAt(R.pos[0], R.pos[2], 9, 2.4, .45); await page.waitForTimeout(150); await shot('ground2');
      await until(() => window.__game.magpie120.st === 'pick' && window.__game.magpie120.coin === 2, 60000); R = await S(); console.log(nm, 'pick', JSON.stringify(R)); await shot('pick');
      await until(() => window.__game.magpie120.st === 'perch' || window.__game.magpie120.st === 'away', 30000); await page.waitForTimeout(300); R = await S(); console.log(nm, 'perch', JSON.stringify(R)); await lookAt(R.pos[0], R.pos[2], 12, 1.2, 1.0); await page.waitForTimeout(150); await shot('perch');
      await until(() => !window.__game.magpie120.on, 60000); R = await S(); console.log(nm, 'gone', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/Сорока[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('magpie120')));
    }); await pg.close(); }
};
