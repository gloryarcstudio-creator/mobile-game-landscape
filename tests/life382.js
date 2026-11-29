// v382: a tortoise on a meadow of the Far land: wanders, nibbles, hides in its shell when the view comes close.
// Stepped with ttsSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life382', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (x, z, d) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: .7, yaw: 0 }); G.applyCam(); }, [x, z, d || 20]);
    await view(28, 87.6);
    console.log('closed lands', await g(() => window.__game.ttsSite()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    let home = null;
    for (const v of [[28, 87.6], [32, 89], [20, 90], [40, 87]]) {
      await view(v[0], v[1]); const r = await g(() => { const G = window.__game, s = G.ttsSite(); return { s, C: G.tts382.C }; });
      console.log('SITE', JSON.stringify(v), JSON.stringify(r)); if (r.s === 1 && !home) home = v;
    }
    console.log('finds a meadow', home ? 'OK' : 'FAIL');
    if (!home) return;
    await view(home[0], home[1]); await g(() => window.__game.ttsSite());
    const A = await g(() => { const G = window.__game; G.ttsSim(2); return G.tts382; });
    console.log('APPEAR', JSON.stringify(A));
    console.log('tortoise appears', A.k > .9 && A.count === 1 && A.legs === 4 && A.o.ok && A.o.out > .9 ? 'OK' : 'FAIL');
    const B = await g(() => { const G = window.__game; let bad = 0, far = 0, walk = 0, eat = 0, moved = 0, lx = null, lz = null;
      for (let q = 0; q < 160; q++) { G.ttsSim(.5); const o = G.tts382.o; if (!o.ok) bad++; far = Math.max(far, o.d); if (o.st === 'walk') walk++; if (o.st === 'eat') eat++; if (lx !== null) moved += Math.hypot(o.x - lx, o.z - lz); lx = o.x; lz = o.z; }
      return { bad, far: +far.toFixed(2), walk, eat, moved: +moved.toFixed(2), hides: G.tts382.hides }; });
    console.log('LIFE', JSON.stringify(B));
    console.log('wanders and nibbles on the meadow', B.bad === 0 && B.far <= 1.5 && B.walk > 20 && B.eat > 20 && B.moved > .5 && B.hides === 0 ? 'OK' : 'FAIL');
    const C = await g(() => { const G = window.__game, o = G.tts382.o; Object.assign(G.cam, { tx: o.x, tz: o.z, dist: 10 }); G.applyCam(); G.ttsSim(1); const a = G.tts382; G.ttsSim(1); const b = G.tts382; G.ttsSim(.7); const c = G.tts382;
      let peekOut = null, back = null; for (let q = 0; q < 300; q++) { G.ttsSim(.05); const x = G.tts382.o; if (x.st === 'peek' && peekOut === null) { G.ttsSim(1.6); peekOut = G.tts382.o.out; } if (peekOut !== null && x.st !== 'peek' && x.st !== 'hide') { back = x.st; break; } }
      G.ttsSim(1); const d = G.tts382; G.ttsSim(5); const e = G.tts382;
      return { early: a.hides, hid: b.hides, st: b.o.st, out: c.o.out, chron: c.chron, peekOut, back, out2: d.o.out, again: e.hides }; });
    console.log('HIDE', JSON.stringify(C));
    console.log('hides in its shell when the view comes close', C.early === 0 && C.hid === 1 && C.st === 'hide' && C.out < .05 && C.chron ? 'OK' : 'FAIL');
    console.log('peeks out and comes back out', C.peekOut > .45 && C.peekOut < .65 && C.back && C.out2 > .9 && C.again === 1 ? 'OK' : 'FAIL');
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.ttsSim(3); return G.tts382; });
    console.log('gone in the north', N.k === 0 && N.count === 0 ? 'OK' : 'FAIL');
    await view(home[0], home[1]); await g(() => { const G = window.__game; G.ttsSim(3); G.setEve(1); }); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game, ev = G.eve; G.ttsSim(3); return { ev: +ev.toFixed(2), k: G.tts382.k }; });
    console.log('not at night', E.ev > .8 && E.k === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    await view(home[0], home[1]); await g(() => window.__game.ttsSim(3));
    for (const [name, pt, yaw] of [['hide', .6, .8], ['peek', .6, .8], ['walk', .55, 2.2]]) {
      const q = await g(p => { const G = window.__game;
        if (p === 'hide') { G.ttsScare(); G.ttsSim(.8); }
        if (p === 'peek') { for (let i = 0; i < 200 && G.tts382.o.st !== 'peek'; i++) G.ttsSim(.05); G.ttsSim(1.5); }
        if (p === 'walk') { for (let i = 0; i < 400 && G.tts382.o.st !== 'walk'; i++) G.ttsSim(.05); G.ttsSim(.6); }
        return G.tts382; }, name), o = q.o, y = q.C[2] * .6 + .1;
      await aim(o.x, y, o.z, 9, pt, yaw); await page.waitForTimeout(700); await hideUI();
      const r = await g(() => window.__game.tts382); console.log('shot', name, JSON.stringify({ st: r.o.st, out: r.o.out, hides: r.hides, scr: r.scr }));
      await page.screenshot({ path: SP + 'life382-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('427 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
