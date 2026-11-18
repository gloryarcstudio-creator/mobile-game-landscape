// v44: the jetty and fishing, the boat, the laundry line, jumping fish, skating on frozen ponds, wishes, the shore rule
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) await run('water44-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    await hide();
    await g(() => { const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); G.sim(14); });
    console.log(nm, 'dig pond:', await g(() => window.__game.digTestPond()), JSON.stringify(await g(() => window.__game.pondSizes())));
    const shore = await g(() => window.__game.lowShoreNear(12, 13, 9));
    console.log(nm, 'low shore cells near the hall:', shore.length, JSON.stringify(shore.slice(0, 6)));
    const pick = (a, far) => a.find(p => !far || Math.max(Math.abs(p[0] - far[0]), Math.abs(p[1] - far[1])) >= 3);
    const jt = pick(shore), bt = pick(shore.filter(p => p !== jt), jt);
    const placed = await g(([jt, bt]) => { const G = window.__game; return { jetty: jt && G.putDecor(jt[0], jt[1], 'jetty') ? jt : null, boat: bt && G.putDecor(bt[0], bt[1], 'boat') ? bt : null,
      laundry: [[7, 16], [10, 15], [6, 16], [5, 15]].find(p => G.putDecor(p[0], p[1], 'laundry')) || null }; }, [jt, bt]);
    console.log(nm, 'placed:', JSON.stringify(placed));
    // residents rest: someone sits down on the jetty
    let wa = null; for (let q = 0; q < 8; q++) { await g(() => window.__game.sim(15)); wa = await g(() => window.__game.water); if (wa.fishers) break; }
    console.log(nm, 'summer water:', JSON.stringify(wa));
    await page.waitForTimeout(2500);
    const fi = await g(() => { const G = window.__game; for (let k = 0; k < 60; k++) { try { const s = G.folkStatus(k); if (s.includes('рыбачит')) return [k, s, G.folkXZ(k)]; } catch (e) { return null; } } return null; });
    console.log(nm, 'fisher:', JSON.stringify(fi));
    await g(() => { const G = window.__game; G.kidsPlay(); G.kidSim(10); G.kidsPlay(); G.kidSim(6); });
    console.log(nm, 'kids:', JSON.stringify((await g(() => window.__game.kids)).map(k => k[2] + '/' + k[3])), '| boat', (await g(() => window.__game.water)).kidsBoat);
    const look = (p, d, yaw) => g(([p, d, yaw]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; if (yaw !== undefined) G.cam.yaw = yaw; G.applyCam(); }, [p, d, yaw]);
    if (nm === 'l') {
      for (const k of ['jetty', 'boat', 'laundry']) { if (!placed[k]) continue; await look(placed[k], 9); await page.waitForTimeout(1600); await page.screenshot({ path: SP + 'w44-l-' + k + '.png', clip: { x: 297, y: 95, width: 250, height: 200 } }); }
      if (placed.jetty) { await look(placed.jetty, 9); let best = 0; for (let q = 0; q < 8; q++) { await page.waitForTimeout(700); const j = (await g(() => window.__game.water)).jumps; await page.screenshot({ path: SP + 'w44-l-fish' + q + '.png', clip: { x: 247, y: 70, width: 350, height: 250 } }); best = Math.max(best, j); } console.log(nm, 'jumps seen near the jetty:', best, 'caught', (await g(() => window.__game.water)).caught); }
      // the shore rule in the UI: the jetty can not go inland
      await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(200); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400);
      const okBtn = await g(() => { const b = [...document.querySelectorAll('#catList .item')].find(x => x.textContent.startsWith('Мостки')); if (b) { b.click(); return b.textContent; } return null; });
      console.log(nm, 'catalog item:', okBtn);
      const fin = await g(() => window.__game.freeInland(10, 14, 4)); await look(fin, 10); await page.waitForTimeout(800);
      const pp = await g(p => window.__game.project(p[0] + .5, p[1] + .5), fin); await page.mouse.click(pp[0], pp[1]); await page.waitForTimeout(400);
      console.log(nm, 'inland jetty:', await g(() => document.getElementById('toast').textContent));
      await page.click('[data-mode="cam"]', { force: true }).catch(() => {});
      for (const ty of ['jetty']) console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty));
    }
    // winter: skating on a pond dug for the test (the late save has only tiny ponds)
    await hide(); await g(() => window.__game.setSeason(3.5)); await page.waitForTimeout(5000);
    let wi = await g(() => window.__game.water); console.log(nm, 'winter ice:', JSON.stringify(wi));
    for (let q = 0; q < 8 && wi.skaters === 0; q++) { await g(() => window.__game.sim(12)); wi = await g(() => window.__game.water); }
    await g(() => { const G = window.__game; G.kidsPlay(); G.kidSim(8); G.kidsPlay(); G.kidSim(6); });
    wi = await g(() => window.__game.water); console.log(nm, 'winter water:', JSON.stringify(wi), 'skaters at', JSON.stringify(await g(() => window.__game.skaterXZ())));
    console.log(nm, 'winter kids:', JSON.stringify((await g(() => window.__game.kids)).map(k => k[2] + '/' + k[3])));
    const sk = (await g(() => window.__game.skaterXZ()))[0] || (await g(() => { const k = window.__game.kids.find(k => k[3] === 'ice'); return k ? [k[0], k[1]] : null; }));
    if (sk) { await look([sk[0] - .5, sk[1] - .5], nm === 'l' ? 9 : 11); await page.waitForTimeout(1500); await page.screenshot({ path: SP + 'w44-' + nm + '-skate.png' }); }
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-4)));
  });
};
