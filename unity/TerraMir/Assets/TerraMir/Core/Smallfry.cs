// Step U1165 (Core/Flesh): the small beasts of the woods and banks near the village, of one skin each: the squirrel, the hedgehog, the otter and the beaver. Before: barrels with a ball for a haunch and paws that
// lay beside them.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // four toes with claws before a paw that is part of the skin; at: the middle of its front, on the ground; wide: from the first toe to the last
        static void Toes(Sculpt m, double[] at, double wide, double r, double[] c, double[] claw)
        {
            for (int k = 0; k < 4; k++)
            {
                double e = (k - 1.5) / 3, x = at[0] + e * wide, z = at[2] - Math.Abs(e) * r * 1.6; Orb(m, C(x, at[1] + r * .85, z), r, r * .85, r * 1.5, y => c, 6, 4);
                if (claw != null) m.Stick(new[] { C(x, at[1] + r * .95, z + r * 1.15), C(x + e * r * .4, at[1] + r * .75, z + r * 2.0), C(x + e * r * .6, at[1] + r * .12, z + r * 2.7) }, new[] { r * .32, r * .28, r * .08 }, claw, t => 1, 3);
            }
        }

        // ---- the squirrel: it crouches on its haunches, its tail along its back and over
        internal static Func<double, double, double, double> SquirrelField()
        {
            var trunk = Along(new[,] { { -.060, .041, .026, .025, .028 }, { -.040, .047, .0350, .035, .038 }, { -.012, .055, .0340, .035, .039 }, { .016, .067, .0280, .030, .033 }, { .036, .080, .0215, .022, .025 } });
            Sinew ham = new Sinew(.0190, .0420, -.0340, .0270, .0290, .0270, -.0060, .0165), shank = new Sinew(.0295, .0250, -.0060, .0135, .0310, .0110, -.0330, .0085), sole = new Sinew(.0312, .0078, -.0330, .0082, .0325, .0062, .0040, .0074), neck = new Sinew(0, .0800, .0360, .0215, 0, .0940, .0520, .0220);
            Sinew skull = new Sinew(0, .1005, .0540, .0262, 0, .0985, .0720, .0236), cheek = new Sinew(.0110, .0925, .0720, .0165, .0070, .0890, .0880, .0118), nose = new Sinew(0, .0905, .0860, .0128, 0, .0862, .1005, .0072); var arm = Sinews(C2(.0140, .0680, .0270, .0160), C2(.0205, .0470, .0290, .0108), C2(.0200, .0230, .0450, .0074), C2(.0192, .0078, .0510, .0070), C2(.0192, .0062, .0570, .0066));
            return (x, y, z) =>
            {
                x = Math.Abs(x); double d = trunk(x, y, z); if (z < .030) d = Melted(d, Melted(ham.Far(x, y, z), shank.Far(x, y, z), .004), .012); d = Melted(d, sole.Far(x, y, z), .005); if (z > -.010) d = Melted(d, Far(arm, x, y, z, .004), .009); if (z < .010) return Math.Max(d, -y);
                double h = Melted(skull.Far(x, y, z), Melted(cheek.Far(x, y, z), nose.Far(x, y, z), .008), .014); return Math.Max(Melted(Melted(d, neck.Far(x, y, z), .016), h, .012), -y);
            };
        }
        // white under the chin and down the breast to the belly
        static double SquirrelBib(double[] p) { double z = p[2], top = z > .046 ? .0885 - .020 * Ease(.100, .060, z) * Ease(.046, .070, z) : .0400 + .0330 * Ease(-.030, .046, z); return Math.Min(.0145 - .0050 * Ease(.010, -.030, z) + .010 * Ease(.050, .075, z) - .0060 * Ease(.056, .044, p[1]) * Ease(.010, .020, z) - Math.Abs(p[0]), Math.Min(top - p[1], z + .038)); }
        static void Squirrel(Sculpt m)
        {
            var field = SquirrelField(); double[] eye = C(.0240, .1040, .0775); double Ring(double[] p) { double x = Math.Abs(p[0]) - eye[0], y = p[1] - eye[1], z = p[2] - eye[2]; return .0098 - Math.Sqrt(x * x * .4 + y * y + z * z * .8); }
            Flesh(m, field, C(-.050, -.0030, -.094), C(.050, .134, .112), .0065, (p, n) => Ring(p) > 0 ? C(.88, .68, .46) : SquirrelBib(p) > 0 ? CHIN : Mix(Mix(FLAME, C(.60, .185, .040), .5 * Ease(.2, .9, n[1])), EMBER, Ease(.020, .008, p[1])), (p, n) => Open(field, p, n, .014, .72) * (.84 + .16 * Ease(0, .014, p[1])), p => Math.Max(Ring(p), SquirrelBib(p)));
            Peepers(m, field, C(.0240, .1040, .0775), C(1, .10, .42), .0074, null, 0, EMBER, .70); Ball(m, 0, .0880, .1070, .0050, .0038, .0034, C(.10, .045, .035)); Whiskers(m, .0110, .0860, .0980, .034, C(.20, .10, .06));
            foreach (int s in new[] { -1, 1 }) { var lip = new double[5][]; for (int k = 0; k < 5; k++) { double t = k / 4.0; lip[k] = Skin(field, C(0, .0835 + .0012 * t, .0930 - .0090 * t), C(s * t, -.25, 1 - t)); } m.Stick(lip, new[] { .0007, .0008, .0008, .0007, .0003 }, C(.16, .065, .045), t => 1, 4); }
            Dish(m, C(.0150, .1190, .0560), C(.30, 1, -.10), C(.42, .05, 1), .0310, .0108, .0050, EMBER, C(.70, .42, .26));
            foreach (int s in new[] { -1, 1 })
            {
                for (int k = 0; k < 7; k++) Lock(m, C((.0232 + .0009 * (k - 3)) * s, .1440, .0525), Sculpt.Unit(C(s * (.25 + .10 * (k - 3)), 1, -.35 + .09 * k)), C(s * .5, 0, 1), .021 - .0015 * Math.Abs(k - 3), .0026, EMBER, .95, 0, true);
                Toes(m, C(.0192 * s, 0, .0615), .0110, .0025, EMBER, C(.06, .035, .025)); Toes(m, C(.0325 * s, 0, .0105), .0125, .0028, EMBER, C(.06, .035, .025));
            }
            for (int k = 0; k < 14; k++) { double x = (k - 6.5) * .0017; var p = Skin(field, C(x, .0680 - Math.Abs(x) * .3, .030), C(x * 20, -.1, 1)); var o = Slope(field, p); Lock(m, Plus(p, o, -.0010), Sculpt.Unit(C(x * 12, -1, .10)), o, .0170, .0034, CHIN, .94 + .08 * (k % 3), .04, true); }
            SquirrelTail(m);
        }

        // ---- the hedgehog: a pointed face, ears in its fur, a skirt of coarse hair under the spines
        internal static Func<double, double, double, double> HedgehogField()
        {
            var trunk = Along(new[,] { { -.070, .042, .030, .025, .024 }, { -.052, .044, .0480, .037, .034 }, { -.020, .046, .0575, .043, .0375 }, { .012, .046, .0580, .043, .0375 }, { .042, .046, .0480, .037, .035 }, { .062, .045, .0360, .029, .031 } });
            Sinew skull = new Sinew(0, .0455, .0660, .0275, 0, .0435, .0850, .0205), cheek = new Sinew(.0110, .0380, .0720, .0175, .0060, .0375, .0920, .0120), snout = new Sinew(0, .0420, .0880, .0150, 0, .0425, .1230, .0056), chin = new Sinew(0, .0350, .0860, .0100, 0, .0370, .1100, .0046);
            var fore = Sinews(C2(.0270, .0320, .0440, .0170), C2(.0350, .0150, .0480, .0112), C2(.0360, .0082, .0500, .0092), C2(.0365, .0068, .0600, .0080)); var hind = Sinews(C2(.0290, .0320, -.0400, .0190), C2(.0370, .0150, -.0420, .0120), C2(.0385, .0082, -.0420, .0094), C2(.0395, .0066, -.0270, .0080));
            return (x, y, z) => { x = Math.Abs(x); double d = Melted(trunk(x, y, z), Far(z > 0 ? fore : hind, x, y, z, .004), .008); if (z > .030) d = Melted(d, Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .008), Melted(snout.Far(x, y, z), chin.Far(x, y, z), .005), .010), .012); return Math.Max(d, -y); };
        }
        static void Hedgehog(Sculpt m)
        {
            double[] dark = C(.075, .045, .028), straw = C(.66, .52, .33), face = C(.50, .33, .175), light = C(.72, .57, .38), foot = C(.34, .22, .13), claw = C(.10, .07, .05); var field = HedgehogField();
            // dark under the spines; the face pale, a darker stripe from the eyes to the nose
            double Quills(double[] p) => Math.Min(p[1] - .0400 + .0120 * Ease(-.040, -.075, p[2]) + .25 * Math.Min(0, .030 - p[2]), .0700 - .22 * Math.Max(0, .062 - p[1]) - p[2]);
            Flesh(m, field, C(-.066, -.0030, -.104), C(.066, .096, .136), .0080, (p, n) => Quills(p) > 0 ? dark : Mix(Mix(Mix(light, face, Ease(-.2, .8, n[1])), C(.23, .14, .08), .75 * Ease(.080, .112, p[2]) * Ease(-.2, .5, n[1])), foot, Ease(.022, .010, p[1])), (p, n) => Open(field, p, n, .016, .74) * (.84 + .16 * Ease(0, .014, p[1])), Quills);
            Ball(m, 0, .0445, .1295, .0070, .0062, .0060, NOSEY); foreach (int s in new[] { -1, 1 }) Ball(m, .0036 * s, .0440, .1345, .0016, .0013, .0012, C(.004, .004, .004)); Peepers(m, field, C(.0150, .0505, .0930), C(1, .35, .55), .0048, null, 0, C(.12, .08, .05), .70); Dish(m, C(.0200, .0600, .0690), C(.55, 1, .05), C(.45, .10, 1), .0165, .0105, .0040, face, C(.30, .18, .11));
            foreach (int s in new[] { -1, 1 })
            {
                var lip = new double[6][]; for (int k = 0; k < 6; k++) { double t = k / 5.0; lip[k] = Skin(field, C(0, .0368 + .0070 * t * t, .1160 - .030 * t), C(s, -.35, .10 * (1 - t))); } m.Stick(lip, new[] { .0005, .0008, .0008, .0008, .0007, .0003 }, C(.10, .055, .035), t => 1, 4);
                Toes(m, C(.0365 * s, 0, .0660), .0130, .0030, foot, claw); Toes(m, C(.0398 * s, 0, -.0210), .0130, .0030, foot, claw);
                for (int k = 0; k < 34; k++) { double z = -.068 + .128 * k / 33; var p = Skin(field, C(0, .0390, z), C(s, -.10, z < -.05 ? (z + .05) * 40 : 0)); var o = Slope(field, p); Lock(m, Plus(p, o, -.002), Sculpt.Unit(C(o[0] * .25, -1, -.45)), o, .017 + .006 * Sculpt.Dice(k, 206), .0042, Mix(face, light, Sculpt.Dice(k, 207)), .9 + .2 * Sculpt.Dice(k, 208), 0); }
            }
            for (int k = 0; k < 40; k++) { double w = k * 2.39996, a = 1.5 * Math.Sqrt((k + .5) / 40); if (Math.Sin(w) * a < -.55) continue; var p = Skin(field, C(0, .044, -.046), C(Math.Cos(w) * a * 1.4, Math.Sin(w) * a, -1)); var o = Slope(field, p); Spine(m, Plus(p, o, -.002), Sculpt.Unit(C(o[0] + .30 * (Sculpt.Dice(k, 5121) - .5), o[1] * .8 - .10, o[2] - .5)), .0195 + .0050 * Sculpt.Dice(k, 5122), .0021, dark, straw, C(.16, .10, .06)); }
            Quillcoat(m, dark, straw);
        }

        // ---- the otter: long and low, a broad flat head, webbed feet, a tail as thick as its rump
        internal static Func<double, double, double, double> OtterField()
        {
            var trunk = Along(new[,] { { -.090, -.002, .026, .021, .021 }, { -.062, .000, .0365, .030, .031 }, { -.026, .001, .0410, .0345, .0355 }, { .018, .002, .0390, .0335, .0335 }, { .054, .007, .0345, .0300, .0300 }, { .082, .012, .0310, .0265, .0270 } }); var tail = Sinews(C2(0, -.002, -.080, .0215), C2(0, -.005, -.118, .0145), C2(0, -.005, -.158, .0090), C2(0, -.001, -.192, .0042));
            Sinew skull = new Sinew(0, .0160, .0900, .0290, 0, .0150, .1080, .0270), cheek = new Sinew(.0150, .0110, .1040, .0205, .0110, .0050, .1270, .0140), muzzle = new Sinew(0, .0090, .1240, .0165, 0, .0055, .1360, .0105); var fore = Sinews(C2(.0200, -.0080, .0500, .0180), C2(.0320, -.0260, .0460, .0118), C2(.0360, -.0330, .0500, .0082), C2(.0370, -.0345, .0600, .0070)); var hind = Sinews(C2(.0200, -.0060, -.0600, .0210), C2(.0330, -.0250, -.0560, .0140), C2(.0370, -.0330, -.0620, .0085), C2(.0390, -.0345, -.0480, .0072));
            return (x, y, z) => { x = Math.Abs(x); double d = Melted(trunk(x, y, z), Far(z > 0 ? fore : hind, x, y, z, .004), .010); if (z < -.050) d = Melted(d, Far(tail, x, y, z, .006), .016); if (z > .050) d = Melted(d, Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .012), muzzle.Far(x, y, z), .008), .016); return Math.Max(d, -(y + .0410)); };
        }
        static void Otter(Sculpt m)
        {
            double[] fur = C(.125, .066, .034), wet = C(.075, .038, .020), bib = C(.50, .37, .24); var field = OtterField(); double Pale(double[] p) { double z = p[2], top = z > .080 ? .0080 - .0050 * Ease(.105, .080, z) : -.0040 - .0150 * Ease(.080, .000, z); return Math.Min(top - p[1], z + .030); }
            Flesh(m, field, C(-.054, -.0440, -.202), C(.054, .050, .152), .0062, (p, n) => p[1] < -.0260 && Math.Abs(p[0]) > .022 ? wet : Mix(Mix(fur, wet, Ease(.3, .95, n[1])), bib, .92 * Ease(-.0020, .0045, Pale(p))), (p, n) => Open(field, p, n, .014, .74));
            Shag(m, field, -.076, .000, .070, .008, .05, 1.52, 110, .021, .0030, p => Mix(fur, C(.20, .115, .062), Sculpt.Dice(p[0] * 190, p[2] * 170)), 251, 1.0, .06);
            Ball(m, 0, .0110, .1450, .0088, .0060, .0044, NOSEY); Peepers(m, field, C(.0190, .0270, .1180), C(.80, .55, .60), .0050, null, 0, wet, .70); Dish(m, C(.0270, .0300, .0880), C(1, .75, -.15), C(.35, .10, 1), .0100, .0068, .0030, wet, C(.16, .095, .060)); Whiskers(m, .0120, .0040, .1330, .032, C(.78, .72, .62), 4);
            foreach (int s in new[] { -1, 1 })
            {
                var lip = new double[6][]; for (int k = 0; k < 6; k++) { double t = k / 5.0; lip[k] = Skin(field, C(0, .0010 - .0040 * Math.Sin(t * 2.6), .1330 - .024 * t), C(s * t, -.20, 1 - t)); } m.Stick(lip, new[] { .0005, .0009, .0010, .0010, .0008, .0003 }, C(.045, .024, .016), t => 1, 4);
                Toes(m, C(.0372 * s, -.0410, .0660), .0150, .0032, wet, null); Toes(m, C(.0394 * s, -.0410, -.0410), .0170, .0034, wet, null);
            }
        }

        // ---- the beaver: a round back, broad cheeks, orange teeth and a flat tail
        internal static Func<double, double, double, double> BeaverField()
        {
            var trunk = Along(new[,] { { -.096, .044, .034, .030, .030 }, { -.078, .048, .0560, .045, .042 }, { -.040, .055, .0690, .053, .050 }, { .004, .057, .0670, .051, .051 }, { .044, .061, .0530, .044, .046 }, { .070, .066, .0410, .036, .038 } });
            Sinew skull = new Sinew(0, .0770, .0800, .0390, 0, .0750, .1060, .0350), cheek = new Sinew(.0190, .0670, .1000, .0270, .0110, .0610, .1290, .0205), muzzle = new Sinew(0, .0690, .1240, .0245, 0, .0655, .1430, .0155); var fore = Sinews(C2(.0340, .0420, .0480, .0230), C2(.0440, .0220, .0520, .0140), C2(.0450, .0110, .0540, .0110), C2(.0455, .0085, .0660, .0095)); Sinew ham = new Sinew(.0400, .0470, -.0420, .0340, .0500, .0290, -.0240, .0240), shank = new Sinew(.0500, .0270, -.0260, .0200, .0520, .0130, -.0440, .0130), sole = new Sinew(.0520, .0100, -.0440, .0120, .0555, .0082, -.0060, .0110);
            return (x, y, z) => { x = Math.Abs(x); double d = trunk(x, y, z); if (z > .010) d = Melted(d, Far(fore, x, y, z, .005), .012); else d = Melted(d, Melted(Melted(ham.Far(x, y, z), shank.Far(x, y, z), .005), sole.Far(x, y, z), .005), .014); if (z > .040) d = Melted(d, Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .014), muzzle.Far(x, y, z), .010), .018); return Math.Max(d, -y); };
        }
        static void Beaver(Sculpt m)
        {
            double[] fur = C(.215, .094, .036), deep = C(.120, .050, .020), scale = C(.058, .046, .044), skin = C(.060, .042, .034); var field = BeaverField();
            Flesh(m, field, C(-.084, -.0040, -.132), C(.084, .122, .164), .0086, (p, n) => Mix(Mix(Mix(fur, C(.32, .175, .085), .75 * Ease(.105, .140, p[2])), deep, .75 * Ease(.1, .8, -n[1])), skin, Ease(.020, .012, p[1])), (p, n) => Open(field, p, n, .020, .74) * (.84 + .16 * Ease(0, .016, p[1])));
            Shag(m, field, -.100, .050, .064, .062, -.30, 1.52, 270, .032, .0038, p => Mix(deep, C(.34, .165, .070), Sculpt.Dice(p[0] * 150, p[2] * 130)), 261, 1.0, .12);
            Ball(m, 0, .0745, .1545, .0108, .0078, .0054, NOSEY); foreach (int s in new[] { -1, 1 }) Ball(m, .0058 * s, .0735, .1585, .0022, .0018, .0014, C(.004, .004, .004)); Peepers(m, field, C(.0280, .0890, .1200), C(.90, .35, .55), .0056, null, 0, deep, .70); Dish(m, C(.0290, .1040, .0860), C(.60, 1, -.10), C(.45, .05, 1), .0190, .0118, .0045, deep, C(.26, .15, .09)); Whiskers(m, .0160, .0620, .1420, .030, C(.12, .07, .04));
            foreach (int s in new[] { -1, 1 })
            {
                m.Stick(new[] { C(.0042 * s, .0540, .1500), C(.0042 * s, .0455, .1535), C(.0042 * s, .0385, .1530) }, new[] { .0044, .0042, .0030 }, C(.88, .56, .14), t => 1.05 - .1 * t, 6);
                var lip = new double[6][]; for (int k = 0; k < 6; k++) { double t = k / 5.0; lip[k] = Skin(field, C(0, .0560 - .0050 * Math.Sin(t * 2.4), .1460 - .030 * t), C(s * t, -.15, 1 - t)); } m.Stick(lip, new[] { .0008, .0013, .0014, .0014, .0011, .0004 }, C(.050, .024, .016), t => 1, 4);
                Toes(m, C(.0458 * s, 0, .0740), .0170, .0036, skin, C(.08, .06, .05)); Toes(m, C(.0558 * s, 0, .0030), .0230, .0044, skin, C(.08, .06, .05));
            }
            for (int k = 0; k < 44; k++) { double w = k * 2.39996, a = Math.Sqrt((k + .5) / 44); var p = Skin(field, C(Math.Cos(w) * a * .044, .068 + Math.Sin(w) * a * .030, -.066), C(Math.Cos(w) * a * .3, .30, -1)); var o = Slope(field, p); double hang = o[1] * -.8 - o[2] * .6; Lock(m, Plus(p, o, -.001), Sculpt.Unit(C(o[0] * (.12 - hang), -.8 + o[1] * (.12 - hang), -.6 + o[2] * (.12 - hang))), o, .026, .0044, Mix(deep, C(.34, .165, .070), Sculpt.Dice(k, 5112)), .95 + .15 * Sculpt.Dice(k, 5113), .1); }
            Paddle(m, scale);
        }
    }
}
