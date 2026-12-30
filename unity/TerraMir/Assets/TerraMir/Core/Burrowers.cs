// Step U1166 (Core/Flesh): the banded mongoose, the aardvark, the sea otter and the armadillo, of one skin each. Before: barrels on four sticks, the head a ball put on; the sea otter's face looked out over its
// crown, and the armadillo's plates were blurred rings.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // a mouth from under the nose back along both cheeks; at: the middle of the lip, back: how far it goes, sag: how deep it hangs
        static void Lips(Sculpt m, Func<double, double, double, double> field, double y, double z, double back, double sag, double up, double wide, double[] c)
        {
            foreach (int s in new[] { -1, 1 }) { var lip = new double[7][]; for (int k = 0; k < 7; k++) { double t = k / 6.0; lip[k] = Skin(field, C(0, y - sag * Math.Sin(t * 2.6) + up * t, z - back * t), C(s * (.15 + t), -.20, 1 - t)); } m.Stick(lip, new[] { wide * .8, wide, wide, wide, wide, wide * .8, wide * .3 }, c, t => 1, 4); }
        }

        // ---- the banded mongoose: its rump higher than its shoulders, a pointed face, a tail thick at its root
        internal static Func<double, double, double, double> MongooseField()
        {
            var trunk = Along(new[,] { { -.082, .045, .0150, .0150, .0170 }, { -.062, .049, .0215, .0215, .0235 }, { -.030, .051, .0232, .0232, .0245 }, { .006, .049, .0220, .0210, .0235 }, { .036, .049, .0200, .0195, .0215 }, { .058, .053, .0165, .0170, .0180 } }); var tail = Sinews(C2(0, .048, -.074, .0140), C2(0, .041, -.112, .0090), C2(0, .033, -.150, .0058), C2(0, .029, -.180, .0028));
            Sinew neck = new Sinew(0, .0535, .0540, .0165, 0, .0590, .0780, .0165), skull = new Sinew(0, .0600, .0790, .0172, 0, .0570, .0980, .0140), cheek = new Sinew(.0075, .0545, .0850, .0110, .0040, .0510, .1080, .0082), snout = new Sinew(0, .0540, .0980, .0116, 0, .0490, .1340, .0050);
            var fore = Sinews(C2(.0110, .0420, .0480, .0125), C2(.0172, .0230, .0455, .0080), C2(.0188, .0085, .0490, .0056), C2(.0192, .0052, .0565, .0052)); var hind = Sinews(C2(.0120, .0420, -.0540, .0160), C2(.0190, .0235, -.0470, .0098), C2(.0200, .0115, -.0590, .0060), C2(.0204, .0056, -.0560, .0056), C2(.0208, .0050, -.0455, .0052));
            return (x, y, z) => { x = Math.Abs(x); double d = Melted(trunk(x, y, z), Far(z > 0 ? fore : hind, x, y, z, .004), .008); if (z < -.050) d = Melted(d, Far(tail, x, y, z, .006), .012); if (z > .030) d = Melted(d, Melted(Melted(neck.Far(x, y, z), skull.Far(x, y, z), .006), Melted(cheek.Far(x, y, z), snout.Far(x, y, z), .007), .009), .009); return Math.Max(d, -y); };
        }
        // the bands over its back, each bowed towards the tail; above nought on a dark one
        static double MongooseBands(double[] p) { double z = p[2] + .55 * Math.Max(0, .052 - p[1]), e = (z + .070) / .0182, f = e - Math.Floor(e); return Math.Min(Math.Min(.0044 - Math.Abs(f - .5) * .0182, .034 - z), Math.Min(z + .0700, p[1] - .0440)); }
        static void Mongoose(Sculpt m)
        {
            double[] fur = C(.265, .190, .120), dark = C(.068, .046, .032), light = C(.47, .36, .25), foot = C(.110, .076, .052); var field = MongooseField();
            Flesh(m, field, C(-.034, -.0030, -.190), C(.034, .086, .146), .0057, (p, n) =>
            {
                if (MongooseBands(p) > 0) return dark; double z = p[2]; var c = Mix(fur, light, .55 * Ease(.3, .9, -n[1]) * Ease(.010, .030, p[1])); if (z > -.070 && z < .040 && p[1] > .044) c = Mix(c, light, .45); c = Mix(c, dark, .75 * Ease(-.100, -.170, z)); c = Mix(c, C(.150, .098, .062), .8 * Ease(.090, .120, z)); return Mix(c, foot, Ease(.026, .012, p[1]) * Ease(-.090, -.075, z) * Ease(.085, .070, z));
            }, (p, n) => Open(field, p, n, .013, .74) * (.84 + .16 * Ease(0, .012, p[1])), MongooseBands);
            Ball(m, 0, .0505, .1385, .0046, .0038, .0034, NOSEY); foreach (int s in new[] { -1, 1 }) Ball(m, .0022 * s, .0500, .1412, .0010, .0009, .0008, C(.004, .004, .004)); Peepers(m, field, C(.0125, .0645, .1010), C(.90, .35, .55), .0040, C(.42, .20, .045), .52, C(.05, .032, .022), .70); Lips(m, field, .0465, .1310, .0290, .0010, -.0010, .0006, C(.045, .026, .018));
            Dish(m, C(.0140, .0670, .0780), C(1, .55, -.10), C(.35, .05, 1), .0088, .0075, .0030, foot, C(.20, .13, .095)); Whiskers(m, .0060, .0490, .1300, .020, C(.10, .07, .05));
            Shag(m, field, -.070, .046, .046, .046, -.55, .10, 44, .0130, .0015, p => Mix(fur, light, .10 + .30 * Sculpt.Dice(p[0] * 300, p[2] * 270)), 1661, 1.0, .02); Shag(m, field, -.178, .029, -.084, .046, -1.50, 1.50, 90, .0165, .0019, p => Mix(Mix(fur, light, .25 * Sculpt.Dice(p[0] * 300, p[2] * 270)), dark, .8 * Ease(-.092, -.160, p[2])), 1662, 1.0, .06);
            foreach (int s in new[] { -1, 1 }) { Toes(m, C(.0192 * s, 0, .0605), .0082, .0020, foot, C(.05, .035, .026)); Toes(m, C(.0208 * s, 0, -.0415), .0082, .0020, foot, C(.05, .035, .026)); }
        }

        // ---- the aardvark: a round back, heavy hams, a tail like a fifth leg, a long snout cut off straight, ears of a donkey
        internal static Func<double, double, double, double> AardvarkField()
        {
            var trunk = Along(new[,] { { -.150, .128, .046, .044, .048 }, { -.120, .138, .0630, .0600, .0620 }, { -.070, .146, .0730, .0730, .0710 }, { -.010, .144, .0730, .0710, .0710 }, { .050, .138, .0650, .0620, .0650 }, { .100, .136, .0510, .0490, .0540 }, { .135, .138, .0400, .0400, .0430 } }); var tail = Sinews(C2(0, .128, -.135, .0430), C2(0, .104, -.190, .0255), C2(0, .072, -.245, .0145), C2(0, .043, -.300, .0055));
            Sinew neck = new Sinew(0, .1400, .1100, .0450, 0, .1430, .1650, .0365), skull = new Sinew(0, .1440, .1680, .0350, 0, .1370, .2070, .0300), cheek = new Sinew(.0140, .1310, .1780, .0240, .0070, .1240, .2200, .0180), snout = new Sinew(0, .1330, .2020, .0275, 0, .1200, .2650, .0190), tip = new Sinew(0, .1200, .2650, .0190, 0, .1160, .3300, .0180);
            var fore = Sinews(C2(.0380, .1220, .0980, .0390), C2(.0490, .0740, .0890, .0245), C2(.0515, .0320, .0920, .0185), C2(.0525, .0165, .0990, .0185), C2(.0530, .0135, .1120, .0150)); var hind = Sinews(C2(.0390, .1230, -.0980, .0460), C2(.0515, .0800, -.0800, .0300), C2(.0525, .0410, -.1100, .0195), C2(.0530, .0170, -.1040, .0185), C2(.0535, .0140, -.0890, .0155));
            return (x, y, z) =>
            {
                x = Math.Abs(x); double d = Melted(trunk(x, y, z), Far(z > 0 ? fore : hind, x, y, z, .006), .018); if (z < -.090) d = Melted(d, Far(tail, x, y, z, .010), .026);
                if (z > .080) d = Melted(d, Melted(Melted(Melted(neck.Far(x, y, z), skull.Far(x, y, z), .012), cheek.Far(x, y, z), .012), Melted(snout.Far(x, y, z), tip.Far(x, y, z), .008), .014), .018); return Math.Max(Math.Max(d, -y), z - .3385);
            };
        }
        static void TheAardvark(Sculpt m)
        {
            double[] skin = C(.45, .335, .265), dark = C(.27, .185, .138), pink = C(.62, .425, .340), claw = C(.50, .42, .32); var field = AardvarkField();
            Flesh(m, field, C(-.100, -.0030, -.314), C(.100, .230, .352), .0130, (p, n) =>
            {
                double z = p[2]; if (z > .3340) return C(.66, .39, .33); var c = Mix(Mix(skin, dark, .35 * Ease(.4, 1, n[1])), pink, .55 * Ease(.2, .9, -n[1])); c = Mix(c, pink, .85 * Ease(.215, .300, z)); return Mix(c, dark, .75 * Ease(.075, .025, p[1]) * Ease(-.19, -.15, z));
            }, (p, n) => Open(field, p, n, .030, .74) * (.84 + .16 * Ease(0, .025, p[1])));
            foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .0075 * s, .1170, .3380, .0042, .0060, .0024, C(.10, .045, .038));
                foreach (double z in new[] { .1245, -.0745 }) for (int k = 0; k < 4; k++) { double e = (k - 1.5) / 3, x = (z > 0 ? .0530 : .0535) * s + e * .0290, w = z - Math.Abs(e) * .011; Orb(m, C(x, .0085, w - .0030), .0060, .0066, .0095, y => dark, 7, 5); m.Stick(new[] { C(x, .0110, w + .0030), C(x + e * .004, .0095, w + .0150), C(x + e * .007, .0012, w + .0265) }, new[] { .0056, .0050, .0014 }, claw, t => 1, 6); }
                foreach (var (y, z, k) in new[] { (.137, .152, 0), (.134, .137, 1), (.131, .122, 2) }) { var fold = new double[6][]; for (int i = 0; i < 6; i++) { double t = i / 5.0; fold[i] = Skin(field, C(0, y, z), C(s, .9 - 1.5 * t, .10 - .25 * t)); } m.Stick(fold, new[] { .0004, .0012, .0015, .0015, .0012, .0004 }, dark, t => 1, 4); }
            }
            Peepers(m, field, C(.0270, .1500, .2000), C(.92, .35, .35), .0068, C(.20, .10, .040), .52, dark, .66); Lips(m, field, .1040, .3300, .0750, .0015, .0030, .0011, C(.22, .115, .095)); Whiskers(m, .0140, .1090, .3240, .026, dark, 4);
            Dish(m, C(.0190, .1690, .1570), C(.26, 1, -.20), C(.34, .05, 1), .1000, .0200, .0100, pink, C(.74, .50, .42)); Shag(m, field, -.150, .134, .110, .136, -.45, 1.50, 130, .0200, .0014, p => dark, 1391, 1.0, .12);
        }

        // ---- the sea otter lies on its back, its paws on its breast, and looks up over its toes
        internal static Func<double, double, double, double> SeaOtterField()
        {
            var trunk = Along(new[,] { { -.126, .000, .030, .018, .019 }, { -.102, .001, .0420, .0265, .0270 }, { -.045, .001, .0500, .0320, .0320 }, { .025, .003, .0475, .0320, .0315 }, { .075, .008, .0395, .0290, .0290 }, { .100, .013, .0330, .0260, .0270 } }); var tail = Sinews(C2(0, .002, -.110, .0170), C2(0, .003, -.150, .0125), C2(0, .003, -.205, .0040));
            Sinew skull = new Sinew(0, .0160, .1080, .0290, 0, .0260, .1440, .0320), cheek = new Sinew(.0135, .0380, .1420, .0200, .0070, .0500, .1370, .0150), muzzle = new Sinew(0, .0420, .1390, .0180, 0, .0545, .1340, .0125), leg = new Sinew(.0170, .0060, -.0960, .0210, .0230, .0210, -.1240, .0115), sole = new Sinew(.0225, .0230, -.1270, .0095, .0240, .0470, -.1330, .0070);
            var arm = Sinews(C2(.0330, .0120, .0820, .0145), C2(.0365, .0290, .0640, .0105), C2(.0235, .0400, .0590, .0085), C2(.0140, .0415, .0610, .0085));
            return (x, y, z) => { x = Math.Abs(x); double d = trunk(x, y, z); if (z < -.080) d = Melted(Melted(d, Far(tail, x, y * 1.7, z, .006), .012), Melted(leg.Far(x, y, z), sole.Far(x, y, z), .006), .010); if (z > .030) d = Melted(d, Far(arm, x, y, z, .004), .006); if (z > .080) d = Melted(d, Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .010), muzzle.Far(x, y, z), .008), .014); return d; };
        }
        static void SeaOtter(Sculpt m)
        {
            double[] fur = C(.125, .064, .033), wet = C(.066, .033, .018), blond = C(.60, .48, .34), pale = C(.76, .65, .50); var field = SeaOtterField();
            Flesh(m, field, C(-.058, -.042, -.214), C(.058, .074, .184), .0072, (p, n) => { double z = p[2]; double paw = Ease(.038, .032, p[0] * p[0] * 4 + (z - .060) * (z - .060) * 9 > .010 ? 1 : 0) * Ease(.0365, .0395, p[1]); var c = Mix(wet, fur, Ease(-.4, .8, n[1])); c = Mix(c, blond, .92 * Ease(.088, .112, z + .15 * (p[1] - .02))); c = Mix(c, pale, Ease(.034, .046, p[1]) * Ease(.112, .120, z)); return z < -.112 ? wet : z < .100 ? Mix(c, wet, paw) : c; }, (p, n) => Open(field, p, n, .015, .76));
            Ball(m, 0, .0655, .1385, .0082, .0040, .0062, NOSEY); foreach (int s in new[] { -1, 1 }) Ball(m, .0042 * s, .0675, .1365, .0016, .0012, .0014, C(.004, .004, .004)); Peepers(m, field, C(.0170, .0440, .1570), C(.60, .85, .45), .0056, null, 0, C(.30, .21, .14), .70); Dish(m, C(.0270, .0250, .1560), C(1, .10, .35), C(.10, 1, 0), .0095, .0068, .0030, fur, C(.20, .12, .075)); 
            foreach (int s in new[] { -1, 1 })
            {
                var lip = new double[6][]; for (int k = 0; k < 6; k++) { double t = k / 5.0; lip[k] = Skin(field, C(0, .0560 - .014 * t, .1300 + .0040 * t), C(s * (.05 + t), .55 * (1 - t), -1 + .45 * t)); } m.Stick(lip, new[] { .0006, .0010, .0011, .0011, .0009, .0003 }, C(.13, .070, .045), t => 1, 4);
                for (int k = 0; k < 9; k++) { double a = (k - 4) * .22; var at = Skin(field, C(.0060 * s, .0520, .1360), C(s, .45 + .05 * (k % 3), -.2 + .06 * k)); m.Stick(new[] { at, C(at[0] + Math.Cos(a) * .016 * s, at[1] - .001, at[2] + Math.Sin(a) * .016), C(at[0] + Math.Cos(a) * .029 * s, at[1] - .007, at[2] + Math.Sin(a) * .030) }, new[] { .0006, .0005, .0002 }, C(.86, .82, .74), t => 1, 3); }
                for (int k = 0; k < 5; k++) { double e = (k - 2) / 2.0; m.Stick(new[] { C((.0235 + e * .0045) * s, .0290, -.1275), C((.0245 + e * .0110) * s, .0480 - .0010 * Math.Abs(e), -.1325), C((.0250 + e * .0150) * s, .0560 - .0050 * Math.Abs(e), -.1310) }, new[] { .0042, .0036, .0020 }, wet, t => 1, 5); if (k < 4) { double g = e + .25; Orb(m, C((.0245 + g * .0105) * s, .0440, -.1318), .0045, .0085, .0022, y => fur, 6, 4); } }
            }
            Shag(m, field, -.100, .000, .080, .006, -.60, .55, 110, .0190, .0021, p => Mix(wet, C(.170, .090, .046), Sculpt.Dice(p[0] * 150, p[2] * 130)), 721, 1.0, .01);
        }

        // ---- the armadillo, and rolled up: plates of horn on a dark shell, belts between its two halves
        static readonly double[] ARMPLATE = { .385, .295, .200 }, ARMLINE = { .120, .085, .054 }, ARMSKIN = { .43, .325, .240 };
        // where along a hide its middle is at z
        static double Abreast(Hide h, double z) { double a = 0, b = h.N - 1; for (int k = 0; k < 24; k++) { double c = (a + b) / 2; if (h.Row(c)[0] < z) a = c; else b = c; } return (a + b) / 2; }
        // rows of six-sided plates over a hide, from z0 to z1 and from w0 to w1 round it, each a little arched, dark in the clefts between them
        static void Scutes(Sculpt m, Hide h, double z0, double z1, int rows, double w0, double w1, int round, double off, Func<double, double[]> paint, int seed)
        {
            double dz = (z1 - z0) / rows, dw = (w1 - w0) / round; bool ring = w1 - w0 > 6.28;
            for (int i = 0; i < rows; i++) for (int k = 0; k < round + (i % 2 == 0 || ring ? 0 : -1); k++)
            {
                double z = z0 + dz * (i + .5), w = w0 + dw * (k + (i % 2 == 0 ? .5 : 1)); var c = Mix(paint(z), ARMLINE, .28 * Sculpt.Dice(i * 37 + k, seed)); var g = h.Out(Abreast(h, z), w); var top = Plus(h.At(Abreast(h, z), w), g, off * 1.45); int mid = m.Corner(top, g, Mix(c, C(.60, .49, .36), .22)), from = m.Count;
                foreach (var (a, b) in new[] { (-.62, 0.0), (-.30, .46), (.30, .46), (.62, 0.0), (.30, -.46), (-.30, -.46) }) { double u = Abreast(h, z + a * dz), v = w + b * dw; var o = h.Out(u, v); var p = Plus(h.At(u, v), o, off * .42); var q = Sculpt.Less(p, top); m.Corner(p, Sculpt.Unit(Plus(o, Sculpt.Unit(q), .45)), Mix(c, ARMLINE, .22)); }
                for (int s = 0; s < 6; s++) m.Face(mid, from + s, from + (s + 1) % 6);
            }
        }
        // a belt: a strip of plates side by side, its hind edge over the one behind it
        static void Belt(Sculpt m, Hide h, double z0, double z1, double w0, double w1, int round, double off, int seed)
        {
            for (int k = 0; k < round; k++)
            {
                double dw = (w1 - w0) / round, a = w0 + dw * (k + .06), b = w0 + dw * (k + .94); var c = Mix(ARMPLATE, ARMLINE, .28 * Sculpt.Dice(k, seed)); int from = m.Count;
                for (int i = -1; i < 3; i++) for (int j = 0; j < 3; j++) { double z = i < 1 ? z0 : i == 1 ? z0 + (z1 - z0) * .45 : z1, w = a + (b - a) * j / 2, u = Abreast(h, z); var g = h.Out(u, w); m.Corner(Plus(h.At(u, w), g, i < 0 ? 0 : i == 0 ? off * 1.25 : i == 1 ? off * 1.4 : off * .2), g, i < 0 ? ARMLINE : i == 2 ? Mix(c, ARMLINE, .5) : i == 0 ? Mix(c, C(.60, .49, .36), .25) : c); }
                for (int i = 0; i < 3; i++) for (int j = 0; j < 2; j++) { int q = from + i * 3 + j; m.Face(q, q + 1, q + 3); m.Face(q + 1, q + 4, q + 3); }
            }
        }
        static readonly double[,] ARMSHELL = { { -.160, .076, .018, .020, .026 }, { -.142, .083, .0540, .0430, .0370 }, { -.090, .087, .0820, .0610, .0450 }, { -.038, .088, .0850, .0640, .0460 }, { .038, .088, .0830, .0630, .0460 }, { .085, .085, .0750, .0590, .0440 }, { .124, .080, .0560, .0460, .0390 }, { .150, .076, .0330, .0300, .0290 } };
        internal static Func<double, double, double, double> ArmadilloField()
        {
            var trunk = Along(new[,] { { -.148, .077, .022, .020, .030 }, { -.130, .081, .0560, .0420, .0400 }, { -.090, .081, .0750, .0580, .0460 }, { -.030, .081, .0780, .0600, .0480 }, { .040, .081, .0760, .0590, .0470 }, { .085, .079, .0670, .0520, .0440 }, { .122, .075, .0480, .0390, .0370 }, { .142, .073, .0300, .0270, .0290 } });
            Sinew skull = new Sinew(0, .0740, .1240, .0255, 0, .0750, .1560, .0235), cheek = new Sinew(.0085, .0670, .1560, .0175, .0040, .0640, .1900, .0115), snout = new Sinew(0, .0700, .1660, .0185, 0, .0610, .2360, .0078); var tail = Sinews(C2(0, .067, -.136, .0215), C2(0, .057, -.185, .0135), C2(0, .049, -.235, .0080), C2(0, .044, -.278, .0030));
            var fore = Sinews(C2(.0400, .0600, .0780, .0215), C2(.0480, .0340, .0740, .0145), C2(.0495, .0115, .0790, .0125), C2(.0505, .0080, .0950, .0108)); var hind = Sinews(C2(.0410, .0600, -.0840, .0260), C2(.0490, .0370, -.0700, .0170), C2(.0500, .0118, -.0870, .0130), C2(.0508, .0080, -.0650, .0110));
            return (x, y, z) => { x = Math.Abs(x); double d = Melted(trunk(x, y, z), Far(z > 0 ? fore : hind, x, y, z, .005), .010); if (z < -.110) d = Melted(d, Far(tail, x, y, z, .008), .010); if (z > .100) d = Melted(d, Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .008), snout.Far(x, y, z), .010), .012); return Math.Max(d, -y); };
        }
        static void Armadillo(Sculpt m)
        {
            double[] pink = C(.54, .385, .300), claw = C(.60, .52, .40); var field = ArmadilloField(); var h = new Hide(ARMSHELL); const double LOW = -.40;
            Flesh(m, field, C(-.092, -.0030, -.290), C(.092, .152, .252), .0132, (p, n) => Mix(Mix(ARMSKIN, pink, .6 * Ease(.170, .230, p[2])), ARMLINE, .45 * Ease(.030, .010, p[1])), (p, n) => Open(field, p, n, .022, .74) * (.80 + .20 * Ease(0, .030, p[1])));
            Cloth(m, h, .10, h.N - 1.10, LOW, Math.PI - LOW, .0012, (s, t) => ARMLINE); double[] Horn(double z) => ARMPLATE;
            Scutes(m, h, -.156, -.036, 8, LOW - .02, Math.PI - LOW + .02, 15, .0032, Horn, 1671); Scutes(m, h, .037, .1445, 7, LOW - .02, Math.PI - LOW + .02, 15, .0032, Horn, 1672); for (int k = 0; k < 5; k++) Belt(m, h, -.0385 + .0150 * k, -.0225 + .0150 * k + .0020, LOW, Math.PI - LOW, 19, .0032, 1673 + k);
            // a cap of plates on the head, rings on the tail
            for (int i = 0; i < 5; i++) for (int k = 0; k < (i == 4 ? 1 : 3 - i / 2); k++) { int n = i == 4 ? 1 : 3 - i / 2; double z = .1360 + .0125 * i; var p = Skin(field, C(0, .075, z), C((k - (n - 1) / 2.0) * .62, 1, 0)); var o = Slope(field, p); int from = m.Count, mid = m.Corner(Plus(p, o, .0030), o, ARMPLATE); for (int q = 0; q < 6; q++) { double a = Math.PI / 3 * q; var e = Skin(field, C(0, .075, z + Math.Cos(a) * .0066), C((k - (n - 1) / 2.0) * .62 + Math.Sin(a) * .29, 1, 0)); var g = Slope(field, e); m.Corner(Plus(e, g, .0014), g, Mix(ARMPLATE, ARMLINE, .3)); } for (int q = 0; q < 6; q++) m.Face(mid, from + 1 + q, from + 1 + (q + 1) % 6); }
            for (int k = 0; k < 8; k++) { double z = -.166 - .0118 * k, y = z > -.185 ? .067 - .010 * (z + .136) / -.049 : z > -.235 ? .057 - .008 * (z + .185) / -.050 : .049 - .005 * (z + .235) / -.043; var ring = new double[9][]; for (int q = 0; q <= 8; q++) { double a = Math.PI / 4 * q; ring[q] = Skin(field, C(0, y, z), C(Math.Cos(a), Math.Sin(a), 0)); } double r = .0030 - .00016 * k; m.Stick(ring, new[] { r, r, r, r, r, r, r, r, r }, k % 2 == 0 ? ARMPLATE : Mix(ARMPLATE, ARMLINE, .35), t => 1, 4); }
            Ball(m, 0, .0615, .2430, .0042, .0036, .0034, C(.050, .034, .026)); Peepers(m, field, C(.0190, .0790, .1680), C(.95, .30, .45), .0046, null, 0, C(.17, .115, .075), .70); Lips(m, field, .0590, .2280, .0480, .0006, .0020, .0008, C(.20, .125, .090)); Dish(m, C(.0150, .0935, .1530), C(.36, 1, -.10), C(.34, .05, 1), .0380, .0120, .0050, ARMSKIN, C(.60, .42, .32));
            foreach (int s in new[] { -1, 1 }) foreach (double z in new[] { .1010, -.0590 }) for (int k = 0; k < 4; k++) { double e = (k - 1.5) / 3, x = (z > 0 ? .0505 : .0508) * s + e * .0190; Orb(m, C(x, .0052, z - Math.Abs(e) * .006), .0038, .0040, .0060, y => ARMSKIN, 6, 4); m.Stick(new[] { C(x, .0062, z + .0035), C(x + e * .003, .0052, z + .0095), C(x + e * .005, .0008, z + .0165) }, new[] { .0032, .0028, .0008 }, claw, t => 1, 4); }
        }
        static void ArmadilloBall(Sculpt m)
        {
            var h = new Hide(new[,] { { -.100, 0, .020, .020, .020 }, { -.086, 0, .0560, .0560, .0560 }, { -.050, 0, .0900, .0900, .0900 }, { .000, 0, .1025, .1025, .1025 }, { .050, 0, .0900, .0900, .0900 }, { .086, 0, .0560, .0560, .0560 }, { .100, 0, .020, .020, .020 } }); h.Draw(m, 24, 3, (u, w) => u < .1 || u > h.N - 1.1 ? Mix(ARMPLATE, ARMLINE, .20) : ARMLINE); double[] Horn(double z) => ARMPLATE;
            Scutes(m, h, -.096, -.027, 5, 0, 2 * Math.PI, 24, .0034, Horn, 1681); Scutes(m, h, .027, .096, 5, 0, 2 * Math.PI, 24, .0034, Horn, 1682); for (int k = 0; k < 3; k++) Belt(m, h, -.0275 + .0180 * k, -.0085 + .0180 * k + .0020, 0, 2 * Math.PI, 28, .0034, 1683 + k);
            // its brow and its tail close the ball between them, side by side
            double[] On(double a, double x, double r) => C(x, Math.Cos(a) * r, Math.Sin(a) * r); double[][] brow = new double[7][], tail = new double[7][]; for (int k = 0; k < 7; k++) { double t = k / 6.0; brow[k] = On(.25 + .85 * t, -.0150, .0965 - .003 * t); tail[k] = On(1.15 - .90 * t, .0205 - .010 * t, .0985 - .001 * t); }
            m.Stick(brow, new[] { .0090, .0185, .0215, .0205, .0165, .0115, .0050 }, Mix(ARMPLATE, C(.60, .49, .36), .25), t => 1 - .25 * t, 12); m.Stick(tail, new[] { .0130, .0120, .0105, .0088, .0070, .0050, .0022 }, Mix(ARMPLATE, ARMLINE, .20), t => 1, 9);
        }
    }
}
