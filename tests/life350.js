// v350: the old bird station on the Bird Island: an old save gets the ruin on land 6; bridges, restore; comfort +2
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life350', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const cam = (tx, tz, dist, pitch, yaw) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, [tx, tz, dist, pitch, yaw || 0]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8'), s0 = JSON.parse(save);
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const A = await g(() => { const G = window.__game; return JSON.stringify({ b: G.buildings.map(b => b.t).join(','), ruins: G.lands68.ruins.map(r => r.t + ':' + r.land + ':' + r.ruin + ':' + r.i + ',' + r.j).join(' ') }); });
    console.log('OLD SAVE', A); const a = JSON.parse(A);
    const sameB = a.b === s0.b.map(x => x.t).concat(['apiary', 'birdst']).join(','), st = / birdst:6:true:(\d+),(\d+)/.exec(a.ruins);
    console.log('ruin on land 6', st && sameB ? 'OK' : 'FAIL', 'old buildings kept', sameB);
    // a fresh world too
    const F = await g(() => { localStorage.clear(); return 1; }); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const B0 = await g(() => window.__game.lands68.ruins.map(r => r.t + ':' + r.land).join(' ')); console.log('fresh', B0, / birdst:6/.test(B0) && / apiary:5/.test(B0) ? 'OK' : 'FAIL');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const i = +st[1], j = +st[2];
    await g(() => { const G = window.__game; for (const k of [5, 6]) G.revealLand(k, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.give(500, 500, 500, 300); G.festEnd(); });
    await cam(i + 1, j + 1, 9, .62, .5); await page.waitForTimeout(2500); await hideUI(); await page.screenshot({ path: SP + 'life350-ruin.png' });
    const br = await g(() => { const G = window.__game, out = []; for (const k of [4, 5, 6]) { const s = G.landBridge(k), m = s.match(/at (\d+),(\d+)->(\d+),(\d+)/); out.push(k + ': ' + s); if (m) out.push(' built ' + G.bridgeTo(+m[1], +m[2], +m[3], +m[4])); G.sim(.2); } return out.join(' | '); });
    console.log('BRIDGES', br);
    const R = await g(() => { const G = window.__game, c0 = G.comfortInfo, ok = G.restore('birdst'), fin = G.finishRuin('birdst'); G.sim(1); G.festEnd(); return JSON.stringify({ ok, fin, c0, c1: G.comfortInfo, r: G.lands68.ruins.filter(r => r.t === 'birdst')[0] }); });
    console.log('RESTORE', R); const r = JSON.parse(R); const c0 = +r.c0.split('/')[0], c1 = +r.c1.split('/')[0];
    console.log('restored', r.ok && r.fin && !r.r.ruin && r.r.done ? 'OK' : 'FAIL', '| comfort +2', c1 - c0 === 2 ? 'OK' : 'FAIL', c0, c1);
    await cam(i + 1, j + 1, 9, .62, .5); await page.waitForTimeout(2500); await hideUI(); await page.screenshot({ path: SP + 'life350-station.png' });
    await cam(i + .6, j + 1.2, 9, .3, -.6); await page.waitForTimeout(2000); await hideUI(); await page.screenshot({ path: SP + 'life350-tower.png' });
    await cam(i + 1, j + 1, 26, .8, .5); await page.waitForTimeout(2000); await hideUI(); await page.screenshot({ path: SP + 'life350-island.png' });
  }); await pg.close();
};
