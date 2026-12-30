// Step U805: the birds of the farmyard: hens, cocks, turkeys, the duck, the goose. On the page each is a ball for the body and a ball for the head, and a plain brown turkey looks like an egg on sticks.
// Here a bird has a breast, a back that rises to its tail, a neck, and a coat of feathers that lie like tiles, each with a dark root and a light edge; wings folded at its sides, their long feathers
// under the short ones; a comb, wattles, a bill, scaled legs with toes. What moves by itself on the page (wings of the cocks and the turkey, its tail) stays a model of its own and turns about the same point.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static double[] Plus(double[] a, double[] d, double k) => C(a[0] + d[0] * k, a[1] + d[1] * k, a[2] + d[2] * k);
        static double[] Lit(double[] c, double k) => C(c[0] * k, c[1] * k, c[2] * k);

        // one small feather that lies on a coat: from its root along d, g: away from the coat, round at its end
        static void Tile(Sculpt m, double[] p, double[] d, double[] g, double length, double wide, double[] root, double[] tip, double open)
        {
            var side = Sculpt.Unit(Rounding.Cross(d, g)); int from = m.Count; double[] t = { 0, .50, .84 }, w = { .60, 1, .74 };
            for (int k = 0; k < 3; k++) for (int s = -1; s <= 1; s += 2) { var q = Plus(Plus(Plus(p, d, length * t[k]), side, wide * w[k] * s), g, .0008 + open * length * t[k] - (k == 1 ? .10 * wide : 0)); m.Corner(q, C(g[0] + side[0] * s * .38 + d[0] * .22 * t[k], g[1] + side[1] * s * .38 + d[1] * .22 * t[k], g[2] + side[2] * s * .38 + d[2] * .22 * t[k]), k == 0 ? root : Mix(root, tip, k == 1 ? .30 : 1), k == 0 ? .66 : k == 1 ? .96 : 1.06); }
            m.Corner(Plus(Plus(p, d, length), g, .0008 + open * length), C(g[0] + d[0] * .25, g[1] + d[1] * .25, g[2] + d[2] * .25), tip, 1.10);
            for (int k = 0; k < 2; k++) { int a = from + 2 * k; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); } m.Face(from + 4, from + 5, from + 6);
        }
        // rows of such feathers over a piece of a hide; they point to its back
        static void Tiles(Sculpt m, Hide h, double u0, double u1, double w0, double w1, int rows, int n, Func<double, double, double[]> root, Func<double, double, double[]> tip, double longer = 1.9, double open = .10, int seed = 0)
        {
            double du = (u1 - u0) / rows, dw = (w1 - w0) / n; for (int i = 0; i < rows; i++) for (int k = 0; k < n; k++)
            {
                double u = u0 + (i + .5 + .24 * (Sculpt.Dice(i + 31 * k, seed) - .5)) * du, w = w0 + (k + .25 + .5 * (i % 2) + .16 * (Sculpt.Dice(k, i + seed) - .5)) * dw; double[] p = h.At(u, w), a = h.At(Math.Max(0, u - .5 * du), w), b = h.At(Math.Min(h.N - 1, u + .5 * du), w), l = h.At(u, w - .5 * dw), r = h.At(u, w + .5 * dw), back = Sculpt.Less(a, b), wide = Sculpt.Less(r, l), g = h.Out(u, w);
                Tile(m, p, Sculpt.Unit(back), g, Math.Sqrt(Rounding.Dot(back, back)) * longer * (.9 + .2 * Sculpt.Dice(k, i + seed + 5)), Math.Sqrt(Rounding.Dot(wide, wide)) * .60, root(u, w), tip(u, w), open);
            }
        }
        // the breast, where the hide ends in front: feathers that hang down over it
        static void Breast(Sculpt m, Hide h, int rows, int n, Func<double, double, double[]> root, Func<double, double, double[]> tip, int seed)
        {
            double e = h.N - 1; double[] top = h.At(e, Math.PI / 2), low = h.At(e, -Math.PI / 2), right = h.At(e, 0), left = h.At(e, Math.PI); double high = Math.Sqrt(Math.Pow(top[1] - low[1], 2) + Math.Pow(top[2] - low[2], 2)), wide = right[0] - left[0], deep = .24 * wide; var down = Sculpt.Unit(Sculpt.Less(low, top)); var ahead = Sculpt.Unit(Rounding.Cross(C(1, 0, 0), down)); if (ahead[2] < 0) ahead = C(-ahead[0], -ahead[1], -ahead[2]);
            for (int i = 0; i < rows; i++) for (int k = 0; k < n; k++)
            {
                double v = (i + .1) / rows, x = 2 * (k + .5 + .25 * (i % 2 * 2 - 1)) / n - 1, y = 2 * v - 1, far = Math.Min(1, x * x + y * y), w = y < 0 ? Math.PI / 2 : -Math.PI / 2; var p = Plus(Plus(top, down, high * v), ahead, deep * (1 - far) + .02 * wide); p[0] = x * wide * .64 * Math.Sqrt(Math.Max(.15, 1 - .8 * y * y));
                var g = Sculpt.Unit(C(x * .8, ahead[1] + down[1] * y * .7, ahead[2] + down[2] * y * .7)); var d = Sculpt.Unit(C(x * .25, down[1] - ahead[1] * y * .5, down[2] - ahead[2] * y * .5)); Tile(m, p, d, g, high / rows * 1.9, wide / n * .76, root(e, w), tip(e, w), .10 + .02 * Sculpt.Dice(k, i + seed));
            }
        }
        // one long feather along these points, seen from both sides, coloured along its length; way: across it; blunt: how round its end is
        static void Quill(Sculpt m, IList<double[]> at, double[] way, double wide, Func<double, double[]> paint, double blunt = .5, double edge = 1.08, bool both = true)
        {
            int n = at.Count; for (int up = 1; up >= (both ? -1 : 1); up -= 2)
            {
                int from = m.Count, begin = m.Tri.Count; for (int k = 0; k < n; k++)
                {
                    double u = k / (n - 1.0), w = wide * (u < .6 ? .42 + .58 * Math.Sin(Math.PI / 2 * u / .6) : Math.Max(.03, Math.Pow(Math.Max(0, 1 - Math.Pow((u - .6) / .4, 2 + 2 * blunt)), .5))); var d = Sculpt.Unit(Sculpt.Less(at[Math.Min(n - 1, k + 1)], at[Math.Max(0, k - 1)])); var g = Sculpt.Unit(Rounding.Cross(way, d)); var c = paint(u);
                    for (int e = -1; e <= 1; e++) m.Corner(Plus(Plus(at[k], way, e * w), g, (e == 0 ? wide * .15 : 0) + up * wide * .025), C(g[0] * up, g[1] * up, g[2] * up), c, e == 0 ? .84 : edge);
                }
                for (int k = 0; k + 1 < n; k++) for (int e = 0; e < 2; e++) { int a = from + k * 3 + e; m.Face(a, a + 1, a + 3); m.Face(a + 1, a + 4, a + 3); } m.Light(from, begin);
            }
        }

        // the colours of a wing: its short feathers and their edges, a bar across, its long feathers and their ends
        sealed class Coat { public double[] Small, Edge, Bar, BarEdge, Long, Ends; public Func<double, double[]> Barred; }
        // a folded wing. o: the front of its shoulder, long: to the back, high; lean: how far its upper edge lies in over the back, tuck: how far its tip goes in to the tail, sink: how far down; s: the side it is on (or both sides of one board)
        static void Folded(Sculpt m, double[] o, int s, double length, double high, double lean, double tuck, double sink, Coat c, int seed)
        {
            double[] P(double a, double b, double lift)
            {
                double prof = a < .26 ? Math.Sqrt(Math.Max(.02, 1 - Math.Pow(1 - a / .26, 2))) : 1 - .55 * Math.Pow(Math.Max(0, (a - .42) / .58), 1.4), y = o[1] - sink * a * length - b * .5 * high * prof, round = 1 - .8 * b * b * prof * prof;
                return C(s * (o[0] - lean * Math.Max(0, -b) * prof * prof - .25 * lean * Math.Max(0, b) * prof * prof - tuck * a * a + lift + .10 * high * round * Math.Min(1, a * 5)), y, o[2] - a * length);
            }
            double[] G(double a, double b) { var g = Sculpt.Unit(Rounding.Cross(Sculpt.Less(P(a + .03, b, 0), P(a - .03, b, 0)), Sculpt.Less(P(a, b + .05, 0), P(a, b - .05, 0)))); return g[0] * s < 0 ? C(-g[0], -g[1], -g[2]) : g; }
            int from = m.Count, first = m.Tri.Count; for (int i = 0; i <= 8; i++) for (int j = 0; j <= 6; j++) { double a = i / 8.0, b = j / 3.0 - 1; m.Corner(P(a, b, -(j == 0 || j == 6 || i == 0 ? .10 * high : .003)), G(Math.Max(.05, a), b), a < .5 ? c.Small : c.Long, .72); }
            for (int i = 0; i < 8; i++) for (int j = 0; j < 6; j++) { int a = from + i * 7 + j; m.Face(a, a + 1, a + 7); m.Face(a + 1, a + 8, a + 7); } m.Light(from, first);
            for (int k = 0; k < 7; k++)      // the long feathers, the uppermost over the others
            {
                double b = .92 - .27 * k, till = 1.10 - .045 * (6 - k) + .02 * Sculpt.Dice(k, seed), end = b * .30 - .10; var way = C(0, 0, 0); var at = new List<double[]>(); for (int q = 0; q <= 5; q++) { double t = q / 5.0, a = .36 + (till - .36) * t; at.Add(P(a, b + (end - b) * Math.Pow(t, 1.5), .0012 * k + .0015)); }
                var g = G(.7, b); var d = Sculpt.Unit(Sculpt.Less(at[5], at[1])); way = Sculpt.Unit(Rounding.Cross(g, d)); if (Rounding.Dot(Rounding.Cross(way, d), g) < 0) way = C(-way[0], -way[1], -way[2]); double dark = 1 - .10 * (k % 2); Quill(m, at, way, high * .165, u => Lit(c.Barred != null ? c.Barred(u + .05 * k) : Mix(c.Long, c.Ends, Ease(.55, 1, u)), dark), .7, 1.16, false);
            }
            for (int row = 4; row >= 0; row--) { double a = .025 + .092 * row; int n = row == 0 ? 4 : row < 3 ? 6 : 5; bool bar = row == 4; for (int k = 0; k < n; k++) { double b = -.86 + 1.72 * (k + .5) / n + .05 * (row % 2 * 2 - 1), l = length * (bar ? .32 : .19); var p = P(a, b, .0040 + .0010 * (4 - row)); var d = Sculpt.Unit(Sculpt.Less(P(a + .06, b * .97, 0), P(a, b, 0))); Tile(m, p, d, G(Math.Max(.05, a), b), l, high * .74 / n, bar ? c.Bar : c.Small, bar ? c.BarEdge : c.Edge, .05); } }
        }

        // a leg with a feathered thigh, three toes in front and one behind
        static void Shank(Sculpt m, double x, double z, double hip, double thick, double foot, double[] leg, double[] thigh, bool web = false)
        {
            foreach (int s in new[] { -1, 1 })
            {
                double knee = hip * .52; m.Stick(new[] { C(s * x * 1.02, hip + .020, z - .006), C(s * x, hip * .80, z - .008), C(s * x, knee, z - .004) }, new[] { thick * 3.4, thick * 2.6, thick * 1.35 }, thigh, t => .95 - .2 * t, 8);
                m.Stick(new[] { C(s * x, knee * 1.1, z - .004), C(s * x, knee * .5, z - .001), C(s * x, foot * .22, z) }, new[] { thick * 1.05, thick * .9, thick }, leg, t => 1, 6);
                foreach (double w in new[] { -.52, 0, .52, Math.PI }) { double far = w > 2 ? foot * .55 : foot, dx = Math.Sin(w), dz = Math.Cos(w); m.Stick(new[] { C(s * x, foot * .20, z), C(s * x + dx * far * .55, foot * .16, z + dz * far * .55), C(s * x + dx * far, foot * .05, z + dz * far) }, new[] { thick * .95, thick * .8, thick * .35 }, leg, t => 1.04, 5); }
                if (web) { int a = m.Corner(C(s * x, foot * .18, z), C(0, 1, 0), leg, .95), b = m.Corner(C(s * x + Math.Sin(-.52) * foot * .9, foot * .07, z + Math.Cos(.52) * foot * .9), C(0, 1, 0), leg, .95), c = m.Corner(C(s * x, foot * .08, z + foot * .92), C(0, 1, 0), leg, .95), d = m.Corner(C(s * x + Math.Sin(.52) * foot * .9, foot * .07, z + Math.Cos(.52) * foot * .9), C(0, 1, 0), leg, .95); m.Face(a, b, c); m.Face(a, c, d); }
            }
        }
        // a comb: a red blade with teeth, low: along the head, high: its edge
        static void Comb(Sculpt m, double[][] low, double[][] high, double thick, double[] c)
        {
            foreach (int s in new[] { -1, 1 }) { int from = m.Count; for (int k = 0; k < low.Length; k++) { m.Corner(C(s * thick, low[k][0], low[k][1]), C(s, .1, 0), c, .84); m.Corner(C(s * thick * .35, high[k][0], high[k][1]), C(s, .5, 0), c, 1.12); } for (int k = 0; k + 1 < low.Length; k++) { int a = from + 2 * k; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); } }
        }
        // the eye of a bird: a coloured ring, dark within
        static void Gem(Sculpt m, double x, double y, double z, double r, double[] ring) { foreach (int s in new[] { -1, 1 }) { Ball(m, x * s, y, z, r * .55, r * 1.35, r * 1.35, ring); Ball(m, (x + r * .22) * s, y, z, r * .6, r, r, C(.012, .009, .008)); Ball(m, (x + r * .62) * s, y + r * .42, z + r * .30, r * .24, r * .28, r * .28, C(.90, .90, .88)); } }

        static readonly double[] COMBRED = { .64, .028, .022 }, FOOT = { .74, .40, .06 }, CORN = { .80, .45, .08 }, IRIS = { .80, .34, .03 };

        // ---- the hens: a white one with a dark collar and tail, a brown one on the nest
        sealed class Look { public double[] Body, Edge, Under, Hackle, HackleEdge, Tail, TailEdge; public Coat Wing; }
        static readonly Look PALE_HEN = new Look { Body = C(.86, .81, .69), Edge = C(.97, .95, .88), Under = C(.80, .73, .59), Hackle = C(.055, .055, .065), HackleEdge = C(.96, .93, .84), Tail = C(.030, .034, .040), TailEdge = C(.30, .30, .29), Wing = new Coat { Small = C(.84, .78, .65), Edge = C(.97, .95, .88), Bar = C(.78, .71, .57), BarEdge = C(.97, .94, .87), Long = C(.82, .76, .64), Ends = C(.17, .16, .15) } },
            BROWN_HEN = new Look { Body = C(.33, .115, .034), Edge = C(.52, .225, .075), Under = C(.42, .19, .07), Hackle = C(.40, .13, .025), HackleEdge = C(.78, .42, .10), Tail = C(.055, .030, .020), TailEdge = C(.22, .10, .045), Wing = new Coat { Small = C(.30, .10, .030), Edge = C(.50, .21, .07), Bar = C(.23, .075, .022), BarEdge = C(.56, .27, .10), Long = C(.25, .085, .028), Ends = C(.060, .030, .018) } };
        static readonly Look LACED_HEN = new Look { Body = C(.84, .82, .76), Edge = C(.060, .060, .072), Under = C(.62, .60, .56), Hackle = C(.90, .88, .82), HackleEdge = C(.10, .10, .12), Tail = C(.026, .028, .036), TailEdge = C(.12, .13, .15), Wing = new Coat { Small = C(.82, .80, .74), Edge = C(.060, .060, .072), Bar = C(.86, .84, .78), BarEdge = C(.040, .042, .055), Long = C(.40, .39, .37), Ends = C(.045, .045, .055) } };
        // the hens of one yard are not all of one kind: 0 white, 1 brown, 2 with a dark edge on every feather
        public static void HenOf(int kind, List<double> pos, List<double> nor, List<double> col, List<int> tri) => Hen(new Sculpt(pos, nor, col, tri), kind == 1 ? BROWN_HEN : kind == 2 ? LACED_HEN : PALE_HEN);
        static void Hen(Sculpt m) => Hen(m, PALE_HEN); static void NestHen(Sculpt m) => Hen(m, BROWN_HEN);
        static void Hen(Sculpt m, Look k)
        {
            var h = new Hide(new[,] { { -.112, .150, .014, .016, .020 }, { -.092, .140, .036, .028, .040 }, { -.056, .120, .060, .042, .056 }, { -.010, .104, .0735, .054, .064 }, { .030, .106, .0700, .060, .064 }, { .056, .130, .0550, .050, .054 }, { .070, .162, .0380, .036, .038 }, { .080, .192, .0290, .026, .028 } });
            double[] In(double u, double w) => Mix(Mix(k.Body, k.Under, Ease(.1, .9, -Math.Sin(w))), Mix(k.Hackle, k.Edge, Ease(5.9, 6.8, u)), Ease(4.7, 5.3, u));
            var skin = Skinned(m, .016, .0270, 2200, new Husk(h, In, 6), new Husk(HenSkull(.195, .088), HenPaint(k == LACED_HEN ? k.Hackle : k.Edge)));
            Coated(m, skin, h, .5, 5.0, 0, 2 * Math.PI, .0165, 15, In, (u, w) => k.Edge, (u, w) => .75 * Ease(.2, .9, -Math.Sin(w)), 1.85, .05, 3); Coated(m, skin, h, 4.7, 6.9, 0, 2 * Math.PI, .0120, 14, (u, w) => Mix(k.Hackle, k.Edge, Ease(6.0, 6.8, u)), (u, w) => k.HackleEdge, (u, w) => 0, 2.4, .05, 7);
            HenHead(m, .195, .088, 1, k == LACED_HEN ? k.Hackle : k.Edge, false, true); foreach (int s in new[] { -1, 1 }) Folded(m, C(.077, .132, .056), s, .155, .082, .020, .036, .04, k.Wing, 11);
            // the tail: two leaning fans that meet above, like a roof
            foreach (int s in new[] { -1, 1 }) for (int q = 0; q < 6; q++) { double a = .16 + .235 * q, x = s * (.004 + .0035 * q); Quill(m, Fowl.Bow(C(x, .146, -.082), C(x + s * .010, .150 + .052 * Math.Cos(a), -.092 - .048 * Math.Sin(a)), C(x + s * (.010 + .004 * q), .148 + .098 * Math.Cos(a), -.094 - .088 * Math.Sin(a)), 4), Sculpt.Unit(C(-s * .45, Math.Sin(a) * .9, -Math.Cos(a) * .9)), .0150, u => Mix(k.Tail, k.TailEdge, Ease(.78, 1, u)), .8, 1.25); }
            Shank(m, .030, 0, .066, .0052, .036, FOOT, k.Under);
        }
        // the head of a hen or a cock: y, z: its middle; big: a cock's comb and wattles
        static Hide HenSkull(double y, double z) => new Hide(new[,] { { z - .034, y - .004, .014, .014, .020 }, { z - .020, y, .0265, .024, .030 }, { z, y + .002, .0305, .027, .030 }, { z + .020, y - .002, .0245, .021, .023 }, { z + .034, y - .007, .0135, .012, .014 } });
        static Func<double, double, double[]> HenPaint(double[] c) => (u, w) => Mix(c, COMBRED, Ease(1.7, 2.5, u) * Ease(-.2, .35, .62 - Math.Abs(Math.Sin(w) - .05)));
        static void HenHead(Sculpt m, double y, double z, double big, double[] c, bool cock, bool whole = false)      // whole: its skull is part of the skin already
        {
            if (!whole) HenSkull(y, z).Draw(m, 14, 2, HenPaint(c));
            m.Stick(new[] { C(0, y - .003, z + .024), C(0, y - .005, z + .044), C(0, y - .013, z + .060) }, new[] { .0125, .0085, .0018 }, CORN, t => 1.05 - .12 * t, 8); m.Stick(new[] { C(0, y - .013, z + .026), C(0, y - .015, z + .042), C(0, y - .018, z + .051) }, new[] { .0085, .0058, .0015 }, CORN, t => .82, 7);
            Gem(m, .0275, y + .006, z + .010, .0060, IRIS); double t0 = cock ? 1.75 : 1;
            var low = new List<double[]>(); var high = new List<double[]>(); for (int k = 0; k <= 10; k++) { double t = k / 10.0; low.Add(new[] { y + .012 + .014 * Math.Sin(Math.PI * Math.Min(1, t * 1.1)), z + .036 - .062 * t }); high.Add(new[] { y + .018 + (k % 2 == 1 ? .034 : .017) * t0 * Math.Sin(Math.PI * (.16 + .74 * t)), z + .038 - .070 * t - (cock ? .012 * t : 0) }); } Comb(m, low.ToArray(), high.ToArray(), .0045, COMBRED);
            foreach (int s in new[] { -1, 1 }) { Ball(m, s * .0095, y - .030 - .008 * (t0 - 1), z + .027, .0042, .0135 * (.6 + .4 * t0), .0080, COMBRED); Ball(m, s * .0275, y - .010, z - .006, .0028, .0085, .0060, C(.86, .80, .72)); }
        }

        // ---- the cocks: a red one with a golden collar, a black one
        static readonly Look RED_COCK = new Look { Body = C(.30, .035, .016), Edge = C(.50, .085, .028), Under = C(.022, .024, .026), Hackle = C(.62, .20, .020), HackleEdge = C(.90, .50, .07), Wing = new Coat { Small = C(.30, .030, .014), Edge = C(.52, .080, .022), Bar = C(.016, .060, .075), BarEdge = C(.035, .20, .19), Long = C(.42, .17, .045), Ends = C(.060, .035, .022) } },
            BLACK_COCK = new Look { Body = C(.016, .017, .024), Edge = C(.045, .070, .075), Under = C(.012, .012, .015), Hackle = C(.58, .27, .025), HackleEdge = C(.90, .62, .14), Wing = new Coat { Small = C(.018, .020, .028), Edge = C(.050, .080, .090), Bar = C(.016, .050, .080), BarEdge = C(.035, .17, .20), Long = C(.030, .030, .036), Ends = C(.012, .012, .015) } };
        static void Cock(Sculpt m, Look k)
        {
            var h = new Hide(new[,] { { -.112, .172, .016, .018, .022 }, { -.090, .162, .040, .032, .046 }, { -.050, .144, .064, .048, .064 }, { -.004, .128, .081, .062, .076 }, { .036, .132, .0780, .068, .074 }, { .062, .162, .0610, .056, .060 }, { .078, .200, .0400, .037, .040 }, { .090, .230, .0300, .027, .030 } });
            double[] In(double u, double w) => Mix(Mix(k.Body, k.Under, Math.Max(Ease(.0, .55, -Math.Sin(w)), Ease(4.1, 5.0, u) * Ease(.5, -.2, Math.Sin(w)))), k.Hackle, Ease(4.9, 5.4, u));
            var skin = Skinned(m, .016, .0280, 2000, new Husk(h, In, 6), new Husk(HenSkull(.234, .098), HenPaint(k.HackleEdge)));
            Coated(m, skin, h, .5, 5.1, 0, 2 * Math.PI, .0180, 16, In, (u, w) => Mix(k.Edge, Lit(k.Under, 2.6), Math.Max(Ease(.0, .55, -Math.Sin(w)), Ease(4.1, 5.0, u) * Ease(.5, -.2, Math.Sin(w)))), (u, w) => .7 * Ease(.2, .9, -Math.Sin(w)), 1.85, .05, 13); Coated(m, skin, h, 4.7, 6.9, 0, 2 * Math.PI, .0130, 16, (u, w) => k.Hackle, (u, w) => k.HackleEdge, (u, w) => 0, 2.7, .05, 17);
            HenHead(m, .234, .098, 1, k.HackleEdge, true, true); double[] dark = C(.012, .050, .040), green = C(.02, .19, .13), blue = C(.02, .09, .22);
            // the bows of the tail, the uppermost the longest; golden feathers hang down beside its root
            for (int q = 0; q < 13; q++) { int s = q == 0 ? 0 : (q & 1) == 0 ? -1 : 1; double r = (q + 1) / 2 / 6.0, x = s * (.006 + .028 * r), up = 1 - .62 * r; Quill(m, Fowl.Bow(C(x, .172, -.074), C(s * .040 * r + x, .242 + .100 * up, -.118 - .02 * r), C(s * (.050 * r + .012), .246 + .024 * up - .085 * r, -.196 - .040 * up + .035 * r), 8), Sculpt.Unit(C(1, -.35 * s * r, s * .25)), .0135, u => Mix(dark, q % 3 == 2 ? blue : green, Ease(.05, .8, u)), .3, 1.3); }
            // step U1181: they lie on its rump and hang down over it; before they stood off to the sides, and beside the bird one saw their edges only: a comb of yellow needles
            foreach (int s in new[] { -1, 1 }) for (int q = 0; q < 8; q++)
            {
                var at = new List<double[]>(); for (int i = 0; i < 5; i++) { double a = i / 4.0, u = 2.45 - .20 * q - (.80 - .06 * q) * a, w = Math.PI / 2 - s * (.10 + (1.12 - .03 * q) * Math.Pow(a, 1.15)); at.Add(Plus(h.At(u, w), h.Out(u, w), .0058 + .0016 * (q % 2) + .0045 * a)); }
                var g = h.Out(2.05 - .17 * q, Math.PI / 2 - s * .62); var d = Sculpt.Unit(Sculpt.Less(at[3], at[1])); var way = Sculpt.Unit(Rounding.Cross(g, d)); if (Rounding.Dot(Rounding.Cross(way, d), g) < 0) way = C(-way[0], -way[1], -way[2]); Quill(m, at, way, .0078, u => Mix(k.Hackle, k.HackleEdge, u), .2, 1.15, true);
            }
            Shank(m, .032, 0, .080, .0060, .042, FOOT, Lit(k.Under, 1.4));
        }
        // a wing that is a model of its own hangs from its upper edge and is the same for both sides: a board with feathers on either face
        static void Hung(Sculpt m, double front, double length, double high, Coat c, int seed) { foreach (int s in new[] { -1, 1 }) Folded(m, C(.0055, -.5 * high + .006, front), s, length, high, .004, .001, .05, c, seed); }

        // ---- the turkey: bronze, each feather with a black band and a light edge, a bare blue head, a beard on its breast
        static readonly double[] BRONZE = { .115, .052, .022 }, BRASS = { .46, .22, .060 }, SOOT = { .020, .014, .012 }, STRAW = { .74, .61, .40 }, SKIN = { .34, .46, .62 }, FLUSH = { .60, .045, .040 };
        static readonly Coat TURKEYWING = new Coat { Small = C(.085, .040, .020), Edge = C(.40, .19, .055), Bar = C(.10, .045, .020), BarEdge = C(.50, .27, .10), Long = SOOT, Ends = SOOT, Barred = u => (u * 7 % 1) < .45 ? C(.56, .50, .40) : C(.075, .055, .042) };
        static void Turkey(Sculpt m)
        {
            var h = new Hide(new[,] { { -.132, .176, .020, .024, .028 }, { -.108, .172, .054, .044, .056 }, { -.060, .166, .085, .064, .084 }, { .000, .156, .099, .080, .098 }, { .054, .152, .0930, .084, .090 }, { .086, .180, .0600, .056, .062 }, { .100, .220, .0290, .0275, .0290 }, { .107, .258, .0190, .0180, .0190 }, { .112, .292, .0175, .0170, .0180 }, { .114, .314, .0185, .0175, .0190 } });
            double[] In(double u, double w) => Mix(Mix(BRONZE, SOOT, Ease(.0, .8, -Math.Sin(w))), Mix(FLUSH, SKIN, Ease(6.8, 8.2, u + .25 * Math.Sin(5 * w))), Ease(5.45, 5.75, u));
            var neck = new Hide(new[,] { { .080, .186, .040, .040, .038 }, { .098, .222, .026, .024, .025 }, { .107, .258, .019, .018, .019 }, { .112, .292, .0175, .017, .018 }, { .114, .318, .0195, .018, .020 } });
            for (int k = 0; k < 34; k++) { double u = .35 + 2.5 * Sculpt.Dice(k, 41), w = -Math.PI / 2 + (Sculpt.Dice(k, 42) - .5) * 4.2, r = .0035 + .0035 * Sculpt.Dice(k, 43); var p = neck.At(u, w); Ball(m, p[0], p[1], p[2], r, r * 1.15, r, Mix(FLUSH, C(.72, .20, .20), Sculpt.Dice(k, 44))); }
            var head = new Hide(new[,] { { .088, .322, .012, .013, .016 }, { .100, .325, .0215, .019, .022 }, { .120, .325, .0245, .020, .021 }, { .137, .320, .0170, .014, .015 }, { .147, .316, .0100, .009, .010 } }); 
            var skin = Skinned(m, .014, .0175, 2000, new Husk(h, In, 6), new Husk(head, (u, w) => Mix(SKIN, C(.70, .76, .84), Ease(.2, 1, Math.Sin(w)))));
            Coated(m, skin, h, .4, 5.6, 0, 2 * Math.PI, .0245, 16, (u, w) => Mix(BRONZE, SOOT, Ease(.3, 1, -Math.Sin(w))), (u, w) => Mix(BRASS, C(.62, .34, .12), Ease(3.2, 5.0, u)), (u, w) => .5 * Ease(.3, .95, -Math.Sin(w)), 1.9, .06, 23);
            m.Stick(new[] { C(0, .318, .140), C(0, .315, .156), C(0, .306, .171) }, new[] { .0095, .0065, .0016 }, C(.66, .53, .30), t => 1, 8); Gem(m, .0215, .328, .124, .0052, C(.42, .24, .10)); foreach (int s in new[] { -1, 1 }) Ball(m, s * .008, .290, .134, .0060, .0190, .0080, FLUSH);
            m.Stick(new[] { C(0, .332, .142), C(.004, .334, .158), C(.013, .318, .168), C(.015, .290, .166), C(.014, .264, .163) }, new[] { .0045, .0060, .0062, .0058, .0045 }, FLUSH, t => .95 + .15 * t, 8);
            for (int k = 0; k < 7; k++) Lock(m, C((k - 3) * .0024, .166, .136), Sculpt.Unit(C((k - 3) * .05, -1, .10)), C(0, .1, 1), .058, .0034, SOOT, 1.1 + .4 * Sculpt.Dice(k, 45), .1, true); Shank(m, .040, 0, .088, .0072, .046, C(.52, .27, .24), C(.050, .026, .014));
        }
        // its tail: a wheel of barred feathers with a black band and a light end, shorter ones before them
        static void TurkeyFan(Sculpt m)
        {
            double[] dark = C(.050, .026, .014), rust = C(.26, .115, .040); double[] Long(double u) => u > .80 ? STRAW : u > .67 ? SOOT : u > .60 ? C(.42, .20, .06) : (u * 13 % 1) < .5 ? dark : rust; double[] Short(double u) => u > .85 ? C(.66, .50, .30) : u > .70 ? SOOT : (u * 9 % 1) < .5 ? dark : Lit(rust, 1.2);
            for (int k = 0; k < 17; k++) { double a = (k - 8) * .172, x = Math.Sin(a), y = Math.Cos(a), back = -.004 * (k % 2) - .003; var at = new List<double[]>(); for (int q = 0; q <= 14; q++) { double t = q / 14.0, r = .018 + .207 * t; at.Add(C(x * r, y * r, back - .014 * t * t)); } Quill(m, at, C(y, -x, 0), .0250, Long, 2.6, 1.12); }
            for (int k = 0; k < 11; k++) { double a = (k - 5) * .235, x = Math.Sin(a), y = Math.Cos(a); var at = new List<double[]>(); for (int q = 0; q <= 8; q++) { double t = q / 8.0, r = .010 + .108 * t; at.Add(C(x * r, y * r, .009 + .003 * (k % 2) - .004 * t)); } Quill(m, at, C(y, -x, 0), .0195, Short, 1.2, 1.12); }
        }

        // ---- the drake of the pond
        static void PondDuck(Sculpt m)
        {
            double[] grey = C(.52, .49, .43), pale = C(.80, .77, .70), chest = C(.17, .055, .028), rim = C(.36, .15, .075), green = C(.012, .105, .052), shine = C(.03, .27, .13), black = C(.018, .020, .022);
            var h = new Hide(new[,] { { -.176, .086, .016, .012, .014 }, { -.148, .076, .048, .024, .034 }, { -.095, .060, .080, .042, .062 }, { -.025, .051, .0975, .056, .064 }, { .045, .055, .0930, .061, .062 }, { .086, .079, .0580, .048, .057 }, { .101, .108, .0385, .035, .039 }, { .107, .134, .0330, .031, .032 }, { .110, .152, .0320, .030, .030 } });
            double[] In(double u, double w) => u > 5.72 ? Mix(green, shine, Ease(.1, .9, Math.Sin(w * 1 + .4))) : u > 5.36 ? C(.93, .93, .90) : Mix(Mix(Mix(grey, black, Ease(2.0, 1.35, u)), chest, Ease(3.9, 4.6, u)), pale, Ease(.35, .8, -Math.Sin(w)) * Ease(4.6, 4.0, u));
            var head = new Hide(new[,] { { .068, .158, .018, .018, .022 }, { .084, .164, .036, .032, .036 }, { .110, .167, .0425, .036, .037 }, { .137, .162, .0365, .029, .030 }, { .156, .153, .022, .018, .019 } });
            var skin = Skinned(m, .016, .0300, 3000, new Husk(h, In, 6), new Husk(head, (u, w) => Mix(green, shine, Ease(.0, .95, Math.Sin(w)) * .8 + .2 * Ease(2.2, 3.4, u))));
            Coated(m, skin, h, .45, 4.9, -.25, Math.PI + .25, .0190, 12, In, (u, w) => Mix(Mix(Mix(pale, Lit(black, 2.4), Ease(2.0, 1.35, u)), rim, Ease(3.9, 4.6, u)), C(.86, .84, .79), Ease(.35, .8, -Math.Sin(w)) * Ease(4.6, 4.0, u)), (u, w) => Ease(3.4, 4.6, u) * .6, 1.85, .035, 53);
            var bill = new Hide(new[,] { { .146, .156, .0205, .016, .011 }, { .166, .150, .0190, .011, .008 }, { .188, .143, .0215, .0065, .0055 }, { .204, .140, .0190, .0050, .0045 }, { .212, .139, .0100, .0030, .0030 } }); bill.Draw(m, 12, 2, (u, w) => Mix(C(.78, .52, .05), C(.62, .36, .03), Ease(.2, -.6, Math.Sin(w)))); Gem(m, .0375, .173, .126, .0072, C(.10, .05, .02));
            var c = new Coat { Small = C(.36, .33, .29), Edge = C(.62, .59, .52), Bar = C(.025, .06, .34), BarEdge = C(.86, .86, .84), Long = C(.26, .22, .18), Ends = C(.13, .11, .09) }; foreach (int s in new[] { -1, 1 }) Folded(m, C(.100, .074, .080), s, .220, .080, .034, .056, -.04, c, 57);
            for (int k = -3; k <= 3; k++) Quill(m, Fowl.Bow(C(k * .009, .080 - .001 * k * k, -.146), C(k * .013, .086 - .001 * k * k, -.180), C(k * .018, .090 - .002 * k * k, -.212 + .005 * k * k), 3), Sculpt.Unit(C(1, 0, .10 * k)), .0125, u => Mix(C(.66, .63, .57), C(.92, .90, .85), u), .3); for (int k = 0; k < 2; k++) { double x = k * .007 - .0035, f = 1 - .16 * k; Quill(m, new List<double[]> { C(x, .090, -.128), C(x, .090 + .016 * f, -.156), C(x, .090 + .034 * f, -.166 * f - .006), C(x, .090 + .046 * f, -.152), C(x, .090 + .041 * f, -.139) }, C(1, 0, 0), .0052, u => Mix(Lit(black, 1.6), green, u), .5); }      // step U881: on a black rump: on the pale one the two looked like eyes from behind
        }

        // ---- the goose
        static readonly double[] GOOSE = { .88, .88, .84 }, GOOSESHADE = { .74, .74, .69 }, GOOSELIGHT = { .97, .97, .95 }, GOOSEFOOT = { .86, .27, .025 };
        static void Goose(Sculpt m)
        {
            double[] shade = GOOSESHADE, light = GOOSELIGHT; GooseBody(m, true); GooseHead(m, true);
            var c = new Coat { Small = shade, Edge = light, Bar = shade, BarEdge = light, Long = C(.80, .80, .75), Ends = C(.66, .66, .62) }; foreach (int s in new[] { -1, 1 }) Folded(m, C(.073, .143, .058), s, .192, .080, .022, .040, .00, c, 67);
        }
        static void GooseBody(Sculpt m) => GooseBody(m, false); static void GooseHead(Sculpt m) => GooseHead(m, false);
        static void GooseBody(Sculpt m, bool whole)      // without its wings; whole: with the neck, of one skin with it
        {
            double[] white = GOOSE, shade = GOOSESHADE, light = GOOSELIGHT, orange = GOOSEFOOT;
            var h = new Hide(new[,] { { -.142, .152, .014, .013, .016 }, { -.118, .144, .038, .028, .036 }, { -.070, .126, .064, .046, .060 }, { -.012, .116, .0755, .056, .066 }, { .042, .118, .071, .060, .062 }, { .082, .134, .050, .048, .048 }, { .102, .150, .028, .030, .030 } });
            double[] In(double u, double w) => Mix(Mix(white, shade, Ease(.1, .95, -Math.Sin(w)) * (whole ? .8 : 1)), light, whole ? Ease(2.6, 4.6, u) : 0);
            if (!whole) { h.Draw(m, 18, 2, In); Tiles(m, h, .5, 6.05, 0, 2 * Math.PI, 12, 15, (u, w) => shade, (u, w) => light, 1.9, .09, 63); Breast(m, h, 3, 4, (u, w) => shade, (u, w) => light, 64); }
            else
            {
                h = new Hide(new[,] { { -.142, .152, .014, .013, .016 }, { -.118, .144, .038, .028, .036 }, { -.070, .126, .064, .046, .060 }, { -.012, .116, .0755, .056, .066 }, { .040, .122, .070, .058, .064 }, { .072, .146, .050, .046, .052 }, { .085, .180, .0320, .030, .032 }, { .088, .216, .0225, .0215, .0220 }, { .087, .252, .0195, .0185, .0195 }, { .092, .282, .0205, .0195, .0200 } });
                var skin = Skinned(m, .020, .0195, 2600, new Husk(h, In, 6), new Husk(GooseSkull(), (u, w) => light)); Coated(m, skin, h, .5, 3.9, -.75, Math.PI + .75, .0145, 14, In, (u, w) => light, (u, w) => Math.Max(Ease(2.4, 3.8, u), Ease(.0, .6, -Math.Sin(w))), 1.8, .035, 63);
            }
            for (int k = -3; k <= 3; k++) Quill(m, Fowl.Bow(C(k * .008, .148, -.112), C(k * .012, .160 - .001 * k * k, -.146), C(k * .017, .168 - .003 * k * k, -.176 + .003 * k * k), 3), Sculpt.Unit(C(1, 0, .12 * k)), .0125, u => Mix(shade, light, u), .4); Shank(m, .030, 0, .074, .0062, .042, orange, shade, true);
        }
        static Hide GooseSkull() => new Hide(new[,] { { .066, .286, .013, .014, .016 }, { .080, .290, .0275, .024, .026 }, { .102, .291, .0310, .026, .027 }, { .124, .285, .0235, .020, .021 }, { .136, .280, .0140, .013, .014 } });
        static void GooseHead(Sculpt m, bool whole)
        {
            double[] light = GOOSELIGHT, orange = GOOSEFOOT;
            if (!whole) GooseSkull().Draw(m, 14, 2, (u, w) => light);
            var bill = new Hide(new[,] { { .124, .284, .0155, .0165, .0125 }, { .142, .278, .0130, .0110, .0095 }, { .158, .271, .0110, .0070, .0070 }, { .168, .267, .0060, .0040, .0045 } }); bill.Draw(m, 12, 2, (u, w) => Mix(orange, C(.90, .62, .42), Ease(2.3, 3, u))); Ball(m, 0, whole ? .294 : .297, whole ? .133 : .130, .0085, .0080, .0095, orange); Gem(m, .0275, .296, .108, .0052, C(.80, .32, .03));
        }
    }
}
