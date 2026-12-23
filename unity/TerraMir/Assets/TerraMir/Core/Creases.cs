// Step U696: soft light over the round things of the page's models (heads, backs, barrels, puffs): matFlat there lights every triangle by itself, which
// beside the U455 island's painted trees and houses looks like cut glass. Where faces meet at less than ANGLE the light runs on from one to the next;
// the edges of a box stay sharp.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Creases
    {
        public const double ANGLE = 50, LIVE = 65;     // degrees between two faces that are still one round thing: a barrel of eight staves (45), but not the roof
                                                       // of a well (60); an animal has no roof, and its legs have six sides
        public const double SMALL = .16, BALL = 72;    // a face no longer than SMALL belongs to a berry, a flower or a stone: eight faces (70) are a ball

        // p: three corners after three, nine numbers a triangle; nr: the normal of its face at each corner (unit), replaced by the soft ones; most: a face
        // longer than this keeps its own light (the slopes of a house's roof)
        public static void Soften(float[] p, float[] nr, double angle = ANGLE, double most = double.MaxValue)
        {
            int n = p.Length / 9 * 3; float large = (float)Math.Cos(angle * Math.PI / 180), small = (float)Math.Cos(BALL * Math.PI / 180); var first = new Dictionary<(int, int, int), int>(n); var next = new int[n]; var weight = new float[n]; var limit = new float[n];
            for (int k = 0; k < n; k++)
            {
                int t = k - k % 3; if (k == t) { double far = Longest(p, t); limit[t] = limit[t + 1] = limit[t + 2] = far > most ? 2 : far < SMALL ? small : large; }
                weight[k] = (float)Corner(p, k, t + (k + 1) % 3, t + (k + 2) % 3); next[k] = -1;
                var at = ((int)Math.Round(p[k * 3] * 4000.0), (int)Math.Round(p[k * 3 + 1] * 4000.0), (int)Math.Round(p[k * 3 + 2] * 4000.0));
                if (first.TryGetValue(at, out int f)) { next[k] = next[f]; next[f] = k; } else first[at] = k;   // the corners at one point, one after another
            }
            var here = new List<int>(); var part = new List<int>(); foreach (int f in first.Values)
            {
                here.Clear(); for (int k = f; k >= 0; k = next[k]) here.Add(k);
                while (here.Count > 0)   // those that run on into each other, from neighbour to neighbour, share one normal
                {
                    part.Clear(); part.Add(here[here.Count - 1]); here.RemoveAt(here.Count - 1); double x = 0, y = 0, z = 0;
                    for (int h = 0; h < part.Count; h++)
                    {
                        int a = part[h]; x += nr[a * 3] * weight[a]; y += nr[a * 3 + 1] * weight[a]; z += nr[a * 3 + 2] * weight[a];
                        for (int q = here.Count - 1; q >= 0; q--) { int b = here[q]; if (nr[a * 3] * nr[b * 3] + nr[a * 3 + 1] * nr[b * 3 + 1] + nr[a * 3 + 2] * nr[b * 3 + 2] >= Math.Max(limit[a], limit[b])) { part.Add(b); here.RemoveAt(q); } }
                    }
                    double l = Math.Sqrt(x * x + y * y + z * z); if (l < 1e-6 || part.Count == 1) continue;
                    foreach (int a in part) { nr[a * 3] = (float)(x / l); nr[a * 3 + 1] = (float)(y / l); nr[a * 3 + 2] = (float)(z / l); }
                }
            }
        }

        static double Longest(float[] p, int t) => Math.Sqrt(Math.Max(Far(p, t, t + 1), Math.Max(Far(p, t + 1, t + 2), Far(p, t, t + 2))));
        static double Far(float[] p, int a, int b) { double x = p[a * 3] - p[b * 3], y = p[a * 3 + 1] - p[b * 3 + 1], z = p[a * 3 + 2] - p[b * 3 + 2]; return x * x + y * y + z * z; }

        // the angle of the triangle at the corner a
        static double Corner(float[] p, int a, int b, int c)
        {
            double ux = p[b * 3] - p[a * 3], uy = p[b * 3 + 1] - p[a * 3 + 1], uz = p[b * 3 + 2] - p[a * 3 + 2], vx = p[c * 3] - p[a * 3], vy = p[c * 3 + 1] - p[a * 3 + 1], vz = p[c * 3 + 2] - p[a * 3 + 2];
            double l = Math.Sqrt((ux * ux + uy * uy + uz * uz) * (vx * vx + vy * vy + vz * vz)); return l < 1e-12 ? 0 : Math.Acos(Math.Max(-1, Math.Min(1, (ux * vx + uy * vy + uz * vz) / l)));
        }
    }
}
