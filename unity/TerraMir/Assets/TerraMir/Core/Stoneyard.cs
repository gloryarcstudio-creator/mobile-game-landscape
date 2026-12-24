// Step U785: the quarry's yard. The page put five bare boxes on the grass, three of them under the shed's roof; the stone texture laid flagstones over them. Now hewn blocks with worn edges are stacked
// under the roof, a tripod of poles lifts another one on a rope, a tub full of stones stands on its rails, and a pickaxe, a sledgehammer and chips of stone lie about. In the model's own space.
using System;

namespace TerraMir.Core
{
    static class Stoneyard
    {
        static double[] C(params double[] c) => c;
        static readonly double[] LIGHT = { .50, .50, .45 }, GREY = { .38, .40, .38 }, WARM = { .47, .43, .35 }, POLE = { .40, .24, .10 }, PLANK = { .34, .19, .08 }, IRON = { .20, .21, .22 }, EDGE = { .55, .58, .60 }, ROPE = { .66, .50, .26 };

        // the five boxes by their place: what stands there now
        internal static bool Instead(Sculpt m, Sculpt.Part q)
        {
            bool At(double x, double z) => Math.Abs(q.Mid(0) - x) < .03 && Math.Abs(q.Mid(2) - z) < .03; if (q.Faces != 12 || q.Half(0) < .13 || q.Lo[1] < -.01 && q.Hi[1] < .08 || q.Mid(1) > .45) return false;
            if (At(-.35, -.15)) { Block(m, C(-.42, .12, -.18), C(.215, .12, .17), .06, LIGHT, 1); Block(m, C(.06, .11, -.22), C(.19, .11, .15), -.10, GREY, 2); Block(m, C(-.24, .11, .16), C(.18, .11, .12), .16, WARM, 3); return true; }
            if (At(.02, -.05)) { Chips(m); return true; }
            if (At(-.2, -.12)) { Block(m, C(-.22, .335, -.17), C(.20, .10, .15), .10, WARM, 4); Block(m, C(-.27, .505, -.16), C(.13, .07, .11), -.22, LIGHT, 5); return true; }
            if (At(.72, .4)) { Tripod(m, .66, .28); return true; } if (At(.6, -.35)) { Block(m, C(.66, .09, -.52), C(.17, .09, .13), .25, GREY, 6); Block(m, C(.64, .255, -.53), C(.13, .075, .11), -.12, LIGHT, 7); Tub(m, -.38, .70); Tools(m); return true; }
            return false;
        }

        // the second level stands on a pavement (.07 high) with a flag and a lamp: more corners stay there than the five posts and boards of the first
        internal const int BARE = 5 * 36; internal static void Lift(Sculpt m) { for (int k = 1; k < m.Pos.Count; k += 3) m.Pos[k] += .07; }

