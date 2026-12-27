// Step U980: the straw roofs of the huts of the Palm Glade (village455.bytes) end in an open ring as wide as a hand: from above one looked through it at the ground, or a fern grew out of it. A sheaf stands on it
// now: a skirt over the straw round the hole, a rope, and the ends of the straw above it. HeadlandArt adds it to the model as it reads it, like the chimneys of the other houses (Core/Flues).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Topknot
    {
        // the ring: its height; it lies in the same place in all of them
        static readonly Dictionary<string, double> AT = new Dictionary<string, double> { { "palm_small", 1.42 }, { "palm_large", 1.52 }, { "palm_hall", 1.52 } };
        public const double X = 0, Z = -.11, HOLE = .034; public const int SIDES = 12;
        static readonly double[] R = { .074, .034, .040, .040, .036, .072 }, Y = { -.035, .045, .050, .072, .078, .165 };      // skirt, rope, ends
        public static ICollection<string> Names => AT.Keys;
        public static bool Has(string mesh) => mesh != null && AT.ContainsKey(mesh);
        public static double Ring(string mesh) => AT[mesh];

        public static List<Flues.Quad> Build(string mesh)
        {
            var L = new List<Flues.Quad>(); double top = AT[mesh]; double[] straw = { .97, .87, .67 }, ends = { 1, .93, .74 }, rope = { .58, .42, .27 }, deep = { .72, .59, .40 };
            double[] P(int ring, int k)
            {
                double a = (k + .5) * 2 * Math.PI / SIDES, r = R[ring], y = Y[ring]; if (ring == R.Length - 1) { r *= .82 + .36 * TerraMath.Hash(k % SIDES, 41); y += .035 * (TerraMath.Hash(k % SIDES, 42) - .5); }      // no two straws are cut alike
                return new[] { X + Math.Sin(a) * r, top + y, Z + Math.Cos(a) * r };
            }
            // the straw's picture: the third tile of the first row in VillageSurfaces; the straws lie along its height
            double[] Uv(double u, double v) => new[] { .2515 + .122 * u, .753 + .244 * v };
            for (int ring = 0; ring + 1 < R.Length; ring++) for (int k = 0; k < SIDES; k++)
            {
                double u = k % 6 / 6.0, v0 = ring < 1 ? .55 : ring < 4 ? .8 : .3, v1 = ring < 1 ? .95 : ring < 4 ? .85 : .75; Add(L, P(ring, k), P(ring, k + 1), P(ring + 1, k + 1), P(ring + 1, k), Uv(u, v0), Uv(u + 1 / 6.0, v0), Uv(u + 1 / 6.0, v1), Uv(u, v1), ring < 1 ? straw : ring < 4 ? rope : ends);
            }
            var middle = new[] { X, top + Y[R.Length - 1] - .045, Z }; for (int k = 0; k < SIDES; k += 2) Add(L, middle, P(R.Length - 1, k), P(R.Length - 1, k + 1), P(R.Length - 1, k + 2), Uv(.5, .1), Uv(.3, .5), Uv(.5, .55), Uv(.7, .5), deep);
            return L;
        }

        // four corners counter-clockwise from outside
        static void Add(List<Flues.Quad> L, double[] a, double[] b, double[] c, double[] d, double[] ua, double[] ub, double[] uc, double[] ud, double[] colour)
        {
            double ux = c[0] - a[0], uy = c[1] - a[1], uz = c[2] - a[2], vx = d[0] - b[0], vy = d[1] - b[1], vz = d[2] - b[2], nx = uy * vz - uz * vy, ny = uz * vx - ux * vz, nz = ux * vy - uy * vx, l = Math.Sqrt(nx * nx + ny * ny + nz * nz);
            L.Add(new Flues.Quad { P = new[] { a, b, c, d }, Uv = new[] { ua, ub, uc, ud }, N = new[] { nx / l, ny / l, nz / l }, C = colour });
        }
    }
}
