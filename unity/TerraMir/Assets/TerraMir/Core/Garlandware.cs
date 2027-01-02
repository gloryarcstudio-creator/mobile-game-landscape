// Step U1289: the flowers of a wreath, the willow ring they are woven into, the basket they come from (rules: Core/Garland, scene: Core/Garlandlife). A flower is one unit wide to each side, y out of the ring, x along it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const double WRRING = .0755, WRHEAD = .0186, WRTHICK = .0042, WRHELD = .30, WRWORN = 1.02;      // the ring's radius, a flower's, the withe's; how far a flower leans outward while one weaves, and on a head
        static double[] WrGreen() => C(.105, .330, .060); static double[] WrPale() => C(.270, .500, .110); static double[] WrStraw() => C(.800, .560, .190);

        // where the flower of a place stands on a ring that lies flat, y up: place 0 at the back, then to the right as the wearer's front is +z; lean: how far outward
        public static double[] Wrplace(int k, double lean, double size)
        {
            double a = 2 * Math.PI * k / Garland.PLACES, e = (k & 1) * 2 - 1, r = WRRING + .0046 * e * Math.Cos(lean) + .0048 * Math.Sin(lean); size *= .97 + .05 * e; return M4.Mul(M4.T(r * Math.Sin(a), .0052 * Math.Cos(lean) - .0026 * e * Math.Cos(lean) + .0040 * e * Math.Sin(lean), -r * Math.Cos(a)), M4.RY(Math.PI - a), M4.RX(lean), M4.RZ(.10 * (Sculpt.Dice(k, 1289) - .5)), M4.S(size, size, size));
        }
        // a shape set into another one by a matrix
        static void Wrset(Sculpt m, Sculpt q, double[] w)
        {
            int first = m.Count; for (int k = 0; k < q.Count; k++)
            {
                double x = q.Pos[k * 3], y = q.Pos[k * 3 + 1], z = q.Pos[k * 3 + 2], a = q.Nor[k * 3], b = q.Nor[k * 3 + 1], c = q.Nor[k * 3 + 2]; m.Pos.Add(w[0] * x + w[4] * y + w[8] * z + w[12]); m.Pos.Add(w[1] * x + w[5] * y + w[9] * z + w[13]); m.Pos.Add(w[2] * x + w[6] * y + w[10] * z + w[14]);
                double nx = w[0] * a + w[4] * b + w[8] * c, ny = w[1] * a + w[5] * b + w[9] * c, nz = w[2] * a + w[6] * b + w[10] * c, l = Math.Sqrt(nx * nx + ny * ny + nz * nz); if (l < 1e-9) { nx = nz = 0; ny = l = 1; } m.Nor.Add(nx / l); m.Nor.Add(ny / l); m.Nor.Add(nz / l); for (int e = 0; e < 3; e++) m.Col.Add(q.Col[k * 3 + e]);
            }
            foreach (int t in q.Tri) m.Tri.Add(first + t);
        }
        static Sculpt Wrnew() => new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>());

        // a leaf from its root along the way (x, z), rising; folded along its middle, its end bends down
        static void Wrleaf(Sculpt m, double x, double y, double z, double way, double length, double wide, double rise, double[] deep, double[] rim)
        {
            double co = Math.Cos(way), si = Math.Sin(way); int f = m.Count; const int N = 5; for (int i = 0; i < N; i++)
            {
                double t = i / (N - 1.0), w = wide * Math.Pow(Math.Sin(Math.PI * Math.Min(1, t * .86 + .10)), .8) * (i == N - 1 ? .05 : 1), up = y + rise * t - .55 * rise * t * t * 1.6, r = length * t; for (int e = -1; e <= 1; e++) m.Corner(C(x + co * r - si * w * e, up + Math.Abs(e) * w * .30, z + si * r + co * w * e), Sculpt.Unit(C(-si * -e * .45 - co * rise * .3, 1, co * -e * .45 - si * rise * .3)), e == 0 ? Mix(deep, rim, .35) : Mix(deep, rim, .25 + .75 * t), e == 0 ? .82 : 1.06);
            }
            for (int i = 0; i + 1 < N; i++) for (int e = 0; e < 2; e++) { int a = f + i * 3 + e, b = a + 3; m.Face(a, a + 1, b); m.Face(a + 1, b + 1, b); }
        }
        // a small grain or floret: two pyramids, from its foot to its tip
        static void Wrgrain(Sculpt m, double[] from, double[] to, double thick, double[] foot, double[] tip, double belly = .45)
        {
            var d = Sculpt.Unit(C(to[0] - from[0], to[1] - from[1], to[2] - from[2])); var side = Math.Abs(d[1]) > .9 ? C(1, 0, 0) : Sculpt.Unit(C(d[2], 0, -d[0])); var up = C(side[1] * d[2] - side[2] * d[1], side[2] * d[0] - side[0] * d[2], side[0] * d[1] - side[1] * d[0]); if (up[1] < 0) up = C(-up[0], -up[1], -up[2]); int f = m.Count; m.Corner(from, C(-d[0], .4, -d[2]), foot, .8); m.Corner(to, Sculpt.Unit(C(d[0], .5, d[2])), tip, 1.1);
            for (int k = 0; k < 4; k++) { double a = Math.PI / 2 * k, c = Math.Cos(a), s = Math.Sin(a); var n = C(side[0] * c + up[0] * s, side[1] * c + up[1] * s, side[2] * c + up[2] * s); m.Corner(C(from[0] + (to[0] - from[0]) * belly + n[0] * thick, from[1] + (to[1] - from[1]) * belly + n[1] * thick, from[2] + (to[2] - from[2]) * belly + n[2] * thick), n, Mix(foot, tip, .6), .9 + .25 * Math.Max(0, s)); }
            for (int k = 0; k < 4; k++) { int a = f + 2 + k, b = f + 2 + (k + 1) % 4; m.Face(f, a, b); m.Face(f + 1, b, a); }
        }

        // ---- the nine, each with the leaves it lies on
        static readonly Sculpt[] wrheads = new Sculpt[Garland.KINDS], wrsmall = new Sculpt[Garland.KINDS]; static readonly int[] WRLAWN = { Lawn.DAISY, Lawn.CORNFLOWER, Lawn.POPPY, Lawn.BUTTERCUP, Lawn.CLOVER };
        public static Sculpt Wrhead(int kind)
        {
            lock (wrheads)
            {
                if (wrheads[kind] != null) return wrheads[kind]; var m = Wrnew(); switch (kind)
                {
                    case Garland.BELL: Wrunder(m, kind); Wrbells(m); break; case Garland.LAVENDER: Wrunder(m, kind); { var q = Wrnew(); Wrlavender(q); Wrset(m, q, M4.Mul(M4.T(-.10, 0, 0), M4.S(1.22, 1.22, 1.22))); } break; case Garland.EARS: Wrunder(m, kind); { var q = Wrnew(); Wrears(q); Wrset(m, q, M4.Mul(M4.T(-.10, 0, 0), M4.S(1.22, 1.22, 1.22))); } break; case Garland.LEAVES: Wrgreens(m); break;
                    default: Wrunder(m, kind); Wrset(m, Flowerheads.Head(WRLAWN[kind]), M4.Mul(M4.T(0, kind == Garland.CLOVER ? -.06 : .06, 0), M4.S(kind == Garland.CLOVER ? .96 : 1.06, kind == Garland.CLOVER ? .80 : 1, kind == Garland.CLOVER ? .96 : 1.06))); break;
                }
                return wrheads[kind] = m;
            }
        }
        static void Wrunder(Sculpt m, int kind) { double[] deep = WrGreen(), rim = WrPale(); for (int k = 0; k < 4; k++) { double w = .52 + k * Math.PI / 2 + .5 * (Sculpt.Dice(k, kind + 71) - .5); Wrleaf(m, .2 * Math.Cos(w), -.10, .2 * Math.Sin(w), w, 1.16 + .22 * Sculpt.Dice(k, kind + 5), .27, .16, Lit(deep, .85 + .3 * Sculpt.Dice(k, kind)), rim); } }
        // a bell that looks at one: five pointed lobes, pale inside, with its yellow clapper; a second one beside it and a bud
        static void Wrbells(Sculpt m)
        {
            double[] deep = C(.150, .095, .560), blue = C(.270, .220, .860), pale = C(.560, .520, .980); void One(double x, double y, double z, double size, double lean, double way)
            {
                const int S = 20; double[] r = { .10, .34, .44, .52, .78 }, h = { .00, .06, .34, .60, .74 }; var s = Wrnew(); for (int u = 0; u < 5; u++) for (int k = 0; k < S; k++) { double a = 2 * Math.PI * k / S, lobe = Math.Cos(5 * a), q = u == 4 ? r[u] * (1 + .26 * lobe) : r[u] * (1 + (u > 1 ? .05 : 0) * lobe), y1 = h[u] + (u == 4 ? .10 * lobe : 0); s.Corner(C(Math.Cos(a) * q, y1, Math.Sin(a) * q), C(0, 1, 0), u < 2 ? deep : u == 4 ? Mix(blue, pale, .35 + .30 * lobe) : Mix(deep, blue, (u - 1) / 2.0), u == 4 ? 1.06 : .92); }
                for (int u = 0; u < 4; u++) for (int k = 0; k < S; k++) { int a = u * S + k, b = u * S + (k + 1) % S; s.Face(a, a + S, b); s.Face(b, a + S, b + S); } s.Light(0, 0); for (int k = 0; k < s.Count; k++) { double ny = Math.Abs(s.Nor[k * 3 + 1]) + .7, nx = s.Nor[k * 3], nz = s.Nor[k * 3 + 2], l = Math.Sqrt(nx * nx + ny * ny + nz * nz); s.Nor[k * 3] = nx / l; s.Nor[k * 3 + 1] = ny / l; s.Nor[k * 3 + 2] = nz / l; }
                for (int k = 0; k < 3; k++) { double a = k * 2.0944; Wrgrain(s, C(0, .05, 0), C(.10 * Math.Cos(a), .72, .10 * Math.Sin(a)), .055, C(.80, .74, .40), C(.98, .88, .46), .8); } Wrset(m, s, M4.Mul(M4.T(x, y, z), M4.RY(way), M4.RX(lean), M4.S(size, size, size)));
            }
            One(-.30, .02, .06, .96, .14, -1.2); One(.56, .0, -.30, .70, .34, 1.9); Wrgrain(m, C(.50, .02, .34), C(.86, .34, .62), .14, WrGreen(), C(.30, .25, .84), .6);
        }
        static void Wrlavender(Sculpt m)
        {
            double[] stem = C(.20, .38, .16), dark = C(.190, .085, .480), lilac = C(.420, .240, .840), pale = C(.680, .520, .960); for (int s = -1; s <= 1; s++)
            {
                double way = s * .46, co = Math.Cos(way), si = Math.Sin(way), from = -.95 + .12 * Math.Abs(s), up = s == 0 ? .34 : .16, far = s == 0 ? 2.25 : 1.95; double[] P(double t) => C(from * .8 + co * far * t, up + .22 * Math.Sin(Math.PI * t * .8), si * (far * t - .5)); m.Stick(new[] { P(0), P(.5), P(1) }, new[] { .045, .040, .020 }, stem, t => 1, 4);
                const int W = 8; for (int w = 0; w < W; w++) { double t = .24 + .76 * w / (W - 1.0), big = .9 - .45 * Math.Abs(w / (W - 1.0) - .35); var at = P(Math.Min(1, t)); for (int k = 0; k < 5; k++) { double a = (k - 2) * .80 + (w & 1) * .40, ca = Math.Cos(a), sa = Math.Sin(a), q = .24 * big; var to = C(at[0] + co * .20 - si * sa * q, at[1] + ca * q + .02, at[2] + si * .20 + co * sa * q); Wrgrain(m, at, to, .078 * big + .012, dark, Mix(lilac, pale, .15 + .7 * Sculpt.Dice(k + w * 7, s + 5)), .62); } }
            }
        }
        static void Wrears(Sculpt m)
        {
            double[] straw = WrStraw(), deep = C(.560, .330, .085), light = C(.960, .780, .380); for (int s = -1; s <= 1; s++)
            {
                double way = s * .40, co = Math.Cos(way), si = Math.Sin(way), up = s == 0 ? .30 : .14, far = s == 0 ? 2.05 : 1.80, from = -.90 + .1 * Math.Abs(s); double[] P(double t) => C(from * .8 + co * far * t, up + .24 * Math.Sin(Math.PI * t * .75), si * (far * t - .5)); m.Stick(new[] { P(0), P(.5), P(.98) }, new[] { .045, .040, .025 }, straw, t => .9, 4);
                const int G = 8; for (int g = 0; g < G; g++) for (int e = -1; e <= 1; e++) { double t = .30 + .66 * (g + (e == 0 ? .5 : 0)) / G; var at = P(t); var to = C(at[0] + co * .30 - si * e * .15, at[1] + (e == 0 ? .17 : .07), at[2] + si * .30 + co * e * .15); Wrgrain(m, at, to, .078, deep, light, .5); if (g % 2 == (e & 1)) { int f = m.Count; double ax = co - si * e * .34, az = si + co * e * .34; var n = C(0, 1, 0); m.Corner(C(to[0] - az * .016, to[1], to[2] + ax * .016), n, light); m.Corner(C(to[0] + az * .016, to[1], to[2] - ax * .016), n, light); m.Corner(C(to[0] + ax * .46, to[1] + .16, to[2] + az * .46), n, light, 1.2); m.Face(f, f + 1, f + 2); } }
            }
        }
        // nothing but leaves: a sprig of seven of two greens, three small berries of no colour that one would notice are left out
        static void Wrgreens(Sculpt m)
        {
            double[] deep = WrGreen(), rim = WrPale(), fresh = C(.330, .560, .120); for (int k = 0; k < 9; k++) { double w = k * 2.39996 + .3, t = k / 8.0, far = 1.30 - .62 * t; Wrleaf(m, .10 * Math.Cos(w), -.10 + .36 * t, .10 * Math.Sin(w), w, far, .36 - .10 * t, .30 + .25 * t, Mix(deep, fresh, .15 + .75 * t), Mix(rim, fresh, .4 + .6 * t)); }
            Wrgrain(m, C(0, .16, 0), C(.10, .62, .05), .11, fresh, Lit(fresh, 1.3), .5);
        }

        // ---- the same from some steps away: a handful of petals, for a wreath on the map
        public static Sculpt Wrsmall(int kind)
        {
            lock (wrsmall)
            {
                if (wrsmall[kind] != null) return wrsmall[kind]; var m = Wrnew(); double[] deep = WrGreen(), rim = WrPale(); void Petals(int n, double r, double wide, double high, double[] foot, double[] end, double turn = 0) { for (int k = 0; k < n; k++) { double a = 2 * Math.PI * k / n + turn, c = Math.Cos(a), s = Math.Sin(a); int f = m.Count; var up = C(c * .35, 1, s * .35); m.Corner(C(0, .08, 0), C(0, 1, 0), foot); m.Corner(C(c * r * .62 - s * wide, high * .7, s * r * .62 + c * wide), up, Mix(foot, end, .8)); m.Corner(C(c * r, high, s * r), up, end, 1.05); m.Corner(C(c * r * .62 + s * wide, high * .7, s * r * .62 - c * wide), up, Mix(foot, end, .8)); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); } }
                void Heart(double r, double high, double[] c1, double[] c2) { int f = m.Count; const int S = 5; m.Corner(C(0, high, 0), C(0, 1, 0), c2, 1.1); for (int k = 0; k < S; k++) { double a = 2 * Math.PI * k / S; m.Corner(C(r * Math.Cos(a), high * .35, r * Math.Sin(a)), Sculpt.Unit(C(Math.Cos(a), .6, Math.Sin(a))), c1); } for (int k = 0; k < S; k++) m.Face(f, f + 1 + k, f + 1 + (k + 1) % S); }
                Petals(3, 1.25, .30, .02, deep, rim, .5); switch (kind)
                {
                    case Garland.DAISY: Petals(8, 1.05, .30, .14, C(.84, .84, .72), C(1, .985, .95)); Heart(.34, .26, C(.86, .44, .03), C(1, .74, .12)); break;
                    case Garland.CORNFLOWER: Petals(8, 1.08, .28, .34, C(.15, .05, .44), C(.16, .30, .94)); Heart(.24, .40, C(.20, .05, .40), C(.36, .10, .52)); break;
                    case Garland.POPPY: Petals(5, 1.12, .56, .40, C(.20, .02, .02), C(.94, .11, .045)); Heart(.24, .30, C(.05, .03, .05), C(.17, .30, .11)); break;
                    case Garland.BUTTERCUP: Petals(5, 1.0, .44, .34, C(.66, .40, .02), C(1, .76, .09)); Heart(.20, .26, C(.60, .56, .06), C(1, .82, .22)); break;
                    case Garland.CLOVER: Petals(7, .92, .34, .30, C(.70, .15, .39), C(.94, .56, .72)); Heart(.62, .78, C(.84, .32, .54), C(.97, .70, .80)); break;
                    case Garland.BELL: Petals(5, 1.05, .40, .44, C(.15, .095, .56), C(.42, .38, .94)); Heart(.16, .34, C(.80, .74, .40), C(.98, .88, .46)); break;
                    case Garland.LAVENDER: for (int s = -1; s <= 1; s++) Wrgrain(m, C(-.8, .15, -.25 * s), C(1.25, .30 - .1 * Math.Abs(s), .62 * s), .20, C(.190, .085, .480), C(.56, .38, .92), .6); break;
                    case Garland.EARS: for (int s = -1; s <= 1; s++) Wrgrain(m, C(-.7, .15, -.22 * s), C(1.30, .30 - .1 * Math.Abs(s), .55 * s), .17, C(.560, .330, .085), C(.96, .78, .38), .6); break;
                    default: Petals(6, 1.15, .32, .24, deep, C(.33, .56, .12), .9); Petals(4, .72, .24, .44, rim, C(.44, .66, .17), .2); break;
                }
                return wrsmall[kind] = m;
            }
        }

        // ---- the ring of two withes, with a small leaf here and there
        static void Wrring(Sculpt m)
        {
            double[] bark = C(.300, .170, .070), young = C(.330, .300, .090); for (int s = 0; s < 2; s++)
            {
                const int N = 54, S = 5; int f = m.Count; for (int i = 0; i < N; i++) for (int k = 0; k < S; k++) { double a = 2 * Math.PI * i / N, w = a * 9 + s * Math.PI, b = 2 * Math.PI * k / S, R = WRRING + .0026 * Math.Cos(w), y = .0026 * Math.Sin(w), cb = Math.Cos(b), sb = Math.Sin(b); m.Corner(C((R + .0028 * cb) * Math.Cos(a), y + .0028 * sb, (R + .0028 * cb) * Math.Sin(a)), C(cb * Math.Cos(a), sb, cb * Math.Sin(a)), s == 0 ? bark : young, .85 + .3 * Sculpt.Dice(i, 31 + s)); }
                for (int i = 0; i < N; i++) for (int k = 0; k < S; k++) { int a = f + i * S + k, b = f + i * S + (k + 1) % S, c = f + (i + 1) % N * S + k, d = f + (i + 1) % N * S + (k + 1) % S; m.Face(a, c, b); m.Face(b, c, d); }
            }
            for (int k = 0; k < 12; k++) { double a = 2 * Math.PI * (k + .3 * Sculpt.Dice(k, 5)) / 12, r = WRRING + (k % 2 == 0 ? .003 : -.003), way = a + (k % 2 == 0 ? .7 : 2.5); Wrleaf(m, r * Math.Cos(a), .003, r * Math.Sin(a), way, .0150 + .004 * Sculpt.Dice(k, 9), .0036, .004, WrGreen(), WrPale()); }
        }
        // the whole wreath as it is worn, lying flat round 0, 0, 0; near: with every petal
        public static Sculpt Garlanded(string code, bool near, double lean = WRWORN)
        {
            var g = Garland.From(code); if (g == null) return null; var m = Wrnew(); if (near) Wrring(m); else Turn(m, new[,] { { WRRING - .004, 0 }, { WRRING, -.004 }, { WRRING + .004, 0 }, { WRRING, .004 }, { WRRING - .004, 0 } }, 18, (k, w) => C(.20, .24, .075)); for (int k = 0; k < Garland.PLACES; k++) if (g.At[k] >= 0) Wrset(m, near ? Wrhead(g.At[k]) : Wrsmall(g.At[k]), Wrplace(k, lean, WRHEAD)); return m;
        }
        public static void Garlanded(string code, bool near, List<double> pos, List<double> nor, List<double> col, List<int> tri) { var m = Garlanded(code, near); if (m == null) return; int first = pos.Count / 3; pos.AddRange(m.Pos); nor.AddRange(m.Nor); col.AddRange(m.Col); foreach (int t in m.Tri) tri.Add(first + t); }

        // ---- the basket of flowers on its round of oak, the samples for the collections, a wing and a body of the butterfly that comes to look
        static void Wrbasket(Sculpt m)
        {
            Toy(m, "own_bp_basket", C(0, 0, 0), 1, .5); for (int k = 0; k < 40; k++) { double t = (k + .5) / 40, r = .104 * Math.Sqrt(t), a = k * 2.39996, lean = 1.05 * Math.Sqrt(t), size = .0215 + .004 * Sculpt.Dice(k, 3); int kind = (k * 5 + k / 9) % 7 is 6 ? Garland.LEAVES : (k * 5 + k / 9) % 7; Wrset(m, Wrhead(kind), M4.Mul(M4.T(r * Math.Sin(a), .128 + .034 * (1 - t), r * Math.Cos(a)), M4.RY(a), M4.RX(lean), M4.RY(k), M4.S(size, size, size))); }
        }
        static void Wrjug(Sculpt m)
        {
            double[] glaze = C(.090, .330, .340), cream = C(.880, .800, .620); Turn(m, new[,] { { 0, .001 }, { .038, .001 }, { .046, .008 }, { .060, .040 }, { .062, .064 }, { .050, .094 }, { .034, .112 }, { .032, .124 }, { .040, .134 }, { .036, .135 }, { .028, .122 }, { .028, .100 }, { 0, .098 } }, 28, (k, w) => k is 4 or 5 && Math.Sin(w * 9) > .2 ? cream : k > 9 ? Lit(glaze, .5) : Lit(glaze, .95 + .05 * k), C(0, 0, 0)); m.Stick(new[] { C(.034, .120, 0), C(.066, .116, 0), C(.076, .088, 0), C(.058, .060, 0) }, new[] { .007, .0068, .0062, .007 }, glaze, t => 1, 8);
            for (int k = 0; k < 15; k++)
            {
                double a = k * 2.39996, t = (k + .5) / 15, r = .020 * Math.Sqrt(t), o = .30 + .52 * t, high = .135 + .060 * Sculpt.Dice(k, 4) + .02 * (1 - t), x = Math.Cos(a), z = Math.Sin(a); var foot = C(r * x * .6, .105, r * z * .6); var top = C(r * x + high * Math.Sin(o) * x, .105 + high * Math.Cos(o) + .02, r * z + high * Math.Sin(o) * z); m.Stick(new[] { foot, C((foot[0] + top[0]) * .46, (foot[1] + top[1]) * .5, (foot[2] + top[2]) * .46), top }, new[] { .0016, .0015, .0012 }, k % 3 == 0 ? WrStraw() : C(.20, .38, .16), q => 1, 4);
                // a spike that goes on along its stalk
                var d = Sculpt.Unit(C(x * Math.Sin(o), Math.Cos(o), z * Math.Sin(o))); for (int w = 0; w < 9; w++) for (int q = 0; q < 4; q++) { double h = -.012 + .0062 * w, b = q * Math.PI / 2 + (w & 1) * .785, big = .0042 * (1 - .35 * Math.Abs(w - 3) / 5.0); var side = Sculpt.Unit(C(d[2], 0, -d[0])); var up = C(side[1] * d[2] - side[2] * d[1], side[2] * d[0] - side[0] * d[2], side[0] * d[1] - side[1] * d[0]); double cb = Math.Cos(b), sb = Math.Sin(b); var at = C(top[0] + d[0] * h, top[1] + d[1] * h, top[2] + d[2] * h); Wrgrain(m, at, C(at[0] + d[0] * .0075 + (side[0] * cb + up[0] * sb) * big, at[1] + d[1] * .0075 + (side[1] * cb + up[1] * sb) * big, at[2] + d[2] * .0075 + (side[2] * cb + up[2] * sb) * big), .0024, k % 3 == 0 ? C(.56, .33, .085) : C(.19, .085, .48), k % 3 == 0 ? C(.96, .78, .38) : C(.52, .34, .90), .55); }
            }
        }
        // one of the ten, standing up and looking at whoever looks, in the size of other things of the collections
        static void Wrsample(Sculpt m, int k) { const double S = 2.9; Wrset(m, Garlanded(Garland.SAMPLES[k], true, .42), M4.Mul(M4.T(0, .30, 0), M4.RX(Math.PI / 2 - .12), M4.S(S, S, S))); }
        // the wing of the right side, flat, from its root at 0: the large one before, the small one behind it
        static void Wrwing(Sculpt m, int side)
        {
            double[] orange = C(.92, .36, .040), gold = C(.98, .66, .16), dark = C(.050, .026, .020), pale = C(.95, .90, .78); double[][] big = { C(0, 0, .0010), C(.0070, 0, .0110), C(.0145, 0, .0150), C(.0180, 0, .0125), C(.0170, 0, .0060), C(.0120, 0, .0010), C(.0040, 0, -.0012) }, small = { C(0, 0, .0004), C(.0110, 0, .0006), C(.0140, 0, -.0045), C(.0115, 0, -.0105), C(.0060, 0, -.0125), C(.0020, 0, -.0080) };
            foreach (var w in new[] { big, small }) foreach (int s in new[] { 1, -1 }) { double mx = 0, mz = 0; foreach (var p in w) { mx += p[0] / w.Length; mz += p[2] / w.Length; } var n = C(0, s, 0); double y = s * .00035 + (w == small ? -.0004 : 0); int f = m.Count; m.Corner(C(mx * side, y, mz), n, gold); for (int q = 0; q < 3; q++) for (int k = 0; k < w.Length; k++) { double t = q == 0 ? .72 : q == 1 ? .78 : 1; m.Corner(C((mx + (w[k][0] - mx) * t) * side, y, mz + (w[k][2] - mz) * t), n, k == 0 ? dark : q == 0 ? orange : dark); } int L = w.Length; for (int k = 0; k < L; k++) { int a = f + 1 + k, b = f + 1 + (k + 1) % L; m.Face(f, a, b); for (int q = 0; q < 2; q++) { int c = a + q * L, d = b + q * L; m.Face(c, c + L, d); m.Face(d, c + L, d + L); } } for (int k = 2; k < L - 1; k++) { int d = m.Count; double px = mx + (w[k][0] - mx) * .89, pz = mz + (w[k][2] - mz) * .88; foreach (var e in new[] { C(.0008, 0, 0), C(0, 0, .0008), C(-.0008, 0, 0), C(0, 0, -.0008) }) m.Corner(C((px + e[0]) * side, y + s * .0002, pz + e[2]), n, pale); m.Face(d, d + 1, d + 2); m.Face(d, d + 2, d + 3); } }
        }
        static void Wrmoth(Sculpt m) { double[] dark = C(.060, .036, .026); m.Stick(new[] { C(0, .0002, -.0110), C(0, .0006, -.0020), C(0, .0010, .0060), C(0, .0012, .0095) }, new[] { .0008, .0014, .0017, .0010 }, dark, t => 1.1, 6); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(0, .0014, .0090), C(.0036 * s, .0042, .0140), C(.0060 * s, .0052, .0172) }, new[] { .00022, .00018, .0005 }, dark, t => 1, 3); }

        // ---- the tile of «Занятия» and the reward of the shelf
        static void Toygarland(Sculpt m)
        {
            Toylawn(m, 16); Toy(m, "own_gd_block", C(-.02, .0, -.06), 1.45, .4); Toy(m, "own_wr_basket", C(.245, .004, -.06), .92, .3); Wrset(m, Garlanded("014208431408215380", true, .42), M4.Mul(M4.T(-.05, .455, -.02), M4.RX(Math.PI / 2 - .20), M4.S(3.0, 3.0, 3.0))); double[] wood = C(.42, .22, .085); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(-.05 + .16 * s, .15, .05), C(-.05, .71, -.135) }, new[] { .012, .010 }, wood, t => 1, 7); m.Stick(new[] { C(-.05, .71, -.135), C(-.05, .15, -.24) }, new[] { .010, .012 }, wood, t => 1, 7); m.Stick(new[] { C(-.18, .205, .03), C(.08, .205, .03) }, new[] { .011, .011 }, wood, t => 1, 7);
        }
        static void Trgarland(Sculpt m, double under)
        {
            // a pole with three wreaths one over the other and ribbons that hang from the top
            Trfloor(m, .300, .056, under, 41, 10); double[] white = C(.90, .85, .72), teal = C(.045, .30, .30), peach = C(.84, .36, .10), gold = C(.86, .56, .12); Turn(m, new[,] { { .034, .05 }, { .030, .30 }, { .028, .62 }, { .025, .94 }, { .022, 1.16 }, { 0, 1.165 } }, 20, (k, w) => white, C(0, 0, 0));
            { const int N = 60; int f = m.Count; for (int i = 0; i <= N; i++) { double t = i / (double)N, y = .07 + 1.06 * t, a = t * 13, r = .0355 - .0125 * t; foreach (double e in new[] { -.030, .030 }) m.Corner(C(Math.Cos(a) * r, y + e, Math.Sin(a) * r), C(Math.Cos(a), 0, Math.Sin(a)), teal); } for (int i = 0; i < N; i++) { int a = f + i * 2; m.Face(a, a + 2, a + 1); m.Face(a + 1, a + 2, a + 3); } }
            Orb(m, C(0, 1.185, 0), .034, .034, .034, t => Lit(gold, .9 + .3 * t), 16, 10); string[] codes = { "014300143001430014", "358035803580358035", "031031031031031031" }; double[] high = { .58, .83, 1.05 }, size = { 2.60, 2.0, 1.45 }; for (int k = 0; k < 3; k++) Wrset(m, Garlanded(codes[k], true, 1.22), M4.Mul(M4.T(0, high[k], 0), M4.RY(k * .5), M4.S(size[k], size[k], size[k])));
            // the ribbons: from under the ball out over the upper wreath, down past the lowest one, each in its colour
            double[][] dyes = { peach, teal, gold, C(.62, .34, .74), white, C(.20, .42, .78) }; for (int k = 0; k < 6; k++)
            {
                double a = k * Math.PI / 3 + .25, ca = Math.Cos(a), sa = Math.Sin(a); double[] r = { .030, .100, .165, .220, .245, .252 }, y = { 1.155, 1.085, .900, .650, .430, .260 }; const int N = 15; foreach (int s in new[] { 1, -1 }) { int f = m.Count; for (int i = 0; i <= N; i++) { double q = i / (double)N * (r.Length - 1); int e = Math.Min(r.Length - 2, (int)q); double t = q - e, R = r[e] + (r[e + 1] - r[e]) * t + .008 * Math.Sin(i * .9 + k) * i / N, Y = y[e] + (y[e + 1] - y[e]) * t; foreach (double w in new[] { -.014, .014 }) { double sway = .020 * Math.Sin(i * .5 + k * 2) * i / N; m.Corner(C(ca * R - sa * (w + sway), Y, sa * R + ca * (w + sway)), C(ca * s, .35 * s, sa * s), dyes[k], s > 0 ? 1.05 : .8); } } for (int i = 0; i < N; i++) { int b = f + i * 2; m.Face(b, b + 1, b + 2); m.Face(b + 1, b + 3, b + 2); } }
            }
        }
    }
}
