// Step U780: what stands before the workshops and the museum: the weaver's two vats become baskets of yarn, their three hanging boards cloths in the wind, the board in their loom a cloth half woven;
// the smith's two boxes on the block an anvil with a horn and a hammer; the two lumps on the museum's pedestals an old jar and a cluster of crystals. Core/Fittings calls these for its parts.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Wares
    {
        static double[] C(params double[] c) => c;
        static readonly double[] WICKER = { .52, .31, .12 }, IRON = { .16, .18, .20 }, CLAY = { .56, .20, .08 }, SOOT = { .07, .035, .025 }, WOOD = { .30, .16, .07 };

        // a stack of rectangles (height, half its width, half its depth), each side lit flat
        static void Loft(Sculpt m, double x, double z, double[] c, params double[] at)
        {
            int n = at.Length / 3; for (int side = 0; side < 4; side++) for (int u = 0; u + 1 < n; u++)
            {
                int i = side < 2 ? -1 : 1, a = m.Count; bool along = (side & 1) == 0; double Near(int k) => along ? at[k * 3 + 2] : at[k * 3 + 1]; double rise = at[u * 3 + 3] - at[u * 3], out_ = Near(u + 1) - Near(u); if (Math.Abs(rise) < 1e-9 && Math.Abs(out_) < 1e-9) continue; var g = along ? C(0, -out_, i * rise) : C(i * rise, -out_, 0);
                foreach (int k in new[] { u, u + 1 }) foreach (int e in new[] { -1, 1 }) m.Corner(along ? C(x + e * at[k * 3 + 1], at[k * 3], z + i * at[k * 3 + 2]) : C(x + i * at[k * 3 + 1], at[k * 3], z + e * at[k * 3 + 2]), g, c, .92 + .16 * k / n); m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2);
            }
            int o = m.Count, t = n * 3 - 3; foreach (int ex in new[] { -1, 1 }) foreach (int ez in new[] { -1, 1 }) m.Corner(C(x + ex * at[t + 1], at[t], z + ez * at[t + 2]), C(0, 1, 0), c, 1.15); m.Face(o, o + 1, o + 2); m.Face(o + 1, o + 3, o + 2);
        }

        internal static void Yarn(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), z = q.Mid(2), y = q.Lo[1], r = q.Half(0), h = q.Half(1) * 1.5; const int S = 16, R = 4; int from = m.Count;
            // the wicker: every strand passes before one rod and behind the next
            for (int u = 0; u <= R; u++) for (int k = 0; k < S; k++) { double w = 2 * Math.PI * k / S, over = ((u + k) & 1) == 0 ? 1 : -1, far = r * (.84 + .16 * u / R) + over * r * .035; m.Corner(C(x + Math.Cos(w) * far, y + h * u / R, z + Math.Sin(w) * far), C(Math.Cos(w), .15 * over, Math.Sin(w)), WICKER, over > 0 ? 1.18 : .62); } for (int u = 0; u < R; u++) for (int k = 0; k < S; k++) { int a = from + u * S + k, b = from + u * S + (k + 1) % S; m.Face(a, b, a + S); m.Face(b, b + S, a + S); }
            var rim = new double[11][]; var thick = new double[11]; for (int k = 0; k < 11; k++) { double w = 2 * Math.PI * k / 10; rim[k] = C(x + Math.Cos(w) * r, y + h, z + Math.Sin(w) * r); thick[k] = r * .09; } m.Stick(rim, thick, WICKER, t => 1.05 + .25 * Math.Sin(t * 150), 4); Ornaments.Disc(m, C(x, y + h * .78, z), r * .94, C(.16, .08, .03), null, 14);
            // the balls: one in the colour the page has here, others beside it
            double[] own = C(q.Col[0], q.Col[1], q.Col[2]); double[][] tone = { own, C(.72, .14, .10), C(.90, .82, .66), C(.12, .30, .58) }; double b0 = r * .47; var places = new[] { C(-.40, .0, -.26), C(.42, .02, -.20), C(.02, .0, .46), C(.02, .52, .0) }; for (int k = 0; k < 4; k++) Ball(m, C(x + places[k][0] * r, y + h * .98 + places[k][1] * r, z + places[k][2] * r), b0 * (k == 3 ? .92 : 1), tone[k == 3 ? 0 : k == 0 ? 2 : k == 1 ? (x < -.7 ? 0 : 1) : x < -.7 ? 1 : 3], k + x);
        }
        // a ball of yarn: threads wound round it in three ways
        static void Ball(Sculpt m, double[] o, double r, double[] c, double seed)
        {
            Fittings.Ball(m, o, r, c, 8, 5); for (int k = 0; k < 2; k++)
            {
                double a = Sculpt.Dice(k, seed) * 6.28, b = .4 + .7 * Sculpt.Dice(k, seed + 2); var u = C(Math.Cos(a), 0, Math.Sin(a)); var v = Sculpt.Unit(C(-Math.Sin(a) * Math.Cos(b), Math.Sin(b), Math.Cos(a) * Math.Cos(b))); var g = Rounding.Cross(u, v); double off = (k % 3 - 1) * .24; var way = new double[7][]; var thin = new double[7];
                for (int j = 0; j < 7; j++) { double w = 2 * Math.PI * j / 6, q = r * Math.Sqrt(1 - off * off) * 1.02; way[j] = C(o[0] + (u[0] * Math.Cos(w) + v[0] * Math.Sin(w)) * q + g[0] * off * r, o[1] + (u[1] * Math.Cos(w) + v[1] * Math.Sin(w)) * q + g[1] * off * r, o[2] + (u[2] * Math.Cos(w) + v[2] * Math.Sin(w)) * q + g[2] * off * r); thin[j] = r * .08; } m.Stick(way, thin, c, t => k % 2 == 0 ? 1.3 : .72, 3);
            }
        }

        // a length of cloth over the bar: bands at its lower end, folds that grow downward
        public const double BAR = .615, LINE = .6; // the bar's upper side and how far in front it is
        internal static void Cloth(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), w = q.Half(0) * 1.02, low = q.Lo[1]; double[] c = C(q.Col[0], q.Col[1], q.Col[2]); bool pale = c[0] > .8 && c[2] > .5; if (!pale) c = c[0] > c[2] ? C(.86, .30, .16) : C(.03, .36, .38); double[] band = pale ? C(.90, .55, .10) : C(.90, .82, .64);      // step U1040: coral, cream and teal; red, white and blue looked like a flag
            Trinkets.Sheet(m, 7, 6, (u, v) => { double t = u * u * .4 + u * .6; return C(x + (v * 2 - 1) * w * (1 - .05 * t), BAR + (low - BAR) * u, LINE + (u < .08 ? .012 : .028) + (.004 + .020 * t) * Math.Sin(v * 12 + x * 9) + .012 * t); }, (u, v) => u > .80 && u < .92 ? band : c, .74);
            Trinkets.Sheet(m, 2, 3, (u, v) => C(x + (v * 2 - 1) * w, BAR - .10 * u + (u < .1 ? .002 : 0), LINE - (u < .1 ? 0 : .026) - .004 * Math.Sin(v * 9)), (u, v) => c, .74);
            for (int k = 0; k < 6; k++) { double v = (k + .5) / 6, f = x + (v * 2 - 1) * w * .95, z = LINE + .040 + .024 * Math.Sin(v * 12 + x * 9); m.Stick(new[] { C(f, low + .004, z), C(f + .002, low - .024, z + .003) }, new[] { .0045, .002 }, band, t => .95, 3); }
        }

        // the loom's cloth: finished below, bare threads above, the shuttle still in them
        internal static void Loom(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), z = q.Mid(2), w = q.Half(0), lo = q.Lo[1], hi = q.Hi[1] + .03, done = lo + (hi - lo) * .62; double[] lilac = C(q.Col[0], q.Col[1], q.Col[2]), violet = C(.34, .20, .58), cream = C(.92, .86, .72);
            Trinkets.Sheet(m, 14, 15, (u, v) => C(x - (v * 2 - 1) * w, lo + (done - lo) * u, z + .004 * Math.Sin((1 - v) * 9 + u * 3)), (u, v) => { double r = Math.Round(u * 14), k = Math.Abs(Math.Round(v * 15) % 5 - 2.5) + Math.Abs(r - 7); return r == 2 || r == 12 ? violet : k < 1.4 ? cream : k < 3 ? C(.88, .36, .20) : r < 1 || r > 13 ? cream : lilac; }, 1, 1); Trinkets.Sheet(m, 1, 4, (u, v) => C(x + (v * 2 - 1) * w, lo + (done - lo) * u, z - .003 + .004 * Math.Sin(v * 9 + u * 3)), (u, v) => lilac, .7);
            for (int k = 0; k < 9; k++) { double f = x + (k / 8.0 * 2 - 1) * w * .96; m.Stick(new[] { C(f, done - .004, z), C(f, hi, z) }, new[] { .0028, .0028 }, cream, t => 1, 3); } Ornaments.Bar(m, C(x - w * 1.12, lo, z), C(x + w * 1.12, lo, z), .016, WOOD, 7); m.Stick(new[] { C(x - .06, done + .012, z + .014), C(x, done + .012, z + .020), C(x + .06, done + .012, z + .014) }, new[] { .002, .012, .002 }, C(.66, .42, .18), t => 1.1, 6);
        }

        // a loaf: brown on top, floury below, with three cuts across it
        internal static void Loaf(Sculpt m, Sculpt.Part q)
        {
            const int A = 14, U = 7; double x = q.Mid(0), z = q.Mid(2), y = q.Lo[1] - .002, a = q.Half(0) * 1.10, b = q.Half(2) * 1.0, h = q.Half(1) * 2.05, turn = x * 9; double[] crust = { .60, .27, .055 }, flour = { .88, .66, .36 }; int from = m.Count, first = m.Tri.Count;
            for (int u = 0; u <= U; u++) for (int k = 0; k < A; k++)
            {
                double t = u / (double)U, w = 2 * Math.PI * k / A, r = u == 0 ? .86 : Math.Pow(Math.Max(0, 1 - Math.Pow(t, 2.6)), .5), px = Math.Cos(w) * r * a, pz = Math.Sin(w) * r * b; double cut = 0; for (int s = -1; s <= 1; s++) cut = Math.Max(cut, Math.Max(0, 1 - Math.Abs(px - s * a * .42 + pz * .35) / (a * .13))); if (t < .55) cut = 0;
                var c = new double[3]; double pale = Math.Min(1, cut * .95 + Math.Max(0, .28 - t) * 1.5); for (int i = 0; i < 3; i++) c[i] = crust[i] + (flour[i] - crust[i]) * pale; m.Corner(C(x + px * Math.Cos(turn) - pz * Math.Sin(turn), y + h * t * (1 - .10 * cut), z + px * Math.Sin(turn) + pz * Math.Cos(turn)), C(px, .1, pz), c, .90 + .22 * t);
            }
            for (int u = 0; u < U; u++) for (int k = 0; k < A; k++) { int i = from + u * A + k, j = from + u * A + (k + 1) % A; m.Lay(i, j, i + A); m.Lay(j, j + A, i + A); } m.Settle(first); m.Light(from, first); m.Own(first);
        }

        // a joiner's plane with its iron and its horn, on the board it has just shaved, and two curls beside it
        internal static void Plane(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), z = q.Mid(2), y = q.Lo[1]; double[] beech = { .62, .38, .16 }; Loft(m, x, z, beech, y, .070, .024, y + .034, .070, .024, y + .040, .066, .020); m.Stick(new[] { C(x + .012, y + .030, z), C(x - .014, y + .088, z) }, new[] { .010, .010 }, C(.55, .58, .60), t => 1.1, 4); m.Stick(new[] { C(x + .020, y + .036, z), C(x + .002, y + .074, z) }, new[] { .012, .008 }, C(.34, .18, .07), t => 1, 5);
            m.Stick(new[] { C(x - .046, y + .036, z), C(x - .050, y + .062, z), C(x - .040, y + .084, z) }, new[] { .013, .011, .006 }, beech, t => 1.1, 7); foreach (var (ox, oz, s) in new[] { (.10, .045, 1.0), (-.10, -.06, .8), (-.02, .085, .7) }) { double cx = x + ox, cz = z + oz; Trinkets.Sheet(m, 12, 1, (u, v) => { double w = u * 9, r = (.010 + .010 * u) * s; return C(cx + Math.Cos(w) * r, q.Lo[1] + .021 * s + Math.Sin(w) * r, cz + (v - .5) * .034 + u * .010); }, (u, v) => C(.90, .70, .42), .82); }
        }

        internal static void Anvil(Sculpt m, double x, double y, double z)
        {
            Loft(m, x, z, IRON, y, .082, .062, y + .020, .080, .060, y + .034, .046, .040, y + .062, .036, .032, y + .086, .058, .040, y + .094, .098, .046, y + .144, .098, .046); Loft(m, x - .118, z, IRON, y + .112, .008, .030, y + .120, .034, .036, y + .144, .034, .036);
            m.Stick(new[] { C(x + .090, y + .118, z), C(x + .130, y + .122, z), C(x + .168, y + .131, z), C(x + .198, y + .140, z) }, new[] { .030, .024, .014, .003 }, IRON, t => 1.05 + .15 * t, 9);
            // the bright worn face, and the hammer left on it
            { int a = m.Count; foreach (int ex in new[] { -1, 1 }) foreach (int ez in new[] { -1, 1 }) m.Corner(C(x + ex * .090, y + .1448, z + ez * .038), C(0, 1, 0), C(.46, .49, .51)); m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); }
            var foot = C(x - .13, y + .162, z + .055); var head = C(x + .02, y + .166, z - .006); m.Stick(new[] { foot, C(x - .05, y + .160, z + .022), head }, new[] { .010, .008, .009 }, C(.56, .34, .14), t => 1, 6); Fittings.Drum(m, C(x - .002, y + .166, z - .050), C(.35, 0, 1), .090, .018, .018, IRON, 8, C(.50, .53, .55));
        }

        internal static void Jar(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), z = q.Mid(2), y = .38; double[] Up(params double[] rim) { for (int k = 1; k < rim.Length; k += 2) rim[k] += y; return rim; }
            Ornaments.Lathe(m, x, z, Up(.036, 0, .038, .008, .022, .018, .026, .030, .062, .072, .088, .118), CLAY, 16, .12); Ornaments.Lathe(m, x, z, Up(.088, .118, .092, .134, .088, .150), SOOT, 16, .12); Ornaments.Lathe(m, x, z, Up(.088, .150, .066, .174, .032, .188, .028, .210), CLAY, 16, .12); Ornaments.Lathe(m, x, z, Up(.028, .210, .044, .222, .046, .230, .036, .230, .022, .214), SOOT, 16, .10);
            for (int k = 0; k < 10; k++) { double w = 2 * Math.PI * k / 10, w1 = w + .30; int a = m.Count; foreach (var (t, h) in new[] { (w, .074), (w1, .074), ((w + w1) / 2, .112) }) { double r = h < .1 ? .066 : .0868; m.Corner(C(x + Math.Cos(t) * r, y + h, z + Math.Sin(t) * r), C(Math.Cos(t), .1, Math.Sin(t)), SOOT); } m.Face(a, a + 1, a + 2); }
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(x + s * .030, y + .206, z), C(x + s * .062, y + .212, z), C(x + s * .086, y + .186, z), C(x + s * .078, y + .160, z) }, new[] { .007, .008, .008, .007 }, SOOT, t => 1.2, 6);
        }

        internal static void Crystals(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), z = q.Mid(2), y = .378; double[] c = C(q.Col[0] * 1.25, q.Col[1] * 1.1, Math.Min(1, q.Col[2] * 1.25)); Fittings.Pebble(m, C(x, y + .012, z), .062, C(.30, .27, .30), 5.3);
            void Shard(double lean, double way, double r, double size)
            {
                var d = Sculpt.Unit(C(Math.Sin(lean) * Math.Cos(way), Math.Cos(lean), Math.Sin(lean) * Math.Sin(way))); var s = Sculpt.Unit(Rounding.Cross(d, C(Math.Sin(way), .01, -Math.Cos(way)))); var u = Rounding.Cross(s, d); double[] On(double w, double q0, double h) => C(x + .5 * lean * .05 * Math.Cos(way) + d[0] * h + (s[0] * Math.Cos(w) + u[0] * Math.Sin(w)) * q0, y + d[1] * h + (s[1] * Math.Cos(w) + u[1] * Math.Sin(w)) * q0, z + .5 * lean * .05 * Math.Sin(way) + d[2] * h + (s[2] * Math.Cos(w) + u[2] * Math.Sin(w)) * q0);
                for (int k = 0; k < 6; k++) { double w0 = Math.PI / 3 * k, w1 = w0 + Math.PI / 3, mid = (w0 + w1) / 2, light = .72 + .5 * Sculpt.Dice(k, way * 3 + r); var g = C(s[0] * Math.Cos(mid) + u[0] * Math.Sin(mid), s[1] * Math.Cos(mid) + u[1] * Math.Sin(mid), s[2] * Math.Cos(mid) + u[2] * Math.Sin(mid)); int a = m.Corner(On(w0, r * .9, 0), g, c, light * .7); m.Corner(On(w1, r * .9, 0), g, c, light * .7); m.Corner(On(w0, r, size * .78), g, c, light); m.Corner(On(w1, r, size * .78), g, c, light); m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); var g2 = C(g[0] + d[0] * .8, g[1] + d[1] * .8, g[2] + d[2] * .8); int b = m.Corner(On(w0, r, size * .78), g2, c, light * 1.25); m.Corner(On(w1, r, size * .78), g2, c, light * 1.25); m.Corner(On(0, 0, size), g2, c, light * 1.5); m.Face(b, b + 1, b + 2); }
            }
            Shard(.06, 1, .030, .200); Shard(.42, .4, .022, .150); Shard(.50, 2.6, .024, .135); Shard(.55, 4.4, .020, .130); Shard(.75, 5.6, .016, .100); Shard(.72, 1.6, .016, .105);
        }
    }
}
