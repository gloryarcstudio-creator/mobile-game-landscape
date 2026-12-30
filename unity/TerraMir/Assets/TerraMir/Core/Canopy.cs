// Step U770: the crowns as they are drawn. The birds, monkeys, nests and flowers of the trees take the top of a tree from the page, 1.31 of its size above the ground, a ball .6 wide below it. The trees of
// Glory's groves are up to half as high again and far wider, so whatever sat on a crown sat inside it, unseen. From the drawn meshes this keeps for every kind of tree how high its leaves reach over each
// place, and how low they hang. LandShape.Treetop and Perch ask it; without it (the world of the tests, the page's trees) both give the page's heights.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Canopy
    {
        const int G = 36; const double R = 1.12, TRUNK = .24, NONE = -9;      // cells across, half their width in the tree's own size; nearer than TRUNK the wood would count as leaves below
        sealed class Crown { public readonly float[] High = new float[G * G], Low = new float[G * G]; public double Peak = NONE; }
        readonly LandShape land; readonly Dictionary<string, Crown> kinds = new Dictionary<string, Crown>();
        public Canopy(LandShape land) { this.land = land; }
        public bool Knows(string kind) => kinds.ContainsKey(kind);

        // a tree's mesh: corners in the page's space, three numbers each, and the triangles
        public void Add(string kind, IReadOnlyList<float> pos, IReadOnlyList<int> tri)
        {
            var c = new Crown(); for (int k = 0; k < G * G; k++) { c.High[k] = (float)NONE; c.Low[k] = -(float)NONE; }
            double At(double v) => (v / R + 1) * .5 * G - .5;
            for (int t = 0; t + 2 < tri.Count; t += 3)
            {
                int p = tri[t] * 3, q = tri[t + 1] * 3, r = tri[t + 2] * 3; double ax = At(pos[p]), az = At(pos[p + 2]), bx = At(pos[q]), bz = At(pos[q + 2]), cx = At(pos[r]), cz = At(pos[r + 2]), ay = pos[p + 1], by = pos[q + 1], cy = pos[r + 1], area = (bx - ax) * (cz - az) - (bz - az) * (cx - ax); if (Math.Abs(area) < 1e-6) continue;
                int i0 = Math.Max(0, (int)Math.Ceiling(Math.Min(ax, Math.Min(bx, cx)))), i1 = Math.Min(G - 1, (int)Math.Floor(Math.Max(ax, Math.Max(bx, cx)))), j0 = Math.Max(0, (int)Math.Ceiling(Math.Min(az, Math.Min(bz, cz)))), j1 = Math.Min(G - 1, (int)Math.Floor(Math.Max(az, Math.Max(bz, cz))));
                for (int j = j0; j <= j1; j++)
                    for (int i = i0; i <= i1; i++)
                    {
                        double u = ((i - ax) * (cz - az) - (j - az) * (cx - ax)) / area, v = ((bx - ax) * (j - az) - (bz - az) * (i - ax)) / area; if (u < 0 || v < 0 || u + v > 1) continue;
                        float y = (float)(ay + (by - ay) * u + (cy - ay) * v); int k = j * G + i; if (y > c.High[k]) c.High[k] = y; if (y < c.Low[k]) c.Low[k] = y;
                    }
            }
            for (int k = 0; k + 2 < pos.Count; k += 3) if (pos[k] * pos[k] + pos[k + 2] * pos[k + 2] < .006) c.Peak = Math.Max(c.Peak, pos[k + 1]);
            kinds[kind] = c;
        }

        // between the four cells round a place, those without leaves left out; NONE where there is no leaf
        static double Read(float[] f, double x, double z)
        {
            double u = (x / R + 1) * .5 * G - .5, v = (z / R + 1) * .5 * G - .5; int i = (int)Math.Floor(u), j = (int)Math.Floor(v); double sum = 0, all = 0;
            for (int q = 0; q < 4; q++) { int a = i + (q & 1), b = j + (q >> 1); if (a < 0 || b < 0 || a >= G || b >= G || Math.Abs(f[b * G + a]) > 8) continue; double w = ((q & 1) == 1 ? u - i : 1 - u + i) * (q > 1 ? v - j : 1 - v + j) + 1e-6; sum += w * f[b * G + a]; all += w; }
            return all < .2 ? NONE : sum / all;
        }

        bool Tree(int c, out Crown crown, out Flora.Inst at) { at = default; string kind = Orchard.Old(land.Obj[c]) ? "blossom" : Acacias.Kind(land, c) ?? Flora.TreeZone(c, land.W, land.ArtRevision); string own = Named?.Invoke(c, kind); if ((own == null || !kinds.TryGetValue(own, out crown)) && !kinds.TryGetValue(kind, out crown)) return false; at = Flora.Place(land, c, 1); return true; }
        // a place of the world as the tree sees it (three.js turns by Rot), and back
        static void Turn(double x, double z, double a, out double u, out double v) { double cos = Math.Cos(a), sin = Math.Sin(a); u = x * cos - z * sin; v = x * sin + z * cos; }

        // the height of the leaves over the place x, z on the tree of cell c, whose size is sc; NaN beside the crown
        public double Over(int c, double sc, double x, double z)
        {
            sc *= land.Young(c); if (sc <= 0 || !Tree(c, out var crown, out var p)) return double.NaN; Turn((x - p.X) / sc, (z - p.Z) / sc, p.Rot, out var u, out var v); double y = Read(crown.High, u, v); return y == NONE ? double.NaN : p.Y + y * sc;
        }

        // step U1167: in a wood the crowns grow into one another, and what sits on one of them would be inside its neighbour's leaves: the height of the highest leaves over the place, whichever tree round the cell c they are of
        public Func<int, string, string> Named;       // under what name the tree of a cell is drawn where the trees of its kind are not all alike
        public Func<int, double> Grown;               // how far it has grown; nothing: all of them wholly
        public double Highest(int c, double x, double z, double own)
        {
            int i0 = c % land.W, j0 = c / land.W; for (int j = Math.Max(0, j0 - 1); j <= Math.Min(land.H - 1, j0 + 1); j++) for (int i = Math.Max(0, i0 - 1); i <= Math.Min(land.W - 1, i0 + 1); i++)
            {
                int n = land.Idx(i, j); if (n == c || land.Obj[n] != Flora.T_TREE) continue; double grown = Grown?.Invoke(n) ?? 1; if (grown <= 0) grown = 1; double h = Over(n, (.85 + TerraMath.Hash(i + 13, j + 29) * .4) * grown, x, z); if (h > own) own = h;
            }
            return own;
        }

        // and how a tail so long lies on the crown of the tree c that hangs down from x, y, z towards dx, dz (of length 1): the angle it is lifted from the vertical, a little of it over the leaves
        public double Laid(int c, double sc, double x, double y, double z, double dx, double dz, double length)
        {
            double h = Over(c, sc, x + dx * length * .8, z + dz * length * .8); if (double.IsNaN(h)) return .35; h = Highest(c, x + dx * length * .8, z + dz * length * .8, h) + .03; return Math.PI / 2 - Math.Asin(Math.Max(-.30, Math.Min(.94, (y - h) / (length * .85))));
        }

        // the very top over the trunk: a fir's ends in a point, narrower than a cell
        public double Top(int c, double sc) { sc *= land.Young(c); if (sc <= 0 || !Tree(c, out var crown, out var p)) return double.NaN; double y = Math.Max(crown.Peak - .02, Read(crown.High, 0, 0)); return y < 0 ? double.NaN : p.Y + y * sc; }

        // and that of the lowest leaves there
        public double Under(int c, double sc, double x, double z)
        {
            sc *= land.Young(c); if (sc <= 0 || !Tree(c, out var crown, out var p)) return double.NaN; Turn((x - p.X) / sc, (z - p.Z) / sc, p.Rot, out var u, out var v); double y = Read(crown.Low, u, v); return y == NONE ? double.NaN : p.Y + y * sc;
        }

        // where the crown ends the way a (the angle of cos, sin), and a place under its rim so far out (1: at the very end), its height that of the lowest leaves there
        public double[] Rim(int c, double sc, double a, double far)
        {
            sc *= land.Young(c); if (sc <= 0 || !Tree(c, out var crown, out var p)) return null; Turn(Math.Cos(a), Math.Sin(a), p.Rot, out var u, out var v); double r = R * 1.3; while (r > TRUNK && Read(crown.High, u * r, v * r) == NONE) r -= .02;
            r = Math.Max(TRUNK, r * far); double y = NONE; for (double q = r; y == NONE && q > TRUNK * .9; q -= .04) y = Read(crown.Low, u * q, v * q); if (y == NONE) return null; return new[] { p.X + Math.Cos(a) * r * sc, p.Y + y * sc, p.Z + Math.Sin(a) * r * sc };
        }

        // a place on the skin of the crown, from its middle the way dx, dy, dz (dy is up)
        public double[] Skin(int c, double sc, double dx, double dy, double dz)
        {
            sc *= land.Young(c); if (sc <= 0 || !Tree(c, out var crown, out var p)) return null; double top = Read(crown.High, 0, 0); if (top == NONE) return null; Turn(dx, dz, p.Rot, out var u, out var v); double from = top * .58, r = 0, l = Math.Sqrt(dx * dx + dy * dy + dz * dz); dy /= l; u /= l; v /= l;
            while (r < 2) { double h = Read(crown.High, u * (r + .02), v * (r + .02)); if (h == NONE || from + dy * (r + .02) > h) break; r += .02; }
            return new[] { p.X + dx / l * r * sc, p.Y + (from + dy * r) * sc, p.Z + dz / l * r * sc };
        }
    }
}
