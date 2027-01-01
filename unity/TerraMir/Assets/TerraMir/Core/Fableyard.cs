// Step U1249: the storytellers' court as those who come there see it (Core/Fablelife): six benches before a stage with two drums. Where the ten seats are, how one gets to each of them and up on the stage past the others, and what was
// added to the place: a painted screen for the figures (Core/Woodcuts) and a step before the stage. In the model's own frame: x to the right, z to the front, from the middle of the building.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Fableyard
    {
        public const string KIND = "songcourt"; public const double DECK = .082, STAGE = .242, SITS = .134, MIDU = -.065, SCREENW = -.112, HALF = .176, TOP = .424, STEPU = -.010;      // the boards, the stage; how high over the boards one sits; the screen: its middle, where it stands, half as wide, how high its edge is; the step
        public static readonly double[] TELLS = { MIDU, -.268 };
        // the benches have two cushions each: those at the aisle first, then those at the sides of the two front rows (flowers stand beside the third)
        public static readonly double[][] SEAT = { new[] { -.245, .120 }, new[] { .225, .120 }, new[] { -.245, .350 }, new[] { .225, .350 }, new[] { -.515, .120 }, new[] { .495, .120 }, new[] { -.245, .580 }, new[] { .225, .580 }, new[] { -.515, .350 }, new[] { .495, .350 } }; public static readonly int SEATS = SEAT.Length;
        // where one comes up on the boards: from the front, from the left, from the right
        public static readonly double[][] GATES = { new[] { -.010, 1.120 }, new[] { -1.120, .235 }, new[] { 1.120, .235 } };
        // the ways over the boards: points and which are joined
        static readonly double[][] P = { GATES[0], GATES[1], GATES[2], new[] { -.010, .800 }, new[] { -.010, .570 }, new[] { -.010, .340 }, new[] { -.010, .100 }, new[] { -.515, .014 }, new[] { -.760, .235 }, new[] { -.515, .235 }, new[] { .760, .235 }, new[] { .495, .014 }, new[] { .495, .235 }, new[] { -.010, .235 }, new[] { -.010, .040 }, new[] { -.010, -.060 }, new[] { .480, -.085 }, new[] { .550, -.200 }, TELLS, new[] { -.120, .014 }, new[] { .100, .014 }, new[] { .545, -.500 }, new[] { .440, -.575 }, new[] { .060, -.540 } };
        static readonly int[,] JOINED = { { 0, 3 }, { 3, 4 }, { 4, 5 }, { 5, 13 }, { 13, 6 }, { 6, 19 }, { 19, 7 }, { 6, 20 }, { 20, 11 }, { 13, 9 }, { 9, 8 }, { 8, 1 }, { 13, 12 }, { 12, 10 }, { 10, 2 }, { 6, 14 }, { 14, 15 }, { 15, 16 }, { 16, 17 }, { 17, 21 }, { 21, 22 }, { 22, 23 }, { 23, 18 } };      // the teller goes round the teal drum: between it and the screen it is too narrow
        const int TELLER = 18; static int Beside(int seat) { var s = SEAT[seat]; int row = s[1] < .2 ? 0 : s[1] < .45 ? 1 : 2; return Math.Abs(s[0]) < .4 ? 6 - row : row == 0 ? s[0] < 0 ? 7 : 11 : s[0] < 0 ? 9 : 12; }
        // the shortest way from a gate to where one sits down (−1: where the teller stands), and how long it is
        public static double[][] Way(int gate, int seat, out double far)
        {
            int n = P.Length, to = seat < 0 ? TELLER : Beside(seat); var d = new double[n]; var from = new int[n]; var done = new bool[n]; for (int k = 0; k < n; k++) { d[k] = 1e9; from[k] = -1; } d[gate] = 0; for (; ; )
            {
                int at = -1; for (int k = 0; k < n; k++) if (!done[k] && d[k] < 1e9 && (at < 0 || d[k] < d[at])) at = k; if (at < 0 || at == to) break; done[at] = true; if (at < 3 && at != gate) continue;      // not down and up again
                for (int k = 0; k < JOINED.GetLength(0); k++) { int a = JOINED[k, 0], b = JOINED[k, 1]; if (a != at && b != at) continue; int q = a == at ? b : a; double l = d[at] + Math.Sqrt((P[a][0] - P[b][0]) * (P[a][0] - P[b][0]) + (P[a][1] - P[b][1]) * (P[a][1] - P[b][1])); if (l < d[q]) { d[q] = l; from[q] = at; } }
            }
            far = d[to]; var L = new List<double[]>(); for (int k = to; k >= 0; k = from[k]) L.Insert(0, P[k]); return L.ToArray();
        }
        static double Soft(double a, double b, double v) { double k = Math.Max(0, Math.Min(1, (v - a) / (b - a))); return k * k * (3 - 2 * k); }
        // how high the floor is there
        public static double Lift(double u, double v)
        {
            double au = Math.Abs(u), deck = DECK * (1 - Soft(.84, 1.0, Math.Max(au, Math.Abs(v)))); if (au > .66 || v < -.64) return deck; if (v <= -.045) return STAGE; double off = Math.Abs(u - STEPU); if (v < -.030 && off > .085) return STAGE; return deck + (STAGE - deck) * (.5 * (1 - Soft(.045, .085, v)) + .5 * (1 - Soft(-.050, -.018, v))) * (1 - Soft(.080, .125, off));
        }
        // where a seated one looks: over the screen
        public static double Facing(int seat) => Math.Atan2(MIDU - SEAT[seat][0], SCREENW - .06 - SEAT[seat][1]);
    }

    public static partial class Herds
    {
        // on the stage of the court: the screen the figures play over, on two feet, and a step before the stage
        public static void Fablescreen(Sculpt m)
        {
            // the whole court is set up so much higher when it is built (Festivities.Rise)
            double up = Festivities.Rise("bld_" + Fableyard.KIND); Fableboard(m, Fableyard.MIDU, Fableyard.STAGE - up, Fableyard.SCREENW); Beam(m, C(Fableyard.STEPU, Fableyard.DECK - up + .0390, .0060), C(.0720, .0390, .0340), Lit(HONEYWOOD, .78), 1255, 1, .3); Beam(m, C(Fableyard.STEPU, Fableyard.DECK - up + .0800, .0080), C(.0760, .0060, .0380), Lit(HONEYWOOD, 1.10), 1256, 1, .3);
        }
        // for «Занятия» and «Что нового»: the screen on a stage of planks, with the fox, the owl and the whale over it
        static void Toytale(Sculpt m)
        {
            Toyplanks(m, 6); Ornaments.Put(m, q => { Fableboard(q, 0, 0, 0); foreach (var (kind, x, y, z, turn) in new[] { (CUT_FOX, -.100, .000, 1, .05), (CUT_MOON, .012, .074, 3, 0), (CUT_WHALE, .092, .004, 2, -.06) }) Posed(q, C(x, Fableyard.TOP - Fableyard.STAGE - .010 + y, -.016 - Playlet.DEEP * z), C(Math.Sin(-turn), Math.Cos(turn), 0), C(0, 0, 1), g => Woodcut(g, kind)); }, C(0, .002, .080), 2.30, .22);
        }
        static void Fableboard(Sculpt m, double U, double Y0, double W)
        {
            const double TALL = Fableyard.TOP - Fableyard.STAGE; double high = TALL / CUTSIZE, a = Fableyard.HALF / CUTSIZE;
            Posed(m, C(U, Y0, W), C(0, 1, 0), C(0, 0, 1), q =>
            {
                // the local y is up, z to the front: as a figure's
                var f = new Fret(q); var edge = new List<double> { -a, 0, -a, 0, -a, high - 12, -a, high - 12 }; for (int k = 0; k < 6; k++) { double x0 = -a + 2 * a * k / 6, w = a / 6; edge.AddRange(new[] { x0 + w * .35, high - 2, x0 + w, high, x0 + w * 1.65, high - 2, x0 + 2 * w, high - 12, x0 + 2 * w, high - 12 }); } edge.AddRange(new[] { a, 0, a, 0 }); f.Sawn(C(.035, .190, .260), 2.0, edge.ToArray());
                // a night over the sea: the moon, stars, a ship, and the book all of it comes from
                f.Oval(C(.050, .250, .330), 0, 62, a * .80, 52, 0, 28); foreach (int e in new[] { -1, 1 }) { f.Coat(CutTeal(), e * (a - 6), 5, e * (a - 6), 5, e * (a - 6), 36, e * (a - 24), 46, e * (a - 44), 36, e * (a - 62), 40, e * (a - 84), 28, e * (a - 104), 30, e * 22, 16, e * 22, 5, e * 22, 5); f.Stroke(C(.480, .740, .700), 3.4, e * (a - 14), 30, e * (a - 26), 37, e * (a - 42), 29).Stroke(C(.480, .740, .700), 3.0, e * (a - 50), 32, e * (a - 64), 34, e * (a - 78), 22).Stroke(C(.240, .540, .560), 2.6, e * (a - 20), 16, e * (a - 46), 18, e * (a - 74), 10); }
                f.Coat(C(.960, .770, .320), -74, 118, -74, 118, -90, 114, -100, 100, -98, 84, -84, 75, -84, 75, -72, 78, -72, 78, -82, 88, -84, 100, -80, 110); foreach (var s in new[] { C(-46, 108, 5), C(-112, 62, 4), C(-58, 72, 3.4), C(30, 112, 5.4), C(112, 112, 4), C(52, 86, 3.4), C(-14, 118, 3.2), C(116, 74, 3.2) }) { var p = new double[32]; for (int k = 0; k < 8; k++) { double w = Math.PI / 2 + Math.PI * k / 4, r = k % 2 == 0 ? s[2] * 1.5 : s[2] * .5; p[k * 4] = p[k * 4 + 2] = s[0] + r * Math.Cos(w); p[k * 4 + 1] = p[k * 4 + 3] = s[1] + r * Math.Sin(w); } f.Coat(C(1.000, .880, .520), p); }
                f.Coat(C(.620, .100, .050), 64, 48, 64, 48, 116, 48, 116, 48, 106, 34, 74, 34).Coat(CutCream(), 88, 52, 88, 52, 88, 96, 88, 96, 110, 66, 112, 52, 112, 52).Coat(CutGold(), 84, 54, 84, 54, 84, 86, 84, 86, 68, 54, 68, 54).Stroke(CutBrown(), 2.6, 86, 48, 86, 70, 86, 99);
                f.Coat(C(.500, .075, .050), -50, 12, -50, 12, -50, 46, -50, 46, 50, 46, 50, 46, 50, 12, 50, 12, 0, 6); foreach (int e in new[] { -1, 1 }) { f.Coat(CutWhite(), e * 1, 13, e * 1, 13, e * 1, 50, e * 1, 50, e * 14, 56, e * 32, 54, e * 46, 50, e * 46, 50, e * 46, 16, e * 46, 16, e * 24, 18); for (int k = 0; k < 4; k++) f.Stroke(C(.480, .360, .240), 1.5, e * 8, 47 - k * 7.5, e * 24, 48 - k * 7.5, e * 40, 45 - k * 7.5); } f.Stroke(CutGold(), 3, 0, 52, 0, 30, 0, 8);
                f.Stroke(CutGold(), 3, -a + 5, 3, -a + 5, high - 16).Stroke(CutGold(), 3, a - 5, 3, a - 5, high - 16);
            });
            foreach (int e in new[] { -1, 1 })
            {
                double x = U + e * (Fableyard.HALF - .012); Beam(m, C(x, Y0 + .0600, W - .0130), C(.0060, .0600, .0060), Lit(HONEYWOOD, .95), 1249 + e, 1, .2); Beam(m, C(x, Y0 + .0055, W - .0330), C(.0070, .0055, .0330), Lit(HONEYWOOD, .80), 1252 + e, 2, .2);
                Turn(m, new[,] { { 0, 0 }, { .0090, .0010 }, { .0110, .0070 }, { .0100, .0140 }, { .0060, .0190 }, { 0, .0205 } }, 12, (k, w) => Lit(COINGOLD, 1.05), C(U + e * (Fableyard.HALF - .004), Y0 + TALL - .0120, W - .0060));
            }
        }
    }
}
