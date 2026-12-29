// Step U1070: what the neighbours' presents (Core/Souvenirs) are made of. Their stones are round and weathered with moss on their backs, their flowers have leaves and full petals, the anchor's arms end in forged flukes,
// the felt tent stands on a deck of boards with a net of ropes, stitched ornaments and tassels, and in the glass balls one sees the valley upside down.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // a stone of the presents: x, y, z its middle, r its reach, flat its height against that, long_ how much longer it is along turn
        internal static void Keepstone(Sculpt m, double x, double y, double z, double r, double flat, double[] c, int seed, double long_ = 1, double turn = 0)
        {
            const int N = 15, U = 8; int from = m.Count, first = m.Tri.Count; double ct = Math.Cos(turn), st = Math.Sin(turn), s = seed; double[] moss = C(.150, .300, .050), pale = C(.60, .58, .48);
            for (int u = 0; u <= U; u++) for (int k = 0; k < N; k++)
                {
                    double a = Math.PI * u / U - Math.PI / 2, w = 2 * Math.PI * k / N, h = Math.Sin(a), side = Math.Pow(Math.Cos(a), .62), dx = Math.Cos(w), dz = Math.Sin(w); double lump = 1 + .070 * Math.Sin(dx * 2.7 + s) + .060 * Math.Sin(dz * 3.3 + s * 1.7 + h * 1.9) + .035 * Math.Sin(dx * 6 + dz * 5 + s * .6);
                    double px = dx * r * side * lump * long_, pz = dz * r * side * lump, py = Math.Sign(h) * Math.Pow(Math.Abs(h), .80) * r * flat * (1 + .06 * Math.Sin(dx * 3 + s) * Math.Cos(dz * 3)); double grown = Ease(.50, .95, h + .55 * Math.Sin(dx * 2.3 + dz * 3.1 + s * 2.1) - .25), spot = Ease(.72, .92, Math.Sin(dx * 5 + h * 4 + s) * Math.Cos(dz * 5 + s * 1.3));
                    m.Corner(C(x + px * ct - pz * st, y + py, z + px * st + pz * ct), C((dx * ct / long_ - dz * st) * side * flat, h, (dx * st / long_ + dz * ct) * side * flat), Mix(Mix(c, pale, spot * .5), moss, grown * .62), .80 + .26 * (h * .5 + .5) + .10 * Math.Sin(dx * 7 + h * 6 + s) + .06 * (Sculpt.Dice(k + u * 17, seed) - .5));
                }
            for (int u = 0; u < U; u++) for (int k = 0; k < N; k++) { int a = from + u * N + k, b = from + u * N + (k + 1) % N; m.Face(a, b, a + N); m.Face(b, b + N, a + N); } m.Light(from, first);
        }

        // a flower of the presents: x, y, z its head
        internal static void Keepflower(Sculpt m, double x, double y, double z, double r, double[] c, int seed)
        {
            double lean = (Sculpt.Dice(seed, 3) - .5) * .8, side = (Sculpt.Dice(seed, 5) - .5) * .8; var foot = C(x - lean * .055, y - .080, z - side * .055); m.Stick(new[] { foot, C(x - lean * .015, y - .040, z - side * .015), C(x, y, z) }, new[] { .0048, .0040, .0036 }, C(.130, .320, .050), t => .8 + .3 * t, 5);
            for (int k = 0; k < 3; k++) { double w = 2 * Math.PI * (k + Sculpt.Dice(seed, 9)) / 3; Crowns.Blade(m, C(foot[0], foot[1] + .012 + .012 * k, foot[2]), Sculpt.Unit(C(Math.Cos(w), .85, Math.Sin(w))), Sculpt.Unit(C(-Math.Cos(w) * .5, 1, -Math.Sin(w) * .5)), .046 + .016 * Sculpt.Dice(seed, k), Mix(BOXLEAF, C(.260, .520, .090), Sculpt.Dice(k, seed)), .95); }
            Shrubs.Bloom(m, C(x, y, z), Sculpt.Unit(C(lean * .8, 1, side * .8)), r * 1.12, 6, c, C(.95, .66, .10), .30, seed * 1.7);
        }

        // an iron plate with a rim ground thin: the corners p of its outline, n across it, half its thickness
        internal static void Forgedplate(Sculpt m, double[][] p, double[] n, double half, double[] c)
        {
            var mid = C(0, 0, 0); foreach (var a in p) mid = Plus(mid, a, 1.0 / p.Length);
            foreach (int s in new[] { -1, 1 }) { int f = m.Count; m.Corner(Plus(mid, n, s * half * 1.5), Lit(n, s), c, 1.9); foreach (var a in p) m.Corner(Plus(a, n, s * half * .45), Sculpt.Unit(Plus(Lit(n, s * 1.6), Sculpt.Unit(Sculpt.Less(a, mid)), .6)), c, 1.5); for (int k = 0; k < p.Length; k++) { int a = f + 1 + k, b = f + 1 + (k + 1) % p.Length; if (s > 0) m.Face(f, a, b); else m.Face(f, b, a); } }
            for (int k = 0; k < p.Length; k++) { double[] a = p[k], b = p[(k + 1) % p.Length]; var g = Sculpt.Unit(Rounding.Cross(Sculpt.Less(b, a), n)); int f = m.Count; foreach (var q in new[] { a, b }) foreach (int s in new[] { -1, 1 }) m.Corner(Plus(q, n, s * half * .45), g, c, 2.4); m.Face(f, f + 1, f + 2); m.Face(f + 1, f + 3, f + 2); }
        }

        internal static void Keeprope(Sculpt m, IList<double[]> at, double r, double[] c, double turns) => Rope(m, at, r, c, turns);

        // a starfish on a stone, up: away from it
        internal static void Keepstar(Sculpt m, double[] at, double[] up, double r, double[] c) => Posed(m, at, up, null, q =>
        {
            for (int k = 0; k < 5; k++) { double w = 2 * Math.PI * k / 5; q.Stick(new[] { C(0, .10 * r, 0), C(Math.Cos(w) * r * .5, .09 * r, Math.Sin(w) * r * .5), C(Math.Cos(w + .06) * r, .02 * r, Math.Sin(w + .06) * r) }, new[] { .30 * r, .20 * r, .05 * r }, c, t => 1.05 - .15 * t, 6); for (int j = 1; j < 4; j++) Orb(q, C(Math.Cos(w) * r * .22 * j, (.34 - .06 * j) * r, Math.Sin(w) * r * .22 * j), r * .045, r * .045, r * .045, t => C(.93, .80, .60), 5, 3); }
        });

        // a round deck of boards, r wide, from low to top
        internal static void Rounddeck(Sculpt m, double r, double low, double top, int boards, int seed)
        {
            double wide = 2 * r / boards; for (int k = 0; k < boards; k++)
            {
                double z0 = -r + wide * k + wide * .03, z1 = z0 + wide * .94, own = 1.02 + .22 * Sculpt.Dice(k, seed); const int N = 6; var line = new List<double[]>(); foreach (int s in new[] { 1, -1 }) for (int i = 0; i <= N; i++) { double z = s > 0 ? z0 + (z1 - z0) * i / N : z1 - (z1 - z0) * i / N; line.Add(C(s * Math.Sqrt(Math.Max(0, r * r - z * z)), top, z)); }
                // the top in strips across the board, so that its grain shows
                int f = m.Count; for (int i = 0; i <= N; i++) for (int j = 0; j <= 8; j++) { double z = z0 + (z1 - z0) * i / N, far = Math.Sqrt(Math.Max(0, r * r - z * z)); m.Corner(C(far * (j / 4.0 - 1), top, z), C(0, 1, 0), Lit(HONEYWOOD, own), 1 + .10 * Math.Sin(i * 2.1 + k * 3 + .8 * Math.Sin(j * .9 + k))); } for (int i = 0; i < N; i++) for (int j = 0; j < 8; j++) { int a = f + i * 9 + j; m.Face(a, a + 1, a + 9); m.Face(a + 1, a + 10, a + 9); }
                for (int i = 0; i < line.Count; i++) { double[] a = line[i], b = line[(i + 1) % line.Count]; var n = Sculpt.Unit(C(a[2] - b[2], 0, b[0] - a[0])); if (n[0] * (a[0] + b[0]) + n[2] * (a[2] + b[2] - z0 - z1) < 0) n = Lit(n, -1); int g = m.Count; foreach (var q in new[] { a, b }) { m.Corner(q, n, HONEYWOOD, own * .80); m.Corner(C(q[0], low, q[2]), n, HONEYWOOD, own * .62); } m.Face(g, g + 1, g + 2); m.Face(g + 1, g + 3, g + 2); }
            }
        }

        // the round tent of felt. R: its wall, W: how high the wall is
        internal static void Felttent(Sculpt m, double R, double W, double under, double[] red, double[] teal, double[] gold)
        {
            double[] felt = C(.80, .74, .62), lime = C(.86, .82, .70), rope = C(.62, .47, .25); double[] On(double w, double r, double y) => C(Math.Sin(w) * r, y, Math.Cos(w) * r);
            Rounddeck(m, .475, .014, .046, 9, 9101); for (int k = 0; k < 8; k++) { double w = 2 * Math.PI * (k + .5) / 8; Timber(m, On(w, .415, -under), On(w, .410, .020), .030, .028, 9111 + k, null, .06, 9); }
            // the wall: felt hung in soft folds, a red band above it
            const int A = 72; void Skin(Func<double, double, double[]> at, int rows, Func<double, int, double[]> col, Func<double, int, double> light) { int f = m.Count, first = m.Tri.Count; for (int u = 0; u <= rows; u++) for (int k = 0; k < A; k++) { double w = 2 * Math.PI * k / A; var p = at((double)u / rows, w); m.Corner(p, C(p[0], .1, p[2]), col(w, u), light(w, u)); } for (int u = 0; u < rows; u++) for (int k = 0; k < A; k++) { int a = f + u * A + k, b = f + u * A + (k + 1) % A; m.Face(a, a + A, b); m.Face(b, a + A, b + A); } m.Light(f, first); }
            Skin((t, w) => On(w, R + .008 * Math.Sin(Math.PI * t) + .0035 * Math.Sin(w * 24) * (1 - t), .046 + (W - .046) * t), 5, (w, u) => felt, (w, u) => .84 + .035 * u + .05 * Math.Sin(w * 24));
            Skin((t, w) => On(w, R + .0095, .232 + .066 * t), 1, (w, u) => red, (w, u) => .95 + .1 * u);
            for (int k = 0; k < 24; k++)      // diamonds in turns on the band, a stitch on both sides of it
            {
                double w = 2 * Math.PI * k / 24, h = Math.PI / 24; double[] P(double a, double y) => On(w + a, R + .0125, y); Inlay(m, On(w, 1, 0), k % 2 == 0 ? lime : gold, 1, P(-h * .72, .265), P(0, .241), P(h * .72, .265), P(0, .289)); Inlay(m, On(w, 1, 0), k % 2 == 0 ? teal : red, 1, On(w - h * .34, R + .0150, .265), On(w, R + .0150, .2535), On(w + h * .34, R + .0150, .265), On(w, R + .0150, .2765));
            }
            // the net of ropes that holds the wall
            for (int k = 0; k < 18; k++) foreach (int s in new[] { -1, 1 }) { double w0 = 2 * Math.PI * k / 18, w1 = w0 + s * 2 * Math.PI / 9; if (Doorway(w0) || Doorway(w1)) continue; var line = new double[6][]; for (int i = 0; i < 6; i++) { double t = i / 5.0; line[i] = On(w0 + (w1 - w0) * t, R + .0125 + .008 * Math.Sin(Math.PI * t), .052 + .178 * t); } m.Stick(line, Even(6, .0034), rope, t => .95, 4); }
            bool Doorway(double w) { w = Math.Abs(Math.IEEERemainder(w, 2 * Math.PI)); return w < .36; }
            // the roof: heavier felt, bent over the wall's edge, with a fringe
            var arc = new[] { (R + .040, W - .016), (R + .036, W + .006), (R - .010, W + .040), (.292, .402), (.186, .480), (.104, .522), (.078, .531) };
            double[] Roof(double t, double w, double off = 0) { double s = t * 6; int i = Math.Min(5, (int)s); s -= i; double r = arc[i].Item1 + (arc[i + 1].Item1 - arc[i].Item1) * s, y = arc[i].Item2 + (arc[i + 1].Item2 - arc[i].Item2) * s, sag = .006 * Math.Pow(Math.Sin(w * 6), 2) * Math.Sin(Math.PI * Math.Min(1, t * 1.1)); return On(w, r + off * .7, y - sag + off); }
            Skin((t, w) => Roof(t, w), 12, (w, u) => u == 0 ? red : felt, (w, u) => u == 0 ? 1 : .98 + .07 * Math.Pow(Math.Cos(w * 6), 2));
            for (int k = 0; k < 12; k++)
            {
                double w = 2 * Math.PI * k / 12; var line = new double[8][]; for (int i = 0; i < 8; i++) line[i] = Roof(.06 + .94 * i / 7, w, .004); m.Stick(line, Even(8, .0052), rope, t => .95, 5);      // the ropes over it
                // between two of them an ornament of cloth: a flame below, a drop above
                double mid = w + Math.PI / 12; void Patch(double t0, double t1, double half, double[] c, double off) { const int N = 6; int f = m.Count; for (int i = 0; i <= N; i++) { double q = (double)i / N, t = t0 + (t1 - t0) * q, wide = half * Math.Pow(Math.Sin(Math.PI * Math.Pow(q, .72)), .8); foreach (int s in new[] { -1, 0, 1 }) m.Corner(Roof(t, mid + s * wide, off), Plus(On(mid, .7, 0), C(0, 1, 0), 1), c, .94 + .12 * q); } for (int i = 0; i < N; i++) for (int s = 0; s < 2; s++) { int a = f + i * 3 + s; m.Face(a, a + 1, a + 3); m.Face(a + 1, a + 4, a + 3); } }
                Patch(.17, .66, .155, k % 2 == 0 ? red : teal, .0045); Patch(.22, .55, .095, lime, .0065); Patch(.27, .46, .050, gold, .0085); Patch(.70, .92, .10, k % 2 == 0 ? teal : red, .0045);
            }
            for (int k = 0; k < 48; k++) { double w = 2 * Math.PI * (k + .5) / 48; var a = On(w, R + .040, W - .014); m.Stick(new[] { a, C(a[0] * 1.004, a[1] - .014, a[2] * 1.004), C(a[0] * 1.006, a[1] - .030, a[2] * 1.006) }, new[] { .0036, .0060, .0040 }, k % 3 == 0 ? red : k % 3 == 1 ? gold : teal, t => 1.05 - .2 * t, 5); }
            // the crown: a hoop of wood, a cross of bent laths, a flap of felt thrown back
            Ornaments.Put(m, q => Turn(q, new[,] { { .072, .518 }, { .092, .520 }, { .096, .534 }, { .092, .548 }, { .076, .550 }, { .072, .538 } }, 24, (k, w) => Lit(red, k > 2 ? 1.15 : .95)), C(0, 0, 0), 1); Orb(m, C(0, .524, 0), .074, .010, .074, y => C(.035, .022, .014), 14, 4);
            foreach (double w in new[] { 0, Math.PI / 3, 2 * Math.PI / 3 }) { var lath = new double[7][]; for (int i = 0; i < 7; i++) { double q = i / 3.0 - 1; var a = On(w, q * .084, .548 + .022 * (1 - q * q)); lath[i] = a; } m.Stick(lath, Even(7, .0052), HONEYWOOD, t => 1.05, 6); }
            // the door in its frame, painted, a small roof of felt over it, a rug before it
            double[] D(double x, double y, double off) => C(x, y, Math.Sqrt(R * R - x * x) + off); double front = R + .012; foreach (int s in new[] { -1, 1 }) Beam(m, C(s * .098, .164, front - .004), C(.0125, .120, .022), Lit(HONEYWOOD, .95), 9131 + s); Beam(m, C(0, .287, front - .002), C(.120, .0135, .026), Lit(HONEYWOOD, 1.05), 9135); Beam(m, C(0, .050, front), C(.100, .008, .026), Lit(HONEYWOOD, .9), 9137);
            foreach (int s in new[] { -1, 1 })
            {
                Tooth(m, C(s * .0425, .165, front), .0415, .108, .0085, teal); foreach (double y in new[] { .110, .215 }) { Tooth(m, C(s * .0425, y, front + .0085), .0300, .040, .0030, Lit(teal, 1.35)); double[] G(double a, double b) => C(s * .0425 + a, y + b, front + .0122); Inlay(m, C(0, 0, 1), gold, 1, G(-.020, 0), G(0, -.028), G(.020, 0), G(0, .028)); Inlay(m, C(0, 0, 1), red, 1, C(s * .0425 - .009, y, front + .0134), C(s * .0425, y - .013, front + .0134), C(s * .0425 + .009, y, front + .0134), C(s * .0425, y + .013, front + .0134)); }
                Orb(m, C(s * .0090, .160, front + .013), .0058, .0058, .0050, y => LEAFGOLD, 8, 5);
            }
            Tooth(m, C(0, .0495, .435), .088, .0035, .038, red); foreach (double z in new[] { .412, .435, .458 }) for (int k = -2; k <= 2; k++) { double x = k * .033; double[] G(double a, double b) => C(x + a, .0538, z + b); Inlay(m, C(0, 1, 0), (k + (int)(z * 100)) % 2 == 0 ? gold : lime, 1, G(-.011, 0), G(0, .009), G(.011, 0), G(0, -.009)); }
        }

        // a ball of clear glass: the light comes together below, and the valley hangs in it upside down
        internal static void Glassball(Sculpt m, double[] o, double r, double[] c, int seed)
        {
            const int A = 36, U = 26; int f = m.Count, first = m.Tri.Count; double[] sky = Mix(c, C(.92, .92, .86), .50), land = Mix(Lit(c, .52), C(.050, .160, .030), .35), glow = Mix(Lit(c, 1.5), C(1, .96, .84), .42);
            for (int u = 0; u <= U; u++) for (int k = 0; k < A; k++)
                {
                    double a = Math.PI * u / U - Math.PI / 2, w = 2 * Math.PI * k / A, y = Math.Sin(a), s = Math.Cos(a); double edge = .16 + .13 * Math.Sin(w * 3 + seed) + .05 * Math.Sin(w * 7 + seed * 2); var q = Mix(Mix(sky, c, Ease(edge - .10, -.55, y)), Mix(land, Lit(c, .80), Ease(edge + .02, .95, y)), Ease(edge - .09, edge + .09, y)); q = Mix(q, glow, .85 * Ease(-.52, -.92, y));
                    m.Corner(C(o[0] + Math.Cos(w) * s * r, o[1] + y * r, o[2] + Math.Sin(w) * s * r), C(Math.Cos(w) * s, y, Math.Sin(w) * s), q, 1);
                }
            for (int u = 0; u < U; u++) for (int k = 0; k < A; k++) { int a = f + u * A + k, b = f + u * A + (k + 1) % A; m.Face(a, a + A, b); m.Face(b, a + A, b + A); }
            // the shine of a window, four panes of it, and a small one opposite
            double[] On(double w, double h, double far) => C(o[0] + Math.Cos(w) * Math.Cos(h) * r * far, o[1] + Math.Sin(h) * r * far, o[2] + Math.Sin(w) * Math.Cos(h) * r * far); double[] Way(double w, double h) => C(Math.Cos(w) * Math.Cos(h), Math.Sin(h), Math.Sin(w) * Math.Cos(h));
            void Shine(double w0, double w1, double h0, double h1, double light) { const int N = 3; int g = m.Count; for (int i = 0; i <= N; i++) for (int j = 0; j <= N; j++) { double w = w0 + (w1 - w0) * i / N, h = h0 + (h1 - h0) * j / N; m.Corner(On(w, h, 1.006), Way(w, h), Mix(c, C(1, 1, 1), light), 1); } for (int i = 0; i < N; i++) for (int j = 0; j < N; j++) { int a = g + i * (N + 1) + j; m.Face(a, a + 1, a + N + 1); m.Face(a + 1, a + N + 2, a + N + 1); } }
            foreach (double turn in new[] { 1.95, 5.1 }) for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) Shine(turn + .235 * i, turn + .20 + .235 * i, .42 + .235 * j, .62 + .235 * j, .86);
        }
    }
}
