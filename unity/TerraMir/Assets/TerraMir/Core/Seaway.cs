// Step U1231: the way of the pleasure boat (Core/Cruise). Over open water from the boat station and back again, some two or three cells from the shores, past what is worth seeing: among all such places those are taken that
// cost the shortest way more, and the way back keeps off the way out where there is another. Then the corners are rounded, as long as there is water on both sides of the boat.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Seaway
    {
        public const double BESIDE = .42, STEP = .25, WORN = 1.3, FEW = 40; public const int OFF = 2;      // so much open water on every side; how far apart the points of the way are; how unwelcome it is to come back along the way out; a shorter trip than this goes farther out; so many cells from the shore it likes best
        const int DEEP = 7; const double NONE = 1e9;
        readonly LandShape land; readonly Func<int, bool> open; readonly int w, h; public readonly byte[] Near; readonly IReadOnlyList<double[]> posts; readonly double[] dear;      // how many cells it is to the next shore, 0: no water there
        static readonly int[] DX = { 1, -1, 0, 0, 1, 1, -1, -1 }, DZ = { 0, 0, 1, -1, 1, -1, 1, -1 };

        // posts: what floats at anchor, x, z and how far one keeps off it: the way goes round it, but it is no shore
        public Seaway(LandShape land, Func<int, bool> open, IReadOnlyList<double[]> posts = null)
        {
            this.posts = posts ?? new double[0][]; dear = new double[land.N]; foreach (var p in this.posts) for (int j = (int)p[1] - 2; j <= (int)p[1] + 2; j++) for (int i = (int)p[0] - 2; i <= (int)p[0] + 2; i++) if (land.Inb(i, j)) { double d = Hyp(i + .5 - p[0], j + .5 - p[1]); int c = land.Idx(i, j); if (d < p[2]) dear[c] = NONE; else if (d < p[2] + .5) dear[c] = Math.Max(dear[c], 2.5); }
            this.land = land; this.open = open; w = land.W; h = land.H; Near = new byte[land.N]; var q = new List<int>(); for (int c = 0; c < land.N; c++) if (open(c)) Near[c] = DEEP; else q.Add(c);
            for (int at = 0; at < q.Count; at++) { int c = q[at], i = c % w, j = c / w; if (Near[c] >= DEEP - 1) continue; for (int d = 0; d < 8; d++) { int a = i + DX[d], b = j + DZ[d]; if (!land.Inb(a, b)) continue; int o = b * w + a; if (Near[o] > Near[c] + 1) { Near[o] = (byte)(Near[c] + 1); q.Add(o); } } }
            for (int c = 0; c < land.N; c++) { int i = c % w, j = c / w, rim = Math.Min(Math.Min(i, j), Math.Min(w - 1 - i, h - 1 - j)) + 1; if (Near[c] > rim) Near[c] = (byte)rim; }
        }
        static double Price(int near) => near <= 1 ? 3.4 : near == 2 ? 1.05 : near == 3 ? 1 : near == 4 ? 1.12 : near == 5 ? 1.4 : 1.8;

        // what it costs from a cell to every other one, and how one gets there; worn: cells that have been sailed already
        public double[] From(int start, double[] worn, int[] prev, double most = NONE)
        {
            var cost = new double[land.N]; for (int c = 0; c < cost.Length; c++) { cost[c] = NONE; if (prev != null) prev[c] = -1; } if (start < 0 || Near[start] == 0) return cost; var heap = new List<(double d, int c)>(); cost[start] = 0; Push(heap, 0, start);
            while (heap.Count > 0)
            {
                var (d, c) = Pop(heap); if (d > cost[c]) continue; if (d > most) break; int i = c % w, j = c / w; for (int k = 0; k < 8; k++)
                {
                    int a = i + DX[k], b = j + DZ[k]; if (!land.Inb(a, b)) continue; int o = b * w + a; if (Near[o] == 0 || dear[o] >= NONE || k > 3 && (Near[j * w + a] == 0 || Near[b * w + i] == 0)) continue;
                    double to = d + (k > 3 ? 1.41421 : 1) * (Price(Near[o]) + dear[o] + (worn != null ? worn[o] : 0)); if (to < cost[o] - 1e-9) { cost[o] = to; if (prev != null) prev[o] = c; Push(heap, to, o); }
                }
            }
            return cost;
        }
        static void Push(List<(double d, int c)> q, double d, int c) { q.Add((d, c)); int k = q.Count - 1; while (k > 0 && q[(k - 1) / 2].d > q[k].d) { (q[k], q[(k - 1) / 2]) = (q[(k - 1) / 2], q[k]); k = (k - 1) / 2; } }
        static (double, int) Pop(List<(double d, int c)> q)
        {
            var top = q[0]; q[0] = q[q.Count - 1]; q.RemoveAt(q.Count - 1); int k = 0; while (true) { int a = 2 * k + 1, b = a + 1, least = k; if (a < q.Count && q[a].d < q[least].d) least = a; if (b < q.Count && q[b].d < q[least].d) least = b; if (least == k) return top; (q[k], q[least]) = (q[least], q[k]); k = least; }
        }

        // where the boat lies: the cell nearest to a point from which it gets out to the open sea; −1: none
        public int Berth(double x, double z, double within = 7, int sea = 80)
        {
            int best = -1; double least = NONE; for (int j = Math.Max(0, (int)(z - within)); j <= Math.Min(h - 1, (int)(z + within)); j++) for (int i = Math.Max(0, (int)(x - within)); i <= Math.Min(w - 1, (int)(x + within)); i++)
            {
                int c = j * w + i; if (Near[c] < OFF || dear[c] > 0) continue; double d = Hyp(i + .5 - x, j + .5 - z) + (Near[c] > OFF ? .2 : 0); if (d < least && d <= within && Wide(c, sea)) { least = d; best = c; }
            }
            return best;
        }
        bool Wide(int c, int sea) { var seen = new HashSet<int> { c }; var q = new List<int> { c }; for (int at = 0; at < q.Count && q.Count < sea; at++) for (int d = 0; d < 4; d++) { int a = q[at] % w + DX[d], b = q[at] / w + DZ[d]; if (land.Inb(a, b) && Near[b * w + a] > 0 && seen.Add(b * w + a)) q.Add(b * w + a); } return q.Count >= sea; }

        // the way from home past as many of these places (x, z, how much each is worth) as there is time for, and home again: cells, the first is home and so is the last
        public List<int> Loop(int home, IReadOnlyList<double[]> places, double most)
        {
            var from = From(home, null, null); var at = new List<int>(); var worth = new List<double>(); foreach (var p in places) { int c = Before(p[0], p[1], from); if (c < 0 || c == home || from[c] * 2 > most) continue; int same = at.IndexOf(c); if (same >= 0) { worth[same] += p[2]; continue; } at.Add(c); worth.Add(p[2]); }
            var all = new List<double[]> { from }; foreach (int c in at) all.Add(From(c, null, null)); double D(int a, int b) => all[a][b == 0 ? home : at[b - 1]]; var tour = new List<int> { 0, 0 }; double far = 0;
            while (true)
            {
                int who = -1, where = 0; double best = 0, more = 0; for (int k = 1; k <= at.Count; k++) { if (tour.Contains(k)) continue; for (int q = 0; q + 1 < tour.Count; q++) { double extra = D(tour[q], k) + D(k, tour[q + 1]) - D(tour[q], tour[q + 1]); if (far + extra > most) continue; double good = worth[k - 1] / (extra + 2); if (good > best) { best = good; who = k; where = q + 1; more = extra; } } }
                if (who < 0) break; tour.Insert(where, who); far += more;
            }
            // little or nothing to see: out to sea and back as well
            if (far < FEW) { int there = -1; double d = 0; for (int c = 0; c < from.Length; c++) if (Near[c] >= OFF && dear[c] == 0 && c != home && from[c] < most * .40 && from[c] > d) { d = from[c]; there = c; } if (there >= 0) { at.Add(there); all.Add(From(there, null, null)); tour.Insert(tour.Count - 1, at.Count); } } if (tour.Count == 2) return null;
            var way = new List<int> { home }; var worn = new double[land.N]; var prev = new int[land.N]; for (int q = 0; q + 1 < tour.Count; q++)
            {
                int a = way[way.Count - 1], b = tour[q + 1] == 0 ? home : at[tour[q + 1] - 1]; From(a, worn, prev); var leg = new List<int>(); for (int c = b; c != a && c >= 0; c = prev[c]) leg.Add(c); leg.Reverse(); foreach (int c in leg) { way.Add(c); for (int j = c / w - 1; j <= c / w + 1; j++) for (int i = c % w - 1; i <= c % w + 1; i++) if (land.Inb(i, j)) worn[j * w + i] = Math.Max(worn[j * w + i], i == c % w && j == c / w ? WORN : WORN * .7); }
            }
            return way;
        }
        // step U1257: a course for a race (Core/Regatta): from not far of x, z over the water to somewhere else, as a line (Line). Of all ways that are long enough the one with the most room on both sides and the gentlest bends; null: there is none
        public List<double[]> Course(double x, double z, double least, double most)
        {
            int berth = Berth(x, z); if (berth < 0) return null; var prev = new int[land.N]; var narrow = new double[land.N]; for (int c = 0; c < land.N; c++) narrow[c] = Near[c] == 1 ? 5 : Near[c] == 2 ? 1.1 : Near[c] == 3 ? .25 : 0; var cost = From(berth, narrow, prev, most * 2); var ends = new List<(double good, int c)>(); for (int c = 0; c < land.N; c++) if (Near[c] >= 3 && dear[c] == 0 && cost[c] >= least && cost[c] <= most * 1.9) ends.Add((Math.Min(cost[c], 78) + 2 * Math.Min((int)Near[c], 4), c));
            ends.Sort((p, q) => p.good != q.good ? q.good.CompareTo(p.good) : p.c.CompareTo(q.c)); var tried = new List<int>(); var ways = new List<(double good, List<int> way)>(); foreach (var (_, end) in ends)
            {
                if (tried.Count >= 24) break; bool close = false; foreach (int o in tried) if (Hyp(end % w - o % w, end / w - o / w) < 6) { close = true; break; } if (close) continue; tried.Add(end);
                var way = new List<int>(); for (int c = end; c >= 0; c = prev[c]) way.Add(c); way.Reverse(); double room = 0, far = 0; for (int k = 0; k < way.Count; k++) { int c = way[k]; room += Math.Min((int)Near[c], 4) - (Near[c] < 2 ? 3 : 0); if (k > 0) far += Hyp(c % w - way[k - 1] % w, c / w - way[k - 1] / w); } if (far >= least && far <= most * 1.1) ways.Add((Math.Min(far, 64) - .5 * Math.Max(0, far - 78) + 9 * room / way.Count, way));
            }
            ways.Sort((p, q) => p.good != q.good ? q.good.CompareTo(p.good) : p.way.Count.CompareTo(q.way.Count)); List<double[]> best = null; double top = -NONE; for (int k = 0; k < ways.Count && k < 4; k++) { var line = Midway(ways[k].way); double far = line.Count * STEP, score = ways[k].good - Bends(line); if (far >= least * .9 && far <= most && score > top) { top = score; best = line; } } return best;
        }
        // step U1258: the shortest good way over the water from here to as near as one gets to there, as a line; null: there is none
        public List<double[]> Passage(double x0, double z0, double x1, double z1, double within = 12)
        {
            int start = -1, end = -1; double least = NONE; for (int j = (int)z0 - 2; j <= (int)z0 + 2; j++) for (int i = (int)x0 - 2; i <= (int)x0 + 2; i++) if (land.Inb(i, j) && Near[j * w + i] > 0 && dear[j * w + i] < NONE) { double d = Hyp(i + .5 - x0, j + .5 - z0); if (d < least) { least = d; start = j * w + i; } } if (start < 0) return null;
            var prev = new int[land.N]; var cost = From(start, null, prev); least = NONE; int r = (int)within + 1; for (int j = (int)z1 - r; j <= (int)z1 + r; j++) for (int i = (int)x1 - r; i <= (int)x1 + r; i++) { if (!land.Inb(i, j)) continue; int c = j * w + i; double d = Hyp(i + .5 - x1, j + .5 - z1); if (Near[c] >= OFF && dear[c] == 0 && cost[c] < NONE && d <= within && d < least - 1e-9) { least = d; end = c; } } if (end < 0) return null;
            var way = new List<int>(); for (int c = end; c >= 0; c = prev[c]) way.Add(c); way.Reverse(); if (way.Count < 2) return null; return Midway(way);
        }
        // step U1260: the best way from here to where the map ends; null: there is none
        public List<double[]> Away(double x0, double z0)
        {
            int start = -1, end = -1; double least = NONE; for (int j = (int)z0 - 3; j <= (int)z0 + 3; j++) for (int i = (int)x0 - 3; i <= (int)x0 + 3; i++) if (land.Inb(i, j) && Near[j * w + i] > 0 && dear[j * w + i] < NONE) { double d = Hyp(i + .5 - x0, j + .5 - z0); if (d < least) { least = d; start = j * w + i; } } if (start < 0) return null;
            var prev = new int[land.N]; var cost = From(start, null, prev); least = NONE; for (int c = 0; c < land.N; c++) { int i = c % w, j = c / w; if (i > 1 && j > 1 && i < w - 2 && j < h - 2 || Near[c] < OFF || cost[c] >= NONE || cost[c] < 6) continue; if (cost[c] < least) { least = cost[c]; end = c; } } if (end < 0) return null;
            var way = new List<int>(); for (int c = end; c >= 0; c = prev[c]) way.Add(c); way.Reverse(); return way.Count < 3 ? null : Midway(way);
        }
        // how many sharp bends a line has, where a boat must come round faster than it can
        public static double Bends(List<double[]> line)
        {
            double bad = 0; for (int k = 4; k < line.Count - 4; k += 2) { double a = Math.Atan2(line[k][0] - line[k - 3][0], line[k][1] - line[k - 3][1]), b = Math.Atan2(line[k + 3][0] - line[k][0], line[k + 3][1] - line[k][1]); bad += Math.Max(0, Math.Abs(Helm.Wrap(b - a)) - .5) * 5; } return bad;
        }
        // from where on the water a place is seen best: three or four cells off, not far from home
        int Before(double x, double z, double[] from)
        {
            int best = -1; double least = NONE; for (int j = Math.Max(0, (int)z - 7); j <= Math.Min(h - 1, (int)z + 7); j++) for (int i = Math.Max(0, (int)x - 7); i <= Math.Min(w - 1, (int)x + 7); i++) { int c = j * w + i; if (Near[c] < OFF || dear[c] > 0 || from[c] >= NONE) continue; double d = Hyp(i + .5 - x, j + .5 - z); if (d > 7) continue; d = Math.Abs(d - 3.4) + .03 * from[c]; if (d < least) { least = d; best = c; } } return best;
        }

        // the cells as a line without corners, its points STEP apart: x, z and how far along each is
        public List<double[]> Line(List<int> cells)
        {
            var p = new List<double[]>(); foreach (int c in cells) p.Add(new[] { c % w + .5, c / w + .5 }); for (int k = 0; k < 60; k++) for (int q = 1; q + 1 < p.Count; q++) { double x = p[q][0] + ((p[q - 1][0] + p[q + 1][0]) / 2 - p[q][0]) * .5, z = p[q][1] + ((p[q - 1][1] + p[q + 1][1]) / 2 - p[q][1]) * .5; if (Free(x, z) && Between(x, z, p[q - 1]) && Between(x, z, p[q + 1])) { p[q][0] = x; p[q][1] = z; } }
            return Even(p);
        }
        // step U1257: the same for a race: without corners as well, but along the middle of the water and not close by the shore inside of a bend
        List<double[]> Midway(List<int> cells)
        {
            var p = new List<double[]>(); foreach (int c in cells) p.Add(new[] { c % w + .5, c / w + .5 }); int Deep(int i, int j) => land.Inb(i, j) ? Math.Min((int)Near[j * w + i], 4) : 0;
            for (int k = 0; k < 44; k++) for (int q = 1; q + 1 < p.Count; q++) { int i = (int)p[q][0], j = (int)p[q][1]; double x = p[q][0] + ((p[q - 1][0] + p[q + 1][0]) / 2 - p[q][0]) * .5 + .055 * (Deep(i + 1, j) - Deep(i - 1, j)), z = p[q][1] + ((p[q - 1][1] + p[q + 1][1]) / 2 - p[q][1]) * .5 + .055 * (Deep(i, j + 1) - Deep(i, j - 1)); if (Free(x, z) && Between(x, z, p[q - 1]) && Between(x, z, p[q + 1])) { p[q][0] = x; p[q][1] = z; } }
            return Even(p);
        }
        static List<double[]> Even(List<double[]> p)
        {
            var line = new List<double[]>(); double s = 0, next = 0; for (int q = 0; q + 1 < p.Count; q++) { double dx = p[q + 1][0] - p[q][0], dz = p[q + 1][1] - p[q][1], l = Hyp(dx, dz); while (next <= s + l && l > 0) { double t = (next - s) / l; line.Add(new[] { p[q][0] + dx * t, p[q][1] + dz * t, next }); next += STEP; } s += l; } return line;
        }
        bool Between(double x, double z, double[] to) { for (double t = .25; t < .9; t += .25) if (!Free(x + (to[0] - x) * t, z + (to[1] - z) * t)) return false; return true; }
        public bool Free(double x, double z)
        {
            foreach (var q in posts) if (Hyp(x - q[0], z - q[1]) < q[2]) return false;             for (int k = 0; k < 9; k++) { double a = k * Math.PI / 4, r = k == 8 ? 0 : BESIDE; int i = (int)Math.Floor(x + Math.Cos(a) * r), j = (int)Math.Floor(z + Math.Sin(a) * r); if (!land.Inb(i, j) || Near[j * w + i] == 0) return false; } return true;
        }
        static double Hyp(double x, double z) => Math.Sqrt(x * x + z * z);
    }
}
