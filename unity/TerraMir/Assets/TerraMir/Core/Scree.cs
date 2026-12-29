// Step U970: the large stones of the map and of the headland garden lay in the way of everybody: a stone in a narrow place between two houses was gone through, up to the waist, all day. Ways go round
// a stone when there is a way round, further than round a bush (Wayfinder.Toll), and whoever has to go over one climbs it: here is how high its top is over each point of the ground.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Scree
    {
        public const double MOST = .62, FOOT = .06;      // nobody is lifted higher; so far before the stone the foot goes up already
        const int G = 40;
        sealed class Shape { public readonly float[] High = new float[G * G]; public double R; public readonly List<double[]> Blocks = new List<double[]>(); }      // Blocks: x, z, half as wide, half as deep, the bottom of each stone of a heap
        public struct Stone { public string Kind; public double X, Y, Z, Rot, Size, A, B; }      // where it is drawn; A, B: how much it rises along x and z (step U1108)
        readonly LandShape land; readonly Dictionary<string, Shape> shapes = new Dictionary<string, Shape>(); readonly Dictionary<int, List<Stone>> lies = new Dictionary<int, List<Stone>>(); readonly List<Stone>[] heaps = { new List<Stone>(), new List<Stone>() };
        public Scree(LandShape land) { this.land = land; }
        public bool Knows(string kind) => shapes.ContainsKey(kind);

        // a stone's mesh: corners in the page's space, three numbers each, and the triangles
        public void Add(string kind, IReadOnlyList<float> pos, IReadOnlyList<int> tri)
        {
            var s = new Shape(); for (int k = 0; k + 2 < pos.Count; k += 3) s.R = Math.Max(s.R, Math.Max(Math.Abs(pos[k]), Math.Abs(pos[k + 2]))); s.R += 3 * FOOT; var bare = new float[G * G]; double At(double v) => (v / s.R + 1) * .5 * G - .5;
            for (int t = 0; t + 2 < tri.Count; t += 3)
            {
                int p = tri[t] * 3, q = tri[t + 1] * 3, r = tri[t + 2] * 3; double ax = At(pos[p]), az = At(pos[p + 2]), bx = At(pos[q]), bz = At(pos[q + 2]), cx = At(pos[r]), cz = At(pos[r + 2]), area = (bx - ax) * (cz - az) - (bz - az) * (cx - ax); if (Math.Abs(area) < 1e-6) continue;
                int i0 = Math.Max(0, (int)Math.Ceiling(Math.Min(ax, Math.Min(bx, cx)))), i1 = Math.Min(G - 1, (int)Math.Floor(Math.Max(ax, Math.Max(bx, cx)))), j0 = Math.Max(0, (int)Math.Ceiling(Math.Min(az, Math.Min(bz, cz)))), j1 = Math.Min(G - 1, (int)Math.Floor(Math.Max(az, Math.Max(bz, cz))));
                for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
                {
                    double u = ((i - ax) * (cz - az) - (j - az) * (cx - ax)) / area, v = ((bx - ax) * (j - az) - (bz - az) * (i - ax)) / area; if (u < 0 || v < 0 || u + v > 1) continue;
                    float y = (float)(pos[p + 1] + (pos[q + 1] - pos[p + 1]) * u + (pos[r + 1] - pos[p + 1]) * v); if (y > bare[j * G + i]) bare[j * G + i] = y;
                }
            }
            // its sides are steep: the highest of what is within a foot of the place, and the mean of that, so that one steps up and is never in it
            int n = Math.Max(1, (int)Math.Round(FOOT / (2 * s.R / G))); var wide = new float[G * G]; for (int k = 0; k < G * G; k++) Round(k, n, o => wide[k] = Math.Max(wide[k], bare[o]));
            for (int k = 0; k < G * G; k++) { double sum = 0; int all = 0; Round(k, n, o => { sum += wide[o]; all++; }); s.High[k] = (float)(sum / all); } Apart(pos, tri, s.Blocks); shapes[kind] = s;
        }
        static void Round(int k, int n, Action<int> tell) { int i = k % G, j = k / G; for (int b = Math.Max(0, j - n); b <= Math.Min(G - 1, j + n); b++) for (int a = Math.Max(0, i - n); a <= Math.Min(G - 1, i + n); a++) tell(b * G + a); }

        // Step U1108: a heap of three or four stones lay level wherever it was, and on a bank its outermost stone hung in the air over the water. Now it lies as the ground does, turned so that every stone of it
        // has the ground under it, and goes down as far as the last of them needs.
        static void Apart(IReadOnlyList<float> pos, IReadOnlyList<int> tri, List<double[]> to)
        {
            int n = pos.Count / 3; var up = new int[n]; for (int k = 0; k < n; k++) up[k] = k; int Top(int k) { while (up[k] != k) k = up[k] = up[up[k]]; return k; }
            for (int t = 0; t + 2 < tri.Count; t += 3) { up[Top(tri[t])] = Top(tri[t + 1]); up[Top(tri[t + 1])] = Top(tri[t + 2]); }
            var box = new Dictionary<int, double[]>(); var used = new HashSet<int>(tri);
            for (int k = 0; k < n; k++)
            {
                if (!used.Contains(k)) continue; int o = Top(k); double x = pos[k * 3], y = pos[k * 3 + 1], z = pos[k * 3 + 2]; if (!box.TryGetValue(o, out var b)) box[o] = b = new[] { x, x, z, z, y };
                b[0] = Math.Min(b[0], x); b[1] = Math.Max(b[1], x); b[2] = Math.Min(b[2], z); b[3] = Math.Max(b[3], z); b[4] = Math.Min(b[4], y);
            }
            foreach (var b in box.Values) to.Add(new[] { (b[0] + b[1]) / 2, (b[2] + b[3]) / 2, (b[1] - b[0]) / 2, (b[3] - b[2]) / 2, b[4] });
        }

        public const double LEANS = .5, GAP = .03;      // no steeper than this; what is seen under a stone at the most
        static readonly double[] FEET = { 0, 0, .55, 0, -.55, 0, 0, .55, 0, -.55 };
        // how far the worst of its stones hangs over the ground (below 0: they all lie deeper)
        public double Hangs(in Stone s)
        {
            if (!shapes.TryGetValue(s.Kind, out var of)) return 0; double cos = Math.Cos(s.Rot), sin = Math.Sin(s.Rot), most = -9;
            foreach (var b in of.Blocks) for (int k = 0; k < FEET.Length; k += 2)
            {
                double lx = (b[0] + b[2] * FEET[k]) * s.Size, lz = (b[1] + b[3] * FEET[k + 1]) * s.Size, dx = lx * cos + lz * sin, dz = -lx * sin + lz * cos; most = Math.Max(most, s.Y + s.A * dx + s.B * dz + b[4] * s.Size - land.Below(s.X + dx, s.Z + dz));
            }
            return most;
        }
        // how steep and how uneven the ground is under a round heap at a place: the plane that lies on it best, and how far the ground goes from it
        static readonly double[] DISC = { 0, 0, 1, 0, .5, .866, -.5, .866, -1, 0, -.5, -.866, .5, -.866 };
        double Rough(double x, double z, double r, out double a, out double b)
        {
            Span<double> y = stackalloc double[7]; double mean = 0; a = b = 0; for (int k = 0; k < 7; k++) { y[k] = land.Below(x + DISC[k * 2] * r, z + DISC[k * 2 + 1] * r); mean += y[k] / 7; a += y[k] * DISC[k * 2] / (3 * r); b += y[k] * DISC[k * 2 + 1] / (3 * r); }
            double off = 0; for (int k = 0; k < 7; k++) off = Math.Max(off, Math.Abs(y[k] - mean - (a * DISC[k * 2] + b * DISC[k * 2 + 1]) * r)); return off;
        }
        // r round x, z is free of buildings, ways, trees and the neighbours' things; own: the cell it comes from
        bool Room(double x, double z, double r, int own)
        {
            for (int k = 0; k < 7; k++) { TerraMath.Unwarp(x + DISC[k * 2] * r, z + DISC[k * 2 + 1] * r, out double u, out double v); int i = (int)Math.Floor(u), j = (int)Math.Floor(v); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); if (land.Bld[c] != 0 || land.BridgeAt[c] != 0 || land.StairCell[c] != 0 || land.Path[c] != 0 || land.NeighbourAt(c) || c != own && (land.Obj[c] != 0 || land.Yards != null && land.Yards[c])) return false; }
            return true;
        }

        // first it goes aside, by STEP or two of them, to where the ground is more even; then it is turned
        public const double STEP = .16;
        public Stone Seat(Stone s)
        {
            if (!shapes.TryGetValue(s.Kind, out var of) || Hangs(s) <= GAP) return s; double r = 0; foreach (var b in of.Blocks) r = Math.Max(r, Math.Sqrt(b[0] * b[0] + b[1] * b[1]) + .4 * Math.Min(b[2], b[3])); r *= s.Size;
            double good = 1e9, X = s.X, Z = s.Z; TerraMath.Unwarp(X, Z, out double u0, out double v0); int own = land.Inb((int)Math.Floor(u0), (int)Math.Floor(v0)) ? land.Idx((int)Math.Floor(u0), (int)Math.Floor(v0)) : -1;
            for (int j = -2; j <= 2; j++) for (int i = -2; i <= 2; i++)
            {
                double x = X + i * STEP, z = Z + j * STEP, off = Rough(x, z, r, out double a, out double b), cost = off + .45 * r * Math.Sqrt(a * a + b * b) + .10 * Math.Sqrt(i * i + j * j) * STEP; if (cost >= good || (i != 0 || j != 0) && !Room(x, z, r * .8, own)) continue; good = cost; s.X = x; s.Z = z;
            }
            var best = s; double least = 9; int n = of.Blocks.Count * FEET.Length / 2; var at = new double[n * 3];
            for (int q = 0; q < 8; q++)
            {
                var t = s; t.Rot += (q % 2 == 0 ? 1 : -1) * ((q + 1) / 2) * Math.PI / 4; double cos = Math.Cos(t.Rot), sin = Math.Sin(t.Rot), mx = 0, mz = 0, my = 0, xx = 0, xz = 0, zz = 0, xy = 0, zy = 0; int m = 0;
                foreach (var b in of.Blocks) for (int k = 0; k < FEET.Length; k += 2)
                {
                    double lx = (b[0] + b[2] * FEET[k]) * t.Size, lz = (b[1] + b[3] * FEET[k + 1]) * t.Size, dx = lx * cos + lz * sin, dz = -lx * sin + lz * cos, y = land.Below(t.X + dx, t.Z + dz); at[m] = dx; at[m + 1] = dz; at[m + 2] = y; m += 3; mx += dx / n; mz += dz / n; my += y / n;
                }
                for (int k = 0; k < m; k += 3) { double x = at[k] - mx, z = at[k + 1] - mz, y = at[k + 2] - my; xx += x * x; xz += x * z; zz += z * z; xy += x * y; zy += z * y; }
                double det = xx * zz - xz * xz; if (det > 1e-9) { t.A = (xy * zz - zy * xz) / det; t.B = (zy * xx - xy * xz) / det; } double slope = Math.Sqrt(t.A * t.A + t.B * t.B); if (slope > LEANS) { t.A *= LEANS / slope; t.B *= LEANS / slope; }
                t.Y = my - t.A * mx - t.B * mz - .045; double over = Hangs(t); if (over > GAP) t.Y -= over - GAP; double cost = Math.Max(0, over) + Math.Abs(t.Rot - s.Rot) * .004; if (cost < least) { least = cost; best = t; }
            }
            return best;
        }

        // the same answer for as long as the ground round it stays. own: the cell of a boulder of the map; below 0 for a heap of the garden
        readonly Dictionary<int, (Stone Was, double Ground, int Built, Stone Now)> lying = new Dictionary<int, (Stone, double, int, Stone)>();
        public Stone Lying(int own, Stone s)
        {
            double ground = land.Below(s.X + .45, s.Z) + 3 * land.Below(s.X - .45, s.Z) + 7 * land.Below(s.X, s.Z + .45) + 11 * land.Below(s.X, s.Z - .45); int built = 0; TerraMath.Unwarp(s.X, s.Z, out double u, out double v);
            for (int j = (int)Math.Floor(v) - 1, e = j + 2; j <= e; j++) for (int i = (int)Math.Floor(u) - 1, f = i + 2; i <= f; i++) { if (!land.Inb(i, j)) continue; int c = land.Idx(i, j); built = built * 3 + (land.Bld[c] != 0 ? 1 : 0) + (land.Path[c] != 0 || land.BridgeAt[c] != 0 || land.StairCell[c] != 0 || land.Obj[c] != 0 || land.Yards != null && land.Yards[c] ? 1 : 0); }
            if (lying.TryGetValue(own, out var had) && had.Ground == ground && had.Built == built && had.Was.Equals(s)) return had.Now;
            var now = Seat(s); lying[own] = (s, ground, built, now); return now;
        }

        // heap: 0 the stones of the map, 1 those of the garden; all of them anew
        public void Lay(int heap, IEnumerable<Stone> stones)
        {
            heaps[heap].Clear(); foreach (var s in stones) if (shapes.ContainsKey(s.Kind)) heaps[heap].Add(s);
            lies.Clear(); foreach (var h in heaps) foreach (var s in h)
            {
                double r = shapes[s.Kind].R * s.Size; int i0 = Math.Max(0, (int)Math.Floor(s.X - r)), i1 = Math.Min(land.W - 1, (int)Math.Floor(s.X + r)), j0 = Math.Max(0, (int)Math.Floor(s.Z - r)), j1 = Math.Min(land.H - 1, (int)Math.Floor(s.Z + r));
                for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) { int c = land.Idx(i, j); if (!lies.TryGetValue(c, out var l)) lies[c] = l = new List<Stone>(2); l.Add(s); }
            }
        }
        public int Count => heaps[0].Count + heaps[1].Count;
        public IReadOnlyList<Stone> Lie(int heap) => heaps[heap];

        // how much higher than the ground feet are at a point of the map, not of the picture
        public double Up(double x, double z)
        {
            double px = x + TerraMath.Wdx(x, z), pz = z + TerraMath.Wdz(x, z); int i = (int)Math.Floor(px), j = (int)Math.Floor(pz); if (!land.Inb(i, j) || !lies.TryGetValue(land.Idx(i, j), out var l)) return 0; double most = 0, ground = double.NaN;
            foreach (var s in l)
            {
                double dx = (px - s.X) / s.Size, dz = (pz - s.Z) / s.Size, cos = Math.Cos(s.Rot), sin = Math.Sin(s.Rot), y = Read(shapes[s.Kind], dx * cos - dz * sin, dx * sin + dz * cos); if (y <= 0) continue;
                if (double.IsNaN(ground)) ground = land.StandY(x, z); double up = Math.Min(MOST, s.Y + s.A * (px - s.X) + s.B * (pz - s.Z) + y * s.Size - ground); y *= s.Size; most = Math.Max(most, up * Math.Min(1, y / .05));      // where the stone begins the ground begins
            }
            return most;
        }
        static double Read(Shape s, double x, double z)
        {
            double u = (x / s.R + 1) * .5 * G - .5, v = (z / s.R + 1) * .5 * G - .5; int i = (int)Math.Floor(u), j = (int)Math.Floor(v); if (i < 0 || j < 0 || i >= G - 1 || j >= G - 1) return 0; double a = u - i, b = v - j; int k = j * G + i;
            return (s.High[k] * (1 - a) + s.High[k + 1] * a) * (1 - b) + (s.High[k + G] * (1 - a) + s.High[k + G + 1] * a) * b;
        }
    }
}
