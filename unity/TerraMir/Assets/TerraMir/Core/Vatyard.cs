// Step U1252: the weavers' fair as those who work there see it (Core/Vatlife): three vats of dye in front, two counters under the awnings behind them, a rail for the scarves between the posts at the back. Where everybody stands, how one
// gets there, where the scarves hang. In the building's frame: x to the right, z to the front, from its middle, as it is drawn (Core/Festivities.Rise is in it).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Vatyard
    {
        public const string KIND = "dyefair"; public const double DECK = .080, TOP = .417, RIM = .297, WET = .261, MOUTH = .122, WIDE = .155, STEP = .070;      // the boards, the counters, the vats: their rim, the dye in them, how wide they are open, how far round they reach; the step behind the counters
        public static readonly double[][] VATS = { new[] { -.42, .45 }, new[] { 0, .45 }, new[] { .42, .45 } };      // red, blue-green, yellow: Knotdye.COLOURS
        // who stands where: one dyer leads (−1) between the left vats, the other one between the right ones; two who sell behind the counters, two who look at the cloth, four children before the vats
        public const int ADULTS = 5, KIDS = 4, SEATS = ADULTS + KIDS, DYER = 0, SELLER = 1, BUYER = 3; public static readonly double[] LEAD = { -.210, .225 };
        public static readonly double[][] SEAT = { new[] { .210, .225 }, new[] { -.380, -.385 }, new[] { .380, -.385 }, new[] { -.480, .205 }, new[] { .480, .205 }, new[] { -.205, .715 }, new[] { .205, .715 }, new[] { -.420, .715 }, new[] { .420, .715 } };
        public static double Facing(int seat) => seat < BUYER ? 0 : Math.PI;
        // the stool the bundle lies on, and where the scarf is shown: before the vats
        public static readonly double[] STOOL = { 0, .225, .705 }, SHOWN = { 0, .640, .520 };
        // the rail: over each counter from post to post, three scarves on each
        public const double RAIL = .925, BACK = -.550, POST = .725, FRONT = .205, HOOK = .500, MIDPOST = .035, HALF = .095, HOLDS = .0085; public static readonly double[] PLACES = { -.595, -.380, -.165, .165, .380, .595 };

        // ---- the ways. Gates: from the front, from the left, from the right, from behind. One comes in at the sides, or from the front between two vats; those who sell go round behind
        public static readonly double[][] GATES = { new[] { .0, 1.120 }, new[] { -1.120, .350 }, new[] { 1.120, .350 }, new[] { .0, -1.120 } }; static readonly Waymap ways = Ways();
        static double[] P(double x, double z) => new[] { x, z };
        static Waymap Ways()
        {
            var w = new Waymap(GATES); int front = w.Line(P(0, .900), P(0, .795)), back = w.Line(P(0, -.840), P(0, -.720)); w.Join(0, front); w.Join(3, back); var row = new int[2]; var lane = new int[2]; var rear = new int[2]; for (int s = 0; s < 2; s++)
            {
                double e = s == 0 ? -1 : 1; row[s] = w.Line(P(.205 * e, .795), P(.420 * e, .795)); w.Join(front + 1, row[s]); int gap = w.Line(P(.210 * e, .655), P(.210 * e, .450), P(.210 * e, .290)); w.Join(row[s], gap);
                lane[s] = w.Line(P(.860 * e, .350), P(.665 * e, .340), P(.600 * e, .245), P(.480 * e, .215), P(.300 * e, .222)); w.Join(1 + s, lane[s]); w.Join(gap + 2, lane[s] + 4); rear[s] = w.Line(P(.380 * e, -.720), P(.650 * e, -.720), P(.795 * e, -.640), P(.795 * e, .150)); w.Join(back + 1, rear[s]); w.Join(rear[s] + 3, lane[s]); row[s] = row[s] * 100 + gap;
            }
            w.Place(LEAD, lane[0] + 4); for (int k = 0; k < SEATS; k++) { int s = SEAT[k][0] < 0 ? 0 : 1; w.Place(SEAT[k], k == DYER ? lane[1] + 4 : k < BUYER ? rear[s] : k < ADULTS ? lane[s] + 3 : row[s] / 100 + (Math.Abs(SEAT[k][0]) > .3 ? 1 : 0)); } return w;
        }
        // seat −1: where the one who leads stands
        public static double[][] Way(int gate, int seat, out double far) => ways.Way(gate, seat + 1, out far);
        public static double Hyp(double a, double b) => Math.Sqrt(a * a + b * b);
        static double Soft(double a, double b, double v) { double k = Math.Max(0, Math.Min(1, (v - a) / (b - a))); return k * k * (3 - 2 * k); }
        public static double Lift(double u, double v) => DECK * (1 - Soft(.84, 1.0, Math.Max(Math.Abs(u), Math.Abs(v))));
        // over which vat a spot is, −1: none
        public static int Over(double x, double z, double within = MOUTH) { for (int k = 0; k < VATS.Length; k++) if (Hyp(x - VATS[k][0], z - VATS[k][1]) < within) return k; return -1; }
    }
}
