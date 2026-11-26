// v200: fox cubs play at a den at a forest edge in late spring: the vixen sits, the cubs chase, pounce, wrestle and tumble; she brings
// a mouse and the cubs scramble for it; then all go home into the den. Forced with foxcubsNow(); DPR=2 close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life200-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '200'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.foxcubs200)));
      const shot = n => page.screenshot({ path: SP + 'v200-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const snap = async n => { const R = await S(); fs.writeFileSync(SP + 'v200-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); await shot(n); return R; };
      const until = (cond, ms, arg) => page.waitForFunction(cond, arg === undefined ? null : arg, { timeout: ms || 60000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 110)));
      const YAW = .4, look = async (d, p) => { const R = await S(); if (R.pc) await lookAt(R.pc[0], R.pc[1], d || 4.5, YAW, p || .7); };
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(.6); G.setEve(.2); G.weather('clear', 999); });
      await g(() => window.__game.bearLeave()); await lookAt(15, 35, 22, YAW, .6); await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[26, 34], [15, 35], [20, 26], [14, 30], [30, 20], [34, 28], [20, 40], [10, 40], [30, 40], [36, 16], [12, 20], [24, 12]]) for (let k = 0; k < 3 && ok !== true; k++) {
        await lookAt(cx, cz, 22, YAW, .6); await page.waitForTimeout(400); ok = await g(() => window.__game.foxcubsNow()); console.log(nm, 'try', cx, cz, ok); }
      if (ok !== true) return;
      for (let tries = 0; tries < 4; tries++) {
        R = await S(); console.log(nm, 'start', JSON.stringify(R));
        await look(4.5, .7); await until(() => window.__game.foxcubs200.v && window.__game.foxcubs200.v.st === 'emerge', 20000); await page.waitForTimeout(600); await snap('emerge');
        await until(() => window.__game.foxcubs200.st !== 'on' || window.__game.foxcubs200.cubs.length && window.__game.foxcubs200.cubs.every(c => c.vis > .99), 30000); R = await S();
        if (R.st === 'on') break; console.log(nm, 'ended early', R.why);
        await until(() => window.__game.foxcubs200.st === 'off', 30000); ok = 0;
        for (let k = 0; k < 12 && ok !== true; k++) { const [cx, cz] = [[15, 35], [26, 34], [20, 26], [14, 30]][k % 4]; await lookAt(cx, cz, 22, YAW, .6); await g(() => window.__game.bearLeave()); await page.waitForTimeout(1500); ok = await g(() => window.__game.foxcubsNow()); console.log(nm, 'retry', cx, cz, ok); }
        if (ok !== true) return; }
      await page.waitForTimeout(800); R = await snap('out'); console.log(nm, 'out', JSON.stringify(R));
      await page.waitForTimeout(4000); R = await snap('play1'); console.log(nm, 'play1', JSON.stringify(R));
      await until(() => window.__game.foxcubs200.cubs.some(c => c.st === 'wrestle' && c.rear > .7), 90000); R = await snap('wrestle'); console.log(nm, 'wrestle', JSON.stringify(R));
      await until(() => window.__game.foxcubs200.cubs.some(c => c.st === 'tumble' && Math.abs(c.roll) > 1), 90000); R = await snap('tumble'); console.log(nm, 'tumble', JSON.stringify(R));
      await g(() => window.__game.foxcubsHunt());
      await until(() => window.__game.foxcubs200.mouse === 'mouth', 90000); await page.waitForTimeout(500); R = await S(); if (!R.v) return; await lookAt(R.v.x, R.v.z, 4, YAW, .7); await page.waitForTimeout(200); R = await snap('mouth'); console.log(nm, 'mouth', JSON.stringify(R));
      await until(() => window.__game.foxcubs200.mouse === 'cub', 90000); await look(4.5, .7); await page.waitForTimeout(600); R = await snap('carry'); console.log(nm, 'carry', JSON.stringify(R));
      await until(() => window.__game.foxcubs200.cubs.some(c => c.st === 'eat'), 30000); await page.waitForTimeout(500); R = await snap('eat'); console.log(nm, 'eat', JSON.stringify(R));
      await g(() => window.__game.foxcubsHome()); await page.waitForTimeout(1500); R = await snap('home'); console.log(nm, 'home', JSON.stringify(R));
      await until(() => window.__game.foxcubs200.st === 'gone', 60000); R = await snap('gone'); console.log(nm, 'gone', JSON.stringify(R));
      await until(() => window.__game.foxcubs200.st === 'off', 30000); R = await S(); console.log(nm, 'after', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/лисят[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('foxcub200')));
      await g(() => { const G = window.__game; G.setSeason(3.5); }); await page.waitForTimeout(500); console.log(nm, 'winter', await g(() => window.__game.foxcubsNow()));
    }); await pg.close(); }
};
