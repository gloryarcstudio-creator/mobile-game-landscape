module.exports = async (run) => { await run('smoke', 844, 390, async (page) => { await page.waitForTimeout(1500); }); };
