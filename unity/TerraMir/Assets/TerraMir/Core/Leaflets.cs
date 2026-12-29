// Step U764: the small flat things of the scenes. On the page a fallen leaf, a petal, a feather, a blade of grass, a maple seed and the wing of a bee or of a bat are each a flat board or two. Here a
// leaf has a stem, a midrib, a fold and a curl (the jay's is an oak leaf with lobes), a petal is cupped, a feather has its quill, a blade ends in a point, a maple seed is a nut with a papery wing,
// insects have clear round wings and a banded body, bats a skin between long fingers. As large as before, at the same place; what is no board (a nut, a body) stays as it was.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Leaflets
    {
        enum Kind { None, Fan, Leaf, Oak, Cut, Petal, Key, Feather, Grass, Blade, Veil, Bat, Glide, Berry }
        static readonly Dictionary<string, Kind> THESE = new Dictionary<string, Kind>
        {
            ["jy_leaf"] = Kind.Oak, ["sng_leaf"] = Kind.Leaf, ["okp_leaf"] = Kind.Leaf, ["rs_kng_leaf"] = Kind.Leaf, ["vx_bit"] = Kind.Leaf, ["grf_leaf"] = Kind.Leaf, ["lct_leaf"] = Kind.Cut, ["ipe_petal"] = Kind.Petal, ["ipe_carpet"] = Kind.Petal,
            ["rs_wd_petal"] = Kind.Petal, ["kl_seed"] = Kind.Key, ["hk_feather"] = Kind.Feather, ["ptb_feather_r"] = Kind.Feather, ["ptb_feather_k"] = Kind.Feather, ["grebe_weed"] = Kind.Grass, ["pka_tuft"] = Kind.Grass, ["dgn_blade"] = Kind.Blade, ["kon_blade"] = Kind.Blade,
            ["bee"] = Kind.Veil, ["apb_bee"] = Kind.Veil, ["shk_bee"] = Kind.Veil, ["rs_roj_bee"] = Kind.Veil, ["kz_moth"] = Kind.Veil, ["glg_moth"] = Kind.Veil, ["chm_fly"] = Kind.Veil, ["gko_fly"] = Kind.Veil, ["trm_wing"] = Kind.Veil, ["scb_wing"] = Kind.Veil,
            ["chafer_wing"] = Kind.Veil, ["ccd_wing"] = Kind.Veil, ["nkt_wing_r"] = Kind.Veil, ["nkt_wing_l"] = Kind.Veil, ["skt_hopper"] = Kind.Veil, ["fbt_wing_r"] = Kind.Bat, ["fbt_wing_l"] = Kind.Bat, ["bao_wing"] = Kind.Bat, ["ltg_wing"] = Kind.Glide, ["rs_by_leaf"] = Kind.Berry, ["turkey_fan"] = Kind.Fan,
        };
        public static bool Is(string type) => THESE.ContainsKey(type);

        // a board or what stands in for one: its middle, the way of its length, of its width and through it (each one long), half its size those ways
        sealed class Board
        {
            public List<int> At = new List<int>(); public double[] O = new double[3], L, W, T, Col = new double[3]; public double Long, Wide, Thin; public bool Flat;
            public double[] Place(double s, double v, double up) { var r = new double[3]; for (int i = 0; i < 3; i++) r[i] = O[i] + L[i] * s * Long + W[i] * v * Wide + T[i] * up; return r; }
        }

        // p, c, rest and the others: as in Dugouts
        public static bool Shape(string type, IReadOnlyList<float> p, IReadOnlyList<float> c, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            if (!THESE.TryGetValue(type, out Kind kind)) return false; var m = new Sculpt(pos, nor, col, tri); var all = Boards(p, c); var flat = all.FindAll(b => b.Flat); if (flat.Count == 0 && kind != Kind.Grass) return false; void Keep(Board b) { rest.AddRange(b.At); }
            Board first = flat.Count > 0 ? flat[0] : all[0]; foreach (var b in flat) if (b.Long * b.Wide > first.Long * first.Wide * 1.001) first = b;
            switch (kind)
            {
                case Kind.Leaf: case Kind.Oak: Leaf(m, first, kind == Kind.Oak, flat.Count > 1 ? Other(flat, first).Col : null); return true;
                case Kind.Cut: Cut(m, first, Other(flat, first)?.Col ?? first.Col); return true;
                case Kind.Petal: Petal(m, first); return true;
                case Kind.Key: Wing(m, first); foreach (var b in all) if (!b.Flat) { var half = new double[3]; for (int i = 0; i < 3; i++) half[i] = Math.Abs(b.L[i]) * b.Long + Math.Abs(b.W[i]) * b.Wide + Math.Abs(b.T[i]) * b.Thin; for (int i = 0; i < 3; i++) half[i] *= .88; Fowl.Ball(m, b.O, half, NUT, 12, 8); } return true;      // step U1108: a round nut
                case Kind.Feather: Feather(m, first, flat.Count > 1 ? Other(flat, first).Col : null); return true;
                case Kind.Grass: foreach (var b in all) Stalk(m, b, false, null); return true;
                case Kind.Blade: Stalk(m, first, true, flat.Count > 1 ? Other(flat, first).Col : null); return true;
                case Kind.Bat: Bat(m, all); return true;
                case Kind.Glide: Glide(m, first); return true;
                case Kind.Fan: Fan(m, all); return true;
                case Kind.Berry: Berry(m, all, rest); return true;
                default: Insect(m, type, all, rest); return true;
            }
        }
        static Board Other(List<Board> all, Board first) { foreach (var b in all) if (b != first) return b; return null; }

        static List<Board> Boards(IReadOnlyList<float> p, IReadOnlyList<float> c)
        {
            var r = new List<Board>(); double[] o = new double[3], x = new double[3], y = new double[3], z = new double[3]; var own = new float[p.Count]; for (int i = 0; i < own.Length; i++) own[i] = p[i]; int n = own.Length / 3, k = 0; var loose = new List<int>();
            while (k + 2 < n)
            {
                if (!Rounding.Box(own, k, o, x, y, z)) { for (int i = 0; i < 3; i++) loose.Add(k++); continue; }
                var b = new Board { O = (double[])o.Clone() }; for (int i = 0; i < Rounding.CORNERS; i++) b.At.Add(k++); Sides(b, (double[])x.Clone(), (double[])y.Clone(), (double[])z.Clone()); r.Add(b);
            }
            // a ball or a bare sheet: the box round it
            var q = new float[loose.Count * 3]; var h = new float[loose.Count * 3]; for (int i = 0; i < loose.Count; i++) for (int g = 0; g < 3; g++) { q[i * 3 + g] = p[loose[i] * 3 + g]; h[i * 3 + g] = c[loose[i] * 3 + g]; }
            if (loose.Count > 0) foreach (var part in Sculpt.Split(q, h))
            {
                var b = new Board(); foreach (int i in part.At) b.At.Add(loose[i]); double[] Way(int g) { var v = new double[3]; v[g] = Math.Max(1e-6, part.Half(g)); return v; } for (int g = 0; g < 3; g++) b.O[g] = part.Mid(g); Sides(b, Way(0), Way(1), Way(2)); r.Add(b);
            }
            foreach (var b in r) { foreach (int i in b.At) for (int g = 0; g < 3; g++) b.Col[g] += c[i * 3 + g] / b.At.Count; b.Flat = b.Thin < .42 * b.Wide; } return r;
        }
        static void Sides(Board b, params double[][] half)
        {
            Array.Sort(half, (u, v) => Size(v).CompareTo(Size(u))); b.Long = Size(half[0]); b.Wide = Size(half[1]); b.Thin = Size(half[2]); b.L = Sculpt.Unit(half[0]); b.W = Sculpt.Unit(half[1]); b.T = Sculpt.Unit(half[2]); if (b.T[1] < -1e-6) Turn(b.T);
        }
        static double Size(double[] v) => Math.Sqrt(Rounding.Dot(v, v));
        static void Turn(double[] v) { for (int i = 0; i < 3; i++) v[i] = -v[i]; }
        static double[] Dim(double[] c, double k) => new[] { c[0] * k, c[1] * k, c[2] * k };
        static double[] Mix(double[] a, double[] b, double k) => new[] { a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k };

        // a sheet over the board b, seen from both sides: along it the places `at` (0..1), across it `over` (-1..1); edge: how wide it is there, before and behind the middle; lift: how high it lies over the board's underside
        static void Sheet(Sculpt m, Board b, double[] at, double[] over, Func<double, double[]> edge, Func<double, double, double> lift, Func<double, double, double[]> look)
        {
            for (int side = 0; side < 2; side++)
            {
                int from = m.Count, begin = m.Tri.Count, row = over.Length; var n = side == 0 ? b.T : Dim(b.T, -1); double under = side == 0 ? 0 : -Math.Min(b.Thin * .5, b.Long * .02);
                foreach (double s in at) { var e = edge(s); foreach (double v in over) m.Corner(b.Place(2 * s - 1, v > 0 ? v * e[0] : -v * -e[1], lift(s, v) - b.Thin + under), n, look(s, v), side == 0 ? 1 : .86); }
                for (int k = 0; k + 1 < at.Length; k++) for (int q = 0; q + 1 < row; q++) { int a = from + k * row + q; m.Face(a, a + 1, a + row); m.Face(a + 1, a + row + 1, a + row); }
                m.Light(from, begin);
            }
        }

        static readonly double[] LEAF = { 0, .14, .20, .32, .46, .62, .78, .90, 1 }, OAK = { 0, .16, .22, .31, .38, .47, .55, .64, .71, .80, .88, .95, 1 }, FIVE = { -1, -.45, 0, .45, 1 }, THREE = { -1, 0, 1 };
        static void Leaf(Sculpt m, Board b, bool oak, double[] rib)
        {
            rib = rib ?? Dim(b.Col, .62); double high = Math.Min(b.Long, b.Wide * 1.4); Func<double, double[]> edge = s =>
            {
                double u = (s - .15) / .85, w = u <= 0 ? .045 : Math.Max(s >= 1 ? 0 : .04, Math.Pow(Math.Sin(Math.PI * Math.Pow(u, oak ? 1.25 : .78)), oak ? .6 : .85)); if (oak && u > 0 && s < 1) { int k = Array.IndexOf(OAK, s); if (k % 2 == 0) w *= .66; } return new[] { w, w };
            };
            Sheet(m, b, oak ? OAK : LEAF, FIVE, edge, (s, v) => high * (.26 * Math.Abs(v) * edge(s)[0] + .20 * (2 * s - 1) * (2 * s - 1) + .05 * Math.Sin(s * 9 + v)), (s, v) => s < .15 ? rib : v == 0 ? Mix(rib, b.Col, .25 + .5 * s) : Dim(b.Col, (Math.Abs(v) < 1 ? 1.06 : .80) - .1 * s));
        }
        // a round piece that an ant has cut out of a leaf: the rib runs through it, the bitten side is straight
        static void Cut(Sculpt m, Board b, double[] light)
        {
            double[] at = { 0, .06, .2, .4, .6, .8, .94, 1 }; Sheet(m, b, at, FIVE, s => { double w = Math.Sqrt(Math.Max(0, 1 - (2 * s - 1) * (2 * s - 1))); return new[] { Math.Max(.05, w), Math.Max(.05, Math.Min(.62, w)) }; }, (s, v) => b.Wide * (.12 + .2 * v * v + .08 * Math.Sin(s * 7)), (s, v) => v == 0 ? light : Dim(b.Col, Math.Abs(v) < 1 ? 1.04 : .78));
        }
        // widest beyond the middle, a small notch at the end, its sides turned up
        static void Petal(Sculpt m, Board b)
        {
            double[] at = { 0, .10, .3, .55, .78, .93, 1 }; double Half(double s) => s < .7 ? .22 + .78 * Math.Sin(Math.PI / 2 * s / .7) : Math.Sqrt(Math.Max(0, 1 - Math.Pow((s - .7) / .33, 2)));
            Sheet(m, b, at, FIVE, s => new[] { Half(s), Half(s) }, (s, v) => b.Long * (.20 * v * v * (.4 + s) * Half(s) + .26 * s * s - (v == 0 && s > .9 ? .05 : 0) + .05 * Math.Sin(v * 5 + s * 4)), (s, v) => Dim(b.Col, .72 + .34 * Math.Min(1, s * 1.8) - (v == 0 ? .08 : 0) - (Math.Abs(v) == 1 ? .04 : 0)));
        }
        // the papery wing of a maple seed: a stout straight front edge, from which veins run to the round back edge
        // Step U1127: the wing of a maple seed. It was a hard orange blade with stripes across it, a carrot; now it is dry skin the colour of straw, thick along its front edge, broad and round at its far end, and its
        // veins leave the front edge and bend outwards
        static readonly double[] SKIN = { .640, .520, .245 }, VEIN = { .430, .305, .110 }, NUT = { .330, .270, .085 };
        static void Wing(Sculpt m, Board b)
        {
            const int LONG = 18, WIDE = 6; double l = b.Long * 1.12, w = b.Wide * 1.75; if (Rounding.Dot(b.L, b.O) < 0) Turn(b.L);
            double End(double s) => s < .80 ? 1 : Math.Sqrt(Math.Max(.0016, 1 - (s - .80) * (s - .80) / .0416)); double Soft(double x) { x = Math.Max(0, Math.Min(1, x)); return x * x * (3 - 2 * x); }
            Trinkets.Sheet(m, LONG, WIDE, (s, t) =>
            {
                double front = (.50 + .26 * s) * End(s), back = -(.02 + 1.12 * Soft(s / .72)) * End(s), across = front + (back - front) * t, along = -1 + 2 * s + .30 * t * t * s * (1 - s), rise = .16 * Math.Sin(s * 3) + .13 * Math.Pow(1 - t, 5) * End(s) + .035 * Math.Cos(Math.PI * LONG * s) * t * (1 - t) * 4;
                var q = new double[3]; for (int i = 0; i < 3; i++) q[i] = b.O[i] + b.L[i] * l * along + b.W[i] * w * across + b.T[i] * b.Wide * rise; return q;
            }, (s, t) => t < .10 ? VEIN : Mix(SKIN, VEIN, ((int)Math.Round(s * LONG) % 2 == 0 ? .62 * (1 - .55 * t) : 0) + .25 * (1 - Soft(s * 3))), .82);
        }
        static void Feather(Sculpt m, Board b, double[] quill)
        {
            quill = quill ?? Mix(b.Col, new[] { .8, .75, .62 }, .5); double[] at = { 0, .20, .24, .34, .44, .47, .58, .70, .73, .84, .94, 1 }; Sheet(m, b, at, FIVE, s =>
            {
                if (s < .22) return new[] { .07, .07 }; double u = (s - .22) / .78, w = Math.Max(.05, Math.Pow(Math.Sin(Math.PI * (.12 + .88 * Math.Pow(u, 1.3))), .6)); return new[] { w * .78, w * (s == .47 || s == .73 ? .62 : 1) };
            }, (s, v) => b.Long * (.22 * (s - .35) * (s - .35) + .06 * (1 - Math.Abs(v))), (s, v) => s < .22 || v == 0 ? quill : Dim(b.Col, Math.Abs(v) == 1 ? .82 : 1.05));
        }
        // a turkey's tail: every long board and the pale one at its end are one feather, dark before the pale edge; one lies over the other
        static void Fan(Sculpt m, List<Board> all)
        {
            double[] at = { 0, .3, .6, .78, .84, .88, .95, 1 }; for (int k = 0; k + 1 < all.Count; k += 2)
            {
                var b = all[k]; var end = all[k + 1]; if (Rounding.Dot(b.L, b.O) < 0) Turn(b.L); double far = 0; for (int i = 0; i < 3; i++) far += (end.O[i] - b.O[i]) * b.L[i]; far += Math.Min(end.Long, end.Wide); var q = new Board { L = b.L, W = b.W, T = b.T, Long = (b.Long + far) / 2, Wide = Math.Max(end.Long, b.Wide) * 1.12, Thin = b.Thin, Col = b.Col }; for (int i = 0; i < 3; i++) q.O[i] = b.O[i] + b.L[i] * (far - b.Long) / 2 + (i == 2 ? (k / 2 % 2 == 0 ? .0025 : -.0025) : 0);
                Sheet(m, q, at, FIVE, s => { double w = s < .84 ? .34 + .66 * s / .84 : Math.Sqrt(Math.Max(.12, 1 - Math.Pow((s - .84) / .18, 2))); return new[] { w, w }; }, (s, v) => q.Wide * .16 * (1 - v * v), (s, v) => s > .86 ? end.Col : s > .75 ? Dim(b.Col, .35) : Dim(Mix(b.Col, new[] { .30, .17, .07 }, .5 + .5 * Math.Sin(s * 34)), v == 0 ? .7 : 1.1));
            }
        }
        // a stalk with two pointed ends, or a blade that grows (its lower end wide) and bends over a little
        static void Stalk(Sculpt m, Board b, bool grows, double[] tip)
        {
            if (grows && b.L[1] < 0) Turn(b.L); double[] at = grows ? new[] { 0, .3, .55, .75, .9, 1 } : new[] { 0, .15, .4, .65, .88, 1 }; double wide = Math.Max(b.Wide, b.Long * (grows ? .008 : .07));
            var o = new Board { O = b.O, L = b.L, W = b.W, T = b.T, Long = b.Long, Wide = wide, Thin = b.Thin, Col = b.Col }; Sheet(m, o, at, THREE, s => { double w = grows ? 1.15 * Math.Pow(1 - s, .45) * (.75 + .5 * s) : 1.25 * Math.Pow(Math.Sin(Math.PI * Math.Max(.02, Math.Min(.98, s))), .7); return new[] { w, w }; },
                (s, v) => (grows ? b.Long * .05 * s * s : b.Long * .10 * (2 * s - 1) * (2 * s - 1)) + wide * .4 * Math.Abs(v), (s, v) => Dim(tip == null ? b.Col : Mix(b.Col, tip, s), (v == 0 ? .84 : 1.08) * (grows ? .8 + .3 * s : 1)));
        }

        // wings on a body: boards that lie flat. One that reaches to both sides of the body is two wings. A yellow ball with a black board through it is a bee: its body gets bands
        static void Insect(Sculpt m, string type, List<Board> all, List<int> rest)
        {
            bool bee = type.EndsWith("bee", StringComparison.Ordinal), any = type == "ccd_wing"; bool Lies(Board b) => b.Flat && (any || Math.Abs(b.T[1]) > .8); Board trunk = null; if (bee) foreach (var b in all) if (!Lies(b)) if (trunk == null || b.Long * b.Wide * b.Thin > trunk.Long * trunk.Wide * trunk.Thin) trunk = b;
            Board big = null; foreach (var b in all) if (Lies(b) && (big == null || b.Long * b.Wide > big.Long * big.Wide * 1.001)) big = b;
            foreach (var b in all)
            {
                if (bee && !Lies(b)) { if (b == trunk) Banded(m, b); continue; }
                if (!Lies(b)) { rest.AddRange(b.At); continue; } if (b != big && b.Long < .5 * big.Long && type.StartsWith("nkt", StringComparison.Ordinal)) continue;      // the yellow spot at the moth's wing root
                double far = Rounding.Dot(b.O, b.L); bool two = Math.Abs(far) < .12 * b.Long && trunk != null; double[] spot = type.StartsWith("nkt", StringComparison.Ordinal) ? Other(all, b)?.Col : null;
                foreach (int s in two ? new[] { 1, -1 } : new[] { 1 })
                {
                    var w = new Board { O = (double[])b.O.Clone(), L = (double[])b.L.Clone(), W = b.W, T = b.T, Long = b.Long, Wide = b.Wide * 1.12, Thin = b.Thin, Col = b.Col }; if (two) { w.Long /= 2; for (int i = 0; i < 3; i++) w.O[i] += b.L[i] * s * w.Long; if (s < 0) Turn(w.L); } else if (far < 0) Turn(w.L);
                    if (w.W[2] < 0) w.W = Dim(w.W, -1); double[] at = { 0, .12, .35, .6, .82, .95, 1 }; var vein = Dim(b.Col, .66);
                    Sheet(m, w, at, new[] { -1.0, -.3, .75, 1 }, q => { double u = Math.Pow(q, .8), e = Math.Max(q <= 0 ? .16 : .1, Math.Sqrt(Math.Max(0, Math.Sin(Math.PI * Math.Min(.985, .06 + .93 * u))))); return new[] { .62 * e + .2 * (q < 1 ? q : .4), e }; }, (q, v) => w.Long * .10 * q * q, (q, v) => v >= .75 || q < .1 ? spot ?? vein : Dim(b.Col, 1.04 - .10 * q));
                }
            }
        }
        // a bee's body along its longest side, its head foremost: dark and yellow bands, a furry breast
        static void Banded(Sculpt m, Board b)
        {
            double[,] rings = { { -1.10, 0, 0 }, { -1.0, .36, 0 }, { -.80, .68, 0 }, { -.78, .69, 1 }, { -.58, .88, 1 }, { -.56, .89, 0 }, { -.34, .99, 0 }, { -.32, 1, 1 }, { -.10, .97, 1 }, { -.08, .92, 0 }, { .02, .80, 0 }, { .06, .84, 2 }, { .28, 1.0, 2 }, { .52, .86, 2 }, { .64, .55, 0 }, { .80, .62, 0 }, { 1.0, .50, 0 }, { 1.10, 0, 0 } };
            var gold = b.Col; var dark = new[] { .03, .02, .015 }; var fur = new[] { gold[0] * .72, gold[1] * .62, gold[2] + .02 }; var way = b.L; if (way[2] < -1e-6 || Math.Abs(way[2]) < 1e-6 && way[0] < 0) Turn(way); int from = m.Count, n = rings.GetLength(0); const int N = 8;
            for (int r = 0; r < n; r++) for (int k = 0; k < N; k++)
            {
                double w = 2 * Math.PI * k / N, cs = Math.Cos(w), sn = Math.Sin(w); var q = new double[3]; for (int i = 0; i < 3; i++) q[i] = b.W[i] * cs + b.T[i] * sn; var at = new double[3]; for (int i = 0; i < 3; i++) at[i] = b.O[i] + way[i] * rings[r, 0] * b.Long + (b.W[i] * cs * b.Wide + b.T[i] * sn * b.Thin) * rings[r, 1];
                m.Corner(at, q, rings[r, 2] == 0 ? dark : rings[r, 2] == 1 ? gold : fur, .92 + .16 * Math.Max(0, sn));
            }
            for (int r = 1; r < n; r++) for (int k = 0; k < N; k++) { int a = from + (r - 1) * N + k, c = from + (r - 1) * N + (k + 1) % N; m.Face(a, c, a + N); m.Face(c, c + N, a + N); }
            // the light bends with the body toward its ends
            for (int r = 0; r < n; r++) { double slope = (rings[Math.Min(n - 1, r + 1), 1] - rings[Math.Max(0, r - 1), 1]) / Math.Max(.02, rings[Math.Min(n - 1, r + 1), 0] - rings[Math.Max(0, r - 1), 0]) * b.Wide / b.Long; for (int k = 0; k < N; k++) { int i = (from + r * N + k) * 3; double s = Math.Sqrt(1 + slope * slope); for (int g = 0; g < 3; g++) m.Nor[i + g] = (m.Nor[i + g] - way[g] * slope) / s; } }
        }

        // the wing of a bat: from the root an arm to the wrist, from there long fingers, between them a thin skin whose edge hangs in bows
        internal static void Bat(Sculpt m, double[] root, double[] tip, double[] col)      // step U767: from the front of its root to the back of its tip, along x
        {
            Bat(m, new List<Board> { new Board { O = new[] { (root[0] + tip[0]) / 2, (root[1] + tip[1]) / 2, (root[2] + tip[2]) / 2 }, L = new double[] { 1, 0, 0 }, W = new double[] { 0, 0, 1 }, T = new double[] { 0, 1, 0 }, Long = Math.Abs(root[0] - tip[0]) / 2, Wide = Math.Abs(root[2] - tip[2]) / 2, Thin = .001, Col = col, Flat = true } });
        }
        static void Bat(Sculpt m, List<Board> all)
        {
            double[] lo = { 1e9, 1e9, 1e9 }, hi = { -1e9, -1e9, -1e9 }; Board big = all[0]; foreach (var b in all) { if (b.Long * b.Wide > big.Long * big.Wide) big = b; for (int i = 0; i < 3; i++) { double h = Math.Abs(b.L[i]) * b.Long + Math.Abs(b.W[i]) * b.Wide + Math.Abs(b.T[i]) * b.Thin; lo[i] = Math.Min(lo[i], b.O[i] - h); hi[i] = Math.Max(hi[i], b.O[i] + h); } }
            int a = hi[0] - lo[0] > hi[2] - lo[2] ? 0 : 2, f = 2 - a; bool plus = Math.Abs(hi[a]) >= Math.Abs(lo[a]); double root = plus ? lo[a] : hi[a], len = plus ? hi[a] - lo[a] : lo[a] - hi[a], y = (lo[1] + hi[1]) / 2, thin = Math.Abs(len) * .012, wide = hi[f] - lo[f];
            // the side on which the arm lies is the front
            Board arm = all[0]; foreach (var b in all) if (b.Long / b.Wide > arm.Long / arm.Wide) arm = b; bool front = all.Count < 3 || arm.O[f] >= (lo[f] + hi[f]) / 2; double[] At(double s, double v, double up) { var r = new double[3]; r[a] = root + len * s; r[f] = front ? hi[f] - wide * v : lo[f] + wide * v; r[1] = y + up; return r; }
            var skin = big.Col; var bone = Dim(skin, .55); double[][] ends = { new[] { .02, .92 }, new[] { .30, 1.0 }, new[] { .62, .96 }, new[] { 1.0, .42 } }; double[] wrist = { .40, .02 }; var edge = new List<double[]> { new[] { 0, .20 } };
            for (int k = 0; k < ends.Length; k++) { edge.Add(ends[k]); if (k + 1 < ends.Length) for (int i = 1; i < 4; i++) { double u = i / 4.0, bow = Math.Sin(Math.PI * u) * .30; double s = ends[k][0] + (ends[k + 1][0] - ends[k][0]) * u, v = ends[k][1] + (ends[k + 1][1] - ends[k][1]) * u; edge.Add(new[] { s + (wrist[0] - s) * bow, v + (wrist[1] - v) * bow }); } } edge.Add(new[] { .72, .06 });
            double High(double[] q) => len * (plus ? 1 : -1) * (.05 * Math.Sin(Math.PI * Math.Min(1, q[0])) - .03 * q[1]);
            foreach (int up in new[] { 1, -1 })
            {
                int from = m.Count, begin = m.Tri.Count; var n = new double[] { 0, up, 0 }; int mid = m.Corner(At(wrist[0], wrist[1], High(wrist) + up * thin), n, skin, .9); foreach (var q in edge) m.Corner(At(q[0], q[1], High(q) + up * thin * .4), n, skin, Array.IndexOf(ends, q) >= 0 ? .85 : 1.25);
                for (int k = 1; k <= edge.Count - 1; k++) m.Face(mid, mid + k, mid + k + 1); m.Light(from, begin);
            }
            void Bone(double[] u, double[] v, double w) => m.Stick(new List<double[]> { At(u[0], u[1], High(u)), At((u[0] + v[0]) / 2, (u[1] + v[1]) / 2, (High(u) + High(v)) / 2 + thin), At(v[0], v[1], High(v)) }, new List<double> { w, w * .8, w * .4 }, bone, _ => 1, 5);
            double fat = Math.Abs(len) * .022; Bone(new[] { 0, .16 }, wrist, fat * 1.3); for (int k = 0; k < ends.Length; k++) if (k > 0) Bone(wrist, ends[k], fat * .7);
        }
        // the skin that a gliding squirrel spreads between its feet: its sides are drawn in
        static void Glide(Sculpt m, Board b)
        {
            foreach (int up in new[] { 1, -1 })
            {
                int from = m.Count, begin = m.Tri.Count; var n = Dim(b.T, up); m.Corner(b.Place(0, 0, b.Long * .06 + up * b.Long * .012), n, b.Col, 1); double[,] feet = { { 1, 1 }, { -1, 1 }, { -1, -1 }, { 1, -1 } };
                for (int k = 0; k < 4; k++) for (int i = 0; i < 6; i++) { double u = i / 6.0, bow = 1 - .26 * Math.Sin(Math.PI * u); int e = (k + 1) % 4; m.Corner(b.Place((feet[k, 0] + (feet[e, 0] - feet[k, 0]) * u) * bow, (feet[k, 1] + (feet[e, 1] - feet[k, 1]) * u) * bow, up * b.Long * .004), n, b.Col, up > 0 ? .78 : 1.15); }
                for (int k = 0; k < 24; k++) m.Face(from, from + 1 + k, from + 1 + (k + 1) % 24); m.Light(from, begin);
            }
        }
        // strawberries: a green ball is a leaf that leads away from the middle, a white board a flower of five petals
        static void Berry(Sculpt m, List<Board> all, List<int> rest)
        {
            double x = 0, z = 0; int n = 0; foreach (var b in all) if (b.Col[1] > b.Col[0] * 1.8) { x += b.O[0]; z += b.O[2]; n++; } if (n > 0) { x /= n; z /= n; } int turn = 0;
            foreach (var b in all)
            {
                double dx = b.O[0] - x, dz = b.O[2] - z, far = Math.Sqrt(dx * dx + dz * dz); if (far < 1e-4) { dx = 1; dz = .3; far = Math.Sqrt(dx * dx + dz * dz); } b.L = new[] { dx / far, 0, dz / far }; b.W = new[] { -dz / far, 0, dx / far }; b.T = new[] { 0, 1.0, 0 };
                if (b.Col[1] > b.Col[0] * 1.8)
                {
                    double big = b.Long; for (int k = -1; k <= 1; k++) { double w = k * 1.15, cs = Math.Cos(w), sn = Math.Sin(w); var q = new Board { L = new[] { b.L[0] * cs + b.W[0] * sn, .1, b.L[2] * cs + b.W[2] * sn }, W = new[] { b.W[0] * cs - b.L[0] * sn, 0, b.W[2] * cs - b.L[2] * sn }, T = b.T, Long = big * .68, Wide = big * .55, Thin = 0, Col = Dim(b.Col, 1.25 - .12 * (turn + k & 1)) }; for (int i = 0; i < 3; i++) q.O[i] = b.O[i] + q.L[i] * big * (k == 0 ? .55 : .42); q.O[1] = b.O[1] + b.Thin * (k == 0 ? .2 : 0); Leaf(m, q, false, Dim(b.Col, 1.6)); } turn++;
                }
                else if (b.Col[2] > .5) for (int k = 0; k < 5; k++) { double w = 2 * Math.PI * k / 5 + .3, cs = Math.Cos(w), sn = Math.Sin(w), r = b.Long * .75; var q = new Board { O = new[] { b.O[0] + cs * r, b.O[1], b.O[2] + sn * r }, L = new[] { cs, 0, sn }, W = new[] { -sn, 0, cs }, T = b.T, Long = r, Wide = r * .85, Thin = 0, Col = b.Col }; Petal(m, q); }
                else rest.AddRange(b.At);
            }
        }
    }
}
