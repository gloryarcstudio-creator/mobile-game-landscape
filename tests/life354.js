// v354: the dipper on the mountain brook: stones on the brook, the bird dives and comes back with larvae, flies on, leaves
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life354', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const cam = (tx, tz, dist, pitch, yaw) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, [tx, tz, dist, pitch, yaw || 0]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const A0 = await g(() => window.__game.odp354); console.log('closed land', A0.stones === 0 && A0.st === 'off' ? 'OK' : 'FAIL', A0.stones, A0.st);
    await g(() => { const G = window.__game; G.revealLand(5, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    const A = await g(() => window.__game.odp354); const B = await g(() => window.__game.brk353);
    console.log('STONES', A.stones, JSON.stringify(A.sp));
    console.log('stones', A.stones >= 3 && A.stones === A.sp.length ? 'OK' : 'FAIL');
    const mid = A.sp[Math.floor(A.sp.length / 2)];
    await cam(mid[0], mid[2], 9, .6, .8); await page.waitForTimeout(500);
    console.log('start', await g(() => window.__game.odpNow()));
    // step the scene in .25 s chunks and record the phases; perched phases must sit on a stone
    const R = await g(() => { const G = window.__game, out = { ph: {}, off: 0, maxOff: 0, steps: 0, hidBob: 0 }; let guard = 0;
      while (G.odp354.st !== 'off' && guard++ < 400) { G.odpStep(.25); const o = G.odp354; out.steps++; if (o.st === 'off') break; out.ph[o.ph] = (out.ph[o.ph] || 0) + 1;
        if (o.ph === 'bob' && o.p) { const q = o.sp[o.s], d = Math.hypot(o.p.x - q[0], o.p.z - q[2]), dy = o.p.y - q[1]; out.maxOff = Math.max(out.maxOff, d); if (d > .01 || dy < .03 || dy > .045) out.off++; if (o.p.hid || !o.body) out.hidBob++; } }
      const o = G.odp354; out.end = o.st; out.dives = o.dives; out.larvae = o.larvae; out.flies = o.flies; out.chron = o.chron; out.life = o.life; return out; });
    console.log('RUN', JSON.stringify(R));
    console.log('cycle', R.end === 'off' && R.dives >= 3 && R.larvae >= 2 && R.flies >= 1 && R.ph.under > 0 && R.ph.in > 0 && R.ph.out > 0 ? 'OK' : 'FAIL');
    console.log('on stone', R.off === 0 && R.hidBob === 0 ? 'OK' : 'FAIL', R.maxOff);
    console.log('chron', R.chron ? 'OK' : 'FAIL');
    // close-ups: bob, under (rings), surf with a larva, fly
    await g(() => window.__game.odpNow());
    for (const [ph, d, pi] of [['bob', 9, .45], ['under', 9, .5], ['surf', 9, .45], ['fly', 10, .5]]) {
      const st = await g(p => { const G = window.__game; G.odpHold(p); let k = 0; while (k++ < 60) { G.odpStep(3); const o = G.odp354; if (o.ph === p && o.u > 0) { if (p !== 'surf' || (o.p && o.p.larva)) break; G.odpHold(null); G.odpStep(.4); G.odpHold(p); } } return G.odp354; }, ph);
      if (st.ph !== ph) { console.log('shot', ph, 'FAIL no phase', st.ph); continue; }
      const q = st.sp[st.s]; await cam(q[0], q[2], d, pi, .9); await page.waitForTimeout(1800); await hideUI();
      const o = await g(() => window.__game.odp354); console.log('shot', ph, JSON.stringify({ scr: o.scr, ring: o.ring, larva: o.p && o.p.larva, body: o.body }));
      await page.screenshot({ path: SP + 'life354-' + ph + '.png' });
      await g(() => window.__game.odpHold(null));
    }
    // brook rebuilt: the stones follow, the bird leaves
    const c = B.cells[Math.floor(B.n / 2)]; await g(a => window.__game.brkRaise(a[0], a[1], 4), c); await page.waitForTimeout(14000);
    const C = await g(() => window.__game.odp354); console.log('rebuild', C.stones >= 2 && JSON.stringify(C.sp) !== JSON.stringify(A.sp) ? 'OK' : 'FAIL', C.stones, C.st);
    console.log('help count', await g(() => document.body.innerHTML.includes('400 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
