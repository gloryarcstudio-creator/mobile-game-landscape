// Step U1131: what the page gives every workplace of the second level: a paved yard, a flag on a pole and a lamp on a post. The sawmill and the quarry still had them as boxes, and Core/Cladding took the yellow
// flag for thatch, so a bundle of straw hung in the air over the yard. Now they fly the pennant of the bigger farm (Core/Farmsteads), the lamp is the cast iron one of the people's hall (Core/Townhalls), each
// stands on a stone at its corner, and between them runs a kerb (Core/Courtyard).
using System;

namespace TerraMir.Core
{
    public static class Upgraded
    {
        public const double PAVING = .07, FARX = .86, FARZ = .78;      // how high the yard lies; the pole stands at -FARX, -FARZ, the lamp at the corner across
        public static bool Is(string type) => type == "bld_sawmill2" || type == "bld_quarry2";
        // how far the wind moves the pennant at this place (Fittings.Sway)
        public static double Sway(double x, double y, double z) => y > .9 && x > .025 - FARX && Math.Abs(z + FARZ) < .08 ? .9 * (x + FARX - .020) / .36 : 0;
        // the corners with the pole and the lamp: no kerb there
        internal static bool Corner(double x, double z) => x * z > 0 && Math.Abs(Math.Abs(x) - FARX) < .19 && Math.Abs(Math.Abs(z) - FARZ) < .19;
    }

    public static partial class Herds
    {
        // what comes in the place of this part of the yard; low: how far everything is lifted afterwards (Stoneyard.Lift). The glass of the lamp stays: Core/Quayside looks for its paint.
        internal static bool Yardpiece(Sculpt m, string type, Sculpt.Part q, double low)
        {
            double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); bool At(double ax, double ay, double az) => Math.Abs(x - ax) < .02 && Math.Abs(y - ay) < .02 && Math.Abs(z - az) < .02; const double G = Upgraded.PAVING; int from = m.Count; bool Down(bool gone = true) { for (int k = from; k < m.Count; k++) m.Pos[k * 3 + 1] -= low; return gone; }
            void Corner(int seed) => Ornaments.Put(m, b => Turn(b, new[,] { { .1200, -.1600 }, { .1160, G - .0100 }, { .1140, G + .0150 }, { .1020, G + .0290 }, { .0700, G + .0320 }, { 0, G + .0320 } }, 13, (k, w) => Lit(C(.44, .41, .35), (k == 0 ? .62 : k == 1 ? .88 : 1.02) * (.93 + .14 * Sculpt.Dice(Math.Round(w * 2.07), seed))), (k, w) => .96 + .08 * Sculpt.Dice(Math.Round(w * 2.07), seed + 1)), C(x, 0, z), 1);
            if (q.Faces == 24 && At(-.660, 1.120, -Upgraded.FARZ)) { Fieldpennant(m, C(x - q.Half(0) + .0060, y, z), q.Half(0) * 2, q.Half(1)); return Down(); } if (q.Faces != 12) return false;
            if (Courtyard.Of(type).Slab(q)) { Courtyard.Kerb(m, Courtyard.Of(type), C(.44, .41, .35)); return Down(false); }
            if (At(-Upgraded.FARX, .650, -Upgraded.FARZ))
            {
                Corner(9301); m.Stick(new[] { C(x, G, z), C(x + .004, .80, z), C(x, 1.2700, z) }, new[] { .0250, .0210, .0170 }, HONEYWOOD, t => .9 + .15 * t, 9);
                foreach (double h in new[] { .1500, .9550 }) Ornaments.Put(m, b => Turn(b, new[,] { { .0240, -.0090 }, { .0295, -.0050 }, { .0295, .0050 }, { .0230, .0090 } }, 10, (k, w) => Lit(LEAFGOLD, k == 1 ? .8 : 1)), C(x, h, z), 1); Orb(m, C(x, 1.2850, z), .0270, .0270, .0270, t => LEAFGOLD, 10, 7); return Down();
            }
            if (At(Upgraded.FARX, .250, Upgraded.FARZ)) { Corner(9311); Ornaments.Put(m, b => Lamppost(b, 0, 0, .4650 - G), C(x, G + .0300, z), 1); return Down(); }
            if (At(Upgraded.FARX, .640, Upgraded.FARZ)) { Lamphood(m, x, z, .6250); return Down(); }
            return false;
        }
    }
}
