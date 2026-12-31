// Step U1216 (Core/Rooms, Core/Millers): the great windmill cut open, like the lighthouse (Core/Lightroom). A plane goes through the tower a hand before its middle. On top the shaft of the sails turns with its brake wheel, whose cogs
// drive the wallower on the upright shaft; that goes down through the cap's floor and carries the spur wheel, which turns the pinion over the stones. On the floor of the stones the grain runs from a hopper between them, below the
// flour comes down a spout into a sack. A steep stair goes from floor to floor, and a rope lifts the sacks of grain through a hatch.
// In the tower's own frame: y over its lower floor, u to the right, w towards who looks. The wheels: BRAKE cogs drive STAVES, SPUR cogs drive PINION.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        // where the tower stands in the house's frame and how high its floor lies there; the floor of the stones, that under the cap, the eaves; where the cut is, how much of the wall stays before it, how far from the middle the cut goes
        public const string WINDMILL = "bld_windmill"; public const double MILLX = -.3, MILLZ = -.4, MILLFLOOR = .190, MILLUP = .760, MILLCAP = 1.400, MILLEAVES = 1.855, MILLCUT = .120, MILLSTUB = .030, MILLYARD = .90; public const int MILLMEN = 3;
        public const int BRAKE = 40, STAVES = 18, SPUR = 36, PINION = 14; public const double BRAKER = .185, WALLOWR = BRAKER * STAVES / BRAKE, SPURR = .205, PINIONR = SPURR * PINION / SPUR, SPURY = 1.290, HUBY = Windmill.CAP_Y + Windmill.SAIL_UP - MILLFLOOR;
        public static readonly double[] STONES = { SPURR + PINIONR, 0 }, HOIST = { -.290, .062 }, SPOUT = { .305, .040 }, SIFTER = { .010, -.115 }, DRESSED = { -.425, -.165 }, MILLCAT = { -.505, .152, -.185 };
        public const int FLIGHT = 11; public const double FLIGHT0 = -.360, FLIGHT1 = .260, FLIGHTW = -.470, FLIGHTHALF = .072, OPEN0 = -.170, OPEN1 = .275, OPENW = -.385, HATCH0 = -.340, HATCH1 = -.240, HATCHW = .010;
        public static readonly double[][] MILLSIGHTS = { new[] { 0, HUBY - .10, 0 }, new[] { STONES[0], MILLUP + .22, 0 }, new[] { SPOUT[0], .230, SPOUT[1] } };      // the wheels, the stones, the flour
        // the walls at that height: from within, from without
        public static double Gristwall(double y) => .6698 - .1167 * y; public static double Gristskin(double y) => .7268 - .1167 * y;
        public static double[] Stairat(int k) => new[] { FLIGHT0 + (FLIGHT1 - FLIGHT0) * (k + .5) / FLIGHT, MILLUP * (k + 1) / FLIGHT, FLIGHTW };
        // where the full sacks stand below, and those of grain above
        public static readonly double[][] FULLSACKS = { new[] { .500, -.110 }, new[] { .525, -.235 }, new[] { .410, -.205 }, new[] { .430, -.335 }, new[] { .330, -.320 }, new[] { .300, -.205 } }, GRAINSACKS = { new[] { -.095, -.115 }, new[] { -.020, -.165 }, new[] { -.090, -.022 } };
        // turn: where the front of the cut looks, from the mill's own front with its door
        public static Plan Grist(double turn)
        {
            var p = new Plan { Model = WINDMILL, Tower = true, Mill = true, Floor = MILLFLOOR, Turn = turn, Gate = -turn, Door = 0, U0 = -.670, U1 = .670, W0 = -.670, W1 = .670 }; Lay(p); double c = Math.Cos(turn), s = Math.Sin(turn); p.Cu = MILLX * c - MILLZ * s; p.Cw = MILLX * s + MILLZ * c; return p;
        }
    }

    public static partial class Herds
    {
        static readonly double[] MILLINSIDE = { .420, .245, .115 }, MILLPALE = { .600, .430, .240 }, COGWOOD = { .700, .470, .210 }, MILLGRIT = { .470, .450, .410 }, SACKING = { .690, .560, .350 }, WHEATGRAIN = { .760, .500, .150 }, MILLRED = { .520, .110, .070 };
        static readonly double EIGHTH = Math.Tan(Math.PI / 8);
        static double Gristside(Rooms.Plan p, int s) => s * Math.PI / 4 - p.Turn;
        static double[] Gristat(double phi, double a, double v, double y) => C(a * Math.Sin(phi) + v * Math.Cos(phi), y, a * Math.Cos(phi) - v * Math.Sin(phi));
        // what of a side at that distance from the middle lies behind the cut
        static bool Gristspan(double phi, double a, out double v0, out double v1)
        {
            double s = Math.Sin(phi), far = a * Math.Cos(phi) - Rooms.MILLCUT; v1 = a * EIGHTH; v0 = -v1; if (Math.Abs(s) < 1e-6) return far <= 0; if (s > 0) v0 = Math.Max(v0, far / s); else v1 = Math.Min(v1, far / s); return v1 > v0 + 1e-6;
        }
        // where the cut leaves an eight-sided tower so wide, on the right (1) or on the left (-1)
        static double Gristedge(Rooms.Plan p, double a, int e) { double best = 9; for (int k = 0; k < 8; k++) { double f = Gristside(p, k), s = Math.Sin(f) * e; if (s > .05) best = Math.Min(best, (a - Rooms.MILLCUT * Math.Cos(f)) / s); } return best * e; }
        // a board on a wall between two heights, from f0 to f1 of its half width, so far before the wall; whole: before the cut as well
        static void Wallboard(Sculpt m, double phi, double y0, double y1, double f0, double f1, double off, double[] c, double seed, bool whole = false)
        {
            var at = new double[4][]; bool any = false; for (int e = 0; e < 2; e++)
            {
                double y = e == 0 ? y0 : y1, r = Rooms.Gristwall(y) - off, half = r * EIGHTH, v0 = -half, v1 = half; if (!whole && !Gristspan(phi, r, out v0, out v1)) v0 = v1 = Math.Sin(phi) > 0 ? half : -half; double a = Math.Max(v0, f0 * half), b = Math.Min(v1, f1 * half); if (b <= a) a = b = Math.Max(f0 * half, Math.Min(f1 * half, (a + b) / 2)); else any |= b > a + 1e-5; at[e == 0 ? 0 : 3] = Gristat(phi, r, a, y); at[e == 0 ? 1 : 2] = Gristat(phi, r, b, y);
            }
            if (!any) return; var n = Sculpt.Unit(C(-Math.Sin(phi), -.1167, -Math.Cos(phi))); int f = m.Count, first = m.Tri.Count; foreach (var q in at) m.Corner(q, n, c, 1); m.Lay(f, f + 1, f + 2); m.Lay(f, f + 2, f + 3); m.Settle(first); Planks.Board(m, f, C(Math.Cos(phi), 0, -Math.Sin(phi)), C(0, 1, 0), Gristat(phi, Rooms.Gristwall(y0), 0, (y0 + y1) / 2), seed);
        }
        static List<double[]> Eightsided(Rooms.Plan p, double a) { var L = new List<double[]>(); for (int k = 0; k < 8; k++) { double f = Gristside(p, k) + Math.PI / 8, r = a / Math.Cos(Math.PI / 8); L.Add(new[] { r * Math.Sin(f), r * Math.Cos(f) }); } return L; }
        // the floor of the stones: round the stair and the hatch of the hoist; hole: without the stair
        static List<List<double[]>> Stonedeck(Rooms.Plan p, double y, bool stair)
        {
            var all = Clipped(Eightsided(p, Rooms.Gristwall(y) + .004), 0, 1, Rooms.MILLCUT); var L = new List<List<double[]>>(); void Add(List<double[]> q) { if (q.Count > 2) L.Add(q); } var front = stair ? Clipped(all, 0, -1, -Rooms.OPENW) : all;
            Add(Clipped(front, 1, 0, Rooms.HATCH0)); Add(Clipped(front, -1, 0, -Rooms.HATCH1)); Add(Clipped(Clipped(Clipped(front, -1, 0, -Rooms.HATCH0), 1, 0, Rooms.HATCH1), 0, 1, Rooms.HATCHW)); if (!stair) return L; var back = Clipped(all, 0, 1, Rooms.OPENW); Add(Clipped(back, 1, 0, Rooms.OPEN0)); Add(Clipped(back, -1, 0, -Rooms.OPEN1)); return L;
        }

        // the walls from within: boards between the posts of the frame, whitened by flour below; windows; their thickness in the cut
        public static void Gristwalls(Sculpt m, Rooms.Plan p)
        {
            const double CUT = Rooms.MILLCUT, TOP = Rooms.MILLEAVES, ROW = .0730; int seed = p.Seed + 60, rows = (int)Math.Round(TOP / ROW); double tall = TOP / rows;
            for (int k = 0; k < 8; k++)
            {
                double f = Gristside(p, k); Wallboard(m, f, 0, TOP, -1, 1, -.0030, Lit(MILLINSIDE, .32), 0); for (int r = 0; r < rows; r++)
                {
                    double y0 = r * tall, y1 = y0 + tall - .0022, cut = (Sculpt.Dice(k * 7 + r, seed) - .5) * .8; if (r % 3 == 0) cut = -2; for (int q = 0; q < 2; q++)
                    {
                        double a = q == 0 ? -1 : cut + .006, b = q == 0 ? cut - .006 : 1; if (b <= -1) continue; double own = .84 + .30 * Sculpt.Dice(k * 31 + r * 2 + q, seed + 1), dust = y0 < Rooms.MILLUP ? .34 * Ease(.42, 0, y0) : y0 < Rooms.MILLCAP ? .22 * Ease(1.05, .76, y0) : 0; var wood = y0 < Rooms.MILLUP ? MILLINSIDE : y0 < Rooms.MILLCAP ? Mix(MILLINSIDE, MILLPALE, .55) : Lit(MILLINSIDE, .80);
                        Wallboard(m, f, y0, y1, a, b, .0008 + .0016 * Sculpt.Dice(r + q * 5, seed + k), Mix(Lit(wood, own), FLOUR, dust), k * 3.1 + r * 1.7 + q);
                    }
                }
                // the frame: a post in every corner, girts, braces
                double g = f + Math.PI / 8; double[] Corner(double y) { double r = (Rooms.Gristwall(y) - .018) / Math.Cos(Math.PI / 8); return C(r * Math.Sin(g), y, r * Math.Cos(g)); } if (Corner(0)[2] < CUT - .02) Slat(m, Corner(0), Corner(TOP), C(Math.Sin(g), 0, Math.Cos(g)), .0240, .0180, Lit(OAKEN, 1.35), seed + 10 + k);
                foreach (double y in new[] { .345, 1.060, 1.640 }) { double r = Rooms.Gristwall(y) - .012; if (!Gristspan(f, r, out double v0, out double v1) || v1 - v0 < .06) continue; Slat(m, Gristat(f, r, v0 + .004, y), Gristat(f, r, v1 - .004, y), C(Math.Sin(f), 0, Math.Cos(f)), .0150, .0120, Lit(OAKEN, 1.15), seed + 20 + k); }
            }
            // the windows where the mill has them (Smockmill)
            foreach (var e in new[] { C(2, 1.320, .068), C(4, .660, .074), C(6, 1.320, .068), C(3, 1.840, .050), C(7, 1.840, .050), C(0, 1.300, .080) })
            {
                double f = Gristside(p, (int)e[0]), y = e[1] - Rooms.MILLFLOOR, w = e[2], h = w * 1.26; if (!Gristspan(f, Rooms.Gristwall(y), out double v0, out double v1) || v0 > -w - .02 || v1 < w + .02) continue;
                Posed(m, Gristat(f, Rooms.Gristwall(y) - .004, 0, y), C(0, 1, 0), C(-Math.Sin(f), 0, -Math.Cos(f)), q =>
                {
                    int a = q.Count, first = q.Tri.Count; foreach (int i in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) q.Corner(C(i * w, j * h, .0030), C(0, 0, 1), Mix(SEAGLASS, C(.700, .860, .900), j > 0 ? .85 : .45)); q.Lay(a, a + 1, a + 2); q.Lay(a + 1, a + 3, a + 2); q.Settle(first);
                    foreach (int s in new[] { -1, 1 }) { Beam(q, C(s * w, 0, .0070), C(.0090, h + .009, .0090), LACEWOOD, seed + 40, 3, .2); Beam(q, C(0, s * h, .0072), C(w + .009, .0090, .0090), LACEWOOD, seed + 41, 3, .2); } Beam(q, C(0, 0, .0050), C(.0050, h, .0050), LACEWOOD, seed + 42, 3, .1); Beam(q, C(0, 0, .0052), C(w, .0050, .0050), LACEWOOD, seed + 43, 3, .1); Beam(q, C(0, -h - .012, .0150), C(w + .020, .0060, .0200), Lit(LACEWOOD, .9), seed + 44, 3, .3);
                });
            }
            // the thickness of the wall in the cut: the boards without and within, a post between them
            foreach (int s in new[] { -1, 1 })
            {
                double In(double y) => Gristedge(p, Rooms.Gristwall(y), s); double Out(double y) => Gristedge(p, Rooms.Gristskin(y) - .006, s); void Face(double y0, double y1, double t0, double t1, double z, double[] c) { int f = m.Count, first = m.Tri.Count; foreach (double y in new[] { y0, y1 }) foreach (double t in new[] { t0, t1 }) m.Corner(C(In(y) + (Out(y) - In(y)) * t, y, CUT + z), C(0, 0, 1), c); m.Lay(f, f + 1, f + 2); m.Lay(f + 1, f + 3, f + 2); m.Settle(first); }
                for (int k = 0; k < 8; k++) Face(TOP * k / 8, TOP * (k + 1) / 8, 0, 1, .0004, Lit(OAKEN, .85)); for (int k = 0; k < rows; k++) { double y0 = k * tall, y1 = y0 + tall - .0050; Face(y0, y1, -.02, .20, .0010, Lit(MILLPALE, .82 + .30 * Sculpt.Dice(k, seed + 3))); Face(y0 - .006, y1 - .006, .80, 1.0, .0010, Lit(MILLPALE, .70 + .30 * Sculpt.Dice(k, seed + 4))); if (k % 5 == 2) Face(y0 + .010, y1 - .010, .24, .76, .0012, Lit(OAKEN, 1.6)); }
            }
            // what stays of the wall before the cut, with a gap for the door, and its threshold
            for (int k = 0; k < 8; k++)
            {
                double f = Gristside(p, k), r = Rooms.Gristwall(0), half = r * EIGHTH; bool stays = Gristspan(f, r, out double v0, out double v1); if (stays && v1 - v0 > 2 * half - .001) continue; double less = stays && Math.Sin(f) < 0 ? v1 : -half, more = stays && Math.Sin(f) > 0 ? v0 : half; foreach (int e in new[] { -1, 1 }) { double a = k == 0 ? e * .125 : 0, b = e * half; a = Math.Max(less, Math.Min(more, a)); b = Math.Max(less, Math.Min(more, b)); if (Math.Abs(b - a) < .004) continue; double f0 = Math.Min(a, b) / half, f1 = Math.Max(a, b) / half; Wallboard(m, f, 0, Rooms.MILLSTUB + .0015, f0, f1, .0032, Lit(MILLINSIDE, 1.1), k * 2.3, true); var top = new List<double[]>(); foreach (var (d, v) in new[] { (r, a), (r, b), (Rooms.Gristskin(0) - .004, b), (Rooms.Gristskin(0) - .004, a) }) { var q = Gristat(f, d - (d == r ? .003 : 0), v, 0); top.Add(new[] { q[0], q[2] }); } Level(m, top, Rooms.MILLSTUB + .0015, 1, Lit(OAKEN, 1.3)); }
            }
            { var n = C(Math.Sin(p.Gate), 0, Math.Cos(p.Gate)); Posed(m, Gristat(p.Gate, .690, 0, .004), C(0, 1, 0), n, q => Beam(q, C(0, 0, 0), C(.1180, .0060, .0420), Lit(OAKEN, 1.3), seed + 50, 3, .5)); }
        }

        // the floors with their edges in the cut, the stair, the rails
        public static void Gristfloors(Sculpt m, Rooms.Plan p)
        {
            const double UP = Rooms.MILLUP, CAP = Rooms.MILLCAP, CUT = Rooms.MILLCUT; int seed = p.Seed + 300;
            Boarded(m, new List<List<double[]>> { Eightsided(p, Rooms.Gristwall(0) + .003) }, .0040, 1, .062, .0012, .420, 3, (r, c, s) => { double d = Sculpt.Dice(r * 5 + c, seed); return Mix(Lit(MILLPALE, .70 + .26 * d + .06 * Sculpt.Dice(r * 9 + s + c, seed + 1)), FLOUR, .10 + .10 * Sculpt.Dice(r + c * 3, seed + 2)); }, Lit(OAKEN, .5), seed);
            foreach (var (y, stair, n) in new[] { (UP, true, 0), (CAP, false, 40) })
            {
                Boarded(m, Stonedeck(p, y, stair), y, 1, .054, .0011, .380, 3, (r, c, s) => Mix(Lit(MILLPALE, .74 + .26 * Sculpt.Dice(r * 3 + c, seed + n + 3) + .06 * Sculpt.Dice(r * 9 + s + c, seed + 4)), FLOUR, stair ? .10 : 0), Lit(OAKEN, .45), seed + n + 5); Boarded(m, Stonedeck(p, y - .036, stair), y - .0360, -1, .070, .0014, .440, 1, (r, c, s) => Lit(MILLPALE, .46 + .18 * Sculpt.Dice(r * 3 + c, seed + n + 6)), Lit(OAKEN, .4), seed + n + 7);
                double left = Gristedge(p, Rooms.Gristwall(y), -1), right = Gristedge(p, Rooms.Gristwall(y), 1); foreach (var (a, b) in new[] { (left, Rooms.HATCH0), (Rooms.HATCH1, right) }) { double mid = (a + b) / 2, half = (b - a) / 2; Beam(m, C(mid, y - .0070, CUT - .0066), C(half, .0072, .0082), Lit(MILLPALE, .95), seed + n + 8, 2, .3); Beam(m, C(mid, y - .0255, CUT - .0140), C(half, .0120, .0105), Lit(OAKEN, .95), seed + n + 9, 2, .2); int ends = Math.Max(1, (int)(half * 2 / .13)); for (int k = 0; k < ends; k++) Beam(m, C(a + (b - a) * (k + .5) / ends, y - .0275, CUT - .0100), C(.0160, .0165, .0128), Lit(OAKEN, 1.7), seed + n + 10 + k, 2, .4); }
                foreach (double u in new[] { Rooms.HATCH0, Rooms.HATCH1 }) Beam(m, C(u, y - .014, (CUT + Rooms.HATCHW) / 2), C(.0050, .0190, (CUT - Rooms.HATCHW) / 2 + .002), Lit(OAKEN, 1.4), seed + n + 20, 2, .3); Beam(m, C((Rooms.HATCH0 + Rooms.HATCH1) / 2, y - .014, Rooms.HATCHW), C((Rooms.HATCH1 - Rooms.HATCH0) / 2, .0190, .0050), Lit(OAKEN, 1.4), seed + n + 21, 2, .3);
            }
            // round the opening over the stair, and a rail before it
            double mu = (Rooms.OPEN0 + Rooms.OPEN1) / 2, hu = (Rooms.OPEN1 - Rooms.OPEN0) / 2; Beam(m, C(mu, UP - .0150, Rooms.OPENW), C(hu, .0200, .0070), Lit(OAKEN, 1.4), seed + 80, 2, .3); foreach (double u in new[] { Rooms.OPEN0, Rooms.OPEN1 }) Beam(m, C(u, UP - .0150, Rooms.OPENW - .090), C(.0070, .0200, .0900), Lit(OAKEN, 1.4), seed + 81, 2, .3);
            foreach (double u in new[] { Rooms.OPEN0 + .010, mu, Rooms.OPEN1 - .030 }) Beam(m, C(u, UP + .090, Rooms.OPENW + .004), C(.0090, .0900, .0090), Lit(OAKEN, 1.5), seed + 83, 2, .4); m.Stick(new[] { C(Rooms.OPEN0 - .012, UP + .186, Rooms.OPENW + .004), C(Rooms.OPEN1 - .010, UP + .186, Rooms.OPENW + .004) }, Even(2, .0095), Lit(COGWOOD, .9), t => 1, 8); m.Stick(new[] { C(Rooms.OPEN0, UP + .100, Rooms.OPENW + .004), C(Rooms.OPEN1 - .020, UP + .100, Rooms.OPENW + .004) }, Even(2, .0062), Lit(COGWOOD, .75), t => 1, 6);
            // the stair: two cheeks, steps between them, a rail on this side
            double run = Rooms.FLIGHT1 - Rooms.FLIGHT0; foreach (int e in new[] { -1, 1 }) Slat(m, C(Rooms.FLIGHT0 - .034, .010, Rooms.FLIGHTW + e * (Rooms.FLIGHTHALF + .008)), C(Rooms.FLIGHT1 + .012, UP - .012, Rooms.FLIGHTW + e * (Rooms.FLIGHTHALF + .008)), C(0, 0, 1), .0300, .0085, Lit(OAKEN, 1.5), seed + 90 + e);
            for (int k = 0; k < Rooms.FLIGHT; k++) { var q = Rooms.Stairat(k); Beam(m, C(q[0], q[1] - .0080, q[2]), C(run / Rooms.FLIGHT / 2 + .010, .0080, Rooms.FLIGHTHALF + .001), Mix(Lit(MILLPALE, .86 + .24 * Sculpt.Dice(k, seed + 93)), FLOUR, .10), seed + 94 + k, 3, .5); }
            { double w = Rooms.FLIGHTW + Rooms.FLIGHTHALF + .010; double[] On(double t, double up) => C(Rooms.FLIGHT0 + run * t, UP * t + up, w); foreach (double t in new[] { .02, .36, .68 }) m.Stick(new[] { On(t, .020), On(t, .190) }, Even(2, .0080), Lit(OAKEN, 1.5), q => 1, 7); m.Stick(new[] { On(-.03, .182), On(.70, .200) }, Even(2, .0090), Lit(COGWOOD, .9), q => 1, 8); }
        }

        // ---- the wheels
        static void Woodring(Sculpt m, double inner, double outer, double y, double half, double[] c, int parts, int seed) => Turn(m, new[,] { { inner, y + half }, { inner, y + half }, { inner, y - half }, { inner, y - half }, { outer, y - half }, { outer, y - half }, { outer, y + half }, { outer, y + half }, { inner, y + half } }, parts * 4, (k, w) => { double d = Sculpt.Dice((int)Math.Floor((w / (2 * Math.PI) + 2) * parts) % parts, seed); return Lit(c, (k is 1 or 2 ? .70 : k is 3 or 4 ? .78 : 1) * (.88 + .24 * d)); });
        // arms that clasp the shaft, two and two
        static void Clasparms(Sculpt m, double reach, double y, double thick, double[] c, int seed) { foreach (int e in new[] { -1, 1 }) { Beam(m, C(e * .036, y - .002, 0), C(.0100, thick, reach), Lit(c, 1.05), seed, 2, .3); Beam(m, C(0, y + .002, e * .036), C(reach, thick * .96, .0100), Lit(c, .95), seed + 1, 2, .3); } }
        static void Ironbands(Sculpt m, double r, params double[] at) { foreach (double y in at) Turn(m, new[,] { { r, y - .0070 }, { r + .0034, y - .0060 }, { r + .0034, y + .0060 }, { r, y + .0070 } }, 16, (k, w) => Lit(WROUGHT, 1.7)); }

        // the upright shaft with the wallower on top and the spur wheel over the stones; it turns round the middle of the tower
        public static void Uprightshaft(Sculpt m)
        {
            const double LOW = Rooms.MILLUP + .020, TOP = Rooms.HUBY - .070, S = Rooms.SPURY, W = Rooms.HUBY - Rooms.BRAKER; var wood = Lit(OAKEN, 1.5); Turn(m, new[,] { { 0, LOW - .012 }, { .0140, LOW - .012 }, { .0140, LOW }, { .0300, LOW + .004 }, { .0320, LOW + .012 }, { .0320, S }, { .0300, W }, { .0290, TOP - .010 }, { .0130, TOP }, { .0130, TOP + .020 }, { 0, TOP + .020 } }, 8, (k, w) => k is 0 or 1 or 8 or 9 ? Lit(WROUGHT, 1.8) : Lit(wood, .86 + .20 * Sculpt.Dice((int)Math.Round(w * 4 / Math.PI) & 7, 12161))); Ironbands(m, .0325, LOW + .030, LOW + .260, S - .060, S + .075, W - .075);
            Woodring(m, .1460, .1880, S, .0165, COGWOOD, 8, 12162); Clasparms(m, .1560, S, .0130, Lit(COGWOOD, .85), 12163); for (int k = 0; k < Rooms.SPUR; k++) { double a = 2 * Math.PI * k / Rooms.SPUR; Posed(m, C(Math.Cos(a) * .1980, S, Math.Sin(a) * .1980), C(0, 1, 0), C(Math.Cos(a), 0, Math.Sin(a)), q => Beam(q, C(0, 0, .0010), C(.0072, .0125, .0125), Lit(COGWOOD, 1.25), 12164, 1, .5)); }
            foreach (int e in new[] { -1, 1 }) Turn(m, new[,] { { .0280, W + e * .0360 - .0080 }, { Rooms.WALLOWR + .0150, W + e * .0360 - .0080 }, { Rooms.WALLOWR + .0150, W + e * .0360 - .0080 }, { Rooms.WALLOWR + .0150, W + e * .0360 + .0080 }, { Rooms.WALLOWR + .0150, W + e * .0360 + .0080 }, { .0280, W + e * .0360 + .0080 } }, 24, (k, w) => Lit(COGWOOD, k is 2 or 3 ? .80 : .95)); for (int k = 0; k < Rooms.STAVES; k++) { double a = 2 * Math.PI * k / Rooms.STAVES; m.Stick(new[] { C(Math.Cos(a) * Rooms.WALLOWR, W - .034, Math.Sin(a) * Rooms.WALLOWR), C(Math.Cos(a) * Rooms.WALLOWR, W + .034, Math.Sin(a) * Rooms.WALLOWR) }, Even(2, .0078), Lit(COGWOOD, 1.3), t => 1, 7); }
        }

        // the shaft of the sails with the brake wheel: from their hub inwards, along −z
        public static void Sailshaft(Sculpt m) => Posed(m, C(0, 0, 0), C(0, 0, 1), C(0, -1, 0), q =>
        {
            const double WHEEL = -(Windmill.SAIL_OUT - Rooms.WALLOWR) + .0370; var wood = Lit(OAKEN, 1.45); Turn(q, new[,] { { 0, -.985 }, { .0170, -.985 }, { .0170, -.930 }, { .0330, -.926 }, { .0380, -.915 }, { .0400, WHEEL }, { .0420, -.100 }, { .0380, .020 }, { 0, .020 } }, 8, (k, w) => k < 2 ? Lit(WROUGHT, 1.9) : Lit(wood, .84 + .24 * Sculpt.Dice((int)Math.Round(w * 4 / Math.PI) & 7, 12171))); Ironbands(q, .0410, -.880, -.700, WHEEL + .060, -.140);
            Woodring(q, .1330, .1930, WHEEL, .0160, COGWOOD, 8, 12172); Clasparms(q, .1450, WHEEL, .0130, Lit(COGWOOD, .85), 12173); Turn(q, new[,] { { .1930, WHEEL - .0130 }, { .1960, WHEEL - .0120 }, { .1960, WHEEL + .0120 }, { .1930, WHEEL + .0130 } }, 40, (k, w) => Lit(MILLRED, .9 + .2 * Math.Sin(w * 3)));
            for (int k = 0; k < Rooms.BRAKE; k++) { double a = 2 * Math.PI * k / Rooms.BRAKE; Posed(q, C(Math.Cos(a) * Rooms.BRAKER, WHEEL - .0280, Math.Sin(a) * Rooms.BRAKER), C(0, 1, 0), C(Math.Cos(a), 0, Math.Sin(a)), t => Beam(t, C(0, 0, 0), C(.0068, .0150, .0088), Lit(COGWOOD, 1.25), 12174, 1, .5)); }
        });

        // the pinion, its iron spindle and the stone that turns; it turns round its own middle
        public static void Runnerstone(Sculpt m)
        {
            const double UP = Rooms.MILLUP, S = Rooms.SPURY; foreach (int e in new[] { -1, 1 }) Turn(m, new[,] { { .0100, S + e * .0240 - .0060 }, { Rooms.PINIONR + .0100, S + e * .0240 - .0060 }, { Rooms.PINIONR + .0100, S + e * .0240 - .0060 }, { Rooms.PINIONR + .0100, S + e * .0240 + .0060 }, { Rooms.PINIONR + .0100, S + e * .0240 + .0060 }, { .0100, S + e * .0240 + .0060 } }, 20, (k, w) => Lit(COGWOOD, k is 2 or 3 ? .78 : .92)); for (int k = 0; k < Rooms.PINION; k++) { double a = 2 * Math.PI * (k + .5) / Rooms.PINION; m.Stick(new[] { C(Math.Cos(a) * Rooms.PINIONR, S - .023, Math.Sin(a) * Rooms.PINIONR), C(Math.Cos(a) * Rooms.PINIONR, S + .023, Math.Sin(a) * Rooms.PINIONR) }, Even(2, .0068), Lit(COGWOOD, 1.3), t => 1, 7); }
            Turn(m, new[,] { { 0, UP + .120 }, { .0085, UP + .120 }, { .0085, UP + .340 }, { .0100, S - .040 }, { .0100, S + .060 }, { .0060, S + .072 }, { 0, S + .072 } }, 10, (k, w) => Lit(WROUGHT, 1.7 + .3 * Math.Sin(w * 2)));
            Turn(m, new[,] { { .0300, UP + .1300 }, { .0300, UP + .0840 }, { .0300, UP + .0840 }, { .1240, UP + .0800 }, { .1270, UP + .0830 }, { .1270, UP + .0830 }, { .1270, UP + .1240 }, { .1220, UP + .1300 }, { .1220, UP + .1300 }, { .0340, UP + .1320 }, { .0300, UP + .1300 } }, 40, (k, w) => { double furrow = Math.Pow(Math.Abs(Math.Sin(w * 4)), 10); return Lit(MILLGRIT, k < 3 ? .55 : k > 7 ? 1.22 - .42 * furrow : .95 + .12 * Math.Sin(w * 7)); }); Turn(m, new[,] { { .1268, UP + .0940 }, { .1296, UP + .0950 }, { .1296, UP + .1120 }, { .1268, UP + .1130 } }, 40, (k, w) => Lit(WROUGHT, 1.9)); Beam(m, C(0, UP + .1320, 0), C(.0420, .0050, .0085), Lit(WROUGHT, 1.8), 12181, 1, .4); for (int k = 0; k < 4; k++) Orb(m, C(.092 * Math.Cos(k * Math.PI / 2 + .6), UP + .1310, .092 * Math.Sin(k * Math.PI / 2 + .6)), .0070, .0040, .0070, t => Lit(WROUGHT, 2.0), 8, 5);
        }

        // ---- what stands on the floors
        public static void Gristthings(Sculpt m, Rooms.Plan p) { int seed = p.Seed + 500; Mealfloor(m, seed); Stonefloor(m, seed + 100); }
        static void Mealfloor(Sculpt m, int seed)
        {
            const double UP = Rooms.MILLUP; double u = Rooms.SPOUT[0], w = Rooms.SPOUT[1];
            // the spout of flour comes slanting from the ceiling, a sleeve of linen at its end; the low stage the sack stands on
            { double[] top = C(u + .030, UP - .034, w - .070), end = C(u, .350, w); Slat(m, top, end, C(0, .2, 1), .0330, .0260, Lit(MILLPALE, 1.02), seed); foreach (double t in new[] { .12, .55, .92 }) { var q = C(top[0] + (end[0] - top[0]) * t, top[1] + (end[1] - top[1]) * t, top[2] + (end[2] - top[2]) * t); Posed(m, q, Sculpt.Less(top, end), C(0, .2, 1), b => Beam(b, C(0, 0, 0), C(.0365, .0070, .0295), Lit(WROUGHT, 1.7), seed + 1, 1, .3)); } Turn(m, new[,] { { .0300, .3560 }, { .0310, .3400 }, { .0270, .3000 }, { .0290, .2720 }, { .0270, .2720 }, { .0240, .3000 }, { 0, .3000 } }, 16, (k, a) => Lit(SHEETED, k < 4 ? .92 + .08 * Math.Sin(a * 5) : .5), C(u, 0, w)); }
            Beam(m, C(u, .0140, w), C(.0820, .0100, .0720), Lit(OAKEN, 1.5), seed + 2, 3, .5); foreach (int e in new[] { -1, 1 }) Beam(m, C(u + e * .060, .0050, w), C(.0120, .0060, .0700), Lit(OAKEN, 1.1), seed + 3, 2, .3);
            // the trough the flour is sifted into
            { double x = Rooms.SIFTER[0], z = Rooms.SIFTER[1]; foreach (int e in new[] { -1, 1 }) foreach (int g in new[] { -1, 1 }) Slat(m, C(x + e * .088, 0, z + g * .044), C(x + e * .076, .120, z + g * .030), C(0, 0, 1), .0085, .0085, Lit(OAKEN, 1.3), seed + 4); foreach (int g in new[] { -1, 1 }) Posed(m, C(x, .1480, z + g * .0460), C(0, 1, g * .35), C(0, -.35 * g, 1), b => Beam(b, C(0, 0, 0), C(.1180, .0330, .0050), Lit(MILLPALE, 1.05), seed + 5 + g, 3, .4)); foreach (int e in new[] { -1, 1 }) Beam(m, C(x + e * .1140, .1480, z), C(.0060, .0310, .0440), Lit(MILLPALE, .95), seed + 7, 3, .4); Beam(m, C(x, .1210, z), C(.1120, .0050, .0360), Lit(MILLPALE, .8), seed + 8, 2, .2);
              Sail(m, 16, 8, (s, t) => { double a = s * 2 - 1, b = t * 2 - 1; return C(x + a * .1080, .1480 + .0200 * (1 - a * a) * (1 - b * b) + .0020 * Math.Sin(s * 19 + t * 7), z + b * .0480); }, (s, t) => .0010, (s, t, up) => Lit(FLOUR, .96 + .06 * Math.Sin(s * 23 + t * 11))); }
            // sacks of grain that wait at the hoist, one of them open with a scoop in it; the cat's pile
            foreach (var (x, z, r, h, k) in new[] { (-.500, -.025, .056, .150, 1), (-.545, -.130, .054, .146, 2), (-.460, -.130, .056, .150, 3), (-.505, -.235, .055, .148, 4) }) Sack(m, C(x, .004, z), r, h, seed + k, Lit(SACKING, .92 + .05 * k));
            Ornaments.Put(m, q => OpenSack(q, C(0, 0, 0)), C(-.405, .004, -.052), .60, 0);
            // under the stair: the chest for the miller's share, a barrel, a broom and a wooden shovel at the wall
            { double x = .120, z = -.500; Beam(m, C(x, .0720, z), C(.0920, .0660, .0560), Lit(MILLRED, .85), seed + 20, 2, .4); foreach (int e in new[] { -1, 1 }) Beam(m, C(x + e * .074, .0720, z + .001), C(.0090, .0680, .0570), Lit(WROUGHT, 1.7), seed + 21, 1, .3); Beam(m, C(x, .1450, z), C(.0980, .0080, .0610), Lit(MILLRED, 1.05), seed + 22, 2, .4); Dab(m, C(x, .0800, z + .0570), C(0, 0, 1), .0110, Lit(LEAFGOLD, .9)); }
            Garrison.Cask(m, .265, .003, -.520, .0520, .1300, seed + 25); { m.Stick(new[] { C(-.420, .040, -.430), C(-.452, .330, -.462) }, Even(2, .0052), Lit(HONEYWOOD, 1.5), t => 1, 6); for (int k = 0; k < 14; k++) { double a = (k - 6.5) * .0062; m.Stick(new[] { C(-.418 + a * .5, .078, -.428), C(-.412 + a * 1.4, .004, -.418 + .010 * Sculpt.Dice(k, seed)) }, new[] { .0032, .0024 }, Lit(ROOMOCHRE, .85 + .3 * Sculpt.Dice(k, seed + 1)), t => 1, 4); } }
            { double[] foot = C(-.275, .060, -.540), top = C(-.262, .360, -.566); m.Stick(new[] { foot, top }, Even(2, .0058), Lit(HONEYWOOD, 1.35), t => 1, 7); Posed(m, C(-.277, .034, -.536), C(.04, 1, -.09), C(0, .09, 1), b => Plate(b, 8, 10, (s, t) => { double x = s * 2 - 1, y = -.034 + .068 * t; return C(x * .0360 * Math.Min(1, .72 + t), y, .010 * x * x); }, (s, t) => .0028, (s, t, up) => Lit(MILLPALE, 1.05))); }
            // a sheaf over the trough, a lantern on its hook, the marks of the sacks chalked on a board
            { var o = C(-.060, UP - .060, .020); for (int k = 0; k < 26; k++) { double a = k * 2.4, r = .0045 * Math.Sqrt(k); m.Stick(new[] { C(o[0] + r * .5 * Math.Cos(a), o[1], o[2] + r * .5 * Math.Sin(a)), C(o[0] + r * .4 * Math.Cos(a), o[1] - .030, o[2] + r * .4 * Math.Sin(a)), C(o[0] + r * 2.0 * Math.Cos(a), o[1] - .105, o[2] + r * 2.0 * Math.Sin(a)) }, new[] { .0014, .0014, .0012 }, Lit(ROOMOCHRE, 1 + .3 * Sculpt.Dice(k, seed + 2)), t => 1, 4); Orb(m, C(o[0] + r * 2.2 * Math.Cos(a), o[1] - .118, o[2] + r * 2.2 * Math.Sin(a)), .0036, .0125, .0036, t => Lit(WHEATGRAIN, 1.0 + .3 * Sculpt.Dice(k, seed + 3)), 6, 5); } Turn(m, new[,] { { .0110, -.0340 }, { .0126, -.0320 }, { .0126, -.0250 }, { .0110, -.0230 } }, 12, (k, a) => MILLRED, o); m.Stick(new[] { C(o[0], UP - .036, o[2]), o }, Even(2, .0022), HEMPEN, t => 1, 5); }
            Millamp(m, C(.130, UP - .036, .040), .085);
        }
        // a lantern on a chain
        static void Millamp(Sculpt m, double[] at, double drop)
        {
            m.Stick(new[] { at, C(at[0], at[1] - drop, at[2]) }, Even(2, .0020), WROUGHT, t => 1.6, 5); double y = at[1] - drop; Turn(m, new[,] { { 0, .0040 }, { .0060, .0020 }, { .0240, -.0100 }, { .0250, -.0140 }, { .0180, -.0150 } }, 12, (k, w) => Lit(WROUGHT, 1.7), C(at[0], y, at[2])); Turn(m, new[,] { { .0170, -.0150 }, { .0190, -.0300 }, { .0170, -.0480 } }, 12, (k, w) => GLOWING, C(at[0], y, at[2])); Turn(m, new[,] { { .0170, -.0480 }, { .0220, -.0500 }, { .0220, -.0560 }, { 0, -.0570 } }, 12, (k, w) => Lit(WROUGHT, 1.6), C(at[0], y, at[2])); for (int k = 0; k < 4; k++) { double a = k * Math.PI / 2 + .4; m.Stick(new[] { C(at[0] + .0195 * Math.Cos(a), y - .013, at[2] + .0195 * Math.Sin(a)), C(at[0] + .0195 * Math.Cos(a), y - .051, at[2] + .0195 * Math.Sin(a)) }, Even(2, .0016), WROUGHT, t => 1.6, 4); }
        }

        static void Stonefloor(Sculpt m, int seed)
        {
            const double UP = Rooms.MILLUP, CAP = Rooms.MILLCAP; double u = Rooms.STONES[0], w = Rooms.STONES[1];
            // the step of the upright shaft
            Beam(m, C(0, UP + .0060, 0), C(.0600, .0070, .0480), Lit(OAKEN, 1.5), seed, 2, .4); Turn(m, new[,] { { .0240, .0130 }, { .0240, .0220 }, { .0170, .0240 }, { 0, .0240 } }, 14, (k, a) => Lit(BRASSY, .7), C(0, UP, 0));
            // the stone that lies, its casing with the opening for the spout, the frame that carries the hopper, the hopper itself
            Turn(m, new[,] { { 0, .0780 }, { .1240, .0760 }, { .1290, .0720 }, { .1290, .0720 }, { .1290, .0100 } }, 40, (k, a) => Lit(MILLGRIT, k < 2 ? .8 : .72 + .10 * Math.Sin(a * 9)), C(u, UP, w)); Woodring8(m, u, w, UP + .0400, .0360, .1420, .1530, seed + 1); foreach (int e in new[] { -1, 1 }) foreach (int g in new[] { -1, 1 }) Slat(m, C(u + e * .118, UP + .070, w + g * .100), C(u + e * .092, UP + .268, w + g * .086), C(0, 0, 1), .0090, .0090, Lit(OAKEN, 1.45), seed + 3); foreach (int g in new[] { -1, 1 }) { Beam(m, C(u, UP + .2660, w + g * .0870), C(.1080, .0085, .0090), Lit(OAKEN, 1.6), seed + 4, 2, .3); Beam(m, C(u + g * .0930, UP + .2830, w), C(.0090, .0085, .0980), Lit(OAKEN, 1.5), seed + 5, 2, .3); }
            for (int s = 0; s < 4; s++) { double a = s * Math.PI / 2, co = Math.Cos(a), si = Math.Sin(a); double[] At(double x, double d, double y) => C(u + co * d + si * x, UP + y, w + si * d - co * x); const double WIDE = .0900, SMALL = .0260, HIGH = .3900, LOW = .2150, T = .0060; void Quad(double[] a0, double[] a1, double[] a2, double[] a3, double[] n, double[] c) { int f = m.Count, first = m.Tri.Count; foreach (var q in new[] { a0, a1, a2, a3 }) m.Corner(q, n, c); m.Lay(f, f + 1, f + 2); m.Lay(f, f + 2, f + 3); m.Settle(first); }
                for (int k = 0; k < 4; k++) { double t0 = k / 4.0, t1 = (k + 1) / 4.0 - .012, r0 = SMALL + (WIDE - SMALL) * t0, r1 = SMALL + (WIDE - SMALL) * t1, y0 = LOW + (HIGH - LOW) * t0, y1 = LOW + (HIGH - LOW) * t1; var c = Lit(MILLPALE, .92 + .24 * Sculpt.Dice(k + 4 * s, seed + 6)); Quad(At(-r0, r0, y0), At(r0, r0, y0), At(r1, r1, y1), At(-r1, r1, y1), C(co, -.36, si), c); Quad(At(-r0 + T, r0 - T, y0), At(r0 - T, r0 - T, y0), At(r1 - T, r1 - T, y1), At(-r1 + T, r1 - T, y1), C(-co, .36, -si), Lit(c, .72)); } Quad(At(-WIDE, WIDE, HIGH), At(WIDE, WIDE, HIGH), At(WIDE - T, WIDE - T, HIGH), At(-WIDE + T, WIDE - T, HIGH), C(0, 1, 0), Lit(MILLPALE, 1.25)); Posed(m, At(0, WIDE + .003, HIGH - .012), C(0, 1, 0), C(co, 0, si), b => Beam(b, C(0, 0, 0), C(WIDE + .004, .0090, .0040), Lit(COGWOOD, .9), seed + 7, 2, .3)); }
            Posed(m, C(u + .016, UP + .1940, w + .010), Sculpt.Unit(C(.30, 1, 0)), C(0, 0, 1), b => { Beam(b, C(0, 0, 0), C(.0420, .0035, .0230), Lit(MILLPALE, .95), seed + 8, 2, .3); foreach (int g in new[] { -1, 1 }) Beam(b, C(0, .0070, g * .0220), C(.0420, .0090, .0030), Lit(MILLPALE, .85), seed + 9, 2, .3); });
            // the stone that is dressed lies on two baulks; mallet and pick beside it, wedges, a goose wing to sweep the flour
            { double x = Rooms.DRESSED[0], z = Rooms.DRESSED[1]; foreach (int g in new[] { -1, 1 }) Beam(m, C(x, UP + .0260, z + g * .060), C(.1180, .0240, .0170), Lit(OAKEN, 1.35), seed + 20, 2, .4); const double Y = UP + .0500; Turn(m, new[,] { { .0280, .0440 }, { .0280, .0020 }, { .0280, 0 }, { .1180, 0 }, { .1210, .0030 }, { .1210, .0030 }, { .1210, .0400 }, { .1180, .0440 }, { .1180, .0440 }, { .0280, .0450 } }, 40, (k, a) => Lit(MILLGRIT, k < 3 ? .5 : k > 7 ? 1.12 : .90 + .1 * Math.Sin(a * 5)), C(x, Y, z)); Turn(m, new[,] { { .1206, .0120 }, { .1232, .0130 }, { .1232, .0290 }, { .1206, .0300 } }, 40, (k, a) => Lit(WROUGHT, 1.8), C(x, Y, z));
              for (int k = 0; k < 8; k++) for (int q = 0; q < 4; q++) { double a = k * Math.PI / 4, off = .012 + .018 * q, from = Math.Sqrt(Math.Max(0, .040 * .040 - off * off)) + .020 * q, to = Math.Sqrt(.1140 * .1140 - off * off); double[] On(double r) => C(x + Math.Cos(a) * r - Math.Sin(a) * off, Y + .0456, z + Math.Sin(a) * r + Math.Cos(a) * off); if (to > from) m.Stick(new[] { On(from), On(to) }, Even(2, .0017), Lit(MILLGRIT, .50), t => 1, 4); }
              Posed(m, C(x + .055, Y + .0520, z + .050), C(0, 1, 0), C(.8, 0, .6), b => { b.Stick(new[] { C(0, .006, -.050), C(0, .006, .040) }, Even(2, .0046), Lit(COGWOOD, 1.1), t => 1, 7); Beam(b, C(0, .0060, .0440), C(.0230, .0080, .0070), Lit(WROUGHT, 2.0), seed + 22, 1, .5); }); }
            foreach (double z in new[] { -.150, .030 }) Beam(m, C(0, CAP - .0560, z * 1.0), C(.4800, .0180, .0170), Lit(OAKEN, 1.2), seed + 30, 2, .3);
            // the pulley of the hoist under the cap's floor, the cord one pulls; a lantern
            { double x = Rooms.HOIST[0], z = Rooms.HOIST[1]; foreach (int e in new[] { -1, 1 }) Beam(m, C(x + .030, CAP - .0750, z + e * .0190), C(.0100, .0400, .0040), Lit(OAKEN, 1.6), seed + 31, 2, .3); Posed(m, C(x + .030, CAP - .0920, z), C(0, 0, 1), C(1, 0, 0), b => Turn(b, new[,] { { 0, -.0130 }, { .0330, -.0130 }, { .0330, -.0080 }, { .0270, -.0050 }, { .0270, .0050 }, { .0330, .0080 }, { .0330, .0130 }, { 0, .0130 } }, 20, (k, a) => Lit(COGWOOD, .9 + .1 * Math.Sin(a * 4)))); m.Stick(new[] { C(x + .058, CAP - .090, z), C(x + .058, .180, z) }, Even(2, .0030), HEMPEN, t => .9, 5); Orb(m, C(x + .058, .172, z), .0075, .0095, .0075, t => MILLRED, 8, 6); }
            Millamp(m, C(-.120, CAP - .074, .030), .060); foreach (int e in new[] { -1, 1 }) Slat(m, C(e * .1650, Rooms.HUBY - .0400, 0), C(e * .4700, CAP + .010, 0), C(0, 0, 1), .0150, .0150, Lit(OAKEN, 1.2), seed + 33 + e); Beam(m, C(0, Rooms.HUBY - .0480, 0), C(.1900, .0150, .0190), Lit(OAKEN, 1.35), seed + 36, 2, .3);
        }
        static void Woodring8(Sculpt m, double u, double w, double y, double half, double inner, double outer, int seed) => Turn(m, new[,] { { inner, half }, { inner, half }, { inner, -half }, { outer, -half }, { outer, -half }, { outer, half }, { outer, half }, { inner, half } }, 40, (k, a) => { double d = Sculpt.Dice((int)Math.Floor((a / (2 * Math.PI) + 2) * 16) % 16, seed); return Lit(MILLPALE, (k < 3 ? .62 : 1) * (.84 + .28 * d)); }, C(u, y, w));

        // the roof of the cap from within, round its own middle (Millcap); it turns with the sails and is cut like the tower
        public static void Capinside(Sculpt m)
        {
            const double LOW = .0060, HIGH = .7000, R = .6000; double In(double t) { double b = Math.Sin(Math.PI * t) * .055; return (R - .012) * (1 - t) - b; } for (int s = 0; s < 8; s++)
            {
                double f = s * Math.PI / 4; const int N = 9; double[] At(double t, double v) { double a = Math.Max(.0040, In(t)); return C(a * Math.Sin(f) + v * a * EIGHTH * Math.Cos(f), LOW + (HIGH - LOW) * t, a * Math.Cos(f) - v * a * EIGHTH * Math.Sin(f)); }
                for (int k = 0; k < N; k++) { double t0 = (double)k / N, t1 = (k + 1.0) / N - .010; var n = Sculpt.Unit(C(-Math.Sin(f), -.85, -Math.Cos(f))); var c = Lit(MILLINSIDE, .72 + .30 * Sculpt.Dice(k + s * 9, 12191)); int a = m.Count, first = m.Tri.Count; foreach (var q in new[] { At(t0, -1), At(t0, 1), At(t1, 1), At(t1, -1) }) m.Corner(q, n, c); m.Lay(a, a + 1, a + 2); m.Lay(a, a + 2, a + 3); m.Settle(first); }
                double g = f + Math.PI / 8; double[] Rib(double t) { double r = Math.Max(.004, In(t) - .012) / Math.Cos(Math.PI / 8); return C(r * Math.Sin(g), LOW + (HIGH - LOW) * t, r * Math.Cos(g)); } m.Stick(new[] { Rib(0), Rib(.33), Rib(.66), Rib(.97) }, new[] { .0150, .0140, .0125, .0100 }, Lit(OAKEN, 1.2), t => 1, 6);
            }
            // the beam that carries the tail of the shaft
            Beam(m, C(0, Windmill.SAIL_UP - .0560, -.2850), C(.3000, .0180, .0190), Lit(OAKEN, 1.4), 12192, 2, .3); Beam(m, C(0, Windmill.SAIL_UP - .0640, .4300), C(.1500, .0200, .0200), Lit(OAKEN, 1.4), 12193, 2, .3);
        }

        // ---- what comes and goes
        // a tied sack of flour, one of grain; an open one that fills under the spout, as high as when it is full
        public static void Mealsack(Sculpt m) => Sack(m, C(0, 0, 0), .0540, .1500, 12201, Mix(SHEETED, SACKING, .25)); public static void Grainsack(Sculpt m) => Sack(m, C(0, 0, 0), .0480, .1380, 12202, SACKING);
        public static void Fillsack(Sculpt m) { Turn(m, new[,] { { 0, .0010 }, { .0440, .0010 }, { .0550, .0120 }, { .0580, .0600 }, { .0540, .1300 }, { .0480, .1900 }, { .0520, .2160 }, { .0550, .2230 }, { .0500, .2220 }, { .0440, .1980 }, { .0430, .1900 } }, 22, (k, w) => Lit(Mix(SHEETED, SACKING, .25), k < 2 ? .7 : k > 7 ? .8 : .92 + .08 * Math.Sin(w * 3 + k)), (k, w) => 1 + .035 * Math.Sin(w * 3 + k * .7)); Turn(m, new[,] { { .0450, .1960 }, { .0300, .2060 }, { .0120, .2140 }, { 0, .2150 } }, 18, (k, w) => FLOUR); }
        // the grain in the hopper, as wide as this at its height; the flour that falls, from 0 down to −1; a line of the hoist, from 0 down to −1, its hook; the sieve
        public static void Hoppergrain(Sculpt m) => Sail(m, 12, 12, (s, t) => { double x = s * 2 - 1, z = t * 2 - 1, r = Math.Max(Math.Abs(x), Math.Abs(z)); return C(x, .22 * (1 - r) - .30 * Math.Exp(-(x * x + z * z) * 14) + .03 * Math.Sin(s * 31 + t * 17), z); }, (s, t) => .004, (s, t, up) => Lit(WHEATGRAIN, .85 + .4 * Sculpt.Dice((int)(s * 12) * 13 + (int)(t * 12), 12211)));
        public static void Flourfall(Sculpt m) => m.Stick(new[] { C(0, 0, 0), C(.0010, -.35, .0010), C(-.0010, -.70, 0), C(0, -1, 0) }, new[] { .0110, .0095, .0100, .0130 }, Lit(FLOUR, 1.02), t => 1, 8);
        public static void Hoistline(Sculpt m) => m.Stick(new[] { C(0, 0, 0), C(0, -1, 0) }, Even(2, .0034), HEMPEN, t => 1, 6);
        public static void Hoisthook(Sculpt m) { var at = new List<double[]>(); for (int k = 0; k <= 10; k++) { double a = -.6 + k * .42; at.Add(C(.0110 * Math.Cos(a), -.0180 - .0110 * Math.Sin(a), 0)); } at.Insert(0, C(0, 0, 0)); m.Stick(at.ToArray(), Even(at.Count, .0030), WROUGHT, t => 1.8, 6); }
        public static void Floursieve(Sculpt m) { Turn(m, new[,] { { .0540, 0 }, { .0565, 0 }, { .0575, .0040 }, { .0575, .0300 }, { .0560, .0330 }, { .0540, .0330 }, { .0535, .0040 }, { .0535, .0040 }, { 0, .0045 } }, 28, (k, w) => k > 5 ? Lit(HEMPEN, .8) : Lit(COGWOOD, 1.1)); Turn(m, new[,] { { .0520, .0070 }, { .0400, .0170 }, { .0180, .0240 }, { 0, .0250 } }, 20, (k, w) => FLOUR, (k, w) => 1 + .05 * Math.Sin(w * 3 + k)); }
        // the pick whoever dresses the stone strikes with: its handle along −z from the hand
        public static void Millpick(Sculpt m) { m.Stick(new[] { C(0, 0, .030), C(0, 0, -.075) }, Even(2, .0052), Lit(COGWOOD, 1.1), t => 1, 7); Posed(m, C(0, 0, -.080), C(0, 1, 0), C(0, 0, 1), q => { Beam(q, C(0, 0, 0), C(.0050, .0140, .0080), Lit(WROUGHT, 2.0), 12221, 1, .5); foreach (int e in new[] { -1, 1 }) q.Stick(new[] { C(0, e * .012, 0), C(0, e * .030, 0) }, new[] { .0060, .0015 }, Lit(WROUGHT, 2.2), t => 1, 4); }); }
    }
}
