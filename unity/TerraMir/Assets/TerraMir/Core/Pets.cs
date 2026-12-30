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

        static void DogTail(Sculpt m) => Flagtail(m, .118, .034, .0125, .0190, SNOW, SNOW, 125);
        static readonly double[] TAN = { .52, .215, .055 }, BIB = { .88, .82, .73 };
        // legs of the dogs of the sled and of some small beasts
        static readonly double[,] HPAW = { { .136, 0, .0265 }, { .104, 0, .0210 }, { .078, .001, .0155 }, { .058, .002, .0132 }, { .040, 0, .0118 }, { .028, .001, .0124 }, { .018, .005, .0145 }, { 0, .008, .0165 } },
            HHOCK = { { .140, .004, .0300 }, { .110, .006, .0255 }, { .083, .003, .0180 }, { .062, -.006, .0138 }, { .043, -.006, .0120 }, { .028, -.001, .0124 }, { .018, .004, .0145 }, { 0, .008, .0165 } };
        static void HoundTail(Sculpt m) => Flagtail(m, .088, .024, .0090, .0135, TAN, BIB, 135);

        static void CatTail(Sculpt m)
        {
            var at = new List<double[]>(); var wide = new List<double>(); for (int k = 0; k <= 10; k++) { double t = k / 10.0; at.Add(C(0, .022 * Math.Sin(t * 4.2) * t, .012 - .160 * t)); wide.Add(k == 10 ? .0050 : .0105 - .0020 * t); } m.Stick(at, wide, C(.90, .87, .84), t => t > .86 ? .56 : 1 - .42 * Ease(.2, .7, Math.Sin(t * 27)), 9);
        }

        // ---- the goat of the pens: its neck goes with the head
        static readonly double[] NANNY = { .86, .82, .74 }, KNEE = { .56, .46, .36 };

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
        static void Fox(Sculpt m) => Fox(m, VIXEN, false);
        static void FoxCub(Sculpt m) => Fox(m, KIT, true);
    }
}
