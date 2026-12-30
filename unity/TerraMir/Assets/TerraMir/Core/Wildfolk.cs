// Step U810: more beasts drawn anew: baboons, the sea otter, bat-eared foxes, capybara, tapirs, the giant anteater, mouflons, dik-diks, the donkey with its baskets, mongooses, the armadillo.
// On the page they are balls and boxes. Here each has one body from nose to tail, its own coat and face: the baboon's mantle, the anteater's black band edged in white and its great tail, the young
// tapir's dashes, the mouflon's ringed horns, the donkey's cross and woven baskets, the mongoose's bands, the armadillo's plates. As large as before, turning about the same points.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // hair hanging down all round a tail or a brush: n locks along the hide, from its root to its end
        static void Bush(Sculpt m, Hide h, double u0, double u1, int n, double length, double wide, double back, double fall, Func<double, double[]> paint, int seed)
        {
            for (int k = 0; k < n; k++) { double u = u0 + (u1 - u0) * ((k * .7548777 + .3) % 1), w = 2 * Math.PI * ((k * .5698403) % 1); double[] p = h.At(u, w), g = h.Out(u, w), a = Sculpt.Unit(Sculpt.Less(h.At(Math.Min(h.N - 1, u + .2), w), h.At(Math.Max(0, u - .2), w))); Lock(m, Plus(p, g, -.003), Sculpt.Unit(C(a[0] * back + g[0] * .55, a[1] * back + g[1] * .55 - fall, a[2] * back + g[2] * .55)), g, length * (.75 + .5 * Sculpt.Dice(k, seed)), wide, paint(u), .84 + .34 * Sculpt.Dice(k, seed + 1), .05, k % 3 == 0); }
        }
        // cloth laid on a back, off above it, from w0 on one side to w1 on the other
        static void Cloth(Sculpt m, Hide h, double u0, double u1, double w0, double w1, double off, Func<double, double, double[]> paint) { const int A = 8, B = 14; int from = m.Count; for (int i = 0; i <= A; i++) for (int k = 0; k <= B; k++) { double s = (double)i / A, t = (double)k / B, u = u0 + (u1 - u0) * s, w = w0 + (w1 - w0) * t; var g = h.Out(u, w); m.Corner(Plus(h.At(u, w), g, i == 0 || i == A || k == 0 || k == B ? off * .3 : off), g, paint(s, t)); } for (int i = 0; i < A; i++) for (int k = 0; k < B; k++) { int a = from + i * (B + 1) + k; m.Face(a, a + 1, a + B + 1); m.Face(a + 1, a + B + 2, a + B + 1); } }

        // ---- the sea otter lies on its back
        static void SeaOtter(Sculpt m)
        {
            double[] fur = C(.120, .060, .030), wet = C(.066, .032, .017), blond = C(.62, .51, .37); var h = new Hide(new[,] { { -.130, .000, .026, .016, .018 }, { -.108, .000, .041, .025, .026 }, { -.045, .000, .0500, .0310, .0310 }, { .030, .001, .0475, .0315, .0310 }, { .082, .006, .0385, .0285, .0280 }, { .108, .012, .0310, .0250, .0255 } });
            h.Draw(m, 18, 3, (u, w) => Mix(Mix(wet, fur, Ease(-.2, .7, Math.Sin(w))), blond, .85 * Ease(3.7, 4.8, u))); Pelt(m, h, .5, 4.4, -.2, Math.PI + .2, 130, .022, .0036, (u, w) => Mix(wet, C(.21, .115, .060), Sculpt.Dice(u * 7, w * 9)), 721, .12, -.02);
            var head = new Hide(new[,] { { .096, .013, .022, .021, .022 }, { .112, .017, .0340, .0305, .0310 }, { .138, .020, .0365, .0325, .0325 }, { .158, .023, .0305, .0255, .0275 }, { .171, .026, .0200, .0165, .0190 }, { .178, .028, .0100, .0080, .0095 } }); head.Draw(m, 18, 3, (u, w) => Mix(blond, C(.78, .68, .53), Ease(3, 4.2, u))); Orb(m, C(0, .0340, .1735), .0088, .0062, .0060, y => C(.020, .014, .012), 10, 6); Whiskers(m, .0130, .0300, .1680, .026, C(.82, .77, .66), 4);
            foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .0165 * s, .0420, .1610, .0046, .0050, .0052, C(.012, .009, .008)); Ball(m, .0175 * s, .0455, .1635, .0014, .0014, .0014, C(.9, .9, .87)); Ball(m, .0310 * s, .0330, .1260, .0060, .0070, .0050, fur); m.Stick(new[] { C(.0370 * s, .0150, .0800), C(.0325 * s, .0290, .0600), C(.0190 * s, .0350, .0540) }, new[] { .0095, .0085, .0070 }, fur, t => 1, 8); Orb(m, C(.0140 * s, .0365, .0560), .0085, .0062, .0092, y => wet, 9, 6);
                Orb(m, C(.0230 * s, .0310, -.1300), .0165, .0215, .0065, y => wet, 10, 7); for (int k = -2; k <= 2; k++) m.Stick(new[] { C((.0230 + k * .0028) * s, .0240, -.1255), C((.0230 + k * .0062) * s, .0520 - .0020 * Math.Abs(k), -.1310) }, new[] { .0034, .0022 }, fur, t => 1, 5);
            }
            var tail = new Hide(new[,] { { -.208, .003, .0060, .0030, .0030 }, { -.185, .003, .0170, .0055, .0055 }, { -.150, .003, .0205, .0085, .0085 }, { -.118, .002, .0230, .0140, .0140 } }); tail.Draw(m, 14, 3, (u, w) => Mix(wet, fur, Ease(0, 1, Math.Sin(w))));
        }

        // ---- the capybara
        static readonly double[] CAPFUR = { .295, .140, .058 }, CAPDARK = { .175, .078, .032 }, CAPLIGHT = { .46, .255, .120 };

        // ---- the giant anteater
        static void AnteaterTail(Sculpt m)
        {
            var h = new Hide(new[,] { { .010, .000, .034, .034, .034 }, { -.120, .030, .030, .034, .034 }, { -.280, .034, .026, .030, .030 }, { -.440, .010, .020, .024, .024 }, { -.580, -.040, .013, .015, .015 }, { -.650, -.075, .006, .007, .007 } }); h.Draw(m, 10, 3, (u, w) => ATRFUR);
            for (int k = 0; k < 300; k++) { double u = .15 + 4.7 * ((k * .7548777 + .3) % 1), a = 2 * Math.PI * ((k * .5698403) % 1); double[] p = h.At(u, a), g = h.Out(u, a); double under = Ease(.6, -.6, g[1]); Lock(m, Plus(p, g, -.006), Sculpt.Unit(C(g[0] * .30, g[1] * .35 - .55 * under - .06, -.80 + .25 * under)), g, .110 + .060 * under + .03 * Sculpt.Dice(k, 791), .0098, Mix(Mix(ATRFUR, ATRDARK, Sculpt.Dice(k, 792)), ATRLIGHT, .30 * Sculpt.Dice(k, 793)), .85 + .35 * Sculpt.Dice(k, 794), .10, k % 2 == 0); }
        }

        // ---- mouflons
        static readonly double[] MFLFUR = { .285, .110, .042 }, MFLDARK = { .085, .036, .020 }, MFLWHITE = { .84, .79, .70 };
        // the ram's horns, back and round beside his cheeks, ring by ring
        static void MouflonHorns(Sculpt m) { foreach (int s in new[] { -1, 1 }) { var at = new List<double[]>(); var wide = new List<double>(); const int N = 30; for (int k = 0; k <= N; k++) { double t = (double)k / N, a = 1.05 - 5.0 * -t, r = .046 - .010 * t; at.Add(C((.0200 + .050 * Math.Pow(t, .8)) * s, .122 + Math.Sin(a) * r, .082 + Math.Cos(a) * r)); wide.Add((k == N ? .0020 : .0165 * (1 - .72 * t)) * (k % 2 == 0 ? 1.05 : .93)); } m.Stick(at, wide, C(.47, .345, .205), t => (.72 + .35 * t) * (((int)Math.Round(t * N)) % 2 == 0 ? 1.12 : .82), 9); } }

        // ---- dik-diks
        static readonly double[] DKDFUR = { .37, .245, .140 }, DKDGREY = { .33, .275, .215 }, DKDPALE = { .74, .64, .49 };
        static readonly double[,] DKDLEG = { { -.006, 0, .0126 }, { -.020, .001, .0115 }, { -.050, .002, .0070 }, { -.075, .002, .0062 }, { -.095, 0, .0050 }, { -.128, 0, .0046 }, { -.136, .001, .0056 }, { -.139, .001, .0060 }, { -.150, .003, .0075 } };
        static void DikDikHorns(Sculpt m) { foreach (int s in new[] { -1, 1 }) { var at = new List<double[]>(); var wide = new List<double>(); for (int k = 0; k <= 8; k++) { double t = k / 8.0; at.Add(C((.0115 + .003 * t) * s, .024 + .044 * t, .006 - .015 * t)); wide.Add((k == 8 ? .0006 : .0052 * (1 - .75 * t)) * (k % 2 == 0 && k < 6 ? 1.12 : .94)); } m.Stick(at, wide, C(.045, .034, .028), t => 1 + .8 * t, 7); } }

        // ---- the donkey, saddled with two baskets
        static readonly double[] OSLFUR = { .300, .265, .235 }, OSLPALE = { .74, .69, .61 }, OSLDARK = { .070, .058, .052 }, OSLRED = { .58, .070, .050 };
        static void DonkeyBody(Sculpt m)
        {
            var h = new Hide(OSLHIDE); DonkeySkin(m);
            Cloth(m, h, 1.65, 4.05, -.10, Math.PI + .10, .0075, (s, t) => Math.Abs(s - .5) > .32 && Math.Abs(s - .5) < .43 ? C(.88, .53, .055) : Math.Abs(t - .5) > .44 ? C(.88, .53, .055) : Mix(OSLRED, C(.42, .040, .035), .5 + .5 * Math.Sin(t * 60))); foreach (int s in new[] { -1, 1 })
            {
                double W(double a) => s > 0 ? a : Math.PI - a; 
                // a basket, woven, with what the donkey brings
                var b = new Hide(new[,] { { -.005, .213, .0110, .034, .034 }, { -.005, .222, .0175, .043, .043 }, { -.005, .252, .0205, .047, .047 }, { -.005, .288, .0225, .050, .050 } }); int from = m.Count; b.Draw(m, 24, 5, (u, w) => ((int)Math.Floor(u * 5 + .01) + (int)Math.Floor(w * 24 / (2 * Math.PI) / 2)) % 2 == 0 ? C(.50, .300, .095) : C(.33, .185, .055)); Shift(m, from, p => C(p[0] + .080 * s, p[1], p[2]));
                var rim = new List<double[]>(); for (int k = 0; k <= 16; k++) { double a = 2 * Math.PI * k / 16; rim.Add(C(.080 * s + Math.Cos(a) * .0225, .2890, -.005 + Math.Sin(a) * .0500)); } m.Stick(rim, Same(17, .0042), C(.27, .145, .042), t => 1, 6); m.Stick(new[] { C(.0800 * s, .291, -.005), C(.0560 * s, .316, -.005), C(.0200 * s, .326, -.005) }, new[] { .0036, .0036, .0036 }, C(.20, .105, .035), t => 1, 5);
            }
            foreach (int k in new[] { 0, 1, 2, 3, 4, 5 }) { int s = k < 3 ? -1 : 1; double z = -.034 + .029 * (k % 3); double[] c = k % 3 == 0 ? C(.30, .54, .095) : k % 3 == 1 ? C(.66, .050, .040) : C(.82, .33, .030); Orb(m, C(.080 * s, .2960, z), .0145, .0140, .0145, y => c, 10, 7); m.Stick(new[] { C(.080 * s, .3080, z), C(.082 * s, .3150, z + .002) }, new[] { .0014, .0010 }, C(.16, .10, .035), t => 1, 4); }
        }
        static double[] Same(int n, double v) { var a = new double[n]; for (int k = 0; k < n; k++) a[k] = v; return a; }
        static readonly double[,] OSLLEG = { { .020, 0, .0240 }, { -.030, .002, .0205 }, { -.070, .002, .0150 }, { -.095, .003, .0140 }, { -.118, .001, .0105 }, { -.160, 0, .0098 }, { -.176, .002, .0125 }, { -.180, .003, .0135 }, { -.202, .007, .0175 } };
        static void DonkeyTail(Sculpt m) { m.Stick(new[] { C(0, .006, .002), C(0, -.050, -.002), C(0, -.110, 0) }, new[] { .0085, .0060, .0045 }, OSLFUR, t => 1, 6); for (int k = 0; k < 14; k++) { double w = k * 2.4; Lock(m, C(0, -.098 - .001 * k, 0), Sculpt.Unit(C(Math.Cos(w) * .22, -1, Math.Sin(w) * .22)), C(Math.Cos(w), 0, Math.Sin(w)), .036, .0046, OSLDARK, .9 + .5 * Sculpt.Dice(k, 827), 0, true); } }

        // ---- the banded mongoose
        static void Mongoose(Sculpt m)
        {
            double[] fur = C(.260, .190, .125), dark = C(.075, .052, .036), light = C(.46, .36, .25); var h = new Hide(new[,] { { -.084, .046, .009, .010, .011 }, { -.066, .046, .0210, .0220, .0220 }, { -.010, .046, .0250, .0245, .0245 }, { .044, .049, .0225, .0230, .0230 }, { .078, .056, .0165, .0175, .0175 } }); h.Draw(m, 14, 3, (u, w) => Mix(fur, light, Ease(.3, .9, -Math.Sin(w)))); for (int k = 0; k < 10; k++) Crease(m, h, .95 + .215 * k, .15, Math.PI - .15, .001, .0040, k % 2 == 0 ? dark : light, 831 + k, 10); Pelt(m, h, .4, 3.6, -.5, .15, 26, .014, .0024, (u, w) => fur, 835, .2, .3); Pelt(m, h, .4, 3.6, Math.PI - .15, Math.PI + .5, 26, .014, .0024, (u, w) => fur, 837, .2, .3);
            var head = new Hide(new[,] { { .066, .056, .0130, .0140, .0150 }, { .084, .059, .0200, .0185, .0185 }, { .104, .055, .0165, .0145, .0145 }, { .124, .050, .0115, .0098, .0105 }, { .137, .048, .0070, .0058, .0062 }, { .141, .048, .0035, .0030, .0030 } }); head.Draw(m, 14, 3, (u, w) => Mix(fur, dark, .8 * Ease(2.2, 4, u))); Ball(m, 0, .0500, .1395, .0040, .0034, .0032, INK); Eyes(m, .0148, .0635, .1040, .0042); foreach (int s in new[] { -1, 1 }) { Orb(m, C(.0180 * s, .0690, .0800), .0040, .0080, .0070, y => dark, 9, 6); foreach (double z in new[] { .050, -.050 }) { m.Stick(new[] { C(.0150 * s, .040, z), C(.0190 * s, .018, z + .002), C(.0190 * s, .006, z + .001) }, new[] { .0095, .0062, .0050 }, Mix(fur, dark, .6), t => 1 - .3 * t, 7); Paw(m, .0190 * s, z + .005, .0062, dark, null, .5); } }
            var tail = new Hide(new[,] { { -.070, .046, .0130, .0130, .0130 }, { -.110, .040, .0100, .0100, .0100 }, { -.150, .032, .0070, .0070, .0070 }, { -.184, .028, .0030, .0030, .0030 } }); tail.Draw(m, 8, 2, (u, w) => Mix(fur, dark, Ease(1, 3, u))); Bush(m, tail, .2, 2.8, 40, .018, .0030, 1, .08, u => Mix(fur, dark, Ease(.6, 2.4, u)), 839);
        }

        // ---- the armadillo, and rolled up
        static readonly double[] ARMPLATE = { .365, .285, .195 }, ARMLINE = { .155, .112, .070 }, ARMSKIN = { .43, .335, .245 };
