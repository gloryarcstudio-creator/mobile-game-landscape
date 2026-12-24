// Step U762: the sea laps every beach of the new island. A small wave comes in from the water along a stretch of the shore, runs up the sand, thins and drains back; a few of them are about wherever
// the camera looks at a coast, more in a strong wind. The shore is where the ground goes under the water as it is drawn, followed step by step from a cell beside open water; a cliff, a building or
// a bridge ends the stretch. How high the ground lies across it is measured once, when the wave is born. Also takes the waves of Core/Surf, whose foam was a row of balls (Surf.Shore).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Breakers
    {
        public const double STEP = .12, OUT = .5; public const int MOST = 14, LONG = 18;      // between two points of a stretch; how far out a wave begins; waves at once; points to each side
        const int IN = 21, SEA = 32, FINE = 2; const double ACROSS = .02;                    // heights measured on the land's and on the water's side of each line, and how far apart
        static readonly double[] ROWS = { 0, .035, .09, 1 };
        public sealed class Point { public double X, Z, Nx, Nz, Slope, Late, Rough; }   // N: toward the water
        public sealed class Wave { public readonly List<Point> P = new List<Point>(); public double T, Dur, Strong, Rush; public bool Ready; internal int Right, Left; internal double A, B, Slant; internal bool Shaped; internal readonly List<double[]> High = new List<double[]>(); }   // High: across each corner row of its strip (step U801)
        public readonly List<Wave> Waves = new List<Wave>(); public readonly List<double> Pos = new List<double>(), Way = new List<double>(); public readonly List<int> Tri = new List<int>();
        public Func<double> Rand, WindS = () => .5, CamX = () => 0, CamZ = () => 0, CamDist = () => 30, WaterY = () => LandShape.WATER; public Func<double, double, double, double[]> Project; public int Born, Kind;
        readonly LandShape land; readonly Lands lands; readonly Construction sites; double wait;

        public Breakers(LandShape land, Lands lands, Construction sites, int seed = 762) { this.land = land; this.lands = lands; this.sites = sites; var r = new Random(seed); Rand = r.NextDouble; }

        bool Free(double x, double z)
        {
            TerraMath.Unwarp(x, z, out double a, out double b); int i = (int)Math.Floor(a), j = (int)Math.Floor(b); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); return land.Bld[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c);
        }
        double High(double x, double z) => land.Below(x, z);

        static readonly int[][] SIDES = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        // the shore beside the cell i, j toward the water, if there is open water: where it is and which way the water lies
        Point Edge(int i, int j)
        {
            if (!land.Inb(i, j) || sites.WaterAt(land.Idx(i, j)) || lands.Hidden(land.Idx(i, j))) return null; int first = (int)(Rand() * 4) & 3;
            for (int s = 0; s < 4; s++)
            {
                var q = SIDES[(s + first) & 3]; bool open = true; for (int b = -1; b <= 1 && open; b++) for (int a = -1; a <= 1 && open; a++) { int x = i + q[0] * 3 + a, z = j + q[1] * 3 + b; if (!land.Inb(x, z) || !sites.WaterAt(land.Idx(x, z)) || lands.Hidden(land.Idx(x, z))) open = false; }
                if (!open || !sites.WaterAt(land.Idx(i + q[0], j + q[1]))) continue; double gx = i + .5, gz = j + .5, X = gx + TerraMath.Wdx(gx, gz), Z = gz + TerraMath.Wdz(gx, gz), last = 0;
                if (High(X, Z) < LandShape.WATER) continue; for (double d = .1; d <= 2; d += .1) { if (High(X + q[0] * d, Z + q[1] * d) >= LandShape.WATER) { last = d; continue; } return At(X + q[0] * (last + .05), Z + q[1] * (last + .05)); }
            }
            return null;
        }
        // the point of the shore next to x, z; null where the shore is no beach
        Point At(double x, double z)
        {
            const double E = .05; double nx = 0, nz = 0, g = 0;
            for (int k = 0; k < 3; k++)
            {
                double gx = (High(x + E, z) - High(x - E, z)) / (2 * E), gz = (High(x, z + E) - High(x, z - E)) / (2 * E); g = Math.Sqrt(gx * gx + gz * gz); if (g < .02) return null; nx = -gx / g; nz = -gz / g;
                double off = Math.Max(-.12, Math.Min(.12, (High(x, z) - LandShape.WATER) / g)); x += nx * off; z += nz * off;
            }
            if (g > 3.6 || Math.Abs(High(x, z) - LandShape.WATER) > .03 || !Free(x, z)) return null; var p = new Point { X = x, Z = z, Nx = nx, Nz = nz, Slope = g }; return High(x - nx * IN * ACROSS, z - nz * IN * ACROSS) - LandShape.WATER > .5 ? null : p;
        }
        // follows the shore a step farther to one side of the wave; false: it ends here
        bool Follow(Wave w, int side)
        {
            var p = side > 0 ? w.P[w.P.Count - 1] : w.P[0]; double tx = -p.Nz * side, tz = p.Nx * side; var q = At(p.X + tx * STEP, p.Z + tz * STEP); if (q == null || q.Nx * p.Nx + q.Nz * p.Nz < .82) return false;
            double dx = q.X - p.X, dz = q.Z - p.Z; if (dx * tx + dz * tz < STEP * .4) return false; if (side > 0) w.P.Add(q); else w.P.Insert(0, q); return true;
        }

        // a wave on the shore beside the cell; rush: it is there after so many seconds (0: in its own time). Its stretch grows over the next frames (Grow), while it is still out on the water and unseen
        public Wave Begin(int i, int j, double strong, double rush = 0)
        {
            var p = Edge(i, j); if (p == null) return null; foreach (var o in Waves) foreach (var m in o.P) if ((m.X - p.X) * (m.X - p.X) + (m.Z - p.Z) * (m.Z - p.Z) < 1.2) return null;
            var w = new Wave { Strong = strong, Rush = rush, Dur = 5 + Rand() * 1.6, Right = 6 + (int)(Rand() * (LONG - 5)), Left = 6 + (int)(Rand() * (LONG - 5)), A = Rand() * 7, B = Rand() * 7, Slant = (Rand() - .5) * .05 }; w.P.Add(p); Waves.Add(w); Born++; return w;
        }
        // false: too short a stretch for a wave
        bool Grow(Wave w, int steps)
        {
            if (w.Shaped) { Measure(w, steps * 2); return true; } while (steps-- > 0 && w.Right + w.Left > 0) if (w.Right >= w.Left) w.Right = Follow(w, 1) ? w.Right - 1 : 0; else w.Left = Follow(w, -1) ? w.Left - 1 : 0; if (w.Right + w.Left > 0) return true;
            int n = w.P.Count; if (n < 7) return false; var nx = new double[n]; var nz = new double[n]; w.Shaped = true;
            for (int k = 0; k < n; k++) { w.P[k].Late = w.Slant * (k - (w.Slant > 0 ? 0 : n - 1)); w.P[k].Rough = .5 * Math.Sin(k * .55 + w.A) + .3 * Math.Sin(k * 1.27 + w.B); double sx = 0, sz = 0; for (int q = Math.Max(0, k - 2); q <= Math.Min(n - 1, k + 2); q++) { sx += w.P[q].Nx; sz += w.P[q].Nz; } double l = Math.Sqrt(sx * sx + sz * sz); nx[k] = sx / l; nz[k] = sz / l; }
            for (int k = 0; k < n; k++) { w.P[k].Nx = nx[k]; w.P[k].Nz = nz[k]; } return true;
        }

        // step U801: the heights along the lines the strip's corners run on, a few in each frame, so that the ground nowhere comes through it
        void Measure(Wave w, int lines)
        {
            int n = w.P.Count, all = (n - 1) * FINE + 1;
            for (; lines > 0 && w.High.Count < all; lines--)
            {
                int k = w.High.Count, i = Math.Min(n - 2, k / FINE); double u = k / (double)FINE - i; Point p = w.P[i], q = w.P[i + 1]; double x = p.X + (q.X - p.X) * u, z = p.Z + (q.Z - p.Z) * u, nx = p.Nx + (q.Nx - p.Nx) * u, nz = p.Nz + (q.Nz - p.Nz) * u; var h = new double[IN + SEA + 1];
                for (int c = 0; c < h.Length; c++) h[c] = c > IN && h[c - 1] < LandShape.WATER - .12 ? h[c - 1] : High(x + nx * (c - IN) * ACROSS, z + nz * (c - IN) * ACROSS);   // no matter how deep it is
                w.High.Add(h);
            }
            w.Ready = w.High.Count == all;
        }

        // how far the front lies from the shore (toward the water is positive) after s seconds, and how white it is
        public static double Front(double s, double rise, double up) { double u = Math.Max(0, Math.Min(1, s / rise)), e = 1 - (1 - u) * (1 - u); double d = OUT + (-up - OUT) * e; return s <= rise ? d : d + up * 1.15 * TerraMath.SStep(0, 1, (s - rise) / 3); }
        public static double White(double s, double rise, double dur) => TerraMath.SStep(0, .6 * rise, s) * (1 - TerraMath.SStep(rise + .35 * (dur - rise), dur, s));

        public void Update(double dt)
        {
            double d = Math.Max(0, dt); for (int k = Waves.Count - 1; k >= 0; k--) if ((Waves[k].T += Waves[k].Ready || Waves[k].Rush > 0 ? d : 0) > Waves[k].Dur + 1 || !Waves[k].Ready && !Grow(Waves[k], 3)) Waves.RemoveAt(k);
            double wind = WindS(), dist = CamDist(); int want = dist > 40 ? 0 : wind > .75 ? MOST - 2 : 8;
            if ((wait -= d) <= 0 && Waves.Count < want)
            {
                double r = Math.Min(15, 3 + dist * .6); wait = .04;
                for (int k = 0; k < 4; k++)
                {
                    double a = Rand() * Math.PI * 2, l = Math.Sqrt(Rand()) * r; int i = (int)Math.Floor(CamX() + Math.Cos(a) * l), j = (int)Math.Floor(CamZ() + Math.Sin(a) * l);
                    if (Project != null) { var v = Project(i + .5, LandShape.WATER, j + .5); if (v[2] >= 1 || Math.Abs(v[0]) > 1.05 || Math.Abs(v[1]) > 1.05) continue; }
                    if (Begin(i, j, Math.Min(1.25, .7 + .3 * Rand() + .25 * wind)) != null) { wait = .3 + Rand() * .6; break; }
                }
            }
            Lay();
        }

        // all the waves as one strip each, in the way of Laps.Strip
        void Lay()
        {
            Pos.Clear(); Way.Clear(); Tri.Clear(); Kind = 0; double water = WaterY(); int rows = ROWS.Length;
            foreach (var w in Waves)
            {
                if (!w.Ready) continue; int n = w.P.Count, all = (n - 1) * FINE + 1; Kind = Kind * 31 + n; int first = Pos.Count / 3; double far = w.Dur * 3, px = 0, pz = 0;
                for (int k = 0; k < all; k++)
                {
                    int i = Math.Min(n - 2, k / FINE); double u = k / (double)FINE - i; Point p = w.P[i], q = w.P[i + 1]; double x = p.X + (q.X - p.X) * u, z = p.Z + (q.Z - p.Z) * u, nx = p.Nx + (q.Nx - p.Nx) * u, nz = p.Nz + (q.Nz - p.Nz) * u, slope = p.Slope + (q.Slope - p.Slope) * u, rough = p.Rough + (q.Rough - p.Rough) * u;
                    double rise = w.Rush > 0 ? w.Rush : 2.1, s = w.T - (p.Late + (q.Late - p.Late) * u), up = Math.Min(.27, .1 * w.Strong / Math.Max(.05, slope)) * (1 + .35 * rough), front = Front(s, rise, up) + .05 * rough * Math.Max(0, 1 - s / rise), white = White(s, rise, w.Dur) * Math.Min(1, w.Strong), end = Math.Min(1, 3.2 * Math.Min(k, all - 1 - k) / (all - 1.0)), film = .16 + .8 * Math.Max(0, .3 - front);
                    end *= end * (3 - 2 * end); if (k > 0) far += Math.Sqrt((x - px) * (x - px) + (z - pz) * (z - pz)); px = x; pz = z;
                    for (int r = 0; r < rows; r++)
                    {
                        double b = r == rows - 1 ? film : ROWS[r], o = front + b - .018, h = (o / ACROSS) + IN; int c = Math.Max(0, Math.Min(IN + SEA - 1, (int)Math.Floor(h))); double lies = Math.Max(w.High[k][c], w.High[k][c + 1]);   // the ground has small steps, the strip lies on the upper one
                        Pos.Add(x + nx * o); Pos.Add(Math.Max(water, lies) + .009); Pos.Add(z + nz * o); Way.Add(far); Way.Add(b); Way.Add(end * white); Way.Add(film);
                    }
                    if (k == 0) continue; for (int r = 0; r + 1 < rows; r++) { int a = first + (k - 1) * rows + r, b = a + rows; Tri.Add(a); Tri.Add(b + 1); Tri.Add(a + 1); Tri.Add(a); Tri.Add(b); Tri.Add(b + 1); }
                }
            }
        }

        // where the waves of Core/Surf break here: the shore beside their cell as it is drawn, with a wave that is there when they break; null: there is no such shore
        public Surf.Spot Take(Surf.Spot p, bool storm)
        {
            int i = p.C % land.W, j = p.C / land.W; if (Waves.Count >= MOST) return null; var w = Begin(i, j, storm ? 1.3 : 1, 1.2); if (w == null) return null; var m = w.P[0]; TerraMath.Unwarp(m.X, m.Z, out double x, out double z); return new Surf.Spot { C = p.C, Ex = x, Ez = z, Dx = -m.Nx, Dz = -m.Nz, Sc = p.Sc, T = p.T };
        }
    }
}
