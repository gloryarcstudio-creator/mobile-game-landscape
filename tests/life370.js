// v370: mouflons on the highland of the Far land: two rams, two ewes and a lamb graze; the rams duel (rear, lunge, clash) 2-3 times.
// Stepped with mflSim(sec); a duel forced with mflDuel(); mflHold(true) freezes the band for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life370', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const home = () => g(() => { const G = window.__game; Object.assign(G.cam, { tx: 11, tz: 86, dist: 22, pitch: .6, yaw: 0 }); G.applyCam(); });
    await home();
    console.log('closed land', await g(() => { const G = window.__game; G.mflSim(2); return G.mfl370.n; }) === 0 ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    console.log('PROBE', JSON.stringify(await g(() => window.__game.mflProbe)));
    const A = await g(() => { const G = window.__game; G.mflDuel(); G.mflSim(.1); const m = G.mfl370; return m; }); // mflDuel only holds off natural duels here
    const B = await g(() => { const G = window.__game; G.mflSim(8); return G.mfl370; }); console.log('BAND', JSON.stringify(B.band), B.k, B.spawns);
    const spread = b => Math.max(...b.band.map(m => Math.hypot(m.x - b.band[0].x, m.z - b.band[0].z)));
    console.log('band on walkable ground', B.n === 5 && B.k > .9 && B.band.every(m => m.ok) && spread(B) < 2.6 ? 'OK' : 'FAIL', Math.min(...B.band.map(m => m.h)), spread(B).toFixed(2));
    const S = await g(() => { const G = window.__game, o = { bad: 0, far: 0, lamb: 0, graze: 0 }; G.mflDuel(); for (let q = 0; q < 60; q++) { G.mflSim(1); const m = G.mfl370; if (m.duel) continue; const b = m.band; if (b.length < 5) { o.bad++; continue; }
        if (!b.every(x => x.ok)) o.bad++; if (b.slice(1, 4).some(x => Math.hypot(x.x - b[0].x, x.z - b[0].z) > 3.2)) o.far++; if (Math.hypot(b[4].x - b[2].x, b[4].z - b[2].z) > 1.6) o.lamb++; if (b.some(x => x.br === 2)) o.graze++; } return o; });
    console.log('grazes together', S.bad === 0 && S.far <= 3 && S.lamb <= 5 && S.graze >= 20 ? 'OK' : 'FAIL', JSON.stringify(S));
    const D = await g(() => { const G = window.__game, o = { ph: '', gapMin: 9, hOk: true, groundOk: true }; let r = 0; for (let q = 0; q < 10 && r !== 1; q++) { r = G.mflDuel(); if (r !== 1) G.mflSim(3); } o.r = r; if (r !== 1) return o;
      const c0 = G.mfl370.clashes, d0 = G.mfl370.duel; o.rounds = d0.rounds; let last = ''; let k = 0;
      while (k++ < 900 && G.mfl370.duel) { G.mflSim(.05); const m = G.mfl370, D = m.duel; if (!D) break; if (D.ph !== last) { o.ph += D.ph[0]; last = D.ph; } if (D.ph !== 'go') { o.gapMin = Math.min(o.gapMin, m.gap); if (m.band[0].h !== m.band[1].h) o.hOk = false; if (!m.band[0].ok || !m.band[1].ok) o.groundOk = false; } }
      o.clashes = G.mfl370.clashes - c0; o.after = G.mfl370.duel; o.chron = G.mfl370.chron; o.why = G.mfl370.why; return o; });
    console.log('DUEL', JSON.stringify(D));
    console.log('rams clash 2-3 times', D.r === 1 && D.clashes === D.rounds && D.after === null && D.chron ? 'OK' : 'FAIL');
    console.log('heads meet, on level ground', Math.abs(D.gapMin - .68) < .03 && D.hOk && D.groundOk ? 'OK' : 'FAIL', D.gapMin);
    const N = await g(() => { const G = window.__game, d0 = G.mfl370.duels; for (let q = 0; q < 2400; q++) G.mflSim(.05); return G.mfl370.duels - d0; }); console.log('duels by themselves', N >= 1 ? 'OK' : 'FAIL', N);
    // close-ups: the band grazing, the clash (frozen right after the crack, dust in the air)
    for (const name of ['graze', 'clash']) {
      const o = await g(nm => { const G = window.__game; G.mflHold(false); let k = 0; while (k++ < 600 && G.mfl370.duel) G.mflSim(.05);
        if (nm === 'graze') { G.mflDuel(); G.mflSim(4); G.mflHold(true); return G.mfl370; }
        let r = 0; for (let q = 0; q < 10 && r !== 1; q++) { r = G.mflDuel(); if (r !== 1) G.mflSim(3); } if (r !== 1) return { r };
        k = 0; while (k++ < 900 && !(G.mfl370.duel && G.mfl370.duel.ph === 'recoil')) G.mflSim(.05); G.mflHold(true); return G.mfl370; }, name);
      if (!o.band) { console.log('shot', name, 'FAIL', o.r); continue; }
      const P = name === 'clash' ? [o.duel.M[0], o.band[0].y, o.duel.M[1]] : [o.band[2].x, o.band[2].y, o.band[2].z], yaw = name === 'clash' ? Math.atan2(o.duel.d[0], o.duel.d[1]) + Math.PI / 2 : .4;
      await aim(P[0], P[1] + .25, P[2], (P[1] + .25 - 1.2) / Math.sin(.5) + (name === 'clash' ? 2.4 : 3.6), .5, yaw);
      await page.waitForTimeout(1200); await hideUI(); const q = await g(() => window.__game.mfl370); console.log('shot', name, JSON.stringify({ duel: q.duel, dust: q.dust, gap: q.gap, scr: q.scr }));
      await page.screenshot({ path: SP + 'life370-' + name + '.png' });
    }
    await g(() => window.__game.mflHold(false));
    console.log('help count', await g(() => document.body.innerHTML.includes('415 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
