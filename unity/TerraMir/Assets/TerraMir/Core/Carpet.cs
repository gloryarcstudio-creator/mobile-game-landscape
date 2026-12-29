// Step U1101: what lies flat on a meadow (a puddle, a blanket, a patch of sand, the rim of a burrow) is a flat model, and the ground is not: on the shoulder of a ledge half of a puddle was under the grass and
// the other half stood out of it like a splinter. Such a model is cut finer (Cut), and every corner goes up and down with the ground below it (Lay), as a cloth does. How far it hangs over the ground stays as the scene has put it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Carpet
    {
        public const double STEP = .07, LEAST = .007, MOST = .45, STEEP = 1.6, OVER = .007, HIGH = .03, HUNG = .06;      // no side longer than this; level ground needs none of it; so far up or down at most; how steep the light may take it; so much above the ground, for between two corners the ground may be round: a sheet. What hangs more than HUNG over the ground (a hammock) does not lie on it. What is HIGH goes into the ground at its rim, and stays there
        const int ROUNDS = 5;

        // the corners x, y, z one after the other, size: how much larger they are drawn. Every side longer than STEP is halved, again and again; whether one is cut depends on its two ends alone, so that no gap opens
        // between two triangles. halves gets the two corners that each new one lies between, tri the triangles
        public static void Cut(List<double> pos, List<int> tri, double size, List<(int, int)> halves)
        {
            for (int round = 0; round < ROUNDS; round++)
            {
                var between = new Dictionary<long, int>(); var next = new List<int>(tri.Count * 2); bool cut = false;
                int Half(int a, int b)
                {
                    double x = pos[a * 3] - pos[b * 3], y = pos[a * 3 + 1] - pos[b * 3 + 1], z = pos[a * 3 + 2] - pos[b * 3 + 2]; if ((x * x + y * y + z * z) * size * size <= STEP * STEP) return -1; long key = a < b ? (long)a << 32 | (uint)b : (long)b << 32 | (uint)a; if (between.TryGetValue(key, out int k)) return k;
                    k = between[key] = pos.Count / 3; for (int i = 0; i < 3; i++) pos.Add((pos[a * 3 + i] + pos[b * 3 + i]) / 2); halves.Add((a, b)); return k;
                }
                for (int t = 0; t + 2 < tri.Count; t += 3)
                {
                    int a = tri[t], b = tri[t + 1], c = tri[t + 2], p = Half(a, b), q = Half(b, c), r = Half(c, a); void Put(int u, int v, int w) { next.Add(u); next.Add(v); next.Add(w); }
                    int n = (p >= 0 ? 1 : 0) + (q >= 0 ? 1 : 0) + (r >= 0 ? 1 : 0); cut |= n > 0; if (n == 0) { Put(a, b, c); continue; } if (n == 3) { Put(a, p, r); Put(p, b, q); Put(r, q, c); Put(p, q, r); continue; }
                    while (n == 1 ? p < 0 : r >= 0) { (a, b, c) = (b, c, a); (p, q, r) = (q, r, p); }      // one: between a and b; two: all but the one between c and a
                    if (n == 1) { Put(a, p, c); Put(p, b, c); } else { Put(p, b, q); Put(a, p, q); Put(a, q, c); }
                }
                if (!cut) return; tri.Clear(); tri.AddRange(next);
            }
        }

        // ground: the ground as it is drawn (LandSurface.Drawn); stand: the ground by which the scene has put the model at its height (Stood)
        // some scenes ask for the ground under the point as it is drawn (Below), some for the one of the map (SampleY): the one that is nearest to where the thing lies is the one it was put on
        public static double Stood(LandShape land, LandSurface net, double x, double z, double y) { double best = net.Drawn(x, z); foreach (double g in new[] { land.Below(x, z), land.SampleY(x, z) }) if (Math.Abs(g - y) < Math.Abs(best - y)) best = g; return best; }

        // whether the ground under a model's corners is so uneven that it has to be laid. at: the first three rows of its matrix (of the picture, whose z is the map's turned round)
        public static bool Needed(IReadOnlyList<double> pos, IReadOnlyList<double> at, Func<double, double, double> ground, Func<double, double, double, double> stand)
        {
            double mid = stand(at[3], -at[11], at[7]); if (Math.Abs(at[7] - mid) > HUNG) return false; for (int k = 0; k + 2 < pos.Count; k += 3) { Place(pos, k, at, out double x, out double z); if (Math.Abs(ground(x, -z) - mid) > LEAST) return true; } return false;
        }
        static void Place(IReadOnlyList<double> pos, int k, IReadOnlyList<double> at, out double x, out double z) { double a = pos[k], b = pos[k + 1], c = pos[k + 2]; x = at[0] * a + at[1] * b + at[2] * c + at[3]; z = at[8] * a + at[9] * b + at[10] * c + at[11]; }

        // how far each corner goes up (in the model's own measure), and how the ground slopes there, for the light: along the model's own x and z
        public static void Lay(IReadOnlyList<double> pos, IReadOnlyList<double> at, Func<double, double, double> ground, Func<double, double, double, double> stand, double[] up, double[] dx, double[] dz)
        {
            const double E = .03; double mid = stand(at[3], -at[11], at[7]), tall = Math.Max(1e-6, at[5]), low = 1e9, top = -1e9; for (int k = 1; k < pos.Count; k += 3) { low = Math.Min(low, pos[k]); top = Math.Max(top, pos[k]); } double over = OVER * Math.Max(0, 1 - (top - low) * tall / HIGH);
            for (int k = 0; k * 3 + 2 < pos.Count; k++)
            {
                Place(pos, k * 3, at, out double x, out double z); double h = Math.Max(-MOST, Math.Min(MOST, ground(x, -z) - mid)); up[k] = (h + over) / tall;
                double gx = Slope(ground(x + E, -z) - ground(x - E, -z)), gz = Slope(ground(x, -z - E) - ground(x, -z + E)); dx[k] = (gx * at[0] + gz * at[8]) / tall; dz[k] = (gx * at[2] + gz * at[10]) / tall; double Slope(double d) => Math.Max(-STEEP, Math.Min(STEEP, d / (2 * E)));
            }
        }

        // it stands upright: turned about the upright line and made larger or smaller, nothing else
        public static bool Upright(IReadOnlyList<double> at) => at[5] > 0 && Math.Abs(at[1]) + Math.Abs(at[9]) < 1e-3 * at[5] && Math.Abs(at[4]) + Math.Abs(at[6]) < 1e-3 * (Math.Abs(at[0]) + Math.Abs(at[2]) + 1e-9);
    }
}
