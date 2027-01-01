// Step U1264: what belongs to picking berries (Core/Berrylife): one berry and one cocoa pod of size 1, coloured where they are drawn, the basket, and a ladybird with its wings; the small scene for the page «Занятия».
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const double PICKFLOOR = .086, PICKRIM = .116, PICKHIGH = .098;      // the basket: its floor, its rim, how high

        // round, a dark little crown where the flower was, and a gleam up in front
        internal static void Pickberry(Sculpt m)
        {
            Orb(m, C(0, 0, 0), 1, 1, 1, y => Lit(C(1, 1, 1), .80 + .22 * y), 12, 8); for (int k = 0; k < 5; k++) { double a = 2 * Math.PI * k / 5 + .3; Orb(m, C(.20 * Math.Cos(a), -.965, .20 * Math.Sin(a)), .15, .070, .15, y => C(.20, .16, .12), 6, 4); } Orb(m, C(-.34, .56, .70), .17, .12, .075, y => C(2.1, 2.1, 2.1), 8, 5);
        }
        // as Core/FarBushes draws it on the wood
        internal static void Pickpod(Sculpt m)
        {
            const int SIDES = 20; Turn(m, new[,] { { 0, -1.95 }, { .20, -1.72 }, { .42, -1.40 }, { .84, -.70 }, { 1.0, .05 }, { .92, .70 }, { .52, 1.25 }, { .20, 1.46 }, { 0, 1.50 } }, SIDES, (k, w) => Lit(C(1, 1, 1), .84 + .18 * Math.Cos(w * 5)), (k, w) => 1 + (k == 0 || k == 8 ? 0 : .070 * Math.Cos(w * 5))); m.Stick(new[] { C(0, 1.44, 0), C(.05, 1.80, 0) }, new[] { .17, .13 }, C(.50, .40, .28), t => 1, 7);
        }
        internal static void Pickbasket(Sculpt m) => Basket(m, Bowed(PICKFLOOR, PICKRIM, 0, PICKHIGH), 7, 20, C(.56, .315, .105), WITHYDARK, .0074, .1130, .2250, .0060, 12641);
        // red wing cases with dots, a black head with two light spots, six short legs; Ladywing: the thin wings under them, when it flies
        internal static void Ladybird(Sculpt m)
        {
            double[] red = C(.78, .070, .030), ink = C(.030, .026, .028); Orb(m, C(0, .0052, 0), .0094, .0078, .0112, y => Lit(red, .78 + .28 * y), 14, 8); m.Stick(new[] { C(0, .0098, .0095), C(0, .0132, .0020), C(0, .0118, -.0070), C(0, .0068, -.0112) }, new[] { .0007, .0008, .0008, .0006 }, ink, t => 1, 5);
            foreach (var d in new[] { C(.0050, .0118, .0040), C(.0070, .0095, -.0030), C(.0036, .0114, -.0070) }) foreach (int s in new[] { -1, 1 }) Orb(m, C(d[0] * s, d[1], d[2]), .0019, .0012, .0021, y => ink, 7, 4); Orb(m, C(0, .0056, .0112), .0056, .0048, .0042, y => ink, 10, 6); foreach (int s in new[] { -1, 1 }) { Orb(m, C(.0030 * s, .0082, .0136), .0014, .0012, .0011, y => C(.90, .88, .80), 6, 4); m.Stick(new[] { C(.0016 * s, .0086, .0146), C(.0040 * s, .0116, .0184) }, new[] { .0005, .0004 }, ink, t => 1, 4); for (int k = 0; k < 3; k++) m.Stick(new[] { C(.0070 * s, .0034, .0060 - .0060 * k), C(.0112 * s, .0030, .0066 - .0064 * k), C(.0128 * s, -.0006, .0066 - .0064 * k) }, new[] { .0008, .0007, .0005 }, ink, t => 1, 4); }
        }
        internal static void Ladywing(Sculpt m) => Orb(m, C(.0120, 0, -.0030), .0120, .0006, .0052, y => C(.72, .74, .78), 12, 4);

        // a small round bush of pointed leaves with berries, a full basket before it
        internal static void Toyberries(Sculpt m)
        {
            Toylawn(m, 37); double[] leaf = C(.130, .330, .060), pale = C(.300, .520, .110); Orb(m, C(-.060, .175, -.060), .165, .160, .150, y => Lit(leaf, .55 + .20 * y), 16, 10); for (int k = 0; k < 92; k++)
            {
                double y = 1 - 1.62 * (k + .5) / 92, a = k * 2.399963, f = Math.Sqrt(Math.Max(0, 1 - y * y)); var d = C(f * Math.Cos(a), y, f * Math.Sin(a)); double l = .040 + .014 * Sculpt.Dice(k, 12642), tone = Sculpt.Dice(k, 12643); var o = C(-.060 + d[0] * .160, .175 + d[1] * .155, -.060 + d[2] * .146); var along = Sculpt.Unit(C(d[0] * .7 + .6 * Math.Cos(a * 1.7), d[1] * .5 + .35, d[2] * .7 + .6 * Math.Sin(a * 1.7)));
                Posed(m, o, along, d, q => Orb(q, C(0, l * .75, 0), l * .42, l, .0042, u => Lit(Mix(leaf, pale, tone), .80 + .24 * u), 8, 6));
            }
            double[] red = C(.70, .045, .026); for (int k = 0; k < 15; k++) { double y = .78 - 1.25 * (k + .5) / 15, a = k * 2.399963 + .4, f = Math.Sqrt(1 - y * y); for (int q = 0; q < 3; q++) { double b = q * 2.1 + k; Orb(m, C(-.060 + f * Math.Cos(a) * .188 + .016 * Math.Cos(b), .175 + y * .182 - .012 * (q % 2), -.060 + f * Math.Sin(a) * .174 + .016 * Math.Sin(b)), .0165, .0165, .0165, u => Lit(red, .80 + .34 * u), 9, 6); } }
            Toy(m, "own_bp_basket", C(.190, .008, .190), 1.05, .5); for (int n = 0; n < 34; n++) { Berrying.Lies(n, PICKRIM * .92, .0190, out double x, out double yy, out double z); Orb(m, C(.190 + x * 1.05, .062 + yy, .190 + z * 1.05), .0190, .0190, .0190, u => Lit(red, .78 + .36 * u), 8, 6); } Toy(m, "own_bp_lady", C(-.200, .012, .215), 2.0, .8);
        }
    }
}
