// Step U987: the yards of the neighbours. The houses of «Пальмовая поляна», «Каменный перевал» and «Снежная долина» stood on bare ground. Now there are woodpiles at the walls, benches and barrels beside the
// porches, a well, racks with fish, a hammock: decorations of the player's own catalogue, those that suit the land. Core/HeadlandPlanting hands them out with the garden (so that ways go round them and nobody
// stands in them), Runtime/HeadlandGarden draws them. Where something is built, or the ground is changed, the thing is gone or finds another place. Everything follows from the land.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Homesteads
    {
        public const string PREFIX = "dec_";               // the kind of such a detail: this and the number of the decoration
        public static bool Is(string kind, out int t) { t = 0; return kind.StartsWith(PREFIX, StringComparison.Ordinal) && int.TryParse(kind.Substring(PREFIX.Length), out t); }

        // where a thing likes to stand: at a wall, beside the porch, out in the yard
        const int WALL = 0, PORCH = 1, YARD = 2;
        struct Spot { public int At; public double X, Z, Y, Turn, Luck; }
        // what each village has, by the number of the decoration, and where; the houses take turns
        static readonly Dictionary<string, (int t, int spot)[]> THINGS = new Dictionary<string, (int, int)[]>
        {
            ["palm"] = new[] { (31, PORCH), (73, YARD), (44, YARD), (21, PORCH), (59, YARD), (84, PORCH), (51, YARD), (31, PORCH), (79, WALL), (45, YARD), (12, WALL), (57, YARD) },
            ["pass"] = new[] { (25, WALL), (13, YARD), (12, PORCH), (29, YARD), (91, YARD), (31, PORCH), (34, YARD), (25, WALL), (68, YARD), (93, WALL), (55, YARD), (54, YARD), (72, YARD) },
            ["snow"] = new[] { (25, WALL), (94, WALL), (54, YARD), (73, YARD), (12, PORCH), (13, YARD), (25, WALL), (38, YARD), (71, WALL), (51, YARD), (12, PORCH) },
        };
        const double ROOM = .44, LEVEL = .11;              // round the middle of a thing: free, and as level as this

        public static string Village(string mesh) { int k = mesh == null ? -1 : mesh.IndexOf('_'); return k < 0 ? "" : mesh.Substring(0, k); }

        // the things of all the yards that can be seen; yard: the cells they stand on are marked in it
        public static void Furnish(LandShape land, Lands lands, List<HeadlandPlanting.Detail> to, bool[] yard)
        {
            if (land.ArtRevision < 455) return; var put = new List<double[]>();
            foreach (var village in THINGS)
            {
                var yards = new List<List<Spot>>(); foreach (var h in land.Neighbours) if (Village(h.mesh) == village.Key && !lands.Hidden(land.Idx(h.i, h.j))) { var free = Spots(land, lands, h); if (free.Count > 0) yards.Add(free); }
                int turn = 0; if (yards.Count > 0) foreach (var (t, at) in village.Value)
                    for (int k = 0; k < yards.Count; k++)
                    {
                        int h = (turn + k) % yards.Count, best = -1; double most = 0; var free = yards[h];
                        for (int q = 0; q < free.Count; q++)
                        {
                            var o = free[q]; if (o.At != at && (at == WALL || o.At == WALL)) continue; double near = 9; foreach (var p in put) near = Math.Min(near, TerraMath.JsHypot(p[0] - o.X, p[1] - o.Z)); if (near < 1.1) continue;
                            double worth = (o.At == at ? 1 : .5) + o.Luck * .4; if (worth > most) { most = worth; best = q; }
                        }
                        if (best < 0) continue; var s = free[best]; free.RemoveAt(best); put.Add(new[] { s.X, s.Z }); turn = h + 1;
                        to.Add(new HeadlandPlanting.Detail { Kind = PREFIX + t, X = s.X, Z = s.Z, Y = s.Y, Turn = s.Turn, Size = 1 });
                        if (yard != null) Mark(land, yard, s.X, s.Z, Reach(t)); break;
                    }
            }
        }

        // how far a thing goes from its middle, where that is more than a cell: a fire with the stumps round it, a hammock, a table with its benches, a clothesline
        static double Reach(int t) => t == 51 ? .58 : t == 44 || t == 45 || t == 34 ? .48 : 0;
        static void Mark(LandShape land, bool[] yard, double x, double z, double reach)
        {
            for (int k = 0; k <= 8; k++)
            {
                double w = k * Math.PI / 4, r = k == 8 ? 0 : reach; TerraMath.Unwarp(x + Math.Cos(w) * r, z + Math.Sin(w) * r, out double gx, out double gz); int i = (int)Math.Floor(gx), j = (int)Math.Floor(gz); if (!land.Inb(i, j)) continue; int c = land.Idx(i, j);
                if (k == 8 || land.Obj[c] == 0 && land.Bld[c] == 0 && land.Path[c] == 0 && land.Heights[c] >= 2) yard[c] = true;
            }
        }

        // the free places round a house: x to its right hand side, z out of its door; what stands at a wall looks away from it, what stands in the yard looks to the lawn before the door
        static List<Spot> Spots(LandShape land, Lands lands, NeighbourSite h)
        {
            double a = h.angle * Math.PI / 180, s = Math.Sin(a), c = Math.Cos(a), hx = h.i + 1, hz = h.j + 1, mx = hx + TerraMath.Wdx(hx, hz), mz = hz + TerraMath.Wdz(hx, hz); var res = new List<Spot>();
            void Look(int at, double x, double z, double turn)
            {
                double u = mx + x * c + z * s, v = mz - x * s + z * c; if (!Free(land, lands, h, u, v, out double y)) return;
                res.Add(new Spot { At = at, X = u, Z = v, Y = y, Turn = a + turn, Luck = TerraMath.Hash(h.i * 13 + res.Count * 7, h.j * 11 + res.Count * 3) });
            }
            foreach (double side in new[] { -1.0, 1.0 }) { Look(WALL, 1.42 * side, -.15, side * Math.PI / 2); Look(WALL, .35 * side, -1.50, Math.PI); Look(PORCH, 1.50 * side, 1.05, side * .35); Look(PORCH, 1.30 * side, 1.75, side * .25); }
            for (int k = 0; k < 20; k++)
                foreach (double r in new[] { 2.0, 2.4, 2.8, 3.2 })
                {
                    double w = (k + (r * 5 % 2) * .5) * Math.PI / 10, x = Math.Sin(w) * r, z = Math.Cos(w) * r; if (z > 0 && Math.Abs(x) < .85) continue;        // the way to the door stays free
                    Look(YARD, x, z, Math.Atan2(-x, 1.8 - z));
                }
            return res;
        }

        // whether a thing can stand at x, z of the drawn map in the yard of a house
        static bool Free(LandShape land, Lands lands, NeighbourSite home, double x, double z, out double y)
        {
            y = 0;
            foreach (var o in land.Neighbours) { double u = o.i + 1, v = o.j + 1; if (o != home && TerraMath.JsHypot(u + TerraMath.Wdx(u, v) - x, v + TerraMath.Wdz(u, v) - z) < 1.70) return false; }
            TerraMath.Unwarp(x, z, out double gx, out double gz); if (!land.Inb((int)Math.Floor(gx), (int)Math.Floor(gz))) return false; int own = land.Idx((int)Math.Floor(gx), (int)Math.Floor(gz)); y = land.SampleY(gx, gz); if (land.Path[own] != 0 || land.NeighbourAt(own)) return false;
            for (int k = 0; k <= 8; k++)
            {
                double w = k * Math.PI / 4, r = k == 8 ? 0 : ROOM, u = gx + Math.Cos(w) * r, v = gz + Math.Sin(w) * r; int i = (int)Math.Floor(u), j = (int)Math.Floor(v); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j);
                if (lands.Hidden(c) || land.Heights[c] < 2 || land.Bld[c] != 0 && !land.NeighbourAt(c) || land.Protected[c] == 1 || land.Obj[c] != 0 || land.BridgeAt[c] != 0 || land.BridgeEnd[c] != 0 || land.StairCell[c] != 0 || land.Rock[c] != 0) return false;
                if (Math.Abs(land.SampleY(u, v) - y) > LEVEL) return false; if (land.Stream != null && land.Stream.Wet(u, v)) return false;
            }
            // no thing under the boughs of a tree
            for (int j = own / land.W - 1; j <= own / land.W + 1; j++) for (int i = own % land.W - 1; i <= own % land.W + 1; i++) if (land.Inb(i, j) && land.Obj[land.Idx(i, j)] == Flora.T_TREE && TerraMath.JsHypot(i + .5 - gx, j + .5 - gz) < 1.0) return false;
            return !HeadlandPlanting.Narrow(land, lands, own);
        }
    }
}
