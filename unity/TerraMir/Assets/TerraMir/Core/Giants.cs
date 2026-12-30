// Step U808: the great beasts of the warm land: giraffe, elephant, rhinoceros, warthog, and the lioness with her cubs. On the page each is a few smooth balls on rods.
// Here the giraffe is covered in brown patches with light lines between them, down to her knees; the elephant has a wrinkled hide, a trunk in rings and curved tusks; the rhinoceros is laid in folds
// like armour; the warthog has its mane, warts and tusks; the lioness lies on her haunch with long forelegs. All are drawn along +z and turned to +x (Turned), about the same points as on the page.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // a ball with more corners than Ball has, painted by its height (-1 to 1)
        static void Orb(Sculpt m, double[] o, double rx, double ry, double rz, Func<double, double[]> paint, int around = 14, int up = 9)
        {
            int from = m.Count; for (int u = 0; u <= up; u++) for (int k = 0; k < around; k++) { double a = Math.PI * u / up, w = 2 * Math.PI * k / around; var d = C(Math.Sin(a) * Math.Cos(w), Math.Cos(a), Math.Sin(a) * Math.Sin(w)); m.Corner(C(o[0] + d[0] * rx, o[1] + d[1] * ry, o[2] + d[2] * rz), C(d[0] / rx, d[1] / ry, d[2] / rz), paint(d[1])); }
            for (int u = 0; u < up; u++) for (int k = 0; k < around; k++) { int a = from + u * around + k, b = from + u * around + (k + 1) % around; m.Face(a, b, a + around); m.Face(b, b + around, a + around); }
        }
        // patches laid on a hide like uneven tiles, light lines between them: rows along it, n round it; gap: half the line's width
        static void Patches(Sculpt m, Hide h, double u0, double u1, int rows, int n, double gap, Func<double, double, bool> on, Func<double, double, double[]> paint, int seed)
        {
            double[] Knot(int i, int k) { int q = ((k % (2 * n)) + 2 * n) % (2 * n); return C(i + ((q + i) % 2 == 0 ? -.17 : .17) + .30 * (Sculpt.Dice(i * 31 + q, seed) - .5), k + .55 * (Sculpt.Dice(i * 31 + q, seed + 1) - .5), 0); }
            for (int i = 0; i < rows; i++) for (int j = 0; j < n; j++)
            {
                int c = 2 * j + i % 2; var knot = new[] { Knot(i, c - 1), Knot(i, c), Knot(i, c + 1), Knot(i + 1, c + 1), Knot(i + 1, c), Knot(i + 1, c - 1) }; double mu = 0, mw = 0; foreach (var q in knot) { mu += q[0] / 6; mw += q[1] / 6; }
                double U(double u) => u0 + (u1 - u0) * u / rows; double W(double w) => Math.PI * w / n; if (!on(U(mu), W(mw))) continue; var mid = h.At(U(mu), W(mw)); var tone = paint(U(mu), W(mw)); double light = .84 + .34 * Sculpt.Dice(i * 17 + j, seed + 2); int heart = m.Corner(Plus(mid, h.Out(U(mu), W(mw)), .0014), h.Out(U(mu), W(mw)), tone, light * .86), from = m.Count;
                foreach (double part in new[] { .55, 1.0 }) for (int k = 0; k < 12; k++)
                {
                    var a = knot[k / 2]; var b = knot[(k / 2 + 1) % 6]; double du = (k % 2 == 0 ? a[0] : (a[0] + b[0]) / 2) - mu, dw = (k % 2 == 0 ? a[1] : (a[1] + b[1]) / 2) - mw; double[] p = h.At(U(mu + du), W(mw + dw)); double far = Math.Sqrt(Rounding.Dot(Sculpt.Less(p, mid), Sculpt.Less(p, mid))), keep = Math.Max(.2, 1 - (gap * (k % 2 == 0 ? 1.5 : .8 + .5 * Sculpt.Dice(i * 53 + j * 7 + k, seed + 3))) / Math.Max(1e-6, far)) * part;
                    double u = U(mu + du * keep), w = W(mw + dw * keep); var g = h.Out(u, w); m.Corner(Plus(h.At(u, w), g, part < 1 ? .0014 : .0006), g, tone, light * (part < 1 ? .92 : 1.06));
                }
                for (int k = 0; k < 12; k++) { int q = (k + 1) % 12; m.Face(heart, from + k, from + q); m.Face(from + k, from + 12 + k, from + q); m.Face(from + q, from + 12 + k, from + 12 + q); }
            }
        }
        // a wrinkle: a thin dark line in the skin, across it from w0 to w1
        static void Crease(Sculpt m, Hide h, double u, double w0, double w1, double sway, double wide, double[] c, int seed, int n = 9, double off = .0012)
        {
            double[] a0 = h.At(Math.Max(0, u - .1), (w0 + w1) / 2), a1 = h.At(Math.Min(h.N - 1, u + .1), (w0 + w1) / 2), l = Sculpt.Less(a1, a0); double per = .2 / Math.Max(1e-6, Math.Sqrt(Rounding.Dot(l, l))); int from = m.Count;
            for (int k = 0; k <= n; k++) { double t = (double)k / n, w = w0 + (w1 - w0) * t, v = u + per * sway * (Math.Sin(t * 5 + seed) + .5 * (Sculpt.Dice(k, seed) - .5)), half = per * wide * .5 * Math.Pow(Math.Sin(Math.PI * Math.Min(.97, Math.Max(.03, t))), .6); foreach (int s in new[] { -1, 1 }) { double q = Math.Max(0, Math.Min(h.N - 1, v + s * half)); var g = h.Out(q, w); m.Corner(Plus(h.At(q, w), g, off), g, c); } }
            for (int k = 0; k < n; k++) { int a = from + k * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); }
        }
        // uneven light of a dusty hide
        static double Dust(double u, double w, double seed) => .5 + .22 * Math.Sin(u * 2.3 + 1.7 * Math.Sin(w * 2 + seed) + seed) + .18 * Math.Sin(u * 4.1 - w * 3 + 2 * seed) + .10 * Math.Sin(u * 7.3 + w * 5);
        static void Nails(Sculpt m, double y, double z, double r, double size, double[] c, int n) { for (int k = 0; k < n; k++) { double a = (k - (n - 1) / 2.0) * .62; Ball(m, Math.Sin(a) * r, y, z + Math.Cos(a) * r, size * .85, size, size * .5, c); } }

        // ---- the giraffe
        static readonly double[] GCREAM = { .80, .60, .33 }, GPATCH = { .335, .125, .032 }, GSOCK = { .84, .73, .54 };
        static void GiraffeNeck(Sculpt m)
        {
            var h = new Hide(new[,] { { -.012, -.065, .036, .038, .042 }, { .000, .040, .0465, .052, .058 }, { .000, .180, .0385, .043, .046 }, { .000, .340, .0320, .036, .037 }, { .004, .490, .0285, .032, .032 }, { .012, .590, .0275, .030, .031 }, { .018, .645, .0240, .026, .028 } });
            h.Draw(m, 16, 3, (u, w) => Mix(GCREAM, GSOCK, .6 * Ease(.4, .9, -Math.Sin(w)))); Patches(m, h, .15, 5.75, 11, 6, .0032, (u, w) => true, (u, w) => GPATCH, 311);
            for (int k = 0; k < 60; k++) { double u = .55 + 5.1 * k / 59; double[] p = h.At(u, Math.PI / 2), g = h.Out(u, Math.PI / 2); Lock(m, C((k % 2 * 2 - 1) * .0025, p[1] - .002, p[2] + .004), Sculpt.Unit(C((k % 2 * 2 - 1) * .10, .34, g[2])), C(k % 2 * 2 - 1, .1, -.1), .025 + .006 * Sculpt.Dice(k, 313), .0062, C(.27, .095, .026), .85 + .4 * Sculpt.Dice(k, 314), -.05, true); }
            GiraffeHead(m);
        }

        // ---- the rhinoceros: three plates of hide over one another, folds between them
        static readonly double[] RGREY = { .235, .225, .205 }, RDUST = { .345, .325, .285 }, RLINE = { .125, .118, .105 };

        // ---- the warthog
        static readonly double[] WHIDE = { .195, .145, .112 }, WPALE = { .30, .235, .185 }, WHAIR = { .060, .036, .022 };
        static readonly double[,] WLEG = { { .030, 0, .034 }, { -.010, 0, .0300 }, { -.050, .001, .0205 }, { -.078, .002, .0175 }, { -.105, 0, .0135 }, { -.124, .001, .0150 }, { -.134, .003, .0165 }, { -.150, .006, .0190 } };
        static void WarthogTail(Sculpt m) { m.Stick(new[] { C(0, .012, .004), C(0, -.040, -.002), C(0, -.100, 0), C(0, -.150, .002) }, new[] { .0095, .0062, .0046, .0036 }, WHIDE, t => 1, 6); for (int k = 0; k < 14; k++) { double w = k * 2.4; Lock(m, C(0, -.140 - .001 * k, .002), Sculpt.Unit(C(Math.Cos(w) * .26, -1, Math.Sin(w) * .26)), C(Math.Cos(w), 0, Math.Sin(w)), .046, .0040, WHAIR, .9 + .5 * Sculpt.Dice(k, 471), 0, true); } }

        // ---- the lioness lies on her side, her cubs run about
        static readonly double[] LTAWN = { .60, .345, .130 }, LPALE = { .82, .66, .43 }, LDEEP = { .47, .245, .080 };
        static void LionPaw(Sculpt m, double x, double z, double r) { Orb(m, C(x, r * .72, z), r, r * .72, r * 1.15, y => Mix(LTAWN, LPALE, .7), 10, 6); for (int k = 0; k < 4; k++) { double q = (k - 1.5) * .46; Ball(m, x + q * r, r * .46, z + r * (1.06 - .20 * Math.Abs(q)), r * .27, r * .42, r * .36, LPALE); } }
        static void LionessJaw(Sculpt m) => CatJaw(m, LPALE);
        static void LionessTail(Sculpt m) { m.Stick(new[] { C(0, 0, .030), C(0, .002, -.040), C(0, 0, -.180), C(0, 0, -.340), C(0, 0, -.500) }, new[] { .0240, .0200, .0155, .0130, .0110 }, LTAWN, t => 1 - .1 * t, 9); for (int k = 0; k < 22; k++) { double w = k * 2.4; Lock(m, C(Math.Cos(w) * .008, Math.Sin(w) * .008, -.470 - .0016 * k), Sculpt.Unit(C(Math.Cos(w) * .30, Math.Sin(w) * .30, -1)), C(Math.Cos(w), Math.Sin(w), 0), .074, .0105, C(.075, .035, .016), .9 + .4 * Sculpt.Dice(k, 481), 0, true); } }
    }
}
