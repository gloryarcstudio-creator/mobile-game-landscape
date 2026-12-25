// Step U773: the bottom of the sea beyond the map. The drawn ground ended with the map's last cell: where an island lies near it, its shallows stopped at a ragged line, and beyond it there was nothing
// to be seen through the clear water. Here the ground goes on: from the height it has at the edge it sinks within REACH cells to the floor of the open sea, a bank that would stand out of the water
// sinks sooner. Step U824: a shelf that lay shallow at the map's edge went on for all of those cells as a wide murky band; it sinks within half of them now. And the made bottom ended eight cells out, where a slanting
// look through the water still reached it: its end was a straight line in the sea. A flat skirt goes on to END. The rim follows the vertices of the edge exactly (LandSurface.S a cell) and goes over to one vertex a cell. SeaFloor's picture of the depth is made of the same heights.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class SeaRim
    {
        public const double REACH = 8, FLOOR = LandShape.WATER - 4.8; public const double END = 22; public const int LENGTH = 32;
        static readonly double[] ROWS = { 0, .5, 1, 1.75, 2.5, 3.25, 4.25, 5.5, 6.75, REACH, END };
        // one piece of it: positions and normals in the ground's own axes (three numbers each), three corners a triangle, counter-clockwise from above; Side: 0 left, 1 right, 2 top, 3 bottom, 4 a corner
        public sealed class Piece { public int Side; public readonly List<double> Pos = new List<double>(), Nor = new List<double>(); public readonly List<int> Tri = new List<int>(); internal readonly List<double> At = new List<double>(); }
        public readonly List<Piece> Pieces = new List<Piece>();
        readonly LandSurface ground; readonly double w, h;

        public SeaRim(LandSurface ground)
        {
            this.ground = ground; w = ground.Land.W; h = ground.Land.H;
            for (int side = 0; side < 4; side++) { int cells = side < 2 ? ground.Land.H : ground.Land.W; for (int k = 0; k < cells; k += LENGTH) Pieces.Add(Strip(side, k, Math.Min(cells, k + LENGTH))); }
            for (int c = 0; c < 4; c++) Pieces.Add(Corner((c & 1) != 0, (c & 2) != 0));
            foreach (var p in Pieces) Fill(p);
        }

        // how high the ground is at this place of the map (in cells, not yet bent), on it or beyond it
        public static double Height(LandSurface g, double x, double z)
        {
            double ex = Math.Max(0, Math.Min(g.Land.W, x)), ez = Math.Max(0, Math.Min(g.Land.H, z)), u = Math.Min(g.NX - 1.001, ex * LandSurface.S), v = Math.Min(g.NZ - 1.001, ez * LandSurface.S); int a = (int)u, b = (int)v, k = b * g.NX + a; double s = u - a, t = v - b; var y = g.Hgt;
            double edge = (y[k] * (1 - s) + y[k + 1] * s) * (1 - t) + (y[k + g.NX] * (1 - s) + y[k + g.NX + 1] * s) * t, away = Math.Sqrt((x - ex) * (x - ex) + (z - ez) * (z - ez)); if (away <= 0) return edge;
            return edge + (Math.Min(edge, FLOOR) - edge) * TerraMath.SStep(0, REACH - 3.8 * TerraMath.SStep(LandShape.WATER - 2.6, LandShape.WATER - 1, edge) - 1.2 * TerraMath.SStep(LandShape.WATER - .7, LandShape.WATER + .3, edge), away);
        }

        // the ground has changed: the heights anew. True: the piece has another shape than before
        public bool Fill(Piece p)
        {
            int n = p.At.Count / 2; bool first = p.Pos.Count == 0, other = first; if (first) for (int i = 0; i < n * 3; i++) { p.Pos.Add(0); p.Nor.Add(0); }
            for (int i = 0; i < n; i++) { var q = Place(p.At[i * 2], p.At[i * 2 + 1]); for (int k = 0; k < 3; k++) { if (Math.Abs(p.Pos[i * 3 + k] - q[k]) > 1e-6) other = true; p.Pos[i * 3 + k] = q[k]; } }
            if (other) for (int i = 0; i < n; i++) { var q = Normal(p.At[i * 2], p.At[i * 2 + 1]); for (int k = 0; k < 3; k++) p.Nor[i * 3 + k] = q[k]; }
            return other;
        }

        double[] Place(double x, double z) => new[] { x + TerraMath.Wdx(x, z), Height(ground, x, z), z + TerraMath.Wdz(x, z) };
        double[] Normal(double x, double z)
        {
            const double D = .15; double[] l = Place(x - D, z), r = Place(x + D, z), u = Place(x, z - D), d = Place(x, z + D); double ax = r[0] - l[0], ay = r[1] - l[1], az = r[2] - l[2], bx = d[0] - u[0], by = d[1] - u[1], bz = d[2] - u[2];
            double nx = by * az - bz * ay, ny = bz * ax - bx * az, nz = bx * ay - by * ax, far = Math.Max(1e-9, Math.Sqrt(nx * nx + ny * ny + nz * nz)); return new[] { nx / far, ny / far, nz / far };
        }

        static int Point(Piece p, double x, double z) { p.At.Add(x); p.At.Add(z); return p.At.Count / 2 - 1; }
        // three corners, turned so that they are counter-clockwise from above (x to the right, z towards the viewer)
        static void Face(Piece p, int a, int b, int c) { double ux = p.At[b * 2] - p.At[a * 2], uz = p.At[b * 2 + 1] - p.At[a * 2 + 1], vx = p.At[c * 2] - p.At[a * 2], vz = p.At[c * 2 + 1] - p.At[a * 2 + 1]; p.Tri.Add(a); if (uz * vx - ux * vz > 0) { p.Tri.Add(b); p.Tri.Add(c); } else { p.Tri.Add(c); p.Tri.Add(b); } }

        Piece Strip(int side, int from, int to)
        {
            const int S = LandSurface.S; var p = new Piece { Side = side }; int cells = to - from; int Put(double along, double away) => side == 0 ? Point(p, -away, along) : side == 1 ? Point(p, w + away, along) : side == 2 ? Point(p, along, -away) : Point(p, along, h + away);
            for (int k = 0; k <= cells * S; k++) Put(from + k / (double)S, 0); int coarse = cells * S + 1; for (int r = 1; r < ROWS.Length; r++) for (int k = 0; k <= cells; k++) Put(from + k, ROWS[r]);
            for (int k = 0; k < cells; k++)
            {
                int a = coarse + k, half = S / 2; for (int i = 0; i < S; i++) Face(p, k * S + i, k * S + i + 1, i < half ? a : a + 1); Face(p, k * S + half, a, a + 1);
                for (int r = 1; r + 1 < ROWS.Length; r++) { int q = coarse + (r - 1) * (cells + 1) + k, o = q + cells + 1; Face(p, q, q + 1, o); Face(p, q + 1, o + 1, o); }
            }
            return p;
        }
        Piece Corner(bool right, bool low)
        {
            var p = new Piece { Side = 4 }; int n = ROWS.Length; foreach (double z in ROWS) foreach (double x in ROWS) Point(p, right ? w + x : -x, low ? h + z : -z);
            for (int b = 0; b + 1 < n; b++) for (int a = 0; a + 1 < n; a++) { int q = b * n + a; Face(p, q, q + 1, q + n); Face(p, q + 1, q + n + 1, q + n); }
            return p;
        }
    }
}
