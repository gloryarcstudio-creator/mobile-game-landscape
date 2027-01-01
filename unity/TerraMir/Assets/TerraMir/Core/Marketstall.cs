// Step U1255: the market as a place to be (Core/Marketlife): where the seller stands behind the two counters, where one buys, waits and steps up, where the goods lie. In the building's own frame, which stands a little askew (SLANT).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Marketstall
    {
        public const string KIND = "market"; public const double SLANT = -.0900, DECK = .120, TOP = .490, BACK = -.100, FRONT = .340;      // how it is turned; its boards, the counters' top, their edges
        // the scales: where they stand, how long an arm is, how high it hangs, how deep a pan hangs under it, how wide it is
        public const double SCALEX = -.020, SCALEZ = .100, ARM = .165, PIVOT = .212, CORD = .150, PAN = .066;
        public const int ADULTS = 4, KIDS = 2, SEATS = ADULTS + KIDS; public const double STEP = .135, BOXX = -.040, BOXZ = .480;      // those who wait; a box for whoever is too small to look over the counter
        public static readonly double[] SELLER = { .020, -.175 }, BUYER = { .175, .478 }, CHILD = { BOXX, BOXZ }, BAG = { .175, .285 }, KIDBAG = { BOXX, .288 }, HALL = { .060, .610 };
        public static readonly double[][] WAITS = { new[] { .400, .614 }, new[] { -.370, .614 }, new[] { .585, .602 }, new[] { -.570, .602 }, new[] { -.190, .628 }, new[] { .245, .640 } };
        public static readonly double[][] GATES = { new[] { .06, 1.32 }, new[] { -.66, 1.32 }, new[] { .70, 1.32 }, new[] { -1.34, .50 }, new[] { 1.34, .50 }, new[] { 0, -1.34 }, new[] { -1.34, -.50 }, new[] { 1.34, -.50 } };

        // ---- the goods: what lies at a place of the counters, where the places of a kind are
        public static readonly double[] COLUMNS = { -.490, -.375, -.260, .260, .375, .490 }, ROWS = { .040, .170 };
        public static int Kind(double x) => Math.Abs(x) < .20 ? -1 : x < -.43 ? Weighing.PUMPKIN : x < 0 ? Weighing.CABBAGE : x < .32 ? Weighing.CARROT : Weighing.APPLE;
        // the place of a kind nearest to x
        public static double[] Goods(int kind, double x, int row = 1) { double[] best = null; foreach (double c in COLUMNS) if (Kind(c) == kind && (best == null || Math.Abs(c - x) < Math.Abs(best[0] - x))) best = new[] { c, ROWS[row] }; return best; }

        // ---- the ways
        static bool Sells(int place) => place < 0;
        public static double[][] Way(int gate, int place, out double far)
        {
            var L = new List<double[]> { GATES[gate] }; bool front = gate < 3; void To(double x, double z) => L.Add(new[] { x, z }); if (Sells(place))
            {
                int s = gate is 1 or 3 or 6 ? -1 : 1; if (gate == 5) To(.02, -.84); else { if (front || gate is 3 or 4) To(s * .90, .84); To(s * .90, -.235); } To(SELLER[0], gate == 5 ? -.60 : -.235); To(SELLER[0], SELLER[1]);
            }
            else { int s = gate is 3 or 6 ? -1 : 1; if (gate == 5) To(.90, -.84); if (gate is 3 or 4 or 5 or 6 or 7) To(s * .90, .90); To(.06, .90); To(.06, .68); var w = WAITS[place]; if (Math.Abs(w[0] - .06) > .25) To(.06, .625); To(w[0], w[1]); }
            far = 0; for (int k = 1; k < L.Count; k++) far += Math.Sqrt((L[k][0] - L[k - 1][0]) * (L[k][0] - L[k - 1][0]) + (L[k][1] - L[k - 1][1]) * (L[k][1] - L[k - 1][1])); return L.ToArray();
        }
        public static double Lift(double u, double v) => Math.Abs(u) < .72 && v > -.70 && v < .675 ? DECK : Math.Abs(u - .05) < .17 && v >= .675 && v < .80 ? DECK * .5 : 0;
    }
}
