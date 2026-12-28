// Step U1023: where the children play. The sandbox was a flat plate with two boxes and a ball on it, now it is raked and trodden sand with a castle in the middle, where all three of them look, a bucket, a
// spade in the heap, sand cakes and a ball; the slide was a red board, now it is a trough with rims, handrails at its ladder and a striped roof over its top; and the plainest thing in the village, the
// bench, has slats, a bent back and iron sides. Core/Ornaments calls them and takes the page's boards away (`Goes`). In the models' own space, y up, z toward the front. The children's own ways
// (Core/Kids: SAND, the slide) stay what they were, so what they touch keeps its place; what the player can paint anew keeps to the hue that Core/Dyes knows.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] SEASAND = { .870, .690, .350 }, WETSAND = { .720, .520, .230 }, PLAYRED = { .750, .090, .050 }, WROUGHTIRON = { .050, .048, .054 }, PLAYBLUE = { .080, .240, .560 };

        // ---- the sandbox
        // how high the sand lies there: raked and trodden, a heap in one corner, a ditch round the castle
        public static double SandAt(double x, double z)
        {
            double r = Math.Sqrt(x * x + z * z), heap = .078 * Math.Exp(-((x - .185) * (x - .185) + (z + .185) * (z + .185)) / .0072), y = .0600 + .0040 * Math.Sin(x * 21 + 2 * Math.Sin(z * 9)) * Math.Sin(z * 17 + 1) + .0050 * Math.Sin(x * 7 + 1) * Math.Sin(z * 6 + 2);
            foreach (var (a, b) in new[] { (-.15, -.12), (.16, .04), (-.04, .19) }) { double d = (x - a) * (x - a) + (z - b) * (z - b); y -= .0100 * Math.Exp(-d / .0022) - .0045 * Math.Exp(-Math.Pow(Math.Sqrt(d) - .075, 2) / .0004); }      // where the three of them sit
            y -= .0130 * Math.Exp(-(r - .100) * (r - .100) / .00022); if (r < .100) y += (.0660 - y) * Math.Min(1, (.100 - r) / .020); return y + heap;
        }
        internal static void Sandbox(Sculpt m)
        {
            const double S = .3080; const int N = 34; int from = m.Count, first = m.Tri.Count;
            for (int i = 0; i <= N; i++) for (int j = 0; j <= N; j++) { double x = -S + 2 * S * i / N, z = -S + 2 * S * j / N, y = SandAt(x, z), hollow = (SandAt(x + .02, z) + SandAt(x - .02, z) + SandAt(x, z + .02) + SandAt(x, z - .02)) / 4 - y; m.Corner(C(x, y, z), C(0, 1, 0), SEASAND, .98 - Math.Max(-.12, Math.Min(.30, hollow * 34)) + .05 * (Sculpt.Dice(i, j) - .5)); }
            for (int i = 0; i < N; i++) for (int j = 0; j < N; j++) { int e = from + i * (N + 1) + j; m.Face(e, e + 1, e + N + 1); m.Face(e + 1, e + N + 2, e + N + 1); } m.Light(from, first);
            // a seat in each corner of its frame
            foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 })
            {
                double[][] rim = { C(a * .3660, 0, b * .3660), C(a * .1950, 0, b * .3660), C(a * .1950, 0, b * .3420), C(a * .3420, 0, b * .1950), C(a * .3660, 0, b * .1950) }; var c = a * b > 0 ? LAGOON : TRIM; double[] At(int k, double y) => C(rim[k][0], y, rim[k][2]);
                Inlay(m, C(0, 1, 0), c, 1.02, At(0, .1060), At(1, .1060), At(2, .1060), At(3, .1060), At(4, .1060)); for (int k = 0; k < 5; k++) { int q = (k + 1) % 5; double dx = rim[q][0] - rim[k][0], dz = rim[q][2] - rim[k][2]; var n = C(dz, 0, -dx); if (n[0] * (rim[k][0] - a * .30) + n[2] * (rim[k][2] - b * .30) < 0) n = C(-dz, 0, dx); int f = m.Corner(At(k, .1060), n, c, .82); m.Corner(At(q, .1060), n, c, .82); m.Corner(At(k, .0900), n, c, .70); m.Corner(At(q, .0900), n, c, .70); m.Face(f, f + 1, f + 2); m.Face(f + 1, f + 3, f + 2); }
            }
            Castle(m);
            // the bucket, full to its rim, its handle laid over
            const double BX = -.2150, BZ = .0850; double by = SandAt(BX, BZ) - .0060;
            Ornaments.Put(m, q => { Turn(q, new[,] { { 0, .0010 }, { .0270, .0010 }, { .0290, .0030 }, { .0365, .0580 }, { .0365, .0580 }, { .0395, .0600 }, { .0395, .0640 }, { .0365, .0650 }, { .0345, .0600 } }, 18, (k, w) => Lit(PLAYRED, k > 4 ? 1.12 : .84 + .30 * Math.Max(0, Math.Cos(w - 1.05)))); Turn(q, new[,] { { .0350, .0600 }, { .0250, .0680 }, { 0, .0730 } }, 14, (k, w) => Lit(SEASAND, .90 + .05 * k)); Turn(q, new[,] { { .0318, .0250 }, { .0326, .0252 }, { .0344, .0380 }, { .0336, .0382 } }, 18, (k, w) => TRIM); var at = new List<double[]>(); for (int k = 0; k <= 10; k++) { double w = Math.PI * k / 10; at.Add(C(Math.Cos(w) * .0400, .0600 + Math.Sin(w) * .0150, Math.Sin(w) * .0400)); } q.Stick(at, Even(11, .0022), TRIM, t => 1, 5); }, C(BX, by, BZ), 1.10, .6);
            // the spade stands in the heap
            Posed(m, C(.1850, SandAt(.185, -.185) - .0060, -.1850), C(-.20, 1, .28), C(.4, 0, 1), q =>
            {
                q.Stick(new[] { C(0, .0100, 0), C(0, .1000, 0) }, Even(2, .0055), SEAT, t => 1.2, 7); q.Stick(new[] { C(-.0190, .1010, 0), C(0, .1030, 0), C(.0190, .1010, 0) }, new[] { .0055, .0062, .0055 }, PLAYBLUE, t => 1.1, 7);
                Plate(q, 6, 6, (s, t) => { double w = .0240 * (t < .7 ? 1 : Math.Cos((t - .7) / .3 * 1.25)); return C((s * 2 - 1) * w, .0220 - t * .0560, .0045 * (s * 2 - 1) * (s * 2 - 1)); }, (s, t) => .0018, (s, t, up) => PLAYBLUE);
            });
            // sand cakes and the mould they came out of
            foreach (var (x, z, w) in new[] { (.0750, .2250, 0.0), (.1350, .2150, .4) }) Ornaments.Put(m, q => Turn(q, new[,] { { .0270, -.0040 }, { .0250, .0060 }, { .0205, .0220 }, { .0190, .0245 }, { .0070, .0260 }, { 0, .0260 } }, 24, (k, a) => Lit(WETSAND, .92 + .05 * k + .12 * Math.Cos(8 * a)), (k, a) => k < 4 ? 1 + .085 * Math.Cos(8 * a) : 1), C(x, SandAt(x, z), z), 1, w);
            Posed(m, C(.2050, SandAt(.205, .195) + .0150, .1950), C(.55, .80, .1), null, q => Turn(q, new[,] { { .0225, -.0150 }, { .0290, .0110 }, { .0310, .0110 }, { .0310, .0130 }, { .0265, .0130 }, { .0205, -.0120 }, { 0, -.0120 } }, 24, (k, a) => Lit(LAGOON, k < 2 ? .95 : k < 5 ? 1.25 : .62), (k, a) => k < 6 ? 1 + .085 * Math.Cos(8 * a) : 1));
            // a ball
            const double PX = -.2300, PZ = -.2250; Posed(m, C(PX, SandAt(PX, PZ) + .0330, PZ), C(.5, .8, .3), null, q => { var row = new double[11, 2]; for (int k = 0; k <= 10; k++) { double a = Math.PI * k / 10; row[k, 0] = .0380 * Math.Sin(a); row[k, 1] = -.0380 * Math.Cos(a); } foreach (int part in new[] { 0, 1, 2, 3, 4, 5 }) Gore(q, .0380, part, part % 2 == 0 ? TRIM : part == 1 ? PLAYRED : part == 3 ? LAGOON : GILDING); foreach (int s in new[] { -1, 1 }) Disc(q, C(0, s * .0366, 0), C(0, s, 0), .0085, TRIM); });
        }
        // one of the six strips of a ball
        static void Gore(Sculpt m, double r, int part, double[] c)
        {
            const int U = 10, V = 4; int from = m.Count; for (int u = 0; u <= U; u++) for (int v = 0; v <= V; v++) { double a = Math.PI * u / U, w = Math.PI / 3 * (part + (double)v / V); var d = C(Math.Sin(a) * Math.Cos(w), Math.Cos(a), Math.Sin(a) * Math.Sin(w)); m.Corner(C(d[0] * r, d[1] * r, d[2] * r), d, c, .96 + .06 * d[1]); }
            for (int u = 0; u < U; u++) for (int v = 0; v < V; v++) { int e = from + u * (V + 1) + v; m.Face(e, e + 1, e + V + 1); m.Face(e + 1, e + V + 2, e + V + 1); }
        }
        // a castle of wet sand: a keep and four towers with teeth, walls between them, a gate, a flag
        static void Castle(Sculpt m)
        {
            const double Y = .0640; void Tower(double x, double z, double r, double h, int teeth)
            {
                Ornaments.Put(m, q => Turn(q, new[,] { { r * 1.22, -.0060 }, { r * 1.05, .0060 }, { r * .94, h * .80 }, { r * 1.14, h * .86 }, { r * 1.14, h }, { r * 1.14, h }, { r * .82, h }, { r * .82, h - .0060 }, { 0, h - .0060 } }, 14, (k, w) => Lit(WETSAND, k < 2 ? .84 : k < 6 ? 1.04 : .80)), C(x, Y, z), 1);
                for (int k = 0; k < teeth; k++) { double w = 2 * Math.PI * k / teeth + .3, e = r * .98; Beam(m, C(x + Math.Cos(w) * e, Y + h + .0030, z + Math.Sin(w) * e), C(r * .20, .0050, r * .20), Lit(WETSAND, .96), k, 1, .4); }
            }
            const double T = .0510; Tower(0, -.0060, .0270, .0960, 7); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Tower(a * T, b * T, .0165, .0560, 5);
            foreach (int a in new[] { -1, 1 }) { Beam(m, C(0, Y + .0150, a * T), C(T - .0120, .0190, .0070), WETSAND, 3 + a, 1, .5); Beam(m, C(a * T, Y + .0150, 0), C(.0070, .0190, T - .0120), WETSAND, 7 + a, 1, .5); for (int k = -1; k <= 1; k++) { Beam(m, C(k * .0220, Y + .0370, a * T), C(.0060, .0045, .0062), Lit(WETSAND, 1.02), k, 1, .4); Beam(m, C(a * T, Y + .0370, k * .0220), C(.0062, .0045, .0060), Lit(WETSAND, 1.02), k, 1, .4); } }
            var gate = new double[9][]; for (int k = 0; k < 9; k++) { double w = Math.PI * (k - 1) / 6; gate[k] = k == 0 ? C(.0110, Y + .0010, T + .0078) : k == 8 ? C(-.0110, Y + .0010, T + .0078) : C(Math.Cos(w) * .0110, Y + .0140 + Math.Sin(w) * .0100, T + .0078); } Inlay(m, C(0, 0, 1), C(.17, .095, .035), 1, gate);
            foreach (var (x, y, z) in new[] { (.0110, .0560, .0212), (-.0110, .0560, .0212), (0, .0760, .0200) }) Disc(m, C(x, Y + y, z), C(x * 12, 0, 1), .0040, C(.20, .115, .045));
            m.Stick(new[] { C(0, Y + .0850, -.0060), C(0, Y + .1550, -.0060) }, Even(2, .0020), SEAT, t => 1.2, 5); Plate(m, 8, 3, (s, t) => C(.0010 + .0400 * s, Y + .1530 - .0230 * t * (1 - s * .92) - .0115 * s, -.0060 + .0040 * Math.Sin(s * 5)), (s, t) => .0010, (s, t, up) => LAGOON);
        }

        // ---- the slide
        // the middle of its trough at z: the children slide down the page's straight way; the last bit is level
        public static double ChuteAt(double z) { const double DOWN = .8640, TURN = .3800, LEVEL = .0400; double y = .5560 - (z + .1700) * DOWN, last = .5560 - (TURN + .1700) * DOWN - LEVEL; return z < TURN ? y : LEVEL + last * Math.Exp(-(z - TURN) * DOWN / last); }
        internal static void Chute(Sculpt m)
        {
            const double Z0 = -.1850, Z1 = .4850, W = .1080, SIDE = .0520; const int U = 26, V = 12;
            // the trough: its floor level across, its sides bent up; two skins and a rim along each edge
            double[] At(double s, double t) { double x = t * 2 - 1, z = Z0 + (Z1 - Z0) * s, e = Math.Max(0, (Math.Abs(x) - .62) / .38); return C(Math.Sign(x) * W * Math.Min(1, Math.Abs(x) / .62 * .84 + .16 * Math.Sin(e * Math.PI / 2) * (Math.Abs(x) > .62 ? 1 : 0)), ChuteAt(z) + SIDE * (1 - Math.Cos(e * Math.PI / 2)), z); }
            Plate(m, U, V, At, (s, t) => .0042, (s, t, up) => Lit(PLAYRED, Math.Abs(t - .5) < .28 ? 1.10 : .92));
            foreach (int side in new[] { 0, 1 }) { var at = new List<double[]>(); for (int k = 0; k <= U; k++) at.Add(At((double)k / U, side)); m.Stick(at, Even(at.Count, .0100), TRIM, t => .98, 7); }
            // what holds its middle
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(s * .1180, .0120, .1500), C(s * .0980, ChuteAt(.15) - .0060, .1300) }, new[] { .0135, .0120 }, SEAT, t => .74, 7); m.Stick(new[] { C(-.1100, .1300, .1420), C(.1100, .1300, .1420) }, Even(2, .0090), SEAT, t => .80, 6);
            // handrails at the ladder
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(s * .1420, .1600, -.3900), C(s * .1460, .3200, -.4060), C(s * .1460, .5400, -.4080), C(s * .1440, .6700, -.4020), C(s * .1380, .7250, -.3740), C(s * .1330, .7200, -.3500) }, Even(6, .0082), LAGOON, t => 1.05, 7);
            // a striped roof on four posts over the place where they sit down
            const double MID = -.2700, EDGE = .9500, HALF = .1900; foreach (int a in new[] { -1, 1 }) foreach (double z in new[] { -.3560, -.1840 }) m.Stick(new[] { C(a * .1300, .5700, z), C(a * .1300, .9700, z) }, Even(2, .0095), SEAT, t => .92, 7);
            for (int side = 0; side < 4; side++)
            {
                double a = side * Math.PI / 2, co = Math.Cos(a), si = Math.Sin(a); double[] On(double s, double t, double drop) { double w = HALF * (1 - t); return C(co * w - si * s * w, EDGE + .1550 * (.72 * t + .28 * t * t) + .0100 * (1 - s * s) * Math.Sin(Math.PI * Math.Min(1, t * 1.6)) * -1 - drop, MID + si * w + co * s * w); }
                for (int k = 0; k < 6; k++) { int stripe = k; Plate(m, 4, 6, (s, t) => On(-1 + 2 * (stripe + s) / 6, t * .985, 0), (s, t) => .0024, (s, t, up) => Lit(stripe % 2 == 0 ? LAGOON : TRIM, (up > 0 ? 1.0 : .72) * (.94 + .08 * t))); Plate(m, 6, 3, (s, t) => On(-1 + 2 * (stripe + s) / 6, 0, .0020 + t * .0360 * (.55 + .45 * Math.Sin(Math.PI * s))), (s, t) => .0022, (s, t, up) => Lit(stripe % 2 == 0 ? LAGOON : TRIM, .92)); }
            }
            Orb(m, C(0, EDGE + .1640, MID), .0190, .0190, .0190, y => Lit(GILDING, .9 + .2 * y), 12, 8);
        }

        // ---- the bench
        internal static void VillageBench(Sculpt m)
        {
            double[] seat = C(.460, .250, .110), back = C(.400, .212, .088); for (int k = 0; k < 4; k++) { double z = -.0750 + .0530 * k; Beam(m, C(0, .2120 + (k == 3 ? -.0050 : k == 1 ? -.0030 : 0), z), C(.3000, .0105, .0225), seat, 3 + k * 5, 2, .45); }
            double Z(double y) => -.0960 - (y - .240) * .19; foreach (double y in new[] { .2830, .3380 }) Posed(m, C(0, y, Z(y)), C(0, 1, -.19), C(0, .19, 1), q => Beam(q, C(0, 0, 0), C(.3000, .0205, .0095), back, 21 + (int)(y * 100), 2, .45));
            // the upper board is bent, a heart in its middle on either side
            int bent = m.Count; Plate(m, 20, 5, (s, t) => { double x = s * 2 - 1, y = .3710 + t * (.0420 + .0420 * Math.Cos(x * Math.PI / 2)); return C(x * .3000, y, Z(y)); }, (s, t) => .0095, (s, t, up) => Lit(back, .98 + .12 * t + .06 * Math.Sin(s * 31 + t * 9))); Planks.Board(m, bent, C(1, 0, 0), C(0, 1, 0), C(0, .4100, 0), 5);
            foreach (int e in new[] { -1, 1 }) Posed(m, C(0, .4080, Z(.4080) + e * .0100), C(0, .19 * e, e), C(0, -1, .19), q => { var rim = new double[22][]; for (int k = 0; k < 22; k++) { double w = 2 * Math.PI * k / 22, r = .00148; rim[k] = C(16 * Math.Pow(Math.Sin(w), 3) * r, 0, -(13 * Math.Cos(w) - 5 * Math.Cos(2 * w) - 2 * Math.Cos(3 * w) - Math.Cos(4 * w)) * r); } Inlay(q, C(0, 1, 0), TRIM, 1, rim); });
            foreach (int s in new[] { -1, 1 })
            {
                double x = s * .2560; double[] P(double z, double y) => C(x, y, z); void Iron(double r, params double[][] at) => m.Stick(at, Even(at.Length, r), WROUGHTIRON, t => 1.7, 7);
                Iron(.0100, P(-.1550, .0080), P(-.1420, .0300), P(-.1120, .1000), P(-.1000, .2000), P(-.1080, .2900), P(-.1240, .3800), P(-.1330, .4180));                                     // the leg behind, on up into the back
                Iron(.0100, P(.1330, .0080), P(.1230, .0300), P(.0920, .0900), P(.0980, .1600), P(.1180, .2050), P(.1200, .2500), P(.1080, .3000), P(.0860, .3240));                      // the one before, on up to the arm
                Iron(.0088, P(-.1120, .3180), P(-.0600, .3320), P(.0100, .3340), P(.0700, .3320), P(.1180, .3180), P(.1330, .2920), P(.1220, .2700), P(.1010, .2760), P(.1000, .2920));     // the arm and its curl
                Iron(.0080, P(-.1020, .1960), P(0, .1960), P(.1060, .1960)); var ring = new double[13][]; for (int k = 0; k < 13; k++) { double w = 2 * Math.PI * k / 12; ring[k] = P(Math.Sin(w) * .0420, .1480 + Math.Cos(w) * .0420); } Iron(.0062, ring); foreach (double z in new[] { -.1550, .1330 }) Ornaments.Put(m, q => Turn(q, new[,] { { .0190, 0 }, { .0190, .0060 }, { .0110, .0130 }, { 0, .0140 } }, 10, (k, w) => Lit(WROUGHTIRON, 1.5)), C(x, 0, z), 1);
            }
        }
    }
}
