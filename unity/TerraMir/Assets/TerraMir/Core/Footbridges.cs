// Step U1056: the footbridges and the steps up a ledge as they are built by hand. The page laid thick boards with wide gaps between square posts and square bars, and stacked plain boxes for the steps.
// Now a bridge lies on two logs over round piles that are dark where the water wets them; its boards lie close, each a little askew and nailed down; crossed poles fill the railing, a lantern shines at both
// of its ends, a long bridge carries a life ring and a short one a box of flowers. The steps are hewn stones with grass at their sides and a rope to hold on to.
// Where one walks is as before: the deck, its width and the treads keep their heights (LandShape.StandY).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Footbridges
    {
        public const double LAMP = 1.30, POST = .3600;      // how big the lantern is; how high the posts at the ends stand over the deck's middle
        // a bridge in the island's coordinates (z not mirrored)
        public static void Model(Bridge b, List<double> pos, List<double> nor, List<double> col, List<int> tri) => Herds.Footbridge(new Sculpt(pos, nor, col, tri), b);
        public static void Steps(LandShape land, int lo, int hi, List<double> pos, List<double> nor, List<double> col, List<int> tri) => Herds.Stonesteps(new Sculpt(pos, nor, col, tri), land, lo, hi);

        // the middle of the deck so far from the first shore's cell (as BridgeMesh)
        public static double[] Deck(Bridge b, double t)
        {
            double x = b.Ai + .5 + b.Di * t, z = b.Aj + .5 + b.Dj * t; return new[] { x + TerraMath.Wdx(x, z), (b.Ha + (b.Hb - b.Ha) * TerraMath.Clamp((t - .5) / b.N, 0, 1)) * LandShape.STEP + .06, z + TerraMath.Wdz(x, z) };
        }
    }

    public static partial class Herds
    {
        static readonly double[] DECKWOOD = { .440, .255, .108 }, WETWOOD = { .090, .070, .032 };

        internal static void Footbridge(Sculpt m, Bridge b)
        {
            const double T0 = .3; double t1 = b.N + 1 - .3, long1 = t1 - T0; var side = b.Di != 0 ? C(0, 0, 1) : C(1, 0, 0); int own = b.Ai * 31 + b.Aj * 17; double[] At(double t, double across, double up) { var p = Footbridges.Deck(b, t); return C(p[0] + side[0] * across, p[1] + up, p[2] + side[2] * across); }
            double[] Along(double t) => Sculpt.Unit(Sculpt.Less(At(t + .05, 0, 0), At(t - .05, 0, 0))); double[] Over(double t) { var d = Along(t); return Sculpt.Unit(C(-d[1] * d[0], d[0] * d[0] + d[2] * d[2], -d[1] * d[2])); }

            // two logs from shore to shore, the boards on them
            foreach (int s in new[] { -1, 1 }) { int n = Math.Max(3, (int)Math.Ceiling(long1 / .5) + 1); var log = new double[n][]; for (int k = 0; k < n; k++) log[k] = At(T0 + .02 + (long1 - .04) * k / (n - 1), s * .235, -.0340); m.Stick(log, Even(n, .0340), OAKEN, t => .62, 8); }
            int boards = Math.Max(4, (int)Math.Round(long1 / .128)); double step = long1 / boards;
            for (int k = 0; k < boards; k++)
            {
                double t = T0 + step * (k + .5), wide = step / 2 - .0045 - .0040 * Sculpt.Dice(k, own + 1), askew = .022 * (Sculpt.Dice(k, own + 2) - .5), over = .020 * (Sculpt.Dice(k, own + 3) - .5), light = .80 + .42 * Sculpt.Dice(k, own + 4), high = .0140 + .0050 * (Sculpt.Dice(k, own + 5) - .5); var up = Over(t); double half = .3640 + .0140 * Sculpt.Dice(k, own + 6);
                Slat(m, At(t - askew, over - half, high), At(t + askew, over + half, high), up, wide, .0150, Lit(k % 7 == 3 ? Mix(DECKWOOD, C(.36, .33, .28), .55) : k % 5 == 1 ? HONEYWOOD : DECKWOOD, light), own + k * 3);
                foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) { double[] nail = At(t + e * wide * .52, s * .235, high + .0158); var ring = new double[5][]; var d = Along(t); for (int i = 0; i < 5; i++) { double w = 2 * Math.PI * i / 5; ring[i] = C(nail[0] + (d[0] * Math.Cos(w) + side[0] * Math.Sin(w)) * .0052, nail[1] + d[1] * Math.Cos(w) * .0052, nail[2] + (d[2] * Math.Cos(w) + side[2] * Math.Sin(w)) * .0052); } Inlay(m, up, WROUGHT, 1.2, ring); }
            }

            // the piles: from the bed of the sea up to the handrail, a beam over each pair; dark and green at the water
            int bays = Math.Max(1, b.N + 1); double bottom = LandShape.ShoreLevel119(LandShape.DEEP_Y); double Post(int k) => T0 + .05 + (long1 - .10) * k / bays;
            for (int k = 0; k <= bays; k++)
            {
                bool end = k == 0 || k == bays; double t = Post(k); foreach (int s in new[] { -1, 1 })
                {
                    double r = end ? .0420 : .0345, lean = .012 * (Sculpt.Dice(k * 2 + s, own + 7) - .5); var top = At(t, s * .3600, end ? Footbridges.POST : .3000); double wet = LandShape.WATER; double[] On(double y) => C(top[0] + side[0] * lean * (top[1] - y), y, top[2] + side[2] * lean * (top[1] - y));
                    m.Stick(new[] { On(bottom), On(wet - .30), On(wet + .025) }, new[] { r * 1.10, r * 1.08, r * 1.05 }, WETWOOD, e => .9, 9); m.Stick(new[] { On(wet + .015), On(wet + .080), On((wet + top[1]) / 2), On(top[1] - .0120), On(top[1]) }, new[] { r * 1.045, r * 1.04, r, r * .97, r * .80 }, OAKEN, e => .60 + .42 * Math.Min(1, e * 3), 9);
                    for (int i = 0; i < 5; i++) { double w = 2 * Math.PI * (i + Sculpt.Dice(i, k + s + own)) / 5, y = wet + .010 + .030 * Sculpt.Dice(i, own + 9 + k); Lock(m, C(top[0] + Math.Cos(w) * r * 1.04, y, top[2] + Math.Sin(w) * r * 1.04), C(Math.Cos(w) * .10, -1, Math.Sin(w) * .10), C(Math.Cos(w), 0, Math.Sin(w)), .050 + .045 * Sculpt.Dice(i, own + 11), .0130, C(.060, .150, .035), .8 + .5 * Sculpt.Dice(i, own + 12), .1, true); }
                    if (!end) { Ornaments.Put(m, e => Turn(e, new[,] { { r * .80, 0 }, { 0, .0040 } }, 9, (i, w) => SAPWOOD), C(top[0], top[1] + r * .10, top[2]), 1); continue; }
                    // the four posts at the ends: a ring of rope, and a lantern or a ball
                    var band = new double[13][]; for (int c = 0; c < 2; c++) { for (int i = 0; i <= 12; i++) { double w = 2 * Math.PI * i / 12; band[i] = C(top[0] + Math.Cos(w) * r * 1.06, top[1] - .070 - .018 * c, top[2] + Math.Sin(w) * r * 1.06); } m.Stick(band, Even(13, .0095), HEMPEN, e => .95 + .1 * c, 5); }
                    if (s > 0 == (k == 0)) { Ornaments.Put(m, q => Turn(q, new[,] { { r * 1.24, 0 }, { r * 1.24, .0120 }, { r * .90, .0200 }, { 0, .0210 } }, 10, (i, w) => Lit(OAKEN, 1.25)), C(top[0], top[1] - .002, top[2]), 1); Ornaments.Put(m, WatchLamp, C(top[0], top[1] + .0180 + HANGS * Footbridges.LAMP, top[2]), Footbridges.LAMP, .4 + k); }
                    else { Ornaments.Put(m, q => Turn(q, new[,] { { r * 1.20, 0 }, { r * 1.20, .0100 }, { r * .60, .0180 }, { r * .55, .0240 } }, 10, (i, w) => Lit(OAKEN, 1.20)), C(top[0], top[1] - .002, top[2]), 1); Orb(m, C(top[0], top[1] + .0480, top[2]), .0330, .0310, .0330, e => Lit(HONEYWOOD, 1.05), 11, 7); }
                }
                var beam = At(t, 0, -.0870); Beam(m, beam, C(side[0] > 0 ? .4300 : .0280, .0240, side[2] > 0 ? .4300 : .0280), Lit(OAKEN, .72), own + 40 + k, 2, .3);
            }

            // the railing: a handrail over the posts, two crossed poles in every bay
            for (int k = 0; k < bays; k++) foreach (int s in new[] { -1, 1 })
                {
                    double a = Post(k), z = Post(k + 1), r0 = k == 0 ? .030 : -.022, r1 = k == bays - 1 ? -.030 : .022, unit = 1; double[] A = At(a + r0 * unit, s * .3600, .3100), Z = At(z + r1 * unit, s * .3600, .3100); Slat(m, A, Z, Over((a + z) / 2), .0350, .0130, Lit(HONEYWOOD, .92 + .16 * Sculpt.Dice(k + s, own + 15)), own + 60 + k * 2 + s);
                    foreach (int up in new[] { 0, 1 }) { double[] A2 = At(a + .030, s * (.3600 + .009 * (up * 2 - 1)), up == 0 ? .0650 : .2700), Z2 = At(z - .030, s * (.3600 + .009 * (up * 2 - 1)), up == 0 ? .2700 : .0650); m.Stick(new[] { A2, C((A2[0] + Z2[0]) / 2, (A2[1] + Z2[1]) / 2 + .004, (A2[2] + Z2[2]) / 2), Z2 }, new[] { .0140, .0132, .0122 }, HONEYWOOD, e => .84 + .14 * up, 7); }
                    double[] mid = At((a + z) / 2, s * .3780, .1680); var band = new double[9][]; for (int i = 0; i < 9; i++) { double w = 2 * Math.PI * i / 8; var d = Along((a + z) / 2); band[i] = C(mid[0] - side[0] * s * .018 + d[0] * Math.Cos(w) * .020 + side[0] * Math.Sin(w) * .026, mid[1] + Math.Cos(w) * .020, mid[2] - side[2] * s * .018 + d[2] * Math.Cos(w) * .020 + side[2] * Math.Sin(w) * .026); } m.Stick(band, Even(9, .0065), HEMPEN, e => 1, 5);
                }

            // over deep water a ring to throw, over a narrow one flowers on both sides; seen from the water and from the shore
            { int mid = bays / 2; var o = C(side[0], 0, side[2]); if (b.N >= 4) { double t = (Post(mid) + Post(mid + 1)) / 2; Lifebuoy(m, At(t, .4130, .2050), o); } else foreach (int s in new[] { -1, 1 }) { double t = (Post(mid) + Post(Math.Max(0, mid - 1))) / 2; if (bays == 1) t = (Post(0) + Post(1)) / 2; if (bays % 2 == 1) t = (Post(mid) + Post(mid + 1)) / 2; Flowertrough(m, At(t, s * .4350, .2100), C(side[0] * s, 0, side[2] * s), .1500, own + s); } }
        }

        // a box of boards on a railing, n: outwards; geraniums that hang over its edge
        static void Flowertrough(Sculpt m, double[] at, double[] n, double half, int seed) => Posed(m, at, C(0, 1, 0), n, q =>
        {
            foreach (int s in new[] { -1, 1 }) { Beam(q, C(0, 0, s * .0400), C(half, .0360, .0075), CURTAINTEAL, seed + s, 2, .3); Beam(q, C(s * half, 0, 0), C(.0075, .0360, .0400), CURTAINTEAL, seed + 3 + s, 2, .3); q.Stick(new[] { C(s * half * .6, .0440, -.0780), C(s * half * .6, .0480, -.0420), C(s * half * .6, -.0380, -.0480) }, Even(3, .0050), WROUGHT, t => 1.2, 5); } Beam(q, C(0, -.0300, 0), C(half, .0060, .0400), OAKEN, seed + 5, 1, .2); Beam(q, C(0, .0220, 0), C(half * .97, .0060, .0360), TILLED, seed + 6, 1, .2);
            double[][] petals = { C(.900, .200, .110), C(.940, .860, .700), C(.930, .360, .300), C(.960, .580, .080) }; double[] leaf = C(.110, .330, .055);
            for (int k = 0; k < 40; k++) { double u = (Sculpt.Dice(k, seed + 7) * 2 - 1) * half * .94, w = 6.283 * Sculpt.Dice(k, seed + 8), out0 = Sculpt.Dice(k, seed + 9) * 1.35 - .35; var d = Sculpt.Unit(C(Math.Cos(w) * .5, .75 - out0 * 1.1, Math.Sin(w) * .3 + out0)); Lock(q, C(u, .0260, .010 + .026 * out0), d, Sculpt.Unit(C(0, .8, .7)), .048 + .034 * Sculpt.Dice(k, seed + 10), .0190, leaf, .75 + .6 * Sculpt.Dice(k, seed + 11), .5, true); }
            for (int k = 0; k < 16; k++) { double u = -half * .88 + half * 1.76 * k / 15, high = .062 + .040 * Sculpt.Dice(k, seed + 12), far = k % 2 == 0 ? .016 + .038 * Sculpt.Dice(k, seed + 13) : -.024 + .030 * Sculpt.Dice(k, seed + 13); Shrubs.Bloom(q, C(u, high - far * .5, far), Sculpt.Unit(C(.5 * (Sculpt.Dice(k, seed + 14) - .5), 1, k % 2 == 0 ? .75 : -.45)), .0400 + .0080 * Sculpt.Dice(k, seed + 15), 5, petals[(k * 3 + seed & 1023) % 4], C(.95, .72, .12), .25, k); }
        });

        // ---- the steps up a ledge: the page's treads, hewn
        internal static void Stonesteps(Sculpt m, LandShape land, int a, int b)
        {
            int w = land.W, ai = a % w, aj = a / w, di = b % w - ai, dj = b / w - aj; double y0 = LandShape.LevelY(land.Heights[a]), y1 = LandShape.LevelY(land.Heights[b]), bx = ai + .5 + di * .5, bz = aj + .5 + dj * .5; const double RUN = .78; int n = Math.Max(4, (int)Math.Floor((y1 - y0) / .15 + .5)), own = ai * 13 + aj * 29;
            var side = di != 0 ? C(0, 0, 1) : C(1, 0, 0); bool cold = land.Cold(a) || land.Cold(b); double[] Stone(int k) => cold ? Mix(HEWNSTONES[k & 3], C(.40, .42, .46), .75) : HEWNSTONES[k & 3]; double[] At(double t, double across, double y) { double x = bx + di * t, z = bz + dj * t; return C(x + TerraMath.Wdx(x, z) + side[0] * across, y, z + TerraMath.Wdz(x, z) + side[2] * across); }
            for (int k = 0; k < n; k++)
            {
                double t = -.52 + RUN * (k + .5) / n, top = y0 + (y1 - y0) * (k + 1) / n, deep = RUN / n / 2; double cut = -.05 + .22 * (Sculpt.Dice(k, own + 1) - .5); double[] Half(double across, double high, double along) => di != 0 ? C(along, high, across) : C(across, high, along);
                // under the tread rough stones in bond, the tread itself of two slabs that jut out a little
                double split = -.055 + .11 * Sculpt.Dice(k, own + 12); double[] ends = { -.2680, k % 2 == 0 ? -.10 + split * .5 : split, k % 2 == 0 ? .10 + split * .5 : .2680, .2680 }; double low = top - .30 - (y1 - y0) / n, h = (top - .0500 - low) / 2;
                for (int e = 0; e < (k % 2 == 0 ? 3 : 2); e++) { double tone = Sculpt.Dice(e + k * 3, own + 5); Beam(m, At(t - .010 * Sculpt.Dice(e, own + 3 + k), (ends[e] + ends[e + 1]) / 2, low + h), Half((ends[e + 1] - ends[e]) / 2 - .0030, h, deep + .006), Lit(Mix(Stone(k * 2 + e), tone > .6 ? C(.36, .27, .17) : C(.34, .36, .33), .45 * Math.Abs(tone - .5) * 2), .62 + .30 * Sculpt.Dice(e + k, own + 13)), own + k * 5 + e, 1, .40); }
                foreach (int s in new[] { -1, 1 }) { double from = s < 0 ? -.2850 - .014 * Sculpt.Dice(k, own + 6) : cut + .004, to = s < 0 ? cut - .004 : .2850 + .014 * Sculpt.Dice(k, own + 7); Beam(m, At(t - .008 - .006 * Sculpt.Dice(k * 2 + s, own + 14), (from + to) / 2, top - .0260), Half((to - from) / 2, .0260, deep + .014), Lit(Mix(Stone(k + s + 1), C(.62, .52, .38), cold ? .15 : .50), .80 + .34 * Sculpt.Dice(k + s, own + 8)), own + 90 + k * 2 + s, 2, .34); }
                foreach (int s in new[] { -1, 1 })
                {
                    if (Sculpt.Dice(k * 2 + s, own + 9) > .72) continue; var p = At(t - deep * .4, s * (.3050 + .02 * Sculpt.Dice(k, own + 10)), top - (y1 - y0) / n - .0200);
                    if (!cold) Courtyard.Tuft(m, p[0], p[1], p[2], .085 + .050 * Sculpt.Dice(k + s, own + 11), 5, C(.105, .300, .048), own + k * 3 + s); else { var q = At(t + deep * .30, s * (.2250 + .03 * Sculpt.Dice(k, own + 10)), top); Orb(m, q, di != 0 ? deep * .62 : .0700, .0200, di != 0 ? .0700 : deep * .62, e => C(.86, .90, .97), 10, 6); }      // in the snowy country what the shovel left
                }
            }
            // a post below, one above, a rope that hangs between them
            double[] foot = At(-.56, .3300, y0), head = At(.30, .3300, y1); foreach (var (p, h) in new[] { (foot, .4300), (head, .4000) }) { m.Stick(new[] { C(p[0], p[1] - .1500, p[2]), C(p[0], p[1] + h - .0120, p[2]), C(p[0], p[1] + h, p[2]) }, new[] { .0330, .0290, .0230 }, OAKEN, e => .75 + .25 * e, 9); Ornaments.Put(m, e => Turn(e, new[,] { { .0230, 0 }, { 0, .0040 } }, 9, (i, q) => SAPWOOD), C(p[0], p[1] + h + .003, p[2]), 1); var ring = new double[11][]; for (int i = 0; i < 11; i++) { double q = 2 * Math.PI * i / 10; ring[i] = C(p[0] + Math.Cos(q) * .0330, p[1] + h - .0700, p[2] + Math.Sin(q) * .0330); } m.Stick(ring, Even(11, .0125), HEMPEN, e => 1, 6); }
            var rope = new double[11][]; for (int i = 0; i <= 10; i++) { double t = i / 10.0; rope[i] = C(foot[0] + (head[0] - foot[0]) * t, foot[1] + .3600 + (head[1] + .3300 - foot[1] - .3600) * t - .0900 * 4 * t * (1 - t), foot[2] + (head[2] - foot[2]) * t); } m.Stick(rope, Even(11, .0125), HEMPEN, e => 1, 6);
        }
    }
}
