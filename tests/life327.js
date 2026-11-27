// v327: «Базарный день». Three stalls open round the market; residents come to buy; a tap on a stall names it; the stalls close.
// Forced with bzrNow(); bzrPull(n) sends n free residents to the stalls; bzrSkip(sec) jumps the day's clock.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life327-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '327'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.bzr327)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v327-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v327-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.3); G.weather('clear', 999); });
      await page.waitForTimeout(1500); await g(() => window.__game.bearLeave()); console.log(nm, 'before', JSON.stringify(await S()));
      const mk = await g(() => { const b = window.__game.buildings.find(b => b.t === 'market'); return b ? [b.i, b.j] : null; }); console.log(nm, 'market', mk); if (!mk) return;
      await lookAt(mk[0] + 1, mk[1] + 1, 12, .6, .8); await page.waitForTimeout(800);
      const ok = await g(() => window.__game.bzrNow()); console.log(nm, 'now', ok); if (ok !== 1) return;
      const my = (await S()).b[3]; const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      await lookY(mk[0] + 1, my, mk[1] + 1, 12, .6, .8); await page.waitForTimeout(800);
      await g(() => window.__game.bzrStep(.35)); await page.waitForTimeout(2000); await shot('pop');
      await g(() => window.__game.bzrStep(2.5)); await page.waitForTimeout(2000); await shot('open');
      console.log(nm, 'pull', await g(() => window.__game.bzrPull(5)));
      for (let q = 0; q < 6; q++) { await g(() => window.__game.bzrStep(5)); await page.waitForTimeout(300); }
      await page.waitForTimeout(2000); await shot('buyers');
      await lookY(mk[0] + 1, my, mk[1] + 1, 18, 2.4, .9); await page.waitForTimeout(2500); await shot('wide');
      await lookY(mk[0] + 1, my, mk[1] + 1, 12, .6, .8); await page.waitForTimeout(1500);
      const R1 = await S(); let k = -1; R1.sc.forEach((p, q) => { if (p && (k < 0 || p[1] > R1.sc[k][1])) k = q; });
      if (k >= 0) { await page.mouse.click(R1.sc[k][0], R1.sc[k][1]); await page.waitForTimeout(900); console.log(nm, 'tap', k, R1.sc[k], await g(() => { const e = document.getElementById('toast'); return e ? e.textContent : null; })); await shot('tap'); }
      await g(() => window.__game.bzrSkip(100)); await g(() => window.__game.bzrStep(.3)); await page.waitForTimeout(1500); await shot('closing');
      await g(() => window.__game.bzrStep(1)); await page.waitForTimeout(500); console.log(nm, 'end', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*базарн[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('bzr327')));
    }); await pg.close(); }
};
