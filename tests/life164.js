// v164: nest box and starlings: in spring a resident nails a nest box to a tree near the view (five knocks), then a pair of
// starlings pecks on the lawn, sings on the perch and slips into the hole. Forced with nestboxNow(); close-ups follow the box.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life164-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '164'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.nestbox164)));
      const shot = n => page.screenshot({ path: SP + 'v164-' + nm + '-' + n + '.png' });
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 100 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const centre = async (d) => { await g(([d]) => { const G = window.__game, R = G.nestbox164; if (R.box) { G.cam.tx = R.box[0]; G.cam.tz = R.box[2]; G.cam.dist = d; G.applyCam(); } }, [d]); };
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(.3); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[20, 14], [16, 16], [21, 28], [28, 22], [15, 35], [30, 36], [8, 30], [34, 14]]) {
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.nestboxNow(); }, [cx, cz]); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      await until(() => window.__game.nestbox164.st === 'hang', 240000); R = await S(); console.log(nm, 'hang', JSON.stringify(R));
      await centre(9); await until(() => window.__game.nestbox164.knocks >= 2, 60000); R = await S(); console.log(nm, 'knock', JSON.stringify(R)); await shot('knock');
      await until(() => window.__game.nestbox164.boxes >= 1, 60000); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'hung', JSON.stringify(R)); await shot('box');
      await until(() => window.__game.nestbox164.sl, 120000); R = await S(); console.log(nm, 'sl', JSON.stringify(R));
      await until(() => window.__game.nestbox164.birds.includes('ground'), 120000); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'ground', JSON.stringify(R)); await shot('ground');
      await until(() => window.__game.nestbox164.birds.includes('perch'), 180000); await page.waitForTimeout(600); R = await S(); console.log(nm, 'perch', JSON.stringify(R)); await shot('perch');
      await until(() => window.__game.nestbox164.ins >= 2, 240000); R = await S(); console.log(nm, 'ins', JSON.stringify(R));
      await until(() => window.__game.nestbox164.birds.includes('perch'), 120000); await page.waitForTimeout(300); await shot('perch2');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/(скворечник|скворцы)[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('nbox164')));
    }); await pg.close(); }
};
