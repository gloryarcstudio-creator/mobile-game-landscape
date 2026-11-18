// v35: three new forgotten places: where they stand, how the ruins and the restored buildings look, effects, deed
const SP = require('path').join(__dirname, 'shots') + '/';
module.exports = async (run) => {
  await run('old35', 844, 390, async (page) => {
    await page.evaluate(() => { localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); document.getElementById('help').hidden = true; });
    const info = () => page.evaluate(() => { const g = window.__game; return g.buildings.filter(b => ['light', 'pavil', 'tower'].includes(b.t)).map(b => b.t + '@' + b.i + ',' + b.j + ' h' + g.heights[b.j * 50 + b.i] + (b.ruin ? ' ruin' : b.done ? ' done' : ' building')).join(' | ') + ' | goal ' + g.goalIdx() + ' popCap ' + g.popCap() + ' comfort ' + g.comfortInfo + ' deed ' + g.deeds[13]; });
    console.log('fresh:', await info());
    await page.evaluate(() => window.__game.reveal());
    const look = async (t, tag, dist) => { await page.evaluate(([t, dist]) => { const g = window.__game, b = g.buildings.find(x => x.t === t); g.cam.tx = b.i + 1; g.cam.tz = b.j + 1; g.cam.dist = dist || 11; g.applyCam(); }, [t, dist]); await page.waitForTimeout(2500); await page.screenshot({ path: SP + 'f35-' + t + '-' + tag + '.png' }); };
    for (const t of ['light', 'pavil', 'tower']) await look(t, 'ruin');
    // panel of a ruin
    const pos = await page.evaluate(() => { const g = window.__game, b = g.buildings.find(x => x.t === 'tower'); return g.project(b.i + 1, b.j + 1); });
    await page.mouse.click(pos[0], pos[1]); await page.waitForTimeout(700);
    console.log('panel:', await page.evaluate(() => document.getElementById('pInfo').textContent + ' | button: ' + document.getElementById('pAct').textContent));
    await page.screenshot({ path: SP + 'f35-panel.png' });
    console.log('restore without resources:', await page.evaluate(() => window.__game.restore('light')), '| toast:', await page.evaluate(() => document.getElementById('toast').textContent));
    console.log('restore all:', await page.evaluate(() => { const g = window.__game; g.give(60, 60, 60, 0); g.give(0, 0, 0, 0); const r = ['light', 'pavil', 'tower'].map(t => { g.give(40, 40, 40, 0); return t + ' ' + g.restore(t); }); return r.join(', '); }));
    await page.evaluate(() => { const g = window.__game; g.sim(120); });
    console.log('after 120 s:', await info());
    await page.evaluate(() => { const g = window.__game; g.sim(200); });
    console.log('after 320 s:', await info(), '| toast:', await page.evaluate(() => document.getElementById('toast').textContent));
    for (const t of ['light', 'pavil', 'tower']) await look(t, 'done');
    await page.evaluate(() => window.__game.setEve(1)); await look('light', 'eve', 16);
    console.log('save has them:', await page.evaluate(() => { window.__game.save(); return JSON.parse(localStorage.getItem('living-landscape-proto-v4')).b.map(b => b.t + (b.ruin ? '(r)' : '')).join(','); }));
  });
};
