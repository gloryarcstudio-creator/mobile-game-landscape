// Step U1246 (Core/Rooms, Core/Sawyers): a look into the sawmill. Across the room runs a track, in its middle stands the frame saw: four blades in a sash that goes up and down, driven over a belt by a flywheel which somebody turns. Behind
// the track on the left three logs wait on a slope, behind it on the right the boards stand in three bins, one for each wood: pine, birch, oak. Under the left window is the bench where the spare blade is sharpened. What moves is shaped by
// itself: the log, the cuts that grow along it, the boards and the slabs, the carriage, sash, rod, shaft, wheel, lever. In the room's own frame: u to the right, w to the front.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        public const string SAWMILL = "bld_sawmill"; public const double SAWYARD = .0225;      // what stands before the house farther away than this stays: the log on its sled, the boards beside it
        // the top of the rails, of the carriage, how thick and long (half) a log is, how high it lies on the carriage; the line of the track; how far the carriage goes to each side
        public const double SAWRAIL = .088, SAWBED = .112, LOGR = .050, LOGHALF = .230, LOGY = SAWBED + LOGR, SAWLINE = -.020, SAWRUN = .265;
        // the sash: its middle, from there to its bars, how far it goes; the shaft over it, the rod between; the belt's plane, the radii of its two wheels, of the crank
        public const double SAWMID = .178, SASHHIGH = .138, SAWSTROKE = .028, SAWSHAFT = .545, SAWROD = .229, BELTW = .140, FLYR = .118, PULLEYR = .044, FLYCRANK = .045, SAWGEAR = FLYR / PULLEYR, BLADEGAP = .0228;
        public static readonly double[] FLYAT = { -.480, .152 }, SAWLEVER = { .060, .030, -.112 }, SAWVICE = { -.690, .2000, -.160 }, DUSTSACK = { -.170, .165 }, SLABAT = { .330, .128 }, TOWERAT = { .235, .335 }, SAWCATAT = { -.650, .086, -.345 };
        public const double LEVERUP = .215, BOARDHALF = .0445; public const int BINS = 3, BINFUL = 4; static readonly double[] BINAT = { .215, .395, .575 };
        // where the k-th log on the slope lies: w, y; k may be between two places
        public static double[] Deckspot(double k) => new[] { -.132 - .103 * k, .170 + .018 * k };
        // where a board stands in its bin: the middle of it; each one a little beside and before the last
        public static double[] Binspot(int slot) { int bin = slot / BINFUL, k = slot % BINFUL; return new[] { BINAT[bin] + (k - 1.5) * .026, .250, -.3720 + .0225 * k }; }
        public static double Binat(int bin) => BINAT[bin];
        // the belt: a place at part t of its length: u, y, and the way out of it
        public static double Beltlong { get { double d = TerraMath.JsHypot(FLYAT[0], SAWSHAFT - FLYAT[1]), b = Math.Acos((FLYR - PULLEYR) / d); return 2 * Math.Sqrt(d * d - (FLYR - PULLEYR) * (FLYR - PULLEYR)) + 2 * (Math.PI - b) * FLYR + 2 * b * PULLEYR; } }
        public static double[] Beltspot(double t)
        {
            double du = -FLYAT[0], dy = SAWSHAFT - FLYAT[1], d = TerraMath.JsHypot(du, dy), b = Math.Acos((FLYR - PULLEYR) / d), way = Math.Atan2(dy, du), line = Math.Sqrt(d * d - (FLYR - PULLEYR) * (FLYR - PULLEYR)), s = (t - Math.Floor(t)) * Beltlong; double[] On(double a, bool small) => new[] { (small ? 0 : FLYAT[0]) + (small ? PULLEYR : FLYR) * Math.Cos(a), (small ? SAWSHAFT : FLYAT[1]) + (small ? PULLEYR : FLYR) * Math.Sin(a), Math.Cos(a), Math.Sin(a) };
            double[] Between(double a, double k, bool up) { var p = On(a, !up); var q = On(a, up); return new[] { p[0] + (q[0] - p[0]) * k, p[1] + (q[1] - p[1]) * k, p[2], p[3] }; }
            if (s < line) return Between(way + b, s / line, true); s -= line; double arc = 2 * b * PULLEYR; if (s < arc) return On(way + b - s / PULLEYR, true); s -= arc; if (s < line) return Between(way - b, s / line, false); return On(way - b - (s - line) / FLYR, false);
        }
        // the saw, the logs on the slope, the flywheel, the bins: what can be touched
        public static readonly double[][] SAWSIGHTS = { new[] { .030, .230, SAWLINE }, new[] { -SAWRUN, .190, -.235 }, new[] { FLYAT[0] + .030, .190, BELTW }, new[] { .395, .270, -.370 } };
        static Plan Sawhall(string model) { var p = new Plan { Model = model, Boards = true, Floor = .036, U0 = -.785, U1 = .785, W0 = -.660, W1 = .260 }; p.Windows.Add(new[] { 2, .413, .294, .122, .102 }); p.Windows.Add(new[] { 1, -.200, .294, .122, .102 }); Lay(p); p.Logs = true; return p; }
    }

    public static partial class Herds
    {
        public const int LOGKINDS = 3;      // pine, birch, oak
        static double[] Sawnwood(int kind) => kind == 1 ? C(.800, .690, .490) : kind == 2 ? C(.440, .250, .105) : C(.740, .480, .195);
        static double[] Sawnbark(int kind) => kind == 1 ? C(.800, .775, .700) : kind == 2 ? C(.150, .118, .085) : C(.330, .150, .070);
        // a log along x about its own middle: bark in ridges, the birch white with dark dashes, rings at both ends
        public static void Sawlog(Sculpt m, int kind)
        {
            const int N = 15, AROUND = 20; double[] f = { 0, .30, .46, .64, .84, .92, 1 }; double r = Rooms.LOGR, l = 2 * Rooms.LOGHALF, rough = kind == 1 ? .018 : kind == 2 ? .070 : .050; var row = new double[14 + N, 2]; for (int k = 0; k < 7; k++) { row[k, 0] = row[13 + N - k, 0] = r * f[k]; row[13 + N - k, 1] = l; } for (int k = 0; k < N; k++) { row[7 + k, 0] = r; row[7 + k, 1] = l * k / (N - 1); }
            double[] bark = Sawnbark(kind), wood = Sawnwood(kind); int Side(double w) => (int)Math.Round(w / (2 * Math.PI) * AROUND) % AROUND; int seed = 15001 + kind * 17; bool Bark(int k) => k > 6 && k < 7 + N;
            Posed(m, C(-Rooms.LOGHALF, 0, 0), C(1, 0, 0), C(0, 1, 0), q => Turn(q, row, AROUND, (k, w) =>
            {
                int s = Side(w); if (Bark(k)) { double own = Sculpt.Dice(s + 29 * k, seed); return kind == 1 ? own < .15 ? Lit(bark, .16) : Lit(Mix(bark, C(.83, .62, .42), own > .90 ? .35 : 0), .92 + .12 * own) : Lit(Mix(bark, kind == 0 ? C(.55, .25, .10) : C(.20, .19, .12), .5 * own), (s % 2 == 0 ? .58 : 1.12) + .42 * own); }
                int e = k < 7 ? k : 13 + N - k; return e >= 5 ? Lit(bark, kind == 1 ? .85 : .9) : Lit(wood, e == 0 ? .66 : e == 1 ? .98 : e == 2 ? .74 : e == 3 ? 1.04 : 1.12);
            }, (k, w) => Bark(k) ? 1 + rough * (2 * Sculpt.Dice(Side(w), seed + 2) - 1.2) + .010 * Math.Sin(k * 1.1 + w) : (k < 7 ? f[k] : f[13 + N - k]) > .95 ? 1 + rough * (2 * Sculpt.Dice(Side(w), seed + 2) - 1.2) : 1));
        }
        // the four cuts as they are seen on a log that is still whole: from 0, where the blades are, to its end at 1; the view draws it as long as it is
        public static void Sawkerf(Sculpt m)
        {
            foreach (double z in new[] { -1.5, -.5, .5, 1.5 }) { double w = z * Rooms.BLADEGAP, y = Math.Sqrt(Rooms.LOGR * Rooms.LOGR - w * w); foreach (int e in new[] { -1, 1 }) { var n = C(0, e * y / Rooms.LOGR, w / Rooms.LOGR); Posed(m, C(.5, e * y, w), n, C(1, 0, 0), q => Beam(q, C(0, .0006, 0), C(.0013, .0024, .5), C(.055, .030, .014), 15040, 1, 0)); } Beam(m, C(1.0005, 0, w), C(.0018, y, .0011), C(.055, .030, .014), 15041, 1, 0); }
        }
        // what falls off at both sides: flat where it was cut (at z .0352 of the log), round with its bark without
        public static void Sawslab(Sculpt m, int kind)
        {
            const int N = 8; double r = Rooms.LOGR, cut = 1.5 * Rooms.BLADEGAP + .0010, half = Math.Acos(cut / r); double[] bark = Sawnbark(kind), wood = Sawnwood(kind), x = { -Rooms.LOGHALF, Rooms.LOGHALF }; var ring = new double[N + 1][]; for (int k = 0; k <= N; k++) { double a = half * (2.0 * k / N - 1); ring[k] = C(0, r * Math.Sin(a), r * Math.Cos(a)); }
            int f = m.Count; const int L = 9; for (int i = 0; i <= L; i++) for (int k = 0; k <= N; k++) { double own = Sculpt.Dice(k + 31 * i, 15051 + kind), u = x[0] + (x[1] - x[0]) * i / L; m.Corner(C(u, ring[k][1], ring[k][2]), C(0, ring[k][1], ring[k][2]), kind == 1 ? Lit(bark, own < .15 ? .16 : .92 + .1 * own) : Lit(bark, (k % 2 == 0 ? .6 : 1.1) + .4 * own)); }
            for (int i = 0; i < L; i++) for (int k = 0; k < N; k++) { int a = f + i * (N + 1) + k, b = a + N + 1; m.Face(a, b, a + 1); m.Face(b, b + 1, a + 1); }
            f = m.Count; for (int i = 0; i <= L; i++) foreach (int k in new[] { 0, N }) m.Corner(C(x[0] + (x[1] - x[0]) * i / L, ring[k][1], cut), C(0, 0, -1), Lit(wood, 1 + .14 * Sculpt.Dice(i * 3 + k, 15052))); for (int i = 0; i < L; i++) { int a = f + i * 2; m.Face(a, a + 2, a + 1); m.Face(a + 1, a + 2, a + 3); }
            foreach (double u in x) { f = m.Count; var n = C(Math.Sign(u), 0, 0); m.Corner(C(u, 0, cut), n, wood, 1.1); for (int k = 0; k <= N; k++) m.Corner(C(u, ring[k][1], ring[k][2]), n, Lit(wood, .95)); for (int k = 0; k < N; k++) m.Face(f, f + 1 + k, f + 2 + k); }
        }
        // a board as it leaves the saw: along x, high in y, a strip of bark on both edges
        public static void Sawnboard(Sculpt m, int kind)
        {
            double[] wood = Sawnwood(kind), bark = Sawnbark(kind); double l = Rooms.LOGHALF, h = Rooms.BOARDHALF; Beam(m, C(0, 0, 0), C(l, h - .0012, .0098), wood, 15060 + kind, 5, .22); foreach (int e in new[] { -1, 1 }) for (int k = 0; k < 5; k++) Beam(m, C(l * (-.8 + .4 * k), e * (h - .0006), 0), C(l * .199, .0020 + .0010 * Sculpt.Dice(k, 15063 + e), .0086), Lit(bark, kind == 1 && Sculpt.Dice(k, 15064 + e) < .3 ? .35 : .9 + .3 * Sculpt.Dice(k, 15065 + e)), 15066 + k, 1, .2);
            // the grain: a few darker lines on both faces, and a knot
            foreach (int e in new[] { -1, 1 }) { for (int k = 0; k < 3; k++) { double y = h * (-.5 + .5 * k) + .004 * Sculpt.Dice(k, 15067 + kind), a = -l * (.35 + .6 * Sculpt.Dice(k, 15068)), b = l * (.35 + .6 * Sculpt.Dice(k, 15069)); var line = new double[9][]; for (int i = 0; i < 9; i++) line[i] = C(a + (b - a) * i / 8, y + .0030 * Math.Sin(i * .9 + k), e * .0096); m.Stick(line, Even(9, .0007), Lit(wood, .62), t => 1, 4); } Orb(m, C(l * (.28 - .5 * (kind % 2)), h * .18 * e, e * .0094), .0062, .0046, .0010, t => Lit(wood, .5), 9, 4); }
        }

        // ---- the saw
        // the sash: two uprights, two bars, between them the four blades, their teeth towards the log that comes; about its own middle
        public static void Sawsash(Sculpt m)
        {
            var paint = Lit(LAGOON, 1.5); double h = Rooms.SASHHIGH; foreach (int e in new[] { -1, 1 }) { Beam(m, C(0, 0, e * .0850), C(.0075, h + .0120, .0070), paint, 15100 + e, 2, .35); Beam(m, C(0, e * h, 0), C(.0085, .0070, .0920), paint, 15103 + e, 2, .35); foreach (int s in new[] { -1, 1 }) Dab(m, C(.0090, e * h, s * .0850), C(1, 0, 0), .0042, GILDING); }
            foreach (double z in new[] { -1.5, -.5, .5, 1.5 })
            {
                double w = z * Rooms.BLADEGAP; const int N = 34; double low = -h + .006, high = h - .006; Plate(m, N, 2, (s, t) => C(-.0100 - ((int)Math.Round(s * N) % 2 == 0 ? .0042 : 0) * (1 - t) + .0200 * t, low + (high - low) * s, w), (s, t) => .0008, (s, t, up) => Lit(KEEN, t < .3 ? 1.1 : .82));
                foreach (int e in new[] { -1, 1 }) Beam(m, C(0, e * (h - .0110), w), C(.0060, .0062, .0042), Lit(FORGED, 1.7), 15107, 1, .5);
            }
        }
        // the shaft over the sash, its axle along z: the crank disc with its pin (up), the pulley at the belt
        public static void Sawshaft(Sculpt m) => Posed(m, C(0, 0, 0), C(0, 0, 1), C(0, 1, 0), q =>
        {
            double at = Rooms.BELTW - Rooms.SAWLINE, r = Rooms.PULLEYR; Turn(q, new[,] { { 0, .0060 }, { .0360, .0060 }, { .0375, .0080 }, { .0375, .0160 }, { .0360, .0180 }, { .0120, .0180 }, { .0090, .0200 }, { .0090, at + .0200 }, { 0, at + .0200 } }, 20, (k, w) => Lit(FORGED, k < 6 ? 1.7 : 2.0)); q.Stick(new[] { C(0, -.0080, Rooms.SAWSTROKE), C(0, .0080, Rooms.SAWSTROKE) }, Even(2, .0052), BURNISH, t => 1.1, 9);
            Turn(q, new[,] { { 0, at - .0140 }, { r + .0050, at - .0140 }, { r + .0050, at - .0115 }, { r, at - .0105 }, { r, at + .0105 }, { r + .0050, at + .0115 }, { r + .0050, at + .0140 }, { 0, at + .0140 } }, 22, (k, w) => Lit(HONEYWOOD, k is 1 or 2 or 5 or 6 ? 1.3 : 1.0)); foreach (int e in new[] { -1, 1 }) for (int k = 0; k < 4; k++) { double a = Math.PI * k / 2; Dab(q, C(.026 * Math.Cos(a), at + e * .0142, .026 * Math.Sin(a)), C(0, e, 0), .0060, C(.060, .034, .016)); }
        });
        // the rod from the pin down to the sash
        public static void Sawrod(Sculpt m) { double l = Rooms.SAWROD; m.Stick(new[] { C(0, -.0060, 0), C(0, -.5 * l, 0), C(0, -l + .0060, 0) }, new[] { .0050, .0066, .0050 }, BURNISH, t => .75, 8); foreach (double y in new[] { 0, -l }) Posed(m, C(0, y, 0), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { .0052, -.0050 }, { .0105, -.0050 }, { .0105, .0050 }, { .0052, .0050 }, { .0052, -.0050 } }, 14, (k, w) => Lit(BURNISH, .9))); }
        // the flywheel, its axle along z: a rim of wood with an iron tyre and the groove of the belt, six painted spokes, the crank (up) with its grip before it
        public static void Sawwheel(Sculpt m) => Posed(m, C(0, 0, 0), C(0, 0, 1), C(0, 1, 0), q =>
        {
            double r = Rooms.FLYR; Turn(q, new[,] { { r - .0200, -.0130 }, { r + .0080, -.0130 }, { r + .0080, -.0105 }, { r, -.0100 }, { r, .0100 }, { r + .0080, .0105 }, { r + .0080, .0130 }, { r - .0200, .0130 }, { r - .0200, .0130 }, { r - .0200, -.0130 } }, 36, (k, w) => k is 1 or 2 or 5 or 6 ? Lit(FORGED, 1.9) : k is 3 or 4 ? Lit(HONEYWOOD, .8) : Lit(HONEYWOOD, 1.15 + .2 * Sculpt.Dice(Math.Round(w * .95), 15110)));
            for (int k = 0; k < 6; k++) { double a = Math.PI * k / 3 + Math.PI / 6; q.Stick(new[] { C(.014 * Math.Cos(a), 0, .014 * Math.Sin(a)), C(.050 * Math.Cos(a), 0, .050 * Math.Sin(a)), C((r - .017) * Math.Cos(a), 0, (r - .017) * Math.Sin(a)) }, new[] { .0082, .0066, .0076 }, k % 2 == 0 ? Lit(ROOMROSE, 1.15) : Lit(LAGOON, 1.5), t => 1, 8); }
            Turn(q, new[,] { { 0, -.0420 }, { .0085, -.0420 }, { .0085, -.0190 }, { .0230, -.0190 }, { .0250, -.0120 }, { .0250, .0120 }, { .0230, .0190 }, { .0085, .0190 }, { .0085, .0440 }, { 0, .0440 } }, 16, (k, w) => k is > 2 and < 7 ? Lit(GILDING, .9) : Lit(FORGED, 1.8));
            double c = Rooms.FLYCRANK; q.Stick(new[] { C(0, .0400, -.0060), C(0, .0400, c * .5), C(0, .0400, c + .0060) }, new[] { .0080, .0064, .0074 }, FORGED, t => 1.8, 8); q.Stick(new[] { C(0, .0400, c), C(0, .1180, c) }, Even(2, .0042), BURNISH, t => 1, 7); Posed(q, C(0, .0480, c), C(0, 1, 0), C(0, 0, 1), g => Turn(g, new[,] { { .0042, 0 }, { .0084, 0 }, { .0094, .0120 }, { .0090, .0340 }, { .0096, .0560 }, { .0084, .0660 }, { .0042, .0660 } }, 10, (k, w) => Lit(HONEYWOOD, 1.35)));
        });
        // a seam of the belt, so that one sees it run: x the way out, z across
        public static void Sawseam(Sculpt m) => Beam(m, C(.0022, 0, 0), C(.0008, .0030, .0096), Lit(COWHIDE, 2.6), 15120, 1, 0);
        // the carriage: two beams, three blocks with their wedges, four iron wheels; about the middle of its log, from the floor
        public static void Sawtrolley(Sculpt m)
        {
            double top = Rooms.SAWBED, rail = Rooms.SAWRAIL; foreach (int e in new[] { -1, 1 }) { Beam(m, C(0, top - .0095, e * .0470), C(.2500, .0060, .0070), Lit(OAKEN, 1.5), 15130 + e, 4, .35); foreach (double x in new[] { -.190, .190 }) Posed(m, C(x, rail + .0085, e * .0600), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { 0, -.0050 }, { .0100, -.0050 }, { .0115, -.0030 }, { .0115, .0030 }, { .0100, .0050 }, { .0035, .0050 }, { .0035, .0070 }, { 0, .0070 } }, 14, (k, w) => Lit(FORGED, 1.9))); }
            foreach (double x in new[] { -.200, 0, .200 }) { Beam(m, C(x, top - .0060, 0), C(.0140, .0055, .0560), Lit(HONEYWOOD, 1.2), 15133, 2, .35); foreach (int e in new[] { -1, 1 }) Slat(m, C(x, top - .0020, e * .0540), C(x, top + .0190, e * .0610), C(0, 0, -e), .0120, .0036, Lit(OAKEN, 1.6), 15134 + e); }
        }
        // the lever that moves the carriage on tooth by tooth, from its pivot up, with a bar for both hands; the ratchet wheel, its axle along z
        public static void Sawlever(Sculpt m) { double l = Rooms.LEVERUP; m.Stick(new[] { C(0, -.0150, 0), C(0, 0, 0), C(0, .6 * l, 0), C(0, l, 0) }, new[] { .0080, .0086, .0070, .0066 }, HONEYWOOD, t => 1.2, 9); m.Stick(new[] { C(0, l, .0080), C(0, l, -.0630), C(0, l, -.1230) }, new[] { .0060, .0066, .0060 }, HONEYWOOD, t => 1.45, 9); foreach (double y in new[] { .010, .060 }) Turn(m, new[,] { { .0078, y - .0050 }, { .0098, y - .0050 }, { .0098, y + .0050 }, { .0078, y + .0050 }, { .0078, y - .0050 } }, 12, (k, w) => Lit(FORGED, 1.9)); m.Stick(new[] { C(0, .0600, .0030), C(-.0180, .0520, .0070), C(-.0340, .0480, .0080) }, new[] { .0040, .0036, .0026 }, BURNISH, t => .8, 6); }
        public static void Sawratchet(Sculpt m) => Posed(m, C(0, 0, 0), C(0, 0, 1), C(0, 1, 0), q => { const int N = 24; Turn(q, new[,] { { 0, -.0040 }, { .0260, -.0040 }, { .0260, .0040 }, { 0, .0040 } }, N, (k, w) => Lit(FORGED, 1.9), (k, w) => (int)Math.Round(w * N / (2 * Math.PI)) % 2 == 0 ? 1.12 : .92); q.Stick(new[] { C(0, -.0120, 0), C(0, .0120, 0) }, Even(2, .0060), BURNISH, t => 1, 8); });
        // the two pegs that hold the logs on the slope
        public static void Sawstop(Sculpt m) { foreach (int e in new[] { -1, 1 }) { Beam(m, C(e * .1500, .1180, -.0860), C(.0080, .0260, .0050), Lit(ROOMROSE, 1.2), 15140 + e, 1, .4); Beam(m, C(e * .1500, .1450, -.0860), C(.0095, .0030, .0065), Lit(FORGED, 1.8), 15142, 1, .5); } }
        // a flake of wood; the heap of sawdust, one wide and high; the broom from its foot up; a block of the children's
        public static void Sawchip(Sculpt m) => Orb(m, C(0, 0, 0), .0024, .0010, .0017, y => C(.880, .640, .310), 5, 3);
        public static void Sawheap(Sculpt m) => Turn(m, new[,] { { 1, 0 }, { .84, .16 }, { .60, .48 }, { .34, .80 }, { .14, .96 }, { 0, 1 } }, 18, (k, w) => Lit(C(.800, .560, .255), .90 + .24 * Sculpt.Dice(k * 7 + Math.Round(w * 2.87), 15150)), (k, w) => 1 + .13 * Math.Sin(w * 3 + 1) + .09 * Math.Sin(w * 7 + k), .8);
        public static void Sawbroom(Sculpt m)
        {
            m.Stick(new[] { C(0, .0420, 0), C(0, .1500, 0), C(0, .2700, 0) }, new[] { .0046, .0050, .0042 }, HONEYWOOD, t => 1.3, 7); Turn(m, new[,] { { 0, .0320 }, { .0100, .0330 }, { .0112, .0430 }, { .0090, .0520 }, { 0, .0530 } }, 12, (k, w) => Lit(ROOMROSE, 1.2)); for (int k = 0; k < 22; k++) { double a = k * 2.4, r = .0250 * Math.Sqrt((k + .5) / 22); m.Stick(new[] { C(r * .32 * Math.Cos(a), .0380, r * .22 * Math.Sin(a)), C(r * .85 * Math.Cos(a), .0180, r * .45 * Math.Sin(a)), C(r * 1.25 * Math.Cos(a), .0010, r * .6 * Math.Sin(a)) }, new[] { .0022, .0019, .0011 }, WITHY, t => 1.1 + .4 * Sculpt.Dice(k, 15160), 4); }
        }
        public const double BLOCK = .0170;
        public static void Sawblock(Sculpt m, int kind) { const double B = BLOCK; Beam(m, C(0, 0, 0), C(B, B, B), Sawnwood(kind), 15170 + kind, 2, .5); var dye = kind == 0 ? Lit(LAGOON, 1.5) : kind == 1 ? Lit(ROOMROSE, 1.15) : BUTTERCUP; foreach (var n in new[] { C(1, 0, 0), C(-1, 0, 0), C(0, 0, 1), C(0, 0, -1) }) Dab(m, C(n[0] * (B + .0004), 0, n[2] * (B + .0004)), n, .0092, dye); }

        // ---- the room: what stands in it and does not move
        static void Sawthings(Sculpt m, Rooms.Plan p)
        {
            int seed = 15200; double line = Rooms.SAWLINE; double[] oak = Lit(OAKEN, 1.35), pale = Lit(HONEYWOOD, 1.15);
            // the frame: two posts on their feet, the beam over them, braces, the slides of the sash, the bearings of the shaft
            foreach (int e in new[] { -1, 1 })
            {
                double w = line + e * .118; Beam(m, C(0, .2900, w), C(.0165, .2760, .0150), oak, seed + e, 4, .4); Beam(m, C(0, .0140, w), C(.1000, .0140, .0190), Lit(oak, .9), seed + 3 + e, 2, .4); foreach (int s in new[] { -1, 1 }) Slat(m, C(s * .0860, .0240, w), C(s * .0100, .1900, w), C(0, 0, e), .0110, .0090, oak, seed + 6 + e + s * 3); Beam(m, C(0, .2000, w - e * .0190), C(.0120, .1700, .0040), Lit(BURNISH, .7), seed + 15 + e, 2, .4);
                foreach (double y in new[] { .060, .330, .500 }) Beam(m, C(0, y, w), C(.0180, .0070, .0165), Lit(FORGED, 1.8), seed + 18, 1, .5);
            }
            Beam(m, C(0, .5860, line), C(.0200, .0170, .1560), oak, seed + 20, 3, .4); Beam(m, C(0, .0140, line), C(.0190, .0120, .1000), Lit(oak, .8), seed + 21, 2, .4); foreach (double w in new[] { .046, .118 }) { Beam(m, C(0, .5560, line + w), C(.0150, .0250, .0075), Lit(FORGED, 1.7), seed + 22, 1, .5); foreach (int s in new[] { -1, 1 }) Dab(m, C(s * .0090, .5700, line + w + .0078), C(0, 0, 1), .0030, GILDING); }
            // a little roof of two boards on the beam, and a cog in brass before it
            foreach (int s in new[] { -1, 1 }) Slat(m, C(s * .0340, .6010, line), C(0, .6180, line), C(0, 1, 0), .1640, .0045, Lit(LAGOON, 1.4), seed + 24 + s); Posed(m, C(0, .5860, line + .1570), C(0, 0, 1), C(0, 1, 0), q => { Turn(q, new[,] { { 0, 0 }, { .0120, 0 }, { .0120, .0040 }, { 0, .0040 } }, 20, (k, w) => GILDING, (k, w) => (int)Math.Round(w * 20 / (2 * Math.PI)) % 2 == 0 ? 1.16 : .92); Dab(q, C(0, .0042, 0), C(0, 1, 0), .0050, Lit(OAKEN, .9)); });
            // the track: iron rails, under them timbers that leave the sash its way, trestles
            foreach (int e in new[] { -1, 1 }) { Beam(m, C(0, .0820, line + e * .0600), C(.5600, .0060, .0052), Lit(BURNISH, .62), seed + 30 + e, 4, .3); foreach (int s in new[] { -1, 1 }) Beam(m, C(s * .2980, .0660, line + e * .0600), C(.2620, .0100, .0110), oak, seed + 33 + e + s * 3, 4, .4); } foreach (double u in new[] { -.530, -.300, -.060, .060, .300, .530 }) { Beam(m, C(u, .0480, line), C(.0110, .0085, .0820), oak, seed + 40 + (int)(u * 30), 1, .4); foreach (int e in new[] { -1, 1 }) Slat(m, C(u, 0, line + e * .0860), C(u, .0500, line + e * .0640), C(1, 0, 0), .0095, .0095, oak, seed + 44 + e + (int)(u * 30)); }
            foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) Beam(m, C(s * .5560, .0980, line + e * .0600), C(.0070, .0130, .0090), Lit(ROOMROSE, 1.1), seed + 50, 1, .5);      // the buffers
            // the slope for the logs
            double mid = -Rooms.SAWRUN; double Under(double w) => .1192 + (-.132 - w) * .1748; foreach (int e in new[] { -1, 1 })
            {
                double u = mid + e * .150; Slat(m, C(u, Under(-.398) - .0110, -.398), C(u, Under(-.084) - .0110, -.084), C(0, 1, .175), .0130, .0110, Lit(HONEYWOOD, 1.05), seed + 60 + e); foreach (double w in new[] { -.385, -.235, -.100 }) Beam(m, C(u, (Under(w) - .020) / 2, w), C(.0110, (Under(w) - .020) / 2, .0110), oak, seed + 63 + e + (int)(w * 50), 2, .4); Slat(m, C(u, .030, -.375), C(u, .088, -.110), C(1, 0, 0), .0080, .0060, oak, seed + 66 + e); Slat(m, C(u, Under(-.398) - .004, -.3965), C(u, Under(-.398) + .046, -.3965), C(0, 0, 1), .0100, .0060, oak, seed + 69 + e);
            }
            foreach (double w in new[] { -.385, -.100 }) Beam(m, C(mid, .0500, w), C(.1500, .0080, .0070), oak, seed + 72, 3, .4);
            // the stand of the flywheel, the belt
            double fu = Rooms.FLYAT[0], fy = Rooms.FLYAT[1], bw = Rooms.BELTW; foreach (double w in new[] { -.0300, .0290 }) { foreach (int s in new[] { -1, 1 }) Slat(m, C(fu + s * .0780, 0, bw + w), C(fu + s * .0060, fy + .0100, bw + w), C(0, 0, 1), .0095, .0070, oak, seed + 80 + s + (int)(w * 300)); Beam(m, C(fu, .0420, bw + w), C(.0600, .0070, .0055), oak, seed + 84, 2, .4); Beam(m, C(fu, fy, bw + w), C(.0140, .0130, .0078), Lit(FORGED, 1.7), seed + 85, 1, .5); } foreach (int s in new[] { -1, 1 }) Beam(m, C(fu + s * .0780, .0080, bw), C(.0110, .0080, .0480), oak, seed + 86 + s, 1, .4);
            { const int N = 96; int from = m.Count; for (int k = 0; k <= N; k++) { var b = Rooms.Beltspot((double)k / N); foreach (int e in new[] { 1, -1 }) { double o = e > 0 ? .0024 : -.0002; foreach (int s in new[] { -1, 1 }) m.Corner(C(b[0] + o * b[2], b[1] + o * b[3], bw + s * .0092), C(e * b[2], e * b[3], 0), Lit(COWHIDE, e > 0 ? 1.7 : 1.1)); foreach (int s in new[] { -1, 1 }) m.Corner(C(b[0] + o * b[2], b[1] + o * b[3], bw + s * .0092), C(0, 0, s), Lit(COWHIDE, 2.2)); } } for (int k = 0; k < N; k++) { int a = from + k * 8; void Strip(int i, int j) { m.Face(a + i, a + j, a + i + 8); m.Face(a + j, a + j + 8, a + i + 8); } Strip(0, 1); Strip(4, 5); Strip(2, 6); Strip(3, 7); } }
            // the block in which the lever turns, beside the rail
            { var l = Rooms.SAWLEVER; Beam(m, C(l[0], .0090, l[2] - .0010), C(.0420, .0090, .0160), oak, seed + 90, 1, .4); foreach (int e in new[] { -1, 1 }) Beam(m, C(l[0], .0320, l[2] + e * .0115), C(.0100, .0200, .0028), Lit(FORGED, 1.7), seed + 91, 1, .5); }
            Sawbench(m, seed + 100); Sawbins(m, seed + 130);
            // the sacks on which the cat sleeps; the open one for the sawdust; slabs beside the track; a barrel of water with its red bucket
            double su = Rooms.SAWCATAT[0], sw = Rooms.SAWCATAT[2]; foreach (var (u, y, w, t) in new[] { (su, .0260, sw, 0.0), (su + .010, .0620, sw - .004, 2.0) }) { Orb(m, C(u, y, w), .0800, .0290, .0580, h => Lit(BURLAP, .92 + .14 * h), 18, 9); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(u + e * .0700, y + .004, w - .020), C(u + e * .0860, y + .006, w - .024 - .004 * t) }, new[] { .0090, .0040 }, Lit(BURLAP, .85), t1 => 1, 7); }
            double du = Rooms.DUSTSACK[0], dw = Rooms.DUSTSACK[1]; Ornaments.Put(m, q => { Turn(q, new[,] { { 0, 0 }, { .0330, 0 }, { .0400, .0120 }, { .0410, .0420 }, { .0380, .0640 }, { .0420, .0680 }, { .0440, .0620 }, { .0430, .0560 }, { .0430, .0560 }, { .0370, .0660 }, { .0340, .0600 } }, 18, (k, w) => Lit(BURLAP, (k > 7 ? .78 : 1) * (.94 + .08 * Math.Sin(w * 5 + k))), (k, w) => 1 + .045 * Math.Sin(w * 4 + k * .7)); Ornaments.Put(q, x => Turn(x, new[,] { { .0355, 0 }, { .0260, .0070 }, { .0120, .0120 }, { 0, .0130 } }, 16, (k, w) => Lit(C(.800, .560, .255), .9 + .2 * Sculpt.Dice(k * 5 + Math.Round(w * 2.5), seed))), C(0, .0560, 0), 1); }, C(du, 0, dw), 1);
            for (int k = 0; k < 3; k++) { int kind = k; var at = Slabspot(k); Posed(m, C(at[0], at[1], at[2]), C(0, 0, k == 2 ? -1 : -1), C(0, 1, 0), q => Ornaments.Put(q, x => Sawslab(x, kind), C(0, 0, 0), 1)); }
            Staved(m, C(-.6850, 0, .3600), .0380, .0440, .0860, OAKEN, seed + 150); Ornaments.Put(m, q => Pool(q, .0395, .0740, RAINWATER), C(-.6850, 0, .3600), 1);
            // sawdust on the floor under the saw and along the track, curls by the bench
            for (int k = 0; k < 150; k++) { double a = 6.2832 * Sculpt.Dice(k, seed + 160), r = Math.Pow(Sculpt.Dice(k, seed + 161), .7), u = r * (k % 3 == 0 ? .48 : .17) * Math.Cos(a), w = line + .01 + r * (k % 3 == 0 ? .15 : .17) * Math.Sin(a), size = .0024 + .0034 * Sculpt.Dice(k, seed + 162); Lump(m, C(u, .0006, w), size * 1.3, size * .5, size, Lit(C(.800, .560, .255), .85 + .3 * Sculpt.Dice(k, seed + 163))); }
            for (int k = 0; k < 4; k++) Ornaments.Put(m, Shavingcurl, C(-.600 + .05 * Sculpt.Dice(k, seed + 170), .0010, -.060 + .24 * Sculpt.Dice(k, seed + 171) - .16), .8, k * 1.9);
        }
        // where the k-th slab lies beside the track, its flat side down: two below, one on them; the next two are those that fall just now
        public static double[] Slabspot(int k) => C(Rooms.SLABAT[0] + (k == 2 ? .010 : k > 2 ? -.008 : 0), k < 2 ? -.0340 + .0006 : k == 2 ? -.0340 + .0150 : -.0340 + .0290 + .0005 * (k - 3), Rooms.SLABAT[1] + (k == 0 ? -.0360 : k == 1 ? .0360 : k == 2 ? 0 : k == 3 ? -.0170 : .0200));
        // under the left window: the bench, in its long vice the spare blade with its teeth up, an oil can, files in a block
        static void Sawbench(Sculpt m, int seed)
        {
            double u = Rooms.SAWVICE[0], w = Rooms.SAWVICE[2], y = Rooms.SAWVICE[1]; double[] oak = Lit(OAKEN, 1.35); for (int k = 0; k < 2; k++) Beam(m, C(u - .0230 + .0460 * k, .1400, w), C(.0226, .0100, .1600), Lit(HONEYWOOD, 1.05 + .1 * k), seed + k, 3, .35); foreach (int e in new[] { -1, 1 }) { foreach (int s in new[] { -1, 1 }) Beam(m, C(u + s * .0340, .0650, w + e * .1400), C(.0100, .0650, .0100), oak, seed + 3 + e + s * 3, 2, .4); Beam(m, C(u, .0400, w + e * .1400), C(.0300, .0070, .0060), oak, seed + 12, 1, .4); } Beam(m, C(u + .0330, .1230, w), C(.0060, .0070, .1320), oak, seed + 13, 3, .4);
            foreach (int e in new[] { -1, 1 }) { Beam(m, C(u + e * .0085, .1680, w), C(.0060, .0180, .1000), Lit(OAKEN, 1.6), seed + 15 + e, 3, .4); m.Stick(new[] { C(u + .0120, .1700, w + e * .0760), C(u + .0420, .1700, w + e * .0760) }, Even(2, .0044), BURNISH, t => .9, 7); m.Stick(new[] { C(u + .0400, .1500, w + e * .0760), C(u + .0400, .1900, w + e * .0760) }, Even(2, .0026), HONEYWOOD, t => 1.3, 6); }
            const int N = 44; Plate(m, N, 2, (s, t) => C(u, y - .0340 * (1 - t) - ((int)Math.Round(s * N) % 2 == 0 ? .0046 : 0) * t, w - .1250 + .2500 * s), (s, t) => .0009, (s, t, up) => Lit(KEEN, t > .7 ? 1.05 : .8));
            Turn(m, new[,] { { 0, .1500 }, { .0130, .1500 }, { .0135, .1520 }, { .0135, .1640 }, { .0040, .1760 }, { .0020, .1950 }, { 0, .1950 } }, 14, (k, a) => Lit(LAGOON, k > 3 ? 1.9 : 1.5), C(u - .0250, 0, w + .1420)); Beam(m, C(u - .0260, .1580, w - .1380), C(.0120, .0080, .0180), Lit(HONEYWOOD, 1.3), seed + 20, 1, .4); for (int k = 0; k < 3; k++) m.Stick(new[] { C(u - .0260, .1640, w - .1490 + .0110 * k), C(u - .0260, .1900 + .0060 * (k % 2), w - .1490 + .0110 * k) }, new[] { .0024, .0038 }, k == 1 ? ROOMROSE : HONEYWOOD, t => 1.2, 6);
            Crate(m, C(u, .0480, w + .0400), .0320, .0140, .0560, .05, seed + 24, true);
        }
        // the bins at the back wall on the right: a ledge, a rail, pegs between the woods; over each a painted shield: a fir, a birch leaf, an acorn
        static void Sawbins(Sculpt m, int seed)
        {
            double back = -.418; double[] oak = Lit(OAKEN, 1.35); Beam(m, C(.3950, .0080, back + .0560), C(.2760, .0080, .0480), oak, seed, 4, .4); Beam(m, C(.3950, .0200, back + .1060), C(.2760, .0140, .0060), Lit(HONEYWOOD, 1.1), seed + 1, 4, .4); Beam(m, C(.3950, .3050, back + .0300), C(.2760, .0120, .0065), Lit(HONEYWOOD, 1.1), seed + 2, 4, .4);
            for (int k = 0; k < 4; k++) { double u = .1250 + .1800 * k; m.Stick(new[] { C(u, .3050, back + .0200), C(u, .3080, back + .1280) }, new[] { .0072, .0060 }, oak, t => 1.1, 8); Orb(m, C(u, .3080, back + .1300), .0084, .0084, .0084, t => Lit(ROOMROSE, 1.2), 10, 7); Beam(m, C(u, .1560, back + .0340), C(.0080, .1480, .0070), oak, seed + 3 + k, 2, .4); }
            for (int k = 0; k < Rooms.BINS; k++) { int kind = k; Posed(m, C(Rooms.Binat(k), .5420, back + .0300), C(0, 1, 0), C(0, 0, 1), q => Woodshield(q, kind)); }
        }
        static void Woodshield(Sculpt m, int kind)
        {
            Posed(m, C(0, 0, 0), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { 0, -.0040 }, { .0430, -.0040 }, { .0445, 0 }, { .0430, .0030 }, { .0385, .0030 }, { .0370, .0016 }, { .0370, .0016 }, { 0, .0016 } }, 28, (k, w) => k > 5 ? SHEETED : Lit(HONEYWOOD, 1.2))); double z = .0026;
            void Leafy(double[][] edge, double[] c) { int f = m.Count; double cx = 0, cy = 0; foreach (var e in edge) { cx += e[0] / edge.Length; cy += e[1] / edge.Length; } m.Corner(C(cx, cy, z + .0008), C(0, 0, 1), c, 1.1); foreach (var e in edge) m.Corner(C(e[0], e[1], z), C(0, 0, 1), c, .9); for (int k = 0; k < edge.Length; k++) m.Face(f, f + 1 + k, f + 1 + (k + 1) % edge.Length); z += .0004; }
            if (kind == 0) { Leafy(new[] { C(-.0030, -.0270, 0), C(.0030, -.0270, 0), C(.0030, -.0150, 0), C(-.0030, -.0150, 0) }, Lit(OAKEN, 1.2)); foreach (var (y, w, h) in new[] { (-.0170, .0210, .0200), (-.0060, .0165, .0180), (.0050, .0120, .0190) }) Leafy(new[] { C(-w, y, 0), C(w, y, 0), C(0, y + h, 0) }, C(.045, .240, .090)); }
            else if (kind == 1)
            {
                var edge = new double[20][]; for (int k = 0; k < 20; k++) { double a = 2 * Math.PI * k / 20, t = Math.Sin(a), r = k % 2 == 0 ? 1 : .88; edge[k] = C(.0190 * Math.Cos(a) * (1 - .45 * t) * r, .0020 + .0230 * t * (t > 0 ? 1.05 : .8) * r, 0); } Leafy(edge, C(.270, .470, .070)); m.Stick(new[] { C(0, -.0290, z), C(0, -.0100, z), C(0, .0200, z) }, new[] { .0014, .0011, .0005 }, C(.60, .70, .24), t => 1, 5); foreach (int e in new[] { -1, 1 }) for (int k = 0; k < 3; k++) m.Stick(new[] { C(0, -.0100 + .0080 * k, z), C(e * (.0110 - .0022 * k), -.0040 + .0080 * k, z) }, new[] { .0008, .0004 }, C(.60, .70, .24), t => 1, 4);
            }
            else
            {
                Orb(m, C(0, -.0060, z), .0125, .0175, .0060, y => Lit(C(.560, .330, .080), 1 + .25 * y), 14, 9); Orb(m, C(0, .0090, z), .0155, .0085, .0076, y => Lit(OAKEN, 1.2 + .3 * y), 14, 7); m.Stick(new[] { C(0, .0150, z), C(.0020, .0250, z) }, new[] { .0024, .0018 }, OAKEN, t => 1.2, 6);
            }
        }

        // ---- what hangs on the walls: on the right the door; at the back over the logs the long saw for two, axes, over the cat a lantern; on the left tools beside the window
        static void Sawhangings(Sculpt m, Rooms.Plan p, int side)
        {
            p = p.Nearer(.020); int seed = 15500 + side * 30; foreach (var h in p.Holes[side]) { foreach (int e in new[] { 0, 1 }) Wallbeam(m, p, side, h[e] + (e == 0 ? .0040 : -.0040), (h[2] + h[3]) / 2, -.0110, .0220, (h[3] - h[2]) / 2 + .0240, .0230, Lit(HONEYWOOD, 1.25), seed + 20 + e, 3, .35); foreach (int e in new[] { 2, 3 }) Wallbeam(m, p, side, (h[0] + h[1]) / 2, h[e] + (e == 2 ? -.0060 : .0060), -.0105, (h[1] - h[0]) / 2 + .0330, .0160, .0250, Lit(HONEYWOOD, 1.3), seed + 22 + e, 3, .35); } if (side == 0) { Roomdoor(m, p, OAKEN, 0, 0); return; }
            if (side == 3)
            {
                // the two-man saw: a long blade with a belly, a grip at each end
                const int N = 60; double s0 = -.4600, s1 = -.0600, y = .5050; Plate(m, N, 3, (s, t) => { double belly = .0300 + .0130 * Math.Sin(Math.PI * s), tooth = (int)Math.Round(s * N) % 2 == 0 ? .0060 : 0; return Onwall(p, 3, s0 + (s1 - s0) * s, y + .0120 - (belly - tooth) * (1 - t) * 1.0, .0120); }, (s, t) => .0010, (s, t, up) => Lit(KEEN, .72 + .25 * (1 - t))); foreach (double s in new[] { s0, s1 }) m.Stick(new[] { Onwall(p, 3, s, y - .0200, .0120), Onwall(p, 3, s, y + .0200, .0120), Onwall(p, 3, s, y + .0560, .0120) }, new[] { .0070, .0082, .0060 }, HONEYWOOD, t => 1.3, 9);
                foreach (double s in new[] { -.3600, -.1600 }) m.Stick(new[] { Onwall(p, 3, s, y + .0140, 0), Onwall(p, 3, s, y + .0140, .0240) }, Even(2, .0036), WROUGHT, t => 1.6, 6);
                // two axes crossed over it
                foreach (int e in new[] { -1, 1 }) { double c = -.2600, d = .0120 + .0060 * (e + 1); m.Stick(new[] { Onwall(p, 3, c - e * .0560, .5460, d), Onwall(p, 3, c + e * .0420, .6160, d) }, new[] { .0052, .0044 }, HONEYWOOD, t => 1.3, 7); Posed(m, Onwall(p, 3, c + e * .0400, .6150, d), C(e * .098, .070, 0), C(0, 0, 1), q => Plate(q, 5, 4, (s, t) => C(e * (-.0060 - .0330 * s), (.0100 + .0140 * s) * (2 * t - 1) - .0040 * s, 0), (s, t) => .0036 * (1 - .9 * s), (s, t, up) => Lit(BURNISH, .6 + .6 * s))); }
                // the lantern on its bracket between the logs and the boards
                m.Stick(new[] { Onwall(p, 3, .0400, .4600, .002), Onwall(p, 3, .0400, .4760, .034), Onwall(p, 3, .0400, .4660, .060) }, Even(3, .0034), WROUGHT, t => 1.5, 6); var at = Sawlamp(p); m.Stick(new[] { C(at[0], at[1] + .0480, at[2]), C(at[0], .4660, at[2]) }, Even(2, .0016), WROUGHT, t => 1.6, 5); Ornaments.Put(m, q => Forgedlantern(q, true), C(at[0], at[1] + .0480, at[2]), 1);
                return;
            }
            if (side == 1)
            {
                // the bow saw on the right of the window, a hook for the logs on its left
                double s = .2600, y = .3600; m.Stick(new[] { Onwall(p, 1, s - .0680, y - .0300, .0120), Onwall(p, 1, s - .0560, y + .0340, .0120), Onwall(p, 1, s, y + .0560, .0120), Onwall(p, 1, s + .0560, y + .0340, .0120), Onwall(p, 1, s + .0680, y - .0300, .0120) }, Even(5, .0062), Lit(ROOMROSE, 1.2), t => 1, 8); Plate(m, 30, 1, (a, t) => Onwall(p, 1, s - .0680 + .1360 * a, y - .0280 - ((int)Math.Round(a * 30) % 2 == 0 ? .0030 : 0) * (1 - t) - .0080 * (1 - t), .0120), (a, t) => .0008, (a, t, up) => Lit(KEEN, .9)); m.Stick(new[] { Onwall(p, 1, s, y + .0480, 0), Onwall(p, 1, s, y + .0480, .0260) }, Even(2, .0034), WROUGHT, t => 1.6, 6);
                double h = -.2900; m.Stick(new[] { Onwall(p, 1, h, .1500, .0140), Onwall(p, 1, h, .5200, .0140) }, new[] { .0070, .0056 }, HONEYWOOD, t => 1.25, 8); m.Stick(new[] { Onwall(p, 1, h, .1560, .0160), Onwall(p, 1, h + .0200, .1600, .0240), Onwall(p, 1, h + .0340, .1420, .0240), Onwall(p, 1, h + .0300, .1260, .0200) }, new[] { .0056, .0046, .0038, .0016 }, BURNISH, t => .8, 7); m.Stick(new[] { Onwall(p, 1, h, .1520, .0140), Onwall(p, 1, h, .1260, .0140) }, new[] { .0062, .0012 }, BURNISH, t => .8, 8); m.Stick(new[] { Onwall(p, 1, h, .4700, 0), Onwall(p, 1, h, .4700, .0220) }, Even(2, .0034), WROUGHT, t => 1.6, 6); return;
            }
        }
        static double[] Sawlamp(Rooms.Plan p) => C(.0400, .4020, -p.B + .0600);
    }
}
