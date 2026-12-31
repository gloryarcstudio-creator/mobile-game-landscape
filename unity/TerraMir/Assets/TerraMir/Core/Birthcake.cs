// Step U1213: what stands on the table and about it on a birthday (Core/BirthdayFeast): a cake in eight slices, each with its rosette of cream and a strawberry, so that a slice can be taken away and the
// layers show; candles with a twisted stripe, a glazed stand; little flags on a cord, three balloons on strings, a parcel and a hatbox tied with ribbon, plates and wooden spoons.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const double BDSTAND = .022, BDCAKE = .050, BDCANDLE = .033, BDTALL = .034;      // how high the cake lies on its stand, how high it is, how far from its middle the candles are, how tall
        const double CAKEWIDE = .074; static double[] Creamwhite() => C(.94, .88, .76); static double[] Sponge() => C(.80, .50, .185); static double[] Berryred() => C(.70, .035, .045); static double[] Sunribbon() => C(.96, .60, .085);

        static void Cakewedge(Sculpt m)
        {
            const int A = 7; double half = Math.PI / 8; double[] At(double r, double y, double a) => C(r * Math.Cos(a), y, -r * Math.Sin(a));
            // the coat of cream: over the top, round the edge, down the side; crumbs round its foot
            double[][] row = { new[] { .012, 1.0 }, new[] { .040, 1.0 }, new[] { .060, .998 }, new[] { .069, .975 }, new[] { .0733, .925 }, new[] { .074, .86 }, new[] { .074, .60 }, new[] { .074, .34 }, new[] { .074, .30 }, new[] { .0755, .26 }, new[] { .0750, .06 }, new[] { .0735, 0 } }; int first = m.Tri.Count, from = m.Count;
            m.Corner(C(0, BDCAKE, 0), C(0, 1, 0), Creamwhite(), 1.02); for (int k = 0; k < row.Length; k++) for (int q = 0; q <= A; q++)
            {
                double a = -half + 2 * half * q / A; int p0 = Math.Max(0, k - 1), p1 = Math.Min(row.Length - 1, k + 1); double dr = row[p1][0] - row[p0][0], dy = (row[p1][1] - row[p0][1]) * BDCAKE; var n = k < 2 ? C(0, 1, 0) : Sculpt.Unit(C(-dy * Math.Cos(a), dr, dy * Math.Sin(a))); bool crumb = k >= 8; double rough = crumb ? Sculpt.Dice(k * 7 + q, 1213) : 0;
                m.Corner(At(row[k][0] + (crumb && q > 0 && q < A ? .0016 * rough : 0), row[k][1] * BDCAKE, a), n, crumb ? Sponge() : Creamwhite(), crumb ? .62 + .5 * rough : k < 5 ? 1.02 : .97);
            }
            for (int q = 0; q < A; q++) m.Lay(from, from + 1 + q, from + 2 + q); for (int k = 0; k + 1 < row.Length; k++) for (int q = 0; q < A; q++) { int a = from + 1 + k * (A + 1) + q; m.Lay(a, a + A + 1, a + 1); m.Lay(a + 1, a + A + 1, a + A + 2); } m.Settle(first);
            // the two cut faces: three layers of sponge, jam and cream between them
            double[] ys = { 0, .27, .345, .60, .675, .93, 1 }; foreach (int s in new[] { -1, 1 })
            {
                var n = C(-s * Math.Sin(s * half) * s, 0, -s * Math.Cos(half)); n = Sculpt.Unit(C(-Math.Sin(half), 0, -s * Math.Cos(half))); first = m.Tri.Count; for (int k = 0; k + 1 < ys.Length; k++)
                {
                    var c = k == 1 ? Berryred() : k == 3 || k == 5 ? Creamwhite() : Sponge(); const int L = 6; int at = m.Count; for (int q = 0; q <= L; q++) for (int e = 0; e < 2; e++) { double y = ys[k + e], r = CAKEWIDE * (y > .93 ? .985 - (y - .93) * 2.4 : 1) * q / L * (k == 1 ? 1 : 1); m.Corner(At(r, y * BDCAKE, s * half), n, c, k % 2 == 0 ? .82 + .30 * Sculpt.Dice(q * 3 + e, k + 5) : 1); }
                    for (int q = 0; q < L; q++) { int a = at + q * 2; m.Lay(a, a + 1, a + 2); m.Lay(a + 1, a + 3, a + 2); }
                }
                m.Settle(first);
            }
            first = m.Tri.Count; int foot = m.Corner(C(0, 0, 0), C(0, -1, 0), Sponge(), .7); for (int q = 0; q <= A; q++) m.Corner(At(.0735, 0, -half + 2 * half * q / A), C(0, -1, 0), Sponge(), .7); for (int q = 0; q < A; q++) m.Lay(foot, foot + 1 + q, foot + 2 + q); m.Settle(first);
            // the rosette, the strawberry on it with its green star, a row of drops along the edge of the crumbs
            for (int k = 0; k < 6; k++) { double a = k * Math.PI / 3; Orb(m, C(.0555 + .0062 * Math.Cos(a), BDCAKE + .0018, .0062 * Math.Sin(a)), .0052, .0046, .0052, y => Lit(Creamwhite(), .92 + .12 * y), 7, 4); }
            Turn(m, new[,] { { 0, 0 }, { .0040, .0004 }, { .0068, .0036 }, { .0066, .0066 }, { .0040, .0112 }, { 0, .0132 } }, 10, (k, w) => Lit(Berryred(), .85 + .06 * k + .22 * Math.Max(0, Math.Cos(w - 2.2)) + (Sculpt.Dice(k, Math.Floor(w * 1.6)) > .74 ? .7 : 0)), C(.0555, BDCAKE + .0040, 0));
            for (int k = 0; k < 5; k++) { double a = k * 2 * Math.PI / 5; m.Stick(new[] { C(.0555, BDCAKE + .0064, 0), C(.0555 + .0074 * Math.Cos(a), BDCAKE + .0054, .0074 * Math.Sin(a)) }, new[] { .0014, .0006 }, C(.085, .30, .050), t => 1, 4); }
            for (int k = 0; k < 4; k++) { double a = half * (-.75 + .5 * k); Orb(m, At(.0752, BDCAKE * .33, a), .0040, .0044, .0040, y => Lit(Creamwhite(), .94 + .10 * y), 7, 4); }
        }

        static void Cakecandle(Sculpt m)
        {
            const int R = 16; var rows = new double[R + 3, 2]; rows[0, 0] = 0; rows[0, 1] = -.002; for (int k = 0; k <= R; k++) { rows[k + 1, 0] = .0034; rows[k + 1, 1] = -.002 + (BDTALL - .003) * k / R; } rows[R + 2, 0] = 0; rows[R + 2, 1] = BDTALL - .0040;
            Turn(m, rows, 12, (k, w) => { double s = (k * .62 + w) / (2 * Math.PI); return s - Math.Floor(s) < .42 ? Lit(Ribboncoral(), 1.05) : C(.93, .89, .82); }); m.Stick(new[] { C(0, BDTALL - .005, 0), C(.0004, BDTALL + .0008, 0) }, new[] { .0009, .0007 }, C(.06, .045, .035), t => 1, 4);
        }
        static void Cakestand(Sculpt m) => Turn(m, new[,] { { 0, .0002 }, { .0460, .0002 }, { .0490, .0024 }, { .0440, .0052 }, { .0300, .0074 }, { .0290, .0120 }, { .0400, .0152 }, { .0860, .0176 }, { .0905, .0208 }, { .0895, .0238 }, { .0860, .0226 }, { .0800, BDSTAND - .0006 }, { 0, BDSTAND - .0006 } }, 40, (k, w) => k == 8 || k == 9 ? C(.93, .89, .80) : Lit(C(.055, .310, .275), k > 9 ? 1.05 : .72 + .05 * k + .25 * Math.Max(0, Math.Cos(w - 2))));

        // little flags on a cord that hangs between two posts, its ends at the height of the origin
        static void Partyflags(Sculpt m)
        {
            const double SPAN = BirthdayFeast.POST, SAG = .085; const int F = 11; double Y(double x) => -SAG * (1 - x * x / (SPAN * SPAN)); var cord = new List<double[]>(); for (int k = 0; k <= 24; k++) { double x = -SPAN + 2 * SPAN * k / 24; cord.Add(C(x, Y(x), 0)); } m.Stick(cord, Even(25, .0022), C(.80, .70, .50), t => 1, 5);
            for (int k = 0; k < F; k++)
            {
                double x = SPAN * (-.90 + 1.80 * k / (F - 1)), slope = 2 * SAG * x / (SPAN * SPAN); var c = k % 4 == 0 ? Ribboncoral() : k % 4 == 1 ? Sunribbon() : k % 4 == 2 ? Ribbonteal() : Creamwhite(); int seed = k;
                Trinkets.Sheet(m, 7, 4, (u, v) => { double w = (v - .5) * .066 * (1 - .97 * u); return C(x + w + slope * .055 * u, Y(x) + slope * (v - .5) * .066 * (1 - u) - .072 * u, .010 * Math.Sin(u * 2.6 + seed * 1.7) * u + .004 * Math.Sin(v * 6 + seed)); }, (u, v) => u < .10 ? Creamwhite() : Lit(c, .92 + .10 * Math.Sin(u * 2.6 + seed * 1.7)), .84);
            }
        }

        // three balloons on strings that meet in a bow at the origin
        static void Partyballoons(Sculpt m)
        {
            var at = new[] { C(-.082, .335, .004), C(.080, .372, .026), C(.004, .470, -.036) }; for (int k = 0; k < 3; k++)
            {
                var o = at[k]; var c = k == 0 ? Ribboncoral() : k == 1 ? Sunribbon() : Ribbonteal(); const int R = 13; var row = new double[R + 3, 2]; row[0, 0] = 0; row[0, 1] = -.0860; row[1, 0] = .0062; row[1, 1] = -.0850; for (int q = 0; q <= R; q++) { double a = Math.PI * (.045 + .955 * q / R), y = -Math.Cos(a); row[q + 2, 0] = Math.Max(0, .0600 * Math.Sin(a) * (1 + .10 * y)); row[q + 2, 1] = .0690 * y - (y < -.5 ? .0150 * (-.5 - y) * 2 : 0); } row[R + 2, 0] = 0;
                Turn(m, row, 20, (q, w) => { double shine = Math.Pow(Math.Max(0, Math.Cos(w - 2.3)), 6) * Math.Exp(-Math.Pow((q - 10.0) / 1.6, 2)); var b = Lit(c, .84 + .030 * q); return C(b[0] + (1 - b[0]) * .75 * shine, b[1] + (1 - b[1]) * .75 * shine, b[2] + (1 - b[2]) * .75 * shine); }, o);
                var low = C(o[0], o[1] - .086, o[2]); var way = new List<double[]>(); for (int q = 0; q <= 10; q++) { double u = q / 10.0; way.Add(C(low[0] * u * (1 - .25 * (1 - u)) , low[1] * u, low[2] * u + .010 * Math.Sin(u * Math.PI) * (k - 1))); } m.Stick(way, Even(11, .0011), C(.86, .82, .72), t => 1, 4);
            }
            Ornaments.Put(m, HwBow, C(0, 0, 0), .42);
        }

        // a ribbon lengthwise and across a box so big (half sizes), and its bow on the top
        static void Tied(Sculpt m, double w, double h, double d, double[] c, double wide) { Beam(m, C(0, h, 0), C(w + .0012, h + .0012, wide), c, 3, 1, 0); Beam(m, C(0, h, 0), C(wide, h + .0014, d + .0012), c, 4, 1, 0); }
        static void Parcelbox(Sculpt m)
        {
            const double W = .056, H = .036, D = .044; Beam(m, C(0, H, 0), C(W, H, D), C(.060, .335, .290), 5, 1, 0); Tied(m, W, H, D, Sunribbon(), .0075); for (int s = -1; s <= 1; s += 2) for (int k = 0; k < 6; k++) { double x = W * (-.78 + .52 * (k % 3) + (k % 3 == 1 ? .28 : 0) + (k % 3 == 2 ? .52 : 0)), y = H * (k < 3 ? .55 : 1.45); if (Math.Abs(x) > .013) Dot(m, C(x, y, s * (D + .0006)), C(0, 0, s), .0050, Creamwhite()); }
            Posed(m, C(0, 2 * H + .0030, 0), C(0, 0, -1), C(0, 1, 0), q => Ornaments.Put(q, Goldbow, C(0, 0, 0), .52, 0));
        }
        static void Dot(Sculpt m, double[] o, double[] n, double r, double[] c) { var side = Sculpt.Unit(Rounding.Cross(C(0, 1, 0), n)); int f = m.Corner(o, n, c, 1); for (int k = 0; k <= 8; k++) { double a = 2 * Math.PI * k / 8; m.Corner(C(o[0] + side[0] * r * Math.Cos(a), o[1] + r * Math.Sin(a), o[2] + side[2] * r * Math.Cos(a)), n, c, 1); } int from = m.Tri.Count; for (int k = 0; k < 8; k++) m.Lay(f, f + 1 + k, f + 2 + k); m.Settle(from); }
        static void Goldbow(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 }) foreach (var (up, size) in new[] { (.42, 1.0), (-.30, .88) }) Trinkets.Sheet(m, 14, 3, (u, v) => { double a = 2 * Math.PI * u, x = .040 * size * (1 - Math.Cos(a)), y = .022 * size * Math.Sin(a) * (1 - .25 * Math.Cos(a)), c = Math.Cos(up), k = Math.Sin(up); return C(s * (x * c - y * k), x * k + y * c, .012 + (v - .5) * .030 * (.45 + .55 * Math.Sin(a / 2))); }, (u, v) => Lit(Sunribbon(), .82 + .25 * Math.Sin(Math.PI * u)), .8);
            Orb(m, C(0, 0, .012), .0140, .0160, .0120, y => Lit(Sunribbon(), .95 + .15 * y), 10, 6);
        }
        // the footstool a child stands on behind the table: a child alone would look out from under the cake
        public const double BDSTEP = .100;
        static void Footstool(Sculpt m)
        {
            Beam(m, C(0, BDSTEP - .0070, 0), C(.0900, .0070, .0620), SAPWOOD, 41, 2, .30); foreach (int s in new[] { -1, 1 }) Beam(m, C(s * .0660, .0430, 0), C(.0065, .0430, .0520), Lit(Stitchblue(), 1.1), 42 + s, 1, .25); Beam(m, C(0, .0440, 0), C(.0595, .0140, .0050), Lit(Stitchblue(), 1.02), 45, 1, .25);
        }
        static void Hatbox(Sculpt m)
        {
            const double R = .052, H = .070; Turn(m, new[,] { { 0, 0 }, { R, 0 }, { R, 0 }, { R, .010 }, { R, .025 }, { R, .040 }, { R, H - .016 }, { R + .0040, H - .016 }, { R + .0040, H - .016 }, { R + .0040, H - .002 }, { R + .0030, H }, { R + .0030, H }, { 0, H } }, 40, (k, w) => k >= 7 ? Lit(Ribboncoral(), k > 9 ? 1.02 : .92) : (int)Math.Floor(w / (2 * Math.PI) * 20) % 2 == 0 ? Lit(Creamwhite(), .98) : Lit(C(.93, .42, .30), 1));
            Beam(m, C(0, H + .0002, 0), C(R + .0044, .0010, .0070), Creamwhite(), 6, 1, 0); Beam(m, C(0, H + .0004, 0), C(.0070, .0010, R + .0044), Creamwhite(), 7, 1, 0); foreach (int s in new[] { -1, 1 }) { Beam(m, C(s * (R + .0044), H / 2, 0), C(.0010, H / 2, .0070), Creamwhite(), 8, 1, 0); Beam(m, C(0, H / 2, s * (R + .0044)), C(.0070, H / 2, .0010), Creamwhite(), 9, 1, 0); }
            Posed(m, C(0, H + .0040, 0), C(0, 0, -1), C(0, 1, 0), q => Ornaments.Put(q, Goldbow, C(0, 0, 0), .56, .7));
        }

        static void Cakeplate(Sculpt m) => Turn(m, new[,] { { 0, .0002 }, { .0240, .0002 }, { .0265, .0014 }, { .0400, .0062 }, { .0425, .0078 }, { .0405, .0084 }, { .0270, .0044 }, { .0240, .0036 }, { 0, .0036 } }, 28, (k, w) => k == 5 || k == 4 ? Lit(Stitchblue(), 1.2) : Lit(C(.93, .90, .84), k < 4 ? .86 : 1));
        // held at the origin, its bowl ahead
        static void Cakespoon(Sculpt m) { m.Stick(new[] { C(0, .001, -.022), C(0, 0, 0), C(0, 0, .022), C(0, -.001, .030) }, new[] { .0024, .0019, .0017, .0026 }, SAPWOOD, t => .95, 7); Orb(m, C(0, -.0010, .0390), .0070, .0026, .0100, y => Lit(SAPWOOD, .92 + .1 * y), 10, 5); }
    }
}
