// Step U740: the dandelions of the meadow. The page's clock is a white ball on a stick with three boards for leaves; here it is a head of small parachutes one can see between, on a stem that
// leans a little, over a rosette of toothed leaves. Step U744: the mown grass of Core/Haymaking, whose rows are smooth white eggs in the page (the scene tints them), is a heap of stalks. Runtime/BuildingView takes these shapes in place of the exported ones; the sizes are the same, so that Core/Dandelions needs no change.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Blooms
    {
        public const string CLOCK = "rs_dn_clock", STEM = "rs_dn_stem", YELLOW = "rs_dn_yellow", SEED = "rs_dn_seed", HAY = "rs_hay_row", IPE = "ipe_flower";
        public const double TOP = .15, R = .048;       // where the middle of the clock is, how wide
        const int SEEDS = 64, LEAVES = 7;
        public static bool Is(string type) => type == CLOCK || type == STEM || type == YELLOW || type == SEED || type == HAY || type == IPE;

        // corners (three numbers each), their light and colour (linear), and the triangles, which look outward
        public static bool Shape(string type, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            if (type == CLOCK) Clock(pos, nor, col, tri); else if (type == STEM) Stem(pos, nor, col, tri); else if (type == YELLOW) Yellow(pos, nor, col, tri); else if (type == SEED) Seed(pos, nor, col, tri); else if (type == HAY) Hay(pos, nor, col, tri); else if (type == IPE) Ipe(pos, nor, col, tri); else return false; return true;
        }

        static int Corner(List<double> pos, List<double> nor, List<double> col, double x, double y, double z, double nx, double ny, double nz, double[] c, double light = 1)
        {
            double l = Math.Sqrt(nx * nx + ny * ny + nz * nz); pos.Add(x); pos.Add(y); pos.Add(z); nor.Add(nx / l); nor.Add(ny / l); nor.Add(nz / l); for (int q = 0; q < 3; q++) col.Add(Math.Min(1, c[q] * light)); return pos.Count / 3 - 1;
        }
        static void Both(List<int> tri, int a, int b, int c) { tri.Add(a); tri.Add(b); tri.Add(c); tri.Add(a); tri.Add(c); tri.Add(b); }

        // a point of a ball, evenly spread
        static double[] Way(int k, int n) { double y = 1 - 2 * (k + .5) / n, r = Math.Sqrt(1 - y * y), a = k * 2.399963; return new[] { r * Math.Cos(a), y, r * Math.Sin(a) }; }

        static readonly double[] WHITE = { .96, .96, .93 }, CORE = { .52, .50, .36 }, LEAF = { .13, .36, .045 }, STALK = { .30, .50, .14 }, GOLD = { 1, .66, .02 };

        static void Clock(List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            Ball(pos, nor, col, tri, TOP, .017, CORE);
            for (int k = 0; k < SEEDS; k++)
            {
                var d = Way(k, SEEDS); double turn = k * 1.7, size = R * .40, thin = R * .074; var u = Math.Abs(d[1]) < .9 ? new[] { -d[2], 0, d[0] } : new[] { 0, d[2], -d[1] }; double l = Math.Sqrt(u[0] * u[0] + u[1] * u[1] + u[2] * u[2]); for (int q = 0; q < 3; q++) u[q] /= l; var v = new[] { d[1] * u[2] - d[2] * u[1], d[2] * u[0] - d[0] * u[2], d[0] * u[1] - d[1] * u[0] };
                double far = R * (.88 + .12 * ((k * 7) % 5) / 4), shade = .90 + .10 * (d[1] * .5 + .5);
                int Put(double out1, double x, double y, double light) => Corner(pos, nor, col, d[0] * out1 + u[0] * x + v[0] * y, TOP + d[1] * out1 + u[1] * x + v[1] * y, d[2] * out1 + u[2] * x + v[2] * y, d[0] * .7, d[1] * .7 + .8, d[2] * .7, WHITE, light);
                for (int i = 0; i < 3; i++)                                     // the three rays of its parachute
                {
                    double a = turn + i * Math.PI * 2 / 3, x = Math.Cos(a), y = Math.Sin(a); Both(tri, Put(far, -y * thin - x * thin, x * thin - y * thin, shade), Put(far, y * thin - x * thin, -x * thin - y * thin, shade), Put(far * 1.04, x * size, y * size, shade));
                }
                if (k % 3 == 0) Both(tri, Put(R * .3, 0, 0, .5), Put(far, -thin, 0, .8), Put(far, thin, 0, .8));       // the beam below some of them
            }
        }

        static void Ball(List<double> pos, List<double> nor, List<double> col, List<int> tri, double y0, double r, double[] c)
        {
            const int N = 6, M = 3; int first = pos.Count / 3; for (int j = 0; j <= M; j++) for (int i = 0; i < N; i++) { double b = Math.PI * j / M, a = Math.PI * 2 * i / N, x = Math.Sin(b) * Math.Cos(a), y = Math.Cos(b), z = Math.Sin(b) * Math.Sin(a); Corner(pos, nor, col, x * r, y0 + y * r, z * r, x, y, z, c); }
            for (int j = 0; j < M; j++) for (int i = 0; i < N; i++) { int a = first + j * N + i, b = first + j * N + (i + 1) % N; if (j > 0) { tri.Add(a); tri.Add(b); tri.Add(a + N); } if (j < M - 1) { tri.Add(b); tri.Add(b + N); tri.Add(a + N); } }
        }

        // step U1150: a round stem, hollow and reddish at its foot, that ends in the pale seat of the seeds with the green bracts bent back below it: with the fluff blown away it was a stick cut off. The leaves
        // are cut into teeth that look back to the root
        static readonly double[] ROOT = { .34, .20, .10 }, SEAT = { .80, .78, .58 }, PIT = { .50, .46, .28 }, BRACT = { .20, .40, .10 }, RIB = { .36, .56, .20 };
        static readonly (double y, double r)[] STEM_AT = { (0, .0058), (.030, .0050), (.066, .0045), (.104, .0041), (.123, .0040), (.1285, .0074), (.1335, .0086), (.1380, .0066), (.1408, .0032) };
        static void Stem(List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            const int SIDES = 7; int first = pos.Count / 3, rings = STEM_AT.Length; for (int j = 0; j < rings; j++)
            {
                var (y, r) = STEM_AT[j]; double t = Math.Min(1, y / .13), lean = .010 * Math.Sin(t * Math.PI); double[] c = j == 0 ? ROOT : j < 5 ? STALK : j == 5 ? BRACT : SEAT; double rise = j < 5 ? .2 : j == 5 ? -.5 : (j - 5) * .9;
                for (int i = 0; i < SIDES; i++) { double a = Math.PI * 2 * (i + .5 * (j & 1)) / SIDES; Corner(pos, nor, col, lean + Math.Cos(a) * r, y, Math.Sin(a) * r, Math.Cos(a), rise, Math.Sin(a), j > 6 && (i + j) % 2 == 0 ? PIT : c, j < 5 ? .8 + .3 * t : 1); }
            }
            for (int j = 0; j + 1 < rings; j++) for (int i = 0; i < SIDES; i++) { int a = first + j * SIDES + i, b = first + j * SIDES + (i + 1) % SIDES, c = a + SIDES, d = b + SIDES; if ((j & 1) == 0) { tri.Add(a); tri.Add(c); tri.Add(b); tri.Add(b); tri.Add(c); tri.Add(d); } else { tri.Add(a); tri.Add(c); tri.Add(d); tri.Add(a); tri.Add(d); tri.Add(b); } }
            int top = Corner(pos, nor, col, 0, .1416, 0, 0, 1, 0, SEAT); for (int i = 0; i < SIDES; i++) { tri.Add(top); tri.Add(first + (rings - 1) * SIDES + (i + 1) % SIDES); tri.Add(first + (rings - 1) * SIDES + i); }
            for (int k = 0; k < 9; k++) { double a = Math.PI * 2 * k / 9, x = Math.Cos(a), z = Math.Sin(a), w = .0024, far = .0125 + .003 * (k % 3) / 2, y = .1185 - .004 * (k % 2); Both(tri, Corner(pos, nor, col, x * .0068 - z * w, .1295, z * .0068 + x * w, x, .5, z, BRACT), Corner(pos, nor, col, x * .0068 + z * w, .1295, z * .0068 - x * w, x, .5, z, BRACT), Corner(pos, nor, col, x * far, y, z * far, x, .5, z, BRACT, 1.3)); }
            for (int k = 0; k < LEAVES; k++)
            {
                double a = Math.PI * 2 * k / LEAVES + .5 * Math.Sin(k * 2.7), cos = Math.Cos(a), sin = Math.Sin(a), l = .088 + .026 * ((k * 3) % 4) / 3; const int TEETH = 5; double High(double t) => .006 + .036 * Math.Sin(t * Math.PI * .92) * (l / .1);
                int At(double t, double w, double up, double[] c, double light) => Corner(pos, nor, col, cos * t * l - sin * w, High(t) + up, sin * t * l + cos * w, cos * .25 - sin * w * 24, 1, sin * .25 + cos * w * 24, c, light * (.80 + .55 * t));
                for (int side = -1; side < 2; side += 2)
                {
                    int rib = At(.02, 0, -.001, RIB, .9), edge = At(.02, side * .0022, 0, LEAF, .9); for (int q = 0; q < TEETH; q++)
                    {
                        // from the notch behind it out to the tooth's end and back to the next notch; the last one is the leaf's point
                        double t0 = .10 + .17 * q, t1 = t0 + .17, big = .0085 + .0024 * q; bool last = q == TEETH - 1; int end = At(t0 - .030, side * big, .004, LEAF, 1.15), full = At(t0 + .075, side * big * .62, .002, LEAF, 1), notch = last ? At(1, 0, 0, LEAF, 1.1) : At(t1 - .02, side * (.0030 + .0006 * q), .0005, LEAF, .92), on = last ? notch : At(t1, 0, -.001, RIB, .9);
                        Turned(rib, edge, end); Turned(rib, end, full); if (last) Turned(rib, full, notch); else { Turned(rib, full, on); Turned(on, full, notch); } rib = on; edge = notch;
                    }
                    void Turned(int x, int y, int z) { if (side > 0) Both(tri, x, z, y); else Both(tri, x, y, z); }
                }
            }
        }

        // one of its parachutes on the wind: rays that rise a little, and the beam with the seed
        static void Seed(List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            const double Y = .019, L = .018, W = .0016; const int RAYS = 7; int mid = Corner(pos, nor, col, 0, Y, 0, 0, 1, 0, WHITE);
            for (int k = 0; k < RAYS; k++) { double a = Math.PI * 2 * k / RAYS, x = Math.Cos(a), z = Math.Sin(a); Both(tri, Corner(pos, nor, col, -z * W, Y, x * W, 0, 1, 0, WHITE), Corner(pos, nor, col, x * L, Y + .005, z * L, 0, 1, 0, WHITE), Corner(pos, nor, col, z * W, Y, -x * W, 0, 1, 0, WHITE)); }
            Both(tri, mid, Corner(pos, nor, col, -W * .8, 0, 0, 0, 1, 0, CORE), Corner(pos, nor, col, W * .8, 0, 0, 0, 1, 0, CORE));
        }

        // a row of mown grass: a low dark mound, and stalks that lie along it and over each other
        static void Hay(List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            const double L = .34, H = .055, W = .075; const int AROUND = 10, STALKS = 64; double[] c = { 1, 1, 1 }; int top = Corner(pos, nor, col, 0, H * .72, 0, 0, 1, 0, c, .74), first = pos.Count / 3;
            for (int ring = 1; ring <= 2; ring++) for (int i = 0; i < AROUND; i++) { double a = Math.PI * 2 * i / AROUND, r = ring == 1 ? .55 : .92; Corner(pos, nor, col, Math.Cos(a) * L * r, ring == 1 ? H * .5 : -H, Math.Sin(a) * W * r, Math.Cos(a) * .3, 1, Math.Sin(a) * .8, c, ring == 1 ? .70 : .52); }
            for (int i = 0; i < AROUND; i++) { int a = first + i, b = first + (i + 1) % AROUND; tri.Add(top); tri.Add(b); tri.Add(a); tri.Add(a); tri.Add(b); tri.Add(b + AROUND); tri.Add(a); tri.Add(b + AROUND); tri.Add(a + AROUND); }
            double Own(int k, double by) { double v = Math.Sin(k * by + 1.3) * 43758.5453; return v - Math.Floor(v); }
            for (int k = 0; k < STALKS; k++)
            {
                double x = (Own(k, 12.9898) * 2 - 1) * L * .82, wide = Math.Sqrt(Math.Max(.05, 1 - x * x / (L * L))), side = (Own(k, 78.233) * 2 - 1) * .95, z = side * W * wide, y = H * .95 * wide * Math.Sqrt(Math.Max(0, 1 - side * side)) - H * .25 * Math.Abs(side);
                double a = (Own(k, 39.425) - .5) * 1.5, half = .055 + .05 * Own(k, 4.898), dx = Math.Cos(a), dz = Math.Sin(a), thin = .0045 + .0035 * Own(k, 7.23), light = .72 + .28 * Own(k, 23.14), rise = (Own(k, 51.7) - .4) * .03, nz = side * .8;
                double ex = Math.Max(-L, Math.Min(L, x + dx * half)), fx = Math.Max(-L, Math.Min(L, x - dx * half));
                int p = Corner(pos, nor, col, fx, Math.Max(-H, y - H * .35), z - dz * half, 0, 1, nz, c, light * .72), q = Corner(pos, nor, col, x - dz * thin, y + .006, z + dx * thin, -dz * .4, 1, nz + dx * .4, c, light), r = Corner(pos, nor, col, x + dz * thin, y + .006, z - dx * thin, dz * .4, 1, nz - dx * .4, c, light), t = Corner(pos, nor, col, ex, Math.Max(-H, y - H * .3 + rise), z + dz * half, 0, 1, nz, c, light);
                Both(tri, p, q, r); Both(tri, q, t, r);
            }
        }

        // step U769: a bunch of the golden tree's trumpets, four yellow balls in the page: eight blossoms that look every way but down, each a funnel with five round lobes, dark in its throat
        static void Ipe(List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            const int BLOSSOMS = 8, LOBES = 5; double[] gold = { 1, .60, .02 }, throat = { .80, .30, .005 };
            for (int k = 0; k < BLOSSOMS; k++)
            {
                double y = .98 - 1.15 * k / (BLOSSOMS - 1), flat = Math.Sqrt(1 - y * y), a = k * 2.399963, dx = flat * Math.Cos(a), dz = flat * Math.Sin(a), light = .86 + .14 * ((k * 3) % 4) / 3, from = .022, rim = .092 + .012 * ((k * 7) % 3), tip = rim + .008;
                double ux = -Math.Sin(a), uz = Math.Cos(a), vx = -y * Math.Cos(a), vy = flat, vz = -y * Math.Sin(a);      // across the blossom
                int Put(double far, double r, double t, double[] c, double l) { double p = Math.Cos(t) * r, q = Math.Sin(t) * r, o = r * 9; return Corner(pos, nor, col, dx * far + ux * p + vx * q, .03 + (y * far + vy * q) * .85, dz * far + uz * p + vz * q, dx + (ux * p + vx * q) * o, y + .35 + vy * q * o, dz + (uz * p + vz * q) * o, c, l * light); }
                int deep = Put(from, 0, 0, throat, 1); var edge = new int[LOBES]; for (int i = 0; i < LOBES; i++) edge[i] = Put(rim - .012, .030, (i - .5) * Math.PI * 2 / LOBES + k, gold, .84);
                for (int i = 0; i < LOBES; i++) { int p = edge[i], q = edge[(i + 1) % LOBES]; double t = i * Math.PI * 2 / LOBES + k; int u = Put(tip, .058, t - .34, gold, 1.05), v = Put(tip, .058, t + .34, gold, 1.12); Both(tri, deep, p, q); Both(tri, p, u, v); Both(tri, p, v, q); }
            }
        }

        static void Yellow(List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            for (int ring = 0; ring < 3; ring++)
            {
                int n = 11 - ring * 3; double r = .030 - .008 * ring, up = .004 + .006 * ring, y0 = TOP - .014 + .003 * ring;
                for (int k = 0; k < n; k++)
                {
                    double a = Math.PI * 2 * (k + ring * .5) / n, w = Math.PI / n * .95; int m = Corner(pos, nor, col, 0, y0, 0, 0, 1, 0, GOLD, .72), p = Corner(pos, nor, col, Math.Cos(a - w) * r * .8, y0 + up * .8, Math.Sin(a - w) * r * .8, Math.Cos(a) * .4, 1, Math.Sin(a) * .4, GOLD, .92), t = Corner(pos, nor, col, Math.Cos(a) * r, y0 + up, Math.Sin(a) * r, Math.Cos(a) * .4, 1, Math.Sin(a) * .4, GOLD), q = Corner(pos, nor, col, Math.Cos(a + w) * r * .8, y0 + up * .8, Math.Sin(a + w) * r * .8, Math.Cos(a) * .4, 1, Math.Sin(a) * .4, GOLD, .92);
                    Both(tri, m, p, t); Both(tri, m, t, q);
                }
            }
        }
    }
}
