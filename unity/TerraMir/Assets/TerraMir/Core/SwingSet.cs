// Step U1024: the three swings. The swing was two gates of four posts with a board on two sticks: now it has splayed legs, a bar with roses climbing over it, ropes and a board that swings (Core/Swings).
// The seesaw was a red board on a pipe: now it is a plank with padded seats, hearts for backs and handles, on two painted trestles. The swing boat was a box: now it is a boat of planks whose stems curl up
// at both ends, under a painted frame with golden knobs and pennants. Core/Ornaments calls them and takes the page's boards away. In the models' own space, y up, z toward the front; the boat's and the
// seesaw's plank from what they turn about. The children's places (Core/Kids, Core/Rides) stay what they were.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] HONEYWOOD = { .430, .225, .090 }, HEMPEN = { .660, .500, .270 }, PINKROSE = { .880, .300, .400 }, CREAMROSE = { .930, .850, .640 }, SUNROSE = { .930, .620, .110 }, VINE = { .085, .300, .055 };

        // ---- the swing
        public const double SWING_BAR = .6450, SWING_SEAT = .2160, SWING_ROPE = .1180, SWING_FORK = .3300;       // what the board turns about, how high the board is, how far out the ropes hang, where each parts in two
        internal static void SwingFrame(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 })
            {
                foreach (int e in new[] { -1, 1 }) m.Stick(Leg(s, e), new[] { .0205, .0185, .0165 }, HONEYWOOD, t => .80 + .16 * t, 9);
                m.Stick(new[] { C(s * .3860, .2500, -.1290), C(s * .3860, .2500, .1290) }, Even(2, .0110), HONEYWOOD, t => .80, 7); foreach (int e in new[] { -1, 1 }) Cobble(m, C(s * .4060, .0040, e * .2060), .0360, .0160, .0330, C(.40, .37, .32), s * 3 + e);
            }
            m.Stick(new[] { C(-.4550, .6640, 0), C(-.2000, .6680, 0), C(.2000, .6680, 0), C(.4550, .6640, 0) }, new[] { .0190, .0205, .0205, .0190 }, HONEYWOOD, t => 1, 10); foreach (int s in new[] { -1, 1 }) Orb(m, C(s * .4620, .6640, 0), .0260, .0260, .0260, y => Lit(GILDING, .86 + .22 * y), 12, 8);
            // the eyes the ropes hang from
            foreach (int s in new[] { -1, 1 }) { var ring = new double[13][]; for (int k = 0; k < 13; k++) { double w = 2 * Math.PI * k / 12; ring[k] = C(s * SWING_ROPE, .6660 + Math.Cos(w) * .0245, Math.Sin(w) * .0245); } m.Stick(ring, Even(13, .0045), WROUGHTIRON, t => 1.8, 6); }
            // a rose climbs up two of the legs and along the bar
            Briar(m, Leg(-1, 1), .0240, 5, 61, 26); Briar(m, Leg(1, -1), .0240, 5, 67, 26); Briar(m, new[] { C(-.4400, .6660, 0), C(-.1500, .6690, 0), C(.1500, .6690, 0), C(.4400, .6660, 0) }, .0270, 9, 71, 58);
        }
        static double[][] Leg(int s, int e) => new[] { C(s * .4060, .0060, e * .2060), C(s * .3820, .3300, e * .1070), C(s * .3560, .6620, e * .0130) };

        // a climbing rose wound round a pole: its stem, leaves and flowers
        static void Briar(Sculpt m, double[][] pole, double r, double turns, int seed, int leaves)
        {
            double[] Mid(double t) { double q = t * (pole.Length - 1); int k = Math.Min(pole.Length - 2, (int)q); return Mix(pole[k], pole[k + 1], q - k); } var d = Sculpt.Unit(Sculpt.Less(pole[pole.Length - 1], pole[0])); var x = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[2]) < .9 ? C(0, 0, 1) : C(1, 0, 0))); var y = Rounding.Cross(d, x);
            double[] Out(double w) => Plus(Lit(x, Math.Cos(w)), y, Math.Sin(w)); var way = new List<double[]>(); int n = (int)(turns * 9); for (int k = 0; k <= n; k++) { double t = (double)k / n; way.Add(Plus(Mid(t), Out(turns * 2 * Math.PI * t + seed), r * (.94 + .12 * Sculpt.Dice(k, seed)))); }
            m.Stick(way, Even(way.Count, .0048), C(.200, .150, .050), t => .9 + .2 * Math.Sin(t * 40), 5);
            for (int k = 0; k < leaves; k++) { double t = .05 + .94 * (k + .5) / leaves, w = turns * 2 * Math.PI * t + seed + (k % 2 == 0 ? .7 : -.7); var g = Out(w); var along = Plus(Lit(d, k % 3 == 0 ? -.5 : .6), g, .55); Crowns.Blade(m, Plus(Mid(t), g, r * .95), Sculpt.Unit(along), g, .0440 + .0140 * Sculpt.Dice(k, seed + 1), VINE, .86 + .34 * Sculpt.Dice(k, seed + 2)); }
            int many = Math.Max(3, leaves / 6); for (int k = 0; k < many; k++) { double t = (k + .35 + .3 * Sculpt.Dice(k, seed + 5)) / many, w = seed + k * 2.4; var g = Out(w); if (g[1] < -.4) g = Sculpt.Unit(C(g[0], .3, g[2])); Rose(m, Plus(Mid(t), g, r * 1.02 + .0080), g, .0205 + .0050 * Sculpt.Dice(k, seed + 6), k % 3 == 0 ? CREAMROSE : k % 3 == 1 ? PINKROSE : SUNROSE, seed + k); }
        }

        // the board on its ropes, where it hangs at rest
        internal static void SwingBoard(Sculpt m)
        {
            Beam(m, C(0, SWING_SEAT - .0105, 0), C(.1520, .0105, .0560), HONEYWOOD, 5, 3, .5); foreach (int s in new[] { -1, 1 }) Beam(m, C(s * SWING_ROPE, SWING_SEAT - .0265, 0), C(.0120, .0055, .0500), Lit(HONEYWOOD, .8), 9 + s, 2, .4);
            foreach (int s in new[] { -1, 1 })
            {
                double x = s * SWING_ROPE; var up = new List<double[]>(); for (int k = 0; k <= 14; k++) up.Add(C(x, SWING_FORK + (SWING_BAR - SWING_FORK) * k / 14, 0)); Rope(m, up, .0062, HEMPEN, 11);
                foreach (int e in new[] { -1, 1 }) { var leg = new List<double[]>(); for (int k = 0; k <= 6; k++) { double t = k / 6.0; leg.Add(C(x, SWING_FORK + (SWING_SEAT - .0360 - SWING_FORK) * t, e * .0400 * Math.Min(1, t * 1.25))); } Rope(m, leg, .0050, HEMPEN, 6); Orb(m, C(x, SWING_SEAT - .0400, e * .0400), .0085, .0075, .0085, y => Lit(HEMPEN, .9), 8, 5); }
                Orb(m, C(x, SWING_FORK + .0020, 0), .0110, .0140, .0110, y => Lit(HEMPEN, .90 + .14 * y), 9, 6); m.Stick(new[] { C(x, .4150, 0), C(x, .4950, 0) }, Even(2, .0088), LAGOON, t => 1.05, 8); foreach (double y in new[] { .4150, .4950 }) Orb(m, C(x, y, 0), .0100, .0040, .0100, v => GILDING, 9, 4);
            }
        }

        // ---- the seesaw: its trestle, and its plank from the axle on
        internal static void SeesawStand(Sculpt m)
        {
            foreach (int e in new[] { -1, 1 })
            {
                double z = e * .0720; Beam(m, C(0, .0110, z), C(.1350, .0110, .0230), HONEYWOOD, 13 + e, 2, .4);
                // a board that narrows upward, round over the axle, a cream heart on its outer side
                double Half(double t) => t < .78 ? .1050 - .0700 * Ease(0, .78, t) : .0350 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((t - .78) / .22, 2))); Plate(m, 8, 16, (s, t) => C((s * 2 - 1) * Half(t), .0200 + .2350 * t, z), (s, t) => .0095, (s, t, up) => Lit(LAGOON, .92 + .20 * t));
                Posed(m, C(0, .1120, z + e * .0101), C(0, 0, e), C(0, -1, 0), q => Valentine(q, .0320, TRIM));
            }
            m.Stick(new[] { C(0, .2200, -.1020), C(0, .2200, .1020) }, Even(2, .0110), WROUGHTIRON, t => 1.7, 9); foreach (int e in new[] { -1, 1 }) Orb(m, C(0, .2200, e * .1020), .0165, .0165, .0120, y => Lit(GILDING, .9 + .2 * y), 11, 7);
        }
        // a heart lying in the plane y = 0, its tip toward z
        static void Valentine(Sculpt m, double size, double[] c) { var rim = new double[24][]; for (int k = 0; k < 24; k++) { double w = 2 * Math.PI * k / 24; rim[k] = C(Math.Pow(Math.Sin(w), 3) * size * .94, 0, -(13 * Math.Cos(w) - 5 * Math.Cos(2 * w) - 2 * Math.Cos(3 * w) - Math.Cos(4 * w)) / 17 * size); } Inlay(m, C(0, 1, 0), c, 1, rim); }
        internal static void SeesawPlank(Sculpt m)
        {
            Beam(m, C(0, .0030, 0), C(.4500, .0145, .0420), HONEYWOOD, 17, 3, .5); Beam(m, C(0, -.0170, 0), C(.0420, .0080, .0480), Lit(HONEYWOOD, .75), 19, 2, .4);
            foreach (int s in new[] { -1, 1 })
            {
                // a padded seat, a heart behind it, a handle before it
                Ornaments.Put(m, q => Turn(q, new[,] { { .0560, 0 }, { .0610, .0040 }, { .0625, .0110 }, { .0570, .0180 }, { .0360, .0215 }, { .0060, .0195 }, { 0, .0190 } }, 22, (k, w) => Lit(PLAYRED, k < 2 ? .80 : 1.02 + .06 * Math.Cos(w * 2)), (k, w) => k < 4 ? 1 : 1), C(s * .3820, .0165, 0), 1); Orb(m, C(s * .3820, .0365, 0), .0075, .0040, .0075, y => GILDING, 9, 4);
                double[] Back(double u, double t) { double a = u * 2 * Math.PI, r = Math.Pow(t, .5), x = Math.Pow(Math.Sin(a), 3) * .0640 * r, y = (13 * Math.Cos(a) - 5 * Math.Cos(2 * a) - 2 * Math.Cos(3 * a) - Math.Cos(4 * a)) / 17 * .0640 * r; return C(s * (.4460 + .0170 * (y + .06) / .12), .0880 + y, x); }
                Plate(m, 26, 4, (u, t) => Back(s > 0 ? u : 1 - u, t), (u, t) => .0055, (u, t, up) => t > .80 ? GILDING : Lit(TRIM, .98)); m.Stick(new[] { C(s * .4420, .0060, 0), C(s * .4460, .0450, 0) }, Even(2, .0120), HONEYWOOD, t => .9, 7);
                m.Stick(new[] { C(s * .2860, .0100, 0), C(s * .2900, .0700, 0), C(s * .3000, .1250, 0) }, Even(3, .0070), WROUGHTIRON, t => 1.8, 7); m.Stick(new[] { C(s * .3000, .1270, -.0560), C(s * .3000, .1270, .0560) }, Even(2, .0085), LAGOON, t => 1.1, 8); foreach (int e in new[] { -1, 1 }) Orb(m, C(s * .3000, .1270, e * .0580), .0120, .0120, .0120, y => Lit(GILDING, .95), 9, 6);
            }
        }

        // ---- the swing boat: its frame, and the boat from the bar on
        public const double BOAT_BAR = .9600, BOAT_LONG = .3350;
        internal static void BoatFrame(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 })
            {
                double x = s * .3650; foreach (int e in new[] { -1, 1 })
                {
                    double[] a = C(x, .0060, e * .2950), b = C(x, BOAT_BAR - .0100, e * .0120); m.Stick(new[] { a, Mix(a, b, .5), b }, new[] { .0215, .0200, .0180 }, TRIM, t => .86 + .12 * t, 10);
                    foreach (double t in new[] { .06, .34, .62, .90 }) { double w = t < .1 ? .070 : .030; m.Stick(new[] { Mix(a, b, t - w), Mix(a, b, t + w) }, Even(2, .0232 - .0030 * t), LAGOON, q => 1, 10); foreach (int o in new[] { -1, 1 }) m.Stick(new[] { Mix(a, b, t + o * w - .004), Mix(a, b, t + o * w + .004) }, Even(2, .0246 - .0030 * t), GILDING, q => .95, 10); }
                    Cobble(m, C(x, .0040, e * .2950), .0400, .0170, .0370, C(.40, .37, .32), s * 5 + e);
                }
                m.Stick(new[] { C(x, .3400, -.1960), C(x, .3400, .1960) }, Even(2, .0120), HONEYWOOD, t => .92, 7);
                // a golden knob and a pennant over the end of the bar
                Orb(m, C(s * .4080, BOAT_BAR, 0), .0290, .0290, .0290, y => Lit(GILDING, .86 + .22 * y), 13, 9); m.Stick(new[] { C(x, BOAT_BAR + .0100, 0), C(x, BOAT_BAR + .1900, 0) }, Even(2, .0055), HONEYWOOD, t => 1, 6); Orb(m, C(x, BOAT_BAR + .1940, 0), .0095, .0095, .0095, y => GILDING, 9, 6);
                double far = s > 0 ? 1 : 0; Plate(m, 10, 4, (u, t) => C(x + .0040 + .1150 * u, BOAT_BAR + .1830 - .0640 * t * (1 - u) - .0320 * u, .0080 * Math.Sin(u * 5 + far) * u), (u, t) => .0014, (u, t, up) => Lit(s > 0 ? PLAYRED : LAGOON, .95 + .15 * Math.Cos(u * 5 + far)));
            }
            m.Stick(new[] { C(-.4000, BOAT_BAR, 0), C(0, BOAT_BAR + .0030, 0), C(.4000, BOAT_BAR, 0) }, new[] { .0215, .0225, .0215 }, HONEYWOOD, t => 1, 11);
        }
        // its outline: how wide it is, how low its keel and how high its edge, so far along it (-1 to 1)
        static double BoatHalf(double u) => .1260 * Math.Pow(Math.Max(0, 1 - Math.Pow(Math.Abs(u), 2.8)), .62) + .0030; static double BoatKeel(double u) => -.7080 + .1750 * Math.Pow(Math.Abs(u), 3.4); static double BoatEdge(double u) => -.5880 + .1150 * Math.Pow(Math.Abs(u), 2.6);
        internal static void SwingBoat(Sculpt m)
        {
            // planks: v from one edge under the keel to the other
            double[] At(double u, double v) { double w = (v * 2 - 1) * Math.PI / 2, k = BoatKeel(u), e = BoatEdge(u); return C(Math.Sin(w) * BoatHalf(u), k + (e - k) * (1 - Math.Pow(Math.Cos(w), .75)), u * BOAT_LONG); }
            Plate(m, 30, 20, (s, t) => At(s * 2 - 1, t), (s, t) => .0055, (s, t, up) => { double side = Math.Abs(t * 2 - 1), strake = side * 4.999 % 1; return up == 0 ? HONEYWOOD : Lit(side > .80 ? TRIM : LAGOON, (.90 + .24 * strake) * (strake < .12 ? .70 : 1)); });
            foreach (int s in new[] { -1, 1 })
            {
                var edge = new List<double[]>(); for (int k = 0; k <= 24; k++) edge.Add(At(-1 + k / 12.0, s > 0 ? 1 : 0)); m.Stick(edge, Even(edge.Count, .0105), HONEYWOOD, t => 1.12, 8);
                // the stem curls up into a scroll with a golden heart
                var stem = new List<double[]>(); var thick = new List<double>(); stem.Add(C(0, BoatKeel(.90) - .0040, s * .90 * BOAT_LONG)); thick.Add(.0125); stem.Add(C(0, BoatKeel(1) + .0100, s * (BOAT_LONG + .0060))); thick.Add(.0150); for (int k = 0; k <= 20; k++) { double q = k / 20.0, a = -.25 + q * 5.6, r = .0520 * (1 - q * .74); stem.Add(C(0, -.4080 + r * Math.Sin(a - .55), s * (BOAT_LONG - .0260 + r * Math.Cos(a - .55)))); thick.Add(.0150 * (1 - q * .45)); }
                m.Stick(stem, thick, HONEYWOOD, t => 1.05, 9); Orb(m, C(0, -.4080, s * (BOAT_LONG - .0260)), .0150, .0150, .0150, y => Lit(GILDING, .95 + .15 * y), 11, 7);
                // a golden sun on each bow, a bench
                foreach (int e in new[] { -1, 1 }) { double u = s * .63; var p = At(u, e > 0 ? .86 : .14); var n = Sculpt.Unit(C(e, -.10, s * .42)); Posed(m, Plus(p, n, .0085), n, C(0, 1, 0), q => { Sunburst(q, .0260); }); }
                double bench = s * .2020, wide = BoatHalf(bench / BOAT_LONG) - .0060; Beam(m, C(0, -.6120, bench), C(wide, .0080, .0330), HONEYWOOD, 23 + s, 2, .4);
            }
            for (int k = -2; k <= 2; k++) Beam(m, C(k * .0300, -.6720, 0), C(.0138, .0050, .1850 - .0240 * Math.Abs(k)), Lit(HONEYWOOD, .9), 29 + k, 1 + 1, .4);
            // iron rods from the bar to the edges, a collar round the bar, two ropes to pull
            foreach (int s in new[] { -1, 1 })
            {
                foreach (int e in new[] { -1, 1 }) { double u = e * .52; var foot = At(u, s > 0 ? 1 : 0); m.Stick(new[] { C(s * .1100, -.0060, 0), C(foot[0], foot[1] + .0100, foot[2]) }, Even(2, .0058), WROUGHTIRON, t => 1.7, 7); Orb(m, C(foot[0], foot[1] + .0120, foot[2]), .0120, .0120, .0120, y => GILDING, 9, 6); }
                m.Stick(new[] { C(s * .1100 - .0140, 0, 0), C(s * .1100 + .0140, 0, 0) }, Even(2, .0285), WROUGHTIRON, t => 1.6, 12);
                var pull = new List<double[]>(); for (int k = 0; k <= 12; k++) { double t = k / 12.0; pull.Add(C(s * .0400, -.0200 - .3700 * t, s * .1050 * t)); } Rope(m, pull, .0056, HEMPEN, 11); m.Stick(new[] { pull[12], Plus(pull[12], C(0, -.0420, s * .0040), 1) }, new[] { .0070, .0125 }, PLAYRED, t => 1, 8); Orb(m, pull[12], .0100, .0100, .0100, y => GILDING, 9, 6);
            }
        }
        // a small sun with rays, lying in the plane y = 0
        static void Sunburst(Sculpt m, double r) { var rim = new double[24][]; for (int k = 0; k < 24; k++) { double w = 2 * Math.PI * k / 24, q = k % 2 == 0 ? r : r * .70; rim[k] = C(Math.Cos(w) * q, 0, Math.Sin(w) * q); } Inlay(m, C(0, 1, 0), GILDING, 1, rim); Orb(m, C(0, .0010, 0), r * .52, r * .20, r * .52, y => Lit(BRAID, 1.05 + .1 * y), 12, 6); }
    }
}
