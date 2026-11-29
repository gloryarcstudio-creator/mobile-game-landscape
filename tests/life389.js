// v389: a capybara family on the shore of the Far land lake; now and then they swim out together with a bird on a back.
// Stepped with cpbSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life389', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 23.5, tz: 88.8, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 14, p || .6]);
    await view();
    const C0 = await g(() => { const G = window.__game; G.cpbSim(1); return G.cpb389; });
    console.log('closed lands', !C0.on && C0.count === 0 && !C0.site ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    await view();
    const A = await g(() => { const G = window.__game; G.cpbSim(6); return G.cpb389; });
    console.log('SITE', JSON.stringify(A.site), A.why, JSON.stringify(A.a.map(a => [a.st, a.x, a.z, a.free, a.wet])));
    console.log('the family rests on the meadow by the lake', A.site && A.count === 5 && A.heads === 5 && A.a.every(a => a.st === 'rest' && a.free && !a.wet) ? 'OK' : 'FAIL');
    const T = await g(() => { const G = window.__game, o = { steps: 0, t0: G.cpb389.trips, fly: 0, wingsOk: true, lowY: 9, started: false };
      while (o.steps < 2400) { G.cpbSim(.05); o.steps++; const k = G.cpb389; if (k.st === 'trip') o.started = true; if (k.bird.fly) { o.fly++; if (k.bird.wings !== 1) o.wingsOk = false; }
        for (const a of k.a) if (a.wet) o.lowY = Math.min(o.lowY, a.y - k.wl + .2 * a.S);
        if (o.started && k.st === 'rest') break; }
      const k = G.cpb389; o.trips = k.trips - o.t0; o.maxWet = k.maxWet; o.sea = k.sea; o.home = k.a.map(a => a.dh); o.st = k.a.map(a => a.st); o.flights = k.bird.flights; o.ripples = k.ripples; o.chron = k.chron; o.secs = o.steps * .05; return o; });
    console.log('TRIP', JSON.stringify(T));
    console.log('a swim comes by itself', T.started && T.trips === 1 && T.secs < 60 ? 'OK' : 'FAIL', T.secs);
    console.log('all five swim, only in the lake', T.maxWet === 5 && T.sea === 0 && T.lowY > -.02 && T.chron ? 'OK' : 'FAIL', T.maxWet, T.sea, T.lowY);
    console.log('they come back home and rest', T.st.every(s => s === 'rest') && T.home.every(d => d < .02) ? 'OK' : 'FAIL', JSON.stringify(T.home));
    console.log('the bird flies between backs', T.flights >= 2 && T.fly > 10 && T.wingsOk ? 'OK' : 'FAIL', T.flights, T.fly);
    console.log('wake ripples', T.ripples >= 8 ? 'OK' : 'FAIL', T.ripples);
    const N = await g(() => { const G = window.__game, t0 = G.cpb389.trips; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.cpbSim(90); return { d: G.cpb389.trips - t0, c: G.cpb389.count }; });
    console.log('no swims while the view is far away', N.d === 0 && N.c === 5 ? 'OK' : 'FAIL', JSON.stringify(N));
    for (const name of ['rest', 'swim']) {
      await view(); const o = await g(name => { const G = window.__game; G.cpbSim(.1); if (name === 'swim') { G.cpbGo(); let n = 0; while (n++ < 600 && G.cpb389.a.filter(a => a.wet).length < 5) G.cpbSim(.05); G.cpbSim(1.5); } return G.cpb389; }, name);
      const a = o.a[0]; const S = o.site;
      await aim(a.x, a.y + .2, a.z, 3, .45, Math.atan2(S.E[0] - S.R[0], S.E[1] - S.R[1]) + (name === 'rest' ? .5 : .9));
      await page.waitForTimeout(700); await hideUI(); const q = await g(() => window.__game.cpb389); console.log('shot', name, JSON.stringify({ st: q.st, wet: q.a.map(a => a.wet), bird: q.bird, scr: q.scr }));
      await page.screenshot({ path: SP + 'life389-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('434 записи')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