        // a block of stone, hewn by hand: flat sides that are not quite even, edges that broke off a little
        internal static void Block(Sculpt m, double[] at, double[] half, double turn, double[] c, double seed)
        {
            const int N = 6; double cs = Math.Cos(turn), sn = Math.Sin(turn), bevel = .11 * Math.Min(half[0], Math.Min(half[1], half[2])), own = .92 + .16 * Sculpt.Dice(seed, 77); double[] Turned(double x, double y, double z) => C(x * cs + z * sn, y, -x * sn + z * cs);
            for (int f = 0; f < 6; f++)
            {
                int a = f / 2, u = (a + 1) % 3, v = (a + 2) % 3, s = f % 2 == 0 ? 1 : -1, from = m.Count;
                for (int i = 0; i <= N; i++) for (int j = 0; j <= N; j++)
                {
                    // the outer rows lie on the bevel between two sides, so that the sides meet there
                    double Row(int k, double h) => k == 0 ? -h : k == N ? h : -(h - bevel) + 2 * (h - bevel) * (k - 1) / (N - 2); bool rimU = i == 0 || i == N, rimV = j == 0 || j == N; var p = new double[3]; p[u] = Row(i, half[u]); p[v] = Row(j, half[v]); p[a] = s * half[a]; var g = new double[3]; g[a] = s;
                    if (rimU) { p[u] -= Math.Sign(p[u]) * bevel * .5; p[a] -= s * bevel * .5; g[u] = Math.Sign(p[u]); } if (rimV) { p[v] -= Math.Sign(p[v]) * bevel * .5; p[a] -= s * bevel * .5; g[v] = Math.Sign(p[v]); }
                    double d1 = Sculpt.Dice(Math.Round(p[0] * 400) + seed * 31, Math.Round(p[1] * 400) + Math.Round(p[2] * 400) * 7), d2 = Sculpt.Dice(Math.Round(p[1] * 400) + seed * 17, Math.Round(p[0] * 400) * 3 + Math.Round(p[2] * 400)); double dent = (rimU || rimV ? .55 : .30) * bevel * (d1 - .5) * 2; for (int k = 0; k < 3; k++) p[k] -= Math.Sign(p[k]) * (k == a || rimU && k == u || rimV && k == v ? Math.Max(0, dent) : 0);
                    var w = Turned(p[0], p[1], p[2]); double light = own * (rimU || rimV ? 1.20 : .92) * (rimU || rimV ? .92 + .16 * d2 : .82 + .20 * d2 + .16 * d1) * (.86 + .16 * (p[1] / half[1] * .5 + .5)); var n = Turned(g[0], g[1], g[2]); if (!rimU && !rimV) n = C(n[0] + .42 * (d1 - .5), n[1] + .42 * (d2 - .5), n[2] + .42 * (d1 + d2 - 1)); m.Corner(C(at[0] + w[0], at[1] + w[1], at[2] + w[2]), n, c, light);
                }
                for (int i = 0; i < N; i++) for (int j = 0; j < N; j++) { int k = from + i * (N + 1) + j; if ((i + j) % 2 == 0) { m.Face(k, k + 1, k + N + 1); m.Face(k + 1, k + N + 2, k + N + 1); } else { m.Face(k, k + 1, k + N + 2); m.Face(k, k + N + 2, k + N + 1); } }
            }
        }

        static void Rod(Sculpt m, double[] a, double[] b, double r0, double r1, double[] c, int sides = 7) => m.Stick(new[] { a, b }, new[] { r0, r1 }, c, t => .9 + .14 * t, sides);

        // three poles bound at the top, a pulley, the rope down to a block in its sling and over to a peg
        static void Tripod(Sculpt m, double x, double z)
        {
            const double TOP = 1.16; for (int k = 0; k < 3; k++) { double w = 2 * Math.PI * k / 3 + .5, fx = Math.Cos(w), fz = Math.Sin(w); Rod(m, C(x + fx * .30, 0, z + fz * .30), C(x - fx * .035, TOP + .06, z - fz * .035), .026, .019, POLE, 8); }
            for (int k = 0; k < 4; k++) { double y = TOP - .055 + k * .022; Ring(m, x, y, z, .046 - k * .002, .012, ROPE); }
            Fittings.Drum(m, C(x - .014, TOP - .17, z), C(1, 0, 0), .028, .042, .042, IRON, 12, EDGE); Rod(m, C(x, TOP - .06, z), C(x, TOP - .14, z), .007, .007, IRON, 6);
            const double HANG = .52; Rod(m, C(x + .002, TOP - .16, z + .040), C(x + .002, HANG + .10, z + .02), .0085, .0085, ROPE, 6); var peg = C(x - .20, .02, z + .42); Rod(m, C(x, TOP - .17, z - .02), C(peg[0], .10, peg[2]), .0085, .0085, ROPE, 6); Rod(m, C(peg[0] - .02, 0, peg[2] + .02), C(peg[0] + .008, .15, peg[2] - .01), .017, .014, PLANK, 7); Ring(m, peg[0], .10, peg[2], .020, .009, ROPE);
            var hook = C(x, HANG + .10, z + .02); const double HX = .135, HY = .085, HZ = .105, TURN = .35; Block(m, C(x, HANG - .12, z + .02), C(HX, HY, HZ), TURN, LIGHT, 8); double cs = Math.Cos(TURN), sn = Math.Sin(TURN); double[] On(double bx, double y, double bz) => C(x + bx * cs + bz * sn, HANG - .12 + y, z + .02 - bx * sn + bz * cs);
            foreach (int s in new[] { -1, 1 }) { double e = .008; foreach (int f in new[] { -1, 1 }) { m.Stick(new[] { hook, On(s * .07, HY + e, f * (HZ + e) * .92), On(s * .07, HY - .012, f * (HZ + e)), On(s * .07, -HY + .01, f * (HZ + e)), On(s * .07, -HY - e, f * HZ * .9), On(s * .07, -HY - e, 0) }, new[] { .0075, .0075, .0075, .0075, .0075, .0075 }, ROPE, t => .95, 6); } }
        }
        static void Ring(Sculpt m, double x, double y, double z, double r, double thick, double[] c)
        {
            const int N = 12, S = 5; int from = m.Count; for (int k = 0; k < N; k++) for (int s = 0; s < S; s++) { double w = 2 * Math.PI * k / N, a = 2 * Math.PI * s / S, o = Math.Cos(a), u = Math.Sin(a); m.Corner(C(x + Math.Cos(w) * (r + o * thick), y + u * thick, z + Math.Sin(w) * (r + o * thick)), C(Math.Cos(w) * o, u, Math.Sin(w) * o), c, .85 + .25 * Sculpt.Dice(k, s)); }
            for (int k = 0; k < N; k++) for (int s = 0; s < S; s++) { int a = from + k * S + s, b = from + (k + 1) % N * S + s, a1 = from + k * S + (s + 1) % S, b1 = from + (k + 1) % N * S + (s + 1) % S; m.Face(a, b, a1); m.Face(b, b1, a1); }
        }