// little plates: each corner of the net is one, light in the middle and dark where four of them meet
        static Func<double, double, double[]> Plated(int around, int steps) => (u, w) => { int i = (int)Math.Round(u * steps), k = (int)Math.Round(w * around / (2 * Math.PI)); bool dark = i % 2 != 0 && (k + i / 2) % 2 != 0; return dark ? ARMLINE : Mix(ARMPLATE, ARMLINE, i % 2 != 0 ? .25 : (k + i / 2) % 2 == 0 ? 0 : .30); };
        static void Armadillo(Sculpt m)
        {
            var belly = new Hide(new[,] { { -.130, .062, .040, .030, .024 }, { -.060, .060, .066, .040, .034 }, { .060, .060, .062, .040, .034 }, { .125, .062, .036, .030, .024 } }); belly.Draw(m, 14, 2, (u, w) => ARMSKIN); var rear = new Hide(new[,] { { -.156, .080, .020, .022, .030 }, { -.140, .084, .055, .044, .036 }, { -.090, .087, .0820, .0610, .0430 }, { -.052, .088, .0850, .0645, .0440 }, { -.038, .088, .0820, .0620, .0420 } }); var shell = Plated(24, 5); rear.Draw(m, 24, 5, (u, w) => Math.Sin(w) < -.35 ? ARMSKIN : shell(u, w)); var fore = new Hide(new[,] { { .038, .088, .0790, .0605, .0420 }, { .052, .088, .0810, .0630, .0440 }, { .085, .085, .0750, .0590, .0420 }, { .124, .079, .0540, .0450, .0370 }, { .146, .075, .0300, .0280, .0260 } }); fore.Draw(m, 24, 5, (u, w) => Math.Sin(w) < -.35 ? ARMSKIN : shell(u, w));
            for (int k = 0; k < 4; k++) { double z = -.0345 + .0195 * k; var band = new Hide(new[,] { { z - .0060, .088, .0790, .0600, .0420 }, { z - .0010, .088, .0825, .0635, .0435 }, { z + .0100, .088, .0800, .0610, .0420 }, { z + .0170, .088, .0770, .0585, .0400 } }); band.Draw(m, 24, 1, (u, w) => Math.Sin(w) < -.35 ? ARMSKIN : Mix(ARMPLATE, ARMLINE, .9 * Ease(1.6, 2.8, u) + (u < 1.6 && Math.Cos(w * 12) < 0 ? .28 : 0))); }
            var head = new Hide(new[,] { { .122, .070, .0200, .0200, .0190 }, { .148, .073, .0250, .0230, .0215 }, { .176, .069, .0205, .0175, .0175 }, { .205, .063, .0135, .0115, .0120 }, { .232, .060, .0090, .0075, .0080 }, { .245, .060, .0055, .0050, .0050 } }); var cap = Plated(14, 4); head.Draw(m, 14, 4, (u, w) => Math.Sin(w) > .25 && u < 2.6 ? cap(u, w) : ARMSKIN); Ball(m, 0, .0620, .2450, .0040, .0036, .0030, C(.050, .034, .026)); Eyes(m, .0195, .0775, .1770, .0038); Ears(m, C(.0130, .0890, .1440), C(.30, 1, -.18), C(.30, 0, 1), .034, .0105, ARMSKIN, C(.56, .40, .31));
            foreach (int s in new[] { -1, 1 }) foreach (double z in new[] { .078, -.078 }) { m.Stick(new[] { C(.0420 * s, .052, z), C(.0500 * s, .026, z + .002), C(.0510 * s, .010, z + .004) }, new[] { .0185, .0135, .0115 }, ARMSKIN, t => .9, 8); Paw(m, .0510 * s, z + .008, .0115, ARMSKIN, C(.60, .52, .40), .6); } var tail = new Hide(new[,] { { -.142, .066, .0170, .0170, .0170 }, { -.180, .057, .0125, .0125, .0125 }, { -.230, .049, .0075, .0075, .0075 }, { -.282, .044, .0025, .0025, .0025 } }); tail.Draw(m, 10, 6, (u, w) => Math.Sin(u * 12) > .2 ? ARMPLATE : ARMLINE);
        }
        static void ArmadilloBall(Sculpt m) { Orb(m, C(0, 0, 0), .1010, .1010, .0990, y => ARMLINE, 14, 9); var h = new Hide(new[,] { { -.100, 0, .020, .020, .020 }, { -.086, 0, .0560, .0560, .0560 }, { -.050, 0, .0930, .0930, .0930 }, { .000, 0, .1055, .1055, .1055 }, { .050, 0, .0930, .0930, .0930 }, { .086, 0, .0560, .0560, .0560 }, { .100, 0, .020, .020, .020 } }); var shell = Plated(32, 5); h.Draw(m, 32, 5, (u, w) => u > 2.1 && u < 3.9 ? ((int)Math.Round(u * 5) % 3 != 0 ? ARMPLATE : ARMLINE) : shell(u, w)); Orb(m, C(0, .0480, .0840), .0250, .0190, .0150, y => ARMSKIN, 10, 7); }
    }
}
