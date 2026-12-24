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
        static void GiraffeBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.200, .655, .034, .040, .050 }, { -.176, .664, .070, .068, .076 }, { -.105, .676, .092, .088, .090 }, { -.010, .682, .100, .098, .102 }, { .085, .698, .097, .104, .114 }, { .150, .725, .076, .090, .104 }, { .192, .755, .048, .058, .070 } });
            h.Draw(m, 18, 3, (u, w) => Mix(GCREAM, GSOCK, Ease(.4, .9, -Math.Sin(w)))); Patches(m, h, .12, 5.7, 8, 9, .0040, (u, w) => Math.Sin(w) > -.72, (u, w) => Mix(GPATCH, C(.50, .23, .075), Ease(-.1, -.7, Math.Sin(w))), 301);
            m.Stick(new[] { C(0, .712, -.196), C(0, .690, -.212), C(0, .600, -.210), C(0, .515, -.204) }, new[] { .0110, .0085, .0060, .0045 }, GCREAM, t => 1, 6); for (int k = 0; k < 14; k++) { double w = k * 2.4; Lock(m, C(Math.Cos(w) * .004, .520 - .003 * (k % 4), -.204 + Math.Sin(w) * .004), Sculpt.Unit(C(Math.Cos(w) * .16, -1, Math.Sin(w) * .16)), C(Math.Cos(w), 0, Math.Sin(w)), .062 + .016 * Sculpt.Dice(k, 305), .0052, C(.030, .018, .012), .9 + .4 * Sculpt.Dice(k, 306), 0, true); }
        }
        static void GiraffeNeck(Sculpt m)
        {
            var h = new Hide(new[,] { { -.004, -.065, .056, .060, .072 }, { .000, .040, .0465, .052, .058 }, { .000, .180, .0385, .043, .046 }, { .000, .340, .0320, .036, .037 }, { .004, .490, .0285, .032, .032 }, { .012, .590, .0275, .030, .031 }, { .018, .645, .0240, .026, .028 } });
            h.Draw(m, 16, 3, (u, w) => Mix(GCREAM, GSOCK, .6 * Ease(.4, .9, -Math.Sin(w)))); Patches(m, h, .15, 5.75, 11, 6, .0032, (u, w) => true, (u, w) => GPATCH, 311);
            for (int k = 0; k < 60; k++) { double u = .55 + 5.1 * k / 59; double[] p = h.At(u, Math.PI / 2), g = h.Out(u, Math.PI / 2); Lock(m, C((k % 2 * 2 - 1) * .0025, p[1] - .002, p[2] + .004), Sculpt.Unit(C((k % 2 * 2 - 1) * .10, .34, g[2])), C(k % 2 * 2 - 1, .1, -.1), .025 + .006 * Sculpt.Dice(k, 313), .0062, C(.27, .095, .026), .85 + .4 * Sculpt.Dice(k, 314), -.05, true); }
            var head = new Hide(new[,] { { -.034, .652, .020, .024, .026 }, { -.004, .657, .0360, .0335, .0350 }, { .050, .652, .0365, .0310, .0340 }, { .100, .634, .0270, .0235, .0260 }, { .145, .617, .0240, .0205, .0220 }, { .180, .607, .0225, .0185, .0205 }, { .194, .604, .0150, .0125, .0140 } });
            head.Draw(m, 18, 3, (u, w) => Mix(Mix(C(.62, .38, .15), GSOCK, Ease(.1, .7, -Math.Sin(w))), C(.52, .36, .22), Ease(4.3, 5.4, u))); foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .0105 * s, .6135, .1965, .0034, .0050, .0030, INK); m.Stick(new[] { C(.0200 * s, .675, -.006), C(.0235 * s, .715, -.012), C(.0250 * s, .748, -.016) }, new[] { .0115, .0082, .0088 }, C(.58, .34, .13), t => 1, 8); Ball(m, .0250 * s, .7510, -.0160, .0125, .0110, .0125, INK);
                for (int k = 0; k < 5; k++) { double a = .5 + .55 * k; Spot(m, C(.0350 * s, .650 - .010 * Math.Sin(a * 2), .010 + .013 * k), C(s, .05, .05), .0052, 1.2, C(.42, .19, .06)); } for (int k = 0; k < 5; k++) Lock(m, C(.0385 * s, .6735, .058 + .0040 * k), Sculpt.Unit(C(s, .28, .12 * (k - 1))), C(0, 1, 0), .0105, .0016, INK, 1, .2, true); Ball(m, .0330 * s, .6720, .0670, .0075, .0050, .0135, C(.62, .38, .15));
            }
            Eyes(m, .0345, .6620, .0670, .0105); m.Stick(new[] { C(-.0165, .5975, .1880), C(0, .5955, .2000), C(.0165, .5975, .1880) }, new[] { .0016, .0020, .0016 }, C(.18, .10, .06), t => 1, 4); Ears(m, C(.0290, .6700, -.0140), C(1, .22, -.30), C(0, .25, 1), .050, .0165, C(.66, .43, .19), C(.80, .66, .48)); Ball(m, 0, .6800, .0420, .0120, .0110, .0160, C(.62, .38, .15));
        }
        static void GiraffeLeg(Sculpt m)
        {
            var h = new Hide(new[,] { { 0, .030, .0400, .044, .044 }, { .002, -.060, .0340, .040, .038 }, { .001, -.170, .0235, .026, .026 }, { .003, -.262, .0215, .025, .022 }, { .002, -.300, .0215, .024, .022 }, { -.001, -.350, .0165, .017, .018 }, { -.001, -.480, .0150, .016, .016 }, { .001, -.535, .0195, .020, .020 }, { .003, -.556, .0205, .022, .021 } });
            h.Draw(m, 12, 3, (u, w) => Mix(GCREAM, GSOCK, Ease(2, 4.5, u))); Patches(m, h, .3, 3.6, 7, 4, .0032, (u, w) => true, (u, w) => Mix(GPATCH, C(.52, .27, .10), Ease(2, 3.6, u)), 321); foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(.0095 * s, -.548, .004), C(.0115 * s, -.566, .006), C(.0125 * s, -.5795, .009) }, new[] { .0125, .0140, .0148 }, C(.045, .030, .022), t => 1, 8); }
        }

        // ---- the elephant
        static readonly double[] EGREY = { .215, .190, .170 }, EDUST = { .335, .290, .245 }, ELINE = { .115, .098, .088 };
        static void ElephantBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.284, .345, .060, .060, .080 }, { -.250, .345, .122, .112, .130 }, { -.165, .335, .166, .150, .148 }, { -.030, .325, .180, .146, .168 }, { .090, .333, .170, .160, .160 }, { .165, .360, .134, .132, .140 }, { .215, .385, .100, .100, .105 } });
            double[] Skin(double u, double w, double seed) => Mix(EGREY, EDUST, Math.Max(0, Math.Min(1, Dust(u, w, seed) * (.45 + .55 * Ease(-.3, .8, Math.Sin(w)))))); h.Draw(m, 28, 5, (u, w) => Skin(u, w, 1)); foreach (int s in new[] { -1, 1 })
            {
                double W(double a) => s > 0 ? a : Math.PI - a; for (int k = 0; k < 13; k++) Crease(m, h, .9 + .32 * k, W(.75 - .3 * Sculpt.Dice(k, 331)), W(-.85 - .35 * Sculpt.Dice(k, 332)), .010, .0036, ELINE, 333 + k); for (int k = 0; k < 6; k++) Crease(m, h, .45 + .13 * k, W(.9), W(-.4), .006, .0030, ELINE, 351 + k);
            }
            var head = new Hide(new[,] { { .170, .405, .070, .070, .075 }, { .205, .413, .102, .095, .100 }, { .262, .418, .110, .102, .104 }, { .318, .410, .096, .088, .090 }, { .358, .386, .070, .062, .066 }, { .386, .364, .053, .044, .050 }, { .400, .350, .040, .034, .040 } });
            head.Draw(m, 24, 4, (u, w) => Skin(u + 3, w, 2)); for (int k = 0; k < 5; k++) Crease(m, head, 3.7 + .38 * k, .25, Math.PI - .25, .003, .0030, ELINE, 361 + k); foreach (int s in new[] { -1, 1 })
            {
                double[] skin = Mix(EGREY, EDUST, .4); Orb(m, C(.0380 * s, .4860, .2700), .046, .036, .056, y => Mix(EGREY, EDUST, .35 + .4 * Math.Max(0, y)), 12, 7); Ball(m, .0800 * s, .4280, .3340, .0120, .0160, .0190, ELINE); Ball(m, .0880 * s, .4270, .3370, .0058, .0084, .0090, C(.090, .045, .018)); Ball(m, .0915 * s, .4270, .3390, .0036, .0050, .0052, C(.012, .010, .009)); Ball(m, .0935 * s, .4305, .3415, .0018, .0020, .0020, C(.9, .9, .87)); Ball(m, .0860 * s, .4375, .3350, .0105, .0060, .0160, skin);
                for (int k = 0; k < 4; k++) Lock(m, C(.0930 * s, .4365, .329 + .004 * k), Sculpt.Unit(C(s, -.2, .15 * (k - 1))), C(0, 1, 0), .012, .0012, INK, 1, .2, true); Orb(m, C(.0460 * s, .352, .345), .026, .030, .034, y => skin, 10, 6); Orb(m, C(.0560 * s, .3650, .2700), .046, .050, .052, y => skin, 10, 6);
            }
            m.Stick(new[] { C(0, .345, .290), C(0, .312, .345), C(0, .300, .378) }, new[] { .042, .030, .014 }, Mix(EGREY, C(.40, .24, .20), .35), t => 1, 9);
            m.Stick(new[] { C(0, .385, -.276), C(0, .345, -.300), C(.002, .285, -.302), C(-.002, .232, -.298) }, new[] { .0165, .0110, .0080, .0062 }, EGREY, t => 1, 7); for (int k = 0; k < 12; k++) { double w = k * 2.4; Lock(m, C(Math.Cos(w) * .003, .238, -.298 + Math.Sin(w) * .003), Sculpt.Unit(C(Math.Cos(w) * .14, -1, Math.Sin(w) * .14)), C(Math.Cos(w), 0, Math.Sin(w)), .046 + .014 * Sculpt.Dice(k, 371), .0040, C(.035, .028, .025), .9 + .4 * Sculpt.Dice(k, 372), 0, true); }
        }
        // an ear like a great leaf, its root in front; seen from both sides (drawn as it lies on the page: x forward, y up)
        static void ElephantEar(Sculpt m)
        {
            double[,] rim = { { .030, .060 }, { -.010, .098 }, { -.070, .112 }, { -.135, .104 }, { -.186, .070 }, { -.210, .018 }, { -.206, -.040 }, { -.184, -.092 }, { -.146, -.138 }, { -.104, -.170 }, { -.068, -.150 }, { -.034, -.104 }, { .000, -.062 }, { .028, -.030 } }; int n = rim.GetLength(0); const int B = 5;
            for (int face = 0; face < 2; face++)
            {
                int side = face == 0 ? 1 : -1, from = m.Count, first = m.Tri.Count; for (int b = 0; b <= B; b++) for (int k = 0; k < n; k++)
                {
                    double t = b / (double)B, far = Math.Pow(t, .9), x = .028 + (rim[k, 0] - .028) * far, y = .012 + (rim[k, 1] - .012) * far, z = .010 * Math.Sin(k * 1.9) * t * t + .012 * Math.Sin(Math.PI * t * .8) + (b == B ? -.006 : 0) + side * (.0045 - .0030 * t); if (b == 0) { y = .012 + (rim[k, 1] - .012) * .10; }
                    double vein = Math.Abs(Math.Sin(k * 1.55)) * .22 * t; m.Corner(C(x, y, z), C(0, 0, side), Mix(Mix(EGREY, EDUST, .30 + .4 * Dust(k * .7, t * 3, 3)), C(.46, .29, .24), Ease(.72, 1, t) * .55 + (side < 0 ? .12 : 0)), 1 - vein);
                }
                for (int b = 0; b < B; b++) for (int k = 0; k + 1 < n; k++) { int a = from + b * n + k; m.Face(a, a + 1, a + n); m.Face(a + 1, a + n + 1, a + n); } m.Light(from, first);
            }
        }
        static void ElephantLeg(Sculpt m)
        {
            var h = new Hide(new[,] { { 0, .040, .062, .066, .066 }, { 0, -.040, .058, .062, .061 }, { .002, -.110, .0500, .054, .051 }, { .003, -.155, .0470, .051, .048 }, { .002, -.200, .0500, .053, .052 }, { .004, -.236, .0560, .062, .056 }, { .004, -.2485, .0545, .060, .055 } });
            h.Draw(m, 18, 3, (u, w) => Mix(EGREY, EDUST, Dust(u, w, 5) * .6 + .5 * Ease(3.8, 5.5, u))); for (int k = 0; k < 5; k++) Crease(m, h, 2.2 + .42 * k, .15, Math.PI - .15, .003, .0030, ELINE, 381 + k); for (int k = 0; k < 3; k++) Crease(m, h, 2.4 + .5 * k, Math.PI + .2, 2 * Math.PI - .2, .003, .0028, ELINE, 391 + k); Nails(m, -.2360, .008, .0565, .0125, C(.58, .51, .42), 4);
        }
        // one piece of the trunk, as long, as high and as wide as 1; seven of them, one in the other, make it
        static void ElephantTrunk(Sculpt m)
        {
            var h = new Hide(new[,] { { -.46, 0, .16, .16, .16 }, { -.42, 0, .36, .36, .36 }, { -.30, 0, .480, .480, .480 }, { 0, 0, .497, .497, .497 }, { .30, 0, .480, .480, .480 }, { .42, 0, .36, .36, .36 }, { .46, 0, .16, .16, .16 } }); h.Draw(m, 14, 2, (u, w) => Mix(EGREY, EDUST, .25 + .45 * Ease(-.2, .9, Math.Sin(w)))); for (int k = 0; k < 4; k++) Crease(m, h, 2.35 + .43 * k, -.35, Math.PI + .35, .012, .045, ELINE, 397 + k, 14, .010);
        }
        static void ElephantTusks(Sculpt m) { foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0450 * s, .350, .352), C(.0530 * s, .322, .378), C(.0600 * s, .296, .408), C(.0655 * s, .281, .440), C(.0680 * s, .280, .468) }, new[] { .0135, .0130, .0112, .0080, .0030 }, C(.90, .84, .70), t => .82 + .20 * t, 9); }

        // ---- the rhinoceros: three plates of hide over one another, folds between them
        static readonly double[] RGREY = { .235, .225, .205 }, RDUST = { .345, .325, .285 }, RLINE = { .125, .118, .105 };
        static void RhinoBody(Sculpt m)
        {
            double[] Skin(double u, double w, double seed) => Mix(RGREY, RDUST, Math.Max(0, Math.Min(1, Dust(u, w, seed) * (.4 + .6 * Ease(-.3, .8, Math.Sin(w)))))); void Plate(Hide h, int around, int steps, double seed) => h.Draw(m, around, steps, (u, w) => Mix(Skin(u, w, seed), RLINE, .55 * Math.Max(Ease(.5, 0, u), Ease(h.N - 1.5, h.N - 1, u))));
            var barrel = new Hide(new[,] { { -.140, .300, .118, .116, .122 }, { -.060, .298, .130, .124, .134 }, { .040, .298, .129, .122, .132 }, { .125, .304, .112, .114, .120 } }); Plate(barrel, 24, 5, 1); var rump = new Hide(new[,] { { -.236, .295, .038, .050, .060 }, { -.216, .298, .082, .088, .096 }, { -.170, .300, .124, .121, .124 }, { -.122, .300, .1345, .1300, .1340 }, { -.100, .300, .1310, .1275, .1315 }, { -.090, .300, .1140, .1120, .1160 } }); Plate(rump, 24, 3, 2);
            var fore = new Hide(new[,] { { .064, .306, .1130, .1080, .1200 }, { .074, .306, .1305, .1250, .1360 }, { .096, .306, .1340, .1300, .1370 }, { .138, .306, .1190, .1310, .1170 }, { .166, .306, .1050, .1210, .0970 }, { .178, .306, .0880, .1050, .0790 } }); Plate(fore, 24, 3, 3); var neck = new Hide(new[,] { { .150, .316, .088, .092, .092 }, { .182, .320, .0960, .0960, .0960 }, { .206, .320, .0900, .0880, .0900 }, { .228, .320, .0830, .0800, .0840 }, { .250, .318, .0660, .0640, .0680 } }); Plate(neck, 20, 3, 4);
            foreach (int s in new[] { -1, 1 }) { double W(double a) => s > 0 ? a : Math.PI - a; for (int k = 0; k < 5; k++) Crease(m, barrel, .55 + .45 * k, W(.5 - .4 * Sculpt.Dice(k, 401)), W(-.7 - .3 * Sculpt.Dice(k, 402)), .008, .0030, RLINE, 403 + k); for (int k = 0; k < 4; k++) Crease(m, rump, 1.2 + .35 * k, W(.8), W(-.5), .006, .0028, RLINE, 411 + k); foreach (var o in new[] { C(.076 * s, .245, .130), C(.080 * s, .245, -.140) }) Orb(m, o, .058, .080, .066, y => Mix(RGREY, RDUST, .45), 12, 8); }
            m.Stick(new[] { C(0, .345, -.226), C(0, .305, -.246), C(0, .262, -.246), C(0, .240, -.243) }, new[] { .0125, .0085, .0060, .0045 }, RGREY, t => 1, 6); for (int k = 0; k < 8; k++) { double w = k * 2.4; Lock(m, C(0, .244, -.243), Sculpt.Unit(C(Math.Cos(w) * .22, -1, Math.Sin(w) * .22)), C(Math.Cos(w), 0, Math.Sin(w)), .030, .0032, INK, 1.2, 0, true); }
        }
        static void RhinoHead(Sculpt m)
        {
            var h = new Hide(new[,] { { -.036, .002, .072, .066, .074 }, { .020, -.014, .0780, .0680, .0760 }, { .066, -.042, .0680, .0560, .0660 }, { .104, -.070, .0510, .0400, .0530 }, { .140, -.092, .0455, .0340, .0420 }, { .172, -.106, .0400, .0290, .0330 }, { .188, -.112, .0270, .0190, .0220 } });
            h.Draw(m, 20, 4, (u, w) => Mix(Mix(RGREY, RDUST, Dust(u, w, 7) * .8), C(.38, .31, .27), .5 * Ease(4.6, 6, u))); foreach (int s in new[] { -1, 1 }) { for (int k = 0; k < 3; k++) Crease(m, h, .7 + .35 * k, s > 0 ? .3 : Math.PI - .3, s > 0 ? -.9 : Math.PI + .9, .004, .0028, RLINE, 421 + k); Ball(m, .0200 * s, -.0960, .1830, .0050, .0065, .0050, INK); Ball(m, .0560 * s, -.0270, .0900, .0120, .0130, .0175, RLINE); Ball(m, .0600 * s, -.0190, .0890, .0095, .0050, .0150, Mix(RGREY, RDUST, .6)); m.Stick(new[] { C(.0380 * s, -.1210, .118), C(.0330 * s, -.1240, .152), C(.0100 * s, -.1270, .184) }, new[] { .0014, .0022, .0014 }, RLINE, t => 1, 4); }
            Eyes(m, .0610, -.0285, .0925, .0092); double[] horn = C(.40, .34, .26); void Horn(double z, double y, double r, double high, double back) => m.Stick(new[] { C(0, y - .006, z), C(0, y + high * .22, z + .004), C(0, y + high * .55, z + .002 - back * .25), C(0, y + high * .82, z - back * .65), C(0, y + high, z - back) }, new[] { r, r * .80, r * .50, r * .26, r * .06 }, horn, t => .72 + .45 * t, 10);
            Horn(.1520, -.0640, .0270, .108, .010); Horn(.0960, -.0260, .0200, .064, .010); foreach (double z in new[] { .1520, .0960 }) for (int k = 0; k < 12; k++) { double w = 2 * Math.PI * k / 12, r = z > .12 ? .0275 : .0205, y = z > .12 ? -.064 : -.028; Lock(m, C(Math.Cos(w) * r, y - .010, z + Math.Sin(w) * r), Sculpt.Unit(C(-Math.Cos(w) * .2, 1, -Math.Sin(w) * .2)), C(Math.Cos(w), 0, Math.Sin(w)), .020, .0060, horn, .62 + .2 * Sculpt.Dice(k, 431), 0); }
            Ears(m, C(.0480, .0360, -.0020), C(.34, 1, -.05), C(.35, 0, 1), .056, .0185, RGREY, C(.30, .22, .19)); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 4; k++) Lock(m, C((.0660 + .0015 * k) * s, .0880, -.004), Sculpt.Unit(C(s * (.1 + .2 * k), 1, .1)), C(0, 0, 1), .012, .0018, INK, 1, 0, true);
        }
        static void RhinoLeg(Sculpt m)
        {
            var h = new Hide(new[,] { { 0, .040, .056, .060, .060 }, { .001, -.030, .0520, .056, .055 }, { .002, -.085, .0425, .046, .044 }, { .002, -.125, .0380, .041, .039 }, { .002, -.160, .0385, .041, .040 }, { .004, -.186, .0435, .048, .043 }, { .004, -.1985, .0425, .047, .042 } }); h.Draw(m, 16, 3, (u, w) => Mix(RGREY, RDUST, Dust(u, w, 9) * .6 + .5 * Ease(3.8, 5.5, u)));
            for (int k = 0; k < 4; k++) Crease(m, h, 1.9 + .45 * k, .15, Math.PI - .15, .003, .0028, RLINE, 435 + k); Nails(m, -.1880, .006, .0440, .0125, C(.42, .37, .30), 3);
        }

        // ---- the warthog
        static readonly double[] WHIDE = { .195, .145, .112 }, WPALE = { .30, .235, .185 }, WHAIR = { .060, .036, .022 };
        static void WarthogBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.202, .215, .030, .036, .044 }, { -.182, .210, .068, .072, .078 }, { -.115, .203, .092, .096, .095 }, { -.010, .200, .098, .098, .106 }, { .085, .208, .096, .104, .110 }, { .150, .216, .082, .092, .098 }, { .190, .220, .062, .068, .076 } }); h.Draw(m, 20, 3, (u, w) => Mix(WHIDE, WPALE, .8 * Ease(.2, .9, -Math.Sin(w)) + .25 * Dust(u, w, 11)));
            foreach (int s in new[] { -1, 1 }) { double W(double a) => s > 0 ? a : Math.PI - a; for (int k = 0; k < 5; k++) Crease(m, h, 3.4 + .33 * k, W(.6), W(-.6), .005, .0024, C(.10, .072, .055), 441 + k); Pelt(m, h, .5, 5.2, W(-.5), W(1.1), 90, .022, .0014, (u, w) => Mix(WHIDE, WHAIR, .55), 445 + s, .10, .20); foreach (var o in new[] { C(.058 * s, .175, .150), C(.060 * s, .180, -.145) }) Orb(m, o, .036, .060, .048, y => WHIDE, 10, 7); }
            for (int k = 0; k < 120; k++) { double u = 5.7 - 4.6 * k / 119, tall = k < 60 ? 1 : 1 - .62 * (k - 60) / 59.0; double[] p = h.At(u, Math.PI / 2); int s = k % 2 * 2 - 1; Lock(m, C(s * .006 * Sculpt.Dice(k, 451), p[1] - .004, p[2]), Sculpt.Unit(C(s * (.15 + .75 * Sculpt.Dice(k, 452)), .62, -.75)), C(s, .25, 0), (.062 + .022 * Sculpt.Dice(k, 453)) * tall, .0054, Mix(WHAIR, C(.17, .095, .045), Sculpt.Dice(k, 454)), .9 + .3 * Sculpt.Dice(k, 455), .30, true); }
        }
        static void WarthogHead(Sculpt m)
        {
            var h = new Hide(new[,] { { -.046, .002, .060, .054, .064 }, { .000, -.004, .0760, .0620, .0740 }, { .060, -.026, .0740, .0540, .0660 }, { .110, -.044, .0560, .0420, .0520 }, { .155, -.056, .0470, .0340, .0420 }, { .188, -.064, .0420, .0320, .0390 }, { .202, -.067, .0400, .0330, .0370 } }); h.Draw(m, 20, 4, (u, w) => Mix(WHIDE, WPALE, .35 * Dust(u, w, 13) + .4 * Ease(4.4, 6, u)));
            Orb(m, C(0, -.0670, .2050), .0410, .0360, .0125, y => C(.36, .215, .18), 14, 7); foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .0140 * s, -.0640, .2160, .0065, .0085, .0040, INK); Orb(m, C(.0760 * s, -.0260, .0900), .0180, .0160, .0210, y => Mix(WHIDE, INK, .25), 8, 6); Orb(m, C(.0545 * s, -.0440, .1500), .0130, .0120, .0140, y => Mix(WHIDE, INK, .25), 8, 6);
                m.Stick(new[] { C(.0420 * s, -.0760, .165), C(.0640 * s, -.0760, .176), C(.0800 * s, -.0520, .182), C(.0780 * s, -.0220, .176), C(.0660 * s, -.0040, .166) }, new[] { .0100, .0096, .0080, .0056, .0018 }, C(.90, .84, .70), t => .84 + .18 * t, 8); m.Stick(new[] { C(.0420 * s, -.0880, .160), C(.0570 * s, -.0800, .166), C(.0650 * s, -.0630, .168) }, new[] { .0066, .0054, .0014 }, C(.88, .80, .64), t => 1, 6);
                for (int k = 0; k < 13; k++) Lock(m, C(.0640 * s, -.0520 - .0015 * k % .012, .030 + .0062 * k), Sculpt.Unit(C(s * (.70 + .2 * Sculpt.Dice(k, 461)), -.55, -.25)), C(s * .5, .8, 0), .036 + .010 * Sculpt.Dice(k, 462), .0042, C(.74, .66, .54), .85 + .3 * Sculpt.Dice(k, 463), .20, true); Ball(m, .0600 * s, .0330, .0820, .0110, .0060, .0170, WHIDE);
            }
            Eyes(m, .0600, .0240, .0860, .0098); Ears(m, C(.0460, .0360, -.0060), C(.62, 1, -.25), C(.30, 0, 1), .056, .0190, WHIDE, C(.30, .20, .165)); for (int k = 0; k < 34; k++) { int s = k % 2 * 2 - 1; Lock(m, C(s * .012 * Sculpt.Dice(k, 465), .0500 - .002 * Sculpt.Dice(k, 466), .040 - .0026 * k), Sculpt.Unit(C(s * (.2 + .7 * Sculpt.Dice(k, 467)), .75, -.70)), C(s, .25, 0), .044 + .012 * Sculpt.Dice(k, 468), .0050, Mix(WHAIR, C(.17, .095, .045), Sculpt.Dice(k, 469)), .9 + .3 * Sculpt.Dice(k, 470), .28, true); }
        }
        static readonly double[,] WLEG = { { .030, 0, .034 }, { -.010, 0, .0300 }, { -.050, .001, .0205 }, { -.078, .002, .0175 }, { -.105, 0, .0135 }, { -.124, .001, .0150 }, { -.134, .003, .0165 }, { -.150, .006, .0190 } };
        static void WarthogTail(Sculpt m) { m.Stick(new[] { C(0, .012, .004), C(0, -.040, -.002), C(0, -.100, 0), C(0, -.150, .002) }, new[] { .0095, .0062, .0046, .0036 }, WHIDE, t => 1, 6); for (int k = 0; k < 14; k++) { double w = k * 2.4; Lock(m, C(0, -.140 - .001 * k, .002), Sculpt.Unit(C(Math.Cos(w) * .26, -1, Math.Sin(w) * .26)), C(Math.Cos(w), 0, Math.Sin(w)), .046, .0040, WHAIR, .9 + .5 * Sculpt.Dice(k, 471), 0, true); } }

        // ---- the lioness lies on her side, her cubs run about
        static readonly double[] LTAWN = { .60, .345, .130 }, LPALE = { .82, .66, .43 }, LDEEP = { .47, .245, .080 };
        static void LionessBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.410, .095, .040, .050, .060 }, { -.370, .112, .100, .096, .104 }, { -.280, .124, .148, .122, .124 }, { -.120, .120, .138, .108, .120 }, { .040, .128, .136, .114, .128 }, { .190, .150, .142, .126, .148 }, { .300, .188, .112, .108, .140 }, { .370, .228, .086, .086, .100 }, { .404, .250, .064, .064, .070 } });
            h.Draw(m, 24, 3, (u, w) => { double side = -Math.Cos(w), low = Ease(-.05, -.75, Math.Sin(w) - .30 * side); return Mix(Mix(LTAWN, LDEEP, .55 * Ease(.75, 1, Math.Sin(w))), LPALE, low); });
            // the haunch she shows, the thigh of the other side, her forelegs before her, a hind paw beside
            double[] Limbs(double y) => Mix(LTAWN, LPALE, .7 * Ease(-.2, -.9, y)); Orb(m, C(-.115, .125, -.235), .082, .105, .138, Limbs, 16, 10); Orb(m, C(.095, .105, -.240), .074, .095, .125, Limbs, 14, 9); foreach (int s in new[] { -1, 1 }) Orb(m, C(.096 * s, .125, .215), .058, .098, .086, Limbs, 14, 9);
            foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(.090 * s, .085, .215), C(.086 * s, .048, .300), C(.081 * s, .036, .400), C(.080 * s, .031, .505) }, new[] { .050, .040, .0320, .0290 }, LTAWN, t => 1 + .12 * t, 11); LionPaw(m, .080 * s, .515, .0360); }
            m.Stick(new[] { C(-.170, .060, -.255), C(-.188, .036, -.200), C(-.196, .028, -.130) }, new[] { .046, .032, .0260 }, LTAWN, t => 1 + .1 * t, 10); LionPaw(m, -.198, -.118, .0310); for (int k = 0; k < 24; k++) { double x = (k % 12 - 5.5) * .0125; Lock(m, C(x, .150 - .012 * (k / 12) - Math.Abs(x) * .4, .300 + .012 * (k / 12) - Math.Abs(x) * .4), Sculpt.Unit(C(x * 5, -1, .10)), C(x * 6, .1, 1), .046, .0105, LPALE, .9 + .2 * Sculpt.Dice(k, 475), 0); }
        }
        static void LionPaw(Sculpt m, double x, double z, double r) { Orb(m, C(x, r * .72, z), r, r * .72, r * 1.15, y => Mix(LTAWN, LPALE, .7), 10, 6); for (int k = 0; k < 4; k++) { double q = (k - 1.5) * .46; Ball(m, x + q * r, r * .46, z + r * (1.06 - .20 * Math.Abs(q)), r * .27, r * .42, r * .36, LPALE); } }
        static void LionessHead(Sculpt m) => CatHead(m, LTAWN, LPALE, LDEEP, C(.66, .40, .070), true, null);
        // the head of a great cat, its mouth's lower half apart; round ears if wanted, marks on its brow and cheeks if it is spotted
        static void CatHead(Sculpt m, double[] fur, double[] pale, double[] deep, double[] iris, bool ears, double[] marks, bool small = false)
        {
            var h = new Hide(new[,] { { -.056, .006, .062, .062, .072 }, { -.012, .026, .0920, .0840, .0900 }, { .048, .042, .1000, .0900, .0880 }, { .106, .038, .0840, .0720, .0680 }, { .150, .018, .0610, .0480, .0460 }, { .200, .008, .0530, .0380, .0360 }, { .236, .004, .0390, .0280, .0290 }, { .250, .002, .0240, .0170, .0190 } });
            h.Draw(m, small ? 16 : 24, small ? 2 : 4, (u, w) => Mix(Mix(fur, deep, .45 * Ease(.7, 1, Math.Sin(w)) * Ease(3.6, 2.5, u)), pale, Math.Max(Ease(.05, .55, -Math.Sin(w)), Ease(4.0, 4.8, u) * Ease(.75, .25, Math.Sin(w)))));
            Orb(m, C(0, .0250, .2440), .0220, .0135, .0150, y => C(.20, .075, .055), 10, 6); m.Stick(new[] { C(0, .0150, .2560), C(0, -.0040, .2590) }, new[] { .0018, .0014 }, INK, t => 1, 4); foreach (int s in new[] { -1, 1 })
            {
                Orb(m, C(.0250 * s, -.0010, .2270), .0290, .0240, .0300, y => Mix(pale, C(.92, .84, .70), .6), 10, 7); m.Stick(new[] { C(0, -.0040, .2580), C(.0200 * s, -.0180, .2520), C(.0420 * s, -.0190, .2300) }, new[] { .0016, .0019, .0012 }, INK, t => 1, 4); for (int k = 0; k < 6; k++) Spot(m, C((.0330 + .0052 * (k % 3)) * s, .0040 - .0085 * (k / 3), .2470 - .0060 * (k % 3)), Sculpt.Unit(C(s * .7, .1, .75)), .0016, 1, INK);
                m.Stick(new[] { C(.0400 * s, .0620, .1590), C(.0360 * s, .0440, .1800), C(.0300 * s, .0320, .2040) }, new[] { .0036, .0030, .0012 }, C(.16, .070, .028), t => 1, 5); Ball(m, .0580 * s, .0560, .1480, .0120, .0065, .0210, pale); Ball(m, .0560 * s, .0910, .1420, .0140, .0065, .0230, fur); Spot(m, C(.0480 * s, .1020, .118), Sculpt.Unit(C(s * .4, 1, .5)), .0100, 1.2, pale);
            }
            Gaze(m, .0550, .0740, .1500, .0175, iris, .62, .62); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0640 * s, .0830, .1360), C(.0610 * s, .0860, .1560), C(.0470 * s, .0700, .1720) }, new[] { .0024, .0030, .0020 }, C(.10, .045, .020), t => 1, 5); Whiskers(m, .0420, .0020, .2320, .085, C(.93, .90, .84), 4);
            if (marks != null) for (int k = 0; k < (small ? 26 : 46); k++) { double u = 1.2 + 2.6 * ((k * .7548777 + .3) % 1), w = -.25 + (Math.PI + .5) * ((k * .5698403 + .7) % 1); if (u > 3.2 && Math.Abs(Math.Cos(w)) < .5) continue; Spot(m, h.At(u, w), h.Out(u, w), .0062 + .0030 * Sculpt.Dice(k, 501), 1.3, marks); }
            if (ears) foreach (int s in new[] { -1, 1 }) { Orb(m, C(.0780 * s, .1240, .0240), .0360, .0420, .0170, y => deep, 12, 8); Orb(m, C(.0790 * s, .1220, .0335), .0265, .0310, .0105, y => C(.62, .43, .27), 10, 7); for (int k = 0; k < 6; k++) Lock(m, C((.0560 + .004 * k) * s, .0980 + .003 * k, .0400), Sculpt.Unit(C(s * (.10 + .10 * k), 1, .25)), C(0, 0, 1), .036, .0060, pale, .95, 0, true); }
        }
        static void LionessJaw(Sculpt m) => CatJaw(m, LPALE);
        static void CatJaw(Sculpt m, double[] pale)
        {
            var h = new Hide(new[,] { { -.020, -.006, .048, .010, .026 }, { .030, -.010, .0460, .009, .024 }, { .085, -.010, .0400, .009, .022 }, { .122, -.007, .0290, .008, .018 }, { .138, -.004, .0150, .005, .010 } }); h.Draw(m, 16, 3, (u, w) => Mix(pale, C(.55, .12, .12), Ease(.55, .85, Math.Sin(w)))); Orb(m, C(0, .0040, .062), .0240, .0055, .0520, y => C(.74, .22, .22), 10, 6);
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0230 * s, -.001, .1150), C(.0240 * s, .014, .1190), C(.0235 * s, .025, .1170) }, new[] { .0058, .0042, .0008 }, C(.93, .90, .80), t => 1, 6); for (int k = 0; k < 5; k++) Ball(m, (k - 2) * .0072, .004, .1290 - Math.Abs(k - 2) * .0014, .0034, .0052, .0028, C(.93, .90, .80));
        }
        static void LionessTail(Sculpt m) { m.Stick(new[] { C(0, 0, .030), C(0, .002, -.040), C(0, 0, -.180), C(0, 0, -.340), C(0, 0, -.500) }, new[] { .0240, .0200, .0155, .0130, .0110 }, LTAWN, t => 1 - .1 * t, 9); for (int k = 0; k < 22; k++) { double w = k * 2.4; Lock(m, C(Math.Cos(w) * .008, Math.Sin(w) * .008, -.470 - .0016 * k), Sculpt.Unit(C(Math.Cos(w) * .30, Math.Sin(w) * .30, -1)), C(Math.Cos(w), Math.Sin(w), 0), .074, .0105, C(.075, .035, .016), .9 + .4 * Sculpt.Dice(k, 481), 0, true); } }
        static void LionCub(Sculpt m)
        {
            var h = new Hide(new[,] { { -.250, .290, .040, .046, .056 }, { -.222, .288, .086, .080, .092 }, { -.130, .274, .108, .110, .112 }, { .000, .270, .112, .112, .118 }, { .110, .282, .108, .108, .118 }, { .190, .320, .088, .084, .100 }, { .230, .350, .070, .066, .076 } }); h.Draw(m, 20, 3, (u, w) => Mix(Mix(LTAWN, LDEEP, .4 * Ease(.7, 1, Math.Sin(w))), LPALE, Ease(.15, .75, -Math.Sin(w))));
            int n = 0; foreach (int s in new[] { -1, 1 }) for (int line = 0; line < 3; line++) for (int k = 0; k < 7; k++, n++) { double u = .9 + .62 * k + .3 * (line % 2), a = 1.15 - .5 * line + .15 * (Sculpt.Dice(n, 491) - .5), w = s > 0 ? a : Math.PI - a; Spot(m, h.At(u, w), h.Out(u, w), .0085 + .004 * Sculpt.Dice(n, 492), 1.3, LDEEP); } foreach (int s in new[] { -1, 1 }) foreach (var o in new[] { C(.062 * s, .235, .150), C(.066 * s, .240, -.155) }) Orb(m, o, .050, .070, .062, y => Mix(LTAWN, LPALE, .3), 10, 7);
            var head = new Hide(new[,] { { .170, .372, .066, .066, .072 }, { .210, .386, .1040, .1000, .0980 }, { .280, .394, .1220, .1100, .1060 }, { .345, .384, .1040, .0880, .0860 }, { .390, .358, .0740, .0540, .0560 }, { .436, .345, .0560, .0400, .0420 }, { .466, .342, .0400, .0290, .0310 }, { .478, .341, .0240, .0170, .0190 } });
            head.Draw(m, 22, 3, (u, w) => Mix(Mix(LTAWN, LDEEP, .4 * Ease(.7, 1, Math.Sin(w)) * Ease(3.6, 2.5, u)), LPALE, Math.Max(Ease(.05, .55, -Math.Sin(w)), Ease(3.7, 4.5, u) * Ease(.75, .2, Math.Sin(w))))); Orb(m, C(0, .3630, .4720), .0200, .0125, .0125, y => C(.30, .11, .09), 10, 6);
            foreach (int s in new[] { -1, 1 }) { Orb(m, C(.0260 * s, .3420, .4560), .0280, .0230, .0260, y => Mix(LPALE, C(.92, .84, .70), .6), 9, 6); m.Stick(new[] { C(0, .3380, .4830), C(.0200 * s, .3250, .4760), C(.0380 * s, .3240, .4580) }, new[] { .0015, .0018, .0011 }, INK, t => 1, 4); Ball(m, .0600 * s, .4020, .3860, .0130, .0070, .0200, LPALE); Orb(m, C(.0820 * s, .4860, .2700), .0420, .0440, .0180, y => LDEEP, 12, 8); Orb(m, C(.0830 * s, .4840, .2800), .0300, .0320, .0110, y => C(.64, .45, .29), 10, 7); }
            Gaze(m, .0610, .4200, .3860, .0200, C(.40, .32, .13), .74, .74); Whiskers(m, .0420, .3440, .4560, .070, C(.93, .90, .84), 3);
            m.Stick(new[] { C(0, .300, -.225), C(0, .290, -.290), C(0, .245, -.370), C(0, .195, -.435) }, new[] { .0220, .0165, .0130, .0110 }, LTAWN, t => 1, 8); for (int k = 0; k < 12; k++) { double w = k * 2.4; Lock(m, C(Math.Cos(w) * .005, .203, -.426 + Math.Sin(w) * .005), Sculpt.Unit(C(Math.Cos(w) * .25, -.62, -.72 + Math.Sin(w) * .2)), C(Math.Cos(w), Math.Sin(w), 0), .040, .0090, C(.12, .055, .022), .9 + .3 * Sculpt.Dice(k, 495), 0, true); }
        }
    }
}
