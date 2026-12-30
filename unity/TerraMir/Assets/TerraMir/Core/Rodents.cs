// Step U1170 (Core/Flesh): the marmots, the jerboas, the galago, the chipmunk, the flying squirrel, the pika, the souslik, the meerkats, the ground squirrels, the porcupine, the seals, the hyrax, the elephant shrew, the honey badger and the jackal, of one skin each. Before: a
// barrel with a ball for a head, sticks for legs and locks as large as a paw.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // a small beast: its trunk, two pairs of legs that grow out of it (parted at mid, along z or, of one that sits up, along y), a head of skull, cheeks and nose; nothing of it lies under floor
        static Func<double, double, double, double> Critter(Func<double, double, double, double> trunk, Sinew[] fore, Sinew[] hind, double leg, double mid, bool upright, Sinew skull, Sinew cheek, Sinew nose, double soft, double neck, double from, double floor) => (x, y, z) =>
        {
            x = Math.Abs(x); double d = trunk(x, y, z); var limb = (upright ? y : z) > mid ? fore : hind; if (limb != null) d = Melted(d, Far(limb, x, y, z, .004), leg); if (skull != null && (upright ? y : z) > from) d = Melted(d, Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), soft), nose.Far(x, y, z), soft * .8), neck); return Math.Max(d, floor - y);
        };
        // the mouth of a small beast, from under its nose back to both cheeks
        static void Smile(Sculpt m, Func<double, double, double, double> field, double y, double z, double back, double sag, double wide, double[] c)
        {
            foreach (int s in new[] { -1, 1 }) { var lip = new double[6][]; for (int k = 0; k < 6; k++) { double t = k / 5.0; lip[k] = Skin(field, C(0, y - sag * Math.Sin(t * 2.4), z - back * t), C(s * t, -.18, 1 - t)); } m.Stick(lip, new[] { wide * .6, wide, wide, wide, wide * .8, wide * .25 }, c, t => 1, 4); }
        }

        // hair over a rump, laid down along the skin; at: a place inside
        static void Rump(Sculpt m, Func<double, double, double, double> field, double[] at, double broad, double high, int n, double length, double wide, Func<double[], double[]> paint, int seed)
        {
            for (int k = 0; k < n; k++)
            {
                double w = k * 2.39996, a = Math.Sqrt((k + .5) / n); var p = Skin(field, at, C(Math.Cos(w) * a * broad, Math.Sin(w) * a * high + .15, -1)); var o = Slope(field, p); var d = C((Sculpt.Dice(k, seed) - .5) * .4, -1, -.30); double on = Rounding.Dot(d, o); Lock(m, Plus(p, o, -length * .10), Sculpt.Unit(Plus(d, o, .10 - on)), o, length * (.75 + .5 * Sculpt.Dice(k, seed + 1)), wide, paint(p), .90 + .22 * Sculpt.Dice(k, seed + 2), .10);
            }
        }

        // ---- the marmot: a stout body widest at its hips, which are at the origin; a broad blunt head, dark on the crown, pale round the mouth
        internal static Func<double, double, double, double> MarmotField()
        {
            var trunk = Along(new[,] { { -.038, .004, .0280, .026, .028 }, { -.018, .006, .0425, .037, .038 }, { .020, .007, .0460, .0385, .0405 }, { .060, .010, .0400, .036, .037 }, { .092, .014, .0330, .031, .033 }, { .114, .018, .0260, .026, .027 } }); Sinew hip = new Sinew(.0200, .0060, -.0020, .0310, .0270, -.0020, .0040, .0270), arm = new Sinew(.0170, .0120, .0880, .0220, .0245, .0040, .0930, .0180);
            return (x, y, z) => { x = Math.Abs(x); return Melted(trunk(x, y, z), (z < .045 ? hip : arm).Far(x, y, z), .014); };
        }
        internal static Func<double, double, double, double> MarmotFace() => Critter((x, y, z) => 9, null, null, .01, 9, false, new Sinew(0, .0020, -.0120, .0235, 0, .0045, .0120, .0236), new Sinew(.0115, -.0050, .0060, .0165, .0085, -.0085, .0300, .0125), new Sinew(0, .0000, .0260, .0160, 0, -.0030, .0420, .0112), .010, .001, -9, -9);
        static double[] MarmotTint(double up) => Mix(Mix(MRMWARM, MRMFUR, Ease(-.45, .15, up)), MRMGREY, .75 * Ease(.35, .95, up));
        static void MarmotBody(Sculpt m)
        {
            var field = MarmotField(); Flesh(m, field, C(-.066, -.052, -.080), C(.066, .062, .154), .0086, (p, n) => MarmotTint(n[1]), (p, n) => Open(field, p, n, .020, .76));
            Shag(m, field, -.042, .006, .108, .018, -.20, 1.52, 230, .0215, .0036, p => Lit(MarmotTint(Slope(field, p)[1] + .4 * (Sculpt.Dice(p[0] * 210, p[2] * 190) - .5)), .94), 3101, 1.0, .10); Shag(m, field, -.036, .002, .100, .012, -1.40, -.30, 70, .0170, .0040, p => Lit(MRMWARM, .86 + .2 * Sculpt.Dice(p[0] * 210, p[2] * 190)), 3103, .9, .06); Rump(m, field, C(0, .006, -.012), .9, .8, 60, .0190, .0038, p => Lit(MarmotTint(Slope(field, p)[1]), .84 + .2 * Sculpt.Dice(p[0] * 210, p[1] * 190)), 3105);
        }
        static void MarmotHead(Sculpt m)
        {
            var field = MarmotFace(); double[] Coat(double[] p, double[] n) => Mix(Mix(MarmotTint(n[1]), MRMDARK, .75 * Ease(.10, .75, n[1]) * Ease(.044, .026, p[2])), MRMPALE, .88 * Ease(.030, .043, p[2] - .35 * p[1]) * Ease(.85, .35, n[1]));
            Flesh(m, field, C(-.036, -.034, -.044), C(.036, .036, .062), .0058, Coat, (p, n) => Open(field, p, n, .010, .78)); Peepers(m, field, C(.0140, .0135, .0210), C(1, .32, .45), .0052, null, 0, MRMDARK, .70); Ball(m, 0, .0015, .0530, .0056, .0042, .0036, C(.055, .040, .036)); foreach (int s in new[] { -1, 1 }) Ball(m, .0028 * s, .0008, .0558, .0011, .0010, .0009, C(.006, .005, .005));
            Smile(m, field, -.0085, .0450, .020, .0014, .0007, C(.085, .045, .035)); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0022 * s, -.0095, .0508), C(.0022 * s, -.0150, .0520), C(.0022 * s, -.0180, .0518) }, new[] { .0021, .0021, .0014 }, C(.86, .52, .15), t => 1, 5);
            Dish(m, C(.0180, .0185, -.0030), C(.62, 1, -.15), C(.45, 0, 1), .0135, .0088, .0034, MRMFUR, C(.40, .25, .18)); Whiskers(m, .0090, -.0050, .0465, .026, C(.12, .09, .07)); Tufts(m, field, C(.0230, -.0040, .0040), C(.0080, .0240, -.0060), 9, .0120, .0034, (p, t) => MarmotTint(1 - t), 3107);
        }
        static void MarmotArm(Sculpt m)
        {
            var bone = Sinews(C2(0, .0090, -.0020, .0145), C2(0, -.0100, 0, .0138), C2(0, -.0310, .0005, .0092), C2(0, -.0420, .0020, .0074), C2(0, -.0445, .0090, .0066)); Func<double, double, double, double> field = (x, y, z) => Math.Max(Far(bone, x, y, z, .005), -.0510 - y);
            Flesh(m, field, C(-.020, -.0540, -.022), C(.020, .028, .022), .0054, (p, n) => Mix(MRMDARK, MRMFUR, Ease(-.045, -.026, p[1])), (p, n) => 1.04 - .12 * Ease(-.010, -.045, p[1])); Toes(m, C(0, -.0510, .0135), .0125, .0027, MRMDARK, C(.05, .04, .035));
        }
        static void MarmotLeg(Sculpt m)
        {
            Sinew[] ham = Sinews(C2(0, .0150, .0010, .0170), C2(0, -.0010, .0050, .0240), C2(0, -.0180, .0040, .0185), C2(0, -.0320, -.0060, .0100), C2(0, -.0390, -.0090, .0076)); var sole = new Sinew(0, -.0390, -.0090, .0074, 0, -.0400, .0190, .0068); Func<double, double, double, double> field = (x, y, z) => Math.Max(Melted(Far(ham, x, y, z, .006), sole.Far(x, y, z), .004), -.0455 - y);
            Flesh(m, field, C(-.030, -.0490, -.030), C(.030, .038, .034), .0062, (p, n) => Mix(MRMDARK, Mix(MRMFUR, MRMWARM, .35 * Ease(.4, -.5, n[1])), Ease(-.042, -.028, p[1])), (p, n) => Open(field, p, n, .012, .80)); Toes(m, C(0, -.0455, .0250), .0140, .0029, MRMDARK, C(.05, .04, .035));
        }
        static void MarmotTail(Sculpt m)
        {
            var h = new Hide(new[,] { { -.0740, .0010, .0020, .0020, .0020 }, { -.0670, .0010, .0095, .0075, .0075 }, { -.0450, .0010, .0135, .0105, .0105 }, { -.0180, 0, .0120, .0100, .0100 }, { .0060, 0, .0100, .0100, .0100 } }); double[] Paint(double u, double w) => Mix(MRMDARK, MRMFUR, Ease(1, 3.4, u)); h.Draw(m, 11, 2, Paint); Bush(m, h, .2, 3.8, 190, .0200, .0030, -1.9, .04, u => Paint(u, 0), 3111);
        }

        // ---- the jerboa: like a ball, its hips at the origin; the small fore paws are held before the breast
        internal static Func<double, double, double, double> JerboaField() => Critter(Along(new[,] { { -.0240, .0050, .0140, .0130, .0125 }, { -.0165, .0060, .0225, .0215, .0205 }, { -.0040, .0080, .0275, .0260, .0248 }, { .0140, .0110, .0262, .0240, .0243 }, { .0300, .0150, .0200, .0185, .0195 }, { .0390, .0170, .0145, .0135, .0145 } }), Sinews(C2(.0110, .0050, .0310, .0070), C2(.0130, -.0060, .0405, .0046), C2(.0065, -.0050, .0510, .0034)), null, .006, .012, false, null, null, null, .008, .008, 9, -9);
        internal static Func<double, double, double, double> JerboaFace() => Critter((x, y, z) => 9, null, null, .01, 9, false, new Sinew(0, .0070, -.0020, .0196, 0, .0075, .0080, .0192), new Sinew(.0075, .0015, .0090, .0130, .0045, -.0012, .0225, .0084), new Sinew(0, .0020, .0180, .0112, 0, -.0014, .0315, .0050), .007, .001, -9, -9);
        static double[] JerboaTint(double up) => Mix(Mix(JRBWHITE, JRBSAND, Ease(-.42, -.02, up)), JRBDARK, .35 * Ease(.70, 1, up));
        static void JerboaBody(Sculpt m)
        {
            var field = JerboaField(); Flesh(m, field, C(-.036, -.027, -.047), C(.036, .042, .062), .0053, (p, n) => p[2] > .040 && p[1] < .001 ? Mix(JRBPINK, JRBSAND, Ease(.052, .044, p[2])) : JerboaTint(n[1]), (p, n) => Open(field, p, n, .010, .78));
            Shag(m, field, -.026, .005, .036, .016, -.30, 1.52, 150, .0125, .0024, p => { double up = Slope(field, p)[1]; return Mix(JerboaTint(up), JRBDARK, .30 * Sculpt.Dice(p[0] * 310, p[2] * 290) * Ease(.1, .6, up)); }, 2601, 1.0, .08);
            foreach (int s in new[] { -1, 1 }) for (int k = -1; k <= 1; k++) m.Stick(new[] { C((.0062 + .0016 * k) * s, -.0048, .0525), C((.0050 + .0016 * k) * s, -.0040, .0565) }, new[] { .0013, .0007 }, JRBPINK, t => 1, 4); Ball(m, 0, -.0020, .0560, .0046, .0036, .0050, C(.42, .27, .06));      // a seed
        }
        static void JerboaHead(Sculpt m)
        {
            var field = JerboaFace(); Flesh(m, field, C(-.028, -.018, -.028), C(.028, .034, .042), .0046, (p, n) => Mix(JerboaTint(n[1]), JRBWHITE, .7 * Ease(.012, .024, p[2]) * Ease(.45, .05, n[1])), (p, n) => Open(field, p, n, .008, .80));
            Peepers(m, field, C(.0120, .0115, .0110), C(1, .25, .40), .0064, null, 0, Mix(JRBSAND, JRBDARK, .5), .70); Ball(m, 0, -.0004, .0365, .0030, .0024, .0020, JRBPINK); Smile(m, field, -.0050, .0310, .012, .0008, .0004, C(.40, .20, .13));
            Dish(m, C(.0105, .0215, -.0040), C(.30, 1, -.22), C(.55, 0, 1), .0600, .0118, .0050, JRBSAND, JRBPINK); Whiskers(m, .0055, -.0010, .0310, .030, C(.16, .12, .09));
        }

        // ---- the chipmunk: its head is a model of its own and turns
        internal static Func<double, double, double, double> ChipmunkField() => Critter(Along(new[,] { { .000, .0265, .0140, .0135, .0140 }, { .010, .0275, .0205, .0200, .0200 }, { .026, .0290, .0238, .0232, .0236 }, { .050, .0310, .0212, .0212, .0212 }, { .067, .0345, .0145, .0150, .0148 } }), Sinews(C2(.0095, .0285, .0560, .0100), C2(.0130, .0160, .0610, .0062), C2(.0112, .0058, .0655, .0044), C2(.0108, .0036, .0720, .0038)), Sinews(C2(.0130, .0250, .0080, .0150), C2(.0195, .0150, .0230, .0100), C2(.0198, .0072, .0080, .0056), C2(.0198, .0038, .0060, .0040), C2(.0204, .0036, .0270, .0038)), .007, .042, false, null, null, null, .008, .008, 9, 0);
        internal static Func<double, double, double, double> ChipmunkFace() => Critter((x, y, z) => 9, null, null, .01, 9, false, new Sinew(0, .0070, .0070, .0166, 0, .0078, .0170, .0170), new Sinew(.0075, .0015, .0160, .0122, .0050, .0000, .0290, .0084), new Sinew(0, .0040, .0280, .0100, 0, .0022, .0425, .0044), .007, .001, -9, -9);
        static readonly double[] CHIPRED = { .45, .160, .040 }, CHIPPALE = { .85, .74, .53 }, CHIPINK = { .038, .021, .012 }, CHIPFOOT = { .24, .105, .035 };
        // a stripe along a skin from z0 to z1, w0 and w1 of a turn from its back to one side
        static void Along(Sculpt m, Func<double, double, double, double> field, double y0, double z0, double w0, double y1, double z1, double w1, double wide, double[] c, double over, int n = 9)
        {
            var from = new double[n][]; var way = new double[n][]; var half = new double[n]; for (int k = 0; k < n; k++) { double t = (double)k / (n - 1), w = w0 + (w1 - w0) * t; from[k] = C(0, y0 + (y1 - y0) * t, z0 + (z1 - z0) * t); way[k] = C(Math.Sin(w), Math.Cos(w), 0); half[k] = wide * Math.Sqrt(Math.Sin(Math.PI * (.04 + .92 * t))); } Ribbon(m, field, from, way, half, c, over);
        }
        static void ChipmunkBody(Sculpt m)
        {
            var field = ChipmunkField(); Flesh(m, field, C(-.031, -.0030, -.018), C(.031, .058, .086), .0050, (p, n) => p[1] < .0066 ? CHIPFOOT : Mix(CHIPRED, CHIPPALE, Ease(.10, .60, -n[1]) * Ease(.021, .015, Math.Abs(p[0]))), (p, n) => Open(field, p, n, .010, .74));
            for (int k = -4; k <= 4; k++) Along(m, field, .0275, .003 + .0012 * Math.Abs(k), .200 * k, .0335, .0675 - .0012 * Math.Abs(k), .165 * k, .00200, k % 2 == 0 ? CHIPINK : CHIPPALE, .0007, 10); Shag(m, field, .004, .027, .060, .032, -.35, .55, 60, .0085, .0018, p => Lit(CHIPRED, .85 + .3 * Sculpt.Dice(p[0] * 400, p[2] * 380)), 1481, 1.0, .05);
            foreach (int s in new[] { -1, 1 }) { Toes(m, C(.0108 * s, 0, .0755), .0060, .0014, CHIPFOOT, C(.05, .03, .02)); Toes(m, C(.0205 * s, 0, .0310), .0064, .0015, CHIPFOOT, C(.05, .03, .02)); }
        }
        static void ChipmunkHead(Sculpt m)
        {
            var field = ChipmunkFace(); Flesh(m, field, C(-.026, -.016, -.014), C(.026, .030, .050), .0043, (p, n) => Mix(CHIPRED, CHIPPALE, Ease(.05, .55, -n[1] + .3 * Ease(.030, .042, p[2]))), (p, n) => Open(field, p, n, .008, .78));
            foreach (int s in new[] { -1, 1 }) { Along(m, field, .0085, .0020, 1.02 * s, .0050, .0370, .80 * s, .00135, CHIPPALE, .0006); Along(m, field, .0085, .0000, 1.36 * s, .0040, .0390, 1.24 * s, .00165, CHIPINK, .0007); Along(m, field, .0075, .0020, 1.74 * s, .0030, .0360, 1.68 * s, .00135, CHIPPALE, .0006); } Along(m, field, .0085, .0020, 0, .0050, .0360, 0, .0016, Mix(CHIPINK, CHIPRED, .35), .0006);
            Peepers(m, field, C(.0110, .0115, .0225), C(1, .16, .42), .0052, null, 0, CHIPINK, .70); Ball(m, 0, .0032, .0465, .0032, .0026, .0022, C(.040, .022, .020)); Smile(m, field, -.0022, .0400, .013, .0008, .0004, C(.20, .08, .04)); Dish(m, C(.0098, .0205, .0100), C(.36, 1, -.10), C(.45, 0, 1), .0140, .0072, .0030, CHIPRED, C(.60, .36, .22)); Whiskers(m, .0050, .0005, .0405, .020, CHIPINK);
        }

        // ---- the flying squirrel in its glide: legs stretched out to the corners of its web, a flat tail
        internal static Func<double, double, double, double> GliderField() => Critter(Along(new[,] { { -.040, .000, .0150, .0110, .0110 }, { -.026, .000, .0250, .0165, .0160 }, { -.004, .001, .0290, .0200, .0190 }, { .020, .003, .0240, .0186, .0176 }, { .034, .006, .0178, .0160, .0152 } }), Sinews(C2(.0130, .0000, .0280, .0100), C2(.0215, -.0040, .0330, .0064), C2(.0245, -.0078, .0370, .0044)), Sinews(C2(.0150, .0000, -.0260, .0120), C2(.0225, -.0045, -.0310, .0074), C2(.0245, -.0078, -.0345, .0048)), .008, 0, false, new Sinew(0, .0095, .0440, .0180, 0, .0090, .0545, .0174), new Sinew(.0075, .0040, .0530, .0112, .0050, .0022, .0660, .0080), new Sinew(0, .0052, .0640, .0098, 0, .0034, .0765, .0046), .007, .012, .012, -9);
        static void FlyingSquirrel(Sculpt m)
        {
            double[] fur = C(.40, .325, .235), white = C(.88, .83, .75), dark = C(.24, .180, .120); var field = GliderField(); Flesh(m, field, C(-.036, -.022, -.054), C(.036, .032, .084), .0050, (p, n) => Mix(Mix(fur, dark, .5 * Ease(.4, 1, n[1])), white, Ease(-.02, .42, -n[1])), (p, n) => Open(field, p, n, .010, .78));
            Shag(m, field, -.040, .000, .030, .006, .10, 1.52, 150, .0120, .0022, p => Mix(fur, Sculpt.Dice(p[0] * 330, p[2] * 310) > .5 ? C(.56, .48, .37) : dark, .5), 1491, 1.0, .06); Peepers(m, field, C(.0120, .0130, .0590), C(1, .42, .55), .0072, null, 0, dark, .70); Ball(m, 0, .0042, .0805, .0034, .0028, .0022, C(.36, .20, .17)); Smile(m, field, -.0010, .0745, .012, .0006, .0004, C(.35, .20, .14));
            Dish(m, C(.0105, .0225, .0470), C(.42, 1, -.25), C(.45, .1, 1), .0165, .0078, .0032, fur, C(.60, .42, .33)); Whiskers(m, .0050, .0020, .0740, .024, dark); foreach (int s in new[] { -1, 1 }) foreach (double z in new[] { .0400, -.0375 }) for (int k = 0; k < 4; k++) m.Stick(new[] { C((.0243 + .0024 * (k - 1.5)) * s, -.0082, z), C((.0250 + .0040 * (k - 1.5)) * s, -.0092, z + (z > 0 ? .0064 : -.0064) - .0010 * Math.Abs(k - 1.5)) }, new[] { .0018, .0010 }, C(.52, .36, .28), t => 1, 4);
            var tail = new Hide(new[,] { { -.040, -.001, .0100, .0070, .0070 }, { -.075, -.002, .0095, .0042, .0042 }, { -.110, -.002, .0095, .0036, .0036 }, { -.136, -.002, .0040, .0022, .0022 } }); tail.Draw(m, 10, 2, (u, w) => C(.30, .235, .160)); for (int k = 0; k < 150; k++) { double t = k / 150.0; int s = k % 2 * 2 - 1; Lock(m, C(.0055 * s, -.0010 + .0010 * (k % 3), -.046 - .082 * t), Sculpt.Unit(C(s * .62, .04, -1)), C(0, k % 4 < 2 ? 1 : -1, 0), .0175, .0024, Mix(C(.34, .27, .185), dark, Sculpt.Dice(k, 1493)), 1.05, .01, true); }
        }

        // ---- the pika: an egg with round ears
        internal static Func<double, double, double, double> PikaField() => Critter(Along(new[,] { { -.044, .038, .0260, .0240, .0250 }, { -.030, .040, .0400, .0345, .0355 }, { -.006, .042, .0442, .0375, .0385 }, { .022, .046, .0385, .0350, .0370 }, { .038, .053, .0290, .0280, .0290 } }), Sinews(C2(.0180, .0300, .0260, .0140), C2(.0225, .0130, .0300, .0086), C2(.0225, .0064, .0330, .0068), C2(.0225, .0056, .0420, .0062)), Sinews(C2(.0230, .0300, -.0280, .0190), C2(.0300, .0150, -.0140, .0120), C2(.0305, .0074, -.0300, .0074), C2(.0312, .0060, -.0080, .0066)), .008, 0, false, new Sinew(0, .0640, .0450, .0288, 0, .0635, .0560, .0268), new Sinew(.0120, .0565, .0540, .0185, .0080, .0545, .0690, .0130), new Sinew(0, .0600, .0660, .0165, 0, .0575, .0795, .0082), .010, .014, .010, 0);
        static void PikaBody(Sculpt m)
        {
            double[] fur = C(.265, .205, .135), pale = C(.52, .43, .30), dark = C(.130, .096, .062), foot = C(.30, .22, .14); double[] Hair(double[] p) => Mix(fur, Sculpt.Dice(p[0] * 230, p[1] * 170 + p[2] * 210) > .5 ? C(.38, .30, .21) : dark, .42); var field = PikaField(); Flesh(m, field, C(-.052, -.0030, -.074), C(.052, .098, .094), .0074, (p, n) => p[1] < .009 ? foot : Mix(Mix(fur, dark, .4 * Ease(.5, 1, n[1])), pale, Ease(.0, .65, -n[1])), (p, n) => Open(field, p, n, .016, .74));
            Shag(m, field, -.046, .040, .034, .050, -.35, 1.52, 330, .0185, .0026, Hair, 1501, 1.0, .10); Rump(m, field, C(0, .040, -.014), 1.2, .8, 80, .0175, .0027, Hair, 1505); Peepers(m, field, C(.0180, .0700, .0620), C(1, .25, .50), .0056, null, 0, dark, .70); Ball(m, 0, .0590, .0868, .0044, .0034, .0028, C(.06, .04, .035)); Smile(m, field, .0510, .0760, .016, .0010, .0006, C(.10, .06, .04));
            Dish(m, C(.0190, .0860, .0420), C(.48, 1, -.10), C(.50, 0, 1), .0235, .0145, .0055, Mix(fur, dark, .4), C(.50, .36, .27)); Whiskers(m, .0080, .0555, .0780, .034, C(.66, .58, .46), 4); foreach (int s in new[] { -1, 1 }) { Toes(m, C(.0225 * s, 0, .0480), .0092, .0022, foot, C(.05, .04, .03)); Toes(m, C(.0314 * s, 0, -.0020), .0105, .0024, foot, C(.05, .04, .03)); }
        }

        // ---- the galago: great eyes and ears, long hind legs to leap with
        internal static Func<double, double, double, double> GalagoField() => Critter(Along(new[,] { { -.0400, .000, .0160, .0160, .0165 }, { -.0280, .000, .0228, .0222, .0228 }, { -.0060, .000, .0260, .0260, .0268 }, { .0180, .003, .0232, .0236, .0244 }, { .0360, .011, .0182, .0186, .0192 } }), Sinews(C2(.0130, -.0040, .0310, .0105), C2(.0215, -.0200, .0300, .0070), C2(.0200, -.0395, .0385, .0047), C2(.0200, -.0430, .0440, .0042)), Sinews(C2(.0140, -.0030, -.0270, .0165), C2(.0275, -.0160, -.0110, .0112), C2(.0245, -.0370, -.0350, .0064), C2(.0250, -.0530, -.0300, .0048), C2(.0250, -.0560, -.0230, .0043)), .008, .010, false, new Sinew(0, .0215, .0520, .0208, 0, .0220, .0640, .0190), new Sinew(.0080, .0155, .0640, .0120, .0045, .0130, .0780, .0080), new Sinew(0, .0165, .0720, .0108, 0, .0130, .0935, .0042), .008, .012, .018, -9);
        static void Galago(Sculpt m)
        {
            double[] grey = C(.300, .235, .175), pale = C(.60, .50, .37), dark = C(.165, .125, .090), pink = C(.62, .40, .32), hand = C(.42, .32, .24); var field = GalagoField(); double[] eye = C(.0165, .0255, .0700); double Ring(double[] p) { double x = Math.Abs(p[0]) - eye[0], y = p[1] - eye[1], z = p[2] - eye[2]; return .0125 - Math.Sqrt(x * x * .5 + y * y + z * z * .8); }
            Flesh(m, field, C(-.040, -.0640, -.062), C(.040, .046, .102), .0056, (p, n) => Ring(p) > 0 ? dark : p[1] < -.040 && p[2] > -.026 || p[1] < -.052 ? hand : p[2] > .062 && Math.Abs(p[0]) < .0058 ? pale : Mix(grey, pale, Ease(.20, .75, -n[1])), (p, n) => Open(field, p, n, .012, .76), Ring);
            Shag(m, field, -.040, .000, .036, .012, -.55, 1.52, 170, .0115, .0021, p => Mix(grey, Sculpt.Dice(p[0] * 310, p[2] * 290) > .5 ? pale : dark, .40), 1781, 1.0, .08); Peepers(m, field, C(.0120, .0255, .0680), C(.80, .16, .75), .0092, C(.62, .30, .045), .50, dark, .52); Ball(m, 0, .0140, .0975, .0032, .0026, .0022, C(.10, .060, .050)); Smile(m, field, .0088, .0880, .015, .0008, .0005, C(.14, .08, .06));
            Dish(m, C(.0135, .0370, .0480), C(.60, 1, -.12), C(.55, .05, 1), .0400, .0165, .0070, dark, pink); Whiskers(m, .0050, .0105, .0900, .016, C(.55, .48, .40), 3); foreach (int s in new[] { -1, 1 }) foreach (int q in new[] { 0, 1 }) for (int k = -1; k <= 2; k++) { double z = q == 0 ? -.0230 : .0440, y = q == 0 ? -.056 : -.043, x = q == 0 ? .0250 : .0200; m.Stick(new[] { C(x * s, y, z), C((x + .0035 * k) * s, y - .0030, z + .0050), C((x + .0042 * k) * s, y - .0045, z + .0085) }, new[] { .0024, .0017, .0014 }, hand, t => 1, 5); }
            var tail = new Hide(new[,] { { -.2180, -.001, .0040, .0040, .0040 }, { -.2050, .000, .0098, .0098, .0098 }, { -.1750, .003, .0112, .0112, .0112 }, { -.1300, .004, .0095, .0095, .0095 }, { -.0820, .002, .0078, .0078, .0078 }, { -.0360, .000, .0100, .0100, .0100 } }); tail.Draw(m, 11, 2, (u, w) => Mix(dark, grey, Ease(1.2, 3, u))); Pelt(m, tail, .1, 4.8, 0, 2 * Math.PI, 190, .0120, .0020, (u, w) => Mix(Mix(C(.11, .080, .055), grey, Ease(1.2, 3, u)), pale, .3 * Sculpt.Dice(u * 7, w * 9)), 1785, .30, 0);
        }

        // ---- those that sit up: the souslik and the meerkat; their paws hang before the breast, their feet lie long and flat
        internal static Func<double, double, double, double> SouslikField() => Critter(Along(new[,] { { -.004, .020, .0290, .0270, .0270 }, { -.002, .044, .0320, .0285, .0290 }, { .001, .070, .0270, .0240, .0245 }, { .003, .090, .0205, .0190, .0190 } }), Sinews(C2(.0160, .0830, .0060, .0098), C2(.0215, .0665, .0220, .0068), C2(.0115, .0600, .0335, .0048)), Sinews(C2(.0190, .0220, .0000, .0180), C2(.0245, .0150, .0130, .0110), C2(.0220, .0056, .0010, .0060), C2(.0205, .0044, .0330, .0052)), .007, .045, true, new Sinew(0, .1080, -.0010, .0192, 0, .1080, .0080, .0196), new Sinew(.0070, .1025, .0060, .0130, .0045, .1000, .0200, .0086), new Sinew(0, .1045, .0160, .0106, 0, .1015, .0305, .0046), .007, .012, .060, 0);
        static void TheSouslik(Sculpt m)
        {
            double[] ochre = C(.56, .365, .150), pale = C(.80, .66, .41), dark = C(.33, .195, .075); var field = SouslikField(); double[] Coat(double[] p, double[] n) => p[1] < .007 ? pale : p[1] > .092 ? Mix(Mix(ochre, dark, .40 * Ease(.4, .9, n[1])), pale, Ease(.0, .6, -n[1] + .5 * Ease(.014, .026, p[2]))) : Mix(ochre, pale, Ease(.05, .60, n[2]) * Ease(.026, .016, Math.Abs(p[0])));
            Flesh(m, field, C(-.044, -.0030, -.040), C(.044, .134, .046), .0066, Coat, (p, n) => Open(field, p, n, .012, .76)); for (int k = 0; k < 210; k++) { double y = .012 + .088 * ((k * .7548777 + .3) % 1), w = 2 * Math.PI * ((k * .5698403) % 1); var p = Skin(field, C(0, y, 0), C(Math.Cos(w), 0, Math.Sin(w))); var o = Slope(field, p); var d = C(.3 * (Sculpt.Dice(k, 1461) - .5), -1, 0); double on = Rounding.Dot(d, o); Lock(m, Plus(p, o, -.0015), Sculpt.Unit(Plus(d, o, .08 - on)), o, .0125 + .004 * Sculpt.Dice(k, 1462), .0024, Mix(Coat(p, o), Sculpt.Dice(k, 1463) > .62 ? pale : dark, .28), .95 + .15 * Sculpt.Dice(k, 1464), .08); }
            // rows of pale spots on its back
            for (int r = 0; r < 6; r++) for (int k = -2; k <= 2; k++) Splash(m, field, Skin(field, C(0, .026 + .0125 * r, 0), C(Math.Sin((k + (r % 2) * .5 - .25) * .48), 0, -Math.Cos((k + (r % 2) * .5 - .25) * .48))), .0024, 1.3, pale, .0011, 1465 + r * 7 + k, 7);
            Peepers(m, field, C(.0125, .1130, .0120), C(1, .20, .42), .0052, null, 0, pale, .70); Ball(m, 0, .1026, .0342, .0032, .0026, .0022, C(.14, .065, .045)); Smile(m, field, .0968, .0285, .011, .0008, .0004, C(.30, .16, .08)); foreach (int s in new[] { -1, 1 }) Ball(m, .0013 * s, .0958, .0308, .0012, .0026, .0009, C(.93, .88, .74)); Dish(m, C(.0165, .1190, -.0010), C(.70, 1, -.10), C(.5, 0, 1), .0070, .0056, .0022, dark, C(.50, .30, .18)); Whiskers(m, .0060, .1000, .0280, .020, dark);
            foreach (int s in new[] { -1, 1 }) { for (int k = -1; k <= 1; k++) m.Stick(new[] { C((.0112 + .0020 * k) * s, .0600, .0350), C((.0106 + .0023 * k) * s, .0552, .0385) }, new[] { .0018, .0006 }, dark, t => 1, 4); Toes(m, C(.0205 * s, 0, .0370), .0078, .0018, pale, dark); }
            var tail = new Hide(new[,] { { -.020, .012, .0090, .0090, .0090 }, { -.036, .007, .0080, .0080, .0070 }, { -.050, .008, .0040, .0040, .0040 } }); tail.Draw(m, 9, 2, (u, w) => ochre); Bush(m, tail, .2, 1.9, 40, .0150, .0024, 1.6, 0, u => u > 1.2 ? dark : ochre, 1467);
        }
        internal static Func<double, double, double, double> MeerkatField() => Critter(Along(new[,] { { -.002, .022, .0230, .0220, .0220 }, { -.003, .042, .0285, .0280, .0285 }, { -.001, .070, .0268, .0260, .0262 }, { .002, .104, .0222, .0213, .0222 }, { .005, .132, .0165, .0165, .0170 } }), Sinews(C2(.0165, .1240, .0060, .0100), C2(.0225, .0985, .0200, .0068), C2(.0140, .0825, .0305, .0050)), Sinews(C2(.0165, .0300, .0010, .0150), C2(.0215, .0150, .0060, .0092), C2(.0215, .0058, .0000, .0060), C2(.0215, .0046, .0285, .0052)), .007, .060, true, new Sinew(0, .1600, -.0010, .0206, 0, .1605, .0110, .0206), new Sinew(.0060, .1545, .0140, .0136, .0040, .1520, .0300, .0088), new Sinew(0, .1560, .0260, .0120, 0, .1520, .0570, .0048), .007, .012, .110, 0);
        static void TheMeerkat(Sculpt m)
        {
            double[] tan = C(.57, .365, .185), pale = C(.80, .63, .41), dark = C(.055, .034, .024), band = C(.24, .128, .058); var field = MeerkatField(); double[] eye = C(.0165, .1655, .0230); double Patch(double[] p) { double x = Math.Abs(p[0]) - eye[0], y = p[1] - eye[1], z = p[2] - eye[2]; return .0094 - Math.Sqrt(x * x * .4 + y * y * 1.2 + z * z * .8); }
            double[] Coat(double[] p, double[] n) => p[1] < .0066 ? band : Mix(p[1] < .110 ? Mix(tan, band, .85 * Ease(.05, .55, Math.Sin(p[1] * 300)) * Ease(-.1, .35, -n[2])) : tan, pale, p[1] > .140 ? Ease(-.1, .6, -n[1] + .5 * Ease(.020, .036, p[2])) : Ease(.10, .60, n[2]));
            Flesh(m, field, C(-.038, -.0030, -.040), C(.038, .188, .070), .0066, (p, n) => Patch(p) > 0 ? dark : Coat(p, n), (p, n) => Open(field, p, n, .012, .76), Patch); for (int k = 0; k < 190; k++) { double y = .014 + .126 * ((k * .7548777 + .3) % 1), w = 2 * Math.PI * ((k * .5698403) % 1); var p = Skin(field, C(0, y, 0), C(Math.Cos(w), 0, Math.Sin(w))); var o = Slope(field, p); var d = C(.3 * (Sculpt.Dice(k, 1451) - .5), -1, 0); double on = Rounding.Dot(d, o); Lock(m, Plus(p, o, -.0015), Sculpt.Unit(Plus(d, o, .07 - on)), o, .0140 + .004 * Sculpt.Dice(k, 1452), .0024, Lit(Coat(p, o), .85 + .25 * Sculpt.Dice(k, 1453)), 1, .08); }
            Peepers(m, field, C(.0130, .1655, .0210), C(.85, .15, .65), .0044, C(.30, .16, .05), .55, dark, .55); Ball(m, 0, .1530, .0610, .0042, .0034, .0030, dark); Smile(m, field, .1478, .0540, .020, .0010, .0005, C(.26, .14, .08)); Dish(m, C(.0190, .1650, -.0020), C(1, .55, -.20), C(.5, .1, 1), .0085, .0070, .0026, dark, C(.12, .075, .055)); Whiskers(m, .0060, .1500, .0540, .020, dark);
            foreach (int s in new[] { -1, 1 }) { for (int k = -1; k <= 1; k++) m.Stick(new[] { C((.0140 + .0026 * k) * s, .0820, .0315), C((.0135 + .0030 * k) * s, .0740, .0360) }, new[] { .0021, .0006 }, dark, t => 1, 4); Toes(m, C(.0215 * s, 0, .0325), .0084, .0019, band, dark); }
            Trail(m, new[,] { { -.014, .024, .0125 }, { -.040, .013, .0088 }, { -.075, .010, .0070 }, { -.108, .010, .0062 }, { -.128, .011, .0040 } }, (u, w) => u > 2.9 ? dark : Mix(tan, band, .5 * Sculpt.Dice(Math.Round(u * 6), 4)), 9, 3);
        }

        // ---- the ground squirrel of the sands, low on its legs, a white line on each side
        internal static Func<double, double, double, double> SandSquirrelField() => Critter(Along(new[,] { { -.0340, .000, .0115, .0115, .0118 }, { -.0250, .000, .0174, .0168, .0170 }, { -.0040, .000, .0186, .0181, .0183 }, { .0200, .004, .0164, .0162, .0166 }, { .0330, .009, .0124, .0124, .0124 } }), Sinews(C2(.0095, -.0040, .0225, .0076), C2(.0124, -.0160, .0250, .0047), C2(.0120, -.0242, .0260, .0037), C2(.0120, -.0252, .0310, .0033)), Sinews(C2(.0105, -.0030, -.0200, .0112), C2(.0148, -.0130, -.0110, .0070), C2(.0138, -.0246, -.0220, .0038), C2(.0142, -.0254, -.0080, .0032)), .006, .004, false, new Sinew(0, .0135, .0380, .0127, 0, .0130, .0460, .0121), new Sinew(.0045, .0090, .0460, .0080, .0030, .0080, .0570, .0053), new Sinew(0, .0106, .0540, .0068, 0, .0088, .0655, .0031), .005, .008, .014, -.0284);
        static void GroundSquirrel(Sculpt m)
        {
            double[] fur = C(.385, .225, .110), pale = C(.81, .72, .58), dark = C(.235, .130, .062); var field = SandSquirrelField(); Flesh(m, field, C(-.025, -.0310, -.050), C(.025, .030, .072), .0043, (p, n) => p[1] < -.0240 ? dark : Mix(Mix(fur, dark, .35 * Ease(.5, 1, n[1])), pale, Ease(.05, .55, -n[1])), (p, n) => Open(field, p, n, .008, .76));
            Shag(m, field, -.034, .000, .030, .008, .0, 1.52, 110, .0085, .0017, p => Mix(fur, Sculpt.Dice(p[0] * 410, p[2] * 390) > .5 ? C(.55, .37, .20) : dark, .45), 1471, 1.0, .06); foreach (int s in new[] { -1, 1 }) { Along(m, field, .001, -.0280, 1.12 * s, .006, .0280, 1.02 * s, .00170, C(.90, .86, .77), .0009, 9); Toes(m, C(.0120 * s, -.0284, .0340), .0052, .0012, dark, C(.06, .04, .03)); Toes(m, C(.0143 * s, -.0284, -.0045), .0056, .0013, dark, C(.06, .04, .03)); }
            Peepers(m, field, C(.0080, .0165, .0470), C(1, .22, .42), .0036, null, 0, pale, .70); Ball(m, 0, .0094, .0680, .0022, .0018, .0016, C(.10, .05, .04)); Smile(m, field, .0058, .0635, .010, .0006, .0003, C(.22, .11, .06)); Dish(m, C(.0092, .0225, .0345), C(.60, 1, -.20), C(.5, 0, 1), .0062, .0046, .0018, dark, C(.45, .28, .17)); Whiskers(m, .0035, .0075, .0620, .014, dark);
        }

        // ---- the porcupine under its quills (Core/Critters)
        internal static Func<double, double, double, double> PorcupineField() => Critter(Along(new[,] { { -.0600, .069, .0290, .0280, .0300 }, { -.0440, .072, .0410, .0380, .0390 }, { -.0160, .072, .0450, .0425, .0430 }, { .0260, .068, .0415, .0390, .0410 }, { .0500, .064, .0335, .0320, .0335 } }), Sinews(C2(.0210, .0560, .0400, .0210), C2(.0295, .0300, .0410, .0132), C2(.0300, .0110, .0420, .0104), C2(.0300, .0082, .0510, .0092)), Sinews(C2(.0230, .0560, -.0400, .0250), C2(.0310, .0300, -.0370, .0156), C2(.0310, .0115, -.0420, .0112), C2(.0312, .0086, -.0310, .0102)), .012, 0, false, new Sinew(0, .0650, .0660, .0275, 0, .0640, .0850, .0245), new Sinew(.0090, .0560, .0840, .0178, .0060, .0530, .1080, .0126), new Sinew(0, .0595, .1000, .0170, 0, .0555, .1210, .0098), .010, .014, .016, 0);
        static void PorcupineBody(Sculpt m)
        {
            double[] ink = C(.045, .034, .028), brown = C(.105, .074, .054), white = C(.84, .81, .74), claw = C(.46, .38, .28); var field = PorcupineField(); Flesh(m, field, C(-.054, -.0030, -.098), C(.054, .124, .136), .0082, (p, n) => p[1] < .012 ? brown : Mix(Mix(ink, brown, Ease(.2, .8, -n[1])), brown, .8 * Ease(.090, .115, p[2])), (p, n) => Open(field, p, n, .018, .76));
            Shag(m, field, -.056, .072, .056, .066, -.40, .60, 130, .0200, .0022, p => Lit(brown, .55 + .6 * Sculpt.Dice(p[0] * 190, p[2] * 170)), 1401, .9, .12); Rump(m, field, C(0, .074, -.030), 1.1, .9, 110, .0300, .0021, p => Sculpt.Dice(p[0] * 250, p[1] * 230) > .55 ? white : Lit(brown, .6), 1407); Peepers(m, field, C(.0150, .0700, .0880), C(1, .30, .45), .0046, null, 0, brown, .70); Ball(m, 0, .0580, .1290, .0074, .0056, .0046, C(.030, .022, .020)); foreach (int s in new[] { -1, 1 }) Ball(m, .0036 * s, .0570, .1326, .0015, .0013, .0011, C(.004, .004, .004)); Smile(m, field, .0465, .1190, .024, .0014, .0008, C(.16, .10, .08)); Dish(m, C(.0215, .0790, .0680), C(.90, .80, -.30), C(.6, .1, 1), .0125, .0088, .0032, brown, C(.18, .13, .10)); Whiskers(m, .0080, .0520, .1200, .034, white, 4);
            foreach (int s in new[] { -1, 1 }) { Toes(m, C(.0300 * s, 0, .0600), .0130, .0030, brown, claw); Toes(m, C(.0312 * s, 0, -.0215), .0140, .0032, brown, claw); }
            for (int k = 0; k < 60; k++) { double t = Sculpt.Dice(k, 1403), x = (Sculpt.Dice(k, 1404) - .5) * 2; Lock(m, C(x * .020, .086 + .006 * t - .008 * x * x, .084 - .044 * t), Sculpt.Unit(C(x * .55, 1.0, -1.15 - .3 * t)), C(x * .4, .6, 1), .050 + .016 * Sculpt.Dice(k, 1405), .0018, k % 3 == 0 ? brown : white, 1.05, .16, true); }       // the crest on its neck
        }

        // ---- seals: a thick smooth hide with spots, the head on its short neck, whiskers, great dark eyes
        internal static Func<double, double, double, double> SealField() => Critter(Along(new[,] { { -.1660, .048, .0290, .0260, .0260 }, { -.1360, .052, .0450, .0385, .0390 }, { -.0760, .060, .0660, .0505, .0530 }, { .0120, .066, .0785, .0560, .0625 }, { .0860, .073, .0690, .0540, .0640 }, { .1240, .083, .0560, .0490, .0590 } }), Sinews(C2(0, .0880, .1100, .0520), C2(0, .0980, .1500, .0480)), null, .030, .060, false, new Sinew(0, .1030, .1580, .0480, 0, .1020, .1840, .0450), new Sinew(.0170, .0920, .1840, .0330, .0120, .0850, .2250, .0215), new Sinew(0, .0970, .2060, .0310, 0, .0930, .2380, .0130), .016, .020, .060, -9);
        static void SealOf(Sculpt m, double[] back, double[] belly, double[] mark, bool fins, int seed)
        {
            double[] ink = C(.050, .054, .060); var field = SealField(); Flesh(m, field, C(-.084, -.006, -.204), C(.084, .160, .262), .0120, (p, n) => Mix(back, belly, Ease(.10, .75, -n[1] + .35 * Ease(.200, .240, p[2]))), (p, n) => Open(field, p, n, .026, .80));
            for (int k = 0; k < 34; k++) { double z = -.140 + .290 * ((k * .7548777 + .3) % 1), w = -.10 + (Math.PI + .20) * ((k * .5698403 + .7) % 1); Splash(m, field, Skin(field, C(0, .062 + .10 * Math.Max(0, z), z), C(Math.Cos(w), Math.Sin(w), 0)), .0060 + .0060 * Sculpt.Dice(k, seed), 1.5, mark, .0012, seed + k, 9); }
            Peepers(m, field, C(.0240, .1120, .2020), C(.85, .30, .75), .0112, null, 0, Mix(back, ink, .45), .70); Ball(m, 0, .0950, .2500, .0100, .0068, .0050, ink); foreach (int s in new[] { -1, 1 }) Ball(m, .0042 * s, .0945, .2545, .0018, .0030, .0012, C(.004, .004, .004)); Smile(m, field, .0790, .2440, .034, .0040, .0013, ink);
            foreach (int s in new[] { -1, 1 })
            {
                for (int k = 0; k < 6; k++) { var p = Skin(field, C(0, .0880 - .0060 * (k / 3), .2280), C(s * (.55 + .25 * (k % 3)), 0, 1)); Spot(m, p, Slope(field, p), .0013, 1, ink); }
                if (fins) Flipper(m, C(.0600 * s, .0420, .0800), C(.1060 * s, .0140, .0500), C(.45 * s, 0, 1), .0230, .0080, Mix(back, ink, .3), Mix(back, ink, .6), ink); Flipper(m, C(.0140 * s, .0460, -.168), C(.0480 * s, .0420, -.226), C(1, 0, .45 * s), .0190, .0075, Mix(back, ink, .3), Mix(back, ink, .6), ink);
            }
            Whiskers(m, .0170, .0850, .2400, .044, C(.86, .84, .78), 4);
        }

        // ---- the hyrax: no tail, a pale spot on its back
        internal static Func<double, double, double, double> HyraxField() => Critter(Along(new[,] { { -.0660, .044, .0280, .0260, .0260 }, { -.0500, .046, .0415, .0375, .0360 }, { -.0180, .049, .0452, .0415, .0390 }, { .0280, .053, .0420, .0400, .0390 }, { .0560, .061, .0340, .0340, .0350 } }), Sinews(C2(.0260, .0380, .0440, .0200), C2(.0300, .0180, .0480, .0132), C2(.0300, .0092, .0500, .0108), C2(.0302, .0076, .0600, .0094)), Sinews(C2(.0260, .0360, -.0460, .0230), C2(.0310, .0180, -.0420, .0148), C2(.0310, .0092, -.0470, .0114), C2(.0312, .0078, -.0360, .0100)), .010, 0, false, new Sinew(0, .0720, .0720, .0295, 0, .0715, .0900, .0270), new Sinew(.0130, .0640, .0900, .0195, .0080, .0600, .1130, .0140), new Sinew(0, .0675, .1040, .0180, 0, .0635, .1260, .0098), .011, .016, .030, 0);
        static void HyraxBody(Sculpt m)
        {
            double[] fur = C(.255, .175, .105), pale = C(.50, .375, .245), dark = C(.110, .070, .042), foot = C(.085, .055, .036); double[] Hair(double[] p) => Mix(fur, Sculpt.Dice(p[0] * 220, p[1] * 170 + p[2] * 200) > .5 ? C(.42, .31, .185) : dark, .42); var field = HyraxField();
            Flesh(m, field, C(-.056, -.0030, -.098), C(.056, .108, .142), .0082, (p, n) => p[1] < .014 ? foot : Mix(Mix(fur, dark, .8 * Ease(.090, .112, p[2]) * Ease(-.1, .5, n[1])), pale, Ease(.05, .70, -n[1])), (p, n) => Open(field, p, n, .018, .74));
            Shag(m, field, -.060, .046, .052, .060, -.40, 1.52, 260, .0190, .0030, Hair, 1441, 1.0, .09); Rump(m, field, C(0, .046, -.030), 1.1, .9, 80, .0190, .0030, Hair, 1445); Shag(m, field, -.022, .048, -.002, .052, 1.32, 1.57, 34, .0150, .0032, p => Lit(C(.62, .46, .22), .9 + .2 * Sculpt.Dice(p[0] * 220, p[2] * 200)), 1447, 1.2, .05);
            Peepers(m, field, C(.0190, .0790, .0990), C(1, .28, .50), .0062, null, 0, pale, .70); Ball(m, 0, .0655, .1345, .0072, .0052, .0040, C(.040, .028, .024)); foreach (int s in new[] { -1, 1 }) Ball(m, .0036 * s, .0645, .1378, .0014, .0012, .0010, C(.004, .004, .004)); Smile(m, field, .0550, .1220, .024, .0014, .0008, C(.060, .036, .025)); Dish(m, C(.0225, .0920, .0720), C(.60, 1, -.20), C(.5, .1, 1), .0135, .0108, .0040, fur, C(.42, .28, .20)); Whiskers(m, .0090, .0600, .1250, .038, dark);
            foreach (int s in new[] { -1, 1 }) { Toes(m, C(.0302 * s, 0, .0690), .0140, .0034, foot, null); Toes(m, C(.0312 * s, 0, -.0265), .0140, .0034, foot, null); }
        }

        // ---- the elephant shrew: a long nose that is never still, long hind feet
        internal static Func<double, double, double, double> SengiField() => Critter(Along(new[,] { { -.0230, .0250, .0082, .0084, .0084 }, { -.0165, .0250, .0132, .0136, .0132 }, { -.0020, .0252, .0134, .0132, .0132 }, { .0140, .0272, .0108, .0108, .0108 }, { .0200, .0290, .0084, .0084, .0084 } }), Sinews(C2(.0055, .0240, .0140, .0050), C2(.0078, .0130, .0155, .0028), C2(.0080, .0036, .0165, .0023), C2(.0080, .0021, .0195, .0022)), Sinews(C2(.0070, .0240, -.0120, .0088), C2(.0100, .0150, -.0110, .0056), C2(.0100, .0058, -.0195, .0024), C2(.0100, .0019, -.0190, .0018), C2(.0100, .0017, -.0070, .0018)), .004, .004, false, new Sinew(0, .0322, .0240, .0092, 0, .0320, .0290, .0088), new Sinew(.0034, .0288, .0290, .0058, .0020, .0282, .0350, .0036), new Sinew(0, .0296, .0340, .0044, 0, .0270, .0480, .0014), .004, .006, .011, 0);
        static void SengiBody(Sculpt m)
        {
            double[] fur = C(.425, .255, .110), pale = C(.82, .74, .60), dark = C(.24, .135, .066), pink = C(.68, .46, .36); var field = SengiField(); double[] eye = C(.0078, .0345, .0310); double Ring(double[] p) { double x = Math.Abs(p[0]) - eye[0], y = p[1] - eye[1], z = p[2] - eye[2]; return .0052 - Math.Sqrt(x * x * .4 + y * y + z * z * .7); }
            Flesh(m, field, C(-.0180, -.0020, -.034), C(.0180, .0440, .0520), .0031, (p, n) => Ring(p) > 0 ? pale : p[1] < .0040 ? dark : p[2] > .041 ? Mix(fur, dark, .6) : Mix(Mix(fur, dark, .35 * Ease(.5, 1, n[1])), pale, Ease(.05, .55, -n[1])), (p, n) => Open(field, p, n, .006, .76), Ring); Shag(m, field, -.022, .025, .018, .028, -.2, 1.52, 100, .0070, .0014, p => Mix(fur, Sculpt.Dice(p[0] * 610, p[2] * 590) > .5 ? C(.60, .42, .22) : dark, .4), 1511, 1.0, .06); Rump(m, field, C(0, .025, -.009), 1.0, .8, 30, .0070, .0014, p => Mix(fur, dark, .5 * Sculpt.Dice(p[0] * 610, p[1] * 590)), 1515);
            Peepers(m, field, C(.0058, .0345, .0300), C(1, .22, .42), .0032, null, 0, pale, .70); m.Stick(new[] { C(0, .0290, .0380), C(0, .0279, .0430), C(0, .0270, .0490) }, new[] { .0030, .0021, .0013 }, Mix(fur, dark, .6), t => 1, 7); Ball(m, 0, .0270, .0492, .0015, .0013, .0011, C(.05, .03, .03)); Dish(m, C(.0062, .0385, .0220), C(.55, 1, -.15), C(.5, 0, 1), .0140, .0066, .0026, fur, pink); Whiskers(m, .0024, .0278, .0400, .012, dark);
            foreach (int s in new[] { -1, 1 }) { Toes(m, C(.0080 * s, 0, .0208), .0030, .0008, dark, null); Toes(m, C(.0100 * s, 0, -.0055), .0030, .0008, dark, null); } m.Stick(new[] { C(0, .0230, -.0270), C(0, .0170, -.0380), C(0, .0120, -.0540), C(0, .0100, -.0760) }, new[] { .0032, .0021, .0016, .0005 }, C(.17, .100, .055), t => 1, 6);
        }

        // ---- the honey badger: black below, silver above; its legs are models of their own
        internal static Func<double, double, double, double> RatelField()
        {
            var trunk = Along(new[,] { { -.0980, .125, .0330, .0300, .0320 }, { -.0760, .125, .0440, .0390, .0405 }, { -.0320, .126, .0490, .0420, .0435 }, { .0340, .127, .0475, .0420, .0435 }, { .0760, .129, .0395, .0370, .0385 }, { .1000, .131, .0325, .0320, .0330 } }); Sinew ham = new Sinew(.0240, .1200, -.0760, .0320, .0330, .1000, -.0760, .0235), blade = new Sinew(.0220, .1220, .0680, .0310, .0315, .1000, .0700, .0225);
            var body = Critter((x, y, z) => Melted(trunk(x, y, z), (z < 0 ? ham : blade).Far(x, y, z), .016), null, null, .01, 9, false, new Sinew(0, .1330, .1080, .0310, 0, .1320, .1280, .0290), new Sinew(.0120, .1230, .1260, .0210, .0080, .1180, .1540, .0165), new Sinew(0, .1270, .1440, .0200, 0, .1220, .1740, .0115), .012, .020, .040, -9); return body;
        }
        static void HoneyBadger(Sculpt m)
        {
            double[] ink = C(.024, .021, .020), silver = C(.66, .65, .59), white = C(.84, .83, .77); var field = RatelField(); double Mantle(double[] p) => p[1] - (.1420 + .0010 * Math.Sin(p[2] * 160)) + .055 * Math.Max(0, p[2] - .140) - .16 * Math.Max(0, p[2] - .150) - .10 * Math.Max(0, -.085 - p[2]);
            double[] Coat(double[] p) { double e = Mantle(p); return e > 0 ? Mix(white, silver, Ease(.002, .012, e)) : ink; } Flesh(m, field, C(-.066, .066, -.142), C(.066, .176, .194), .0090, (p, n) => Coat(p), (p, n) => Open(field, p, n, .020, .78), Mantle);
            Shag(m, field, -.092, .126, .090, .131, -.75, .26, 120, .0200, .0032, p => Lit(ink, 1 + 1.6 * Sculpt.Dice(p[0] * 190, p[2] * 170)), 1431, 1.0, .08); Shag(m, field, -.096, .128, .100, .134, .46, 1.52, 170, .0210, .0032, p => Mantle(p) > 0 ? Lit(Coat(p), .86 + .2 * Sculpt.Dice(p[0] * 190, p[2] * 170)) : ink, 1435, 1.0, .08); Rump(m, field, C(0, .128, -.070), 1.0, .9, 60, .0200, .0032, p => Mantle(p) > 0 ? silver : Lit(ink, 1 + 1.6 * Sculpt.Dice(p[0] * 190, p[1] * 170)), 1439);
            Peepers(m, field, C(.0190, .1350, .1420), C(1, .28, .55), .0046, null, 0, ink, .70); Ball(m, 0, .1235, .1830, .0082, .0062, .0050, C(.045, .036, .034)); foreach (int s in new[] { -1, 1 }) { Ball(m, .0040 * s, .1225, .1870, .0017, .0014, .0012, C(.004, .004, .004)); Ball(m, .0290 * s, .1330, .1120, .0040, .0075, .0065, ink); } Smile(m, field, .1110, .1700, .030, .0016, .0009, C(.13, .095, .085)); Whiskers(m, .0100, .1170, .1740, .026, C(.30, .28, .26));
            var tail = new Hide(new[,] { { -.092, .134, .0140, .0140, .0140 }, { -.120, .144, .0125, .0125, .0125 }, { -.144, .158, .0050, .0050, .0050 } }); tail.Draw(m, 9, 2, (u, w) => ink); Bush(m, tail, .2, 1.9, 64, .0260, .0034, 1.4, 0, u => ink, 1433);
        }

        // ---- the jackal that comes to the porcupine: a black saddle flecked with silver; its legs are models of their own
        internal static Func<double, double, double, double> JackalField()
        {
            var trunk = Along(new[,] { { -.0880, .163, .0260, .0280, .0290 }, { -.0660, .162, .0315, .0345, .0355 }, { -.0300, .160, .0340, .0370, .0385 }, { .0300, .160, .0345, .0390, .0430 }, { .0660, .168, .0295, .0350, .0410 }, { .0880, .180, .0240, .0280, .0310 } }); Sinew ham = new Sinew(.0140, .1620, -.0720, .0270, .0220, .1360, -.0740, .0190), blade = new Sinew(.0130, .1640, .0640, .0260, .0210, .1350, .0700, .0175); var neck = Sinews(C2(0, .1780, .0780, .0290), C2(0, .1930, .0960, .0250), C2(0, .2020, .1100, .0235)); var head = DogHead(.2060, .1280, .90, .80);
            return (x, y, z) => { x = Math.Abs(x); double d = Melted(trunk(x, y, z), (z < 0 ? ham : blade).Far(x, y, z), .014); if (z > .030) d = Melted(d, Far(neck, x, y, z, .008), .020); return z > .060 ? Melted(d, head(x, y, z), .012) : d; };
        }
        static void PorcupineJackal(Sculpt m)
        {
            double[] tan = C(.56, .325, .115), pale = C(.80, .66, .46), black = C(.045, .038, .034), silver = C(.42, .40, .36); var field = JackalField(); double Saddle(double[] p) => p[1] - (.1640 + 1.25 * Math.Max(0, p[2] - .048)) - .0025 * Math.Sin(p[2] * 210) - .10 * Math.Max(0, -.070 - p[2]);
            double[] Coat(double[] p, double[] n) => p[2] > .096 && p[1] > .176 ? Mask(p, n, .2060, .1280, .90, Lit(tan, .80), tan, pale) : Mix(tan, pale, Ease(.25, .85, -n[1])); Flesh(m, field, C(-.046, .108, -.120), C(.046, .206, .126), .0088, (p, n) => Saddle(p) > 0 ? black : Coat(p, n), (p, n) => Open(field, p, n, .018, .76), Saddle); Flesh(m, field, C(-.046, .156, .056), C(.046, .250, .234), .0064, (p, n) => Saddle(p) > 0 ? black : Coat(p, n), (p, n) => Open(field, p, n, .012, .80), Saddle);
            Shag(m, field, -.086, .163, .080, .176, -.20, 1.52, 230, .0190, .0026, p => Saddle(p) > 0 ? Sculpt.Dice(p[0] * 210, p[2] * 190) > .55 ? silver : black : Lit(Coat(p, Slope(field, p)), .84 + .24 * Sculpt.Dice(p[0] * 210, p[2] * 190)), 1421, 1.0, .08); Rump(m, field, C(0, .162, -.064), .9, .9, 50, .0190, .0028, p => Lit(Mix(tan, pale, .4), .84 + .24 * Sculpt.Dice(p[0] * 210, p[1] * 190)), 1427);
            DogFace(m, field, .2060, .1280, .90, .80, .0060, black, C(.46, .26, .06), .84); Ears(m, C(.0190, .2270, .1130), C(.28, 1, -.05), C(.30, .05, 1), .0500, .0180, tan, C(.74, .58, .42)); Whiskers(m, .0090, .1840, .1960, .024, black);
            var tail = new Hide(new[,] { { -.080, .176, .0150, .0150, .0150 }, { -.112, .162, .0150, .0150, .0150 }, { -.146, .140, .0160, .0160, .0160 }, { -.170, .120, .0110, .0110, .0110 }, { -.180, .110, .0040, .0040, .0040 } }); double[] Down(double u) => u > 2.7 ? black : Mix(C(.30, .17, .075), black, .4 * Sculpt.Dice(u * 11, 3)); tail.Draw(m, 10, 2, (u, w) => Down(u)); Bush(m, tail, .2, 3.7, 150, .0260, .0036, 1.6, .06, Down, 1423);
        }
    }
}
