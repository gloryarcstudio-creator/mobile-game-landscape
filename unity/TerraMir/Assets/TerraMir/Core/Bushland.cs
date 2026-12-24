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
        static void KuduBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.184, .326, .028, .030, .040 }, { -.168, .322, .056, .058, .068 }, { -.110, .312, .069, .074, .080 }, { -.020, .300, .074, .084, .090 }, { .070, .306, .070, .090, .092 }, { .125, .328, .054, .072, .084 }, { .168, .356, .036, .046, .054 } });
            h.Draw(m, 18, 3, (u, w) => Mix(Mix(KHIDE, KDARK, .5 * Ease(.75, 1, Math.Sin(w))), C(.42, .33, .24), Ease(.45, .95, -Math.Sin(w)))); foreach (int s in new[] { -1, 1 })
            {
                double W(double a) => s > 0 ? a : Math.PI - a; for (int k = 0; k < 7; k++) Crease(m, h, 1.05 + .50 * k, W(1.45), W(-.15 - .30 * Sculpt.Dice(k, 521)), .003, .0072, KWHITE, 522 + k, 8); Orb(m, C(.042 * s, .272, -.112), .027, .052, .042, y => KHIDE, 10, 7); Orb(m, C(.040 * s, .275, .108), .024, .050, .034, y => KHIDE, 10, 7);
            }
            for (int k = 0; k < 46; k++) { double u = .8 + 5 * k / 45.0; double[] p = h.At(u, Math.PI / 2); int s = k % 2 * 2 - 1; Lock(m, C(s * .0015, p[1] - .002, p[2]), Sculpt.Unit(C(s * .18, 1, -.75)), C(s, .2, 0), .017 + .010 * Ease(3.5, 5.5, u), .0042, k % 3 == 0 ? KWHITE : KDARK, .9 + .3 * Sculpt.Dice(k, 531), 0, true); }
        }
        static void KuduHead(Sculpt m)
        {
            var neck = new Hide(new[,] { { -.028, -.030, .042, .046, .056 }, { .012, .036, .0375, .042, .050 }, { .044, .100, .0320, .036, .041 }, { .072, .154, .0275, .031, .033 }, { .094, .196, .0245, .027, .027 } }); neck.Draw(m, 14, 3, (u, w) => Mix(KHIDE, KDARK, .45 * Ease(.4, 1, -Math.Sin(w))));
            var head = new Hide(new[,] { { .078, .202, .018, .021, .025 }, { .102, .207, .0310, .0290, .0330 }, { .140, .198, .0290, .0255, .0290 }, { .176, .184, .0225, .0195, .0215 }, { .208, .171, .0215, .0175, .0190 }, { .228, .165, .0170, .0135, .0150 }, { .237, .162, .0100, .0080, .0090 } });
            head.Draw(m, 16, 4, (u, w) => Mix(Mix(KHIDE, KDARK, .5 * Ease(.5, 1, Math.Sin(w))), KWHITE, Ease(4.5, 5.0, u) * Ease(.1, -.35, Math.Sin(w)))); foreach (int s in new[] { -1, 1 }) { Streak(m, head, 1.75, s > 0 ? .55 : Math.PI - .55, 2.35, s > 0 ? 1.45 : Math.PI - 1.45, 0, .0062, KWHITE); Ball(m, .0115 * s, .1690, .2335, .0036, .0050, .0036, INK); for (int k = 0; k < 2; k++) Spot(m, head.At(2.75 + .3 * k, s > 0 ? -.05 : Math.PI + .05), head.Out(2.75 + .3 * k, s > 0 ? -.05 : Math.PI + .05), .0038, 1.2, KWHITE); }
            Orb(m, C(0, .1665, .2325), .0125, .0085, .0075, y => C(.05, .035, .028), 10, 6); Eyes(m, .0275, .2085, .1360, .0074); Ears(m, C(.0240, .2220, .0960), C(1, .42, -.15), C(0, .15, 1), .062, .0190, KHIDE, C(.74, .62, .50));
        }
        // the bull's horns: two and a half turns, their points light; and the fringe under his neck
        static readonly double[,] SPIRAL = { { .122, .240, .017 }, { .102, .258, .010 }, { .076, .265, .010 }, { .060, .268, .026 }, { .060, .278, .050 }, { .074, .298, .062 }, { .085, .321, .054 }, { .076, .339, .038 }, { .054, .348, .033 }, { .034, .353, .046 }, { .028, .361, .067 }, { .036, .377, .081 }, { .046, .397, .081 }, { .043, .416, .071 }, { .028, .429, .066 }, { .011, .438, .072 }, { .000, .447, .088 } };
        static void KuduHorns(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 }) { var at = new List<double[]>(); for (int k = 0; k < 17; k++) at.Add(C(SPIRAL[k, 0], SPIRAL[k, 1], SPIRAL[k, 2] * s)); double Wide(int k) => .0136 * (1 - .80 * k / 16.0); var low = new List<double>(); for (int k = 0; k < 14; k++) low.Add(Wide(k)); m.Stick(at.GetRange(0, 14), low, C(.105, .070, .045), t => .85 + .5 * t, 8); m.Stick(at.GetRange(13, 4), new[] { Wide(13), Wide(14), Wide(15), .0012 }, C(.80, .74, .62), t => 1, 7); }
            for (int k = 0; k < 40; k++) { double t = (k + .5) / 40, x = .012 + .085 * t, y = -.028 + .165 * t; int s = k % 2 * 2 - 1; Lock(m, C(x + .012, y - .004, s * .004), Sculpt.Unit(C(.35, -1, s * .16)), C(.8, .2, s), .040 * (1.1 - .5 * t), .0048, k % 4 == 0 ? KWHITE : C(.10, .070, .048), .9 + .4 * Sculpt.Dice(k, 535), 0, true); }
        }
        static readonly double[,] KLEG = { { .018, 0, .031 }, { -.020, .002, .0270 }, { -.080, .003, .0180 }, { -.128, .003, .0165 }, { -.160, 0, .0120 }, { -.225, 0, .0110 }, { -.248, .002, .0140 }, { -.256, .003, .0150 }, { -.280, .007, .0185 } };
        static void KuduTail(Sculpt m) { m.Stick(new[] { C(0, .006, 0), C(0, -.040, -.004), C(0, -.075, -.002) }, new[] { .0085, .0060, .0045 }, KHIDE, t => 1, 6); for (int k = 0; k < 16; k++) { double t = k / 15.0; int s = k % 2 * 2 - 1; Lock(m, C(s * .003, -.030 - .045 * t, -.003), Sculpt.Unit(C(s * .35, -1, k % 4 < 2 ? .15 : -.25)), C(s, 0, k % 4 < 2 ? 1 : -1), .040, .0056, k % 4 < 2 ? KWHITE : KDARK, .95, 0, true); } }

        // ---- the hippopotamus, up to its back in the water
        static readonly double[] BGMHIDE = { .235, .175, .215 }, BGMPINK = { .47, .285, .300 }, BGMLINE = { .135, .095, .120 };
        static double[] BgmSkin(double u, double w, double seed) => Mix(BGMHIDE, C(.33, .265, .325), .15 + .7 * Math.Max(0, Dust(u, w, seed) * Ease(-.4, .8, Math.Sin(w))));
        static void HippoBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.292, .000, .046, .046, .050 }, { -.266, .002, .100, .080, .085 }, { -.165, .005, .147, .110, .115 }, { .000, .005, .156, .115, .120 }, { .125, .010, .146, .110, .118 }, { .215, .018, .120, .092, .102 }, { .284, .020, .092, .070, .078 } }); h.Draw(m, 28, 4, (u, w) => Mix(BgmSkin(u, w, 1), BGMPINK, .75 * Ease(.35, .9, -Math.Sin(w))));
            for (int k = 0; k < 4; k++) Crease(m, h, 4.75 + .32 * k, .10, Math.PI - .10, .004, .0050, BGMLINE, 541 + k, 14); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 4; k++) Crease(m, h, 1.4 + .8 * k, s > 0 ? .7 : Math.PI - .7, s > 0 ? -.2 : Math.PI + .2, .012, .0034, BGMLINE, 551 + k); m.Stick(new[] { C(0, .040, -.284), C(0, .018, -.310), C(0, -.014, -.312) }, new[] { .016, .011, .006 }, BGMHIDE, t => 1, 7);
        }
        static void HippoHead(Sculpt m)
        {
            double[] gum = C(.62, .235, .240); var h = new Hide(new[,] { { -.050, .018, .074, .056, .056 }, { -.005, .028, .0880, .0600, .0600 }, { .055, .024, .0830, .0520, .0540 }, { .115, .020, .0780, .0420, .0480 }, { .175, .024, .0960, .0470, .0560 }, { .222, .020, .0960, .0430, .0530 }, { .250, .010, .0720, .0290, .0380 }, { .260, .004, .0400, .0150, .0220 } });
            h.Draw(m, 26, 4, (u, w) => Mix(Mix(BgmSkin(u, w, 2), BGMPINK, .55 * Ease(3.6, 4.6, u) + .3 * Ease(.2, .7, -Math.Sin(w))), gum, Ease(1.8, 2.3, u) * Ease(6.0, 5.6, u) * Ease(.74, .88, -Math.Sin(w))));
            foreach (int s in new[] { -1, 1 })
            {
                Orb(m, C(.0560 * s, .0740, .0300), .0270, .0260, .0330, y => BgmSkin(1, 1.2, 3), 12, 8); Ball(m, .0740 * s, .0860, .0400, .0105, .0125, .0140, C(.34, .17, .075)); Ball(m, .0800 * s, .0865, .0425, .0062, .0075, .0080, INK); Ball(m, .0835 * s, .0910, .0465, .0026, .0028, .0028, C(.92, .92, .90)); Ball(m, .0700 * s, .0985, .0380, .0140, .0065, .0200, BGMHIDE);
                Orb(m, C(.0360 * s, .0600, .2180), .0215, .0170, .0270, y => Mix(BGMHIDE, BGMPINK, .4), 10, 7); Ball(m, .0370 * s, .0700, .2340, .0105, .0072, .0085, C(.045, .025, .030)); m.Stick(new[] { C(.0680 * s, -.0180, .2200), C(.0700 * s, -.0440, .2250), C(.0680 * s, -.0600, .2210) }, new[] { .0115, .0095, .0040 }, C(.90, .85, .70), t => 1, 8); m.Stick(new[] { C(.0230 * s, -.0180, .2350), C(.0230 * s, -.0400, .2400) }, new[] { .0080, .0050 }, C(.90, .85, .70), t => 1, 7);
                for (int k = 0; k < 12; k++) { double a = -.6 + 1.6 * ((k * .7549) % 1), b = .8 * ((k * .5698) % 1); Lock(m, C((.0500 + .036 * b) * s, .0140 + .020 * a, .2480 - .030 * b), Sculpt.Unit(C(s * (.4 + .4 * b), -.10, .8 - .5 * b)), C(0, 1, 0), .017, .0011, C(.10, .070, .070), 1, .3, true); }
            }
            Ears(m, C(.0660, .0700, -.0220), C(.75, 1, -.30), C(.40, 0, 1), .038, .0150, BGMHIDE, C(.52, .30, .30)); for (int k = 0; k < 3; k++) Crease(m, h, .35 + .30 * k, .3, Math.PI - .3, .003, .0036, BGMLINE, 561 + k, 12);
        }
        static void HippoJaw(Sculpt m)
        {
            double[] gum = C(.62, .235, .240); var h = new Hide(new[,] { { -.010, -.036, .078, .018, .032 }, { .050, -.038, .0780, .0170, .0320 }, { .115, -.036, .0800, .0165, .0330 }, { .180, -.034, .0950, .0180, .0360 }, { .226, -.032, .0900, .0180, .0330 }, { .252, -.030, .0620, .0140, .0230 }, { .262, -.029, .0340, .0090, .0140 } });
            h.Draw(m, 22, 4, (u, w) => Mix(Mix(BgmSkin(u, w, 4), BGMPINK, .55 + .3 * Ease(.1, .8, -Math.Sin(w))), gum, Ease(.62, .80, Math.Sin(w)) * Ease(5.4, 4.9, u))); Orb(m, C(0, -.0170, .130), .0420, .0110, .0800, y => C(.70, .29, .29), 12, 6);
            foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(.0640 * s, -.0240, .2050), C(.0700 * s, .0060, .2160), C(.0700 * s, .0300, .2140), C(.0660 * s, .0440, .2050) }, new[] { .0130, .0120, .0088, .0026 }, C(.90, .85, .70), t => .86 + .16 * t, 8); m.Stick(new[] { C(.0200 * s, -.0220, .2280), C(.0200 * s, .0020, .2440), C(.0200 * s, .0130, .2500) }, new[] { .0078, .0066, .0026 }, C(.90, .85, .70), t => 1, 7); for (int k = 0; k < 4; k++) Ball(m, .0640 * s, -.0190, .070 + .024 * k, .0090, .0080, .0105, C(.86, .80, .66)); }
        }

        // ---- the okapi
        static readonly double[] OKHIDE = { .100, .030, .016 }, OKSHINE = { .170, .056, .028 }, OKWHITE = { .88, .83, .75 };
        static void OkapiBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.264, .362, .032, .042, .052 }, { -.242, .358, .070, .078, .086 }, { -.165, .354, .088, .096, .102 }, { -.035, .360, .086, .098, .102 }, { .095, .378, .080, .094, .104 }, { .175, .402, .062, .076, .092 }, { .242, .436, .042, .050, .058 } }); h.Draw(m, 20, 3, (u, w) => Mix(OKHIDE, OKSHINE, Ease(.1, .8, Math.Sin(w)) * (.4 + .6 * Dust(u, w, 21))));
            foreach (int s in new[] { -1, 1 }) { double W(double a) => s > 0 ? a : Math.PI - a; Orb(m, C(.047 * s, .285, -.152), .026, .060, .054, y => OKHIDE, 12, 8); Orb(m, C(.048 * s, .310, .140), .030, .066, .046, y => OKHIDE, 12, 8); for (int k = 0; k < 9; k++) Streak(m, h, .40, W(.95 - .205 * k), 2.20 + .22 * Math.Sin(k * 1.9) - .07 * Math.Abs(k - 4), W(.55 - .185 * k), .10 * s, .0105, OKWHITE, 9, .0016); }
            m.Stick(new[] { C(0, .412, -.262), C(0, .380, -.286), C(0, .325, -.290) }, new[] { .0095, .0066, .0050 }, OKHIDE, t => 1, 6); for (int k = 0; k < 10; k++) { double w = k * 2.4; Lock(m, C(0, .330, -.290), Sculpt.Unit(C(Math.Cos(w) * .20, -1, Math.Sin(w) * .20)), C(Math.Cos(w), 0, Math.Sin(w)), .036, .0042, C(.030, .012, .008), 1.1, 0, true); }
        }
        static readonly double[,] OLEG = { { .030, 0, .036 }, { .004, .001, .0320 }, { -.012, .002, .0300 }, { -.020, .002, .0290 }, { -.028, .002, .0280 }, { -.036, .002, .0270 }, { -.044, .002, .0262 }, { -.052, .002, .0254 }, { -.060, .003, .0246 }, { -.068, .003, .0238 }, { -.076, .003, .0230 }, { -.084, .003, .0222 }, { -.092, .003, .0214 }, { -.104, .003, .0205 }, { -.140, .003, .0195 }, { -.158, .003, .0180 }, { -.180, .001, .0135 }, { -.236, 0, .0125 }, { -.244, .001, .0140 }, { -.262, .002, .0165 }, { -.276, .003, .0170 }, { -.305, .008, .0205 } };
        static double[] OkapiSock(double y) => y > -.098 ? (y > -.006 || Math.Sin((y + .004) * 2 * Math.PI / .0320) > .1 ? OKHIDE : OKWHITE) : y < -.240 ? C(.045, .022, .016) : y > -.162 && y < -.138 ? Mix(OKWHITE, OKHIDE, .35) : OKWHITE;
        static void OkapiHead(Sculpt m)
        {
            var neck = new Hide(new[,] { { -.040, -.036, .044, .050, .058 }, { .026, .042, .0400, .045, .052 }, { .088, .116, .0350, .039, .044 }, { .140, .186, .0300, .033, .035 }, { .172, .244, .0260, .028, .028 } }); neck.Draw(m, 14, 3, (u, w) => Mix(OKHIDE, OKSHINE, .7 * Ease(.2, .9, -Math.Sin(w))));
            var head = new Hide(new[,] { { .146, .264, .020, .024, .028 }, { .174, .268, .0350, .0315, .0350 }, { .214, .258, .0330, .0270, .0310 }, { .254, .245, .0255, .0205, .0230 }, { .290, .235, .0235, .0180, .0200 }, { .312, .230, .0185, .0140, .0155 }, { .321, .228, .0110, .0080, .0095 } });
            head.Draw(m, 18, 4, (u, w) => Mix(Mix(C(.66, .54, .41), OKHIDE, Ease(.45, .85, Math.Sin(w)) * Ease(4.6, 3.6, u)), C(.030, .020, .018), Ease(3.5, 4.3, u))); foreach (int s in new[] { -1, 1 }) { Ball(m, .0120 * s, .2360, .3150, .0040, .0050, .0036, C(.008, .006, .006)); m.Stick(new[] { C(.0150 * s, .2920, .1800), C(.0165 * s, .3120, .1720), C(.0165 * s, .3260, .1660) }, new[] { .0080, .0062, .0040 }, OKHIDE, t => .9 + .6 * t, 7); }
            Eyes(m, .0310, .2680, .2140, .0088); Ears(m, C(.0270, .2820, .1640), C(.90, .80, -.25), C(.10, .10, 1), .066, .0215, OKHIDE, C(.42, .27, .19));
        }

        // ---- jaguar and leopard
        static readonly double[] JGOLD = { .70, .345, .075 }, JPALE = { .87, .73, .49 }, JCORE = { .47, .190, .030 }, JINK = { .030, .017, .010 };
        static void JaguarBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.374, .312, .046, .050, .060 }, { -.342, .310, .104, .094, .106 }, { -.245, .306, .140, .122, .126 }, { -.080, .298, .146, .116, .130 }, { .100, .302, .148, .126, .134 }, { .235, .316, .130, .118, .128 }, { .325, .338, .100, .092, .102 }, { .378, .354, .068, .064, .070 } });
            h.Draw(m, 24, 3, (u, w) => Mix(JGOLD, JPALE, Ease(.35, .85, -Math.Sin(w)))); Rosettes(m, h, .55, 6.6, 11, 8, .0300, JINK, JCORE, true, 571); foreach (int s in new[] { -1, 1 }) foreach (double z in new[] { .215, -.235 }) { Orb(m, C(.086 * s, .245, z), .060, .098, .088, y => Mix(JGOLD, JPALE, .4 * Ease(0, -1, y)), 14, 9); for (int k = 0; k < 9; k++) { double a = k * 2.4, r = .30 + .55 * ((k * .618) % 1); var g = Sculpt.Unit(C(s * 1.15, Math.Sin(a) * r, Math.Cos(a) * r)); Spot(m, C(.086 * s + g[0] * .0605, .245 + g[1] * .0985, z + g[2] * .0885), Sculpt.Unit(C(g[0] / .06, g[1] / .098, g[2] / .088)), .0125, 1.2, JINK); } }
        }
        static void JaguarHead(Sculpt m) { Placed(m, q => CatHead(q, JGOLD, JPALE, JCORE, C(.70, .50, .10), true, JINK), .93, 0, -.045, -.040); Placed(m, q => CatJaw(q, JPALE), .93, 0, -.0690, .0700); }
        static double[] Ringed(double u, double w, double every, double from, double[] fur) => Math.Sin(u * 2 * Math.PI / every) > .25 && (u > from || Math.Sin(w * 2 + Math.Floor(u / every) * 1.3) > -.2) ? JINK : fur;
        static void JaguarTail(Sculpt m) => Trail(m, new[,] { { .004, .030, .034 }, { .000, -.050, .0310 }, { -.004, -.130, .0285 }, { -.016, -.225, .0270 }, { -.036, -.315, .0260 }, { -.064, -.405, .0255 }, { -.100, -.490, .0250 }, { -.122, -.534, .0150 } }, (u, w) => u > 6.1 ? JINK : Ringed(u, w, .66, 3.4, JGOLD), 10, 6);
        static void JaguarLeg(Sculpt m) { Limb(m, .248, .0350, JGOLD, JPALE, .84, null); for (int k = 0; k < 12; k++) { double a = k * 2.4, y = -.020 - .160 * k / 11, r = .035 * (y > -.10 ? 1.16 : .82); var g = C(Math.Cos(a), 0, Math.Sin(a)); Spot(m, C(g[0] * r * .93, y, g[2] * r * 1.09), g, .0100, 1, JINK); } }
        static readonly double[] PGOLD = { .70, .43, .135 }, PCORE = { .52, .270, .060 };
        static void LeopardBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.156, .080, .012, .016, .018 }, { -.138, .077, .038, .035, .036 }, { -.075, .072, .055, .048, .050 }, { .025, .070, .054, .046, .049 }, { .095, .078, .047, .043, .046 }, { .148, .094, .033, .032, .034 } }); h.Draw(m, 20, 3, (u, w) => Mix(PGOLD, JPALE, Ease(.35, .85, -Math.Sin(w)))); Rosettes(m, h, .5, 4.7, 10, 7, .0126, JINK, PCORE, false, 581);
            foreach (int s in new[] { -1, 1 }) foreach (double z in new[] { .106, -.104 }) { Orb(m, C(.036 * s, .062, z), .022, .034, .032, y => PGOLD, 10, 7); for (int k = 0; k < 6; k++) { double a = k * 2.4, r = .30 + .5 * ((k * .618) % 1); var g = Sculpt.Unit(C(s * 1.15, Math.Sin(a) * r, Math.Cos(a) * r)); Spot(m, C(.036 * s + g[0] * .0222, .062 + g[1] * .0343, z + g[2] * .0323), g, .0048, 1.2, JINK); } }
            Placed(m, q => CatHead(q, PGOLD, JPALE, PCORE, C(.62, .55, .16), true, JINK, true), .42, 0, .082, .140);
        }
        static void LeopardLeg(Sculpt m) { Limb(m, .148, .0150, PGOLD, JPALE, .86, null); for (int k = 0; k < 10; k++) { double a = k * 2.4, y = -.010 - .100 * k / 9, r = .0150 * (y > -.06 ? 1.16 : .82); var g = C(Math.Cos(a), 0, Math.Sin(a)); Spot(m, C(g[0] * r * .93, y, g[2] * r * 1.09), g, .0044, 1, JINK); } }
        static void LeopardTail(Sculpt m) => Trail(m, new[,] { { .000, .016, .0170 }, { .002, -.050, .0150 }, { .006, -.120, .0135 }, { .004, -.190, .0125 }, { -.002, -.250, .0125 }, { -.006, -.288, .0085 } }, (u, w) => u > 4.2 ? JINK : Ringed(u, w, .44, 2.6, PGOLD), 9, 6);

        // ---- the spotted hyena
        static readonly double[] HYHIDE = { .50, .365, .205 }, HYDARK = { .070, .044, .028 };
        static void HyenaBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.228, .290, .028, .034, .044 }, { -.206, .290, .064, .066, .076 }, { -.130, .300, .087, .086, .094 }, { -.020, .324, .096, .094, .106 }, { .090, .350, .094, .100, .114 }, { .172, .386, .078, .084, .106 }, { .238, .424, .061, .062, .076 }, { .292, .452, .050, .050, .056 } });
            h.Draw(m, 20, 3, (u, w) => Mix(HYHIDE, C(.62, .50, .33), Ease(.3, .9, -Math.Sin(w)))); int n = 0; foreach (int s in new[] { -1, 1 }) for (int line = 0; line < 4; line++) for (int k = 0; k < 11; k++, n++) { double u = .9 + .44 * k + .22 * (line % 2) + .2 * (Sculpt.Dice(n, 591) - .5), a = 1.10 - .44 * line + .2 * (Sculpt.Dice(n, 592) - .5); Spot(m, h.At(u, s > 0 ? a : Math.PI - a), h.Out(u, s > 0 ? a : Math.PI - a), .0085 + .0060 * Sculpt.Dice(n, 593), 1.2, HYDARK); }
            foreach (int s in new[] { -1, 1 }) { Orb(m, C(.056 * s, .275, -.165), .038, .070, .056, y => HYHIDE, 12, 8); Orb(m, C(.054 * s, .320, .150), .036, .078, .050, y => HYHIDE, 12, 8); } for (int k = 0; k < 70; k++) { double u = 6.9 - 4.2 * k / 69; double[] p = h.At(u, Math.PI / 2); int s = k % 2 * 2 - 1; Lock(m, C(s * (.003 + .016 * Sculpt.Dice(k, 594)), p[1] - .004, p[2]), Sculpt.Unit(C(s * (.10 + .4 * Sculpt.Dice(k, 595)), 1, -.85)), C(s, .2, 0), .034 + .012 * Sculpt.Dice(k, 596), .0060, Mix(HYDARK, HYHIDE, .75 * Sculpt.Dice(k, 597)), .9 + .3 * Sculpt.Dice(k, 598), .05, true); }
            m.Stick(new[] { C(0, .325, -.222), C(0, .290, -.250), C(0, .235, -.256) }, new[] { .0130, .0095, .0070 }, HYHIDE, t => 1, 7); for (int k = 0; k < 18; k++) { double w = k * 2.4; Lock(m, C(0, .262 - .0025 * k, -.254), Sculpt.Unit(C(Math.Cos(w) * .30, -1, Math.Sin(w) * .30)), C(Math.Cos(w), 0, Math.Sin(w)), .052, .0070, HYDARK, .9 + .5 * Sculpt.Dice(k, 599), 0, true); }
        }
        static void HyenaHead(Sculpt m)
        {
            var h = new Hide(new[,] { { -.046, -.006, .050, .050, .058 }, { -.004, .004, .0720, .0660, .0690 }, { .048, .008, .0740, .0640, .0670 }, { .098, -.006, .0580, .0470, .0520 }, { .146, -.022, .0450, .0360, .0410 }, { .196, -.028, .0410, .0325, .0365 }, { .226, -.030, .0290, .0225, .0260 }, { .238, -.031, .0160, .0120, .0140 } });
            h.Draw(m, 20, 4, (u, w) => Mix(HYHIDE, HYDARK, Ease(2.9, 4.1, u) * .96)); Orb(m, C(0, -.0150, .2320), .0190, .0130, .0130, y => C(.020, .014, .012), 10, 6); foreach (int s in new[] { -1, 1 }) { Orb(m, C(.0540 * s, .0790, -.0060), .0360, .0420, .0140, y => C(.21, .145, .085), 12, 8); Orb(m, C(.0550 * s, .0770, .0030), .0260, .0310, .0085, y => C(.46, .32, .22), 10, 7); m.Stick(new[] { C(.0280 * s, -.0560, .222), C(.0400 * s, -.0520, .180), C(.0480 * s, -.0380, .132) }, new[] { .0014, .0020, .0010 }, C(.012, .009, .008), t => 1, 4); Ball(m, .0500 * s, .0380, .0920, .0130, .0070, .0190, HYHIDE); }
            Gaze(m, .0510, .0260, .0960, .0120, C(.24, .12, .040), .75, .75); for (int k = 0; k < 16; k++) { double u = 1.0 + 1.7 * ((k * .7549) % 1), w = .1 + 2.9 * ((k * .5698) % 1); Spot(m, h.At(u, w), h.Out(u, w), .0062, 1.1, HYDARK); }
        }

        // ---- the wild dogs: black, white and sandy patches, each time others along the body
        static readonly double[] DOGTAN = { .47, .270, .085 }, DOGINK = { .032, .024, .018 }, DOGWHITE = { .86, .79, .63 };
        static void WildDogBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.116, .179, .012, .014, .017 }, { -.102, .178, .029, .029, .032 }, { -.052, .175, .035, .036, .038 }, { .008, .172, .0375, .040, .045 }, { .060, .176, .0360, .042, .047 }, { .100, .189, .0290, .036, .041 }, { .138, .208, .0215, .026, .028 } }); h.Draw(m, 16, 3, (u, w) => Mix(DOGTAN, DOGINK, Ease(.35, .8, -Math.Sin(w))));
            for (int k = 0; k < 40; k++) { double u = .5 + 5.0 * ((k * .7548777 + .2) % 1), w = -.6 + (Math.PI + 1.2) * ((k * .5698403 + .4) % 1), d = Sculpt.Dice(k, 601); Blotch(m, h, u, w, .015 + .013 * Sculpt.Dice(k, 602), 1.35, d < .44 ? DOGINK : d < .74 ? DOGWHITE : C(.66, .46, .18), .0007 + .00005 * k, k); } foreach (int s in new[] { -1, 1 }) { Orb(m, C(.0215 * s, .160, -.078), .0135, .0290, .0230, y => DOGTAN, 9, 6); Orb(m, C(.0215 * s, .160, .078), .0130, .0290, .0190, y => DOGINK, 9, 6); }
        }
        static void WildDogHead(Sculpt m)
        {
            var h = new Hide(new[,] { { -.018, -.002, .019, .021, .024 }, { .006, .003, .0285, .0275, .0270 }, { .036, .002, .0285, .0250, .0250 }, { .064, -.005, .0195, .0165, .0180 }, { .092, -.009, .0160, .0130, .0140 }, { .108, -.010, .0110, .0085, .0095 }, { .114, -.010, .0060, .0045, .0050 } }); h.Draw(m, 16, 4, (u, w) => Mix(Mix(DOGTAN, C(.70, .50, .24), Ease(.2, .7, Math.Sin(w))), DOGINK, Math.Max(Ease(2.4, 2.9, u), Ease(.965, .99, Math.Sin(w)))));
            Ball(m, 0, -.0045, .1130, .0072, .0056, .0050, C(.010, .008, .008)); Eyes(m, .0225, .0125, .0510, .0052); foreach (int s in new[] { -1, 1 }) { Orb(m, C(.0255 * s, .0420, -.0020), .0215, .0290, .0080, y => DOGINK, 12, 8); Orb(m, C(.0260 * s, .0410, .0030), .0155, .0220, .0050, y => C(.30, .20, .14), 10, 7); }
        }
        static void WildDogTail(Sculpt m) { m.Stick(new[] { C(0, .006, .002), C(0, -.040, 0), C(0, -.085, 0) }, new[] { .0100, .0085, .0070 }, DOGTAN, t => 1 - .75 * t, 7); for (int k = 0; k < 30; k++) { double w = k * 2.4, t = k / 29.0; Lock(m, C(Math.Cos(w) * .004, -.030 - .062 * t, Math.Sin(w) * .004), Sculpt.Unit(C(Math.Cos(w) * .42, -1, Math.Sin(w) * .42)), C(Math.Cos(w), 0, Math.Sin(w)), .036, .0052, t < .35 ? DOGINK : DOGWHITE, .9 + .2 * Sculpt.Dice(k, 611), 0, true); } }

        // ---- the serval
        static readonly double[] SGOLD = { .70, .43, .145 };
        static readonly double[,] SLEG = { { .190, 0, .0190 }, { .150, .001, .0175 }, { .110, .002, .0128 }, { .080, .002, .0112 }, { .048, 0, .0088 }, { .024, .001, .0094 }, { .014, .005, .0112 }, { 0, .008, .0125 } };
        static void Serval(Sculpt m)
        {
            var h = new Hide(new[,] { { -.134, .206, .014, .016, .018 }, { -.118, .203, .036, .038, .040 }, { -.055, .199, .0435, .045, .047 }, { .025, .200, .0425, .046, .050 }, { .082, .212, .0355, .040, .046 }, { .122, .240, .0260, .029, .032 }, { .152, .272, .0215, .023, .025 } }); h.Draw(m, 18, 3, (u, w) => Mix(SGOLD, JPALE, Ease(.40, .85, -Math.Sin(w) + .3 * Ease(4.2, 5.5, u))));
            int n = 0; foreach (int s in new[] { -1, 1 }) for (int line = 0; line < 4; line++) for (int k = 0; k < 9; k++, n++) { double u = .8 + .50 * k + .25 * (line % 2), a = 1.22 - .42 * line + .12 * (Sculpt.Dice(n, 621) - .5); Spot(m, h.At(u, s > 0 ? a : Math.PI - a), h.Out(u, s > 0 ? a : Math.PI - a), .0042 + .0020 * Sculpt.Dice(n, 622), 1.6, JINK); }
            foreach (int s in new[] { -1, 1 }) { double[] Sock(double y) => y > .05 && Math.Sin(y * 260) > .72 ? JINK : SGOLD; Leg(m, .030 * s, .080, SLEG, Sock, JPALE); Leg(m, .030 * s, -.080, SLEG, Sock, JPALE); Orb(m, C(.026 * s, .180, -.082), .0170, .0360, .0290, y => SGOLD, 10, 7); }
            Placed(m, q => CatHead(q, SGOLD, JPALE, PCORE, C(.62, .47, .12), false, JINK, true), .335, 0, .276, .150); Placed(m, q => CatJaw(q, JPALE), .335, 0, .2670, .1890); Ears(m, C(.0165, .3060, .1600), C(.26, 1, -.10), C(.42, 0, 1), .078, .0260, C(.46, .26, .080), C(.84, .72, .55)); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0200 * s, .342, .1500), C(.0340 * s, .344, .1510) }, new[] { .0040, .0030 }, JPALE, t => 1, 5);
            Trail(m, new[,] { { -.122, .216, .0110 }, { -.160, .200, .0095 }, { -.195, .165, .0088 }, { -.215, .138, .0086 }, { -.232, .124, .0052 } }, (u, w) => u > 3.3 || Math.Sin(u * 2 * Math.PI / .62) > .45 ? JINK : SGOLD, 8, 7);
        }
    }
}
