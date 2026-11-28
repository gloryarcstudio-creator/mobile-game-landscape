// v369: sea otters floating on their backs near the shore of the southern lands: a pair holding paws, a mother with her pup,
// a diver that brings up a shell and cracks it with a stone on its chest; one rolls over now and then. Stepped with klnSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life369', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const home = () => g(() => { const G = window.__game; Object.assign(G.cam, { tx: 52, tz: 88, dist: 24, pitch: .6, yaw: 0 }); G.applyCam(); });
    await home();
    console.log('closed lands', await g(() => window.__game.klnSite()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    const A = await g(() => { const G = window.__game; G.klnSim(3); return G.kln369; }); console.log('RAFT', JSON.stringify(A));
    console.log('a raft appears near the shore', A.sites >= 1 && A.k === 1 && A.shown === 5 ? 'OK' : 'FAIL', A.k, A.shown);
    console.log('floats in the sea', A.o.every(q => q.wet && Math.abs(q.dy) < .03) ? 'OK' : 'FAIL');
    const D = await g(() => { const G = window.__game, o = {}; o.r = G.klnDive(); G.klnSim(1.2); o.under = G.kln369.o[3].st; o.shown = G.kln369.shown; G.klnSim(6); const k = G.kln369; o.after = k.o[3].st; o.stones = k.stones; o.t0 = k.taps; G.klnSim(1.5); o.t1 = G.kln369.taps; G.klnSim(6); o.end = G.kln369.o[3].st; o.cracks = G.kln369.cracks; o.chron = G.kln369.chron; o.wet = G.kln369.o[3].wet; return o; });
    console.log('DIVE', JSON.stringify(D));
    console.log('dives and comes up with a shell', D.r === 1 && D.under === 'under' && D.shown === 4 && (D.after === 'crack' || D.after === 'up') && D.stones === 1 ? 'OK' : 'FAIL');
    console.log('cracks it with a stone', D.t1 - D.t0 >= 3 && D.end === 'float' && D.cracks === 1 && D.chron && D.wet ? 'OK' : 'FAIL');
    const R = await g(() => { const G = window.__game, o = {}; let k = 0; while (k++ < 40 && G.kln369.o[1].st !== 'float') G.klnSim(.5); o.r = G.klnRoll(1); G.klnSim(.8); o.mid = G.kln369.o[1].st; G.klnSim(1.2); o.end = G.kln369.o[1].st; return o; });
    console.log('rolls over', R.r === 1 && R.mid === 'roll' && R.end === 'float' ? 'OK' : 'FAIL', JSON.stringify(R));
    const N = await g(() => { const G = window.__game, a = G.kln369; G.klnSim(60); const b = G.kln369; return { dives: b.dives - a.dives, rolls: b.rolls - a.rolls, cracks: b.cracks - a.cracks, wet: b.o.every(q => q.wet), k: b.k }; });
    console.log('natural', N.dives >= 2 && N.rolls >= 3 && N.cracks >= 1 && N.wet && N.k === 1 ? 'OK' : 'FAIL', JSON.stringify(N));
    const F = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40 }); G.applyCam(); G.klnSim(3); return G.kln369; }); console.log('gone in the north', F.k === 0 && F.shown === 0 ? 'OK' : 'FAIL', F.k, F.shown);
    // close-ups: the raft, and the diver cracking a shell
    await home(); const B = await g(() => { const G = window.__game; G.klnSim(3); const k = G.kln369; if (k.o[3].st !== 'float') G.klnSim(8); return G.kln369; });
    for (const name of ['raft', 'crack']) {
      const o = name === 'raft' ? B : await g(() => { const G = window.__game; let k = 0; while (k++ < 40 && G.kln369.o[3].st !== 'float') G.klnSim(.5); G.klnDive(); G.klnSim(5.5); let n = 0; while (n++ < 20 && G.kln369.o[3].st !== 'crack') G.klnSim(.5); G.klnSim(.6); return G.kln369; });
      const c = name === 'raft' ? o.o[0] : o.o[3]; await aim(c.x, o.wl, c.z, (o.wl - 1.2) / Math.sin(.55) + (name === 'raft' ? 3.4 : 2.2), .55, .5);
      await page.waitForTimeout(1200); await hideUI(); const q = await g(() => window.__game.kln369); console.log('shot', name, JSON.stringify({ st: q.o[3].st, stones: q.stones, shown: q.shown, k: q.k }));
      await page.screenshot({ path: SP + 'life369-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('414 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
