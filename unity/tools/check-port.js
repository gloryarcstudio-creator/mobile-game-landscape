// Re-checks the C# ground port without Unity: the same steps as LandShape.SampleY, line for line,
// run on world.json against the prototype's reference heights. Usage: node unity/tools/check-port.js [world.json]
const path = require('path');
const fs = require('fs');
const file = process.argv[2] || path.join(__dirname, '..', 'TerraMir', 'Assets', 'TerraMir', 'Tests', 'Editor', 'Resources', 'TerraMir', 'world.json');
const d = JSON.parse(fs.readFileSync(file, 'utf8'));
const STEP = 0.6, WATER = 0.93, DEEP_Y = -2.4, W = d.w, H = d.h;
const clamp = (v, a, b) => v < a ? a : (v > b ? b : v), lerp = (a, b, t) => a + (b - a) * t;
const sstep = (a, b, x) => { const t = clamp((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t); };
const curY = Float32Array.from(d.heights, h => h * STEP), rock = d.rock;
const terrace = (p, s) => lerp(p, .39 * sstep(.135, .315, p) + .61 * sstep(.605, .79, p), s);
const shore = y => y >= WATER ? y : WATER - (WATER - y) * (.88 + .56 * (WATER - y) / (WATER - DEEP_Y));
function bed(x, z) {
  const i = Math.floor(x), j = Math.floor(z), fx = x - i, fz = z - j;
  const x0 = clamp(i - 1, 0, W - 1), x1 = clamp(i, 0, W - 1), x2 = clamp(i + 1, 0, W - 1);
  const l = .5 * (1 - fx) * (1 - fx), r = .5 * fx * fx, m = 1 - l - r, t = .5 * (1 - fz) * (1 - fz), b = .5 * fz * fz;
  const row = k => { const c = clamp(k, 0, H - 1) * W; return l * curY[c + x0] + m * curY[c + x1] + r * curY[c + x2]; };
  return t * row(j - 1) + (1 - t - b) * row(j) + b * row(j + 1);
}
function sampleY(x, z) {
  const u = x - .5, v = z - .5, iu = Math.floor(u), jv = Math.floor(v), tx = u - iu, tz = v - jv;
  const i0 = clamp(iu, 0, W - 1), j0 = clamp(jv, 0, H - 1), i1 = clamp(iu + 1, 0, W - 1), j1 = clamp(jv + 1, 0, H - 1);
  const a = curY[j0 * W + i0], b = curY[j0 * W + i1], c = curY[j1 * W + i0], e = curY[j1 * W + i1];
  const rk = lerp(lerp(rock[j0 * W + i0], rock[j0 * W + i1], tx), lerp(rock[j1 * W + i0], rock[j1 * W + i1], tx), tz);
  const exposed = rk > .01 ? rk * (.060 + .043 * Math.sin(x * 2.43 + z * .72) + .028 * Math.cos(z * 2.14 - x * .79)) : 0;
  const raw = lerp(lerp(a, b, tx), lerp(c, e, tx), tz);
  if (a === b && a === c && a === e && (raw >= WATER + .12 || raw <= DEEP_Y + .005)) return shore(raw) + exposed;
  const marine = 1 - sstep(WATER - .18, WATER + .12, raw);
  const q = (raw + (marine !== 0 ? clamp(bed(x, z) - raw, -.18, .18) * marine * .75 : 0)) / STEP;
  const whole = Math.floor(q), f = q - whole, variation = .045 * Math.sin(x * .48 + z * .27) + .024 * Math.sin(z * .76 - x * .22);
  const phase = f + 4 * f * (1 - f) * variation, grade = Math.max(a, b, c, e) - Math.min(a, b, c, e);
  return shore((whole + terrace(phase, .97 - .13 * sstep(1.2, 2.85, grade) - .47 * marine)) * STEP) + exposed;
}
let bad = 0, worst = 0;
for (let k = 0; k + 2 < d.golden.length; k += 3) { const e = Math.abs(sampleY(d.golden[k], d.golden[k + 1]) - d.golden[k + 2]); worst = Math.max(worst, e); if (e > 1e-5) bad++; }
console.log('points', d.golden.length / 3, 'differ', bad, 'worst', worst);
process.exit(bad ? 1 : 0);
