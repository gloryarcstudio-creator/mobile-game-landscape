// v38: the four seasons on a developed settlement, landscape and portrait
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]]) await run('season38-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(3000);
    await page.evaluate(() => { for (const id of ['help', 'news', 'finale']) document.getElementById(id).hidden = true; const g = window.__game; g.cam.tx = 14; g.cam.tz = 12; g.cam.dist = nmDist(); g.applyCam(); function nmDist() { return innerWidth > innerHeight ? 20 : 26; } });
    for (const [k, name] of [[0.5, 'spring'], [1.5, 'summer'], [2.5, 'autumn'], [3.5, 'winter']]) {
      await page.evaluate(k => window.__game.setSeason(k), k); await page.waitForTimeout(7000);
      console.log(nm, name, await page.evaluate(() => window.__game.season));
      await page.screenshot({ path: SP + 's38-' + nm + '-' + name + '.png' });
    }
    await page.evaluate(() => window.__game.weather('rain', 30)); await page.waitForTimeout(6000);
    console.log(nm, 'winter + rain weather', await page.evaluate(() => window.__game.season + ' fog ' + window.__game.fog));
    await page.screenshot({ path: SP + 's38-' + nm + '-blizzard.png' });
    // real transition: season from play time, toast on change
    await page.evaluate(() => { const g = window.__game; g.weather('clear', 99); g.setSeason(-1); g.playT = 360 * 2 - 3; });
    await page.waitForTimeout(6000);
    console.log(nm, 'after real change:', await page.evaluate(() => window.__game.season + ' | toast: ' + document.getElementById('toast').textContent + ' | fest ' + window.__game.festInfo + ' | deed ' + window.__game.deeds[15]));
    console.log(nm, 'button:', await page.evaluate(() => document.getElementById('weatherBtn').textContent));
  });
};
