// v355: trout leaping up the little falls of the mountain brook
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life355', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const cam = (tx, tz, dist, pitch, yaw) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, [tx, tz, dist, pitch, yaw || 0]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const A0 = await g(() => window.__game.frt355); console.log('closed land', A0.spots.length === 0 && A0.fish === 0 ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    const A = await g(() => window.__game.frt355); console.log('SPOTS', JSON.stringify(A.spots));
    console.log('spots', A.spots.length >= 2 && A.spots.every(s => s[3] >= .3 && s[4] > s[1]) ? 'OK' : 'FAIL');
    // forced leaps at the drop nearest the view: a success ends above, a fail ends back in the pool
    const low = A.spots.filter(s => s[3] <= .7), hi = A.spots.filter(s => s[3] > .7); console.log('low/high drops', low.length, hi.length);
    const sp = (low[0] || A.spots[0]); await cam(sp[0], sp[2], 9, .55, .9); await page.waitForTimeout(400);
    const R = await g(() => { const G = window.__game, out = []; for (const ok of [true, false, true, false]) { G.frtHold(); G.frtNow(ok); let top = -9, last = null; for (let q = 0; q < 40 && G.frt355.L; q++) { G.frtStep(.05); const c = G.frt355.cur; if (c) { top = Math.max(top, c.y); last = c; } } out.push({ ok, top, last }); } return { out, s: G.frt355 }; });
    console.log('LEAPS', JSON.stringify(R.out.map(o => [o.ok, +o.top.toFixed(3), o.last && o.last.y])));
    const S0 = sp; const good = R.out.every(o => o.last && (o.ok ? Math.abs(o.last.y - S0[4]) < .25 : Math.abs(o.last.y - S0[1]) < .15) && o.top > S0[1] + .1);
    console.log('forced leaps', good && R.s.ok >= 2 && R.s.fail >= 2 ? 'OK' : 'FAIL', R.s.ok, R.s.fail);
    console.log('chron', R.s.chron ? 'OK' : 'FAIL');
    // natural leaps near the view
    const N = await g(() => { const G = window.__game, n0 = G.frt355.n; G.frtStep(40); const s = G.frt355; return { n: s.n - n0, ok: s.ok, fail: s.fail }; });
    console.log('natural', N.n >= 4 ? 'OK' : 'FAIL', JSON.stringify(N));
    // far view: no leaps
    await cam(30, 60, 20, .8, 0); const F = await g(() => { const G = window.__game; G.frtStep(4); const n0 = G.frt355.n; G.frtStep(20); return G.frt355.n - n0; }); console.log('far view quiet', F === 0 ? 'OK' : 'FAIL', F);
    // close-ups: a successful leap at mid-air, a failed one, the landing splash
    const byY = A.spots.slice().sort((a, b) => a[1] - b[1]), lo = byY.filter(s => s[3] <= .7);
    for (const [name, ok, e, s] of [['leap', true, .5, lo[0] || byY[0]], ['fail', false, .45, byY.find(s => s[3] > .7) || byY[1] || byY[0]], ['leap2', true, .35, lo[1] || byY[0]]]) {
      await cam(s[0], s[2], 9, .55 + Math.max(0, s[1] - 1.2) * .12, name === 'leap2' ? 2.2 : .9); await page.waitForTimeout(300);
      await g(a => { const G = window.__game; G.frtHold(); G.frtStep(3); G.frtHold(a[1]); G.frtNow(a[0]); G.frtStep(2); }, [ok, e]); await page.waitForTimeout(1500); await hideUI();
      const o = await g(() => window.__game.frt355); console.log('shot', name, JSON.stringify({ scr: o.scr, fish: o.fish, cur: o.cur }));
      await page.screenshot({ path: SP + 'life355-' + name + '.png' });
    }
    await g(() => window.__game.frtHold());
    console.log('help count', await g(() => document.body.innerHTML.includes('401 запись')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
