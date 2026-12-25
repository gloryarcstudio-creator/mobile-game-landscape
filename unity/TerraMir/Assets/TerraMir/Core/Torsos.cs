// Step U763: the trunks of four-legged animals. The page's deer, cows, goats and horses are long boxes on four legs; Rounding took the edges off, the boxes stayed. Here such a box is bent into a
// trunk: round across, a full rump, a back that dips a little, withers over the front legs, a deep chest and a belly drawn up before the hind legs (less so in a heavy animal on short legs), and
// the legs widen into thighs where they leave it. The whole space round the box is bent, not the box alone, so that the neck, the tail, the patches of the coat and the legs stay where they join it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Torsos
    {
        public static bool Works = true;               // false: the boxes, for a picture before and after
        const double ROUND = 2.15, EDGE = .5, ALONG = .3, REACH = .8, THIGH = .85, FORE = .45, TIP = 1.5, TOP = .1, PROUD = .05;       // how round across (2: a circle; more: a box); the longest edge, of the trunk's least half; it bends less along than across; how far beside the trunk the bending ends, of its halves; how much wider the hind and the fore legs are on top; how long its round ends are, of its least half; how much narrower it is on top; how far a stripe stands out
        // along the trunk from the rump (-1) to the chest (1): back, belly and side of a slender animal, belly and side of a heavy one, of the box's halves
        static readonly double[,] LINE = { { -1.0, .94, .72, .92, .86, .94 }, { -.72, 1.0, .75, .99, .96, 1.01 }, { -.45, 1.0, .78, 1.0, 1.02, 1.07 }, { -.05, .93, .93, .97, 1.08, 1.12 }, { .35, .98, 1.06, 1.01, 1.05, 1.08 }, { .62, 1.06, 1.09, 1.04, 1.02, 1.05 }, { .85, 1.03, 1.03, .99, .98, .99 }, { 1.0, .97, .96, .93, .94, .93 } };

        // the box that is a trunk: the largest one, longer than wide, on three legs at least. -1: none. of: Limbs.Find
        public static int Find(List<double[][]> boxes, int[] of)
        {
            int best = -1; double most = 0; for (int k = 0; k < boxes.Count; k++) { var b = boxes[k]; double v = Rounding.Wide(b, 0) * Rounding.Up(b) * Rounding.Wide(b, 2); if (of[k] < 0 && v > most) { most = v; best = k; } } if (best < 0) return -1;
            var t = boxes[best]; double w = Rounding.Wide(t, 0), h = Rounding.Up(t), d = Rounding.Wide(t, 2), wide = Math.Min(w, d); if (Math.Max(w, d) < 1.3 * wide || h < .45 * wide || h > 1.9 * wide || !Level(t)) return -1; int under = 0; for (int k = 0; k < boxes.Count; k++) if (of[k] == k && Below(boxes[k], t)) under++; return under >= 3 ? best : -1;
        }
        static bool Below(double[][] leg, double[][] t) => leg[0][1] < t[0][1] && Math.Abs(leg[0][0] - t[0][0]) < 1.1 * Rounding.Wide(t, 0) && Math.Abs(leg[0][2] - t[0][2]) < 1.1 * Rounding.Wide(t, 2);
        // it lies along x or z and does not lean
        static bool Level(double[][] t) { for (int i = 1; i < 4; i++) { double l = Math.Abs(t[i][0]) + Math.Abs(t[i][1]) + Math.Abs(t[i][2]); if (Math.Max(Math.Abs(t[i][0]), Math.Max(Math.Abs(t[i][1]), Math.Abs(t[i][2]))) < .97 * l) return false; } return true; }

        // the stripes laid on a piglet's sides and back: they stand out of it only a little
        public static void Press(List<double[][]> boxes)
        {
            double[][] t = null; double most = 0; foreach (var b in boxes) { double v = Rounding.Wide(b, 0) * Rounding.Up(b) * Rounding.Wide(b, 2); if (v > most) { most = v; t = b; } } if (t == null || !Level(t)) return;
            foreach (var b in boxes) for (int i = 0; i < 3 && b != t; i++) { double thin = Rounding.Wide(b, i), at = b[0][i] - t[0][i], face = Rounding.Wide(t, i), over = Math.Abs(at) + thin - face; if (thin > .3 * Rounding.Wide(b, (i + 1) % 3) && thin > .3 * Rounding.Wide(b, (i + 2) % 3) || thin > .25 * face || Math.Abs(at) < .8 * face || over <= PROUD * face || Rounding.Wide(b, 0) * Rounding.Wide(b, 1) * Rounding.Wide(b, 2) > .1 * most || Math.Max(Rounding.Wide(b, 0), Rounding.Wide(b, 2)) < .5 * Math.Max(Rounding.Wide(t, 0), Rounding.Wide(t, 2))) continue; b[0][i] -= Math.Sign(at) * (over - PROUD * face); break; }
        }

        sealed class Bend
        {
            public double[] O; public double U, V, W, R, Heavy, Front = 1; public bool Z; public readonly List<double[]> Legs = new List<double[]>();      // halves along, across and up; legs: along, across, half as wide, top, foot, how much
            static double At(double u, int row) { int n = LINE.GetLength(0), i = 1; if (u <= LINE[0, 0]) return LINE[0, row]; if (u >= LINE[n - 1, 0]) return LINE[n - 1, row]; while (LINE[i, 0] < u) i++; double x0 = LINE[i - 1, 0], x1 = LINE[i, 0], y0 = LINE[i - 1, row], y1 = LINE[i, row], t = (u - x0) / (x1 - x0), s0 = Slope(i - 1, row) * (x1 - x0), s1 = Slope(i, row) * (x1 - x0); return y0 + t * (s0 + t * (3 * (y1 - y0) - 2 * s0 - s1 + t * (2 * (y0 - y1) + s0 + s1))); }
            static double Slope(int i, int row) { int a = Math.Max(0, i - 1), b = Math.Min(LINE.GetLength(0) - 1, i + 1); return (LINE[b, row] - LINE[a, row]) / (LINE[b, 0] - LINE[a, 0]); }
            static double Fade(double over, double reach) { double t = Math.Max(0, Math.Min(1, 1 - over / reach)); return t * t * (3 - 2 * t); }

            // how far it is to the edge of a rectangle with round corners (its halves v, w, their radius r) in the direction x, y
            static double Rim(double x, double y, double v, double w, double r) { double cx = v - r, cy = w - r; if (x * w <= y * cx) return w / y; if (y * v <= x * cy) return v / x; double dot = x * cx + y * cy; return dot + Math.Sqrt(Math.Max(0, dot * dot - cx * cx - cy * cy + r * r)); }

            public void Go(double x, double y, double z, double[] r)
            {
                double a = (Z ? z - O[2] : x - O[0]) * Front, b = Z ? x - O[0] : z - O[2], c = y - O[1], A = a, B = b;
                foreach (var l in Legs)
                {
                    double at = (l[3] - y) / (l[3] - l[4]); if (at > .5 || at < -.25) continue; double da = a - l[0], db = b - l[1], far = (da * da + db * db) / (l[2] * l[2] * 5); if (far > 6) continue; double k = l[5] * Math.Exp(-far) * (at < 0 ? 1 + at * 4 : (1 - 2 * at) * (1 - 2 * at)); A += da * k; B += db * k * .35;
                }
                a = A; b = B; double u = a / U, v = b / V, w = c / W, m = Math.Sqrt(b * b + c * c), near = Fade(Math.Max(0, Math.Abs(v) - 1), REACH) * Fade(Math.Max(0, Math.Abs(w) - 1), REACH) * Fade(Math.Max(0, Math.Abs(u) - 1.02), .5);
                if (near > 0 && m > 1e-9)
                {
                    // the box, its edges round, and the round shape in this direction
                    double x1 = Math.Abs(b) / m, y1 = Math.Abs(c) / m, box = Rim(x1, y1, V, W, R);
                    double out1 = m / box, round = 1 + (Math.Pow(Math.Pow(x1 / V, ROUND) + Math.Pow(y1 / W, ROUND), -1 / ROUND) / box - 1) * near, up = c > 0 ? At(u, 1) : At(u, 2) + (At(u, 4) - At(u, 2)) * Heavy, side = At(u, 3) + (At(u, 5) - At(u, 3)) * Heavy;
                    double least = Math.Min(V, W), tip = Math.Min(U, TIP * least), over = Math.Abs(a) - (U - tip), r1 = out1 * least, l = Math.Sqrt(over * over + r1 * r1), full = 1;
                    if (over > 0 && l > 1e-9) { double dx = over / l, dy = r1 / l, edge = Rim(dx, dy, tip, least, Math.Min(R, .98 * least)); full = 1 + (1 / Math.Pow(Math.Pow(dx / tip, 2.2) + Math.Pow(dy / least, 2.2), 1 / 2.2) / edge - 1) * near; a = Math.Sign(a) * (U - tip + over * full); round *= full; }
                    // above and below the middle the lines run into each other
                    double t = Math.Max(0, Math.Min(1, w / .5 + .5)); t = t * t * (3 - 2 * t); up = (At(u, 2) + (At(u, 4) - At(u, 2)) * Heavy) * (1 - t) + At(u, 1) * t; b *= round * (1 + (side * (1 - TOP * Math.Max(-.4, Math.Min(1, w))) - 1) * near); c *= round * (1 + (up - 1) * near);
                }
                a *= Front; r[0] = O[0] + (Z ? b : a); r[1] = O[1] + c; r[2] = O[2] + (Z ? a : b);
            }
        }

        // c, tri: the finished model, s numbers a corner: where, light, colour
        public static bool Shape(List<float> c, List<int> tri, int s, List<double[][]> boxes, int[] of, double share)
        {
            if (!Works || of == null) return false; int k = Find(boxes, of); if (k < 0) return false; var t = boxes[k]; double w = Rounding.Wide(t, 0), h = Rounding.Up(t), d = Rounding.Wide(t, 2); var g = new Bend { O = t[0], Z = d > w, U = Math.Max(w, d), V = Math.Min(w, d), W = h, R = Math.Min(.98 * Math.Min(Math.Min(w, d), h), Rounding.Bevel(t[1], t[2], t[3], share)) };
            double front = 0, legs = 0; int n = 0; for (int i = 0; i < c.Count; i += s) if (c[i + 1] > t[0][1] + 1.35 * h) front += c[i + (g.Z ? 2 : 0)] - t[0][g.Z ? 2 : 0]; if (front < 0) g.Front = -1;
            for (int i = 0; i < boxes.Count; i++) if (of[i] == i && Below(boxes[i], t)) { var b = boxes[i]; double along = (b[0][g.Z ? 2 : 0] - t[0][g.Z ? 2 : 0]) * g.Front, up = Rounding.Up(b); legs += t[0][1] - h - (b[0][1] - up); n++; g.Legs.Add(new[] { along, b[0][g.Z ? 0 : 2] - t[0][g.Z ? 0 : 2], .5 * (Rounding.Wide(b, 0) + Rounding.Wide(b, 2)), Math.Min(b[0][1] + up, t[0][1] - .6 * h), b[0][1] - up, along < 0 ? THIGH : FORE }); }
            g.Heavy = Math.Max(0, Math.Min(1, (2.1 - legs / n / h) / 1.0)); double edge = EDGE * Math.Min(g.V, g.W); for (int i = 0; i < 5 && Split(c, tri, s, g, edge); i++) ;
            const double E = 1e-4; double[] p = new double[3], a = new double[3], b0 = new double[3], c0 = new double[3];
            for (int i = 0; i < c.Count; i += s)
            {
                double x = c[i], y = c[i + 1], z = c[i + 2], nx = c[i + 3], ny = c[i + 4], nz = c[i + 5]; g.Go(x, y, z, p); if (Math.Abs(p[0] - x) + Math.Abs(p[1] - y) + Math.Abs(p[2] - z) < 1e-7) continue; g.Go(x + E, y, z, a); g.Go(x, y + E, z, b0); g.Go(x, y, z + E, c0); for (int q = 0; q < 3; q++) { a[q] = (a[q] - p[q]) / E; b0[q] = (b0[q] - p[q]) / E; c0[q] = (c0[q] - p[q]) / E; }
                var bc = Rounding.Cross(b0, c0); var ca = Rounding.Cross(c0, a); var ab = Rounding.Cross(a, b0); double X = bc[0] * nx + ca[0] * ny + ab[0] * nz, Y = bc[1] * nx + ca[1] * ny + ab[1] * nz, Q = bc[2] * nx + ca[2] * ny + ab[2] * nz, l = Math.Sqrt(X * X + Y * Y + Q * Q); for (int q = 0; q < 3; q++) c[i + q] = (float)p[q]; if (l < 1e-9) continue; c[i + 3] = (float)(X / l); c[i + 4] = (float)(Y / l); c[i + 5] = (float)(Q / l);
            }
            return true;
        }

        // long edges near the trunk are halved, so that it can bend there
        static bool Split(List<float> c, List<int> tri, int s, Bend g, double most)
        {
            var mid = new Dictionary<long, int>(); var made = new List<int>(tri.Count * 2); bool any = false; var m = new int[3];
            int Half(int a, int b)
            {
                if (a > b) (a, b) = (b, a); long key = TerraMath.Apart((long)a << 32 | (uint)b); if (mid.TryGetValue(key, out int o)) return o; o = -1; double dx = c[a * s] - (double)c[b * s], dy = c[a * s + 1] - (double)c[b * s + 1], dz = c[a * s + 2] - (double)c[b * s + 2], x = (c[a * s] + (double)c[b * s]) / 2 - g.O[0], y = (c[a * s + 1] + (double)c[b * s + 1]) / 2 - g.O[1], z = (c[a * s + 2] + (double)c[b * s + 2]) / 2 - g.O[2];
                if ((g.Z ? dx * dx + dz * dz * ALONG : dx * dx * ALONG + dz * dz) + dy * dy > most * most && Math.Abs(g.Z ? z : x) < 1.2 * g.U && Math.Abs(g.Z ? x : z) < 1.4 * g.V && Math.Abs(y) < 1.6 * g.W)
                { any = true; o = c.Count / s; for (int i = 0; i < s; i++) c.Add((float)((c[a * s + i] + (double)c[b * s + i]) * .5)); double nx = c[o * s + 3], ny = c[o * s + 4], nz = c[o * s + 5], l = Math.Sqrt(nx * nx + ny * ny + nz * nz); if (l > 1e-6) { c[o * s + 3] = (float)(nx / l); c[o * s + 4] = (float)(ny / l); c[o * s + 5] = (float)(nz / l); } }
                mid[key] = o; return o;
            }
            for (int t = 0; t + 2 < tri.Count; t += 3)
            {
                int a = tri[t], b = tri[t + 1], d = tri[t + 2]; m[0] = Half(a, b); m[1] = Half(b, d); m[2] = Half(d, a); int cuts = (m[0] >= 0 ? 1 : 0) + (m[1] >= 0 ? 1 : 0) + (m[2] >= 0 ? 1 : 0); void Add(int i, int j, int k) { made.Add(i); made.Add(j); made.Add(k); }
                if (cuts == 0) { Add(a, b, d); continue; } if (cuts == 3) { Add(a, m[0], m[2]); Add(m[0], b, m[1]); Add(m[1], d, m[2]); Add(m[0], m[1], m[2]); continue; }
                while (cuts == 1 ? m[0] < 0 : m[2] >= 0) { (a, b, d) = (b, d, a); (m[0], m[1], m[2]) = (m[1], m[2], m[0]); }     // the cut edge first, or the whole one last
                if (cuts == 1) { Add(a, m[0], d); Add(m[0], b, d); } else { Add(a, m[0], m[1]); Add(m[0], b, m[1]); Add(a, m[1], d); }
            }
            tri.Clear(); tri.AddRange(made); return any;
        }
    }
}
