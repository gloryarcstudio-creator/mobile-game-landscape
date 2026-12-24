// Step U803: the small ones about the houses and at the edge of the wood, drawn anew like the herds (Core/Herds): dogs, cat, goat, rabbits, hare, fox and her cubs. Dogs, cats and hares are painted by
// their own colour when they are drawn, so what is white here takes that colour; tails that wag or curl stay models of their own.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] SNOW = { 1, 1, 1 }, NOSEY = { .018, .014, .013 };
        // both eyes of a beast that looks with coloured ones: iris, pupil (how wide, how high), glint
        static void Gaze(Sculpt m, double x, double y, double z, double r, double[] iris, double wide, double high)
        {
            foreach (int s in new[] { -1, 1 }) { Ball(m, x * s, y, z, r * .62, r, r, iris); Ball(m, (x + r * .30) * s, y, z + r * .14, r * .42, r * high, r * wide, C(.012, .010, .010)); Ball(m, (x + r * .48) * s, y + r * .40, z + r * .42, r * .24, r * .24, r * .24, C(.92, .92, .90)); }
        }
        // what was drawn since that corner, moved
        static void Shift(Sculpt m, int from, Func<double[], double[]> to) { for (int k = from; k < m.Count; k++) { var p = to(C(m.Pos[k * 3], m.Pos[k * 3 + 1], m.Pos[k * 3 + 2])); for (int i = 0; i < 3; i++) m.Pos[k * 3 + i] = p[i]; } }

        // ---- dogs: the stout one of the yard, painted by its own colour, and the brown one that swims and fetches
        static readonly double[,] DPAW = { { .168, 0, .034 }, { .128, 0, .0275 }, { .096, .001, .0210 }, { .073, .002, .0175 }, { .050, 0, .0152 }, { .034, .001, .0156 }, { .022, .006, .0182 }, { 0, .010, .0210 } },
            DHOCK = { { .172, .004, .038 }, { .134, .006, .0325 }, { .102, .003, .0235 }, { .078, -.007, .0178 }, { .054, -.007, .0155 }, { .034, -.001, .0156 }, { .022, .005, .0182 }, { 0, .010, .0210 } };
        static void Dog(Sculpt m)
        {
            double[] saddle = C(.62, .56, .50); var h = new Hide(new[,] { { -.124, .158, .016, .018, .020 }, { -.112, .156, .042, .040, .042 }, { -.075, .152, .059, .052, .055 }, { -.020, .150, .063, .053, .059 }, { .035, .154, .062, .058, .063 }, { .075, .165, .056, .060, .062 }, { .103, .176, .043, .049, .050 }, { .120, .184, .026, .030, .032 } });
            h.Draw(m, 18, 4, (u, w) => Mix(SNOW, saddle, Ease(.35, .62, Math.Sin(w) + .10 * Math.Sin(u * 4)) * Ease(.3, 1.2, u) * Ease(6, 4.8, u)));
            var neck = new Hide(new[,] { { .055, .176, .046, .048, .056 }, { .085, .204, .043, .042, .052 }, { .112, .228, .038, .036, .044 }, { .132, .246, .030, .028, .032 } }); neck.Draw(m, 16, 3, (u, w) => SNOW);
            var head = new Hide(new[,] { { .096, .262, .024, .022, .030 }, { .112, .265, .045, .036, .044 }, { .145, .262, .051, .038, .048 }, { .174, .251, .042, .0325, .042 }, { .196, .238, .032, .0235, .032 }, { .222, .232, .0285, .0215, .027 }, { .243, .231, .024, .018, .022 }, { .254, .231, .014, .011, .013 } });
            head.Draw(m, 18, 4, (u, w) => Mix(SNOW, C(.86, .80, .70), Ease(3.2, 4.2, u))); Ball(m, 0, .2465, .2510, .0140, .0100, .0095, NOSEY); Eyes(m, .0345, .268, .184, .0082); m.Stick(new[] { C(-.020, .2175, .2330), C(-.010, .2125, .2500), C(0, .2150, .2560), C(.010, .2125, .2500), C(.020, .2175, .2330) }, new[] { .0010, .0016, .0017, .0016, .0010 }, C(.16, .10, .085), t => 1, 5);
            Ears(m, C(.045, .291, .140), C(.62, -1, .06), C(.75, .45, .35), .086, .0230, C(.22, .125, .062), C(.30, .17, .10));
            foreach (int s in new[] { -1, 1 }) { Leg(m, .040 * s, .08, DPAW, y => SNOW, SNOW); Leg(m, .040 * s, -.08, DHOCK, y => SNOW, SNOW); }
            // a tuft on its chest and at the cheeks
            for (int k = 0; k < 22; k++) { double u = .5 + 2.0 * Sculpt.Dice(k, 121), w = -Math.PI / 2 + (Sculpt.Dice(k, 122) - .5) * 1.8; double[] p = neck.At(u, w), g = neck.Out(u, w); Lock(m, C(p[0] - g[0] * .004, p[1] - g[1] * .004, p[2] - g[2] * .004), Sculpt.Unit(C(g[0] * .35, -1, g[2] * .35)), g, .034 + .014 * Sculpt.Dice(k, 123), .0095, SNOW, .82 + .25 * Sculpt.Dice(k, 124), 0); }
        }
        // a tail that is held along -z: thin at the root, hair along it, the more the farther
        static void Brush(Sculpt m, double length, double rise, double thick, double hair, double[] a, double[] b, double from, int locks, int seed)
        {
            double[] On(double t) => C(0, rise * t * t, .010 - (length + .010) * t); var at = new List<double[]>(); var wide = new List<double>(); for (int k = 0; k <= 6; k++) { double t = k / 6.0; at.Add(On(t)); wide.Add(thick * (k == 6 ? .35 : .85 + .3 * Math.Sin(Math.PI * t))); } m.Stick(at, wide, a, t => 1, 8);
            for (int k = 0; k < locks; k++) { double t = .12 + .86 * k / (locks - 1), w = k * 2.4; var p = On(t); var g = C(Math.Cos(w), Math.Sin(w), 0); Lock(m, C(p[0] + g[0] * thick * .8, p[1] + g[1] * thick * .8, p[2]), Sculpt.Unit(C(g[0] * .42, g[1] * .42 + rise / length * t, -1)), g, hair * (.70 + .5 * Math.Sin(Math.PI * Math.Min(1, t * .9))) * (.85 + .3 * Sculpt.Dice(k, seed)), thick * .46, t > from ? b : a, .86 + .24 * Sculpt.Dice(k, seed + 1), 0, true); }
        }
        static void DogTail(Sculpt m) => Brush(m, .118, .034, .0125, .036, SNOW, SNOW, 2, 44, 125);
        static readonly double[] TAN = { .52, .215, .055 }, BIB = { .88, .82, .73 };
        static readonly double[,] HPAW = { { .136, 0, .0265 }, { .104, 0, .0210 }, { .078, .001, .0155 }, { .058, .002, .0132 }, { .040, 0, .0118 }, { .028, .001, .0124 }, { .018, .005, .0145 }, { 0, .008, .0165 } },
            HHOCK = { { .140, .004, .0300 }, { .110, .006, .0255 }, { .083, .003, .0180 }, { .062, -.006, .0138 }, { .043, -.006, .0120 }, { .028, -.001, .0124 }, { .018, .004, .0145 }, { 0, .008, .0165 } };
        static void Hound(Sculpt m)
        {
            var h = new Hide(new[,] { { -.115, .127, .012, .014, .016 }, { -.104, .126, .033, .032, .034 }, { -.070, .122, .0465, .043, .046 }, { -.020, .120, .0505, .043, .050 }, { .030, .122, .0505, .046, .055 }, { .070, .130, .046, .048, .054 }, { .096, .138, .035, .040, .042 }, { .110, .144, .021, .024, .026 } });
            h.Draw(m, 18, 4, (u, w) => Mix(Mix(TAN, C(.30, .115, .03), .55 * Ease(.55, .95, Math.Sin(w))), BIB, Ease(.45, .72, -Math.Sin(w)) * Ease(3.0, 4.2, u)));
            var neck = new Hide(new[,] { { .050, .140, .037, .038, .046 }, { .076, .160, .034, .033, .042 }, { .098, .174, .030, .028, .034 }, { .110, .182, .023, .020, .024 } }); neck.Draw(m, 16, 3, (u, w) => Mix(TAN, BIB, Ease(.25, .60, -Math.Sin(w))));
            var head = new Hide(new[,] { { .082, .185, .022, .019, .026 }, { .098, .188, .040, .032, .038 }, { .126, .186, .045, .035, .042 }, { .152, .177, .037, .028, .036 }, { .172, .167, .0255, .0185, .0255 }, { .194, .163, .0225, .0165, .0215 }, { .211, .162, .019, .014, .017 }, { .220, .162, .011, .009, .010 } });
            head.Draw(m, 18, 4, (u, w) => Mix(TAN, BIB, Math.Max(Ease(3.2, 4.1, u), Ease(.90, .97, Math.Sin(w)) * Ease(1.4, 2.2, u)))); Ball(m, 0, .1745, .2170, .0112, .0084, .0082, NOSEY); Eyes(m, .0305, .192, .160, .0074); Ears(m, C(.034, .212, .122), C(.72, -.85, .10), C(.60, .55, .40), .062, .0185, C(.25, .095, .024), C(.36, .17, .07));
            double[] Sock(double y) => Mix(BIB, TAN, Ease(.030, .052, y)); foreach (int s in new[] { -1, 1 }) { Leg(m, .035 * s, .075, HPAW, Sock, BIB); Leg(m, .035 * s, -.075, HHOCK, Sock, BIB); }
            for (int k = 0; k < 18; k++) { double u = .4 + 2.0 * Sculpt.Dice(k, 131), w = -Math.PI / 2 + (Sculpt.Dice(k, 132) - .5) * 1.5; double[] p = neck.At(u, w), g = neck.Out(u, w); Lock(m, C(p[0] - g[0] * .003, p[1] - g[1] * .003, p[2] - g[2] * .003), Sculpt.Unit(C(g[0] * .35, -1, g[2] * .35)), g, .028 + .012 * Sculpt.Dice(k, 133), .0080, BIB, .84 + .2 * Sculpt.Dice(k, 134), 0); }
        }
        static void HoundTail(Sculpt m) => Brush(m, .088, .024, .0090, .030, TAN, BIB, .70, 40, 135);

        // ---- the cat: striped in a darker shade of its own colour
        static readonly double[,] CPAW = { { .078, 0, .0215 }, { .058, 0, .0180 }, { .043, .001, .0150 }, { .032, .001, .0134 }, { .022, .001, .0130 }, { .016, .003, .0140 }, { .010, .005, .0152 }, { 0, .007, .0162 } };
        static void Cat(Sculpt m)
        {
            double[] dim = C(.50, .44, .40), pale = C(1, 1, 1), coat = C(.90, .87, .84); double Band(double u, double much) => much * Ease(.35, .85, Math.Sin(u * 4.6 + .6));
            var h = new Hide(new[,] { { -.122, .070, .014, .016, .018 }, { -.110, .069, .040, .036, .038 }, { -.070, .067, .059, .050, .048 }, { -.020, .066, .062, .049, .049 }, { .025, .070, .055, .049, .048 }, { .055, .080, .045, .044, .046 }, { .075, .090, .030, .030, .034 } });
            h.Draw(m, 20, 6, (u, w) => Mix(Mix(coat, pale, Ease(.2, .8, -Math.Sin(w))), dim, Math.Max(Band(u + .12 * Math.Cos(w * 2), Ease(-.30, .15, Math.Sin(w)) * Ease(.7, 1.3, u)), Ease(.93, .99, Math.Sin(w)))));
            var head = new Hide(new[,] { { .018, .130, .018, .018, .020 }, { .034, .131, .041, .036, .038 }, { .064, .131, .0500, .042, .044 }, { .090, .127, .0460, .035, .039 }, { .106, .121, .0340, .0235, .029 }, { .117, .117, .0210, .0140, .018 } });
            head.Draw(m, 20, 4, (u, w) => { double s = Math.Sin(w), a = Math.Abs(Math.Cos(w)); return Mix(Mix(coat, pale, Math.Max(Ease(3.0, 3.8, u), Ease(.35, .8, -s))), dim, Ease(.60, .9, s) * Ease(3.6, 3.0, u) * Ease(.2, .8, Math.Sin(a * 22 + 1.4))); });
            foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .0220 * s, .1385, .1050, .0100, .0098, .0066, C(.66, .84, .24)); Ball(m, .0228 * s, .1385, .1092, .0032, .0080, .0036, C(.012, .010, .010)); Ball(m, .0256 * s, .1425, .1108, .0022, .0022, .0015, C(1, 1, 1)); Ball(m, .0075 * s, .1130, .1155, .0095, .0072, .0068, pale);
                for (int k = 0; k < 3; k++) { double y = .1165 - .0045 * k; m.Stick(new[] { C(.013 * s, y, .1175), C(.034 * s, y + .003 - .003 * k, .1190), C(.052 * s, y + .004 - .006 * k, .1130) }, new[] { .0007, .0006, .0003 }, pale, t => 1, 3); }
                Leg(m, .035 * s, .06, CPAW, y => Mix(pale, coat, Ease(.015, .030, y)), pale); Leg(m, .035 * s, -.06, CPAW, y => Mix(pale, coat, Ease(.015, .030, y)), pale); Ball(m, .036 * s, .046, -.066, .022, .032, .036, coat);
            }
            Ball(m, 0, .1195, .1215, .0052, .0038, .0034, C(.80, .33, .32)); Ears(m, C(.0275, .160, .060), C(.34, 1, -.06), C(.20, 0, 1), .046, .0205, coat, C(.86, .52, .47));
        }
        static void CatTail(Sculpt m)
        {
            var at = new List<double[]>(); var wide = new List<double>(); for (int k = 0; k <= 10; k++) { double t = k / 10.0; at.Add(C(0, .022 * Math.Sin(t * 4.2) * t, .012 - .160 * t)); wide.Add(k == 10 ? .0050 : .0105 - .0020 * t); } m.Stick(at, wide, C(.90, .87, .84), t => t > .86 ? .56 : 1 - .42 * Ease(.2, .7, Math.Sin(t * 27)), 9);
        }

        // ---- the goat of the pens: its neck goes with the head
        static readonly double[] NANNY = { .86, .82, .74 }, KNEE = { .56, .46, .36 };
        static readonly double[,] GFORE = { { .158, 0, .0260 }, { .122, 0, .0205 }, { .090, .001, .0150 }, { .070, .002, .0130 }, { .046, 0, .0110 }, { .032, .001, .0128 }, { .021, .002, .0121 }, { 0, .005, .0155 } },
            GHIND = { { .162, .004, .0290 }, { .128, .005, .0245 }, { .096, .001, .0175 }, { .074, -.007, .0136 }, { .048, -.003, .0112 }, { .032, .001, .0128 }, { .021, .002, .0121 }, { 0, .005, .0155 } };
        static void Goat(Sculpt m)
        {
            var h = new Hide(new[,] { { -.112, .160, .013, .015, .018 }, { -.102, .157, .033, .033, .036 }, { -.074, .152, .045, .041, .046 }, { -.030, .148, .051, .040, .052 }, { .015, .148, .0505, .041, .052 }, { .055, .151, .0465, .044, .049 }, { .084, .156, .037, .042, .044 }, { .102, .160, .023, .028, .030 } });
            double[] Coat(double u, double w) => Mix(NANNY, C(.62, .52, .40), .7 * Ease(.86, .98, Math.Sin(w))); h.Draw(m, 18, 3, Coat); foreach (int s in new[] { -1, 1 })
            {
                double[] Shin(double y) => Mix(KNEE, NANNY, Ease(.045, .095, y)); Leg(m, .032 * s, .07, GFORE, Shin, HOOF); Leg(m, .032 * s, -.07, GHIND, Shin, HOOF);
                for (int k = 0; k < 26; k++) { double u = .8 + 5.4 * k / 25, w = s > 0 ? -.35 - .55 * Sculpt.Dice(k, 141) : Math.PI + .35 + .55 * Sculpt.Dice(k, 141); double[] p = h.At(u, w), g = h.Out(u, w); Lock(m, C(p[0] - g[0] * .003, p[1], p[2] - g[2] * .003), Sculpt.Unit(C(g[0] * .22, -1, (Sculpt.Dice(k, 142) - .5) * .3)), g, .030 + .014 * Sculpt.Dice(k, 143), .0088, NANNY, .84 + .2 * Sculpt.Dice(k, 144), 0); }
            }
            for (int k = 0; k < 7; k++) { double x = (k - 3) * .0030; Lock(m, C(x, .186, -.100), Sculpt.Unit(C(x * 25, 1, -.30)), Sculpt.Unit(C(x * 30, .2, -1)), .046 + .010 * Sculpt.Dice(k, 145), .0065, NANNY, .9 + .15 * Sculpt.Dice(k, 146), .15, true); }
        }
        static void GoatHead(Sculpt m)
        {
            var neck = new Hide(new[,] { { -.040, -.052, .029, .033, .041 }, { -.018, -.024, .0265, .029, .037 }, { .003, .000, .0225, .024, .029 }, { .015, .013, .0165, .015, .018 } }); neck.Draw(m, 14, 3, (u, w) => NANNY);
            var head = new Hide(new[,] { { -.004, .022, .013, .012, .017 }, { .009, .024, .0250, .019, .026 }, { .034, .016, .0270, .0205, .029 }, { .060, .003, .0210, .0165, .0235 }, { .082, -.007, .0165, .0140, .0175 }, { .099, -.014, .0150, .0125, .0145 }, { .107, -.017, .0095, .0085, .0090 } }); head.Draw(m, 16, 3, (u, w) => Mix(NANNY, C(.66, .47, .40), Ease(4.4, 5.4, u)));
            Gaze(m, .0225, .020, .042, .0066, C(.80, .56, .14), 1.0, .46); Ears(m, C(.0215, .026, .012), C(1, -.30, -.10), C(0, .2, 1), .042, .0110, NANNY, C(.72, .48, .40));
            foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(.0115 * s, .036, .016), C(.0165 * s, .058, .010), C(.0215 * s, .076, -.006), C(.0255 * s, .085, -.027), C(.0285 * s, .083, -.044) }, new[] { .0076, .0070, .0058, .0040, .0012 }, C(.27, .205, .145), t => .85 + .5 * t, 8); Ball(m, .0062 * s, -.0100, .1045, .0024, .0020, .0022, C(.10, .05, .045)); }
            for (int k = 0; k < 9; k++) { double w = k * 2.4; var g = C(Math.Cos(w), 0, Math.Sin(w)); Lock(m, C(g[0] * .004, -.024, .080 + g[2] * .005), Sculpt.Unit(C(g[0] * .10, -1, -.10)), g, .034 + .012 * Sculpt.Dice(k, 147), .0052, C(.74, .67, .56), .9 + .2 * Sculpt.Dice(k, 148), 0, true); }
        }

        // ---- the hare, painted by its colour of the season, and the rabbits of the hutch: half as large, their ears shorter
        static void Hare(Sculpt m) => Hopper(m, SNOW, C(.95, .92, .86), .104, false);
        static void Rabbit(Sculpt m, double r, double g, double b) { int from = m.Count; var c = C(r, g, b); Hopper(m, c, Mix(c, C(.95, .92, .86), .75), .082, true); Shift(m, from, p => C(p[0] * .54, p[1] * .54, (p[2] + .010) * .54)); }
        static void Hopper(Sculpt m, double[] fur, double[] belly, double ear, bool round)
        {
            var h = new Hide(new[,] { { -.124, .070, .016, .018, .018 }, { -.111, .070, .044, .040, .038 }, { -.074, .074, .064, .058, .054 }, { -.025, .078, .064, .053, .056 }, { .020, .083, .054, .047, .052 }, { .052, .094, .042, .041, .046 }, { .072, .106, .030, .033, .036 } }); h.Draw(m, 18, 3, (u, w) => Mix(Mix(fur, C(fur[0] * .80, fur[1] * .77, fur[2] * .74), Ease(.4, .95, Math.Sin(w))), belly, Ease(.35, .85, -Math.Sin(w))));
            var head = new Hide(new[,] { { .034, .140, .016, .016, .020 }, { .050, .142, .036, .033, .036 }, { .080, .140, .0425, .037, .038 }, { .108, .131, .0365, .028, .032 }, { .129, .122, .0260, .0195, .024 }, { .141, .118, .0140, .0110, .013 } }); head.Draw(m, 18, 3, (u, w) => Mix(fur, belly, Math.Max(Ease(3.4, 4.3, u) * .8, Ease(.45, .85, -Math.Sin(w)))));
            Eyes(m, .0385, .147, .092, .0098); Ball(m, 0, .1235, .1440, .0052, .0038, .0034, C(.62, .30, .27)); Ears(m, C(.0155, .168, .066), round ? C(.10, 1, -.10) : C(.17, 1, -.26), C(.45, 0, 1), ear, round ? .0175 : .0165, fur, C(.86, .60, .52)); if (!round) foreach (int s in new[] { -1, 1 }) { var d = Sculpt.Unit(C(.17 * s, 1, -.26)); Ball(m, .0155 * s + d[0] * ear * .93, .168 + d[1] * ear * .93, .066 + d[2] * ear * .93, .0060, .0120, .0044, C(.06, .05, .045)); }
            foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .042 * s, .052, -.064, .0290, .0430, .0480, fur); Ball(m, .046 * s, .0125, -.036, .0150, .0125, .0430, belly); m.Stick(new[] { C(.024 * s, .072, .046), C(.025 * s, .040, .058), C(.024 * s, .010, .060) }, new[] { .0180, .0130, .0095 }, fur, t => 1, 8); Ball(m, .024 * s, .0085, .0680, .0110, .0085, .0165, belly);
                for (int k = 0; k < 3; k++) { double y = .1200 - .0045 * k; m.Stick(new[] { C(.014 * s, y, .1390), C(.036 * s, y + .003 - .003 * k, .1400), C(.054 * s, y + .003 - .006 * k, .1330) }, new[] { .0007, .0006, .0003 }, belly, t => 1, 3); }
            }
            Ball(m, 0, .090, -.126, .0200, .0205, .0180, C(.97, .95, .90)); for (int k = 0; k < 12; k++) { double w = k * 2.4, r = Sculpt.Dice(k, 151); var g = Sculpt.Unit(C(Math.Cos(w), Math.Sin(w), -.5 - r)); Lock(m, C(g[0] * .015, .090 + g[1] * .015, -.126 + g[2] * .013), Sculpt.Unit(C(g[0], g[1] + .5, g[2])), g, .017, .0062, C(.97, .95, .90), .88 + .14 * r, .1, true); }
        }

        // ---- the fox, and her cubs: rounder heads, shorter legs and noses, browner
        static readonly double[] VIXEN = { .70, .175, .030 }, KIT = { .50, .190, .058 }, STOCK = { .050, .030, .024 }, CHIN = { .92, .86, .78 };
        static readonly double[,] FPAW = { { .138, 0, .0255 }, { .107, 0, .0195 }, { .081, .001, .0145 }, { .060, .002, .0122 }, { .040, 0, .0108 }, { .028, .001, .0116 }, { .018, .005, .0134 }, { 0, .008, .0152 } },
            FHOCK = { { .140, .004, .0290 }, { .110, .006, .0245 }, { .084, .003, .0170 }, { .063, -.007, .0128 }, { .043, -.007, .0110 }, { .028, -.001, .0116 }, { .018, .004, .0134 }, { 0, .008, .0152 } };
        static void Fox(Sculpt m) => Fox(m, VIXEN, false);
        static void FoxCub(Sculpt m) => Fox(m, KIT, true);
        static void Fox(Sculpt m, double[] red, bool cub)
        {
            int first = m.Count; var h = new Hide(new[,] { { -.112, .127, .012, .014, .016 }, { -.102, .126, .034, .032, .034 }, { -.066, .122, .0465, .043, .046 }, { -.015, .120, .0490, .043, .049 }, { .035, .122, .0485, .046, .053 }, { .070, .130, .043, .046, .050 }, { .095, .139, .032, .037, .039 }, { .108, .145, .019, .022, .025 } });
            h.Draw(m, 18, 4, (u, w) => Mix(Mix(red, C(red[0] * .72, red[1] * .60, red[2] * .55), Ease(.75, .97, Math.Sin(w))), CHIN, Ease(.55, .85, -Math.Sin(w)))); var neck = new Hide(new[,] { { .052, .138, .035, .036, .042 }, { .078, .155, .032, .031, .039 }, { .100, .168, .028, .026, .031 }, { .110, .174, .022, .019, .023 } }); neck.Draw(m, 16, 3, (u, w) => Mix(red, CHIN, Ease(.10, .45, -Math.Sin(w))));
            foreach (int s in new[] { -1, 1 }) { double[] Black(double y) => Mix(STOCK, red, Ease(.066, .096, y)); Leg(m, .035 * s, .075, FPAW, Black, STOCK); Leg(m, .035 * s, -.075, FHOCK, Black, STOCK); }
            for (int k = 0; k < 24; k++) { double u = .3 + 2.2 * Sculpt.Dice(k, 161), w = -Math.PI / 2 + (Sculpt.Dice(k, 162) - .5) * 1.7; double[] p = neck.At(u, w), g = neck.Out(u, w); Lock(m, C(p[0] - g[0] * .003, p[1] - g[1] * .003, p[2] - g[2] * .003), Sculpt.Unit(C(g[0] * .40, -1, g[2] * .35)), g, .030 + .013 * Sculpt.Dice(k, 163), .0080, CHIN, .84 + .2 * Sculpt.Dice(k, 164), 0); }
            // the brush
            var tail = new Hide(new[,] { { -.284, .104, .007, .007, .007 }, { -.262, .107, .023, .022, .022 }, { -.226, .112, .0345, .032, .033 }, { -.180, .119, .0345, .033, .034 }, { -.134, .126, .0225, .022, .023 }, { -.092, .131, .0140, .014, .015 } }); double[] Tip(double u, double w) => Mix(CHIN, red, Ease(1.25, 1.75, u + .12 * Math.Sin(w * 5))); tail.Draw(m, 16, 4, Tip);
            for (int k = 0; k < 54; k++) { double u = .5 + 3.9 * ((k * .7548777 + .3) % 1), w = 2 * Math.PI * ((k * .5698403) % 1); double[] p = tail.At(u, w), g = tail.Out(u, w); Lock(m, C(p[0] - g[0] * .003, p[1] - g[1] * .003, p[2] - g[2] * .003), Sculpt.Unit(C(g[0] * .30, g[1] * .30 - .12, -1)), g, .030 + .012 * Sculpt.Dice(k, 165), .0085, Tip(u - .25, w), .84 + .26 * Sculpt.Dice(k, 166), .1); }
            int at = m.Count; var head = new Hide(new[,] { { .090, .177, .022, .019, .024 }, { .106, .179, .042, .033, .036 }, { .131, .176, .0490, .0355, .038 }, { .157, .167, .0385, .0265, .031 }, { .179, .158, .0235, .0175, .0225 }, { .206, .152, .0165, .0135, .0165 }, { .230, .151, .0125, .0105, .0120 }, { .240, .151, .0075, .0065, .0075 } });
            head.Draw(m, 20, 4, (u, w) => { double s = Math.Sin(w); return Mix(red, CHIN, Ease(-.02, .22, -s + .28 * Ease(3, 4.6, u) - .10)); }); Ball(m, 0, .1585, .2395, .0098, .0080, .0078, NOSEY); Eyes(m, .0320, .1815, .1610, .0076);
            Ears(m, C(.0275, .202, .116), C(.32, 1, -.04), C(.22, 0, 1), .064, .0225, STOCK, C(.86, .70, .56)); for (int k = 0; k < 12; k++) { int s = k % 2 == 0 ? 1 : -1; double a = (k / 2) / 5.0; Lock(m, C(.043 * s, .176 - .020 * a, .124 + .012 * a), Sculpt.Unit(C(s * .8, -.45 - .5 * a, -.75)), Sculpt.Unit(C(s, .2, .5)), .030, .0085, CHIN, .88 + .16 * Sculpt.Dice(k, 167), .1, true); }
            if (!cub) return; int end = m.Count; for (int k = first; k < end; k++) for (int i = 0; i < 1; i++)
            {
                double x = m.Pos[k * 3], y = m.Pos[k * 3 + 1], z = m.Pos[k * 3 + 2]; if (k >= at) { x *= 1.20; y = .156 + (y - .172) * 1.18; z = .117 + (z - .131) * (z > .165 ? .72 : 1.0) + (z > .165 ? .034 * .28 : 0); } else { y = y < .08 ? y * .70 : .056 + (y - .08) * 1.02; z *= z < -.09 ? .72 : .80; x *= y < .05 ? 1 : 1.08; if (z < -.07 && k > first) z = Math.Max(z, -.212); } m.Pos[k * 3] = x; m.Pos[k * 3 + 1] = y; m.Pos[k * 3 + 2] = z;
            }
        }
    }
}
