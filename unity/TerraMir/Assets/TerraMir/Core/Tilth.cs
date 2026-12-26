// Step U900: the ploughed field as it is from ArtRevision 455. On the page a furrow is a flat brown strip with a lighter one on it; here the share leaves a trench and lays the soil over beside it in sods, with clods
// and a ragged edge, and the soil follows the ground. What the sower throws on it (Core/Sower) comes up as rye: shoots, then green stalks, then yellow ears, till it is reaped (Core/Reaping) and only stubble is left.
// The soil comes up behind the plough (Up), the rye grows in Shaders/Rye, which is told how long ago each place of a row was sown; drawn by Runtime/FieldView. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Tilth
    {
        public const double STEP = .055, END = .07, HEAP = .10, STUB = .052, PACE = 1 / .3;   // from row of corners to row; how far a furrow goes on past its ends; how far behind the share the soil lies as it stays; what a sickle leaves; seconds the sower takes for a cell
        public const double SPROUT = 6, LEAF = 44, STALK = 60, HIGH = 130, TURN = 120, RIPE = 175, SCATTER = 7;       // seconds after it was sown: the shoots come out, are whole; the stalks go up, are as high as they get; begin to turn yellow, are ripe; so much earlier or later each
        const double LEAFY = .30;                                                              // how high the shoots are, of a whole stalk

        // across a furrow, toward the next one: where, how high over the ground, how light the soil is
        static readonly double[,] CUT = { { -.215, -.022, .80 }, { -.165, .014, .95 }, { -.115, .012, .80 }, { -.055, .005, .46 }, { -.005, .012, .56 }, { .045, .046, 1.0 }, { .095, .072, 1.30 }, { .140, .054, 1.12 }, { .180, .018, .92 }, { .225, -.022, .80 } };
        static readonly double[][] SOILS = { new[] { .150, .070, .030 }, new[] { .175, .086, .040 }, new[] { .118, .055, .025 } };

        static double D(double a, double b) => Sculpt.Dice(a * 1.31 + 7, b + 23);
        static double Smooth(double t) { t = Math.Max(0, Math.Min(1, t)); return t * t * (3 - 2 * t); }
        // a line that wavers, about once in a unit
        static double Waver(double s, double own) { double i = Math.Floor(s), f = s - i; return (D(i, own) + (D(i + 1, own) - D(i, own)) * f * f * (3 - 2 * f)) * 2 - 1; }

        // the k-th furrow of a field, from its first end to its last one as it is ploughed. on: a place of the field (along the furrow from that end, across from its middle) on the map; ground: how the land is drawn there.
        // along: for every corner how far from the first end it is; low: how high the ground is there
        public static void Furrow(int k, double length, Func<double, double, double[]> on, Func<double, double, double> ground, Sculpt m, List<double> along, List<double> low)
        {
            int rows = Math.Max(4, (int)Math.Round((length + 2 * END) / STEP)), wide = CUT.GetLength(0), first = m.Tri.Count, from = m.Count;
            for (int r = 0; r <= rows; r++)
            {
                double s = -END + (length + 2 * END) * r / rows, end = Smooth(Math.Min(s + END, length + END - s) / (2 * END)), sod = s / .19 + k * 3.7, slice = .66 + .40 * Math.Sqrt(Math.Abs(Math.Sin(Math.PI * (sod + .15 * Waver(sod * .7, k)))));
                for (int e = 0; e < wide; e++)
                {
                    bool rim = e == 0 || e == wide - 1; double u = CUT[e, 0] * (.55 + .45 * end) + .020 * Waver(s / .11 + e * 9, k * 7 + e) * (rim ? 1.3 : e == 3 ? .3 : .7), h = CUT[e, 1]; if (h > .03) h *= slice * (.86 + .28 * D(r + e * .5, k + 31)); else if (!rim) h *= .7 + .6 * D(r, e + k * 11);
                    var p = on(s, u); double y = ground(p[0], p[1]); m.Corner(new[] { p[0] + TerraMath.Wdx(p[0], p[1]), y - .022 + (h + .022) * end, p[1] + TerraMath.Wdz(p[0], p[1]) }, new double[] { 0, 1, 0 }, SOILS[(int)(D(Math.Floor(sod), k + e / 5) * 2.999)], CUT[e, 2] * (.86 + .26 * D(r * 1.7 + e, k + 5))); along.Add(s); low.Add(y);
                    if (r > 0 && e > 0) { int b = m.Count - 1, a = b - 1, c = a - wide, d = b - wide; if (((r + e) & 1) == 0) { m.Face(a, b, c); m.Face(b, d, c); } else { m.Face(a, b, d); m.Face(a, d, c); } }
                }
            }
            m.Light(from, first);
            for (int n = 0; n < length / .062; n++)                                                                    // clods: most on the turned sod, some that rolled into the grass
            {
                double s = (n + D(n, k + 41)) * .062, pick = D(n, k + 43), u = pick < .60 ? .055 + .10 * D(n, k + 45) : pick < .78 ? -.02 - .09 * D(n, k + 45) : pick < .90 ? .20 + .05 * D(n, k + 45) : -.20 - .05 * D(n, k + 45), size = (.010 + .019 * D(n, k + 47) * D(n, k + 49)) * (pick < .60 ? 1.15 : .8); if (s > length) break;
                double lie = 0; for (int e = 0; e + 1 < wide; e++) if (u >= CUT[e, 0] && u < CUT[e + 1, 0]) { double t = (u - CUT[e, 0]) / (CUT[e + 1, 0] - CUT[e, 0]); lie = Math.Max(0, CUT[e, 1] + (CUT[e + 1, 1] - CUT[e, 1]) * t); }
                var p = on(s, u); double y = ground(p[0], p[1]); int was = m.Count; Clod(m, new[] { p[0] + TerraMath.Wdx(p[0], p[1]), y + lie * .84 + size * .35, p[1] + TerraMath.Wdz(p[0], p[1]) }, size, SOILS[n % 3], .95 + .35 * D(n, k + 51), n + k * 57);
                for (int q = was; q < m.Count; q++) { along.Add(s); low.Add(y); }
            }
        }

        // a lump of soil with flat sides
        static readonly double[][] LUMP = { new double[] { 0, 1, 0 }, new double[] { .95, .25, .1 }, new double[] { .2, .3, .95 }, new double[] { -.9, .2, .3 }, new double[] { -.35, .35, -.9 }, new double[] { .5, .2, -.8 }, new double[] { 0, -.8, 0 } };
        static void Clod(Sculpt m, double[] at, double r, double[] c, double light, double own)
        {
            int a = m.Count, first = m.Tri.Count; double turn = own * 2.4, cos = Math.Cos(turn), sin = Math.Sin(turn);
            for (int k = 0; k < LUMP.Length; k++) { var d = LUMP[k]; double g = r * (.78 + .44 * D(own, k + 61)); m.Corner(new[] { at[0] + (d[0] * cos - d[2] * sin) * g, at[1] + d[1] * g * .85, at[2] + (d[0] * sin + d[2] * cos) * g }, new[] { d[0] * cos - d[2] * sin, d[1], d[0] * sin + d[2] * cos }, c, light * (.82 + .2 * d[1])); }
            for (int k = 0; k < 5; k++) { int p = a + 1 + k, q = a + 1 + (k + 1) % 5; m.Face(a, p, q); m.Face(a + 6, q, p); } m.Light(a, first);
        }

        // how much of its height the soil has at a place so far from the first end when the share is `at` from it: behind the plough it comes up
        public static double Up(double along, double at) => Smooth((at - along) / HEAP);
        // where a corner is then: high, or under the ground
        public static double Lift(double y, double low, double up) => up >= 1 ? y : low - .05 + (y - low + .05) * up;

        // ---- the rye ----
        // one row of it on the k-th furrow. root: three numbers of the place where the plant stands, and how far from the end where the sower began; more: its own chance 0..1, 1 on an ear, how high on the plant 0..1, 1 on a leaf
        public static void Rye(int k, double length, Func<double, double, double[]> on, Func<double, double, double> ground, List<double> pos, List<double> nor, List<double> col, List<double> root, List<double> more, List<int> tri)
        {
            const int LINES = 4; const double APART = .056; int plants = (int)(length / APART);
            for (int j = 0; j < LINES; j++) for (int i = 0; i < plants; i++)
            {
                int n = j * 211 + i; double s = (i + .5 + .7 * (D(n, k + 71) - .5) + (j & 1) * .5) * APART, u = (j - 1.5) * .084 + .034 * (D(n, k + 73) - .5); if (s > length) continue; var p = on(s, u); double x = p[0] + TerraMath.Wdx(p[0], p[1]), z = p[1] + TerraMath.Wdz(p[0], p[1]), y = ground(p[0], p[1]) + (u > .03 ? .030 : .008), own = D(n, k + 75);
                int Corner(double dx, double h, double dz, double nx, double ny, double nz, double[] c, double light, double ear, double up, double leaf = 0)
                {
                    pos.Add(x + dx); pos.Add(y + h); pos.Add(z + dz); double l = Math.Sqrt(nx * nx + ny * ny + nz * nz); nor.Add(nx / l); nor.Add(ny / l); nor.Add(nz / l); for (int q = 0; q < 3; q++) col.Add(Math.Min(1, c[q] * light)); root.Add(x); root.Add(y); root.Add(z); root.Add(s); more.Add(own); more.Add(ear); more.Add(up); more.Add(leaf); return pos.Count / 3 - 1;
                }
                void Face(int a, int b, int c) { tri.Add(a); tri.Add(b); tri.Add(c); }
                for (int q = 0; q < 2; q++)
                {
                    double tall = .225 + .055 * D(n, q + 77), way = 2 * Math.PI * (D(n, q + 79) + q * .5), lean = .018 + .030 * D(n, q + 81), tone = .84 + .30 * D(n, q + 83), cos = Math.Cos(way), sin = Math.Sin(way), tx = cos * lean, tz = sin * lean;
                    Face(Corner(-sin * .0065, 0, cos * .0065, cos * .3, 1, sin * .3, STRAW, .52, 0, 0), Corner(sin * .0065, 0, -cos * .0065, cos * .3, 1, sin * .3, STRAW, .52, 0, 0), Corner(tx, tall * .84, tz, cos * .3, 1, sin * .3, STRAW, tone, 0, .82));
                    double f = way + .9, a = Math.Cos(f), b = Math.Sin(f); const double W = .0125; int low = Corner(tx - cos * .003, tall * .70, tz - sin * .003, 0, 1, .3, EAR, .72 * tone, 1, .72), top = Corner(tx + cos * .022, tall + .030, tz + sin * .022, 0, 1, .3, EAR, 1.22 * tone, 1, 1);
                    int e0 = Corner(tx + a * W + cos * .004, tall * .88, tz + b * W + sin * .004, a, .8, b, EAR, tone, 1, .88), e1 = Corner(tx - b * W + cos * .004, tall * .88, tz + a * W + sin * .004, -b, .8, a, EAR, tone, 1, .88), e2 = Corner(tx - a * W + cos * .004, tall * .88, tz - b * W + sin * .004, -a, .8, -b, EAR, tone, 1, .88);
                    Face(low, e0, e1); Face(low, e1, e2); Face(low, e2, e0); Face(top, e1, e0); Face(top, e2, e1); Face(top, e0, e2);
                }
                for (int q = 0; q < 2; q++)                                                                              // two long leaves that hang over
                {
                    double way = 2 * Math.PI * D(n, q + 87) + q * 2.6, cos = Math.Cos(way), sin = Math.Sin(way), l = .075 + .035 * D(n, q + 89), h = .115 + .05 * D(n, q + 91), w = .0095; double[] c = LEAFS[q];
                    int r0 = Corner(0, .01, 0, cos * .2, 1, sin * .2, c, .55, 0, .05, 1), m0 = Corner(cos * l * .5 - sin * w, h, sin * l * .5 + cos * w, cos * .2, 1, sin * .2, c, .95, 0, .5, 1), m1 = Corner(cos * l * .5 + sin * w, h, sin * l * .5 - cos * w, cos * .2, 1, sin * .2, c, .95, 0, .5, 1), t0 = Corner(cos * l * 1.25, h * .86, sin * l * 1.25, cos * .4, 1, sin * .4, c, 1.15, 0, .55, 1);
                    Face(r0, m0, m1); Face(m0, t0, m1);
                }
            }
        }
        static readonly double[] STRAW = { .62, .44, .12 }, EAR = { .88, .58, .13 }; static readonly double[][] LEAFS = { new[] { .56, .42, .12 }, new[] { .66, .48, .15 } };

        // how high the rye is, of a whole stalk, and how yellow, so many seconds after it was sown; own: the plant's chance 0..1. Shaders/Rye reckons the same
        public static double Tall(double age, double own) { double a = age - own * SCATTER; return LEAFY * Smooth((a - SPROUT) / (LEAF - SPROUT)) + (1 - LEAFY) * Smooth((a - STALK) / (HIGH - STALK)); }
        public static double Gold(double age, double own) => Smooth((age - own * SCATTER - TURN) / (RIPE - SCATTER - TURN));
        // the last place of a row that has been sown so far (from its first end) is ripe
        public static bool Ripe(double since, double length) => since - length * PACE >= RIPE;
    }
}
