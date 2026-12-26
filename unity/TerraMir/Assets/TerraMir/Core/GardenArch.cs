// The arch of the old garden (step U939). It stands between the four old apple trees: the page put it together from four grey boxes, and here nothing at all was drawn of it, though a touch of its cell told
// what it was. Now it is of the stone of the monuments: two pillars of blocks, a ring of wedges with a paler one on top, a doorstep; one stone has come off long ago. Ivy and roses have climbed it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Monuments
    {
        public const string ARCH = "gardenArch"; public const double ARCH_TURN = .3;      // archMesh.rotation.y
        // where it stands. The cells of the monuments and of the old places are kept with the same mark, nine for each; the arch has only its own
        public static IEnumerable<int> Arches(LandShape land)
        {
            if (land.ArtRevision < 455) yield break;
            for (int c = 0; c < land.N; c++) if (land.Obj[c] == Flora.T_ARCH) { int i = c % land.W, j = c / land.W; bool alone = true; for (int z = -1; z <= 1; z++) for (int x = -1; x <= 1; x++) if ((x != 0 || z != 0) && i + x >= 0 && i + x < land.W && j + z >= 0 && j + z < land.H && land.Obj[land.Idx(i + x, j + z)] == Flora.T_ARCH) alone = false; if (alone) yield return c; }
        }
        const double ASTRIDE = .355, ARCHED = .640, AROUND = .345; const int WEDGES = 9;       // the middle of a pillar; where the ring begins, how far its middle is from the ring's own; its stones

        // the ring's middle line, 0 at the right pillar and 1 at the left one; its way out of the ring
        static double[] Bow(double t, double r, double z) => C(Math.Cos(Math.PI * t) * r, ARCHED + Math.Sin(Math.PI * t) * r, z);

        static void GardenStones(Sculpt m)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                double x = s * ASTRIDE; Block(m, x, 0, 0, 1, .142, .132, -.24, .050, DARK, 401 + s); double[] y = { .050, .235, .420, .580 };
                for (int k = 0; k < 3; k++) Block(m, x + .006 * (Sculpt.Dice(k, 403 + s) - .5), 0, 0, 1, .106 - .003 * k, .100 - .003 * k, y[k], y[k + 1] + .004, k == 1 ? PALE : ROCK, 410 + k * 3 + s); Block(m, x, 0, 0, 1, .132, .120, .580, ARCHED + .004, PALE, 421 + s);
            }
            for (int k = 0; k < WEDGES; k++)
            {
                double gap = .010, a = (k + gap) / WEDGES, b = (k + 1 - gap) / WEDGES; bool key = k == WEDGES / 2; double[] p = Bow(a, AROUND, 0), q = Bow(b, AROUND, 0), way = Bow((a + b) / 2, 1, 0); Hewn(m, p, q, C(way[0], way[1] - ARCHED, 0), key ? .098 : .080, key ? .112 : .096, key ? .098 : .080, key ? .112 : .096, key ? PALE : k % 3 == 1 ? DARK : ROCK, 431 + k);
            }
            foreach (var d in new[] { C(-.13, .030, .112), C(.13, .024, .104), C(-.01, .10, .096) }) Block(m, d[0], d[1], 0, 1, d[2], .062, -.20, .024, DARK, 451 + d[0] * 40);
            Hewn(m, C(.50, .052, .34), C(.66, .064, .26), C(0, 1, .15), .070, .084, .062, .078, ROCK, 461); Block(m, -.52, .30, .7, .7, .060, .046, -.10, .052, DARK, 463);      // what has come off
        }

        static readonly double[] ROSE = { .86, .18, .30 }, BLUSH = { .92, .42, .48 };
        // a rose that looks along d: five wide petals, and a smaller round of them within
        static void Rose(Sculpt m, double[] at, double[] d, double r, double[] c, double turn)
        {
            const int N = 15; var side = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .95 ? C(0, 1, 0) : C(1, 0, 0))); var up = Rounding.Cross(d, side);
            for (int round = 0; round < 2; round++)
            {
                double far = round == 0 ? 1 : .56, high = round == 0 ? .22 : .52, deep = round == 0 ? 0 : .14, light = round == 0 ? 1 : .84; int mid = m.Corner(C(at[0] + d[0] * r * deep, at[1] + d[1] * r * deep, at[2] + d[2] * r * deep), d, c, light * .62);
                for (int k = 0; k < N; k++) { double w = 2 * Math.PI * k / N, a = w + turn + round * .6, q = r * far * (.80 + .20 * Math.Abs(Math.Cos(w * 2.5))), h = r * (deep + high); double x = Math.Cos(a), y = Math.Sin(a); m.Corner(C(at[0] + (side[0] * x + up[0] * y) * q + d[0] * h, at[1] + (side[1] * x + up[1] * y) * q + d[1] * h, at[2] + (side[2] * x + up[2] * y) * q + d[2] * h), Sculpt.Unit(C(d[0] - (side[0] * x + up[0] * y) * .4, d[1] - (side[1] * x + up[1] * y) * .4 + .2, d[2] - (side[2] * x + up[2] * y) * .4)), c, light * (1.04 + .10 * Math.Cos(w * 5))); }
                for (int k = 0; k < N; k++) { int a = mid + 1 + k, b = mid + 1 + (k + 1) % N; m.Face(mid, a, b); m.Face(mid, b, a); }
            }
        }

        static void GardenRoses(Sculpt m)
        {
            // up the left pillar and over the ring, on both of its faces; a shorter one on the right
            for (int face = -1; face <= 1; face += 2)
            {
                var g = C(0, 0, face); Ivy(m, C(-ASTRIDE, .01, face * .108), C(-ASTRIDE, .62, face * .108), g, .23, 44, 471 + face); Ivy(m, C(ASTRIDE, .01, face * .108), C(ASTRIDE, .34, face * .108), g, .20, 20, 475 + face);
                for (int k = 0; k < 6; k++) { double a = 1 - k * .095, b = 1 - (k + 1) * .095; Ivy(m, Bow(a, AROUND + .02, face * .104), Bow(b, AROUND + .02, face * .104), g, .19 - .018 * k, 15 - k, 481 + k * 3 + face); }
            }
            for (int k = 0; k < 7; k++) { double a = 1 - k * .10, b = 1 - (k + 1) * .10; var way = Bow((a + b) / 2, 1, 0); Ivy(m, Bow(a, AROUND + .088, 0), Bow(b, AROUND + .088, 0), C(way[0], way[1] - ARCHED, 0), .20, 13, 521 + k); }
            Ivy(m, C(-ASTRIDE - .108, .02, 0), C(-ASTRIDE - .108, .60, 0), C(-1, 0, 0), .20, 26, 541);
            for (int k = 0; k < 26; k++)
            {
                double t = Sculpt.Dice(k, 551), z = (Sculpt.Dice(k, 552) - .5) * .20; int side = k % 3; double r = .030 + .012 * Sculpt.Dice(k, 553); double[] at, g;      // before, behind, on top
                if (t < .30) { double y = .12 + 1.6 * t; g = side == 2 ? C(-1, .2, 0) : C(0, .2, side == 0 ? 1 : -1); at = side == 2 ? C(-ASTRIDE - .122, y, z) : C(-ASTRIDE + z, y, side == 0 ? .124 : -.124); }
                else { double a = 1 - (t - .30) * .92; var way = Bow(a, 1, 0); g = side == 2 ? C(way[0], way[1] - ARCHED, 0) : C(way[0] * .3, (way[1] - ARCHED) * .3, side == 0 ? 1 : -1); at = side == 2 ? Bow(a, AROUND + .104, z) : Bow(a, AROUND + z * .5, side == 0 ? .120 : -.120); }
                Rose(m, at, Sculpt.Unit(g), r, k % 5 == 0 ? CREAM : k % 2 == 0 ? BLUSH : ROSE, k * 1.7);
            }
            for (int k = 0; k < 16; k++) { double a = k * 2.4, s = k % 2 == 0 ? -1 : 1; Courtyard.Tuft(m, s * ASTRIDE + Math.Cos(a) * .165, -.012, Math.Sin(a) * .155, .085 + .05 * Sculpt.Dice(k, 571), 6, k % 5 == 0 ? DRY : GRASS, k + 575); }
        }
    }
}
