// v406: pink river dolphins (mother and calf) swim in the Far land lake and roll up to breathe.
// Stepped with btoSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life406', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 23.5, tz: 88.8, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 16, p || .7]);
    await view();
    const Z = await g(() => { const G = window.__game; G.btoSim(7); return G.bto406; });
    console.log('closed lands', !Z.on && Z.count === 0 ? 'OK' : 'FAIL', JSON.stringify({ on: Z.on, why: Z.why }));
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(4000);
    await view();
    const A = await g(() => { const G = window.__game; G.btoSite(); G.btoSim(.5); return G.bto406; });
    console.log('SITE', JSON.stringify({ on: A.on, why: A.why, cells: A.cells, inn: A.inn, tg: A.tg, x: A.x, z: A.z, t: A.t }));
    console.log('the lake has room for them', A.on && A.inn >= 2 && A.cells > A.inn ? 'OK' : 'FAIL');
    const B = await g(() => { const G = window.__game; const k0 = G.bto406; let maxN = 0, seenBoth = 0, xs = [];
      for (let q = 0; q < 2400; q++) { G.cpbSim(.05); G.btoSim(.05); const k = G.bto406; maxN = Math.max(maxN, k.count); if (k.count === 2) seenBoth++; if (q % 40 === 0) xs.push([k.x, k.z]); }
      const k = G.bto406; let span = 0; for (const a of xs) for (const b of xs) span = Math.max(span, Math.hypot(a[0] - b[0], a[1] - b[1]));
      return { ups: k.ups - k0.ups, calf: k.calf - k0.calf, puffs: k.puffs - k0.puffs, rips: k.rips - k0.rips, bad: k.bad, out: k.out, hitC: k.hitC, hitP: k.hitP, wait: k.wait - k0.wait, held: k.held, maxN, seenBoth, span: +span.toFixed(2), chron: k.chron, trips: G.cpb389 && G.cpb389.trips }; });
    console.log('SWIM', JSON.stringify(B));
    console.log('they swim round the lake and breathe every few seconds, never out of the water, into the capybaras or through the lotus leaves', B.ups >= 15 && B.ups <= 36 && B.calf >= B.ups * .5 && B.puffs >= B.ups && B.rips >= B.ups * 2 && B.bad === 0 && B.out === 0 && B.hitC === 0 && B.hitP === 0 && B.maxN === 2 && B.span >= 2 && B.chron ? 'OK' : 'FAIL');
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); const u0 = G.bto406.ups; G.btoSim(12); return { ups: G.bto406.ups - u0, c: G.bto406.count }; });
    console.log('none in the north', N.ups === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    await view(); await g(() => window.__game.btoSim(2));
    for (const [name, dist, pitch, ux] of [['breath', 4.2, .42, .45], ['pair', 6.5, .6, .62]]) {
      const o = await g(ux => { const G = window.__game; for (let i = 0; i < 900; i++) { const k = G.bto406; if (k.act[0] && k.act[1] && k.u[0] < .2) break; if (!k.act[0]) G.btoUp(); G.btoSim(.05); }
        for (let i = 0; i < 60 && G.bto406.act[0] && G.bto406.u[0] < ux; i++) G.btoSim(.05); G.btoHold(true); return G.bto406; }, ux);
      const yaw = Math.atan2(23.5 - o.x, 88.8 - o.z) + (name === 'pair' ? .5 : 0);
      await aim(o.pos[0][0], o.wl, o.pos[0][1], dist, pitch, yaw); await page.waitForTimeout(120); await hideUI();
      const q = await g(() => window.__game.bto406); console.log('shot', name, JSON.stringify({ act: q.act, u: q.u, count: q.count, pc: q.pc, scr: q.scr }));
      await page.screenshot({ path: SP + 'life406-' + name + '.png' }); await g(() => window.__game.btoHold(false));
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('451 запись')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
