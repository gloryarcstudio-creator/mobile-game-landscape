// Step U738: the legs of animals. The page's legs are straight boards; here they are round, wide where they leave the body, slender below the knee and a little wider again at the foot. What lies
// round a leg (a zebra's stripes, the white over an antelope's hoof) becomes a ring that fits it, hooves and paws become round too, and a leg that ended beside a ball of a body reaches into it. A bird's thin legs stay the sticks they are.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Limbs
    {
        public const double SLIM = .0088;              // half the width of a leg that is worth it
        const double PAW = .86;                        // what is fixed to a leg this far down is its hoof or paw
        const int SIDES = 8;
        const double ROUND = 1.06;                     // a ring of eight corners as wide as the board was
        static readonly double[,] SHANK = { { 0, .80 }, { .04, 1.08 }, { .10, 1.20 }, { .22, 1.20 }, { .46, .98 }, { .68, .84 }, { .88, .86 }, { .97, 1.02 }, { 1, .90 } };      // how far down, how wide

        // which of the boxes (o, a, b, c each) are legs (their own number), which lie round one (its number) and which are neither (-1). legs: those that stand under a box of a body
        // (Rounding.Stand); more of them stand under a ball of wool or a barrel, three or more alike down where the model ends (low), or are a model of their own that hangs from the hip
        public static int[] Find(List<double[][]> boxes, bool[] legs, double low)
        {
            var of = new int[boxes.Count]; double High(double[][] q) => q[0][1] + Rounding.Up(q); double Thick(double[][] q) => Rounding.Wide(q, 0) + Rounding.Wide(q, 2);
            bool Tall(double[][] q) { double h = Rounding.Up(q), w = Rounding.Wide(q, 0), d = Rounding.Wide(q, 2); return h > 1.4 * Math.Max(w, d) && Math.Min(w, d) > .55 * Math.Max(w, d) && Math.Min(w, d) >= SLIM && q[0][1] - h - low < .5 * h; }
            for (int i = 0; i < boxes.Count; i++)
            {
                var b = boxes[i]; of[i] = legs[i] ? i : -1; if (legs[i] || !Tall(b)) continue; if (Math.Abs(High(b)) < .006 && High(b) - low > 1.8 * Rounding.Up(b)) { of[i] = i; continue; }
                int alike = 0; foreach (var q in boxes) if (Tall(q) && Math.Abs(Rounding.Up(q) - Rounding.Up(b)) < .15 * Rounding.Up(b) && Math.Abs(Thick(q) - Thick(b)) < .3 * Thick(b)) alike++; if (alike >= 3) of[i] = i;
            }
            for (int i = 0; i < boxes.Count; i++) for (int k = 0; k < boxes.Count && of[i] < 0; k++)
            {
                if (of[k] != k) continue; var b = boxes[i]; var leg = boxes[k]; double w = Rounding.Wide(leg, 0), d = Rounding.Wide(leg, 2), up = Rounding.Up(leg), off = .2 * Math.Min(w, d); double at = Down(b, leg);
                if (at > PAW) { if (at < 1.06 && Math.Abs(b[0][0] - leg[0][0]) < .8 * Rounding.Wide(b, 0) && Math.Abs(b[0][2] - leg[0][2]) < .8 * Rounding.Wide(b, 2) && Rounding.Up(b) < .3 * up && Math.Min(Rounding.Wide(b, 0) / w, Rounding.Wide(b, 2) / d) > .6 && Math.Max(Rounding.Wide(b, 0) / w, Rounding.Wide(b, 2) / d) < 2.2) of[i] = k; continue; }
                if (at < .05 || Rounding.Up(b) > .4 * up || Math.Abs(b[0][0] - leg[0][0]) > off + .1 * up || Math.Abs(b[0][2] - leg[0][2]) > off + .1 * up) continue; double x = Rounding.Wide(b, 0) / w, z = Rounding.Wide(b, 2) / d; if (Math.Min(x, z) > .95 && Math.Max(x, z) < 1.4) of[i] = k;
            }
            return of;
        }

        // how far down the leg the box b lies: 0 at the hip, 1 at the ground
        static double Down(double[][] b, double[][] leg) => .5 - (b[0][1] - leg[0][1]) / (2 * Rounding.Up(leg));
        internal static double Girth(double at) => Wide(at) * ROUND;
        static double Wide(double at) { int i = 1; while (i < SHANK.GetLength(0) - 1 && SHANK[i, 0] < at) i++; double t = Math.Max(0, Math.Min(1, (at - SHANK[i - 1, 0]) / (SHANK[i, 0] - SHANK[i - 1, 0]))); return SHANK[i - 1, 1] + (SHANK[i, 1] - SHANK[i - 1, 1]) * t; }

        public static void Leg(double[][] leg, List<float> pos, List<float> nor, List<int> tri)
        {
            int n = SHANK.GetLength(0); var rings = new double[n, 3]; double slope = Slope(leg);
            for (int r = 0; r < n; r++) { int p = Math.Max(0, r - 1), q = Math.Min(n - 1, r + 1); rings[r, 0] = SHANK[r, 0]; rings[r, 1] = SHANK[r, 1]; rings[r, 2] = r == n - 1 ? .9 : -(SHANK[q, 1] - SHANK[p, 1]) / (SHANK[q, 0] - SHANK[p, 0]) * slope; }
            Turn(leg, rings, pos, nor, tri);
        }

        // The top of a leg that is outside the body goes to the nearest place of it and a little way in. rest: the body's triangles, corner after corner, s numbers each
        public static void Reach(double[][] leg, List<float> rest, int s)
        {
            int t = Upright(leg); double up = leg[t][1] > 0 ? 1 : -1, wide = Math.Min(Rounding.Wide(leg, 0), Rounding.Wide(leg, 2)), best = 1.2 * Rounding.Up(leg); best *= best; var top = new double[3]; for (int q = 0; q < 3; q++) top[q] = leg[0][q] + leg[t][q] * up; double[] to = null; int inside = 0;
            for (int k = 0; k + 2 < rest.Count / s; k += 3)
            {
                int a = k * s, b = a + s, c = b + s; double Side(int i, int j) => (rest[j] - rest[i]) * (top[2] - rest[i + 2]) - (rest[j + 2] - rest[i + 2]) * (top[0] - rest[i]);
                double p = Side(a, b), q = Side(b, c), r = Side(c, a), all = p + q + r; if ((p >= 0 && q >= 0 && r >= 0 || p <= 0 && q <= 0 && r <= 0) && all != 0 && (rest[a + 1] * q + rest[b + 1] * r + rest[c + 1] * p) / all > top[1]) inside += rest[a + 4] + rest[b + 4] + rest[c + 4] > 0 ? 1 : -1;
                for (int i = 0; i < 4; i++)                                     // its corners and its middle
                {
                    double x = i < 3 ? rest[a + i * s] : (rest[a] + rest[b] + rest[c]) / 3, y = i < 3 ? rest[a + i * s + 1] : (rest[a + 1] + rest[b + 1] + rest[c + 1]) / 3, z = i < 3 ? rest[a + i * s + 2] : (rest[a + 2] + rest[b + 2] + rest[c + 2]) / 3, l = (x - top[0]) * (x - top[0]) + (y - top[1]) * (y - top[1]) + (z - top[2]) * (z - top[2]);
                    if (l < best && y > top[1] - wide) { best = l; to = new[] { x - rest[a + 3] * wide, y - rest[a + 4] * wide, z - rest[a + 5] * wide }; }
                }
            }
            if (inside > 0 || to == null || to[1] < top[1]) return; for (int q = 0; q < 3; q++) { double foot = leg[0][q] - leg[t][q] * up; leg[0][q] = (to[q] + foot) / 2; leg[t][q] = (to[q] - foot) / 2 * up; }
        }

        // a ring round the leg, or its paw, where the box b was
        public static void Band(double[][] b, double[][] leg, List<float> pos, List<float> nor, List<int> tri)
        {
            if (Down(b, leg) > PAW) { Turn(b, new[,] { { 0, .78, -2 }, { .3, .98, -.7 }, { .75, 1.05, .1 }, { 1, .98, .6 } }, pos, nor, tri); return; }
            double at = Down(b, leg), half = Rounding.Up(b) / (2 * Rounding.Up(leg)), a = Math.Max(0, at - half), z = Math.Min(1, at + half), rim = (z - a) * .2;
            Turn(leg, new[,] { { a, Wide(a) * .98, -1.5 }, { a + rim, Wide(a + rim) * 1.06, -.4 }, { z - rim, Wide(z - rim) * 1.06, .4 }, { z, Wide(z) * .98, 1.5 } }, pos, nor, tri);
        }

        static double Slope(double[][] leg) { double w = 0, h = 0; for (int i = 1; i < 4; i++) { double l = Math.Sqrt(Rounding.Dot(leg[i], leg[i])); if (i == Upright(leg)) h = l; else w += l * .5; } return w * ROUND / (2 * h); }
        static int Upright(double[][] leg) { int t = 1; for (int i = 2; i < 4; i++) if (Math.Abs(leg[i][1]) > Math.Abs(leg[t][1])) t = i; return t; }

        // rings of corners round the leg, joined, with both ends closed. rings: how far down, how wide, how far the light leans down there
        static void Turn(double[][] leg, double[,] rings, List<float> pos, List<float> nor, List<int> tri)
        {
            int t = Upright(leg), n = rings.GetLength(0), first = pos.Count / 3; var o = leg[0]; var down = leg[t]; var u = leg[t % 3 + 1]; var v = leg[(t + 1) % 3 + 1]; double s = down[1] > 0 ? -1 : 1, high = Math.Sqrt(Rounding.Dot(down, down)), wu = Math.Sqrt(Rounding.Dot(u, u)), wv = Math.Sqrt(Rounding.Dot(v, v));
            void Ring(double at, double wide, double lean)
            {
                double l = Math.Sqrt(1 + lean * lean); wide *= ROUND;
                for (int k = 0; k < SIDES; k++) { double w = Math.PI * 2 * (k + .5) / SIDES, x = Math.Cos(w), y = Math.Sin(w); for (int q = 0; q < 3; q++) { pos.Add((float)(o[q] + down[q] * s * (2 * at - 1) + (u[q] * x + v[q] * y) * wide)); nor.Add((float)((u[q] / wu * x + v[q] / wv * y + down[q] * s / high * lean) / l)); } }
            }
            for (int r = 0; r < n; r++) Ring(rings[r, 0], rings[r, 1], rings[r, 2]);
            for (int r = 0; r + 1 < n; r++)
            {
                double mid = rings[r, 0] + rings[r + 1, 0] - 1; var c = new[] { o[0] + down[0] * s * mid, o[1] + down[1] * s * mid, o[2] + down[2] * s * mid };      // a triangle looks away from the leg's middle at its own height
                for (int k = 0; k < SIDES; k++) { int i = first + r * SIDES + k, j = first + r * SIDES + (k + 1) % SIDES; Rounding.Three(tri, i, j, j + SIDES, pos, c, false); Rounding.Three(tri, i, j + SIDES, i + SIDES, pos, c, false); }
            }
            for (int r = 0; r < n; r += n - 1) { int at = pos.Count / 3; Ring(rings[r, 0], rings[r, 1], r == 0 ? -40 : 40); for (int k = 1; k + 1 < SIDES; k++) Rounding.Three(tri, at, at + k, at + k + 1, pos, o, false); }
        }
    }
}
