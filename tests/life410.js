// UI survey shots (v410 redesign): HUD, build list, journal, atlas, help, earth tools at three sizes.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const tag = process.env.UITAG || 'ui';
  for (const [sz, w, h] of [['desk', 1280, 800], ['land', 844, 390], ['port', 390, 844]]) {
    const pg = await run(tag + '-' + sz + '-start', w, h, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(8000); });
    const g = (f, a) => pg.evaluate(f, a);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await pg.reload(); await pg.waitForTimeout(8000);
    const shot = async n => { await pg.waitForTimeout(500); await pg.screenshot({ path: SP + tag + '-' + sz + '-' + n + '.png' }); };
    const closeAll = () => g(() => { for (const id of ['help', 'news', 'journal', 'baySheet', 'nameSheet']) { const e = document.getElementById(id); if (e) e.hidden = true; } const d = document.getElementById('simple122'); if (d && d.open) d.close(); });
    await closeAll(); await shot('hud');
    try { await pg.click('#modes [data-mode="build"]'); await pg.waitForTimeout(400); await shot('build'); } catch (e) { console.log('build', e.message.slice(0, 80)); }
    try { await pg.click('#simple122 .qLink'); await pg.waitForTimeout(400); await shot('catalog'); } catch (e) { console.log('catalog', e.message.slice(0, 80)); }
    await closeAll(); for (const id of ['catalog', 'worldSheet', 'work']) await g(i => { const e = document.getElementById(i); if (e) e.hidden = true; }, id);
    try { await pg.click('#modes [data-mode="camera"]'); await pg.click('#modes [data-mode="earth"]'); await pg.waitForTimeout(400); await shot('earth'); await pg.click('#modes [data-mode="camera"]'); } catch (e) { console.log('earth', e.message.slice(0, 80)); }
    await closeAll(); try { await g(() => window.__game.openJ()); await shot('journal'); } catch (e) { console.log('journal', e.message.slice(0, 80)); }
    await closeAll(); try { await pg.click('#bayAtlasBtn'); await shot('atlas'); } catch (e) { console.log('atlas', e.message.slice(0, 80)); }
    await closeAll(); try { await pg.click('#helpBtn'); await shot('help'); } catch (e) { console.log('help', e.message.slice(0, 80)); }
    await closeAll(); try { await pg.click('#chipFolk'); await shot('folk'); } catch (e) { console.log('folk', e.message.slice(0, 80)); }
    await closeAll(); await g(() => { const e = document.getElementById('work'); if (e) e.hidden = true; }); try { await pg.click('#worldBtn'); await shot('world'); } catch (e) { console.log('world', e.message.slice(0, 80)); }
    await g(() => { const e = document.getElementById('worldSheet'); if (e) e.hidden = true; }); try { await g(() => { const t = document.getElementById('toast'); t.textContent = 'Новый житель пришёл в долину'; t.className = 'toast on good'; t.style.transition = 'none'; }); await shot('toast'); } catch (e) { console.log('toast', e.message.slice(0, 80)); }
    await pg.close();
  }
};
