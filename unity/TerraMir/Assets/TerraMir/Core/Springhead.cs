// Step U1104: the source of the mountain brook (Core/BrookSpring, Core/BrookBed) and small things of the animals that were still balls. On the page the pool is ringed by ten grey balls, and three boards with a blue one between
// them lie over the water. Here the water comes out from between mossy boulders, runs through half a hollowed log on two crossed stakes and falls into the pool, where the rings widen; a ladle of birch bark hangs on a post.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] MOSSGREEN = { .125, .235, .028 }, MOSSPALE = { .265, .375, .055 };
        // a stone that lies in the open: half its measures, how much of its top is overgrown (0: none)
        internal static void Mossstone(Sculpt m, double[] at, double rx, double ry, double rz, double[] col, double moss, int seed, int fine = 2)
        {
            var box = new List<double>(); foreach (var q in new[] { C(1, 0, 0), C(-1, 0, 0), C(0, 1, 0), C(0, -1, 0), C(0, 0, 1), C(0, 0, -1) }) { box.Add(q[0] * rx); box.Add(q[1] * ry); box.Add(q[2] * rz); }
            var stone = Boulders.Make(box, new[] { 0, 2, 4, 4, 2, 1, 1, 2, 5, 5, 2, 0, 0, 4, 3, 4, 1, 3, 1, 5, 3, 5, 0, 3 }, seed, fine); int from = m.Count;
            for (int k = 0; k < stone.Shade.Count; k++)
            {
                double x = stone.Pos[k * 3], y = stone.Pos[k * 3 + 1], z = stone.Pos[k * 3 + 2], up = stone.Nor[k * 3 + 1], u = x / rx, v = z / rz, patch = .30 * Math.Sin(u * 3.1 + seed) * Math.Sin(v * 2.7 + seed * 1.7) + .16 * Math.Sin(u * 7 + v * 5 + seed), grown = moss * Ease(.22, .62, up + patch), vein = .92 + .16 * Math.Sin(y / ry * 5 + u * 2 + seed);
                m.Corner(C(at[0] + x, at[1] + y, at[2] + z), C(stone.Nor[k * 3], up, stone.Nor[k * 3 + 2]), Mix(Lit(col, vein), Mix(MOSSGREEN, MOSSPALE, .5 + 1.4 * patch), grown), stone.Shade[k]);
            }
            foreach (int k in stone.Tri) m.Tri.Add(from + k);
        }
        static void Dipperstone(Sculpt m) => Mossstone(m, C(0, 0, 0), .98, .90, .96, C(.170, .172, .155), .62, 5103);
        static void Hammerstone(Sculpt m) => Mossstone(m, C(0, 0, 0), .0345, .0262, .0305, C(.275, .260, .232), 0, 5105, 1);

        // half a log, hollowed out, along z from z0 to z1; the edges on top are at 0
        internal const double TROUGHOUT = .0490, TROUGHIN = .0375;
        internal static void Springtrough(Sculpt m, double z0, double z1)
        {
            const double OUT = TROUGHOUT, IN = TROUGHIN; const int S = 11, L = 12; double[] bark = C(.205, .115, .055), wood = C(.50, .315, .135), wet = C(.225, .130, .060);
            double Knot(double z, double a) => 1 + .035 * Math.Sin(z * 31 + a * 2) + .022 * Math.Sin(z * 57 - a * 3); double[] P(int s, double z, double r) { double a = Math.PI * s / (S - 1.0); return C(-Math.Cos(a) * r, -Math.Sin(a) * r, z); }
            void Skin(double r, bool inner)
            {
                int from = m.Count, first = m.Tri.Count; for (int l = 0; l <= L; l++) for (int s = 0; s < S; s++) { double z = z0 + (z1 - z0) * l / L, a = Math.PI * s / (S - 1.0); var p = P(s, z, inner ? r : r * Knot(z, a)); int i = inner ? -1 : 1; m.Corner(p, C(-Math.Cos(a) * i, -Math.Sin(a) * i, 0), inner ? Mix(wood, wet, Ease(.35, .75, Math.Sin(a))) : bark, inner ? .92 + .16 * Sculpt.Dice(s, 5111) : .70 + .75 * Sculpt.Dice(s * 7 + l / 2, 5112)); }
                for (int l = 0; l < L; l++) for (int s = 0; s + 1 < S; s++) { int a = from + l * S + s; m.Lay(a, a + 1, a + S); m.Lay(a + 1, a + S + 1, a + S); }
                m.Settle(first);
            }
            Skin(OUT, false); Skin(IN, true);
            // the two edges on top, and the ends with the rings of the wood
            foreach (int s in new[] { 0, S - 1 }) { int from = m.Count, first = m.Tri.Count; for (int l = 0; l <= L; l++) { double z = z0 + (z1 - z0) * l / L, a = Math.PI * s / (S - 1.0); m.Corner(P(s, z, OUT * Knot(z, a)), C(0, 1, 0), wood, .92 + .14 * Sculpt.Dice(l, 5113 + s)); m.Corner(P(s, z, IN), C(0, 1, 0), wood, 1.05); } for (int l = 0; l < L; l++) { int a = from + l * 2; m.Lay(a, a + 1, a + 2); m.Lay(a + 1, a + 3, a + 2); } m.Settle(first); }
            foreach (double z in new[] { z0, z1 }) { int from = m.Count, first = m.Tri.Count; double n = z == z1 ? 1 : -1; for (int j = 0; j < 4; j++) for (int s = 0; s < S; s++) { double a = Math.PI * s / (S - 1.0), t = j / 3.0; m.Corner(P(s, z, IN + (OUT * Knot(z, a) - IN) * t), C(0, 0, n), j == 3 ? bark : wood, j == 1 ? .78 : j == 3 ? 1.1 : 1.05); } for (int j = 0; j < 3; j++) for (int s = 0; s + 1 < S; s++) { int a = from + j * S + s; m.Lay(a, a + 1, a + S); m.Lay(a + 1, a + S + 1, a + S); } m.Settle(first); }
        }

        // a peeled post with the stump of a branch left on, .26 high, and on it a ladle of birch bark, sewn at the rim; it hangs towards x; below: how much lower the ground is
        internal static void Ladlepost(Sculpt m, double below)
        {
            Timber(m, C(0, -.0600 - below, 0), C(.0020, .2600, .0020), .0165, .0130, 5127, null, .07, 11); m.Stick(new[] { C(.0020, .1900, .0005), C(.0240, .2000, .0005), C(.0400, .2130, .0010), C(.0500, .2290, .0010) }, new[] { .0075, .0060, .0052, .0045 }, BARKED, t => 1 + .5 * t, 7);
            Ornaments.Put(m, q => Turn(q, new[,] { { 0, .0010 }, { .0230, .0010 }, { .0262, .0040 }, { .0285, .0200 }, { .0305, .0420 }, { .0305, .0420 }, { .0318, .0420 }, { .0318, .0480 }, { .0276, .0480 }, { .0276, .0480 }, { .0250, .0200 }, { .0215, .0060 }, { 0, .0050 } }, 18, (k, w) => k < 5 ? Lit(C(.80, .76, .66), Sculpt.Dice(Math.Round(w * 18 / 6.2832), 5129 + k) > .80 ? .34 : .96) : k < 9 ? C(.42, .200, .075) : C(.52, .33, .160)), C(.0650, .1640, .0010), 1);
            m.Stick(new[] { C(.0360, .1740, .0010), C(.0230, .1790, .0010), C(.0200, .1930, .0010), C(.0240, .2060, .0010), C(.0360, .2070, .0010) }, Even(5, .0036), C(.40, .235, .100), t => 1.05, 6);
        }

        // ---- fruit, eggs, seeds
        static void PalmNut(Sculpt m)
        {
            double[] shell = C(.165, .078, .028), pale = C(.36, .200, .085); Turn(m, new[,] { { 0, -.0170 }, { .0100, -.0155 }, { .0178, -.0090 }, { .0208, .0000 }, { .0190, .0085 }, { .0120, .0145 }, { .0040, .0172 }, { 0, .0180 } }, 18, (k, w) => Lit(Mix(shell, pale, .55 * Sculpt.Dice(Math.Round(w * 18 / 6.2832), 5131)), k == 3 ? 1.12 : .95), (k, w) => 1 + .022 * Math.Cos(w * 6));
            for (int k = 0; k < 5; k++) { double w = k * 1.2566 + .3; Orb(m, C(.0080 * Math.Cos(w), -.0148, .0080 * Math.Sin(w)), .0062, .0024, .0048, t => C(.105, .060, .028), 6, 4); }
        }
        static void ChimpsFig(Sculpt m)
        {
            double[] ripe = C(.30, .035, .085), green = C(.42, .33, .075); Turn(m, new[,] { { 0, -.0176 }, { .0034, -.0180 }, { .0064, -.0170 }, { .0140, -.0120 }, { .0176, -.0030 }, { .0160, .0060 }, { .0100, .0122 }, { .0046, .0160 }, { .0030, .0186 }, { 0, .0190 } }, 18, (k, w) => k == 1 ? C(.62, .22, .16) : Lit(Mix(ripe, green, Ease(5, 9, k) + (Sculpt.Dice(Math.Round(w * 18 / 6.2832) * 3 + k * 11, 5133) > .86 ? .55 : 0)), .92 + .14 * Math.Abs(Math.Sin(w * 4.5))), (k, w) => 1 + (k > 2 && k < 7 ? .016 * Math.Cos(w * 9) : 0));
        }
        static void TernsEgg(Sculpt m)
        {
            double[] cream = C(.82, .76, .64), spot = C(.170, .085, .040), grey = C(.50, .45, .41); int from = m.Count; Orb(m, C(0, .0150, 0), .0110, .0150, .0110, t => cream, 18, 14);
            for (int k = from; k < m.Count; k++) { double y = (m.Pos[k * 3 + 1] - .0150) / .0150, slim = 1 - .13 * y; m.Pos[k * 3] *= slim; m.Pos[k * 3 + 2] *= slim; double w = Math.Atan2(m.Pos[k * 3 + 2], m.Pos[k * 3]), blot = Math.Sin(w * 3 + y * 5) * Math.Sin(w * 5 - y * 7 + 1) + .5 * Math.Sin(w * 7 + y * 13 + 2) + .25 * y; var c = blot > .62 ? spot : blot > .42 ? grey : cream; if (Math.Abs(y) > .97) c = cream; for (int i = 0; i < 3; i++) m.Col[k * 3 + i] = c[i]; }
        }
        static void TurtlesEgg(Sculpt m) => Cobble(m, C(0, 0, 0), .0262, .0258, .0262, C(.92, .885, .800), 7);
        static void ToucansBerry(Sculpt m)
        {
            double[] red = C(.62, .055, .018), dark = C(.36, .020, .014); Orb(m, C(0, 0, 0), .0128, .0126, .0128, t => Mix(red, dark, Ease(.2, -.9, t)), 14, 10); for (int k = 0; k < 5; k++) { double w = k * 1.2566; Orb(m, C(.0036 * Math.Cos(w), .0122, .0036 * Math.Sin(w)), .0036, .0010, .0020, t => C(.150, .220, .040), 5, 3); }
            m.Stick(new[] { C(0, .0118, 0), C(.0008, .0150, .0003), C(.0024, .0172, .0010) }, new[] { .0012, .0010, .0012 }, C(.150, .170, .045), t => 1, 5);
        }
        // the otter's anvil and the clam it opens on it
        static void OttersClam(Sculpt m)
        {
            Mossstone(m, C(0, 0, 0), .0135, .0082, .0112, C(.280, .285, .300), 0, 5135, 1); double[] shell = C(.70, .565, .420), band = C(.42, .290, .190); foreach (int up in new[] { 1, -1 })
            {
                int from = m.Count, first = m.Tri.Count; const int R = 7, A = 16; for (int r = 0; r <= R; r++) for (int k = 0; k < A; k++) { double f = (double)r / R, w = 2 * Math.PI * k / A, x = Math.Cos(w) * f * .0140, z = Math.Sin(w) * f * .0150 - .0030 * (1 - f); m.Corner(C(.0040 + x, -.0060 + up * .0072 * Math.Pow(1 - f * f, .6), -.0260 + z), C(x, up * .010, z), Mix(shell, band, r % 2 == 1 ? .55 : 0), .92 + .14 * Math.Cos(w * 8)); }
                for (int r = 0; r < R; r++) for (int k = 0; k < A; k++) { int a = from + r * A + k, b = from + r * A + (k + 1) % A; m.Lay(a, b, a + A); m.Lay(b, b + A, a + A); } m.Settle(first);
            }
        }
        // a sunflower's seed: pointed, black, with pale stripes; it lies along z
        static void Sunseed(Sculpt m, double y, double rx, double ry, double rz) => new Hide(new[,] { { -rz, y, .22 * rx, .40 * ry, .40 * ry }, { -.55 * rz, y, .86 * rx, .90 * ry, .90 * ry }, { -.10 * rz, y, rx, ry, ry }, { .45 * rz, y, .66 * rx, .74 * ry, .74 * ry }, { rz, y, .10 * rx, .16 * ry, .16 * ry } }).Draw(m, 16, 2, (u, w) => Math.Abs(Math.Cos(w * 4)) > .72 ? C(.74, .68, .55) : C(.045, .036, .032));
        static void ChipmunksSeed(Sculpt m) => Sunseed(m, .0052, .0062, .0040, .0090);
        static void FlycatchersSeed(Sculpt m) => Sunseed(m, .0004, .0042, .0030, .0072);
        static void NestTwig(Sculpt m)
        {
            double[] c = C(.200, .112, .052); m.Stick(new[] { C(-.0440, .0890, .1310), C(-.0200, .0912, .1345), C(.0040, .0898, .1360), C(.0250, .0884, .1330), C(.0440, .0900, .1350) }, new[] { .0024, .0038, .0036, .0030, .0018 }, c, t => .85 + .4 * Sculpt.Dice(Math.Round(t * 4), 5137), 7); m.Stick(new[] { C(-.0060, .0900, .1360), C(.0060, .0930, .1450), C(.0120, .0940, .1510) }, new[] { .0022, .0017, .0010 }, c, t => 1.1, 5);
            foreach (var (o, d) in new[] { (C(.0120, .0940, .1505), C(.6, .25, .8)), (C(.0420, .0900, .1345), C(.9, .3, -.3)) }) Posed(m, o, C(d[2] * .2, 1, 0), d, q => Plate(q, 4, 5, (u, v) => { double x = 2 * u - 1; return C(x * .0050 * Math.Pow(Math.Sin(Math.PI * Math.Min(1, .06 + .94 * v)), .7), .0012 * Math.Abs(x) - .002 * v * v, .0130 * v); }, (u, v) => .0004, (u, v, up) => Lit(C(.20, .36, .060), Math.Abs(u - .5) < .1 ? 1.25 : .95)));
        }
    }

    // the works at the source, laid out over the ground as it is drawn; places: a to the side, b along the flow from the middle of the pool, in cells. The brook begins on the brow of a hillock, so the pool is dammed up behind with
    // a wall of stones and its water lies level; from the brow on it runs down with the ground
    public sealed class Springhead
    {
        public const double BACK = -.46, LIP = -.15, LEAP = .075, DAM = .55;    // the trough reaches from the one to the other, and the water leaps so far from its lip; how high the wall may be
        const double SUNK = .0130, WIDE = .62;                              // how deep under the trough's edge the water runs; how far across the strip reaches in the measure of Shaders/Stream (nothing ragged, no wet earth)
        // side, along, half as wide, half as deep, its top over the trough's edge, seed: the pile that the water comes out of
        static readonly double[][] PILE = { new[] { .005, -.590, .180, .130, .125, 1 }, new[] { -.155, -.470, .125, .125, .045, 2 }, new[] { .165, -.455, .120, .125, .030, 3 } };
        readonly Func<double, double, double> ground; readonly List<BrookBed.Row> rows; readonly int brow; readonly double x, z, fx, fz, head;
        public readonly bool Shown; public readonly double Level; public readonly double[] Fall;          // the pool's water; where the trough's water meets it, in the world

        public Springhead(List<BrookBed.Row> rows, Func<double, double, double> ground, Func<double, double, bool> free)
        {
            this.ground = ground; this.rows = rows; int k = (int)Math.Round(BrookBed.HEAD / BrookBed.STEP); if (rows == null || rows.Count < 24) return; var r = rows[k]; x = r.X; z = r.Z; fx = r.Sz; fz = -r.Sx;
            for (int n = 1; n < 14; n++) if (rows[n].Y > rows[brow].Y) brow = n; double low = double.MaxValue; for (int n = 0; n <= brow; n++) low = Math.Min(low, rows[n].Y); brow = Math.Max(brow, k); Level = rows[0].Y; for (int n = 1; n <= brow; n++) Level = Math.Max(Level, rows[n].Y); Level += BrookBed.OVER;
            Fall = Hung(0, LIP + LEAP, Level); head = Math.Max(Level, Spot(0, BACK)[1] + .06) + .125; Shown = Level - low < DAM && head - Level < .45; foreach (double b in new[] { BACK, LIP, 0 }) { var g = Grid(0, b); if (!free(g.x, g.z)) Shown = false; }
            if (!Shown) Fall[1] = Under(x, z) + BrookBed.OVER;
        }
        double Under(double gx, double gz) => Math.Max(LandShape.WATER, LavaBed.Drawn(ground, gx, gz));
        (double x, double z) Grid(double a, double b) => (x + a * fz + b * fx, z - a * fx + b * fz);
        double[] Spot(double a, double b) { var g = Grid(a, b); return Hung(a, b, Under(g.x, g.z)); }
        double[] Hung(double a, double b, double y) { var g = Grid(a, b); return new[] { g.x + TerraMath.Wdx(g.x, g.z), y, g.z + TerraMath.Wdz(g.x, g.z) }; }
        double Top(double b) => head + .030 * (LIP - b) / (LIP - BACK);     // the height of the trough's edges

        // another number when anything of it has to be laid out anew
        public long Key(Func<double, double, bool> free) { long s = Shown ? 1 : 0; if (Fall == null) return 0; unchecked { foreach (var p in PILE) { var g = Grid(p[0], p[1]); s = s * 1000003 + (long)(Spot(p[0], p[1])[1] * 4096) * 2 + (free(g.x, g.z) ? 1 : 0); } } return s; }

        // a stone that stands on the ground and reaches up to a height
        void Stand(Sculpt m, double[] foot, double top, double rx, double rz, int seed, double moss, int fine, double[] front)
        {
            double low = foot[1] - .02, ry = Math.Max(.028, (top - low) / 2), shade = .84 + .30 * Sculpt.Dice(seed, 5141); foot[1] = top - ry; Herds.Posed(m, foot, new double[] { 0, 1, 0 }, front, q => Herds.Mossstone(q, new double[3], rx, ry, rz, new[] { .265 * shade, .252 * shade, .220 * shade }, moss, 5143 + seed, fine));
        }

        // the stones, the trough on its stakes, the post with the ladle
        public void Works(Sculpt m, Func<double, double, bool> free)
        {
            if (!Shown) return; double[] front = { fx, 0, fz }, up = { 0, 1, 0 };
            // the wall round the pool: from the brow on the one side round the back to the brow on the other
            var edge = new List<double[]>(); for (int n = -brow - 2; n <= brow + 2; n++) { var r = rows[Math.Abs(n)]; int side = n < 0 ? -1 : 1; double off = r.Half * side; edge.Add(new[] { r.X + r.Sx * off, r.Z + r.Sz * off, n, side }); }
            double left = .03; for (int n = 1; n < edge.Count; n++)
            {
                double[] a = edge[n - 1], b = edge[n]; double l = Math.Sqrt((b[0] - a[0]) * (b[0] - a[0]) + (b[1] - a[1]) * (b[1] - a[1])), s = left; for (; s < l; s += .088)
                {
                    int seed = 20 + (int)(1000 * (n + s)) % 977; double px = a[0] + (b[0] - a[0]) * s / l, pz = a[1] + (b[1] - a[1]) * s / l, ox = px - x, oz = pz - z, o = Math.Max(1e-6, Math.Sqrt(ox * ox + oz * oz)); ox /= o; oz /= o; double wide = .050 + .022 * Sculpt.Dice(seed, 5147), thick = .040 + .014 * Sculpt.Dice(seed, 5149), gx = px + ox * thick * .55, gz = pz + oz * thick * .55; if (!free(gx, gz)) continue;
                    double low = Under(gx, gz), top = Level + .012 + .030 * Sculpt.Dice(seed, 5151); if (Math.Abs(b[2]) > brow) top = Math.Max(low + .035, top - .03 * (Math.Abs(b[2]) - brow)); double[] At(double out_) { double wx = gx + ox * out_, wz = gz + oz * out_; return new[] { wx + TerraMath.Wdx(wx, wz), Under(wx, wz), wz + TerraMath.Wdz(wx, wz) }; }
                    double[] look = { ox, 0, oz }; Stand(m, At(0), top, wide, thick, seed, .8, 2, look); if (top - low > .16) Stand(m, At(thick * 1.25), low + (top - low) * .58, wide * 1.25, thick * 1.2, seed + 1000, .9, 1, look);
                }
                left = s - l;
            }
            foreach (var p in PILE)
            {
                var g = Grid(p[0], p[1]); if (!free(g.x, g.z)) continue; var foot = Spot(p[0], p[1]); double low = foot[1], tall = head + p[4] - low; if (tall < .26) { Stand(m, foot, low + tall, p[2], p[3], (int)p[5], .95, 3, front); continue; }
                // one on the other, the lower one stouter and turned another way
                var under = Spot(p[0] * 1.12, p[1] - .02); Stand(m, under, low + tall * .60, p[3] * 1.22, p[2] * 1.08, (int)p[5] + 10, .9, 2, new[] { fz + .4 * fx, 0, .4 * fz - fx }); foot[1] = low + tall * .42; Stand(m, foot, low + tall, p[2], p[3], (int)p[5], .95, 3, front);
            }
            // a flat stone lies over the place where the water comes out
            Herds.Posed(m, Hung(.008, -.455, Top(-.455) + .060), new[] { .06, 1, .04 }, front, q => Herds.Mossstone(q, new double[3], .165, .040, .100, new[] { .285, .270, .232 }, 1, 5161, 3));
            double mid = (BACK + LIP) / 2, drop = (Top(BACK) - Top(LIP)) / (LIP - BACK), half = (LIP - BACK) / 2; Herds.Posed(m, Hung(0, mid, Top(mid)), new[] { fx * drop, 1, fz * drop }, front, q => Herds.Springtrough(q, -half, half));
            const double STAKES = LIP - .055; foreach (int s in new[] { -1, 1 }) { double[] foot = Spot(.062 * s, STAKES + .012 * s), over = Hung(-.066 * s, STAKES + .012 * s, Top(STAKES) + .034); foot[1] -= .05; Herds.Timber(m, foot, over, .0125, .0095, 5163 + s, null, .06, 8); }
            var post = Grid(-.375, -.115); if (free(post.x, post.z)) { var foot = Spot(-.375, -.115); double sunk = Math.Max(0, Level - .03 - foot[1]); foot[1] += sunk; Herds.Posed(m, foot, up, front, q => Herds.Ladlepost(q, sunk)); }
        }

        // the pool's water made level (its corners come first in the lists, BrookBed.Water) and full of froth round the place where the trough's water falls; the water in the trough and its fall, more of the strip that Shaders/Stream draws
        public void Water(List<double> pos, List<double> uv, List<double> more, List<int> tri)
        {
            if (!Shown) return;
            for (int k = 0; k < Math.Min(pos.Count / 3, 20 * BrookBed.ACROSS); k++)
            {
                int row = k / BrookBed.ACROSS; double flat = Math.Max(0, Math.Min(1, 1 - (row - brow) / 4.0)), dx = pos[k * 3] - Fall[0], dz = pos[k * 3 + 2] - Fall[2], near = 1 - Math.Sqrt(dx * dx + dz * dz) / .15; pos[k * 3 + 1] = Math.Max(pos[k * 3 + 1], pos[k * 3 + 1] + (Math.Min(Level, rows[row].Y + BrookBed.OVER + (row <= brow ? 9 : 0)) - pos[k * 3 + 1]) * flat);
                if (row <= brow) { more[k * 4] = 0; more[k * 4 + 1] *= .3; } if (near > 0) more[k * 4 + 1] = Math.Max(more[k * 4 + 1], Math.Min(1, near * 1.5));
            }
            const int RUN = 7, LEAPS = 8; int from = pos.Count / 3; double wide = Math.Sqrt(Herds.TROUGHIN * Herds.TROUGHIN - SUNK * SUNK), s = 0, foot = Fall[1] - .004, lip = Top(LIP) - SUNK;
            for (int l = 0; l <= RUN + LEAPS; l++)
            {
                double t = Math.Max(0, (l - RUN) / (double)LEAPS), b = l <= RUN ? BACK + .01 + (LIP - BACK - .01) * l / RUN : LIP + LEAP * t, y = l <= RUN ? Top(b) - SUNK : lip + (foot - lip) * t * t, half = wide * (l <= RUN ? 1.02 : 1 - .30 * t);
                for (int e = 0; e < BrookBed.ACROSS; e++)
                {
                    double u = 2.0 * e / (BrookBed.ACROSS - 1) - 1; var p = Hung(half * u, b, y - (l <= RUN ? 0 : .012 * u * u * t)); pos.AddRange(p); uv.Add(u * WIDE); uv.Add(s); more.Add(t > 0 ? .5 + .5 * t : .15); more.Add(.22 + (l <= RUN ? .15 * l / RUN : .62 * t)); more.Add(half); more.Add(1);
                    if (l > 0 && e + 1 < BrookBed.ACROSS) { int q = from + (l - 1) * BrookBed.ACROSS + e; tri.Add(q); tri.Add(q + BrookBed.ACROSS); tri.Add(q + 1); tri.Add(q + 1); tri.Add(q + BrookBed.ACROSS); tri.Add(q + BrookBed.ACROSS + 1); }
                }
                s += .05 + .05 * t;
            }
        }
    }
}
