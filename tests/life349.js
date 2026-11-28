// v349: the beekeeper of the restored apiary: hut → hive → smoke, roof aside, honey frame → roof back → frame to the hut
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life349', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const cam = (tx, tz, dist, pitch, yaw) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, [tx, tz, dist, pitch, yaw || 0]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const A0 = await g(() => JSON.stringify(window.__game.bk349)); console.log('ruin state', A0, JSON.parse(A0).roofs === 0 ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.give(400, 400, 400, 300); G.festEnd();
      for (const k of [4, 5]) { const s = G.landBridge(k), m = s.match(/at (\d+),(\d+)->(\d+),(\d+)/); if (m) G.bridgeTo(+m[1], +m[2], +m[3], +m[4]); G.sim(.2); }
      G.restore('apiary'); G.apbFinish(); G.sim(1); G.festEnd(); });
    await cam(31, 85, 9, .55, .4); await page.waitForTimeout(1500); const PP = await g(() => window.__game.bk349.P), cx = PP[0], cz = PP[2];
    console.log('P', JSON.stringify(PP));
    // roofs sit on the hives
    const HV = [[.25, -1.2], [.95, -1.2], [1.6, -1.2], [.25, -.15], [.95, -.15], [1.6, -.15]];
    const R0 = await g(() => [0, 1, 2, 3, 4, 5].map(q => window.__game.bkRoof(q)));
    const roofOk = R => R.every((r, q) => Math.abs(r[0] - cx - HV[q][0]) < .02 && Math.abs(r[2] - cz - HV[q][1]) < .02);
    console.log('roofs on hives', roofOk(R0) ? 'OK' : 'FAIL', JSON.stringify(R0[0]));
    // a full cycle, stepped
    const C = await g(a => { const G = window.__game, HV = a[0], seq = [], bad = []; let last = '', maxLift = 0, t = 0;
      for (; t < 70; t += .25) { G.bkSim(.25); const b = G.bk349; if (b.st !== last) { seq.push(b.st + (b.st === 'go' ? b.q : '')); last = b.st; }
        if (b.vis) { if (Math.abs(b.x) > 1.75 || Math.abs(b.z) > 1.75) bad.push('out ' + b.x + ',' + b.z); if (b.x < -.4 && b.z < -.7) bad.push('hut ' + b.x + ',' + b.z);
          HV.forEach(h => { if (Math.abs(b.x - h[0]) < .22 && Math.abs(b.z - h[1]) < .19) bad.push('hive ' + b.x + ',' + b.z); }); }
        if (b.st === 'work') { const r = G.bkRoof(b.q); maxLift = Math.max(maxLift, Math.hypot(r[0] - a[1] - HV[b.q][0], r[2] - a[2] - HV[b.q][1])); }
        if (b.cyc >= 2) break; }
      return JSON.stringify({ t, seq: seq.join(' '), bad: bad.slice(0, 5), nbad: bad.length, maxLift: +maxLift.toFixed(2), b: G.bk349 }); }, [HV, cx, cz]);
    console.log('CYCLE', C); const c = JSON.parse(C);
    console.log('cycle', c.b.cyc >= 2 && /in go\d work back in go\d work back in/.test(c.seq) && c.b.puffs >= 6 && c.b.lifts >= 2 && c.b.frames >= 2 && c.maxLift > .3 ? 'OK' : 'FAIL', '| path clear', c.nbad === 0 ? 'OK' : 'FAIL');
    const R1 = await g(() => [0, 1, 2, 3, 4, 5].map(q => window.__game.bkRoof(q))); console.log('roofs back', roofOk(R1) ? 'OK' : 'FAIL');
    // close-ups: smoking, the frame held up with the roof aside, carrying the frame to the hut
    await g(() => window.__game.bkHold('work', 4, 1.0)); await cam(cx + .95, cz - .05, 9, .42, .35); await page.waitForTimeout(1600); await hideUI(); await page.screenshot({ path: SP + 'life349-smoke.png' });
    await g(() => window.__game.bkHold('work', 4, 4.7)); await page.waitForTimeout(1600); await hideUI(); await page.screenshot({ path: SP + 'life349-frame.png' });
    await g(() => window.__game.bkHold('work', 1, 2.3)); await cam(cx + .95, cz - 1.0, 9, .5, .2); await page.waitForTimeout(1600); await hideUI(); await page.screenshot({ path: SP + 'life349-roof.png' });
    await g(() => window.__game.bkHold('back', 4, 0)); await cam(cx + .3, cz + .1, 9, .5, .5); await page.waitForTimeout(1600); await hideUI(); await page.screenshot({ path: SP + 'life349-carry.png' });
    await g(() => window.__game.bkHold(null));
    // away: the beekeeper is gone, the roofs stay
    await cam(cx + 30, cz - 25, 30, .9); await page.waitForTimeout(1500); const F = await g(() => window.__game.bk349);
    console.log('away', F.vis === false && F.roofs === 6 && F.st === 'off' ? 'OK' : 'FAIL', JSON.stringify(F));
    console.log('help count', await g(() => document.body.innerHTML.includes('398 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
