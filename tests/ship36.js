// v36: trader ship: arrival, sheet, buying, placing the rare decoration, removing to stock, leaving, save/load, deed
const SP = require('path').join(__dirname, 'shots') + '/';
module.exports = async (run) => {
  for (const [nm, w, h] of [['land', 844, 390], ['port', 390, 844]]) await run('ship36-' + nm, w, h, async (page) => {
    const O = { force: true, timeout: 15000 }, KEY = 'living-landscape-proto-v4', out = [];
    const toastTxt = () => page.evaluate(() => document.getElementById('toast').textContent);
    await page.evaluate(() => { localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); document.getElementById('help').hidden = true; });
    out.push('no pier: ' + await page.evaluate(() => { const g = window.__game; g.shipT = 0; return g.ship; }));
    out.push('setup: ' + await page.evaluate(() => { const g = window.__game; g.give(60, 60, 60, 60); const r = []; for (const k of ['house', 'lumber', 'gather']) { r.push(k + ' ' + g.build(k)); g.sim(25); } g.give(0, 0, 0, 80); g.sim(60); r.push('pop ' + g.pop + ' fisher ' + g.build('fisher')); g.sim(30); r.push('pier ' + g.build('pier') + ' ' + g.whyNot('pier')); g.sim(40); return r.join(', ') + ' | ' + g.buildings.map(b => b.t + (b.done ? '' : '(…)')).join(','); }));
    out.push('pier but island not found yet: ' + await page.evaluate(async () => { const g = window.__game; g.shipT = 0; await new Promise(r => setTimeout(r, 1200)); return g.ship; }));
    await page.evaluate(() => window.__game.reveal());
    // real arrival: timer to zero, then the ship sails in
    await page.evaluate(() => { const g = window.__game, b = g.buildings.find(x => x.t === 'pier'); g.shipT = 0.1; g.cam.tx = b.i + 1; g.cam.tz = b.j + 1; g.cam.dist = 22; g.applyCam(); });
    await page.waitForTimeout(2500); out.push('after timer: ' + await page.evaluate(() => window.__game.ship + ' at ' + window.__game.shipXZ.map(v => v.toFixed(1))));
    await page.screenshot({ path: SP + 'f36-' + nm + '-coming.png' });
    out.push('jump to dock: ' + await page.evaluate(() => window.__game.shipNow()) + ' -> ' + await page.evaluate(() => window.__game.ship));
    await page.waitForTimeout(2500); await page.screenshot({ path: SP + 'f36-' + nm + '-dock.png' });
    // tap the ship
    const pos = await page.evaluate(() => { const g = window.__game, p = g.shipXZ; return g.project(p[0], p[1]); });
    await page.mouse.click(pos[0], pos[1] - 8); await page.waitForTimeout(700);
    out.push('tap on ship opens sheet: ' + await page.evaluate(() => !document.getElementById('ship').hidden + ' | ' + document.getElementById('shipText').textContent + ' | ' + [...document.querySelectorAll('#shipList .goal')].map(e => e.textContent).join(' ; ') + ' | button: ' + document.getElementById('shipBuy').textContent + ' disabled ' + document.getElementById('shipBuy').disabled));
    await page.screenshot({ path: SP + 'f36-' + nm + '-sheet.png' });
    await page.click('#shipClose', O); await page.waitForTimeout(400);
    // pier panel
    const pp = await page.evaluate(() => { const g = window.__game, b = g.buildings.find(x => x.t === 'pier'); return g.project(b.i + 1, b.j + 1); });
    await page.mouse.click(pp[0], pp[1]); await page.waitForTimeout(700);
    out.push('pier panel: ' + await page.evaluate(() => document.getElementById('pInfo').textContent + ' | ' + document.getElementById('pAct').textContent + ' hidden ' + document.getElementById('pAct').hidden));
    // save and reload while docked keeps the offer
    const offer = await page.evaluate(() => window.__game.ship);
    await page.evaluate(() => window.__game.save()); await page.reload(); await page.waitForTimeout(3500);
    await page.evaluate(() => { for (const id of ['help', 'news']) document.getElementById(id).hidden = true; });
    out.push('before reload: ' + offer + ' | after reload: ' + await page.evaluate(() => window.__game.ship));
    await page.evaluate(() => window.__game.shipNow());
    // not enough, then enough
    out.push('buy without food: ' + await page.evaluate(() => { const g = window.__game; g.give(-g.wood, -g.planks, -g.stone, -g.food); g.openShip(); return document.getElementById('shipBuy').textContent + ' -> ' + g.shipBuy(); }));
    await page.evaluate(() => { window.__game.give(40, 40, 40, 40); window.__game.openShip(); }); await page.waitForTimeout(300);
    await page.click('#shipBuy', O); await page.waitForTimeout(800);
    out.push('bought: ' + await page.evaluate(() => { const g = window.__game; return g.ship + ' | stock ' + g.rare + ' | res w' + g.wood + ' p' + g.planks + ' s' + g.stone + ' f' + g.food + ' | ui ' + g.ui + ' | sheet hidden ' + document.getElementById('ship').hidden; }) + ' | toast: ' + await toastTxt());
    // place it by a tap on free ground
    const spot = await page.evaluate(() => { const g = window.__game, h = g.buildings.find(b => b.t === 'house'); for (let y = h.j - 2; y <= h.j + 3; y++) for (let x = h.i - 2; x <= h.i + 3; x++) { const c = y * 50 + x; if (g.heights[c] >= 2 && !g.bld[c] && !g.obj[c]) { g.cam.tx = x + .5; g.cam.tz = y + .5; g.cam.dist = 12; g.applyCam(); return [x, y]; } } });
    await page.waitForTimeout(1200);
    const sp = await page.evaluate(([x, y]) => window.__game.project(x + .5, y + .5), spot);
    await page.mouse.click(sp[0], sp[1]); await page.waitForTimeout(900);
    out.push('placed: obj ' + await page.evaluate(([x, y]) => window.__game.obj[y * 50 + x], spot) + ' stock ' + await page.evaluate(() => window.__game.rare) + ' deed ' + await page.evaluate(() => window.__game.deeds[14]) + ' | toast: ' + await toastTxt());
    await page.screenshot({ path: SP + 'f36-' + nm + '-placed.png' });
    await page.mouse.click(sp[0] + 30, sp[1] + 30); await page.waitForTimeout(600);
    out.push('second tap with empty stock: ' + await toastTxt() + ' | ui ' + await page.evaluate(() => window.__game.ui));
    await page.waitForTimeout(6000);
    out.push('ship after leaving: ' + await page.evaluate(() => window.__game.ship + ' at ' + window.__game.shipXZ.map(v => v.toFixed(1))));
    // dismiss flow
    await page.evaluate(() => { window.__game.shipNow(); window.__game.openShip(); }); await page.waitForTimeout(300); await page.click('#shipGo', O); await page.waitForTimeout(500);
    out.push('dismissed: ' + await page.evaluate(() => window.__game.ship) + ' | toast: ' + await toastTxt());
    // catalogue lists the rare one only when in stock
    await page.evaluate(() => { window.__game.shipNow(); window.__game.give(40, 40, 40, 40); window.__game.shipBuy(); });
    out.push('all five meshes: ' + await page.evaluate(() => { const g = window.__game, h = g.buildings[0]; let n = 0; const ks = ['statue', 'sundial', 'birdhouse', 'vane', 'vase']; return ks.map(k => k).join(',') + ' stock ' + g.rare; }));
    console.log(out.join('\n'));
  });
};
