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

        // ---- the fox, and her cubs: rounder heads, shorter legs and noses, browner
        static readonly double[] VIXEN = { .70, .175, .030 }, KIT = { .50, .190, .058 }, STOCK = { .050, .030, .024 }, CHIN = { .92, .86, .78 };
        static void Fox(Sculpt m) => Fox(m, VIXEN, false);
        static void FoxCub(Sculpt m) => Fox(m, KIT, true);
    }
}
