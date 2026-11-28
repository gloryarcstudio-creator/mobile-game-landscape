// v358: grey seals on the Bird Island
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life358', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const cam = (tx, tz, dist, pitch, yaw) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, [tx, tz, dist, pitch, yaw || 0]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const A0 = await g(() => window.__game.gsl358); console.log('closed island', A0.n === 0 && A0.seals.length === 0 ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); });
    await cam(61.4, 87, 20, .8, 0); await page.waitForTimeout(2000); await g(() => window.__game.gslSim(.2));
    const A = await g(() => window.__game.gsl358); console.log('COLONY', JSON.stringify(A));
    const adults = A.seals.filter(q => !q[4]), pups = A.seals.filter(q => q[4]);
    console.log('colony', A.seals.length >= 3 && pups.length === 1 && adults.every(q => q[3] >= 2 && q[3] <= 3) ? 'OK' : 'FAIL');
    await cam(A.C[0], A.C[1], 10, .5, .9); await page.waitForTimeout(2500);
    // a stepped minute: dives, swims only on water, the pup stays, calls near the view
    const R = await g(() => { const G = window.__game, out = { dry: 0, pupMoved: 0, st: {} }; const p0 = G.gsl358.seals.find(q => q[4]);
      for (let s = 0; s < 120; s++) { G.gslSim(.5); const o = G.gsl358; for (const q of o.seals) { out.st[q[2]] = (out.st[q[2]] || 0) + 1; if (q[2] === 'swim' && !G.waterAtXZ(q[0], q[1])) out.dry++; if (q[4] && (q[2] !== 'lie' || Math.hypot(q[0] - p0[0], q[1] - p0[1]) > .01)) out.pupMoved++; } }
      const o = G.gsl358; out.dives = o.dives; out.calls = o.calls; out.end = o.seals.map(q => q[2]).join(','); return out; });
    console.log('RUN', JSON.stringify(R));
    console.log('dives', R.dives >= 3 && R.st.swim > 0 && R.st.haul > 0 ? 'OK' : 'FAIL');
    console.log('swim in water', R.dry === 0 ? 'OK' : 'FAIL', R.dry);
    console.log('pup stays', R.pupMoved === 0 ? 'OK' : 'FAIL');
    console.log('calls', R.calls >= 3 ? 'OK' : 'FAIL', R.calls);
    await page.waitForTimeout(1500); await hideUI(); const S1 = await g(() => window.__game.gsl358); console.log('chron shown', S1.k > .7 ? 'OK' : 'FAIL');
    await page.screenshot({ path: SP + 'life358-colony.png' });
    await cam(A.C[0], A.C[1], 9, .42, 2.6); await page.waitForTimeout(1500); await hideUI(); await page.screenshot({ path: SP + 'life358-colony2.png' });
    await g(() => { const G = window.__game; G.gslDive(); G.gslSim(2.2); }); await cam(A.C[0], A.C[1], 11, .55, .9); await page.waitForTimeout(1500); await hideUI(); await page.screenshot({ path: SP + 'life358-swim.png' });
    console.log('help count', await g(() => document.body.innerHTML.includes('404 записи')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
