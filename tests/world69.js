// v69: the school (children go there in the daytime, lessons inside, the break in the yard, the bell) and the windmill (cap and
// sails turn to the wind); both are big 4x4 main buildings; comfort +3, farm food +1, a new deed, two notebook rows, survives a reload
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const only = process.env.ONLY ? process.env.ONLY.split(',') : null;
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { if (only && !only.includes(nm)) continue; const pg = await run('world69-' + nm, w, h, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const look = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; if (yaw != null) G.cam.yaw = yaw; if (pitch != null) G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = n => page.screenshot({ path: SP + 'v69-' + nm + '-' + n + '.png' });
    const S = () => g(() => window.__game.school69);
    await hide(); await g(() => { const G = window.__game; G.setSeason(0.4); G.setEve(0); G.weather('clear', 999); }); await page.waitForTimeout(900);
    const kids0 = await g(() => window.__game.kids); console.log(nm, 'kids:', kids0.length, '| lock school:', await g(() => window.__game.lock('school')), '| lock windmill:', await g(() => window.__game.lock('windmill')));
    // put both buildings on the first free flat 4x4 places near the children's homes
    const place = (kind, x0, z0) => g(([kind, x0, z0]) => { const G = window.__game; G.give(80, 80, 80, 0);
      for (let r = 2; r < 22; r++) for (let j = Math.round(z0) - r; j <= Math.round(z0) + r; j++) for (let i = Math.round(x0) - r; i <= Math.round(x0) + r; i++) { if (Math.max(Math.abs(i - x0), Math.abs(j - z0)) < r - 1) continue; if (G.buildAt(kind, i, j)) return [i, j]; } return null; }, [kind, x0, z0]);
    // the old valley of this save is built up, so the main buildings go to the Southern land across a new bridge
    await g(() => { [1, 2, 3].forEach(k => window.__game.revealLand(k, true)); }); const br = await g(() => window.__game.landBridge(1)); const m = br.match(/at (\d+),(\d+)->(\d+),(\d+)/);
    if (m) console.log(nm, 'bridge to the Southern land:', await g(a => window.__game.bridgeTo(...a) || 'ok', m.slice(1).map(Number))); await g(() => window.__game.sim(3));
    const c0 = [17, 30];
    const cf0 = (await S()).comfort;
    const ps = await place('school', c0[0], c0[1]); console.log(nm, 'school placed at', ps, '| toast:', await toast());
    await g(() => { window.__game.finishB('school'); window.__game.sim(1); });
    const pw = await place('windmill', c0[0] + 5, c0[1] - 4); console.log(nm, 'windmill placed at', pw);
    await g(() => { window.__game.finishB('windmill'); window.__game.sim(1); }); await page.waitForTimeout(600);
    let s0 = await S(); console.log(nm, 'school:', JSON.stringify(s0), '| comfort', cf0, '->', s0.comfort, '| deed 24:', await g(() => window.__game.deeds[23]), '| toast:', await toast());
    console.log(nm, 'windmill:', JSON.stringify(await g(() => window.__game.windmill69)));
    if (!ps) return;
    const sx = ps[0] + 1, sz = ps[1] + 1;
    await look(sx, sz + .6, 10, .35, .62); await hide(); await page.waitForTimeout(1200); await shot('school');
    // school time: the children walk to the school, go into the classroom; then the bell and the break
    // the opening feast first: the children are at the town hall until it ends
    await g(() => window.__game.festEnd()); await page.waitForTimeout(600);
    for (let q = 0; q < 30; q++) { const f = await g(() => { const G = window.__game; G.kidSim(1); return G.kids.filter(k => k[2] === 'fest' || k[4] === 'fest').length; }); if (!f) break; if (q === 29) console.log(nm, 'children still at the feast:', f); }
    await g(() => { const G = window.__game; G.schoolForce(1); G.schoolPhase(5); }); console.log(nm, 'sent to school:', await g(() => window.__game.schoolNow()));
    for (let q = 0; q < 14; q++) { await g(() => { window.__game.schoolPhase(5); window.__game.kidSim(2); }); if ((await S()).going === 0) break; }
    await g(() => window.__game.schoolPhase(8)); await page.waitForTimeout(2500); s0 = await S(); console.log(nm, 'lesson:', JSON.stringify(s0)); await shot('lesson');
    await g(() => window.__game.schoolPhase(33.6)); await page.waitForTimeout(3500); s0 = await S(); console.log(nm, 'break:', JSON.stringify(s0), '| kid says:', await g(() => { const G = window.__game; for (let q = 0; q < 8; q++) { try { const t = G.kidSay(q); if (/школ|перемен/.test(t)) return t; } catch (e) {} } return '-'; }));
    await look(sx, sz + 1.6, 9, .3, .5); await page.waitForTimeout(800); await shot('break');
    if (nm === 'l') { await look(sx, sz + 1.2, 9, 2.6, .55); await page.waitForTimeout(900); await shot('break-b');
      await g(() => window.__game.schoolPhase(49.5)); await page.waitForTimeout(3000); s0 = await S(); console.log('back to lessons:', JSON.stringify(s0));
      await g(() => window.__game.schoolForce(-1)); for (let q = 0; q < 10; q++) await g(() => window.__game.kidSim(2)); s0 = await S(); console.log('school day over:', JSON.stringify(s0)); }
    // the windmill turns to the wind
    if (pw) { const mx = pw[0] + 1, mz = pw[1] + 1;
      await g(() => window.__game.windSet(0.3, .25)); await look(mx, mz, 11, .5, .6); await page.waitForTimeout(2500); console.log(nm, 'windmill calm:', JSON.stringify(await g(() => window.__game.windmill69))); await shot('windmill');
      if (nm === 'l') { await g(() => window.__game.windSet(2.4, .95)); await page.waitForTimeout(9000); console.log('windmill storm:', JSON.stringify(await g(() => window.__game.windmill69))); await shot('windmill-storm');
        await look(mx, mz, 10, 2.9, .45); await page.waitForTimeout(900); await shot('windmill-b'); }
      if (nm !== 'l') { const p = await g(([x, z]) => window.__game.project(x, z), [mx, mz]); await page.mouse.click(p[0], p[1]); await page.waitForTimeout(500); await shot('windmill-panel');
        console.log(nm, 'panel:', await g(() => document.getElementById('pInfo').textContent)); } }
    if (nm !== 'l') return;
    // the notebook rows and a reload
    console.log('notebook:', await g(() => window.__game.obs.total), '| seen school/windmill:', await g(() => { const s = window.__game.obs.seen; return ['school', 'windmill'].map(k => k + ':' + s.includes(k)).join(' '); }));
    await g(() => window.__game.save()); await page.reload(); await page.waitForTimeout(8000);
    console.log('after reload:', JSON.stringify(await S()), JSON.stringify(await g(() => window.__game.windmill69)), '| buildings:', await g(() => window.__game.buildings.filter(b => b.t === 'school' || b.t === 'windmill').map(b => b.t + ' ' + b.i + ',' + b.j + (b.done ? ' done' : '')).join(', ')));
  }); await pg.close(); }
};
