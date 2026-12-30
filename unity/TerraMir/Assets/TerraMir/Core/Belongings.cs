// Step U820: the things the residents work with, drawn anew to match the new residents (Core/Townsfolk): baskets woven of withies, coopered tubs and buckets, tin pails, stools and benches of planks, logs with bark and rings,
// axes, mallets, saws, scythes, spades, knives and spoons, brushes, ladders, a cauldron, a hearth, yarn. Each keeps the page's measures, so it lies in the hands (Core/Grips) and in the scenes as before.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] OAKEN = { .32, .165, .060 }, PINEWOOD = { .58, .365, .155 }, DARKWOOD = { .19, .095, .038 }, WITHY = { .50, .275, .090 }, WITHYDARK = { .33, .165, .050 }, WROUGHT = { .085, .092, .105 }, BURNISH = { .42, .45, .49 }, KEEN = { .74, .77, .80 };
        static readonly double[] BARKED = { .225, .118, .050 }, SAPWOOD = { .74, .52, .27 }, HEARTWOOD = { .52, .315, .130 }, CHARRED = { .020, .016, .014 }, TINNED = { .40, .425, .455 };

        // ---- what they are made with

        // a thing drawn upright (y up), set down at o with its y along `up` and its z near `front`
        internal static void Posed(Sculpt m, double[] o, double[] up, double[] front, Action<Sculpt> draw)
        {
            up = Sculpt.Unit(up); var side = Sculpt.Unit(Rounding.Cross(up, front ?? (Math.Abs(up[1]) < .9 ? C(0, 1, 0) : C(0, 0, 1)))); front = Rounding.Cross(side, up); int from = m.Count; draw(m);
            for (int k = from; k < m.Count; k++) { double[] p = C(m.Pos[k * 3], m.Pos[k * 3 + 1], m.Pos[k * 3 + 2]), n = C(m.Nor[k * 3], m.Nor[k * 3 + 1], m.Nor[k * 3 + 2]); for (int i = 0; i < 3; i++) { m.Pos[k * 3 + i] = o[i] + side[i] * p[0] + up[i] * p[1] + front[i] * p[2]; m.Nor[k * 3 + i] = side[i] * n[0] + up[i] * n[1] + front[i] * n[2]; } }
        }

        // a turned thing: rows of radius and height, from the middle of its foot outwards, up, and in again (a row given twice is a sharp edge); swell: how much wider it is at a row and an angle; deep: how much deeper than wide
        static void Turn(Sculpt m, double[,] row, int around, Func<int, double, double[]> paint, Func<int, double, double> swell = null, double deep = 1)
        {
            int from = m.Count, first = m.Tri.Count, n = row.GetLength(0); bool Same(int a, int b) => Math.Abs(row[a, 0] - row[b, 0]) < 1e-9 && Math.Abs(row[a, 1] - row[b, 1]) < 1e-9;
            for (int k = 0; k < n; k++) { int a = k > 0 && !Same(k, k - 1) ? k - 1 : k, b = k < n - 1 && !Same(k, k + 1) ? k + 1 : k; double dr = row[b, 0] - row[a, 0], dy = row[b, 1] - row[a, 1]; for (int q = 0; q < around; q++) { double w = 2 * Math.PI * q / around, r = row[k, 0] * (swell == null ? 1 : swell(k, w)); m.Corner(C(r * Math.Cos(w), row[k, 1], r * Math.Sin(w) * deep), C(dy * Math.Cos(w), -dr, dy * Math.Sin(w)), paint(k, w)); } }
            for (int k = 0; k < n - 1; k++) for (int q = 0; q < around; q++) { int a = from + k * around + q, b = from + k * around + (q + 1) % around; m.Lay(a, b, a + around); m.Lay(b, b + around, a + around); }
            m.Settle(first); m.Light(from, first); m.Own(first);
        }

        // a blade or a board: the skin of Sail with walls round its rim
        static void Plate(Sculpt m, int nu, int nv, Func<double, double, double[]> at, Func<double, double, double> half, Func<double, double, int, double[]> paint)
        {
            Sail(m, nu, nv, at, half, paint); var way = new List<double[]>(); for (int k = 0; k <= nu; k++) way.Add(C((double)k / nu, 0, 0)); for (int k = 1; k <= nv; k++) way.Add(C(1, (double)k / nv, 0)); for (int k = nu - 1; k >= 0; k--) way.Add(C((double)k / nu, 1, 0)); for (int k = nv - 1; k >= 0; k--) way.Add(C(0, (double)k / nv, 0));
            double[] G(double s, double t) { s = Math.Max(.03, Math.Min(.97, s)); t = Math.Max(.03, Math.Min(.97, t)); const double e = .02; return Sculpt.Unit(Rounding.Cross(Sculpt.Less(at(s + e, t), at(s - e, t)), Sculpt.Less(at(s, t + e), at(s, t - e)))); }
            int from = m.Count, first = m.Tri.Count;
            for (int k = 1; k < way.Count; k++)
            {
                double[] a = way[k - 1], b = way[k], p = at(a[0], a[1]), q = at(b[0], b[1]), gp = G(a[0], a[1]), gq = G(b[0], b[1]), mid = C((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, 0), inner = at(mid[0] + (.5 - mid[0]) * .1, mid[1] + (.5 - mid[1]) * .1); var o = Sculpt.Less(C((p[0] + q[0]) / 2, (p[1] + q[1]) / 2, (p[2] + q[2]) / 2), inner); var g = Rounding.Cross(Sculpt.Less(q, p), gp); if (Rounding.Dot(g, o) < 0) g = C(-g[0], -g[1], -g[2]);
                double hp = half(a[0], a[1]), hq = half(b[0], b[1]); int f = m.Count; m.Corner(Plus(p, gp, hp), g, paint(a[0], a[1], 0)); m.Corner(Plus(p, gp, -hp), g, paint(a[0], a[1], 0)); m.Corner(Plus(q, gq, hq), g, paint(b[0], b[1], 0)); m.Corner(Plus(q, gq, -hq), g, paint(b[0], b[1], 0)); m.Lay(f, f + 1, f + 2); m.Lay(f + 1, f + 3, f + 2);
            }
            m.Settle(first, true); m.Light(from, first);      // its walls run as its skin does, whichever way the rim of a pointed blade seemed to look
        }

        // a squared piece of wood: h its half measures, its edges worn light, the grain along its longest side in so many strips
        static void Beam(Sculpt m, double[] o, double[] h, double[] c, int seed, int grain = 2, double wear = .30)
        {
            int start = m.Count; double b = wear * Math.Min(h[0], Math.Min(h[1], h[2])); int l = h[0] >= h[1] && h[0] >= h[2] ? 0 : h[1] >= h[2] ? 1 : 2; double[] P(int i, double a, int j, double d, int k, double e) { var p = new double[3]; p[i] = a; p[j] = d; p[k] = e; return Plus(o, p, 1); } double[] N(int i, double a, int j, double d, int k, double e) { var p = new double[3]; p[i] = a; p[j] = d; p[k] = e; return p; }
            for (int i = 0; i < 3; i++) foreach (int s in new[] { -1, 1 })
                {
                    int j = (i + 1) % 3, k = (i + 2) % 3; if (k == l) (j, k) = (k, j); int strips = i == l ? 1 : grain; double hj = h[j] - b, hk = h[k] - b;     // j runs along the grain
                    for (int g = 0; g < strips; g++) { double a = -hk + 2 * hk * g / strips, d = -hk + 2 * hk * (g + 1) / strips, light = i == l ? 1.22 : .90 + .22 * Sculpt.Dice(g * 3 + i * 7 + s, seed); int f = m.Count; var n = N(i, s, j, 0, k, 0); m.Corner(P(i, h[i] * s, j, -hj, k, a), n, c, light); m.Corner(P(i, h[i] * s, j, hj, k, a), n, c, light * 1.05); m.Corner(P(i, h[i] * s, j, hj, k, d), n, c, light); m.Corner(P(i, h[i] * s, j, -hj, k, d), n, c, light * .94); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }
                }
            for (int i = 0; i < 3; i++) foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 })
                    {
                        int j = (i + 1) % 3, k = (i + 2) % 3; double hi = h[i] - b; int f = m.Count; var n = N(i, 0, j, s, k, t); m.Corner(P(i, -hi, j, h[j] * s, k, (h[k] - b) * t), n, c, 1.32); m.Corner(P(i, hi, j, h[j] * s, k, (h[k] - b) * t), n, c, 1.32); m.Corner(P(i, hi, j, (h[j] - b) * s, k, h[k] * t), n, c, 1.32); m.Corner(P(i, -hi, j, (h[j] - b) * s, k, h[k] * t), n, c, 1.32); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3);
                    }
            foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) foreach (int u in new[] { -1, 1 }) { int f = m.Count; var n = C(s, t, u); m.Corner(Plus(o, C(h[0] * s, (h[1] - b) * t, (h[2] - b) * u), 1), n, c, 1.32); m.Corner(Plus(o, C((h[0] - b) * s, h[1] * t, (h[2] - b) * u), 1), n, c, 1.32); m.Corner(Plus(o, C((h[0] - b) * s, (h[1] - b) * t, h[2] * u), 1), n, c, 1.32); m.Face(f, f + 1, f + 2); }
            if (grain > 1) Planks.Beam(m, start, o, h, c, seed + o[0] * 7 + o[1] * 13 + o[2] * 29);      // step U1023: 1: no wood
        }

        // a rope or a plait along these points: two strands wound round each other, so many half turns
        static void Rope(Sculpt m, IList<double[]> at, double r, double[] c, double turns, double dark = .60)
        {
            const int S = 6; int n = at.Count, from = m.Count; double[] side = null; bool ring = Rounding.Dot(Sculpt.Less(at[0], at[n - 1]), Sculpt.Less(at[0], at[n - 1])) < 1e-12;
            for (int k = 0; k < n; k++)
            {
                var d = Sculpt.Unit(Sculpt.Less(at[ring ? (k + 1) % (n - 1) : Math.Min(n - 1, k + 1)], at[ring ? (k + n - 2) % (n - 1) : Math.Max(0, k - 1)])); if (side == null) side = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .9 ? C(0, 1, 0) : C(1, 0, 0))); else { double q = Rounding.Dot(side, d); side = Sculpt.Unit(Plus(side, d, -q)); }
                var up = Rounding.Cross(d, side); for (int s = 0; s < S; s++) { double w = 2 * Math.PI * s / S + Math.PI * turns * k / (n - 1); bool ridge = s % 3 == 0; var g = Plus(Lit(side, Math.Cos(w)), up, Math.Sin(w)); m.Corner(Plus(at[k], g, r * (ridge ? 1.10 : .84)), g, c, ridge ? 1.14 : dark + .12 * (s % 3)); }
                if (k > 0) for (int s = 0; s < S; s++) { int a = from + (k - 1) * S + s, b = from + (k - 1) * S + (s + 1) % S; m.Face(a, b, a + S); m.Face(b, b + S, a + S); }
            }
        }
        static List<double[]> Ring(double rx, double rz, double y, int n) { var at = new List<double[]>(); for (int k = 0; k <= n; k++) { double a = 2 * Math.PI * (k % n) / n; at.Add(C(rx * Math.Cos(a), y, rz * Math.Sin(a))); } return at; }
        // a handle over a vessel, from one side (−x) to the other
        static List<double[]> Arch(double reach, double y, double top, int n) { var at = new List<double[]>(); for (int k = 0; k <= n; k++) { double a = Math.PI * k / n; at.Add(C(-reach * Math.Sign(Math.Cos(a)) * Math.Pow(Math.Abs(Math.Cos(a)), .85), y + (top - y) * Math.Sin(a), 0)); } return at; }

        // a wall woven of withies: at(height 0..1, angle) is its surface; every withy goes over one stake and under the next
        static void Wicker(Sculpt m, Func<double, double, double[]> at, int rows, int cells, double bulge, double[] a, double[] b, int seed)
        {
            for (int j = 0; j < rows; j++) for (int i = 0; i < cells; i++)
                {
                    int from = m.Count, first = m.Tri.Count; double w0 = 2 * Math.PI * (i + .5 * (j % 2)) / cells; var c = Mix(a, b, Sculpt.Dice(j * 5 + i / 3, seed) * .8 + (j % 3 == 1 ? .2 : 0)); for (int s = 0; s < 3; s++) for (int t = 0; t < 3; t++) { double w = w0 + Math.PI * s / cells, d = bulge * (s == 1 ? (t == 1 ? 1 : .30) : (t == 1 ? .10 : -.40)); var g = C(Math.Cos(w), 0, Math.Sin(w)); m.Corner(Plus(at((j + t * .5) / rows, w), g, d), g, c, s == 1 && t == 1 ? 1.16 : s == 1 ? .82 : t == 1 ? .74 : .46); }
                    for (int s = 0; s < 2; s++) for (int t = 0; t < 2; t++) { int e = from + s * 3 + t; m.Face(e, e + 1, e + 3); m.Face(e + 1, e + 4, e + 3); } m.Light(from, first);
                }
        }
        static Func<double, double, double[]> Bowed(double r0, double r1, double y0, double y1, double belly = .05) => (t, w) => { double r = r0 + (r1 - r0) * t + belly * r1 * Math.Sin(Math.PI * t); return C(r * Math.Cos(w), y0 + (y1 - y0) * t, r * Math.Sin(w)); };
        static Func<double, double, double[]> Squared(double hx, double hz, double y0, double y1, double flare) => (t, w) => { double k = 1 - flare * (1 - t), c = Math.Cos(w), s = Math.Sin(w); return C(hx * k * Math.Sign(c) * Math.Pow(Math.Abs(c), .42), y0 + (y1 - y0) * t, hz * k * Math.Sign(s) * Math.Pow(Math.Abs(s), .42)); };
        // a woven basket, open: its wall, its inside, a plaited rim, a plaited handle (top: how high; 0: none)
        static void Basket(Sculpt m, Func<double, double, double[]> at, int rows, int cells, double[] a, double[] b, double rim, double reach, double top, double handle, int seed)
        {
            double wide = at(1, 0)[0], y1 = at(1, 0)[1], y0 = at(0, 0)[1]; Wicker(m, at, rows, cells, .030 * wide, a, b, seed); int A = cells * 2, from = m.Count, first = m.Tri.Count; double[] deep = Lit(b, .62), h = { 1, .72, .44, .20, .06 };
            for (int k = 0; k < 5; k++) for (int q = 0; q < A; q++) { double w = 2 * Math.PI * q / A; var p = at(h[k], w); m.Corner(C(p[0] * .955, p[1], p[2] * .955), C(-Math.Cos(w), .2, -Math.Sin(w)), deep, ((q + k) % 2 == 0 ? 1.15 : .72) * (1 - .10 * k)); } for (int k = 0; k < 4; k++) for (int q = 0; q < A; q++) { int e = from + k * A + q, f = from + k * A + (q + 1) % A; m.Face(e, f, e + A); m.Face(f, f + A, e + A); }
            foreach (int s in new[] { 1, -1 }) { int mid = m.Corner(C(0, s > 0 ? at(.06, 0)[1] : y0, 0), C(0, s, 0), deep, .8); for (int q = 0; q < A; q++) { double w = 2 * Math.PI * q / A; var p = at(s > 0 ? .06 : 0, w); m.Corner(C(p[0] * .96, p[1], p[2] * .96), C(0, s, 0), deep, q % 2 == 0 ? 1.1 : .7); } for (int q = 0; q < A; q++) m.Face(mid, mid + 1 + q, mid + 1 + (q + 1) % A); }
            if (rim > 0) { var ring = new List<double[]>(); const int N = 32; for (int k = 0; k <= N; k++) { double w = 2 * Math.PI * (k % N) / N; ring.Add(at(1, w)); } Rope(m, ring, rim, Mix(a, b, .55), 14); }
            if (top > 0) { var arch = Arch(reach, y1 - .006, top - handle, 16); arch.Insert(0, C(-wide * .97, y1 - .25 * (y1 - y0), 0)); arch.Add(C(wide * .97, y1 - .25 * (y1 - y0), 0)); Rope(m, arch, handle, Mix(a, b, .55), 9); }
        }

        // a coopered vessel, open: staves side by side (r: its radius by height 0..1), the inside, the floor at so high
        static void Staves(Sculpt m, Func<double, double> r, double y0, double y1, int n, double[] c, double thick, double floor, double[] inside, int seed)
        {
            for (int i = 0; i < n; i++) { int from = m.Count, first = m.Tri.Count; double tone = .84 + .32 * Sculpt.Dice(i, seed); for (int t = 0; t <= 4; t++) for (int s = 0; s <= 2; s++) { double h = t / 4.0, w = 2 * Math.PI * (i + s * .5) / n, q = r(h) * (s == 1 ? 1.004 : .982); m.Corner(C(q * Math.Cos(w), y0 + (y1 - y0) * h, q * Math.Sin(w)), C(Math.Cos(w), 0, Math.Sin(w)), c, tone * (s == 1 ? 1.06 : .52) * (t == 0 ? .8 : 1)); } for (int t = 0; t < 4; t++) for (int s = 0; s < 2; s++) { int e = from + t * 3 + s; m.Face(e, e + 1, e + 3); m.Face(e + 1, e + 4, e + 3); } m.Light(from, first); }
            double high = y1 - y0, f = (floor - y0) / high; double[,] row = { { 0, y0 }, { r(0) * .985, y0 }, { r(1) * .990, y1 }, { r(1) - thick, y1 }, { r(1) - thick, y1 }, { r((1 + f) / 2) - thick, (y1 + floor) / 2 }, { r(f) - thick, floor }, { r(f) - thick, floor }, { 0, floor } }; bool Seam(double w) => (int)Math.Round(w / (2 * Math.PI) * 2 * n) % 2 == 0;
            for (int part = 0; part < 2; part++) { int a = part == 0 ? 0 : 2, len = part == 0 ? 2 : 7; var cut = new double[len, 2]; for (int k = 0; k < len; k++) { cut[k, 0] = row[a + k, 0]; cut[k, 1] = row[a + k, 1]; } Turn(m, cut, 2 * n, (k, w) => part == 0 ? Lit(c, .6) : k < 2 ? Lit(c, Seam(w) ? .8 : 1.35) : Lit(inside, (Seam(w) ? .66 : 1) * (k < 4 ? 1 : .72))); }
        }
        // a band round it
        static void Hoop(Sculpt m, Func<double, double> r, double y0, double high, double y, double h, double e, double[] c, bool rivet = true)
        {
            double R(double q) => r(Math.Max(0, Math.Min(1, (q - y0) / high))); Turn(m, new[,] { { R(y - h) * .98, y - h }, { R(y - h) + e, y - h }, { R(y - h) + e, y - h }, { R(y) + e * 1.12, y }, { R(y + h) + e, y + h }, { R(y + h) + e, y + h }, { R(y + h) * .98, y + h } }, 28, (k, w) => Lit(c, k < 2 ? .7 : k == 4 ? 1.5 : k > 4 ? 1.9 : 1)); if (rivet) for (int k = -1; k <= 1; k += 2) Posed(m, C(k * .10 * R(y), y, Math.Sqrt(.99) * R(y) + e), C(0, 0, 1), null, q => Turn(q, new[,] { { h * .42, 0 }, { h * .36, h * .22 }, { 0, h * .30 } }, 7, (i, w) => Lit(c, 2.1)));
        }
        // a round of planks with grooves between them
        static void Planked(Sculpt m, double r, double y0, double y1, int n, double[] c, int seed, double bulge = 0)
        {
            double e = .10 * r / n, down = Math.Min(.35 * (y1 - y0), .05 * r); for (int j = 0; j < n; j++)
            {
                double a = -r + 2 * r * j / n, b = a + 2 * r / n, tone = .86 + .28 * Sculpt.Dice(j, seed); double[] x = { a, a + e, a + (b - a) * .3, (a + b) / 2, a + (b - a) * .7, b - e, b }; double Half(double q) => Math.Sqrt(Math.Max(0, r * r - q * q)); double Up(int i) => i == 0 || i == 6 ? down : 0; double Dome(double q, double z) => bulge * (1 - (q * q + z * z) / (r * r));
                foreach (int s in new[] { 1, -1 }) { int from = m.Count; for (int i = 0; i < 7; i++) for (int t = -1; t <= 1; t++) { double z = Half(x[i]) * t; m.Corner(C(x[i], s > 0 ? y1 - Up(i) + Dome(x[i], z) : y0 + Up(i), z), C(i == 0 ? -.6 : i == 6 ? .6 : 0, s, 0), c, tone * (i == 0 || i == 6 ? .45 : i == 3 ? 1.08 : 1) * (s > 0 ? 1 : .7)); } for (int i = 0; i < 6; i++) for (int t = 0; t < 2; t++) { int k = from + i * 3 + t; m.Face(k, k + 1, k + 3); m.Face(k + 1, k + 4, k + 3); } }
                foreach (int t in new[] { 1, -1 }) for (int i = 0; i < 6; i++) { int from = m.Count; for (int k = 0; k < 2; k++) for (int s = 0; s < 2; s++) { double q = x[i + k], z = Half(q) * t; m.Corner(C(q, s > 0 ? y1 - Up(i + k) : y0 + Up(i + k), z), C(q, 0, z + t * 1e-6), c, tone * (s > 0 ? 1.2 : .8)); } m.Face(from, from + 1, from + 2); m.Face(from + 1, from + 3, from + 2); }
            }
        }

        // a log from a to b with its bark in ridges and the rings of its years on both ends; bark(along, angle) may paint it otherwise
        internal static void Timber(Sculpt m, double[] a, double[] b, double r0, double r1, int seed, Func<double, double, double[]> bark = null, double rough = .05, int sides = 13, double[] wood = null)
        {
            var d = Sculpt.Less(b, a); double l = Math.Sqrt(Rounding.Dot(d, d)); wood = wood ?? SAPWOOD; double[] f = { 0, .30, .46, .64, .86, .90, 1 }; var row = new double[19, 2]; for (int k = 0; k < 7; k++) { row[k, 0] = r0 * f[k]; row[18 - k, 0] = r1 * f[k]; row[18 - k, 1] = l; } for (int k = 0; k < 5; k++) { row[7 + k, 0] = r0 + (r1 - r0) * k / 4; row[7 + k, 1] = l * k / 4; }
            int Side(double w) => (int)Math.Round(w / (2 * Math.PI) * sides) % sides; Posed(m, a, d, null, q => Turn(q, row, sides, (k, w) =>
            {
                if (k > 6 && k < 12) { double t = (k - 7) / 4.0; return Lit(bark == null ? BARKED : bark(t, w), (Side(w) % 2 == 0 ? .56 : 1.04) + .42 * Sculpt.Dice(Side(w) + 31 * k, seed + 1)); }
                int e = k < 7 ? k : 18 - k; var end = bark == null ? wood : Mix(wood, bark(k < 7 ? 0 : 1, w), bark(k < 7 ? 0 : 1, w)[0] < .05 ? .9 : 0); return e >= 5 ? Lit(BARKED, e == 5 ? .8 : 1.1) : Lit(end, e == 0 ? .62 : e == 1 ? .95 : e == 2 ? .70 : e == 3 ? 1.02 : 1.10);
            }, (k, w) => (k < 7 ? f[k] : k > 11 ? f[18 - k] : 1) < .95 ? 1 : 1 + rough * (2 * Sculpt.Dice(Side(w), seed + 2) - 1.2)));
        }

        // a tin pail, open: its foot, two swages, a rolled rim, the inside, ears and a wire handle with a wooden grip
        static void Pail(Sculpt m, double r0, double r1, double high, double[] c, double reach, double top, int seed)
        {
            double R(double t) => r0 + (r1 - r0) * t; double e = .035 * r1; double[,] row = { { 0, .0025 }, { r0 * .90, .0025 }, { r0 * .94, 0 }, { r0, 0 }, { r0, 0 }, { R(.06), high * .06 }, { R(.28), high * .28 }, { R(.32) + e, high * .32 }, { R(.36), high * .36 }, { R(.66), high * .66 }, { R(.70) + e, high * .70 }, { R(.74), high * .74 }, { R(.93), high * .93 }, { r1 + e * 1.1, high * .955 }, { r1 + e * 1.5, high * .985 }, { r1 + e * .4, high }, { r1 - e, high * .985 }, { r1 - e, high * .985 }, { R(.55) - e, high * .55 }, { r0 - e, high * .05 }, { r0 - e, high * .05 }, { 0, high * .05 } };
            Turn(m, row, 22, (k, w) => Lit(c, k < 4 ? .5 : k > 16 ? (k < 18 ? .72 : k == 18 ? .55 : .42) : k == 7 || k == 10 ? 1.42 : k == 14 || k == 15 ? 1.6 : k == 6 || k == 9 ? .74 : .88 + .30 * Sculpt.Dice(Math.Round(w * 1.6), seed + k / 3) + .10 * Math.Sin(w * 2 + 1)));
            if (top <= 0) return; foreach (int s in new[] { -1, 1 }) Beam(m, C(s * (R(.88) + .0015), high * .88, 0), C(.0018, .0070, .0055), Lit(c, .8), seed, 1); m.Stick(Arch(reach, high * .90, top - .0025, 14), Even(15, .0020), WROUGHT, t => 1.2, 5); Posed(m, C(-.020, top - .0045, 0), C(1, 0, 0), null, q => Turn(q, new[,] { { 0, 0 }, { .0040, 0 }, { .0040, 0 }, { .0052, .010 }, { .0052, .030 }, { .0040, .040 }, { .0040, .040 }, { 0, .040 } }, 9, (k, w) => Lit(HEARTWOOD, k < 3 || k > 5 ? .8 : 1.1)));
        }
        // what stands in a vessel: a level surface with a lighter rim
        static void Pool(Sculpt m, double r, double y, double[] c) => Turn(m, new[,] { { r, y + .0008 }, { r * .90, y }, { r * .55, y + .0004 }, { 0, y } }, 20, (k, w) => Lit(c, k == 0 ? 1.5 : k == 1 ? .92 : 1.06 + .12 * Math.Sin(w * 3 + k)));

        // a round wooden handle from a to b, thicker at its end (b), with a rounded butt
        static void Helve(Sculpt m, double[] a, double[] b, double r, double[] c, double butt = 1.35)
        {
            var d = Sculpt.Less(b, a); double l = Math.Sqrt(Rounding.Dot(d, d)); Posed(m, a, d, null, q => Turn(q, new[,] { { 0, 0 }, { r * .92, 0 }, { r, l * .02 }, { r * .92, l * .30 }, { r * .96, l * .62 }, { r * 1.10, l * .82 }, { r * butt, l * .945 }, { r * butt * .82, l * .985 }, { 0, l } }, 9, (k, w) => Lit(c, .86 + .34 * Sculpt.Dice(Math.Round(w * 1.43), 2003) - (k > 6 ? .12 : 0))));
        }
        // a cobble: a stone rounded by water
        static void Cobble(Sculpt m, double[] o, double rx, double ry, double rz, double[] c, int seed)
        {
            int from = m.Count, first = m.Tri.Count; const int A = 11, U = 7; for (int u = 0; u <= U; u++) for (int k = 0; k < A; k++) { double a = Math.PI * u / U, w = 2 * Math.PI * k / A; var d = C(Math.Sin(a) * Math.Cos(w), Math.Cos(a), Math.Sin(a) * Math.Sin(w)); double lump = 1 + .085 * Math.Sin(d[0] * 3.1 + seed) + .075 * Math.Sin(d[1] * 3.7 + seed * 1.7 + d[2] * 2.3) + .06 * Math.Sin(d[2] * 5 + seed * .7), light = .80 + .30 * d[1] + .16 * Math.Sin(d[0] * 7 + d[2] * 5 + seed); m.Corner(C(o[0] + d[0] * rx * lump, o[1] + d[1] * ry * lump, o[2] + d[2] * rz * lump), d, c, light); }
            for (int u = 0; u < U; u++) for (int k = 0; k < A; k++) { int a = from + u * A + k, b = from + u * A + (k + 1) % A; m.Face(a, b, a + A); m.Face(b, b + A, a + A); } m.Light(from, first);
        }
        // a ball of yarn: threads wound over each other this way and that
        static void Yarn(Sculpt m, double[] o, double r, double[] c, int seed, int turns = 11, int round = 16)
        {
            Orb(m, o, r * .90, r * .90, r * .90, y => Lit(c, .50), 12, 8); for (int k = 0; k < turns; k++)
            {
                double tilt = k * 2.39996 + seed, high = 1 - 2 * ((k / 3 * 3 + 1.5) / 12.0), q = Math.Sqrt(1 - high * high); var up = C(q * Math.Cos(k / 3 * 2.2 + seed), high, q * Math.Sin(k / 3 * 2.2 + seed)); double off = (k % 3 - 1) * .30, far = Math.Sqrt(1 - off * off); double[] x = Sculpt.Unit(Rounding.Cross(up, C(.3, .2, 1))), z = Rounding.Cross(x, up); var at = new List<double[]>(); for (int i = 0; i <= round; i++) { double a = 2 * Math.PI * i / round + tilt; at.Add(Plus(Plus(Plus(o, up, r * off * .91), x, r * .91 * far * Math.Cos(a)), z, r * .91 * far * Math.Sin(a))); }
                m.Stick(at, Even(round + 1, r * .108), c, t => .92 + .22 * (k % 3), 4);
            }
        }
        // an apple with its hollows, its stalk and a leaf
        static void Apple(Sculpt m, double[] o, double r, double[] red, double[] blush, int seed)
        {
            Posed(m, o, Sculpt.Unit(C(Sculpt.Dice(seed, 3) - .5, 1.6, Sculpt.Dice(seed, 5) - .5)), null, q => { Turn(q, new[,] { { 0, -.74 * r }, { .30 * r, -.92 * r }, { .70 * r, -.76 * r }, { .97 * r, -.18 * r }, { .97 * r, .28 * r }, { .70 * r, .78 * r }, { .32 * r, .86 * r }, { 0, .62 * r } }, 12, (k, w) => k == 7 ? Lit(blush, .55) : Mix(red, blush, (k > 4 || k < 2 ? .16 : 0) + .30 * Ease(.4, 1, Math.Sin(w + seed)))); q.Stick(new[] { C(0, .60 * r, 0), C(.04 * r, .86 * r, 0), C(.12 * r, 1.06 * r, 0) }, new[] { .055 * r, .05 * r, .07 * r }, DARKWOOD, t => 1, 5); Lock(q, C(.05 * r, .88 * r, 0), Sculpt.Unit(C(.5, .25, .8)), C(0, 1, 0), .62 * r, .20 * r, C(.13, .36, .045), 1, .1, true); });
        }
        // a heap of cloth in folds
        static void Rumple(Sculpt m, double[] o, double rx, double ry, double rz, double[] c, int seed) => Posed(m, o, C(0, 1, 0), null, q => Turn(q, new[,] { { rx, -.5 * ry }, { rx, 0 }, { rx * .90, .42 * ry }, { rx * .66, .78 * ry }, { rx * .34, .97 * ry }, { 0, ry } }, 26, (k, w) => Lit(c, .86 + .15 * Math.Sin(w * 5 + seed + k * .9) + .05 * k), (k, w) => 1 + .055 * Math.Sin(w * 5 + seed + k * .9) + .04 * Math.Sin(w * 3 - seed * 2 + k * 1.7) - .06, rz / rx));
        // the hair of a brush, from o along d: r0 to r1 wide, flat: how deep against its width
        static void Bristles(Sculpt m, double[] o, double[] d, double[] front, double r0, double r1, double l, double flat, double[] c, double[] tip) => Posed(m, o, d, front, q => Turn(q, new[,] { { r0, 0 }, { r0 * 1.02, l * .25 }, { (r0 + r1) / 2, l * .55 }, { r1, l * .90 }, { r1 * .80, l * .97 }, { 0, l * .93 } }, 26, (k, w) => Lit(k > 2 ? tip : k == 2 ? Mix(c, tip, .4) : c, (int)Math.Round(w / (2 * Math.PI) * 26) % 2 == 0 ? 1.12 : .66), (k, w) => k > 2 && (int)Math.Round(w / (2 * Math.PI) * 26) % 2 == 0 ? 1 : k > 2 ? .90 : 1, flat));

        // ---- baskets
        static void AppleBasket(Sculpt m) => Basket(m, Bowed(.0445, .0535, -.030, .030), 5, 14, WITHY, WITHYDARK, .0040, .0540, .0840, .0036, 2011);
        static void BerryBasket(Sculpt m) => Basket(m, Bowed(.0425, .0550, 0, .066), 6, 14, C(.56, .315, .105), WITHYDARK, .0052, .0540, .1210, .0042, 2013);
        static void PotatoBasket(Sculpt m) => Basket(m, Bowed(.0650, .0840, 0, .100, .07), 7, 16, WITHY, WITHYDARK, .0068, .0800, .1820, .0056, 2015);
        static void HerbBasket(Sculpt m) => Basket(m, Bowed(.0475, .0595, 0, .075), 6, 14, C(.52, .30, .100), C(.34, .180, .055), .0044, .0590, .1360, .0040, 2017);
        static void FishBasket(Sculpt m) => Basket(m, Bowed(.0590, .0755, 0, .085), 6, 16, C(.36, .215, .080), C(.21, .115, .038), .0062, 0, 0, 0, 2019);
        static void SowerBasket(Sculpt m)
        {
            Basket(m, Bowed(.0400, .0495, -.030, .030), 5, 14, WITHY, WITHYDARK, .0052, 0, 0, 0, 2021); double[] corn = C(.80, .64, .235); Turn(m, new[,] { { .0455, .0200 }, { .0400, .0260 }, { .0240, .0300 }, { 0, .0315 } }, 16, (k, w) => Lit(corn, .82 + .3 * Sculpt.Dice(Math.Round(w * 5), k))); for (int k = 0; k < 26; k++) { double a = k * 2.39996, r = .0385 * Math.Sqrt((k + .5) / 26); Ball(m, r * Math.Cos(a), .0310 - 3.2 * r * r, r * Math.Sin(a), .0036, .0020, .0024, Lit(corn, .85 + .4 * Sculpt.Dice(k, 2023))); }
            double[] belt = C(.150, .080, .034); m.Stick(new[] { C(-.0490, .018, 0), C(-.0750, .012, 0), C(-.0985, .0135, 0) }, new[] { .0028, .0028, .0028 }, belt, t => 1, 6); m.Stick(new[] { C(-.0985, .0135, 0), C(-.0640, .078, 0), C(-.0300, .136, 0), C(.0010, .1870, 0) }, Even(4, .0030), belt, t => 1 + .15 * t, 6); Orb(m, C(-.0480, .018, 0), .0040, .0060, .0060, y => BURNISH, 9, 6);
        }
        static void PicnicBasket(Sculpt m)
        {
            Basket(m, Bowed(.0580, .0750, 0, .085), 7, 16, WITHY, WITHYDARK, .0058, .0730, .1590, .0050, 2025); double[] cloth = C(.92, .86, .72), red = C(.70, .045, .035);
            Sail(m, 30, 7, (s, t) => { double a = 2 * Math.PI * s, r = .0220 + .0590 * t; return C(r * Math.Cos(a), (t < .74 ? .0700 + .0200 * Ease(.1, .74, t) : .0900 - .085 * (t - .74) * (1 + .5 * Math.Sin(a * 4))) + .0016 * Math.Sin(a * 9 + 2), r * Math.Sin(a)); }, (s, t) => .0006, (s, t, up) => t > .80 && t < .92 ? red : Lit(cloth, .92 + .10 * Math.Sin(s * 2 * Math.PI * 9 + 2))); Pool(m, .030, .0690, Lit(cloth, .8));
            Apple(m, C(.0250, .0850, .0100), .0215, C(.66, .045, .028), C(.80, .42, .10), 5); Apple(m, C(-.0200, .0840, -.0180), .0200, C(.36, .56, .060), C(.62, .70, .16), 11); Posed(m, C(-.0170, .0790, .0260), C(1, .16, .25), null, q => Turn(q, new[,] { { 0, -.026 }, { .0080, -.024 }, { .0125, -.014 }, { .0135, .000 }, { .0125, .014 }, { .0080, .024 }, { 0, .026 } }, 11, (k, w) => Lit(k % 2 == 1 ? C(.62, .33, .095) : C(.80, .52, .20), 1)));
        }
        static void LinenBasket(Sculpt m, bool blue)
        {
            Basket(m, Bowed(.0800, .1000, 0, .100, .03), 7, 18, C(.52, .295, .105), C(.35, .185, .060), .0090, 0, 0, 0, blue ? 2027 : 2029); foreach (int s in new[] { -1, 1 }) { var at = new List<double[]>(); for (int k = 0; k <= 8; k++) { double a = Math.PI * k / 8; at.Add(C(s * (.0980 + .0110 * Math.Sin(a)), .0980 + .0140 * Math.Sin(a), .0300 * Math.Cos(a))); } Rope(m, at, .0036, WITHYDARK, 6); }
            Rumple(m, C(.0180, .0820, 0), .0720, .0500, .0670, C(.90, .87, .80), 3); if (blue) Rumple(m, C(-.0400, .0950, .0300), .0430, .0370, .0420, C(.52, .68, .82), 8); else Rumple(m, C(-.0380, .0880, -.0260), .0400, .0340, .0380, C(.86, .74, .66), 8);
        }
        static void TwineBasket(Sculpt m) { Basket(m, Squared(.0490, .0365, 0, .060, .10), 5, 16, C(.40, .235, .085), C(.24, .130, .046), .0040, 0, 0, 0, 2031); Yarn(m, C(.0150, .0700, 0), .0260, C(.66, .55, .33), 1, 8, 12); Yarn(m, C(-.0250, .0660, .0100), .0205, C(.55, .44, .25), 4, 5, 12); Yarn(m, C(-.0230, .0590, -.0160), .0150, C(.70, .60, .40), 7, 3, 12); }
        static void ShellBasket(Sculpt m) => Basket(m, Squared(.0445, .0345, 0, .065, .12), 6, 18, C(.42, .245, .090), C(.25, .135, .048), .0036, .0390, .1050, .0036, 2033);

        // ---- pails, tubs and barrels
        static void CrayfishPail(Sculpt m) { Pail(m, .0400, .0505, .0840, C(.30, .33, .355), .0510, .1350, 2041); Pool(m, .0460, .0720, C(.035, .070, .072)); }
        static void MilkPail(Sculpt m) => Pail(m, .0450, .0540, .0820, C(.54, .565, .60), .0530, .1350, 2043);
        static void WaterPail(Sculpt m) => Pail(m, .0420, .0550, .0890, C(.36, .39, .42), .0560, .1470, 2045);
        static void LimePail(Sculpt m)
        {
            Pail(m, .0420, .0490, .0750, C(.30, .32, .34), .0480, .1240, 2047); double[] lime = C(.93, .92, .88); Turn(m, new[,] { { .0450, .0655 }, { .0380, .0660 }, { .0200, .0668 }, { 0, .0650 } }, 18, (k, w) => Lit(lime, .94 + .08 * Math.Sin(w * 2 + k * 2)));
            for (int k = 0; k < 9; k++) { double a = k * 2.39996, h = .020 + .030 * Sculpt.Dice(k, 2049), r = .0525 - .10 * (.075 - (.0745 - h)) * .9; var g = C(Math.Cos(a), 0, Math.Sin(a)); m.Stick(new[] { C(g[0] * .0508, .0745, g[2] * .0508), C(g[0] * (r + .0010), .0745 - h * .6, g[2] * (r + .0010)), C(g[0] * (r - .0002), .0745 - h, g[2] * (r - .0002)) }, new[] { .0042, .0026, .0034 }, lime, t => 1, 6); }
        }
        static void SoapBucket(Sculpt m)
        {
            double R(double t) => .0440 + .0110 * t; Staves(m, R, 0, .100, 13, C(.40, .215, .080), .0050, .012, C(.24, .13, .050), 2051); Hoop(m, R, 0, .100, .022, .0055, .0022, WROUGHT); Hoop(m, R, 0, .100, .080, .0055, .0022, WROUGHT); Pool(m, .0485, .0850, C(.66, .80, .86));
            for (int k = 0; k < 15; k++) { double a = k * 2.39996, r = .0420 * Math.Sqrt((k + .5) / 15), q = .0055 + .0055 * Sculpt.Dice(k, 2053); Orb(m, C(r * Math.Cos(a), .0850, r * Math.Sin(a)), q, q * .8, q, y => Lit(C(.88, .95, .98), .92 + .08 * y), 8, 5); } foreach (int s in new[] { -1, 1 }) Beam(m, C(s * .0550, .0960, 0), C(.0022, .0110, .0070), WROUGHT, 1, 1); m.Stick(Arch(.0550, .100, .1540, 14), Even(15, .0026), WROUGHT, t => 1.3, 6);
        }
        static void Yoke(Sculpt m)
        {
            var at = new List<double[]>(); var w = new List<double>(); for (int k = 0; k <= 14; k++) { double t = k / 14.0 * 2 - 1; at.Add(C(.2780 * t, .3085 - .0100 * t * t - .0050 * Math.Pow(Math.Abs(t), 6), -.0085)); w.Add(.0066 + .0046 * Math.Exp(-t * t * 9) - .0010 * Math.Abs(t)); } m.Stick(at, w, C(.40, .185, .066), t => 1 - .12 * Math.Cos(t * 40), 9); foreach (int s in new[] { -1, 1 })
            {
                foreach (int q in new[] { -1, 1 }) m.Stick(new[] { C(.2700 * s, .2960, -.010), C(.2700 * s + .0120 * q, .2500, -.010), C(.2700 * s + .0440 * q, .1560, -.010) }, Even(3, .0020), C(.30, .20, .105), t => 1, 5); Ball(m, .2700 * s, .3010, -.0090, .0060, .0100, .0100, C(.30, .20, .105)); Placed(m, q => Pail(q, .0420, .0490, .0750, C(.33, .355, .385), 0, 0, 2055 + s), 1, .2700 * s, .0825, -.010);
            }
        }
        static void HoneyTub(Sculpt m)
        {
            double R(double t) => .0360 + .0060 * t; Staves(m, R, 0, .070, 12, C(.42, .200, .070), .0045, .010, C(.26, .13, .045), 2061); foreach (double y in new[] { .015, .055 }) { double h = y; Posed(m, C(0, 0, 0), C(0, 1, 0), null, q => { for (int k = -1; k <= 1; k++) Rope(q, Ring(R(h / .07) + .0012, R(h / .07) + .0012, h + k * .0030, 26), .0017, C(.30, .185, .080), 20); }); } Turn(m, new[,] { { .0375, .0585 }, { .0340, .0560 }, { .0150, .0575 }, { 0, .0560 } }, 18, (k, w) => Lit(C(.80, .38, .020), 1.1 - .1 * k + .08 * Math.Sin(w * 2)));
        }
        static void RainBarrel(Sculpt m) { double R(double t) => .1000 + .0085 * t + .0035 * Math.Sin(Math.PI * t); Staves(m, R, 0, .2100, 18, C(.32, .140, .048), .0085, .020, C(.130, .070, .030), 2065); foreach (double y in new[] { .022, .062, .150, .190 }) Hoop(m, R, 0, .2100, y, .0065, .0022, C(.055, .057, .065)); }
        static void Churn(Sculpt m) { double R(double t) => .0690 - .0130 * t; Staves(m, R, 0, .2400, 13, C(.42, .225, .082), .0060, .020, C(.23, .13, .050), 2067); foreach (double y in new[] { .024, .060, .205 }) Hoop(m, R, 0, .2400, y, .0065, .0022, C(.160, .095, .045), false); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(s * .0570, .190, 0), C(s * .0655, .184, 0), C(s * .0680, .160, 0), C(s * .0640, .136, 0), C(s * .0600, .130, 0) }, Even(5, .0044), HEARTWOOD, t => 1, 7); }
        static void ChurnLid(Sculpt m) { Planked(m, .0605, -.0060, .0040, 4, C(.40, .215, .080), 2069); Turn(m, new[,] { { .0240, .0030 }, { .0240, .0085 }, { .0240, .0085 }, { .0215, .0105 }, { .0100, .0105 }, { .0100, .0105 }, { .0100, .0040 } }, 16, (k, w) => Lit(HEARTWOOD, k < 2 ? .85 : k < 5 ? 1.15 : .4)); }
        static void ChurnDash(Sculpt m) { Helve(m, C(0, .1300, 0), C(0, -.1000, 0), .0072, C(.68, .47, .23), 1); Turn(m, new[,] { { 0, .1180 }, { .0090, .1180 }, { .0165, .1290 }, { .0190, .1400 }, { .0165, .1520 }, { .0080, .1605 }, { 0, .1620 } }, 13, (k, w) => Lit(C(.56, .335, .145), k == 3 ? 1.2 : 1)); }
        static void ButterStump(Sculpt m)
        {
            Timber(m, C(0, 0, 0), C(0, .1300, 0), .0650, .0560, 2071, null, .06, 16); for (int k = 0; k < 6; k++) { double a = k * 1.047 + .3 * Sculpt.Dice(k, 2073); m.Stick(new[] { C(.0480 * Math.Cos(a), .034, .0480 * Math.Sin(a)), C(.0600 * Math.Cos(a), .012, .0600 * Math.Sin(a)), C(.0640 * Math.Cos(a + .1), .0030, .0640 * Math.Sin(a + .1)) }, new[] { .0100, .0095, .0035 }, BARKED, t => .9, 7); }
            Turn(m, new[,] { { 0, .1305 }, { .0300, .1305 }, { .0330, .1340 }, { .0480, .1480 }, { .0525, .1630 }, { .0510, .1665 }, { .0480, .1650 }, { .0420, .1590 }, { .0300, .1570 }, { 0, .1565 } }, 22, (k, w) => Lit(PINEWOOD, (k < 4 ? .85 : k < 7 ? 1.25 : .82) + .08 * Math.Sin(w * 2 + 9 * .1 * k)));
        }
        static void BarrelLid(Sculpt m) { Planked(m, .0780, -.0050, .0050, 5, C(.46, .245, .092), 2075); }
        static void Stave(Sculpt m) { double[] c = C(1, 1, 1); Plate(m, 4, 8, (s, t) => { double x = s * 2 - 1, w = .0190 + .0040 * Math.Sin(Math.PI * t); return C(x * w, .2 * t, .0040 * (1 - x * x) - .0020 + .0030 * Math.Sin(Math.PI * t) - .0015); }, (s, t) => .0032, (s, t, up) => Lit(c, up == 0 ? .70 : (s < .02 || s > .98 ? .70 : .90 + .10 * Math.Sin(s * 19)) * (t < .02 || t > .98 ? .85 : 1))); }
        static void LooseHoop(Sculpt m) { Turn(m, new[,] { { .0890, -.0065 }, { .0925, -.0065 }, { .0925, -.0065 }, { .0940, 0 }, { .0925, .0065 }, { .0925, .0065 }, { .0890, .0065 }, { .0890, .0065 }, { .0890, -.0065 } }, 36, (k, w) => Lit(WROUGHT, k < 2 ? .7 : k == 3 ? 1.0 : k > 3 && k < 7 ? 1.9 : .8)); foreach (int s in new[] { -1, 1 }) Orb(m, C(s * .0060, 0, .0940), .0022, .0022, .0014, y => BURNISH, 8, 5); }

        // ---- to sit on
        static void SplayLeg(Sculpt m, double[] top, double[] foot, double r, double[] c) => Posed(m, foot, Sculpt.Less(top, foot), null, q => { var d = Sculpt.Less(top, foot); double l = Math.Sqrt(Rounding.Dot(d, d)); Turn(q, new[,] { { 0, 0 }, { r * .86, 0 }, { r * .86, 0 }, { r * .92, l * .06 }, { r * 1.16, l * .34 }, { r * .80, l * .46 }, { r * 1.10, l * .58 }, { r * .90, l } }, 9, (k, w) => Lit(c, k < 3 ? .7 : k == 4 || k == 6 ? 1.25 : .92)); });
        static void MilkStool(Sculpt m)
        {
            foreach (var p in new[] { C(.040, 0, .030), C(-.040, 0, .030), C(0, 0, -.035) }) SplayLeg(m, C(p[0] * .80, .0840, p[2] * .80), C(p[0] * 1.10, 0, p[2] * 1.10), .0082, C(.24, .120, .046)); double[] c = C(.34, .180, .066);
            Turn(m, new[,] { { 0, .0800 }, { .0540, .0800 }, { .0585, .0830 }, { .0600, .0900 }, { .0590, .0965 }, { .0560, .1000 }, { .0400, .0985 }, { .0210, .0970 }, { 0, .0965 } }, 24, (k, w) => Lit(c, k < 2 ? .6 : k == 4 || k == 5 ? 1.35 : (k == 7 ? .92 : 1.05) + .08 * Math.Sin(w * 2 + 1)), null, .84);
        }
        static void PlankStool(Sculpt m, bool cushion)
        {
            double[] c = C(.36, .190, .068), leg = C(.24, .125, .048); foreach (int s in new[] { -1, 1 }) { foreach (int t in new[] { -1, 1 }) SplayLeg(m, C(.0480 * s, .0920, .0480 * t), C(.0590 * s, 0, .0590 * t), .0088, leg); Posed(m, C(-.0540, .0330, .0540 * s), C(1, 0, 0), null, q => Turn(q, new[,] { { 0, 0 }, { .0040, 0 }, { .0052, .054 }, { .0040, .108 }, { 0, .108 } }, 7, (k, w) => Lit(leg, 1.15))); }
            double top = cushion ? .1010 : .1110; for (int k = 0; k < 3; k++) Beam(m, C(0, (.0880 + top) / 2, (k - 1) * .0502), C(.0750, (top - .0880) / 2, .0247), Lit(c, .92 + .12 * Sculpt.Dice(k, 2081)), 2083 + k, 3, .35); foreach (int s in new[] { -1, 1 }) Beam(m, C(.0480 * s, .0850, 0), C(.0080, .0050, .0660), leg, 2087, 1);
            if (!cushion) { foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 3; k++) Orb(m, C(.0480 * s, .1112, (k - 1) * .0502), .0026, .0008, .0026, y => WROUGHT, 8, 4); return; }
            double[] a = C(.62, .10, .075), b = C(.86, .70, .46), d = C(.24, .36, .46); Turn(m, new[,] { { .0560, .1005 }, { .0660, .1035 }, { .0650, .1075 }, { .0560, .1105 }, { .0450, .1112 }, { .0330, .1110 }, { .0200, .1100 }, { 0, .1085 } }, 30, (k, w) => Lit(k < 3 ? a : k == 4 ? d : b, .88 + .16 * ((int)Math.Round(w / (2 * Math.PI) * 30) % 2)));
        }
        static void ParkBench(Sculpt m)
        {
            double[] c = C(.38, .180, .060), leg = C(.25, .115, .042); for (int k = 0; k < 2; k++) Beam(m, C(0, .1010, (k * 2 - 1) * .0378), C(.4200, .0140, .0366), Lit(c, k == 0 ? .94 : 1.06), 2091 + k, 3, .30); foreach (int s in new[] { -1, 1 })
            {
                Plate(m, 6, 4, (p, t) => { double z = p * 2 - 1, y = .0880 * t, cut = t < .5 ? .0260 * (1 - Math.Min(1, Math.Abs(z) / .42)) * (1 - 2 * t) * 1.2 : 0; return C(s * (.3400 - .0200 * t), y + cut, z * (.0640 - .0100 * t)); }, (p, t) => .0110, (p, t, up) => Lit(leg, up == 0 ? 1.3 : .92 + .14 * Math.Sin(p * 14))); foreach (int q in new[] { -1, 1 }) Orb(m, C(s * .3200, .1152, .0378 * q), .0050, .0012, .0050, y => WROUGHT, 9, 4);
            }
            Beam(m, C(0, .0480, 0), C(.3300, .0110, .0090), leg, 2095, 2);
        }
        static void ChoppingBlock(Sculpt m)
        {
            double[] c = C(.68, .46, .22); Turn(m, new[,] { { 0, 0 }, { .0790, 0 }, { .0790, 0 }, { .0800, .012 }, { .0740, .030 }, { .0710, .055 }, { .0700, .086 }, { .0700, .086 }, { .0660, .0905 }, { .0610, .0915 }, { .0490, .0912 }, { .0460, .0917 }, { .0330, .0913 }, { .0300, .0918 }, { .0160, .0914 }, { 0, .0918 } }, 20, (k, w) => { int q = (int)Math.Round(w / (2 * Math.PI) * 20) % 20; return k < 7 ? Lit(BARKED, (q % 2 == 0 ? .54 : 1.04) + .40 * Sculpt.Dice(q + 31 * k, 2101)) : k < 9 ? Lit(BARKED, 1.2) : Lit(c, k % 2 == 1 ? 1.06 : .72); }, (k, w) => k < 8 ? 1 + .045 * Math.Sin(w * 5 + 1) * (k < 4 ? 1.7 : 1) : 1);
            for (int k = 0; k < 7; k++) { double a = k * 1.31, r = .010 + .034 * Sculpt.Dice(k, 2103), t = a * 1.7, l = .010 + .010 * Sculpt.Dice(k, 2105); m.Stick(new[] { C(r * Math.Cos(a) - l * Math.Cos(t), .0918, r * Math.Sin(a) - l * Math.Sin(t)), C(r * Math.Cos(a) + l * Math.Cos(t), .0918, r * Math.Sin(a) + l * Math.Sin(t)) }, Even(2, .0009), C(.24, .125, .048), x => 1, 4); }
        }
        static void SeatLog(Sculpt m)
        {
            Timber(m, C(-.1190, .0400, 0), C(.1210, .0400, 0), .0460, .0440, 2107, null, .06, 16, C(.66, .44, .21)); Timber(m, C(.0350, .0640, .0260), C(.0440, .0850, .0400), .0085, .0065, 2109, null, .04, 8); for (int k = 0; k < 9; k++) { double a = .5 + 1.5 * Sculpt.Dice(k, 2111), x = -.10 + .17 * Sculpt.Dice(k, 2113); Orb(m, C(x, .0400 + .0445 * Math.Sin(a), .0445 * Math.Cos(a) * (k % 2 == 0 ? 1 : -1)), .0130, .0035, .0100, y => C(.105, .215, .035), 9, 5); }
        }

        // ---- logs and sticks
        static void FireLog(Sculpt m) => Timber(m, C(0, -.0385, 0), C(0, .0385, 0), .0455, .0445, 2121, null, .05, 16);
        static void SplitLog(Sculpt m)
        {
            const int A = 8; double R(int k) => .0450 * (1 + .05 * (2 * Sculpt.Dice(k, 2123) - 1.2)); int from = m.Count, first = m.Tri.Count; for (int y = 0; y < 3; y++) for (int k = 0; k <= A; k++) { double w = -Math.PI / 2 + Math.PI * k / A; m.Corner(C(R(k) * Math.Cos(w), .0375 * (y - 1), R(k) * Math.Sin(w)), C(Math.Cos(w), 0, Math.Sin(w)), BARKED, (k % 2 == 0 ? .56 : 1.04) + .42 * Sculpt.Dice(k + 31 * y, 2121)); } for (int y = 0; y < 2; y++) for (int k = 0; k < A; k++) { int e = from + y * (A + 1) + k; m.Face(e, e + 1, e + A + 1); m.Face(e + 1, e + A + 2, e + A + 1); } m.Light(from, first);
            foreach (int s in new[] { -1, 1 }) { double[] f = { 0, .30, .46, .64, .86, .90, 1 }; int at = m.Count; for (int i = 0; i < 7; i++) for (int k = 0; k <= A; k++) { double w = -Math.PI / 2 + Math.PI * k / A, r = f[i] < .95 ? .0445 * f[i] : R(k); m.Corner(C(r * Math.Cos(w), .0375 * s, r * Math.Sin(w)), C(0, s, 0), i >= 5 ? BARKED : SAPWOOD, i >= 5 ? .95 : i == 0 ? .62 : i % 2 == 1 ? 1.0 : .72); } for (int i = 0; i < 6; i++) for (int k = 0; k < A; k++) { int e = at + i * (A + 1) + k; m.Face(e, e + 1, e + A + 1); m.Face(e + 1, e + A + 2, e + A + 1); } }
            int flat = m.Count; for (int k = 0; k <= 8; k++) for (int y = 0; y < 2; y++) m.Corner(C(k % 2 == 0 ? 0 : -.0014, .0375 * (y * 2 - 1), .0440 * (k / 4.0 - 1)), C(-1, 0, 0), C(.82, .62, .35), k == 0 || k == 8 ? .5 : .84 + .24 * Sculpt.Dice(k, 2125)); for (int k = 0; k < 8; k++) { int e = flat + k * 2; m.Face(e, e + 1, e + 2); m.Face(e + 1, e + 3, e + 2); }
        }
        static void SawLog(Sculpt m) { Timber(m, C(-.5020, 0, 0), C(.5020, 0, 0), .0490, .0465, 2127, (t, w) => Lit(C(.215, .118, .055), 1 + .25 * Math.Sin(t * 40 + w * 3)), .06, 16); foreach (var k in new[] { C(-.30, 1, .3), C(.14, .6, -1), C(.33, .8, .7) }) { var g = Sculpt.Unit(C(0, k[1], k[2])); Timber(m, C(k[0], g[1] * .040, g[2] * .040), C(k[0] + .004, g[1] * .053, g[2] * .053), .0130, .0095, 2129, null, .04, 9); } }
        static void SawnBlock(Sculpt m) => Timber(m, C(-.1000, 0, 0), C(.1000, 0, 0), .0480, .0475, 2131, (t, w) => C(.215, .118, .055), .06, 16);
        static double[] Burnt(double t, double w) => Mix(BARKED, CHARRED, Ease(.28, .10, Math.Abs(t - .55)) + (t < .02 || t > .98 ? .6 : 0));
        static void SoupLogs(Sculpt m) { Timber(m, C(-.0920, .0200, .0390), C(.0920, .0200, -.0390), .0155, .0150, 2133, Burnt, .06, 10); Timber(m, C(-.0820, .0400, -.0570), C(.0820, .0400, .0570), .0155, .0145, 2135, Burnt, .06, 10); for (int k = 0; k < 7; k++) { double a = k * 2.39996, r = .012 + .030 * Sculpt.Dice(k, 2137); Orb(m, C(r * Math.Cos(a), .0060, r * Math.Sin(a)), .0085, .0060, .0075, y => k % 3 == 0 ? C(.80, .20, .020) : CHARRED, 7, 5); } }
        static void Faggot(Sculpt m)
        {
            for (int k = 0; k < 11; k++) { double a = k * 2.39996, r = .0265 * Math.Sqrt(k / 10.0), y = r * Math.Sin(a), z = r * Math.Cos(a), l = .245 + .045 * Sculpt.Dice(k, 2141), sway = .006 * (Sculpt.Dice(k, 2143) - .5); var c = Mix(C(.30, .18, .085), C(.19, .105, .050), Sculpt.Dice(k, 2145)); m.Stick(new[] { C(-l, y * 1.25, z * 1.25), C(-l * .45, y + sway, z), C(l * .10, y, z + sway), C(l * .5, y - sway, z), C(l, y * 1.3, z * 1.3) }, new[] { .0085, .0098, .0098, .0092, .0062 }, c, t => .9 + .2 * Math.Sin(t * 9 + k), 6); if (k % 3 == 1) m.Stick(new[] { C(l * .55, y, z), C(l * .55 + .030, y + .018, z + .012), C(l * .55 + .062, y + .026, z + .012) }, new[] { .0050, .0040, .0022 }, c, t => 1, 5); }
            foreach (int s in new[] { -1, 1 }) for (int k = -1; k <= 1; k++) { var at = new List<double[]>(); for (int i = 0; i <= 18; i++) { double a = 2 * Math.PI * (i % 18) / 18; at.Add(C(.1300 * s + k * .0068, .0365 * Math.Sin(a), .0365 * Math.Cos(a))); } Rope(m, at, .0034, C(.68, .52, .22), 14); }
        }

        // ---- tools
        static void SplittingAxe(Sculpt m)
        {
            Posed(m, C(0, 0, .3250), C(0, 0, -1), C(0, 1, 0), q => Turn(q, new[,] { { 0, 0 }, { .0066, 0 }, { .0068, .05 }, { .0058, .12 }, { .0056, .22 }, { .0062, .30 }, { .0084, .348 }, { .0074, .360 }, { 0, .3650 } }, 9, (k, w) => Lit(C(.46, .275, .115), .86 + .30 * Sculpt.Dice(Math.Round(w * 1.43), 2151)), null, 1.35));
            double Wide(double t) => t < .5 ? .0580 - .0260 * Ease(0, .5, t) : .0320 + .0040 * Ease(.5, 1, t); Plate(m, 6, 8, (s, t) => { double x = s * 2 - 1; return C(0, -.0440 + .0630 * t - .0045 * (1 - x * x) * (1 - t) * (t < .3 ? 1 : 0), .3000 + x * Wide(t) / 2); }, (s, t) => .0006 + .0108 * Ease(0, .72, t), (s, t, up) => t < .16 ? KEEN : t < .30 ? BURNISH : Lit(WROUGHT, 1.2 + .5 * Math.Sin(t * 6 + s * 3) * (up == 0 ? .3 : 1))); Beam(m, C(0, 0, .3255), C(.0016, .0052, .0020), PINEWOOD, 3, 1);
        }
        // a wooden mallet: its head across its handle, turned, two iron rings
        static void Mallet(Sculpt m, double[] c, double[] ring)
        {
            Helve(m, C(0, .1450, 0), C(0, 0, 0), .0064, C(.38, .215, .090)); Posed(m, C(-.0300, .1300, 0), C(1, 0, 0), null, q => { Turn(q, new[,] { { 0, 0 }, { .0172, 0 }, { .0172, 0 }, { .0194, .0030 }, { .0206, .0180 }, { .0206, .0420 }, { .0194, .0570 }, { .0172, .0600 }, { .0172, .0600 }, { 0, .0600 } }, 15, (k, w) => Lit(c, k < 2 || k > 7 ? 1.5 : .84 + .4 * Sculpt.Dice(Math.Round(w * 2.4), 2155))); foreach (double y in new[] { .0100, .0500 }) Turn(q, new[,] { { .0190, y - .0032 }, { .0212, y - .0030 }, { .0214, y }, { .0212, y + .0030 }, { .0190, y + .0032 } }, 18, (k, w) => Lit(ring, k == 2 ? 1.4 : 1)); });
        }
        static void Hammer(Sculpt m)
        {
            Helve(m, C(0, 0, .1180), C(0, 0, 0), .0060, C(.40, .225, .092)); double[] c = C(.125, .135, .150); Posed(m, C(-.0040, 0, .1100), C(1, 0, 0), null, q => Turn(q, new[,] { { 0, 0 }, { .0090, 0 }, { .0098, .0040 }, { .0090, .0080 }, { .0070, .0110 }, { .0075, .0140 }, { .0108, .0160 }, { .0112, .0225 }, { .0112, .0225 }, { .0095, .0245 }, { 0, .0248 } }, 12, (k, w) => k > 7 ? BURNISH : Lit(c, k == 6 || k == 2 ? 1.5 : 1)));
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(-.0010, 0, .1100 + .0030 * s), C(-.0100, .0005, .1100 + .0050 * s), C(-.0170, -.0030, .1100 + .0070 * s), C(-.0205, -.0090, .1100 + .0080 * s) }, new[] { .0068, .0054, .0038, .0012 }, c, t => 1 + .9 * t, 7);
        }
        static void LimeBrush(Sculpt m) { Helve(m, C(0, 0, -.1560), C(0, 0, 0), .0058, C(.42, .235, .090)); Beam(m, C(0, 0, -.1540), C(.0190, .0105, .0070), C(.34, .185, .070), 2161, 2); Bristles(m, C(0, 0, -.1590), C(0, 0, -1), C(0, 1, 0), .0180, .0205, .0290, .72, C(.74, .60, .36), C(.94, .93, .89)); }
        static void TarBrush(Sculpt m) { Helve(m, C(0, 0, .2480), C(0, 0, 0), .0058, C(.32, .180, .074)); Turn3(m, C(0, 0, .2420), .0130, .0140, C(.20, .105, .044)); Bristles(m, C(0, 0, .2540), C(0, 0, 1), null, .0130, .0175, .0410, 1, C(.060, .044, .034), C(.012, .011, .012)); }
        // a short collar round a handle that runs along z
        static void Turn3(Sculpt m, double[] o, double r, double l, double[] c) => Posed(m, o, C(0, 0, 1), null, q => Turn(q, new[,] { { 0, 0 }, { r * .86, 0 }, { r, l * .2 }, { r, l * .8 }, { r * .86, l }, { 0, l } }, 13, (k, w) => Lit(c, k == 2 ? 1.25 : 1)));
        static void WashPaddle(Sculpt m) { Helve(m, C(0, 0, -.1620), C(0, 0, 0), .0098, C(.36, .190, .076), 1.15); double[] c = C(.46, .245, .100); Plate(m, 6, 9, (s, t) => { double x = s * 2 - 1, w = t < .25 ? .0100 + .0150 * Ease(0, .25, t) : .0250 - .0100 * Ease(.80, 1, t); return C(x * w, 0, -.1450 - .1380 * t - .0060 * (1 - x * x) * Ease(.7, 1, t)); }, (s, t) => .0095 - .0035 * t, (s, t, up) => Lit(Mix(c, C(.25, .135, .058), Ease(.35, .75, t)), up == 0 ? 1.3 : .90 + .18 * Math.Sin(s * 17))); }
        static void Grip2(Sculpt m) => Posed(m, C(-.0400, .4000, 0), C(1, 0, 0), null, q => Turn(q, new[,] { { 0, 0 }, { .0062, 0 }, { .0086, .0050 }, { .0080, .0200 }, { .0094, .0400 }, { .0080, .0600 }, { .0086, .0750 }, { .0062, .0800 }, { 0, .0800 } }, 10, (k, w) => Lit(C(.34, .180, .066), .9 + .25 * Sculpt.Dice(Math.Round(w * 1.6), 2165))));
        static void Spade(Sculpt m)
        {
            Plate(m, 8, 7, (s, t) => { double x = s * 2 - 1; return C(x * (.0345 + .0030 * t), .1000 * t + .0130 * x * x * (1 - t) * (1 - t) - .0060 * x * x * t, .0060 * x * x - .0030); }, (s, t) => .0016, (s, t, up) => t < .12 ? KEEN : up == 0 ? Lit(BURNISH, 1.25) : Mix(BURNISH, C(.22, .165, .120), .5 * Ease(.75, .25, t) * Sculpt.Dice(Math.Round(s * 8), Math.Round(t * 7))));
            foreach (int s in new[] { -1, 1 }) Posed(m, C(.0060 * s, .1000, 0), C(s, -.10, 0), null, q => Turn(q, new[,] { { 0, 0 }, { .0042, 0 }, { .0042, .028 }, { 0, .029 } }, 7, (k, w) => Lit(BURNISH, .9))); Turn(m, new[,] { { .0040, .0420 }, { .0085, .0650 }, { .0122, .0950 }, { .0126, .1500 }, { .0126, .1500 }, { .0100, .1505 } }, 12, (k, w) => Lit(BURNISH, k > 3 ? 1.4 : .8 + .1 * k)); Turn(m, new[,] { { .0104, .1480 }, { .0098, .2200 }, { .0094, .3200 }, { .0102, .4000 } }, 10, (k, w) => Lit(C(.42, .235, .090), .86 + .3 * Sculpt.Dice(Math.Round(w * 1.6), 2167))); Grip2(m);
        }
        static void DiggingFork(Sculpt m)
        {
            double[] c = C(.38, .405, .435); for (int k = 0; k < 4; k++) { double x = -.0310 + .0207 * k; m.Stick(new[] { C(x * .60, .1080, 0), C(x * .97, .0960, 0), C(x, .0820, .0020), C(x, .0400, .0010), C(x, .0040, -.0030) }, new[] { .0042, .0046, .0040, .0034, .0010 }, c, t => t > .7 ? 1.5 : 1, 7); }
            Turn(m, new[,] { { 0, .0930 }, { .0100, .0950 }, { .0126, .1120 }, { .0126, .1560 }, { .0126, .1560 }, { .0100, .1565 } }, 12, (k, w) => Lit(c, k > 3 ? 1.4 : .9)); Turn(m, new[,] { { .0104, .1540 }, { .0098, .2200 }, { .0094, .3200 }, { .0102, .4000 } }, 10, (k, w) => Lit(C(.42, .235, .090), .86 + .3 * Sculpt.Dice(Math.Round(w * 1.6), 2169))); Grip2(m);
        }
        static void LongSaw(Sculpt m)
        {
            const int N = 50; double[] c = C(.46, .49, .53); Plate(m, N, 3, (s, t) => { double x = s * 2 - 1, up = .0240 - .0030 * x * x, low = -.0240 - .0040 * (1 - x * x) - ((int)Math.Round(s * N) % 2 == 1 ? .0072 : 0); return C(0, low + (up - low) * t, .2510 * x); }, (s, t) => .0018, (s, t, up) => t < .02 ? KEEN : up == 0 ? Lit(c, 1.3) : Lit(c, .88 + .20 * Sculpt.Dice(Math.Round(s * 12), 2171) - (t > .9 ? .2 : 0)));
            foreach (int s in new[] { -1, 1 }) { Beam(m, C(0, 0, .2500 * s), C(.0036, .0200, .0080), WROUGHT, 2173, 1); Turn2(m, C(0, -.0260, .2600 * s), new[,] { { 0, 0 }, { .0060, 0 }, { .0082, .0060 }, { .0066, .0240 }, { .0070, .0480 }, { .0092, .0760 }, { .0084, .0880 }, { .0050, .0920 }, { 0, .0925 } }, C(.40, .225, .092)); }
        }
        static void Turn2(Sculpt m, double[] o, double[,] row, double[] c) => Posed(m, o, C(0, 1, 0), null, q => Turn(q, row, 11, (k, w) => Lit(c, .86 + .30 * Sculpt.Dice(Math.Round(w * 1.75), 2175))));
        // a knife that lies along y: its blade up from 0 to `long`, its handle down
        static void Knife(Sculpt m, double wide, double length, double handle, double grip, double[] wood)
        {
            Plate(m, 9, 3, (s, t) => { double w = wide * (s < .55 ? 1 : 1 - .92 * Math.Pow((s - .55) / .45, 1.9)); return C(0, length * s, -wide * .5 + (wide - w) * .15 + w * t); }, (s, t) => (.0004 + .0014 * (1 - t)) * (1 - .4 * s), (s, t, up) => t > .60 ? KEEN : t > .30 ? Lit(BURNISH, 1.25) : Lit(BURNISH, .82));
            Turn(m, new[,] { { 0, -handle }, { grip * .7, -handle * .985 }, { grip * 1.06, -handle * .86 }, { grip * 1.05, -handle * .55 }, { grip * .86, -handle * .22 }, { grip * .95, -.0010 }, { grip * .95, -.0010 }, { grip * .8, .0015 } }, 10, (k, w) => k > 5 ? BURNISH : Lit(wood, .88 + .30 * Sculpt.Dice(Math.Round(w * 1.6), 2177)), null, 1.35);
        }
        static void CarvingKnife(Sculpt m) => Knife(m, .0125, .0500, .0340, .0056, C(.150, .072, .036));
        static void MelonKnife(Sculpt m) => Posed(m, C(0, 0, -.0100), C(0, 0, 1), C(0, -1, 0), q => Knife(q, .0155, .0900, .0400, .0058, C(.26, .130, .052)));
        static void CarvedSpoon(Sculpt m) { double[] c = C(.74, .485, .225); m.Stick(new[] { C(0, -.0600, 0), C(0, -.0400, .0005), C(0, -.0100, -.0010), C(0, .0150, -.0030), C(0, .0240, -.0030) }, new[] { .0062, .0052, .0042, .0050, .0070 }, c, t => .92 + .12 * Math.Sin(t * 14), 8); Bowl(m, C(0, .0450, -.0010), .0220, .0285, .0095, c, C(.56, .32, .125)); Ball(m, 0, -.0610, 0, .0076, .0050, .0052, Lit(c, 1.1)); }
        // the bowl of a spoon: hollow towards +z, long along y
        static void Bowl(Sculpt m, double[] o, double rx, double ry, double deep, double[] c, double[] hollow) => Posed(m, o, C(0, 0, 1), C(0, -1, 0), q => Turn(q, new[,] { { 0, -deep }, { rx * .45, -deep * .90 }, { rx * .80, -deep * .45 }, { rx * .97, deep * .30 }, { rx, deep * .62 }, { rx * .90, deep * .62 }, { rx * .74, -deep * .05 }, { rx * .40, -deep * .50 }, { 0, -deep * .62 } }, 18, (k, w) => k > 5 ? Lit(hollow, 1.05 - .06 * (k - 6)) : Lit(c, k == 4 || k == 5 ? 1.22 : .92), null, ry / rx));
        static void SpoonBlank(Sculpt m)
        {
            Beam(m, C(0, 0, 0), C(.0180, .0500, .0160), C(.72, .49, .245), 2181, 3, .16); double[] ink = C(.30, .155, .060); var at = new List<double[]>(); for (int k = 0; k <= 16; k++) { double a = -Math.PI / 2 + 2 * Math.PI * k / 16; at.Add(C(.0120 * Math.Cos(a), .0200 + .0190 * Math.Sin(a), .0162)); } m.Stick(at, Even(17, .0008), ink, t => 1, 4); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0034 * s, .0030, .0162), C(.0034 * s, -.0440, .0162) }, Even(2, .0008), ink, t => 1, 4); for (int k = 0; k < 4; k++) Beam(m, C((k % 2 * 2 - 1) * .0165, .040 - .022 * k, (k / 2 * 2 - 1) * .0140), C(.0030, .0100, .0032), C(.84, .62, .35), 2183 + k, 1);
        }
        static void JamSpoon(Sculpt m) { double[] c = C(.42, .200, .075); Helve(m, C(0, 0, .2900), C(0, 0, 0), .0058, c); Posed(m, C(0, 0, .3000), C(0, 0, 1), C(0, 1, 0), q => Bowl(q, C(0, 0, 0), .0170, .0190, .0105, c, C(.44, .040, .030))); }
        static void Ladle(Sculpt m) { double[] c = C(.40, .235, .105); Helve(m, C(0, .0040, .0160), C(0, 0, .2000), .0042, c, 1.6); Turn(m, new[,] { { 0, -.0125 }, { .0110, -.0112 }, { .0182, -.0050 }, { .0215, .0040 }, { .0222, .0090 }, { .0200, .0095 }, { .0182, .0040 }, { .0110, -.0060 }, { 0, -.0085 } }, 18, (k, w) => k > 5 ? Lit(C(.24, .130, .055), 1) : Lit(c, k == 4 || k == 5 ? 1.25 : .9)); }
        // the blade of a scythe through these points: wide at each, its rib behind
        static void ScytheBlade(Sculpt m, IList<double[]> way, IList<double> wide, double sharp)
        {
            int n = way.Count - 1; double[] At(double u) { int k = Math.Min(n - 1, (int)(u * n)); double q = u * n - k; return Plus(Lit(way[k], 1 - q), way[k + 1], q); } double W(double u) { int k = Math.Min(n - 1, (int)(u * n)); double q = u * n - k; return wide[k] * (1 - q) + wide[k + 1] * q; } double[] Off(double u) { var d = Sculpt.Less(At(Math.Min(1, u + .06)), At(Math.Max(0, u - .06))); return Sculpt.Unit(C(-d[2] * sharp, 0, d[0] * sharp)); }
            Plate(m, 16, 3, (s, t) => Plus(At(s), Off(s), W(s) * (t - .5)), (s, t) => .0004 + .0012 * (1 - t), (s, t, up) => t > .60 ? KEEN : Lit(BURNISH, 1.25 - .5 * (1 - t))); var rib = new List<double[]>(); for (int k = 0; k <= 14; k++) rib.Add(Plus(Plus(At(k / 14.0), Off(k / 14.0), -W(k / 14.0) * .5), C(0, 1, 0), .0014)); var thick = new double[15]; for (int k = 0; k < 15; k++) thick[k] = .0034 - .0022 * k / 14; m.Stick(rib, thick, C(.26, .285, .315), t => 1 + .3 * t, 6);
        }
        static void Scythe(Sculpt m)
        {
            double[] c = C(.42, .240, .105); m.Stick(new[] { C(0, .0040, 0), C(.0010, .1500, 0), C(-.0015, .3300, 0), C(.0010, .4900, 0), C(0, .6150, 0) }, new[] { .0088, .0080, .0076, .0076, .0082 }, c, t => .95 + .1 * Math.Sin(t * 23), 9); foreach (double y in new[] { .3000, .5000 }) { Posed(m, C(.0040, y, 0), C(1, 0, 0), null, q => Turn(q, new[,] { { 0, 0 }, { .0048, 0 }, { .0044, .016 }, { .0066, .030 }, { .0070, .040 }, { .0044, .0455 }, { 0, .0460 } }, 9, (k, w) => Lit(C(.27, .140, .055), k == 3 || k == 4 ? 1.3 : 1))); Turn2(m, C(0, y - .0070, 0), new[,] { { .0070, 0 }, { .0098, .0020 }, { .0098, .0120 }, { .0070, .0140 } }, C(.22, .125, .055)); }
            Turn2(m, C(0, 0, 0), new[,] { { 0, 0 }, { .0100, 0 }, { .0122, .0040 }, { .0122, .0190 }, { .0090, .0230 } }, WROUGHT); ScytheBlade(m, new[] { C(-.0040, .0050, -.0010), C(-.0600, .0050, -.0020), C(-.1150, .0050, .0010), C(-.1700, .0050, .0110), C(-.2200, .0050, .0310), C(-.2620, .0050, .0590), C(-.2950, .0050, .0930) }, new[] { .0240, .0300, .0300, .0270, .0230, .0160, .0030 }, -1);
        }
        static void HayScythe(Sculpt m)
        {
            Helve(m, C(0, 0, .4180), C(0, 0, 0), .0062, C(.40, .225, .092), 1.2); foreach (int s in new[] { -1, 1 }) Posed(m, C(0, 0, .2000), C(s, 0, 0), null, q => Turn(q, new[,] { { 0, 0 }, { .0046, 0 }, { .0040, .012 }, { .0060, .024 }, { .0044, .0300 }, { 0, .0305 } }, 8, (k, w) => Lit(C(.27, .140, .055), k == 3 ? 1.3 : 1))); Turn3(m, C(0, 0, .3950), .0088, .0240, WROUGHT); ScytheBlade(m, new[] { C(.0120, 0, .3750), C(-.0400, 0, .3840), C(-.0950, 0, .3960), C(-.1450, 0, .4110), C(-.1950, 0, .4320), C(-.2360, 0, .4600) }, new[] { .0320, .0400, .0380, .0320, .0230, .0040 }, -1);
        }
        static void Whetstone(Sculpt m) => Beam(m, C(0, .0010, 0), C(.0072, .0088, .0378), C(.21, .235, .265), 2191, 2, .34);
        static void SheepShears(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 }) { double lift = .0014 * s; Plate(m, 8, 3, (a, t) => { double w = .0125 * (1 - .80 * Math.Pow(a, 1.6)); return C(s * (.0060 - .0260 * a) + s * w * (t - .5), lift, .0020 + .0980 * a); }, (a, t) => .0014, (a, t, up) => t < .25 ? KEEN : Lit(BURNISH, up == 0 ? 1.3 : 1.08)); var at = new List<double[]>(); for (int k = 0; k <= 16; k++) { double a = 2 * Math.PI * (k % 16) / 16; at.Add(C(s * .0145 + .0165 * Math.Cos(a), 0, -.0160 + .0170 * Math.Sin(a))); } m.Stick(at, Even(17, .0042), C(.090, .090, .100), t => 1.1, 7); }
            Orb(m, C(0, .0026, .0080), .0046, .0028, .0046, y => Lit(KEEN, .9), 10, 6);
        }
        static void FlailHandle(Sculpt m) { Helve(m, C(0, 0, .2780), C(0, 0, 0), .0068, C(.40, .235, .100), 1.15); Turn3(m, C(0, 0, .2660), .0082, .0100, C(.155, .085, .040)); }
        static void FlailBeater(Sculpt m) { Posed(m, C(0, 0, 0), C(0, 0, 1), null, q => Turn(q, new[,] { { 0, 0 }, { .0070, 0 }, { .0086, .008 }, { .0100, .060 }, { .0116, .120 }, { .0112, .152 }, { .0080, .159 }, { 0, .160 } }, 10, (k, w) => Lit(C(.24, .125, .055), .80 + .5 * Sculpt.Dice(Math.Round(w * 1.6), 2195)))); Turn3(m, C(0, 0, .0060), .0098, .0110, C(.155, .085, .040)); }
        static void SweepBrush(Sculpt m) { Orb(m, C(0, 0, 0), .0180, .0180, .0180, y => C(.050, .050, .055), 10, 7); for (int k = 0; k < 130; k++) { double y = 1 - 2 * (k + .5) / 130, a = k * 2.39996, r = Math.Sqrt(1 - y * y), l = .0420 + .0050 * Sculpt.Dice(k, 2197); var d = C(r * Math.Cos(a), y, r * Math.Sin(a)); m.Stick(new[] { Lit(d, .012), Lit(d, l) }, new[] { .0024, .0014 }, C(.020, .020, .024), t => 1 + 2.2 * t * Sculpt.Dice(k, 2199), 3); } Turn2(m, C(0, .0140, 0), new[,] { { .0070, 0 }, { .0080, .0300 }, { .0080, .0300 }, { .0056, .0340 }, { .0060, .0720 }, { .0080, .0780 }, { 0, .0810 } }, C(.060, .062, .070)); }
        static void Stake(Sculpt m) { Timber(m, C(0, 0, 0), C(0, .2580, 0), .0138, .0128, 2201, null, .06, 10); Turn(m, new[,] { { .0130, .2570 }, { .0070, .2720 }, { 0, .2850 } }, 6, (k, w) => Lit(SAPWOOD, .72 + .3 * Sculpt.Dice(Math.Round(w * .95), 2203))); }

        // ---- the hearth
        static void Cauldron(Sculpt m)
        {
            double[] c = C(.062, .060, .062); Turn(m, new[,] { { 0, .1470 }, { .0320, .1480 }, { .0520, .1550 }, { .0660, .1720 }, { .0710, .1920 }, { .0680, .2120 }, { .0640, .2240 }, { .0660, .2300 }, { .0745, .2330 }, { .0760, .2360 }, { .0735, .2385 }, { .0640, .2370 }, { .0615, .2300 }, { .0610, .2220 } }, 26, (k, w) => k < 5 ? Lit(c, .55 + .12 * k) : Lit(c, k == 9 || k == 10 ? 2.1 : 1.15)); foreach (double y in new[] { .2030 }) Turn(m, new[,] { { .0690, y - .0030 }, { .0718, y }, { .0690, y + .0030 } }, 26, (k, w) => Lit(c, 1.5));
            double[] soup = C(.66, .40, .125); Turn(m, new[,] { { .0615, .2262 }, { .0520, .2258 }, { .0260, .2266 }, { 0, .2262 } }, 22, (k, w) => Lit(soup, k == 0 ? .7 : .95 + .12 * Math.Sin(w * 3 + k * 2))); for (int k = 0; k < 12; k++) { double a = k * 2.39996, r = .0500 * Math.Sqrt((k + .6) / 12.5); var bit = k % 4 == 0 ? C(.88, .34, .035) : k % 4 == 1 ? C(.82, .70, .40) : k % 4 == 2 ? C(.20, .42, .060) : C(.78, .76, .70); Posed(m, C(r * Math.Cos(a), .2262, r * Math.Sin(a)), C(.2, 1, .1), null, q => Turn(q, new[,] { { .0055, -.001 }, { .0055, .0018 }, { .0040, .0028 }, { 0, .0028 } }, 7, (i, w) => Lit(bit, i == 1 ? .8 : 1))); }
            foreach (int s in new[] { -1, 1 }) Orb(m, C(.0725 * s, .2330, 0), .0050, .0080, .0060, y => Lit(c, 1.4), 9, 6); m.Stick(Arch(.0720, .2350, .3030, 16), Even(17, .0030), c, t => 1.4, 6);
        }
        static void SoupStones(Sculpt m) { for (int k = 0; k < 8; k++) { double a = 2 * Math.PI * k / 8, r = .1290 + .0060 * Sculpt.Dice(k, 2211), q = .0270 + .0060 * Sculpt.Dice(k, 2213); Cobble(m, C(r * Math.Cos(a), .0130, r * Math.Sin(a)), q, q * .66, q * .92, Mix(C(.30, .315, .33), C(.36, .33, .29), Sculpt.Dice(k, 2215)), 7 * k + 3); } Turn(m, new[,] { { .1050, .0010 }, { .0800, .0050 }, { .0400, .0070 }, { 0, .0060 } }, 18, (k, w) => Lit(k == 0 ? C(.20, .16, .12) : C(.105, .095, .088), .9 + .3 * Sculpt.Dice(Math.Round(w * 3), k))); }
        static void SoupTripod(Sculpt m)
        {
            foreach (var p in new[] { C(.166, 0, .093), C(-.164, 0, .099), C(-.004, 0, -.191) }) m.Stick(new[] { C(p[0], 0, p[2]), C(p[0] * .52 + .004, .2300, p[2] * .52), C(-p[0] * .05, .4850, -p[2] * .05) }, new[] { .0074, .0066, .0050 }, C(.250, .140, .062), t => .9 + .2 * Math.Sin(t * 17 + p[0] * 40), 8); for (int k = -1; k <= 1; k++) Rope(m, Ring(.0140, .0140, .4600 + .0062 * k, 14), .0036, C(.52, .39, .190), 10); for (int k = 0; k < 13; k++) { double y = .4560 - .0135 * k; var at = new List<double[]>(); for (int i = 0; i <= 8; i++) { double a = 2 * Math.PI * (i % 8) / 8, f = .0036 * Math.Cos(a); at.Add(C(k % 2 == 0 ? f : 0, y + .0082 * Math.Sin(a), k % 2 == 0 ? 0 : f)); } m.Stick(at, Even(9, .0013), WROUGHT, t => 1.2, 4); }
        }
        static void TarFire(Sculpt m)
        {
            double[] c = C(.21, .110, .050); foreach (int s in new[] { -1, 1 }) Timber(m, C(.0850 * s, 0, 0), C(.0850 * s, .2080, 0), .0078, .0068, 2221 + s, null, .05, 8); Timber(m, C(-.0960, .2110, 0), C(.0960, .2110, 0), .0064, .0060, 2225, null, .05, 8); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 2; k++) { var ring = new List<double[]>(); for (int i = 0; i <= 10; i++) { double a = 2 * Math.PI * (i % 10) / 10; ring.Add(C(.0850 * s + .0095 * Math.Cos(a) * (k * 2 - 1), .2085 + .0095 * Math.Cos(a), .0095 * Math.Sin(a))); } Rope(m, ring, .0018, C(.50, .37, .18), 8); }
            foreach (var p in new[] { C(1, .010, 0), C(.62, .021, .80), C(.62, .030, -.80) }) Timber(m, C(-p[0] * .064, p[1], -p[2] * .064), C(p[0] * .064, p[1], p[2] * .064), .0105, .0098, 2229, Burnt, .05, 9);
            double[] pot = C(.050, .046, .044); Turn(m, new[,] { { 0, .0900 }, { .0240, .0905 }, { .0380, .0980 }, { .0425, .1150 }, { .0405, .1380 }, { .0395, .1450 }, { .0440, .1485 }, { .0445, .1510 }, { .0400, .1515 }, { .0370, .1470 } }, 20, (k, w) => Lit(pot, k < 3 ? .6 : k == 7 ? 2.2 : 1.1)); Turn(m, new[,] { { .0375, .1480 }, { .0200, .1486 }, { 0, .1480 } }, 16, (k, w) => Lit(C(.014, .013, .014), 1 + (k == 1 ? 1.8 * Math.Max(0, Math.Sin(w * 2)) : 0))); m.Stick(Arch(.0400, .1490, .1840, 10), Even(11, .0018), WROUGHT, t => 1.1, 5); m.Stick(new[] { C(0, .1830, 0), C(0, .2060, 0) }, Even(2, .0018), WROUGHT, t => 1, 5);
        }
        static void Trestles(Sculpt m)
        {
            double[] c = C(.26, .140, .062); foreach (int s in new[] { -1, 1 }) { Beam(m, C(.2000 * s, .1000, 0), C(.0125, .0110, .1300), Lit(c, 1.15), 2231 + s, 2); foreach (int t in new[] { -1, 1 }) foreach (int u in new[] { -1, 1 }) Posed(m, C(.2000 * s + .0140 * u, .0480, .1000 * t), C(-.0090 * u, .0480, -.0060 * t), C(0, 0, 1), q => Beam(q, C(0, 0, 0), C(.0062, .0500, .0080), c, 2235, 1)); foreach (int t in new[] { -1, 1 }) Beam(m, C(.2000 * s, .0400, .1010 * t), C(.0190, .0052, .0045), Lit(c, .85), 2237, 1); }
        }
        static void CampFire(Sculpt m)
        {
            for (int k = 0; k < 9; k++) { double a = 2 * Math.PI * k / 9 + .1, q = .0480 + .0100 * Sculpt.Dice(k, 2241), r = .2480 + .0060 * Sculpt.Dice(k, 2243); Cobble(m, C(r * Math.Cos(a), .0360, r * Math.Sin(a)), q, q * .82, q * .95, Mix(C(.36, .35, .33), C(.44, .38, .31), Sculpt.Dice(k, 2245)), 11 * k + 5); }
            Turn(m, new[,] { { .2050, .0020 }, { .1500, .0160 }, { .0800, .0270 }, { 0, .0300 } }, 24, (k, w) => Lit(k == 0 ? C(.120, .080, .050) : C(.060, .054, .052), .8 + .6 * Sculpt.Dice(Math.Round(w * 4), k + 3))); for (int k = 0; k < 14; k++) { double a = k * 2.39996, r = .1250 * Math.Sqrt((k + .5) / 14); Orb(m, C(r * Math.Cos(a), .0290 - .6 * r * r, r * Math.Sin(a)), .0150, .0110, .0130, y => k % 3 == 0 ? C(.86, .22, .020) : C(.045, .038, .036), 6, 4); }
            for (int k = 0; k < 5; k++) { double a = 2 * Math.PI * k / 5 + .35, r = .1950, l = .0180; Timber(m, C(r * Math.Cos(a), .0230, r * Math.Sin(a)), C(-l * Math.Cos(a) + .012 * Math.Sin(a), .3260 + .010 * (k % 3), -l * Math.Sin(a) - .012 * Math.Cos(a)), .0255, .0200, 2247 + k, (t, w) => Mix(BARKED, CHARRED, .85 * Ease(.30, .80, t)), .07, 11); }
        }

        // ---- needlework, birch, the nesting box, ladders
        static void YarnBall(Sculpt m) => Yarn(m, C(0, 0, 0), .0365, C(.70, .055, .050), 2);
        static void Needles(Sculpt m) { foreach (int s in new[] { -1, 1 }) { double y = s > 0 ? 0 : .0040; m.Stick(new[] { C(-.0350 * s, y, -.0700), C(.0100 * s, y, .0220), C(.0370 * s, y, .0775) }, new[] { .0026, .0026, .0005 }, C(.60, .63, .68), t => 1, 7); Orb(m, C(-.0360 * s, y, -.0730), .0080, .0080, .0070, q => C(.84, .56, .050), 11, 7); } double[] red = C(.70, .055, .050); for (int k = 0; k < 9; k++) { double t = .30 + .040 * k; Posed(m, C(-.0350 + .0720 * t, 0, -.0700 + .1475 * t), C(.0720, 0, .1475), null, q => Turn(q, new[,] { { .0030, -.0026 }, { .0050, 0 }, { .0030, .0026 } }, 8, (i, w) => Lit(red, i == 1 ? 1.15 : .7))); } }
        static void KnittedScarf(Sculpt m)
        {
            // the scene stretches it as it grows: ribs along it, the stripes where the page has them
            const int N = 12; double[] red = C(.68, .055, .050), pale = C(.90, .87, .78); double[] Stripe(double y) => new[] { -.15, -.45, -.75 }[(int)Math.Min(2, Math.Floor(-y / .30))] is double at && Math.Abs(y - at) < .032 ? pale : red; var ys = new List<double> { 0 }; foreach (double y in new[] { -.15, -.45, -.75 }) ys.AddRange(new[] { y + .0322, y + .0318, y - .0318, y - .0322 }); ys.Add(-1);
            foreach (int s in new[] { 1, -1 }) { int from = m.Count, first = m.Tri.Count; for (int k = 0; k < ys.Count; k++) for (int i = 0; i <= N; i++) m.Corner(C(-.0375 + .0750 * i / N, ys[k], s * (i == 0 || i == N ? .0008 : i % 2 == 0 ? .0045 : .0070)), C(0, 0, s), Stripe(ys[k]), i % 2 == 0 ? .74 : 1.12); for (int k = 0; k < ys.Count - 1; k++) for (int i = 0; i < N; i++) { int e = from + k * (N + 1) + i; m.Face(e, e + 1, e + N + 1); m.Face(e + 1, e + N + 2, e + N + 1); } m.Light(from, first); }
        }
        // a birch leaf seen from both sides
        static void BirchLeaf(Sculpt m, double[] root, double[] d, double[] g, double length, double[] c) => Lock(m, root, Sculpt.Unit(d), Sculpt.Unit(g), length, length * .30, c, 1, .10, true);
        static void BirchWhisk(Sculpt m)
        {
            for (int k = 0; k < 9; k++) { double a = k * 2.39996, r = .0055 * Math.Sqrt(k / 8.0), w = .014 + .012 * Sculpt.Dice(k, 2261); m.Stick(new[] { C(r * Math.Cos(a), .0370 - .004 * Sculpt.Dice(k, 5), r * Math.Sin(a)), C(r * Math.Cos(a), -.0150, r * Math.Sin(a)), C(w * Math.Cos(a), -.0850, w * Math.Sin(a) * .8) }, new[] { .0030, .0027, .0012 }, C(.36, .215, .110), t => .8 + .3 * Sculpt.Dice(k, 9), 5); } for (int k = -1; k <= 1; k++) Rope(m, Ring(.0105, .0098, -.0120 + .0040 * k, 14), .0023, C(.76, .66, .42), 10);
            for (int k = 0; k < 92; k++) { double t = Math.Sqrt((k + .5) / 92), y = -.0220 - .0900 * t, a = k * 2.39996, r = (.0080 + .0260 * Math.Sin(Math.PI * Math.Min(1, t * .92 + .10))) * (.75 + .35 * Sculpt.Dice(k, 2263)); var g = C(Math.Cos(a), .25, Math.Sin(a) * .85); BirchLeaf(m, C(r * g[0] * .72, y, r * g[2] * .72), C(g[0] * .55, -1, g[2] * .55), g, .0270 + .0070 * Sculpt.Dice(k, 2265), Mix(C(.085, .27, .040), C(.20, .46, .075), Sculpt.Dice(k, 2267))); }
        }
        static void BirchTwig(Sculpt m) { double[] c = C(.30, .185, .095); m.Stick(new[] { C(0, 0, -.0440), C(.0015, .0010, -.0100), C(-.0010, .0020, .0200), C(.0010, .0030, .0430) }, new[] { .0028, .0024, .0018, .0008 }, c, t => 1, 6); for (int k = 0; k < 9; k++) { double z = -.0140 + .0062 * k; int s = k % 2 * 2 - 1; BirchLeaf(m, C(.0010 * s, .0020, z), C(s * (k == 8 ? 0 : .80), k % 3 == 0 ? .75 : -.10, .60), C(-.35 * s, 1, -.3), .0165 - .0004 * k, Mix(C(.10, .32, .050), C(.24, .52, .090), Sculpt.Dice(k, 2271))); } }
        static void NestingBox(Sculpt m)
        {
            double[] c = C(.44, .225, .080), moss = C(.145, .260, .080); foreach (int s in new[] { -1, 1 }) Beam(m, C(.0505 * s, 0, 0), C(.0045, .0700, .0500), Lit(c, .88), 2281 + s, 3); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 3; k++) Beam(m, C((k - 1) * .0308, 0, .0458 * s), C(.0151, .0700, .0042), Lit(c, .94 + .14 * Sculpt.Dice(k, 2283 + s)), 2285 + k, 1); Beam(m, C(0, -.0660, 0), C(.0460, .0040, .0420), Lit(c, .7), 3, 1);
            foreach (int s in new[] { -1, 1 }) { int f = m.Count; foreach (var p in new[] { C(-.0550, .0690, .0490 * s), C(.0550, .0690, .0490 * s), C(0, .1130, .0490 * s) }) m.Corner(p, C(0, 0, s), c, .9); m.Face(f, f + 1, f + 2); for (int k = 0; k < 3; k++) { int side = s; double z0 = -.0650 + .0433 * k; Plate(m, 1, 2, (a, t) => C(side * .0670 * t, .1230 - .0540 * t - .0012 * k, z0 + .0450 * a), (a, t) => .0034, (a, t, up) => Lit(moss, (up == 0 ? 1.35 : .88) + .30 * Sculpt.Dice(k, 2287 + side))); } } m.Stick(new[] { C(0, .1235, -.0655), C(0, .1235, .0655) }, Even(2, .0042), Lit(moss, .75), t => 1, 7);
            Posed(m, C(0, .0250, .0498), C(0, 0, 1), null, q => { Turn(q, new[,] { { .0250, 0 }, { .0250, .0030 }, { .0250, .0030 }, { .0195, .0034 }, { .0195, .0034 }, { .0180, .0006 } }, 18, (k, w) => Lit(PINEWOOD, k < 2 ? .8 : k < 4 ? 1.1 : .4)); Turn(q, new[,] { { .0185, .0008 }, { 0, .0006 } }, 18, (k, w) => C(.010, .007, .005)); }); Posed(m, C(0, -.0250, .0480), C(0, 0, 1), null, q => Turn(q, new[,] { { .0040, 0 }, { .0036, .0340 }, { .0048, .0370 }, { .0036, .0400 }, { 0, .0402 } }, 8, (k, w) => PINEWOOD)); Beam(m, C(0, -.0100, -.0560), C(.0175, .1100, .0060), Lit(c, .62), 2289, 2); foreach (double y in new[] { -.1060, .0880 }) Orb(m, C(0, y, -.0498), .0040, .0040, .0016, q => BURNISH, 8, 5);
        }
        // a ladder: both feet, both tops, the rungs so far along
        static void Steps(Sculpt m, double[] a, double[] b, double[] side, double half, double[] rungs, double r)
        {
            double[] c = C(.42, .245, .105), d = Sculpt.Less(b, a); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { Plus(Plus(a, side, half * s * 1.04), d, 0), Plus(Plus(a, side, half * s), d, .33), Plus(Plus(a, side, half * s * .99), d, .66), Plus(Plus(a, side, half * s * .97), d, 1) }, new[] { r * 1.08, r, r * .96, r * .90 }, c, t => .92 + .14 * Math.Sin(t * 21 + s), 9); foreach (double t in rungs) { double[] at = Plus(a, d, t); Posed(m, Plus(at, side, -half * 1.16), side, null, q => Turn(q, new[,] { { 0, 0 }, { r * .72, 0 }, { r * .80, half * .3 }, { r * .92, half * 1.16 }, { r * .80, half * 2.02 }, { r * .72, half * 2.32 }, { 0, half * 2.32 } }, 8, (k, w) => Lit(C(.34, .190, .080), .88 + .3 * Sculpt.Dice(Math.Round(w * 1.3), t)))); }
        }
        static void OrchardLadder(Sculpt m) => Steps(m, C(0, .0060, .4580), C(0, .8320, .1935), C(1, 0, 0), .0750, new[] { .132, .340, .548, .757, .941 }, .0092);
        static void RoofLadder(Sculpt m) => Steps(m, C(0, .0080, 0), C(0, .9930, 0), C(0, 0, 1), .1000, new[] { .114, .296, .479, .662, .845 }, .0125);
    }
}
