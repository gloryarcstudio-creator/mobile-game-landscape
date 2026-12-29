// Step U1095: twenty small things of the residents' scenes that were still the page's boxes, disks and prisms: what the dyer hangs up, the sawhorse, the threshers' canvas and grain, the wild bees' hole, the rope of the
// tug of war, the conjuror's scarves, the herbalist's flowers, the jugglers' balls and more. Each as large as before and where it was; what the scene colours is white here, its darker places too.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] CHALK = { 1, 1, 1 }, HEMP = { .56, .37, .15 };
        static double[][] Strung(int n, Func<double, double[]> at) { var way = new double[n + 1][]; for (int k = 0; k <= n; k++) way[k] = at(k / (double)n); return way; }
        static double[] Swelling(int n, Func<double, double> r) { var a = new double[n + 1]; for (int k = 0; k <= n; k++) a[k] = r(k / (double)n); return a; }

        // two pairs of crossed poles, lashed where they cross, and the poles that hold them together; the log lies in the forks
        static void Sawhorse(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 })
            {
                foreach (int t in new[] { -1, 1 }) { double x = s * .1200 + t * .0075; Timber(m, C(x, -.0120, -.0930 * t), C(x, .2890, .0915 * t), .0122, .0104, 3301 + s * 7 + t); }
                for (int k = 0; k < 4; k++) { double y = .1285 + .0075 * k, x = s * .1200; m.Stick(Strung(10, t => { double w = 2 * Math.PI * t; return C(x + .0225 * Math.Cos(w), y + .0035 * Math.Sin(w * 2 + k), .0150 * Math.Sin(w)); }), Even(11, .0033), HEMP, t => .75 + .35 * Sculpt.Dice((int)(t * 9) + k, 3307), 5); }
                m.Stick(new[] { C(s * .1430, .1500, .0060), C(s * .1500, .1330, .0120), C(s * .1470, .1080, .0135) }, new[] { .0030, .0028, .0022 }, HEMP, t => 1, 5);      // the end of the cord
                Timber(m, C(-.1480, .0700, s * .0660), C(.1480, .0700, s * .0660), .0100, .0092, 3311 + s, (t, w) => Lit(C(.40, .25, .115), .9 + .2 * Sculpt.Dice((int)(w * 3) + (int)(t * 6), 3313)));
            }
            for (int k = 0; k < 14; k++) { double a = k * 2.39996, r = .1050 * Math.Sqrt((k + .5) / 14); Orb(m, C(r * Math.Cos(a) * 1.2, .0015, r * Math.Sin(a) * .8), .0060, .0022, .0046, y => Lit(C(.74, .53, .27), .85 + .2 * Sculpt.Dice(k, 3317)), 5, 3); }      // sawdust
        }

        // a canvas on the grass: hems, a patch that was sewn on, corners that turned up, straw left on it
        static void Threshcloth(Sculpt m)
        {
            double[] linen = C(.66, .58, .39), hem = C(.50, .42, .25); double Up(double u, double v) => .0045 + .0022 * Math.Sin(u * 9 + v * 4) * Math.Sin(v * 7 - u * 3 + 1) + .0110 * Math.Pow(Math.Abs(u * v), 9);
            Plate(m, 26, 18, (s, t) => { double u = 2 * s - 1, v = 2 * t - 1; return C(.2790 * u * (1 - .018 * Math.Sin(v * 5 + 1) * u * u), Up(u, v), .1990 * v * (1 - .022 * Math.Sin(u * 6) * v * v)); }, (s, t) => .0012,
                (s, t, up) => { double v = Math.Abs(2 * t - 1), u = Math.Abs(2 * s - 1); return v > .89 || u > .95 ? hem : Lit(linen, .93 + .10 * Sculpt.Dice((int)(s * 26) * 31 + (int)(t * 18), 3331) + (v > .72 && v < .79 ? -.28 : 0)); });
            Plate(m, 4, 4, (s, t) => { double x = .1560 + .0620 * s, z = -.1300 + .0540 * t; return C(x, Up(x / .279, z / .199) + .0022, z); }, (s, t) => .0008, (s, t, up) => Lit(C(.48, .32, .20), s < .1 || s > .9 || t < .1 || t > .9 ? .72 : 1));
            for (int k = 0; k < 34; k++) { double x = .52 * (Sculpt.Dice(k, 3337) - .5), z = .36 * (Sculpt.Dice(k, 3341) - .5), a = k * 1.7, l = .0120 + .0100 * Sculpt.Dice(k, 3343), y = Up(x / .279, z / .199) + .0022; m.Stick(new[] { C(x - l * Math.Cos(a), y, z - l * Math.Sin(a)), C(x + l * Math.Cos(a), y + .0012, z + l * Math.Sin(a)) }, new[] { .0011, .0009 }, C(.80, .58, .19), t => .85 + .3 * Sculpt.Dice(k, 3347), 4); }
        }

        // grain poured out in a heap; it is made of grains where one can see them
        static void Grainheap(Sculpt m)
        {
            double[] gold = C(.66, .385, .062); double R(double t, double w) => 1 + .050 * Math.Sin(w * 3 + t * 5) + .030 * Math.Sin(w * 7 - 2); double[,] row = { { .0820, 0 }, { .0700, .0090 }, { .0540, .0215 }, { .0370, .0355 }, { .0200, .0480 }, { .0080, .0545 }, { 0, .0560 } };
            Turn(m, row, 26, (k, w) => Lit(gold, .66 + .22 * Sculpt.Dice(k * 26 + (int)Math.Round(w * 26 / (2 * Math.PI)), 3361)), (k, w) => R(k, w));
            for (int k = 0; k < 120; k++)
            {
                double t = Math.Sqrt((k + .5) / 120) * 6, w = k * 2.39996; int a = Math.Min(5, (int)(6 - t)); double q = 6 - t - a, r = (row[a, 0] + (row[a + 1, 0] - row[a, 0]) * q) * R(a + q, w), y = row[a, 1] + (row[a + 1, 1] - row[a, 1]) * q, tone = .85 + .45 * Sculpt.Dice(k, 3367);
                double b = k * 1.3; Posed(m, C(r * Math.Cos(w), y + .0010, r * Math.Sin(w)), C(Math.Cos(b), .25, Math.Sin(b)), null, p => Orb(p, C(0, 0, 0), .0021, .0044, .0021, z => Lit(gold, z > .6 ? tone * 1.25 : tone), 4, 3));
            }
        }

        // where the wild bees go in: a knot hole with a swollen lip, combs behind it, honey run down over the lip, bees on the edge. It looks to +z
        static void Beehole(Sculpt m)
        {
            double[] lip = C(.215, .118, .056); double Rx(double w) => .0205 * (1 + .07 * Math.Sin(w * 3 + 1)); double Ry(double w) => .0440 * (1 + .05 * Math.Sin(w * 2 + .6)); double[] On(double w, double k, double z) => C(k * Rx(w) * Math.Cos(w), k * Ry(w) * Math.Sin(w), z);
            const int N = 26; int from = m.Count; m.Corner(C(0, .0100, -.0060), C(0, 0, 1), C(.010, .006, .003)); for (int k = 0; k < N; k++) m.Corner(On(2 * Math.PI * k / N, 1.02, -.0030), C(0, 0, 1), C(.030, .016, .008)); for (int k = 0; k < N; k++) m.Face(from, from + 1 + k, from + 1 + (k + 1) % N);
            m.Stick(Strung(N, t => On(2 * Math.PI * t, 1.10, .0008)), Swelling(N, t => .0062 + .0014 * Math.Sin(t * 2 * Math.PI * 4 + 1)), lip, t => .82 + .40 * Sculpt.Dice((int)(t * N) % N, 3371), 7);
            Comb(m, C(-.0010, -.0190, .0002), .0290, .0330, .0050, 6, 3373); Comb(m, C(.0045, .0120, -.0012), .0200, .0220, .0040, 4, 3375);
            double[] honey = C(.86, .40, .030); m.Stick(new[] { C(.0050, -.0330, .0036), C(.0062, -.0440, .0080), C(.0060, -.0510, .0074) }, new[] { .0036, .0030, .0034 }, honey, t => 1 + .3 * t, 6); m.Stick(new[] { C(-.0070, -.0320, .0036), C(-.0078, -.0425, .0078) }, new[] { .0030, .0026 }, honey, t => 1.1, 6);
            foreach (var b in new[] { new[] { .0195, .0260, .0088, .6 }, new[] { -.0205, -.0050, .0088, 2.1 }, new[] { .0020, .0440, .0090, -.4 }, new[] { -.0030, -.0060, .0040, 1.2 } }) Posed(m, C(b[0], b[1], b[2]), C(Math.Cos(b[3]), Math.Sin(b[3]), .1), C(0, 0, 1), q => { Orb(q, C(0, 0, 0), .0019, .0042, .0019, y => y > -.2 && y < .1 || y < -.6 ? C(.030, .020, .012) : C(.62, .33, .040), 6, 6); foreach (int s in new[] { -1, 1 }) Orb(q, C(.0022 * s, -.0010, .0016), .0013, .0030, .0003, y => C(.62, .66, .68), 5, 3); });
        }

        // honey in the tub, pieces of comb in it
        static void Honeytop(Sculpt m)
        {
            Pool(m, .0355, 0, C(.80, .37, .030)); foreach (var b in new[] { new[] { .0120, .0060, .3, .0250 }, new[] { -.0140, .0110, 1.4, .0220 }, new[] { -.0050, -.0170, 2.5, .0240 } }) Posed(m, C(b[0], .0010, b[1]), C(Math.Cos(b[2]), .06, Math.Sin(b[2])), C(0, 1, 0), q => Comb(q, C(0, 0, 0), b[3], b[3] * .72, .0060, 5, 3391 + (int)(b[2] * 10)));
        }

        // a dyed cloth over a pole, one unit long: the scene says how long it is. Its folds grow downwards, its back hangs shorter
        static void Dyedcloth(Sculpt m)
        {
            double Fold(double u, double t, double from) => .0085 * (.25 + .75 * t) * (Math.Sin(u * 6.5 + from) + .4 * Math.Sin(u * 14 + from * 3 + t * 2)); double Tone(double u, double t, double from) => .88 + .11 * Math.Sin(u * 6.5 + from) - .05 * t;
            Plate(m, 18, 10, (s, t) => { double u = 2 * s - 1; return C(.0985 * u * (1 - .05 * t * (1 - t)), -t + .012 * u * u * t, .0065 + Fold(u, t, .6)); }, (s, t) => .0011, (s, t, up) => Lit(CHALK, t > .94 ? .66 : Tone(2 * s - 1, t, .6)));
            Plate(m, 14, 6, (s, t) => { double u = 2 * s - 1; return C(.0955 * u, -.62 * t, -.0065 + Fold(u, t * .6, 2.2)); }, (s, t) => .0011, (s, t, up) => Lit(CHALK, .84 * Tone(2 * s - 1, t, 2.2)));
            Plate(m, 14, 3, (s, t) => { double u = 2 * s - 1, a = Math.PI * t; return C(.0970 * u, .010 * Math.Sin(a), .0065 * Math.Cos(a)); }, (s, t) => .0011, (s, t, up) => CHALK);      // over the pole
        }
        // the cloth under the dye: what stands out of it
        static void Dunked(Sculpt m)
        {
            const int N = 8; var row = new double[N + 1, 2]; for (int k = 0; k <= N; k++) { double a = Math.PI * k / N; row[k, 0] = Math.Sin(a) * .93; row[k, 1] = -Math.Cos(a) * .97; }
            Turn(m, row, 26, (k, w) => Lit(CHALK, .80 + .20 * Math.Sin(w * 5 + k * 1.3)), (k, w) => 1 + .075 * Math.Sin(w * 5 + k * 1.3) + .045 * Math.Sin(w * 9 - k * .8));
        }
        // the dye in its vat: a skin that is drawn into rings, froth at the rim
        static void Dyebath(Sculpt m)
        {
            Turn(m, new[,] { { .0775, .0010 }, { .0700, 0 }, { .0560, .0006 }, { .0400, 0 }, { .0240, .0005 }, { 0, .0001 } }, 26, (k, w) => Lit(CHALK, k == 0 ? 1 : .74 + .20 * Math.Abs(Math.Sin(w * 1.5 + k * 1.1))));
            for (int k = 0; k < 24; k++) { double a = k * .83 + (k % 3), r = .0715 - .0075 * (k % 3) * Sculpt.Dice(k, 3405); Orb(m, C(r * Math.Cos(a), .0008, r * Math.Sin(a)), .0036 + .0022 * Sculpt.Dice(k, 3407), .0018, .0040, y => CHALK, 6, 3); }
        }

        // a wet cloth held in a hand: gathered in the middle, its corners hang
        static void Washrag(Sculpt m)
        {
            double[] cloth = C(.84, .72, .43), stripe = C(.62, .20, .12); foreach (int side in new[] { -1, 1 }) Plate(m, 10, 9, (s, t) => { double u = 2 * s - 1, v = 2 * t - 1, in1 = .55 + .45 * v * v; return C(.0290 * u * in1 + .0030 * side * (1 - t), -.0225 * v - .0040 * u * u, side * .0028 + .0034 * Math.Sin(u * 7 + side * 1.4 + v)); }, (s, t) => .0009, (s, t, up) => t > .78 && t < .90 ? stripe : Lit(cloth, .86 + .16 * Math.Cos(s * 14 + side)));
        }

        // the rope of the tug of war and the band that marks its middle; the scene lays the band .012 under the rope
        static void Tugrope(Sculpt m) => Rope(m, Strung(96, t => C(t - .5, 0, 0)), .0118, C(.60, .41, .18), 34);
        static void Tugribbon(Sculpt m)
        {
            double[] red = C(.687, .033, .042); foreach (double x in new[] { -.0085, -.0028, .0030, .0088 }) m.Stick(Strung(12, t => C(x + .0014 * Math.Sin(t * 6.28), .0120 + .0140 * Math.Cos(2 * Math.PI * t), .0145 * Math.Sin(2 * Math.PI * t))), Even(13, .0034), red, t => .85 + .3 * Math.Abs(Math.Sin(t * 6.28)), 5);
            foreach (int s in new[] { -1, 1 }) Plate(m, 4, 9, (u, t) => { double v = 2 * u - 1; return C(.0060 * s + .0020 * Math.Sin(t * 5 + s), -.0040 - .0640 * t + .0090 * t * t * Math.Abs(v) * 1.2, .0110 * s + v * (.0065 + .0030 * t) + .0040 * Math.Sin(t * 6 + s)); }, (u, t) => .0008, (u, t, up) => Lit(red, .86 + .24 * Math.Cos(t * 6 + s * 1.2)));
            Orb(m, C(0, -.0030, .0060), .0070, .0062, .0075, y => Lit(red, 1.05), 8, 6);
        }
        // the middle of the field: chalk strewn on the grass by hand
        static void Chalkline(Sculpt m)
        {
            double[] white = C(.88, .86, .78); for (int k = 0; k < 7; k++) { double z = -.2400 + .0800 * k, l = .0370 + .0060 * Sculpt.Dice(k, 3421), off = .0050 * (Sculpt.Dice(k, 3423) - .5); int q = k; Powder(m, C(off, .0014, z), l, .0125 + .0030 * Sculpt.Dice(k, 3425), (i, w) => Lit(white, i == 0 ? .70 : .92 + .08 * Sculpt.Dice(i * 9 + (int)(w * 2), q))); }
            for (int k = 0; k < 30; k++) { double z = .53 * (Sculpt.Dice(k, 3427) - .5), x = .0300 * (Sculpt.Dice(k, 3429) - .5); Orb(m, C(x, .0030, z), .0026, .0022, .0032, y => white, 5, 3); }
        }
        // a flat heap of powder, l long and w wide, with a ragged edge
        static void Powder(Sculpt m, double[] o, double l, double w, Func<int, double, double[]> paint) => Posed(m, o, C(0, 1, 0), C(0, 0, 1), q => Turn(q, new[,] { { w, 0 }, { w * .86, .0022 }, { w * .45, .0036 }, { 0, .0040 } }, 18, paint, (k, a) => 1 + (k < 2 ? .13 * Math.Sin(a * 5 + o[2] * 90) + .08 * Math.Sin(a * 8 + o[2] * 40) : 0), l / w));

        // a scarf that flies out of the hat: a square on its corner, thin, seen from both sides; its folds are light and dark, a band runs round it
        static void Silkscarf(Sculpt m)
        {
            const int N = 10; int from = m.Count, tri = m.Tri.Count; for (int j = 0; j <= N; j++) for (int i = 0; i <= N; i++)
                {
                    double u = 2.0 * i / N - 1, v = 2.0 * j / N - 1, x = (u - v) * .0355, y = (u + v) * .0355, rim = Math.Max(Math.Abs(u), Math.Abs(v)), wave = Math.Sin(x * 95 + y * 40) + .5 * Math.Sin(y * 130 - x * 30); m.Corner(C(x + .0020 * Math.Sin(y * 90), y, .0060 * wave), C(0, 0, 1), CHALK, rim > .75 && rim < .85 ? .52 : .86 + .10 * wave);
                }
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { int a = from + j * (N + 1) + i; m.Face(a, a + 1, a + N + 1); m.Face(a + 1, a + N + 2, a + N + 1); }
            m.Light(from, tri);
        }

        // a head of small flowers, each of five petals round a dark middle
        static void Floret(Sculpt m)
        {
            for (int k = 0; k < 13; k++)
            {
                double y = 1 - 2 * (k + .5) / 13, a = k * 2.39996, r = Math.Sqrt(1 - y * y); var d = C(r * Math.Cos(a), y, r * Math.Sin(a)); double size = .0070 + .0014 * Sculpt.Dice(k, 3441);
                Posed(m, Lit(d, .0128), d, null, q =>
                {
                    for (int p = 0; p < 5; p++)
                    {
                        double w = 2 * Math.PI * p / 5; int f = q.Count; void P(double at, double far, double up, double light) => q.Corner(C(size * far * Math.Cos(w + at), up, size * far * Math.Sin(w + at)), C(-.3 * Math.Cos(w), 1, -.3 * Math.Sin(w)), CHALK, light);
                        P(0, .12, .0002, .62); P(-.50, .56, .0011, .84); P(-.34, .88, .0018, .95); P(0, 1, .0017, 1); P(.34, .88, .0018, .95); P(.50, .56, .0011, .84); for (int k2 = 1; k2 < 5; k2++) q.Face(f, f + k2, f + k2 + 1);
                    }
                    Orb(q, C(0, .0008, 0), .0016, .0014, .0016, z => Lit(CHALK, .40), 5, 3);
                });
            }
            Orb(m, C(0, 0, 0), .0125, .0125, .0125, y => Lit(CHALK, .34), 9, 6);
        }
        // the line the herbs hang on
        static void Herbline(Sculpt m) => Rope(m, Strung(72, t => C(t - .5, .0016 * Math.Sin(t * 21), 0)), .0046, C(.42, .30, .12), 26);

        // a ball sewn of six pieces, light and dark by turns
        static void Juggleball(Sculpt m) => Posed(m, C(0, 0, 0), C(.45, .80, .35), null, q =>
        {
            const double R = .0305; for (int p = 0; p < 6; p++)
            {
                int from = q.Count; for (int j = 0; j <= 9; j++) for (int i = 0; i <= 4; i++) { double a = Math.PI * j / 9, u = i / 4.0, w = Math.PI / 3 * (p + u), seam = 1 - .055 * Math.Pow(Math.Abs(2 * u - 1), 6); var d = C(Math.Sin(a) * Math.Cos(w), Math.Cos(a), Math.Sin(a) * Math.Sin(w)); q.Corner(Lit(d, R * seam), d, CHALK, (p % 2 == 0 ? 1 : .42) * (i == 0 || i == 4 ? .62 : 1)); }
                for (int j = 0; j < 9; j++) for (int i = 0; i < 4; i++) { int a = from + j * 5 + i; q.Face(a, a + 1, a + 5); q.Face(a + 1, a + 6, a + 5); }
            }
            foreach (int s in new[] { -1, 1 }) Orb(q, C(0, .0300 * s, 0), .0060, .0014, .0060, y => Lit(CHALK, .8), 8, 4);
        });

        // the stick the dog brings back: bark, a broken end, a twig
        static void Fetchstick(Sculpt m)
        {
            Timber(m, C(0, 0, -.1150), C(.0015, 0, .1150), .0096, .0080, 3461, null, .10, 9); m.Stick(new[] { C(.0040, 0, .0080), C(.0170, .0012, .0300), C(.0290, .0020, .0500) }, new[] { .0044, .0036, .0026 }, BARKED, t => 1 + .4 * t, 6);
            m.Stick(new[] { C(-.0040, .0010, -.0520), C(-.0100, .0020, -.0440) }, new[] { .0042, .0030 }, BARKED, t => 1.2, 6); Orb(m, C(-.0105, .0020, -.0435), .0026, .0026, .0014, y => SAPWOOD, 6, 4); foreach (var b in new[] { new[] { .0305, .0040, .0520, .5 }, new[] { .0250, -.0020, .0560, 1.7 } }) Orb(m, C(b[0], b[1], b[2]), .0070, .0012, .0042, y => C(.16, .34, .060), 6, 3);
        }

        // the lamplighter's pole: a turned handle, a brass sleeve, the hook that opens the lamp and the cup of the wick
        static void Lampman(Sculpt m)
        {
            double[] wood = C(.215, .100, .040), brass = C(.62, .40, .11), iron = C(.055, .056, .060); m.Stick(Strung(9, t => C(0, .0060 + .6800 * t, 0)), Swelling(9, t => .0082 - .0014 * t), wood, t => .9 + .3 * Sculpt.Dice((int)(t * 9), 3471), 9); Turn(m, new[,] { { 0, -.0010 }, { .0082, -.0010 }, { .0096, .0030 }, { .0096, .0200 }, { .0082, .0240 } }, 10, (k, w) => Lit(brass, k == 2 ? 1.3 : .9));
            foreach (double y in new[] { .1500, .1620, .1740 }) Turn(m, new[,] { { .0080, y - .0040 }, { .0098, y }, { .0080, y + .0040 } }, 10, (k, w) => Lit(C(.16, .055, .028), k == 1 ? 1.3 : .9));      // leather wound round for the hand
            Turn(m, new[,] { { .0074, .6560 }, { .0104, .6590 }, { .0104, .6780 }, { .0092, .6900 }, { .0060, .6940 }, { .0066, .7020 }, { .0130, .7130 }, { .0138, .7360 }, { .0138, .7360 }, { .0112, .7360 }, { .0098, .7260 }, { 0, .7240 } }, 12, (k, w) => k < 5 ? Lit(brass, k == 1 || k == 2 ? 1.2 : .85) : Lit(iron, k == 7 ? 1.8 : 1)); m.Stick(new[] { C(0, .7240, 0), C(.0010, .7400, .0006) }, new[] { .0058, .0044 }, C(.55, .47, .34), t => 1.1 - .9 * t, 7);
            m.Stick(new[] { C(.0070, .6700, 0), C(.0190, .6880, 0), C(.0235, .7080, 0), C(.0165, .7230, 0) }, new[] { .0030, .0028, .0025, .0020 }, iron, t => 1.3, 6);
        }

        // a rug rolled up, of radius 1 and one unit long: its checks, its rolled ends and two straps
        static void Rolledrug(Sculpt m)
        {
            double[] red = C(.68, .050, .045), pink = C(.84, .42, .37), white = C(.92, .89, .82), strap = C(.22, .100, .042); double Out(double w) => .925 + .055 * w / (2 * Math.PI); const int ROWS = 12, AROUND = 24;
            for (int k = 0; k < ROWS; k++) for (int q = 0; q < AROUND; q++)      // the checks of the picnic rug
                {
                    int f = m.Count; var c = k % 2 == 0 && q % 2 == 0 ? red : k % 2 == 0 || q % 2 == 0 ? pink : white; foreach (var (i, j) in new[] { (0, 0), (1, 0), (1, 1), (0, 1) }) { double w = 2 * Math.PI * (q + i) / AROUND, r = Out(w), y = -.485 + .97 * (k + j) / ROWS; m.Corner(C(r * Math.Cos(w), y, r * Math.Sin(w)), C(Math.Cos(w), 0, Math.Sin(w)), c, .92 + .08 * Sculpt.Dice(k * 7 + q, 3481)); }
                    m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3);
                }
            foreach (int s in new[] { -1, 1 })
            {
                const int DEEP = 14; var end = new double[DEEP + 1, 2]; for (int k = 0; k <= DEEP; k++) { end[k, 0] = 1 - k / (double)DEEP; end[k, 1] = s * (.485 + .012 * (k % 2)); } if (s > 0) Turn(m, end, AROUND, (k, w) => Lit(red, .42 + .62 * (.5 + .5 * Math.Sin(2 * Math.PI * (4 * end[k, 0]) - w))), (k, w) => Out(w)); else Turn(m, Backwards(end), AROUND, (k, w) => Lit(red, .42 + .62 * (.5 + .5 * Math.Sin(2 * Math.PI * (4 * (k / (double)DEEP)) - w))), (k, w) => Out(w));
                double y = .270 * s; Turn(m, new[,] { { 1.005, y - .030 }, { 1.030, y - .030 }, { 1.030, y - .030 }, { 1.030, y + .030 }, { 1.030, y + .030 }, { 1.005, y + .030 } }, AROUND, (k, w) => Lit(strap, k == 0 || k == 5 ? .7 : 1.05), (k, w) => Out(w)); Posed(m, C(.985, y, 0), C(0, 1, 0), C(1, 0, 0), q => Beam(q, C(0, 0, 0), C(.085, .046, .022), C(.60, .42, .13), 3487, 1));
            }
        }
        static double[,] Backwards(double[,] row) { int n = row.GetLength(0); var a = new double[n, 2]; for (int k = 0; k < n; k++) { a[k, 0] = row[n - 1 - k, 0]; a[k, 1] = row[n - 1 - k, 1]; } return a; }

        // a piece of the net's rope between two floats: one unit long and thick, along z
        static void Netrope(Sculpt m) => Rope(m, Strung(15, t => C(0, 0, t - .5)), .47, C(.62, .47, .24), 5);
    }
}
