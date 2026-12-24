// Step U791: the piles under the houses by the water, the hall and the shops lean a little, and the head of each stuck out of the floor it carries: a brown disc on the boards. The heads end inside the floor
// now, and where one stood at the front there is a pot with flowers.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Stilts
    {
        static readonly string[] POTS = { "hall", "bld_portbank", "bld_store", "bld_house_stilt" };
        public static bool Pots(string key) => Array.Exists(POTS, key.StartsWith);

        static readonly string[] HOUSES = { "hall", "bld_", "palm_", "pass_", "snow_" }; const double INTO = .035, STEP = .016;
        public static bool Own(string key) => Array.Exists(HOUSES, key.StartsWith);

        // p: the three corners of every triangle; move: the corners that go up or down, and by how much: the heads of the piles go into the floor, and the lowest step, which lay just under the grass and showed
        // through it in slivers, comes out; feet: where a head stood, on the floor
        public static void Find(IReadOnlyList<float> p, List<(int corner, double up)> move, List<double[]> feet)
        {
            foreach (var q in Sculpt.Split(p, new float[p.Count]))
            {
                double top = q.Hi[1];
                if (q.Faces == 21 && q.Half(0) < .07 && q.Half(2) < .07 && q.Lo[1] < -.2 && top > .05 && top < .3) { feet.Add(new[] { q.Mid(0), top - .010, q.Mid(2) }); foreach (int k in q.At) if (p[k * 3 + 1] > top - .02) move.Add((k, -INTO)); }
                else if (q.Faces == 12 && q.Half(0) > .1 && q.Half(1) < .04 && top > -.03 && top < .01) foreach (int k in q.At) move.Add((k, STEP - top));
            }
        }

        static double[] C(params double[] c) => c;
        static readonly double[] CLAY = { .56, .19, .07 }, EARTH = { .10, .05, .02 }, LEAF = { .14, .40, .06 }; static readonly double[][] PETAL = { C(.80, .04, .07), C(.93, .88, .80), C(.92, .40, .03), C(.74, .12, .42) };
        public static void Pot(List<double> pos, List<double> nor, List<double> col, List<int> tri, double x, double y, double z, int seed)
        {
            var m = new Sculpt(pos, nor, col, tri); double r = .050 + .008 * Sculpt.Dice(seed, 1); Ornaments.Lathe(m, x, z, new[] { r * .62, y, r * .66, y + .004, r * .92, y + .062, r * 1.08, y + .064, r * 1.10, y + .080, r * .98, y + .082, r * .92, y + .070 }, CLAY, 18, .10, .06); Ornaments.Disc(m, C(x, y + .072, z), r * .94, EARTH, EARTH, 14);
            for (int k = 0; k < 20; k++) { double w = k * 2.4 + seed, q = r * (.15 + .75 * Sculpt.Dice(k, seed)), up = .5 + .9 * Sculpt.Dice(k, seed + 2); Crowns.Blade(m, C(x + Math.Cos(w) * q, y + .072, z + Math.Sin(w) * q), Sculpt.Unit(C(Math.Cos(w), up, Math.Sin(w))), C(-Math.Cos(w) * .3, 1, -Math.Sin(w) * .3), .062 + .022 * Sculpt.Dice(k, seed + 3), LEAF, .78 + .45 * Sculpt.Dice(k, seed + 4)); }
            var c = PETAL[((seed % 4) + 4) % 4]; for (int k = 0; k < 9; k++) { double w = k * 2.4 + seed + .8, q = r * (.10 + .95 * Math.Sqrt(k / 9.0)); Shrubs.Bloom(m, C(x + Math.Cos(w) * q, y + .134 - .030 * k / 9 + .012 * Sculpt.Dice(k, seed), z + Math.Sin(w) * q), Sculpt.Unit(C(Math.Cos(w) * .45, 1, Math.Sin(w) * .45)), .027, 5, c, C(.94, .76, .24), .3, k); }
        }
    }
}
