// v71: makes a save in the format of versions 67-70 (70x44) from latesave.json with the three lands of v67 open and a bridge to the Southern land
const fs = require('fs');
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const pg = await run('mk70save', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(6000); const g = (f, a) => page.evaluate(f, a);
    await g(() => { [1, 2, 3].forEach(k => window.__game.revealLand(k, true)); }); const br = await g(() => window.__game.landBridge(1)); const m = br.match(/at (\d+),(\d+)->(\d+),(\d+)/);
    if (m) console.log('bridge:', await g(a => window.__game.bridgeTo(...a) || 'ok', m.slice(1).map(Number)));
    await g(() => { window.__game.sim(2); window.__game.save(); });
    const s = await g(() => localStorage.getItem('living-landscape-proto-v4')); const o = JSON.parse(s); console.log('h', o.h.length, 'fx', o.fx, 'b', o.b.length, 'br', o.br.length);
    fs.writeFileSync(__dirname + '/latesave70.json', s);
  }); await pg.close();
};
