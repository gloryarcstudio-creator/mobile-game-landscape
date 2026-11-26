// v260: «Штандер». cepNow() sends up to six home kids to one cell; kidSim steps to fixed moments of a round (toss, ball up and scatter, catch, jumps, throw).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life263-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '263'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.cep263)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v263-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v263-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const seek = async (pred, sec) => { const ok = await g(([p, sec]) => { const G = window.__game, f = new Function('R', 'return ' + p); for (let k = 0; k < sec / .05; k++) { const R = G.cep263; if (f(R)) return true; if (!R.cells) return false; G.kidSim(.05); } return false; }, [pred, sec]); if (!ok) console.log(nm, "seek failed", pred); await page.waitForTimeout(400); return ok; };
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(2500); console.log(nm, 'before', JSON.stringify(await S()));
      let tot = 0; for (const [cx, cz] of [[16, 16], [21, 28], [28, 22], [12, 20]]) { await lookAt(cx, cz, 14, .6, .55); await page.waitForTimeout(300); const k = await g(() => window.__game.cepNow()); tot += k; console.log(nm, 'try', cx, cz, k); if (tot) break; }
      if (!tot) return;
      for (let k = 0; k < 25 && (await S()).kids.length < 4; k++) { await page.waitForTimeout(2500); tot += await g(() => window.__game.cepNow()); }
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      const aim = async () => { await until(() => window.__game.cep263.kids.filter(k => k[0] === 'play').length >= 4, 150000); await until(() => window.__game.cep263.on, 30000); R = await S();
        const c = R.cell, ci = c % 70, cj = Math.floor(c / 70), y = R.gy; await lookY(ci + .5, (y || 1.2) + .1, cj + .5, 4.5, .6, .5); await page.waitForTimeout(300); };
      const again = async () => { console.log(nm, 'again', JSON.stringify(await S())); await until(() => window.__game.cep263.cells === 0, 60000); await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(500);
        for (let k = 0; k < 25 && (await S()).kids.length < 4; k++) { await g(() => window.__game.cepNow()); await page.waitForTimeout(2500); } await aim(); };
      await aim(); await shot('start');
      for (let k = 0; k < 12 && (await S()).kids.filter(k => k[0] === 'play').length < 6; k++) { await g(() => window.__game.cepNow()); await page.waitForTimeout(2500); }
      const at = async (pred, n) => { if (await seek(pred, 40)) await shot(n); };
      await at("R.ph==='chant'&&R.q>1.3", 'chant'); await at("R.ph==='step'&&R.q>2.6", 'step'); await at("R.ph==='run'&&R.q>3.3", 'run');
      await at("R.ph==='run'&&R.q>3.95", 'hit'); await at("R.ph==='regroup'&&R.q>4.6", 'regroup'); await at("R.ph==='end'&&R.q>5.6", 'end');
      if (await seek("R.rd>=1&&R.ph==='run'&&R.q>3.95", 40)) await shot('hit2');
      if (await seek("R.rd>=2&&R.ph==='run'&&R.q>3.95", 40)) await shot('hit3');
      if (await seek("R.rd>=6", 120)) console.log(nm, 'rounds', JSON.stringify(await S()));
      console.log(nm, 'after', JSON.stringify(await S()));
      await page.waitForTimeout(3000);
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/«Цепи кованые»[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('cep263')));
      await g(() => window.__game.setSeason(3.3)); await until(() => window.__game.cep263.cells === 0, 120000); console.log(nm, 'winter', JSON.stringify(await S()));
    }); await pg.close(); }
};
