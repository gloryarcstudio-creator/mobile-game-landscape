// v42: the settlement's name, the chronicle, frozen ponds, snowmen, spring wildflowers
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) await run('winter42-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(8000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'chron', 'nameSh']) document.getElementById(id).hidden = true; document.getElementById('panel').hidden = true; });
    await hide();
    console.log(nm, 'chron at load:', JSON.stringify(await g(() => window.__game.chron)), '| keys', (await g(() => window.__game.chronKeys)).length);
    // the journal row, naming
    await page.click('#taskBtn', { force: true }); await page.waitForTimeout(500);
    console.log(nm, 'journal row:', await g(() => { const r = document.getElementById('jTown'); return r ? r.textContent : 'none'; }));
    await page.screenshot({ path: SP + 's42-' + nm + '-journal.png' });
    await page.click('#jName', { force: true }); await page.waitForTimeout(400);
    await page.fill('#nameIn', '  Тихая   Заводь  '); await page.screenshot({ path: SP + 's42-' + nm + '-name.png' });
    await page.press('#nameIn', 'Enter'); await page.waitForTimeout(500);
    console.log(nm, 'named:', await g(() => window.__game.town + ' | toast ' + document.getElementById('toast').textContent + ' | journal open ' + !document.getElementById('journal').hidden + ' | row ' + (document.getElementById('jTown') || {}).textContent));
    // time passes: winter of the third year
    await hide();
    await g(() => { window.__game.playT = 1440 * 2 + 1080 + 20; }); await page.waitForTimeout(4500);
    console.log(nm, 'winter:', JSON.stringify(await g(() => window.__game.chron.slice(-3))), '| ice', await g(() => window.__game.ice));
    if (nm === 'l') {
      for (let k = 0; k < 8; k++) { await g(() => window.__game.sim(15)); await page.waitForTimeout(400); }
      const sm = await g(() => window.__game.snowmen);
      console.log(nm, 'snowmen:', JSON.stringify(sm), '| makers', await g(() => window.__game.folk.map((f, k) => window.__game.folkStatus(k)).filter(t => t.includes('снегов')).length));
      await page.waitForTimeout(3000);
      if (sm.length) { await g(p => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + 1; G.cam.dist = 9; G.applyCam(); }, sm[0]); await page.waitForTimeout(2500); await page.screenshot({ path: SP + 's42-l-snowman.png' }); }
      const ic = await g(() => window.__game.ice);
      const cells = JSON.parse(ic.split(' ').slice(2).join(' ') || '[]');
      if (cells.length) { await g(p => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + 1; G.cam.dist = 10; G.applyCam(); }, cells[0]); await page.waitForTimeout(2500); await page.screenshot({ path: SP + 's42-l-ice.png' }); }
      console.log(nm, 'chron after winter:', JSON.stringify(await g(() => window.__game.chron.slice(-4))));
      // spring of the fourth year: snowmen melt, wildflowers
      await g(() => { window.__game.playT = 1440 * 3 + 40; }); await page.waitForTimeout(7000);
      console.log(nm, 'spring:', await g(() => window.__game.wild + ' | snowmen ' + JSON.stringify(window.__game.snowmen) + ' | ice ' + window.__game.ice));
      await g(() => { const G = window.__game; G.cam.tx = 8; G.cam.tz = 8; G.cam.dist = 12; G.applyCam(); }); await page.waitForTimeout(2500); await page.screenshot({ path: SP + 's42-l-wild.png' });
      // the finale sheet with the name
      await g(() => window.__game.openFinale()); await page.waitForTimeout(800);
      console.log(nm, 'finale:', await g(() => document.getElementById('finTitle').textContent + ' | name btn hidden ' + document.getElementById('finName').hidden));
      await hide();
    }
    // the chronicle sheet
    await page.click('#taskBtn', { force: true }); await page.waitForTimeout(500); await page.click('#jChron', { force: true }); await page.waitForTimeout(500);
    console.log(nm, 'chronicle:', await g(() => document.getElementById('chTitle').textContent + ' || ' + [...document.querySelectorAll('#chList > *')].slice(0, 8).map(e => e.textContent).join(' | ')));
    await page.screenshot({ path: SP + 's42-' + nm + '-chron.png' });
    await page.click('#chClose', { force: true }); await page.waitForTimeout(300);
    console.log(nm, 'back to journal:', await g(() => !document.getElementById('journal').hidden));
    // the photo caption
    await hide(); await g(() => { document.getElementById('help').hidden = false; }); await page.click('#snapBtn', { force: true }); await page.waitForTimeout(800);
    if (nm === 'l') await page.screenshot({ path: SP + 's42-l-snap.png' });
  });
};
