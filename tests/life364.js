// v364: a small rainbow in the spray of the mountain brook's biggest fall near the view, on a sunny day with the sun behind the viewer.
// The fade is stepped with sprSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life364', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const Z = await g(() => { const G = window.__game; G.sprPick(); G.sprSim(2); return G.spr364; }); console.log('closed land', !Z.B && Z.why === 'nobrook' && !Z.rainbow ? 'OK' : 'FAIL', Z.why);
    await g(() => { const G = window.__game; G.revealLand(5, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    const F = await g(() => window.__game.frt355); const sp = F.spots.slice().sort((a, b) => b[3] - a[3])[0]; console.log('falls', F.spots.length, JSON.stringify(sp));
    const S = await g(() => window.__game.spr364.sun); const yawA = Math.atan2(S[0], S[1]);
    await aim(sp[0], sp[1] + .1, sp[2], 5, .5, yawA); await page.waitForTimeout(500);
    const A = await g(() => { const G = window.__game; G.sprPick(); G.sprSim(7); return G.spr364; }); console.log('A', JSON.stringify(A));
    console.log('rainbow with the sun behind', A.B && A.k > .9 && A.rainbow && A.mist === 8 && A.face > .9 && A.chron ? 'OK' : 'FAIL');
        await aim(sp[0], sp[1] + .1, sp[2], 5, .5, yawA + Math.PI); await page.waitForTimeout(300);
    const B = await g(() => { const G = window.__game; G.sprSim(7); return G.spr364; }); console.log('none facing the sun', B.k < .05 && !B.rainbow && B.mist === 8 ? 'OK' : 'FAIL', B.k, B.face);
    await aim(sp[0], sp[1] + .1, sp[2], 5, .5, yawA); await g(() => window.__game.setEve(.8)); await page.waitForTimeout(800);
    const C = await g(() => { const G = window.__game; G.sprSim(7); return G.spr364; }); console.log('none at night', C.k < .05 && !C.rainbow ? 'OK' : 'FAIL', C.k);
    await g(() => { const G = window.__game; G.setEve(0); }); await page.waitForTimeout(800); await g(() => window.__game.sprSim(7));
    const Bp = A.B; for (const [name, d, p, dy, dyaw] of [['near', 4.5, .85, .15, .3], ['close', 3, .75, .12, -.3]]) { await aim(Bp[0], Bp[1] + dy, Bp[2], d, p, yawA + dyaw); await page.waitForTimeout(1200); await hideUI(); await page.screenshot({ path: SP + 'life364-' + name + '.png' }); console.log('shot', name, JSON.stringify((await g(() => window.__game.spr364)).scr)); }
    console.log('help count', await g(() => document.body.innerHTML.includes('409 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