        // a wooden tub on four wheels, heaped with broken stone, on a short track along the front
        static void Tub(Sculpt m, double x, double z)
        {
            foreach (double s in new[] { -.085, .085 }) { Fittings.Drum(m, C(-.90, .035, z + s), C(1, 0, 0), 1.30, .011, .011, IRON, 6, EDGE); } for (int k = 0; k < 7; k++) { double u = -.84 + k * .195; Slat(m, C(u, .013, z), C(.026, .013, .14), PLANK, .85 + .3 * Sculpt.Dice(k, 5)); }
            foreach (double wx in new[] { -.095, .095 }) foreach (int s in new[] { -1, 1 }) { Fittings.Drum(m, C(x + wx, .082, z + s * .072), C(0, 0, s), .022, .040, .040, IRON, 12, EDGE); Fittings.Drum(m, C(x + wx, .082, z + s * .094), C(0, 0, s), .008, .012, .010, EDGE, 8); }
            // the sides lean outward: four walls of three boards, an iron band round the rim
            const double Y0 = .115, Y1 = .315, X0 = .135, X1 = .185, Z0 = .085, Z1 = .125; double[] Rim(double y, double sx, double sz, double inside = 0) { double t = (y - Y0) / (Y1 - Y0); return C(x + sx * (X0 + (X1 - X0) * t - inside), y, z + sz * (Z0 + (Z1 - Z0) * t - inside)); }
            void Quad(double[] a, double[] b, double[] c, double[] d, double[] g, double[] col, double light) { int f = m.Corner(a, g, col, light); m.Corner(b, g, col, light); m.Corner(c, g, col, light * 1.06); m.Corner(d, g, col, light * 1.06); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }
            var turns = new[] { C(1, 1, 1, -1), C(-1, -1, -1, 1), C(1, -1, -1, -1), C(-1, 1, 1, 1) };
            for (int e = 0; e < 4; e++)
            {
                double ax = turns[e][0], az = turns[e][1], bx = turns[e][2], bz = turns[e][3]; var g = ax == bx ? C(ax, -.25, 0) : C(0, -.25, az);
                for (int k = 0; k < 3; k++) { double y0 = Y0 + (Y1 - Y0) * k / 3 + .003, y1 = Y0 + (Y1 - Y0) * (k + 1) / 3 - .003; Quad(Rim(y0, ax, az), Rim(y0, bx, bz), Rim(y1, bx, bz), Rim(y1, ax, az), g, PLANK, .9 + .35 * Sculpt.Dice(e * 5 + k, 2)); }
                Quad(Rim(Y0, ax, az, .006), Rim(Y0, bx, bz, .006), Rim(Y1, bx, bz, .006), Rim(Y1, ax, az, .006), g, PLANK, .45); Quad(Rim(Y1 - .06, ax, az, .018), Rim(Y1 - .06, bx, bz, .018), Rim(Y1, bx, bz, .018), Rim(Y1, ax, az, .018), C(-g[0], .2, -g[2]), PLANK, .6);
                foreach (double y in new[] { Y0 + .012, Y1 - .012 }) Rod(m, Rim(y, ax, az, -.002), Rim(y, bx, bz, -.002), .009, .009, IRON, 6); Rod(m, Rim(Y0, ax, az, 0), Rim(Y1 + .004, ax, az, 0), .011, .011, IRON, 6);
            }
            for (int k = 0; k < 11; k++) { double w = k * 2.4, r = Math.Sqrt((k + .5) / 11), big = .062 - .012 * r; Fittings.Pebble(m, C(x + Math.Cos(w) * r * .115, .300 + .070 * (1 - r) + .01 * Sculpt.Dice(k, 1), z + Math.Sin(w) * r * .068), big, k % 3 == 0 ? WARM : k % 3 == 1 ? GREY : LIGHT, k * 3.1 + 40); }
        }
        static void Slat(Sculpt m, double[] at, double[] half, double[] c, double light)
        {
            for (int f = 0; f < 6; f++) { int a = f / 2, u = (a + 1) % 3, v = (a + 2) % 3, s = f % 2 == 0 ? 1 : -1, from = m.Count; for (int k = 0; k < 4; k++) { var p = new double[3]; p[a] = s * half[a]; p[u] = (k == 0 || k == 3 ? -1 : 1) * half[u]; p[v] = (k < 2 ? -1 : 1) * half[v]; var g = new double[3]; g[a] = s; m.Corner(C(at[0] + p[0], at[1] + p[1], at[2] + p[2]), g, c, light * (.92 + .1 * Sculpt.Dice(f, k))); } m.Face(from, from + 1, from + 2); m.Face(from, from + 2, from + 3); }
        }

