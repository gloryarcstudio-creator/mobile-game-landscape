// Step U1263: what a wall is nailed together from (Core/Boardwall, Core/Wallcrew): the frames with their windows and doors, a plank, the bench the planks lie on, a nail, the hammer, the props behind the frame. x to the right, y up, the
// side one looks at is +z; the planks lie on the frame at z = −.011 … .011.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const double WALLBENCH = .165, WALLHEAD = .108, NAILOUT = .046; static double[] Sapwood => C(.56, .375, .190); static double[] Framewood => C(.40, .245, .110); static double[] Limed => C(.80, .74, .60);      // how high the bench is; the hammer's head from the hand; how far a nail sticks out at first

        internal static void Wallframe(Sculpt m, int plan)
        {
            var p = Boardwall.PLANS[plan]; double w = Boardwall.HALF, low = Boardwall.LOW, top = Boardwall.TOP; int n = 0; void Post(double x, double a, double b) => Beam(m, C(x, (a + b) / 2, -.0305), C(.0190, (b - a) / 2, .0175), Framewood, 1263 + n++, 2);
            Beam(m, C(0, low / 2, -.018), C(w + .020, low / 2, .030), Framewood, 1290, 3); Beam(m, C(0, top + .0210, -.018), C(w + .026, .0200, .0320), Framewood, 1291, 3); Post(-w + .020, low, top); Post(w - .020, low, top); foreach (double j in p.Joints) if (!double.IsNaN(j)) Post(j, low, top);
            foreach (var h in p.Holes)
            {
                double a = low + h.Row * Boardwall.ROW, b = a + h.Rows * Boardwall.ROW, x = (h.From + h.To) / 2, r = (h.To - h.From) / 2, y = (a + b) / 2, s = (b - a) / 2; Post(h.From - .019, low, top); Post(h.To + .019, low, top); foreach (int q in new[] { -1, 1 }) Beam(m, C(x + q * (r - .0085), y, -.006), C(.0085, s, .0245), Limed, 1300 + n++, 2); Beam(m, C(x, b - .0085, -.006), C(r - .017, .0085, .0245), Limed, 1300 + n++, 2);
                if (!h.Door) { Beam(m, C(x, a + .0060, .002), C(r + .016, .0070, .0330), Limed, 1300 + n++, 2); Beam(m, C(x, y + .004, -.010), C(.0055, s - .0160, .0070), Limed, 1300 + n++, 1); Beam(m, C(x, y + .022, -.010), C(r - .0170, .0055, .0068), Limed, 1300 + n++, 1); continue; }
                // a door of four boards, two ledges and a ring
                double[] teal = C(.085, .330, .320); double leaf = (r - .018) / 4; for (int k = 0; k < 4; k++) Beam(m, C(x - r + .018 + leaf * (2 * k + 1), y - .004, -.012), C(leaf - .0012, s - .0130, .0090), Lit(teal, .9 + .2 * Sculpt.Dice(k, 1311)), 1320 + k, 2); foreach (double e in new[] { -.62, .58 }) Beam(m, C(x, y + e * s, .0000), C(r - .0240, .0130, .0060), Lit(teal, 1.25), 1330 + n++, 1);
                var ring = new double[13][]; for (int k = 0; k <= 12; k++) { double t = k * Math.PI / 6; ring[k] = C(x + r * .55 + .0120 * Math.Sin(t), y - .006 + .0120 * Math.Cos(t), .0075); } m.Stick(ring, Even(13, .0026), C(.20, .17, .13), t => 1.5, 5);
            }
        }
        // one long, in white: each has its own colour and its own length
        internal static void Wallplank(Sculpt m)
        {
            const double H = Boardwall.ROW / 2 - .0018, T = .0110; Beam(m, C(0, 0, 0), C(.5, H, T), C(1, 1, 1), 1263, 5, .22); foreach (var k in new[] { new[] { -.27, .018 }, new[] { .12, -.022 }, new[] { .36, .012 } }) { int from = m.Count; for (int i = 0; i < 9; i++) { double a = i * 2 * Math.PI / 9; m.Corner(C(k[0] + .0100 * Math.Cos(a), k[1] + .0070 * Math.Sin(a), T + .0003), C(0, 0, 1), C(.52, .46, .40), .8 + .3 * (i % 2)); } for (int i = 1; i < 8; i++) m.Face(from, from + i, from + i + 1); }
        }
        internal static void Wallbench(Sculpt m)
        {
            foreach (int k in new[] { -1, 0, 1 }) Beam(m, C(0, WALLBENCH - .0110, k * .142), C(.205, .0110, .0690), Lit(Framewood, 1.15 + .1 * k), 1340 + k, 3); foreach (int a in new[] { -1, 1 }) { Beam(m, C(a * .150, WALLBENCH - .0330, 0), C(.0140, .0110, .190), Framewood, 1345 + a, 1); foreach (int b in new[] { -1, 1 }) m.Stick(new[] { C(a * .176, 0, b * .186), C(a * .146, WALLBENCH - .030, b * .150) }, new[] { .0125, .0135 }, Framewood, t => 1.1, 6); m.Stick(new[] { C(a * .166, .060, -.170), C(a * .166, .060, .170) }, new[] { .0080, .0080 }, Framewood, t => 1, 5); }
        }
        // its point at the origin, the head toward +z
        internal static void Wallnail(Sculpt m) => Posed(m, C(0, 0, -.006), C(0, 0, 1), null, q => Turn(q, new[,] { { 0, 0 }, { .0046, 0 }, { .0046, NAILOUT + .001 }, { .0115, NAILOUT + .0015 }, { .0125, NAILOUT + .0035 }, { .0115, NAILOUT + .0060 }, { 0, NAILOUT + .0068 } }, 10, (k, w) => Lit(C(.30, .31, .33), k > 3 ? 2.0 : 1)));
        // the hand at the origin, the handle upwards, it strikes toward −x
        internal static void Wallhammer(Sculpt m)
        {
            Helve(m, C(0, WALLHEAD + .012, 0), C(0, -.020, 0), .0074, C(.50, .250, .090)); double[] iron = C(.150, .160, .175); Posed(m, C(.026, WALLHEAD, 0), C(-1, 0, 0), null, q => Turn(q, new[,] { { 0, -.006 }, { .0050, -.006 }, { .0095, .010 }, { .0125, .016 }, { .0125, .036 }, { .0100, .040 }, { .0100, .044 }, { .0135, .047 }, { .0140, .056 }, { .0125, .058 }, { 0, .0582 } }, 12, (k, w) => Lit(iron, k > 8 ? 3.2 : k == 4 || k == 7 ? 1.7 : 1.1)));
        }
        // from the frame down to the ground behind it
        internal static void Wallprop(Sculpt m) { Posed(m, C(0, .205, -.168), Sculpt.Less(C(0, .410, -.045), C(0, 0, -.290)), C(1, 0, 0), q => Beam(q, C(0, 0, 0), C(.0120, .240, .0120), Framewood, 1351, 1)); Beam(m, C(0, .012, -.285), C(.020, .030, .014), Framewood, 1352, 1); }
        // the empty place: a plate of light, one long
        internal static void Wallmark(Sculpt m) => Beam(m, C(0, 0, 0), C(.5, Boardwall.ROW / 2 - .006, .0020), C(1, 1, 1), 1353, 1);

        internal static readonly double[][] WOODS = { new[] { .66, .445, .215 }, new[] { .78, .600, .360 }, new[] { .53, .330, .150 } };      // pine, birch, oak
        internal static double[] Wood1(int k) { var c = WOODS[k % 3]; double l = .92 + .16 * Sculpt.Dice(k, 1355); return new[] { c[0] * l, c[1] * l, c[2] * l, 1 }; }
        internal static void Wallboarded(Sculpt m, int plan, int boards) { Wallframe(m, plan); var g = Boardwall.PLANS[plan].Gaps; for (int k = 0; k < boards && k < g.Length; k++) { var c = Wood1(k); Beam(m, C(g[k].Middle, g[k].Y, 0), C(g[k].Long / 2 - .0015, Boardwall.ROW / 2 - .0018, .0110), C(c[0], c[1], c[2]), 1360 + k, 4, .22); } }
        internal static void Toywall(Sculpt m)
        {
            Toylawn(m, 31); Toy(m, "own_bw_show", C(-.01, .030, -.085), .56, .34); Toy(m, "own_bw_bench", C(.040, .030, .205), .56, .34); for (int k = 0; k < 2; k++) { int q = k; Posed(m, C(.040, .030 + (WALLBENCH + .012) * .56, .205), C(0, 1, 0), C(Math.Sin(.34), 0, Math.Cos(.34)), b => Beam(b, C(q == 0 ? .02 : -.01, 0, q == 0 ? -.045 : .035), C(q == 0 ? .21 : .15, .0060, .034), Lit(C(WOODS[q][0], WOODS[q][1], WOODS[q][2]), 1), 1370 + q, 3)); }
            Toy(m, "own_bw_hammer", C(-.215, .045, .225), .80, .9, 0, 1.45);
        }
    }
}
