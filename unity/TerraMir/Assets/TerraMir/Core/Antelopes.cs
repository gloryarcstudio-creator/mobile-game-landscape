// Step U1158 (Core/Flesh): kudu, okapi and dik-dik of one skin. Before: a barrel with egg-shaped hips, legs as pipes, a cone for a face.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // a stripe painted on a skin: a thin band along places found from inside, wide[k] on each side
        static void Ribbon(Sculpt m, Func<double, double, double, double> field, double[][] from, double[][] way, double[] wide, double[] c, double over = .0012)
        {
            int n = from.Length; var at = new double[n][]; for (int k = 0; k < n; k++) at[k] = Skin(field, from[k], way[k]); int first = m.Count;
            for (int k = 0; k < n; k++)
            {
                double[] p = at[k], g = Slope(field, p), a = at[Math.Max(0, k - 1)], b = at[Math.Min(n - 1, k + 1)], side = Sculpt.Unit(Rounding.Cross(C(b[0] - a[0], b[1] - a[1], b[2] - a[2]), g)); for (int e = -1; e <= 1; e++) { double lift = e == 0 ? over : over * .25; var q = Skin(field, C(p[0] + side[0] * e * wide[k] - g[0] * .004, p[1] + side[1] * e * wide[k] - g[1] * .004, p[2] + side[2] * e * wide[k] - g[2] * .004), g); m.Corner(C(q[0] + g[0] * lift, q[1] + g[1] * lift, q[2] + g[2] * lift), g, c); }
            }
            for (int k = 0; k < n - 1; k++) for (int e = 0; e < 2; e++) { int a = first + k * 3 + e; m.Face(a, a + 1, a + 3); m.Face(a + 1, a + 4, a + 3); }
        }

        // ---- the greater kudu: a hump at the withers, thin white lines down its flanks
        internal static Func<double, double, double, double> KuduField()
        {
            var trunk = Along(new[,] { { -.130, .318, .053, .055, .064 }, { -.100, .311, .065, .069, .076 }, { -.020, .300, .069, .078, .086 }, { .070, .306, .065, .085, .088 }, { .118, .325, .052, .070, .080 }, { .142, .342, .041, .055, .062 } }); Sinew[] haunch = Sinews(C2(.0300, .3280, -.1260, .0470), C2(.0420, .2980, -.1160, .0400), C2(.0450, .2650, -.1100, .0320)), blade = Sinews(C2(.0290, .3300, .1060, .0400), C2(.0420, .2940, .1120, .0360), C2(.0450, .2650, .1100, .0310));
            return (x, y, z) => { x = Math.Abs(x); return Melted(trunk(x, y, z), Far(z < 0 ? haunch : blade, x, y, z, .009), .024); };
        }
        static void KuduBody(Sculpt m)
        {
            var field = KuduField(); Flesh(m, field, C(-.092, .220, -.205), C(.092, .415, .215), .0135, (p, n) => Mix(Mix(KHIDE, KDARK, .5 * Ease(.75, 1, n[1])), C(.42, .33, .24), Ease(.45, .95, -n[1])), (p, n) => Open(field, p, n, .036, .74));
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 8; k++)
            {
                double z = -.128 + .030 * k, low = -.10 - .35 * Sculpt.Dice(k, 521), lean = .005 * Math.Sin(k * 2.1); const int N = 9; var from = new double[N][]; var way = new double[N][]; var wide = new double[N]; for (int q = 0; q < N; q++) { double t = q / (N - 1.0), a = 1.50 + (low - 1.50) * t; from[q] = C(0, .312, z + lean * Math.Sin(t * 3)); way[q] = C(Math.Cos(a) * s, Math.Sin(a), 0); wide[q] = .0036 * Math.Sin(Math.PI * Math.Min(1, .12 + t * .9)) + .0004; }
                Ribbon(m, field, from, way, wide, KWHITE);
            }
            for (int k = 0; k < 46; k++) { double z = -.150 + .290 * k / 45, u = .8 + 5 * k / 45.0; var p = Skin(field, C(0, .318, z), C(0, 1, 0)); int s = k % 2 * 2 - 1; Lock(m, C(s * .0015, p[1] - .002, p[2]), Sculpt.Unit(C(s * .18, 1, -.75)), C(s, .2, 0), .017 + .010 * Ease(3.5, 5.5, u), .0042, k % 3 == 0 ? KWHITE : KDARK, .9 + .3 * Sculpt.Dice(k, 531), 0, true); }
        }
        static Func<double, double, double, double> KuduThroat() => Along(new[,] { { -.028, -.030, .042, .046, .056 }, { .012, .036, .0370, .042, .050 }, { .044, .100, .0315, .036, .041 }, { .072, .154, .0270, .031, .033 }, { .090, .186, .0250, .027, .028 } });
        const double KUDUP = -.3765, KUDON = -.1030, KUDSIZE = 1.14;
        static void KuduHead(Sculpt m)
        {
            var throat = KuduThroat(); var head = HartHead(KUDUP, KUDON, KUDSIZE); double Field(double x, double y, double z) => Melted(head(x, y, z), throat(x, y, z), .024);
            double[] Neck(double[] p, double[] n) => Mix(KHIDE, KDARK, .45 * Ease(.3, .9, n[2] - n[1] * .4)); double[] Face(double[] q, double[] n) { var p = HartOwn(q, KUDUP, KUDON, KUDSIZE); if (p[1] < .530 || p[2] < .195) return Neck(q, n); double front = p[2] - .30 * (p[1] - .545); var c = Mix(KHIDE, KDARK, .5 * Ease(.4, .9, n[1])); c = Mix(c, KWHITE, Ease(.284, .302, front) * Ease(.552, .540, p[1])); return Mix(c, C(.05, .035, .028), Ease(.3165, .3190, front + .15 * (p[1] - .545)) * Ease(.538, .541, p[1])); }
            Flesh(m, Field, C(-.058, -.088, -.088), C(.058, .154, .112), .0136, Neck); Flesh(m, Field, C(-.046, .140, .026), C(.046, .258, .256), .0094, Face, (p, n) => Open(Field, p, n, .018, .78)); HartEyes(m, Field, KUDUP, KUDON, .0080, KUDSIZE); Ears(m, C(.0240, .2220, .0960), C(1, .42, -.15), C(0, .15, 1), .062, .0190, KHIDE, C(.74, .62, .50));
            // the white bar between the eyes, two spots on each cheek
            foreach (int s in new[] { -1, 1 }) { var from = new double[5][]; var way = new double[5][]; for (int k = 0; k < 5; k++) { double t = k / 4.0; from[k] = C(0, .2040 - .0030 * t, .1420 + .0200 * (1 - t)); way[k] = C(s * (.15 + .85 * t), 1 - .75 * t, .2); } Ribbon(m, Field, from, way, new[] { .0024, .0032, .0034, .0030, .0008 }, KWHITE); for (int k = 0; k < 2; k++) { var p = Skin(Field, C(0, .1840 - .0060 * k, .1640 + .0170 * k), C(s, -.05, 0)); Spot(m, p, Slope(Field, p), .0038, 1.2, KWHITE); } }
        }
        // the bull's horns: two and a half turns, their points light; and the fringe that hangs from his throat
        static readonly double[,] SPIRAL = { { .122, .240, .017 }, { .102, .258, .010 }, { .076, .265, .010 }, { .060, .268, .026 }, { .060, .278, .050 }, { .074, .298, .062 }, { .085, .321, .054 }, { .076, .339, .038 }, { .054, .348, .033 }, { .034, .353, .046 }, { .028, .361, .067 }, { .036, .377, .081 }, { .046, .397, .081 }, { .043, .416, .071 }, { .028, .429, .066 }, { .011, .438, .072 }, { .000, .447, .088 } };
        static void KuduHorns(Sculpt m)
        {
            const int FINE = 3; int n = (SPIRAL.GetLength(0) - 1) * FINE; double Way(double u, int i) { int k = Math.Min((int)u, 15); double f = u - k, a = SPIRAL[Math.Max(0, k - 1), i], b = SPIRAL[k, i], c = SPIRAL[k + 1, i], d = SPIRAL[Math.Min(16, k + 2), i]; return b + .5 * f * (c - a + f * (2 * a - 5 * b + 4 * c - d + f * (3 * (b - c) + d - a))); }
            double Wide(double u) => Math.Max(.0010, .0128 * (1 - .82 * u / 16) * (u > 15 ? Math.Sqrt(16 - u) : 1)); foreach (int s in new[] { -1, 1 }) { var at = new List<double[]>(); var wide = new List<double>(); for (int k = 0; k <= n; k++) { double u = k / (double)FINE; at.Add(C(Way(u, 0), Way(u, 1), Way(u, 2) * s)); wide.Add(Wide(u) * (k < n ? 1 + .05 * Math.Sin(u * 9) * Ease(9, 2, u) : 1)); } int tip = 13 * FINE; m.Stick(at.GetRange(0, tip + 1), wide.GetRange(0, tip + 1), C(.105, .070, .045), t => .85 + .5 * t, 9); m.Stick(at.GetRange(tip, n - tip + 1), wide.GetRange(tip, n - tip + 1), C(.80, .74, .62), t => 1, 9); }
            var throat = KuduThroat(); for (int k = 0; k < 40; k++) { double t = (k + .5) / 40; int s = k % 2 * 2 - 1; var p = Skin(throat, C(0, -.010 + .170 * t, -.012 + .092 * t), C(0, -.30, 1)); Lock(m, C(p[2] - .003, p[1] + .001, s * .003), Sculpt.Unit(C(.35, -1, s * .16)), C(.8, .2, s), .040 * (1.1 - .5 * t), .0048, k % 4 == 0 ? KWHITE : C(.10, .070, .048), .9 + .4 * Sculpt.Dice(k, 535), 0, true); }
        }
        static void KuduLeg(Sculpt m) => Stride(m, KLEG, y => Mix(Mix(C(.46, .33, .20), KWHITE, Ease(-.172, -.160, y)), Mix(KHIDE, KDARK, .4), Ease(-.138, -.122, y)), C(.040, .028, .022), true, .80);

        // ---- the okapi: dark and shining, its haunches and legs striped white
        internal static Func<double, double, double, double> OkapiField()
        {
            var trunk = Along(new[,] { { -.198, .358, .066, .074, .080 }, { -.150, .354, .083, .090, .096 }, { -.035, .360, .081, .092, .097 }, { .095, .378, .075, .089, .099 }, { .165, .400, .060, .073, .088 }, { .206, .422, .045, .056, .066 } }); Sinew[] haunch = Sinews(C2(.0400, .3700, -.1820, .0600), C2(.0560, .3200, -.1620, .0500), C2(.0600, .2760, -.1500, .0385)), blade = Sinews(C2(.0390, .3900, .1400, .0520), C2(.0560, .3280, .1520, .0450), C2(.0600, .2760, .1500, .0370));
            return (x, y, z) => { x = Math.Abs(x); return Melted(trunk(x, y, z), Far(z < 0 ? haunch : blade, x, y, z, .010), .030); };
        }
        static void OkapiBody(Sculpt m)
        {
            var field = OkapiField(); Flesh(m, field, C(-.114, .220, -.292), C(.114, .512, .292), .0160, (p, n) => Mix(OKHIDE, OKSHINE, Ease(.1, .8, n[1]) * (.5 + .5 * Sculpt.Dice(p[2] * 210, p[0] * 170))), (p, n) => Open(field, p, n, .046, .74));
            // the stripes run from the tail round the haunch and end on the flank, each a little further or nearer
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 8; k++)
            {
                const int N = 23; var from = new double[N][]; var way = new double[N][]; var wide = new double[N]; double y = .262 + .0185 * k, end = 1.55 + .22 * Math.Sin(k * 2.4) - .05 * Math.Abs(k - 3); for (int q = 0; q < N; q++) { double t = q / (N - 1.0), a = -.50 + (end + .50) * t; from[q] = C(.040 * s, y - .010 * t + .003 * Math.Sin(t * 5 + k), -.165 + .070 * t); way[q] = C(Math.Sin(a) * s, .06 * (k - 3) * t, -Math.Cos(a)); wide[q] = .0070 * Math.Sqrt(Math.Max(0, 1 - Math.Pow(t, 2.2))) * (.85 + .3 * Sculpt.Dice(k * 7 + q / 4, 523)) + .0004; }
                Ribbon(m, field, from, way, wide, OKWHITE, .0026);
            }
            var root = Skin(field, C(0, .385, -.180), C(0, .15, -1)); m.Stick(new[] { C(0, root[1], root[2] + .006), C(0, .378, -.281), C(0, .325, -.283) }, new[] { .0095, .0066, .0050 }, OKHIDE, t => 1, 6); for (int k = 0; k < 10; k++) { double w = k * 2.4; Lock(m, C(0, .330, -.283), Sculpt.Unit(C(Math.Cos(w) * .20, -1, Math.Sin(w) * .20)), C(Math.Cos(w), 0, Math.Sin(w)), .036, .0042, C(.030, .012, .008), 1.1, 0, true); }
        }
        static void OkapiLeg(Sculpt m)
        {
            double White(double y) => y > -.098 ? Math.Min((.1 - Math.Sin((y + .004) * 2 * Math.PI / .0320)) * .0050, -.006 - y) : Math.Min(y + .240, .01); int n = OLEG.GetLength(0); Stride(m, OLEG, y => White(y) > 0 ? Mix(OKWHITE, OKHIDE, .35 * Ease(-.166, -.158, y) * Ease(-.134, -.142, y)) : y < -.2 ? C(.045, .022, .016) : OKHIDE, C(.025, .014, .010), true, OLEG[n - 1, 2] / .0225, p => White(p[1]));
        }
        const double OKUP = -.3170, OKON = -.0250, OKSIZE = 1.21;
        static void OkapiHead(Sculpt m)
        {
            double[,] rows = { { -.040, -.036, .044, .050, .058 }, { .026, .042, .0395, .045, .052 }, { .088, .116, .0345, .039, .044 }, { .140, .186, .0295, .033, .035 }, { .168, .234, .0260, .028, .028 } }; var throat = Along(rows); var head = HartHead(OKUP, OKON, OKSIZE); double Field(double x, double y, double z) => Melted(head(x, y, z), throat(x, y, z), .025); double[] pale = C(.66, .54, .41), ink = C(.030, .020, .018);
            double[] Neck(double[] p, double[] n) => Mix(OKHIDE, OKSHINE, .7 * Ease(.2, .9, n[2] - n[1] * .4)); double[] Face(double[] q, double[] n) { var p = HartOwn(q, OKUP, OKON, OKSIZE); if (p[1] < .530 || p[2] < .200) return Neck(q, n); double front = p[2] - .30 * (p[1] - .545); return Mix(Mix(Mix(OKHIDE, pale, Ease(.200, .232, p[2])), OKHIDE, Ease(.45, .85, n[1]) * Ease(.290, .265, front)), ink, Ease(.270, .296, front)); }
            Flesh(m, Field, C(-.060, -.098, -.102), C(.060, .202, .184), .0146, Neck); Flesh(m, Field, C(-.050, .186, .090), C(.050, .324, .344), .0100, Face, (p, n) => Open(Field, p, n, .018, .78)); HartEyes(m, Field, OKUP, OKON, .0094, OKSIZE); Ears(m, C(.0270, .2820, .1640), C(.90, .80, -.25), C(.10, .10, 1), .066, .0215, OKHIDE, C(.42, .27, .19));
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0150 * s, .2900, .1800), C(.0165 * s, .3150, .1700), C(.0165 * s, .3290, .1640) }, new[] { .0088, .0064, .0042 }, OKHIDE, t => .9 + .6 * t, 8);
        }

        // ---- the dik-dik: as small as a hare, a pale ring round a large eye, a tuft between the ears
        internal static Func<double, double, double, double> DikDikField()
        {
            var trunk = Along(new[,] { { -.066, .172, .031, .034, .036 }, { -.036, .168, .0385, .043, .046 }, { .020, .166, .0385, .043, .047 }, { .060, .176, .0325, .039, .043 }, { .090, .200, .0250, .030, .034 }, { .110, .222, .0195, .022, .024 } }); Sinew[] haunch = Sinews(C2(.0180, .1760, -.0780, .0270), C2(.0300, .1580, -.0720, .0225), C2(.0350, .1420, -.0700, .0150)), blade = Sinews(C2(.0180, .1760, .0600, .0230), C2(.0300, .1560, .0680, .0195), C2(.0350, .1420, .0700, .0145));
            return (x, y, z) => { x = Math.Abs(x); return Melted(trunk(x, y, z), Far(z < 0 ? haunch : blade, x, y, z, .005), .013); };
        }
        static void DikDikBody(Sculpt m)
        {
            var field = DikDikField(); Flesh(m, field, C(-.056, .114, -.120), C(.056, .252, .140), .0080, (p, n) => Mix(Mix(DKDFUR, DKDGREY, Ease(.3, .9, n[1])), DKDPALE, Ease(.40, .85, -n[1])), (p, n) => Open(field, p, n, .020, .74)); m.Stick(new[] { C(0, .190, -.098), C(0, .180, -.122) }, new[] { .0085, .0040 }, DKDFUR, t => 1, 6);
        }
        static void DikDikLeg(Sculpt m) => Stride(m, DKDLEG, y => Mix(DKDFUR, DKDPALE, .25), INK, true, .34);
        const double DKDUP = -.5740, DKDON = -.1990, DKDSIZE = .84;
        static void DikDikHead(Sculpt m)
        {
            var field = HartHead(DKDUP, DKDON, DKDSIZE); double[] ring = C(.70, .60, .46), brow = C(.50, .27, .115); double[] Face(double[] q, double[] n)
            {
                var p = HartOwn(q, DKDUP, DKDON, DKDSIZE); double front = p[2] - .30 * (p[1] - .545), y = p[1] - EYEY, z = p[2] - EYEZ - .001, far = Math.Sqrt(y * y + z * z); var c = Mix(Mix(DKDFUR, brow, Ease(.4, .9, n[1]) * Ease(.225, .265, p[2])), DKDPALE, Ease(.35, .8, -n[1])); c = Mix(c, ring, Ease(.0185, .0145, far) * Ease(.010, .015, Math.Abs(p[0]))); return Mix(c, C(.045, .030, .025), Ease(.3150, .3185, front + .15 * (p[1] - .545)) * Ease(.537, .541, p[1]));
            }
            Flesh(m, field, C(-.034, -.046, -.034), C(.034, .036, .126), .0060, Face, (p, n) => Open(field, p, n, .013, .78)); HartEyes(m, field, DKDUP, DKDON, .0092, DKDSIZE); foreach (int s in new[] { -1, 1 }) { var from = new double[4][]; var way = new double[4][]; for (int k = 0; k < 4; k++) { from[k] = C(0, .0020 - .0032 * k, .0500 + .0058 * k); way[k] = C(s, .05, .1); } Ribbon(m, field, from, way, new[] { .0006, .0018, .0020, .0005 }, INK); }
            Ears(m, C(.0175, .0190, -.0060), C(.72, 1, -.10), C(.25, 0, 1), .046, .0135, DKDFUR, C(.80, .70, .58)); var top = Skin(field, C(0, 0, .006), C(0, 1, 0)); for (int k = 0; k < 16; k++) { double w = k * 2.4; Lock(m, C(Math.Cos(w) * .007, top[1] - .002, .006 + Math.Sin(w) * .006), Sculpt.Unit(C(Math.Cos(w) * .35, 1, -.45 + Math.Sin(w) * .2)), C(Math.Cos(w), 0, Math.Sin(w)), .022, .0034, C(.52, .27, .110), .9 + .3 * Sculpt.Dice(k, 815), .05, true); }
        }

        // ---- the klipspringer stands on the tips of its hooves; a stiff speckled coat, a line from the eye down the cheek
        static Sinew[] KlipFore() => Sinews(C2(.0180, .1500, .0480, .0165), C2(.0215, .1250, .0520, .0125), C2(.0225, .0980, .0530, .0088), C2(.0225, .0760, .0530, .0070), C2(.0225, .0640, .0535, .0078), C2(.0225, .0520, .0520, .0055), C2(.0225, .0270, .0510, .0049), C2(.0225, .0170, .0510, .0062), C2(.0225, .0100, .0515, .0058));
        static Sinew[] KlipHind() => Sinews(C2(.0180, .1520, -.0480, .0190), C2(.0215, .1280, -.0460, .0155), C2(.0225, .1020, -.0490, .0108), C2(.0225, .0840, -.0560, .0076), C2(.0225, .0700, -.0600, .0079), C2(.0225, .0560, -.0575, .0057), C2(.0225, .0280, -.0520, .0050), C2(.0225, .0170, -.0510, .0062), C2(.0225, .0100, -.0505, .0058));
        const double KLIPUP = -.3350, KLIPON = -.1200, KLIPSIZE = .66;
        internal static Func<double, double, double, double> KlipField()
        {
            var trunk = Along(new[,] { { -.066, .156, .026, .029, .031 }, { -.040, .154, .0340, .038, .040 }, { .000, .151, .0355, .039, .042 }, { .034, .154, .0325, .038, .042 }, { .058, .168, .0265, .033, .037 }, { .076, .194, .0205, .026, .030 }, { .092, .222, .0165, .019, .021 }, { .098, .234, .0150, .017, .018 } }); var head = HartHead(KLIPUP, KLIPON, KLIPSIZE);
            var body = Fourfooted(trunk, Sinews(C2(.0140, .1620, -.0560, .0225), C2(.0190, .1380, -.0480, .0195)), KlipHind(), Sinews(C2(.0140, .1620, .0400, .0205), C2(.0190, .1360, .0480, .0165)), KlipFore(), .012, .003); return (x, y, z) => { double d = body(x, y, z); return z < .050 || y < .160 ? d : Melted(d, head(x, y, z), .012); };
        }
        static void TheKlipspringer(Sculpt m)
        {
            double[] fur = C(.34, .265, .115), light = C(.60, .50, .28), dark = C(.170, .120, .045), pale = C(.66, .58, .40), ink = C(.055, .038, .024), hoof = C(.028, .024, .020); var field = KlipField(); double[] Leggy(double y) => Mix(pale, fur, Ease(.02, .07, y)); double Fine(double[] p) => Sculpt.Dice(Math.Floor(p[1] * 260) + 57 * Math.Floor(p[2] * 260), 1341);
            double[] Coat(double[] p, double[] n) { if (p[1] < .118) return Mix(Leggy(p[1]), pale, .7 * Ease(.4, .9, -n[1])); return Mix(Mix(fur, pale, Ease(.40, .85, -n[1])), Fine(p) > .5 ? light : dark, .22); }
            double[] Face(double[] q, double[] n) { var p = HartOwn(q, KLIPUP, KLIPON, KLIPSIZE); if (p[2] < .185) return Coat(q, n); double front = p[2] - .30 * (p[1] - .545); return Mix(Mix(Mix(fur, pale, Ease(.35, .8, -n[1])), ink, .8 * Ease(.272, .300, front)), hoof, Ease(.3150, .3185, front + .15 * (p[1] - .545)) * Ease(.537, .541, p[1])); }
            const double KNEE = .080; Flesh(m, field, C(-.048, KNEE - .005, -.098), C(.048, .214, .110), .0080, Coat, (p, n) => Open(field, p, n, .018, .74)); Flesh(m, field, C(-.030, .203, .050), C(.030, .276, .184), .0053, Face, (p, n) => Open(field, p, n, .010, .78)); Shanks(m, KlipFore(), KlipHind(), .0225, .0510, -.0510, KNEE + .001, .0110, .013, .0042, .002, Leggy, hoof, .38);
            Shag(m, field, -.060, .160, .066, .180, -.10, 1.5, 150, .015, .0026, p => Mix(fur, Sculpt.Dice(p[1] * 900, p[2] * 700) > .5 ? light : dark, .50), 1341, 1.0, .16); HartEyes(m, field, KLIPUP, KLIPON, .0066, KLIPSIZE); foreach (int s in new[] { -1, 1 }) { var from = new double[4][]; var way = new double[4][]; for (int k = 0; k < 4; k++) { from[k] = C(0, .2440 - .0028 * k, .1270 + .0048 * k); way[k] = C(s, .05, .1); } Ribbon(m, field, from, way, new[] { .0006, .0016, .0018, .0004 }, ink); }
            Ears(m, C(.0150, .2580, .1000), C(.62, 1, -.10), C(.32, 0, 1), .046, .0165, dark, C(.74, .66, .50)); var root = Skin(field, C(0, .160, -.050), C(0, .1, -1)); m.Stick(new[] { C(0, root[1], root[2] + .004), C(0, root[1] - .008, root[2] - .012) }, new[] { .0085, .0040 }, fur, t => 1, 6);
        }
    }
}
