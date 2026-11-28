// v356: the red deer of the Far land go down to the mountain brook to drink
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life356', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const cam = (tx, tz, dist, pitch, yaw) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, [tx, tz, dist, pitch, yaw || 0]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    await g(() => { const G = window.__game; G.revealLand(5, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(1500);
    // the camera over the lower brook, so the herd appears near it
    const O = await g(() => window.__game.odp354); const st = O.sp[Math.max(0, O.sp.length - 3)]; console.log('brook point', JSON.stringify(st));
    await cam(st[0] + 1.2, st[2] - .8, 16, .6, .8); await page.waitForTimeout(3000); await g(() => window.__game.derReset());
    const D0 = await g(() => window.__game.deer347); console.log('deer', D0.n, JSON.stringify(D0.pos));
    let r; for (let q = 0; q < 6; q++) { r = await g(() => window.__game.drkNow()); console.log('drink start', r); if (typeof r === 'number') break; await g(() => window.__game.derSim(6)); }
    // step the deer and watch: who drinks, how far from the water point, facing
    const R = await g(() => { const G = window.__game, out = { max: 0, rows: [], bad: 0, done: 0 }; for (let s = 0; s < 60; s++) { G.derSim(1); const d = G.drk356; out.max = Math.max(out.max, d.drinking);
        for (const x of d.deer) if (x[2] === 4 && x.length > 3) { out.rows.push(x); if (x[3] > .6 || x[4] > .7 && s > 0) out.bad++; } if (out.max >= 3 && d.drinking === 0 && s > 10) { out.done = s; break; } } out.n = G.drk356.n; return out; });
    console.log('RUN', JSON.stringify({ max: R.max, bad: R.bad, done: R.done, n: R.n, sample: R.rows.slice(-4) }));
    console.log('drink', typeof r === 'number' && r >= 3 && R.max >= 3 ? 'OK' : 'FAIL');
    const late = R.rows.filter(x => x[4] !== undefined).slice(-8); console.log('at the water and facing it', late.length && late.every(x => x[3] <= .6 && x[4] < .5) ? 'OK' : 'FAIL', JSON.stringify(late));
    // a new drink for the screenshot: let them walk there, then shoot while they drink
    await g(() => { const G = window.__game; G.derSim(6); }); for (let q = 0; q < 6; q++) { r = await g(() => window.__game.drkNow()); console.log('drink again', r); if (typeof r === 'number') break; await g(() => window.__game.derSim(6)); }
    const W = await g(() => { const G = window.__game; for (let s = 0; s < 60; s++) { G.derSim(.5); if (G.drk356.drinking >= 3) break; } return G.drk356; });
    const xs = W.deer.map(x => x[0]), zs = W.deer.map(x => x[1]), cx = xs.reduce((a, b) => a + b) / xs.length, cz = zs.reduce((a, b) => a + b) / zs.length;
    await cam(cx, cz, 9, .55, .6); await page.waitForTimeout(2500); await hideUI(); const S1 = await g(() => window.__game.drk356);
    console.log('shot', JSON.stringify({ drinking: S1.drinking, rings: S1.rings, chron: S1.chron })); await page.screenshot({ path: SP + 'life356-drink.png' });
    await cam(cx, cz, 9, .45, 2.4); await page.waitForTimeout(1500); await hideUI(); await page.screenshot({ path: SP + 'life356-drink2.png' });
    console.log('rings and chron', S1.rings >= 2 && S1.chron ? 'OK' : 'FAIL');
    // a fright ends the drinking
    const F = await g(() => { const G = window.__game; G.derScare(); G.derSim(1); return G.drk356; }); console.log('fright', F.drinking === 0 && F.deer.every(x => x.length === 3) ? 'OK' : 'FAIL', JSON.stringify(F.deer));
    // normal life afterwards: grazing again, herd together
    const L = await g(() => { const G = window.__game; G.derSim(40); return G.deer347; }); const s0 = L.pos[0];
    console.log('herd after', L.pos.slice(1, 3).every(p => Math.hypot(p[0] - s0[0], p[1] - s0[1]) < 5) ? 'OK' : 'FAIL', JSON.stringify(L.pos));
    console.log('help count', await g(() => document.body.innerHTML.includes('402 записи')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
