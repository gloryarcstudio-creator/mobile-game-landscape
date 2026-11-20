// v73: the boat station. A save of versions 67-70 loads; the station is refused away from water and built at the shore, facing the water;
// comfort +2 and the new deed; three boats moor at the jetty, back out one after another and row out, rest on the water and row back;
// in the evening they come home and wait, in winter they are put away; a reload keeps the station and its turn
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  const only = process.env.ONLY ? process.env.ONLY.split(',') : null;
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { if (only && !only.includes(nm)) continue; const pg = await run('world73-' + nm, w, h, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(8000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet', 'ship']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const look = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; if (yaw != null) G.cam.yaw = yaw; if (pitch != null) G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = n => page.screenshot({ path: SP + 'v73-' + nm + '-' + n + '.png' });
    const BT = () => g(() => window.__game.boats73);
    const brief = b => JSON.stringify({ st: b.st, xz: b.xz, g: b.g, rk: b.rk, trips: b.trips, want: b.want, info: b.info });
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); }); await page.waitForTimeout(900);
    console.log(nm, 'version', await g(() => (document.getElementById('verLine') || {}).textContent || ''), 'pop', await g(() => window.__game.pop), 'lock:', JSON.stringify(await g(() => window.__game.whyNot('boats'))), 'boats73', JSON.stringify(await BT()));
    await g(() => window.__game.give(150, 150, 150, 150));
    if (await g(() => !!window.__game.whyNot('boats'))) { const ys = await g(() => window.__game.spot('shipyard')); const yo = await g(ys => { const [i, j] = ys.split(',').map(Number); return window.__game.buildAt('shipyard', i, j); }, ys);
      await g(() => { window.__game.finishB('shipyard'); window.__game.sim(.5); window.__game.festEnd(); }); await page.waitForTimeout(600); await g(() => window.__game.give(150, 150, 150, 150)); console.log(nm, 'shipyard first at', ys, yo, '-> lock:', JSON.stringify(await g(() => window.__game.whyNot('boats')))); }
    // refused away from water
    console.log(nm, 'inland (20,12):', await g(() => window.__game.placeWhy(20, 12, 'boats')), '| (30,18):', await g(() => window.__game.placeWhy(30, 18, 'boats')));
    // the places where the station can stand, and how many of them have open water in front of the jetty
    const cands = await g(() => { const G = window.__game, out = []; for (let j = 1; j < 61; j++) for (let i = 1; i < 69; i++) if (G.placeWhy(i, j, 'boats') === '') out.push([i, j]); return out; });
    console.log(nm, 'valid places', cands.length, 'e.g.', JSON.stringify(cands.slice(0, 6)));
    const sp = await g(() => window.__game.spot('boats')); console.log(nm, 'suggested spot', sp);
    const c0 = await g(() => window.__game.comfortInfo);
    const ok = await g(sp => { const [i, j] = sp.split(',').map(Number); return window.__game.buildAt('boats', i, j); }, sp); console.log(nm, 'built:', ok, 'again:', await g(() => window.__game.whyNot('boats')));
    await g(() => { window.__game.finishB('boats'); window.__game.sim(.5); }); await page.waitForTimeout(600);
    let b = await BT(); console.log(nm, 'boats73', JSON.stringify(b), '| toast:', await toast(), '| comfort', c0, '->', await g(() => window.__game.comfortInfo), '| deed 29', (await g(() => window.__game.deeds)).slice(28).join(','));
    if (!b.xy) return;
    const [X, Z] = b.xy, F = [Math.sin(b.rot), Math.cos(b.rot)];
    await g(() => window.__game.festEnd()); await hide();
    await page.waitForTimeout(4000); b = await BT(); console.log(nm, 'moored:', brief(b), 'spots', JSON.stringify(b.spots));
    await look(X + F[0] * 1.2, Z + F[1] * 1.2, 9, b.rot + .5, .5); await page.waitForTimeout(1500); await shot('moor');
    // they leave one after another: the first backs out from the jetty and rows away
    await g(() => window.__game.rowGo()); await page.waitForTimeout(2500); b = await BT(); console.log(nm, 'leaving:', brief(b), 'oars', JSON.stringify(b.oar));
    await look(X + F[0] * 2.4, Z + F[1] * 2.4, 6, b.rot + .9, .4); await page.waitForTimeout(1200); await shot('leave');
    for (let q = 0; q < 3; q++) { await g(() => window.__game.rowGo()); await page.waitForTimeout(2500); }
    b = await BT(); console.log(nm, 'out:', brief(b), 'chron row73:', await g(() => [...window.__game.chronKeys].includes('row73')));
    // skip to the end of the trips and let them rest on the water
    await g(() => window.__game.rowSkip()); await page.waitForTimeout(2500); b = await BT(); console.log(nm, 'resting:', brief(b));
    const k = b.st.findIndex(s => s === 'idle' || s === 'out'); if (k >= 0) { const [x, z] = b.xz[k]; await look(x, z, 4.5, .6, .35); await page.waitForTimeout(1500); await shot('row'); }
    await look(X + F[0] * 4, Z + F[1] * 4, 16, b.rot + .3, .7); await page.waitForTimeout(1500); await shot('lake');
    await page.waitForTimeout(2000); console.log(nm, 'notebook has boats:', (await g(() => window.__game.obs)).seen.includes('boats'), 'seen now', (await BT()).seen);
    // evening: the boats row home
    await g(() => window.__game.setEve(.5)); await page.waitForTimeout(2500); b = await BT(); console.log(nm, 'evening:', brief(b));
    await g(() => window.__game.rowSkip()); await page.waitForTimeout(3000); b = await BT(); console.log(nm, 'evening, skipped:', brief(b));
    await g(() => window.__game.rowSkip()); await page.waitForTimeout(3000); b = await BT(); console.log(nm, 'evening, home:', brief(b));
    await look(X + F[0] * 1.2, Z + F[1] * 1.2, 7, b.rot - .6, .45); await page.waitForTimeout(1200); await shot('eve');
    // winter: put away
    await g(() => { window.__game.setEve(0); window.__game.setSeason(3.4); }); await page.waitForTimeout(3500); b = await BT(); console.log(nm, 'winter:', brief(b), 'vis', JSON.stringify(b.vis));
    await g(() => window.__game.setSeason(1.4)); await page.waitForTimeout(3500); b = await BT(); console.log(nm, 'summer again:', brief(b), 'vis', JSON.stringify(b.vis));
    // save and reload
    await g(() => window.__game.save()); await page.reload(); await page.waitForTimeout(8000); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); }); await page.waitForTimeout(3000);
    b = await BT(); console.log(nm, 'after reload:', JSON.stringify({ n: b.n, xy: b.xy, rot: b.rot, st: b.st, spots: b.spots.length }), 'deed 29', (await g(() => window.__game.deeds)).slice(28).join(','), 'comfort', await g(() => window.__game.comfortInfo));
  }); await pg.close(); }
};
