// Step U1157 (Core/Flesh): zebra, impala and gazelle of one skin. Their stripes and bands are cut along an edge instead of melting from corner to corner, shoulders and haunches show, the legs have knees and hocks.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // ---- the zebra: black stripes on white, across the body, turning along the rump; across the legs
        static readonly double[] ZWHITE = { .90, .87, .80 }, ZBLACK = { .028, .024, .022 };
        internal static Func<double, double, double, double> ZebraField()
        {
            var trunk = Along(new[,] { { -.146, .338, .058, .060, .066 }, { -.090, .331, .074, .078, .086 }, { -.010, .326, .076, .077, .090 }, { .060, .328, .074, .079, .091 }, { .110, .335, .068, .084, .089 }, { .146, .346, .052, .068, .068 } }); Sinew[] haunch = Sinews(C2(.0360, .3400, -.1380, .0560), C2(.0500, .2900, -.1280, .0470), C2(.0550, .2450, -.1200, .0350)), blade = Sinews(C2(.0360, .3440, .1200, .0500), C2(.0500, .2860, .1260, .0430), C2(.0550, .2450, .1200, .0345));
            return (x, y, z) => { x = Math.Abs(x); return Melted(trunk(x, y, z), Far(z < 0 ? haunch : blade, x, y, z, .010), .028); };
        }
        static void ZebraBody(Sculpt m)
        {
            double Across(double[] p) { double back = Math.Max(0, -.045 - p[2]), f = p[2] / .048 + back * (p[1] - .27) * 85 + .16 * Math.Sin(p[1] * 60 + Math.Abs(p[0]) * 25); return Math.Max(Math.Min((Math.Sin(f * 2 * Math.PI) + .10) * .0070, p[1] - .246 - .008 * Math.Sin(p[2] * 90)), p[1] > .36 ? .0075 - Math.Abs(p[0]) : -.01); }
            var field = ZebraField(); Flesh(m, field, C(-.108, .195, -.226), C(.108, .440, .226), .0126, (p, n) => Across(p) > 0 ? ZBLACK : ZWHITE, (p, n) => Open(field, p, n, .040, .74), Across);
        }
        static void ZebraLeg(Sculpt m)
        {
            double Ring(double y) => y > -.186 ? (Math.Sin(y / .030 * 2 * Math.PI) + .10) * .0044 : -.01; Stride(m, new[,] { { .032, 0, .0355 }, { -.020, .002, .0340 }, { -.070, .003, .0245 }, { -.106, .004, .0188 }, { -.124, .005, .0200 }, { -.146, .002, .0156 }, { -.180, 0, .0142 }, { -.206, .001, .0166 }, { -.250, .007, .0235 } }, y => Ring(y) > 0 ? ZBLACK : ZWHITE, ZBLACK, false, .98, p => Ring(p[1]));
        }
        const double ZSIZE = 1.10, ZTILT = .09; static double[] ZebraPoll() => C(0, .2440, .1880);
        static void ZebraHead(Sculpt m)
        {
            double[,] rows = { { -.034, -.046, .038, .048, .072 }, { .010, .020, .043, .053, .070 }, { .055, .078, .039, .049, .059 }, { .105, .138, .033, .042, .049 }, { .150, .192, .029, .036, .041 }, { .172, .218, .026, .028, .032 } }; var neck = new Hide(rows); var throat = Along(rows); var skull = EquineSkull(ZebraPoll(), ZSIZE, ZTILT, out var T); double Field(double x, double y, double z) => Melted(skull(x, y, z), throat(x, y, z), .026);
            double Along2(double[] p) => ((p[1] + .046) * .270 + (p[2] + .034) * .212) / .343; double Round(double s) => (Math.Sin((s / .057 + .25) * 2 * Math.PI) + .10) * .0082; double[] at = ZebraPoll(); double co = Math.Cos(ZTILT), si = Math.Sin(ZTILT);
            double Stripes(double[] p)
            {
                double y = (p[1] - at[1]) / ZSIZE, z = (p[2] - at[2]) / ZSIZE, dy = y * co + z * si, dz = z * co - y * si, e = .922 * dz - .388 * dy; if (e < .022 || p[2] < .165) return Round(Along2(p));       // e: how far down the face
                return Math.Max((Math.Sin((e / .0290 + Math.Abs(p[0]) / .055 + .35) * 2 * Math.PI) - .05) * .0042, e - .134 - .10 * Math.Abs(p[0]));
            }
            double[] Coat(double[] p, double[] n) => Stripes(p) > 0 ? ZBLACK : ZWHITE; Flesh(m, Field, C(-.062, -.086, -.112), C(.062, .165, .190), .0142, Coat, null, Stripes); Flesh(m, Field, C(-.054, .132, .040), C(.054, .300, .392), .0098, Coat, (p, n) => Open(Field, p, n, .018, .80), Stripes); EquineFace(m, Field, T, ZSIZE, C(.09, .075, .07));
            Ears(m, C(.021, .272, .176), C(.26, 1, -.12), C(.40, 0, 1), .056, .0150, ZWHITE, C(.16, .13, .11));
            // the mane stands up like a brush and goes on with the stripes
            for (int k = 0; k < 84; k++) { double u = .35 + 4.5 * k / 83; int s = k % 2 == 0 ? 1 : -1; double[] p = neck.At(u, Math.PI / 2 - s * .10), g = neck.Out(u, Math.PI / 2); Lock(m, C(p[0], p[1] - .003, p[2]), Sculpt.Unit(C(s * .10, g[1] + .1, g[2] * .9)), Sculpt.Unit(C(s, .1, .1)), .046 + .006 * Sculpt.Dice(k, 181), .0095, Round(Along2(p)) > 0 ? ZBLACK : ZWHITE, .92 + .16 * Sculpt.Dice(k, 182), 0, true); }
            for (int k = 0; k < 8; k++) { double x = (k % 4 - 1.5) * .005; Lock(m, C(x, .276, .180 + .003 * (k / 4)), Sculpt.Unit(C(x * 12, .75, .65)), Sculpt.Unit(C(x * 20, .3, 1)), .036, .0075, ZBLACK, 1 + Sculpt.Dice(k, 183), .2, true); }
        }

        // ---- the impala: red above, pale on the flanks, white below, black lines on the rump
        static readonly double[] IRED = { .44, .165, .045 }, IPALE = { .66, .355, .150 }, IWHITE = { .88, .83, .74 };
        internal static Func<double, double, double, double> ImpalaField()
        {
            var trunk = Along(new[,] { { -.190, .432, .066, .066, .072 }, { -.120, .420, .088, .084, .094 }, { -.020, .413, .092, .083, .100 }, { .070, .415, .089, .086, .101 }, { .140, .424, .079, .091, .096 }, { .188, .436, .058, .074, .076 } }); Sinew[] haunch = Sinews(C2(.0380, .4500, -.1880, .0580), C2(.0540, .4000, -.1780, .0510), C2(.0600, .3500, -.1700, .0370)), blade = Sinews(C2(.0380, .4460, .1580, .0500), C2(.0550, .3900, .1720, .0440), C2(.0600, .3500, .1700, .0355));
            return (x, y, z) => { x = Math.Abs(x); return Melted(trunk(x, y, z), Far(z < 0 ? haunch : blade, x, y, z, .010), .030); };
        }
        static void ImpalaBody(Sculpt m)
        {
            // the red saddle ends in a line along the flank; a black line on each side of the pale rump
            double Saddle(double[] p) => Math.Min((Math.Atan2(p[1] - .420, Math.Abs(p[0])) - .30) * .085, p[2] + .232 + .4 * Math.Abs(p[0]));
            double[] Coat(double[] p, double[] n) { if (Saddle(p) > 0) return Mix(IRED, C(.34, .115, .030), Ease(.80, .99, n[1]) * Ease(.040, .015, Math.Abs(p[0]))); if (p[2] < -.200 && Math.Abs(p[0]) < .047 - .10 * (p[1] - .44)) return IWHITE; double a = Math.Atan2(p[1] - .420, Math.Abs(p[0])); return p[1] < .352 && Math.Abs(p[0]) > .036 ? IPALE : Mix(IPALE, IWHITE, Ease(-.62, -.90, a)); }
            var field = ImpalaField(); Flesh(m, field, C(-.122, .295, -.272), C(.122, .540, .272), .0158, Coat, (p, n) => Open(field, p, n, .046, .74), Saddle);
            foreach (int s in new[] { -1, 1 }) { var line = new double[9][]; for (int k = 0; k < 9; k++) { double y = .482 - .012 * k; line[k] = Skin(field, C((.0400 + .10 * (.482 - y)) * s, y, -.180), C(.12 * s, 0, -1)); } m.Stick(line, new[] { .0010, .0036, .0048, .0052, .0052, .0050, .0044, .0034, .0008 }, ZBLACK, t => 1, 6); }
            for (int k = 0; k < 11; k++) { double x = (k % 4 - 1.5) * .006; Lock(m, C(x, .478 - .004 * (k / 4), -.244), Sculpt.Unit(C(x * 12, -1, -.40)), Sculpt.Unit(C(x * 20, .3, -1)), .094 + .014 * Sculpt.Dice(k, 185), .0090, k % 4 == 1 || k % 4 == 2 ? (k < 4 ? ZBLACK : IWHITE) : IWHITE, .88 + .2 * Sculpt.Dice(k, 186), .05, true); }
        }
        static readonly double[,] ILEG = { { .032, 0, .0355 }, { -.030, .002, .0325 }, { -.092, .003, .0245 }, { -.146, .003, .0180 }, { -.170, .005, .0192 }, { -.200, .002, .0144 }, { -.275, 0, .0128 }, { -.302, .001, .0158 }, { -.345, .008, .0215 } };
        static void ImpalaLeg(Sculpt m) => Stride(m, ILEG, y => Mix(Mix(IPALE, IWHITE, Ease(-.12, -.22, y) * .35), IRED, Ease(-.10, .02, y) * .15), ZBLACK, true, .92);
        // a place on a head like the deer's, told in the places of the deer's own
        static double[] HartOwn(double[] p, double up, double on, double size) => C(p[0] / size, (p[1] - EYEY - up) / size + EYEY, (p[2] - EYEZ - on) / size + EYEZ);
        static void ImpalaNeck(Sculpt m)
        {
            const double UP = -.3440, ON = -.1390, SIZE = 1.16; double[,] rows = { { -.054, -.050, .043, .054, .070 }, { -.022, -.005, .045, .051, .065 }, { .012, .060, .036, .040, .052 }, { .038, .125, .0295, .033, .041 }, { .058, .182, .027, .029, .034 }, { .068, .206, .024, .022, .026 } }; var throat = Along(rows); var head = HartHead(UP, ON, SIZE); double Field(double x, double y, double z) => Melted(head(x, y, z), throat(x, y, z), .024);
            double[] Neck(double[] p, double[] n) => Mix(Mix(IRED, IPALE, Ease(.30, -.15, n[1] - n[2] * .8)), IWHITE, Ease(.110, .165, p[1]) * Ease(.40, .85, n[2] - n[1] * .4)); double[] Face(double[] p, double[] n) { if (p[1] < .185 || p[2] < .050) return Neck(p, n); return HartFace(Mix(IRED, IPALE, Ease(.55, -.05, n[1])), HartOwn(p, UP, ON, SIZE), n, 0, 0); }
            Flesh(m, Field, C(-.066, -.096, -.130), C(.066, .186, .100), .0150, Neck); Flesh(m, Field, C(-.052, .168, .008), C(.052, .300, .232), .0098, Face, (p, n) => Open(Field, p, n, .020, .78)); HartEyes(m, Field, UP, ON, .0090, SIZE);
            int from = m.Count; Ears(m, C(.026, .262, .050), C(.78, .80, -.22), C(.30, -.05, 1), .084, .0200, IPALE, C(.84, .72, .60)); var way = Sculpt.Unit(C(.78, .80, -.22)); for (int k = from; k < m.Count; k++) { double far = (Math.Abs(m.Pos[k * 3]) - .026) * way[0] + (m.Pos[k * 3 + 1] - .262) * way[1] + (m.Pos[k * 3 + 2] - .050) * way[2]; if (far > .078) for (int c = 0; c < 3; c++) m.Col[k * 3 + c] = ZBLACK[c]; }
        }

        // ---- the gazelle: small, a dark band along the flank, a striped face
        static readonly double[] GTAN = { .60, .315, .115 }, GWHITE = { .90, .86, .78 }, GBAND = { .105, .050, .024 };
        static Sinew[] GazFore() => Sinews(C2(.0130, .1680, .0480, .0190), C2(.0180, .1420, .0525, .0135), C2(.0200, .1140, .0545, .0094), C2(.0200, .0900, .0550, .0078), C2(.0200, .0760, .0555, .0083), C2(.0200, .0520, .0545, .0056), C2(.0200, .0280, .0540, .0054), C2(.0200, .0200, .0548, .0072), C2(.0200, .0130, .0560, .0060));
        static Sinew[] GazHind() => Sinews(C2(.0130, .1740, -.0540, .0215), C2(.0180, .1460, -.0520, .0165), C2(.0200, .1180, -.0540, .0112), C2(.0200, .0970, -.0600, .0084), C2(.0200, .0830, -.0615, .0082), C2(.0200, .0560, -.0580, .0058), C2(.0200, .0290, -.0555, .0054), C2(.0200, .0200, -.0550, .0072), C2(.0200, .0130, -.0540, .0060));
        internal static Func<double, double, double, double> GazelleField()
        {
            var trunk = Along(new[,] { { -.068, .175, .023, .024, .026 }, { -.040, .172, .029, .028, .032 }, { .000, .170, .0300, .028, .034 }, { .036, .172, .0280, .030, .035 }, { .060, .178, .0210, .027, .029 } }); return Fourfooted(trunk, Sinews(C2(.0110, .1780, -.0600, .0220), C2(.0160, .1560, -.0560, .0185)), GazHind(), Sinews(C2(.0110, .1780, .0480, .0190), C2(.0160, .1500, .0520, .0155)), GazFore(), .011, .0025);
        }
        static void GazelleBody(Sculpt m)
        {
            double Flank(double[] p) { double a = Math.Atan2(p[1] - .172, Math.Abs(p[0])); return p[1] < .125 ? -.01 : Math.Min(a + .46 - 3.2 * Math.Max(0, p[2] - .020), -.10 + 3.5 * Math.Min(0, p[2] + .030) - a) * .031; } double[] Leggy(double y) => Mix(GWHITE, GTAN, Ease(.04, .13, y));
            double[] Coat(double[] p, double[] n) { if (Flank(p) > 0) return GBAND; if (p[1] < .140 && Math.Abs(p[0]) > .008) return Leggy(p[1]); double a = Math.Atan2(p[1] - .172, Math.Abs(p[0])); return Mix(Mix(GTAN, GWHITE, Ease(-.26, -.46, a) * Ease(.050, .035, Math.Abs(p[2]))), GWHITE, Ease(.45, .80, -n[2]) * Ease(-.080, -.088, p[2]) * Ease(.200, .190, p[1])); }
            const double KNEE = .100; var field = GazelleField(); Flesh(m, field, C(-.044, KNEE - .006, -.102), C(.044, .220, .100), .0074, Coat, (p, n) => Open(field, p, n, .018, .74), Flank); Shanks(m, GazFore(), GazHind(), .0200, .0575, -.0525, KNEE + .001, .0118, .0145, .0050, .0025, Leggy, HOOF, .38);
            for (int k = 0; k < 6; k++) Lock(m, C((k % 3 - 1) * .002, .192, -.088), Sculpt.Unit(C((k % 3 - 1) * .15, -1, -.35)), Sculpt.Unit(C((k % 3 - 1) * .4, .2, -1)), .034, .0032, GBAND, .6 + .5 * Sculpt.Dice(k, 187), .05, true);
        }
        static void GazelleNeck(Sculpt m)
        {
            const double UP = -.4895, ON = -.1720, SIZE = .62; double[,] rows = { { -.024, -.028, .016, .020, .027 }, { -.004, .002, .0162, .019, .025 }, { .016, .036, .0128, .0145, .0185 }, { .034, .066, .0108, .0125, .0150 }, { .043, .080, .0095, .0095, .0110 } }; var throat = Along(rows); var head = HartHead(UP, ON, SIZE); double Field(double x, double y, double z) => Melted(head(x, y, z), throat(x, y, z), .012);
            // the dark stripe from the eye to the corner of the mouth
            double Tear(double[] q) { var p = HartOwn(q, UP, ON, SIZE); double z = p[2], mid = .5760 - .50 * (z - .246); return z < .240 ? -.01 : Math.Min(Math.Min(.0082 - .04 * (z - .240) - Math.Abs(p[1] - mid), .300 - z), Math.Abs(p[0]) - .0050) * SIZE; } double[] Neck(double[] p, double[] n) => Mix(GTAN, GWHITE, Ease(.40, .85, n[2] - n[1] * .5));
            double[] Face(double[] q, double[] n) { if (Tear(q) > 0) return GBAND; var p = HartOwn(q, UP, ON, SIZE); if (p[1] < .535 || p[2] < .205) return Neck(q, n); double line = .5760 - .50 * (p[2] - .246), over = Ease(line + .0050, line + .0070, p[1]) * Ease(line + .0170, line + .0130, p[1]) * Ease(.228, .236, p[2]); var c = Mix(GTAN, GWHITE, Math.Max(over, Ease(line - .004, line - .008, p[1]))); return Mix(c, NOSEPAD, Ease(.3165, .3190, p[2] - .15 * (p[1] - .545)) * Ease(.538, .541, p[1])); }
            Flesh(m, Field, C(-.026, -.062, -.052), C(.026, .078, .044), .0072, Neck); Flesh(m, Field, C(-.028, .066, .014), C(.028, .124, .136), .0044, Face, (p, n) => Open(Field, p, n, .011, .78), Tear); HartEyes(m, Field, UP, ON, .0050, SIZE); Ears(m, C(.0100, .106, .044), C(.50, 1, -.32), C(.30, 0, 1), .038, .0100, GTAN, C(.86, .76, .64));
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0068 * s, .101, .054), C(.0090 * s, .124, .049), C(.0098 * s, .140, .053), C(.0096 * s, .153, .060) }, new[] { .0030, .0026, .0018, .0007 }, C(.060, .044, .034), t => 1 + .5 * t, 6);
        }
    }
}
