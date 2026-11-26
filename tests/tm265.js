// v265: the Terra Mir features after the merge: «Следующий шаг», price and «Другое место», the build list with the new houses, the atlas, the voyage card to Рыбачий мыс.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('tm265-' + nm, w, h, async (page) => {
      await page.evaluate(() => { localStorage.clear(); });
      await page.reload(); await page.waitForTimeout(9000);
      const vis = id => page.evaluate(id => { const e = document.getElementById(id); return !!(e && !e.hidden && e.offsetParent !== null); }, id);
      const shot = async n => { await page.screenshot({ path: SP + 'tm265-' + nm + '-' + n + '.png' }); console.log(nm, n, 'task:', await page.evaluate(() => document.getElementById('taskBtn').textContent.replace(/\s+/g, ' ')), '| confirm:', await vis('confirm'), '| cost:', await page.evaluate(() => (document.getElementById('cost') || {}).textContent)); };
      await shot('a-start');
      // follow «Следующий шаг» a few times; confirm any build it proposes
      for (let k = 0; k < 4; k++) {
        await page.click('#taskBtn', { force: true }); await page.waitForTimeout(2500); await shot('b-step' + k);
        if (await vis('confirm')) { if (k === 1 && await vis('altPlot122')) { await page.click('#altPlot122', { force: true }); await page.waitForTimeout(1200); await shot('c-alt'); } await page.click('#yesBtn', { force: true }); await page.waitForTimeout(1500); }
        await page.evaluate(() => { const G = window.__game; if (G.sim) G.sim(40); }); await page.waitForTimeout(1500);
      }
      await shot('d-after');
      // build list
      await page.getByText('Построить', { exact: true }).first().click({ force: true }); await page.waitForTimeout(1200); await shot('e-build');
      const names = await page.evaluate(() => [...document.querySelectorAll('.sheet:not([hidden]) button, .bmenu button, #buildList button')].map(b => b.textContent.replace(/\s+/g, ' ').trim()).filter(Boolean).slice(0, 40));
      console.log(nm, 'build buttons', JSON.stringify(names));
      await page.keyboard.press('Escape'); await page.waitForTimeout(500);
      await page.evaluate(() => { for (const s of document.querySelectorAll('.sheet')) s.hidden = true; });
      await page.click('#bayAtlasBtn', { force: true }); await page.waitForTimeout(1500); await shot('f-atlas');
      await page.evaluate(() => { for (const s of document.querySelectorAll('.sheet')) s.hidden = true; });
      // an old town: the voyage card to Рыбачий мыс
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-ver', '264'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000); await shot('g-old');
      if (await vis('cape123')) { await page.click('#cape123', { force: true }); await page.waitForTimeout(1500); await shot('h-voyage'); }
      else { await page.click('#taskBtn', { force: true }); await page.waitForTimeout(2500); await shot('h-step'); }
      console.log(nm, 'bay', await page.evaluate(() => JSON.stringify(window.__game.blueStrait)));
    }); await pg.close(); }
};
