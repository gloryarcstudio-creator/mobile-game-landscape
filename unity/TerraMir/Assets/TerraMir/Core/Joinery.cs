// Step U775: doors and windows of the page's plain buildings (bakery, workshops, mills, lighthouse, school …). There a door is one brown slab on the wall and a window one blue one, which close to the
// island's own houses looks unfinished. Here every such slab is found by its look (thin, upright, on a wall; dark for a door, blue for a window) and gets joinery over it: a door its planks, battens,
// frame and knob, a window its frame, bars and sill, and where the wall leaves room a box of flowers. A house with a door and no window at all gets windows where its walls are free. Nothing of the old
// model is taken away. In the model's own space (y up).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Joinery
    {
        // a slab on a wall: its thin axis (0 or 2), which way along it is out of doors, how light its wall is
        public sealed class Slab { public Sculpt.Part Of; public bool Door, New, Pale; public int Thin; public double Out, Wall; public Sculpt.Part On; }
        static double[] C(params double[] c) => c;
        static readonly double[] WOOD = { .34, .17, .07 }, CREAM = { .80, .70, .52 }, BRASS = { .86, .55, .14 }, TROUGH = { .42, .20, .085 }, LEAF = { .10, .34, .05 }, GLASS = { .27, .53, .63 }, DEEP = { .045, .135, .255 };
        static readonly double[][] PETALS = { new[] { .94, .34, .24 }, new[] { .98, .62, .10 }, new[] { .93, .32, .58 }, new[] { .96, .92, .84 } };

        static readonly string[] HUTS = { "bld_sawmill", "bld_sawmill2", "bld_tools" };      // houses that have not even a door (step U776)
        // step U998: windows whose only dress is a bar down their middle got no frame and stayed dark: the inn's (its ground floor is one part with the porch before it) and the stable's; and the lodge's, whose wall is a pile of logs
        const string INN = "bld_inn", STABLE = "bld_stable", LOGS = "lodge"; const string PALE = "bld_school", TALL = "manor";      // step U991: its panes have the colour of its walls, only two boards and a bar showed that there were windows; step U992: the manor's are twice as high as wide

        // type: the mesh's name without its «Site»
        public static List<Slab> Find(IReadOnlyList<float> p, IReadOnlyList<float> c, string type = null)
        {
            var parts = Sculpt.Split(p, c); var r = new List<Slab>(); bool glass = false, pale = type == PALE; double proud = pale ? .004 : type == INN ? .006 : type == STABLE ? .012 : .002, least = type == INN ? .45 : .55; bool logs = type == LOGS;
            foreach (var q in parts)
            {
                if (q.Faces != 12) continue; int a = q.Half(0) < q.Half(2) ? 0 : 2, b = 2 - a; double thin = q.Half(a) * 2, w = q.Half(b) * 2, h = q.Half(1) * 2, most = Math.Max(q.Col[0], Math.Max(q.Col[1], q.Col[2]));
                bool door = thin <= .075 && w >= .15 && w <= .42 && h >= .33 && h <= .62 && h > 1.2 * w && q.Lo[1] < .2 && most < .2 && !(q.Col[2] > 1.2 * q.Col[0] && q.Col[2] > q.Col[1]);
                bool window = !door && thin <= .06 && w >= .11 && w <= .4 && h >= .13 && h <= .42 && h < (type == TALL ? 2.3 : 1.7) * w && h > .6 * w && q.Col[2] > 1.7 * q.Col[0] && q.Col[2] > 1.05 * q.Col[1] && q.Col[1] > 1.5 * q.Col[0];
                if (!door && !window) continue; glass |= window;
                // its wall: the largest part behind it
                Sculpt.Part wall = null; double size = 0; foreach (var o in parts) { if (o == q || o.Half(a) < (logs ? .06 : .1) || o.Lo[b] > q.Lo[b] + .01 || o.Hi[b] < q.Hi[b] - .01 || o.Hi[1] < q.Mid(1) + (logs ? 0 : .2 * h) || o.Lo[1] > q.Mid(1) - (logs ? 0 : .2 * h)) continue; double off = Math.Abs(q.Mid(a) - o.Mid(a)); if (off < least * o.Half(a) || off > o.Half(a) + .06) continue; double v = o.Half(0) * o.Half(1) * o.Half(2); if (v > size) { size = v; wall = o; } }
                if (wall == null) continue; double to = Math.Sign(q.Mid(a) - wall.Mid(a)), front = to > 0 ? q.Hi[a] : q.Lo[a];
                // one that has something on it already is left as it is
                bool dressed = false; foreach (var o in parts) if (o != q && o != wall && o.Half(a) < .06 && (to > 0 ? o.Hi[a] - front : front - o.Lo[a]) > proud && (to > 0 ? o.Lo[a] - front : front - o.Hi[a]) < .02 && Math.Abs(o.Mid(b) - q.Mid(b)) < .3 * w && Math.Abs(o.Mid(1) - q.Mid(1)) < .3 * h) dressed = true; if (dressed) continue;
                r.Add(new Slab { Of = q, Door = door, Thin = a, Out = to, On = wall, Wall = pale ? 0 : (wall.Col[0] + wall.Col[1] + wall.Col[2]) / 3, Pale = pale && window });
            }
            if (type != null && Array.IndexOf(HUTS, type) >= 0 && r.Count == 0)
            {
                Sculpt.Part hut = null; foreach (var o in parts) if (o.Faces == 12 && o.Lo[1] < .05 && o.Half(1) >= .28 && (hut == null || o.Half(0) * o.Half(2) > hut.Half(0) * hut.Half(2))) hut = o; if (hut == null) return r;
                // a door in the right side wall, windows where there is room
                var d = new Sculpt.Part { }; double face = hut.Hi[0], mid = hut.Mid(2); d.Lo[0] = face - .03; d.Hi[0] = face + .025; d.Lo[1] = .03; d.Hi[1] = .43; d.Lo[2] = mid - .11; d.Hi[2] = mid + .11; d.Col[0] = .15; d.Col[1] = .07; d.Col[2] = .03;
                r.Add(new Slab { Of = d, Door = true, New = true, Thin = 0, Out = 1, On = hut, Wall = (hut.Col[0] + hut.Col[1] + hut.Col[2]) / 3 }); Lit(parts, r, true); return r;
            }
            if (!glass) Lit(parts, r); return r;
        }

        // the windows of a house that has none: beside its door, and in the middle of its side walls
        static void Lit(List<Sculpt.Part> parts, List<Slab> r, bool front = false)
        {
            if (r.Count != 1 || !r[0].Door || r[0].On.Faces != 12) return; var d = r[0]; var wall = d.On; double high = .2, wide = .2, y = d.Of.Hi[1] - high / 2; int a = d.Thin, b = 2 - a;
            void Try(int thin, double way, double u, double w)
            {
                int along = 2 - thin; double face = way > 0 ? wall.Hi[thin] : wall.Lo[thin], air = .05; if (u - w / 2 - air < wall.Lo[along] || u + w / 2 + air > wall.Hi[along] || y + high / 2 + .03 > wall.Hi[1]) return; var s = new Sculpt.Part(); s.Lo[along] = u - w / 2; s.Hi[along] = u + w / 2; s.Lo[1] = y - high / 2; s.Hi[1] = y + high / 2; s.Lo[thin] = face - .02; s.Hi[thin] = face + .02;
                foreach (var o in parts) if (o != wall && o.Hi[along] > s.Lo[along] - air && o.Lo[along] < s.Hi[along] + air && o.Hi[1] > s.Lo[1] - .09 && o.Lo[1] < s.Hi[1] + .03 && o.Hi[thin] > face + (way > 0 ? .004 : -.13) && o.Lo[thin] < face + (way > 0 ? .13 : -.004)) return;
                r.Add(new Slab { Of = s, New = true, Thin = thin, Out = way, On = wall, Wall = d.Wall });
            }
            if (front) { foreach (double u in new[] { .55, -.55, .25, -.25, 0 }) { int had = r.Count; Try(2, 1, wall.Mid(0) + u * wall.Half(0), wide + .04); if (r.Count > had) break; } Try(0, -1, wall.Mid(2), wide + .04); return; }
            double left = d.Of.Lo[b] - wall.Lo[b], right = wall.Hi[b] - d.Of.Hi[b]; if (left > .3) Try(a, d.Out, wall.Lo[b] + left / 2, Math.Min(wide, left - .14)); if (right > .3) Try(a, d.Out, wall.Hi[b] - right / 2, Math.Min(wide, right - .14)); Try(b, 1, wall.Mid(a), wide + .04); Try(b, -1, wall.Mid(a), wide + .04);
        }

        // what is laid over the model; false: it has neither door nor window
        public static bool Make(IReadOnlyList<float> p, IReadOnlyList<float> c, List<double> pos, List<double> nor, List<double> col, List<int> tri, string type = null)
        {
            var all = Find(p, c, type); var m = new Sculpt(pos, nor, col, tri); int seed = 0; foreach (var s in all) { seed++; if (s.Door) Door(m, s); else Window(m, s, seed); } return all.Count > 0;
        }

        // where the light of a lit pane stands, just before the glass and behind the curtains: x, y, z, the turn that makes it look out of doors, how wide and how high it is
        public static double[] Glow(Slab s) { var q = C(s.Of.Mid(0), s.Of.Mid(1), s.Of.Mid(2), s.Thin == 2 ? (s.Out > 0 ? 0 : Math.PI) : s.Out * Math.PI / 2, s.Of.Half(2 - s.Thin) * 2, s.Of.Half(1) * 2); q[s.Thin] = (s.Out > 0 ? s.Of.Hi[s.Thin] : s.Of.Lo[s.Thin]) + s.Out * ((s.Pale ? LINING : 0) + .0026); return q; }

        // a box on the slab's face: u along the wall, y up, from n0 to n1 out from the face; without its back
        static void Box(Sculpt m, Slab s, double u0, double u1, double y0, double y1, double n0, double n1, double[] c, double light = 1)
        {
            int from = m.Count, a = s.Thin, b = 2 - a; double face = s.Out > 0 ? s.Of.Hi[a] : s.Of.Lo[a]; double[] At(double u, double y, double n) { var q = new double[3]; q[b] = u; q[1] = y; q[a] = face + s.Out * n; return q; } double[] Way(double u, double y, double n) { var q = new double[3]; q[b] = u; q[1] = y; q[a] = s.Out * n; return q; }
            void Side(double[] g, double l, params double[][] q) { int k = m.Count; foreach (var v in q) m.Corner(v, g, c, light * l); m.Face(k, k + 1, k + 2); m.Face(k, k + 2, k + 3); }
            Side(Way(0, 0, 1), 1, At(u0, y0, n1), At(u1, y0, n1), At(u1, y1, n1), At(u0, y1, n1)); Side(Way(0, 1, 0), 1.08, At(u0, y1, n0), At(u1, y1, n0), At(u1, y1, n1), At(u0, y1, n1)); Side(Way(0, -1, 0), .7, At(u0, y0, n0), At(u1, y0, n0), At(u1, y0, n1), At(u0, y0, n1));
            Side(Way(-1, 0, 0), .86, At(u0, y0, n0), At(u0, y1, n0), At(u0, y1, n1), At(u0, y0, n1)); Side(Way(1, 0, 0), .86, At(u1, y0, n0), At(u1, y1, n0), At(u1, y1, n1), At(u1, y0, n1));
            var half = Way((u1 - u0) / 2, (y1 - y0) / 2, (n1 - n0) / 2); half[a] = Math.Abs(half[a]); Planks.White(() => Planks.Beam(m, from, At((u0 + u1) / 2, (y0 + y1) / 2, (n0 + n1) / 2), half, c, u0 * 7 + y0 * 13 + n1 * 29));      // step U1145: of wood, painted or not
        }

        static void Knob(Sculpt m, Slab s, double u, double y, double n, double r)
        {
            int a = s.Thin, b = 2 - a; double face = s.Out > 0 ? s.Of.Hi[a] : s.Of.Lo[a]; const int N = 8, UP = 4; int from = m.Count;
            for (int k = 0; k <= UP; k++) for (int i = 0; i < N; i++) { double t = Math.PI * (.08 + .84 * k / UP), w = 2 * Math.PI * i / N; var g = new double[3]; g[b] = Math.Sin(t) * Math.Cos(w); g[1] = Math.Sin(t) * Math.Sin(w); g[a] = Math.Cos(t); var q = new double[3]; q[b] = u + g[b] * r; q[1] = y + g[1] * r; q[a] = face + s.Out * n + g[a] * r; m.Corner(q, g, BRASS, .8 + .35 * g[1]); }
            for (int k = 0; k < UP; k++) for (int i = 0; i < N; i++) { int x = from + k * N + i, z = from + k * N + (i + 1) % N; m.Face(x, z, x + N); m.Face(z, z + N, x + N); } for (int k = 1; k + 1 < N; k++) { m.Face(from, from + k, from + k + 1); int e = from + UP * N; m.Face(e, e + k, e + k + 1); }
        }

        static void Door(Sculpt m, Slab s)
        {
            int b = 2 - s.Thin; double x0 = s.Of.Lo[b], x1 = s.Of.Hi[b], y0 = s.Of.Lo[1], y1 = s.Of.Hi[1], w = x1 - x0, h = y1 - y0, back = -Math.Min(.05, s.Of.Half(s.Thin) * 2); var trim = s.Wall > .33 ? WOOD : CREAM; bool two = w > .31; var c = C(Math.Min(.8, s.Of.Col[0] * 1.9 + .02), Math.Min(.8, s.Of.Col[1] * 1.9 + .01), Math.Min(.8, s.Of.Col[2] * 1.9));
            if (s.New) Box(m, s, x0, x1, y0, y1, back, 0, s.Of.Col);
            int n = Math.Max(3, (int)Math.Round(w / .052)); if (two && (n & 1) == 1) n++; double each = w / n; for (int k = 0; k < n; k++) Box(m, s, x0 + each * k + .003, x0 + each * (k + 1) - .003, y0 + .006, y1 - .003, 0, .007, c, .86 + .26 * Sculpt.Dice(k, n + 3));
            foreach (double t in new[] { .16, .76 }) { if (two) { double mid = (x0 + x1) / 2; Box(m, s, x0 + .014, mid - .008, y0 + h * t, y0 + h * t + .034, .006, .015, c, .7); Box(m, s, mid + .008, x1 - .014, y0 + h * t, y0 + h * t + .034, .006, .015, c, .7); } else Box(m, s, x0 + .014, x1 - .014, y0 + h * t, y0 + h * t + .034, .006, .015, c, .7); }
            Box(m, s, x0 - .032, x0 + .004, y0, y1 + .004, back, .017, trim); Box(m, s, x1 - .004, x1 + .032, y0, y1 + .004, back, .017, trim); Box(m, s, x0 - .046, x1 + .046, y1 + .002, y1 + .042, back, .026, trim, 1.05);
            double at = y0 + h * .47; if (two) { Knob(m, s, (x0 + x1) / 2 - .032, at, .02, .013); Knob(m, s, (x0 + x1) / 2 + .032, at, .02, .013); } else Knob(m, s, x1 - .034, at, .02, .014);
        }

        // step U1039: what one sees behind the bars by day: a gleam across the glass, a curtain gathered to each side, a short frill over them
        static readonly double[][] CURTAINS = { new[] { .90, .84, .70 }, new[] { .93, .62, .46 }, new[] { .88, .74, .36 }, new[] { .62, .80, .74 }, new[] { .90, .70, .72 } };
        const double GLEAM = .0016, CLOTH = .0036, LINING = .0018;      // how far before the glass; the evening's light stands between the gleam and the cloth, the bars before them all
        static void Drapes(Sculpt m, Slab s, double x0, double x1, double y0, double y1, int seed)
        {
            int a = s.Thin, b = 2 - a; double face = (s.Out > 0 ? s.Of.Hi[a] : s.Of.Lo[a]) + (s.Pale ? s.Out * LINING : 0); double[] At(double u, double y, double n) { var q = new double[3]; q[b] = u; q[1] = y; q[a] = face + s.Out * n; return q; } double[] Way(double u, double n) { var q = new double[3]; q[b] = u; q[a] = s.Out * n; return Sculpt.Unit(q); }
            Hang(m, At, Way, x0, x1, y0, y1, seed, s.Pale ? NIGHTLY : C(.62, .82, .88));
        }
        // the same in a window of the island's own houses, whose glass is dark; pane: as in OwnHouse.Panes. Their bars stand .010 to .015 before the glass
        public static bool Glazed(double[] pane) => pane[5] > .06 && pane[5] < .27 && pane[6] > .08 && pane[6] < .2;      // not the small lights of doors and lanterns
        static readonly double[] NIGHTLY = { .13, .36, .50 };
        public static void Veil(Sculpt m, double[] pane, int seed)
        {
            double nx = pane[3], nz = pane[4], half = pane[5] - .004, high = pane[6] - .004; double[] At(double u, double y, double n) => C(pane[0] + nz * u + nx * n, pane[1] + y, pane[2] - nx * u + nz * n); double[] Way(double u, double n) => Sculpt.Unit(C(nz * u + nx * n, 0, -nx * u + nz * n));
            Hang(m, At, Way, -half, half, -high, high, seed, NIGHTLY);
        }
        static void Hang(Sculpt m, Func<double, double, double, double[]> At, Func<double, double, double[]> Way, double x0, double x1, double y0, double y1, int seed, double[] shine)
        {
            double w = x1 - x0, h = y1 - y0; foreach (var (from, wide, k) in new[] { (.30, .16, .92), (.54, .06, .80) }) { double lean = Math.Min(.34, .30 * h / w); int o = m.Count; m.Corner(At(x0 + w * from, y0, GLEAM), Way(0, 1), shine, k * .86); m.Corner(At(x0 + w * (from + wide), y0, GLEAM), Way(0, 1), shine, k * .86); m.Corner(At(x0 + w * (from + wide + lean * .8), y1, GLEAM), Way(0, 1), shine, k); m.Corner(At(x0 + w * (from + lean * .8), y1, GLEAM), Way(0, 1), shine, k); m.Face(o, o + 1, o + 2); m.Face(o, o + 2, o + 3); }
            var c = CURTAINS[(seed * 3 + (int)Math.Round(w * 100)) % CURTAINS.Length]; double[] high = { 1, .72, .42, .30, 0 }, broad = { .36, .30, .17, .19, .26 }; const int FOLDS = 6;
            foreach (int side in new[] { -1, 1 })
            {
                int from = m.Count; for (int r = 0; r < high.Length; r++) for (int k = 0; k <= FOLDS; k++) { double u = side < 0 ? x0 + w * broad[r] * k / FOLDS : x1 - w * broad[r] * k / FOLDS; m.Corner(At(u, y0 + h * high[r], CLOTH), Way(side * (k % 2 == 0 ? .5 : -.5), 1), r == 2 || r == 3 ? C(c[0] * .9, c[1] * .86, c[2] * .8) : c, (k % 2 == 0 ? 1.04 : .80) * (r == 2 ? .92 : 1)); }
                for (int r = 0; r + 1 < high.Length; r++) for (int k = 0; k < FOLDS; k++) { int o = from + r * (FOLDS + 1) + k, e = o + FOLDS + 1; m.Face(o, e, o + 1); m.Face(o + 1, e, e + 1); }
            }
            const int FRILL = 10; int f = m.Count; for (int k = 0; k <= FRILL; k++) { double u = x0 + w * k / FRILL, light = k % 2 == 0 ? 1.06 : .84; m.Corner(At(u, y1, CLOTH + .0008), Way(0, 1), c, light); m.Corner(At(u, y1 - h * (k % 2 == 0 ? .15 : .12), CLOTH + .0008), Way(0, 1), c, light * .96); } for (int k = 0; k < FRILL; k++) { int o = f + k * 2; m.Face(o, o + 1, o + 2); m.Face(o + 2, o + 1, o + 3); }
        }

        static void Window(Sculpt m, Slab s, int seed)
        {
            int a = s.Thin, b = 2 - a; double x0 = s.Of.Lo[b], x1 = s.Of.Hi[b], y0 = s.Of.Lo[1], y1 = s.Of.Hi[1], w = x1 - x0, h = y1 - y0, back = -Math.Min(.05, s.Of.Half(a) * 2), t = Math.Min(.026, .14 * w); var trim = s.Wall > .33 ? WOOD : CREAM; if (s.New) Box(m, s, x0, x1, y0, y1, back, 0, GLASS); if (s.Pale) Box(m, s, x0, x1, y0, y1, 0, LINING, DEEP);
            Drapes(m, s, x0 + t * .4, x1 - t * .4, y0, y1 - t * .3, seed);
            Box(m, s, x0 - t * .6, x0 + t * .4, y0, y1, back, .014, trim); Box(m, s, x1 - t * .4, x1 + t * .6, y0, y1, back, .014, trim); Box(m, s, x0 - t * .9, x1 + t * .9, y1 - t * .3, y1 + t, back, .019, trim, 1.05);
            double mid = (x0 + x1) / 2; Box(m, s, mid - .007, mid + .007, y0, y1, 0, .008, trim, .95); if (h > .16) Box(m, s, x0, x1, y0 + h * .56, y0 + h * .56 + .013, 0, .007, trim, .95);
            Box(m, s, x0 - .032, x1 + .032, y0 - .018, y0 + .006, back, .04, trim, 1.05); if (y0 < .32 || w < .15) return;
            // the flowers under it
            Box(m, s, x0 - .012, x1 + .012, y0 - .066, y0 - .019, 0, .058, TROUGH); double face = s.Out > 0 ? s.Of.Hi[a] : s.Of.Lo[a]; int n = (int)Math.Round(w / .024);
            for (int k = 0; k < n; k++)
            {
                double u = x0 + w * (k + .5) / n, o = .030 + .022 * Sculpt.Dice(k, seed), lean = (Sculpt.Dice(k, seed + 2) - .5) * .9; double[] To(double du, double dy, double dn) { var q = new double[3]; q[b] = du; q[1] = dy; q[a] = s.Out * dn; return q; } var foot = To(u, y0 - .022, 0); foot[a] = face + s.Out * o;
                for (int q = 0; q < 3; q++) Crowns.Blade(m, foot, Sculpt.Unit(To(lean + (q - 1) * .8, .55 + .3 * (q & 1), .55)), To(0, .7, .7), .042 + .014 * Sculpt.Dice(k + q, seed + 5), LEAF, .85 + .4 * Sculpt.Dice(k, q));
                if ((k & 1) == 0) { var at = C(foot[0], foot[1] + .034 + .014 * Sculpt.Dice(k, seed + 7), foot[2]); at[a] += s.Out * .014; at[b] += lean * .02; Shrubs.Bloom(m, at, Sculpt.Unit(To(lean * .4, .75, .8)), .021, 5, PETALS[(k / 2 + seed) % PETALS.Length], C(.95, .75, .2), .3, k); }
            }
        }
    }
}
