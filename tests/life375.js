// v375: an albatross glides over the southern sea, climbing and skimming the waves with a wingtip almost in the water.
// Stepped with albHold/albStep/albSim.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life375', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const views = [[52, 80], [40, 96], [60, 96], [30, 78], [52, 88]];
    const view = (v, yaw) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: 26, pitch: .6, yaw: a[2] || 0 }); G.applyCam(); }, [v[0], v[1], yaw]);
    await view(views[0]);
    console.log('closed lands', await g(() => window.__game.albNow()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    const runs = [];
    for (const v of views) for (const yaw of [0, 1.2]) {
      await view(v, yaw);
      const r = await g(() => { const G = window.__game; let s = G.albNow(); for (let k = 0; k < 3 && s !== 1; k++) s = G.albNow(); if (s !== 1) return { s }; G.albHold(true); let tipMin = 9, tipMax = -9, ys = [];
        for (let q = 0; q < 400 && G.alb375.st === 'on'; q++) { G.albStep(.05); const a = G.alb375; if (a.st !== 'on') break; if (a.tips && a.T > 1.1 && a.T < 16.3) { tipMin = Math.min(tipMin, ...a.tips); tipMax = Math.max(tipMax, ...a.tips); } }
        const a = G.alb375; G.albHold(false); return { s, P: a.P, h: a.h, st: a.st, T: a.T, minClr: a.minClr, minY: a.minY, maxY: a.maxY, maxRoll: a.maxRoll, dry: a.dry, tipMin: +tipMin.toFixed(3), tipMax: +tipMax.toFixed(3) }; });
      runs.push(r); console.log('RUN', JSON.stringify(v), yaw, JSON.stringify(r));
    }
    const ok = runs.filter(r => r.s === 1);
    console.log('finds sea in most views', ok.length >= 5 ? 'OK' : 'FAIL', ok.length, '/', runs.length);
    console.log('flies over water only', ok.every(r => r.dry === 0) ? 'OK' : 'FAIL');
    console.log('climbs and skims', ok.every(r => r.maxY > .8 && r.minY < .7 && r.maxRoll > .8) ? 'OK' : 'FAIL');
    console.log('wingtip almost touches the water', ok.every(r => r.tipMin > 0 && r.tipMin < .2) ? 'OK' : 'FAIL');
    console.log('the flight ends', ok.every(r => r.st === 'off' && r.T > 16) ? 'OK' : 'FAIL');
    await view(views[0]); const N = await g(() => { const G = window.__game, n0 = G.alb375.n; G.albSim(160); const a = G.alb375; return { n: a.n - n0, chron: a.chron }; });
    console.log('flies by itself', N.n >= 2 && N.chron ? 'OK' : 'FAIL', JSON.stringify(N));
    await g(() => { const G = window.__game; G.albSim(20); G.setEve(1); }); await page.waitForTimeout(1500);
    const X = await g(() => { const G = window.__game, ev = G.eve; G.albSim(20); const n0 = G.alb375.n; G.albSim(160); const n1 = G.alb375.n; G.setEve(0); G.albSim(20); Object.assign(G.cam, { tx: 30, tz: 40 }); G.applyCam(); const n2 = G.alb375.n; G.albSim(160); return { ev: +ev.toFixed(2), night: n1 - n0, far: G.alb375.n - n2 }; });
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    console.log('not at night or in the north', X.ev > .85 && X.night === 0 && X.far === 0 ? 'OK' : 'FAIL', JSON.stringify(X));
    // shots: a high point and a low skimming point
    await view(views[0]); await g(() => { const G = window.__game; for (let k = 0; k < 6 && G.albNow() !== 1; k++); G.albHold(true); });
    for (const [name, want] of [['skim', 'low'], ['climb', 'high'], ['wide', 'mid']]) {
      const q = await g(w => { const G = window.__game; let best = null, bv = w === 'low' ? 9 : -9;
        for (let k = 0; k < 120 && G.alb375.st === 'on'; k++) { G.albStep(.05); const a = G.alb375; if (!a.pos || a.T < 2 || a.T > 15) continue; const y = a.pos[1] - a.wl; if (w === 'mid') { best = a; break; } if (w === 'low' ? y < bv : y > bv) { bv = y; best = a; } if (w === 'low' && y < .45 || w === 'high' && y > .98) break; }
        return best || G.alb375; }, want);
      const p = q.pos, dd = name === 'wide' ? 16 : 6, pt = name === 'wide' ? .55 : .25;
      await aim(p[0], p[1], p[2], Math.max(9, (p[1] - 1.2) / Math.sin(pt) + dd), pt, q.h + Math.PI / 2 - .35); await page.waitForTimeout(1200); await hideUI();
      const r = await g(() => window.__game.alb375); console.log('shot', name, JSON.stringify({ T: r.T, y: r.pos && +(r.pos[1] - r.wl).toFixed(2), tips: r.tips, scr: r.scr }));
      await page.screenshot({ path: SP + 'life375-' + name + '.png' });
    }
    await g(() => window.__game.albHold(false));
    console.log('help count', await g(() => document.body.innerHTML.includes('420 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
