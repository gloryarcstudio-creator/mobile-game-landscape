// Step U1252: what is needed for the dyeing at the weavers' fair (Core/Vatlife): the rails at the back with their hooks, the steps behind the counters, the stool for the bundle, the dyers' poles, the strings round each bundle
// (Core/Knotdye), drops of dye. And the small scene for «Занятия» and «Что нового».
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] VATTWINE = C(.52, .36, .17);
        // from post to post, along x; 0 is its middle
        static void Vatrail(Sculpt m)
        {
            double l = (Vatyard.POST - Vatyard.MIDPOST) / 2; m.Stick(new[] { C(-l - .012, 0, 0), C(-l * .4, -.0015, 0), C(l * .4, -.0015, 0), C(l + .012, 0, 0) }, Even(4, .0070), HONEYWOOD, t => .94 + .10 * Math.Sin(t * 9), 9); foreach (int e in new[] { -1, 1 }) { Posed(m, C(e * l, 0, 0), C(1, 0, 0), null, q => Turn(q, new[,] { { .0072, -.0150 }, { .0118, -.0120 }, { .0126, 0 }, { .0118, .0120 }, { .0072, .0150 } }, 10, (k, w) => Lit(VATTWINE, k % 2 == 0 ? 1.15 : .9))); Orb(m, C(e * (l + .016), 0, 0), .0105, .0105, .0105, y => LEAFGOLD, 10, 7); }
        }
        static void Vatstep(Sculpt m) { double h = Vatyard.STEP; Beam(m, C(0, h - .009, 0), C(.110, .0090, .052), HONEYWOOD, 12601, 1, .4); foreach (int e in new[] { -1, 1 }) Beam(m, C(e * .088, (h - .018) / 2, 0), C(.0100, (h - .018) / 2, .044), OAKEN, 12603 + e, 1, .3); Beam(m, C(0, .030, 0), C(.078, .0075, .0090), OAKEN, 12605, 1, .2); }
        // a round stool with a pad of linen, stained by many bundles
        static void Vatstool(Sculpt m)
        {
            double top = Vatyard.STOOL[1] - Vatyard.DECK; Turn(m, new[,] { { 0, top - .024 }, { .058, top - .024 }, { .0640, top - .019 }, { .0650, top - .009 }, { .0600, top - .004 }, { 0, top - .004 } }, 24, (k, w) => Lit(HONEYWOOD, k < 2 ? .8 : 1.02)); Turn(m, new[,] { { .0500, top - .0045 }, { .0540, top - .0025 }, { .0530, top - .0004 }, { .0480, top }, { 0, top } }, 24, (k, w) => k is 1 or 2 ? C(.030, .330, .330) : Sailcream());
            foreach (var (w, r, c) in new[] { (.6, .026, C(.72, .24, .18)), (2.7, .030, C(.20, .52, .50)), (4.6, .022, C(.86, .62, .22)) }) Turn(m, new[,] { { .0110, top - .0010 }, { .0108, top + .0006 }, { 0, top + .0006 } }, 11, (k, a) => c, C(Math.Cos(w) * r, 0, Math.Sin(w) * r));
            for (int k = 0; k < 3; k++) { double a = 2 * Math.PI * k / 3 + .5; double[] F(double y) { double q = y / (top - .02), e = .062 - .026 * q; return C(Math.Cos(a) * e, y, Math.Sin(a) * e); } m.Stick(new[] { F(0), F(top * .5), F(top - .020) }, new[] { .0078, .0086, .0082 }, OAKEN, t => .84 + .2 * t, 8); double b = a + 2 * Math.PI / 3; double e1 = .062 - .026 * .35, y1 = (top - .02) * .35; m.Stick(new[] { C(Math.Cos(a) * e1, y1, Math.Sin(a) * e1), C(Math.Cos(b) * e1, y1, Math.Sin(b) * e1) }, new[] { .0050, .0050 }, OAKEN, t => 1.05, 6); }
        }
        // a dyer's pole along z: its lower end at 0, a hook of wood there
        static void Vatpole(Sculpt m) { const double L = .360; m.Stick(new[] { C(0, 0, 0), C(.0016, 0, L * .35), C(-.0012, 0, L * .7), C(0, 0, L) }, new[] { .0062, .0066, .0070, .0064 }, PALEWOOD, t => t < .16 ? .55 + 2.4 * t : 1, 9); m.Stick(new[] { C(0, .002, .018), C(0, -.014, .006), C(0, -.018, -.006) }, new[] { .0040, .0038, .0030 }, PALEWOOD, t => .62, 7); }
        static readonly double[] PALEWOOD = C(.62, .44, .25);
        // the strings round a bundle, its lower end at 0
        static void Vatstring(Sculpt m, int fold)
        {
            double h = Knotdye.High(fold); foreach (var t in Knotdye.Ties(fold)) { var ring = new List<double[]>(); bool flat = fold == 2; for (int k = 0; k <= 22; k++) { double a = 2 * Math.PI * k / 22, c = Math.Cos(a), s = Math.Sin(a); if (flat) { c = Math.Sign(c) * Math.Pow(Math.Abs(c), .4); s = Math.Sign(s) * Math.Pow(Math.Abs(s), .4); } ring.Add(C(c * (t[1] + .0018), t[0] + .0012 * Math.Sin(a * 2), s * (t[2] + .0018))); } m.Stick(ring, Even(23, .0026), VATTWINE, q => 1 + .25 * Math.Sin(q * 90), 6); m.Stick(new[] { C(t[1] * .3, t[0], t[2] + .004), C(t[1] * .3 + .008, t[0] - .004, t[2] + .013), C(t[1] * .3 + .010, t[0] - .016, t[2] + .012) }, new[] { .0022, .0018, .0012 }, VATTWINE, q => 1.1, 5); m.Stick(new[] { C(t[1] * .3, t[0], t[2] + .004), C(t[1] * .3 - .010, t[0] - .002, t[2] + .012), C(t[1] * .3 - .013, t[0] - .013, t[2] + .010) }, new[] { .0022, .0018, .0012 }, VATTWINE, q => 1.1, 5); }
            void Loop(Func<double, double[]> at) { var ring = new List<double[]>(); for (int k = 0; k <= 24; k++) ring.Add(at(2 * Math.PI * k / 24)); m.Stick(ring, Even(25, .0026), VATTWINE, q => 1 + .25 * Math.Sin(q * 90), 6); } double R(double v) => Math.Sign(v) * Math.Pow(Math.Abs(v), .38);
            if (fold == 1) foreach (double x in new[] { -.045, -.015, .015, .045 }) { Loop(a => C(x, h / 2 + R(Math.Sin(a)) * (h / 2 + .0025), R(Math.Cos(a)) * .0212)); Orb(m, C(x, h * .62, .0225), .0046, .0040, .0034, y => VATTWINE, 8, 5); }
            if (fold == 3) { Loop(a => C(.0012, h / 2 + R(Math.Sin(a)) * (h / 2 + .0025), R(Math.Cos(a)) * .0215)); Loop(a => C(R(Math.Cos(a)) * .0345, h / 2, R(Math.Sin(a)) * .0215)); Orb(m, C(.001, h / 2, .0240), .0056, .0050, .0040, y => VATTWINE, 8, 5); m.Stick(new[] { C(.001, h / 2, .024), C(.012, h / 2 - .006, .031), C(.016, h / 2 - .018, .028) }, new[] { .0024, .0019, .0012 }, VATTWINE, q => 1.1, 5); m.Stick(new[] { C(.001, h / 2, .024), C(-.011, h / 2 - .004, .031), C(-.016, h / 2 - .015, .028) }, new[] { .0024, .0019, .0012 }, VATTWINE, q => 1.1, 5); }
            if (fold is 4 or 5) { double w = fold == 4 ? .0490 : .0420, d = fold == 4 ? .0155 : .0385; foreach (double turn in fold == 4 ? new[] { 0, Math.PI / 4, Math.PI / 2, -Math.PI / 4 } : new[] { .3, 1.5 }) Loop(a => fold == 4 ? C(Math.Cos(turn) * Math.Cos(a) * w, h / 2 + Math.Sin(turn) * Math.Cos(a) * w, R(Math.Sin(a)) * d) : C(Math.Cos(turn) * Math.Cos(a) * w, h / 2 + Math.Sin(a) * (h / 2 + .002), Math.Sin(turn) * Math.Cos(a) * d)); }
        }
        static void Vatdrop(Sculpt m, int vat) => Turn(m, new[,] { { 0, -.0062 }, { .0036, -.0048 }, { .0052, -.0010 }, { .0040, .0032 }, { .0016, .0080 }, { 0, .0110 } }, 9, (k, w) => Vatdye(vat));
        internal static double[] Vatdye(int vat) => vat == 0 ? C(.74, .13, .08) : vat == 1 ? C(.02, .42, .40) : C(.90, .56, .09);
        // a vat on its boards, a scarf with rings hung over a little rack behind it, a bundle before it
        static void Toyvat(Sculpt m)
        {
            Toyplanks(m, 1252); Ornaments.Put(m, q => Festivities.Vat(q, 0, 0, 0, .150, .200, Vatdye(1), 2), C(-.110, .012, .060), 1.10, .6); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(.120 + e * .190, .008, -.150), C(.120 + e * .190, .470, -.150) }, new[] { .0110, .0100 }, OAKEN, t => .9 + .2 * t, 9); m.Stick(new[] { C(-.095, .452, -.150), C(.335, .452, -.150) }, new[] { .0095, .0095 }, HONEYWOOD, t => 1, 9);
            var k = new Knotdye { Fold = 0 }; k.Dips.Add(new Knotdye.Dip(0, .60)); k.Dips.Add(new Knotdye.Dip(2, .62)); double[] At(double u, double v) => C(.120 + (u * 2 - 1) * .155, .462 - v * .310, -.136 + .012 * Math.Sin(u * 7 + 1) * v + .006 * Math.Cos(v * 5)); const int N = 30; for (int side = 1; side >= -1; side -= 2)
            {
                int from = m.Count; for (int j = 0; j <= N; j++) for (int i = 0; i <= N; i++) { var p = At((double)i / N, (double)j / N); var c = k.At(i * 2.0 / N - 1, 1 - j * 2.0 / N); m.Corner(C(p[0], p[1], p[2] + side * .0012), C(0, .1, side), C(Evening.ToLinear(c[0]), Evening.ToLinear(c[1]), Evening.ToLinear(c[2])), 1); }
                for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { int a = from + j * (N + 1) + i; if (side > 0) { m.Face(a, a + N + 1, a + 1); m.Face(a + 1, a + N + 1, a + N + 2); } else { m.Face(a, a + 1, a + N + 1); m.Face(a + 1, a + N + 2, a + N + 1); } }
            }
            Ornaments.Put(m, q => { Orb(q, C(0, .036, 0), .038, .034, .034, y => y < .35 ? C(.80, .30, .16) : C(.84, .78, .64), 16, 10); Vatstring(q, 5); }, C(.190, .012, .150), 1.25, .5);
        }
    }
}
