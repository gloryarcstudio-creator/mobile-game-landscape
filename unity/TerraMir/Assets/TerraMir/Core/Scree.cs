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
        sealed class Shape { public readonly float[] High = new float[G * G]; public double R; }
        public struct Stone { public string Kind; public double X, Y, Z, Rot, Size; }      // where it is drawn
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
            for (int k = 0; k < G * G; k++) { double sum = 0; int all = 0; Round(k, n, o => { sum += wide[o]; all++; }); s.High[k] = (float)(sum / all); } shapes[kind] = s;
        }
        static void Round(int k, int n, Action<int> tell) { int i = k % G, j = k / G; for (int b = Math.Max(0, j - n); b <= Math.Min(G - 1, j + n); b++) for (int a = Math.Max(0, i - n); a <= Math.Min(G - 1, i + n); a++) tell(b * G + a); }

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

        // how much higher than the ground feet are at a point of the map, not of the picture
        public double Up(double x, double z)
        {
            double px = x + TerraMath.Wdx(x, z), pz = z + TerraMath.Wdz(x, z); int i = (int)Math.Floor(px), j = (int)Math.Floor(pz); if (!land.Inb(i, j) || !lies.TryGetValue(land.Idx(i, j), out var l)) return 0; double most = 0, ground = double.NaN;
            foreach (var s in l)
            {
                double dx = (px - s.X) / s.Size, dz = (pz - s.Z) / s.Size, cos = Math.Cos(s.Rot), sin = Math.Sin(s.Rot), y = Read(shapes[s.Kind], dx * cos - dz * sin, dx * sin + dz * cos); if (y <= 0) continue;
                if (double.IsNaN(ground)) ground = land.StandY(x, z); double up = Math.Min(MOST, s.Y + y * s.Size - ground); y *= s.Size; most = Math.Max(most, up * Math.Min(1, y / .05));      // where the stone begins the ground begins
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
