// Step U994: the yard of the great windmill (Core/Fittings, "windmill"): on the page four pale balls for the sacks of flour and four boxes with two discs for a handcart. Here the sacks are tied, one of
// them open with the scoop in it, and the cart has spokes, stakes, shafts with a leg to stand on, and a load.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] LINEN = { .80, .68, .46 }, FLOUR = { .95, .92, .84 };

        internal static bool Millyard(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); bool At(double a, double b, double c, double e = .03) => Math.Abs(x - a) < e && Math.Abs(y - b) < e && Math.Abs(z - c) < e;
            if (q.Faces == 80 && y > .09 && q.Half(1) > .1) { bool top = y > .2; if (Math.Abs(z - 1.78) < .02) OpenSack(m, C(x + .04, 0, z + .03)); else Sack(m, C(x, top ? .175 : 0, z), .1050, top ? .2350 : .2700, x * 9 + z * 5, Lit(LINEN, .90 + .2 * Sculpt.Dice(x * 7, z * 11))); return true; }
            if (q.Faces == 40 && At(-1.35, .17, z)) { Sized(m, C(x, .1600, z < 1.2 ? 1.0400 : 1.4600), .915, Math.PI / 2, 0, CartWheel); return true; }
            if (q.Faces == 12 && At(-1.35, .36, 1.25)) { Handcart(m); return true; }
            return q.Faces == 12 && (At(-1.35, .48, z) && z > 1 && z < 1.5 || At(-.82, .27, z) && z > 1.1 && z < 1.4);
        }

        // a sack with its mouth turned down, flour in it and a scoop in the flour
        static void OpenSack(Sculpt m, double[] o) => Posed(m, o, C(0, 1, 0), C(.3, 0, 1), q =>
        {
            Turn(q, new[,] { { 0, 0 }, { .0860, 0 }, { .1080, .0300 }, { .1130, .0800 }, { .1080, .1400 }, { .1010, .1720 }, { .1110, .1800 }, { .1180, .1660 }, { .1150, .1480 }, { .1150, .1480 }, { .1010, .1760 }, { .0920, .1690 }, { .0900, .1500 } }, 18, (k, w) => Lit(LINEN, (k == 4 || k == 9 || k == 12 ? .72 : 1) * (.94 + .08 * Math.Sin(w * 5 + k))), (k, w) => 1 + .040 * Math.Sin(w * 4 + k * .8)); Orb(q, C(0, .1480, 0), .0930, .0300, .0930, h => FLOUR, 16, 6);
            q.Stick(new[] { C(.0100, .1640, .0100), C(.0500, .2050, .0360), C(.0880, .2430, .0600) }, new[] { .0065, .0070, .0085 }, C(.60, .38, .17), t => 1, 6); Posed(q, C(-.0120, .1680, -.0060), C(-.55, .60, -.35), C(.5, .7, .3), e => Turn(e, new[,] { { 0, -.0200 }, { .0220, -.0160 }, { .0290, .0040 }, { .0290, .0220 }, { .0265, .0220 }, { .0250, .0040 }, { 0, -.0120 } }, 12, (k, w) => Lit(C(.66, .43, .20), k > 3 ? .75 : 1)));
        });

        // the handcart: it stands on its two wheels and on the leg of its shafts; three sacks in it
        static void Handcart(Sculpt m)
        {
            double[] wood = C(.42, .235, .10), pale = C(.55, .335, .15); const double X = -1.3500, Z = 1.2500, Y = .2900; for (int k = 0; k < 5; k++) Beam(m, C(X, Y, Z - .1360 + .0680 * k), C(.3150, .0095, .0320), Lit(pale, .84 + .28 * Sculpt.Dice(k, 10501)), 10503 + k, 2);
            foreach (double x in new[] { -.2300, .2300 }) Beam(m, C(X + x, Y - .0240, Z), C(.0180, .0150, .1700), wood, 10511, 1); m.Stick(new[] { C(X, .1600, Z - .2350), C(X, .1600, Z + .2350) }, Even(2, .0130), WROUGHT, t => 1.6, 7); foreach (int s in new[] { -1, 1 }) Beam(m, C(X, .2160, Z + s * .1100), C(.0200, .0520, .0180), wood, 10513, 1);
            foreach (int s in new[] { -1, 1 })
            {
                for (int k = 0; k < 2; k++) Beam(m, C(X, Y + .0480 + .0660 * k, Z + s * (.1740 + .0060 * k)), C(.3200, .0270, .0085), Lit(BOWRED, .85 + .25 * k), 10521 + k, 2); for (int k = -1; k < 2; k++) m.Stick(new[] { C(X + .2500 * k, Y - .0100, Z + s * .1830), C(X + .2500 * k, Y + .1600, Z + s * .2000) }, new[] { .0100, .0085 }, wood, t => 1.1, 5);
                m.Stick(new[] { C(X - .1500, Y - .0150, Z + s * .0950), C(X + .3300, Y - .0150, Z + s * .0950), C(X + .6200, Y + .0100, Z + s * .0900), C(X + .8900, Y + .0400, Z + s * .0850) }, new[] { .0150, .0150, .0130, .0120 }, wood, t => .95 + .2 * t, 6); m.Stick(new[] { C(X + .4600, Y - .0050, Z + s * .0930), C(X + .4900, .0060, Z + s * .1050) }, new[] { .0120, .0110 }, wood, t => 1.1, 5);
            }
            m.Stick(new[] { C(X + .8300, Y + .0340, Z - .1000), C(X + .8300, Y + .0340, Z + .1000) }, Even(2, .0120), pale, t => 1.1, 6); m.Stick(new[] { C(X + .4750, .1200, Z - .0990), C(X + .4750, .1200, Z + .0990) }, Even(2, .0080), wood, t => 1, 5); Beam(m, C(X - .3120, Y + .0760, Z), C(.0090, .0560, .1700), Lit(BOWRED, .95), 10531, 2);
            Sack(m, C(X - .1900, Y + .0090, Z + .0100), .1000, .2600, 1.3, LINEN); Sack(m, C(X + .0300, Y + .0090, Z - .0450), .0980, .2500, 4.1, Lit(LINEN, .93)); Posed(m, C(X + .1300, Y + .1000, Z + .0800), C(.90, .30, -.15), C(0, 1, 0), e => Sack(e, C(0, 0, 0), .0900, .2300, 2.2, Lit(LINEN, 1.06)));
        }
    }
}
