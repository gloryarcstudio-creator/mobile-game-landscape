// v359: an arctic skua robs a gull of its fish at the Bird Island
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life359', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    console.log('closed island', await g(() => window.__game.skuNow(true)) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); Object.assign(G.cam, { tx: 61.4, tz: 92, dist: 20, pitch: .55, yaw: 0 }); G.applyCam(); });
    await page.waitForTimeout(1500);
    const run1 = ok => g(ok => { const G = window.__game, WL = 0.93, out = { maxGap: 0, attach: 0, low: 0, catchD: 9, samples: 0 }; const r = G.skuNow(ok); if (r !== 1) return { r };
      let T0 = 0; while (G.sku359.st !== 'off' && out.samples < 200) { G.skuStep(.05); const o = G.sku359; if (o.st === 'off') break; out.samples++; if (!out.dropP && o.T >= 3.7 && o.fish) out.dropP = o.fish;
        if (o.T < 3.65) { out.maxGap = Math.max(out.maxGap, Math.hypot(o.gull[0] - o.skua[0], o.gull[1] - o.skua[1], o.gull[2] - o.skua[2])); if (o.fish && Math.hypot(o.fish[0] - o.gull[0], o.fish[2] - o.gull[2]) > .02) out.attach++; if (o.gull[1] < WL + .8 || o.skua[1] < WL + .8) out.low++; }
        if (o.T > 4.3 && o.T < 4.5 && o.fish) out.catchD = Math.min(out.catchD, Math.hypot(o.fish[0] - o.skua[0], o.fish[2] - o.skua[2])); out.last = o; }
      const o = G.sku359; out.caught = o.caught; out.dropWater = G.waterAtXZ(out.dropP[0], out.dropP[2]); out.missed = o.missed; out.splash = out.last && out.last.splash; out.chron = o.chron; return out; }, ok);
    const R1 = await run1(true); console.log('CATCH', JSON.stringify(R1));
    console.log('chase', R1.maxGap < 2.6 && R1.attach === 0 && R1.low === 0 ? 'OK' : 'FAIL');
    console.log('drop over the sea', R1.dropWater ? 'OK' : 'FAIL');
    console.log('caught', R1.caught === 1 && R1.catchD < .1 && R1.chron ? 'OK' : 'FAIL');
    const R2 = await run1(false); console.log('MISS', JSON.stringify({ missed: R2.missed, splash: R2.splash, caught: R2.caught }));
    console.log('missed', R2.missed === 1 && R2.splash ? 'OK' : 'FAIL');
    // natural scenes while the view stays at the island
    const N = await g(() => { const G = window.__game, n0 = G.sku359.n; for (let q = 0; q < 2400; q++) G.skuStep(.05); return G.sku359.n - n0; }); console.log('natural', N >= 1 ? 'OK' : 'FAIL', N);
    await g(() => { const G = window.__game; while (G.sku359.st !== 'off') G.skuStep(1); });
    // close-ups: the chase, the dropped fish, the skua with the fish
    for (const [name, T] of [['chase', 2.6], ['drop', 3.95], ['catch', 4.7]]) {
      const o = await g(T => { const G = window.__game; G.skuHold(); let k = 0; while (G.sku359.st !== 'off' && k++ < 50) G.skuStep(1); G.skuNow(true); G.skuHold(T); G.skuStep(T + 1); return G.sku359; }, T);
      const mx = (o.gull[0] + o.skua[0]) / 2, my = (o.gull[1] + o.skua[1]) / 2, mz = (o.gull[2] + o.skua[2]) / 2;
      await aim(name === 'chase' ? mx : o.skua[0], name === 'chase' ? my : o.skua[1], name === 'chase' ? mz : o.skua[2], name === 'chase' ? 12 : 9, .5, Math.atan2(61.4 - o.skua[0], 92 - o.skua[2]));
      await page.waitForTimeout(1500); await hideUI(); const q = await g(() => window.__game.sku359); console.log('shot', name, JSON.stringify({ T: q.T, scr: q.scr, fish: !!q.fish, birds: q.birds }));
      await page.screenshot({ path: SP + 'life359-' + name + '.png' });
    }
    await g(() => window.__game.skuHold());
    console.log('help count', await g(() => document.body.innerHTML.includes('405 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
