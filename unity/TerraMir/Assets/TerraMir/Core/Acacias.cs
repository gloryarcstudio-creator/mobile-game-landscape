// Step U1163: umbrella acacias. On the plains of the sands grew the coconut and date palms of the beaches, and the elephants, lions and zebras lived under them as on a holiday shore. Now a palm stands where there is water
// near, and further inland an acacia: a trunk that soon forks, boughs that open like the ribs of an umbrella, and on their ends flat cushions of small leaves, close together, with the sky between them.
// Two of them: a broad low one and one with a second storey. The giraffes browse on them (Core/Giraffes).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Acacias
    {
        public const string TREE = "acacia"; public const int LOOKS = 2, WATER = 3; public const string NAME = "Зонтичная акация";      // no nearer to water than so many cells
        static readonly double[] BARK = { .300, .205, .125 }, DEEP = { .125, .235, .046 }, PALE = { .300, .425, .085 }, HEART = { .110, .195, .042 };

        // does the tree on this cell belong to the plains, away from the water. The page's world has none
        public static bool On(LandShape land, int c)
        {
            if (land.Climate == null || land.Climate[c] != Dweller.SAND || Flora.TreeZone(c, land.W, land.ArtRevision) != Palms.TREE) return false; int i = c % land.W, j = c / land.W;
            for (int b = j - WATER; b <= j + WATER; b++) for (int a = i - WATER; a <= i + WATER; a++) if (!land.Inb(a, b) || land.Heights[land.Idx(a, b)] < 1) return false; return true;
        }
        public static int Look(int i, int j) => TerraMath.Hash(i * 1.9 + 31, j * 2.7 + 17) < .55 ? 0 : 1;
        public static string Key(int look) => look == 0 ? TREE : TREE + look;
        // the kind of tree on a cell for those who ask how high its crown is and where its trunk (Core/Canopy, Core/Boles)
        public static string Kind(LandShape land, int c) => land.Obj[c] == Flora.T_TREE && On(land, c) ? Key(Look(c % land.W, c / land.W)) : null;

        // a cushion of the crown: how far out and which way, how high, how wide, how thick
        sealed class Pad { public double X, Y, Z, Wide, High; }
        static double[] C(double x, double y, double z) => new[] { x, y, z };

        // far: for a tree a long way off, about a quarter of the triangles
        public static Greenery Make(int look, bool far)
        {
            var g = new Greenery(); var m = new Sculpt(g.Pos, g.Nor, g.Col, g.Tri); double Dice(double k, int s) => Sculpt.Dice(k, 1163 + look * 40 + s); var pads = new List<Pad>();
            double fork = look == 0 ? .44 : .60, top = look == 0 ? 1.40 : 1.62, reach = look == 0 ? .60 : .52; double[] foot = C(0, -.06, 0), mid = look == 0 ? C(.035, .20, -.020) : C(-.030, .28, .025), end = look == 0 ? C(.010, fork, .015) : C(.030, fork, -.010);
            if (far) g.Wood(new[] { foot, mid, end }, new[] { .092, .064, .058 }, BARK, 5, 3, t => .80 + .25 * t); else Barks.Trunk(m, g.Bark, foot, mid, end, new[] { .086, .066, .062 }, BARK, 3 + look, .8); g.Bark.Finer(0, 1.9);
            // three or four boughs leave the trunk, and each forks again into three
            int n = look == 0 ? 4 : 3; for (int k = 0; k < n; k++)
            {
                double w = 2 * Math.PI * (k + .30 * (Dice(k, 1) - .5)) / n + .4, r = reach * (.92 + .16 * Dice(k, 2)), cx = Math.Cos(w), cz = Math.Sin(w), out1 = r * (.44 + .10 * Dice(k, 3)), high = fork + (top - fork) * (.50 + .12 * Dice(k, 4)), open = 2 * Math.PI / n / 3;
                double[] from = C(end[0] - cx * .015, fork - .06 - .06 * (k % 2), end[2] - cz * .015), elbow = C(end[0] + cx * out1, high, end[2] + cz * out1); Bough(new[] { from, C(end[0] + cx * out1 * .42, fork + (high - fork) * .36, end[2] + cz * out1 * .42), elbow }, .046 + .008 * Dice(k, 5), .030, 11 + k);
                for (int q = -1; q < 2; q++)
                {
                    int id = k * 3 + q; double v = w + q * open * (.94 + .20 * Dice(id, 6)), s = r * (q == 0 ? 1.12 : .98) * (.92 + .16 * Dice(id, 7)), h = top - .10 - .05 * Dice(id, 8) + (q == 0 ? -.02 : .015); double[] tip = C(Math.Cos(v) * s, h, Math.Sin(v) * s);
                    Bough(new[] { C(elbow[0] - cx * .02, high - .035, elbow[2] - cz * .02), C(elbow[0] + (tip[0] - elbow[0]) * .52, high + (h - high) * .70, elbow[2] + (tip[2] - elbow[2]) * .52), tip }, .023, .007, 31 + id); pads.Add(new Pad { X = tip[0] * 1.02, Y = h + .045, Z = tip[2] * 1.02, Wide = .205 + .06 * Dice(id, 9), High = .056 });
                }
                // and one to the middle
                if (k % 2 == 0) { double s = r * .20, v = w + .7, h = top - .03 + .03 * Dice(k, 10); if (!far) Bough(new[] { C(elbow[0] * .8, high - .10, elbow[2] * .8), C(elbow[0] * .75, (high + h) / 2, elbow[2] * .75), C(Math.Cos(v) * s, h, Math.Sin(v) * s) }, .018, .006, 61 + k); pads.Add(new Pad { X = Math.Cos(v) * s, Y = h + .03, Z = Math.Sin(v) * s, Wide = .24 + .04 * Dice(k, 11), High = .054 }); }
            }
            // the second storey: a bough that left the trunk lower
            if (look == 1) { double w = 2.1, h = .98; Bough(new[] { C(-.01, .42, 0), C(Math.Cos(w) * .22, .70, Math.Sin(w) * .22), C(Math.Cos(w) * .44, .90, Math.Sin(w) * .44), C(Math.Cos(w) * .60, h, Math.Sin(w) * .60) }, .036, .009, 91); pads.Add(new Pad { X = Math.Cos(w) * .60, Y = h + .045, Z = Math.Sin(w) * .60, Wide = .23, High = .052 }); pads.Add(new Pad { X = Math.Cos(w + .55) * .50, Y = h + .02, Z = Math.Sin(w + .55) * .50, Wide = .17, High = .046 }); }
            int no = 0; foreach (var p in pads)
            {
                int seed = 1200 + look * 60 + no++; double deep = p.Wide * (.86 + .22 * Dice(no, 11)), k = .88 + .24 * Dice(no, 12); var hue = C(PALE[0] * k, PALE[1] * k, PALE[2] * k);
                Features.Ball(C(p.X, p.Y - p.High * .15, p.Z), C(p.Wide * .84, 0, 0), C(0, p.High * .62, 0), C(0, 0, deep * .84), 1, 1, 1, (q, o) => m.Corner(q, o, HEART, .80 + .45 * Math.Max(0, o[1])), g.Tri, far ? 6 : 9, 3); g.Cushion(C(p.X, p.Y, p.Z), C(p.Wide, p.High, deep), far ? .245 : .104, seed, DEEP, hue);
            }
            return g;
            void Bough(double[][] at, double thick, double thin, int seed) { int last = at.Length - 1; var wide = new double[at.Length]; for (int q = 0; q <= last; q++) wide[q] = thick + (thin - thick) * q / last; if (far && thick < .03) { at = new[] { at[0], at[last] }; wide = new[] { thick, thin }; } g.Wood(at, wide, BARK, far ? thick < .03 ? 3 : 4 : thick < .03 ? 5 : 7, seed, t => .86 + .16 * t, null, thick > .03 ? 2.0 : 2.8); }
        }

        // what Foliage.shader draws on each corner: three numbers, its place in the picture and which picture
        public static List<float> Twig(Greenery g)
        {
            var of = new float[g.Pos.Count]; for (int k = 0; k < g.Bark.At.Count; k++) Put(g.Bark, k, Barks.CARD); for (int k = 0; k < g.Card.At.Count; k++) Put(g.Card, k, Corollas.CARD); return new List<float>(of);
            void Put(Barks.Coat coat, int k, float card) { int v = coat.At[k] * 3; of[v] = (float)coat.U[k]; of[v + 1] = (float)coat.V[k]; of[v + 2] = card; }
        }
    }
}
