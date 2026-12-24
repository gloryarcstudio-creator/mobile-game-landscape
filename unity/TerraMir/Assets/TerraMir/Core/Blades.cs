// Step U734: tails and fins. On the page the tail of a bird, the fins of a fish and the flukes of a whale are flat boards stuck to the body. Here such a board (its place, its slant, its length
// and colour stay) becomes what it stands for: a fan of feathers, a forked tail, two lobes drawn back, a flipper, a paddle. The rest of the animal is left as it is.
// The models look along the longer of their two level sides, toward + (the same as in Plumage).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Blades
    {
        public enum Kind { None, Feathers, Paddle, Fork, Flukes, Flipper, Folded }
        // whose flat board at the back is a tail of feathers, and whose a paddle
        static readonly HashSet<string> BIRDS = new HashSet<string> { "gull", "feeder_bird", "crow", "cuckoo", "lark", "magpie", "nightingale", "blackbird", "wagtail", "oriole", "hoopoe", "cormorant", "sparrow", "lapwing", "pheasant", "osprey", "mob_crow", "hunt_sparrow",
            "ppz_body", "kz_body", "sdp_body", "woodcock", "bittern_body", "goldfinch", "albatross", "capybara_bird", "bustard", "hk_body", "kry_crow", "kkn_chick", "tt_hen", "jy_body", "ff_body", "gr_body", "gal_body", "cnd_body_body", "hmb_body", "ibs_body", "mcw_body", "hpy_body", "wvr_bird",
            "klo_body", "ggl_body", "skt_body", "orl_body", "nkt_female", "trk_body", "mol_gull", "brv_body", "gyp_body", "lvb_body", "nod_body", "pgz_body", "hmk_body", "bcl_body", "sku_body", "eid_duck", "eid_drake", "fil_body", "kln_body", "prg_body", "sky_bird_body", "dove_body", "swallow_body" };
        static readonly HashSet<string> PADDLES = new HashSet<string> { "beaver", "ltg_body" };
        static readonly HashSet<string> SWIM = new HashSet<string> { "dolphin", "bto_body", "kas_body", "kt_body", "chs_grouper", "tun_body", "tun_bait", "slf_body", "hmr_body", "gsl_seal", "gby_goby", "brc_sardine", "sqd_jack", "wsh_pilot", "wsh_front" };
        // tails and fins that are drawn apart from their animal: they begin at the point 0
        static readonly Dictionary<string, Kind> APART = new Dictionary<string, Kind> { ["prf_fin"] = Kind.Paddle, ["lnf_tail"] = Kind.Paddle, ["spn_fin"] = Kind.Paddle, ["npl_tail"] = Kind.Paddle, ["trb_tail"] = Kind.Fork, ["hmr_tail"] = Kind.Flipper, ["turtle_leg"] = Kind.Flipper, ["flying_fish_fin"] = Kind.Flipper, ["mns_fin"] = Kind.Flipper,
            ["rooster_wing"] = Kind.Folded, ["turkey_wing"] = Kind.Folded, ["ptb_wing"] = Kind.Folded, ["glh_wing"] = Kind.Folded };      // step U764: wings that hang at the side of their bird, their ends behind
        const double THIN = .42, REAR = .12, SPECK = .1;
        const int ALONG = 6, ACROSS = 8;

        static bool Swims(string type) => SWIM.Contains(type) || type.EndsWith("_fish", StringComparison.Ordinal);
        public static bool Is(string type) => BIRDS.Contains(type) || PADDLES.Contains(type) || APART.ContainsKey(type) || Swims(type);

        sealed class Board { public int At; public double[] O; public double[][] Half; public double[] Size; public int Thin; public Kind Kind; public bool Used; }

        // what a board is. lo, hi: the size of the whole model, f: the side it looks along
        static Kind Of(string type, Board b, double[] lo, double[] hi, int f)
        {
            int e = 2 - f; double least = b.Size[b.Thin], mid = 1e9; for (int i = 0; i < 3; i++) if (i != b.Thin) mid = Math.Min(mid, b.Size[i]); if (APART.TryGetValue(type, out Kind apart)) return least < .5 * mid ? apart : Kind.None; if (least > THIN * mid) return Kind.None;
            double Wide(int x) => Reach(b, x); var t = b.Half[b.Thin]; double up = Math.Abs(t[1]) / least, side = Math.Abs(t[e]) / least, rear = (b.O[f] - Wide(f) - lo[f]) / Math.Max(1e-9, hi[f] - lo[f]);
            if (type == "wsh_front" && Math.Max(b.Size[0], Math.Max(b.Size[1], b.Size[2])) < SPECK) return Kind.None;      // step U746: the whale shark's dots are no fins
            bool middle = Math.Abs(b.O[e] - (lo[e] + hi[e]) / 2) < .25 * Wide(e) + .003;
            if (BIRDS.Contains(type) && side > .6 && !middle && Wide(f) > 1.2 * Wide(1) && Wide(f) > .15 * (hi[f] - lo[f])) return Kind.Folded;
            if (type == "sparrow" && up > .8 && middle && Wide(f) > .3 * (hi[f] - lo[f]) && rear > REAR) return Kind.Paddle;       // its folded wings are one board on the back
            if (!Swims(type)) return up > .6 && rear < REAR && middle ? BIRDS.Contains(type) ? Kind.Feathers : Kind.Paddle : Kind.None;
            if (up > .6) return !middle ? Kind.Flipper : rear < REAR && Wide(e) > Wide(f) ? Kind.Flukes : Kind.None;
            return side > .6 ? rear < REAR && middle ? Kind.Fork : Kind.Flipper : Kind.None;
        }

        // p, c: nine numbers a triangle and as many of its colours. rest: the corners that stay as they are. False: nothing to shape
        public static bool Shape(string type, float[] p, float[] c, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            rest.Clear(); if (!Is(type)) return false; int n = p.Length / 3, k = 0; var lo = new[] { 1e9, 1e9, 1e9 }; var hi = new[] { -1e9, -1e9, -1e9 }; for (int i = 0; i < p.Length; i++) { lo[i % 3] = Math.Min(lo[i % 3], p[i]); hi[i % 3] = Math.Max(hi[i % 3], p[i]); }
            int f = hi[2] - lo[2] >= hi[0] - lo[0] ? 2 : 0; var boards = new List<Board>(); var o = new double[3]; var a = new double[3]; var b = new double[3]; var d = new double[3];
            while (k + 2 < n)
            {
                if (!Rounding.Box(p, k, o, a, b, d)) { rest.Add(k); rest.Add(k + 1); rest.Add(k + 2); k += 3; continue; }
                var q = new Board { At = k, O = (double[])o.Clone(), Half = new[] { (double[])a.Clone(), (double[])b.Clone(), (double[])d.Clone() }, Size = new[] { Long(a), Long(b), Long(d) } }; for (int i = 1; i < 3; i++) if (q.Size[i] < q.Size[q.Thin]) q.Thin = i; q.Kind = Of(type, q, lo, hi, f); boards.Add(q); k += Rounding.CORNERS;
            }
            bool any = false, whole = !APART.ContainsKey(type); if (!whole) f = hi[0] - lo[0] >= hi[2] - lo[2] ? 0 : 2; else Pair(boards, lo, hi, f);
            // of the boards at the back of a bird the longest is its tail; what lies on it or goes on from it (a band, a white end) belongs to it
            foreach (var kind in new[] { Kind.Feathers, Kind.Paddle, Kind.Fork, Kind.Flukes, Kind.Flipper, Kind.Folded }) foreach (var q in Sorted(boards, kind, f))
            {
                if (q.Used) continue; q.Used = any = true; var parts = new List<Board> { q };
                if (kind == Kind.Feathers || kind == Kind.Paddle || !whole) for (bool more = true; more;) { more = false; foreach (var w in boards) if (!w.Used && (whole ? Goes(parts, q, w, f) : Like(q, w))) { w.Used = more = true; parts.Add(w); } }
                Make(kind, parts, c, f, lo, hi, whole, pos, nor, col, tri);
            }
            foreach (var q in boards) if (!q.Used) for (int i = 0; i < Rounding.CORNERS; i++) rest.Add(q.At + i); return any;
        }
        static List<Board> Sorted(List<Board> all, Kind kind, int f) { var l = new List<Board>(); foreach (var q in all) if (q.Kind == kind) l.Add(q); l.Sort((x, y) => { int m = Reach(y, f).CompareTo(Reach(x, f)); return m != 0 ? m : x.At.CompareTo(y.At); }); return l; }
        // the two boards of a whale's flukes that lead forward instead of backward become one that lies across
        static void Pair(List<Board> boards, double[] lo, double[] hi, int f)
        {
            int e = 2 - f; foreach (var q in boards) foreach (var w in boards)
            {
                if (q == w || q.Kind != Kind.Flipper || w.Kind != Kind.Flipper || q.O[f] > lo[f] + .15 * (hi[f] - lo[f]) || Math.Abs(q.O[f] - w.O[f]) > 1e-3 || Math.Abs(q.O[e] + w.O[e]) > 1e-3 || q.O[e] <= 0) continue; int l = -1; for (int i = 0; i < 3; i++) if (i != q.Thin && (l < 0 || q.Size[i] > q.Size[l])) l = i; if (q.Half[l][e] * q.Half[l][f] <= 0) continue;
                double reach = q.O[e] + Math.Abs(q.Half[l][e]); q.O[f] += Math.Abs(q.Half[l][f]) * .5; q.O[e] = 0; q.Size[l] = reach; q.Half[l] = new double[3]; q.Half[l][e] = reach; int o = 3 - l - q.Thin; q.Half[o] = new double[3]; q.Half[o][f] = q.Size[o]; q.Kind = Kind.Flukes; w.Used = true; w.Kind = Kind.None;
            }
        }
        // whether two boards of a fin that is drawn apart are its nearer and its farther half
        static bool Like(Board q, Board w)
        {
            double d = 0; for (int x = 0; x < 3; x++) d += q.Half[q.Thin][x] * w.Half[w.Thin][x]; if (Math.Abs(d) < .95 * q.Size[q.Thin] * w.Size[w.Thin]) return false; int l = q.Thin == 0 ? 1 : 0; for (int i = 0; i < 3; i++) { d = 0; for (int x = 0; x < 3; x++) d += q.Half[l][x] * w.Half[i][x]; if (Math.Abs(d) > .97 * q.Size[l] * w.Size[i]) return true; } return false;
        }

        static double Reach(Board q, int x) => Math.Abs(q.Half[0][x]) + Math.Abs(q.Half[1][x]) + Math.Abs(q.Half[2][x]);     // how far it goes from its middle along x

        // whether the board w lies on the tail q or goes on from one of its parts
        static bool Goes(List<Board> parts, Board q, Board w, int f)
        {
            int e = 2 - f; double wide = Reach(w, e) / Reach(q, e); if (wide < .5 || wide > 1.7 || Math.Abs(w.O[e] - q.O[e]) > .2 * Reach(q, e) + .002 || w.Size[w.Thin] > q.Size[q.Thin] * 2.2) return false;
            var t = w.Half[w.Thin]; if (Math.Abs(t[1]) < .6 * w.Size[w.Thin] && w.Size[w.Thin] < .8 * Reach(w, 1)) return false; if (Reach(w, 1) > Reach(q, 1) * 2.2 + .004) return false;
            foreach (var z in parts) if (Math.Abs(w.O[f] - z.O[f]) < Reach(w, f) + Reach(z, f) * 1.15 + .001 && Math.Abs(w.O[1] - z.O[1]) < Reach(w, 1) + Reach(z, 1) + .002) return true; return false;
        }

        static void Make(Kind kind, List<Board> parts, float[] c, int f, double[] lo, double[] hi, bool whole, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var mid = new[] { (lo[0] + hi[0]) / 2, (lo[1] + hi[1]) / 2, (lo[2] + hi[2]) / 2 }; var q = parts[0]; int e = 2 - f, i = (q.Thin + 1) % 3, j = (q.Thin + 2) % 3; double Turned(int x, int g) => Math.Abs(q.Half[x][g]) / q.Size[x]; double rear = q.O[f] - mid[f];
            // l: the side that leads away from the body, w: the one that looks forward (or, of a tail, to the side)
            // a flipper at the hind end near the middle (a seal's feet, a whale's two flukes) leads backward as well as outward
            bool fan = kind == Kind.Feathers || kind == Kind.Paddle || kind == Kind.Fork || kind == Kind.Folded, level = Turned(q.Thin, 1) > .6, back = kind == Kind.Flipper && level && q.O[f] < lo[f] + .25 * (hi[f] - lo[f]) && Math.Abs(q.O[e] - mid[e]) < 1.3 * Reach(q, e); int l;
            double Off(int x) => Math.Abs((q.O[0] * q.Half[x][0] + q.O[1] * q.Half[x][1] + q.O[2] * q.Half[x][2]) / q.Size[x]);
            bool hangs = kind == Kind.Folded; if (!whole && !hangs) l = Off(i) >= Off(j) ? i : j; else if (fan) l = Turned(i, f) >= Turned(j, f) ? i : j; else if (back) l = q.Size[i] >= q.Size[j] ? i : j; else { int g = kind == Kind.Flukes || level ? e : 1; l = Turned(i, g) >= Turned(j, g) ? i : j; }
            int wi = 3 - q.Thin - l; var L = Unit(q.Half[l]); var W = Unit(q.Half[wi]); var T = Unit(q.Half[q.Thin]); double len = q.Size[l], wide = q.Size[wi], thick = q.Size[q.Thin]; var o = (double[])q.O.Clone();
            double to = !whole && !hangs ? L[0] * q.O[0] + L[1] * q.O[1] + L[2] * q.O[2] : fan ? -L[f] : level ? L[e] * (q.O[e] - mid[e]) + (back ? L[f] * rear : 0) : L[1] * (q.O[1] - mid[1]); if (to < 0) Turn(L); if ((fan ? kind == Kind.Fork || kind == Kind.Folded || !whole ? W[1] : W[e] : Math.Abs(W[f]) < .3 ? W[e] : W[f]) < 0) Turn(W); if (T[1] < -.01) Turn(T);
            if (parts.Count > 1)       // a tail of several boards: from where the first begins to where the last ends
            {
                double from = -len, till = len; foreach (var z in parts) { double at = 0, h = 0; for (int x = 0; x < 3; x++) at += (z.O[x] - q.O[x]) * L[x]; foreach (var s in z.Half) { double m = 0; for (int x = 0; x < 3; x++) m += s[x] * L[x]; h += Math.Abs(m); } from = Math.Min(from, at - h); till = Math.Max(till, at + h); }
                for (int x = 0; x < 3; x++) o[x] += L[x] * (from + till) / 2; len = (till - from) / 2;
            }
            var root = new double[3]; for (int x = 0; x < 3; x++) root[x] = o[x] - L[x] * len; len *= 2;
            double[] Colour(double at)
            {
                Board best = q; double least = 1e9; foreach (var z in parts) { double m = 0, h = 0; for (int x = 0; x < 3; x++) m += (z.O[x] - root[x]) * L[x]; foreach (var s in z.Half) { double u = 0; for (int x = 0; x < 3; x++) u += s[x] * L[x]; h += Math.Abs(u); } if (Math.Abs(at - m) <= h + 1e-6 && h < least) { least = h; best = z; } } return new double[] { c[best.At * 3], c[best.At * 3 + 1], c[best.At * 3 + 2] };
            }
            if (kind == Kind.Flukes) { for (int x = 0; x < 3; x++) root[x] = o[x]; Sheet(kind, root, L, W, T, len / 2, wide * 1.35, thick, parts.Count > 1, Colour, pos, nor, col, tri); Turn(L); Sheet(kind, root, L, W, T, len / 2, wide * 1.35, thick, parts.Count > 1, Colour, pos, nor, col, tri); return; }
            Sheet(kind, root, L, W, T, len, wide, thick, parts.Count > 1, Colour, pos, nor, col, tri);
        }
        static void Turn(double[] v) { for (int x = 0; x < 3; x++) v[x] = -v[x]; }
        static double[] Unit(double[] v) { double l = Long(v); return new[] { v[0] / l, v[1] / l, v[2] / l }; }
        static double Long(double[] v) => Math.Sqrt(v[0] * v[0] + v[1] * v[1] + v[2] * v[2]);

        // where the point t (0 at the body … 1 at the end), v (-1 … 1 across, 1 in front) of a blade lies: along in parts of its length, across in parts of half its width; how thick it is there
        public static void Point(Kind kind, double t, double v, double slim, out double along, out double across, out double thick)
        {
            double edge = Math.Sqrt(Math.Max(0, 1 - v * v));
            switch (kind)
            {
                case Kind.Feathers: { double finger = Math.Abs(Math.Sin(v * Math.PI * 2.5 + Math.PI / 2)); along = t * (1 - Math.Min(.34, .06 + .055 * slim) * v * v - .07 * (1 - finger) * t); across = v * (.6 + .5 * Math.Pow(t, .8)); thick = edge * (1 - .72 * t); break; }
                case Kind.Paddle: along = t * (1 - .42 * (1 - Math.Sqrt(Math.Max(0, 1 - v * v * .98)))); across = v * (.62 + .46 * Math.Sin(Math.PI * Math.Min(1, t * .62))); thick = edge * (1 - .8 * t * t); break;
                case Kind.Fork: { double u = Math.Abs(v); along = t * (1.16 - .5 * (1 - Math.Pow(u, 1.3)) - .2 * Math.Pow(Math.Max(0, (u - .8) / .2), 2)); across = v * (.34 + .8 * Math.Pow(t, 1.15)); thick = (.25 + .75 * edge) * (1 - .85 * t); break; }
                case Kind.Flukes: { double lead = 1 - 1.5 * Math.Pow(t, 1.5), trail = -.35 - .65 * Math.Sin(Math.PI * .9 * t); along = t; across = (lead + trail) / 2 + v * (lead - trail) / 2; thick = edge * (1 - .75 * t); break; }
                case Kind.Folded: { double u = Math.Min(1, t / .3), h = Math.Sqrt(Math.Max(0, 1 - (1 - u) * (1 - u))) * (1 - .8 * Math.Pow(Math.Max(0, (t - .3) / .7), 1.6)); along = t; across = .34 * Math.Pow(t, 2) + v * h; thick = edge * (1.5 - 1.1 * t) * Math.Sqrt(u); break; }
                default: { double h = (1 - .32 * t) * Math.Sqrt(Math.Max(0, 1 - Math.Pow(t, 3.2))) * (1 - .12 * Math.Pow(1 - t, 4)); along = t; across = -.62 * Math.Pow(t, 1.6) + v * h; thick = edge * (1 - .7 * t); break; }
            }
            thick *= Math.Min(1, (1 - t) * 6);                                  // the upper and the lower side meet at the end
        }

        static void Sheet(Kind kind, double[] root, double[] L, double[] W, double[] T, double len, double wide, double thick, bool ribbed, Func<double, double[]> colour, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            bool small = len < .03 && wide < .03; int m = small ? 3 : ribbed ? ALONG * 2 : ALONG, w = small ? 4 : ACROSS, first = pos.Count / 3, row = w + 1; double slim = len / (2 * wide); var P = new double[2, m + 1, w + 1, 3];
            for (int k = 0; k <= m; k++) for (int j = 0; j <= w; j++)
            {
                double t = k / (double)m, v = 2.0 * j / w - 1; if (kind == Kind.Flukes || kind == Kind.Flipper) t = Math.Max(0, 1 - (1 - t) * (1 - t) * .55 - (1 - t) * .45);   // closer together toward the tip, which is round
                Point(kind, t, v, slim, out double along, out double across, out double h); double bend = kind == Kind.Feathers ? -.14 * wide * v * v * t : 0;
                for (int s = 0; s < 2; s++) for (int x = 0; x < 3; x++) P[s, k, j, x] = root[x] + L[x] * along * len + W[x] * across * wide + T[x] * (bend + (s == 0 ? h : -h) * thick);
            }
            for (int s = 0; s < 2; s++) for (int k = 0; k <= m; k++) for (int j = 0; j <= w; j++)
            {
                double t = k / (double)m, v = 2.0 * j / w - 1; var c = colour(Math.Max(.001, Math.Min(.999, t)) * len); double shade = 1 - .12 * t - (kind == Kind.Feathers && j % 2 == 1 ? .1 * t : 0) + (kind == Kind.Paddle ? 0 : .05 * (1 - Math.Abs(v)));
                int k0 = Math.Max(0, k - 1), k1 = Math.Min(m, k + 1), j0 = Math.Max(0, j - 1), j1 = Math.Min(w, j + 1); var A = new double[3]; var B = new double[3]; for (int x = 0; x < 3; x++) { pos.Add(P[s, k, j, x]); col.Add(Math.Max(0, Math.Min(1, c[x] * shade))); A[x] = P[s, k1, j, x] - P[s, k0, j, x]; B[x] = P[s, k, j1, x] - P[s, k, j0, x]; }
                var n = new[] { A[1] * B[2] - A[2] * B[1], A[2] * B[0] - A[0] * B[2], A[0] * B[1] - A[1] * B[0] }; double l = Long(n), up = n[0] * T[0] + n[1] * T[1] + n[2] * T[2]; if (l < 1e-14) { n = (double[])T.Clone(); l = 1; up = 1; } double g = (up >= 0) == (s == 0) ? 1 / l : -1 / l; for (int x = 0; x < 3; x++) nor.Add(n[x] * g);
            }
            bool right = (L[1] * W[2] - L[2] * W[1]) * T[0] + (L[2] * W[0] - L[0] * W[2]) * T[1] + (L[0] * W[1] - L[1] * W[0]) * T[2] > 0;
            for (int s = 0; s < 2; s++) for (int k = 0; k < m; k++) for (int j = 0; j < w; j++)
            {
                int i = first + s * (m + 1) * row + k * row + j; if (right == (s == 0)) { tri.Add(i); tri.Add(i + row); tri.Add(i + 1); tri.Add(i + 1); tri.Add(i + row); tri.Add(i + row + 1); } else { tri.Add(i); tri.Add(i + 1); tri.Add(i + row); tri.Add(i + 1); tri.Add(i + row + 1); tri.Add(i + row); }
            }
        }
    }
}
