// v351: the bird watcher of the bird station: follows flying birds with the telescope, climbs down, writes in the logbook, climbs up
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life351', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const cam = (tx, tz, dist, pitch, yaw) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, [tx, tz, dist, pitch, yaw || 0]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    console.log('ruin state', await g(() => JSON.stringify(window.__game.or351)));
    await g(() => { const G = window.__game; for (const k of [5, 6]) G.revealLand(k, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.give(500, 500, 500, 300); G.festEnd();
      for (const k of [4, 5, 6]) { const s = G.landBridge(k), m = s.match(/at (\d+),(\d+)->(\d+),(\d+)/); if (m) G.bridgeTo(+m[1], +m[2], +m[3], +m[4]); G.sim(.2); }
      G.restore('birdst'); G.finishRuin('birdst'); G.sim(1); G.festEnd(); });
    await cam(61, 90, 9, .6, .4); await page.waitForTimeout(1500);
    const P = await g(() => window.__game.or351.P); console.log('P', JSON.stringify(P)); const cx = P[0], cz = P[2];
    await cam(cx, cz, 12, .6, .4); await page.waitForTimeout(800);
    const C = await g(() => { const G = window.__game, seq = [], bad = [], yaws = []; let last = '';
      for (let t = 0; t < 200; t += .25) { G.orSim(.25); const o = G.or351; const s = o.st + (o.st === 'walk' ? '>' + o.next : ''); if (s !== last) { seq.push(s); last = s; }
        if (o.st === 'look') { yaws.push(o.yaw); if (o.y < 2 || o.x < -1.45 || o.x > -.65 || o.z < -.55 || o.z > .25) bad.push('plat ' + o.x + ',' + o.z + ',' + o.y); }
        if (Math.abs(o.x) > 1.8 || Math.abs(o.z) > 1.8 || o.y < -.01 || o.y > 2.04) bad.push('out ' + o.x + ',' + o.z + ',' + o.y);
        if (o.writes >= 2 && o.st === 'look') break; }
      let turn = 0; for (let k = 1; k < yaws.length; k++) turn += Math.abs(Math.atan2(Math.sin(yaws[k] - yaws[k - 1]), Math.cos(yaws[k] - yaws[k - 1])));
      return JSON.stringify({ seq: seq.join(' '), bad: bad.slice(0, 4), nbad: bad.length, turn: +turn.toFixed(2), o: G.or351, birds: G.bcl346 && G.bcl346.flights }); });
    console.log('CYCLE', C); const c = JSON.parse(C);
    const order = /look walk>down down walk>write write walk>up up walk>look look/.test(c.seq);
    console.log('cycle', order && c.o.writes >= 2 && c.o.climbs >= 4 ? 'OK' : 'FAIL', '| stays on tower/pad', c.nbad === 0 ? 'OK' : 'FAIL', '| follows birds', c.o.tracked >= 3 && c.turn > 3 && c.o.err !== null && c.o.err < .5 ? 'OK' : 'FAIL');
    // close-ups
    await g(() => { const G = window.__game; G.orHold('look', 99); G.orSim(3); }); await cam(cx - 1.05, cz - 1.6, 10, .7, .6); await page.waitForTimeout(1800); await hideUI(); await page.screenshot({ path: SP + 'life351-look.png' });
    await g(() => window.__game.orHold('down')); await page.waitForTimeout(1500); await hideUI(); await page.screenshot({ path: SP + 'life351-ladder.png' });
    await g(() => window.__game.orHold('write')); await cam(cx + .6, cz + .5, 9, .85, .3); await page.waitForTimeout(1500); await hideUI(); await page.screenshot({ path: SP + 'life351-write.png' });
    await g(() => window.__game.orHold(null));
    await cam(cx + 30, cz - 40, 30, .9); await page.waitForTimeout(1500); const F = await g(() => window.__game.or351);
    console.log('away', F.vis === false && F.tel === true && F.st === 'off' ? 'OK' : 'FAIL', JSON.stringify(F));
    console.log('help count', await g(() => document.body.innerHTML.includes('399 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
