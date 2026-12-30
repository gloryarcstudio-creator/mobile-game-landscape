// Step U809: the beasts of bush and river: kudu, hippopotamus, okapi, jaguar, leopard, spotted hyena, wild dogs, serval. On the page the kudu's horns are strings of beads and the cats' spots balls stuck in.
// Here the kudu carries two smooth spirals, white stripes and a fringe under the neck; the hippopotamus opens a real mouth with tusks; the okapi has striped haunches and stockings; jaguar and leopard
// wear rosettes over the whole coat; the hyena is spotted, no wild dog's coat is even, and the serval has its tall ears. They turn about the same points as on the page.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // what draw makes, this much larger and moved there
        static void Placed(Sculpt m, Action<Sculpt> draw, double size, double x, double y, double z) { int from = m.Count; draw(m); Shift(m, from, p => C(p[0] * size + x, p[1] * size + y, p[2] * size + z)); }
        // legs that the scene stretches to their length: drawn high long, made 1 long
        static Action<Sculpt> Tall(double high, Action<Sculpt> draw) => m => { int from = m.Count; draw(m); for (int k = from; k < m.Count; k++) { m.Pos[k * 3 + 1] /= high; var n = Sculpt.Unit(C(m.Nor[k * 3], m.Nor[k * 3 + 1] * high, m.Nor[k * 3 + 2])); for (int i = 0; i < 3; i++) m.Nor[k * 3 + i] = n[i]; } };
        // a line on a hide from u0, w0 to u1, w1, bent by bow in between, widest in the middle
        static void Streak(Sculpt m, Hide h, double u0, double w0, double u1, double w1, double bow, double wide, double[] c, int n = 7, double off = .0012)
        {
            int from = m.Count; double[] Way(double t) => h.At(u0 + (u1 - u0) * t, w0 + (w1 - w0) * t + bow * Math.Sin(Math.PI * t)); for (int k = 0; k <= n; k++)
            {
                double t = (double)k / n, u = u0 + (u1 - u0) * t, w = w0 + (w1 - w0) * t + bow * Math.Sin(Math.PI * t), half = wide * .5 * Math.Pow(Math.Sin(Math.PI * Math.Min(.96, Math.Max(.04, t))), .5); var g = h.Out(u, w); var side = Sculpt.Unit(Rounding.Cross(g, Sculpt.Less(Way(Math.Min(1, t + .05)), Way(Math.Max(0, t - .05))))); foreach (int s in new[] { -1, 1 }) m.Corner(Plus(Plus(h.At(u, w), side, s * half), g, off), g, c);
            }
            for (int k = 0; k < n; k++) { int a = from + k * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); }
        }
        // a rosette: broken dark ring round a darker middle, dots in it if wanted
        static void Rosette(Sculpt m, Hide h, double u, double w, double r, double[] ring, double[] core, bool dots, int seed)
        {
            double[] a = Sculpt.Less(h.At(Math.Min(h.N - 1, u + .1), w), h.At(Math.Max(0, u - .1), w)), b = Sculpt.Less(h.At(u, w + .1), h.At(u, w - .1)); double lu = Math.Sqrt(Rounding.Dot(a, a)) / .2, lw = Math.Sqrt(Rounding.Dot(b, b)) / .2; if (lu < 1e-6 || lw < 1e-6) return;
            int Put(double x, double y, double off, double[] c) { double p = Math.Max(0, Math.Min(h.N - 1, u + x * r / lu)), q = w + y * r / lw; var g = h.Out(p, q); return m.Corner(Plus(h.At(p, q), g, off), g, c); }
            int mid = Put(0, 0, .0010, core), from = m.Count; for (int k = 0; k < 8; k++) Put(Math.Cos(k * Math.PI / 4) * .82, Math.Sin(k * Math.PI / 4) * .72, .0008, core); for (int k = 0; k < 8; k++) m.Face(mid, from + k, from + (k + 1) % 8);
            int parts = 5; double turn = 6.28 * Sculpt.Dice(seed, 511); for (int k = 0; k < parts; k++) { double at = turn + 2 * Math.PI * (k + .25 * (Sculpt.Dice(seed + k, 512) - .5)) / parts, half = .40 + .16 * Sculpt.Dice(seed + k, 513), inn = .52 + .10 * Sculpt.Dice(seed + k, 514); int q = m.Count; for (int e = -1; e <= 1; e++) { double g = at + e * half, thin = e == 0 ? 0 : .14; Put(Math.Cos(g) * (inn + thin), Math.Sin(g) * (inn + thin) * .88, .0014, ring); Put(Math.Cos(g) * (1.02 - thin), Math.Sin(g) * (1.02 - thin) * .88, .0014, ring); } for (int e = 0; e < 2; e++) { m.Face(q + e * 2, q + e * 2 + 1, q + e * 2 + 2); m.Face(q + e * 2 + 1, q + e * 2 + 3, q + e * 2 + 2); } }
            if (dots) { int q = m.Count; for (int k = 0; k < 5; k++) Put(Math.Cos(k * 1.2566) * .17, Math.Sin(k * 1.2566) * .17, .0016, ring); for (int k = 1; k < 4; k++) m.Face(q, q + k, q + k + 1); }
        }
        // an uneven blotch, off above the hide
        static void Blotch(Sculpt m, Hide h, double u, double w, double r, double longer, double[] c, double off, int seed)
        {
            double[] a = Sculpt.Less(h.At(Math.Min(h.N - 1, u + .1), w), h.At(Math.Max(0, u - .1), w)), b = Sculpt.Less(h.At(u, w + .1), h.At(u, w - .1)); double lu = Math.Sqrt(Rounding.Dot(a, a)) / .2, lw = Math.Sqrt(Rounding.Dot(b, b)) / .2; if (lu < 1e-6 || lw < 1e-6) return; const int N = 11; int mid = -1, from = 0;
            for (int ring = 0; ring < 3; ring++) { if (ring == 1) from = m.Count; for (int k = 0; k < (ring == 0 ? 1 : N); k++) { double q = 2 * Math.PI * k / N, far = (ring == 0 ? 0 : ring == 1 ? .55 : 1) * r * (.62 + .30 * Math.Sin(q * 2 + seed) + .22 * Math.Sin(q * 3 + seed * 2.3) + .35 * Sculpt.Dice(seed * 13 + k, 603)), p = Math.Max(0, Math.Min(h.N - 1, u + Math.Cos(q) * far * longer / lu)), v = w + Math.Sin(q) * far / lw; var g = h.Out(p, v); int at = m.Corner(Plus(h.At(p, v), g, off), g, c); if (ring == 0) mid = at; } }
            for (int k = 0; k < N; k++) { int q = (k + 1) % N; m.Face(mid, from + k, from + q); m.Face(from + k, from + N + k, from + q); m.Face(from + q, from + N + k, from + N + q); }
        }
        // rosettes over a coat, plain spots where it is narrow
        static void Rosettes(Sculpt m, Hide h, double u0, double u1, int along, int down, double r, double[] ring, double[] core, bool dots, int seed)
        {
            var far = new double[41]; double Side(double u) { var q = h.At(u, 0); return Math.Abs(q[0]); } double most = 0; for (int k = 0; k <= 40; k++) { double u = u0 + (u1 - u0) * k / 40; most = Math.Max(most, Side(u)); if (k > 0) { var d = Sculpt.Less(h.At(u, 0), h.At(u - (u1 - u0) / 40, 0)); far[k] = far[k - 1] + Math.Sqrt(Rounding.Dot(d, d)); } }
            double U(double t) { double q = t * far[40]; int k = 1; while (k < 40 && far[k] < q) k++; return u0 + (u1 - u0) * (k - 1 + (q - far[k - 1]) / Math.Max(1e-9, far[k] - far[k - 1])) / 40; }
            int n = 0; for (int i = 0; i < along; i++) for (int k = 0; k < down; k++, n++) { double u = U((i + .5 + .30 * (Sculpt.Dice(n, seed) - .5)) / along), here = Math.Max(.6, Side(u) / most), w = -.35 + (Math.PI + .70) * (k + (i % 2 == 0 ? .25 : .75) + .22 * (Sculpt.Dice(n, seed + 1) - .5)) / down; if (w > -.05 && w < Math.PI + .05) Rosette(m, h, u, w, r * here * (.86 + .28 * Sculpt.Dice(n, seed + 2)), ring, core, dots && n % 2 == 0, seed + n); else Spot(m, h.At(u, w), h.Out(u, w), r * here * .42, 1.3, ring); }
        }
        // a tail along a line of rows (z, y, half its width), its marks painted by how far along
        static void Trail(Sculpt m, double[,] at, Func<double, double, double[]> paint, int around = 9, int steps = 3) { int n = at.GetLength(0); var row = new double[n, 5]; for (int k = 0; k < n; k++) { row[k, 0] = at[k, 0]; row[k, 1] = at[k, 1]; row[k, 2] = row[k, 3] = row[k, 4] = at[k, 2]; } new Hide(row).Draw(m, around, steps, paint); }

        // ---- the kudu
        static readonly double[] KHIDE = { .300, .215, .140 }, KDARK = { .175, .120, .078 }, KWHITE = { .86, .82, .73 };
        static readonly double[,] KLEG = { { -.013, 0, .0280 }, { -.020, .002, .0270 }, { -.080, .003, .0180 }, { -.128, .003, .0165 }, { -.160, 0, .0120 }, { -.225, 0, .0110 }, { -.248, .002, .0140 }, { -.256, .003, .0150 }, { -.280, .007, .0185 } };
        static void KuduTail(Sculpt m) { m.Stick(new[] { C(0, .006, 0), C(0, -.040, -.004), C(0, -.075, -.002) }, new[] { .0085, .0060, .0045 }, KHIDE, t => 1, 6); for (int k = 0; k < 16; k++) { double t = k / 15.0; int s = k % 2 * 2 - 1; Lock(m, C(s * .003, -.030 - .045 * t, -.003), Sculpt.Unit(C(s * .35, -1, k % 4 < 2 ? .15 : -.25)), C(s, 0, k % 4 < 2 ? 1 : -1), .040, .0056, k % 4 < 2 ? KWHITE : KDARK, .95, 0, true); } }

        // ---- the okapi
        static readonly double[] OKHIDE = { .100, .030, .016 }, OKSHINE = { .170, .056, .028 }, OKWHITE = { .88, .83, .75 };
        static readonly double[,] OLEG = { { .030, 0, .036 }, { .004, .001, .0320 }, { -.012, .002, .0300 }, { -.020, .002, .0290 }, { -.028, .002, .0280 }, { -.036, .002, .0270 }, { -.044, .002, .0262 }, { -.052, .002, .0254 }, { -.060, .003, .0246 }, { -.068, .003, .0238 }, { -.076, .003, .0230 }, { -.084, .003, .0222 }, { -.092, .003, .0214 }, { -.104, .003, .0205 }, { -.140, .003, .0195 }, { -.158, .003, .0180 }, { -.180, .001, .0135 }, { -.236, 0, .0125 }, { -.244, .001, .0140 }, { -.262, .002, .0165 }, { -.276, .003, .0170 }, { -.305, .008, .0205 } };

        // ---- jaguar and leopard
        static readonly double[] JGOLD = { .70, .345, .075 }, JPALE = { .87, .73, .49 }, JCORE = { .47, .190, .030 }, JINK = { .030, .017, .010 };
        static void JaguarHead(Sculpt m) { Placed(m, q => CatHead(q, JGOLD, JPALE, JCORE, C(.70, .50, .10), true, JINK), .93, 0, -.045, -.040); Placed(m, q => CatJaw(q, JPALE), .93, 0, -.0690, .0700); }
        static double[] Ringed(double u, double w, double every, double from, double[] fur) => Math.Sin(u * 2 * Math.PI / every) > .25 && (u > from || Math.Sin(w * 2 + Math.Floor(u / every) * 1.3) > -.2) ? JINK : fur;
        static void JaguarTail(Sculpt m) => Trail(m, new[,] { { .004, .030, .034 }, { .000, -.050, .0310 }, { -.004, -.130, .0285 }, { -.016, -.225, .0270 }, { -.036, -.315, .0260 }, { -.064, -.405, .0255 }, { -.100, -.490, .0250 }, { -.122, -.534, .0150 } }, (u, w) => u > 6.1 ? JINK : Ringed(u, w, .66, 3.4, JGOLD), 10, 6);
        static void JaguarLeg(Sculpt m) { Limb(m, .248, .0350, JGOLD, JPALE, .84, null); for (int k = 0; k < 12; k++) LimbSpot(m, .248, .0350, .08 + .62 * k / 11, k * 2.4, .0100, JINK); }
        static readonly double[] PGOLD = { .70, .43, .135 }, PCORE = { .52, .270, .060 };
        static void LeopardLeg(Sculpt m) { Limb(m, .148, .0150, PGOLD, JPALE, .86, null); for (int k = 0; k < 10; k++) LimbSpot(m, .148, .0150, .07 + .65 * k / 9, k * 2.4, .0044, JINK); }
        static void LeopardTail(Sculpt m) => Trail(m, new[,] { { .000, .016, .0170 }, { .002, -.050, .0150 }, { .006, -.120, .0135 }, { .004, -.190, .0125 }, { -.002, -.250, .0125 }, { -.006, -.288, .0085 } }, (u, w) => u > 4.2 ? JINK : Ringed(u, w, .44, 2.6, PGOLD), 9, 6);

        // ---- the serval
        static readonly double[] SGOLD = { .70, .43, .145 };
        static readonly double[,] SLEG = { { .190, 0, .0190 }, { .150, .001, .0175 }, { .110, .002, .0128 }, { .080, .002, .0112 }, { .048, 0, .0088 }, { .024, .001, .0094 }, { .014, .005, .0112 }, { 0, .008, .0125 } };
    }
}
