// Step U837: the twenty finds of the journal (Core/Journal, FINDS: old coins, shards, shells, feathers, stones) as models of their own, for the pictures in the journal.
// Each stands on the ground at 0, is about one unit high and shows its face to +z, where the pictures are taken from (Runtime/Finds).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly Action<Sculpt>[][] KEEPSAKES =
        {
            new Action<Sculpt>[] { CopperCoin, SilverCoin, CrownCoin, GoldCoin },
            new Action<Sculpt>[] { JugShard, PaintedTile, ClayBird, WholeCup },
            new Action<Sculpt>[] { RibbedShell, CoiledShell, SeaScallop, Pearl },
            new Action<Sculpt>[] { JayFeather, OwlFeather, HeronFeather, EmptyNest },
            new Action<Sculpt>[] { Quartz, Agate, Amber, Amethyst },
        };
        // the find `item` of the collection `set`
        public static void Keepsake(int set, int item, List<double> pos, List<double> nor, List<double> col, List<int> tri) => KEEPSAKES[set][item](new Sculpt(pos, nor, col, tri));

        // ---- coins

        // a flat figure standing out of a plane: its outline (x, z) seen whole from its middle, from height y0 up to y1
        static void Raised(Sculpt m, double y0, double y1, double[] c, params double[][] at)
        {
            int n = at.Length; var top = new double[n][]; double cx = 0, cz = 0; foreach (var p in at) { cx += p[0] / n; cz += p[1] / n; } for (int k = 0; k < n; k++) top[k] = C(at[k][0], y1, at[k][1]); Inlay(m, C(0, 1, 0), c, 1.12, top);
            for (int k = 0; k < n; k++)
            {
                double[] a = at[k], b = at[(k + 1) % n]; double nx = b[1] - a[1], nz = a[0] - b[0]; if (nx * ((a[0] + b[0]) / 2 - cx) + nz * ((a[1] + b[1]) / 2 - cz) < 0) { nx = -nx; nz = -nz; } var g = C(nx, 0, nz); double light = nz > 0 ? 1.25 : .55;
                int f = m.Corner(C(a[0], y0, a[1]), g, c, light); m.Corner(C(b[0], y0, b[1]), g, c, light); m.Corner(C(b[0], y1, b[1]), g, c, light); m.Corner(C(a[0], y1, a[1]), g, c, light); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3);
            }
        }
        static double[][] Star(int rays, double r, double inner, double turn = 0) { var at = new double[rays * 2][]; for (int k = 0; k < at.Length; k++) { double a = Math.PI * k / rays + turn, d = k % 2 == 0 ? r : inner; at[k] = new[] { d * Math.Sin(a), d * Math.Cos(a) }; } return at; }
        static double[][] Disc(double r, int n, double x = 0, double z = 0) { var at = new double[n][]; for (int k = 0; k < n; k++) { double a = 2 * Math.PI * k / n; at[k] = new[] { x + r * Math.Sin(a), z + r * Math.Cos(a) }; } return at; }
        // a coin on its edge, leaning a little back: metal, what lies in its hollows, what is struck on it (in its own plane: x to the left, z up)
        static void Coin(Sculpt m, double[] metal, double[] old, double wear, int seed, Action<Sculpt> struck) => Posed(m, C(0, .50, 0), C(.10, .26, 1), C(0, 1, 0), q =>
        {
            Turn(q, new[,] { { 0, -.050 }, { .455, -.050 }, { .490, -.034 }, { .490, -.034 }, { .500, .018 }, { .500, .018 }, { .486, .040 }, { .452, .040 }, { .452, .040 }, { .428, .016 }, { .428, .016 }, { .300, .014 }, { 0, .014 } }, 44,
                (k, w) => k >= 10 ? Mix(metal, old, .34 + .30 * Sculpt.Dice(Math.Round(w * 3) + k, seed)) : k >= 6 ? Lit(metal, 1.26 + .10 * Math.Sin(w * 5 + seed)) : Lit(metal, .74 + .16 * Math.Sin(w * 22)), (k, w) => k > 1 && k < 10 ? 1 - wear * (.5 + .5 * Math.Sin(w * 3 + seed)) * (.5 + .5 * Math.Sin(w * 7 + seed * 2)) : 1);
            for (int k = 0; k < 28; k++) { double a = 2 * Math.PI * k / 28; Orb(q, C(.392 * Math.Sin(a), .015, .392 * Math.Cos(a)), .016, .014, .016, y => Lit(metal, 1.15), 7, 4); }
            struck(q);
        });
        static readonly double[] COPPER = { .52, .185, .070 }, EAR = { .74, .36, .155 }, VERDIGRIS = { .16, .24, .17 }, SILVERY = { .56, .60, .66 }, TARNISH = { .17, .18, .22 }, OLDGOLD = { .86, .52, .085 }, GOLDDARK = { .42, .200, .022 };
        // an ear of wheat
        static void CopperCoin(Sculpt m) => Coin(m, COPPER, VERDIGRIS, .035, 3, q =>
        {
            Raised(q, .012, .036, EAR, new[] { -.012, -.30 }, new[] { .012, -.30 }, new[] { .010, .06 }, new[] { -.010, .06 });
            for (int k = 0; k < 4; k++) foreach (int s in new[] { -1, 1 }) { double z = -.02 + .078 * k; Raised(q, .012, .046, EAR, new[] { .010 * s, z - .030 }, new[] { .075 * s, z + .004 }, new[] { .088 * s, z + .070 }, new[] { .030 * s, z + .046 }); }
            Raised(q, .012, .046, EAR, new[] { 0, .270 }, new[] { .040, .322 }, new[] { 0, .374 - .015 }, new[] { -.040, .322 }); foreach (int s in new[] { -1, 1 }) Raised(q, .012, .034, EAR, new[] { .012 * s, -.24 }, new[] { .130 * s, -.10 }, new[] { .185 * s, -.10 }, new[] { .120 * s, -.19 });
        });
        // the moon and three stars
        static void SilverCoin(Sculpt m) => Coin(m, SILVERY, TARNISH, .015, 5, q =>
        {
            const int N = 14; for (int k = 0; k < N; k++) { double[] P(int i, bool far) { double a = -1.95 + 3.9 * i / N, r = far ? .250 : .250 - .125 * Math.Cos(a * .80); return new[] { -.030 + r * Math.Cos(a) * (far ? 1 : .92), -.010 + r * Math.Sin(a) }; } Raised(q, .012, .042, SILVERY, P(k, false), P(k, true), P(k + 1, true), P(k + 1, false)); }
            foreach (var (x, z, r) in new[] { (-.120, .105, .070), (-.185, -.060, .052), (-.060, -.075, .044) }) Raised(q, .012, .044, SILVERY, MovedStar(x, z, r));
        });
        static double[][] MovedStar(double x, double z, double r) { var at = Star(5, r, r * .46); foreach (var p in at) { p[0] += x; p[1] += z; } return at; }
        static void CrownCoin(Sculpt m) => Coin(m, C(.50, .47, .42), C(.150, .130, .115), .020, 8, q =>
        {
            double[] c = C(.80, .58, .22); Raised(q, .012, .044, c, new[] { -.205, -.150 }, new[] { .205, -.150 }, new[] { .262, .150 }, new[] { .118, .045 }, new[] { 0, .225 }, new[] { -.118, .045 }, new[] { -.262, .150 }); Raised(q, .012, .058, Lit(c, 1.1), new[] { -.220, -.215 }, new[] { .220, -.215 }, new[] { .220, -.150 }, new[] { -.220, -.150 });
            foreach (var (x, z) in new[] { (-.262, .175), (0, .250), (.262, .175) }) Orb(q, C(x, .034, z), .034, .026, .034, y => Lit(c, 1.2), 10, 6); for (int k = -1; k <= 1; k++) Orb(q, C(.125 * k, .058, -.183), .024, .014, .024, y => k == 0 ? C(.55, .030, .040) : C(.05, .20, .42), 9, 5);
        });
        // the sun
        static void GoldCoin(Sculpt m) => Coin(m, OLDGOLD, GOLDDARK, .010, 11, q =>
        {
            Raised(q, .012, .034, OLDGOLD, Star(12, .310, .165)); Raised(q, .030, .052, Lit(OLDGOLD, 1.12), Disc(.150, 24));
            foreach (int s in new[] { -1, 1 }) Orb(q, C(.052 * s, .053, .030), .016, .008, .020, y => GOLDDARK, 8, 4); for (int k = -2; k <= 2; k++) Orb(q, C(.026 * k, .053, -.058 + .006 * k * k), .013, .007, .010, y => GOLDDARK, 7, 4);
        });

        // ---- shards

        static readonly double[] TERRACOTTA = { .50, .190, .085 }, SLIPDARK = { .125, .050, .030 }, SLIPPALE = { .82, .64, .42 };
        // a piece of a jug's wall, painted with bands and a wave; the break is light
        static void JugShard(Sculpt m) => Posed(m, C(0, .03, 0), C(0, 1, -.14), null, q =>
        {
            const int U = 40, V = 56; double Rim(double t) => .88 + .12 * Math.Sin(t * 7.1 + .6) * Math.Sin(t * 3.3 + 1.1);
            double[] At(double s, double t)
            {
                double x = (s * 2 - 1), y = t, side = x < 0 ? Rim(t) : Rim(t * .8 + 2.7), top = 1 - .16 * s - .06 * Math.Sin(s * 11 + .4), low = .10 + .09 * Math.Sin(s * 6.2 + 4.2) + .03 * Math.Sin(s * 17); double a = x * side * .72; y = low + (top - low) * t;
                double r = .60 + .10 * Math.Sin(Math.PI * y * .9); return C(r * Math.Sin(a), y * .92, r * Math.Cos(a) - .55);
            }
            Plate(q, U, V, At, (s, t) => .032, (s, t, up) =>
            {
                if (up == 0) return Lit(SLIPPALE, .86); if (up < 0) return Lit(TERRACOTTA, .62); double y = At(s, t)[1] / .92; if (y > .16 && y < .22 || y > .70 && y < .77) return SLIPDARK; if (y > .22 && y < .70) { double wave = .46 + .12 * Math.Sin(At(s, t)[0] * 13); return Math.Abs(y - wave) < .042 ? SLIPDARK : SLIPPALE; } return Lit(TERRACOTTA, .95 + .14 * Math.Sin(s * 5 + t * 3));
            });
        });
        // a glazed tile, white with a blue flower; a corner is broken off
        static void PaintedTile(Sculpt m) => Posed(m, C(0, .47, 0), C(.08, .26, 1), C(0, 1, 0), q =>
        {
            double[] white = C(.84, .85, .82), blue = C(.030, .115, .36), sky = C(.16, .40, .62), clay = C(.52, .27, .150); double e = .45; double[][] Body(double r) => new[] { new[] { -r, -r }, new[] { r, -r }, new[] { r, r * .52 }, new[] { r * .74, r * .66 }, new[] { r * .60, r }, new[] { -r, r } };
            Raised(q, -.075, .010, clay, Body(e)); Raised(q, .006, .030, white, Body(e * .985)); void Paint(double[] c, double lift, params double[][] at) { var top = new double[at.Length][]; for (int k = 0; k < at.Length; k++) top[k] = C(at[k][0], .031 + lift, at[k][1]); Inlay(q, C(0, 1, 0), c, 1, top); }
            for (int k = 0; k < 8; k++) { double a = Math.PI * k / 4, s = Math.Sin(a), c = Math.Cos(a), r = k % 2 == 0 ? .290 : .235, w = k % 2 == 0 ? .075 : .060; Paint(k % 2 == 0 ? blue : sky, .001 * (k % 2), new[] { s * .07, c * .07 }, new[] { s * r * .62 + c * w, c * r * .62 - s * w }, new[] { s * r, c * r }, new[] { s * r * .62 - c * w, c * r * .62 + s * w }); }
            Paint(C(.78, .46, .070), .003, Disc(.072, 16)); foreach (var (x, z) in new[] { (-1, -1), (1, -1), (-1, 1) }) { Paint(blue, 0, new[] { x * .425, z * .425 }, new[] { x * .425, z * .250 }, new[] { x * .330, z * .330 }, new[] { x * .250, z * .425 }); Paint(white, .001, Disc(.026, 9, x * .375, z * .375)); }
            foreach (int s in new[] { -1, 1 }) { Paint(blue, 0, new[] { -.235, s * .405 }, new[] { s > 0 ? .200 : .235, s * .405 }, new[] { s > 0 ? .200 : .235, s * .385 }, new[] { -.235, s * .385 }); Paint(blue, 0, new[] { s * .405, -.235 }, new[] { s * .405, s > 0 ? .180 : .235 }, new[] { s * .385, s > 0 ? .180 : .235 }, new[] { s * .385, -.235 }); }
        });
        // a clay whistle in the shape of a bird, white dots and red strokes on it
        static void ClayBird(Sculpt m)
        {
            double[] clay = C(.56, .245, .110), white = C(.88, .82, .70), red = C(.50, .055, .035); Turn(m, new[,] { { 0, 0 }, { .170, 0 }, { .170, 0 }, { .150, .05 }, { .115, .13 }, { .110, .22 } }, 20, (k, w) => Lit(clay, k < 3 ? .8 : .95)); Orb(m, C(0, .400, 0), .345, .245, .235, y => Lit(clay, 1.0 + .10 * y), 24, 15);
            Posed(m, C(-.22, .50, 0), C(-.42, 1, 0), null, q => Turn(q, new[,] { { .170, 0 }, { .118, .12 }, { .108, .20 } }, 18, (k, w) => clay)); Orb(m, C(-.310, .765, 0), .150, .140, .135, y => clay, 18, 11); Posed(m, C(-.430, .765, 0), C(-1, -.05, 0), null, q => Turn(q, new[,] { { .062, 0 }, { .040, .07 }, { 0, .15 } }, 10, (k, w) => red));
            for (int k = -1; k <= 1; k++) Orb(m, C(-.300 + .060 * k, .900 + (k == 0 ? .025 : 0), 0), .036, .046, .030, y => red, 9, 6); m.Stick(new[] { C(.26, .43, 0), C(.42, .52, 0), C(.56, .64, 0) }, new[] { .130, .094, .066 }, clay, t => 1, 12); Orb(m, C(.566, .646, 0), .058, .058, .062, y => SLIPDARK, 10, 6);
            Orb(m, C(-.352, .795, .118), .026, .026, .016, y => C(.02, .015, .012), 9, 6); void Dot(double x, double y, double r, double[] c) { double u = x / .345, v = (y - .400) / .245, d = Math.Sqrt(Math.Max(.02, 1 - u * u - v * v)); Posed(m, C(x, y, .235 * d), C(u / .345, v / .245, d / .235), null, q => Orb(q, C(0, 0, 0), r, .008, r, e => c, 9, 4)); }
            for (int k = 0; k < 9; k++) { double a = 2 * Math.PI * k / 9; Dot(.045 + .130 * Math.Cos(a), .405 + .115 * Math.Sin(a), .021, white); } Dot(.045, .405, .056, red); Dot(.045, .405, .026, white); for (int k = 0; k < 4; k++) Dot(-.205 - .012 * k, .300 + .062 * k, .018, white);
        }
        // a cup with two handles, whole
        static void WholeCup(Sculpt m)
        {
            Turn(m, new[,] { { 0, .02 }, { .185, .02 }, { .210, 0 }, { .235, 0 }, { .235, 0 }, { .230, .05 }, { .120, .10 }, { .115, .15 }, { .260, .22 }, { .385, .36 }, { .430, .52 }, { .425, .66 }, { .455, .76 }, { .455, .76 }, { .432, .775 }, { .400, .755 }, { .372, .64 }, { .375, .50 }, { .300, .34 }, { 0, .27 } }, 120, (k, w) =>
                k == 12 || k == 13 || k == 14 ? SLIPDARK : k > 14 ? Lit(TERRACOTTA, .70) : k == 10 ? ((int)Math.Floor(w / Math.PI * 12) % 2 == 0 ? SLIPDARK : SLIPPALE) : k == 11 || k == 9 ? SLIPPALE : k == 8 || k == 5 ? SLIPDARK : TERRACOTTA);
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.425 * s, .68, 0), C(.540 * s, .70, 0), C(.600 * s, .60, 0), C(.560 * s, .47, 0), C(.415 * s, .42, 0) }, Even(5, .034), SLIPDARK, t => 1.3, 9);
        }

        // ---- shells

        // a fan of ribs that opens upwards, hollow side away: ribs, how far it opens to each side, its colours by how far up and by the rib
        static void Fan(Sculpt m, int ribs, double open, double wide, double high, double deep, double back, Func<double, bool, double[]> paint)
        {
            int U = ribs * 4; Posed(m, C(0, .05, 0), C(0, 1, -.22), null, q =>
            {
                Plate(q, U, 12, (s, t) => { double x = s * 2 - 1, a = x * open, k = .045 + .955 * t, rib = .5 + .5 * Math.Cos(2 * Math.PI * ribs * s), edge = 1 + .030 * rib; return C(wide * Math.Sin(a) * k * edge, high * (.02 + .98 * k * (Math.Cos(a) * .5 + .5) * edge), deep * Math.Sin(Math.PI * Math.Min(1, .18 + .72 * (1 - t) + .10)) * (1 - .55 * x * x) + rib * .030 * Math.Min(1, t * 3)); }, (s, t) => .012,
                    (s, t, up) => up < 0 ? Lit(SLIPPALE, 1) : Lit(paint(t, Math.Cos(2 * Math.PI * ribs * s) > 0), .80 + .34 * (.5 + .5 * Math.Cos(2 * Math.PI * ribs * s))));
                if (back > 0) foreach (int e in new[] { -1, 1 }) Raised2(q, C(0, .005, deep * .35), new[] { C(0, .17, 0), C(back * .80 * e, .15, 0), C(back * e, .02, 0), C(0, 0, 0) }, .030, paint(.8, true));
            });
        }
        // a flat piece that faces +z, so thick, its corners about o
        static void Raised2(Sculpt m, double[] o, double[][] at, double thick, double[] c) { var front = new double[at.Length][]; var rear = new double[at.Length][]; for (int k = 0; k < at.Length; k++) { front[k] = C(o[0] + at[k][0], o[1] + at[k][1], o[2] + at[k][2] + thick / 2); rear[k] = C(front[k][0], front[k][1], front[k][2] - thick); } Inlay(m, C(0, .1, 1), c, 1, front); Inlay(m, C(0, 0, -1), c, .7, rear); for (int k = 0; k < at.Length; k++) { int j = (k + 1) % at.Length; var g = C(front[j][1] - front[k][1], front[k][0] - front[j][0], 0); int f = m.Corner(front[k], g, c, .9); m.Corner(front[j], g, c, .9); m.Corner(rear[j], g, c, .9); m.Corner(rear[k], g, c, .9); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); m.Face(f, f + 2, f + 1); m.Face(f, f + 3, f + 2); } }
        static void RibbedShell(Sculpt m) => Fan(m, 15, 1.72, .47, .84, .30, 0, (t, rib) => Mix(C(.88, .74, .52), C(.56, .260, .110), ((int)Math.Floor(t * 6.5) % 2 == 0 ? .60 : .12) + (rib ? 0 : .22)));
        static void SeaScallop(Sculpt m) => Fan(m, 9, 1.36, .52, .90, .20, .20, (t, rib) => Mix(C(.90, .30, .175), C(.96, .72, .56), t < .25 ? .15 : ((int)Math.Floor(t * 5) % 2 == 0 ? .50 : .05) + (rib ? .12 : 0)));
        // a tall spiral with a pale mouth
        static void CoiledShell(Sculpt m) => Posed(m, C(.02, .10, 0), C(.30, 1, 0), null, q =>
        {
            double[] sand = C(.84, .62, .38), brown = C(.44, .190, .080); Coil(q, 150, 14, t => { double g = Math.Exp(2.6 * (t - 1)); return new[] { t * 6.2832 * 6 + 1.0, .165 * g, .172 * g, .19 + .84 * (1 - g) }; }, (a, far, along) => C(far * Math.Cos(a), along, far * Math.Sin(a)), 1.05, (t, w) => Lit(Math.Cos(w * 2 + 1.2) > .55 || Math.Sin(t * 95) > .72 ? brown : sand, .88 + .24 * Math.Sin(w)));
            Posed(q, C(.225 * Math.Cos(1.0), .185, .225 * Math.Sin(1.0)), C(Math.Cos(1.0), -.12, Math.Sin(1.0)), C(0, 1, 0), v => Turn(v, new[,] { { .165, -.02 }, { .185, .05 }, { .160, .075 }, { .110, .050 }, { 0, .010 } }, 20, (k, w) => k < 3 ? C(.94, .80, .62) : C(.80, .36, .24), null, 1.25));
        });
        // an open oyster with its pearl
        static void Pearl(Sculpt m)
        {
            double[] outer = C(.23, .215, .225), nacre = C(.80, .82, .86), rose = C(.86, .72, .78); Func<double, double, double> wavy = (a, r) => 1 + .05 * Math.Sin(a * 5 + 1) + .03 * Math.Sin(a * 11);
            void Half(double[] o, double[] up, double[] front) => Posed(m, o, up, front, q => Turn(q, new[,] { { 0, -.150 }, { .250, -.120 }, { .430, -.020 }, { .490, .065 }, { .490, .065 }, { .455, .070 }, { .390, .010 }, { .220, -.062 }, { 0, -.085 } }, 34, (k, w) => k < 5 ? Lit(outer, k % 2 == 0 ? .85 : 1.35) : k == 5 ? Lit(outer, 1.7) : Mix(nacre, rose, .5 + .5 * Math.Sin(w * 2 + k)), (k, w) => k > 0 && k < 8 ? wavy(w, k) : 1, .86));
            Half(C(0, .165, .10), C(0, 1, .10), C(0, 0, 1)); Half(C(0, .560, -.290), C(0, .36, 1), C(0, 1, 0)); Orb(m, C(0, .240, .150), .150, .150, .150, y => Mix(C(.84, .80, .80), C(1, 1, 1), .5 + .5 * y), 24, 16); Orb(m, C(-.056, .318, .262), .030, .030, .018, y => C(1, 1, 1), 9, 6); foreach (int s in new[] { -1, 1 }) Orb(m, C(.200 * s, .165, -.205), .070, .050, .050, y => outer, 9, 6);
        }

        // ---- feathers

        // a feather stuck into the ground at a lean: its vane of single barbs, some of them parted, about a bent shaft; paint(how far up, how far out, which side)
        static void Plume(Sculpt m, double high, double bend, double left, double right, double from, double blunt, double[] shaft, Func<double, double, int, double[]> paint, int seed)
        {
            double[] At(double t) => C(-.10 + .30 * t + bend * t * t, .02 + high * t, 0); double[] Dir(double t) => Sculpt.Unit(Sculpt.Less(At(t + .01), At(t - .01))); var line = new double[12][]; var wide = new double[12]; for (int k = 0; k < 12; k++) { double t = k / 11.0 * .97; line[k] = Plus(At(t), C(0, 0, 1), .012); wide[k] = .017 * (1 - .82 * t); } m.Stick(line, wide, shaft, t => 1, 7);
            const int N = 46, E = 6; foreach (int s in new[] { -1, 1 })
            {
                double part = 0; int first = -1; for (int k = 0; k <= N; k++)
                {
                    double t = k / (double)N, u = from + (.985 - from) * t; if (Sculpt.Dice(k, seed + s) > .90 && k > 3 && k < N - 5) part += .022; part *= .82; var d = Dir(u); var o = C(d[1] * s, -d[0] * s, 0); double grow = Math.Min(1, Math.Pow(t / .16 + .03, .65)), end = t < .62 ? 1 : Math.Pow(Math.Max(0, 1 - Math.Pow((t - .62) / .38, 2 + 2 * blunt)), .5), w = (s < 0 ? left : right) * grow * end * (1 - .05 * Sculpt.Dice(k, seed + 7 * s)), sweep = (.62 + .35 * t) * (1 - .92 * t * t * t);
                    int row = m.Count; for (int side = 0; side < 2; side++) for (int e = 0; e <= E; e++) { double q = e / (double)E; var p = Plus(Plus(At(u), o, w * q), d, w * q * sweep - part * q); p[2] = .050 * Math.Sin(Math.PI * .5 * q) * -1 + (side == 0 ? .003 : -.003); m.Corner(p, C(o[0] * (side == 0 ? .35 : -.35), .12, side == 0 ? 1 : -1), paint(u, q, s), .90 + .20 * Sculpt.Dice(k, seed)); }
                    if (first >= 0) for (int side = 0; side < 2; side++) for (int e = 0; e < E; e++) { int a = first + side * (E + 1) + e, b = row + side * (E + 1) + e; m.Face(a, a + 1, b); m.Face(a + 1, b + 1, b); } first = row;
                }
            }
            for (int k = 0; k < 9; k++) { double t = from * (.55 + .45 * k / 9), s = k % 2 * 2 - 1; var p = At(t); m.Stick(new[] { p, Plus(p, C(s * .07, .03, .01 * (k % 3)), 1), Plus(p, C(s * .11, .085, .02 * (k % 3)), 1) }, new[] { .008, .006, .003 }, C(.70, .68, .64), v => 1, 4); }
        }
        static void JayFeather(Sculpt m) => Plume(m, .98, .12, .150, .125, .20, .8, C(.10, .085, .080), (t, q, s) => s < 0 ? (t > .86 ? C(.030, .032, .045) : (int)Math.Floor(t * 24 + q * 1.2) % 2 == 0 ? Mix(C(.030, .16, .55), C(.20, .48, .85), q) : (int)Math.Floor(t * 24 + q * 1.2) % 4 == 1 ? C(.018, .030, .085) : C(.42, .66, .90)) : t < .42 ? C(.80, .82, .84) : C(.030, .032, .045), 21);
        static void OwlFeather(Sculpt m) => Plume(m, .92, .18, .165, .150, .22, 1.5, C(.62, .46, .28), (t, q, s) => { double b = Math.Sin(t * 34 + q * 2.4); return b > .30 ? C(.150, .070, .030) : Mix(C(.62, .40, .19), C(.86, .74, .54), (1 - q) * .8); }, 23);
        static void HeronFeather(Sculpt m) => Plume(m, 1.12, .20, .085, .110, .16, .2, C(.13, .13, .15), (t, q, s) => Mix(Mix(C(.38, .44, .53), C(.66, .71, .77), s < 0 ? .7 : q * .5), C(.060, .070, .100), Ease(.62, .92, t)), 25);
        static void EmptyNest(Sculpt n) => Posed(n, C(0, .16, 0), C(-.08, 1, .62), null, m =>
        {
            StickNest(m, C(0, 0, 0), .52, .44, 78, .017, C(.30, .165, .070), C(.46, .29, .130), C(.52, .37, .180), 2951); double[] down = C(.86, .84, .78); foreach (var (x, y, z, a) in new[] { (.16, .19, .12, .5), (-.14, .20, .20, 2.4) }) Quill(m, new[] { C(x, y, z), C(x + .07 * Math.Cos(a), y + .05, z + .07 * Math.Sin(a)), C(x + .15 * Math.Cos(a), y + .06, z + .15 * Math.Sin(a)) }, C(-Math.Sin(a), .2, Math.Cos(a)), .030, u => down);
            foreach (var (a, h) in new[] { (.9, .30), (2.6, .36) }) for (int k = 0; k < 3; k++) BirchLeaf(m, C(.46 * Math.Cos(a) + .03 * k, h, .46 * Math.Sin(a)), C(Math.Cos(a + k - 1), .25, Math.Sin(a + k - 1)), C(0, 1, .2), .16, Lit(C(.42, .30, .07), .95 + .12 * k));
        });

        // ---- stones

        // a six-sided crystal: its foot, where it points, how thick, how long, how much of it is its point
        static void Crystal(Sculpt m, double[] foot, double[] way, double r, double high, double tip, Func<double, double[]> c, int seed) => Posed(m, foot, way, null, q =>
        {
            for (int k = 0; k < 6; k++)
            {
                double a = Math.PI * k / 3 + seed, b = a + Math.PI / 3, light = .70 + .62 * Sculpt.Dice(k, seed), neck = high * (1 - tip) * (.92 + .16 * Sculpt.Dice(k, seed + 1)), next = high * (1 - tip) * (.92 + .16 * Sculpt.Dice((k + 1) % 6, seed + 1)); var g = C(Math.Cos(a + Math.PI / 6), 0, Math.Sin(a + Math.PI / 6));
                int f = q.Corner(C(r * .92 * Math.Cos(a), 0, r * .92 * Math.Sin(a)), g, c(0), light); q.Corner(C(r * .92 * Math.Cos(b), 0, r * .92 * Math.Sin(b)), g, c(0), light); q.Corner(C(r * Math.Cos(b), next, r * Math.Sin(b)), g, c(.7), light); q.Corner(C(r * Math.Cos(a), neck, r * Math.Sin(a)), g, c(.7), light); q.Face(f, f + 1, f + 2); q.Face(f, f + 2, f + 3);
                var up = C(g[0], .75, g[2]); double shine = light * 1.18; f = q.Corner(C(r * Math.Cos(a), neck, r * Math.Sin(a)), up, c(.8), shine); q.Corner(C(r * Math.Cos(b), next, r * Math.Sin(b)), up, c(.8), shine); q.Corner(C(.10 * r, high, 0), up, c(1), shine * 1.1); q.Face(f, f + 1, f + 2);
            }
        });
        static void Quartz(Sculpt m)
        {
            Cobble(m, C(0, .070, 0), .40, .11, .28, C(.42, .39, .35), 4); double[] low = C(.56, .60, .62), high = C(.93, .97, 1); Func<double, double[]> c = t => Mix(low, high, t);
            Crystal(m, C(-.02, .08, 0), C(.06, 1, .02), .150, .92, .26, c, 1); Crystal(m, C(.20, .08, .03), C(.42, 1, .12), .105, .62, .30, c, 2); Crystal(m, C(-.22, .08, .03), C(-.46, 1, .10), .115, .68, .28, c, 3); Crystal(m, C(.06, .07, .17), C(.14, 1, .50), .085, .42, .32, c, 4); Crystal(m, C(-.12, .07, .18), C(-.22, 1, .66), .070, .32, .34, c, 5); Crystal(m, C(.32, .06, .06), C(.95, 1, .20), .060, .30, .34, c, 6); Crystal(m, C(-.34, .06, .05), C(-1, 1, .15), .058, .28, .34, c, 7);
        }
        // a stone cut through: bands about a hollow with small crystals
        static void Agate(Sculpt m) => Posed(m, C(0, .43, 0), C(.10, .22, 1), C(0, 1, 0), q =>
        {
            Func<double, double> edge = w => 1 + .070 * Math.Sin(w * 2 + .6) + .045 * Math.Sin(w * 3 + 2) + .025 * Math.Sin(w * 5); double[] rind = C(.20, .135, .100); Turn(q, new[,] { { 0, -.34 }, { .20, -.32 }, { .36, -.20 }, { .445, -.02 }, { .450, .02 } }, 48, (k, w) => Lit(rind, .80 + .5 * Sculpt.Dice(Math.Round(w * 4), k + 31)), (k, w) => edge(w), .88);
            double[][] band = { C(.34, .150, .080), C(.82, .66, .50), C(.62, .200, .075), C(.90, .80, .66), C(.74, .32, .110), C(.44, .110, .060), C(.92, .84, .74), C(.70, .27, .110), C(.86, .62, .42), C(.94, .90, .84) }; double[] at = { .450, .425, .405, .365, .345, .300, .265, .245, .205, .185, .150 };
            for (int k = 0; k < band.Length; k++) { int i = k; double keep(double w, double r) => 1 + (edge(w) - 1) * (r / .45) * 1.0 + .035 * Math.Sin(w * 4 + r * 9) * (1 - r / .45); Turn(q, new[,] { { at[i], .021 }, { at[i + 1], .021 } }, 48, (j, w) => Lit(band[i], .95 + .10 * Math.Sin(w * 2)), (j, w) => keep(w, at[i + j]), .88); }
            for (int k = 0; k < 30; k++) { double a = k * 2.39996, r = .135 * Math.Sqrt((k + .5) / 30); Crystal(q, C(r * Math.Cos(a), -.03, r * .88 * Math.Sin(a)), C(-r * Math.Cos(a) * 1.5, 1, -r * Math.Sin(a) * 1.5), .026, .070 - .02 * r, .55, t => Mix(C(.56, .52, .60), C(.95, .95, 1), t), 40 + k); }
        });
        // honey-coloured, light gathered at the far side, a small fly within
        static void Amber(Sculpt m)
        {
            int from = m.Count, first = m.Tri.Count; const int A = 30, U = 20; for (int u = 0; u <= U; u++) for (int k = 0; k < A; k++)
                {
                    double a = Math.PI * u / U, w = 2 * Math.PI * k / A; var d = C(Math.Sin(a) * Math.Cos(w), Math.Cos(a), Math.Sin(a) * Math.Sin(w)); double lump = 1 + .070 * Math.Sin(d[0] * 2.6 + 1) + .055 * Math.Sin(d[1] * 3.1 + d[2] * 2), glow = Math.Max(0, Rounding.Dot(d, Sculpt.Unit(C(.62, -.45, .55)))), shine = Math.Pow(Math.Max(0, Rounding.Dot(d, Sculpt.Unit(C(-.42, .62, .66)))), 26);
                    var c = Mix(Mix(C(.52, .165, .012), C(1, .56, .070), Math.Pow(glow, 1.4)), C(1, .97, .86), shine); m.Corner(C(d[0] * .50 * lump, .40 + d[1] * .40 * lump, d[2] * .34 * lump), d, c, 1.05);
                }
            for (int u = 0; u < U; u++) for (int k = 0; k < A; k++) { int a = from + u * A + k, b = from + u * A + (k + 1) % A; m.Face(a, b, a + A); m.Face(b, b + A, a + A); } m.Light(from, first);
            double[] dark = C(.075, .028, .010); Orb(m, C(.030, .400, .372), .062, .034, .020, y => dark, 10, 6); Orb(m, C(-.045, .412, .372), .028, .026, .018, y => dark, 8, 5); foreach (int s in new[] { -1, 1 }) { for (int k = 0; k < 3; k++) m.Stick(new[] { C(-.010 + .035 * k, .400 + .022 * s, .376), C(-.030 + .050 * k, .400 + .066 * s, .372), C(-.036 + .060 * k, .400 + .100 * s, .362) }, new[] { .006, .005, .003 }, dark, t => 1, 4); Orb(m, C(.090, .415 + .040 * s, .372), .062, .018, .008, y => C(.70, .42, .12), 9, 4); }
        }
        // half a geode full of violet points
        static void Amethyst(Sculpt m)
        {
            double[] rind = C(.165, .135, .125), low = C(.105, .022, .24), high = C(.60, .32, .86); Posed(m, C(0, .42, -.02), C(0, .30, 1), C(0, 1, 0), q =>
            {
                Func<double, double> edge = w => 1 + .055 * Math.Sin(w * 2 + 1) + .035 * Math.Sin(w * 5); Turn(q, new[,] { { 0, -.36 }, { .24, -.33 }, { .42, -.17 }, { .475, .03 }, { .475, .03 }, { .440, .05 }, { .405, .035 }, { .405, .035 }, { .330, -.10 }, { 0, -.20 } }, 36, (k, w) => k < 5 ? Lit(rind, .75 + .6 * Sculpt.Dice(Math.Round(w * 3.5), k + 61)) : k < 8 ? C(.62, .58, .62) : low, (k, w) => edge(w));
                for (int k = 0; k < 64; k++) { double t = (k + .5) / 64, a = k * 2.39996, r = .385 * Math.Sqrt(t), y = -.20 + .235 * Math.Pow(r / .385, 2.2), lean = 1.1 * r / .385; Crystal(q, C(r * Math.Cos(a), y, r * Math.Sin(a)), C(-lean * Math.Cos(a), 1, -lean * Math.Sin(a)), .042 + .016 * Sculpt.Dice(k, 71), .125 + .085 * Sculpt.Dice(k, 72), .50, e => Mix(low, high, e * e), 80 + k); }
            });
        }
    }
}
