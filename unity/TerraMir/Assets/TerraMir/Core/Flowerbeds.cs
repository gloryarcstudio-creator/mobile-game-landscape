// Step U1066: the flower bed of the catalogue. The page's was a green block in a brown one with seven balls on it. Now it is a frame of boards between turned posts, dark earth heaped in it, and what
// grows there in rings: a bush in the middle, tulips at the corners, ears of lavender or larkspur between them, low flowers along the boards. A village has many of them, so there are three plantings.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Flowerbeds
    {
        public const int KIND = Kerbs.BED, SORTS = 3;
        public static string Name(int sort) => sort == 0 ? "dec_10" : sort == 1 ? "dec_10b" : "dec_10c";
        public static int Sort(string type) { for (int k = 0; k < SORTS; k++) if (Name(k) == type) return k; return -1; }
        // which of them stands on a cell: neighbours differ
        public static int At(int cell, int wide) => (cell % wide + 2 * (cell / wide) + (int)(Sculpt.Dice(cell, 1066) * 1.6)) % SORTS;
    }

    public static partial class Herds
    {
        const double BEDHALF = .310, BEDTOP = .096;
        static double[] Bedcolour(int sort, int ring, int k)
        {
            double[] rose = C(.860, .105, .190), pink = C(.930, .330, .470), cream = C(1, .950, .840), sun = C(1, .760, .060), flame = C(.930, .260, .050), mauve = C(.400, .190, .720), sky = C(.130, .300, .820), white = C(1, 1, .980);
            return sort == 0 ? ring == 0 ? rose : ring == 1 ? (k % 2 == 0 ? sun : cream) : ring == 2 ? mauve : white : sort == 1 ? ring == 0 ? sun : ring == 1 ? (k % 2 == 0 ? pink : white) : ring == 2 ? sky : pink : ring == 0 ? cream : ring == 1 ? (k % 2 == 0 ? flame : pink) : ring == 2 ? mauve : sun;
        }

        internal static void Gardenbed(Sculpt m, int sort)
        {
            int seed = 6601 + 40 * sort; double In = BEDHALF - .034;
            // the frame: two boards lying one on the other on each side, and a post with a round head at each corner
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 2; k++)
            {
                double y = .024 + .048 * k, light = k == 0 ? .96 : 1.14; Lightboard(m, C(0, y, s * (BEDHALF - .016)), C(BEDHALF - .024, .0232, .0125), Lit(HONEYWOOD, light), seed + 3 * k + s); Lightboard(m, C(s * (BEDHALF - .016), y, 0), C(.0125, .0232, BEDHALF - .024), Lit(HONEYWOOD, light * .94), seed + 9 + 3 * k + s);
            }
            foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Ornaments.Put(m, q => Turn(q, new[,] { { .0230, 0 }, { .0230, .1060 }, { .0150, .1120 }, { .0215, .1260 }, { 0, .1420 } }, 7, (k, w) => Lit(PORCHWOOD, k < 2 ? .92 : 1.12)), C(a * (BEDHALF - .016), 0, b * (BEDHALF - .016)), 1);
            // the earth, heaped towards the middle, with clods
            const int N = 7; int from = m.Count; double Heap(double x, double z) { double u = Math.Max(Math.Abs(x), Math.Abs(z)) / In; return .078 + .030 * (1 - u * u); }
            for (int j = 0; j <= N; j++) for (int i = 0; i <= N; i++) { double x = In * (2.0 * i / N - 1), z = In * (2.0 * j / N - 1), d = Sculpt.Dice(i * 9 + j, seed); bool rim = i == 0 || j == 0 || i == N || j == N; m.Corner(C(x + (rim ? 0 : .02 * (d - .5)), Heap(x, z) + (rim ? 0 : .010 * (d - .5)), z), Sculpt.Unit(C(x * .5 + .5 * (d - .5), 1, z * .5 + .5 * (Sculpt.Dice(i * 9 + j, seed + 1) - .5))), POTEARTH, .9 + .7 * d); }
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { int a = from + j * (N + 1) + i; m.Face(a, a + N + 1, a + 1); m.Face(a + 1, a + N + 1, a + N + 2); }

            // leaves all over it, low and slanting outwards
            for (int k = 0; k < 170; k++)
            {
                double x = In * .93 * (2 * Sculpt.Dice(k, seed + 2) - 1), z = In * .93 * (2 * Sculpt.Dice(k, seed + 3) - 1), w = Math.Atan2(z, x) + 2.2 * (Sculpt.Dice(k, seed + 4) - .5), rise = .35 + .7 * Sculpt.Dice(k, seed + 5);
                Crowns.Blade(m, C(x, Heap(x, z) + .002, z), Sculpt.Unit(C(Math.Cos(w), rise, Math.Sin(w))), Sculpt.Unit(C(-.3 * Math.Cos(w), 1, -.3 * Math.Sin(w))), .056 + .030 * Sculpt.Dice(k, seed + 6), Mix(BOXLEAF, C(.260, .520, .090), Sculpt.Dice(k, seed + 7)), .80 + .35 * Sculpt.Dice(k, seed + 8));
            }
            // the bush in the middle
            double[] heart = C(0, .185, 0);
            for (int k = 0; k < 46; k++) { double y = 1 - 1.5 * (k + .5) / 46, a = k * 2.39996, r = Math.Sqrt(Math.Max(0, 1 - y * y)); var d = C(r * Math.Cos(a), y, r * Math.Sin(a)); Crowns.Blade(m, Plus(heart, C(d[0], d[1] * .8, d[2]), .062), Sculpt.Unit(C(d[0] + .5 * Math.Cos(a + 1.4), d[1] * .5 + .15, d[2] + .5 * Math.Sin(a + 1.4))), d, .050 + .016 * Sculpt.Dice(k, seed + 9), BOXLEAF, .78 + .22 * (y + 1) * .5 + .25 * Sculpt.Dice(k, seed + 10)); }
            m.Stick(new[] { C(0, .090, 0), C(.004, .150, 0), C(0, .200, 0) }, new[] { .0100, .0080, .0050 }, C(.130, .085, .040), t => 1, 5);
            for (int k = 0; k < 7; k++) { double y = k == 0 ? 1 : k < 4 ? .62 : .12, a = k * 2.0944 + (k < 4 ? .3 : 1.35), r = Math.Sqrt(1 - y * y); var d = C(r * Math.Cos(a), y, r * Math.Sin(a)); Bedrose(m, Plus(heart, C(d[0], d[1] * .85, d[2]), .088), Sculpt.Unit(C(d[0], d[1] + .35, d[2])), .0330 + .006 * Sculpt.Dice(k, seed + 11), Lit(Bedcolour(sort, 0, k), .92 + .14 * Sculpt.Dice(k, seed + 12)), k); }

            // tulips at the corners
            int tulip = 0; foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) for (int k = 0; k < 3; k++, tulip++)
            {
                double w = 2.0944 * k + a + .6 * b, x = a * .196 + .040 * Math.Cos(w), z = b * .196 + .040 * Math.Sin(w), high = .115 + .035 * Sculpt.Dice(tulip, seed + 13), lx = .020 * a + .012 * Math.Cos(w), lz = .020 * b + .012 * Math.Sin(w), y = Heap(x, z);
                m.Stick(new[] { C(x, y, z), C(x + lx * .4, y + high * .55, z + lz * .4), C(x + lx, y + high, z + lz) }, new[] { .0042, .0036, .0034 }, C(.220, .450, .110), t => .8 + .2 * t, 3);
                foreach (int s in new[] { -1, 1 }) Crowns.Blade(m, C(x, y + .010, z), Sculpt.Unit(C(.45 * Math.Cos(w + 1.3 * s), 1, .45 * Math.Sin(w + 1.3 * s))), Sculpt.Unit(C(Math.Cos(w + 1.3 * s), .5, Math.Sin(w + 1.3 * s))), high * .92, C(.150, .400, .150), .95 + .1 * s);
                Tulipcup(m, C(x + lx, y + high - .004, z + lz), Sculpt.Unit(C(lx * 4, 1, lz * 4)), .0215, Lit(Bedcolour(sort, 1, a * b > 0 ? 0 : 1), .94 + .12 * Sculpt.Dice(tulip, seed + 14)), w);
            }
            // ears between them
            int ear = 0; for (int s = 0; s < 4; s++) for (int k = -1; k <= 1; k++, ear++)
            {
                double a = s * Math.PI / 2, across = .046 * k, far = .176 + .016 * (k == 0 ? 1 : 0), x = Math.Cos(a) * far - Math.Sin(a) * across, z = Math.Sin(a) * far + Math.Cos(a) * across, y = Heap(x, z), lean = .10 + .10 * Sculpt.Dice(ear, seed + 15); var d = Sculpt.Unit(C(Math.Cos(a) * lean - Math.Sin(a) * .16 * k, 1, Math.Sin(a) * lean + Math.Cos(a) * .16 * k)); double high = .085 + .030 * Sculpt.Dice(ear, seed + 16);
                m.Stick(new[] { C(x, y, z), Plus(C(x, y, z), d, high) }, new[] { .0030, .0026 }, C(.180, .360, .130), t => .8 + .2 * t, 3); Bedear(m, Plus(C(x, y, z), d, high - .006), d, Bedcolour(sort, 2, 0));
            }
            // and low ones along the boards
            for (int k = 0; k < 16; k++)
            {
                double u = -.150 + .100 * (k % 4) + .020 * (Sculpt.Dice(k, seed + 17) - .5), e = In - .020 - .012 * (k % 2); int s = k / 4; double x = s == 0 ? u : s == 1 ? -u : s == 2 ? e : -e, z = s == 0 ? e : s == 1 ? -e : s == 2 ? -u : u; var g = Sculpt.Unit(C(x * 1.6, .8, z * 1.6));
                Shrubs.Bloom(m, C(x, Heap(x, z) + .030 + .010 * Sculpt.Dice(k, seed + 18), z), g, .0235 + .004 * Sculpt.Dice(k, seed + 19), 6, Bedcolour(sort, 3, k), C(.930, .580, .060), .25, k * 1.3);
            }
        }
        // the same flowers heaped in a tub, a barrow or a vase: o the middle of the earth, rx, rz how far they reach, high how high the heap is. None is blue: that is the paint of the barrow and the vase (Core/Dyes)
        internal static void Nosegay(Sculpt m, double[] o, double rx, double rz, double high, int sort, int seed)
        {
            double r = Math.Min(rx, rz); double[] On(double[] d, double k) => C(o[0] + d[0] * rx * k, o[1] + d[1] * high * k, o[2] + d[2] * rz * k); double[] Way(double y, double a) { double s = Math.Sqrt(Math.Max(0, 1 - y * y)); return C(s * Math.Cos(a), y, s * Math.Sin(a)); }
            for (int k = 0; k < 84; k++)
            {
                bool over = k % 7 == 0; double a = k * 2.39996, y = over ? .06 : 1 - .96 * (k + .5) / 84; var d = Way(y, a); var way = over ? C(d[0], -.50, d[2]) : C(d[0] + .6 * Math.Cos(a + 1.5), .25 + .4 * Sculpt.Dice(k, seed), d[2] + .6 * Math.Sin(a + 1.5));      // some hang over the rim
                Crowns.Blade(m, On(d, over ? .98 : .60 + .22 * Sculpt.Dice(k, seed + 1)), Sculpt.Unit(way), Sculpt.Unit(C(d[0], d[1] + .3, d[2])), .046 + .026 * Sculpt.Dice(k, seed + 2), Mix(BOXLEAF, C(.260, .520, .090), Sculpt.Dice(k, seed + 3)), .72 + .30 * d[1] + .20 * Sculpt.Dice(k, seed + 4));
            }
            for (int k = 0; k < 6; k++) { var d = Way(k == 0 ? .98 : .62 + .10 * Sculpt.Dice(k, seed + 5), k * 1.2566 + .4); Bedrose(m, On(d, .94), Sculpt.Unit(C(d[0], d[1] + .3, d[2])), .0310 + .006 * Sculpt.Dice(k, seed + 6), Lit(Bedcolour(sort, 0, k), .92 + .14 * Sculpt.Dice(k, seed + 7)), k); }
            for (int k = 0; k < 11; k++) { var d = Way(.20 + .16 * Sculpt.Dice(k, seed + 8), k * .5712 + .1); Shrubs.Bloom(m, On(d, 1), Sculpt.Unit(C(d[0], d[1] + .35, d[2])), .0230 + .005 * Sculpt.Dice(k, seed + 9), 6, Bedcolour(sort, k % 3 == 0 ? 1 : 3, 0), C(.930, .580, .060), .25, k * 1.3); }
            for (int k = 0; k < 6; k++)
            {
                double a = k * 1.0472 + .9; var foot = On(Way(.55, a), .70); var d = Sculpt.Unit(C(.42 * Math.Cos(a), 1, .42 * Math.Sin(a))); double l = high * (.42 + .22 * Sculpt.Dice(k, seed + 10));
                m.Stick(new[] { foot, Plus(foot, d, l) }, new[] { .0030, .0026 }, C(.180, .360, .130), t => .8 + .2 * t, 3); Bedear(m, Plus(foot, d, l - .006), d, C(.420, .190, .720));
            }
        }
        static void Bedear(Sculpt m, double[] at, double[] d, double[] c) => Posed(m, at, d, null, q => Turn(q, new[,] { { .0050, 0 }, { .0150, .0120 }, { .0085, .0230 }, { .0130, .0360 }, { .0070, .0460 }, { .0085, .0560 }, { 0, .0700 } }, 4, (r, w) => Lit(c, (r % 2 == 1 ? 1.12 : .66) * (.9 + .02 * r))));

        // a cask without its lid, full of earth (dec_31); the box of the flower barrow (dec_55), in the boards' old colour, by which it is painted
        internal static void Flowertub(Sculpt m)
        {
            Garrison.Cask(m, 0, 0, 0, .160, .325, 6731); Turn(m, new[,] { { .1300, .3240 }, { .1080, .3420 }, { .0560, .3540 }, { 0, .3560 } }, 14, (k, w) => Lit(POTEARTH, .9 + .6 * Sculpt.Dice(k * 17 + Math.Round(w * 5), 6733))); Nosegay(m, C(0, .3300, 0), .150, .150, .125, 1, 6741);
        }
        internal static void Barrowbox(Sculpt m)
        {
            double[] c = C(.160, .262, .337); double x = .150, z = .124;
            for (int k = 0; k < 2; k++) { double y = .1400 + .0580 * k, light = k == 0 ? .92 : 1.12; foreach (int s in new[] { -1, 1 }) { Lightboard(m, C(0, y, s * (z - .009)), C(x, .0280, .0090), Lit(c, light), 6761 + 4 * k + s); Lightboard(m, C(s * (x - .009), y, 0), C(.0090, .0280, z - .018), Lit(c, light * .92), 6771 + 4 * k + s); } }
            foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Lightboard(m, C(a * (x - .020), .1690, b * (z + .004)), C(.0130, .0600, .0050), Lit(c, 1.25), 6781 + a + 2 * b); Lightboard(m, C(0, .1160, 0), C(x - .012, .0060, z - .012), Lit(c, .7), 6791);
            Inlay(m, C(0, 1, 0), POTEARTH, 1, new[] { C(-x + .016, .2080, -z + .016), C(-x + .016, .2080, z - .016), C(x - .016, .2080, z - .016), C(x - .016, .2080, -z + .016) }); Nosegay(m, C(0, .2060, 0), .128, .102, .105, 0, 6801);
        }
        // a rose: petals in three rings about a bud
        static void Bedrose(Sculpt m, double[] at, double[] d, double r, double[] c, int own)
        {
            Shrubs.Bloom(m, at, d, r, 6, Lit(c, 1.04), Lit(c, .62), .30, own * .7); Shrubs.Bloom(m, Plus(at, d, r * .16), d, r * .70, 5, c, Lit(c, .55), .70, own * .7 + .5);
            Posed(m, Plus(at, d, r * .12), d, null, q => Turn(q, new[,] { { r * .32, r * .04 }, { r * .27, r * .46 }, { 0, r * .36 } }, 6, (k, w) => Lit(c, k == 0 ? .84 : k == 1 ? 1.12 : .50)));
        }
        // a tulip's cup: six petals close together, their tips standing out
        static void Tulipcup(Sculpt m, double[] at, double[] d, double r, double[] c, double turn) => Posed(m, at, d, C(Math.Cos(turn), 0, Math.Sin(turn)), q =>
        {
            Turn(q, new[,] { { r * .30, 0 }, { r, r * .80 }, { r * .92, r * 1.70 } }, 6, (k, w) => Lit(c, k < 1 ? .88 : k == 1 ? 1.04 : 1.12)); Turn(q, new[,] { { r * .92, r * 1.70 }, { 0, r * .60 } }, 6, (k, w) => Lit(c, k == 0 ? .90 : .34));
            for (int k = 0; k < 6; k++) { double a = Math.PI / 3 * k, b = a + Math.PI / 3, h = (a + b) / 2; double[] p = C(r * .92 * Math.Sin(a), r * 1.70, r * .92 * Math.Cos(a)), e = C(r * .92 * Math.Sin(b), r * 1.70, r * .92 * Math.Cos(b)), t = C(r * .86 * Math.Sin(h), r * 2.28, r * .86 * Math.Cos(h)), g = Sculpt.Unit(C(Math.Sin(h), .35, Math.Cos(h))); int f = q.Corner(p, g, c, 1.08); q.Corner(e, g, c, 1.08); q.Corner(t, g, c, 1.22); q.Face(f, f + 1, f + 2); q.Face(f, f + 2, f + 1); }
        });
    }
}
