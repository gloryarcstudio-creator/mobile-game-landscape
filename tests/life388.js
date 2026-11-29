// v388: lotuses on the Far land lake: open by day, closed in the evening; water drops roll on the leaves.
// Stepped with ltsSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life388', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 23.5, tz: 88.8, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 14, p || .6]);
    await view();
    const C0 = await g(() => { const G = window.__game; G.ltsSim(1); return G.lts388; });
    console.log('closed lands', !C0.on && C0.pads === 0 && C0.petals === 0 ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    await view();
    const A = await g(() => { const G = window.__game; G.ltsSim(6); return G.lts388; });
    console.log('SITE', JSON.stringify(A));
    console.log('lotuses grow at the lake margin', A.cells >= 6 && A.pads + A.cups >= 8 && A.heads >= 4 && A.opens >= 2 && A.wet ? 'OK' : 'FAIL', A.cells, A.pads, A.cups, A.heads, A.opens);
    console.log('open by day', A.o > .99 && A.petals === A.heads * 12 && A.rec === A.heads && A.stalks === A.cups + A.heads && A.chron ? 'OK' : 'FAIL', A.o, A.petals);
    const S2 = await g(() => { const G = window.__game, a = G.lts388; G.ltsSite(); G.ltsSim(.1); const b = G.lts388; return a.p && b.p && a.p.x === b.p.x && a.p.z === b.p.z && a.pads === b.pads && a.cups === b.cups && a.heads === b.heads && a.opens === b.opens; });
    console.log('same plants after a re-site', S2 ? 'OK' : 'FAIL');
    await g(() => window.__game.setEve(.95)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game, a = G.ltsSim(1); const b = G.ltsSim(6); return { ev: +G.eve.toFixed(2), a, b, h: G.lts388.h }; });
    console.log('close in the evening', E.ev > .9 && E.a > .5 && E.b < .02 && E.h.o < .02 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    const M = await g(() => window.__game.ltsSim(6));
    console.log('open again in the morning', M > .99 ? 'OK' : 'FAIL', M);
    const D = await g(() => { const G = window.__game, d0 = G.lts388.drops; G.ltsSim(60); return G.lts388.drops - d0; });
    console.log('drops roll off the leaves', D >= 3 ? 'OK' : 'FAIL', D);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); const p0 = G.lts388.petals; G.ltsSim(3); return { p: G.lts388.petals, p0 }; });
    console.log('still there when the view is in the north', N.p === N.p0 ? 'OK' : 'FAIL', JSON.stringify(N));
    for (const [name, ev] of [['lake', 0], ['open', 0], ['closed', .75]]) {
      await g(ev => window.__game.setEve(ev), ev); await page.waitForTimeout(1200); await view(name === 'lake' ? 11 : 14, name === 'lake' ? .75 : .6);
      const o = await g(() => { const G = window.__game; G.ltsSim(8); return G.lts388; });
      if (name !== 'lake') await aim(o.h.x, o.h.y, o.h.z, 3.2, .42, Math.atan2(23.5 - o.h.x, 88.8 - o.h.z));
      await page.waitForTimeout(900); await hideUI(); const q = await g(() => window.__game.lts388); console.log('shot', name, JSON.stringify({ o: q.o, h: q.h, scr: q.scr }));
      await page.screenshot({ path: SP + 'life388-' + name + '.png' });
    }
    await g(() => window.__game.setEve(0));
    console.log('help count', await g(() => document.body.innerHTML.includes('433 записи')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
