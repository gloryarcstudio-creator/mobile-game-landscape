// Step U1080: the fishers' quay (harbour3) and its mended end (harbour6): the page's boxes became squares of parquet under the boards of Core/Cladding, its posts had eight sides. Every box of the page is found again
// with the way it lies, and what is drawn in its place comes from Core/Pierwork: a plank with worn edges and nails, a beam, a rail, a round pile with its hoop; the boxes of the bank's wall become stones in courses.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Quayboards
    {
        public static bool Has(string type, int corners) => type == "harbour3" && corners == 18081 || type == "harbour6" && corners == 2124;

        // a box as it lies: its middle, its three edges (one points up as far as it can, `Along` is the shorter of the others) and how long they are
        public sealed class Box { public double[] Mid, Up, Along, Col; public double Wide, High, Deep; public bool Stone => Col[0] < 2.2 * Col[2]; public double[] Across => new[] { Up[1] * Along[2] - Up[2] * Along[1], Up[2] * Along[0] - Up[0] * Along[2], Up[0] * Along[1] - Up[1] * Along[0] }; }
        // the box that twelve triangles make, from the corner `from` of the list on; null: it is none
        public static Box Found(BuildingMesh b, List<int> at, int from)
        {
            double[] P(int k) => new double[] { b.Pos[at[k] * 3], b.Pos[at[k] * 3 + 1], b.Pos[at[k] * 3 + 2] }; var axis = new List<double[]>(); var mid = new double[3]; var col = new double[3]; double[] lo = { 9e9, 9e9, 9e9 }, hi = { -9e9, -9e9, -9e9 };
            for (int t = from; t < from + 36; t += 3) { double[] o = P(t), u = P(t + 1), v = P(t + 2); for (int i = 0; i < 3; i++) { u[i] -= o[i]; v[i] -= o[i]; } var n = Sculpt.Unit(new[] { u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0] }); if (axis.Count < 3 && axis.TrueForAll(a => Math.Abs(Dot(a, n)) < .3)) axis.Add(n); }
            if (axis.Count < 3) return null; for (int k = from; k < from + 36; k++) { var p = P(k); for (int i = 0; i < 3; i++) { double d = Dot(axis[i], p); lo[i] = Math.Min(lo[i], d); hi[i] = Math.Max(hi[i], d); col[i] += b.Col[at[k] * 3 + i] / 36.0; } }
            for (int k = from; k < from + 36; k++) { var p = P(k); for (int i = 0; i < 3; i++) { double d = Dot(axis[i], p); if (d - lo[i] > .002 && hi[i] - d > .002) return null; } }      // every corner of a box is a corner of it
            for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) mid[j] += axis[i][j] * (lo[i] + hi[i]) / 2; int up = 0; for (int i = 1; i < 3; i++) if (Math.Abs(axis[i][1]) > Math.Abs(axis[up][1])) up = i; int one = (up + 1) % 3, two = (up + 2) % 3; if (hi[one] - lo[one] > hi[two] - lo[two]) (one, two) = (two, one);
            var top = axis[up]; if (top[1] < 0) top = new[] { -top[0], -top[1], -top[2] }; return new Box { Mid = mid, Up = top, Along = axis[one], Col = col, Wide = hi[two] - lo[two], High = hi[up] - lo[up], Deep = hi[one] - lo[one] };
        }
        static double Dot(double[] a, double[] b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
        // the iron cap of a pile, the wood under it
        static bool Dark(Sculpt.Part q) => q.Col[2] >= q.Col[0] && q.Col[0] < .10 && q.Half(1) < .025; static bool Post(Sculpt.Part q) => (q.Faces == 32 || q.Faces == 64 || q.Faces == 96) && q.Half(0) < .080 && q.Half(2) < .080;

        public static bool Strip(BuildingMesh b, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            if (!Has(b.Type, b.N)) return false; HashSet<int> kept = null; if (Quayworks.Has(b.Type)) { var left = new List<int>(); Quayworks.Strip(b, left, pos, nor, col, tri); kept = new HashSet<int>(left); }
            var m = new Sculpt(pos, nor, col, tri); var parts = Sculpt.Split(b.Pos, b.Col).FindAll(q => kept == null || kept.Contains(q.At[0])); var caps = parts.FindAll(q => q.Faces == 32 && Dark(q)); int seed = b.Type == "harbour3" ? 10800 : 10400;
            foreach (var q in parts)
            {
                seed++; var cap = Post(q) ? caps.Find(c => Math.Abs(c.Mid(0) - q.Mid(0)) < .004 && Math.Abs(c.Mid(2) - q.Mid(2)) < .004) : null; if (cap != null && cap != q) continue;
                if (cap != null) { double foot = 9e9; foreach (var p in parts) if (Post(p) && Math.Abs(p.Mid(0) - q.Mid(0)) < .004 && Math.Abs(p.Mid(2) - q.Mid(2)) < .004) foot = Math.Min(foot, p.Lo[1]); Herds.Pierpile(m, q.Mid(0), q.Mid(2), foot, q.Hi[1] + .024, LandShape.WATER, q.Half(0) / 1.11, false, seed); continue; }
                var boxes = new List<Box>(); if (q.Faces % 12 == 0 && q.Faces <= 36) for (int k = 0; k < q.At.Count; k += 36) boxes.Add(Found(b, q.At, k)); if (boxes.Count == 0 || boxes.Contains(null)) { rest.AddRange(q.At); continue; }
                foreach (var x in boxes) { seed++; if (x.Stone) Herds.Quaystones(m, x, seed); else Herds.Quayplank(m, x, seed); }
            }
            return true;
        }
    }

    public static partial class Herds
    {
        internal static void Quayplank(Sculpt m, Quayboards.Box b, int seed)
        {
            var c = Lit(b.Col, .90 + .16 * Sculpt.Dice(seed, 11)); double thin = Math.Min(b.Wide, Math.Min(b.High, b.Deep)), wear = Math.Min(.34, .0110 / thin); Posed(m, b.Mid, b.Up, b.Along, q => Beam(q, C(0, 0, 0), C(b.Wide / 2, b.High / 2, b.Deep / 2), c, seed, 2, wear)); if (b.High < .12 && b.Deep > .12 && b.Wide < 1.2) Piernails(m, b.Mid, b.Up, b.Along, b.Wide / 2 - .065, b.Deep * .28, b.High / 2);
        }
        // a course of stones as long as the box, each a little different; green where the water stands
        internal static void Quaystones(Sculpt m, Quayboards.Box b, int seed)
        {
            int n = Math.Max(1, (int)Math.Round(b.Wide / .27)); var cut = new double[n + 1]; for (int k = 1; k < n; k++) cut[k] = b.Wide * (k + .36 * (Sculpt.Dice(seed + k, 5) - .5)) / n; cut[n] = b.Wide; double sea = LandShape.WATER - b.Mid[1];
            Planks.Deaf(true, () => Posed(m, b.Mid, b.Up, b.Along, q =>
            {
                for (int k = 0; k < n; k++) { double half = (cut[k + 1] - cut[k]) / 2, deep = b.Deep / 2 * (.985 + .030 * Sculpt.Dice(seed + k, 6)); var c = Lit(Mix(b.Col, FIELDSTONES[(seed + k * 3) % 4], .45), .92 + .22 * Sculpt.Dice(seed + k, 7)); if (sea > -.04) c = Mix(c, C(.150, .200, .110), Math.Min(.55, .25 + sea)); Beam(q, C((cut[k] + cut[k + 1] - b.Wide) / 2, 0, 0), C(half - .0025, b.High / 2, deep), c, seed + k * 13, 1, Math.Min(.30, .0160 / Math.Min(b.High / 2, half))); }
            }));
        }
    }
}
