// Step U961: snow on the roofs of what is built in the snowy lands. The firs and the bushes there carry it since step U960, and the houses stood among them with bare roofs. On every roof of a building, on each tower
// by itself, it lies over the upper part and leaves the eaves free, so that one still sees which colour a house was painted. Which corner of a model is how far over the edge of the snow is found here; the shaders of
// the houses draw it (Shaders/Snowcap.cginc).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Snowcaps
    {
        public const double SLOPE = .30, FREE = .30, FLAT = .14, BELOW = .44, HIGH = .60, CLEAR = .06, JOINS = .03;     // how level a face must be to keep snow; the part of a roof that stays free; lower than this it is a flat one; nothing whose middle is under this part of the house, or under this height in a tall one, is a roof; what stands so much over a face covers it; corners so near belong together
        public const double SEAM = .045, WIDE = .1;                                            // what stands out of a roof no more than this is a seam or a batten and lies under the snow too; how large the squares are in which it is looked for
        public const float LEVEL = 4, NONE = LEVEL - 2, BURIED = 8;                                      // what stands for the edge of the snow, and for a corner without any; nothing (0) in every other model

        // corners and normals three numbers each: for every corner LEVEL and as much more as it is over the edge of the snow, BURIED more on the sides of a seam, whose normals are turned to those of the roof (nor is changed), so that no line shows through; null: this has no roof
        public static float[] Lie(float[] pos, float[] nor, int[] tri, double below = BELOW, bool[] leaf = null)
        {
            int n = pos.Length / 3; double top = 0; for (int v = 0; v < n; v++) top = Math.Max(top, pos[v * 3 + 1]); double least = Math.Min(HIGH, top * below);
            var bed = new Dictionary<(int, int), List<int>>(); (int, int) Cell(double x, double z) => ((int)Math.Floor(x / WIDE), (int)Math.Floor(z / WIDE));      // which faces lie over which place
            for (int t = 0; t + 2 < tri.Length; t += 3)
            {
                int a = tri[t] * 3, b = tri[t + 1] * 3, c = tri[t + 2] * 3; if (Math.Max(pos[a + 1], Math.Max(pos[b + 1], pos[c + 1])) < least || Math.Abs((pos[b] - pos[a]) * (pos[c + 2] - pos[a + 2]) - (pos[c] - pos[a]) * (pos[b + 2] - pos[a + 2])) < 1e-6) continue;
                var from = Cell(Math.Min(pos[a], Math.Min(pos[b], pos[c])), Math.Min(pos[a + 2], Math.Min(pos[b + 2], pos[c + 2]))); var to = Cell(Math.Max(pos[a], Math.Max(pos[b], pos[c])), Math.Max(pos[a + 2], Math.Max(pos[b + 2], pos[c + 2])));
                for (int x = from.Item1; x <= to.Item1; x++) for (int z = from.Item2; z <= to.Item2; z++) { if (!bed.TryGetValue((x, z), out var here)) bed[(x, z)] = here = new List<int>(); here.Add(t); }
            }
            // what looks up, in pieces that hang together, and how much of each piece lies in the open: snow falls from above, so a floor under a roof has none
            var root = new int[n]; for (int v = 0; v < n; v++) root[v] = v; int Of(int v) { while (root[v] != v) v = root[v] = root[root[v]]; return v; }
            var first = new Dictionary<(int, int, int), int>(); var roof = new bool[n]; var up = new List<int>(); var open = new float[n]; var whole = new float[n];
            for (int t = 0; t + 2 < tri.Length; t += 3)
            {
                int a = tri[t], b = tri[t + 1], c = tri[t + 2]; if ((nor[a * 3 + 1] + nor[b * 3 + 1] + nor[c * 3 + 1]) / 3 < SLOPE || leaf != null && leaf[a]) continue; up.Add(t);
                foreach (int v in new[] { a, b, c }) { var key = ((int)Math.Round(pos[v * 3] / JOINS), (int)Math.Round(pos[v * 3 + 1] / JOINS), (int)Math.Round(pos[v * 3 + 2] / JOINS)); if (first.TryGetValue(key, out int o)) root[Of(v)] = Of(o); else first[key] = v; }
                root[Of(b)] = Of(a); root[Of(c)] = Of(a);
            }
            // step U1050: tiles, shakes and slates that are laid one by one hang together with the boards or the row below them: it is one roof, white above and bare at its eaves
            var level = new HashSet<int>(up); foreach (int t in up)
            {
                int a = tri[t] * 3, b = tri[t + 1] * 3, c = tri[t + 2] * 3; double x = (pos[a] + pos[b] + pos[c]) / 3, y = (pos[a + 1] + pos[b + 1] + pos[c + 1]) / 3, z = (pos[a + 2] + pos[b + 2] + pos[c + 2]) / 3; if (!bed.TryGetValue(Cell(x, z), out var here)) continue;
                foreach (int q in here) if (q != t && level.Contains(q) && Of(tri[q]) != Of(tri[t]) && Over(pos, tri, q, x, y, z, out double over) && over > 0 && over < LAID && Alike(nor, tri[t], tri[q])) root[Of(tri[t])] = Of(tri[q]);
            }
            var low = new float[n]; var high = new float[n]; for (int v = 0; v < n; v++) { low[v] = 1e9f; high[v] = -1e9f; }
            foreach (int t in up) for (int k = 0; k < 3; k++) { int o = Of(tri[t + k]); float h = pos[tri[t + k] * 3 + 1]; low[o] = Math.Min(low[o], h); high[o] = Math.Max(high[o], h); }
            up.RemoveAll(t => { int o = Of(tri[t]); return (double)low[o] + high[o] < least * 2 - .002; });      // step U968: with a little to spare: Unity adds two floats more finely than .NET, and an awning right at this height had snow in one and none in the other
            foreach (int t in up)
            {
                int a = tri[t] * 3, b = tri[t + 1] * 3, c = tri[t + 2] * 3, o = Of(tri[t]); double x = (pos[a] + pos[b] + pos[c]) / 3, y = (pos[a + 1] + pos[b + 1] + pos[c + 1]) / 3, z = (pos[a + 2] + pos[b + 2] + pos[c + 2]) / 3; bool free = true;
                float area = Math.Abs((pos[b] - pos[a]) * (pos[c + 2] - pos[a + 2]) - (pos[c] - pos[a]) * (pos[b + 2] - pos[a + 2])) / 2; if (bed.TryGetValue(Cell(x, z), out var here)) foreach (int q in here) if (q != t && Over(pos, tri, q, x, y, z, out double under) && under < -CLEAR) { free = false; break; }
                whole[o] += area; if (free) open[o] += area;
            }
            bool any = false; foreach (int t in up) { int o = Of(tri[t]); if (open[o] < whole[o] * .5f) continue; roof[tri[t]] = roof[tri[t + 1]] = roof[tri[t + 2]] = any = true; }
            var crown = leaf == null ? null : Crown(pos, nor, tri, leaf, least, (x, y, z) => { if (bed.TryGetValue(Cell(x, z), out var here)) foreach (int q in here) if (Over(pos, tri, q, x, y, z, out double under) && under < -THICK) return false; return true; }); if (!any && crown == null) return null;
            var seam = new int[n]; for (int v = 0; v < n; v++) seam[v] = -1;
            for (int t = 0; t + 2 < tri.Length; t += 3)
            {
                int a = tri[t], b = tri[t + 1], c = tri[t + 2]; if (roof[a] || roof[b] || roof[c]) continue; double x = (pos[a * 3] + pos[b * 3] + pos[c * 3]) / 3, y = (pos[a * 3 + 1] + pos[b * 3 + 1] + pos[c * 3 + 1]) / 3, z = (pos[a * 3 + 2] + pos[b * 3 + 2] + pos[c * 3 + 2]) / 3;
                if (!bed.TryGetValue(Cell(x, z), out var here)) continue;
                foreach (int o in here)
                {
                    if (!roof[tri[o]] || !roof[tri[o + 1]] || !roof[tri[o + 2]] || !Over(pos, tri, o, x, y, z, out double over) || over < -.004 || over > SEAM) continue; bool thin = true; foreach (int v in new[] { a, b, c }) { Over(pos, tri, o, pos[v * 3], pos[v * 3 + 1], pos[v * 3 + 2], out double at); thin &= at > -SEAM && at < SEAM * 1.6; }
                    if (!thin) continue;
                    int r0 = tri[o]; seam[a] = seam[b] = seam[c] = r0; foreach (int v in new[] { a, b, c }) for (int k = 0; k < 3; k++) nor[v * 3 + k] = nor[r0 * 3 + k]; break;
                }
            }
            var r = new float[n]; for (int v = 0; v < n; v++) { if (!roof[v] && seam[v] < 0) { r[v] = NONE; continue; } int o = Of(roof[v] ? v : seam[v]); double tall = high[o] - low[o], edge = tall < FLAT ? low[o] - .06 : low[o] + tall * FREE; r[v] = LEVEL + (roof[v] ? 0 : BURIED) + (float)Math.Max(-1.9, Math.Min(1.9, pos[v * 3 + 1] - edge)); }
            if (crown != null) for (int v = 0; v < n; v++) if (leaf[v]) r[v] = crown[v];
            return r;
        }

        // step U965: the crown of a tree that belongs to a building or a decoration (Core/Boughs). Snow lies on the top of every bough that has the sky over it, and a leaf is either white or green, never half of each
        const double THICK = .16, ROUND = .52;                                                  // so far over a place another bough is; how level the top of a bough is where the snow ends
        static float[] Crown(float[] pos, float[] nor, int[] tri, bool[] leaf, double least, Func<double, double, double, bool> open)
        {
            int n = leaf.Length; var root = new int[n]; for (int v = 0; v < n; v++) root[v] = v; int Of(int v) { while (root[v] != v) v = root[v] = root[root[v]]; return v; } var faces = new int[n]; for (int t = 0; t + 2 < tri.Length; t += 3) if (leaf[tri[t]]) { root[Of(tri[t + 1])] = Of(tri[t]); root[Of(tri[t + 2])] = Of(tri[t]); }
            for (int t = 0; t + 2 < tri.Length; t += 3) if (leaf[tri[t]]) faces[Of(tri[t])]++; var sum = new double[n * 4]; for (int v = 0; v < n; v++) if (leaf[v]) { int o = Of(v) * 4; sum[o] += pos[v * 3]; sum[o + 1] += pos[v * 3 + 1]; sum[o + 2] += pos[v * 3 + 2]; sum[o + 3]++; }
            var r = new float[n]; var white = new Dictionary<int, bool>(); bool any = false; for (int v = 0; v < n; v++)
            {
                r[v] = NONE; if (!leaf[v]) continue; int o = Of(v); if (faces[o] == 0) continue;
                if (faces[o] <= 2) { if (!white.TryGetValue(o, out bool w)) { double m = sum[o * 4 + 3], x = sum[o * 4] / m, y = sum[o * 4 + 1] / m, z = sum[o * 4 + 2] / m; white[o] = w = y > least && nor[v * 3 + 1] > ROUND && open(x, y, z); } if (w) { r[v] = LEVEL + .5f; any = true; } }
                else if (pos[v * 3 + 1] > least) { bool free = open(pos[v * 3], pos[v * 3 + 1], pos[v * 3 + 2]); double over = Math.Max(-.12, Math.Min(.3, (nor[v * 3 + 1] - ROUND) * .4)); r[v] = LEVEL + (float)(free ? over : Math.Min(over, -.05)); any |= free && over > 0; }
            }
            return any ? r : null;
        }

        // step U1049: no snow on what burns: takes it off everything round this place, up to so far from it
        public static void Melt(float[] pos, float[] on, double[] fire, double near)
        {
            for (int v = 0; v < on.Length; v++) { double x = pos[v * 3] - fire[0], z = pos[v * 3 + 2] - fire[2]; if (x * x + z * z < near * near && pos[v * 3 + 1] > fire[1] - .13) on[v] = NONE; }
        }

        const double LAID = .030;                                                               // so far over the boards of a roof a tile lies on them
        static bool Alike(float[] nor, int a, int b) => nor[a * 3] * nor[b * 3] + nor[a * 3 + 1] * nor[b * 3 + 1] + nor[a * 3 + 2] * nor[b * 3 + 2] > .9;

        // up: how far a place is over the plane of a face; is it over the face itself?
        static bool Over(float[] pos, int[] tri, int t, double x, double y, double z, out double up)
        {
            int a = tri[t] * 3, b = tri[t + 1] * 3, c = tri[t + 2] * 3; double bx = pos[b] - pos[a], bz = pos[b + 2] - pos[a + 2], cx = pos[c] - pos[a], cz = pos[c + 2] - pos[a + 2], d = bx * cz - cx * bz; up = 1e9; if (Math.Abs(d) < 1e-9) return false;
            double u = ((x - pos[a]) * cz - cx * (z - pos[a + 2])) / d, w = (bx * (z - pos[a + 2]) - (x - pos[a]) * bz) / d; up = y - pos[a + 1] - u * (pos[b + 1] - pos[a + 1]) - w * (pos[c + 1] - pos[a + 1]); return u > -.03 && w > -.03 && u + w < 1.03;
        }

        // step U962: decorations in the snowy lands. It lies on roofs, posts and lids; not on what blooms, what is hot, what residents sit on, eat from or play with
        public const double SMALL = .62;                                                       // BELOW of a decoration: the rim of a well has none, its roof has
        static readonly HashSet<int> CARRY = new HashSet<int> { -1, 11, 13, 14, 17, 19, 25, 30, 38, 39, 41, 48, 49, 52, 53, 56, 58, 61, 65, 70, 73, 76, 78, 81, 85, 89 };
        public static bool Carries(int decoration) => CARRY.Contains(decoration);

        // does it lie on what stands there, two cells wide
        public static bool Lies(LandShape land, int i, int j) => land.ArtRevision >= 455 && LandSurface.BayRegion(i + 1, j + 1, land.ArtRevision) == "snow";
    }
}
