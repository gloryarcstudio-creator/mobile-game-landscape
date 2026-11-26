// v265: house scenes on the Terra Mir houses, HUD hidden, camera on the action.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  const pg = await run('look265b', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '265'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(8000);
    const g = (f, a) => page.evaluate(f, a);
    const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 100 }).catch(() => console.log('timeout', cond.toString().slice(6, 140)));
    const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
    await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } for (const q of ['.hud', '#bayBrand', '#bayAtlasBtn', '#cape123', '#home123']) { const e = document.querySelector(q); if (e) e.style.visibility = 'hidden'; } const G = window.__game; G.setSeason(3.4); G.setEve(0); G.weather('clear', 999); });
    const shot = async n => { await page.screenshot({ path: SP + 'look265b-' + n + '.png' }); console.log('shot', n); };
    const at = (i, j, yaw) => lookAt(i + 1, j + 1.2, 9, yaw == null ? .6 : yaw, .42);
    console.log('houses', await g(() => JSON.stringify(window.__game.buildings.filter(b => b.t === 'house').map(b => [b.i, b.j, b.lvl])))); await until(() => window.__game.icicles.k > .7, 150000);
    for (const [i, j] of [[8, 13], [12, 16], [6, 13], [13, 6], [31, 11]]) { await at(i, j); await page.waitForTimeout(400); const r = await g(() => window.__game.jackdawNow()); console.log('jackdaw', i, j, r); if (r === 1) break; }
    let R = JSON.parse(await g(() => JSON.stringify(window.__game.jackdaw241))); await lookY(R.at[0], R.at[1], R.at[2], 9, .6, .38);
    await until(() => { const q = window.__game.jackdaw241; return q.birds && q.birds.filter(b => b === 'sit' || b === 'hop').length >= 2; }, 90000); await page.waitForTimeout(800); console.log('jackdaw', await g(() => JSON.stringify(window.__game.jackdaw241).slice(0, 400))); await shot('jackdaw');
    console.log('chim', await g(() => { const G = window.__game; return JSON.stringify(G.buildings.map((b, k) => b.t === 'house' ? [b.i, b.j, b.lvl] : null).filter(Boolean)); }));
    await shot('jackdaw2');
    await g(() => window.__game.setSeason(2.3)); await page.waitForTimeout(1500);
    for (let q = 0; q < 6; q++) { const r = await g(() => window.__game.sweepNow()); console.log('sweep now', r); if (r === 1) break; await page.waitForTimeout(3000); }
    await until(() => window.__game.sweep94.st === 'roof', 150000); R = JSON.parse(await g(() => JSON.stringify(window.__game.sweep94))); if (R.f) await lookY(R.f[0], R.f[4] + .3, R.f[1], 9, -.9, .38); await page.waitForTimeout(1800); console.log('sweep', JSON.stringify(R)); await shot('sweep');
    await g(() => window.__game.setSeason(1.5)); await page.waitForTimeout(2000);
    for (const [i, j] of [[8, 13], [12, 16], [6, 13], [13, 6], [31, 11]]) { await at(i, j, .2); await page.waitForTimeout(400); const r = await g(() => window.__game.herbNow()); console.log('herb', i, j, r, await g(() => window.__game.herb193.why)); if (r === 1) break; }
    R = JSON.parse(await g(() => JSON.stringify(window.__game.herb193)));
    await until(() => window.__game.herb193.hung >= 3, 300000); R = JSON.parse(await g(() => JSON.stringify(window.__game.herb193))); console.log('herb', JSON.stringify(R).slice(0, 300)); await lookY(R.mid[0], 1.6, R.mid[1] + .3, 9, .2, .3); await page.waitForTimeout(900); await shot('herb');
  }); await pg.close();
};
