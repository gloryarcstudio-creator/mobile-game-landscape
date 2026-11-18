// Performance probe: plays the bot game to a developed settlement, adds residents and decor, then times each per-frame function.
const bal = require('./bal.js');
module.exports = async (run) => {
  await bal(async (name, w, h, fn) => run('perf', w, h, async page => {
    const origLog = console.log; console.log = () => {}; await fn(page); console.log = origLog;
    await page.evaluate(() => { const g = window.__game; const {spawnFolk,obj,bld,hidden,refreshObjects}=window.__dbg; spawnFolk(15);
      let n = 0; for (let c = 0; c < g.W * 24 && n < 60; c++) { const i = c % g.W, j = (c - i) / g.W; if (g.heights[c] >= 2 && !g.obj[c] && !bld[c] && !hidden(c) && (i + j) % 3 === 0) { obj[c] = 11 + (n % 6 === 5 ? 4 : n % 3 === 0 ? 0 : 3); n++; } } refreshObjects(); g.setEve(1);
      window.__perfInit();
    });
    const probe = async (label, sec) => { await page.evaluate(() => { const P = window.__perf; Object.keys(P.t).forEach(k => { if (P.t[k] >= 0) { P.t[k] = 0; P.n[k] = 0; } }); P.frames = 0; P.render = 0; P.t0 = performance.now(); }); await page.waitForTimeout(sec * 1000);
      const r = await page.evaluate(() => { const P = window.__perf, f = P.frames || 1; const rows = Object.keys(P.t).filter(k => P.t[k] > 0).map(k => [k, P.t[k] / f, P.n[k] / f]).sort((a, b) => b[1] - a[1]); const inner = ['assignWork', 'bfsPath', 'comfort', 'checkDeeds', 'refreshWindows', 'wander', 'seekRest', 'seekFest', 'placeBlades', 'goalIdx', 'updateCoach', 'renderWork', 'save', 'drawFolk']; const js = rows.filter(r => !inner.includes(r[0])).reduce((s, r) => s + r[1], 0);
        return { frames: f, fps: f / ((performance.now() - P.t0) / 1000), renderMs: P.render / f, jsMs: js, rows: rows.map(r => r[0] + ' ' + r[1].toFixed(3) + 'ms x' + r[2].toFixed(2)), info: window.__dbg.renderer.info.render.calls + ' calls, ' + window.__dbg.renderer.info.render.triangles + ' tris, geometries ' + window.__dbg.renderer.info.memory.geometries + ', folk ' + window.__dbg.folk.length + ', buildings ' + window.__dbg.buildings.length }; });
      console.log('== ' + label + ': ' + r.frames + ' frames, ' + r.fps.toFixed(1) + ' fps, render ' + r.renderMs.toFixed(1) + ' ms, game JS ' + r.jsMs.toFixed(2) + ' ms/frame | ' + r.info); console.log('   ' + r.rows.join('\n   ')); };
    await probe('camera idle, evening', 20);
    await page.evaluate(() => { window.__game.setEve(-1); const weather = window.__dbg.weather; weather.cur = 'rain'; weather.k = 1; weather.t = 60; }); await probe('rain', 12);
    await page.click('[data-mode="build"]', { force: true }); await probe('build mode', 10);
    await page.evaluate(() => window.__game.fest(14)); await probe('festival', 10);
  }));
};
