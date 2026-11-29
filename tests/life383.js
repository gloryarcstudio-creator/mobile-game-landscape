// v383: marine iguanas on the Bird Island beach: bask, swim out and back, sneeze salt.
// Stepped with iguSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life383', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (x, z, d) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: .7, yaw: 0 }); G.applyCam(); }, [x, z, d || 20]);
    await view(61.4, 89);
    console.log('closed lands', await g(() => window.__game.iguSite()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    let home = null;
    for (const v of [[61.4, 89], [60, 86], [63, 91], [58, 90]]) {
      await view(v[0], v[1]); const r = await g(() => { const G = window.__game, s = G.iguSite(); const a = G.igu383; return { s, S: a.S, E: a.E, W: a.W }; });
      console.log('SITE', JSON.stringify(v), JSON.stringify(r)); if (r.s === 1 && r.W && !home) home = v;
    }
    console.log('finds a beach by the sea', home ? 'OK' : 'FAIL');
    if (!home) return;
    await view(home[0], home[1]); await g(() => window.__game.iguSite());
    const A = await g(() => { const G = window.__game; G.iguSim(2); return G.igu383; });
    console.log('APPEAR', JSON.stringify({ k: A.k, count: A.count, igs: A.igs }));
    console.log('iguanas bask on the beach', A.k > .9 && A.count === 5 && A.igs.every(q => q.land && !q.water && q.st === 'bask') ? 'OK' : 'FAIL');
    const B = await g(() => { const G = window.__game, ok = G.iguSneeze(); G.iguSim(.2); const a = G.igu383; G.iguSim(2); const b = G.igu383; return { ok, drops: a.drops, chron: a.chron, after: b.drops }; });
    console.log('SNEEZE', JSON.stringify(B));
    console.log('sneezes salt', B.ok === 1 && B.drops >= 4 && B.chron && B.after === 0 ? 'OK' : 'FAIL');
    const C = await g(() => { const G = window.__game, s0 = G.igu383.sneezes; G.iguSim(40); return G.igu383.sneezes - s0; });
    console.log('sneezes by themselves', C >= 3 ? 'OK' : 'FAIL', C);
    const D = await g(() => { const G = window.__game; for (let i = 0; i < 400 && !G.igu383.igs.every(q => q.st === 'bask'); i++) G.iguSim(.1); const ok = G.iguSwim(), seen = {}; let wet = 0, dry = 0, back = false;
      for (let i = 0; i < 800; i++) { G.iguSim(.1); for (const q of G.igu383.igs) { seen[q.st] = 1; if ((q.st === 'out' || q.st === 'in') && q.water) wet++; if (q.st === 'bask' && q.water) dry++; } if (i > 20 && G.igu383.igs.every(q => q.st === 'bask')) { back = true; break; } }
      return { ok, seen: Object.keys(seen), wet, dry, back, home: Math.max(...G.igu383.igs.map(q => q.home)) }; });
    console.log('SWIM', JSON.stringify(D));
    console.log('one swims out to sea and comes back', D.ok === 1 && ['toE', 'out', 'in', 'home'].every(s => D.seen.includes(s)) && D.wet > 10 && D.dry === 0 && D.back && D.home < .05 ? 'OK' : 'FAIL');
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.iguSim(3); return G.igu383; });
    console.log('gone in the north', N.k === 0 && N.count === 0 ? 'OK' : 'FAIL');
    await view(home[0], home[1]); await g(() => { const G = window.__game; G.iguSim(3); G.setEve(1); }); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game, ev = G.eve; G.iguSim(3); return { ev: +ev.toFixed(2), k: G.igu383.k }; });
    console.log('not at night', E.ev > .8 && E.k === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    await view(home[0], home[1]); await g(() => window.__game.iguSim(3));
    for (const [name, pt] of [['bask', .55], ['sneeze', .4], ['swim', .65]]) {
      const q = await g(p => { const G = window.__game;
        if (p === 'swim') { for (let i = 0; i < 400 && !G.igu383.igs.every(q => q.st === 'bask'); i++) G.iguSim(.1); G.iguSwim(); for (let i = 0; i < 400 && !G.igu383.igs.some(q => q.st === 'out'); i++) G.iguSim(.1); G.iguSim(3); }
        return G.igu383; }, name);
      const sw = q.igs.find(x => x.st === 'out' || x.st === 'in'), cx = sw ? sw.x : q.S[0], cz = sw ? sw.z : q.S[1], yaw = sw ? Math.atan2(-q.dir[0], -q.dir[1]) : Math.atan2(q.dir[0], q.dir[1]), y = sw ? q.wl : q.gy + .05;
      await aim(cx, y, cz, 9, pt, yaw); await page.waitForTimeout(500); await hideUI();
      if (name === 'sneeze') await g(() => { const G = window.__game; G.iguSneeze(); G.iguSneeze(); G.iguSim(.15); });
      const r = await g(() => window.__game.igu383); console.log('shot', name, JSON.stringify({ st: r.igs.map(x => x.st), drops: r.drops, scr: r.scr }));
      await page.screenshot({ path: SP + 'life383-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('428 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
