// Step U741: what grows on the farm's field. The page's rows are five bars, green and yellow in turn; here the yellow ones are wheat, the green ones cabbages, carrots and pumpkins, each on a
// ridge of soil. The bars are taken out of the building's mesh and the plants put in (Runtime/SiteView), so that the pictures in the menus have them too. Every corner says how far the wind
// moves it (Shaders/Cladding). Looks only: what the farm gives is reckoned elsewhere. Step U1055: ears of single grains, feathery carrot tops, cabbages with wavy leaves, ribbed pumpkins on a vine.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Crops
    {
        public readonly List<double> Pos = new List<double>(), Nor = new List<double>(), Col = new List<double>(), Sway = new List<double>(); public readonly List<int> Tri = new List<int>();
        public struct Row { public double X, Y, Z, Long; public bool Gold; }
        public static bool Is(string mesh) => mesh == "bld_farm" || mesh == "bld_farm2";

        // the bars among the triangles of the farm (three numbers a corner, colours linear): what they are goes into rows, the corners of everything else into rest
        public static void Bars(IList<float> pos, IList<float> col, List<Row> rows, List<int> rest)
        {
            double[] o = new double[3], a = new double[3], b = new double[3], c = new double[3]; double Wide(int i) => 2 * (Math.Abs(a[i]) + Math.Abs(b[i]) + Math.Abs(c[i])); var p = new float[pos.Count]; pos.CopyTo(p, 0);
            for (int k = 0; k + 2 < p.Length / 3;)
            {
                if (Rounding.Box(p, k, o, a, b, c) && Math.Abs(Wide(0) - 1.5) < .05 && Math.Abs(Wide(1) - .2) < .03 && Math.Abs(Wide(2) - .16) < .03) { rows.Add(new Row { X = o[0], Y = o[1] - .09, Z = o[2], Long = Wide(0), Gold = col[k * 3] > col[k * 3 + 1] }); k += Rounding.CORNERS; }
                else { rest.Add(k); rest.Add(k + 1); rest.Add(k + 2); k += 3; }
            }
        }

        public void Sow(List<Row> rows)
        {
            int green = 0; foreach (var r in rows) { Ridge(r); if (r.Gold) Wheat(r); else { int kind = green++ % 3; if (kind == 0) Cabbages(r); else if (kind == 1) Carrots(r); else Pumpkins(r); } }
        }

        static double Own(int a, int b) { double s = Math.Sin(a * 12.9898 + b * 78.233) * 43758.5453; return s - Math.Floor(s); }
        static readonly double[] SOIL = { .150, .070, .030 }, STRAW = { .60, .43, .10 }, EAR = { .90, .58, .10 }, CABBAGE = { .30, .62, .20 }, HEART = { .56, .80, .36 }, FERN = { .14, .44, .05 }, CARROT = { .95, .26, .02 }, PUMPKIN = { .95, .30, .015 }, VINE = { .15, .40, .055 }, STEM = { .24, .30, .08 };

        int Corner(double x, double y, double z, double nx, double ny, double nz, double[] c, double light = 1, double sway = 0)
        {
            double l = Math.Sqrt(nx * nx + ny * ny + nz * nz); Pos.Add(x); Pos.Add(y); Pos.Add(z); Nor.Add(nx / l); Nor.Add(ny / l); Nor.Add(nz / l); for (int q = 0; q < 3; q++) Col.Add(Math.Min(1, c[q] * light)); Sway.Add(sway); return Pos.Count / 3 - 1;
        }
        void Both(int a, int b, int c) { Tri.Add(a); Tri.Add(b); Tri.Add(c); Tri.Add(a); Tri.Add(c); Tri.Add(b); }
        // a triangle that is seen from where its light comes from
        void One(int a, int b, int c)
        {
            double ux = Pos[b * 3] - Pos[a * 3], uy = Pos[b * 3 + 1] - Pos[a * 3 + 1], uz = Pos[b * 3 + 2] - Pos[a * 3 + 2], vx = Pos[c * 3] - Pos[a * 3], vy = Pos[c * 3 + 1] - Pos[a * 3 + 1], vz = Pos[c * 3 + 2] - Pos[a * 3 + 2];
            double to = 0; for (int i = 0; i < 3; i++) { int k = (i == 0 ? a : i == 1 ? b : c) * 3; to += (uy * vz - uz * vy) * Nor[k] + (uz * vx - ux * vz) * Nor[k + 1] + (ux * vy - uy * vx) * Nor[k + 2]; } Tri.Add(a); if (to > 0) { Tri.Add(b); Tri.Add(c); } else { Tri.Add(c); Tri.Add(b); }
        }

        void Ridge(Row r)
        {
            double[] z = { -.115, -.055, .055, .115 }, y = { .005, .042, .042, .005 }, n = { -1.2, -.35, .35, 1.2 }; const int PARTS = 6; int first = Pos.Count / 3; double x0 = r.X - r.Long / 2 - .02, step = (r.Long + .04) / PARTS;
            for (int i = 0; i <= PARTS; i++) for (int k = 0; k < 4; k++) Corner(x0 + step * i, r.Y + y[k] * (.8 + .4 * Own(i, k)), r.Z + z[k], i == 0 ? -.6 : i == PARTS ? .6 : 0, 1, n[k], SOIL, .85 + .3 * Own(i * 3, k + 5));
            for (int i = 0; i < PARTS; i++) for (int k = 0; k < 3; k++) { int a = first + i * 4 + k; One(a, a + 1, a + 4); One(a + 1, a + 5, a + 4); }
        }

        // a leaf from its foot, which rises and hangs over: long l, wide w, up: how high its back is
        void Leaf(double x, double y, double z, double turn, double l, double w, double up, double hang, double[] c, double sway, int parts = 3)
        {
            double cos = Math.Cos(turn), sin = Math.Sin(turn); int wl = -1, wm = -1, wr = -1;
            for (int i = 0; i <= parts; i++)
            {
                double t = (double)i / parts, d = t * l, h = up * Math.Sin(t * Math.PI * .5 * (1 + hang)), half = w * Math.Sin(Math.PI * (.12 + .88 * t)), light = .72 + .5 * t, s = sway * t; int m = Corner(x + cos * d, y + h, z + sin * d, cos * .3, 1, sin * .3, c, light * .84, s);
                int a = Corner(x + cos * d - sin * half, y + h + half * .3, z + sin * d + cos * half, cos * .3 + sin * .3, 1, sin * .3 - cos * .3, c, light, s), b = Corner(x + cos * d + sin * half, y + h + half * .3, z + sin * d - cos * half, cos * .3 - sin * .3, 1, sin * .3 + cos * .3, c, light, s);
                if (i > 0) { Both(wm, wl, a); Both(wm, a, m); Both(wm, b, wr); Both(wm, m, b); } wl = a; wm = m; wr = b;
            }
        }

        // step U1055: an ear of grains that stand in four ranks, each a small face looking outwards, with awns; a stalk with one long leaf. Before, an ear was one diamond
        void Wheat(Row r)
        {
            const int LINES = 4, STALKS = 25, GRAINS = 9;
            for (int j = 0; j < LINES; j++) for (int i = 0; i < STALKS; i++)
            {
                int k = j * STALKS + i; double x = r.X - r.Long / 2 + r.Long * (i + .5 + .6 * (Own(k, 1) - .5)) / STALKS, z = r.Z + (j - 1.5) * .046 + .03 * (Own(k, 2) - .5), h = .150 + .060 * Own(k, 3), turn = Math.PI * 2 * Own(k, 4), lean = .010 + .026 * Own(k, 5), y = r.Y + .03, tone = .84 + .28 * Own(k, 6), cos = Math.Cos(turn), sin = Math.Sin(turn), tx = x + cos * lean, tz = z + sin * lean, ty = y + h;
                Both(Corner(x - sin * .005, y, z + cos * .005, 0, 1, .4, STRAW, .55), Corner(x + sin * .005, y, z - cos * .005, 0, 1, .4, STRAW, .55), Corner(tx, ty + .010, tz, 0, 1, .4, STRAW, tone, .8));
                { double w = turn + 2 + Own(k, 7), a = Math.Cos(w), b = Math.Sin(w), l = .05 + .03 * Own(k, 8), up = y + h * (.35 + .25 * Own(k, 9)), fx = x + cos * lean * .5, fz = z + sin * lean * .5; int f = Corner(fx, up, fz, 0, 1, .2, STRAW, .8 * tone, .4), p = Corner(fx + a * l * .5 - b * .005, up + .024, fz + b * l * .5 + a * .005, 0, 1, .2, STRAW, tone, .55), q = Corner(fx + a * l * .5 + b * .005, up + .024, fz + b * l * .5 - a * .005, 0, 1, .2, STRAW, tone, .55), t = Corner(fx + a * l, up + .006, fz + b * l, 0, 1, .2, STRAW, 1.15 * tone, .7); Both(f, p, q); Both(p, t, q); }
                // the ear goes on up from the stalk and nods the way it leans
                double nod = .10 + .28 * Own(k, 10); double[] Axis(double s) => new[] { tx + cos * nod * s * (.4 + s * 6), ty + s, tz + sin * nod * s * (.4 + s * 6) };
                for (int g = 0; g < GRAINS; g++)
                {
                    double s = g * .0085, w = turn + g * Math.PI / 2 + (g / 4) * .35, a = Math.Cos(w), b = Math.Sin(w), fat = g == 0 || g > 6 ? 1.05 : 1.45, light = tone * (g % 2 == 0 ? 1.10 : .96) * (.92 + .030 * g); double[] foot = Axis(s), mid = Axis(s + .0130), end = Axis(s + .0290);
                    int f = Corner(foot[0], foot[1], foot[2], a, 1.3, b, EAR, .72 * light, .85), l = Corner(mid[0] + a * .0098 * fat - b * .0072 * fat, mid[1], mid[2] + b * .0098 * fat + a * .0072 * fat, a - b * .5, 1.3, b + a * .5, EAR, light, .92), q = Corner(mid[0] + a * .0098 * fat + b * .0072 * fat, mid[1], mid[2] + b * .0098 * fat - a * .0072 * fat, a + b * .5, 1.3, b - a * .5, EAR, light, .92), t = Corner(end[0] + a * .0080, end[1], end[2] + b * .0080, a, 1.6, b, EAR, 1.22 * light, .97); One(f, l, t); One(f, t, q);
                    if (g > 6) { var tip = Axis(s + .0560); Both(Corner(end[0] + a * .006 - b * .0011, end[1] - .006, end[2] + b * .006 + a * .0011, a, 1, b, STRAW, 1.1 * tone, .97), Corner(end[0] + a * .006 + b * .0011, end[1] - .006, end[2] + b * .006 - a * .0011, a, 1, b, STRAW, 1.1 * tone, .97), Corner(tip[0] + a * .010, tip[1], tip[2] + b * .010, a, 1, b, STRAW, 1.5 * tone, 1)); }
                }
            }
        }

        // a broad leaf with a pale rib and a wavy edge, seen from above; curl: how far it bends back over the head it grows round
        void Broad(double x, double y, double z, double turn, double l, double w, double up, double curl, double[] c, double[] rib, int own)
        {
            const int LONG = 4, WIDE = 4; double cos = Math.Cos(turn), sin = Math.Sin(turn); int first = Pos.Count / 3;
            for (int i = 0; i <= LONG; i++) for (int k = 0; k <= WIDE; k++)
                {
                    double t = (double)i / LONG, s = k * 2.0 / WIDE - 1, d = l * (t - curl * t * t), half = w * Math.Pow(Math.Max(0, 1 - Math.Pow(Math.Abs(t * 1.16 - .56) / .62, 2.6)), .5), h = up * Math.Sin(t * 2.0) + Math.Abs(s) * half * .42 + (Math.Abs(s) > .9 ? .0065 * Math.Sin(t * 17 + own + s * 2) : 0);
                    Corner(x + cos * d - sin * half * s, y + h, z + sin * d + cos * half * s, cos * .35 + sin * s * .45, 1, sin * .35 - cos * s * .45, k == WIDE / 2 ? rib : c, (.62 + .44 * t) * (k == WIDE / 2 ? .95 : Math.Abs(s) > .9 ? 1.12 : .92), .10 * t);
                }
            for (int i = 0; i < LONG; i++) for (int k = 0; k < WIDE; k++) { int a = first + i * (WIDE + 1) + k; One(a, a + 1, a + WIDE + 1); One(a + 1, a + WIDE + 2, a + WIDE + 1); }
        }
        void Cabbages(Row r)
        {
            const int N = 7;
            for (int i = 0; i < N; i++)
            {
                double x = r.X - r.Long / 2 + r.Long * (i + .5) / N, z = r.Z + .02 * (Own(i, 1) - .5), y = r.Y + .036, big = .90 + .22 * Own(i, 2), at = i * 1.3; double[] pale = { .62, .80, .44 }; Ball(x, y + .034 * big, z, .047 * big, .045 * big, 9, 5, HEART, .72, .05, at);
                for (int k = 0; k < 6; k++) { double w = at + k * 1.047; Broad(x + Math.Cos(w) * .018, y - .006, z + Math.Sin(w) * .018, w, .098 * big, .050 * big, .052 * big, .12, CABBAGE, pale, i * 6 + k); }
                for (int k = 0; k < 4; k++) { double w = at + .5 + k * 1.571; Broad(x + Math.Cos(w) * .026 * big, y, z + Math.Sin(w) * .026 * big, w, .046 * big, .042 * big, .082 * big, .55, HEART, pale, i * 6 + k + 3); }
            }
        }

        void Carrots(Row r)
        {
            const int N = 12;
            for (int i = 0; i < N; i++)
            {
                double x = r.X - r.Long / 2 + r.Long * (i + .5) / N, z = r.Z + .03 * (Own(i, 7) - .5), y = r.Y + .036; Ball(x, y + .004, z, .0215, .021, 9, 4, CARROT, .8, .05, i);
                // feathery tops: a stem with leaflets on both sides, smaller towards its tip
                for (int k = 0; k < 7; k++)
                {
                    double turn = k * .898 + Own(i, 8) * 3, cos = Math.Cos(turn), sin = Math.Sin(turn), l = .055 + .03 * Own(i, k + 9), up = .085 + .035 * Own(k, i), light = .85 + .3 * Own(i * 5, k); double[] On(double t) => new[] { x + cos * l * t, y + .012 + up * Math.Sin(t * 1.95), z + sin * l * t }; double[] a = On(0), b = On(1);
                    Both(Corner(a[0] - sin * .0032, a[1], a[2] + cos * .0032, 0, 1, 0, FERN, .7 * light), Corner(a[0] + sin * .0032, a[1], a[2] - cos * .0032, 0, 1, 0, FERN, .7 * light), Corner(b[0], b[1], b[2], 0, 1, 0, FERN, 1.2 * light, .55));
                    for (int e = 0; e < 4; e++) foreach (int s in new[] { -1, 1 }) { double t = .34 + .17 * e, w = .026 - .0045 * e; var p = On(t); var n = On(t + .13); Both(Corner(p[0], p[1], p[2], cos * .2, 1, sin * .2, FERN, .85 * light, .5 * t), Corner(n[0], n[1], n[2], cos * .2, 1, sin * .2, FERN, 1.05 * light, .5 * t), Corner(p[0] + cos * .012 - sin * w * s, p[1] + .010, p[2] + sin * .012 + cos * w * s, -sin * s * .4, 1, cos * s * .4, FERN, 1.35 * light, .55 * t)); }
                }
            }
        }

        // ribbed fruit on a vine that creeps along the ridge, with lobed leaves and a few yellow flowers
        void Pumpkins(Row r)
        {
            const int N = 5, V = 14; double[] flower = { .98, .62, .04 }; double[] Vine(double t) => new[] { r.X - r.Long / 2 + r.Long * t, r.Y + .046 + .006 * Math.Sin(t * 40), r.Z + .058 * Math.Sin(t * Math.PI * N + .6) }; int last = -1;
            for (int i = 0; i <= V; i++) { var p = Vine((double)i / V); int a = Corner(p[0], p[1], p[2] - .0048, 0, .6, -1, VINE, .7), b = Corner(p[0], p[1] + .0065, p[2], 0, 1, 0, VINE, 1.1), c = Corner(p[0], p[1], p[2] + .0048, 0, .6, 1, VINE, .7); if (last >= 0) { One(last, last + 1, a); One(last + 1, b, a); One(last + 1, last + 2, b); One(last + 2, c, b); } last = a; }
            for (int i = 0; i < N; i++)
            {
                double x = r.X - r.Long / 2 + r.Long * (i + .5) / N, z = r.Z + .03 * (Own(i, 11) - .5), y = r.Y + .035, big = .84 + .28 * Own(i, 12), turn = Own(i, 13) * 6.28; Ribbed(x, y + .048 * big, z, .080 * big, .058 * big, turn);
                // the stem: a bent stick with a wider foot
                { double[] c = { x, y + .094 * big, z }; int from = -1; for (int k = 0; k < 4; k++) { double t = k / 3.0, w = .0145 * (1 - .55 * t) + (k == 0 ? .006 : 0); int f = Pos.Count / 3; for (int e = 0; e < 5; e++) { double a = e * 1.2566; Corner(c[0] + Math.Cos(turn) * .022 * t * t + Math.Cos(a) * w, c[1] - .010 + .040 * t, c[2] + Math.Sin(turn) * .022 * t * t + Math.Sin(a) * w, Math.Cos(a), .25, Math.Sin(a), STEM, .75 + .45 * t); } if (from >= 0) for (int e = 0; e < 5; e++) { int n = (e + 1) % 5; One(from + e, from + n, f + e); One(from + n, f + n, f + e); } from = f; } int top = Corner(c[0] + Math.Cos(turn) * .022, c[1] + .031, c[2] + Math.Sin(turn) * .022, 0, 1, 0, STEM, 1.5); for (int e = 0; e < 5; e++) One(top, from + e, from + (e + 1) % 5); }
                for (int k = 0; k < 4; k++) { double w = k * 1.57 + .6 + Own(i, k) * .6, d = .098 * big; Lobed(x + Math.Cos(w) * d, y + .030 + .022 * Own(i, k + 20), z + Math.Sin(w) * d * .82, w, .044 + .010 * Own(i, k + 30)); }
                if (i % 2 == 1) { double fx = x + r.Long / N / 2, fz = r.Z + .045, fy = y + .034; int o = Corner(fx, fy - .004, fz, 0, 1, .2, flower, .75, .1); for (int k = 0; k < 5; k++) { double a = k * 1.2566, b = a + .50, c = a - .50; Both(o, Corner(fx + Math.Cos(b) * .020, fy + .010, fz + Math.Sin(b) * .020, 0, 1, .2, flower, 1, .1), Corner(fx + Math.Cos(a) * .036, fy + .013, fz + Math.Sin(a) * .036, 0, 1, .2, flower, 1.1, .1)); Both(o, Corner(fx + Math.Cos(a) * .036, fy + .013, fz + Math.Sin(a) * .036, 0, 1, .2, flower, 1.1, .1), Corner(fx + Math.Cos(c) * .020, fy + .010, fz + Math.Sin(c) * .020, 0, 1, .2, flower, 1, .1)); } }
            }
        }
        // a leaf of five lobes, flat over the ground, paler along its ribs
        void Lobed(double x, double y, double z, double turn, double size)
        {
            int o = Corner(x, y - .006, z, 0, 1, 0, VINE, 1.45, .15), first = Pos.Count / 3; const int RIM = 10; for (int k = 0; k <= RIM; k++) { double a = turn - 2.5 + 5.0 * k / RIM, l = size * (k % 2 == 1 ? 1 : .66) * (1 - .10 * Math.Abs(k - 5) / 5.0); Corner(x + Math.Cos(a) * l, y + (k % 2 == 1 ? -.004 : .007), z + Math.Sin(a) * l, Math.Cos(a) * .3, 1, Math.Sin(a) * .3, VINE, k % 2 == 1 ? 1.15 : .72, .22); }
            for (int k = 0; k < RIM; k++) One(o, first + k, first + k + 1);
        }
        // a pumpkin: ten round ribs, a dimple where the stem comes out
        void Ribbed(double x0, double y0, double z0, double r, double high, double turn)
        {
            const int RIBS = 9, EACH = 3, SIDES = RIBS * EACH, RINGS = 8; int first = Pos.Count / 3; for (int j = 0; j <= RINGS; j++) for (int i = 0; i < SIDES; i++)
                {
                    double b = Math.PI * (j == 0 ? .02 : (double)j / RINGS), a = turn + Math.PI * 2 * i / SIDES, u = (i % EACH) / (double)EACH, deep = 1 - (i % EACH == 0 ? .135 : 0), ring = Math.Pow(Math.Sin(b), .86), y = Math.Cos(b), dip = j == 0 ? .70 : j == 1 ? .97 : 1, side = i % EACH == 1 ? -.35 : i % EACH == 2 ? .35 : 0;
                    Corner(x0 + Math.Cos(a) * ring * r * deep, y0 + y * high * dip, z0 + Math.Sin(a) * ring * r * deep, Math.Cos(a) * ring - Math.Sin(a) * side, y + 1e-6, Math.Sin(a) * ring + Math.Cos(a) * side, PUMPKIN, (.66 + .46 * (y * .5 + .5)) * (i % EACH == 0 ? .52 : 1) * (j == 0 ? .7 : 1));
                }
            for (int j = 0; j < RINGS; j++) for (int i = 0; i < SIDES; i++) { int a = first + j * SIDES + i, b = first + j * SIDES + (i + 1) % SIDES; One(a, b, a + SIDES); if (j < RINGS - 1) One(b, b + SIDES, a + SIDES); } int top = Corner(x0, y0 + high * .66, z0, 0, 1, 0, PUMPKIN, .45); for (int i = 0; i < SIDES; i++) One(top, first + i, first + (i + 1) % SIDES);
        }

        // a flattened ball; ribs: how deep the furrows are between its sides
        void Ball(double x0, double y0, double z0, double r, double high, int sides, int rings, double[] c, double foot, double ribs, double turn)
        {
            int first = Pos.Count / 3; for (int j = 0; j <= rings; j++) for (int i = 0; i < sides; i++) { double b = Math.PI * j / rings, a = turn + Math.PI * 2 * i / sides, x = Math.Sin(b) * Math.Cos(a), y = Math.Cos(b), z = Math.Sin(b) * Math.Sin(a), deep = i % 2 == 0 ? 1 : 1 - ribs; Corner(x0 + x * r * deep, y0 + y * high * (j == 0 ? 1 - ribs * 1.6 : 1), z0 + z * r * deep, x, y + 1e-6, z, c, (foot + (1 - foot) * (y * .5 + .5) * 1.3) * (i % 2 == 0 ? 1 : 1 - ribs * 2.2)); }
            for (int j = 0; j < rings; j++) for (int i = 0; i < sides; i++) { int a = first + j * sides + i, b = first + j * sides + (i + 1) % sides; if (j > 0) One(a, b, a + sides); if (j < rings - 1) One(b, b + sides, a + sides); }
        }
    }
}
