// The rowan and the apple tree one plants among the decorations (step U1038). The page set three sawn sticks between trunk and crown and stuck round berries on the leaves in fours. Here the
// boughs of Core/Boughs carry the crown, the rowan bears bunches of orange berries that hang from their stalks at the edge of the crown, and the apple tree has its apples where its leaves
// end: as twelve and twelve, for a resident picks the first half of them and then the rest (Core/AppleTrees).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Fruitwood
    {
        public const int BUNCHES = 11, BERRIES = 15, APPLES = 12;                       // of the rowan; of a bunch; of each half of the apple tree
        public const int STILL = 2172;                                                  // the corners of the page's apple tree without its apples
        // the page's balls of leaves: the middle, the halves
        static readonly double[][] ROWAN = { new[] { 0, .95, 0, .300, .240, .300 }, new[] { .17, .84, .07, .200, .200, .200 }, new[] { -.16, .87, -.06, .200, .200, .200 }, new[] { .03, 1.15, -.02, .180, .180, .180 }, new[] { -.04, .86, .17, .170, .170, .170 } };
        static readonly double[][] APPLE = { new[] { 0, .86, 0, .391, .272, .391 }, new[] { .20, .80, .12, .220, .198, .220 }, new[] { -.21, .82, -.06, .230, .207, .230 }, new[] { .04, 1.0, -.05, .220, .198, .220 }, new[] { -.07, .80, .22, .200, .180, .200 }, new[] { .12, .80, -.22, .200, .180, .200 } };
        static List<Sculpt.Part> Balls(double[][] of)
        {
            var r = new List<Sculpt.Part>(); foreach (var b in of) { var q = new Sculpt.Part(); for (int i = 0; i < 3; i++) { q.Lo[i] = b[i] - b[i + 3]; q.Hi[i] = b[i] + b[i + 3]; } r.Add(q); } return r;
        }
        public static List<Sculpt.Part> Crown(bool rowan) => Balls(rowan ? ROWAN : APPLE);
        // a place at the edge of the crown, so high and in that direction from the trunk
        static double[] Edge(List<Sculpt.Part> balls, double y, double w, double more) { double r = Boughs.Rim(balls, new[] { 0, y, 0 }, new[] { Math.Cos(w), 0, Math.Sin(w) }) + more; return new[] { r * Math.Cos(w), y, r * Math.Sin(w) }; }
        public static double[] Bunch(int k) => Edge(Crown(true), .77 + .33 * ((k * .618 + .2) % 1), k * 2.39996 + .5, .030);
        public static double[] Apple(int half, int k) => Edge(Crown(false), .70 + .30 * (((k * 2 + half) * .618 + .1) % 1), (k * 2 + half) * 2.39996 + .3, .012);
        // the page's trunk stays for Core/Boughs, and the balls; the sticks and the fruit go
        public static bool Goes(Sculpt.Part q) => q.Lo[1] > .02 && !(q.Faces == 80 && Math.Max(q.Half(0), q.Half(1)) > .1);
    }

    static partial class Herds
    {
        static readonly double[] ROWANBERRY = { .860, .200, .014 }, UMBEL = { .230, .260, .060 };

        internal static void RowanBunches(Sculpt m)
        {
            for (int k = 0; k < Fruitwood.BUNCHES; k++)
            {
                var at = Fruitwood.Bunch(k); double l = Math.Sqrt(at[0] * at[0] + at[2] * at[2]), ox = at[0] / l, oz = at[2] / l; var knot = C(at[0] + ox * .0120, at[1] + .0040, at[2] + oz * .0120); m.Stick(new[] { C(at[0] - ox * .0500, at[1] + .0260, at[2] - oz * .0500), C(at[0] - ox * .0100, at[1] + .0280, at[2] - oz * .0100), knot }, new[] { .0046, .0040, .0034 }, UMBEL, t => 1, 4);
                for (int b = 0; b < Fruitwood.BERRIES; b++)
                {
                    double r = Math.Sqrt((b + .4) / Fruitwood.BERRIES), w = b * 2.39996 + k, wide = .0400, dx = r * Math.Cos(w), dz = r * Math.Sin(w), size = .0112 + .0024 * Sculpt.Dice(b, k + 7); var o = C(knot[0] + dx * wide + ox * .0060, knot[1] - .0250 - .0170 * r * r - .0140 * Sculpt.Dice(b, k), knot[2] + dz * wide + oz * .0060);
                    if (b % 2 == 0) m.Stick(new[] { knot, C(o[0], o[1] + size * .8, o[2]) }, Even(2, .0016), UMBEL, t => 1.1, 3); var skin = Lit(ROWANBERRY, .84 + .30 * Sculpt.Dice(b, k + 3)); Orb(m, o, size, size * .96, size, y => y < -.8 ? C(.090, .030, .010) : skin, 6, 4);
                }
            }
        }
        // half of the apples; red: with their colour (the picture of the catalogue), else white, for Core/AppleTrees gives them the colour of the season
        internal static void TreeApples(Sculpt m, int half, bool red)
        {
            for (int k = 0; k < Fruitwood.APPLES; k++)
            {
                var at = Fruitwood.Apple(half, k); double r = .0340 + .0060 * Sculpt.Dice(k, half + 41); at[1] -= r; Apple(m, at, r, red ? RIPE : C(.94, .94, .94), red ? SUNNYSIDE : C(1.12, 1.55, 1.10), 50 + k * 2 + half);
            }
        }
    }
}
