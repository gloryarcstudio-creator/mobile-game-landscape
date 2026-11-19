// v70: the stable's cart as a horse pulling a cart along the horse's own track. Steps the game 0.05 s at a time over several
// deliveries and checks: no jumps of the horse or the axle, the hitch length stays the same, neither the horse, its muzzle nor the
// axle stands in a foreign building, in the water or under clouds, and inside the stable yard nothing goes through the paddock fence
const fs = require('fs');
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const pg = await run('dbg70c', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(8000);
    const g = (f, a) => page.evaluate(f, a);
    await g(() => { const G = window.__game; G.setEve(0); G.weather('clear', 999); [1, 2, 3].forEach(k => G.revealLand(k, true)); });
    const br = await g(() => window.__game.landBridge(1)); const m = br.match(/at (\d+),(\d+)->(\d+),(\d+)/); if (m) await g(a => window.__game.bridgeTo(...a), m.slice(1).map(Number)); await g(() => window.__game.sim(3));
    const place = (kind, x0, z0) => g(([kind, x0, z0]) => { const G = window.__game; G.give(80, 80, 80, 0);
      for (let r = 2; r < 22; r++) for (let j = Math.round(z0) - r; j <= Math.round(z0) + r; j++) for (let i = Math.round(x0) - r; i <= Math.round(x0) + r; i++) { if (Math.max(Math.abs(i - x0), Math.abs(j - z0)) < r - 1) continue; if (G.buildAt(kind, i, j)) return [i, j]; } return null; }, [kind, x0, z0]);
    const ps = await place('stable', 23, 26); await g(() => { const G = window.__game; G.finishB('stable'); G.sim(1); G.festEnd(); });
    console.log('stable at', ps); if (!ps) return;
    const sx = ps[0] + 1, sz = ps[1] + 1;
    const spots = [[sx + 6, sz + 3], [sx - 6, sz + 4], [sx + 1, sz + 8], [sx + 7, sz - 4], [sx - 5, sz - 3]];
    const hs = []; for (const [x, z] of spots) hs.push(await place('house', x, z)); console.log('house sites', JSON.stringify(hs));
    const tot = { hmax: 0, amax: 0, ldev: 0, bad: 0, badLog: [], fence: 0, fenceLog: [], trips: 0, pivots: 0, states: {} };
    for (let round = 0; round < spots.length + 1; round++) {
      const r = await g(() => { const G = window.__game, o = { hmax: 0, amax: 0, ldev: 0, bad: 0, badLog: [], fence: 0, fenceLog: [], pivots: 0, seq: [] }; let prev = null, pv = false, left = false;
        const B = G.bld, own0 = G.stable70.own;
        const badCell = (c) => (B[c] && B[c] !== own0) || G.hiddenAt(c) || (!G.walkAt(c) && B[c] !== own0);
        G.cartGo();
        for (let q = 0; q < 1600; q++) { G.life70(.05); const c = G.stable70; if (c.cart !== (o.seq[o.seq.length - 1] || '')) o.seq.push(c.cart);
          if (c.cart !== 'home') left = true; if (c.pv && !pv) o.pivots++; pv = c.pv; if (c.rv && !(prev && prev.rv)) o.rev = (o.rev || 0) + 1; if (c.k < .5 && c.cart === 'go') { o.hidden = (o.hidden || 0) + 1; if (prev && prev.k >= .5) (o.hl = o.hl || []).push(q + ' local ' + (c.rh[0] - c.p[0]).toFixed(2) + ',' + (c.rh[1] - c.p[1]).toFixed(2) + ' next ' + c.next + ' why ' + c.why); }
          if (prev && c.k > .99 && prev.k > .99) { const dh = Math.hypot(c.xz[0] - prev.xz[0], c.xz[1] - prev.xz[1]), da = Math.hypot(c.ax[0] - prev.ax[0], c.ax[1] - prev.ax[1]); o.hmax = Math.max(o.hmax, dh); o.amax = Math.max(o.amax, da); if (da > .07 && (o.jl = o.jl || []).length < 4) o.jl.push('AXLE JUMP ' + q + ' ' + da.toFixed(3) + ' ' + prev.cart + (prev.pv ? '(pv)' : '') + '->' + c.cart + (c.pv ? '(pv)' : '') + ' ax ' + prev.ax + '->' + c.ax + ' h ' + prev.xz + '->' + c.xz + ' a ' + prev.a + '->' + c.a); }
          const L = Math.hypot(c.xz[0] - c.ax[0], c.xz[1] - c.ax[1]); o.ldev = Math.max(o.ldev, Math.abs(L - .744));
          if (c.k > .99) { const fx = Math.sin(c.a), fz = Math.cos(c.a), pts = { horse: [c.rh[0], c.rh[1]], muzzle: [c.rh[0] + fx * .5, c.rh[1] + fz * .5], axle: [c.rc[0], c.rc[1]], rear: [c.rc[0] - fx * .34, c.rc[1] - fz * .34] }, cells = { horse: G.cellW(c.rh[0], c.rh[1]), muzzle: G.cellW(c.rh[0] + fx * .5, c.rh[1] + fz * .5), axle: G.cellW(c.rc[0], c.rc[1]), rear: G.cellW(c.rc[0] - fx * .34, c.rc[1] - fz * .34) };
            for (const k in cells) if (badCell(cells[k])) { const dp = G.depthW(pts[k][0], pts[k][1]); if (dp > .12) { o.bad++; if (o.badLog.length < 10) o.badLog.push(q + ' ' + k + ' ' + c.cart + (c.pv ? ' pivot' : '') + (c.rv ? ' rv' : '') + ' cell ' + (cells[k] % 70) + ',' + Math.floor(cells[k] / 70) + ' bld ' + B[cells[k]] + ' walk ' + G.walkAt(cells[k]) + ' depth ' + dp.toFixed(2)); } }
            // inside the stable footprint the paddock fence runs along local x=-.15 from z=-.4 to 1.85: the horse body (±.11), the wheels (±.3) stay right of it
            if (c.p) { const lx = c.rh[0] - c.p[0], lz = c.rh[1] - c.p[1], cx = c.rc[0] - c.p[0], cz = c.rc[1] - c.p[1], wl = Math.min(cx - .3 * Math.abs(fz), cx + .3 * Math.abs(fz));
              if (Math.abs(lz) < 2.2 && Math.abs(lx) < 2.2 && (lx - .12 < -.15 && lz > -.45 && lz < 1.9 || Math.abs(cz) < 2 && wl < -.15 && cz > -.45 && cz < 1.9)) { o.fence++; if (o.fenceLog.length < 6) o.fenceLog.push(q + ' ' + c.cart + ' horse ' + lx.toFixed(2) + ',' + lz.toFixed(2) + ' axle ' + cx.toFixed(2) + ',' + cz.toFixed(2)); } } }
          prev = c; if (left && c.cart === 'home' && !c.pv && q > 40) { o.home = q; break; } }
        o.end = G.stable70; return o; });
      console.log('round', round, 'states', r.seq.join('>'), '| home after', r.home ? (r.home * .05).toFixed(1) + ' s' : 'NOT HOME', '| tgt', r.end.tgt, r.end.kind, '| horse step', r.hmax.toFixed(3), 'axle step', r.amax.toFixed(3), 'hitch dev', r.ldev.toFixed(3), '| pivots', r.pivots, 'reverse', r.rev || 0, 'hidden steps', r.hidden || 0, JSON.stringify(r.hl || []), '| bad', r.bad, JSON.stringify(r.badLog), '| fence', r.fence, JSON.stringify(r.fenceLog), JSON.stringify(r.jl || []));
      tot.hmax = Math.max(tot.hmax, r.hmax); tot.amax = Math.max(tot.amax, r.amax); tot.ldev = Math.max(tot.ldev, r.ldev); tot.bad += r.bad; tot.fence += r.fence; tot.pivots += r.pivots;
      await g(() => window.__game.finishB('house'));
    }
    console.log('TOTAL', JSON.stringify(tot));
    console.log('panel:', await g(() => window.__game.panelInfo('stable')), '| stable', JSON.stringify(await g(() => window.__game.stable70)));
  }); await pg.close();
};
