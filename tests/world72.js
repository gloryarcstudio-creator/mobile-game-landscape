// v72: the people's house. A save of versions 67-70 (three lands open) loads; the people's house is refused on the old land and built on a
// new land; comfort +2 and the new deed; the flag follows the wind and droops in calm air; at dusk the accordion player comes out and
// plays through the night, he leaves in the morning and stays home in winter; a festival sends residents and children to the nearer of the two halls; a reload keeps it all
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  const only = process.env.ONLY ? process.env.ONLY.split(',') : null;
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { if (only && !only.includes(nm)) continue; const pg = await run('world72-' + nm, w, h, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(8000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet', 'ship']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const look = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; if (yaw != null) G.cam.yaw = yaw; if (pitch != null) G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = n => page.screenshot({ path: SP + 'v72-' + nm + '-' + n + '.png' });
    const NH = () => g(() => window.__game.nhall72);
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); }); await page.waitForTimeout(900);
    console.log(nm, 'version', await g(() => (document.getElementById('verLine') || {}).textContent || ''), 'pop', await g(() => window.__game.pop), 'lock:', JSON.stringify(await g(() => window.__game.whyNot('nhall'))), 'nhall72', JSON.stringify(await NH()));
    await g(() => window.__game.give(150, 150, 150, 150));
    // refused on the old land
    console.log(nm, 'old land (20,12):', await g(() => window.__game.placeWhy(20, 12, 'nhall')), '| (30,18):', await g(() => window.__game.placeWhy(30, 18, 'nhall')));
    const sp = await g(() => window.__game.spot('nhall')); console.log(nm, 'suggested spot', sp, 'region', await g(sp => { const [i, j] = sp.split(',').map(Number); return window.__game.regionXA[j * 70 + i]; }, sp));
    const c0 = await g(() => window.__game.comfortInfo);
    const ok = await g(sp => { const [i, j] = sp.split(',').map(Number); return window.__game.buildAt('nhall', i, j); }, sp); console.log(nm, 'built:', ok, 'again:', await g(() => window.__game.whyNot('nhall')));
    await g(() => { window.__game.finishB('nhall'); window.__game.sim(.5); }); await page.waitForTimeout(600);
    let n = await NH(); console.log(nm, 'nhall72', JSON.stringify(n), '| toast:', await toast(), '| comfort', c0, '->', await g(() => window.__game.comfortInfo), '| deed 28', (await g(() => window.__game.deeds)).slice(27).join(','));
    if (!n.xy) return;
    const [X, Z] = n.xy;
    await g(() => window.__game.festEnd()); await hide();
    // the flag in a breeze from the north-east and in calm air
    await g(() => window.__game.windSet(2.4, .9)); await page.waitForTimeout(800); n = await NH(); console.log(nm, 'breeze: ry', n.ry, 'want', +(2.4 - Math.PI / 2).toFixed(3), 'droop', n.droop);
    await look(X, Z + .6, 9, .45, .5); await page.waitForTimeout(1500); await shot('day');
    await g(() => window.__game.windSet(5.5, .1)); await page.waitForTimeout(800); n = await NH(); console.log(nm, 'calm: ry', n.ry, 'droop', n.droop);
    await look(X + .8, Z + 1, 5, -.4, .35); await page.waitForTimeout(1000); await shot('calm');
    await g(() => window.__game.windSet(.8, .7));
    // a warm evening: the accordion player comes out and plays
    await g(() => window.__game.setEve(.5)); await page.waitForTimeout(2500); n = await NH(); console.log(nm, 'evening acc', JSON.stringify(n.acc));
    await look(X - .8, Z + .9, 4.2, .25, .3); await page.waitForTimeout(800); await g(() => window.__game.accNow()); await page.waitForTimeout(700); n = await NH(); console.log(nm, 'tune', JSON.stringify(n.acc)); await shot('acc');
    await look(X, Z + .6, 10, .3, .55); await page.waitForTimeout(1200); await shot('eve');
    await page.waitForTimeout(3000); console.log(nm, 'notebook has nhall:', (await g(() => window.__game.obs)).seen.includes('nhall'), 'chron acc72:', await g(() => { const k = window.__game.chronKeys; return !!k && [...k].includes('acc72'); }));
    // night: he plays on under the lamp; morning: he goes home
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(1800); n = await NH(); console.log(nm, 'night acc', JSON.stringify(n.acc)); await shot('night');
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1800); n = await NH(); console.log(nm, 'morning acc', JSON.stringify(n.acc));
    // winter evening: no music
    await g(() => { window.__game.setSeason(3.4); window.__game.setEve(.5); }); await page.waitForTimeout(2500); n = await NH(); console.log(nm, 'winter evening acc', JSON.stringify(n.acc));
    await g(() => { window.__game.setSeason(1.4); window.__game.setEve(0); }); await page.waitForTimeout(1000);
    // a festival: who goes where
    console.log(nm, 'nearer hall at the house:', await g(([x, z]) => window.__game.festHallAt(x, z + 3), [X, Z]), '| at (8,8):', await g(() => window.__game.festHallAt(8, 8)));
    await g(() => window.__game.fest(20)); await page.waitForTimeout(3500);
    console.log(nm, 'fest:', await g(() => window.__game.festInfo), '| going to the house', (await NH()).fN);
    await look(X, Z + 1.6, 12, .2, .6); await page.waitForTimeout(3500); await shot('fest');
    const near = await g(([x, z]) => window.__game.folkNear(x, z, 4.5).map(f => f[0]), [X, Z]); console.log(nm, 'near the house:', JSON.stringify(near));
    console.log(nm, 'kids at the fest:', JSON.stringify((await g(() => window.__game.kids)).filter(k => k[2] === 'fest' || k[4] === 'fest')));
    await g(() => window.__game.festEnd()); await page.waitForTimeout(500);
    // save and reload
    await g(() => window.__game.save()); await page.reload(); await page.waitForTimeout(8000);
    n = await NH(); console.log(nm, 'after reload:', JSON.stringify(n), 'deed 28', (await g(() => window.__game.deeds)).slice(27).join(','), 'comfort', await g(() => window.__game.comfortInfo));
  }); await pg.close(); }
};