        // a pickaxe against the front post, a sledgehammer against the stones
        static void Tools(Sculpt m)
        {
            var foot = C(.44, .01, .50); var head = C(.345, .56, .345); Rod(m, foot, head, .015, .012, POLE, 7); var d = Sculpt.Unit(Sculpt.Less(head, foot)); var side = Sculpt.Unit(Rounding.Cross(d, C(.2, 0, 1))); double[] On(double u, double drop) => C(head[0] - d[0] * (.03 + drop) + side[0] * u, head[1] - d[1] * (.03 + drop) + side[1] * u, head[2] - d[2] * (.03 + drop) + side[2] * u);
            m.Stick(new[] { On(-.17, .055), On(-.10, .018), On(0, 0), On(.10, .018), On(.17, .055) }, new[] { .004, .014, .021, .014, .004 }, EDGE, t => .75 + .5 * Math.Abs(t - .5) * 2, 7);
            var low = C(.46, .01, -.30); var high = C(.56, .40, -.40); Rod(m, low, high, .012, .011, POLE, 7); var h = Sculpt.Unit(C(.6, 0, .8)); Fittings.Drum(m, C(high[0] - h[0] * .062, high[1] - .005, high[2] - h[2] * .062), h, .124, .032, .032, IRON, 8, EDGE);
        }

        // what broke off, at the foot of the blocks and before the shed
        static void Chips(Sculpt m)
        {
            for (int k = 0; k < 17; k++)
            {
                double w = k * 2.399, r = .16 + .62 * Math.Sqrt((k + .5) / 17), x = -.05 + Math.Cos(w) * r * 1.05, z = .02 + Math.Sin(w) * r * .85, big = .014 + .026 * Math.Pow(Sculpt.Dice(k, 4), 2); if (Math.Abs(z - .70) < .16 && x < .45 || Math.Abs(x) > .88 || z > .9) continue;
                Fittings.Pebble(m, C(x, big * .45, z), big, k % 4 == 0 ? WARM : k % 2 == 0 ? LIGHT : GREY, k * 1.7 + 9);
            }
        }
    }
}
