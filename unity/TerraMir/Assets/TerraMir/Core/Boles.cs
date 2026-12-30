// Step U1009: the trunks as they are drawn. Whoever is on a trunk (a woodpecker, a squirrel, a nest box, a band of lime) was put on the page's trunk: straight up from the tree's foot and round. The trunks of
// Glory's trees bend: a hand over the ground their middle is half their own thickness aside, so a bird hung in the air on one side of a tree and sat in the wood on the other. From the drawn meshes this keeps for
// every kind of tree where the middle of its trunk is at each height and how far its bark is from there on each side. Without it (the world of the tests, the page's trees) all stay where they were.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Boles
    {
        const int RINGS = 20, WAYS = 24; const double STEP = .05, WIDE = .26;      // rings of the trunk, a twentieth of the tree's size apart; the ways round it; nothing further from the middle is a trunk
        sealed class Bole { public readonly double[] X = new double[RINGS], Z = new double[RINGS]; public readonly double[,] R = new double[RINGS, WAYS]; }
        readonly LandShape land; readonly Dictionary<string, Bole> kinds = new Dictionary<string, Bole>();
        public Boles(LandShape land) { this.land = land; }
        public bool Knows(string kind) => kinds.ContainsKey(kind);
        public static string Kind(LandShape land, int c) => Orchard.Old(land.Obj[c]) ? "blossom" : land.Obj[c] == Flora.T_TREE ? Acacias.Kind(land, c) ?? Flora.TreeZone(c, land.W, land.ArtRevision) : "";

        // a tree's mesh: corners in the page's space, three numbers each, and the triangles
        public void Add(string kind, IReadOnlyList<float> pos, IReadOnlyList<int> tri)
        {
            var b = new Bole(); double mx = 0, mz = 0, wide = WIDE, thick = 0; bool any = false, end = false;
            for (int k = 0; k < RINGS; k++)
            {
                double y = Math.Max(.01, k * STEP); var cut = new List<double[]>(); for (int t = 0; t + 2 < tri.Count && !end; t += 3)
                {
                    double y0 = pos[tri[t] * 3 + 1] - y, y1 = pos[tri[t + 1] * 3 + 1] - y, y2 = pos[tri[t + 2] * 3 + 1] - y; if (y0 > 0 && y1 > 0 && y2 > 0 || y0 <= 0 && y1 <= 0 && y2 <= 0) continue; var s = new double[4]; int n = 0;
                    for (int e = 0; e < 3; e++)
                    {
                        int p = tri[t + e] * 3, q = tri[t + (e + 1) % 3] * 3; double a = pos[p + 1] - y, d = pos[q + 1] - y; if (a > 0 == d > 0) continue; double f = a / (a - d); s[n++] = pos[p] + (pos[q] - pos[p]) * f; s[n++] = pos[p + 2] + (pos[q + 2] - pos[p + 2]) * f;
                    }
                    if (n == 4 && Hyp(s[0] - mx, s[1] - mz) < wide && Hyp(s[2] - mx, s[3] - mz) < wide) cut.Add(s);
                }
                if (cut.Count < 3) { Above(); continue; }
                void Above() { if (!any) return; b.X[k] = b.X[k - 1]; b.Z[k] = b.Z[k - 1]; for (int w = 0; w < WAYS; w++) b.R[k, w] = b.R[k - 1, w]; }      // over the trunk's end: as at its end
                double x0 = 9, x1 = -9, z0 = 9, z1 = -9; foreach (var s in cut) for (int i = 0; i < 4; i += 2) { x0 = Math.Min(x0, s[i]); x1 = Math.Max(x1, s[i]); z0 = Math.Min(z0, s[i + 1]); z1 = Math.Max(z1, s[i + 1]); }
                double nx = (x0 + x1) / 2, nz = (z0 + z1) / 2, far = Hyp(nx - mx, nz - mz); if (any && far > .03) { nx = mx + (nx - mx) * .03 / far; nz = mz + (nz - mz) * .03 / far; } mx = b.X[k] = nx; mz = b.Z[k] = nz; any = true; double sum = 0, least = 9, most = 0;      // a bough beside it does not pull it over
                for (int w = 0; w < WAYS; w++)
                {
                    double a = 2 * Math.PI * w / WAYS, dx = Math.Sin(a), dz = Math.Cos(a), r = 0; foreach (var s in cut)
                    {
                        double ax = s[0] - mx, az = s[1] - mz, ex = s[2] - s[0], ez = s[3] - s[1], over = dx * ez - dz * ex; if (Math.Abs(over) < 1e-9) continue; double q = (ax * ez - az * ex) / over, u = (ax * dz - az * dx) / over; if (q > r && u >= -1e-6 && u <= 1 + 1e-6) r = q;
                    }
                    b.R[k, w] = r; sum += r; least = Math.Min(least, r); most = Math.Max(most, r);
                }
                double mean = sum / WAYS; if (k * STEP > .3 && (Math.Abs(mean / thick - 1) > .12 || most - least > .45 * mean)) { end = true; Above(); continue; } thick = mean;      // here it forks, or the leaves begin
                for (int w = 0; w < WAYS; w++) if (b.R[k, w] <= 0) b.R[k, w] = mean; wide = Math.Min(WIDE, mean * 1.45 + .03);
            }
            if (any) kinds[kind] = b;
        }
        static double Hyp(double a, double b) => Math.Sqrt(a * a + b * b);

        bool Tree(int c, out Bole bole, out double rot) { rot = 0; if (!kinds.TryGetValue(Kind(land, c), out bole)) return false; rot = Flora.Place(land, c, 1).Rot; return true; }

        // how far from over its foot the middle of the trunk of cell c's tree is, h over the ground; sc: the tree's size
        public bool Middle(int c, double sc, double h, out double dx, out double dz)
        {
            dx = dz = 0; if (sc <= 0 || !Tree(c, out var b, out double rot)) return false; double v = Math.Max(0, Math.Min(RINGS - 1.001, h / sc / STEP)); int k = (int)v; double f = v - k, x = b.X[k] + (b.X[k + 1] - b.X[k]) * f, z = b.Z[k] + (b.Z[k + 1] - b.Z[k]) * f, cos = Math.Cos(rot), sin = Math.Sin(rot);
            dx = (x * cos + z * sin) * sc; dz = (-x * sin + z * cos) * sc; return true;
        }

        // how far from that middle its bark is the way dx, dz; 0: no such trunk is known
        public double Bark(int c, double sc, double h, double dx, double dz)
        {
            if (sc <= 0 || !Tree(c, out var b, out double rot)) return 0; double v = Math.Max(0, Math.Min(RINGS - 1.001, h / sc / STEP)), cos = Math.Cos(rot), sin = Math.Sin(rot), way = Math.Atan2(dx * cos - dz * sin, dx * sin + dz * cos) / (2 * Math.PI) * WAYS; way = (way % WAYS + WAYS) % WAYS;
            int k = (int)v, w = (int)way % WAYS, w1 = (w + 1) % WAYS; double f = v - k, g = way - Math.Floor(way); return ((b.R[k, w] * (1 - g) + b.R[k, w1] * g) * (1 - f) + (b.R[k + 1, w] * (1 - g) + b.R[k + 1, w1] * g) * f) * sc;
        }

        // a place x, z beside the tree whose foot is at fx, fz, at the height h, where the page's trunk is r thick: as far from the drawn bark as it was from the page's. Who comes from afar goes over to it little by little
        const double NEAR = .10, AWAY = .60;
        public void Cling(int c, double sc, double h, double r, double fx, double fz, ref double x, ref double z)
        {
            double dx = x - fx, dz = z - fz, d = Hyp(dx, dz); if (d < 1e-6 || d - r >= AWAY || !Middle(c, sc, h, out double mx, out double mz)) return; dx /= d; dz /= d; double k = Math.Min(1, (AWAY - (d - r)) / (AWAY - NEAR)); k = k * k * (3 - 2 * k); double more = Bark(c, sc, h, dx, dz) - r;
            x += (mx + dx * more) * k; z += (mz + dz * more) * k;
        }

        // step U1014: whether something small at x, y, z (as drawn) sits on a trunk or a bough of it, and which way is outwards there: from that side one comes to it on a walk, or the trunk stands between
        const double HOLDS = .60, FOOT = .10;
        public bool Holds(double x, double y, double z, out double turn)
        {
            turn = 0; TerraMath.Unwarp(x, z, out double gx, out double gz); int ci = (int)Math.Floor(gx), cj = (int)Math.Floor(gz); double best = HOLDS;
            for (int j = cj - 1; j <= cj + 1; j++) for (int i = ci - 1; i <= ci + 1; i++)
            {
                if (!land.Inb(i, j)) continue; int c = land.Idx(i, j); if (!Knows(Kind(land, c))) continue; var p = Flora.Place(land, c, 1); double h = y - p.Y; if (h < FOOT || h > p.Scale * STEP * (RINGS - 1) || !Middle(c, p.Scale, h, out double mx, out double mz)) continue;
                double dx = x - p.X - mx, dz = z - p.Z - mz, off = Hyp(dx, dz) - Bark(c, p.Scale, h, dx, dz); if (off < best) { best = off; turn = Math.Atan2(dx, dz); }
            }
            return best < HOLDS;
        }

        // a coat of paint on the trunk from the ground up to the height high (of a tree of size 1): corners in the page's space, the ground at 0, turned with the tree
        public bool Band(string kind, double high, Sculpt m, double[] col)
        {
            if (!kinds.TryGetValue(kind, out var b)) return false; const double THICK = .008; int rows = Math.Max(1, (int)Math.Ceiling(high / STEP * 2 - 1e-6)); int from = m.Count; var side = new List<double[]>();
            double Out(int k, int w) => k > 2 ? b.R[k, w] : Math.Max(b.R[k, w], .5 * (b.R[k, w] + Math.Max(b.R[k, (w + 1) % WAYS], b.R[k, (w + WAYS - 1) % WAYS])));      // over the roots, not through them
            for (int q = 0; q <= rows; q++)
            {
                double y = high * q / rows, v = Math.Max(0, Math.Min(RINGS - 1.001, y / STEP)); int k = (int)v; double f = v - k, x = b.X[k] + (b.X[k + 1] - b.X[k]) * f, z = b.Z[k] + (b.Z[k + 1] - b.Z[k]) * f;
                for (int w = 0; w < WAYS; w++) { double a = 2 * Math.PI * w / WAYS, r = Out(k, w) * (1 - f) + Out(k + 1, w) * f + THICK + .012 * Math.Max(0, 1 - y / .1), wave = q == rows ? .010 * Math.Sin(w * 1.7 + 1) * Math.Sin(w * .9) : 0; side.Add(new[] { x + Math.Sin(a) * r, q == 0 ? -.05 : y + wave, z + Math.Cos(a) * r }); }
            }
            for (int q = 0; q <= rows; q++) for (int w = 0; w < WAYS; w++) { double a = 2 * Math.PI * w / WAYS; m.Corner(side[q * WAYS + w], new[] { Math.Sin(a), .12, Math.Cos(a) }, col, 1); }
            for (int q = 0; q < rows; q++) for (int w = 0; w < WAYS; w++) { int a = from + q * WAYS + w, a1 = from + q * WAYS + (w + 1) % WAYS; m.Tri.Add(a); m.Tri.Add(a1); m.Tri.Add(a + WAYS); m.Tri.Add(a1); m.Tri.Add(a1 + WAYS); m.Tri.Add(a + WAYS); }
            return true;
        }
    }
}
