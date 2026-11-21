// v76: the summer thunderstorm. Summer rain + a forced storm: a bolt, the flash, the thunder timer; spring rain never storms.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life76-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = () => g(() => JSON.stringify(window.__game.storm76));
      const shot = n => page.screenshot({ path: SP + 'v76-' + nm + '-' + n + '.png' });
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('rain', 999); G.cam.tx = 20; G.cam.tz = 14; G.cam.dist = 30; G.cam.yaw = .3; G.cam.pitch = .45; G.applyCam(); });
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 90000, polling: 500 }).catch(() => console.log(nm, 'timeout waiting', cond.toString().slice(6, 80)));
      await until(() => window.__game.storm76.wk > .6); await until(() => window.__game.storm76.k > .5); console.log(nm, 'summer storm', await S());
      await g(() => { window.__game.stormNow(); window.__game.stormHold(.6); }); await page.waitForTimeout(250); console.log(nm, 'bolt', await S()); await shot('bolt');
      await page.waitForTimeout(2500); console.log(nm, 'after', await S()); await shot('after');
      let b0 = JSON.parse(await S()).bolts; await page.waitForFunction(b => window.__game.storm76.bolts > b, b0, { timeout: 90000, polling: 500 }).catch(() => console.log(nm, 'no new bolt')); console.log(nm, 'storm runs by itself: bolts', b0, '->', JSON.parse(await S()).bolts, 'toast/chron', await g(() => (window.__game.chron || []).toString().includes('гроза')));
      // spring rain: no storm
      await g(() => { const G = window.__game; G.weather('clear', 999); }); await until(() => window.__game.storm76.wk < .04);
      await g(() => { const G = window.__game; G.setSeason(.3); }); await page.waitForTimeout(1500); await g(() => { window.__game.weather('rain', 999); }); await until(() => window.__game.storm76.wk > .6);
      b0 = JSON.parse(await S()); await page.waitForTimeout(25000); const b1 = JSON.parse(await S()); console.log(nm, 'spring rain: spell', b1.spell, 'bolts', b0.bolts, '->', b1.bolts);
    }); await pg.close(); }
};
