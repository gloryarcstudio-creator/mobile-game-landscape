// Step U752: the palms of the southern lands and of the harbour. In the exported model a frond is one broad folded sheet, so a grove of palms looks like a heap of cabbage leaves. Here a palm has a
// ringed trunk that bends as the exported one does, and feathered fronds: a rib that arches over and leaflets on both sides that hang from it; the young ones stand, the oldest hang down, brown at
// their ends, with nuts under them. As high and as wide as before, no more triangles.
// Step U1004: a grove was one palm many times over, and its nuts could not be seen. Three looks now under the same crown (birds sit on it as before): a coconut palm with a bunch of green and golden nuts, a date palm with
// a scaly trunk and amber dates on yellow stalks, and an old one with a skirt of dry fronds.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Palms
    {
        static readonly double[] BARK = { .50, .345, .19 }, LEAF = { .15, .43, .055 }, YOUNG = { .34, .62, .09 }, OLD = { .37, .33, .07 }, NUT = { .20, .115, .04 };

        public const string TREE = "sand"; public const int LOOKS = 3, PLAIN = -1, NUTS = 0, DATES = 1, SKIRT = 2;
        static readonly double[][] COCOS = { Evening.Lin(0xb5cf4a), Evening.Lin(0xf0b440), Evening.Lin(0xb87a3c) }; static readonly double[] DATE = Evening.Lin(0xe0862c), RIPE = Evening.Lin(0xa84a1c), STALK = Evening.Lin(0xe3b045), STRAW = Evening.Lin(0xc9a564), HUSK = Evening.Lin(0x8d6b45), BOOT = Evening.Lin(0xbd9564), GREY = Evening.Lin(0x7fae6e), WARM = Evening.Lin(0xb4bd45);
        // the look of the palm on this cell, and the name under which it is drawn
        public static int Look(int i, int j) { double k = TerraMath.Hash(i * 2.3 + 7, j * 1.7 + 13); return k < .45 ? NUTS : k < .75 ? DATES : SKIRT; }
        public static string Key(int look) => look <= NUTS ? TREE : TREE + look;

        // far: for a palm a long way off, about a third of the triangles; look: what it bears, PLAIN: the few nuts of before
        // twig: what Foliage.shader draws on each corner, for a palm close by with fronds and wood in pictures and round fruit (step U1020, Core/Pinnate); null: all of it plain
        public static void Make(int seed, bool far, List<double> pos, List<double> nor, List<double> col, List<int> tri, int look = PLAIN, List<float> twig = null)
        {
            var fine = twig != null && !far ? new Pinnate.Dress() : null; var m = new Sculpt(pos, nor, col, tri); double Dice(double a) => Sculpt.Dice(a, seed);
            int rings = far ? 5 : 11; var at = new List<double[]>(); var wide = new List<double>(); for (int k = 0; k <= rings; k++) { double t = (double)k / rings; at.Add(Trunk(t)); wide.Add((.088 - .046 * t + .03 * Math.Pow(1 - t, 7)) * (k % 2 == 0 || far ? 1.06 : .9)); }
            int from = m.Count; if (fine != null) Pinnate.Stem(m, fine.Wood, Trunk, t => .088 - .046 * t + .03 * Math.Pow(1 - t, 7), look == DATES ? HUSK : BARK, look != DATES); else m.Stick(at, wide, BARK, t => .72 + .4 * t, far ? 5 : 8); if (!far && fine == null) for (int k = from; k < m.Count; k++) if ((k - from) / 8 % 2 == 1) for (int i = 0; i < 3; i++) col[k * 3 + i] *= .74;   // the scars of the old fronds
            double[] top = Trunk(1); top[1] += .015; int n = 14, kept = look == NUTS ? 9 : look == DATES ? 10 : n; double[] tone = look == DATES ? GREY : look == SKIRT ? WARM : null;      // the hanging ones are cut where there is fruit: it would not be seen
            for (int k = 0; k < kept; k++)
            {
                // from the youngest, which stand in the middle, to the oldest
                double age = (k + .5) / n, w = k * 2.39996 + (Dice(k) - .5) * .5, up = 1.25 - 1.5 * age + (Dice(k + 40) - .5) * .16, len = .50 + .26 * Math.Sin(Math.PI * Math.Min(1, age * 1.15 + .12)) + .06 * Dice(k + 80); var c = new double[3];
                for (int i = 0; i < 3; i++) c[i] = LEAF[i] + (age < .35 ? (YOUNG[i] - LEAF[i]) * (1 - age / .35) : 0) + (age > .84 ? (OLD[i] - LEAF[i]) * .75 : 0); if (tone != null) c = Mix(c, tone, .55); if (far && look != PLAIN) for (int i = 0; i < 3; i++) c[i] *= SHADE[i]; Frond(m, top, w, up, len, look == DATES ? 1.05 + .55 * age : 1.35 + .5 * age, c, .84 + .26 * Dice(k + 120) - .18 * age, far, k + seed * 20, fine);
            }
            if (look == NUTS) Coconuts(m, top, seed, far, fine); else if (look == DATES) { Boots(m, seed, far, fine); Dates(m, top, seed, far, fine); } else if (look == SKIRT) Skirt(m, top, seed, far, fine);
            else if (!far) for (int k = 0; k < 4; k++) { double w = k * 1.7 + seed; double[] o = { top[0] + Math.Cos(w) * .062, top[1] - .05 - .02 * (k % 2), top[2] + Math.Sin(w) * .062 }; Features.Ball(o, new[] { .036, 0, 0 }, new[] { 0, .041, 0 }, new[] { 0, 0, .036 }, 1, 1, 1, (p, g) => m.Corner(p, g, NUT, .8 + .5 * Math.Max(0, g[1])), tri, 6, 4); }
            fine?.Into(twig, m.Count);
        }

        // step U1090: close by one sees the dark between the leaflets; a crown far off has none and was paler than the same one near
        static readonly double[] SHADE = { .70, .86, .56 };
        static double[] Mix(double[] a, double[] b, double k) => new[] { a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k };
        static void Nut(Sculpt m, double[] o, double r, double tall, double[] c, int sides, int rings) => Features.Ball(o, new[] { r, 0, 0 }, new[] { 0, r * tall, 0 }, new[] { 0, 0, r }, 1, 1, 1, (p, g) => m.Corner(p, g, c, .72 + .42 * Math.Max(0, g[1]) + .10 * g[0]), m.Tri, sides, rings);

        // a bunch of nuts round the trunk under the crown, the lower ones further out
        static void Coconuts(Sculpt m, double[] top, int seed, bool far, Pinnate.Dress fine)
        {
            int many = far ? 6 : 9; for (int k = 0; k < many; k++) { double w = k * 2.39996 + seed, low = (double)k / many, r = .100 + .075 * low, size = .068 * (.85 + .3 * Sculpt.Dice(k, seed + 21)); var at = new[] { top[0] + Math.Cos(w) * r, top[1] - .100 - .150 * low, top[2] + Math.Sin(w) * r }; if (fine != null) Sprigs.Berry(m, fine.Fruit, at, size * 1.06, false, new[] { Math.Cos(w), .3, Math.Sin(w) }, COCOS[(k * 7 + seed) % COCOS.Length]); else Nut(m, at, size, 1.18, COCOS[(k * 7 + seed) % COCOS.Length], far ? 5 : 7, far ? 3 : 5); }
        }
        // bunches of dates on stalks that arch out of the crown and hang
        static void Dates(Sculpt m, double[] top, int seed, bool far, Pinnate.Dress fine)
        {
            const int BUNCHES = 5; for (int k = 0; k < BUNCHES; k++)
            {
                double w = 2 * Math.PI * (k + .4 * Sculpt.Dice(k, seed + 31)) / BUNCHES, co = Math.Cos(w), si = Math.Sin(w), reach = .225 + .045 * Sculpt.Dice(k, seed + 32), drop = .13 + .05 * Sculpt.Dice(k, seed + 33); double[] At(double u, double y) => new[] { top[0] + co * u, top[1] + y, top[2] + si * u };
                var hung = At(reach, -drop); m.Stick(far ? new[] { At(.02, -.02), At(reach * .7, .015), hung } : new[] { At(.02, -.02), At(reach * .45, .022), At(reach * .82, .004), hung }, far ? new[] { .011, .010, .008 } : new[] { .012, .011, .010, .008 }, STALK, t => .85 + .25 * t, far ? 3 : 5);
                if (far) { Nut(m, new[] { hung[0], hung[1] - .085, hung[2] }, .066, 1.75, Mix(DATE, RIPE, .35), 5, 3); continue; }
                int many = fine != null ? 30 : 21; for (int q = 0; q < many; q++) { double t = (q + .5) / many, a = q * 2.39996 + k, r = .070 * Math.Sin(Math.PI * (.18 + .74 * t)) * (.75 + .4 * Sculpt.Dice(q, k + 34)); var at = new[] { hung[0] + Math.Cos(a) * r, hung[1] + .012 - .200 * t, hung[2] + Math.Sin(a) * r }; if (fine != null) Sprigs.Berry(m, fine.Fruit, at, .0215, true, new[] { Math.Cos(a), .3, Math.Sin(a) }, Mix(DATE, RIPE, Sculpt.Dice(q, k + 35))); else Nut(m, at, .0245, 1.5, Mix(DATE, RIPE, Sculpt.Dice(q, k + 35)), 5, 3); }
            }
        }
        // the feet of the fronds that have been cut stand out of the trunk in rows
        static void Boots(Sculpt m, int seed, bool far, Pinnate.Dress fine)
        {
            int rows = far ? 6 : 13, round = far ? 4 : 7; for (int k = 0; k < rows; k++) for (int q = 0; q < round; q++)
            {
                double t = .10 + .84 * k / (rows - 1), w = 2 * Math.PI * (q + .5 * (k % 2)) / round, co = Math.Cos(w), si = Math.Sin(w), wide = .088 - .046 * t, half = wide * (far ? .62 : .48), high = far ? .115 : .070; var p = Trunk(t); double light = .80 + .32 * Sculpt.Dice(k * 9 + q, seed + 41); double[] At(double r, double s, double y) => new[] { p[0] + co * r - si * s, p[1] + y, p[2] + si * r + co * s }; var o = new[] { co, .35, si }; if (fine != null) { Pinnate.Stump(m, fine.Wood, At, co, si, wide, half * .92, high * .92, HUSK, BOOT, light, k * 9 + q); continue; }
                int a = m.Corner(At(wide * .82, -half, 0), o, HUSK, light * .72), b = m.Corner(At(wide * .82, half, 0), o, HUSK, light * .72), c = m.Corner(At(wide * 1.34, 0, high), o, BOOT, light * 1.15); m.Face(a, c, b);
                if (!far) { int d = m.Corner(At(wide * .7, -half * .6, high * .92), new[] { co * .2, 1, si * .2 }, HUSK, light * .5), e = m.Corner(At(wide * .7, half * .6, high * .92), new[] { co * .2, 1, si * .2 }, HUSK, light * .5), f = m.Corner(At(wide * 1.34, 0, high), new[] { co * .2, 1, si * .2 }, BOOT, light); m.Face(d, e, f); }
            }
        }
        // dry fronds that nobody has cut hang round the trunk
        static void Skirt(Sculpt m, double[] top, int seed, bool far, Pinnate.Dress fine)
        {
            int many = far ? 6 : 11; for (int k = 0; k < many; k++) { double w = 2 * Math.PI * (k + .4 * Sculpt.Dice(k, seed + 51)) / many; Frond(m, new[] { top[0], top[1] - .03 - .03 * (k % 3), top[2] }, w, -.70 - .25 * Sculpt.Dice(k, seed + 52), .52 + .14 * Sculpt.Dice(k, seed + 53), .62, Mix(STRAW, HUSK, .55 * Sculpt.Dice(k, seed + 54)), 1.05, far, k + seed * 20 + 300, fine); }
        }

        // Step U1075: the palm of the atoll that the coconut crab climbs, the geckos sit on and the flying foxes hang from. It was the exported one, a dozen green diamonds on strings. The trunk and the ten ribs keep
        // their lines (all of them count on it), the fronds are those of the palms round it, and a few young ones stand in the middle.
        public const double ATOLL = .91; public static double[] Leaning(double t) => new[] { -.11 + .23 * t * t, t < 0 ? .06 * t / .04 : 1.42 * t, .05 - .10 * t };
        public static double Thick(double t) => .106 - .046 * t;
        public static void Atoll(List<double> pos, List<double> nor, List<double> col, List<int> tri, List<float> twig)
        {
            var m = new Sculpt(pos, nor, col, tri); var fine = new Pinnate.Dress(); int from = pos.Count; Pinnate.Stem(m, fine.Wood, t => Leaning(t * 1.04 - .04), t => Thick(t) + .03 * Math.Pow(1 - t, 7), BARK, true);
            for (int j = 0; j < FlyingFoxes.FRONDS; j++)
            {
                int k = j; double w = FlyingFoxes.Way(j), cs = Math.Cos(w), sn = Math.Sin(w); double[] On(double t) => FlyingFoxes.Rib(k, t);
                double[] Up(double t) { var a = On(Math.Max(0, t - .02)); var b = On(Math.Min(1, t + .02)); double x = (b[0] - a[0]) * cs + (b[2] - a[2]) * sn, y = b[1] - a[1], l = Math.Sqrt(x * x + y * y); return new[] { -cs * y / l, x / l, -sn * y / l }; }
                double len = 0; for (int q = 0; q < 12; q++) { var a = On(q / 12.0); var b = On((q + 1) / 12.0); len += Math.Sqrt((b[0] - a[0]) * (b[0] - a[0]) + (b[1] - a[1]) * (b[1] - a[1]) + (b[2] - a[2]) * (b[2] - a[2])); }
                Pinnate.Frond(m, fine.Leaf, On, Up, new[] { -sn, 0, cs }, len, .55 + .5 * Sculpt.Dice(j, 2032), Mix(LEAF, j % 3 == 0 ? YOUNG : OLD, j % 3 == 0 ? .35 : .12), .86 + .22 * Sculpt.Dice(j, 2033), 700 + j);
            }
            var top = Leaning(1); for (int j = 0; j < 4; j++) Frond(m, top, j * 1.62 + .5, 1.30 - .14 * j, .50 + .05 * j, .95, Mix(LEAF, YOUNG, .75), 1.05, false, 720 + j, fine);
            fine.Into(twig, m.Count); for (int k = from; k < pos.Count; k++) pos[k] *= ATOLL;
        }

        // the middle of the trunk, t: 0 at the ground, 1 under the crown
        public static double[] Trunk(double t) => new[] { .035 * t + .175 * t * t * t, -.07 + 1.37 * t, -.03 * Math.Sin(Math.PI * t) + .04 * t * t };

        // w: which way, up: how steep at its root, bend: how far it arches over
        static void Frond(Sculpt m, double[] foot, double w, double up, double len, double bend, double[] c, double light, bool far, int seed, Pinnate.Dress fine)
        {
            double cs = Math.Cos(w), sn = Math.Sin(w); int steps = far ? 4 : 7, pairs = far ? 6 : 11; double[] side = { -sn, 0, cs };
            // its rib as a line in its own upright plane
            const int FINE = 24; var x = new double[FINE + 1]; var y = new double[FINE + 1]; double Lean(double t) => up - bend * Math.Pow(t, 1.25); for (int k = 1; k <= FINE; k++) { double e = Lean((k - .5) / FINE); x[k] = x[k - 1] + Math.Cos(e) * len / FINE; y[k] = y[k - 1] + Math.Sin(e) * len / FINE; }
            double[] On(double t) { double q = Math.Min(FINE - 1e-6, Math.Max(0, t * FINE)); int k = (int)q; double a = x[k] + (x[k + 1] - x[k]) * (q - k), b = y[k] + (y[k + 1] - y[k]) * (q - k); return new[] { foot[0] + cs * a, foot[1] + b, foot[2] + sn * a }; }
            double[] Along(double t) { double e = Lean(t); return new[] { cs * Math.Cos(e), Math.Sin(e), sn * Math.Cos(e) }; }
            double[] Up(double t) { double e = Lean(t); return new[] { -cs * Math.Sin(e), Math.Cos(e), -sn * Math.Sin(e) }; }
            if (fine != null) { Pinnate.Frond(m, fine.Leaf, On, Up, side, len, .55 + .5 * Sculpt.Dice(seed, 2031), c, light, seed); return; }
            var rib = new[] { c[0] * 1.25 + .06, c[1] * 1.05 + .02, c[2] }; int last = -1;
            for (int k = 0; k <= steps; k++) { double t = (double)k / steps, h = .013 * (1 - .8 * t); var p = On(t); var u = Up(t); int a = m.Corner(new[] { p[0] + side[0] * h, p[1], p[2] + side[2] * h }, u, rib, light), b = m.Corner(new[] { p[0] - side[0] * h, p[1], p[2] - side[2] * h }, u, rib, light); if (last >= 0) { m.Face(last, last + 1, a); m.Face(last + 1, b, a); } last = a; }
            for (int k = 0; k < pairs; k++)
                for (int s = -1; s <= 1; s += 2)
                {
                    double t = .13 + .87 * (k + .5 * (s + 1) * .35) / (pairs - .5), shape = Math.Pow(Math.Sin(Math.PI * (.10 + .84 * t)), .75), l = (.27 * shape + .02) * (.9 + .2 * Sculpt.Dice(k * 2 + s, seed)), wide = (far ? .064 : .036) * (.55 + .45 * shape), hang = .30 + .55 * Sculpt.Dice(k, seed + 7) * .5 + .25 * t; var p = On(Math.Min(1, t)); double[] f = Along(t), u = Up(t), d = new double[3], g = new double[3], mid = new double[3], tip = new double[3], b = new double[3];
                    for (int i = 0; i < 3; i++) d[i] = side[i] * s * (1 - .45 * t) + f[i] * (.42 + .75 * t) - u[i] * .06; d = Sculpt.Unit(d); b = Sculpt.Unit(Rounding.Cross(d, u)); for (int i = 0; i < 3; i++) g[i] = u[i] * .75 + side[i] * s * .28; g[1] += .25;
                    for (int i = 0; i < 3; i++) { double down = i == 1 ? 1 : 0; mid[i] = p[i] + d[i] * l * .45 - down * l * .1 * hang; tip[i] = p[i] + d[i] * l * .96 - down * l * .52 * hang; } double shade = light * (.9 + .22 * Sculpt.Dice(k * 3 + s, seed + 3)) * (far && k % 2 == 1 ? .80 : 1);
                    int r = m.Corner(p, g, c, shade * .72), a = m.Corner(new[] { mid[0] + b[0] * wide, mid[1] + b[1] * wide, mid[2] + b[2] * wide }, g, c, shade), e = m.Corner(new[] { mid[0] - b[0] * wide, mid[1] - b[1] * wide, mid[2] - b[2] * wide }, g, c, shade * .92), z = m.Corner(tip, g, c, shade * 1.16); m.Face(r, a, e); m.Face(a, z, e);
                }
        }
    }
}
