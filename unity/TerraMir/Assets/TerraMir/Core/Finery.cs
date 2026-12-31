// Step U1221 (Core/Barnfriends): what a horse of the stable wears when it has become the player's friend: a bow on each side of its mane, later a wreath of leaves and meadow flowers round its neck. In the coordinates of the heads of
// Core/Horsebarn: the head turns about the origin, +z is forward.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static double[] Bowdye(int k) => k == 0 ? C(.180, .390, .720) : k == 1 ? C(.900, .560, .120) : C(.800, .240, .340);      // the mare's, the bay's, the grey's
        public static void Manebows(Sculpt m, int k)
        {
            var dye = Bowdye(k); foreach (int e in new[] { -1, 1 }) Posed(m, C(e * .0400, .1600, .0560), C(e * .10, 1, -.35), C(e, .12, .10), q =>
            {
                const double S = .46; foreach (int s in new[] { -1, 1 })
                {
                    foreach (var (up, size) in new[] { (.40, 1.0), (-.12, .84) }) Trinkets.Sheet(q, 14, 3, (u, v) => { double a = 2 * Math.PI * u, x = .040 * size * (1 - Math.Cos(a)), y = .022 * size * Math.Sin(a) * (1 - .25 * Math.Cos(a)), c = Math.Cos(up), n = Math.Sin(up); return C(S * s * (x * c - y * n), S * (x * n + y * c), S * (.006 + (v - .5) * .034 * (.45 + .55 * Math.Sin(Math.PI * u)) + .006 * size)); }, (u, v) => Lit(dye, .80 + .32 * Math.Sin(Math.PI * u)), .72);
                    Trinkets.Sheet(q, 9, 2, (u, v) => C(S * (s * (.008 + .040 * u + .006 * Math.Sin(u * 5)) + (v - .5) * .028 * (.5 + .5 * u)), S * (-.008 - .110 * u - (u > .8 ? (u - .8) * .11 * Math.Abs(v - .5) * 2 : 0)), S * (.008 + .008 * Math.Sin(u * 6 + s))), (u, v) => Lit(dye, .88 + .12 * Math.Sin(u * 6 + s)), .80);
                }
                Orb(q, C(0, 0, S * .010), S * .0150, S * .0170, S * .0125, y => Lit(dye, .95 + .15 * y), 10, 6);
            });
        }
        public static void Neckwreath(Sculpt m, int k)
        {
            double[] a = k == 0 ? C(.300, .420, .860) : k == 1 ? C(.950, .930, .880) : C(.930, .520, .600), b = k == 0 ? C(.960, .940, .880) : k == 1 ? C(.960, .700, .160) : C(.960, .900, .860), heart = C(.900, .640, .110);
            Posed(m, C(0, .0480, .0260), C(0, .87, .49), C(0, -.49, .87), q =>
            {
                const double RX = .0590, RZ = .0800; Rope(q, Ring(RX, RZ, 0, 30), .0088, C(.115, .300, .055), 16); for (int n = 0; n < 44; n++) { double w = 2 * Math.PI * n / 44, e = n % 2 * 2 - 1, cw = Math.Cos(w), sw = Math.Sin(w); BirchLeaf(q, C((RX + .002) * cw, .0060 * (n % 3 - 1), (RZ + .002) * sw), C(-sw + .5 * cw * e, .25 * (n % 3 - 1), cw + .5 * sw * e), C(.5 * cw, 1, .5 * sw), .0240, Mix(LEAFGREEN, C(.36, .58, .160), Sculpt.Dice(n, 13901))); }
                for (int n = 0; n < 13; n++) { double w = 2 * Math.PI * (n + .5) / 13, cw = Math.Cos(w), sw = Math.Sin(w); Posy(q, C((RX + .0085) * cw, .0055 + .0030 * (n % 2), (RZ + .0085) * sw), C(.8 * cw, .75, .8 * sw), n % 2 == 0 ? .0165 : .0135, n % 2 == 0 ? a : b, heart, n % 2 == 0 ? 6 : 8); }
            });
        }
    }
}
