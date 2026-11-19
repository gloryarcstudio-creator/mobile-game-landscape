// v67: a voyage survives a page reload; an old 50x24 save pasted into «Перенести сохранение» loads; a bridge and a house on the Southern land
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname,'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const pg = await run('persist67', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(7000);
    const g = (f, a) => page.evaluate(f, a), toast = () => g(() => document.getElementById('toast').textContent);
    await g(() => { const G = window.__game; G.give(80, 80, 60, 90); G.buildAt('shipyard', 20, 12); G.finishB('shipyard'); G.sim(2); });
    console.log('start:', await g(() => window.__game.voyStart(1)), await g(() => window.__game.voy));
    await g(() => window.__game.voySim(3)); await g(() => window.__game.save());
    console.log('saved vy:', await g(() => JSON.parse(localStorage.getItem('living-landscape-proto-v4')).vy), 'res', await g(() => [window.__game.wood, window.__game.planks, window.__game.food].join(',')));
    await page.reload(); await page.waitForTimeout(1500);
    console.log('after reload, before restart: vy in save', await g(() => JSON.parse(localStorage.getItem('living-landscape-proto-v4')).vy), 'voy', await g(() => window.__game.voy));
    await page.waitForTimeout(4000);
    console.log('after restart:', await g(() => window.__game.voy), 'res', await g(() => [window.__game.wood, window.__game.planks, window.__game.food].join(',')));
    for (let q = 0; q < 30; q++) { await g(() => window.__game.voySim(2)); if ((await g(() => window.__game.voy)).startsWith('land')) break; }
    console.log('arrived:', await g(() => window.__game.voy), 'foundX', await g(() => window.__game.foundX), '|', await toast());
    // a bridge to the Southern land, then a house there
    const br = await g(() => window.__game.landBridge(1)); console.log('bridges:', br);
    const m = br.match(/at (\d+),(\d+)->(\d+),(\d+)/); if (m) { const [ai, aj, bi, bj] = m.slice(1).map(Number); console.log('bridgeTo:', await g(a => window.__game.bridgeTo(...a) || 'ok', [ai, aj, bi, bj]));
      await g(() => window.__game.sim(4)); console.log('reach far end:', await g(([i, j]) => window.__game.reach[j * 70 + i], [bi, bj]));
      const spot = await g(([bi, bj]) => { const G = window.__game; for (let r = 2; r < 9; r++) for (let j = bj; j <= bj + r; j++) for (let i = bi - r; i <= bi + r; i++) if (G.placeWhy(i, j, 'house') === '' ) return [i, j]; return null; }, [bi, bj]);
      console.log('house spot on the Southern land:', JSON.stringify(spot), spot && await g(s => window.__game.buildAt('house', s[0], s[1]), spot));
      for (let k = 0; k < 30; k++) { await g(() => window.__game.sim(5)); const d = await g(() => window.__game.deeds[21]); if (d === '✓') break; }
      console.log('deed «Заселите Южную землю»:', await g(() => window.__game.deeds[21]), '|', await toast()); }
    // an old save pasted into the transfer sheet
    await g(s => { document.getElementById('xfer').hidden = false; document.getElementById('xferText').value = s; }, save); await page.click('#xferLoad', { force: true }); await page.waitForTimeout(2500);
    console.log('xfer old save:', await toast(), '| foundX', await g(() => window.__game.foundX), 'voy', await g(() => window.__game.voy), 'pop', await g(() => window.__game.pop));
  }); await pg.close();
};
