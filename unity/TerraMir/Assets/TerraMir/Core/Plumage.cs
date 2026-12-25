// Step U733: the wings of the birds. On the page a wing is one or two flat boards; here the same boards (their length, their slant, their colours) become a wing: a round front edge drawn back to
// the tip, a fuller middle, the ends of the feathers along the back edge, a little thickness and a bend. A bird whose wings lie along x looks along +z, one whose wings lie along z looks along +x.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Plumage
    {
        // wings that are no feathers: insects, bats, a shell
        static readonly string[] BARE = { "dragonfly", "puddler", "monarch", "chafer", "rs_bfl", "fbt_", "bao_", "scb_", "trm_", "ccd_", "ltg_", "tts_", "rooster_", "turkey_", "ptb_", "glh_", "nkt_" };
        const double LEAST = .017, SMALL = .07, FLAT = .3, BIG = .17, TINY = .04;                 // the shortest wing worth it, up to what length it is a small one (step U764: fewer triangles), how thin a board is, from what length the feathers' ends show, from what length a wing is laid of feathers (step U878)
        const int LOOKS = 24, FINGERS = 6;
        // birds drawn with their wings on: the thin boards beside the body are the wings
        static readonly string[] WHOLE = { "swallow", "dove", "sky_bird", "cnd_body", "stork_flying" };
        public static bool Whole(string type) => Array.IndexOf(WHOLE, type) >= 0;
        // the corners (three numbers each) of the boards of the wings in the model p; the rest is the body
        public static void Boards(float[] p, List<int> wings, List<int> body)
        {
            wings.Clear(); body.Clear(); var o = new double[3]; var a = new double[3]; var b = new double[3]; var c = new double[3]; int n = p.Length / 3, k = 0;
            while (k + 2 < n)
            {
                bool box = Rounding.Box(p, k, o, a, b, c); int step = box ? Rounding.CORNERS : 3; var into = body;
                if (box) { double[] half = new double[3]; for (int x = 0; x < 3; x++) half[x] = Math.Abs(a[x]) + Math.Abs(b[x]) + Math.Abs(c[x]); double thin = Rounding.Least(a, b, c); if (thin < .022 && half[1] < half[0] * .6 && Math.Abs(o[0]) > half[0] * .7 && Math.Abs(o[0]) > .03) into = wings; }
                for (int i = 0; i < step; i++) into.Add(k + i); k += step;
            }
        }

        public static bool Is(string type) { if (type == "frb_wr" || type == "frb_wl") return true; if (type.IndexOf("wing", StringComparison.Ordinal) < 0 || type == "lapwing") return false; foreach (var b in BARE) if (type.StartsWith(b, StringComparison.Ordinal)) return false; return true; }

        // p, c: corners by three (a triangle: nine numbers) and their colours. False: this is no spread wing, leave it as it is. pos, nor, col: corners, tri: triangles seen from outside in a right-handed space
        public static bool Shape(IReadOnlyList<double> p, IReadOnlyList<double> c, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            int n = p.Count / 9; if (n == 0) return false; var lo = new[] { 1e9, 1e9, 1e9 }; var hi = new[] { -1e9, -1e9, -1e9 }; for (int k = 0; k < p.Count; k++) { lo[k % 3] = Math.Min(lo[k % 3], p[k]); hi[k % 3] = Math.Max(hi[k % 3], p[k]); }
            double sx = hi[0] - lo[0], sy = hi[1] - lo[1], sz = hi[2] - lo[2]; if (sz < FLAT * sy && sx > sy) return Upright(p, c, pos, nor, col, tri); int a = sx >= sz ? 0 : 2; double len = Math.Max(sx, sz), wide = Math.Min(sx, sz); if (wide < 1e-6 || len < wide * 1.1 || sy > wide * FLAT && sy > len * .12) return false;
            bool both = lo[a] < -.3 * len && hi[a] > .3 * len; if ((both ? len / 2 : len) < LEAST) return false;
            if (both) { if (!Side(p, c, a, 1, Root(p, a, 1), hi[a], pos, nor, col, tri) || !Side(p, c, a, -1, Root(p, a, -1), -lo[a], pos, nor, col, tri)) return false; }
            else { int s = Math.Abs(hi[a]) >= Math.Abs(lo[a]) ? 1 : -1; double from = s > 0 ? lo[a] : -hi[a], to = s > 0 ? hi[a] : -lo[a]; if (!Side(p, c, a, s, from, to, pos, nor, col, tri)) return false; }
            return true;
        }

        // step U764: the corners of the boards of a wing that has small balls on it (spots: theirs), null: it has none
        public static List<int> Spots(float[] p, List<int> spots)
        {
            var boards = new List<int>(); double[] o = new double[3], a = new double[3], b = new double[3], c = new double[3]; int n = p.Length / 3, k = 0; while (k + 2 < n) { bool box = Rounding.Box(p, k, o, a, b, c); for (int i = box ? Rounding.CORNERS : 3; i > 0; i--) (box ? boards : spots).Add(k++); }
            if (spots.Count == 0 || boards.Count == 0) return null; double Far(List<int> l, int from, int till) { double far = 0; for (int g = 0; g < 3; g++) { double lo = 1e9, hi = -1e9; for (int i = from; i < till; i++) { double v = p[l[i] * 3 + g]; lo = Math.Min(lo, v); hi = Math.Max(hi, v); } far = Math.Max(far, hi - lo); } return far; }
            double all = Far(boards, 0, boards.Count); for (int t = 0; t < spots.Count; t += 60) if (Far(spots, t, Math.Min(spots.Count, t + 60)) > .25 * all) return null; return boards;     // a ball has twenty triangles
        }

        // step U764: a wing that is modelled upright (its front edge above): laid down, shaped, set up again
        static bool Upright(IReadOnlyList<double> p, IReadOnlyList<double> c, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var q = new double[p.Count]; for (int k = 0; k + 2 < q.Length; k += 3) { q[k] = p[k]; q[k + 1] = p[k + 2]; q[k + 2] = p[k + 1]; } int from = pos.Count, first = tri.Count; if (!Shape(q, c, pos, nor, col, tri)) return false;
            for (int k = from; k + 2 < pos.Count; k += 3) { (pos[k + 1], pos[k + 2]) = (pos[k + 2], pos[k + 1]); (nor[k + 1], nor[k + 2]) = (nor[k + 2], nor[k + 1]); } for (int t = first; t + 2 < tri.Count; t += 3) (tri[t + 1], tri[t + 2]) = (tri[t + 2], tri[t + 1]); return true;
        }

        // where the boards of one side begin: in the middle, or beside the body
        static double Root(IReadOnlyList<double> p, int a, int s)
        {
            double least = 1e9; for (int t = 0; t + 8 < p.Count; t += 9) { double u = s * p[t + a], v = s * p[t + 3 + a], w = s * p[t + 6 + a], lo = Math.Min(u, Math.Min(v, w)), hi = Math.Max(u, Math.Max(v, w)); if (hi <= 0) continue; if (lo <= 0) return 0; least = Math.Min(least, lo); } return least;
        }

        // one wing: from its root to its tip along the axis a (0 or 2) in the direction s
        static bool Side(IReadOnlyList<double> p, IReadOnlyList<double> c, int a, int s, double from, double to, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            int f = 2 - a; double len = to - from; var lead = new double[LOOKS + 1]; var trail = new double[LOOKS + 1]; double fullest = 0;
            for (int k = 0; k <= LOOKS; k++)   // the front and the back edge of the boards at this place
            {
                double at = s * (from + len * Math.Max(.004, Math.Min(.996, k / (double)LOOKS))); lead[k] = -1e9; trail[k] = 1e9;
                for (int t = 0; t + 8 < p.Count; t += 9) for (int e = 0; e < 3; e++)
                {
                    int i = t + e * 3, j = t + (e + 1) % 3 * 3; double u = p[i + a] - at, v = p[j + a] - at; if (u * v > 0 || u == v) continue; double m = u / (u - v), z = p[i + f] + (p[j + f] - p[i + f]) * m; lead[k] = Math.Max(lead[k], z); trail[k] = Math.Min(trail[k], z);
                }
                if (lead[k] < trail[k]) { if (k == 0) return false; lead[k] = lead[k - 1]; trail[k] = trail[k - 1]; }
                fullest = Math.Max(fullest, lead[k] - trail[k]);
            }
            for (int k = LOOKS; k > 0; k--) if (lead[k] - trail[k] < fullest * .3) { double mid = (lead[k] + trail[k]) / 2; int q = k; while (q > 0 && lead[q] - trail[q] < fullest * .3) q--; double half = (lead[q] - trail[q]) / 2; lead[k] = mid + half * .6; trail[k] = mid - half * .6; } else break;   // a slanted board ends in a corner
            Smooth(lead); Smooth(trail);

            if (len >= TINY) { Feathered(p, c, a, s, from, len, lead, trail, new Sculpt(pos, nor, col, tri)); return true; }
            bool big = len >= BIG; int along = big ? 5 + FINGERS * 2 : len < SMALL ? 5 : 8, across = big ? 4 : len < SMALL ? 2 : 3, first = pos.Count / 3; double[] ts = new double[along + 1];
            for (int k = 0; k <= along; k++) ts[k] = big ? k <= 5 ? .42 * k / 5.0 : .42 + .58 * (k - 5) / (FINGERS * 2.0) : k / (double)along;
            var P = new double[2, along + 1, across + 1, 3]; double thick = 0;
            for (int k = 0; k <= along; k++)
            {
                double t = ts[k], l = Look(lead, t), b = Look(trail, t), chord = Math.Max(1e-5, l - b), tip = Math.Max(0, (t - .5) / .5), round = Math.Sqrt(Math.Max(0, 1 - Math.Pow(tip, 2.6)));
                double front = l - chord * .55 * (1 - round) - chord * .10 * Math.Pow(1 - Math.Min(1, t / .25), 2), back = b - chord * .42 * Math.Sin(Math.PI * Math.Min(1, t * .85 + .12)) * (1 - tip * tip) + chord * .34 * (1 - round);
                if (big && k > 5 && k < along && (k - 5) % 2 == 1) back += chord * (.10 + .12 * tip);      // between two feathers
                if (back > front - chord * .04) { double mid = (front + back) / 2; front = mid + chord * .02; back = mid - chord * .02; }
                thick = Math.Max(chord * .10, Math.Min(.003, len * .043)) * (1 - .6 * t);
                for (int q = 0; q <= across; q++)
                {
                    double v = q / (double)across, z = front + (back - front) * v, seen = Math.Max(.02, Math.Min(.98, v)), fromBoard = l + (b - l) * seen, x = s * (from + len * Math.Max(.004, Math.Min(.996, t))), high = Height(p, a, f, x, fromBoard, out _, out _), hump = Math.Sin(Math.PI * Math.Pow(v, .7)) * thick;
                    double y = high + len * .05 * t * t + chord * .05 * Math.Sin(Math.PI * v); for (int o = 0; o < 2; o++) { P[o, k, q, a] = s * (from + len * t); P[o, k, q, f] = z; P[o, k, q, 1] = y + (o == 0 ? hump * .62 : -hump * .38); }
                }
            }
            for (int o = 0; o < 2; o++) for (int k = 0; k <= along; k++) for (int q = 0; q <= across; q++)
            {
                double t = ts[k], v = q / (double)across, l = Look(lead, t), b = Look(trail, t), x = s * (from + len * Math.Max(.01, Math.Min(.99, t))), z = l + (b - l) * Math.Max(.04, Math.Min(.96, v));
                Height(p, a, f, x, z, out int top, out int low); int at = o == 0 ? top : low; double shade = 1 - .16 * t * t - .12 * v * v + .08 * (1 - v) * (1 - t);
                for (int g = 0; g < 3; g++) pos.Add(P[o, k, q, g]); for (int g = 0; g < 3; g++) col.Add(Math.Max(0, Math.Min(1, c[at + g] * shade)));
                int k0 = Math.Max(0, k - 1), k1 = Math.Min(along, k + 1), q0 = Math.Max(0, q - 1), q1 = Math.Min(across, q + 1); var A = new double[3]; var B = new double[3]; for (int g = 0; g < 3; g++) { A[g] = P[o, k1, q, g] - P[o, k0, q, g]; B[g] = P[o, k, q1, g] - P[o, k, q0, g]; }
                double nx = A[1] * B[2] - A[2] * B[1], ny = A[2] * B[0] - A[0] * B[2], nz = A[0] * B[1] - A[1] * B[0], big1 = Math.Sqrt(nx * nx + ny * ny + nz * nz), turn = big1 < 1e-15 ? 0 : (ny >= 0) == (o == 0) ? 1 / big1 : -1 / big1;
                if (turn == 0) { nx = nz = 0; ny = o == 0 ? 1 : -1; turn = 1; } nor.Add(nx * turn); nor.Add(ny * turn); nor.Add(nz * turn);
            }
            int row = across + 1, sheet = (along + 1) * row; bool flip = (a == 0) == (s > 0);
            for (int o = 0; o < 2; o++) for (int k = 0; k < along; k++) for (int q = 0; q < across; q++)
            {
                int i = first + o * sheet + k * row + q; if (flip == (o == 0)) { tri.Add(i); tri.Add(i + row); tri.Add(i + 1); tri.Add(i + 1); tri.Add(i + row); tri.Add(i + row + 1); } else { tri.Add(i); tri.Add(i + 1); tri.Add(i + row); tri.Add(i + 1); tri.Add(i + row + 1); tri.Add(i + row); }
            }
            return true;
        }

        // where the edges of the finished wing are at t (0 at the root, 1 at the tip), l and b: those of the boards there
        static void Edges(double l, double b, double t, out double front, out double back)
        {
            double chord = Math.Max(1e-5, l - b), tip = Math.Max(0, (t - .5) / .5), round = Math.Sqrt(Math.Max(0, 1 - Math.Pow(tip, 2.6)));
            front = l - chord * .55 * (1 - round) - chord * .10 * Math.Pow(1 - Math.Min(1, t / .25), 2); back = b - chord * .42 * Math.Sin(Math.PI * Math.Min(1, t * .85 + .12)) * (1 - tip * tip) + chord * .34 * (1 - round);
            if (back > front - chord * .04) { double mid = (front + back) / 2; front = mid + chord * .02; back = mid - chord * .02; }
        }

        // step U795: a large wing is laid of feathers: the long ones side by side from the body to the tip, the outer ones apart like fingers, over their roots the front of the wing with two rows of small ones.
        // The colour of every corner is that of the boards at its place
        static readonly double[][] RIM = { new[] { 1, .02, 1, .80 }, new[] { .80, .40, 0, 1.03 }, new[] { .535, .58, .6, .78 }, new[] { .52, .78, .6, .90 }, new[] { .30, 1, 0, 1.06 }, new[] { .05, .62, 0, 1.0 }, new[] { 0, 0, 0, .98 }, new[] { .25, -.34, 0, .94 }, new[] { 1, -.04, 1, .92 } };      // how far back, how high, how far the ends of the small feathers stand out, how light
        static readonly double[] LONG = { 0, .42, .74, .91, 1 }, WIDE = { .80, 1, 1, .76, .26 }, SHORT = { 0, .50, .86, 1 }, NARROW = { .80, 1, .82, .26 };      // a feather of a large wing and of a small one (step U878)
        static void Feathered(IReadOnlyList<double> p, IReadOnlyList<double> c, int a, int s, double from, double len, double[] lead, double[] trail, Sculpt m)
        {
            bool large = len >= BIG; double[] STEPS = large ? LONG : SHORT, WIDTH = large ? WIDE : NARROW; int f = 2 - a, n = !large ? len < SMALL ? 5 : len < .11 ? 7 : 9 : len < .24 ? 12 : 14; double fullest = 0; for (int k = 0; k < lead.Length; k++) fullest = Math.Max(fullest, lead[k] - trail[k]); double thick = Math.Max(fullest * .09, Math.Min(.003, len * .043)); const double PLATE = .86;
            double X(double t) => s * (from + len * Math.Max(.004, Math.Min(.996, t))); void Edge(double t, out double front, out double back) => Edges(Look(lead, t), Look(trail, t), t, out front, out back);
            // the middle of the wing over the place t, z
            double High(double t, double z) { t = Math.Max(0, Math.Min(1, t)); double l = Look(lead, t), b = Look(trail, t), seen = Math.Max(b + (l - b) * .02, Math.Min(l - (l - b) * .02, z)), v = Math.Max(0, Math.Min(1, (l - z) / Math.Max(1e-5, l - b))); return Height(p, a, f, X(t), seen, out _, out _) + len * .05 * t * t + (l - b) * .05 * Math.Sin(Math.PI * v); }
            int Corner(double t, double y, double z, bool up, double light)
            {
                double u = Math.Max(.01, Math.Min(.99, t)), l = Look(lead, u), b = Look(trail, u), seen = Math.Max(b + (l - b) * .04, Math.Min(l - (l - b) * .04, z)); Height(p, a, f, X(u), seen, out int top, out int low); int q = up ? top : low; var at = new double[3]; at[a] = s * (from + len * Math.Max(0, Math.Min(1, t))); at[1] = y; at[f] = z;
                return m.Corner(at, new double[] { 0, up ? 1 : -1, 0 }, Shade(c[q], c[q + 1], c[q + 2], light), 1);
            }
            var foot = new double[n, 2]; var end = new double[n, 2]; for (int k = 0; k < n; k++)
            {
                double w = k / (n - 1.0); foot[k, 0] = .03 + .73 * w; end[k, 0] = 1 - .955 * Math.Pow(1 - w, 1.45); Edge(foot[k, 0], out double front, out double back); foot[k, 1] = front + (back - front) * .28; Edge(end[k, 0], out front, out back); end[k, 1] = k == n - 1 ? (front + back) / 2 : back;
            }
            for (int k = 0; k < n; k++)
            {
                double w = k / (n - 1.0), dx = (end[k, 0] - foot[k, 0]) * len, dz = end[k, 1] - foot[k, 1], l = Math.Sqrt(dx * dx + dz * dz); if (l < 1e-6) continue; dx /= l; dz /= l; int i0 = Math.Max(0, k - 1), i1 = Math.Min(n - 1, k + 1);
                double far = Math.Abs((end[i1, 0] - end[i0, 0]) * len * -dz + (end[i1, 1] - end[i0, 1]) * dx) / (i1 - i0), near = (foot[i1, 0] - foot[i0, 0]) * len * Math.Abs(dz) / (i1 - i0), half = Math.Max(fullest * .045, Math.Max(far * (w > .55 ? .56 : .68), near * .68)), rise = len * .030 * Math.Max(0, w - .45), under = thick * (.18 + .045 * k), tone = (k & 1) == 0 ? 1.03 : .96;
                foreach (bool up in new[] { true, false })
                {
                    int first = m.Count, begin = m.Tri.Count; for (int i = 0; i < STEPS.Length; i++) for (int e = -1; e <= 1; e++)
                    {
                        double u = STEPS[i], bend = l * .035 * Math.Sin(Math.PI * u) * w, x = foot[k, 0] * len + dx * l * u + bend * -dz + e * half * WIDTH[i] * -dz, z = foot[k, 1] + dz * l * u + bend * dx + e * half * WIDTH[i] * dx, t = x / len;
                        double y = High(t, z) - under + rise * u * u + (up ? thick * (e == 0 ? .16 : .02) : -thick * (e == 0 ? .02 : .08)); Corner(t, y, z, up, tone * (e < 0 ? .74 : e == 0 ? 1.05 : .93) * (1 - .12 * u * w));
                    }
                    for (int i = 0; i + 1 < STEPS.Length; i++) for (int e = 0; e < 2; e++) { int q = first + i * 3 + e; m.Face(q, q + 1, q + 3); m.Face(q + 1, q + 4, q + 3); } m.Light(first, begin);
                }
            }
            int ALONG = large ? 12 : len < SMALL ? 6 : 8, row = RIM.Length, start = m.Count, tris = m.Tri.Count; for (int i = 0; i <= ALONG; i++)
            {
                double u = i / (double)ALONG, t = PLATE * u, round = u < .7 ? 1 : Math.Sqrt(Math.Max(.03, 1 - Math.Pow((u - .7) / .3, 2))), comb = .11 * Math.Abs(Math.Sin(u * Math.PI * 5)); Edge(t, out double front, out double back); double deep = (front - back) * (.54 - .20 * u) * (.35 + .65 * round), high = thick * (1 - .55 * u) * (.3 + .7 * round);
                foreach (var r in RIM) { double z = front - deep * r[0] * (1 + comb * r[2]); Corner(t, High(t, z) + high * r[1], z, r[1] >= 0, r[3]); }
            }
            for (int i = 0; i < ALONG; i++) for (int j = 0; j + 1 < row; j++) { int q = start + i * row + j; m.Face(q, q + 1, q + row); m.Face(q + 1, q + row + 1, q + row); } m.Light(start, tris);
        }

        // step U878: on a black wing a feather is told from the next by its sheen, since there is nothing to darken
        static double[] Shade(double r, double g, double b, double light)
        {
            double most = Math.Max(1e-4, Math.Max(r, Math.Max(g, b))), own = Math.Min(1, 1.8 * (1 - Math.Min(r, Math.Min(g, b)) / most)), sheen = Math.Max(0, 1 - most / .30) * .050 * Math.Max(0, Math.Min(1, (light - .74) / .34));      // own: a brown one shines brown, a black one bluish
            double Lit(double v, double cold) => Math.Max(0, Math.Min(1, v * light + sheen * (cold + (v / most - cold) * own))); return new[] { Lit(r, .84), Lit(g, .98), Lit(b, 1.18) };
        }

        static void Smooth(double[] v) { var w = (double[])v.Clone(); for (int k = 0; k < v.Length; k++) { double sum = 0; int n = 0; for (int q = Math.Max(0, k - 2); q <= Math.Min(v.Length - 1, k + 2); q++) { sum += w[q]; n++; } v[k] = sum / n; } }
        static double Look(double[] v, double t) { double at = Math.Max(0, Math.Min(1, t)) * (v.Length - 1); int k = Math.Min(v.Length - 2, (int)at); return v[k] + (v[k + 1] - v[k]) * (at - k); }

        // the middle of the boards over a point; top, low: where the colour of the highest and of the lowest face there stands (the nearest corner, where there is no board)
        static double Height(IReadOnlyList<double> p, int a, int f, double x, double z, out int top, out int low)
        {
            double hi = -1e9, lo = 1e9, near = 1e18, by = 0; int close = 0; top = low = -1;
            for (int t = 0; t + 8 < p.Count; t += 9)
            {
                double ax = p[t + a], az = p[t + f], bx = p[t + 3 + a], bz = p[t + 3 + f], cx = p[t + 6 + a], cz = p[t + 6 + f], d = (bz - cz) * (ax - cx) + (cx - bx) * (az - cz);
                double mx = (ax + bx + cx) / 3 - x, mz = (az + bz + cz) / 3 - z, m = mx * mx + mz * mz; if (m < near) { near = m; close = t; by = (p[t + 1] + p[t + 4] + p[t + 7]) / 3; }
                if (Math.Abs(d) < 1e-14) continue; double u = ((bz - cz) * (x - cx) + (cx - bx) * (z - cz)) / d, v = ((cz - az) * (x - cx) + (ax - cx) * (z - cz)) / d, w = 1 - u - v; if (u < -1e-6 || v < -1e-6 || w < -1e-6) continue;
                double y = u * p[t + 1] + v * p[t + 4] + w * p[t + 7]; if (y > hi) { hi = y; top = t; } if (y < lo) { lo = y; low = t; }
            }
            if (top < 0) { top = low = close; return by; } return (hi + lo) / 2;
        }
    }
}
