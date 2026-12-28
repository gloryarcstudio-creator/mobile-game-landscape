// Step U797: the harbour in the evening. Its huts, the quay and the pier come with panes and lanterns that are only painted: when it grew dark the whole harbour stayed dark, though the village shone. Here their glass is
// found by its colour, each pane and lantern with its place and the way it looks, so that it can glow, light what stands beside it (Lamplight) and be seen on the water (Core/Glimmer).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Quayside
    {
        public const int NONE = 0, PANE = 1, LANTERN = 2;
        public sealed class Light { public int Kind; public double X, Y, Z, Nx, Nz, Size; }        // Nx, Nz: the way a pane looks; 0, 0 for a lantern, which shines to all sides. Size: half its height

        // the glass of the huts' windows, of the round one under a roof; of the lanterns and of the small lighthouse on the quay
        static readonly int[] PANES = { 0xffdb86, 0xffdf97, 0xffcf78 }, LANTERNS = { 0xf8cf79, 0xffc05e };
        public static int Glass(double r, double g, double b)          // 0…1, as in the paint box (not linear)
        {
            foreach (int h in PANES) if (Near(h, r, g, b)) return PANE;
            foreach (int h in LANTERNS) if (Near(h, r, g, b)) return LANTERN;
            return NONE;
        }
        public static readonly double[] BYDAY = { .30, .52, .58 };         // step U1046: how such a pane looks by day, when no light burns behind it (linear)
        // the lamp of a building: beside the observatory's door (step U798; the same paint is on the pennants of others), and from step U998 on those of the yards, which stayed dark: on the shipyard, before the
        // people's hall and the inn, and by the door of every workshop, store and market that has grown. type: its name in the mesh files, with or without «bld_»
        public static int Lamp(string type)
        {
            if (type.StartsWith("bld_", StringComparison.Ordinal)) type = type.Substring(4); switch (type)
            {
                case "obs": return 0xffd865;
                case "inn": return 0xf2d27a;
                case "shipyard": case "nhall": case "lumber2": case "gather2": case "sawmill2": case "quarry2": case "fisher2": case "store2": case "market2": return 0xffe9a8;
                case "explorer": case "tower": case "birdst": case "pavil": case "manor": case "terem": case "fort": case "lodge": case "windmill": case "bld_boats": case "boats": return Herds.GLOWS;                           // step U1010 (Core/WatchLamps)
                default: return 0;
            }
        }
        public static bool Near(int h, double r, double g, double b) => Math.Abs(r * 255 - (h >> 16 & 255)) < 1.6 && Math.Abs(g * 255 - (h >> 8 & 255)) < 1.6 && Math.Abs(b * 255 - (h & 255)) < 1.6;

        const double ONE = .27;        // triangles nearer than this to the middle of a light are its own
        // at: the corners of single triangles, three numbers each; kind: what each triangle is. A pane looks away from the middle of the house.
        public static List<Light> Find(IReadOnlyList<double> at, IReadOnlyList<int> kind)
        {
            var all = new List<Light>(); double mx = 0, mz = 0; int n = at.Count / 9; if (n == 0) return all; for (int k = 0; k < at.Count; k += 3) { mx += at[k]; mz += at[k + 2]; } mx /= n * 3; mz /= n * 3;
            var box = new List<double[]>(); var most = new List<double>(); for (int t = 0; t < n; t++)
            {
                if (kind[t] == NONE) continue; int o = t * 9; double x = (at[o] + at[o + 3] + at[o + 6]) / 3, y = (at[o + 1] + at[o + 4] + at[o + 7]) / 3, z = (at[o + 2] + at[o + 5] + at[o + 8]) / 3; int at0 = -1;
                for (int k = 0; k < all.Count && at0 < 0; k++) { var b = box[k]; double dx = (b[0] + b[3]) / 2 - x, dy = (b[1] + b[4]) / 2 - y, dz = (b[2] + b[5]) / 2 - z; if (all[k].Kind == kind[t] && dx * dx + dy * dy + dz * dz < ONE * ONE) at0 = k; }
                if (at0 < 0) { at0 = all.Count; all.Add(new Light { Kind = kind[t] }); box.Add(new[] { 1e9, 1e9, 1e9, -1e9, -1e9, -1e9 }); most.Add(0); }
                var q = box[at0]; for (int c = 0; c < 9; c++) { int i = c % 3; q[i] = Math.Min(q[i], at[o + c]); q[i + 3] = Math.Max(q[i + 3], at[o + c]); }
                if (kind[t] != PANE) continue; double ux = at[o + 3] - at[o], uy = at[o + 4] - at[o + 1], uz = at[o + 5] - at[o + 2], vx = at[o + 6] - at[o], vy = at[o + 7] - at[o + 1], vz = at[o + 8] - at[o + 2], nx = uy * vz - uz * vy, nz = ux * vy - uy * vx, area = Math.Sqrt(nx * nx + nz * nz);
                if (area > most[at0]) { most[at0] = area; all[at0].Nx = nx / area; all[at0].Nz = nz / area; }
            }
            for (int k = 0; k < all.Count; k++) { var l = all[k]; var b = box[k]; l.X = (b[0] + b[3]) / 2; l.Y = (b[1] + b[4]) / 2; l.Z = (b[2] + b[5]) / 2; l.Size = (b[4] - b[1]) / 2; if ((l.X - mx) * l.Nx + (l.Z - mz) * l.Nz < 0) { l.Nx = -l.Nx; l.Nz = -l.Nz; } }
            return all;
        }

        // in a house one window lights up after another: when it is this one's turn, 0…1
        public static double Turn(double x, double y, double z) { double v = Math.Sin(x * 12.9898 + z * 78.233 + y * 37.719) * 43758.5453; return (v - Math.Floor(v)) * .98 + .01; }
    }
}
