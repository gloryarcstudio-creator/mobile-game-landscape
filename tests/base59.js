// old saves keep their untouched land (baseH) after v59: deeds that count changed land must read the same as in v58
const fs = require('fs');
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const pg = await run('base59', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-seen', '1'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); }, save);
    await page.reload(); await page.waitForTimeout(6000);
    console.log(await page.evaluate(() => { const G = window.__game; let sum = 0, hi = 0; for (let c = 0; c < G.W * G.H; c++) { sum += G.baseH[c] * (c % 7 + 1); hi = Math.max(hi, G.baseH[c]); } G.save(); const sv = JSON.parse(localStorage.getItem('living-landscape-proto-v4')); return 'baseH ' + sum + ' max ' + hi + ' | deeds ' + G.deeds.join(' ') + ' | g ' + sv.g + ' | isle ' + G.isle; }));
  }); await pg.close();
};
