// Step U1259: what belongs to a chest that is buried on a shore (Core/Hoards): the chest and its lid, the hole in the sand, the heap beside it, and the two crossed boards with a rag on them that mark the place.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const double HOARDW = .200, HOARDD = .132, HOARDH = .190;      // the half width and depth of the chest, and where its lid begins
        static readonly double[] CHESTOAK = { .360, .178, .062 }, CHESTDARK = { .250, .118, .040 }, CHESTBAND = { .700, .410, .085 }, CHESTIRON = { .120, .125, .135 }, CHESTVELVET = { .340, .030, .060 }, DAMPSAND = { .470, .325, .165 }, DUGSAND = { .740, .560, .315 };
        // a bent board: a piece of a hoop about the x axis, flattened
        static void Bentboard(Sculpt m, double x0, double x1, double outer, double inner, double a0, double a1, double flat, double[] c, double[] under)
        {
            int N = Math.Max(4, (int)((a1 - a0) / .10)); double[] P(double x, double r, double a) => C(x, Math.Sin(a) * r * flat, Math.Cos(a) * r); double[] G(double a) => Sculpt.Unit(C(0, Math.Sin(a) / flat, Math.Cos(a)));
            void Sheet(double r, double s, double[] q) { int f = m.Count; for (int k = 0; k <= N; k++) { double a = a0 + (a1 - a0) * k / N; var g = G(a); g = C(0, g[1] * s, g[2] * s); m.Corner(P(x0, r, a), g, q, 1 + .05 * Math.Sin(a * 9)); m.Corner(P(x1, r, a), g, q, 1 - .04 * Math.Sin(a * 7)); } for (int k = 0; k < N; k++) { int b = f + k * 2; m.Face(b, b + 1, b + 2); m.Face(b + 1, b + 3, b + 2); } }
            Sheet(outer, 1, c); Sheet(inner, -1, under); foreach (int e in new[] { 0, 1 }) { double a = e == 0 ? a0 : a1, s = e == 0 ? 1 : -1; var g = C(0, -Math.Cos(a) * s, Math.Sin(a) * s); int f = m.Corner(P(x0, outer, a), g, c, .82); m.Corner(P(x1, outer, a), g, c, .82); m.Corner(P(x0, inner, a), g, c, .74); m.Corner(P(x1, inner, a), g, c, .74); m.Face(f, f + 1, f + 2); m.Face(f + 1, f + 3, f + 2); }
            foreach (int e in new[] { 0, 1 }) { double x = e == 0 ? x0 : x1; var g = C(e == 0 ? -1 : 1, 0, 0); int f = m.Count; for (int k = 0; k <= N; k++) { double a = a0 + (a1 - a0) * k / N; m.Corner(P(x, outer, a), g, c, .92); m.Corner(P(x, inner, a), g, c, .80); } for (int k = 0; k < N; k++) { int b = f + k * 2; m.Face(b, b + 1, b + 2); m.Face(b + 1, b + 3, b + 2); } }
        }
        public static void Hoardchest(Sculpt m)
        {
            const double W = HOARDW, D = HOARDD, H = HOARDH; for (int k = 0; k < 3; k++) { double y = .034 + k * .0610, h = .0290; var c = k == 1 ? CHESTDARK : CHESTOAK; foreach (int e in new[] { -1, 1 }) { Beam(m, C(0, y, e * (D - .008)), C(W, h, .008), c, 5 + k + e * 3); Beam(m, C(e * (W - .008), y, 0), C(.008, h, D - .016), c, 21 + k + e * 5); } }
            Beam(m, C(0, .012, 0), C(W - .004, .008, D - .004), CHESTDARK, 40); foreach (int e in new[] { -1, 1 })
            {
                foreach (int s in new[] { -1, 1 }) { Beam(m, C(e * .120, H / 2, s * (D + .002)), C(.016, H / 2 + .002, .004), CHESTBAND, 50, 1, .10); foreach (double y in new[] { .030, .095, .160 }) Orb(m, C(e * .120, y, s * (D + .0055)), .0056, .0056, .0036, d => CHESTBAND, 8, 6); Beam(m, C(e * (W - .006), H / 2, s * (D - .006)), C(.012, H / 2 + .002, .012), CHESTIRON, 60, 1, .10); }
                var ring = new List<double[]>(); for (int k = 0; k <= 12; k++) { double a = Math.PI * k / 12; ring.Add(C(e * (W + .010 + .016 * Math.Sin(a)), .120 - .034 * Math.Sin(a), Math.Cos(a) * .046)); } m.Stick(ring, Even(13, .0062), C(.560, .395, .190), t => 1 + .1 * Math.Sin(t * 60), 7); foreach (int s in new[] { -1, 1 }) Orb(m, C(e * (W + .006), .120, s * .046), .010, .011, .011, d => CHESTIRON, 9, 6);
                Beam(m, C(0, H - .006, e * (D + .001)), C(W + .002, .007, .005), CHESTBAND, 70, 1, .10); Beam(m, C(e * (W + .001), H - .006, 0), C(.005, .007, D), CHESTBAND, 71, 1, .10);
            }
            // the velvet inside, drawn up a little round the edge, and a lock
            const int A = 18, B = 12; int f = m.Count, t = m.Tri.Count; for (int j = 0; j <= B; j++) for (int i = 0; i <= A; i++) { double u = 2.0 * i / A - 1, v = 2.0 * j / B - 1, rim = Math.Max(Math.Pow(Math.Abs(u), 6), Math.Pow(Math.Abs(v), 6)); m.Corner(C(u * (W - .015), .118 + .050 * rim + .010 * Math.Sin(u * 7 + v * 4) * (1 - rim), v * (D - .015)), C(0, 1, 0), CHESTVELVET, 1 + .16 * Math.Sin(u * 7 + v * 4) - .25 * rim); } for (int j = 0; j < B; j++) for (int i = 0; i < A; i++) { int a = f + j * (A + 1) + i; m.Face(a, a + 1, a + A + 1); m.Face(a + 1, a + A + 2, a + A + 1); } m.Light(f, t);
            Beam(m, C(0, H - .040, D + .004), C(.026, .032, .006), CHESTBAND, 80, 1, .10); Orb(m, C(0, H - .034, D + .010), .0070, .0070, .0020, d => CHESTIRON, 9, 6); Beam(m, C(0, H - .050, D + .010), C(.0026, .012, .0016), CHESTIRON, 81, 1, 0);
        }
        // it turns about its own origin, the hinge at the back
        public static void Hoardlid(Sculpt m)
        {
            int f = m.Count; const double W = HOARDW, D = HOARDD; const int N = 6; for (int k = 0; k < N; k++) { double a0 = Math.PI * k / N + .012, a1 = Math.PI * (k + 1) / N - .012; Bentboard(m, -W, W, D, D - .013, a0, a1, .74, k % 3 == 1 ? CHESTDARK : CHESTOAK, CHESTDARK); } Bentboard(m, -W + .012, W - .012, D - .009, D - .0165, .004, Math.PI - .004, .74, CHESTDARK, CHESTVELVET);      /* lined with velvet, no light comes through between the boards */
            foreach (int e in new[] { -1, 1 }) { Bentboard(m, e * .120 - .016, e * .120 + .016, D + .006, D - .002, .01, Math.PI - .01, .74, CHESTBAND, CHESTBAND); for (int k = 1; k < 6; k++) { double a = Math.PI * k / 6; Orb(m, C(e * .120, Math.Sin(a) * (D + .007) * .74, Math.Cos(a) * (D + .007)), .0056, .0050, .0056, d => CHESTBAND, 8, 6); } Bentboard(m, e * (W - .006) - .010, e * (W - .006) + .010, D + .004, D - .003, .01, Math.PI - .01, .74, CHESTIRON, CHESTIRON); for (int k = 0; k < N; k++) { double a0 = Math.PI * k / N, a1 = Math.PI * (k + 1) / N; int q = m.Corner(C(e * (W - .010), 0, 0), C(e, 0, 0), CHESTDARK, .9); m.Corner(C(e * (W - .010), Math.Sin(a0) * (D - .006) * .74, Math.Cos(a0) * (D - .006)), C(e, 0, 0), CHESTDARK); m.Corner(C(e * (W - .010), Math.Sin(a1) * (D - .006) * .74, Math.Cos(a1) * (D - .006)), C(e, 0, 0), CHESTDARK); m.Face(q, q + 1, q + 2); int b = m.Corner(C(e * (W - .016), 0, 0), C(-e, 0, 0), CHESTVELVET, .8); m.Corner(C(e * (W - .016), Math.Sin(a0) * (D - .010) * .74, Math.Cos(a0) * (D - .010)), C(-e, 0, 0), CHESTVELVET, .8); m.Corner(C(e * (W - .016), Math.Sin(a1) * (D - .010) * .74, Math.Cos(a1) * (D - .010)), C(-e, 0, 0), CHESTVELVET, .8); m.Face(b, b + 1, b + 2); } }
            Beam(m, C(0, .012, D + .008), C(.018, .024, .004), CHESTBAND, 82, 1, .10); for (int k = f * 3; k < m.Pos.Count; k += 3) m.Pos[k + 2] += D;
        }
        // the hole: damp sand, deeper in the middle as its colours say, with a low wall round it. One wide at the most
        public static void Hoardpit(Sculpt m)
        {
            const int A = 36; double[] r = { 0, .30, .55, .72, .84, .96, 1.10 }, y = { .004, .005, .006, .012, .036, .030, -.030 }, l = { .42, .48, .66, .92, 1.02, 1.0, .92 }; int f = m.Count, t = m.Tri.Count; for (int q = 0; q < r.Length; q++) for (int k = 0; k < A; k++) { double a = k * 2 * Math.PI / A, e = 1 + .05 * Math.Sin(a * 3 + 1) + .035 * Math.Sin(a * 7 + 2), far = r[q] * .36 * (q > 2 ? e : 1); m.Corner(C(Math.Cos(a) * far * 1.16, y[q] * (1 + (q > 3 ? .25 * Math.Sin(a * 5) : 0)), Math.Sin(a) * far), C(0, 1, 0), q < 4 ? DAMPSAND : DUGSAND, l[q] + .03 * Math.Sin(a * 11 + q)); }
            for (int q = 0; q + 1 < r.Length; q++) for (int k = 0; k < A; k++) { int n = (k + 1) % A, a = f + q * A; if (q > 0) m.Face(a + k, a + n, a + A + k); m.Face(a + n, a + A + n, a + A + k); } m.Light(f, t);
        }
        // the heap of what has been dug out. One wide and as high as it gets
        public static void Hoardheap(Sculpt m)
        {
            const int A = 30, U = 9; int f = m.Count, t = m.Tri.Count; m.Corner(C(.01, .150, 0), C(0, 1, 0), DUGSAND, 1.04); for (int u = 1; u <= U; u++) for (int k = 0; k < A; k++) { double a = k * 2 * Math.PI / A, q = u / (double)U, e = 1 + .08 * Math.Sin(a * 3 + 2) + .05 * Math.Sin(a * 5), h = .150 * (.5 + .5 * Math.Cos(Math.PI * Math.Pow(q, .9))) * (1 + .10 * Math.Sin(a * 4 + q * 5)) - .030 * q * q * q; double wet = Math.Max(0, Math.Sin(a * 2.3 + q * 6)) * .5; var c = C(DUGSAND[0] + (DAMPSAND[0] - DUGSAND[0]) * wet, DUGSAND[1] + (DAMPSAND[1] - DUGSAND[1]) * wet, DUGSAND[2] + (DAMPSAND[2] - DUGSAND[2]) * wet); m.Corner(C(Math.Cos(a) * q * .25 * e, h, Math.Sin(a) * q * .21 * e), C(0, 1, 0), c, 1 + .05 * Math.Sin(a * 13 + u * 2)); }
            for (int k = 0; k < A; k++) { int n = (k + 1) % A; m.Face(f, f + 1 + k, f + 1 + n); for (int u = 0; u + 1 < U; u++) { int a = f + 1 + u * A; m.Face(a + k, a + n, a + A + k); m.Face(a + n, a + A + n, a + A + k); } } m.Light(f, t); for (int k = 0; k < 7; k++) { double a = k * 2.1, r = .10 + .018 * (k % 4); Orb(m, C(Math.Cos(a) * r, .085 - .012 * (k % 3), Math.Sin(a) * r * .85), .016 + .004 * (k % 3), .012, .015, d => k % 2 == 0 ? DAMPSAND : DUGSAND, 8, 6); }
        }
        // the small scene for «Что нового»: an open chest on a beach, a figure comes out of it
        static void Toyhoard(Sculpt m)
        {
            Toysea(m, 23); Ornaments.Put(m, q => { const int A = 40, U = 9; int f = q.Count, t = q.Tri.Count; for (int u = 0; u <= U; u++) for (int k = 0; k < A; k++) { double a = k * 2 * Math.PI / A, r = u / (double)U, e = 1 + .07 * Math.Sin(a * 3 + 1) + .05 * Math.Sin(a * 5 + 2); q.Corner(C(Math.Cos(a) * r * .33 * e, .052 * (1 - Math.Pow(r, 2.6)) - .006 * r, Math.Sin(a) * r * .29 * e), C(0, 1, 0), C(.840, .655, .385), 1 - .12 * Math.Pow(r, 6) + .03 * Math.Sin(a * 9 + u * 3)); } for (int u = 0; u < U; u++) for (int k = 0; k < A; k++) { int n = (k + 1) % A, a = f + u * A; if (u > 0) q.Face(a + k, a + n, a + A + k); q.Face(a + n, a + A + n, a + A + k); } q.Light(f, t); }, C(0, .004, 0), 1);
            const double S = .80, YAW = -.42; var o = C(-.030, .050, .010); double sy = Math.Sin(YAW), cy = Math.Cos(YAW); double[] On(double x, double y, double z) => C(o[0] + (x * cy + z * sy) * S, o[1] + y * S, o[2] + (-x * sy + z * cy) * S); Toy(m, "own_hd_pit", On(0, 0, 0), S * .92, YAW); Toy(m, "own_hd_chest", On(0, .006, 0), S, YAW); Toy(m, "own_hd_lid", On(0, HOARDH + .006, -HOARDD), S, YAW, -1.85); Toy(m, "own_hd_heap", On(.400, -.010, -.100), S * .72, YAW); double size = .92; Toy(m, "own_fh_3", C(o[0] - .010, o[1] + .215 - Figureheads.FOOT[1] * size, o[2] - Figureheads.FOOT[2] * size + .010), size, 0);
        }
        // two old boards, nailed crosswise, and a red rag in the wind
        public static void Hoardmark(Sculpt m)
        {
            foreach (int e in new[] { -1, 1 }) { int f = m.Count; Beam(m, C(0, 0, e * .007), C(.215, .022, .0075), C(.520, .440, .330), 90 + e, 2, .6); double a = e * .84, co = Math.Cos(a), si = Math.Sin(a); for (int k = f * 3; k < m.Pos.Count; k += 3) { double x = m.Pos[k], y = m.Pos[k + 1]; m.Pos[k] = x * co - y * si; m.Pos[k + 1] = x * si + y * co + .135; x = m.Nor[k]; y = m.Nor[k + 1]; m.Nor[k] = x * co - y * si; m.Nor[k + 1] = x * si + y * co; } }
            Orb(m, C(0, .135, .0165), .0085, .0085, .0040, d => CHESTIRON, 9, 6); Trinkets.Sheet(m, 12, 7, (u, v) => C(.135 + u * .155, .285 - .010 * u - v * (.062 - .034 * u) - .018 * Math.Sin(u * 5), .010 + .016 * Math.Sin(u * 7 + v)), (u, v) => C(.640, .075, .045), .86); m.Stick(new[] { C(.128, .292, .004), C(.140, .270, .012), C(.150, .232, .006) }, Even(3, .0050), C(.560, .395, .190), t => 1, 6);
        }
    }
}
