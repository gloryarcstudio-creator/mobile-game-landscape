// Step U1155 (Core/Flesh): the beasts of the wood of one skin: bear, boar and piglet, bison, hare and the rabbits of the hutch. Their fur was shingles laid on a barrel, their legs were posts. Now shoulders and
// haunches show under the coat, the fur lies close and only frays at the edges, paws have toes and claws, hooves two halves, faces a brow, a jaw, lips and eyes with lids.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // locks that lie close to a skin, falling back and down: from places along the middle (y at z0, y at z1) out at an angle between w0 and w1 on both sides
        static void Shag(Sculpt m, Func<double, double, double, double> field, double z0, double y0, double z1, double y1, double w0, double w1, int n, double length, double wide, Func<double[], double[]> paint, int seed, double back = .8, double lift = .08)
        {
            for (int k = 0; k < n; k++)
            {
                int s = k % 2 == 0 ? 1 : -1; double t = (k * .7548777 + .3) % 1, w = w0 + (w1 - w0) * ((k * .5698403 + .7) % 1), r = Sculpt.Dice(k, seed), q = Sculpt.Dice(k, seed + 1); var g = C(Math.Cos(w) * s, Math.Sin(w), 0); var p = Skin(field, C(0, y0 + (y1 - y0) * t, z0 + (z1 - z0) * t), g);
                const double E = .004; g = Sculpt.Unit(C(field(p[0] + E, p[1], p[2]) - field(p[0] - E, p[1], p[2]), field(p[0], p[1] + E, p[2]) - field(p[0], p[1] - E, p[2]), field(p[0], p[1], p[2] + E) - field(p[0], p[1], p[2] - E))); var d = C((q - .5) * .4, -.75, -back); double on = Rounding.Dot(d, g); d = Sculpt.Unit(C(d[0] - g[0] * (on - lift), d[1] - g[1] * (on - lift), d[2] - g[2] * (on - lift)));
                Lock(m, C(p[0] - g[0] * .003, p[1] - g[1] * .003, p[2] - g[2] * .003), d, g, length * (.7 + .6 * r), wide * (.8 + .4 * q), paint(p), .90 + .24 * Sculpt.Dice(k, seed + 2), .10);
            }
        }

        // ---- the bear
        static Sinew[] BearFore() => Sinews(C2(.0420, .2000, .0980, .0600), C2(.0560, .1400, .1080, .0480), C2(.0620, .0860, .1100, .0385), C2(.0620, .0400, .1080, .0350));
        static Sinew[] BearHind() => Sinews(C2(.0420, .1940, -.1180, .0640), C2(.0560, .1360, -.1080, .0520), C2(.0620, .0860, -.1160, .0400), C2(.0620, .0400, -.1140, .0345));
        internal static Func<double, double, double, double> BearField()
        {
            var barrel = Along(new[,] { { -.172, .206, .058, .052, .058 }, { -.130, .207, .086, .078, .086 }, { -.055, .205, .098, .086, .094 }, { .020, .208, .098, .096, .098 }, { .075, .216, .090, .100, .098 }, { .120, .228, .074, .086, .088 }, { .150, .238, .058, .066, .070 } }); Sinew hump = new Sinew(0, .2780, .0450, .0400, 0, .2820, .0950, .0400), skull = new Sinew(0, .2770, .1650, .0610, 0, .2810, .2100, .0590), cheek = new Sinew(.0330, .2580, .1800, .0400, .0250, .2540, .2180, .0340), muzzle = new Sinew(0, .2620, .2450, .0390, 0, .2510, .3230, .0265), jaw = new Sinew(0, .2440, .2350, .0290, 0, .2330, .3130, .0175), brow = new Sinew(.0270, .3120, .2220, .0190, .0330, .3030, .2420, .0150);
            var body = Fourfooted((x, y, z) => z < 0 ? barrel(x, y, z) : Melted(barrel(x, y, z), hump.Far(x, y, z), .050), Sinews(C2(.0350, .2150, -.1300, .0600), C2(.0500, .1720, -.1200, .0580)), BearHind(), Sinews(C2(.0350, .2250, .0850, .0560), C2(.0500, .1720, .1020, .0540)), BearFore(), .036, .008);
            return (x, y, z) => { double d = body(x, y, z); if (z < .06) return d; x = Math.Abs(x); double h = Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .030), Melted(muzzle.Far(x, y, z), jaw.Far(x, y, z), .018), .030); return Melted(d, Melted(h, brow.Far(x, y, z), .020), .040); };
        }
        static void Bear(Sculpt m)
        {
            var field = BearField(); double[] Leggy(double y) => Mix(DEEP, URSA, Ease(.05, .19, y)); double[] Coat(double[] p, double[] n) => p[2] > .23 && p[1] > .20 ? Mix(Mix(URSA, DEEP, .7 * Ease(.2, .9, -n[1])), SNOUT, Ease(.252, .282, p[2] - .3 * (p[1] - .262))) : Mix(Leggy(p[1]), DEEP, .8 * Ease(.25, .95, -n[1]));
            Flesh(m, field, C(-.130, .056, -.235), C(.130, .340, .170), .0220, Coat, (p, n) => Open(field, p, n, .050, .70)); Flesh(m, field, C(-.095, .160, .148), C(.095, .350, .362), .0145, Coat, (p, n) => Open(field, p, n, .030, .78)); Paws(m, BearFore(), BearHind(), .0620, .1080, -.1140, .0720, .0135, .008, Leggy, 2.55, C(.030, .016, .010));
            foreach (int s in new[] { -1, 1 })
            {
                var ear = Skin(field, C(.044 * s, .300, .188), C(.40 * s, 1, 0)); Ball(m, ear[0], ear[1] + .010, ear[2], .0250, .0255, .0130, URSA); Ball(m, ear[0] + .0005 * s, ear[1] + .009, ear[2] + .0085, .0160, .0165, .0070, DEEP);
                for (int e = 0; e < 2; e++) for (int c = -1; c <= 2; c++) { double z = e == 0 ? .1080 : -.1140, x = .062 * s + (c - .5) * .0160; m.Stick(new[] { C(x, .0170, z + .058), C(x, .0165, z + .070), C(x, .0066, z + .080) }, new[] { .0046, .0042, .0012 }, C(.42, .36, .27), t => .9, 5); }
            }
            var nose = Skin(field, C(0, .2610, .3000), C(0, .16, 1)); Ball(m, 0, nose[1], nose[2] - .0020, .0170, .0115, .0100, C(.014, .011, .011)); Peepers(m, field, C(.0180, .2930, .2300), C(.52, .10, 1), .0098, null, 0, DEEP);
            foreach (int s in new[] { -1, 1 }) { var lip = new double[7][]; for (int k = 0; k < 7; k++) { double t = k / 6.0; lip[k] = Skin(field, C(0, .2360 - .0010 * t, .2850 + .0300 * t), C(s * (1 - t), -.02, 1.1 * t * t)); } m.Stick(lip, new[] { .0006, .0016, .0019, .0019, .0019, .0019, .0019 }, C(.050, .024, .016), t => 1, 4); }
            double[] Dark(double[] p) => Mix(DEEP, URSA, Ease(.10, .20, p[1])); Shag(m, field, -.165, .206, .110, .226, -.75, 1.50, 130, .036, .0075, Dark, 90); Shag(m, field, .100, .240, .190, .268, -1.0, .60, 44, .034, .0080, p => URSA, 94, .7, .22); foreach (double z in new[] { .1000, -.1200 }) Shag(m, field, z - .030, .150, z + .010, .150, -.80, -.35, 22, .032, .0080, Dark, 97, .4, .14);
            Ball(m, 0, .246, -.198, .022, .021, .018, DEEP);
        }

        // ---- the boar
        static Sinew[] BoarFore() => Sinews(C2(.0350, .1700, .0920, .0410), C2(.0460, .1260, .0990, .0290), C2(.0500, .0910, .1020, .0210), C2(.0500, .0690, .1035, .0200), C2(.0500, .0490, .1010, .0148), C2(.0500, .0350, .1010, .0170), C2(.0500, .0240, .1030, .0148));
        static Sinew[] BoarHind() => Sinews(C2(.0350, .1740, -.1060, .0450), C2(.0460, .1320, -.0990, .0330), C2(.0500, .0970, -.1070, .0220), C2(.0500, .0710, -.1145, .0178), C2(.0500, .0500, -.1070, .0148), C2(.0500, .0350, -.1000, .0170), C2(.0500, .0240, -.0970, .0148));
        // the head of a pig: seen from the middle between its eyes, its size, how long its snout is
        static Func<double, double, double, double> PigHead(double up, double on, double size, double nose)
        {
            Sinew skull = new Sinew(0, .0050, -.0550, .0530, 0, 0, -.0080, .0460), jowl = new Sinew(.0200, -.0120, -.0450, .0390, .0140, -.0210, .0050, .0310), snout = new Sinew(0, -.0090, .0150, .0385, 0, -.0400, .1280 * nose, .0255), jaw = new Sinew(0, -.0320, .0100, .0260, 0, -.0580, .1040 * nose, .0145), brow = new Sinew(.0250, .0260, .0080, .0135, .0290, .0170, .0330, .0100);
            return (x, y, z) => { x = Math.Abs(x) / size; y = (y - up) / size; z = (z - on) / size; double h = Melted(Melted(skull.Far(x, y, z), jowl.Far(x, y, z), .024), Melted(snout.Far(x, y, z), jaw.Far(x, y, z), .014), .022); return Melted(h, brow.Far(x, y, z), .014) * size; };
        }
        static void PigFace(Sculpt m, Func<double, double, double, double> field, double up, double on, double size, double nose, double eye, double[] disc, double[] lid)
        {
            double y = up - .0405 * size, z = on + (.1280 * nose + .0225) * size; Ball(m, 0, y, z - .0040 * size, .0285 * size, .0250 * size, .0085 * size, disc); Peepers(m, field, C(.0120 * size, up + .0080 * size, on + .0190 * size), C(.86, .16, .55), eye, null, 0, lid);
            foreach (int s in new[] { -1, 1 }) { Ball(m, .0100 * size * s, y + .001 * size, z + .0036 * size, .0052 * size, .0068 * size, .0030 * size, C(.015, .009, .009)); var lip = new double[7][]; for (int k = 0; k < 7; k++) { double t = k / 6.0; lip[k] = Skin(field, C(0, up + (-.0480 - .0080 * t) * size, on + (.0480 + .0560 * t) * nose * size), C(s, -.10, .25 * t * t)); } m.Stick(lip, new[] { .0005 * size, .0015 * size, .0018 * size, .0018 * size, .0017 * size, .0014 * size, .0006 * size }, C(.022, .013, .010), t => 1, 4); }
        }
        internal static Func<double, double, double, double> BoarField()
        {
            var barrel = Along(new[,] { { -.150, .184, .044, .042, .048 }, { -.110, .180, .064, .060, .068 }, { -.030, .178, .074, .074, .080 }, { .050, .184, .075, .086, .085 }, { .105, .191, .065, .082, .081 }, { .140, .194, .052, .066, .068 } }); var head = PigHead(.1920, .2050, 1, 1);
            var body = Fourfooted(barrel, Sinews(C2(.0280, .1850, -.1180, .0440), C2(.0420, .1520, -.1050, .0400)), BoarHind(), Sinews(C2(.0280, .1920, .0800, .0420), C2(.0420, .1480, .0960, .0370)), BoarFore(), .028, .005); return (x, y, z) => { double d = body(x, y, z); return z < .06 ? d : Melted(d, head(x, y, z), .034); };
        }
        static void Boar(Sculpt m)
        {
            var field = BoarField(); double[] Coat(double[] p, double[] n) => p[1] < .125 && Math.Abs(p[0]) > .024 ? BRISTLE : Mix(Mix(BOAR, GRIZZLE, .55 * Ease(.215, .280, p[2]) * Ease(-.2, .3, n[1])), BRISTLE, .85 * Ease(.25, .95, -n[1]));
            const double TOP = .098; Flesh(m, field, C(-.105, TOP - .015, -.205), C(.105, .285, .150), .0190, Coat, (p, n) => Open(field, p, n, .042, .70)); Flesh(m, field, C(-.074, .105, .132), C(.074, .262, .362), .0125, Coat, (p, n) => Open(field, p, n, .024, .78)); Shanks(m, BoarFore(), BoarHind(), .0500, .1070, -.0930, TOP + .003, .0215, .030, .0100, .005, y => BRISTLE, HOOF, .94);
            PigFace(m, field, .1920, .2050, 1, 1, .0080, DISC, BRISTLE); Ears(m, C(.034, .236, .178), C(.55, 1, -.05), C(.40, -.10, 1), .062, .0205, BRISTLE, C(.17, .095, .070)); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.021 * s, .134, .296), C(.038 * s, .135, .304), C(.046 * s, .152, .305), C(.044 * s, .172, .298) }, new[] { .0062, .0058, .0045, .0012 }, C(.84, .78, .64), t => 1, 6);
            Shag(m, field, -.150, .182, .110, .192, -.70, 1.45, 150, .036, .0042, p => Mix(BOAR, GRIZZLE, .45), 110, 1.1); Shag(m, field, .120, .195, .190, .192, -1.1, .5, 34, .030, .0050, p => Mix(BOAR, GRIZZLE, .8), 114, .9, .16);
            // the mane of bristles along its back, the tail with a tassel
            for (int q = 0; q < 58; q++) { double z = -.105 + .245 * q / 57, r = Sculpt.Dice(q, 101); var p = Skin(field, C(0, .190, z), C((Sculpt.Dice(q, 102) - .5) * .30, 1, 0)); Lock(m, C(p[0], p[1] - .004, p[2]), Sculpt.Unit(C((r - .5) * .5, .62, -.8)), Sculpt.Unit(C(q % 2 == 0 ? 1 : -1, .25, .1)), (.034 + .018 * r) * (.6 + .5 * Math.Sin(Math.PI * q / 57)), .0052, BRISTLE, .9 + 1.0 * Sculpt.Dice(q, 103), .2, true); }
            m.Stick(new[] { C(0, .214, -.170), C(0, .208, -.190), C(0, .178, -.198), C(0, .150, -.196) }, new[] { .0085, .0072, .0056, .0048 }, BRISTLE, t => 1.4); for (int q = 0; q < 7; q++) { double w = q * .9; Lock(m, C(Math.Cos(w) * .003, .154, -.196 + Math.Sin(w) * .003), Sculpt.Unit(C(Math.Cos(w) * .2, -1, Math.Sin(w) * .2)), C(Math.Cos(w), 0, Math.Sin(w)), .036, .0052, BRISTLE, 1.2 + .6 * Sculpt.Dice(q, 104), 0); }
        }
        // ---- the piglet, with stripes that have an edge
        static Sinew[] PigletFore() => Sinews(C2(.0240, .1000, .0550, .0250), C2(.0320, .0760, .0590, .0185), C2(.0350, .0560, .0605, .0138), C2(.0350, .0420, .0615, .0132), C2(.0350, .0300, .0600, .0100), C2(.0350, .0215, .0600, .0116), C2(.0350, .0150, .0615, .0100));
        static Sinew[] PigletHind() => Sinews(C2(.0240, .1030, -.0640, .0270), C2(.0320, .0800, -.0590, .0205), C2(.0350, .0590, -.0640, .0142), C2(.0350, .0430, -.0690, .0118), C2(.0350, .0300, -.0640, .0100), C2(.0350, .0215, -.0600, .0116), C2(.0350, .0150, -.0580, .0100));
        internal static Func<double, double, double, double> PigletField()
        {
            var barrel = Along(new[,] { { -.095, .109, .028, .027, .030 }, { -.068, .106, .043, .040, .044 }, { 0, .104, .050, .046, .050 }, { .050, .107, .046, .046, .048 }, { .080, .112, .036, .038, .040 } }); var head = PigHead(.1170, .1300, .66, .92);
            var body = Fourfooted(barrel, Sinews(C2(.0190, .1080, -.0730, .0280), C2(.0290, .0900, -.0640, .0250)), PigletHind(), Sinews(C2(.0190, .1110, .0480, .0260), C2(.0290, .0880, .0580, .0225)), PigletFore(), .020, .004); return (x, y, z) => { double d = body(x, y, z); return z < .03 ? d : Melted(d, head(x, y, z), .022); };
        }
        static void Piglet(Sculpt m)
        {
            var field = PigletField(); double[] Leggy(double y) => Mix(C(.17, .080, .034), PIGLET, Ease(.03, .09, y)); double Striped(double[] p) { double a = Math.Abs(Math.Atan2(p[0], p[1] - .106)), on = -9; foreach (double at in new[] { .34, .88, 1.42 }) on = Math.Max(on, .145 - Math.Abs(a - at - .020 * Math.Sin(p[2] * 85 + at * 9))); return Math.Min(on * .050, Math.Min(p[2] + .096 - .006 * Math.Sin(a * 9), .066 + .006 * Math.Sin(a * 7) - p[2])); }
            double[] Coat(double[] p, double[] n) => Striped(p) > 0 ? STRIPE : p[1] < .062 && Math.Abs(p[0]) > .016 ? Leggy(p[1]) : Mix(Mix(PIGLET, C(.55, .36, .19), Ease(.45, .95, -n[1])), C(.46, .25, .12), Ease(.150, .200, p[2]));
            const double TOP = .060; Flesh(m, field, C(-.070, TOP - .008, -.140), C(.070, .175, .092), .0104, Coat, (p, n) => Open(field, p, n, .026, .72), Striped); Flesh(m, field, C(-.050, .060, .066), C(.050, .168, .236), .0085, Coat, (p, n) => Open(field, p, n, .016, .80), Striped); Shanks(m, PigletFore(), PigletHind(), .0350, .0640, -.0560, TOP + .002, .0135, .019, .0066, .004, Leggy, HOOF, .60);
            PigFace(m, field, .1170, .1300, .66, .92, .0066, C(.30, .150, .115), C(.15, .070, .030)); Ears(m, C(.022, .146, .112), C(.55, 1, -.05), C(.40, -.10, 1), .040, .0140, C(.21, .095, .040), C(.40, .22, .15)); m.Stick(new[] { C(0, .124, -.108), C(0, .122, -.124), C(.002, .104, -.129), C(0, .090, -.125) }, new[] { .0050, .0044, .0034, .0016 }, PIGLET, t => .8);
        }

        // ---- the hare, painted by its colour of the season, and the rabbits of the hutch: half as large, their ears shorter
        internal static Func<double, double, double, double> HareField()
        {
            var barrel = Along(new[,] { { -.100, .072, .034, .032, .032 }, { -.070, .076, .050, .048, .044 }, { -.025, .080, .050, .046, .046 }, { .020, .085, .042, .042, .044 }, { .050, .096, .033, .035, .038 } }); Sinew neck = new Sinew(0, .1040, .0520, .0290, 0, .1260, .0660, .0290), haunch = new Sinew(.0290, .0700, -.0720, .0370, .0390, .0480, -.0460, .0290), foot = new Sinew(.0450, .0115, -.0780, .0112, .0455, .0100, -.0080, .0125), heel = new Sinew(.0400, .0420, -.0600, .0220, .0440, .0140, -.0760, .0125);
            Sinew blade = new Sinew(.0190, .0900, .0420, .0230, .0240, .0560, .0540, .0150), shin = new Sinew(.0240, .0560, .0540, .0140, .0240, .0140, .0590, .0096), paw = new Sinew(.0240, .0092, .0580, .0100, .0240, .0084, .0740, .0100), skull = new Sinew(0, .1430, .0720, .0320, 0, .1400, .0930, .0310), cheek = new Sinew(.0160, .1270, .0840, .0215, .0120, .1240, .1040, .0180), muzzle = new Sinew(0, .1310, .1080, .0215, 0, .1240, .1290, .0125), pad = new Sinew(.0055, .1180, .1290, .0095, .0060, .1180, .1310, .0090);
            return (x, y, z) =>
            {
                x = Math.Abs(x); double d = barrel(x, y, z); if (z < .01) d = Melted(d, Melted(haunch.Far(x, y, z), heel.Far(x, y, z), .014), .014); d = Melted(d, foot.Far(x, y, z), .006); if (z > -.02) { d = Melted(Melted(d, neck.Far(x, y, z), .024), Melted(blade.Far(x, y, z), shin.Far(x, y, z), .006), .018); d = Melted(d, paw.Far(x, y, z), .006); double h = Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .016), muzzle.Far(x, y, z), .014); d = Melted(d, Melted(h, pad.Far(x, y, z), .005), .014); } return Math.Max(d, -y);
            };
        }
        static void Hopper(Sculpt m, double[] fur, double[] belly, double ear, bool round)
        {
            var field = HareField(); double[] dusk = C(fur[0] * .80, fur[1] * .77, fur[2] * .74); double[] Coat(double[] p, double[] n) => p[1] < .022 ? belly : p[2] > .070 && p[1] > .105 ? Mix(Mix(fur, dusk, .7 * Ease(.4, .95, n[1])), belly, Math.Max(.8 * Ease(.118, .130, p[2]), Ease(.45, .85, -n[1]))) : Mix(Mix(fur, dusk, Ease(.4, .95, n[1])), belly, Ease(.35, .85, -n[1]));
            int from = m.Count; Flesh(m, field, C(-.074, .024, -.140), C(.074, .134, .108), .0112, Coat, (p, n) => Open(field, p, n, .022, .72)); Flesh(m, field, C(-.066, -.0040, -.100), C(.066, .0320, .092), .0072, Coat, (p, n) => .82 + .18 * Ease(0, .03, p[1])); for (int k = from; k < m.Count; k++) if (m.Pos[k * 3 + 1] < .0026) m.Pos[k * 3 + 1] = 0; Flesh(m, field, C(-.050, .0960, .016), C(.050, .182, .148), .0078, Coat, (p, n) => Open(field, p, n, .014, .82));
            Peepers(m, field, C(.0060, .1450, .0920), C(1, .10, .30), .0108, C(.17, .070, .025), .80, C(.10, .070, .055)); var nose = Skin(field, C(0, .1255, .1200), C(0, .05, 1)); Ball(m, 0, nose[1], nose[2] - .0010, .0052, .0036, .0030, C(.62, .30, .27));
            int tip = m.Count; Ears(m, C(.0155, .168, .066), round ? C(.10, 1, -.10) : C(.17, 1, -.26), C(.45, 0, 1), ear, round ? .0175 : .0165, fur, C(.86, .60, .52)); if (!round) for (int k = tip; k < m.Count; k++) { double dark = Ease(.168 + ear * .74, .168 + ear * .86, m.Pos[k * 3 + 1]); for (int c = 0; c < 3; c++) m.Col[k * 3 + c] *= 1 - .93 * dark; }
            foreach (int s in new[] { -1, 1 })
            {
                var lip = new double[4][]; for (int k = 0; k < 4; k++) lip[k] = Skin(field, C(.0030 * k * s, .1185 - .0010 * k, .1200), C(s * .18 * k, k == 0 ? .30 : -.30, 1)); m.Stick(lip, Even(4, .0008), C(.42, .28, .25), t => 1, 4); for (int k = 0; k < 3; k++) { double y = .1200 - .0045 * k; m.Stick(new[] { C(.012 * s, y, .1360), C(.036 * s, y + .003 - .003 * k, .1380), C(.054 * s, y + .003 - .006 * k, .1310) }, new[] { .0007, .0006, .0003 }, belly, t => 1, 3); }
            }
            Ball(m, 0, .092, -.130, .0200, .0205, .0180, C(.97, .95, .90)); for (int k = 0; k < 9; k++) { double w = k * 2.4, r = .0165 * Math.Sqrt((k + .5) / 9); Ball(m, Math.Cos(w) * r, .094 + Math.Sin(w) * r, -.138 - .008 * (1 - r / .0165), .0092, .0092, .0090, C(.97, .95, .90)); }
        }

        // ---- the bison: a mountain of a chest under a cape, a slim rump
        static Sinew[] BisonFore() => Sinews(C2(.0580, .2700, .1200, .0600), C2(.0750, .2050, .1290, .0440), C2(.0800, .1520, .1320, .0325), C2(.0800, .1180, .1330, .0290), C2(.0800, .0800, .1300, .0218), C2(.0800, .0500, .1300, .0250), C2(.0800, .0330, .1320, .0215));
        static Sinew[] BisonHind() => Sinews(C2(.0560, .3000, -.1420, .0600), C2(.0740, .2300, -.1280, .0460), C2(.0800, .1740, -.1340, .0325), C2(.0800, .1360, -.1460, .0260), C2(.0800, .1080, -.1420, .0220), C2(.0800, .0720, -.1340, .0205), C2(.0800, .0490, -.1300, .0240), C2(.0800, .0330, -.1260, .0212));
        internal static Func<double, double, double, double> BisonField()
        {
            var barrel = Along(new[,] { { -.205, .335, .046, .046, .054 }, { -.168, .332, .078, .080, .086 }, { -.080, .332, .098, .108, .108 }, { 0, .340, .108, .144, .128 }, { .060, .355, .118, .202, .152 }, { .110, .365, .122, .232, .168 }, { .150, .367, .112, .208, .162 }, { .185, .366, .090, .145, .128 }, { .212, .364, .064, .092, .092 } });
            return Fourfooted(barrel, Sinews(C2(.0380, .3500, -.1720, .0600), C2(.0620, .2750, -.1450, .0560)), BisonHind(), Sinews(C2(.0400, .3300, .1100, .0600), C2(.0680, .2500, .1260, .0560)), BisonFore(), .036, .006);
        }
        static void BisonBody(Sculpt m)
        {
            var field = BisonField(); double Front(double z) => Ease(-.010, .095, z); double[] Shade(double[] p, double under) => Mix(Mix(RUMP, C(RUMP[0] * .72, RUMP[1] * .70, RUMP[2] * .68), under), Mix(SHAG, DARK, under), Front(p[2])); double[] Coat(double[] p, double[] n) { var c = Shade(p, Ease(-.1, .9, -n[1])); return p[1] < .26 && Math.Abs(p[0]) > .036 ? Mix(DARK, c, Ease(.11, .25, p[1])) : c; }
            const double KNEE = .150; Flesh(m, field, C(-.150, KNEE - .018, -.280), C(.150, .625, .300), .0260, Coat, (p, n) => Open(field, p, n, .060, .68)); Shanks(m, BisonFore(), BisonHind(), .0800, .1360, -.1240, KNEE + .006, .0305, .044, .0135, .006, y => Mix(DARK, y > .10 ? Mix(DARK, RUMP, .5) : DARK, Ease(.10, .17, y)), HOOF, 1.28);
            // the cape over the shoulders, a crest along the hump, a fringe under the chest, breeches round the forelegs
            Shag(m, field, -.005, .350, .235, .380, -.80, 1.45, 170, .058, .0100, p => Mix(Shade(p, 0), SHAG, .35), 20, .55, .16);
            for (int k = 0; k < 26; k++) { double z = -.020 + .245 * k / 25; var p = Skin(field, C(0, .380, z), C(0, 1, 0)); Lock(m, p, Sculpt.Unit(C((Sculpt.Dice(k, 31) - .5) * 1.3, .35, -1)), Sculpt.Unit(C((Sculpt.Dice(k, 31) - .5), 1, .1)), .056, .0090, SHAG, 1.0 + .5 * Sculpt.Dice(k, 32), .3); }
            for (int k = 0; k < 34; k++) { double z = .080 + .160 * Sculpt.Dice(k, 33), w = -Math.PI / 2 + (Sculpt.Dice(k, 34) - .5) * 1.5; var p = Skin(field, C(0, .330, z), C(Math.Cos(w), Math.Sin(w), 0)); if (p[1] < .16) continue; Lock(m, C(p[0], p[1] + .004, p[2]), Sculpt.Unit(C(Math.Cos(w) * .3, -1, -.15)), Sculpt.Unit(C(Math.Cos(w), .1, .8 - 1.6 * Sculpt.Dice(k, 35))), .060 + .03 * Sculpt.Dice(k, 36), .0105, DARK, 1.0 + .7 * Sculpt.Dice(k, 37), 0, true); }
            for (int k = 0; k < 28; k++) { double w = k * 2.4, y = .150 + .07 * Sculpt.Dice(k, 38); int s = k % 2 == 0 ? 1 : -1; var g = C(Math.Cos(w), 0, Math.Sin(w)); Lock(m, C(.079 * s + g[0] * .034, y + .03, .131 + g[2] * .036), Sculpt.Unit(C(g[0] * .15, -1, g[2] * .15)), g, .055, .0115, DARK, 1.0 + .7 * Sculpt.Dice(k, 39), 0); }
            // the tail: thin, with a tuft
            m.Stick(new[] { C(0, .392, -.222), C(0, .380, -.250), C(0, .320, -.262), C(0, .262, -.258) }, new[] { .011, .0095, .008, .007 }, DARK, t => 1.2); for (int k = 0; k < 9; k++) { double w = k * .7; Lock(m, C(Math.Cos(w) * .004, .270, -.258 + Math.Sin(w) * .004), Sculpt.Unit(C(Math.Cos(w) * .16, -1, Math.Sin(w) * .16)), C(Math.Cos(w), 0, Math.Sin(w)), .070, .0075, DARK, .9 + .5 * Sculpt.Dice(k, 40), 0); }
        }
        static void BisonHead(Sculpt m)
        {
            double[,] rows = { { -.052, .029, .070, .084, .104 }, { -.030, .018, .090, .098, .118 }, { .015, .000, .086, .092, .110 }, { .055, -.022, .071, .074, .088 }, { .095, -.050, .054, .054, .062 }, { .130, -.076, .042, .040, .044 } }; var h = new Hide(rows); var skull = Along(rows);
            Sinew snout = new Sinew(0, -.0720, .1250, .0400, .0050, -.1020, .1720, .0360), muzzle = new Sinew(.0060, -.1060, .1800, .0350, .0100, -.1150, .1860, .0290), jaw = new Sinew(0, -.0900, .0950, .0330, 0, -.1300, .1600, .0210), wing = new Sinew(.0230, -.1000, .1960, .0135, .0245, -.1070, .1990, .0125), brow = new Sinew(.0540, .0030, .0820, .0190, .0570, -.0100, .1000, .0150);
            double Field(double x, double y, double z) { x = Math.Abs(x); double d = Melted(skull(x, y, z), Melted(snout.Far(x, y, z), jaw.Far(x, y, z), .020), .034); d = Melted(d, muzzle.Far(x, y, z), .018); return Melted(Melted(d, wing.Far(x, y, z), .012), brow.Far(x, y, z), .020); }
            double[] Coat(double[] p, double[] n) { double on = p[2] - .55 * (p[1] + .070); return Mix(Mix(SHAG, DARK, Ease(.030, .110, on)), C(.030, .018, .012), Ease(.168, .200, on)); }
            Flesh(m, Field, C(-.112, -.170, -.100), C(.112, .130, .075), .0220, Coat); Flesh(m, Field, C(-.080, -.165, .052), C(.080, .065, .225), .0135, Coat, (p, n) => Open(Field, p, n, .026, .78)); Peepers(m, Field, C(.0220, -.0220, .0960), C(1, .02, .42), .0098, C(.12, .055, .022), .72, DARK); foreach (int s in new[] { -1, 1 })
            {
                var hole = Skin(Field, C(.0140 * s, -.1040, .1880), C(.70 * s, .14, .70)); Orb(m, C(hole[0] - .0010 * s, hole[1], hole[2] - .0020), .0070, .0088, .0060, y => C(.006, .004, .004), 9, 6); var lip = new double[7][]; for (int k = 0; k < 7; k++) { double t = k / 6.0; lip[k] = Skin(Field, C(0, -.1190 - .0090 * t, .1480 + .0360 * t), C(s * (1 - t), -.20, 1.1 * t * t)); } m.Stick(lip, new[] { .0006, .0016, .0019, .0019, .0019, .0019, .0019 }, C(.010, .006, .005), t => 1, 4);
                m.Stick(new[] { C(.066 * s, .022, .034), C(.104 * s, .024, .040), C(.128 * s, .046, .048), C(.134 * s, .078, .054), C(.122 * s, .108, .058) }, new[] { .0190, .0170, .0140, .0095, .0025 }, HORN, t => t > .7 ? 1 - 2.2 * (t - .7) : .9 + .1 * t, 9);
            }
            Ears(m, C(.078, .000, .022), C(1, -.12, -.10), C(0, .2, 1), .052, .0150, SHAG, DARK);
            // curls between the horns and down the forehead, a beard, hair on the cheeks
            double[] On(double u, double w, out double[] g) { var a = h.At(u, w); g = h.Out(u, w); return Skin(Field, C(a[0] - g[0] * .020, a[1] - g[1] * .020, a[2] - g[2] * .020), g); }
            for (int k = 0; k < 44; k++) { double u = 1.2 + 2.6 * Sculpt.Dice(k, 41), w = Math.PI / 2 + (Sculpt.Dice(k, 42) - .5) * 1.7; double[] p = On(u, w, out var g), d = Sculpt.Unit(C(g[0] * .8 + (Sculpt.Dice(k, 43) - .5), .25, .75)); Lock(m, p, d, g, .040 + .02 * Sculpt.Dice(k, 44), .0110, SHAG, .85 + .5 * Sculpt.Dice(k, 45), .5); }
            for (int k = 0; k < 30; k++) { double u = 1.6 + 2.6 * Sculpt.Dice(k, 46), w = -Math.PI / 2 + (Sculpt.Dice(k, 47) - .5) * 1.1, r = Sculpt.Dice(k, 48); double[] p = On(u, w, out _); Lock(m, C(p[0], p[1] + .004, p[2]), Sculpt.Unit(C(Math.Cos(w) * .25, -1, -.05)), Sculpt.Unit(C(Math.Cos(w) * 1.4, .1, k % 2 == 0 ? .8 : -.8)), .070 + .045 * r * (1 - Math.Abs(u - 3) / 2), .0110, DARK, 1.0 + .8 * Sculpt.Dice(k, 49), 0, true); }
            Shag(m, Field, -.055, .025, .060, -.020, -1.0, .7, 60, .050, .0105, p => SHAG, 50, .5, .16);
        }
    }
}
