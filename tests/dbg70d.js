// v70: the stable's cart over many stable spots and site layouts (a house beside the gates, on the paddock side, straight ahead, far off).
// Steps the game 0.05 s at a time and counts lost trips, fades, foreign/water cells under the horse, its muzzle and the cart, and the paddock fence
const fs = require('fs');
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const pg = await run('dbg70d', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(8000);
    const g = (f, a) => page.evaluate(f, a);
    await g(() => { const G = window.__game; G.setEve(0); G.weather('clear', 999); [1, 2, 3].forEach(k => G.revealLand(k, true)); });
    const br = await g(() => window.__game.landBridge(1)); const m = br.match(/at (\d+),(\d+)->(\d+),(\d+)/); if (m) await g(a => window.__game.bridgeTo(...a), m.slice(1).map(Number)); await g(() => window.__game.sim(3));
    const LAY = [[3, 4], [-1, 4], [1, 6], [5, 2], [-4, 2], [2, 8], [-3, 6], [6, 6], [-7, -6], [-4, -5], [-6, 0], [-5, 4], [4, -4], [0, 5]];
    const tot = { stables: 0, trips: 0, lost: 0, notHome: 0, hideEv: 0, bad: 0, fence: 0, amax: 0, logs: [] };
    const cand = []; for (let j = 4; j < 41; j += 3) for (let i = 4; i < 67; i += 3) cand.push([i, j]);
    for (const [ci, cj] of cand) {
      if (tot.stables >= 24) break;
      const ok = await g(([i, j]) => { const G = window.__game; G.give(99, 99, 99, 0); return G.buildAt('stable', i, j); }, [ci, cj]);
      if (!ok) continue; tot.stables++;
      await g(() => { const G = window.__game; G.finishB('stable'); G.sim(.5); });
      for (const [dx, dz] of LAY) {
        const hp = await g(([x0, z0]) => { const G = window.__game; G.give(99, 99, 99, 0);
          for (let r = 0; r < 3; r++) for (let j = z0 - r; j <= z0 + r; j++) for (let i = x0 - r; i <= x0 + r; i++) { if (Math.max(Math.abs(i - x0), Math.abs(j - z0)) < r) continue; if (G.buildAt('house', i, j)) return [i, j]; } return null; }, [ci + dx, cj + dz]);
        if (!hp) continue;
        const r = await g(() => { const G = window.__game, o = { seq: [], hideEv: 0, why: [], bad: 0, badLog: [], fence: 0, amax: 0 }; let prev = null, left = false;
          const B = G.bld, own0 = G.stable70.own; const badCell = (c) => (B[c] && B[c] !== own0) || G.hiddenAt(c) || (!G.walkAt(c) && B[c] !== own0);
          G.cartGo();
          for (let q = 0; q < 2000; q++) { G.life70(.05); const c = G.stable70; if (c.cart !== (o.seq[o.seq.length - 1] || '')) o.seq.push(c.cart);
            if (c.cart !== 'home') left = true; if (c.rv && !(prev && prev.rv)) o.rev = (o.rev || 0) + 1;
            if (c.k < .5 && c.cart === 'go' && prev && prev.k >= .5) { o.hideEv++; if (o.why.length < 3) o.why.push((c.rh[0] - c.p[0]).toFixed(2) + ',' + (c.rh[1] - c.p[1]).toFixed(2) + ' ' + c.next + ' ' + c.why); }
            if (prev && c.k > .99 && prev.k > .99) { const da = Math.hypot(c.ax[0] - prev.ax[0], c.ax[1] - prev.ax[1]); o.amax = Math.max(o.amax, da); if (da > .075 && (o.jl = o.jl || []).length < 3) o.jl.push('JUMP ' + q + ' ' + da.toFixed(3) + ' ' + prev.cart + (prev.pv ? '(pv)' : '') + (prev.rv ? '(rv)' : '') + '->' + c.cart + (c.pv ? '(pv)' : '') + (c.rv ? '(rv)' : '') + ' a ' + prev.a + '->' + c.a + ' h ' + prev.xz + '->' + c.xz + ' ax ' + prev.ax + '->' + c.ax); }
            if (c.k > .99 && c.cart !== 'lost') { const fx = Math.sin(c.a), fz = Math.cos(c.a), pts = { horse: [c.rh[0], c.rh[1]], muzzle: [c.rh[0] + fx * .5, c.rh[1] + fz * .5], axle: [c.rc[0], c.rc[1]], rear: [c.rc[0] - fx * .34, c.rc[1] - fz * .34] }, cells = { horse: G.cellW(c.rh[0], c.rh[1]), muzzle: G.cellW(c.rh[0] + fx * .5, c.rh[1] + fz * .5), axle: G.cellW(c.rc[0], c.rc[1]), rear: G.cellW(c.rc[0] - fx * .34, c.rc[1] - fz * .34) };
              for (const k in cells) if (badCell(cells[k])) { const dp = G.depthW(pts[k][0], pts[k][1]); o.dmax = Math.max(o.dmax || 0, dp); if (dp > .12) { o.bad++; if (o.badLog.length < 3) o.badLog.push(q + ' ' + k + ' ' + c.cart + (c.pv ? ' pv' : '') + (c.rv ? ' rv' : '') + ' cell ' + (cells[k] % 70) + ',' + Math.floor(cells[k] / 70) + ' bld ' + B[cells[k]] + ' depth ' + dp.toFixed(2)); } else o.edge = (o.edge || 0) + 1; }
              const lx = c.rh[0] - c.p[0], lz = c.rh[1] - c.p[1], cx = c.rc[0] - c.p[0], cz = c.rc[1] - c.p[1], wl = Math.min(cx - .3 * Math.abs(fz), cx + .3 * Math.abs(fz));
              const px = -fz, pz = fx, FP = [[lx + fx * .24 + px * .09, lz + fz * .24 + pz * .09], [lx + fx * .24 - px * .09, lz + fz * .24 - pz * .09], [lx - fx * .24 + px * .09, lz - fz * .24 + pz * .09], [lx - fx * .24 - px * .09, lz - fz * .24 - pz * .09], [cx + px * .3, cz + pz * .3], [cx - px * .3, cz - pz * .3], [cx - fx * .35 + px * .27, cz - fz * .35 + pz * .27], [cx - fx * .35 - px * .27, cz - fz * .35 - pz * .27]];
              for (const [x, z] of FP) if (x > -1.85 + .02 && x < -.15 - .02 && z > -.4 + .02 && z < 1.85 - .02) { o.fence++; if ((o.fl = o.fl || []).length < 3) o.fl.push(q + ' ' + c.cart + (c.pv ? ' pv' : '') + (c.rv ? ' rv' : '') + ' at ' + x.toFixed(2) + ',' + z.toFixed(2)); break; } }
            if (left && c.cart === 'home' && !o.home) o.home = q; prev = c; if (o.home && prev && c.cart === 'home' && Math.hypot(c.ax[0] - (o.lastAx || [0, 0])[0], c.ax[1] - (o.lastAx || [0, 0])[1]) < 1e-4) break; o.lastAx = c.ax; }
          o.end = G.stable70; return o; });
        tot.trips++; tot.rev = (tot.rev || 0) + (r.rev || 0); tot.edge = (tot.edge || 0) + (r.edge || 0); if (r.seq.includes('lost')) tot.lost++; if (!r.home) tot.notHome++; tot.hideEv += r.hideEv; tot.bad += r.bad; tot.fence += r.fence; tot.amax = Math.max(tot.amax, r.amax);
        if (r.jl) tot.jl = (tot.jl || []).concat(r.jl.map(x => 'stable ' + ci + ',' + cj + ' house ' + hp + ' ' + x));
        if (r.seq.includes('lost') || r.bad || r.fence || r.hideEv || !r.home || r.rev) tot.logs.push('stable ' + ci + ',' + cj + ' house ' + hp + ' ' + r.seq.join('>') + ' kind ' + r.end.kind + ' rev ' + (r.rev || 0) + ' hides ' + r.hideEv + ' ' + JSON.stringify(r.why) + ' bad ' + r.bad + ' ' + JSON.stringify(r.badLog) + ' fence ' + r.fence + ' ' + JSON.stringify(r.fl || []) + (r.home ? '' : ' NOT HOME'));
        await g(() => { const G = window.__game; G.razeT('house'); G.sim(.2); });
      }
      await g(() => { const G = window.__game; G.razeT('stable'); G.sim(.2); });
    }
    for (const l of tot.logs) console.log(l); for (const l of (tot.jl || [])) console.log(l); delete tot.jl;
    delete tot.logs; console.log('TOTAL', JSON.stringify(tot));
  }); await pg.close();
};
