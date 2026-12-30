// Step U806: the stately birds: stork, heron, crane, swan, ostriches, peacock with his train and his hen, the pheasant. On the page a stork is a ball with a black board on either side and red sticks for legs,
// an ostrich an egg on two boards. They get the coat of feathers of step U805 (Core/Poultry), a neck that bends, a head with a bill, legs with knees and toes. What turns by itself on the page stays a
// model of its own and turns about the same point: the neck of the crane, the peahen's head, every feather of the peacock's train, the ostriches' necks, wings and legs.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // two long bare legs: a feathered thigh, a knob in the middle, long toes
        static void Stilts(Sculpt m, double x, double z, double hip, double thick, double foot, double[] leg, double[] thigh)
        {
            foreach (int s in new[] { -1, 1 })
            {
                m.Stick(new[] { C(s * x * .9, hip + .012, z), C(s * x, hip * .88, z - .003), C(s * x, hip * .74, z - .004) }, new[] { thick * 4.4, thick * 3.4, thick * 1.3 }, thigh, t => .95 - .15 * t, 8);
                m.Stick(new[] { C(s * x, hip * .78, z - .004), C(s * x, hip * .52, z - .008), C(s * x, hip * .48, z - .009), C(s * x, hip * .43, z - .008), C(s * x, foot * .16, z) }, new[] { thick * .95, thick, thick * 1.45, thick, thick * .95 }, leg, t => 1, 6);
                foreach (double w in new[] { -.55, 0, .55, Math.PI }) { double far = w > 2 ? foot * .5 : foot, dx = Math.Sin(w), dz = Math.Cos(w); m.Stick(new[] { C(s * x, foot * .15, z), C(s * x + dx * far * .55, foot * .12, z + dz * far * .55), C(s * x + dx * far, foot * .04, z + dz * far) }, new[] { thick * .9, thick * .75, thick * .3 }, leg, t => 1.04, 5); }
            }
        }
        // a bill: two halves, the upper over the lower, from a to its tip b
        static void Bill(Sculpt m, double[] a, double[] b, double thick, double[] c, double[] end, double drop = 0)
        {
            var mid = C(0, (a[1] + b[1]) / 2 + drop, (a[2] + b[2]) / 2); int from = m.Count; m.Stick(new[] { a, mid, Mix(mid, b, .62), b }, new[] { thick, thick * .72, thick * .48, thick * .10 }, c, t => 1.04, 8); for (int k = from * 3; k + 2 < m.Col.Count; k += 3) { double t = Ease(.35, .95, (m.Pos[k + 2] - a[2]) / Math.Max(1e-6, b[2] - a[2])); for (int i = 0; i < 3; i++) m.Col[k + i] += (end[i] - m.Col[k + i]) * t; }
            m.Stick(new[] { C(0, a[1] - thick * .7, a[2]), C(0, mid[1] - thick * .62, mid[2]), C(0, b[1] - thick * .16, a[2] + .93 * (b[2] - a[2])) }, new[] { thick * .72, thick * .48, thick * .08 }, c, t => .78, 7);
        }
        // tail feathers that lie flat behind: n of them, long, spread so far
        static void Rump(Sculpt m, double y, double z, double length, double wide, double spread, int n, Func<double, double[]> paint, double lift = 0)
        {
            for (int k = 0; k < n; k++) { double u = n == 1 ? 0 : 2.0 * k / (n - 1) - 1, a = u * spread, sn = Math.Sin(a), cs = Math.Cos(a), l = length * (1 - .14 * u * u), h = y - .10 * wide * Math.Abs(u) * n / 2; var at = new double[4][]; for (int q = 0; q < 4; q++) { double v = TAILED[q]; at[q] = C(u * wide * (.9 + .8 * v - .1 * v * v) + sn * l * v, h + lift * l * v * (.6 + .4 * v), z - cs * l * v); } Quill(m, at, C(cs, 0, sn), wide * 1.12, v => paint(Reached(TAILED, v)), .8); }
        }

        static readonly double[] PLUME = { .95, .94, .90 }, PLUMEROOT = { .74, .72, .66 }, INK = { .018, .019, .024 }, INKEDGE = { .070, .075, .090 };
        static void Stork(Sculpt m)
        {
            double[] red = { .66, .065, .035 }; var h = new Hide(new[,] { { -.100, .206, .014, .012, .014 }, { -.080, .204, .036, .026, .034 }, { -.040, .202, .055, .043, .050 }, { .005, .200, .0605, .050, .054 }, { .040, .207, .0530, .046, .048 }, { .060, .229, .0355, .033, .037 }, { .067, .256, .0218, .0210, .0218 }, { .066, .284, .0166, .0160, .0166 }, { .064, .308, .0160, .0155, .0160 }, { .069, .325, .0170, .0160, .0170 } });
            double[] In(double u, double w) => Mix(PLUMEROOT, PLUME, Math.Max(.35 + .3 * Math.Sin(w), Ease(2.6, 4.8, u)));
            var head = new Hide(new[,] { { .050, .327, .009, .009, .010 }, { .060, .331, .0185, .016, .017 }, { .078, .332, .0215, .0175, .018 }, { .096, .328, .0150, .0125, .013 }, { .106, .325, .0095, .0085, .009 } });
            var skin = Skinned(m, .012, .0155, 2600, new Husk(h, In, 6), new Husk(head, (u, w) => PLUME)); Coated(m, skin, h, .5, 3.9, -.75, Math.PI + .75, .0125, 14, In, (u, w) => PLUME, (u, w) => Math.Max(Ease(2.4, 3.8, u), Ease(.0, .6, -Math.Sin(w))), 1.8, .035, 81);
            for (int k = 0; k < 9; k++) { double x = (k - 4) * .0042, w = -Math.PI / 2 + (k - 4) * .20; var p = Skin(skin, C(0, .236, .062), C(Math.Cos(w), 0, -Math.Sin(w))); Lock(m, p, Sculpt.Unit(C(x * 6, -1, .16)), C(x * 8, 0, 1), .034, .0038, PLUME, .95, .05); } Bill(m, C(0, .326, .098), C(0, .312, .182), .0082, red, red); foreach (int s in new[] { -1, 1 }) Ball(m, .0175 * s, .333, .086, .0022, .0068, .0090, INK); Gem(m, .0185, .334, .086, .0038, C(.10, .08, .07));
            var c = new Coat { Small = PLUMEROOT, Edge = PLUME, Bar = INK, BarEdge = INKEDGE, Long = INK, Ends = INKEDGE }; foreach (int s in new[] { -1, 1 }) Folded(m, C(.062, .222, .050), s, .170, .066, .016, .038, .04, c, 83); Rump(m, .206, -.086, .046, .011, .40, 5, u => Mix(PLUMEROOT, PLUME, u)); Stilts(m, .020, 0, .165, .0042, .034, red, PLUMEROOT);
        }

        static void HeronBird(Sculpt m)
        {
            double[] grey = { .24, .285, .33 }, edge = { .44, .49, .54 }, pale = { .72, .74, .76 }, yellow = { .78, .48, .05 }, leg = { .20, .16, .09 };
            // the neck: forward, up and back again, and forward to the head
            var h = new Hide(new[,] { { -.128, .372, .014, .012, .014 }, { -.102, .372, .036, .026, .034 }, { -.050, .374, .056, .044, .054 }, { .005, .376, .0605, .050, .058 }, { .050, .386, .0510, .046, .050 }, { .084, .408, .0340, .032, .036 }, { .104, .438, .0208, .0198, .0208 }, { .109, .472, .0156, .0150, .0156 }, { .093, .508, .0136, .0130, .0136 }, { .079, .545, .0130, .0125, .0130 }, { .088, .580, .0140, .0135, .0140 }, { .106, .598, .0160, .0150, .0155 } });
            double[] In(double u, double w) => u > 6.2 && -Math.Sin(w) > .80 && Math.Sin(u * 13) > .1 ? INK : Mix(Mix(grey, pale, Ease(.25, .8, -Math.Sin(w))), Mix(C(.60, .62, .65), pale, Ease(-.3, .8, -Math.Sin(w))), Ease(4.0, 5.4, u));
            var head = new Hide(new[,] { { .096, .600, .010, .010, .011 }, { .110, .603, .0190, .016, .018 }, { .134, .603, .0215, .017, .018 }, { .160, .598, .0150, .0125, .013 }, { .174, .595, .0095, .0085, .009 } }); 
            var skin = Skinned(m, .012, .0130, 3000, new Husk(h, In, 6), new Husk(head, (u, w) => Mix(C(.86, .87, .88), INK, Ease(.45, .70, Math.Sin(w)) * Ease(.2, .8, u) * (1 - Ease(.80, .92, Math.Sin(w)) * .9) * Ease(3.4, 2.6, u)))); Coated(m, skin, h, .5, 3.9, -.75, Math.PI + .75, .0145, 14, In, (u, w) => Mix(edge, C(.90, .91, .92), Ease(.25, .8, -Math.Sin(w))), (u, w) => Math.Max(Ease(2.4, 3.8, u), Ease(.0, .6, -Math.Sin(w))), 1.9, .035, 91);
            for (int k = 0; k < 13; k++) { double x = (k - 6) * .0042, w = (k - 6) * .15; var from = C(0, .438 - .006 * (k % 2), .104); var p = Skin(skin, from, C(Math.Sin(w), 0, Math.Cos(w))); var low = Skin(skin, C(0, from[1] - .035, .090), C(Math.Sin(w), 0, Math.Cos(w))); Lock(m, p, Sculpt.Unit(Sculpt.Less(Plus(low, C(Math.Sin(w), 0, Math.Cos(w)), .004), p)), C(Math.Sin(w), 0, Math.Cos(w)), .062, .0036, k % 3 == 1 ? C(.42, .45, .49) : C(.88, .88, .88), .95, .05); }
            Bill(m, C(0, .596, .164), C(0, .588, .268), .0088, yellow, C(.62, .34, .05)); Gem(m, .0185, .606, .148, .0042, C(.86, .66, .04)); foreach (int s in new[] { -1, 1 }) Quill(m, Fowl.Bow(C(.008 * s, .614, .112), C(.012 * s, .616, .074), C(.015 * s, .590, .034), 5), C(1, 0, 0), .0042, u => INK, .1);
            var c = new Coat { Small = grey, Edge = edge, Bar = C(.030, .036, .046), BarEdge = C(.30, .34, .39), Long = C(.055, .065, .080), Ends = C(.030, .034, .042) }; foreach (int s in new[] { -1, 1 }) { Folded(m, C(.063, .396, .066), s, .205, .074, .018, .044, .04, c, 93); for (int k = 0; k < 4; k++) Lock(m, C(s * (.030 + .010 * k), .410 - .010 * k, -.030), Sculpt.Unit(C(s * .10, -.35, -1)), Sculpt.Unit(C(s * .8, .8, 0)), .088, .0040, C(.56, .61, .66), 1, .12, true); }
            Rump(m, .374, -.108, .054, .012, .34, 5, u => Mix(grey, edge, u)); Stilts(m, .025, 0, .335, .0044, .044, leg, C(.46, .49, .52));
        }

        static void CraneBody(Sculpt m)
        {
            double[] grey = { .37, .39, .42 }, edge = { .60, .62, .65 }, leg = { .045, .042, .040 };
            var h = new Hide(new[,] { { -.112, .356, .012, .012, .014 }, { -.090, .357, .032, .027, .034 }, { -.040, .358, .048, .044, .052 }, { .010, .358, .052, .048, .054 }, { .050, .363, .0450, .042, .044 }, { .078, .374, .0340, .033, .034 }, { .087, .394, .0270, .026, .027 }, { .089, .412, .0215, .020, .020 } });
            var skin = Skinned(m, .010, .0280, 1300, new Husk(h, (u, w) => Mix(grey, INK, Ease(5.0, 5.9, u)), 4)); Coated(m, skin, h, .5, 6.0, 0, 2 * Math.PI, .0150, 13, (u, w) => Mix(grey, INK, Ease(5.0, 5.9, u)), (u, w) => Mix(edge, INK, Ease(4.7, 5.7, u)), (u, w) => .7 * Ease(3.6, 5.4, u), 1.9, .045, 101);
            // the long feathers of the arms hang over the tail like a bustle
            for (int k = 0; k < 19; k++) { double x = (Sculpt.Dice(k, 103) - .5) * .058, l = .070 + .055 * Sculpt.Dice(k, 104), up = .010 * Sculpt.Dice(k, 105); Quill(m, Fowl.Bow(C(x * .7, .398 - Math.Abs(x) * .4, -.050 - .02 * Sculpt.Dice(k, 106)), C(x * 1.2, .412 + up, -.100 - l * .35), C(x * 1.6, .372 - l * .75, -.104 - l * .62), 4), C(1, 0, x * 5), .0078, u => Mix(grey, C(.050, .055, .065), Ease(.25, .8, u)), .3); }
            Stilts(m, .022, 0, .325, .0046, .046, leg, grey);
        }
        static void CraneNeck(Sculpt m)
        {
            double[] red = { .60, .045, .035 }, white = { .90, .90, .89 };
            var neck = new Hide(new[,] { { -.006, -.012, .026, .025, .026 }, { .004, .028, .0195, .0185, .019 }, { .008, .080, .0150, .0145, .0145 }, { .001, .135, .0135, .013, .013 }, { -.005, .185, .0135, .013, .013 }, { .001, .225, .0150, .014, .0145 }, { .012, .246, .0170, .015, .016 } });
            neck.Draw(m, 12, 4, (u, w) => Mix(u < .6 ? Mix(C(.37, .39, .42), INK, Ease(.1, .6, u)) : INK, white, Ease(2.0, 3.0, u) * Ease(-.15, .30, Math.Abs(Math.Cos(w)) * .9 + Math.Sin(w) * .55 - .35)));
            var head = new Hide(new[,] { { -.006, .246, .010, .010, .011 }, { .008, .251, .0190, .016, .0175 }, { .030, .252, .0205, .0165, .0175 }, { .052, .247, .0145, .012, .0125 }, { .066, .244, .0090, .008, .0085 } }); head.Draw(m, 12, 2, (u, w) => Mix(Mix(INK, white, Ease(2.2, 1.2, u) * Ease(.2, .6, Math.Abs(Math.Cos(w)))), red, Ease(.80, .93, Math.Sin(w)) * Ease(.6, 1.1, u) * Ease(3.0, 2.3, u)));
            Bill(m, C(0, .244, .056), C(0, .236, .130), .0078, C(.20, .20, .15), C(.42, .40, .32)); Gem(m, .0180, .254, .036, .0038, C(.72, .18, .04));
        }

        static void SwanBird(Sculpt m)
        {
            double[] orange = { .84, .27, .025 };
            var h = new Hide(new[,] { { -.186, .104, .012, .011, .013 }, { -.156, .090, .034, .025, .032 }, { -.098, .066, .056, .042, .052 }, { -.024, .052, .0650, .055, .058 }, { .040, .052, .0620, .054, .054 }, { .080, .070, .0430, .041, .045 }, { .102, .101, .0260, .0245, .0255 }, { .107, .138, .0182, .0172, .0177 }, { .095, .177, .0154, .0148, .0148 }, { .092, .212, .0150, .0145, .0145 }, { .108, .236, .0160, .0150, .0155 } });
            double[] In(double u, double w) => Mix(PLUMEROOT, PLUME, Math.Max(.35 + .3 * Math.Sin(w), Ease(2.6, 4.8, u)));
            var head = new Hide(new[,] { { .098, .238, .010, .010, .011 }, { .112, .243, .0185, .0165, .0175 }, { .138, .243, .0215, .0175, .0180 }, { .160, .236, .0155, .012, .013 }, { .170, .232, .0105, .009, .010 } });
            var skin = Skinned(m, .014, .0145, 2600, new Husk(h, In, 6), new Husk(head, (u, w) => Mix(PLUME, INK, Ease(2.7, 3.3, u)))); Coated(m, skin, h, .5, 3.9, -.3, Math.PI + .3, .0185, 11, In, (u, w) => PLUME, (u, w) => Ease(2.6, 3.8, u), 1.8, .035, 111);
            var bill = new Hide(new[,] { { .160, .235, .0120, .011, .0095 }, { .180, .229, .0110, .0075, .0065 }, { .202, .222, .0122, .0050, .0045 }, { .214, .219, .0070, .0030, .0030 } }); bill.Draw(m, 12, 2, (u, w) => Mix(orange, INK, Math.Max(Ease(2.5, 2.9, u), Ease(.35, .1, u)))); Ball(m, 0, .246, .163, .0062, .0070, .0080, INK); Gem(m, .0188, .246, .146, .0036, C(.06, .04, .03));
            var c = new Coat { Small = PLUMEROOT, Edge = PLUME, Bar = PLUMEROOT, BarEdge = PLUME, Long = C(.84, .83, .78), Ends = PLUME }; foreach (int s in new[] { -1, 1 }) Folded(m, C(.066, .084, .064), s, .222, .078, .022, .042, -.10, c, 113);
            // the ends of the wings rise a little over the back, as a swan at ease carries them
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 5; k++) Quill(m, Fowl.Bow(C(s * (.050 - .006 * k), .092 + .004 * k, -.010 - .012 * k), C(s * (.052 - .007 * k), .128 + .004 * k, -.070 - .010 * k), C(s * (.026 - .004 * k), .124 - .003 * k, -.128 - .008 * k), 4), Sculpt.Unit(C(.75, .60 * s, 0)), .0150, u => Mix(PLUMEROOT, PLUME, .3 + .7 * u), .6);
            Rump(m, .100, -.160, .046, .012, .40, 5, u => PLUME, .12);
        }

        // ---- the peacock, his hen, a feather of his train
        static readonly double[] AZURE = { .010, .075, .42 }, AZUREEDGE = { .025, .22, .74 }, MOSS = { .020, .105, .050 }, GILT = { .24, .33, .050 };
        static void PeacockBird(Sculpt m)
        {
            var h = new Hide(new[,] { { -.118, .208, .015, .014, .016 }, { -.092, .204, .042, .034, .040 }, { -.045, .197, .060, .048, .054 }, { .002, .191, .0645, .056, .062 }, { .038, .198, .0580, .053, .055 }, { .060, .222, .0410, .038, .042 }, { .072, .252, .0290, .0275, .0285 }, { .077, .287, .0225, .0210, .0215 }, { .080, .320, .0205, .0190, .0195 }, { .088, .345, .0208, .0195, .0200 } });
            double Front(double u) => Ease(2.9, 4.2, u); double[] In(double u, double w) => Mix(Mix(MOSS, Mix(AZURE, AZUREEDGE, .5 * Ease(5, 8, u)), Front(u)), C(.012, .030, .040), Ease(.35, .9, -Math.Sin(w)) * (1 - Front(u)));
            var head = new Hide(new[,] { { .068, .352, .011, .011, .013 }, { .081, .356, .0215, .019, .020 }, { .101, .357, .0245, .020, .0205 }, { .119, .352, .0170, .0145, .0150 }, { .130, .348, .0100, .009, .009 } });
            var skin = Skinned(m, .014, .0195, 2200, new Husk(h, In, 6), new Husk(head, (u, w) => AZUREEDGE));
            Coated(m, skin, h, .5, 8.7, 0, 2 * Math.PI, .0165, 14, In, (u, w) => Mix(Mix(GILT, Mix(AZUREEDGE, C(.03, .36, .62), .6 * Ease(6, 4.5, u)), Front(u)), C(.030, .085, .090), Ease(.35, .9, -Math.Sin(w)) * (1 - Front(u))), (u, w) => .35 * Ease(5, 8, u), 1.95, .045, 121);
            Bill(m, C(0, .349, .122), C(0, .339, .148), .0078, C(.62, .56, .44), C(.50, .45, .36), .003);
            foreach (int s in new[] { -1, 1 }) { Ball(m, .0215 * s, .3655, .104, .0030, .0032, .0125, C(.93, .93, .91)); Ball(m, .0222 * s, .3480, .102, .0030, .0048, .0115, C(.93, .93, .91)); } Gem(m, .0225, .3572, .108, .0042, C(.08, .05, .04));
            for (int k = -3; k <= 3; k++) { double x = Math.Sin(k * .19), y = Math.Cos(k * .19); m.Stick(new[] { C(x * .010, .372, .094), C(x * .040, .372 + .036 * y, .090) }, new[] { .0012, .0010 }, C(.05, .12, .35), t => 1, 4); Quill(m, new[] { C(x * .038, .372 + .034 * y, .090), C(x * .047, .372 + .044 * y, .0895), C(x * .058, .372 + .056 * y, .089) }, C(y, -x, 0), .0068, u => Mix(AZUREEDGE, C(.03, .42, .60), u), .9); }
            var c = new Coat { Small = C(.34, .26, .15), Edge = C(.64, .54, .38), Bar = C(.16, .11, .065), BarEdge = C(.56, .46, .31), Long = C(.40, .135, .035), Ends = C(.24, .080, .025) }; foreach (int s in new[] { -1, 1 }) Folded(m, C(.066, .212, .044), s, .170, .072, .018, .038, .02, c, 124);
            Rump(m, .206, -.098, .072, .014, .42, 7, u => Mix(C(.24, .16, .085), C(.44, .32, .19), u)); Stilts(m, .028, .002, .145, .0056, .040, C(.34, .28, .21), C(.10, .075, .055));
        }
        static void PeacockFeather(Sculpt m)
        {
            double[] stem = { .42, .46, .24 }, barb = { .045, .235, .060 }, tip = { .26, .36, .055 }; m.Stick(new[] { C(0, 0, 0), C(0, .25, 0), C(0, .47, 0) }, new[] { .0042, .0032, .0022 }, stem, t => 1, 5);
            for (int k = 0; k < 15; k++) { double y = .085 + .026 * k; foreach (int s in new[] { -1, 1 }) { double l = .040 + .024 * Ease(0, 12, k) + .006 * Sculpt.Dice(k, 131 + s); Lock(m, C(0, y, .0010 * (k % 2)), Sculpt.Unit(C(s * .80, 1, 0)), C(0, 0, 1), l, .0100, Mix(barb, tip, .25 + .5 * (k % 2)), 1.05, -.05, true); } }
            // the eye: a dark heart, blue-green round it, then bronze, then green gold
            double[][] ring = { C(.010, .020, .120), C(.010, .030, .200), C(.015, .34, .36), C(.020, .42, .33), C(.42, .20, .035), C(.52, .30, .045), C(.10, .32, .060), C(.30, .42, .070) }; double[] far = { 0, .30, .34, .56, .60, .80, .84, 1.06 }; const int N = 16;
            for (int up = 1; up >= -1; up -= 2)
            {
                int from = m.Count; for (int r = 0; r < ring.Length; r++) for (int k = 0; k < N; k++) { double w = 2 * Math.PI * k / N, x = Math.Cos(w), y = Math.Sin(w), f = far[r] * (r == ring.Length - 1 && k % 2 == 1 ? .93 : 1), notch = r < 3 && y > 0 ? 1 - .35 * Math.Pow(y, 6) : 1; m.Corner(C(x * .050 * f, .502 + y * (y > 0 ? .055 : .068) * f * notch - (r < 3 ? .004 : 0), (up > 0 ? .0070 : .0010) - .004 * f * f), C(x * .25 * up, y * .25, up), ring[r], up > 0 ? 1 : .62); }
                for (int r = 0; r + 1 < ring.Length; r++) for (int k = 0; k < N; k++) { int a = from + r * N + k, b = from + r * N + (k + 1) % N; if (r > 0) m.Face(a, b, a + N); m.Face(b, b + N, a + N); }
            }
        }
        static void Peahen(Sculpt m)
        {
            double[] brown = { .22, .150, .080 }, edge = { .42, .32, .20 }, pale = { .80, .75, .63 };
            var h = new Hide(new[,] { { -.128, .186, .013, .012, .014 }, { -.098, .184, .034, .028, .034 }, { -.050, .177, .050, .042, .048 }, { -.004, .171, .0555, .050, .055 }, { .032, .173, .0510, .050, .048 }, { .056, .184, .0420, .041, .040 }, { .062, .202, .0320, .031, .032 }, { .063, .220, .0245, .023, .023 } });
            double[] In(double u, double w) => Mix(brown, pale, Ease(.45, .85, -Math.Sin(w)) * Ease(5.2, 4.2, u)); var skin = Skinned(m, .010, .0300, 1400, new Husk(h, (u, w) => Mix(In(u, w), C(.10, .15, .08), Ease(4.6, 5.4, u)), 4)); Coated(m, skin, h, .5, 6.0, 0, 2 * Math.PI, .0155, 13, (u, w) => Mix(In(u, w), C(.10, .15, .08), Ease(4.2, 5.2, u)), (u, w) => Mix(Mix(edge, C(.92, .89, .80), Ease(.45, .85, -Math.Sin(w)) * Ease(5.2, 4.2, u)), C(.26, .30, .16), Ease(4.2, 5.2, u)), (u, w) => .5 * Ease(.4, .9, -Math.Sin(w)), 1.9, .045, 141);
            var c = new Coat { Small = brown, Edge = edge, Bar = C(.15, .10, .055), BarEdge = C(.44, .34, .21), Long = C(.14, .095, .055), Ends = C(.30, .22, .13) }; foreach (int s in new[] { -1, 1 }) Folded(m, C(.057, .190, .040), s, .160, .064, .015, .034, .02, c, 143); Rump(m, .184, -.104, .078, .013, .30, 7, u => u > .85 ? C(.62, .52, .36) : Mix(C(.13, .09, .05), C(.26, .185, .105), u)); Stilts(m, .026, 0, .135, .0052, .036, C(.28, .22, .16), brown);
        }
        static void PeahenHead(Sculpt m)
        {
            double[] green = { .030, .170, .075 }, gloss = { .10, .40, .16 }, brown = { .21, .145, .080 };
            var neck = new Hide(new[,] { { .002, -.024, .032, .030, .030 }, { .014, .008, .0225, .0215, .0215 }, { .020, .042, .0170, .0165, .0165 }, { .024, .072, .0165, .0155, .0155 }, { .032, .090, .0175, .016, .016 } }); neck.Draw(m, 12, 3, (u, w) => green); Tiles(m, neck, .05, 3.2, 0, 2 * Math.PI, 7, 11, (u, w) => green, (u, w) => Mix(gloss, C(.62, .56, .42), Ease(2.2, 3.2, u)), 2.0, .07, 144);
            var head = new Hide(new[,] { { .010, .094, .0095, .009, .011 }, { .022, .097, .0185, .0165, .0175 }, { .040, .098, .0210, .0170, .0180 }, { .056, .093, .0145, .012, .013 }, { .066, .090, .0090, .008, .008 } }); head.Draw(m, 12, 2, (u, w) => Mix(brown, C(.86, .82, .72), Ease(.05, .55, -Math.Sin(w) + .1))); Bill(m, C(0, .091, .058), C(0, .083, .082), .0070, C(.50, .44, .32), C(.40, .35, .26), .003); Gem(m, .0190, .100, .046, .0038, C(.10, .06, .04));
            for (int k = -2; k <= 2; k++) { double x = Math.Sin(k * .22), y = Math.Cos(k * .22); m.Stick(new[] { C(x * .006, .112, .032), C(x * .030, .112 + .026 * y, .028) }, new[] { .0011, .0009 }, brown, t => 1, 4); Quill(m, new[] { C(x * .028, .112 + .024 * y, .028), C(x * .036, .112 + .032 * y, .0276), C(x * .044, .112 + .040 * y, .027) }, C(y, -x, 0), .0055, u => Mix(brown, gloss, .3 + .5 * u), .9); }
        }

        // ---- the pheasant: copper scales with dark edges, a white ring, a green head with red cheeks, a long barred tail
        static void PheasantBird(Sculpt m)
        {
            double[] copper = { .46, .125, .022 }, rim = { .070, .022, .012 }, green = { .012, .075, .055 }, gloss = { .030, .22, .15 }, straw = { .52, .33, .13 };
            var h = new Hide(new[,] { { -.056, .062, .010, .008, .009 }, { -.044, .061, .020, .015, .018 }, { -.018, .057, .0280, .022, .025 }, { .008, .055, .0295, .025, .026 }, { .029, .059, .0255, .024, .024 }, { .040, .072, .0178, .0165, .0178 }, { .045, .086, .0130, .0122, .0128 }, { .048, .099, .0122, .0114, .0114 } });
            double[] In(double u, double w) => u > 6.35 ? Mix(green, gloss, Ease(0, .9, Math.Sin(w))) : u > 5.85 ? C(.93, .92, .88) : Mix(copper, C(.52, .13, .025), Ease(3.4, 4.6, u));
            var head = new Hide(new[,] { { .040, .103, .006, .006, .007 }, { .047, .1045, .0122, .0110, .0115 }, { .058, .1045, .0132, .0110, .0115 }, { .068, .1015, .0092, .0078, .0080 }, { .073, .0995, .0060, .0052, .0052 } });
            var skin = Skinned(m, .006, .0114, 2400, new Husk(h, In, 6), new Husk(head, (u, w) => Mix(green, gloss, Ease(.1, 1, Math.Sin(w)))));
            Coated(m, skin, h, .5, 5.7, 0, 2 * Math.PI, .0072, 13, (u, w) => Mix(C(.60, .20, .035), straw, Ease(2.6, 1.0, u) * Ease(-.1, .6, Math.Sin(w))), (u, w) => rim, (u, w) => 0, 1.9, .05, 151); foreach (int s in new[] { -1, 1 }) Ball(m, .0118 * s, .1035, .0605, .0026, .0056, .0070, C(.68, .025, .020)); Gem(m, .0136, .1055, .0610, .0021, C(.82, .55, .08)); Bill(m, C(0, .1005, .069), C(0, .0965, .0835), .0046, C(.66, .56, .34), C(.56, .47, .28), .0015);
            var c = new Coat { Small = C(.32, .13, .045), Edge = C(.60, .40, .18), Bar = C(.42, .38, .30), BarEdge = C(.66, .58, .42), Long = C(.24, .13, .065), Ends = C(.46, .34, .20), Barred = u => (u * 8 % 1) < .4 ? C(.52, .40, .25) : C(.20, .11, .055) }; foreach (int s in new[] { -1, 1 }) Folded(m, C(.0300, .064, .026), s, .082, .036, .008, .018, .02, c, 153);
            double[] Bars(double u) => (u * 11 % 1) < .22 ? C(.045, .020, .012) : C(.50, .27, .095); foreach (int k in new[] { -2, 2, -1, 1, 0 }) { double x = k * .0045, l = k == 0 ? .142 : .118 - .024 * Math.Abs(k); var at = new List<double[]>(); for (int q = 0; q <= 12; q++) { double t = q / 12.0; at.Add(C(x * (1 + 1.1 * t), .066 + .0012 * (2 - Math.Abs(k)) + .020 * t - .012 * t * t, -.046 - l * t)); } Quill(m, at, C(1, 0, 0), .0078, Bars, .2); }
            Shank(m, .011, .006, .036, .0024, .017, C(.30, .24, .18), copper);
        }

        // ---- the ostriches, drawn along z and turned: he black with white plumes, she brown
        static void OstrichBody(Sculpt m, double[] coat, double[] edge, double[] plume, int seed)
        {
            var h = new Hide(new[,] { { -.205, .600, .030, .030, .034 }, { -.165, .592, .078, .070, .086 }, { -.090, .574, .118, .098, .122 }, { 0, .560, .134, .118, .132 }, { .086, .566, .122, .108, .118 }, { .140, .596, .0920, .088, .088 }, { .161, .642, .0660, .066, .064 }, { .169, .688, .0510, .049, .048 } });
            var skin = Skinned(m, .020, .0800, 1500, new Husk(h, (u, w) => coat, 6)); Coated(m, skin, h, .5, 6.8, 0, 2 * Math.PI, .0330, 17, (u, w) => coat, (u, w) => Mix(edge, coat, .5 * Ease(5.2, 6.6, u)), (u, w) => 0, 2.1, .07, seed);
            // loose plumes over the flanks, a bunch of white ones for a tail
            foreach (int s in new[] { -1, 1 }) Fur(m, h, .8, 5.2, s > 0 ? -.5 : Math.PI + .5, Math.PI / 2, 40, .075, .0125, (u, w) => edge, seed + 2 + s, .9);
            for (int k = 0; k < 26; k++) { double a = k * 2.4, r = Math.Sqrt((k + .5) / 26), x = Math.Cos(a) * r, y = Math.Sin(a) * r, l = .085 + .045 * Sculpt.Dice(k, seed + 5); Quill(m, Fowl.Bow(C(x * .040, .606 + y * .034, -.170), C(x * .078, .640 + y * .056, -.176 - l * .6), C(x * .100, .592 + y * .070, -.178 - l), 4), Sculpt.Unit(C(1, .3 * x, .2 * x)), .0165, u => Mix(Lit(plume, .78), plume, u), 1.2); }
        }
        static void OstrichNeck(Sculpt m, double[] skin, double[] down)
        {
            var neck = new Hide(new[,] { { -.012, -.040, .058, .054, .056 }, { .004, .030, .042, .040, .040 }, { .022, .110, .0315, .031, .031 }, { .022, .210, .0265, .026, .026 }, { .006, .310, .0245, .024, .024 }, { -.004, .410, .0230, .0225, .0225 }, { .002, .480, .0240, .0225, .023 }, { .012, .505, .0270, .024, .025 } });
            neck.Draw(m, 14, 4, (u, w) => Mix(down, skin, Ease(.7, 2.0, u + .3 * Math.Sin(6 * w)))); for (int k = 0; k < 60; k++) { double u = .15 + 2.0 * Math.Pow(Sculpt.Dice(k, 161), 1.3), w = k * 2.4; Lock(m, neck.At(u, w), Sculpt.Unit(C(Math.Cos(w) * .2, -1, Math.Sin(w) * .2)), neck.Out(u, w), .030, .0075, Mix(down, skin, Ease(.6, 2.6, u) * .5), 1.1, .05); }
            var head = new Hide(new[,] { { -.022, .512, .016, .016, .018 }, { -.004, .520, .0300, .027, .029 }, { .024, .523, .0340, .0285, .0295 }, { .052, .515, .0280, .0205, .0215 }, { .068, .510, .0225, .0130, .0150 } }); head.Draw(m, 14, 2, (u, w) => Mix(skin, Lit(skin, 1.25), Math.Sin(w)));
            var bill = new Hide(new[,] { { .058, .512, .0235, .0125, .0125 }, { .084, .507, .0225, .0085, .0085 }, { .106, .502, .0175, .0055, .0060 }, { .118, .499, .0090, .0035, .0040 } }); bill.Draw(m, 12, 2, (u, w) => Mix(C(.68, .46, .27), C(.44, .26, .15), Ease(.1, -.15, Math.Sin(w)) * Ease(.95, .75, -Math.Sin(w)))); Gem(m, .0310, .531, .032, .0098, C(.20, .12, .06));
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 7; k++) { double a = -.9 + .3 * k; Lock(m, C(s * .0325, .531 + .0120 * Math.Cos(a), .032 + .0135 * Math.Sin(a)), Sculpt.Unit(C(s * .75, .75 * Math.Cos(a), .7 * Math.Sin(a))), C(s * .3, 1, 0), .013, .0012, INK, 1, 0, true); } for (int k = 0; k < 12; k++) { double w = k * 2.4; Lock(m, C(Math.Cos(w) * .012, .546, .006 + Math.Sin(w) * .014), Sculpt.Unit(C(Math.Cos(w) * .5, 1, -.5)), C(Math.Cos(w), .3, Math.Sin(w)), .020, .0028, down, 1.2, .1, true); }
        }
        static void OstrichLeg(Sculpt m, double[] skin)
        {
            Func<double, double[]> paint = y => Mix(Lit(skin, 1.12), skin, Ease(-.45, -.1, y)); double[,] row = { { .040, -.004, .036 }, { -.020, 0, .046 }, { -.090, .002, .042 }, { -.160, -.002, .027 }, { -.215, -.008, .0185 }, { -.250, -.014, .0215 }, { -.285, -.012, .0170 }, { -.370, -.004, .0145 }, { -.450, .002, .0155 }, { -.488, .008, .0190 } }; const int S = 10; int n = row.GetLength(0), from = m.Count, first = m.Tri.Count;
            for (int k = 0; k < n; k++) for (int q = 0; q < S; q++) { double w = 2 * Math.PI * q / S; m.Corner(C(Math.Cos(w) * row[k, 2] * .9, row[k, 0], row[k, 1] + Math.Sin(w) * row[k, 2] * 1.1), C(Math.Cos(w), 0, Math.Sin(w)), paint(row[k, 0])); }
            for (int k = 1; k < n; k++) for (int q = 0; q < S; q++) { int a = from + (k - 1) * S + q, b = from + (k - 1) * S + (q + 1) % S; m.Face(a, b, a + S); m.Face(b, b + S, a + S); } m.Light(from, first);
            // two toes, the inner one large with a nail
            m.Stick(new[] { C(-.002, -.488, .006), C(-.006, -.497, .040), C(-.008, -.503, .070) }, new[] { .0190, .0150, .0095 }, skin, t => 1.02, 8); m.Stick(new[] { C(-.008, -.500, .070), C(-.009, -.505, .088) }, new[] { .0075, .0018 }, HOOF, t => 1.3, 6); m.Stick(new[] { C(.006, -.492, .004), C(.020, -.501, .026), C(.026, -.505, .044) }, new[] { .0135, .0105, .0060 }, skin, t => 1.02, 7);
        }
        // a wing held out to the side (along x here; the page turns it): short dark feathers, long loose plumes
        static void OstrichWing(Sculpt m, double[] coat, double[] edge, double[] plume, int seed)
        {
            // built along -x with its front to +z: turned like the other parts it lies along the page's z
            var arm = new List<double[]> { C(.0, 0, .040), C(-.070, .010, .052), C(-.150, .006, .040), C(-.210, -.002, .014) }; m.Stick(arm, new[] { .026, .022, .015, .006 }, coat, t => 1, 8);
            for (int k = 0; k < 13; k++) { double t = k / 12.0, x = -.012 - .205 * t, a = .15 + 1.05 * t * t, l = .150 - .012 * Math.Abs(6 - k) * .6; Quill(m, Fowl.Bow(C(x, .002, .030 - .030 * t), C(x - Math.Sin(a) * l * .5, .016, .010 - Math.Cos(a) * l * .5), C(x - Math.Sin(a) * l * .92, -.020, -Math.Cos(a) * l * .92), 5), C(Math.Cos(a), 0, -Math.Sin(a)), .0200, u => Mix(Lit(plume, .8), plume, u), 1.2); }
            for (int row = 0; row < 3; row++) for (int k = 0; k < 11; k++) { double t = (k + .5 * (row % 2)) / 11, x = -.010 - .190 * t, z = .052 - .016 * t - .024 * row, l = .060; foreach (int up in new[] { 1, -1 }) Tile(m, C(x, up * (.012 - .003 * row), z), Sculpt.Unit(C(-.25 - .3 * t, -.02 * up, -1)), C(0, up, 0), l, .0130, coat, edge, .05); }
        }
        static readonly double[] JET = { .014, .013, .014 }, JETEDGE = { .060, .058, .062 }, WHITEPLUME = { .93, .91, .86 }, UMBER = { .17, .125, .080 }, UMBEREDGE = { .33, .26, .175 }, DUNPLUME = { .56, .49, .38 }, BLUSH = { .62, .33, .28 }, DUN = { .42, .33, .23 };
    }
}
