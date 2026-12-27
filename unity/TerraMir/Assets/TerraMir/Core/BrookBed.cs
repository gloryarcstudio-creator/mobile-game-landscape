// Step U891: the bed of the mountain brook (Core/Brook). On the page the brook is a ribbon of one width with painted dashes. Here it wells up in a round pool, is now wider, now narrower, tightens and froths where it
// falls over a bank, spreads below the fall and at its mouth, and stones and grass stand along both sides. The water itself is Shaders/Stream, which is told on the corners how steep it is there, how much froth there
// is, how wide the water, and how much of it is left where it runs out into the lake.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class BrookBed
    {
        public const int ACROSS = 9;                                    // corners in a row
        public const double STEP = .06, HEAD = .27, OVER = .018;        // from row to row; how far the pool lies behind the first place of the way and how wide it is; the water over the ground
        const double STEEP = .35, FALL = 1.0;                           // a fall begins at the first slope and is whole at the second

        // one row: its middle, the way to the side, half the width of the water, how steep, how much froth, how much is left; Y: the ground there
        public struct Row { public double X, Z, Sx, Sz, Half, Steep, Froth, Whole, Y; }

        // way: the brook's centre line [x, z] on the page's grid, source first; ground: the height of the land
        public static List<Row> Rows(IReadOnlyList<double[]> way, Func<double, double, double> ground)
        {
            var rows = new List<Row>(); if (way == null || way.Count < 8) return rows; var line = new List<double[]>();
            double bx = way[0][0] - way[4][0], bz = way[0][1] - way[4][1], bl = Math.Max(1e-9, Math.Sqrt(bx * bx + bz * bz)); line.Add(new[] { way[0][0] + bx / bl * (HEAD + .12), way[0][1] + bz / bl * (HEAD + .12) }); foreach (var p in way) line.Add(p);
            for (int n = 0; n < 5; n++) { var w = new List<double[]>(line); for (int k = 1; k + 1 < line.Count; k++) w[k] = new[] { (line[k - 1][0] + 2 * line[k][0] + line[k + 1][0]) / 4, (line[k - 1][1] + 2 * line[k][1] + line[k + 1][1]) / 4 }; line = w; }
            var at = new List<double[]> { line[0] }; double left = STEP;
            for (int k = 1; k < line.Count; k++) { double[] a = line[k - 1], b = line[k]; double l = Math.Sqrt((b[0] - a[0]) * (b[0] - a[0]) + (b[1] - a[1]) * (b[1] - a[1])), s = 0; while (l - s >= left) { s += left; at.Add(new[] { a[0] + (b[0] - a[0]) * s / l, a[1] + (b[1] - a[1]) * s / l }); left = STEP; } left -= l - s; }
            int m = at.Count; if (m < 12) return rows; double length = (m - 1) * STEP; var y = new double[m]; for (int k = 0; k < m; k++) y[k] = Math.Max(LandShape.WATER, LavaBed.Drawn(ground, at[k][0], at[k][1])); double froth = 0;
            for (int k = 0; k < m; k++)
            {
                double[] a = at[Math.Max(0, k - 1)], b = at[Math.Min(m - 1, k + 1)]; double dx = b[0] - a[0], dz = b[1] - a[1], l = Math.Max(1e-9, Math.Sqrt(dx * dx + dz * dz)), s = k * STEP, rest = length - s;
                double slope = (y[Math.Max(0, k - 2)] - y[Math.Min(m - 1, k + 2)]) / (STEP * (Math.Min(m - 1, k + 2) - Math.Max(0, k - 2))), steep = Smooth((slope - STEEP) / (FALL - STEEP)); froth = Math.Max(steep, froth - STEP / .55);      // the froth of a fall drifts on for half a cell
                double run = (.15 + .07 * s / length) * (1 + .16 * Math.Sin(s * 2.3 + 1) + .09 * Math.Sin(s * 5.9)) * (1 - .28 * steep) * (1 + .38 * froth * (1 - steep)), pool = HEAD - .04, mouth = Smooth(1 - rest / .9), half = pool + (run - pool) * Smooth((s - HEAD * 1.2) / .45);
                if (s < HEAD) half *= Math.Sqrt(Math.Max(.02, 1 - (1 - s / HEAD) * (1 - s / HEAD))); half *= 1 + .9 * mouth;
                rows.Add(new Row { X = at[k][0], Z = at[k][1], Sx = -dz / l, Sz = dx / l, Half = half, Steep = steep, Froth = Math.Max(froth, .55 * mouth), Whole = Smooth(rest / .5), Y = y[k] });
            }
            return rows;
        }
        static double Smooth(double t) { t = Math.Max(0, Math.Min(1, t)); return t * t * (3 - 2 * t); }

        // pos: corners in the world (warped); uv: across (-1..1), along in cells; more: steep, froth, half the width, whole
        public static void Water(List<Row> rows, Func<double, double, double> ground, List<double> pos, List<double> uv, List<double> more, List<int> tri)
        {
            for (int k = 0; k < rows.Count; k++)
            {
                var r = rows[k];
                for (int e = 0; e < ACROSS; e++)
                {
                    double u = 2.0 * e / (ACROSS - 1) - 1, x = r.X + r.Sx * r.Half * u, z = r.Z + r.Sz * r.Half * u; pos.Add(x + TerraMath.Wdx(x, z)); pos.Add(Math.Max(LandShape.WATER, LavaBed.Drawn(ground, x, z)) + OVER); pos.Add(z + TerraMath.Wdz(x, z));
                    uv.Add(u); uv.Add(k * STEP); more.Add(r.Steep); more.Add(r.Froth); more.Add(r.Half); more.Add(r.Whole);
                }
                if (k > 0) for (int e = 0; e + 1 < ACROSS; e++) { int q = (k - 1) * ACROSS + e; tri.Add(q); tri.Add(q + 1); tri.Add(q + ACROSS); tri.Add(q + 1); tri.Add(q + ACROSS + 1); tri.Add(q + ACROSS); }
            }
        }

        static readonly double[][] STONES = { new[] { .40, .29, .19 }, new[] { .33, .25, .18 }, new[] { .46, .36, .25 }, new[] { .30, .27, .23 } }, BLADES = { new[] { .13, .30, .05 }, new[] { .19, .36, .06 } };

        // the stones and the grass along both sides; green: whether grass grows there, free: whether a stone may lie there (no house, no path)
        public static void Banks(List<Row> rows, Func<double, double, double> ground, Func<double, double, bool> green, Func<double, double, bool> free, Sculpt m)
        {
            if (rows.Count == 0) return; int last = rows.Count - 1;
            for (int side = -1; side <= 1; side += 2)
            {
                double s = .02 + .05 * side, tuft = .5; for (int n = 0; n < 2000; n++)
                {
                    int k = (int)(s / STEP); if (k >= last - 6) break; var r = rows[k]; double pick = D(n, side + 3), size = pick > .86 || r.Steep > .4 && pick > .55 ? .062 + .040 * D(n, side + 5) : .024 + .026 * D(n, side + 7);
                    double off = r.Half * .97 + size * (.35 + .5 * D(n, side + 9)), x = r.X + r.Sx * off * side, z = r.Z + r.Sz * off * side; s += size * 1.25 + .012 + .075 * D(n, side + 11) * D(n, side + 13);
                    if (free(x, z)) { double y = LavaBed.Drawn(ground, x, z); if (y > LandShape.WATER - .05) Fittings.Pebble(m, new[] { x + TerraMath.Wdx(x, z), y + size * (.02 + .22 * D(n, side + 25)), z + TerraMath.Wdz(x, z) }, size, Shade(STONES[(int)(D(n, side + 15) * 3.99)], .85 + .3 * D(n, side + 17)), n * 7.3 + side); }
                    if (s < tuft) continue; tuft = s + .22 + .9 * D(n, side + 19); double far = off + size + .03 + .05 * D(n, side + 21); x = r.X + r.Sx * far * side; z = r.Z + r.Sz * far * side;
                    if (r.Steep < .5 && free(x, z) && green(x, z)) Courtyard.Tuft(m, x + TerraMath.Wdx(x, z), LavaBed.Drawn(ground, x, z) - .01, z + TerraMath.Wdz(x, z), .13 + .10 * D(n, side + 23), 7, BLADES[n & 1], n * 3.1 + side);
                }
            }
        }
        // which places of the land the water covers, by cells: no grass grows there and nothing lies there (LandShape.Stream)
        public sealed class Wets
        {
            readonly Dictionary<int, List<double[]>> cells = new Dictionary<int, List<double[]>>(); readonly LandShape land;
            public Wets(LandShape land, List<Row> rows)
            {
                this.land = land; if (rows.Count > 0) { X = rows[rows.Count / 2].X; Z = rows[rows.Count / 2].Z; }
                foreach (var r in rows) for (int j = (int)Math.Floor(r.Z - 1); j <= r.Z + 1; j++) for (int i = (int)Math.Floor(r.X - 1); i <= r.X + 1; i++)
                {
                    double nx = Math.Max(i, Math.Min(i + 1, r.X)) - r.X, nz = Math.Max(j, Math.Min(j + 1, r.Z)) - r.Z, far = r.Half + MARGIN; if (!land.Inb(i, j) || nx * nx + nz * nz > far * far) continue;
                    int c = land.Idx(i, j); if (!cells.TryGetValue(c, out var l)) cells[c] = l = new List<double[]>(); l.Add(new[] { r.X, r.Z, far });
                }
            }
            const double MARGIN = .05; public readonly double X, Z;      // a place in the middle of its way
            public bool Wet(double x, double z)
            {
                int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j) || !cells.TryGetValue(land.Idx(i, j), out var l)) return false; foreach (var q in l) if ((q[0] - x) * (q[0] - x) + (q[1] - z) * (q[1] - z) < q[2] * q[2]) return true; return false;
            }
            // how deep in it a place is: 0 at its edge, 1 in the middle (step U972)
            public double Deep(double x, double z)
            {
                int i = (int)Math.Floor(x), j = (int)Math.Floor(z); double most = 0; if (!land.Inb(i, j) || !cells.TryGetValue(land.Idx(i, j), out var l)) return 0; foreach (var q in l) most = Math.Max(most, 1 - Math.Sqrt((q[0] - x) * (q[0] - x) + (q[1] - z) * (q[1] - z)) / q[2]); return most;
            }
            // another number when the water runs through the cell in another way; 0: none does
            public int Key(int c) { if (!cells.TryGetValue(c, out var l)) return 0; int s = l.Count; unchecked { foreach (var q in l) s = s * 31 + (int)(q[0] * 256) * 7 + (int)(q[1] * 256); } return s; }
        }

        static double D(double n, double s) => Sculpt.Dice(n * 1.37 + 11, s + 41);
        static double[] Shade(double[] c, double k) => new[] { c[0] * k, c[1] * k, c[2] * k };
    }
}
