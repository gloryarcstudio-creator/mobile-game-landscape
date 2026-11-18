// v43: children by the improved houses, the five new decorations, bees, the tap on a child, evening, feast, winter
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) await run('kids43-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap']) document.getElementById(id).hidden = true; document.getElementById('panel').hidden = true; });
    await hide();
    await g(() => { window.__game.setSeason(1.5); window.__game.setEve(0); window.__game.weather('clear', 999); });
    console.log(nm, 'toast at start:', await g(() => document.getElementById('toast').textContent));
    // the five new decorations by the house at (8,13)
    const placed = await g(() => { const G = window.__game, out = {}; const kinds = ['sandbox', 'slide', 'haystack', 'beehive', 'barrel'];
      const cells = []; for (let r = 2; r <= 5; r++) for (let j = 13 - r; j <= 14 + r; j++) for (let i = 8 - r; i <= 9 + r; i++) if (Math.max(Math.abs(i - 8.5), Math.abs(j - 13.5)) >= r - .5 && Math.max(Math.abs(i - 8.5), Math.abs(j - 13.5)) < r + .5) cells.push([i, j]);
      for (const k of kinds) { for (const [i, j] of cells) { if (G.putDecor(i, j, k)) { out[k] = [i, j]; break; } } } return out; });
    console.log(nm, 'placed:', JSON.stringify(placed));
    await g(() => { window.__game.kidSim(25); }); await page.waitForTimeout(1500);
    console.log(nm, 'kids:', JSON.stringify(await g(() => window.__game.kids)), '| bees:', await g(() => window.__game.bees));
    console.log(nm, 'go play:', await g(() => window.__game.kidsPlay()));
    await g(() => window.__game.kidSim(8)); await page.waitForTimeout(2500);
    const ks = await g(() => window.__game.kids); console.log(nm, 'kids after 6 s:', JSON.stringify(ks));
    const look = (p, d, dz) => g(([p, d, dz]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5 + (dz || 0); G.cam.dist = d; G.applyCam(); }, [p, d, dz]);
    if (nm === 'l') {
      await look([8.5, 13.5], 9, 1.5); await page.waitForTimeout(1500); await page.screenshot({ path: SP + 'k43-l-overview.png' });
      for (const k of ['sandbox', 'slide', 'haystack', 'beehive', 'barrel']) { if (!placed[k]) continue; await look(placed[k], 9, .3); await page.waitForTimeout(1200); await page.screenshot({ path: SP + 'k43-l-' + k + '.png', clip: { x: 272, y: 75, width: 300, height: 220 } }); }
      // the slide cycle
      if (placed.slide) { await look(placed.slide, 9, .3); for (let q = 0; q < 4; q++) { await page.waitForTimeout(700); await page.screenshot({ path: SP + 'k43-l-slide' + q + '.png', clip: { x: 322, y: 105, width: 200, height: 150 } }); } }
    } else { await look([8.5, 13.5], 11, 1.5); await page.waitForTimeout(1500); await page.screenshot({ path: SP + 'k43-' + nm + '-overview.png' }); }
    // a tap on a child
    const kp = await g(() => { const G = window.__game, k = G.kids; for (let q = 0; q < k.length; q++) { const p = G.project(k[q][0], k[q][1]); if (p[0] > 20 && p[1] > 60 && p[0] < innerWidth - 20 && p[1] < innerHeight - 90) return [q, p]; } return null; });
    if (kp) { await page.mouse.click(kp[1][0], kp[1][1] - 8); await page.waitForTimeout(500); console.log(nm, 'tap child:', await g(() => document.getElementById('toast').textContent)); await page.screenshot({ path: SP + 'k43-' + nm + '-tap.png' }); }
    if (nm !== 'l') return;
    // wishes
    for (const ty of ['play', 'hive', 'hay']) console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty));
    // a feast
    await g(() => { window.__game.fest(14); window.__game.kidSim(6); }); await page.waitForTimeout(1500);
    console.log(nm, 'feast kids:', JSON.stringify((await g(() => window.__game.kids)).map(k => k[2] + '/' + k[4])));
    await look([12.5, 15.5], 8); await page.waitForTimeout(800); await page.screenshot({ path: SP + 'k43-l-feast.png' });
    await g(() => { window.__game.sim(12); window.__game.kidSim(12); });
    // evening: children run home
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(2500); await g(() => window.__game.kidSim(10));
    console.log(nm, 'evening kids:', JSON.stringify((await g(() => window.__game.kids)).map(k => k[2] + ' ' + k[5])), '| bees:', await g(() => window.__game.bees));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(2500); await g(() => window.__game.kidSim(12));
    console.log(nm, 'morning kids:', JSON.stringify((await g(() => window.__game.kids)).map(k => k[2] + ' ' + k[5])));
    // winter: slide and snow
    await g(() => window.__game.setSeason(3.5)); await page.waitForTimeout(3000);
    console.log(nm, 'winter go play:', await g(() => window.__game.kidsPlay()), '| bees:', await g(() => window.__game.bees)); await g(() => window.__game.kidSim(8)); await page.waitForTimeout(1500);
    console.log(nm, 'winter kids:', JSON.stringify((await g(() => window.__game.kids)).map(k => k[2] + '/' + k[3])));
    if (placed.slide) { await look(placed.slide, 9, .3); await page.waitForTimeout(1200); await page.screenshot({ path: SP + 'k43-l-winter.png', clip: { x: 222, y: 55, width: 400, height: 260 } }); }
    // spring: the maypole
    await g(() => window.__game.setSeason(.5)); await page.waitForTimeout(2500);
    console.log(nm, 'spring go play:', await g(() => { let n = 0; for (let q = 0; q < 6; q++) n += window.__game.kidsPlay(); return n; })); await g(() => window.__game.kidSim(8)); await page.waitForTimeout(1500);
    console.log(nm, 'spring kids:', JSON.stringify((await g(() => window.__game.kids)).map(k => k[2] + '/' + k[3])));
    const st = await g(() => window.__game.seaDec); if (st.at) { await look(st.at, 7, .5); await page.waitForTimeout(1000); await page.screenshot({ path: SP + 'k43-l-may.png' }); }
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-5)));
  });
};
