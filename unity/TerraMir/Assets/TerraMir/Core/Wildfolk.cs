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

        // ---- baboons
        static readonly double[] BBNFUR = { .275, .215, .105 }, BBNLIGHT = { .46, .37, .19 }, BBNSKIN = { .085, .062, .048 };
        static void BaboonBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.133, .198, .028, .032, .034 }, { -.112, .198, .050, .049, .050 }, { -.050, .198, .057, .055, .058 }, { .020, .208, .061, .065, .064 }, { .080, .220, .064, .072, .072 }, { .125, .228, .047, .054, .056 }, { .146, .232, .030, .034, .036 } }); h.Draw(m, 16, 2, (u, w) => Mix(BBNFUR, BBNLIGHT, .35 * Ease(.3, .9, -Math.Sin(w))));
            Pelt(m, h, .5, 3.0, 0, 2 * Math.PI, 110, .024, .0048, (u, w) => Mix(BBNFUR, BBNLIGHT, Sculpt.Dice(u * 9, w * 7) * .7), 701, .22, .20); Pelt(m, h, 2.8, 5.7, -.6, Math.PI + .6, 170, .046, .0062, (u, w) => Mix(BBNFUR, BBNLIGHT, .15 + .75 * Sculpt.Dice(u * 9, w * 7)), 705, .30, .30); foreach (int s in new[] { -1, 1 }) Orb(m, C(.0190 * s, .1860, -.1240), .0190, .0230, .0150, y => C(.66, .28, .26), 10, 6);
        }
        static void BaboonHead(Sculpt m)
        {
            var h = new Hide(new[,] { { -.020, .024, .028, .030, .031 }, { .002, .030, .0365, .0380, .0370 }, { .028, .031, .0365, .0350, .0350 }, { .050, .022, .0275, .0280, .0290 }, { .072, .012, .0190, .0205, .0235 }, { .098, .008, .0165, .0190, .0215 }, { .120, .007, .0165, .0175, .0195 }, { .134, .006, .0140, .0125, .0160 }, { .139, .005, .0070, .0060, .0080 } });
            h.Draw(m, 18, 4, (u, w) => { double top = Math.Sin(w); return Mix(Mix(BBNFUR, BBNLIGHT, .3), Mix(BBNSKIN, C(.20, .150, .120), .75 * Ease(.55, .95, top) * Ease(3, 4, u)), Math.Max(Ease(3.5, 4.1, u), Ease(2.05, 2.5, u) * Ease(.90, .70, Math.Abs(Math.Cos(w))) * Ease(-.7, -.3, top))); }); Orb(m, C(0, .0535, .0455), .0290, .0070, .0110, y => BBNFUR, 12, 6); Gaze(m, .0150, .0425, .0555, .0068, C(.42, .22, .055), .80, .55);
            foreach (int s in new[] { -1, 1 }) { Ball(m, .0065 * s, .0130, .1355, .0036, .0044, .0040, C(.010, .007, .007)); m.Stick(new[] { C(.0105 * s, .0290, .070), C(.0110 * s, .0240, .096), C(.0095 * s, .0220, .118) }, new[] { .0036, .0046, .0028 }, C(.150, .108, .085), t => 1, 5); m.Stick(new[] { C(0, -.0040, .1380), C(.0125 * s, -.0055, .1270), C(.0160 * s, -.0050, .0980) }, new[] { .0014, .0016, .0010 }, C(.020, .014, .012), t => 1, 4); Orb(m, C(.0365 * s, .0340, -.0010), .0055, .0130, .0110, y => BBNSKIN, 9, 6); for (int k = 0; k < 15; k++) { double a = -1.1 + 2.0 * k / 14; Lock(m, C(.0320 * s, .024 + Math.Sin(a) * .022, .020 - .010 * Math.Abs(Math.Sin(a))), Sculpt.Unit(C(s * .62, Math.Sin(a) * .55 - .1, -.95)), C(s, .2, .4), .038, .0056, Mix(BBNFUR, BBNLIGHT, .3 + .6 * Sculpt.Dice(k, 711)), .9 + .25 * Sculpt.Dice(k, 712), .08, true); } }
        }
        static void BaboonTail(Sculpt m) { m.Stick(new[] { C(0, -.004, .006), C(0, .036, -.018), C(0, .070, -.040), C(0, .084, -.064), C(0, .074, -.084), C(0, .036, -.093), C(0, -.020, -.093), C(0, -.066, -.090) }, new[] { .0130, .0125, .0115, .0105, .0095, .0085, .0075, .0065 }, BBNFUR, t => 1.05 - .1 * t, 8); for (int k = 0; k < 14; k++) { double w = k * 2.4; Lock(m, C(Math.Cos(w) * .004, -.050 - .0012 * k, -.090 + Math.Sin(w) * .004), Sculpt.Unit(C(Math.Cos(w) * .28, -1, Math.Sin(w) * .28)), C(Math.Cos(w), 0, Math.Sin(w)), .030, .0050, BBNSKIN, .9 + .6 * Sculpt.Dice(k, 715), 0, true); } }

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

        // ---- bat-eared foxes
        static readonly double[] OTCFUR = { .33, .245, .150 }, OTCPALE = { .66, .55, .38 }, OTCDARK = { .036, .026, .020 };
        static void BatFoxBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.089, .098, .014, .016, .018 }, { -.072, .098, .031, .033, .034 }, { -.015, .098, .0370, .039, .040 }, { .040, .104, .0355, .040, .041 }, { .076, .118, .0280, .033, .034 }, { .096, .131, .0200, .021, .022 } }); h.Draw(m, 16, 2, (u, w) => Mix(OTCFUR, OTCPALE, Ease(.2, .8, -Math.Sin(w)))); Pelt(m, h, .4, 4.8, -.7, Math.PI + .7, 200, .022, .0036, (u, w) => Mix(OTCFUR, OTCPALE, .15 + .7 * Sculpt.Dice(u * 9, w * 7)), 731, .24, .18);
            var tail = new Hide(new[,] { { -.070, .100, .010, .010, .010 }, { -.095, .096, .0150, .0150, .0150 }, { -.130, .080, .0160, .0160, .0160 }, { -.160, .062, .0120, .0120, .0120 }, { -.172, .054, .0060, .0060, .0060 } }); tail.Draw(m, 9, 2, (u, w) => u > 2.4 ? OTCDARK : OTCFUR); Bush(m, tail, .3, 3.9, 90, .026, .0048, 1, .10, u => u > 2.3 ? OTCDARK : Mix(OTCFUR, OTCPALE, .4), 735);
        }
        static void BatFoxHead(Sculpt m)
        {
            var h = new Hide(new[,] { { -.012, .004, .017, .017, .019 }, { .008, .008, .0255, .0225, .0225 }, { .030, .008, .0245, .0205, .0210 }, { .050, .002, .0170, .0140, .0150 }, { .074, -.002, .0110, .0085, .0095 }, { .092, -.003, .0070, .0055, .0065 }, { .097, -.003, .0035, .0030, .0035 } });
            h.Draw(m, 18, 4, (u, w) => { double top = Math.Sin(w); return Mix(Mix(Mix(OTCFUR, OTCPALE, .6 * Ease(.35, .8, top)), OTCPALE, Ease(.2, .6, -top)), OTCDARK, Math.Max(Ease(1.7, 2.1, u) * Ease(.62, .40, top) * Ease(-.45, -.20, top), Ease(3.0, 3.6, u))); });
            Ball(m, 0, -.0005, .0970, .0056, .0046, .0042, C(.010, .008, .008)); Eyes(m, .0175, .0140, .0440, .0056); Ears(m, C(.0165, .0220, -.0020), C(.44, 1, -.06), C(.26, 0, 1), .080, .0205, OTCDARK, OTCPALE); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 7; k++) Lock(m, C((.0115 + .0024 * k) * s, .0255, .0040), Sculpt.Unit(C(s * (.10 + .10 * k), 1, .16)), C(0, 0, 1), .022, .0030, C(.80, .72, .56), .95, 0, true);
        }

        // ---- the capybara
        static readonly double[] CAPFUR = { .295, .140, .058 }, CAPDARK = { .175, .078, .032 }, CAPLIGHT = { .46, .255, .120 };
        static readonly double[,] CAPLEG = { { .170, 0, .046 }, { .130, .002, .0410 }, { .090, .003, .0310 }, { .060, .002, .0255 }, { .036, .001, .0230 }, { .022, .006, .0260 }, { .014, .012, .0290 }, { 0, .016, .0310 } };
        static void Capybara(Sculpt m)
        {
            var h = new Hide(new[,] { { -.272, .206, .048, .050, .060 }, { -.246, .208, .108, .094, .106 }, { -.150, .213, .146, .120, .126 }, { -.010, .206, .148, .114, .120 }, { .120, .205, .134, .110, .114 }, { .205, .214, .106, .094, .100 }, { .246, .222, .076, .070, .076 } }); h.Draw(m, 20, 3, (u, w) => Mix(CAPFUR, CAPLIGHT, .5 * Ease(.3, .9, -Math.Sin(w))));
            foreach (int s in new[] { -1, 1 }) foreach (double z in new[] { .130, -.145 }) { Leg(m, .080 * s, z, CAPLEG, y => CAPDARK, CAPDARK); for (int k = -1; k <= 1; k++) Ball(m, .080 * s + k * .016, .009, z + .046 - .004 * Math.Abs(k), .0090, .0090, .0140, CAPDARK); } Pelt(m, h, .4, 5.8, -.55, Math.PI + .55, 330, .046, .0050, (u, w) => Mix(CAPFUR, Sculpt.Dice(u * 7, w * 5) > .5 ? CAPLIGHT : CAPDARK, .32 * Sculpt.Dice(u * 5, w * 9)), 741, .12, .16);
        }
        static void CapybaraHead(Sculpt m)
        {
            var h = new Hide(new[,] { { -.034, .008, .060, .062, .066 }, { .015, .016, .0680, .0650, .0700 }, { .080, .014, .0665, .0610, .0670 }, { .140, .004, .0600, .0520, .0580 }, { .186, -.004, .0560, .0470, .0500 }, { .210, -.006, .0470, .0390, .0420 }, { .221, -.007, .0300, .0250, .0270 } }); h.Draw(m, 20, 3, (u, w) => Mix(Mix(CAPFUR, CAPLIGHT, .4 * Ease(.2, .8, -Math.Sin(w))), C(.085, .036, .018), .92 * Ease(3.7, 4.6, u)));
            Pelt(m, h, .3, 3.4, -.5, Math.PI + .5, 90, .030, .0042, (u, w) => Mix(CAPFUR, CAPLIGHT, .28 * Sculpt.Dice(u * 5, w * 9)), 745, .10, .06); foreach (int s in new[] { -1, 1 }) { Ball(m, .0185 * s, .0190, .2170, .0085, .0075, .0065, C(.018, .010, .008)); Ball(m, .0560 * s, .0560, .0900, .0150, .0070, .0190, CAPFUR); m.Stick(new[] { C(0, -.0240, .2240), C(.0280 * s, -.0320, .2120), C(.0520 * s, -.0300, .1700) }, new[] { .0022, .0026, .0014 }, C(.050, .022, .014), t => 1, 4); }
            m.Stick(new[] { C(0, .0080, .2260), C(0, -.0240, .2240) }, new[] { .0018, .0018 }, C(.050, .022, .014), t => 1, 4); Eyes(m, .0610, .0440, .0920, .0098); Ears(m, C(.0470, .0660, .0040), C(.45, 1, -.35), C(.55, .1, 1), .034, .0150, CAPDARK, C(.33, .19, .12)); Whiskers(m, .0440, -.0060, .2030, .055, C(.10, .050, .028), 4);
        }

        // ---- tapirs: the mother dark, her calf in light dashes and dots
        static void TapirOf(Sculpt m, double[] fur, double[] dark, double[] pale, bool calf)
        {
            var h = new Hide(new[,] { { -.408, .440, .066, .070, .080 }, { -.372, .446, .144, .124, .140 }, { -.240, .450, .186, .174, .184 }, { -.050, .426, .178, .160, .172 }, { .140, .422, .170, .160, .170 }, { .270, .438, .130, .134, .150 }, { .330, .452, .100, .108, .122 } }); h.Draw(m, 24, 3, (u, w) => Mix(fur, dark, .5 * Ease(.2, .9, -Math.Sin(w)) + .3 * Dust(u, w, 31)));
            var head = new Hide(new[,] { { .262, .452, .088, .104, .114 }, { .350, .462, .100, .104, .108 }, { .436, .446, .088, .084, .090 }, { .516, .412, .062, .058, .064 }, { .574, .380, .0450, .040, .045 }, { .616, .350, .0360, .034, .040 }, { .642, .330, .0290, .024, .034 }, { .653, .322, .0150, .012, .017 } }); head.Draw(m, 20, 3, (u, w) => Mix(Mix(fur, pale, .22 * Ease(.2, .8, -Math.Sin(w))), dark, .6 * Ease(4.2, 6, u)));
            foreach (int s in new[] { -1, 1 }) { Ball(m, .0110 * s, .3200, .6520, .0070, .0060, .0060, C(.010, .008, .008)); foreach (double z in new[] { .210, -.250 }) Orb(m, C(.098 * s, .350, z), .066, .120, .098, y => fur, 12, 8); m.Stick(new[] { C(.0100 * s, .3300, .588), C(.0420 * s, .3560, .530), C(.0600 * s, .3800, .470) }, new[] { .0030, .0040, .0020 }, C(.010, .008, .008), t => 1, 4); for (int k = 0; k < 3; k++) Crease(m, head, 4.6 + .5 * k, s > 0 ? 1.4 : Math.PI - 1.4, s > 0 ? -.2 : Math.PI + .2, .002, .0040, dark, 751 + k); }
            Eyes(m, .0830, .4720, .4580, .0125); Ears(m, C(.0600, .5360, .3560), C(.42, 1, -.12), C(.50, 0, 1), .078, .0290, dark, C(.34, .23, .19)); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 5; k++) Lock(m, C((.0850 + .0040 * (k - 2)) * s, .5960, .3500 + (k % 2) * .004), Sculpt.Unit(C(s * (.40 + .12 * (k - 2)), 1, 0)), C(0, 0, 1), .020, .0070, C(.86, .81, .72), 1, 0, true);
            for (int k = 0; k < 64; k++) { double t = k / 63.0, u = t < .5 ? 3.0 - 6 * t * .5 : 0; int s = k % 2 * 2 - 1; double[] p = t < .5 ? head.At(.2 + 4.6 * t, Math.PI / 2) : h.At(6.0 - 3.6 * (t - .5), Math.PI / 2); Lock(m, C(s * .006 * Sculpt.Dice(k, 755), p[1] - .006, p[2]), Sculpt.Unit(C(s * (.12 + .3 * Sculpt.Dice(k, 756)), 1, -.65)), C(s, .2, 0), .038, .0070, dark, .8 + .8 * Sculpt.Dice(k, 757), .05, true); }
            m.Stick(new[] { C(0, .460, -.398), C(0, .425, -.420), C(0, .400, -.415) }, new[] { .022, .015, .008 }, fur, t => 1, 7); if (!calf) return;
            int n = 0; foreach (int s in new[] { -1, 1 }) for (int line = 0; line < 5; line++) for (int k = 0; k < 9; k++, n++) { double u = .75 + .60 * k + .30 * (line % 2) + .12 * (Sculpt.Dice(n, 761) - .5), a = 1.20 - .40 * line; if (line % 2 == 0) Streak(m, h, u, s > 0 ? a : Math.PI - a, u + .42, s > 0 ? a - .03 : Math.PI - a + .03, 0, .022, pale, 4, .0020); else Spot(m, h.At(u, s > 0 ? a : Math.PI - a), h.Out(u, s > 0 ? a : Math.PI - a), .0125, 1.2, pale); }
        }
        static void TapirLeg(Sculpt m) { double[] dark = C(.040, .030, .024), claw = C(.020, .016, .014); Limb(m, .306, .0400, dark, dark, .9, null); for (int k = -1; k <= 1; k++) Ball(m, k * .0230, -.2900, .0640 - .006 * Math.Abs(k), .0130, .0150, .0130, claw); }

        // ---- the giant anteater
        static readonly double[] ATRFUR = { .215, .175, .140 }, ATRLIGHT = { .43, .37, .29 }, ATRDARK = { .030, .024, .020 }, ATRWHITE = { .82, .77, .67 };
        static void AnteaterBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.374, .306, .046, .050, .056 }, { -.335, .306, .108, .104, .110 }, { -.200, .306, .148, .138, .145 }, { .000, .306, .155, .142, .150 }, { .170, .316, .134, .130, .136 }, { .290, .331, .096, .096, .100 }, { .400, .336, .079, .078, .080 }, { .500, .325, .0620, .060, .062 }, { .600, .306, .0465, .043, .046 }, { .720, .292, .0345, .031, .033 }, { .820, .288, .0255, .022, .024 }, { .862, .287, .0150, .013, .014 } });
            h.Draw(m, 22, 3, (u, w) => Mix(Mix(ATRFUR, ATRDARK, .8 * Ease(.55, .95, -Math.Sin(w)) * Ease(5.5, 4, u)), ATRLIGHT, .25 * Ease(6, 8, u))); foreach (int s in new[] { -1, 1 })
            {
                double W(double a) => s > 0 ? a : Math.PI - a; Pelt(m, h, .4, 3.0, W(-.35), W(1.5), 130, .070, .0068, (u, w) => Mix(ATRFUR, Sculpt.Dice(u * 7, w * 5) > .5 ? ATRLIGHT : ATRDARK, .6 * Sculpt.Dice(u * 5, w * 9)), 771 + s, .10, .30); Streak(m, h, 5.35, W(-1.05), 2.75, W(1.02), .10 * s, .088, ATRDARK, 18, .0060); Streak(m, h, 5.65, W(-.72), 3.10, W(1.20), .10 * s, .0190, ATRWHITE, 18, .0072); Streak(m, h, 4.75, W(-1.05), 2.45, W(.72), .10 * s, .0150, ATRWHITE, 18, .0072);
                Orb(m, C(.0660 * s, .3650, .5000), .0060, .0080, .0100, y => C(.010, .008, .008), 9, 6); Ball(m, .0600 * s, .3750, .4980, .0100, .0050, .0150, ATRFUR); for (int k = 0; k < 34; k++) { double u = .8 + 3.4 * k / 33; double[] p = h.At(u, W(-.45)), g = h.Out(u, W(-.45)); Lock(m, Plus(p, g, -.004), Sculpt.Unit(C(g[0] * .22, -1, -.35)), g, .085, .0090, Mix(ATRFUR, ATRDARK, Sculpt.Dice(k, 775)), .8 + .5 * Sculpt.Dice(k, 776), 0, true); }
            }
            for (int k = 0; k < 70; k++) { double u = 4.9 - 4.5 * k / 69; double[] p = h.At(u, Math.PI / 2); int s = k % 2 * 2 - 1; Lock(m, C(s * .012 * Sculpt.Dice(k, 777), p[1] - .006, p[2]), Sculpt.Unit(C(s * (.2 + .5 * Sculpt.Dice(k, 778)), .75, -1)), C(s, .3, 0), .070, .0090, Mix(ATRDARK, ATRLIGHT, .8 * Sculpt.Dice(k, 779)), .95, .15, true); }
            Ears(m, C(.0540, .3930, .4400), C(.70, .9, -.30), C(.5, .1, 1), .038, .0170, ATRFUR, C(.27, .20, .16)); foreach (int s in new[] { -1, 1 }) Ball(m, .0080 * s, .2920, .8650, .0040, .0050, .0040, C(.008, .006, .006)); m.Stick(new[] { C(-.0130, .2780, .850), C(0, .2770, .866), C(.0130, .2780, .850) }, new[] { .0018, .0024, .0018 }, ATRDARK, t => 1, 4);
        }
        static void AnteaterLeg(Sculpt m, bool front)
        {
            var h = new Hide(new[,] { { 0, .040, .046, .050, .050 }, { 0, -.050, .0440, .048, .048 }, { .002, -.120, .0385, .042, .042 }, { .002, -.170, .0360, .040, .040 }, { .002, -.210, .0360, .040, .040 }, { .006, -.240, .0400, .048, .042 }, { .008, -.256, .0370, .044, .038 } }); h.Draw(m, 14, 4, (u, w) => front ? (u > 3.0 && u < 4.1 ? ATRDARK : u > 5.0 ? Mix(ATRDARK, ATRFUR, .3) : ATRWHITE) : Mix(ATRDARK, ATRFUR, .35));
            Bush(m, h, .5, front ? 2.8 : 4.4, 50, .045, .0070, 1, .15, u => front ? ATRWHITE : Mix(ATRDARK, ATRFUR, .6), front ? 781 : 785); for (int k = -1; k <= 1; k++) { if (front) m.Stick(new[] { C(k * .0200, -.2380, .0440), C(k * .0210, -.2480, .0660), C(k * .0190, -.2570, .0560) }, new[] { .0095, .0070, .0020 }, C(.075, .060, .050), t => 1, 6); else m.Stick(new[] { C(k * .0190, -.2440, .0480), C(k * .0200, -.2555, .0640) }, new[] { .0075, .0022 }, C(.075, .060, .050), t => 1, 5); }
        }
        static void AnteaterTail(Sculpt m)
        {
            var h = new Hide(new[,] { { .010, .000, .034, .034, .034 }, { -.120, .030, .030, .034, .034 }, { -.280, .034, .026, .030, .030 }, { -.440, .010, .020, .024, .024 }, { -.580, -.040, .013, .015, .015 }, { -.650, -.075, .006, .007, .007 } }); h.Draw(m, 10, 3, (u, w) => ATRFUR);
            for (int k = 0; k < 300; k++) { double u = .15 + 4.7 * ((k * .7548777 + .3) % 1), a = 2 * Math.PI * ((k * .5698403) % 1); double[] p = h.At(u, a), g = h.Out(u, a); double under = Ease(.6, -.6, g[1]); Lock(m, Plus(p, g, -.006), Sculpt.Unit(C(g[0] * .30, g[1] * .35 - .55 * under - .06, -.80 + .25 * under)), g, .110 + .060 * under + .03 * Sculpt.Dice(k, 791), .0098, Mix(Mix(ATRFUR, ATRDARK, Sculpt.Dice(k, 792)), ATRLIGHT, .30 * Sculpt.Dice(k, 793)), .85 + .35 * Sculpt.Dice(k, 794), .10, k % 2 == 0); }
        }

        // ---- mouflons
        static readonly double[] MFLFUR = { .285, .110, .042 }, MFLDARK = { .085, .036, .020 }, MFLWHITE = { .84, .79, .70 };
        static readonly double[,] MFLLEG = { { .230, 0, .0260 }, { .190, .002, .0230 }, { .150, .002, .0150 }, { .118, .002, .0125 }, { .096, .001, .0120 }, { .050, 0, .0090 }, { .030, .001, .0110 }, { .024, .002, .0115 }, { 0, .005, .0145 } };
        static void MouflonBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.167, .264, .018, .024, .030 }, { -.150, .263, .042, .045, .050 }, { -.080, .258, .0520, .055, .058 }, { .000, .256, .0500, .053, .057 }, { .080, .263, .0510, .057, .063 }, { .130, .280, .0400, .048, .055 }, { .160, .298, .0290, .034, .040 } }); h.Draw(m, 18, 3, (u, w) => Mix(Mix(Mix(MFLFUR, MFLDARK, .55 * Ease(.85, 1, Math.Sin(w)) + Ease(3.7, 4.6, u) * Ease(.5, -.2, Math.Sin(w))), MFLWHITE, Ease(.72, .92, -Math.Sin(w)) * Ease(4.6, 3.6, u)), MFLWHITE, Ease(.75, .35, u)));
            foreach (int s in new[] { -1, 1 }) { double W(double a) => s > 0 ? a : Math.PI - a; Blotch(m, h, 2.45, W(.30), .034, 1.0, MFLWHITE, .0014, 801); foreach (double z in new[] { .110, -.110 }) { Orb(m, C(.028 * s, .232, z), .0195, .042, .034, y => z > 0 ? Mix(MFLFUR, MFLDARK, .4) : MFLFUR, 10, 7); Leg(m, .035 * s, z, MFLLEG, y => y > .11 ? Mix(MFLFUR, MFLDARK, .6) : MFLWHITE, C(.030, .022, .018)); } } Pelt(m, h, 3.6, 5.6, Math.PI + .5, 2 * Math.PI - .5, 46, .030, .0056, (u, w) => MFLDARK, 803, .1, .5); m.Stick(new[] { C(0, .292, -.160), C(0, .278, -.176), C(0, .262, -.174) }, new[] { .0095, .0085, .0040 }, MFLDARK, t => 1, 6);
        }
        static void MouflonHead(Sculpt m)
        {
            var neck = new Hide(new[,] { { -.014, -.026, .030, .034, .040 }, { .018, .028, .0275, .031, .036 }, { .048, .080, .0245, .028, .030 }, { .076, .124, .0220, .024, .025 } }); neck.Draw(m, 14, 3, (u, w) => Mix(MFLFUR, MFLDARK, .85 * Ease(.2, .9, -Math.Sin(w)))); Pelt(m, neck, .2, 2.4, Math.PI + .6, 2 * Math.PI - .6, 26, .026, .0052, (u, w) => MFLDARK, 805, .1, .6);
            var head = new Hide(new[,] { { .068, .132, .017, .020, .022 }, { .092, .138, .0285, .0265, .0290 }, { .125, .132, .0280, .0245, .0270 }, { .160, .121, .0230, .0190, .0215 }, { .192, .111, .0210, .0165, .0185 }, { .212, .107, .0160, .0120, .0140 }, { .220, .106, .0090, .0070, .0080 } }); head.Draw(m, 18, 3, (u, w) => Mix(MFLFUR, MFLWHITE, Ease(3.2, 4.0, u))); Eyes(m, .0265, .1430, .1400, .0072); foreach (int s in new[] { -1, 1 }) Ball(m, .0080 * s, .1120, .2180, .0030, .0040, .0030, INK); m.Stick(new[] { C(-.0130, .0995, .2100), C(0, .0985, .2190), C(.0130, .0995, .2100) }, new[] { .0013, .0017, .0013 }, INK, t => 1, 4); Ears(m, C(.0280, .1480, .1000), C(1, -.05, -.25), C(0, .2, 1), .032, .0085, MFLFUR, C(.60, .45, .36));
        }
        // the ram's horns, back and round beside his cheeks, ring by ring
        static void MouflonHorns(Sculpt m) { foreach (int s in new[] { -1, 1 }) { var at = new List<double[]>(); var wide = new List<double>(); const int N = 30; for (int k = 0; k <= N; k++) { double t = (double)k / N, a = 1.05 - 5.0 * -t, r = .046 - .010 * t; at.Add(C((.0200 + .050 * Math.Pow(t, .8)) * s, .122 + Math.Sin(a) * r, .082 + Math.Cos(a) * r)); wide.Add((k == N ? .0020 : .0165 * (1 - .72 * t)) * (k % 2 == 0 ? 1.05 : .93)); } m.Stick(at, wide, C(.47, .345, .205), t => (.72 + .35 * t) * (((int)Math.Round(t * N)) % 2 == 0 ? 1.12 : .82), 9); } }

        // ---- dik-diks
        static readonly double[] DKDFUR = { .37, .245, .140 }, DKDGREY = { .33, .275, .215 }, DKDPALE = { .74, .64, .49 };
        static readonly double[,] DKDLEG = { { .010, 0, .0130 }, { -.020, .001, .0115 }, { -.050, .002, .0070 }, { -.075, .002, .0062 }, { -.095, 0, .0050 }, { -.128, 0, .0046 }, { -.136, .001, .0056 }, { -.139, .001, .0060 }, { -.150, .003, .0075 } };
        static void DikDikBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.107, .173, .011, .013, .016 }, { -.092, .173, .032, .035, .036 }, { -.040, .168, .0415, .047, .050 }, { .020, .166, .0415, .046, .050 }, { .064, .177, .0350, .042, .046 }, { .094, .201, .0255, .031, .036 }, { .116, .228, .0185, .021, .024 } }); h.Draw(m, 16, 3, (u, w) => Mix(Mix(DKDFUR, DKDGREY, Ease(.3, .9, Math.Sin(w))), DKDPALE, Ease(.40, .85, -Math.Sin(w)))); Pelt(m, h, .5, 5.2, -.3, Math.PI + .3, 90, .013, .0024, (u, w) => Mix(DKDFUR, DKDPALE, .45 * Sculpt.Dice(u * 7, w * 9)), 811, .10, .08);
            foreach (int s in new[] { -1, 1 }) { Orb(m, C(.0230 * s, .152, -.066), .0150, .0300, .0230, y => DKDFUR, 10, 7); Orb(m, C(.0215 * s, .152, .058), .0135, .0280, .0190, y => DKDFUR, 10, 7); } m.Stick(new[] { C(0, .186, -.100), C(0, .176, -.120) }, new[] { .0085, .0040 }, DKDFUR, t => 1, 6);
        }
        static void DikDikHead(Sculpt m)
        {
            var h = new Hide(new[,] { { -.014, .000, .0185, .0185, .0205 }, { .010, .004, .0260, .0245, .0250 }, { .038, .000, .0240, .0210, .0230 }, { .064, -.007, .0155, .0130, .0145 }, { .090, -.011, .0125, .0100, .0110 }, { .106, -.012, .0095, .0075, .0085 }, { .114, -.012, .0050, .0040, .0045 } }); h.Draw(m, 16, 3, (u, w) => Mix(Mix(DKDFUR, C(.50, .27, .115), Ease(.4, .9, Math.Sin(w)) * Ease(2, 4, u)), DKDPALE, Ease(.35, .8, -Math.Sin(w)))); foreach (int s in new[] { -1, 1 }) { Orb(m, C(.0195 * s, .0110, .0390), .0052, .0118, .0125, y => C(.66, .56, .42), 10, 7); Ball(m, .0165 * s, -.0020, .0620, .0030, .0040, .0060, INK); Ball(m, .0050 * s, -.0090, .1120, .0024, .0030, .0024, INK); }
            Eyes(m, .0238, .0110, .0400, .0092); Orb(m, C(0, -.0095, .1100), .0075, .0055, .0050, y => C(.045, .030, .025), 9, 6); Ears(m, C(.0175, .0190, -.0060), C(.72, 1, -.10), C(.25, 0, 1), .046, .0135, DKDFUR, C(.80, .70, .58)); for (int k = 0; k < 14; k++) { double w = k * 2.4; Lock(m, C(Math.Cos(w) * .007, .024, .004 + Math.Sin(w) * .006), Sculpt.Unit(C(Math.Cos(w) * .35, 1, -.45 + Math.Sin(w) * .2)), C(Math.Cos(w), 0, Math.Sin(w)), .022, .0034, C(.52, .27, .110), .9 + .3 * Sculpt.Dice(k, 815), .05, true); }
        }
        static void DikDikHorns(Sculpt m) { foreach (int s in new[] { -1, 1 }) { var at = new List<double[]>(); var wide = new List<double>(); for (int k = 0; k <= 8; k++) { double t = k / 8.0; at.Add(C((.0115 + .003 * t) * s, .024 + .044 * t, .006 - .015 * t)); wide.Add((k == 8 ? .0006 : .0052 * (1 - .75 * t)) * (k % 2 == 0 && k < 6 ? 1.12 : .94)); } m.Stick(at, wide, C(.045, .034, .028), t => 1 + .8 * t, 7); } }

        // ---- the donkey, saddled with two baskets
        static readonly double[] OSLFUR = { .300, .265, .235 }, OSLPALE = { .74, .69, .61 }, OSLDARK = { .070, .058, .052 }, OSLRED = { .58, .070, .050 };
        static void DonkeyBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.181, .267, .026, .030, .036 }, { -.165, .265, .051, .050, .054 }, { -.100, .261, .0630, .057, .064 }, { .000, .255, .0600, .056, .062 }, { .090, .257, .0620, .060, .066 }, { .145, .269, .0510, .054, .058 }, { .181, .286, .0350, .038, .042 } }); h.Draw(m, 18, 3, (u, w) => Mix(OSLFUR, OSLPALE, Ease(.55, .90, -Math.Sin(w)))); Streak(m, h, .35, Math.PI / 2, 5.8, Math.PI / 2, 0, .0130, OSLDARK, 26);
            Cloth(m, h, 1.65, 4.05, -.10, Math.PI + .10, .0075, (s, t) => Math.Abs(s - .5) > .32 && Math.Abs(s - .5) < .43 ? C(.88, .53, .055) : Math.Abs(t - .5) > .44 ? C(.88, .53, .055) : Mix(OSLRED, C(.42, .040, .035), .5 + .5 * Math.Sin(t * 60))); foreach (int s in new[] { -1, 1 })
            {
                double W(double a) => s > 0 ? a : Math.PI - a; Crease(m, h, 4.25, W(1.50), W(.10), .004, .0110, OSLDARK, 821); foreach (double z in new[] { .115, -.115 }) Orb(m, C(.034 * s, .232, z), .0240, .046, .042, y => OSLFUR, 10, 7);
                // a basket, woven, with what the donkey brings
                var b = new Hide(new[,] { { -.005, .213, .0110, .034, .034 }, { -.005, .222, .0175, .043, .043 }, { -.005, .252, .0205, .047, .047 }, { -.005, .288, .0225, .050, .050 } }); int from = m.Count; b.Draw(m, 24, 5, (u, w) => ((int)Math.Floor(u * 5 + .01) + (int)Math.Floor(w * 24 / (2 * Math.PI) / 2)) % 2 == 0 ? C(.50, .300, .095) : C(.33, .185, .055)); Shift(m, from, p => C(p[0] + .080 * s, p[1], p[2]));
                var rim = new List<double[]>(); for (int k = 0; k <= 16; k++) { double a = 2 * Math.PI * k / 16; rim.Add(C(.080 * s + Math.Cos(a) * .0225, .2890, -.005 + Math.Sin(a) * .0500)); } m.Stick(rim, Same(17, .0042), C(.27, .145, .042), t => 1, 6); m.Stick(new[] { C(.0800 * s, .291, -.005), C(.0560 * s, .316, -.005), C(.0200 * s, .326, -.005) }, new[] { .0036, .0036, .0036 }, C(.20, .105, .035), t => 1, 5);
            }
            foreach (int k in new[] { 0, 1, 2, 3, 4, 5 }) { int s = k < 3 ? -1 : 1; double z = -.034 + .029 * (k % 3); double[] c = k % 3 == 0 ? C(.30, .54, .095) : k % 3 == 1 ? C(.66, .050, .040) : C(.82, .33, .030); Orb(m, C(.080 * s, .2960, z), .0145, .0140, .0145, y => c, 10, 7); m.Stick(new[] { C(.080 * s, .3080, z), C(.082 * s, .3150, z + .002) }, new[] { .0014, .0010 }, C(.16, .10, .035), t => 1, 4); }
        }
        static double[] Same(int n, double v) { var a = new double[n]; for (int k = 0; k < n; k++) a[k] = v; return a; }
        static void DonkeyHead(Sculpt m)
        {
            var neck = new Hide(new[,] { { -.018, -.018, .030, .036, .042 }, { .016, .042, .0275, .033, .037 }, { .048, .100, .0250, .029, .031 }, { .072, .146, .0230, .024, .025 } }); neck.Draw(m, 14, 3, (u, w) => OSLFUR); var head = new Hide(new[,] { { .056, .162, .018, .022, .026 }, { .080, .166, .0305, .0295, .0330 }, { .115, .147, .0310, .0275, .0330 }, { .150, .113, .0265, .0225, .0270 }, { .182, .083, .0275, .0220, .0245 }, { .204, .064, .0230, .0180, .0200 }, { .213, .057, .0130, .0100, .0110 } });
            head.Draw(m, 18, 3, (u, w) => Mix(OSLFUR, OSLPALE, Math.Max(Ease(3.0, 3.6, u), .7 * Ease(.4, .9, -Math.Sin(w))))); foreach (int s in new[] { -1, 1 }) { Orb(m, C(.0290 * s, .1580, .1080), .0060, .0125, .0145, y => OSLPALE, 10, 6); Ball(m, .0120 * s, .0700, .2060, .0040, .0060, .0040, C(.030, .024, .022)); double W(double a) => s > 0 ? a : Math.PI - a; Crease(m, head, 3.15, W(-Math.PI / 2 + .02), W(Math.PI / 2 - .02), 0, .0085, OSLRED, 0, 9, .0022); Streak(m, head, 3.12, W(.05), 1.15, W(.10), 0, .0070, OSLRED, 7, .0022); Ball(m, .0275 * s, .1120, .1520, .0040, .0060, .0060, C(.75, .56, .16)); }
            Eyes(m, .0315, .1590, .1090, .0076); Ears(m, C(.0190, .1850, .0720), C(.27, 1, -.02), C(.18, 0, 1), .102, .0195, OSLFUR, C(.55, .45, .39)); for (int k = 0; k < 44; k++) { double u = .1 + 2.9 * k / 43; double[] p = neck.At(u, Math.PI / 2); int s = k % 2 * 2 - 1; Lock(m, C(s * .003, p[1] - .002, p[2] + .003), Sculpt.Unit(C(s * .12, .55, -1)), C(s, .2, 0), .027, .0060, OSLDARK, .9 + .5 * Sculpt.Dice(k, 825), 0, true); }
            for (int k = 0; k < 8; k++) Lock(m, C((k - 3.5) * .0022, .1900, .080), Sculpt.Unit(C((k - 3.5) * .09, -.35, 1)), C(0, 1, .4), .030, .0050, OSLDARK, 1.2, .5, true);
        }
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
