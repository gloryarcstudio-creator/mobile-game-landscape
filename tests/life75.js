// v75: the bee swarm. A hive next to a tree, late spring: the swarm rises, flies to the tree, hangs, a resident catches it in a box;
// a second swarm flies away; no swarm in autumn. DPR=2 gives close-ups (out, fly, hang, catch).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life75-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = () => g(() => JSON.stringify(window.__game.swarm75));
      const shot = n => page.screenshot({ path: SP + 'v75-' + nm + '-' + n + '.png' });
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.7); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(1200);
      const sp = await g(() => window.__game.rojSpot(13, 12)); const put = await g(([i, j]) => window.__game.putDecor(i, j, 'beehive'), sp);
      console.log(nm, 'hive at', sp, put, 'swarm', await S());
      console.log(nm, 'start', await g(() => window.__game.swarmNow()), await S());
      const R = JSON.parse(await S()); const P = R.P;
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); document.getElementById('hint').hidden = true; }, [x, z, d, yaw, pitch]);
      const look = (d, yaw, pitch) => lookAt((sp[0] + .5 + P[0]) / 2, (sp[1] + .5 + P[2]) / 2, d, yaw, pitch), lookT = (d, yaw, pitch) => { const k = (P[1] - 1.2) / Math.tan(pitch); return lookAt(P[0] - k * Math.sin(yaw), P[2] - k * Math.cos(yaw), d, yaw, pitch); }; // the line of sight passes through the cluster
      await look(10, .5, .5); await g(() => window.__game.rojSim(2.5)); await page.waitForTimeout(900); console.log(nm, 'out', await S()); await shot('out');
      await g(() => window.__game.rojSim(6.5)); await page.waitForTimeout(900); console.log(nm, 'fly', await S()); await shot('fly');
      await g(() => window.__game.rojSim(7)); await lookT(13, P[3] + .5, .5); await page.waitForTimeout(900); console.log(nm, 'hang', await S()); await shot('hang');
      let st = ''; for (let k = 0; k < 40; k++) { await g(() => window.__game.rojSim(1)); st = await S(); if (/"st":"catch"/.test(st)) break; }
      console.log(nm, 'keeper', st);
      await g(() => window.__game.rojSim(1.5)); await lookT(13, P[3] + .5, .5); await page.waitForTimeout(900); await shot('catch');
      await g(() => window.__game.rojSim(4)); console.log(nm, 'after catch', await S(), 'chron', await g(() => (window.__game.chron || []).toString().match(/рой[^,]*/g)));
      await g(() => window.__game.rojSim(4)); await page.waitForTimeout(700); console.log(nm, 'carry', await S()); await shot('carry');
      // a second swarm flies away
      await g(() => window.__game.swarmNow()); await g(() => window.__game.rojSim(14)); await g(() => window.__game.swarmAway()); await g(() => window.__game.rojSim(3)); await page.waitForTimeout(700); console.log(nm, 'away', await S()); await shot('away');
      await g(() => window.__game.rojSim(6)); console.log(nm, 'after away', await S());
      // autumn: no swarm starts by itself
      await g(() => { window.__game.setSeason(2.5); }); await page.waitForTimeout(1200); console.log(nm, 'autumn', await S());
    }); await pg.close(); }
};
