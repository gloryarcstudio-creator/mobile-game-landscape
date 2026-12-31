// Step U1209: what is brought to a housewarming (Core/Housewarming): a round loaf with a little cellar of salt on an embroidered towel, flowers in a jug, a patchwork quilt folded and tied up, a kitten in a
// basket; and what stands before the new house: two birch posts with bunches of flowers, the ribbon between them with its bow, gilded scissors, a small table under a cloth.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const double HWPOST = .56, HWSPAN = .54, HWRIBBON = .270, HWTABLE = .205, HWTOP = .180;      // how high the posts are, how far apart, how high the ribbon hangs, the table's top and its half width
        static double[] Linencloth() => C(.92, .88, .78); static double[] Stitchred() => C(.72, .070, .045); static double[] Ribboncoral() => C(.900, .165, .090); static double[] Ribbonteal() => C(.030, .420, .400);

        // a post of birch with a bunch of flowers on its top and two ribbons tied under it
        static void HwPost(Sculpt m)
        {
            const int R = 22; var row = new double[R + 3, 2]; for (int k = 0; k <= R; k++) { row[k, 0] = .0165 - .0035 * k / R; row[k, 1] = -.05 + (HWPOST + .05) * k / R; } row[R + 1, 0] = .0125; row[R + 1, 1] = HWPOST; row[R + 2, 0] = 0; row[R + 2, 1] = HWPOST;
            Turn(m, row, 14, (k, w) => { double dash = Sculpt.Dice(k * 1.0, Math.Floor(w * 14 / (2 * Math.PI) / 3 + k * .37)); return k > R ? Lit(SAPWOOD, 1) : dash > .90 && k % 3 != 0 ? C(.090, .078, .068) : Lit(C(.86, .83, .76), .86 + .16 * Sculpt.Dice(k, w)); });
            Nosegay(m, C(0, HWPOST - .012, 0), .064, .064, .066, 2, 1209); Orb(m, C(0, HWPOST - .022, 0), .021, .017, .021, y => Lit(Ribboncoral(), .9 + .2 * y), 10, 6);
            foreach (int s in new[] { -1, 1 })
            {
                var c = s < 0 ? Ribbonteal() : Ribboncoral(); Trinkets.Sheet(m, 12, 2, (u, v) => { double y = HWPOST - .026 - .190 * u * (s < 0 ? 1 : .82), out_ = .018 + .020 * Math.Sin(u * 2.4) + .006 * Math.Sin(u * 9 + s); return C(s * out_ + (v - .5) * .017 * (1 - .1 * u), y, .010 + .012 * Math.Sin(u * 7 + s * 1.3)); }, (u, v) => Lit(c, .92 + .14 * Math.Sin(u * 7 + s * 1.3)), .80);
            }
        }
        // one half of the ribbon, from the post toward +x, and the bow that sits in the middle of it (it stays on one of the halves)
        static void HwRibbon(Sculpt m)
        {
            double long1 = HWSPAN / 2 + .004; Turn(m, new[,] { { .0168, -.021 }, { .0186, -.018 }, { .0186, .018 }, { .0168, .021 } }, 14, (k, w) => Lit(Ribboncoral(), .95));
            Trinkets.Sheet(m, 14, 4, (u, v) => C(.016 + (long1 - .016) * u, (v - .5) * .040 - .020 * Math.Sin(Math.PI / 2 * u), .0025 * Math.Sin(u * 11) + .004 * (v - .5)), (u, v) => v < .2 || v > .8 ? C(.95, .70, .20) : Lit(Ribboncoral(), .95 + .08 * Math.Sin(u * 11)), .82);
        }
        static void HwBow(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 })
            {
                foreach (var (up, size) in new[] { (.42, 1.0), (-.10, .82) })      // two loops on each side
                    Trinkets.Sheet(m, 16, 3, (u, v) => { double a = 2 * Math.PI * u, x = .040 * size * (1 - Math.Cos(a)) , y = .022 * size * Math.Sin(a) * (1 - .25 * Math.Cos(a)); double c = Math.Cos(up), k = Math.Sin(up); return C(s * (x * c - y * k), x * k + y * c, .006 + (v - .5) * .034 * (.45 + .55 * Math.Sin(Math.PI * u)) + .006 * size); }, (u, v) => Lit(Ribboncoral(), .82 + .30 * Math.Sin(Math.PI * u) + (v < .3 || v > .7 ? .06 : 0)), .72);
                Trinkets.Sheet(m, 10, 2, (u, v) => { double fork = u > .8 ? (u - .8) * .11 * Math.Abs(v - .5) * 2 : 0; return C(s * (.010 + .046 * u + .006 * Math.Sin(u * 5)) + (v - .5) * .030 * (.5 + .5 * u), -.008 - .098 * u - fork, .008 + .008 * Math.Sin(u * 6 + s)); }, (u, v) => Lit(Ribboncoral(), .90 + .12 * Math.Sin(u * 6 + s)), .80);
            }
            Orb(m, C(0, 0, .010), .0150, .0170, .0125, y => Lit(Ribboncoral(), .95 + .15 * y), 12, 7); Orb(m, C(0, 0, .0205), .0058, .0058, .0036, y => C(.95, .70, .20), 8, 5);
        }
        // half of a pair of scissors: its blade toward +x, the eye behind; turned about the rivet at the origin
        static void HwBlade(Sculpt m)
        {
            Plate(m, 8, 2, (u, v) => C(-.006 + .076 * u, (v - .35) * .0145 * (1 - .92 * u * u), .0012), (u, v) => .0010, (u, v, up) => Lit(KEEN, .92 + .16 * v)); m.Stick(new[] { C(.004, .001, .0012), C(-.018, -.007, .0012), C(-.030, -.013, .0012) }, new[] { .0040, .0034, .0030 }, Ornaments.BRASS, t => 1.05, 7);
            var ring = new List<double[]>(); for (int k = 0; k <= 14; k++) { double a = 2 * Math.PI * k / 14; ring.Add(C(-.044 + .0155 * Math.Cos(a), -.0195 + .0125 * Math.Sin(a), .0012)); } m.Stick(ring, Even(15, .0030), Ornaments.BRASS, t => 1.1, 6); Orb(m, C(0, 0, .0030), .0036, .0036, .0020, y => Lit(Ornaments.BRASS, 1.2), 8, 5);
        }
        // the table: a round top under a cloth that hangs down in folds with a stitched border, three legs
        static double[] Stitchblue() => C(.045, .260, .400);
        // a stitched lozenge on a cloth: its middle, the way out of the cloth, its half height
        static void Lozenge(Sculpt m, double[] o, double[] g, double r, double[] c) { var side = Sculpt.Unit(Rounding.Cross(Math.Abs(g[1]) > .9 ? C(0, 0, 1) : C(0, 1, 0), g)); var up = Rounding.Cross(g, side); int f = m.Count; m.Corner(Plus(o, up, r), g, c); m.Corner(Plus(o, side, r * .78), g, c); m.Corner(Plus(o, up, -r), g, c); m.Corner(Plus(o, side, -r * .78), g, c); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }
        static void HwTable(Sculpt m)
        {
            for (int k = 0; k < 3; k++) { double a = 2 * Math.PI * k / 3 + .5; m.Stick(new[] { C(.112 * Math.Cos(a), HWTABLE - .012, .112 * Math.Sin(a)), C(.132 * Math.Cos(a), .090, .132 * Math.Sin(a)), C(.142 * Math.Cos(a), -.030, .142 * Math.Sin(a)) }, new[] { .0105, .0090, .0105 }, OAKEN, t => 1, 9); }
            const int A = 72; const double HANG = .098; double Fold(double w) => Math.Cos(9 * w) + .35 * Math.Sin(4 * w + .8); double[] Cloth(double t, double w)
            {
                if (t < .30) { double q = t / .30; return C(HWTOP * q * Math.Cos(w), HWTABLE, HWTOP * q * Math.Sin(w)); } double d = (t - .30) / .70, r = HWTOP + .008 * Math.Min(1, d * 6) + (.012 + .011 * Fold(w)) * d; return C(r * Math.Cos(w), HWTABLE - HANG * d - .004 * Math.Min(1, d * 6), r * Math.Sin(w));
            }
            foreach (int side in new[] { 1, -1 })
            {
                double[] rows = side > 0 ? new[] { 0, .15, .285, .30, .315, .36, .48, .60, .70, .70, .718, .718, .80, .872, .872, .890, .890, .965, .965, 1 } : new[] { .30, .36, .62, 1 }; int from = m.Count, first = m.Tri.Count; for (int row = 0; row < rows.Length; row++) for (int k = 0; k < A; k++)
                {
                    double t = rows[row];
                    double w = 2 * Math.PI * k / A, d = Math.Max(0, (t - .30) / .70); var p = Cloth(t, w); double slope = -(.011 * -9 * Math.Sin(9 * w)) * d / HWTOP; double[] n = t < .29 ? C(0, 1, 0) : t < .32 ? C(Math.Cos(w), .8, Math.Sin(w)) : C(Math.Cos(w) - slope * -Math.Sin(w), .10, Math.Sin(w) - slope * Math.Cos(w)); if (side < 0) n = C(-n[0], -n[1], -n[2]);
                    bool stitch = side > 0 && (row == 10 || row == 9 || row == 13 || row == 14 || row >= 17); double shade = t < .29 ? 1 : .88 + .13 * Math.Cos(9 * w) * d; m.Corner(C(p[0] * (side < 0 ? .985 : 1), p[1], p[2] * (side < 0 ? .985 : 1)), n, stitch ? Stitchred() : Linencloth(), shade * (side < 0 ? .62 : 1));
                }
                for (int r = 0; r + 1 < rows.Length; r++) for (int k = 0; k < A; k++) { int a = from + r * A + k, b = from + r * A + (k + 1) % A; m.Lay(a, b, a + A); m.Lay(b, b + A, a + A); } m.Settle(first);
            }
            for (int k = 0; k < 36; k++) { double w = 2 * Math.PI * k / 36, e = .002; var p = Cloth(.795, w); var along = Sculpt.Less(Cloth(.795, w + e), Cloth(.795, w - e)); var g = Sculpt.Unit(C(along[2], .10 * e, -along[0])); if (g[0] * Math.Cos(w) + g[2] * Math.Sin(w) < 0) g = C(-g[0], -g[1], -g[2]); Lozenge(m, Plus(p, g, .0008), g, k % 2 == 0 ? .0088 : .0050, k % 2 == 0 ? Stitchred() : Stitchblue()); }
        }
        // the embroidered towel: its middle lies, its ends hang from two hands (or lie out flat); red birds and lozenges in rows, a fringe
        static void Rushnik(Sculpt m, bool laid)
        {
            const double HALF = .185, WIDE = .036; double[] On(double s, double v)
            {
                double z = (v - .5) * 2 * WIDE, l = Math.Abs(s) * HALF, e = Math.Sign(s); if (laid) return C(e * Math.Min(l, .098), .0030 + .0014 * Math.Sin(l * 60 + v), z * (1 + .05 * Math.Sin(l * 40))); const double TOP = .070, BEND = .020;
                if (l < TOP) return C(e * l, -.004 + .003 * Math.Cos(l * 40), z); double d = l - TOP; if (d < BEND) { double a = d / BEND * Math.PI / 2; return C(e * (TOP + BEND * .64 * Math.Sin(a)), -.004 - BEND * .64 * (1 - Math.Cos(a)), z); } return C(e * (TOP + BEND * .64 + .004 * Math.Sin((d - BEND) * 50)), -.004 - BEND * .64 - (d - BEND), z * (1 - .10 * Math.Min(1, (d - BEND) * 20)));
            }
            int n = laid ? 74 : 74; Trinkets.Sheet(m, n, 12, (u, v) => On(u * 2 - 1, v), (u, v) => { double l = Math.Abs(u * 2 - 1), e = laid ? (.098 - Math.Min(.098, l * HALF)) * 1.0 : (1 - l) * HALF; return e < .004 || e > .009 && e < .0135 || e > .040 && e < .0445 ? Stitchred() : Linencloth(); }, .84);
            foreach (int end in new[] { -1, 1 }) for (int k = 0; k < 9; k++) { double at = end * (laid ? 1 : 1 - .0270 / HALF), v = .10 + .80 * k / 8; if (laid) at = end * .098 / HALF * .80; var p = On(at, v); var g = laid ? C(0, 1, 0) : C(end, .0, 0); Lozenge(m, Plus(p, g, .0024), g, k % 2 == 0 ? .0078 : .0044, k % 2 == 0 ? Stitchred() : Stitchblue()); }
        }
        static void Saltloaf(Sculpt m)
        {
            double[] dark = C(.46, .205, .050), gold = C(.80, .46, .140); Turn(m, new[,] { { 0, 0 }, { .046, 0 }, { .0600, .0060 }, { .0660, .0180 }, { .0640, .0320 }, { .0530, .0450 }, { .0340, .0530 }, { .0230, .0550 }, { .0205, .0520 }, { 0, .0500 } }, 28, (k, w) => Lit(Mix(gold, dark, k < 3 ? .9 : k < 5 ? .55 : .20 + .16 * Math.Sin(w * 5)), 1));
            for (int s = 0; s < 2; s++) { var p = new List<double[]>(); for (int k = 0; k <= 48; k++) { double w = 2 * Math.PI * k / 48, a = 12 * w + s * Math.PI; p.Add(C((.0470 + .0036 * Math.Cos(a)) * Math.Cos(w), .0490 + .0030 * Math.Sin(a), (.0470 + .0036 * Math.Cos(a)) * Math.Sin(w))); } m.Stick(p, Even(49, .0044), Mix(gold, dark, .35 + .2 * s), t => 1.05, 6); }      // a plait round it
            for (int k = 0; k < 5; k++) { double a = 2 * Math.PI * k / 5 + .3; Lock(m, C(.0560 * Math.Cos(a), .0420, .0560 * Math.Sin(a)), C(-Math.Sin(a), -.2, Math.Cos(a)), C(Math.Cos(a), .8, Math.Sin(a)), .024, .010, gold, 1.1, .1, true); Orb(m, C(.0620 * Math.Cos(a + .3), .0330, .0620 * Math.Sin(a + .3)), .0050, .0050, .0050, y => Lit(gold, 1.05), 7, 5); }
            Turn(m, new[,] { { .0130, .0500 }, { .0170, .0560 }, { .0185, .0650 }, { .0175, .0700 }, { .0150, .0700 }, { .0140, .0660 } }, 16, (k, w) => k < 5 ? Lit(HEARTWOOD, k == 2 ? .75 : 1.1) : Lit(HEARTWOOD, .6)); Turn(m, new[,] { { .0146, .0655 }, { .0100, .0705 }, { 0, .0730 } }, 14, (k, w) => C(.97, .97, .95));
        }
        static void HwLoaf(Sculpt m) { Rushnik(m, false); Saltloaf(m); }
        static void HwBread(Sculpt m) { Rushnik(m, true); Posed(m, C(0, .0045, 0), C(0, 1, 0), null, Saltloaf); }
        // a jug of the potter's with a painted belt, full of flowers
        static void HwFlowers(Sculpt m)
        {
            Turn(m, new[,] { { 0, 0 }, { .0260, 0 }, { .0290, .0040 }, { .0400, .0230 }, { .0430, .0400 }, { .0400, .0560 }, { .0300, .0720 }, { .0270, .0800 }, { .0320, .0900 }, { .0290, .0900 }, { .0240, .0800 } }, 24, (k, w) => k == 4 ? (Math.Sin(w * 6) > 0 ? C(.95, .70, .20) : C(.92, .88, .78)) : k == 3 || k == 5 ? Ribbonteal() : Lit(C(.62, .235, .095), k > 8 ? .7 : 1.05));
            m.Stick(new[] { C(0, .084, -.026), C(0, .086, -.050), C(0, .062, -.060), C(0, .036, -.042) }, new[] { .0050, .0055, .0055, .0045 }, C(.62, .235, .095), t => .95, 8); Nosegay(m, C(0, .088, 0), .062, .062, .070, 1, 1210);
        }
        // a quilt of many pieces, folded in three and tied with a ribbon
        static double[][] Rags() => new[] { C(.900, .165, .090), C(.92, .86, .72), C(.030, .420, .400), C(.95, .66, .16), C(.40, .20, .62), C(.92, .42, .50), C(.18, .42, .70) };
        static void HwQuilt(Sculpt m)
        {
            double[][] rag = Rags(); const double HX = .080, HZ = .054, H = .0085;
            for (int layer = 0; layer < 3; layer++)
            {
                double y = H + layer * H * 1.92; int nu = 20, nv = 12; int n = layer; double Puff(double u, double v) { double e = Math.Min(Math.Min(u, 1 - u) * 2 * HX, Math.Min(v, 1 - v) * 2 * HZ), round = Math.Sqrt(Math.Max(.02, 1 - Math.Pow(1 - Math.Min(1, e / .009), 2))), seam = Math.Min(Math.Abs(Math.IEEERemainder(u * 5, 1)), Math.Abs(Math.IEEERemainder(v * 3 + .0, 1))); return H * round * (.86 + .14 * Math.Min(1, seam * 5)); }
                Plate(m, nu, nv, (u, v) => C((u - .5) * 2 * HX * (1 - .012 * n), y, (v - .5) * 2 * HZ), Puff, (u, v, up) => { int i = (int)Math.Min(4, u * 5), j = (int)Math.Min(2, v * 3); double seam = Math.Min(Math.Abs(Math.IEEERemainder(u * 5, 1)), Math.Abs(Math.IEEERemainder(v * 3, 1))); return Lit(rag[(i * 3 + j * 5 + n * 2) % rag.Length], seam < .05 && u > .03 && u < .97 ? .72 : 1); });
            }
            double top = H * 5.84 + .0014; foreach (bool cross in new[] { false, true }) { double a = cross ? HZ : HX; var way = new List<double[]> { C(0, top, 0), C(a * .7, top, 0), C(a - .004, top - .002, 0), C(a + .002, top - .010, 0), C(a + .002, .008, 0), C(a - .006, -.0012, 0) }; foreach (int s in new[] { -1, 1 }) Trinkets.Sheet(m, 10, 2, (u, v) => { double q = u * 5 - 1e-9; int k = Math.Max(0, Math.Min(4, (int)q)); var p = Mix(way[k], way[k + 1], q - k); double w = (v - .5) * .013; return cross ? C(w, p[1], s * p[0]) : C(s * p[0], p[1], w); }, (u, v) => Linencloth(), .9); }
            foreach (int s in new[] { -1, 1 }) Trinkets.Sheet(m, 12, 2, (u, v) => { double a = 2 * Math.PI * u, x = .015 * (1 - Math.Cos(a)), y = .010 * Math.Sin(a); return C(s * x, top + .006 + y + .10 * x, (v - .5) * .013); }, (u, v) => Lit(Linencloth(), .95), .84); Orb(m, C(0, top + .005, 0), .0065, .0055, .0065, y => Lit(Linencloth(), .95), 9, 5);
        }
        // the kitten's basket, its handle over it, a cushion within; and the kitten itself, sitting, its nose toward +z
        const double HWBRIM = .070; public const double HWHANDLE = .150;
        static void HwBasket(Sculpt m)
        {
            Basket(m, Bowed(.0600, .0760, 0, HWBRIM, .04), 6, 18, WITHY, WITHYDARK, .0058, .0740, HWHANDLE, .0048, 1212); Turn(m, new[,] { { .0660, .0400 }, { .0600, .0500 }, { .0360, .0540 }, { 0, .0500 } }, 18, (k, w) => Lit(Ribbonteal(), .9 + .25 * Math.Abs(Math.Sin(w * 4))));
            foreach (int s in new[] { -1, 1 }) Trinkets.Sheet(m, 12, 2, (u, v) => { double a = 2 * Math.PI * u, x = .017 * (1 - Math.Cos(a)), y = .012 * Math.Sin(a); return C((v - .5) * .014, HWHANDLE + .007 + y + .25 * x, s * x); }, (u, v) => Lit(Ribboncoral(), .95), .84); Orb(m, C(0, HWHANDLE + .005, 0), .0070, .0070, .0070, y => Ribboncoral(), 9, 5);
        }
        // sitting: the haunches on the ground, the forelegs straight, the head of the island's cats (Core/Housepets), larger as a kitten's is, the tail laid round the paws
        internal static Func<double, double, double, double> KittenField()
        {
            var back = Sinews(C2(0, .0380, -.0400, .0360), C2(0, .0660, -.0200, .0350), C2(0, .0920, .0120, .0300), C2(0, .1150, .0340, .0290)); Sinew haunch = new Sinew(.0260, .0340, -.0260, .0270, .0320, .0220, .0020, .0180), foot = new Sinew(.0330, .0110, .0050, .0112, .0330, .0100, .0300, .0112);
            var arm = Sinews(C2(.0130, .0880, .0260, .0190), C2(.0165, .0480, .0390, .0125), C2(.0170, .0180, .0430, .0104)); Sinew paw = new Sinew(.0170, .0095, .0440, .0108, .0172, .0088, .0560, .0112);
            Sinew skull = new Sinew(0, .1370, .0480, .0400, 0, .1350, .0690, .0410), cheek = new Sinew(.0190, .1200, .0640, .0270, .0170, .0980, .0780, .0220), bridge = new Sinew(0, .1330, .0860, .0220, 0, .1215, .1030, .0100), pad = new Sinew(.0070, .1130, .0990, .0118, .0085, .1130, .1015, .0112), chin = new Sinew(0, .1045, .0945, .0088, 0, .1045, .0970, .0080), brow = new Sinew(.0170, .1530, .0860, .0110, .0300, .1500, .0760, .0100);
            return (x, y, z) =>
            {
                x = Math.Abs(x); double d = Far(back, x, y, z, .014); d = Melted(d, haunch.Far(x, y, z), .014); d = Melted(d, foot.Far(x, y, z), .008); d = Melted(d, Melted(Far(arm, x, y, z, .006), paw.Far(x, y, z), .008), .012);
                double h = Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .020), bridge.Far(x, y, z), .014); h = Melted(h, brow.Far(x, y, z), .012); h = Melted(h, Math.Min(pad.Far(x, y, z), chin.Far(x, y, z)), .006); return Math.Max(Melted(d, h, .014), -y);
            };
        }
        static void HwKitten(Sculpt m)
        {
            double[] ginger = C(.800, .340, .075), dark = C(.520, .165, .030), white = C(.95, .91, .84); var field = KittenField();
            double[] Coat(double[] p, double[] n)
            {
                double x = Math.Abs(p[0]), front = p[2] - .10 * (p[1] - .120); double bib = Ease(.020, .010, x) * Ease(.034, .046, p[2]) * Ease(.112, .100, p[1]), socks = Ease(.022, .015, p[1]), face = p[1] > .100 ? Math.Max(Ease(.084, .092, front) * Ease(.137, .127, p[1]), Ease(.0060, .0030, x) * Ease(.080, .088, front) * Ease(.160, .150, p[1])) : 0;
                double stripes = p[1] > .104 && p[2] > .030 ? Math.Max(Ease(.146, .152, p[1]) * Ease(0, .5, Math.Cos(x * 380)), Ease(.024, .030, x) * Ease(.078, .070, p[2]) * .75 * Ease(0, .5, Math.Sin(p[1] * 300))) : Ease(-.1, .8, Math.Sin(p[1] * 190 - p[2] * 90)) * Ease(.044, .020, p[2]); return Mix(Mix(ginger, dark, stripes * .85), white, Math.Max(bib, Math.Max(socks, face)));
            }
            double Shade(double[] p, double[] n) => Open(field, p, n, .014, .72); Flesh(m, field, C(-.064, -.002, -.082), C(.064, .112, .074), .0086, Coat, Shade); Flesh(m, field, C(-.064, .1100, .000), C(.064, .198, .130), .0072, Coat, Shade);
            Peepers(m, field, C(.0160, .1360, .0700), C(.34, .06, 1), .0106, C(.20, .66, .50), .52, C(.26, .10, .05)); var nose = Skin(field, C(0, .1200, .0880), C(0, 0, 1)); Ball(m, 0, nose[1] - .0004, nose[2] - .0008, .0052, .0036, .0030, C(.80, .33, .32)); Ears(m, C(.0265, .163, .058), C(.36, 1, -.06), C(.20, 0, 1), .046, .0220, ginger, C(.86, .52, .47));
            foreach (int s in new[] { -1, 1 })
            {
                var lip = new double[5][]; for (int k = 0; k < 5; k++) lip[k] = Skin(field, C(.0040 * k * s, .1125 - .0012 * k, .0880), C(s * .16 * k, k == 0 ? .28 : -.32 + .05 * k, 1)); m.Stick(lip, Even(5, .0009), C(.40, .20, .16), t => 1, 4);
                for (int k = 0; k < 3; k++) { double y = .1165 - .0045 * k; m.Stick(new[] { C(.013 * s, y, .1110), C(.034 * s, y + .003 - .003 * k, .1140), C(.052 * s, y + .004 - .006 * k, .1080) }, new[] { .0007, .0006, .0003 }, C(1, 1, 1), t => 1, 3); }
            }
            var tail = new List<double[]>(); for (int k = 0; k <= 12; k++) { double t = k / 12.0, a = -2.0 + 2.5 * t, r = .062 - .004 * t; tail.Add(C(r * Math.Cos(a), .0125 + .003 * Math.Sin(t * 6), -.012 + r * 1.02 * Math.Sin(a))); } double[] wide = new double[13]; for (int k = 0; k <= 12; k++) wide[k] = .0125 - .0035 * k / 12; m.Stick(tail, wide, ginger, t => t > .86 ? 1.5 : .85 + .25 * Math.Sin(t * 34), 9);
            var band = new List<double[]>(); for (int k = 0; k <= 20; k++) { double a = 2 * Math.PI * k / 20; var q = Skin(field, C(0, .1000 - .0050 * Math.Sin(a), .0300 + .0060 * Math.Sin(a)), C(Math.Cos(a), 0, Math.Sin(a))); band.Add(C(q[0] * 1.01, q[1], q[2] + .0008)); } m.Stick(band, Even(21, .0038), Ribbonteal(), t => 1.1, 6); var bell = band[5]; Orb(m, C(0, bell[1] - .0060, bell[2] + .0060), .0066, .0066, .0066, y => Lit(Ornaments.BRASS, 1.05 + .2 * y), 10, 6);
        }
    }
}
