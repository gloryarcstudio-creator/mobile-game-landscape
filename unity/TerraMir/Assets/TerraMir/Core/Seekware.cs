// Step U1278: what the children hide in and behind (Core/Seeking, Core/Seeklife): a barrel with a lid, a bush with boots, a heap of hay, a scarecrow's pole and hat, a sheet on its line, a crate turned over, a toadstool as large as a child, a small boat
// keel up. Each stands on the ground at its middle, its front towards +z, in cells; a child is .30 high. Eyes and boots show that somebody is in there.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const double HSBARREL = .228, HSLINE = .372, HSCAP = .300;      // how high: the rim of the barrel, the rope, the underside of the toadstool
        static double[] Hswood(double w, int seed, double[] c) => Lit(c, .84 + .30 * Sculpt.Dice((int)Math.Floor(w / (2 * Math.PI) * 14 + .001) % 14, seed));
        internal static void Hsbarrel(Sculpt m)
        {
            double R(double t) => .094 + .027 * Math.Sin(Math.PI * (.08 + .84 * t)); double[] wood = C(.41, .215, .080), iron = C(.115, .110, .115); var row = new List<double[]> { C(0, .004, 0), C(R(0) - .004, .004, 0), C(R(0), 0, 0) }; void Band(double from, double to) { row.Add(C(R(from), from * HSBARREL, 0)); row.Add(C(R(from) + .0036, from * HSBARREL, 1)); row.Add(C(R(to) + .0036, to * HSBARREL, 1)); row.Add(C(R(to), to * HSBARREL, 0)); } void Wood(double t) => row.Add(C(R(t), t * HSBARREL, 0)); Band(.05, .11); Wood(.20); Band(.29, .35); Wood(.43); Wood(.50); Wood(.57); Band(.65, .71); Wood(.80); Band(.89, .95); Wood(1);
            row.Add(C(R(1) - .011, HSBARREL + .001, 0)); row.Add(C(R(.8) - .013, HSBARREL * .8, 2)); row.Add(C(R(.45) - .013, HSBARREL * .45, 2)); row.Add(C(0, HSBARREL * .45, 2)); var q = new double[row.Count, 2]; for (int k = 0; k < row.Count; k++) { q[k, 0] = row[k][0]; q[k, 1] = row[k][1]; }
            Turn(m, q, 28, (k, w) => row[k][2] == 1 ? Lit(iron, .9 + .5 * Math.Max(0, Math.Cos(w - .9))) : row[k][2] == 2 ? C(.085, .045, .022) : Hswood(w, 12781, wood));
            // a bung on a string, and a mended stave
            Posed(m, C(0, HSBARREL * .5, R(.5) - .002), C(0, 0, 1), C(0, 1, 0), p => Turn(p, new[,] { { 0, 0 }, { .013, 0 }, { .012, .010 }, { .009, .013 }, { 0, .013 } }, 10, (k, w) => k < 2 ? C(.20, .10, .04) : C(.55, .33, .14)));
        }
        internal static void Hslid(Sculpt m)
        {
            Turn(m, new[,] { { 0, 0 }, { .106, 0 }, { .109, .003 }, { .109, .013 }, { .105, .016 }, { 0, .016 } }, 28, (k, w) => Lit(C(.44, .235, .090), .92 + .12 * Math.Sin(w * 2))); for (int k = 0; k < 4; k++) Beam(m, C(-.0585 + k * .039, .0172, 0), C(.0185, .0016, Math.Sqrt(.0098 - Math.Pow(-.0585 + k * .039, 2)) - .002), Lit(C(.47, .255, .100), .9 + .16 * Sculpt.Dice(k, 5)), 12782 + k); Beam(m, C(0, .0225, 0), C(.078, .0045, .0110), C(.36, .185, .070), 12786); m.Stick(new[] { C(-.030, .026, 0), C(-.024, .040, 0), C(0, .045, 0), C(.024, .040, 0), C(.030, .026, 0) }, new[] { .0052, .0056, .0058, .0056, .0052 }, C(.62, .46, .24), t => .9 + .2 * t, 7);
        }
        // the eyes of somebody in the dark: they stand in front of what hides the rest. Their middle is the origin
        internal static void Hseyes(Sculpt m) { foreach (int s in new[] { -1, 1 }) { Orb(m, C(s * .0215, 0, 0), .0150, .0170, .0080, y => C(1.05, 1.03, .98), 14, 8); Orb(m, C(s * .0200, -.0012, .0066), .0074, .0088, .0034, y => C(.022, .016, .014), 12, 6); Orb(m, C(s * .0200 + .0028, .0030, .0094), .0022, .0024, .0012, y => C(1.5, 1.5, 1.5), 6, 4); } }
        // a pair of boots that stick out somewhere, toes up: soles towards +z, the origin between the heels on the ground
        internal static void Hsboots(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 }) Posed(m, C(s * .034, .020, 0), C(s * .22, 1, .10), C(0, -.05, 1), q => { double[] boot = C(.34, .135, .045), sole = C(.075, .050, .036); q.Stick(new[] { C(0, 0, -.090), C(0, 0, -.030), C(0, .001, -.004) }, new[] { .0165, .0178, .0190 }, boot, t => .86 + .14 * t, 11); Orb(q, C(0, .016, .0000), .0195, .0330, .0150, y => Lit(boot, 1 + .16 * y), 12, 8); Orb(q, C(0, .016, .0130), .0200, .0345, .0055, y => sole, 12, 6); q.Stick(new[] { C(0, 0, -.100), C(0, 0, -.084) }, new[] { .0190, .0192 }, C(.80, .70, .52), t => 1, 11); });
        }
        internal static void Hsbush(Sculpt m)
        {
            double[] green = C(.080, .285, .050); Crowns.Clump(m, C(0, .190, 0), C(.168, .118, .150), green, 12783); Crowns.Clump(m, C(-.050, .270, -.012), C(.100, .075, .094), Lit(green, 1.12), 12784); Crowns.Clump(m, C(.076, .248, .018), C(.082, .066, .078), Lit(green, 1.05), 12785); for (int k = 0; k < 9; k++) { double a = k * 2.399963, up = .15 + .70 * Sculpt.Dice(k, 71), r = Math.Sqrt(1 - up * up); var d = Sculpt.Unit(C(r * Math.Cos(a), up, r * Math.Sin(a) * .9 + .1)); var at = C(d[0] * .176, .200 + d[1] * .140, d[2] * .160); Posed(m, at, d, null, q => { for (int p = 0; p < 5; p++) { double w = p * 2 * Math.PI / 5; Orb(q, C(.0115 * Math.Cos(w), .002, .0115 * Math.Sin(w)), .0085, .0034, .0085, y => C(.90, .88, .84), 8, 4); } Orb(q, C(0, .0045, 0), .0058, .0040, .0058, y => C(.92, .58, .08), 8, 4); }); }
        }
        internal static void Hshay(Sculpt m)
        {
            double[] gold = C(.64, .42, .115); Turn(m, new[,] { { 0, 0 }, { .176, 0 }, { .194, .022 }, { .190, .070 }, { .168, .128 }, { .132, .178 }, { .086, .214 }, { .040, .232 }, { 0, .236 } }, 26, (k, w) => Lit(gold, .66 + .10 * k * .5 + .24 * Sculpt.Dice((int)Math.Round(w * 7), k)), (k, w) => 1 + .045 * Math.Sin(w * 3 + k) + .030 * Math.Sin(w * 7 - k * 2)); for (int k = 0; k < 150; k++)
            {
                double a = k * 2.399963, t = (k + .5) / 150, y = .012 + .215 * t, r = y < .05 ? .190 : .194 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((y - .03) / .215, 2))) + .004, turn = (Sculpt.Dice(k, 31) - .5) * 2.2, l = .030 + .034 * Sculpt.Dice(k, 32), ca = Math.Cos(a), sa = Math.Sin(a), dx = -sa * Math.Cos(turn) * l, dz = ca * Math.Cos(turn) * l, dy = Math.Sin(turn) * l; double off = .010 + .012 * Sculpt.Dice(k, 33); m.Stick(new[] { C(r * ca - dx, Math.Max(.003, y - dy), r * sa - dz), C(r * ca + .006 * ca, y + .004, r * sa + .006 * sa), C(r * ca + dx + off * ca, Math.Max(.003, y + dy), r * sa + dz + off * sa) }, new[] { .0021, .0026, .0013 }, Lit(gold, .95 + .55 * Sculpt.Dice(k, 34)), s => 1, 4);
            }
        }
        // the scarecrow: a pole with a crossbar behind whoever stands there with the arms out, tin lids that rattle at both ends; the hat has its origin where the head ends
        internal static void Hspole(Sculpt m)
        {
            Timber(m, C(0, 0, -.052), C(.003, .292, -.050), .0105, .0085, 12787); Timber(m, C(-.235, .168, -.040), C(.235, .172, -.040), .0080, .0072, 12788); foreach (int s in new[] { -1, 1 })
            {
                for (int k = 0; k < 9; k++) { double a = k * .7, d = Sculpt.Dice(k, 41 + s); m.Stick(new[] { C(s * .205, .170 + .004 * Math.Sin(a), -.040 + .004 * Math.Cos(a)), C(s * (.232 + .010 * d), .170 + .012 * Math.Sin(a), -.040 + .012 * Math.Cos(a)), C(s * (.258 + .016 * d), .166 + .026 * Math.Sin(a), -.040 + .026 * Math.Cos(a)) }, new[] { .0028, .0026, .0012 }, Lit(C(.68, .46, .14), .8 + .5 * d), t => 1, 4); }
                m.Stick(new[] { C(s * .190, .162, -.040), C(s * .190, .118, -.038) }, new[] { .0012, .0012 }, C(.62, .52, .36), t => 1, 4); Posed(m, C(s * .190, .102, -.038), C(.25 * s, .1, 1), null, q => Turn(q, new[,] { { 0, -.0015 }, { .0190, -.0015 }, { .0200, 0 }, { .0190, .0022 }, { .0150, .0012 }, { 0, .0016 } }, 16, (k, w) => Lit(C(.46, .48, .50), .8 + .5 * Math.Pow(Math.Cos(w), 2))));
            }
            for (int k = 0; k < 7; k++) { double w = k * 2 * Math.PI / 7 + .2; Cobble(m, C(.030 * Math.Cos(w), .008, -.052 + .030 * Math.Sin(w)), .016, .012, .014, C(.34, .31, .27), 12790 + k); }
        }
        internal static void Hshat(Sculpt m)
        {
            double[] straw = C(.66, .45, .145); Turn(m, new[,] { { .0500, -.004 }, { .1180, -.016 }, { .1230, -.013 }, { .1180, -.010 }, { .0620, .003 }, { .0600, .010 }, { .0600, .024 }, { .0560, .060 }, { .0420, .078 }, { .0200, .085 }, { 0, .086 } }, 26, (k, w) => k is 5 or 6 ? C(.075, .300, .330) : Lit(straw, .84 + .26 * Sculpt.Dice((int)Math.Round(w * 9), k)), (k, w) => k < 4 ? 1 + .035 * Math.Sin(w * 3 + .6) : 1); for (int k = 0; k < 15; k++) { double a = k * 2 * Math.PI / 15, d = Sculpt.Dice(k, 52), r = .116; m.Stick(new[] { C(r * Math.Cos(a), -.012, r * Math.Sin(a)), C((r + .012 + .014 * d) * Math.Cos(a + .1), -.016 - .008 * d, (r + .012 + .014 * d) * Math.Sin(a + .1)) }, new[] { .0024, .0010 }, Lit(straw, 1.1), t => 1, 4); } Posed(m, C(.030, .0500, .0500), C(.45, .30, .85), C(0, 1, 0), q => Beam(q, C(0, 0, 0), C(.0160, .0022, .0160), C(.62, .17, .09), 12789));      // a patch
        }
        // the line between two posts; the sheet hangs from the rope, its origin: in the middle of it
        internal static void Hsline(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 }) { Timber(m, C(s * .330, 0, 0), C(s * .322, .410, 0), .0125, .0095, 12791 + s); m.Stick(new[] { C(s * .400, .002, 0), C(s * .324, .385, 0) }, new[] { .0018, .0018 }, C(.60, .50, .34), t => 1, 4); m.Stick(new[] { C(s * .400, 0, 0), C(s * .402, .030, 0) }, new[] { .0050, .0060 }, C(.36, .22, .10), t => 1, 6); } var rope = new double[9][]; var thick = new double[9]; for (int k = 0; k < 9; k++) { double t = k / 4.0 - 1; rope[k] = C(t * .322, .388 - .016 * (1 - t * t), 0); thick[k] = .0024; } m.Stick(rope, thick, C(.66, .56, .38), t => 1, 5);
        }
        internal static void Hssheet(Sculpt m)
        {
            const int A = 26, B = 16; double[] cream = C(.98, .93, .82), teal = C(.075, .330, .340); int from = m.Count; double Deep(double u, double v) => .012 * Math.Sin(u * 24 + v * 1.5) * (.35 + .65 * v) + .034 * Math.Exp(-(Math.Pow(u / .050, 2) + Math.Pow((v - .50) / .15, 2))) + .006 * v * Math.Sin(u * 9); for (int side = 0; side < 2; side++) for (int i = 0; i <= B; i++) for (int k = 0; k <= A; k++)
            {
                double v = (double)i / B, u = (k / (double)A - .5) * .46, e = .004, z = Deep(u, v), du = (Deep(u + e, v) - Deep(u - e, v)) / (2 * e), dv = (Deep(u, v + .01) - Deep(u, v - .01)) / .02 / -.288; double s = side == 0 ? 1 : -1; var n = Sculpt.Unit(C(-du * s, -dv * s + .75, s)); bool line = v > .80 && v < .86 || v > .90 && v < .93; m.Corner(C(u * (1 - .03 * v), .004 - .288 * v + .006 * Math.Cos(u * 24), z + s * .0016), n, line ? teal : cream, side == 0 ? 1 : .95);
            }
            int W = A + 1, half = W * (B + 1); for (int i = 0; i < B; i++) for (int k = 0; k < A; k++) { int a = from + i * W + k, b = a + 1, c = a + W, d = c + 1; m.Tri.Add(a); m.Tri.Add(c); m.Tri.Add(b); m.Tri.Add(b); m.Tri.Add(c); m.Tri.Add(d); a += half; b += half; c += half; d += half; m.Tri.Add(a); m.Tri.Add(b); m.Tri.Add(c); m.Tri.Add(b); m.Tri.Add(d); m.Tri.Add(c); }
            void Edge(int a, int b, double[] n) { int Own(int q) => m.Corner(C(m.Pos[q * 3], m.Pos[q * 3 + 1], m.Pos[q * 3 + 2]), n, cream, .9); int p = Own(a), r = Own(b), t = Own(a + half), e = Own(b + half); m.Face(p, r, t); m.Face(r, e, t); } for (int k = 0; k < A; k++) { Edge(from + k, from + k + 1, C(0, 1, 0)); Edge(from + B * W + k, from + B * W + k + 1, C(0, -1, 0)); } for (int i = 0; i < B; i++) { Edge(from + i * W, from + (i + 1) * W, C(-1, 0, 0)); Edge(from + i * W + A, from + (i + 1) * W + A, C(1, 0, 0)); }
            foreach (double x in new[] { -.205, -.070, .070, .205 }) Beam(m, C(x, .008, 0), C(.0045, .0150, .0055), C(.62, .40, .18), 12795 + (int)(x * 100));
        }
        // a crate for fish, turned over: its boards, the shut top, a hole to look through
        internal static void Hscrate(Sculpt m)
        {
            const double W = .125, D = .108, H = .205; double[] wood = C(.50, .300, .130); int seed = 12800; foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) Beam(m, C(x * (W - .012), H / 2, z * (D - .012)), C(.0110, H / 2, .0110), Lit(wood, .74), seed++); for (int k = 0; k < 3; k++) { double y = .034 + k * .0680; foreach (int s in new[] { -1, 1 }) { Beam(m, C(0, y, s * D), C(W + .004, .0295, .0060), Lit(wood, .90 + .24 * Sculpt.Dice(seed, 3)), seed++, 3); Beam(m, C(s * W, y, 0), C(.0060, .0295, D - .005), Lit(wood, .86 + .24 * Sculpt.Dice(seed, 4)), seed++, 3); } } for (int k = 0; k < 4; k++) Beam(m, C(-.0945 + k * .063, H + .005, 0), C(.0290, .0060, D + .007), Lit(wood, .96 + .24 * Sculpt.Dice(seed, 5)), seed++, 3);
            Posed(m, C(0, .104, D + .0062), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { 0, 0 }, { .0470, 0 }, { .0450, .0012 }, { 0, .0012 } }, 24, (k, w) => C(.030, .020, .014), (k, w) => 1 - .42 * Math.Pow(Math.Sin(w), 2)));      // the hole
            foreach (int s in new[] { -1, 1 }) Posed(m, C(s * .060, .174, D + .0062), C(0, 0, 1), C(0, 1, 0), q => { double[] ink = C(.065, .235, .290); Orb(q, C(0, 0, 0), .0210, .0016, .0095, y => ink, 16, 4); int a = q.Corner(C(s * .0150, .0012, 0), C(0, 1, 0), ink), b = q.Corner(C(s * .0320, .0012, .0095), C(0, 1, 0), ink), c = q.Corner(C(s * .0320, .0012, -.0095), C(0, 1, 0), ink); q.Face(a, b, c); });      // two painted fishes
        }
        // a toadstool as large as a child: the origin lies under the cap, the stalk stands a little behind it
        internal static void Hscap(Sculpt m)
        {
            double[] red = C(.60, .055, .030), cream = C(.88, .80, .64); double[,] top = { { 0, .010 }, { .040, .008 }, { .120, -.002 }, { .182, -.018 }, { .196, -.012 }, { .190, .010 }, { .160, .058 }, { .112, .096 }, { .058, .116 }, { 0, .122 } }; Turn(m, top, 32, (k, w) => k < 4 ? Lit(cream, .74 + .20 * Math.Pow(Math.Cos(w * 16), 2)) : Lit(red, k == 4 ? .8 : .95 + .05 * k), (k, w) => 1 + .012 * Math.Sin(w * 5)); double High(double r) { for (int k = 9; k > 4; k--) if (r <= top[k - 1, 0]) { double t = (r - top[k, 0]) / (top[k - 1, 0] - top[k, 0]); return top[k, 1] + (top[k - 1, 1] - top[k, 1]) * t; } return .01; }
            for (int k = 0; k < 15; k++) { double a = k * 2.399963, r = k == 0 ? .012 : .178 * Math.Sqrt((k + .2) / 15), y = High(r), slope = (High(r + .006) - High(Math.Max(0, r - .006))) / (r < .006 ? r + .006 : .012), s = .0115 + .0105 * Sculpt.Dice(k, 61); Posed(m, C(r * Math.Cos(a), y, r * Math.Sin(a)), C(-slope * Math.Cos(a), 1, -slope * Math.Sin(a)), null, q => Orb(q, C(0, 0, 0), s, .0050, s * (.8 + .3 * Sculpt.Dice(k, 62)), v => Lit(cream, .96 + .10 * v), 11, 5)); }
            Turn(m, new[,] { { 0, -.300 }, { .034, -.300 }, { .038, -.288 }, { .030, -.250 }, { .023, -.180 }, { .021, -.080 }, { .040, -.074 }, { .046, -.084 }, { .042, -.066 }, { .021, -.056 }, { .022, .004 }, { 0, .004 } }, 18, (k, w) => Lit(cream, k is 6 or 7 or 8 ? 1.05 : .78 + .05 * k), C(0, 0, -.072));
        }
        // a small boat keel up
        internal static void Hsboat(Sculpt m)
        {
            const int A = 18, B = 14; double[] teal = C(.060, .300, .330), cream = C(.86, .78, .62), wood = C(.36, .195, .080); double Wide(double t) => .132 * Math.Pow(Math.Max(0, 1 - Math.Pow(Math.Abs(t), 2.6)), .62) + .004; double High(double t) => .150 * (1 - .30 * Math.Pow(Math.Abs(t), 3)) * Math.Pow(Math.Max(.02, 1 - Math.Pow(Math.Abs(t), 6)), .5); double[] P(double t, double a, double s) { double c = Math.Cos(a), q = Math.Sin(a); return C(s * Wide(t) * Math.Sign(c) * Math.Pow(Math.Abs(c), .75), s * High(t) * Math.Pow(q, .80), t * .290 * (s < 1 ? .965 : 1)); } int from = m.Count; for (int side = 0; side < 2; side++) for (int i = 0; i <= A; i++) for (int k = 0; k <= B; k++)
            {
                double t = i * 2.0 / A - 1, a = Math.PI * k / B, s = side == 0 ? 1 : .93, e = .02; var p = P(t, a, s); double[] x = P(Math.Min(1, t + e), a, s), y = P(Math.Max(-1, t - e), a, s), v = P(t, Math.Min(Math.PI, a + e), s), w = P(t, Math.Max(0, a - e), s), d = { x[0] - y[0], x[1] - y[1], x[2] - y[2] }, f = { v[0] - w[0], v[1] - w[1], v[2] - w[2] }; double[] n = { f[1] * d[2] - f[2] * d[1], f[2] * d[0] - f[0] * d[2], f[0] * d[1] - f[1] * d[0] }; double l = Math.Sqrt(n[0] * n[0] + n[1] * n[1] + n[2] * n[2]); n = l < 1e-9 ? C(0, 1, 0) : C(n[0] / l, n[1] / l, n[2] / l); double sign = n[0] * p[0] + n[1] * (p[1] + .02) + n[2] * p[2] * .2 < 0 ? -1 : 1; if (side == 1) sign = -sign; int band = Math.Min(k, B - k); m.Corner(p, C(n[0] * sign, n[1] * sign, n[2] * sign), side == 1 ? Lit(wood, .5) : band == 0 ? wood : band == 1 ? cream : Lit(teal, .88 + .05 * band + .10 * Sculpt.Dice(i, 7)), 1);
            }
            int W = B + 1, half = W * (A + 1); for (int i = 0; i < A; i++) for (int k = 0; k < B; k++) { int a = from + i * W + k, b = a + 1, c = a + W, d = c + 1; m.Face(a, b, c); m.Face(b, d, c); m.Face(a + half, b + half, c + half); m.Face(b + half, d + half, c + half); } for (int i = 0; i < A; i++) foreach (int k in new[] { 0, B }) { int a = from + i * W + k, b = a + W; int q0 = m.Corner(C(m.Pos[a * 3], m.Pos[a * 3 + 1], m.Pos[a * 3 + 2]), C(0, -1, 0), wood), q1 = m.Corner(C(m.Pos[b * 3], m.Pos[b * 3 + 1], m.Pos[b * 3 + 2]), C(0, -1, 0), wood), q2 = m.Corner(C(m.Pos[(a + half) * 3], m.Pos[(a + half) * 3 + 1], m.Pos[(a + half) * 3 + 2]), C(0, -1, 0), wood), q3 = m.Corner(C(m.Pos[(b + half) * 3], m.Pos[(b + half) * 3 + 1], m.Pos[(b + half) * 3 + 2]), C(0, -1, 0), wood); m.Face(q0, q1, q2); m.Face(q1, q3, q2); }
            var keel = new double[11][]; var thick = new double[11]; for (int k = 0; k < 11; k++) { double t = -.97 + k * .194; keel[k] = C(0, High(t) + .002, t * .290); thick[k] = .0075; } m.Stick(keel, thick, wood, t => 1, 7);
        }
        // an oar that leans against it
        internal static void Hsoar(Sculpt m) { double[] wood = C(.56, .36, .165); m.Stick(new[] { C(0, .008, -.190), C(0, .060, .020), C(0, .100, .180) }, new[] { .0062, .0062, .0054 }, wood, t => .9 + .15 * t, 8); Posed(m, C(0, .004, -.215), C(0, 1, -.25), C(0, .25, 1), q => { Orb(q, C(0, 0, 0), .0200, .0042, .0480, y => Lit(C(.80, .22, .09), 1 + .1 * y), 14, 6); }); }

        // how each of them looks on its shelf: somebody is in there
        static void Hsshow(Sculpt m, int kind)
        {
            void At(Action<Sculpt> draw, double x, double y, double z, double lean = 0, double turn = 0) => Posed(m, C(x, y, z), Sculpt.Unit(C(Math.Sin(lean) * .4, Math.Cos(lean), Math.Sin(lean))), C(Math.Sin(turn), 0, Math.Cos(turn)), draw); switch (kind)
            {
                case 0: Hsbarrel(m); At(Hslid, 0, HSBARREL + .046, -.016, -.30); At(Hseyes, 0, HSBARREL + .018, .070); break;
                case 1: At(Hsbush, 0, .035, 0); At(Hseyes, 0, .215, .168); At(Hsboots, 0, 0, .030); break;
                case 2: Hshay(m); At(Hseyes, 0, .150, .166); At(Hsboots, .04, 0, .215); break;
                case 3: Hspole(m); At(Hshat, .002, .292, -.046, .12); break;
                case 4: Hsline(m); At(Hssheet, 0, HSLINE, 0); At(Hseyes, .262, .230, -.006); break;
                case 5: At(Hscrate, 0, .030, 0, -.10); At(Hseyes, 0, .134, .100); At(Hsboots, 0, 0, .020); break;
                case 6: At(Hscap, 0, HSCAP, 0); At(Hseyes, 0, .225, .030); break;
                default: At(Hsboat, 0, .020, 0, 0, Math.PI / 2); At(Hsboots, .235, 0, .165); At(Hsoar, -.040, 0, .190, 0, 1.25); break;
            }
        }
        // the small scene of «Прятки»: a barrel whose lid is up, a bush with boots
        static void Toyseek(Sculpt m)
        {
            Toylawn(m, 1278); void Put(string name, double x, double y, double z, double size, double yaw, double lean = 0) => Toy(m, name, C(x, y, z), size, yaw, lean); Put("own_hs_show1", .150, 0, -.060, .86, -.25); Put("own_hs_show0", -.135, 0, .055, .98, .30);
        }
    }
}
