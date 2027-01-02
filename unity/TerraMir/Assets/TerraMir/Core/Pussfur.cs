// Step U1275: the hair of the cats one strokes (Core/Pussware): at each corner of the skin how long it is and which way it lies. The shader TerraMir/Fur draws the skin and, one over the other, shells of it that are cut up into hairs.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    // a piece of a cat with its hair; Comb: four numbers for each corner: the way the hair lies (1 long) and how long it is
    public sealed class Pussskin { public List<double> Pos, Nor, Col; public List<int> Tri; public double[] Comb; }

    public static partial class Herds
    {
        public const int PUSSBODY = 0, PUSSLEG = 1, PUSSHEAD = 2, PUSSEARL = 3, PUSSEARR = 4, PUSSLIDU = 5, PUSSLIDD = 6, PUSSPIECES = 7;      // the trunk with the haunches, a foreleg, the head, the left and the right ear, an upper and a lower eyelid
        public static Pussskin Pusscoat(int piece, int kind)
        {
            List<double> pos = new List<double>(), nor = new List<double>(), col = new List<double>(); var tri = new List<int>(); var m = new Sculpt(pos, nor, col, tri); switch (piece) { case PUSSBODY: PussBody(m, kind); break; case PUSSLEG: PussLeg(m, kind); break; case PUSSHEAD: PussHead(m, kind); break; case PUSSLIDU: case PUSSLIDD: PussLid(m, kind, piece == PUSSLIDD); break; default: PussEar(m, kind, piece == PUSSEARL ? 1 : -1); break; }
            var r = new Pussskin { Pos = pos, Nor = nor, Col = col, Tri = tri, Comb = new double[m.Count * 4] }; double[] p = new double[3], n = new double[3], way = new double[3]; for (int k = 0; k < m.Count; k++)
            {
                for (int q = 0; q < 3; q++) { p[q] = m.Pos[k * 3 + q]; n[q] = m.Nor[k * 3 + q]; } r.Comb[k * 4 + 3] = Pusshair(piece, p, n, way); for (int q = 0; q < 3; q++) r.Comb[k * 4 + q] = way[q];
            }
            return r;
        }
        static double Off(double[] p, double x, double y, double z) { double a = Math.Abs(p[0]) - x, b = p[1] - y, c = p[2] - z; return Math.Sqrt(a * a + b * b + c * c); }
        // how long the hair is at this place, and the way it lies: from the nose over the head to the back, down the breast and the sides, up the ears
        public static double Pusshair(int piece, double[] p, double[] n, double[] way)
        {
            double x = p[0], y = p[1], z = p[2], ax = Math.Abs(x), far; switch (piece)
            {
                case PUSSBODY: way[0] = x * 3.0 * Ease(.02, .05, y); way[1] = -1; way[2] = -.25 - .6 * Ease(.06, .02, y) * Ease(.2, -.6, n[2]); far = .0096 + .0072 * Ease(.2, .8, n[2]) * Ease(.060, .090, y) * Ease(.036, .020, ax) + .0022 * Ease(.06, .03, y) * Ease(.2, -.5, n[2]); far *= .22 + .78 * Ease(.0030, .0120, Math.Abs(y - (NECKY - .0120 * Math.Cos(Math.Atan2(x, z - .0120))))); far *= Ease(.0, .012, y) * (1 - .78 * Ease(.030, .050, z) * Ease(.034, .016, y)); break;
                case PUSSLIDU: case PUSSLIDD: way[0] = x * 12; way[1] = piece == PUSSLIDU ? 1 : -1; way[2] = 0; far = .0019 * Ease(.16, .34, Math.Abs(Math.Atan2(y, Math.Max(1e-4, z)))); break;
                case PUSSLEG: way[0] = 0; way[1] = -1; way[2] = -.10; far = .0080 * Ease(-.084, -.050, y) + .0016 * Ease(-.090, -.084, y); break;
                case PUSSHEAD:
                    way[0] = x * 1.0; way[1] = y - .0240; way[2] = z - .0760; { double l = Math.Sqrt(way[0] * way[0] + way[1] * way[1] + way[2] * way[2]) + 1e-9; for (int q = 0; q < 3; q++) way[q] /= l; way[1] -= .45 * Ease(.030, .005, y); }
                    far = .0086 + .0066 * Ease(.024, .038, ax) * Ease(.034, .016, y) * Ease(.052, .030, z) + .0035 * Ease(.010, -.014, y); far = .0027 + (far - .0027) * Ease(.0165, .0270, Off(p, PUSSEYE[0], PUSSEYE[1], PUSSEYE[2])) * Ease(.064, .036, z); far *= 1 - .62 * Ease(.048, .056, z) * Ease(.022, .016, ax) * Ease(.019, .014, y); far *= Ease(.0148, .0162, Off(p, PUSSEYE[0], PUSSEYE[1], PUSSEYE[2])) * Ease(.0066, .0090, Off(p, 0, .0215, .0650)); break;
                default: { double s = piece == PUSSEARL ? 1 : -1; way[0] = .34 * s; way[1] = 1; way[2] = 0; far = n[0] * .26 * s + n[2] > .05 ? 0 : .0040 * Ease(.0470, .0300, y); break; }
            }
            double into = way[0] * n[0] + way[1] * n[1] + way[2] * n[2]; for (int q = 0; q < 3; q++) way[q] -= n[q] * into; double w = Math.Sqrt(way[0] * way[0] + way[1] * way[1] + way[2] * way[2]); if (w < 1e-6) { way[0] = way[1] = way[2] = 0; return far; } for (int q = 0; q < 3; q++) way[q] /= w; return far;
        }

        // ---- the tail, which is bent anew in each frame: TAILS rings of TAILW corners along these places. Its colours and the length of its hair stay
        public const int TAILS = 22, TAILW = 14; public static double Pusswide(double t) => .0112 - .0026 * t - (t > .90 ? .0050 * (t - .90) / .10 : 0);
        public static Pussskin Pusstail(int kind)
        {
            double[] coat = PussBase(kind), dim = PussDim(kind), pale = PussPale(kind); var r = new Pussskin { Pos = new List<double>(), Nor = new List<double>(), Col = new List<double>(), Tri = new List<int>(), Comb = new double[(TAILS * TAILW + 1) * 4] }; for (int i = 0; i < TAILS; i++) for (int k = 0; k < TAILW; k++) { double t = i / (TAILS - 1.0); var c = Mix(coat, dim, PussBand(kind) * Math.Max(Ease(0, .6, Math.Sin(t * 44)), Ease(.86, .92, t))); if (kind is 3 or 5) c = Mix(c, pale, .3); for (int q = 0; q < 3; q++) { r.Pos.Add(0); r.Nor.Add(0); r.Col.Add(c[q]); } r.Comb[(i * TAILW + k) * 4 + 3] = .0085 + .0035 * Math.Sin(Math.PI * Math.Min(1, t * 1.1)); }
            for (int q = 0; q < 3; q++) { r.Pos.Add(0); r.Nor.Add(0); r.Col.Add(r.Col[((TAILS - 1) * TAILW) * 3 + q]); } r.Comb[TAILS * TAILW * 4 + 3] = .0085; for (int i = 0; i + 1 < TAILS; i++) for (int k = 0; k < TAILW; k++) { int a = i * TAILW + k, b = i * TAILW + (k + 1) % TAILW; r.Tri.Add(a); r.Tri.Add(b); r.Tri.Add(b + TAILW); r.Tri.Add(a); r.Tri.Add(b + TAILW); r.Tri.Add(a + TAILW); } for (int k = 0; k < TAILW; k++) { int a = (TAILS - 1) * TAILW; r.Tri.Add(a + k); r.Tri.Add(a + (k + 1) % TAILW); r.Tri.Add(TAILS * TAILW); } return r;
        }
        public static void Pussbend(IList<double[]> at, double[] pos, double[] nor, double[] comb, Func<double, double> wides = null)
        {
            double[] side = C(1, 0, 0), up = C(0, 1, 0), on = C(0, 0, 1); for (int i = 0; i < TAILS; i++)
            {
                double[] a = at[Math.Max(0, i - 1)], b = at[Math.Min(TAILS - 1, i + 1)]; on = Sculpt.Unit(C(b[0] - a[0], b[1] - a[1], b[2] - a[2])); if (i == 0) side = Sculpt.Unit(Rounding.Cross(Math.Abs(on[1]) < .9 ? C(0, 1, 0) : C(1, 0, 0), on)); double into = Rounding.Dot(side, on); side = Sculpt.Unit(C(side[0] - on[0] * into, side[1] - on[1] * into, side[2] - on[2] * into)); up = Rounding.Cross(on, side); double wide = wides == null ? Pusswide(i / (TAILS - 1.0)) : wides(i / (TAILS - 1.0));
                for (int k = 0; k < TAILW; k++) { double w = 2 * Math.PI * k / TAILW, c = Math.Cos(w), s = Math.Sin(w); int q = i * TAILW + k; for (int e = 0; e < 3; e++) { double n = side[e] * c + up[e] * s; nor[q * 3 + e] = n; pos[q * 3 + e] = at[i][e] + n * wide; comb[q * 4 + e] = on[e]; } }
            }
            int tip = TAILS * TAILW; for (int e = 0; e < 3; e++) { pos[tip * 3 + e] = at[TAILS - 1][e] + on[e] * (wides == null ? Pusswide(1) : wides(1)) * .9; nor[tip * 3 + e] = on[e]; comb[tip * 4 + e] = 0; }
        }

        // ---- a sheet of hairs seen from above, many of them along each side: r: how high it stands there (0: between two hairs), g: a tint of its own, b: how the hair lies together in locks; it goes on at its edges
        public static byte[] Pussstrands(int size, int many)
        {
            var px = new byte[size * size * 4]; var mid = new double[many * many * 4]; for (int k = 0; k < many * many; k++) { int i = k % many, j = k / many; double lock1 = .5 + .25 * Math.Sin(2 * Math.PI * (i * 7.0 / many) + 2.2 * Math.Sin(2 * Math.PI * j * 3.0 / many)) + .25 * Math.Sin(2 * Math.PI * (j * 6.0 / many) + 2.0 * Math.Sin(2 * Math.PI * i * 4.0 / many)); mid[k * 4] = i + .5 + .7 * (Sculpt.Dice(k, 71) - .5); mid[k * 4 + 1] = j + .5 + .7 * (Sculpt.Dice(k, 72) - .5); mid[k * 4 + 2] = (.50 + .50 * Sculpt.Dice(k, 73)) * (.74 + .26 * lock1); mid[k * 4 + 3] = Sculpt.Dice(k, 74) * .7 + lock1 * .3; }
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                double u = (x + .5) * many / size, v = (y + .5) * many / size, high = 0, tint = .5; int ci = (int)u, cj = (int)v; for (int a = -1; a < 2; a++) for (int b = -1; b < 2; b++) { int i = ci + a, j = cj + b, q = ((i + many) % many + (j + many) % many * many) * 4; double ex = u - (mid[q] + (i < 0 ? -many : i >= many ? many : 0)), ey = v - (mid[q + 1] + (j < 0 ? -many : j >= many ? many : 0)), d = Math.Sqrt(ex * ex + ey * ey) / .78, h = mid[q + 2] * (1 - Math.Pow(Math.Min(1, d), 1.6)); if (h > high) { high = h; tint = mid[q + 3]; } }
                int o = (y * size + x) * 4; px[o] = (byte)Math.Min(255, high * 255); px[o + 1] = (byte)(tint * 255); px[o + 2] = 128; px[o + 3] = 255;
            }
            return px;
        }
    }
}
