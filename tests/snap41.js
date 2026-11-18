module.exports = async (run) => {
  await run('snap41', 844, 390, async (page) => {
    await page.evaluate(() => { localStorage.setItem('living-landscape-proto-v3-seen', '1'); });
    await page.reload(); await page.waitForTimeout(2500);
    const go = async () => { await page.evaluate(() => { for (const id of ['news', 'finale', 'journal', 'snap']) document.getElementById(id).hidden = true; document.getElementById('help').hidden = false; }); await page.click('#snapBtn'); await page.waitForTimeout(600);
      const [dl] = await Promise.all([page.waitForEvent('download', { timeout: 4000 }).catch(() => null), page.click('#snapSave')]); await page.waitForTimeout(500);
      return (dl ? 'download ' + dl.suggestedFilename() : 'no download') + ' | toast ' + await page.evaluate(() => document.getElementById('toast').textContent + ' | stub ' + JSON.stringify(window.__saved || null)); };
    console.log('plain page:', await go());
    await page.addInitScript(() => { window.claude = { use: name => new Promise(r => setTimeout(() => r(name === 'downloads' ? { save: req => { window.__saved = { filename: req.filename, size: req.data.size }; return Promise.resolve({ status: 'saved' }); } } : null), 50)) }; });
    await page.reload(); await page.waitForTimeout(2500);
    console.log('in viewer:', await go());
  });
};
