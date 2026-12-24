// Step U776: things at the page's plain buildings that were only hinted at by a box or two, made anew: the explorers' telescope on its tripod (its brass was taken for thatch), the ladder of the watch
// tower (a slanting board that began half a cell above the ground), the teeth of the sawmill's blade, the scarecrow's shirt, straw and hat, the lighthouse's lamp room and railing, the arch of the
// baker's oven and the cap of its chimney. In the model's own space (y up, z toward the front).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Fittings
    {
        static double[] C(params double[] c) => c;
        static readonly double[] BRASS = { .74, .46, .10 }, SHINE = { .95, .72, .28 }, DARK = { .10, .055, .03 }, WOOD = { .30, .16, .07 }, PALE = { .52, .32, .14 }, STEEL = { .60, .65, .68 }, STRAW = { .86, .62, .18 }, SACK = { .72, .54, .30 }, SHIRT = { .16, .30, .52 }, PATCH = { .80, .22, .10 }, CREAM = { .84, .76, .60 }, BRICK = { .44, .14, .07 };

        // type: the mesh's name without its «Site»; rest: the corners that stay; false: nothing here is made anew
        public static bool Strip(string type, IReadOnlyList<float> p, IReadOnlyList<float> c, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            if (type.StartsWith("bld_")) type = type.Substring(4); if (type.EndsWith("2")) type = type.Substring(0, type.Length - 1); if (Array.IndexOf(TYPES, type) < 0) return false;
            var m = new Sculpt(pos, nor, col, tri); int seed = 0; foreach (var q in Sculpt.Split(p, c)) { seed++; if (!Instead(m, type, q)) rest.AddRange(q.At); } return tri.Count > 0;
        }
        public static readonly string[] TYPES = { "explorer", "tower", "sawmill", "farm", "light", "bakery" };

        // what comes in the place of this part; false: it stays (and may have got something beside it)
        static bool Instead(Sculpt m, string type, Sculpt.Part q)
        {
            bool At(double x, double y, double z, double e = .03) => Math.Abs(q.Mid(0) - x) < e && Math.Abs(q.Mid(1) - y) < e && Math.Abs(q.Mid(2) - z) < e;
            switch (type)
            {
                case "explorer":
                    if (q.Faces == 32 && At(.62, .529, .455)) { Telescope(m); return true; }
                    return q.Faces == 12 && q.Half(0) < .021 && Math.Abs(q.Half(1) - .23) < .01 && q.Mid(0) > .5;       // the three upright legs
                case "tower": if (q.Faces == 12 && At(0, 1.1, .62)) { Ladder(m); return true; } return false;
                case "sawmill": if (q.Faces == 88 && Math.Abs(q.Half(0) - .29) < .02) { Saw(m, q); return true; } return false;
                case "farm":
                    if (q.Faces == 20 && At(.6, .82, -.5)) { Scarecrow(m, .6, -.5); return true; }
                    return q.Faces == 18 && At(.6, .93, -.5);
                case "light": if (q.Faces == 176) Lamp(m); return false;
                case "bakery":
                    if (q.Faces == 12 && At(.68, .17, .68)) { Arch(m, .68, .10, .665); return false; }
                    if (q.Faces == 12 && Math.Abs(q.Half(1) - .36) < .01 && At(.68, .58, .22)) Cap(m, q); return false;
            }
            return false;
        }

        static void Rod(Sculpt m, double[] a, double[] b, double r0, double r1, double[] c, int sides = 7, double light = 1) => m.Stick(new[] { a, b }, new[] { r0, r1 }, c, t => light * (.92 + .12 * t), sides);

        // a short drum with flat ends: from a along d
        static void Drum(Sculpt m, double[] a, double[] d, double length, double r0, double r1, double[] c, int sides = 14, double[] end = null)
        {
            d = Sculpt.Unit(d); var side = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .9 ? C(0, 1, 0) : C(1, 0, 0))); var up = Rounding.Cross(side, d); double[] On(double w, double r, double u) => C(a[0] + d[0] * u + (side[0] * Math.Cos(w) + up[0] * Math.Sin(w)) * r, a[1] + d[1] * u + (side[1] * Math.Cos(w) + up[1] * Math.Sin(w)) * r, a[2] + d[2] * u + (side[2] * Math.Cos(w) + up[2] * Math.Sin(w)) * r); int from = m.Count;
            for (int e = 0; e < 2; e++) for (int k = 0; k < sides; k++) { double w = 2 * Math.PI * k / sides; m.Corner(On(w, e == 0 ? r0 : r1, e * length), C(side[0] * Math.Cos(w) + up[0] * Math.Sin(w), side[1] * Math.Cos(w) + up[1] * Math.Sin(w), side[2] * Math.Cos(w) + up[2] * Math.Sin(w)), c); }
            for (int k = 0; k < sides; k++) { int n = (k + 1) % sides; m.Face(from + k, from + n, from + sides + k); m.Face(from + n, from + sides + n, from + sides + k); }
            for (int e = 0; e < 2; e++) { var g = e == 0 ? C(-d[0], -d[1], -d[2]) : d; int mid = m.Corner(On(0, 0, e * length), g, end ?? c, 1.05); for (int k = 0; k < sides; k++) m.Corner(On(2 * Math.PI * k / sides, e == 0 ? r0 : r1, e * length), g, end ?? c, 1); for (int k = 0; k < sides; k++) m.Face(mid, mid + 1 + k, mid + 1 + (k + 1) % sides); }
        }

        static void Telescope(Sculpt m)
        {
            double[] eye = { .62, .447, .252 }, d = Sculpt.Unit(C(0, .172, .384)); double[] On(double u) => C(eye[0], eye[1] + d[1] * u, eye[2] + d[2] * u);
            Drum(m, On(0), d, .03, .030, .024, DARK, 12); Drum(m, On(.02), d, .15, .027, .027, SHINE); Drum(m, On(.15), d, .16, .037, .037, BRASS); Drum(m, On(.29), d, .19, .048, .048, BRASS); foreach (var (u, r) in new[] { (.145, .042), (.285, .053), (.455, .056) }) Drum(m, On(u), d, .022, r, r, SHINE); Drum(m, On(.476), d, .003, .046, .046, C(.20, .38, .48), 14, C(.24, .46, .58));
            var hub = On(.235); hub[1] -= .055; Drum(m, C(hub[0], hub[1] - .02, hub[2]), C(0, 1, 0), .05, .028, .024, DARK, 10);
            for (int k = 0; k < 3; k++) { double w = Math.PI / 2 + 2 * Math.PI * k / 3; var foot = C(hub[0] + Math.Cos(w) * .19, 0, hub[2] + Math.Sin(w) * .19); Rod(m, C(hub[0] + Math.Cos(w) * .02, hub[1], hub[2] + Math.Sin(w) * .02), foot, .015, .012, WOOD); Drum(m, C(foot[0], 0, foot[2]), C(0, 1, 0), .03, .016, .015, BRASS, 8); var at = C(hub[0] + Math.Cos(w) * .10, hub[1] * .53, hub[2] + Math.Sin(w) * .10); Rod(m, C(hub[0], hub[1] * .53, hub[2]), at, .006, .006, BRASS, 5); }
        }

        static void Ladder(Sculpt m)
        {
            // from the grass beside the door up to the platform's rail
            double[] low = { .30, 0, .93 }, high = { .30, 1.86, .60 }; double[] On(double u, double x) => C(low[0] + x, low[1] + (high[1] - low[1]) * u, low[2] + (high[2] - low[2]) * u);
            foreach (double x in new[] { -.125, .125 }) Rod(m, On(0, x), On(1, x), .021, .018, WOOD, 7); for (int k = 0; k < 13; k++) { double u = (k + .8) / 13.6; Rod(m, On(u, -.135), On(u, .135), .0135, .0135, PALE, 6, .9 + .2 * Sculpt.Dice(k, 3)); }
        }

        static void Saw(Sculpt m, Sculpt.Part q)
        {
            const int N = 24; double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2) + .012, r = .30, half = .009;
            for (int e = -1; e <= 1; e += 2)
            {
                var g = C(0, 0, e); int mid = m.Corner(C(x, y, z + e * half), g, STEEL, 1.05), from = m.Count; for (int k = 0; k < N; k++) { double w = 2 * Math.PI * k / N; m.Corner(C(x + Math.Cos(w) * r * .86, y + Math.Sin(w) * r * .86, z + e * half), g, STEEL, .86 + .2 * (k & 1)); } for (int k = 0; k < N; k++) m.Face(mid, from + k, from + (k + 1) % N);
                for (int k = 0; k < N; k++) { double w = 2 * Math.PI * (k + 1.12) / N; int tip = m.Corner(C(x + Math.Cos(w) * r, y + Math.Sin(w) * r, z + e * half * .4), g, STEEL, 1.2); m.Face(from + k, from + (k + 1) % N, tip); }
            }
            Drum(m, C(x, y, z - .03), C(0, 0, 1), .062, .075, .072, C(.34, .08, .05), 14); Drum(m, C(x, y, z), C(0, 0, 1), .055, .024, .022, DARK, 8);
        }

        static void Scarecrow(Sculpt m, double x, double z)
        {
            // the crossbar lies along x at .6; the shirt hangs on it
            double[] X = { .075, .105, .10, .135 }, Y = { .665, .60, .47, .33 }, Z = { .045, .062, .060, .080 }; const int N = 12; int from = m.Count;
            for (int u = 0; u < 4; u++) for (int k = 0; k < N; k++) { double w = 2 * Math.PI * k / N, fold = u == 3 ? 1 + .10 * Math.Cos(w * 4) : 1; m.Corner(C(x + Math.Cos(w) * X[u] * fold, Y[u] + (u == 3 ? .014 * Math.Sin(w * 3) : 0), z + Math.Sin(w) * Z[u] * fold), C(Math.Cos(w) * Z[u], .02, Math.Sin(w) * X[u]), SHIRT, u == 3 ? .8 : .95 + .1 * (u & 1)); }
            for (int u = 0; u < 3; u++) for (int k = 0; k < N; k++) { int a = from + u * N + k, b = from + u * N + (k + 1) % N; m.Face(a, b, a + N); m.Face(b, b + N, a + N); }
            foreach (int s in new[] { -1, 1 })
            {
                m.Stick(new[] { C(x + s * .07, .625, z), C(x + s * .15, .605, z), C(x + s * .225, .585, z) }, new[] { .050, .046, .050 }, SHIRT, t => 1 - .12 * t, 9);
                for (int k = 0; k < 9; k++) { double w = 2 * Math.PI * k / 9; Straw(m, C(x + s * .222, .585 + Math.Sin(w) * .02, z + Math.Cos(w) * .02), C(s * 1.0, Math.Sin(w) * .55 - .25, Math.Cos(w) * .55), .075 + .03 * Sculpt.Dice(k, s + 4)); }
            }
            for (int k = 0; k < 12; k++) { double w = 2 * Math.PI * k / 12; Straw(m, C(x + Math.Cos(w) * .05, .70, z + Math.Sin(w) * .035), C(Math.Cos(w), -.25 + .4 * Sculpt.Dice(k, 2), Math.Sin(w)), .06 + .03 * Sculpt.Dice(k, 9)); Straw(m, C(x + Math.Cos(w) * .10, .35, z + Math.Sin(w) * .055), C(Math.Cos(w) * .5, -1, Math.Sin(w) * .5), .055 + .03 * Sculpt.Dice(k, 5)); }
            Drum(m, C(x + .05, .47, z + .055), C(.18, 0, 1), .012, .030, .030, PATCH, 4);
            // the head of sackcloth, its eyes, nose and mouth, and the hat
            Ball(m, C(x, .80, z), .088, SACK); foreach (int s in new[] { -1, 1 }) Ball(m, C(x + s * .034, .815, z + .077), .0125, DARK, 6, 4); Drum(m, C(x, .797, z + .078), C(0, .1, 1), .055, .014, .002, C(.95, .42, .06), 7); for (int k = -2; k <= 2; k++) Ball(m, C(x + k * .014, .765 + .0022 * k * k, z + .078), .0055, DARK, 5, 3);
            double[] R = { .165, .160, .088, .080, .062, .012 }, H = { .845, .857, .872, .935, .972, .985 }; int top = m.Count; const int B = 14; for (int u = 0; u < R.Length; u++) for (int k = 0; k < B; k++) { double w = 2 * Math.PI * k / B, r = R[u] * (u < 2 ? 1 + .06 * Math.Sin(w * 3 + 1) : 1); m.Corner(C(x + .008 * u + Math.Cos(w) * r, H[u] + (u < 2 ? .012 * Math.Sin(w * 2) : 0), z + Math.Sin(w) * r), C(Math.Cos(w), u == 0 ? -.4 : u < 2 || u > 3 ? 1.4 : .35, Math.Sin(w)), u == 2 || u == 3 ? STRAW : STRAW, u == 0 ? .6 : .92 + .12 * (k & 1)); }
            for (int u = 0; u + 1 < R.Length; u++) for (int k = 0; k < B; k++) { int a = top + u * B + k, b = top + u * B + (k + 1) % B; m.Face(a, b, a + B); m.Face(b, b + B, a + B); } int low = m.Count; m.Corner(C(x, .85, z), C(0, -1, 0), STRAW, .5); for (int k = 0; k < B; k++) { double w = 2 * Math.PI * k / B; m.Corner(C(x + Math.Cos(w) * .16, .846, z + Math.Sin(w) * .16), C(0, -1, 0), STRAW, .55); } for (int k = 0; k < B; k++) m.Face(low, low + 1 + k, low + 1 + (k + 1) % B);
            Drum(m, C(x + .016, .876, z), C(.02, 1, 0), .024, .0895, .0875, PATCH, 14);
        }
        static void Straw(Sculpt m, double[] foot, double[] d, double l) => Crowns.Blade(m, foot, Sculpt.Unit(d), C(d[0] * .2, .9, d[2] * .2 + .3), l, STRAW, .85 + .35 * Sculpt.Dice(foot[0] * 91, foot[2] * 57 + d[1]));

        static void Ball(Sculpt m, double[] at, double r, double[] c, int around = 12, int up = 7)
        {
            int from = m.Count; for (int u = 0; u <= up; u++) for (int k = 0; k < around; k++) { double a = Math.PI * (.04 + .92 * u / up), w = 2 * Math.PI * (k + .5 * (u & 1)) / around; var d = C(Math.Sin(a) * Math.Cos(w), Math.Cos(a), Math.Sin(a) * Math.Sin(w)); m.Corner(C(at[0] + d[0] * r, at[1] + d[1] * r, at[2] + d[2] * r), d, c, .95 + .08 * d[1]); }
            for (int u = 0; u < up; u++) for (int k = 0; k < around; k++) { int a = from + u * around + k, b = from + u * around + (k + 1) % around; m.Face(a, b, a + around); m.Face(b, b + around, a + around); } for (int k = 1; k + 1 < around; k++) { m.Face(from, from + k, from + k + 1); int e = from + up * around; m.Face(e, e + k, e + k + 1); }
        }

        static void Ring(Sculpt m, double y, double r, double thick, double[] c, int parts)
        {
            const int S = 5; int from = m.Count; for (int k = 0; k < parts; k++) for (int s = 0; s < S; s++) { double w = 2 * Math.PI * k / parts, q = 2 * Math.PI * s / S + .3; var g = C(Math.Cos(w) * Math.Cos(q), Math.Sin(q), Math.Sin(w) * Math.Cos(q)); m.Corner(C(Math.Cos(w) * r + g[0] * thick, y + g[1] * thick, Math.Sin(w) * r + g[2] * thick), g, c, .95 + .1 * g[1]); }
            for (int k = 0; k < parts; k++) for (int s = 0; s < S; s++) { int a = from + k * S + s, b = from + k * S + (s + 1) % S, a2 = from + (k + 1) % parts * S + s, b2 = from + (k + 1) % parts * S + (s + 1) % S; m.Face(a, b, a2); m.Face(b, b2, a2); }
        }

        // the eight lit panes of the lighthouse's lamp room, as Joinery.Glow gives them
        public static List<double[]> LampPanes() { var r = new List<double[]>(); for (int k = 0; k < 8; k++) { double w = 2 * Math.PI * k / 8; r.Add(C(Math.Sin(w) * .211, 1.925, Math.Cos(w) * .211, w, .162, .28)); } return r; }

        static void Lamp(Sculpt m)
        {
            for (int k = 0; k < 8; k++) { double w = 2 * Math.PI * (k + .5) / 8; Rod(m, C(Math.Cos(w) * .222, 1.765, Math.Sin(w) * .222), C(Math.Cos(w) * .222, 2.085, Math.Sin(w) * .222), .012, .012, CREAM, 5); } Ring(m, 1.785, .224, .014, CREAM, 16); Ring(m, 1.93, .223, .008, CREAM, 16);
            for (int k = 0; k < 14; k++) { double w = 2 * Math.PI * k / 14; Rod(m, C(Math.Cos(w) * .418, 1.765, Math.Sin(w) * .418), C(Math.Cos(w) * .418, 1.915, Math.Sin(w) * .418), .009, .009, CREAM, 5); } Ring(m, 1.915, .418, .012, CREAM, 28); Ring(m, 1.845, .418, .006, CREAM, 28);
            Ball(m, C(0, 2.40, 0), .034, SHINE, 10, 6); Rod(m, C(0, 2.42, 0), C(0, 2.55, 0), .007, .003, DARK, 5);
        }

        // bricks round the oven's mouth, whose floor is at y
        static void Arch(Sculpt m, double x, double y, double z)
        {
            const int N = 9; for (int k = 0; k < N; k++) { double w = Math.PI * (k + .5) / N, r = .130, wide = .040; double[] d = { Math.Cos(w), Math.Sin(w), 0 }, t = { -d[1], d[0], 0 }; Brick(m, C(x + d[0] * r, y + d[1] * r, z), d, t, .026, wide * .47, .034, .85 + .35 * Sculpt.Dice(k, 7)); }
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 2; k++) Brick(m, C(x + s * .130, y - .022 - .044 * k, z), C(s, 0, 0), C(0, 1, 0), .026, .019, .034, .85 + .35 * Sculpt.Dice(k, s + 9));
        }
        static void Brick(Sculpt m, double[] at, double[] d, double[] t, double hd, double ht, double hz, double light)
        {
            double[] On(double a, double b, double c) => C(at[0] + d[0] * hd * a + t[0] * ht * b, at[1] + d[1] * hd * a + t[1] * ht * b, at[2] + hz * c); void Side(double[] g, double l, params double[][] q) { int k = m.Count; foreach (var v in q) m.Corner(v, g, BRICK, light * l); m.Face(k, k + 1, k + 2); m.Face(k, k + 2, k + 3); }
            Side(C(0, 0, 1), 1, On(-1, -1, 1), On(1, -1, 1), On(1, 1, 1), On(-1, 1, 1)); foreach (int s in new[] { -1, 1 }) { Side(C(d[0] * s, d[1] * s, 0), .95, On(s, -1, -1), On(s, 1, -1), On(s, 1, 1), On(s, -1, 1)); Side(C(t[0] * s, t[1] * s, 0), .8, On(-1, s, -1), On(1, s, -1), On(1, s, 1), On(-1, s, 1)); }
        }

        static void Cap(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), z = q.Mid(2), y = q.Hi[1]; void Slab(double h, double y0, double y1, double[] c, double l) { double[] X = { 1, 0 }; int k; void Side(double[] g, double e, params double[][] v) { k = m.Count; foreach (var n in v) m.Corner(n, g, c, l * e); m.Face(k, k + 1, k + 2); m.Face(k, k + 2, k + 3); } Side(C(0, 1, 0), 1.1, C(x - h, y1, z - h), C(x + h, y1, z - h), C(x + h, y1, z + h), C(x - h, y1, z + h)); foreach (int s in new[] { -1, 1 }) { Side(C(s, 0, 0), .9, C(x + s * h, y0, z - h), C(x + s * h, y1, z - h), C(x + s * h, y1, z + h), C(x + s * h, y0, z + h)); Side(C(0, 0, s), 1, C(x - h, y0, z + s * h), C(x + h, y0, z + s * h), C(x + h, y1, z + s * h), C(x - h, y1, z + s * h)); } }
            Slab(.112, y - .075, y - .035, BRICK, 1); Slab(.122, y - .02, y + .022, BRICK, 1.15); Drum(m, C(x, y + .02, z), C(0, 1, 0), .07, .062, .052, C(.52, .20, .10), 12, DARK);
        }
    }
}
