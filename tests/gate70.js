// v70: (1) the last open gate of the inn and the stable cannot be taken by a building, a decoration, earthwork or a staircase,
// while the other gate can; (2) travellers never walk through the long table or the benches and never step into a foreign building,
// with the ship docking and leaving at many different moments
const fs = require('fs');
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const pg = await run('gate70', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(8000);
    const g = (f, a) => page.evaluate(f, a);
    await g(() => { const G = window.__game; G.setEve(0); G.weather('clear', 999); [1, 2, 3].forEach(k => G.revealLand(k, true)); });
    const br = await g(() => window.__game.landBridge(1)); const m = br.match(/at (\d+),(\d+)->(\d+),(\d+)/); if (m) await g(a => window.__game.bridgeTo(...a), m.slice(1).map(Number)); await g(() => window.__game.sim(3));
    const place = (kind, x0, z0) => g(([kind, x0, z0]) => { const G = window.__game; G.give(80, 80, 80, 0);
      for (let r = 2; r < 22; r++) for (let j = Math.round(z0) - r; j <= Math.round(z0) + r; j++) for (let i = Math.round(x0) - r; i <= Math.round(x0) + r; i++) { if (Math.max(Math.abs(i - x0), Math.abs(j - z0)) < r - 1) continue; if (G.buildAt(kind, i, j)) return [i, j]; } return null; }, [kind, x0, z0]);
    const pi = await place('inn', 17, 30), ps = await place('stable', 23, 26);
    await g(() => { const G = window.__game; G.finishB('inn'); G.finishB('stable'); G.sim(1); G.festEnd(); });
    console.log('inn', pi, 'stable', ps);
    for (const t of ['stable', 'inn']) {
      const gc = await g(t => window.__game.gateCells(t), t); console.log(t, 'gates', JSON.stringify(gc));
      const [a, b] = gc;
      console.log(t, 'one earth job lowering both gates:', await g(([a, b]) => window.__game.earth('lower', [a[0] + a[1] * 70, b[0] + b[1] * 70]), [a, b]), '| gates after', JSON.stringify(await g(t => window.__game.gateCells(t), t)));
      // a decoration (bench, kind 'flower') on the first gate is fine while the second is open; then the second is protected
      const r1 = await g(([i, j]) => window.__game.decorWhyAt(i, j, 'flower') || 'allowed', a);
      const put = await g(([i, j]) => window.__game.decorPut('flower', i, j), a);
      const gc2 = await g(t => window.__game.gateCells(t), t);
      const r2 = await g(([i, j]) => window.__game.decorWhyAt(i, j, 'flower') || 'allowed', b);
      const r3 = await g(([i, j]) => window.__game.earthWhy(i + j * 70, 1) || 'allowed', b);
      const r4 = await g(([i, j]) => window.__game.placeWhy(i, j, 'house') || 'allowed', b);
      const r5 = await g(([i, j]) => window.__game.placeWhy(i - 1, j, 'house') || 'allowed', b);
      const r6 = await g(([i, j]) => window.__game.stairWhy({ i, j }, { i, j: j + 1 }) || 'allowed', b);
      console.log(t, '| decor on gate 1:', r1, '| put', put, '| gates now', JSON.stringify(gc2), '| decor on gate 2:', r2, '| earth on gate 2:', r3, '| house over gate 2:', r4, '|', r5, '| stairs from gate 2:', r6);
      console.log(t, 'panel:', await g(t => window.__game.panelInfo(t), t));
    }
    // travellers: dock and leave the ship at many moments, step 0.05 s, check props and cells
    const res = await g(() => { const G = window.__game, out = { steps: 0, prop: 0, propLog: [], foreign: 0, fLog: [], docks: 0, maxN: 0, arrived0: G.inn70.arrived };
      const own = G.bld[G.inn70.xy[0] + G.inn70.xy[1] * 70];
      for (let q = 0; q < 7000; q++) {
        if (q % 233 === 17) { if (G.inn70.ship === 'dock') G.shipLeave(); else { G.shipNow(); out.docks++; } }
        if (q % 500 === 3) G.innSpawn(); G.life70(.05); out.steps++;
        const L = G.gstLocal; out.maxN = Math.max(out.maxN, L.length);
        for (const [x, z, st, seat, lv, k, del, b] of L) { if (k < .05 || del) continue;
          if (b && b !== own) { out.foreign++; if (out.fLog.length < 6) out.fLog.push(q + ' ' + st + ' seat ' + seat + ' at ' + x + ',' + z + ' bld ' + b); }
          if (Math.abs(x) > 2.2 || Math.abs(z) > 2.2) continue; const r = .085;
          const inTable = Math.abs(x) < .86 + r && z > .78 - r && z < 1.22 + r, inFront = Math.abs(x) < .8 + r && z > 1.255 - r && z < 1.405 + r;
          const sx = seat === 0 ? -.45 : .4, inBack = Math.abs(x) < .8 + r && z > .595 - r && z < .745 + r && Math.abs(x - sx) > .12;
          const trough = x > -1.73 - r && x < -1.17 + r && z > 1.5 - r && z < 1.66 + r, barrel = Math.hypot(x - 1.6, z - 1.5) < .13 + r || Math.hypot(x - 1.78, z - 1.12) < .13 + r;
          if (inTable || inFront || inBack || trough || barrel) { out.prop++; if (out.propLog.length < 8) out.propLog.push(q + ' ' + st + ' seat ' + seat + ' lv ' + lv + ' at ' + x + ',' + z + (inTable ? ' table' : inFront ? ' front bench' : inBack ? ' back bench' : trough ? ' trough' : ' barrel')); } } }
      out.inn = G.inn70; return out; });
    console.log('travellers:', JSON.stringify(res));
  }); await pg.close();
};
