// Step U1259 «Клады на берегах»: in every land that is open a chest is buried on a beach, near water that the player's boat (Core/Freesail) gets to. Where it lies is made out by chance, once, and is kept; when most of the shore round about has
// been drawn on the sea chart (Core/Seachart), a cross appears there. In each chest lies a carved figure for the bow (Core/Figureheads), and nothing else: no coins.
using System;
using System.Collections.Generic;
using System.Text;

namespace TerraMir.Core
{
    public sealed class Hoards
    {
        public const double ROUND = 9, KNOWN = .62, NOSE = .90, LEAST = 3.2, NEAR = 5.2, QUIET = 5;      // so far round about one must know the shore, and so much of it; from the boat's middle to where it touches the ground; so much open water before the shore; from so near one can land; so far from houses it likes best
        // C: the cell of the chest, L: where one gets ashore, U: from there to the water, Edge: how far along it the water begins
        public sealed class Hoard
        {
            public int Land, C = -1, L = -1; public double Ux, Uz, Edge; public bool Crossed, Found, Lies;      // Crossed: on the chart; Lies: there is such a place now
            public double X, Z, Lx, Lz; public double Bx => Lx + Ux * (Edge + NOSE); public double Bz => Lz + Uz * (Edge + NOSE); public double Yaw => Math.Atan2(-Ux, -Uz);      // the chest, the landing, and the boat before it, its bow to the shore
            public string Name => Figureheads.NAMES[Land];
        }
        public readonly List<Hoard> List = new List<Hoard>(); public Func<double> Rand;
        public int Found { get { int n = 0; foreach (var h in List) if (h.Found) n++; return n; } }
        public bool Has(int k) => List.Exists(h => h.Land == k && h.Found);
        public Hoard Of(int land) => List.Find(h => h.Land == land);

        // what the phone remembers: land, cell, landing, and 0 … 3
        public string Saved { get { var s = new StringBuilder(); foreach (var h in List) if (h.C >= 0 || h.Found) s.Append(s.Length > 0 ? ";" : "").Append(h.Land).Append(',').Append(h.C).Append(',').Append((h.Crossed ? 1 : 0) + (h.Found ? 2 : 0)); return s.ToString(); } }
        public static Hoards Read(string saved)
        {
            var all = new Hoards(); foreach (var part in (saved ?? "").Split(';')) { var q = part.Split(','); if (q.Length != 3 || !int.TryParse(q[0], out int k) || !int.TryParse(q[1], out int c) || !int.TryParse(q[2], out int s) || k < 0 || k >= Figureheads.Count || all.Of(k) != null) continue; all.List.Add(new Hoard { Land = k, C = c, Crossed = (s & 1) != 0, Found = (s & 2) != 0 }); } return all;
        }

