// Step U1251: what is needed for the dinners in the festive grove (Core/Grovelife): benches and the children's high stools, plates for those who sit behind the tables, what the guests are given: a piece of pie, a mug of kvass, an apple,
// a bun, a bowl of soup, a mug of honey drink. And the small scene for «Занятия» and «Что нового».
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // along x, its foot at 0; a woven runner on it
        static void Grovebench(Sculpt m)
        {
            double top = Grovetable.BENCH, l = Grovetable.BENCHL, d = Grovetable.BENCHD; Boardbench(m, 0, top - .003, 0, l, d, 12510); Beam(m, C(0, .060, 0), C(l * .76, .0070, .0110), OAKEN, 12520, 1, .3); Beam(m, C(0, top - .0012, 0), C(l * .93, .0018, d * .74), C(.030, .330, .330), 12521, 1, .1); foreach (int s in new[] { -1, 1 }) { Beam(m, C(0, top + .0002, s * d * .46), C(l * .93, .0012, .0045), Sailcream(), 12522 + s, 1, .1); Beam(m, C(s * l * .86, top + .0002, 0), C(.0060, .0012, d * .74), Sailcream(), 12525 + s, 2, .1); }
        }
        // for a child at a grown-up table: two rungs to climb up, on the side away from the table (+z)
        static void Grovestool(Sculpt m)
        {
            double top = Grovetable.HIGHCHAIR; double[] c = C(.700, .105, .060); Turn(m, new[,] { { 0, top - .020 }, { .050, top - .020 }, { .0565, top - .015 }, { .0575, top - .006 }, { .0530, top }, { .0430, top + .0005 }, { .0420, top + .0012 }, { .0400, top + .0012 }, { .0390, top + .0004 }, { 0, top } }, 24, (k, w) => k is 5 or 6 or 7 ? Sailcream() : Lit(c, k < 3 ? .8 : 1));
            double[] F(int a, int b, double y) { double q = y / (top - .018), e = .058 - .022 * q; return C(a * e, y, b * e); } foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) m.Stick(new[] { F(a, b, 0), F(a, b, top * .5), F(a, b, top - .016) }, new[] { .0074, .0082, .0078 }, HONEYWOOD, t => .84 + .2 * t, 8);
            foreach (double y in new[] { .058, .116 }) { m.Stick(new[] { F(-1, 1, y), F(1, 1, y) }, new[] { .0062, .0062 }, OAKEN, t => 1.1, 7); m.Stick(new[] { F(-1, -1, y), F(1, -1, y) }, new[] { .0050, .0050 }, OAKEN, t => 1, 6); } foreach (int a in new[] { -1, 1 }) m.Stick(new[] { F(a, -1, .088), F(a, 1, .088) }, new[] { .0050, .0050 }, OAKEN, t => 1, 6);
        }
        static void Groveplate(Sculpt m, double[] line) => Turn(m, new[,] { { 0, .0004 }, { .0200, .0004 }, { .0230, .0016 }, { .0340, .0052 }, { .0360, .0066 }, { .0340, .0073 }, { .0325, .0068 }, { .0295, .0060 }, { .0230, .0044 }, { 0, .0040 } }, 26, (k, w) => k is 6 or 7 ? line : C(.86, .84, .78));
        // a flat thing cut out of a board: its outline seen from above runs the way of x to z, counted so that its top looks up
        static void Cutfood(Sculpt m, List<double[]> q, double low, double high, double[] side, double[] top, double[] under)
        {
            int n = q.Count; double u = 0, v = 0; foreach (var p in q) { u += p[0] / n; v += p[1] / n; } foreach (int e in new[] { 1, -1 }) { double y = e > 0 ? high : low; int mid = m.Corner(C(u, y, v), C(0, e, 0), e > 0 ? top : under); foreach (var p in q) m.Corner(C(p[0], y, p[1]), C(0, e, 0), e > 0 ? top : under); for (int k = 0; k < n; k++) { int a = mid + 1 + k, b = mid + 1 + (k + 1) % n; if (e > 0) m.Face(mid, b, a); else m.Face(mid, a, b); } }
            for (int k = 0; k < n; k++) { var a = q[k]; var b = q[(k + 1) % n]; double x = b[1] - a[1], z = a[0] - b[0], l = Math.Max(1e-9, Math.Sqrt(x * x + z * z)); var nor = C(x / l, 0, z / l); int i = m.Corner(C(a[0], low, a[1]), nor, side, .82); m.Corner(C(b[0], low, b[1]), nor, side, .82); m.Corner(C(b[0], high, b[1]), nor, side); m.Corner(C(a[0], high, a[1]), nor, side); m.Face(i, i + 2, i + 1); m.Face(i, i + 3, i + 2); }
        }
        // a sixth of the berry pie, its tip to the front
        static void Groveslice(Sculpt m)
        {
            const double R0 = .066, TIP = .036, A = Math.PI / 6.2; double[] crust = C(.660, .330, .080), jam = C(.520, .020, .040); List<double[]> Wedge(double far, double tip) { var q = new List<double[]> { new[] { 0, tip } }; for (int k = 0; k <= 7; k++) { double a = -A + 2 * A * k / 7; q.Add(new[] { Math.Sin(a) * far, TIP - Math.Cos(a) * far }); } return q; }
            Cutfood(m, Wedge(R0, TIP), 0, .0075, crust, crust, Lit(crust, .7)); Cutfood(m, Wedge(R0 - .006, TIP - .0015), .0075, .0195, Lit(jam, .85), jam, jam); var rim = new List<double[]>(); for (int k = 0; k <= 7; k++) { double a = -A + 2 * A * k / 7; rim.Add(C(Math.Sin(a) * (R0 - .005), .0185, TIP - Math.Cos(a) * (R0 - .005))); } m.Stick(rim, Even(8, .0078), crust, t => 1.05 + .10 * Math.Sin(t * 40), 9);
            foreach (double z in new[] { .002, -.014 }) { double half = (TIP - z) * Math.Tan(A) * .96; m.Stick(new[] { C(-half, .0200, z), C(0, .0225, z), C(half, .0200, z) }, new[] { .0034, .0042, .0034 }, crust, t => 1.15, 7); } m.Stick(new[] { C(0, .0205, -.024), C(0, .0235, -.004), C(0, .0205, .026) }, new[] { .0034, .0042, .0030 }, crust, t => 1.2, 7);
        }
        // a mug with its ear at −x, as the right hand holds it
        static void Grovemug(Sculpt m, double[] c, double[] drink)
        {
            Turn(m, new[,] { { 0, 0 }, { .0165, 0 }, { .0195, .0020 }, { .0205, .0140 }, { .0190, .0300 }, { .0198, .0375 }, { .0192, .0390 }, { .0172, .0385 }, { .0165, .0320 }, { .0165, .0320 }, { 0, .0325 } }, 20, (k, w) => k > 8 ? drink : k is 5 or 6 ? Lit(c, 1.35) : k == 3 && Math.Sin(w * 9) > 0 ? Lit(c, 1.22) : c); m.Stick(new[] { C(-.0185, .0310, 0), C(-.0300, .0300, 0), C(-.0330, .0200, 0), C(-.0280, .0110, 0), C(-.0190, .0090, 0) }, new[] { .0032, .0036, .0036, .0034, .0030 }, c, t => .95, 7);
        }
        static void Grovefruit(Sculpt m, int nth) => Apple(m, C(0, .0185, 0), .0205, nth == 0 ? C(.780, .070, .040) : C(.560, .640, .120), nth == 0 ? C(.880, .560, .140) : C(.800, .360, .120), 12530 + nth);
        static void Grovebun(Sculpt m) { Festivities.Bun(m, 0, .001, 0, .033, .6); Turn(m, new[,] { { 0, .0008 }, { .0272, .0008 }, { .0280, .0030 }, { 0, .0030 } }, 18, (k, w) => C(.620, .360, .130)); }
        static void Grovebowl(Sculpt m)
        {
            double[] china = C(.86, .84, .78), soup = C(.640, .370, .100); Turn(m, new[,] { { 0, 0 }, { .0170, 0 }, { .0185, .0030 }, { .0290, .0120 }, { .0340, .0215 }, { .0345, .0230 }, { .0325, .0230 }, { .0310, .0195 }, { .0310, .0195 }, { .0150, .0200 }, { 0, .0200 } }, 24, (k, w) => k > 7 ? Lit(soup, k == 8 ? .85 : 1) : k == 4 ? C(.660, .100, .050) : china);
            for (int k = 0; k < 6; k++) { double w = k * 2.3 + .4, r = .008 + .0125 * Sculpt.Dice(k, 1251); Orb(m, C(Math.Cos(w) * r, .0200, Math.Sin(w) * r), .0046, .0018, .0036, y => k % 3 == 2 ? C(.240, .420, .060) : Lit(C(.800, .640, .420), .9 + .2 * y), 9, 5); }
        }
        // the end of a laid table under the sky: a pie on it, a jug with its mugs, a basket of fruit
        static void Toygrove(Sculpt m)
        {
            Toylawn(m, 15); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Beam(m, C(a * .250, .100, -.030 + b * .165), C(.0150, .100, .0150), OAKEN, 12540 + a + 2 * b, 1, .3); Ornaments.Put(m, q => Festivities.Linen(q, 0, 0, 0, .212, .150, 7), C(0, .208, -.030), 1.42, 0); Ornaments.Put(m, q => Festivities.Pie(q, 0, 0, 0), C(-.150, .214, -.010), 1.30, 0); Ornaments.Put(m, q => Festivities.Jug(q, 0, 0, 0, C(.10, .24, .52), 5), C(.085, .214, -.115), 1.55, .4); Ornaments.Put(m, q => Festivities.Basket(q, 0, 0, 0), C(.190, .214, .060), 1.15, .2);
            Ornaments.Put(m, q => { Groveplate(q, C(.66, .10, .05)); Ornaments.Put(q, Grovebun, C(0, .004, 0), .95, .3); }, C(.020, .214, .090), 1.35, 0); Posed(m, C(0, .004, .285), C(0, 1, 0), C(0, 0, 1), q => Ornaments.Put(q, Grovebench, C(0, 0, 0), .86, 0));
        }
    }
}
