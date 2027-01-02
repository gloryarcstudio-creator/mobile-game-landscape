// Step U1288: what stands on the lawn when a dog shows its tricks (scene: Core/Woofshow): a round rug to sit on, a row of little flags on two poles, a hoop between two posts, at last with paper in it, and the bow it wears ever after.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const double WSRING = .25, WSPOST = .305, WSRUG = .41, WSPOLE = 1.16; static double[] WsCream() => C(.86, .76, .56); static double[] WsTeal() => C(.045, .30, .30); static double[] WsPeach() => C(.84, .36, .10); static double[] WsGold() => C(.86, .56, .12); static double[] WsWood() => C(.42, .22, .085); static double WSEVEN(double t) => 1;

        // a ring that stands upright and looks at the viewer: R from its middle to the middle of the rod, r the rod; paint: along (0..1) and round the rod
        static void Wring(Sculpt m, double[] o, double R, double r, int along, int round, Func<double, double, double[]> paint, double flat = 1)
        {
            int f = m.Count; for (int i = 0; i <= along; i++) { double a = 2 * Math.PI * i / along, ca = Math.Cos(a), sa = Math.Sin(a); for (int k = 0; k <= round; k++) { double b = 2 * Math.PI * k / round, cb = Math.Cos(b), sb = Math.Sin(b); m.Corner(C(o[0] + (R + r * cb) * ca, o[1] + (R + r * cb) * sa, o[2] + r * flat * sb), Sculpt.Unit(C(cb * ca, cb * sa, sb / flat)), paint(i / (double)along, b)); } }
            for (int i = 0; i < along; i++) for (int k = 0; k < round; k++) { int a = f + i * (round + 1) + k, b = a + round + 1; m.Face(a, b, a + 1); m.Face(a + 1, b, b + 1); }
        }
        static void WsRing(Sculpt m)
        {
            // wound with two ribbons
            double[] o = C(0, 0, 0); Wring(m, o, WSRING, .0150, 96, 12, (t, b) => { double w = (t * 14 + b / (2 * Math.PI)) % 1, edge = Math.Min(Math.Abs(w - .5), Math.Min(w, 1 - w)); return Lit(w < .5 ? WsPeach() : WsCream(), .74 + .30 * Math.Min(1, edge / .10)); });
            foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(s * (WSRING + .006), 0, 0), C(s * (WSPOST + .004), 0, 0) }, new[] { .0095, .0095 }, WsGold(), WSEVEN, 10); Orb(m, C(s * WSPOST, 0, 0), .0210, .0190, .0210, n => WsGold(), 14, 9); }
            // a bow at its top and the ends of the ribbon
            WsBow(m, C(0, WSRING + .012, .012), 1.15, WsTeal(), true);
        }
        static void WsStand(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 })
            {
                double x = s * WSPOST; m.Stick(new[] { C(x, .012, 0), C(x, .36, 0), C(x, .700, 0) }, new[] { .0130, .0115, .0110 }, WsTeal(), WSEVEN, 12); foreach (double y in new[] { .10, .64 }) m.Stick(new[] { C(x, y - .010, 0), C(x, y + .010, 0) }, new[] { .0150, .0150 }, WsGold(), WSEVEN, 12); Orb(m, C(x, .722, 0), .0230, .0230, .0230, n => Lit(WsGold(), .86 + .2 * n), 16, 11);
                m.Stick(new[] { C(x, .014, -.150), C(x, .018, 0), C(x, .014, .150) }, new[] { .0125, .0155, .0125 }, WsWood(), WSEVEN, 10); foreach (int e in new[] { -1, 1 }) { Orb(m, C(x, .0135, e * .152), .0165, .0135, .0165, n => Lit(WsWood(), .8), 12, 7); m.Stick(new[] { C(x, .016, e * .105), C(x, .140, e * .004) }, new[] { .0070, .0070 }, WsWood(), WSEVEN, 8); }
            }
        }
        // how the paper is painted: a light in the middle of the field, a darker rim
        static double[] WsPaper(double x, double y, double r) { double q = r / WSRING; return Lit(Mix(WsCream(), WsPeach(), q > .80 && q < .90 ? .62 : .04), 1.08 - .16 * q * q + .05 * TerraMath.VNoise(x * 30, y * 30)); }
        static void WsSheet(Sculpt m)
        {
            const int R = 9, A = 56; foreach (int side in new[] { 1, -1 })
            {
                int f = m.Count; for (int i = 0; i <= R; i++) for (int k = 0; k <= A; k++) { double r = WSRING * i / R, a = 2 * Math.PI * k / A, x = r * Math.Cos(a), y = r * Math.Sin(a); m.Corner(C(x, y, side * .0012 + .004 * Math.Sin(a * 3 + 1) * (r / WSRING) * (1 - r / WSRING)), C(0, 0, side), WsPaper(x, y, r)); }
                for (int i = 0; i < R; i++) for (int k = 0; k < A; k++) { int a = f + i * (A + 1) + k, b = a + A + 1; if (i > 0) m.Face(a, b, a + 1); m.Face(a + 1, b, b + 1); }
                // a paw on each side
                double[] ink = WsTeal(); void Pad(double x, double y, double rx, double ry, double lean) { var at = new double[30][]; double c = Math.Cos(lean), s = Math.Sin(lean); for (int k = 0; k < at.Length; k++) { double a = 2 * Math.PI * k / at.Length, u = Math.Cos(a) * rx, v = Math.Sin(a) * ry * (Math.Sin(a) > 0 ? 1 : .88); at[k] = C(x + u * c - v * s, y + u * s + v * c, side * .0060); } Inlay(m, C(0, 0, side), ink, 1, at); }
                Pad(0, -.045, .062, .050, 0); Pad(-.078, .022, .021, .030, .38); Pad(-.029, .062, .022, .033, .10); Pad(.029, .062, .022, .033, -.10); Pad(.078, .022, .021, .030, -.38);
            }
        }
        // the paper after somebody has gone through it, toward the viewer
        static void WsTorn(Sculpt m)
        {
            const int N = 15; for (int k = 0; k < N; k++)
            {
                double a0 = 2 * Math.PI * k / N, a1 = 2 * Math.PI * (k + 1) / N, am = a0 + (a1 - a0) * (.3 + .4 * Sculpt.Dice(k, 3)), deep = .10 + .11 * Sculpt.Dice(k, 5), fore = .030 + .060 * Sculpt.Dice(k, 7); double[] On(double a, double r, double z) => C(r * Math.Cos(a), r * Math.Sin(a), z);
                double[] p0 = On(a0, WSRING, 0), p1 = On((a0 + a1) / 2, WSRING, 0), p2 = On(a1, WSRING, 0), q0 = On(a0 + .03, WSRING - deep * .30, fore * .12), q1 = On(a1 - .03, WSRING - deep * .36, fore * .14), t0 = On(am - .05, WSRING - deep * .70, fore * .60), t1 = On(am, WSRING - deep, fore);
                foreach (int side in new[] { 1, -1 }) { double[] n = Sculpt.Unit(C(Math.Cos(am) * .4, Math.Sin(am) * .4, side)); int o = m.Count; foreach (var p in new[] { p0, p1, p2, q0, q1, t0, t1 }) { double r = Math.Sqrt(p[0] * p[0] + p[1] * p[1]); m.Corner(C(p[0], p[1], p[2] + side * .0010), n, Lit(WsPaper(p[0], p[1], r), side > 0 ? 1.04 : .88)); } m.Face(o, o + 1, o + 3); m.Face(o + 1, o + 2, o + 4); m.Face(o + 1, o + 4, o + 3); m.Face(o + 3, o + 4, o + 5); m.Face(o + 4, o + 6, o + 5); }
            }
        }
        // the light that closes in on the hoop
        static void WsLight(Sculpt m) => Wring(m, C(0, 0, 0), WSRING + .004, .0062, 72, 6, (t, b) => C(1, 1, 1));
        // a round rug of sixteen pieces with a cord round it and a round field in the middle
        static void WsRug(Sculpt m)
        {
            const int A = 128, R = 8; const double TOP = .0110; int f = m.Count; var up = C(0, 1, 0); double[] Cloth(double a, double r) { double q = r / WSRUG, w = a / (2 * Math.PI) * 16, part = w - Math.Floor(w), seam = Math.Min(part, 1 - part) * r * .39; if (q < .30) return q > .255 ? WsGold() : WsTeal(); if (q > .90) return WsTeal(); if (q > .865) return WsGold(); var c = (int)Math.Floor(w) % 2 == 0 ? WsCream() : WsPeach(); return Lit(c, seam < .004 ? .72 : .97 + .06 * TerraMath.VNoise(Math.Cos(a) * q * 40, Math.Sin(a) * q * 40)); }
            // each piece has its own corners, so that its edges are clean
            double[] rings = { 0, .255, .30, .58, .865, .90, 1 }; for (int i = 0; i < rings.Length - 1; i++) for (int k = 0; k < A; k++) { double a0 = 2 * Math.PI * k / A, a1 = 2 * Math.PI * (k + 1) / A, r0 = rings[i] * WSRUG, r1 = rings[i + 1] * WSRUG, rm = (r0 + r1) / 2, am = (a0 + a1) / 2; int o = m.Count; foreach (var (a, r) in new[] { (a0, r0), (a1, r0), (a0, r1), (a1, r1) }) { double ai = a + (am - a) * .02; var c = Cloth(ai, rm); double near = Math.Min(ai / (2 * Math.PI) * 16 % 1, 1 - ai / (2 * Math.PI) * 16 % 1); m.Corner(C(r * Math.Cos(a), TOP, r * Math.Sin(a)), up, rings[i] >= .30 && rings[i] < .865 && near < .07 ? Lit(c, .84) : c); } if (i > 0) m.Face(o, o + 1, o + 2); m.Face(o + 1, o + 3, o + 2); }
            int g = m.Count; for (int k = 0; k <= A; k++) { double a = 2 * Math.PI * k / A; for (int q = 0; q <= 8; q++) { double b = Math.PI * (.5 - q / 8.0), twist = Math.Sin(a * 60 + b * 1.5); m.Corner(C((WSRUG + .0100 * Math.Cos(b)) * Math.Cos(a), TOP * .5 + .0075 * Math.Sin(b) + .0005, (WSRUG + .0100 * Math.Cos(b)) * Math.Sin(a)), C(Math.Cos(b) * Math.Cos(a), Math.Sin(b), Math.Cos(b) * Math.Sin(a)), Lit(WsGold(), .86 + .16 * twist)); } }
            for (int k = 0; k < A; k++) for (int q = 0; q < 8; q++) { int a = g + k * 9 + q, b = a + 9; m.Face(a, b, a + 1); m.Face(a + 1, b, b + 1); } int mid = m.Corner(C(0, 0, 0), C(0, -1, 0), WsTeal()), e = m.Count; for (int k = 0; k <= 32; k++) { double a = 2 * Math.PI * k / 32; m.Corner(C(WSRUG * Math.Cos(a), 0, WSRUG * Math.Sin(a)), C(0, -1, 0), WsTeal()); } for (int k = 0; k < 32; k++) m.Face(mid, e + k, e + k + 1);
        }
        // the flags between two poles
        static void WsFlags(Sculpt m)
        {
            const double HIGH = 1.02, SAG = .17; double[] On(double t) => C(-WSPOLE + 2 * WSPOLE * t, HIGH - SAG * 4 * t * (1 - t), 0); foreach (int s in new[] { -1, 1 })
            {
                double x = s * WSPOLE; m.Stick(new[] { C(x, -.06, 0), C(x + s * .004, .5, 0), C(x + s * .012, HIGH + .05, 0) }, new[] { .0165, .0150, .0125 }, WsCream(), WSEVEN, 12); for (int k = 0; k < 7; k++) { double y = .07 + k * .14, a = .9 * k; m.Stick(new[] { C(x + s * .004 * y, y - .020, 0), C(x + s * .005 * y, y + .020, 0) }, new[] { .0172, .0168 }, WsPeach(), WSEVEN, 12); } Orb(m, C(x + s * .012, HIGH + .068, 0), .0270, .0270, .0270, n => Lit(WsGold(), .88 + .2 * n), 16, 11); WsBow(m, C(x + s * .010, HIGH - .02, .018), 1.35, WsTeal(), true);
            }
            var rope = new double[25][]; var thick = new double[25]; for (int k = 0; k < 25; k++) { rope[k] = On(k / 24.0); thick[k] = .0046; } m.Stick(rope, thick, WsWood(), WSEVEN, 7); double[][] dye = { WsPeach(), WsCream(), WsTeal(), WsGold() }; const int N = 17; for (int k = 0; k < N; k++)
            {
                double t = (k + .75) / (N + .5), w = .42 / N, turn = .18 * Math.Sin(k * 2.3); double[] a = On(t - w), b = On(t + w), low = On(t); low[1] -= .135; low[2] += .030 * Math.Sin(k * 1.7); var c = dye[k % 4]; double[] mid0 = C((a[0] + low[0]) / 2, (a[1] + low[1]) / 2, low[2] * .5 + .008), mid1 = C((b[0] + low[0]) / 2, (b[1] + low[1]) / 2, low[2] * .5 - .008);
                foreach (int side in new[] { 1, -1 }) { var n = Sculpt.Unit(C(turn, .05, side)); int o = m.Count; foreach (var p in new[] { a, b, mid0, mid1, low }) m.Corner(C(p[0], p[1] - .002, p[2] + side * .0011), n, Lit(c, p == low ? .86 : 1)); m.Face(o, o + 1, o + 2); m.Face(o + 1, o + 3, o + 2); m.Face(o + 2, o + 3, o + 4); }
            }
        }
        // a bow with its knot at o, two loops and, if wanted, two ends
        static void WsBow(Sculpt m, double[] o, double k, double[] c, bool ends)
        {
            foreach (int s in new[] { -1, 1 })
            {
                Plate(m, 14, 10, (u, v) => { double q = u * Math.PI, wide = (.0045 + .0125 * Math.Sin(Math.Min(1, u * 1.15) * Math.PI * .62)) * (u < .72 ? 1 : Math.Sqrt(Math.Max(.02, 1 - Math.Pow((u - .72) / .281, 2)))), x = .0040 + .0300 * u, bulge = .0062 * Math.Sin(q); return C(o[0] + s * x * k, o[1] + ((v - .5) * 2 * wide + .0030 * u) * k, o[2] + (bulge * (1 - Math.Pow((v - .5) * 2, 2) * .6) - .001) * k); }, (u, v) => .0016 * k, (u, v, up) => Lit(c, .74 + .30 * Math.Min(1, u * 2.2) + .10 * Math.Sin(v * 11)));
                if (ends) Plate(m, 4, 12, (u, v) => C(o[0] + s * (.0030 + .0130 * v + (u - .5) * (.0060 + .0070 * v)) * k, o[1] - (.0020 + .0330 * v - Math.Abs(u - .5) * .008 * v) * k, o[2] + (.0010 + .0030 * Math.Sin(v * 5 + s)) * k), (u, v) => .0011 * k, (u, v, up) => Lit(c, .80 + .14 * Math.Sin(v * 5 + s)));
            }
            Orb(m, C(o[0], o[1], o[2] + .0020 * k), .0058 * k, .0072 * k, .0056 * k, n => Lit(c, .92 + .14 * n), 14, 9);
        }
        // the bow a dog wears: white, dyed where it is drawn; its knot is at 0, 0, 0
        static void WsTie(Sculpt m) => WsBow(m, C(0, 0, 0), 1.25, C(1, 1, 1), true);
        public static readonly int[] WSDYES = { 0x1f8f8a, 0xf0b53a, 0xd8553a, 0xf0b53a, 0x3fb0a6, 0x8a4f9e };      // for each dog the colour that goes with its coat
    }
}
