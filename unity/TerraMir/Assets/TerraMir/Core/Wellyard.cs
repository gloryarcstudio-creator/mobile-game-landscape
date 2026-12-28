// Step U1032: water and wind: the well with its sweep, the rain barrel, the fish rack and the wind chimes. They were square bars and grey blades. Now the well is a crib of round logs under a forked trunk, with a stone
// on the pole and a tin pail on a rope; the barrel bulges between iron hoops and drinks from a shingled little roof through a hollowed log; on the rack hang fish with fins and tails; the chimes are brass and hang from
// a bent branch over a sail that turns in the wind. In the models' own space, y up; Core/Sweep, Core/RainBarrel and Core/FishRacks keep their measures.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] DEEPWATER = { .030, .150, .190 }, RAINWATER = { .060, .230, .290 }, CHIMEBRASS = { .820, .540, .170 };

        // a peeled round log with its cut ends, `out` beyond both places
        static void Roundlog(Sculpt m, double[] a, double[] b, double r, double beyond, int seed)
        {
            var d = Sculpt.Unit(Sculpt.Less(b, a)); double l = Math.Sqrt(Rounding.Dot(Sculpt.Less(b, a), Sculpt.Less(b, a))) + 2 * beyond; double[] ring = { 0, .26, .60, .90, .90, 1, 1.02, .98, 1, .90, .90, .60, .26, 0 }, at = { 0, 0, 0, 0, 0, .0045, l * .33, l * .66, l - .0045, l, l, l, l, l }; var row = new double[14, 2]; for (int k = 0; k < 14; k++) { row[k, 0] = ring[k] * r; row[k, 1] = at[k]; }
            Posed(m, Plus(a, d, -beyond), d, Math.Abs(d[1]) < .9 ? C(0, 1, 0) : C(0, 0, 1), q => Turn(q, row, 12, (k, w) => { int e = Math.Min(k, 13 - k); return e == 0 ? HEARTWOOD : e == 1 ? Lit(SAPWOOD, .78) : e == 2 ? SAPWOOD : e == 3 ? Lit(SAPWOOD, .90) : Lit(HONEYWOOD, .74 + .40 * Sculpt.Dice(Math.Round(w * 1.91), seed)); }));
        }

        // ---- the well: the crib round (0, 0, .18), the trunk that carries the pole at z -.32 (Sweep.SH_PIV)
        internal static void WellTrim(Sculpt m, bool shown)
        {
            for (int k = 0; k < 4; k++) { double y = .0350 + .0650 * k; foreach (double z in new[] { .0300, .3300 }) Roundlog(m, C(-.1500, y, z), C(.1500, y, z), .0320, .0480, 701 + k * 7 + (int)(z * 10)); foreach (double x in new[] { -.1500, .1500 }) Roundlog(m, C(x, y + .0325, .0300), C(x, y + .0325, .3300), .0320, .0480, 704 + k * 7 + (x > 0 ? 1 : 0)); }
            // a rim of planks to set the pail on, the water inside
            foreach (double z in new[] { .0250, .3350 }) Beam(m, C(0, .2990, z), C(.2000, .0085, .0380), HONEYWOOD, 731 + (int)(z * 10), 2); foreach (double x in new[] { -.1540, .1540 }) Beam(m, C(x, .2985, .1800), C(.0370, .0080, .1160), HONEYWOOD, 735 + (x > 0 ? 1 : 0), 2);
            { int f = m.Count; const int N = 8; for (int j = 0; j <= N; j++) for (int i = 0; i <= N; i++) { double x = -.1300 + .2600 * i / N, z = .0500 + .2600 * j / N, r = Math.Sqrt(x * x + (z - .18) * (z - .18)); m.Corner(C(x, .2000 + .0010 * Math.Sin(r * 150), z), C(.12 * Math.Cos(r * 150) * x / (r + .01), 1, .12 * Math.Cos(r * 150) * (z - .18) / (r + .01)), Lit(DEEPWATER, 1 + .45 * Math.Max(0, Math.Sin(r * 150)))); } for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { int a = f + j * (N + 1) + i; m.Face(a, a + 1, a + N + 2); m.Face(a, a + N + 2, a + N + 1); } }
            // the forked trunk, stones round its foot, an iron pin through the fork
            Timber(m, C(0, -.0200, -.3200), C(0, .9000, -.3200), .0440, .0340, 741, null, .06, 12); foreach (int s in new[] { -1, 1 }) Timber(m, C(s * .0080, .8600, -.3200), C(s * .0540, 1.0450, -.3200), .0290, .0190, 743 + s, null, .05, 9); m.Stick(new[] { C(-.0760, Sweep.SH_PIV[1] + .0060, -.3200), C(.0760, Sweep.SH_PIV[1] + .0060, -.3200) }, Even(2, .0070), WROUGHT, t => 1.6, 8);
            for (int k = 0; k < 7; k++) { double w = k * .8976 + .3, r = .0780 + .0140 * Sculpt.Dice(k, 5); Cobble(m, C(r * Math.Cos(w), .0140, -.3200 + r * Math.Sin(w)), .0360 + .0080 * Sculpt.Dice(k, 6), .0280, .0310, Lit(FIELDSTONES[k % 4], 1.05), 751 + k); }
            // a pail at the side, a scoop on the rim, a flat stone to stand on
            Posed(m, C(.2700, 0, -.0600), C(0, 1, 0), C(.4, 0, 1), q => { Staved(q, C(0, 0, 0), .0400, .0500, .0800, HONEYWOOD, 761); Pool(q, .0450, .0660, RAINWATER); q.Stick(Arch(.0490, .0700, .1250, 12), Even(13, .0024), WROUGHT, t => 1.5, 5); }); Posed(m, C(-.1600, .3075, .2300), C(0, 1, 0), C(.3, 0, 1), q => { Turn(q, new[,] { { 0, .0010 }, { .0150, .0010 }, { .0220, .0100 }, { .0230, .0200 }, { .0205, .0200 }, { .0180, .0100 }, { 0, .0050 } }, 14, (k, w) => k > 4 ? Lit(HONEYWOOD, .6) : HONEYWOOD); q.Stick(new[] { C(0, .0150, .0200), C(0, .0190, .0850) }, new[] { .0050, .0042 }, HONEYWOOD, t => 1, 7); });
            Cobble(m, C(.0200, .0040, .4550), .1150, .0140, .0520, Lit(FIELDSTONES[0], 1.1), 763); if (!shown) return; double th = Sweep.SH_UP; Sweep.Tip(th, out double ty, out double tz); Posed(m, C(0, Sweep.SH_PIV[1], Sweep.SH_PIV[2]), C(0, Math.Cos(th), -Math.Sin(th)), C(0, Math.Sin(th), Math.Cos(th)), Wellsweep); Posed(m, C(0, ty, tz), C(0, 1, 0), C(0, 0, 1), Wellrope);
        }
        // the pole round its pin, the rope's end at z .62, a stone lashed under the other one
        internal static void Wellsweep(Sculpt m)
        {
            m.Stick(new[] { C(0, .0020, -.3650), C(0, .0010, -.3580), C(0, 0, -.2000), C(0, .0040, 0), C(0, .0060, .2500), C(0, .0030, .5000), C(0, 0, .6350) }, new[] { .0290, .0325, .0310, .0280, .0230, .0180, .0150 }, HONEYWOOD, t => .92 + .10 * Math.Sin(t * 14), 11); Posed(m, C(0, .0020, -.3650), C(0, 0, -1), C(0, 1, 0), q => Turn(q, new[,] { { .0285, .0004 }, { .0190, .0010 }, { .0080, .0012 }, { 0, .0012 } }, 11, (k, w) => k == 2 ? Lit(SAPWOOD, .8) : k == 3 ? HEARTWOOD : SAPWOOD));
            Cobble(m, C(0, -.0820, -.2720), .0600, .0540, .0720, Lit(FIELDSTONES[0], 1.1), 771); foreach (double z in new[] { -.3050, -.2700, -.2350 }) { var ring = new double[17][]; for (int k = 0; k <= 16; k++) { double w = 2 * Math.PI * k / 16; ring[k] = C(.0610 * Math.Sin(w) * (1 - .18 * Math.Cos(w)), -.0500 - .0900 * Math.Cos(w), z + .0060 * Math.Sin(w * 2)); } m.Stick(ring, Even(17, .0046), WITHY, t => 1.05 + .2 * Math.Sin(t * 90), 5); }
            Posed(m, C(0, 0, .6100), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { .0150, 0 }, { .0195, .0020 }, { .0195, .0160 }, { .0150, .0180 } }, 12, (k, w) => Lit(WROUGHT, 1.6)));
        }
        // the rope from the pole's end down to the pail, its foot .48 lower
        internal static void Wellrope(Sculpt m)
        {
            Rope(m, new[] { C(0, .0050, 0), C(.0010, -.1200, 0), C(-.0010, -.2400, .0010), C(0, -.3450, 0) }, .0052, WITHY, 30); Posed(m, C(0, -.4800, 0), C(0, 1, 0), C(0, 0, 1), q => { Pail(q, .0380, .0500, .0840, TINNED, .0500, .1360, 773); Pool(q, .0470, .0700, RAINWATER); });
        }

        // ---- the rain barrel: water up to y .31 (RainBarrel.SurfaceY), the drops fall from (-.03, .46, -.03)
        internal static void RainTrim(Sculpt m)
        {
            double R(double h) => .1330 + .0190 * Math.Sin(Math.PI * h); foreach (int s in new[] { -1, 1 }) Beam(m, C(s * .0700, .0110, 0), C(.0180, .0110, .1350), OAKEN, 781 + s); Staves(m, R, .0220, .3500, 16, HONEYWOOD, .0120, .0380, OAKEN, 783);
            foreach (double h in new[] { .08, .30, .70, .92 }) { double y = .0220 + .3280 * h; Turn(m, new[,] { { R(h - .025) - .001, y - .0095 }, { R(h - .025) + .0045, y - .0090 }, { R(h + .025) + .0045, y + .0090 }, { R(h + .025) - .001, y + .0095 } }, 32, (k, w) => Lit(WROUGHT, k == 1 || k == 2 ? 1.5 + .2 * Math.Sin(w * 9) : 1)); }
            // a post with a shingled little roof that gathers the rain, a hollowed log that leads it to the barrel
            Beam(m, C(-.2400, .3000, -.2000), C(.0170, .3000, .0170), HONEYWOOD, 785); double[] up = Sculpt.Unit(C(.42, 1, .42)), along = Sculpt.Unit(C(1, -.42, 0)); Posed(m, C(-.2650, .6260, -.2250), up, C(1, 0, 1), q => { Beam(q, C(0, -.0060, 0), C(.0820, .0060, .0760), HONEYWOOD, 787, 3); for (int r = 0; r < 4; r++) for (int k = 0; k < 4; k++) { double x = -.0660 + .0440 * k + (r % 2 == 0 ? .0040 : -.0040), z = .0660 - .0410 * r; Posed(q, C(x, .0060 + .0020 * r, z), C(0, 1, .16), C(0, -.16, 1), p => Beam(p, C(0, 0, 0), C(.0205, .0030, .0270), Lit(LAGOON, .85 + .35 * Sculpt.Dice(k, r + 9)), 789 + k + r * 4, 1)); } });
            double[] A = C(-.2150, .5820, -.1800), B = C(-.0260, .4800, -.0230); { var dir = Sculpt.Unit(Sculpt.Less(B, A)); var side = Sculpt.Unit(C(-dir[2], 0, dir[0])); var down = Rounding.Cross(dir, side); if (down[1] > 0) down = C(-down[0], -down[1], -down[2]); Plate(m, 9, 7, (s, t) => { double w = Math.PI * (t - .5) * 1.05, r = .0270; return C(A[0] + (B[0] - A[0]) * s + r * (side[0] * Math.Sin(w) + down[0] * Math.Cos(w)), A[1] + (B[1] - A[1]) * s + r * (side[1] * Math.Sin(w) + down[1] * Math.Cos(w)), A[2] + (B[2] - A[2]) * s + r * (side[2] * Math.Sin(w) + down[2] * Math.Cos(w))); }, (s, t) => .0045, (s, t, u) => Lit(HONEYWOOD, .86 + .24 * Sculpt.Dice(Math.Floor(t * 7), 4))); foreach (double t in new[] { .16, .84 }) { var ring = new double[9][]; for (int k = 0; k <= 8; k++) { double w = Math.PI * (k / 8.0 - .5) * 1.1; ring[k] = Plus(Plus(Plus(A, Sculpt.Less(B, A), t), side, .0325 * Math.Sin(w)), down, .0325 * Math.Cos(w)); } m.Stick(ring, Even(9, .0042), WITHY, q => 1.1, 6); } }
            m.Stick(new[] { C(-.2300, .4600, -.1900), C(-.1700, .5250, -.1420) }, Even(2, .0110), HONEYWOOD, t => .95, 8);
            // a ladle over the rim, cobbles and tufts of green round the foot
            m.Stick(new[] { C(.1240, .3420, -.0480), C(.1380, .3620, -.0530), C(.1560, .3520, -.0600), C(.1640, .2500, -.0630) }, new[] { .0050, .0052, .0050, .0046 }, HONEYWOOD, t => 1.08, 7); Posed(m, C(.1740, .2180, -.0670), C(0, 1, 0), null, q => Turn(q, new[,] { { 0, 0 }, { .0150, .0010 }, { .0250, .0130 }, { .0265, .0290 }, { .0240, .0290 }, { .0215, .0140 }, { 0, .0060 } }, 14, (k, w) => k > 4 ? Lit(HONEYWOOD, .6) : HONEYWOOD)); for (int k = 0; k < 9; k++) { double w = 2.2 + k * .42, r = .1720 + .0160 * Sculpt.Dice(k, 7); Cobble(m, C(r * Math.Cos(w), .0060, r * Math.Sin(w)), .0230 + .0080 * Sculpt.Dice(k, 8), .0140, .0200, Lit(FIELDSTONES[k % 4], 1.1), 811 + k); }
            Posed(m, C(0, .0420, 0), C(0, 1, 0), C(0, 0, 1), Barrelwater);      // the view lays the water over it, as high as it stands
        }
        // the water of the barrel round its own middle, with rings running out
        internal static void Barrelwater(Sculpt m) { const int N = 9; var row = new double[N, 2]; for (int k = 0; k < N; k++) { double t = 1 - (double)k / (N - 1); row[k, 0] = .1270 * t; row[k, 1] = k == 0 ? .0010 : .0014 * Math.Sin(k * 2.2); } Turn(m, row, 22, (k, w) => Lit(RAINWATER, k == 0 ? 1.7 : k % 3 == 1 ? 1.45 : .92 + .10 * Math.Sin(w * 2 + k))); }

        // ---- the fish rack: two rods .575 up at z -.07 and .07 (FishRacks.SLOT)
        internal static void RackTrim(Sculpt m, bool shown)
        {
            foreach (int s in new[] { -1, 1 })
            {
                double x = s * .3400; Timber(m, C(x, -.0100, 0), C(x, .6350, 0), .0200, .0150, 831 + s, null, .06, 10); foreach (int e in new[] { -1, 1 }) Timber(m, C(x, -.0060, e * .1350), C(x, .2700, e * .0100), .0125, .0105, 834 + s + 3 * e, null, .06, 8); m.Stick(new[] { C(x, .5520, -.1100), C(x, .5520, .1100) }, Even(2, .0115), HONEYWOOD, t => .95, 9);
                for (int k = 0; k < 3; k++) { Turn2Ring(m, C(x, .5440 + .0080 * k, 0), .0215 - .0010 * k, .0034); } foreach (int e in new[] { -1, 1 }) for (int k = 0; k < 2; k++) m.Stick(Ringed(C(s * (.3340 + .0120 * k), .5640, e * .0700), .0215), Even(13, .0030), WITHY, t => 1.1, 5);
            }
            foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(-.3950, .5740, e * .0700), C(-.1000, .5720, e * .0700), C(.1500, .5730, e * .0700), C(.3950, .5750, e * .0700) }, new[] { .0080, .0092, .0088, .0075 }, HONEYWOOD, t => 1.05, 9);
            // a tub of brine, a basket with the next ones, a sack of salt
            Staved(m, C(.1800, 0, .2400), .0720, .0860, .0800, HONEYWOOD, 841); Posed(m, C(.1800, 0, .2400), C(0, 1, 0), null, q => Pool(q, .0785, .0640, C(.150, .300, .330))); Posed(m, C(-.1700, 0, .2500), C(0, 1, 0), null, q => Basket(q, Bowed(.0560, .0720, 0, .0560, .04), 4, 15, WITHY, WITHYDARK, .0050, 0, 0, 0, 843)); for (int k = 0; k < 5; k++) { double w = -.9 + .45 * k; int from = m.Count; Posed(m, C(-.1700 + .0200 * (k - 2), .0520 + .0070 * (k % 2), .2520), C(Math.Sin(w) * .9, .42, .55 * Math.Cos(w * 2)), C(Math.Cos(w), 0, .3), q => { int a = q.Count; Rackfish(q); for (int i = a; i < q.Count; i++) q.Pos[i * 3 + 1] += .0800; }); for (int i = from * 3; i < m.Col.Count; i += 3) { m.Col[i] *= .56; m.Col[i + 1] *= .64; m.Col[i + 2] *= .69; } }
            Sack(m, C(.3000, 0, .1900), .0420, .0800, 1.2, C(.780, .720, .610)); if (!shown) return;
            for (int q = 0; q < FishRacks.SLOT.Length; q++) { var at = FishRacks.SLOT[q]; int from = m.Count; Posed(m, C(at[0], at[1], at[2]), C(0, 1, 0), C(0, 0, 1), Rackfish); double[] c = Evening.Lin(q % 3 == 0 ? FishRacks.DRY : FishRacks.FRESH); for (int i = from * 3; i < m.Col.Count; i += 3) for (int k = 0; k < 3; k++) m.Col[i + k] *= c[k]; Posed(m, C(at[0], at[1], at[2]), C(0, 1, 0), C(0, 0, 1), Rackloop); }
        }
        static double[][] Ringed(double[] o, double r) { var ring = new double[13][]; for (int k = 0; k <= 12; k++) { double w = Math.PI * k / 6; ring[k] = C(o[0], o[1] + r * Math.Cos(w) * .8, o[2] + r * Math.Sin(w) * .62); } return ring; }
        static void Turn2Ring(Sculpt m, double[] o, double r, double thick) { var ring = new double[13][]; for (int k = 0; k <= 12; k++) { double w = Math.PI * k / 6; ring[k] = C(o[0] + r * Math.Cos(w), o[1], o[2] + r * Math.Sin(w)); } m.Stick(ring, Even(13, thick), WITHY, t => 1.1, 5); }
        // a fish hung by its tail at y 0, its head down at -.165; white, its back darker: the view gives it its colour, silver when fresh and golden when dry
        internal static void Rackfish(Sculpt m)
        {
            double[,] body = { { -.1660, .0030, .0030 }, { -.1620, .0085, .0060 }, { -.1500, .0170, .0095 }, { -.1300, .0245, .0120 }, { -.1050, .0270, .0125 }, { -.0800, .0240, .0110 }, { -.0550, .0160, .0080 }, { -.0360, .0080, .0050 }, { -.0280, .0070, .0036 } }; const int S = 16; int n = body.GetLength(0), from = m.Count, first = m.Tri.Count;
            for (int k = 0; k < n; k++) for (int q = 0; q < S; q++) { double w = 2 * Math.PI * q / S, x = Math.Cos(w), v = (k > 2 && (k + q) % 2 == 0 ? .86 : 1.06) * (k == 2 && Math.Abs(x) < .85 ? .70 : 1); double[] own = x > .55 ? C(.24, .34, .40) : x > .15 ? C(.42, .62, .72) : x < -.5 ? C(1.30, 1.26, 1.20) : C(1.05, 1.05, 1.02); m.Corner(C(body[k, 1] * x, body[k, 0], body[k, 2] * Math.Sin(w)), C(x, 0, Math.Sin(w)), Lit(own, v)); } for (int k = 0; k < n - 1; k++) for (int q = 0; q < S; q++) { int a = from + k * S + q, b = from + k * S + (q + 1) % S; m.Face(a, b, a + S); m.Face(b, b + S, a + S); } m.Light(from, first);
            void Fin(params double[][] way) { foreach (int s in new[] { 1, -1 }) { int f = m.Count; foreach (var p in way) m.Corner(C(p[0], p[1], s * .0008), C(0, 0, s), C(p[2], p[2], p[2])); for (int k = 1; k < way.Length - 1; k++) m.Face(f, f + k, f + k + 1); } }
            Fin(C(0, -.0320, .8), C(.0060, -.0300, .7), C(.0260, .0010, .6), C(.0110, -.0050, .9), C(0, -.0090, .9), C(-.0110, -.0050, .9), C(-.0260, .0010, .6), C(-.0060, -.0300, .7)); Fin(C(.0230, -.1180, .6), C(.0390, -.0930, .5), C(.0340, -.0850, .55), C(.0215, -.0720, .6)); Fin(C(-.0200, -.0720, .8), C(-.0310, -.0600, .7), C(-.0130, -.0500, .8)); Fin(C(-.0220, -.1220, .8), C(-.0330, -.1040, .7), C(-.0240, -.1040, .8)); foreach (int s in new[] { -1, 1 }) { Orb(m, C(.0030, -.1520, s * .0088), .0034, .0034, .0016, y => C(.04, .04, .04), 8, 4); m.Stick(new[] { C(.0130, -.1390, s * .0100), C(.0040, -.1340, s * .0125), C(-.0090, -.1390, s * .0105) }, Even(3, .0009), C(.45, .45, .45), t => 1, 3); }
        }
        internal static void Rackloop(Sculpt m) { foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(0, -.0200, s * .0040), C(0, 0, s * .0105), C(0, .0100, s * .0060), C(0, .0120, 0) }, Even(4, .0014), WITHY, t => .8, 4); Posed(m, C(0, -.0290, 0), C(0, 1, 0), null, q => Turn(q, new[,] { { .0060, 0 }, { .0085, .0010 }, { .0085, .0050 }, { .0060, .0060 } }, 9, (k, w) => Lit(WITHY, .8))); }

        // ---- the wind chimes: five tubes round (.17, .549, 0) (FishRacks.TUBE)
        internal static void ChimeTrim(Sculpt m, bool shown)
        {
            const double X = .1700; m.Stick(new[] { C(0, -.0100, 0), C(-.0060, .1500, .0040), C(.0040, .3200, -.0020), C(-.0040, .4800, .0020), C(.0060, .5900, 0), C(.0450, .6600, 0), C(.1050, .6780, 0), C(.1500, .6600, 0), C(X, .6260, 0) }, new[] { .0220, .0200, .0180, .0165, .0155, .0140, .0120, .0095, .0060 }, HONEYWOOD, t => .90 + .16 * Math.Sin(t * 17), 10); m.Stick(new[] { C(-.0010, .4300, 0), C(-.0300, .4900, .0100), C(-.0420, .5450, .0060) }, new[] { .0100, .0070, .0035 }, HONEYWOOD, t => .95, 7);
            for (int k = 0; k < 8; k++) { double w = k * .7854, r = .0480 + .0070 * Sculpt.Dice(k, 9); Cobble(m, C(r * Math.Cos(w), .0110, r * Math.Sin(w)), .0230 + .0060 * Sculpt.Dice(k, 4), .0190, .0210, Lit(FIELDSTONES[k % 4], 1.08), 851 + k); }
            // the cap with three cords, a bell-shaped roof, a wooden ball between the tubes and a sail under it
            foreach (int k in new[] { 0, 1, 2 }) { double w = k * 2.0944 + .4; m.Stick(new[] { C(X, .6280, 0), C(X + .0330 * Math.Cos(w), .5730, .0330 * Math.Sin(w)) }, Even(2, .0012), WITHYDARK, t => 1, 4); } Orb(m, C(X, .6240, 0), .0070, .0070, .0070, y => BUTTERCUP, 8, 5);
            Posed(m, C(X, 0, 0), C(0, 1, 0), null, q => Turn(q, new[,] { { 0, .5490 }, { .0400, .5490 }, { .0490, .5520 }, { .0500, .5570 }, { .0400, .5640 }, { .0220, .5760 }, { .0090, .5900 }, { 0, .5930 } }, 20, (k, w) => k < 2 ? HONEYWOOD : k == 2 || k == 3 ? BUTTERCUP : Lit(LAGOON, .9 + .16 * Sculpt.Dice(Math.Floor(w * 1.6), 3)))); m.Stick(new[] { C(X, .5500, 0), C(X, .3300, 0) }, Even(2, .0011), WITHYDARK, t => 1, 4); Orb(m, C(X, .4640, 0), .0125, .0100, .0125, y => HONEYWOOD, 10, 6);
            Plate(m, 10, 5, (s, t) => { double u = 2 * s - 1; return C(X + (2 * t - 1) * .0240 * Math.Sqrt(Math.Max(0, 1 - u * u)), .3050 + u * .0320, 0); }, (s, t) => .0022, (s, t, up) => t > .28 && t < .72 && s > .25 && s < .75 ? BUTTERCUP : LAGOON);
            if (!shown) return; foreach (var at in FishRacks.TUBE) { int from = m.Count; Posed(m, C(at[0], at[1], at[2]), C(0, 1, 0), C(0, 0, 1), Chimetube); for (int k = from; k < m.Count; k++) m.Pos[k * 3 + 1] = at[1] + (m.Pos[k * 3 + 1] - at[1]) * at[3]; }
        }
        // a tube one long: the view makes it as long as each is
        internal static void Chimetube(Sculpt m) => Turn(m, new[,] { { .0030, -.9800 }, { .0050, -1 }, { .0068, -.9950 }, { .0066, -.9000 }, { .0066, -.1600 }, { .0074, -.1500 }, { .0074, -.1000 }, { .0066, -.0900 }, { .0062, -.0100 }, { 0, 0 } }, 12, (k, w) => Lit(CHIMEBRASS, (k == 5 || k == 6 ? 1.3 : .82) + .45 * Math.Pow(Math.Max(0, Math.Cos(w - .8)), 4)));
    }
}
