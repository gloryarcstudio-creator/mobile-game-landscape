// Step U748: ears, horns, eyes, noses and spots of the animals. On the page each of them is a little box. Beside a smooth skin (Core/Skins) a box looks like a box, so an ear becomes a leaf that
// starts in the head, a horn and a beak get thinner to their end, an eye and a nose are round (the eye with a light in it), a spot is an oval that lies on the skin, a hen's comb has three points.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Features
    {
        public enum Kind { None, Bead, Eye, Spot, Ear, Lop, Horn, Beak, Comb }
        const int AROUND = 8; const double GAP = 3.5;       // a horn or an ear whose foot hangs so far over the round head, of half its width, comes down to it

        // How far down (0: at the skin), how wide, how thick
        static readonly double[,] EAR = { { 0, .70, 1 }, { .16, .98, 1 }, { .40, 1.20, .95 }, { .64, 1.06, .8 }, { .84, .74, .6 }, { .95, .40, .4 }, { 1, .14, .2 } }, LOP = { { 0, .60, .8 }, { .18, .86, 1 }, { .48, 1.04, 1 }, { .78, .98, .9 }, { .93, .68, .7 }, { 1, .30, .3 } },
            HORN = { { 0, 1.12, 1.12 }, { .3, 1.02, 1.02 }, { .6, .80, .80 }, { .84, .54, .54 }, { .96, .32, .32 }, { 1, .14, .14 } }, BEAK = { { 0, 1.10, 1.10 }, { .35, .98, .98 }, { .7, .72, .74 }, { .92, .44, .48 }, { 1, .20, .22 } };

        // b: the box (o, a, b, c, its shortest half first); d: how far its middle is outside the skin, g: the way out there; ends: how far its two long ends are outside (against the axis, along it);
        // pair: it has a twin on the other side; large: half of what the body measures; dark, red: its colour
        public static Kind Of(double[][] b, double d, double[] g, double[] ends, bool pair, double large, bool dark, bool red)
        {
            double h0 = Long(b[1]), h1 = Long(b[2]), h2 = Long(b[3]); if (h1 > .75 * large || h2 > 1.6 * large || d < -.9 * h0 || d > 1.2 * h2 + h0 && !(pair && Math.Min(ends[0], ends[1]) < GAP * h1 && d < 2.2 * h2)) return Kind.None;
            double along = Math.Abs(Rounding.Dot(b[3], g)) / h2, flat = Math.Abs(Rounding.Dot(b[1], g)) / h0; bool stands = pair && Math.Max(ends[0], ends[1]) > .4 * h2;
            if (h2 < 2.4 * h0 && !(stands && h2 > 1.7 * h0 && along > .6)) return pair && dark && h2 < .3 * large ? Kind.Eye : Kind.Bead;
            if (flat > .75 && h0 < .5 * h1 && h2 < 4.5 * h1 && Math.Abs(d) < Math.Max(1.6 * h0, .7 * h1)) return Kind.Spot; if (red && !pair && g[1] > .6 && h0 < .7 * h1) return Kind.Comb; if (g[1] < -.45 || h2 > 7 * h1) return Kind.None;
            if (stands) return h0 > .78 * h1 ? Kind.Horn : Kind.Ear; if (pair && h0 < .78 * h1 && Math.Abs(b[3][1]) > .7 * h2 && d > 0) return Kind.Lop;
            return !pair && along > .7 && d > .25 * h2 && h2 < 5 * h1 ? Kind.Beak : Kind.None;
        }

        // the shape in the place of the box; put: takes a corner (where, light) and says its number
        public static void Make(Kind kind, double[][] b, double[] ends, Func<double[], double[], int> put, List<int> tri)
        {
            var o = b[0]; double h1 = Long(b[2]), h2 = Long(b[3]);
            if (kind == Kind.Bead || kind == Kind.Eye) { Ball(o, b[1], b[2], b[3], 1.14, 1.14, 1.14, put, tri); return; } if (kind == Kind.Spot) { Ball(o, b[1], b[2], b[3], 1.25, 1.14, 1.14, put, tri); return; }
            if (kind == Kind.Comb) { for (int k = -1; k <= 1; k++) { var at = new double[3]; for (int i = 0; i < 3; i++) at[i] = o[i] + b[3][i] * .52 * k; double w = k == 0 ? 1.25 : 1; bool up = Math.Abs(b[3][1]) < .6 * h2; Ball(at, b[1], b[2], b[3], .9, up ? w : 1, up ? .5 : .55, put, tri, 6, 4); } return; }
            // it starts at the end that is nearer to the skin, a little way in; an ear that lies along the head hangs down from its upper end
            bool turn = kind == Kind.Lop ? b[3][1] > 0 : ends[1] < ends[0]; double sign = turn ? -1 : 1, root = turn ? ends[1] : ends[0], more = kind == Kind.Lop ? 0 : Math.Max(0, Math.Min(1.2 * h1, root + .5 * h1)); var foot = new double[3]; var axis = new double[3];
            for (int i = 0; i < 3; i++) { double n = b[3][i] / h2 * sign; foot[i] = o[i] - n * (h2 + more); axis[i] = n * (2 * h2 + more); }
            Loft(foot, axis, b[2], b[1], kind == Kind.Ear ? EAR : kind == Kind.Lop ? LOP : kind == Kind.Horn ? HORN : BEAK, put, tri);
        }

        // rings round the axis, joined, with both ends closed
        static void Loft(double[] foot, double[] axis, double[] u, double[] v, double[,] rings, Func<double[], double[], int> put, List<int> tri)
        {
            int n = rings.GetLength(0); double l = Long(axis), hu = Long(u), hv = Long(v); var at = new int[n, AROUND];
            for (int r = 0; r < n; r++) for (int k = 0; k < AROUND; k++)
            {
                int p = Math.Max(0, r - 1), q = Math.Min(n - 1, r + 1); double w = Math.PI * 2 * k / AROUND, x = Math.Cos(w), y = Math.Sin(w), a = rings[r, 1] * hu, b = rings[r, 2] * hv, t = (rings[q, 0] - rings[p, 0]) * l, da = (rings[q, 1] - rings[p, 1]) * hu / t, db = (rings[q, 2] - rings[p, 2]) * hv / t, nu = b * x, nv = a * y, nw = r == n - 1 ? 1.2 * Math.Max(a, b) : -(a * db * y * y + b * da * x * x), m = Math.Sqrt(nu * nu + nv * nv + nw * nw);
                var place = new double[3]; var light = new double[3]; for (int i = 0; i < 3; i++) { place[i] = foot[i] + axis[i] * rings[r, 0] + u[i] * rings[r, 1] * x + v[i] * rings[r, 2] * y; light[i] = (u[i] / hu * nu + v[i] / hv * nv + axis[i] / l * nw) / m; } at[r, k] = put(place, light);
            }
            bool way = Rounding.Dot(Rounding.Cross(u, v), axis) > 0; void Three(int i, int j, int k) { tri.Add(i); if (way) { tri.Add(j); tri.Add(k); } else { tri.Add(k); tri.Add(j); } }
            for (int r = 0; r + 1 < n; r++) for (int k = 0; k < AROUND; k++) { int j = (k + 1) % AROUND; Three(at[r, k], at[r, j], at[r + 1, j]); Three(at[r, k], at[r + 1, j], at[r + 1, k]); } for (int k = 1; k + 1 < AROUND; k++) Three(at[n - 1, 0], at[n - 1, k], at[n - 1, k + 1]);
        }

        // a ball with these halves, so much larger along each
        public static void Ball(double[] o, double[] a, double[] b, double[] c, double wa, double wb, double wc, Func<double[], double[], int> put, List<int> tri, int around = AROUND, int up = 5)
        {
            double la = Rounding.Dot(a, a) * wa, lb = Rounding.Dot(b, b) * wb, lc = Rounding.Dot(c, c) * wc; bool way = Rounding.Dot(Rounding.Cross(b, c), a) > 0; var at = new int[up + 1, around];
            for (int j = 0; j <= up; j++) for (int i = 0; i < around; i++)
            {
                if (i > 0 && (j == 0 || j == up)) { at[j, i] = at[j, 0]; continue; } double t = Math.PI * j / up, w = Math.PI * 2 * i / around, x = Math.Cos(t), y = Math.Sin(t) * Math.Cos(w), z = Math.Sin(t) * Math.Sin(w), l = 0; var place = new double[3]; var light = new double[3];
                for (int k = 0; k < 3; k++) { place[k] = o[k] + a[k] * wa * x + b[k] * wb * y + c[k] * wc * z; light[k] = a[k] / la * x + b[k] / lb * y + c[k] / lc * z; l += light[k] * light[k]; } l = Math.Sqrt(l); for (int k = 0; k < 3; k++) light[k] /= l; at[j, i] = put(place, light);
            }
            void Three(int i, int j, int k) { tri.Add(i); if (way) { tri.Add(j); tri.Add(k); } else { tri.Add(k); tri.Add(j); } }
            for (int j = 0; j < up; j++) for (int i = 0; i < around; i++) { int i2 = (i + 1) % around; if (j > 0) Three(at[j, i], at[j + 1, i2], at[j, i2]); if (j + 1 < up) Three(at[j, i], at[j + 1, i], at[j + 1, i2]); }
        }

        internal static double Long(double[] v) => Math.Sqrt(Rounding.Dot(v, v));
    }
}
