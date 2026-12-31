// Step U1228: the tea house by the strait as those who come there see it (Core/Tealife): where its tables and stools stand on the deck, how one gets to each of them past the others, where the samovar
// is and from where the tea is served. All in the model's own frame (u to the right, w to the front, y from the ground), as the page's model has them: its boards and its counter are turned a little in it (LEAN). Then what is carried about: the tray, the
// saucer with its ring roll, the cup.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Teahouse
    {
        public const string KIND = "teahouse"; public const int TABLES = 3, SEATS = 5;
        public const double DECK = .110, TOP = .310, STOOL = .125, EDGE = 1.02, TOPR = .1215, LEAN = .0900, HALFU = .743, HALFW = .708;      // the boards, the table's top; how high over the boards one sits; where the steps meet the ground; how wide a table is from its middle; how far the house is turned; half the boards along and across
        public static readonly double[][] TABLE = { new[] { .352, .361 }, new[] { .427, -.272 }, new[] { -.472, .470 } };
        // the stool on the left in the corner stands too near to the tub of flowers: nobody sits there
        public static readonly double[][] SEAT = { new[] { .207, .348 }, new[] { .495, .374 }, new[] { .283, -.285 }, new[] { .571, -.259 }, new[] { -.328, .482 } };
        static readonly int[] OF = { 0, 0, 1, 1, 2 };
        public static int TableOf(int seat) => OF[seat];
        // how one comes onto the boards: up the steps in front, or where they end at a ledge or a wall over the edge on the right or on the left; each from the ground to the first place on the deck
        public static readonly double[][][] GATES = { new[] { new[] { .005, 1.120 }, new[] { .005, .700 } }, new[] { new[] { 1.120, .600 }, new[] { .655, .560 } }, new[] { new[] { -1.120, .570 }, new[] { -.715, .600 } } };
        public static readonly double[] URN = { -.026, .347, .165 }, URNAT = Raw(URN[0], URN[1], URN[2]), TAP = Raw(URN[0], URN[1] + .004, URN[2] + .0925), COUNTER = { -.062, .398 };   // the samovar as it stands on the straight counter, and in the frame of the model; a cup under its tap; where one stands before it
        public static readonly double[] TRAYAT = Raw(-.205, .3525, .198);                             // where the tray lies on the counter
        // from the straight frame, in which the counter is drawn (Core/Workplaces), into that of the model
        public static double[] Raw(double x, double y, double z) { double c = Math.Cos(LEAN), s = Math.Sin(LEAN); return new[] { x * c - z * s, y, x * s + z * c }; }
        // from there to a stool, the last point is the one from which they sit down
        static readonly double[][][] WAYS =
        {
            new[] { new[] { .090, .585 }, new[] { .185, .490 } }, new[] { new[] { .300, .640 }, new[] { .585, .560 }, new[] { .610, .440 } },
            new[] { new[] { .300, .640 }, new[] { .650, .530 }, new[] { .675, .080 }, new[] { .340, -.030 }, new[] { .290, -.150 } }, new[] { new[] { .300, .640 }, new[] { .650, .530 }, new[] { .690, .040 }, new[] { .660, -.150 } },
            new[] { new[] { -.110, .640 }, new[] { -.262, .612 } }
        };
        // from the ground to a stool, and to the counter
        public static double[][] Way(int seat, int gate) { var L = new List<double[]>(GATES[gate]); if (gate == 2) L.AddRange(ALONG); for (int k = gate == 1 && (seat is 1 or 2 or 3) || gate == 2 && seat == 4 ? 1 : 0; k < WAYS[seat].Length; k++) L.Add(WAYS[seat][k]); return L.ToArray(); }
        public static double[][] Inward(int gate) { var L = new List<double[]>(GATES[gate]); if (gate == 2) L.AddRange(ALONG); L.Add(new[] { .020, .560 }); L.Add(COUNTER); return L.ToArray(); }
        static readonly double[][] ALONG = { new[] { -.472, .638 }, new[] { -.340, .636 } };
        // from the counter to the place before a table where the tea is served; one looks at the middle of the table there
        static readonly double[][][] ROUNDS =
        {
            new[] { new[] { .030, .590 }, new[] { .352, .580 } }, new[] { new[] { .030, .590 }, new[] { .300, .640 }, new[] { .650, .530 }, new[] { .675, .080 }, new[] { .427, -.055 } }, new[] { new[] { -.100, .640 }, new[] { -.375, .642 } }
        };
        public static double[][] Round(int table) => ROUNDS[table];
        // where a cup stands: before the one who sits there, to the front of the table, so that the pot at its back stays free
        public static double[] Place(int seat) { var t = TABLE[OF[seat]]; var s = SEAT[seat]; double du = s[0] - t[0], dw = s[1] - t[1], d = TerraMath.JsHypot(du, dw); return new[] { t[0] + du / d * .070, TOP + .0030, t[1] + dw / d * .070 + .028 }; }
        public static double Facing(int seat) { var t = TABLE[OF[seat]]; var s = SEAT[seat]; return Math.Atan2(t[0] - s[0], t[1] - s[1]); }
        // which hand is nearer to the cup: 1 the left one
        public static int Handed(int seat) { var p = Place(seat); var s = SEAT[seat]; double r = Facing(seat), u = p[0] - s[0], w = p[2] - s[1]; return u * Math.Cos(r) - w * Math.Sin(r) > 0 ? 1 : -1; }
        // the glass of its lamps, which shines in the evening
        public static bool Lit(double r, double g, double b) => Math.Abs(r - .939) < .004 && Math.Abs(g - .624) < .004 && Math.Abs(b - .191) < .004;
        // which way one looks who serves at a table, or fills the cups
        public static double Serves(int table) { var way = ROUNDS[table]; var at = way[way.Length - 1]; return Math.Atan2(TABLE[table][0] - at[0], TABLE[table][1] - at[1]); }
        public const double FILLS = Math.PI - LEAN;
        // how high the ground, the steps and the boards are; over their edge it is one step down
        public static double Lift(double u, double w)
        {
            double c = Math.Cos(LEAN), s = Math.Sin(LEAN), over = Math.Max(Math.Abs(u * c + w * s) - HALFU, Math.Abs(w * c - u * s) - HALFW); if (over <= 0) return DECK; if (Math.Abs(u) < .22 && w > 0) return w >= EDGE ? 0 : w > .93 ? .029 * (EDGE - w) / .09 : w > .84 ? .029 + .064 * (.93 - w) / .09 : w > .76 ? .093 + (DECK - .093) * (.84 - w) / .08 : DECK;
            return over > .10 ? 0 : DECK * (1 - over / .10);
        }
    }

    public static partial class Herds
    {
        // a round wooden tray with a rim and two ears, its boards at y 0
        static void Teatray(Sculpt m)
        {
            Turn(m, new[,] { { 0, -.0055 }, { .0780, -.0055 }, { .0830, -.0030 }, { .0850, .0060 }, { .0850, .0095 }, { .0810, .0095 }, { .0795, .0030 }, { .0780, 0 }, { .0780, 0 }, { .0520, 0 }, { .0520, 0 }, { .0480, .0003 }, { .0480, .0003 }, { 0, .0003 } }, 28, (k, w) => k is > 1 and < 8 ? Lit(CORALINK, 1.05) : k is 10 or 11 ? Lit(GILDING, 1.1) : Lit(HONEYWOOD, .92 + .10 * Math.Sin(w * 2)));
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(s * .0820, .0050, -.0220), C(s * .0980, .0110, -.0170), C(s * .1010, .0120, 0), C(s * .0980, .0110, .0170), C(s * .0820, .0050, .0220) }, Even(5, .0036), GILDING, t => 1, 7);
        }
        // a saucer; what lies on it is drawn by itself
        static void Teasaucer(Sculpt m) => Turn(m, new[,] { { 0, .0002 }, { .0180, .0002 }, { .0200, .0018 }, { .0350, .0052 }, { .0390, .0076 }, { .0360, .0078 }, { .0190, .0034 }, { 0, .0032 } }, 22, (k, w) => k is 4 or 5 ? Lit(LAGOON, 1.6) : CHINA);
        static void Tearoll(Sculpt m) => Posed(m, C(0, .0072, 0), C(0, 1, 0), C(0, 0, 1), q => Rollring(q, 3));
        // on each table at the back: a little lantern with a candle in it
        internal static void Tablelamp(Sculpt m, double x, double y, double z)
        {
            var o = C(x, y, z); Turn(m, new[,] { { 0, 0 }, { .0170, 0 }, { .0170, .0040 }, { .0140, .0060 }, { 0, .0060 } }, 10, (k, w) => WROUGHT, o); Turn(m, new[,] { { .0120, .0055 }, { .0135, .0120 }, { .0135, .0330 }, { .0110, .0390 } }, 10, (k, w) => LAMPGLASS, o);
            Turn(m, new[,] { { .0170, .0385 }, { .0170, .0385 }, { .0120, .0450 }, { .0050, .0500 }, { .0040, .0540 }, { 0, .0545 } }, 10, (k, w) => WROUGHT, o); Turn(m, new[,] { { 0, .0384 }, { .0170, .0384 } }, 10, (k, w) => WROUGHT, o); m.Stick(new[] { C(x - .0070, y + .0520, z), C(x, y + .0640, z), C(x + .0070, y + .0520, z) }, Even(3, .0016), WROUGHT, t => 1, 5);
        }
        // a cord with little lamps along the edge of the awning, from post to post
        internal static void Fairylights(Sculpt m)
        {
            double[] a = C(-.629, .655, .408), b = C(.121, .655, .409); const int N = 7; double[] At(double t) => C(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t - .050 * (1 - Math.Pow(Math.Abs(2 * t - 1), 2.2)), a[2] + (b[2] - a[2]) * t);
            var cord = new double[9][]; for (int k = 0; k < cord.Length; k++) cord[k] = At(k / 8.0); m.Stick(cord, Even(9, .0026), WROUGHT, t => 1, 5);
            for (int k = 0; k < N; k++) { var p = At((k + .5) / N); p[1] -= .004; Turn(m, new[,] { { 0, .0060 }, { .0060, .0060 }, { .0066, -.0040 }, { .0060, -.0060 } }, 6, (i, w) => WROUGHT, p); Turn(m, new[,] { { .0050, -.0055 }, { .0110, -.0130 }, { .0135, -.0220 }, { .0110, -.0310 }, { .0050, -.0360 }, { 0, -.0370 } }, 8, (i, w) => LAMPGLASS, p); }
        }
        // the samovar on the counter
        internal static void Counterurn(Sculpt m) => Ornaments.Put(m, Urn, C(Teahouse.URN[0], Teahouse.URN[1], Teahouse.URN[2]), .92, 0);
    }
}
