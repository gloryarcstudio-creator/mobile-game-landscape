// Step U792: the light of the evening's lamps, on whatever stands in it. The page laid a pale disc on the ground before each door and under each lantern: it hid the grass like fog, and the blades, the steps, the
// walls and the people beside it stayed dark. Here every lamp is a source of light, and all of them are written down in one small map of the island: for each place how much light comes there, from how high and
// from which side. The shaders (ThreeLambert.cginc, so everything that has a colour of its own) read it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Lamplight
    {
        public const int PER = 3; public const double TALL = 16, MOST = 2;      // places to a cell; the height that is 1 in the map; the light that is 1 (as a square)
        public struct Source { public double X, Y, Z, Far, Power; public Source(double x, double y, double z, double far, double power) { X = x; Y = y; Z = z; Far = far; Power = power; } }

        public readonly int W, H; public readonly byte[] Map;     // four bytes to a place: the light, the height it comes from, and the way to it along x and z
        readonly float[] sum, high, wayX, wayZ;
        public Lamplight(int w, int h) { W = w * PER; H = h * PER; Map = new byte[W * H * 4]; int n = W * H; sum = new float[n]; high = new float[n]; wayX = new float[n]; wayZ = new float[n]; }

        // how much of a lamp's light is left so far from under it
        public static double Left(double far, double reach) { double q = 1 - far * far / (reach * reach); return q <= 0 ? 0 : q * q; }

        public void Draw(IReadOnlyList<Source> from)
        {
            Array.Clear(sum, 0, sum.Length); Array.Clear(high, 0, high.Length); Array.Clear(wayX, 0, wayX.Length); Array.Clear(wayZ, 0, wayZ.Length);
            foreach (var s in from)
            {
                if (s.Power <= 0 || s.Far <= 0) continue; int i0 = Math.Max(0, (int)Math.Floor((s.X - s.Far) * PER)), i1 = Math.Min(W - 1, (int)Math.Ceiling((s.X + s.Far) * PER)), j0 = Math.Max(0, (int)Math.Floor((s.Z - s.Far) * PER)), j1 = Math.Min(H - 1, (int)Math.Ceiling((s.Z + s.Far) * PER));
                for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
                {
                    double dx = s.X - (i + .5) / PER, dz = s.Z - (j + .5) / PER, far = Math.Sqrt(dx * dx + dz * dz), light = s.Power * Left(far, s.Far); if (light <= 0) continue;
                    int k = j * W + i; double lean = light / (far + .45); sum[k] += (float)light; high[k] += (float)(light * s.Y); wayX[k] += (float)(dx * lean); wayZ[k] += (float)(dz * lean);
                }
            }
            for (int k = 0, b = 0; k < sum.Length; k++, b += 4)
            {
                float l = sum[k]; if (l <= 0) { Map[b] = 0; Map[b + 1] = 0; Map[b + 2] = 128; Map[b + 3] = 128; continue; }
                Map[b] = Byte(Math.Sqrt(Math.Min(1, l / MOST))); Map[b + 1] = Byte(high[k] / l / TALL); Map[b + 2] = Byte(wayX[k] / l * .5 + .5); Map[b + 3] = Byte(wayZ[k] / l * .5 + .5);
            }
        }
        static byte Byte(double v) => (byte)Math.Max(0, Math.Min(255, Math.Round(v * 255)));

        // lamps that come on and go out: each has a name, and its light follows what it should be, not at once
        readonly Dictionary<long, Source> now = new Dictionary<long, Source>(); readonly List<long> names = new List<long>(); readonly HashSet<long> seen = new HashSet<long>(); readonly List<Source> list = new List<Source>();
        public int Count => now.Count;
        const double SMALL = .06;      // a flame that flickers is no reason to draw the map again
        // want: the lamps that should burn, by name; true when the map was drawn anew. The first time all of them are there at once.
        public bool Follow(IReadOnlyList<(long name, Source lamp)> want, double dt, bool atOnce)
        {
            bool changed = false; double step = atOnce ? 1e9 : dt * 1.6; seen.Clear();
            foreach (var (name, lamp) in want)
            {
                seen.Add(name); bool had = now.TryGetValue(name, out var old); double p = had ? old.Power : 0, to = p < lamp.Power ? Math.Min(lamp.Power, p + step) : Math.Max(lamp.Power, p - step);
                if (had && Math.Abs(lamp.Power - p) < SMALL && old.X == lamp.X && old.Y == lamp.Y && old.Z == lamp.Z && old.Far == lamp.Far) continue; var q = lamp; q.Power = to; now[name] = q; changed = true;
            }
            names.Clear(); foreach (var p in now) if (!seen.Contains(p.Key)) names.Add(p.Key);
            foreach (long k in names) { var q = now[k]; q.Power -= step; if (q.Power <= 0) now.Remove(k); else now[k] = q; changed = true; }
            if (!changed) return false; list.Clear(); foreach (var p in now) list.Add(p.Value); Draw(list); return true;
        }
        public void Clear() { now.Clear(); }
    }
}