        // ---- where they lie. cost: how far by boat it is to a cell (Core/Seaway)
        public void Bury(LandShape land, Lands lands, Construction sites, Folk folk, double[] cost, Func<double, double, bool> open)
        {
            bool Dry(int c) => land.Obj[c] == 0 && land.Bld[c] == 0 && land.Rock[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && !lands.Hidden(c) && !land.Planked(c) && folk.Walkable(c) && !land.Drowned(c) && !land.Burns(c); double Tall(int c) => land.StandY(c % land.W + .5, c / land.W + .5);
            bool Lane(int c, double ux, double uz, out double edge)
            {
                double x = c % land.W + .5, z = c / land.W + .5; edge = -1; for (double s = .10; s <= 1.10; s += .05) if (land.StandY(x + ux * s, z + uz * s) < LandShape.WATER - .035) { edge = s; break; } if (edge < .2 || land.StandY(x + ux * (edge + .75), z + uz * (edge + .75)) > LandShape.WATER - .09) return false;
                for (double s = edge + .35; s <= edge + LEAST; s += .4) { double wide = s < edge + .8 ? .30 : .50; if (!open(x + ux * s, z + uz * s) || !open(x + ux * s - uz * wide, z + uz * s + ux * wide) || !open(x + ux * s + uz * wide, z + uz * s - ux * wide)) return false; }
                int i = (int)(x + ux * (edge + LEAST)), j = (int)(z + uz * (edge + LEAST)); for (int b = -1; b <= 1; b++) for (int a = -1; a <= 1; a++) if (land.Inb(i + a, j + b) && cost[land.Idx(i + a, j + b)] < 1e8) return true; return false;
            }
            // the landing that belongs to a chest in this cell; −1: there is none
            int Landing(int c, out double ux, out double uz, out double edge)
            {
                ux = uz = edge = 0; int best = -1; double good = -1e9; if (!Dry(c)) return -1; double y = Tall(c); for (int j = c / land.W - 1; j <= c / land.W + 1; j++) for (int i = c % land.W - 1; i <= c % land.W + 1; i++)
                {
                    if (!land.Inb(i, j)) continue; int l = land.Idx(i, j); if (l == c || !Dry(l) || !folk.IsShore(l) || Tall(l) > LandShape.WATER + .55 || Math.Abs(Tall(l) - y) > .30) continue; double dx = i - c % land.W, dz = j - c / land.W, d = Math.Sqrt(dx * dx + dz * dz); for (int k = 0; k < 16; k++) { double a = k * Math.PI / 8, x = Math.Sin(a), z = Math.Cos(a), along = (x * dx + z * dz) / d; if (along < .68 || !Lane(l, x, z, out double e)) continue; double score = along * 2 - Math.Abs(e - .55) - (d > 1.1 ? .3 : 0); if (score > good) { good = score; best = l; ux = x; uz = z; edge = e; } }
                }
                return best;
            }
            void Put(Hoard h, int c, int l, double ux, double uz, double edge) { h.C = c; h.L = l; h.Ux = ux; h.Uz = uz; h.Edge = edge; h.X = c % land.W + .5; h.Z = c / land.W + .5; h.Lx = l % land.W + .5; h.Lz = l / land.W + .5; h.Lies = true; }
            var best = new (double good, int c, int l, double ux, double uz, double edge)[Figureheads.Count]; var seek = new bool[best.Length]; for (int k = 0; k < best.Length; k++)
            {
                best[k].good = -1e9; best[k].c = -1; var h = Of(k); if (h != null) { h.Lies = false; if (h.C >= 0 && h.C < land.N && land.Region[h.C] == k) { int l = Landing(h.C, out double x, out double z, out double e); if (l >= 0) { Put(h, h.C, l, x, z, e); continue; } } if (h.Found) continue; } seek[k] = k == 0 || lands.LandOpen(k);
            }
            for (int c = 0; c < land.N; c++)
            {
                int k = land.Region[c]; if (k < 0 || k >= best.Length || !seek[k] || land.Heights[c] < 2 || Tall(c) > LandShape.WATER + .75) continue; int l = Landing(c, out double ux, out double uz, out double edge); if (l < 0) continue;
                double home = QUIET; foreach (var b in sites.List) home = Math.Min(home, Math.Sqrt((b.I + 1 - c % land.W) * (b.I + 1 - c % land.W) + (b.J + 1 - c / land.W) * (double)(b.J + 1 - c / land.W))); double good = home + (Rand?.Invoke() ?? .5) * 2.5, y = Tall(c); for (int j = c / land.W - 2; j <= c / land.W + 2; j++) for (int i = c % land.W - 2; i <= c % land.W + 2; i++)
                {
                    if (!land.Inb(i, j)) continue; int o = land.Idx(i, j); bool near = Math.Abs(i - c % land.W) < 2 && Math.Abs(j - c / land.W) < 2; if (land.Heights[o] < 2) continue; if (Tall(o) > y + .30) good -= near ? 1.3 : .6; else if (near && Math.Abs(Tall(o) - y) < .16 && Dry(o)) good += .5; if (land.Obj[o] != 0) good -= near ? 1.7 : .4;
                }
                for (double s = edge + LEAST; s < edge + 9; s += 1) { if (!open(l % land.W + .5 + ux * s, l / land.W + .5 + uz * s)) break; good += .35; }      /* a beach before open water, not a ledge over a ditch */ if (good > best[k].good) best[k] = (good, c, l, ux, uz, edge);
            }
            for (int k = 0; k < best.Length; k++) { if (best[k].c < 0) continue; var h = Of(k); if (h == null) List.Add(h = new Hoard { Land = k }); h.Crossed = false; Put(h, best[k].c, best[k].l, best[k].ux, best[k].uz, best[k].edge); } List.Sort((a, b) => a.Land.CompareTo(b.Land));
            var bare = new HashSet<int>(); foreach (var h in List) if (h.Lies) for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) if (land.Inb(h.C % land.W + i, h.C / land.W + j)) bare.Add(h.C + j * land.W + i); land.Swept = bare.Contains;
        }

        // has enough of the shore been seen? goal: what can be seen from the water at all. The first whose cross has just appeared, or null
        public Hoard Crosses(LandShape land, Seachart chart, bool[] goal)
        {
            foreach (var h in List)
            {
                if (!h.Lies || h.Crossed || h.Found || !chart.Has(h.C)) continue; int all = 0, has = 0, r = (int)ROUND; for (int j = h.C / land.W - r; j <= h.C / land.W + r; j++) for (int i = h.C % land.W - r; i <= h.C % land.W + r; i++) { if (!land.Inb(i, j) || (i + .5 - h.X) * (i + .5 - h.X) + (j + .5 - h.Z) * (j + .5 - h.Z) > ROUND * ROUND) continue; int c = land.Idx(i, j); if (!goal[c]) continue; all++; if (chart.Has(c)) has++; }
                if (all > 0 && has >= KNOWN * all) { h.Crossed = true; return h; }
            }
            return null;
        }
        // the one before which the boat lies
        public Hoard Before(double x, double z) { Hoard best = null; double least = NEAR; foreach (var h in List) if (h.Lies && h.Crossed && !h.Found) { double d = Math.Sqrt((h.Bx - x) * (h.Bx - x) + (h.Bz - z) * (h.Bz - z)); if (d < least) { least = d; best = h; } } return best; }
    }
}
