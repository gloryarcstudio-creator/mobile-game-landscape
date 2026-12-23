// Step U741: what grows on the farm's field. The page's rows are five bars, green and yellow in turn; here the yellow ones are wheat, the green ones cabbages, carrots and pumpkins, each on a
// ridge of soil. The bars are taken out of the building's mesh and the plants put in (Runtime/SiteView), so that the pictures in the menus have them too. Every corner says how far the wind
// moves it (Shaders/Cladding). Looks only: what the farm gives is reckoned elsewhere.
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

        void Wheat(Row r)
        {
            const int LINES = 4, STALKS = 34;
            for (int j = 0; j < LINES; j++) for (int i = 0; i < STALKS; i++)
            {
                int k = j * STALKS + i; double x = r.X - r.Long / 2 + r.Long * (i + .5 + .6 * (Own(k, 1) - .5)) / STALKS, z = r.Z + (j - 1.5) * .046 + .03 * (Own(k, 2) - .5), h = .20 + .06 * Own(k, 3), turn = Math.PI * 2 * Own(k, 4), lean = .012 + .03 * Own(k, 5), y = r.Y + .03, tone = .82 + .30 * Own(k, 6), cos = Math.Cos(turn), sin = Math.Sin(turn), tx = x + cos * lean, tz = z + sin * lean;
                Both(Corner(x - sin * .006, y, z + cos * .006, 0, 1, .4, STRAW, .55), Corner(x + sin * .006, y, z - cos * .006, 0, 1, .4, STRAW, .55), Corner(tx, y + h * .82, tz, 0, 1, .4, STRAW, tone, .8));
                double face = turn + .9, u = Math.Cos(face), v = Math.Sin(face), w = .0145; int low = Corner(tx - cos * .003, y + h * .70, tz - sin * .003, 0, 1, .3, EAR, .74 * tone, .75), top = Corner(tx + cos * .016, y + h + .035, tz + sin * .016, 0, 1, .3, EAR, 1.22 * tone, 1), a = Corner(tx + u * w, y + h * .88, tz + v * w, u, .8, v, EAR, tone, .9), b = Corner(tx - u * w, y + h * .88, tz - v * w, -u, .8, -v, EAR, tone, .9), c = Corner(tx - v * w, y + h * .88, tz + u * w, -v, .8, u, EAR, tone, .9), d = Corner(tx + v * w, y + h * .88, tz - u * w, v, .8, -u, EAR, tone, .9);
                One(low, a, c); One(low, c, b); One(low, b, d); One(low, d, a); One(top, a, c); One(top, c, b); One(top, b, d); One(top, d, a);
            }
        }

        void Cabbages(Row r)
        {
            const int N = 7;
            for (int i = 0; i < N; i++)
            {
                double x = r.X - r.Long / 2 + r.Long * (i + .5) / N, z = r.Z + .02 * (Own(i, 1) - .5), y = r.Y + .04, big = .88 + .24 * Own(i, 2); Ball(x, y + .035 * big, z, .052 * big, .046 * big, 7, 4, HEART, .75, 0, 0);
                for (int k = 0; k < 6; k++) Leaf(x + Math.Cos(k * 1.047 + i) * .02, y - .005, z + Math.Sin(k * 1.047 + i) * .02, k * 1.047 + i, .085 * big, .046 * big, .055 * big, .35, CABBAGE, .06);
            }
        }

        void Carrots(Row r)
        {
            const int N = 12;
            for (int i = 0; i < N; i++)
            {
                double x = r.X - r.Long / 2 + r.Long * (i + .5) / N, z = r.Z + .03 * (Own(i, 7) - .5), y = r.Y + .036; Ball(x, y + .004, z, .021, .020, 6, 3, CARROT, .8, 0, 0);
                for (int k = 0; k < 6; k++) { double turn = k * 1.047 + Own(i, 8) * 3; Leaf(x, y + .014, z, turn, .055 + .03 * Own(i, k + 9), .014, .095 + .03 * Own(k, i), .25, FERN, .55, 2); }
            }
        }

        void Pumpkins(Row r)
        {
            const int N = 5;
            for (int i = 0; i < N; i++)
            {
                double x = r.X - r.Long / 2 + r.Long * (i + .5) / N, z = r.Z + .03 * (Own(i, 11) - .5), y = r.Y + .035, big = .82 + .3 * Own(i, 12); Ball(x, y + .046 * big, z, .076 * big, .056 * big, 12, 5, PUMPKIN, .72, .11, i); double t = y + .095 * big; int a = Corner(x - .008, t - .012, z, 0, 1, .5, STEM), b = Corner(x + .008, t - .012, z, 0, 1, .5, STEM), c = Corner(x + .012, t + .026, z + .006, 0, 1, .5, STEM, 1.3); Both(a, b, c);
                for (int k = 0; k < 4; k++) { double turn = k * 1.57 + .6 + Own(i, k) * .6, d = .075 * big; Leaf(x + Math.Cos(turn) * d * .7, y, z + Math.Sin(turn) * d * .7, turn, .085, .042, .062, .5, VINE, .22); }
            }
        }

        // a flattened ball; ribs: how deep the furrows are between its sides
        void Ball(double x0, double y0, double z0, double r, double high, int sides, int rings, double[] c, double foot, double ribs, double turn)
        {
            int first = Pos.Count / 3; for (int j = 0; j <= rings; j++) for (int i = 0; i < sides; i++) { double b = Math.PI * j / rings, a = turn + Math.PI * 2 * i / sides, x = Math.Sin(b) * Math.Cos(a), y = Math.Cos(b), z = Math.Sin(b) * Math.Sin(a), deep = i % 2 == 0 ? 1 : 1 - ribs; Corner(x0 + x * r * deep, y0 + y * high * (j == 0 ? 1 - ribs * 1.6 : 1), z0 + z * r * deep, x, y + 1e-6, z, c, (foot + (1 - foot) * (y * .5 + .5) * 1.3) * (i % 2 == 0 ? 1 : 1 - ribs * 2.2)); }
            for (int j = 0; j < rings; j++) for (int i = 0; i < sides; i++) { int a = first + j * sides + i, b = first + j * sides + (i + 1) % sides; if (j > 0) One(a, b, a + sides); if (j < rings - 1) One(b, b + sides, a + sides); }
        }
    }
}
