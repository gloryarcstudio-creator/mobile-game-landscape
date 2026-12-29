// Step U1079: the fishers' boat of the harbour (harbour7), which lies by the pier and sails the strait (Core/Bay). The page's was made of two flat halves that did not meet at the bow, and floated on its keel. Now it is
// a clinker boat like the others of Core/Skiffs: strakes with lapped edges, ribs, a floor, benches, a rudder, oars, fenders of rope, a mast with its stays and a striped sail that swells, as large as the page's and at the
// same place. The catch (harbour8) is a crate of herrings, and somebody sits at the tiller while it is under way.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Skiffs
    {
        // the island's own export has them by these names and sizes
        public static bool Fishes(string type, int corners) => type == "harbour7" && corners == 972 || type == "harbour8" && corners == 72;
        // the shape of such a piece in its own space, the bow to +z; false: it is none
        public static bool Fishing(string type, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var m = new Sculpt(pos, nor, col, tri); switch (type) { case "harbour7": Fishboat(m); return true; case "harbour8": Ornaments.Put(m, Herds.Fishcrate, C(0, HOLD + .004, -.300), 1.20, .03); return true; case "skipper": Herds.Helmsman(m, C(0, SEAT, -.470), 1.02); return true; default: return false; }
        }

        public const double HOLD = .130, SEAT = .262, MAST = .041, TOP = 1.730;       // the floor, the benches, where the mast stands and how high it is
        static readonly Form FISHER = new Form { Stern = -.755, Bow = .735, Half = .316, Low = -.115, High = .318, Rise = .150, Flat = .70 }, LINING = new Form { Stern = -.750, Bow = .728, Half = .308, Low = -.106, High = .310, Rise = .150, Flat = .70 };
        // the way the sail is let out from the mast, and how far (as on the page)
        static readonly double[] OUT = { -.806, 0, .592 }; const double REACH = .900, OARS = -.05;

        internal static void Fishboat(Sculpt m)
        {
            double[] teal = C(.026, .190, .205), tar = C(.300, .085, .045), hemp = C(.70, .53, .30), stripe = C(.540, .115, .070);
            // the lower strakes lie nearly flat at the bow: a wide lap would gape there
            Planks(m, LINING, 0, 1, 1, 0, k => Dim(OAK, .6)); Planks(m, FISHER, 0, .375, 3, .0020, k => tar); Planks(m, FISHER, .375, 1, 5, .0085, k => k == 4 ? teal : k == 3 ? CREAM : OAK);
            Inside(m, FISHER, HOLD, 8); Rail(m, FISHER, PALE, .0175); Stern(m, FISHER, OAK); Deck(m, FISHER, .80, 1, .012, 5, PALE); Bench(m, FISHER, -.500, SEAT, .110); Bench(m, FISHER, .340, SEAT + .012, .095); Bench(m, FISHER, MAST, SEAT, .110);
            // the stem stands over the bow, with a ring for the line
            var bow = FISHER.Skin(1, 1, 0); m.Stick(new[] { FISHER.Skin(1, .15, 0), FISHER.Skin(1, .55, 0), Up(bow, .010), Up(bow, .070) }, new[] { .0190, .0200, .0200, .0165 }, OAK, t => 1.15, 7); Ring(m, C(0, bow[1] - .075, bow[2] + .018), .0180, .0042);
            // the rudder on its two hinges, and the tiller that comes in over the stern
            double aft = FISHER.Z(0, 1); foreach (int s in new[] { -1, 1 }) Patch(m, 3, 5, (u, v) => { double y = -.120 + .500 * v, deep = .130 - .075 * Math.Pow(v, .8), z = aft - .022 - deep * u; return C(s * (.0110 - .0040 * u), y, z); }, C(s, 0, 0), (u, v) => v < .35 ? tar : OAK, (u, v) => .95 + .10 * u); m.Stick(new[] { C(0, -.120, aft - .022), C(0, .390, aft - .022) }, new[] { .0150, .0170 }, OAK, t => 1.1, 6);
            foreach (double y in new[] { .060, .270 }) Fittings.Drum(m, C(0, y - .012, aft - .022), C(0, 1, 0), .024, .0215, .0215, IRON, 9); m.Stick(new[] { C(0, .395, aft - .030), C(.010, .415, aft + .100), C(.030, .400, aft + .250) }, new[] { .0145, .0125, .0110 }, PALE, t => 1.1, 7);
            // the oars lie along the sides, a coil of rope on the deck before, a pail, fenders over the rail
            foreach (int s in new[] { -1, 1 }) { Ornaments.Put(m, o => Oar(o, -.50, .54, .32, .0150, .0400, PALE, teal), C(s * .185, SEAT + .019, -.04), 1, s * OARS + Math.PI / 2); Lock(m, FISHER, .42, s); foreach (double t in new[] { .26, .52, .74 }) { var p = FISHER.Skin(t, 1, s); double x = p[0] + s * .032; m.Stick(new[] { C(p[0] - s * .010, p[1] + .018, p[2]), C(x - s * .008, p[1] + .010, p[2]), C(x, p[1] - .030, p[2]) }, new[] { .0045, .0045, .0045 }, hemp, q => .9, 4); m.Stick(new[] { C(x, p[1] - .035, p[2]), C(x, p[1] - .055, p[2]), C(x, p[1] - .100, p[2]), C(x, p[1] - .150, p[2]), C(x, p[1] - .172, p[2]) }, new[] { .0120, .0250, .0290, .0250, .0110 }, hemp, q => q * 11 % 1 < .5 ? 1.05 : .80, 9); } }
            Coil(m, C(.010, FISHER.Sheer(.87) - .002, FISHER.Z(.87, 1)), .0560, .0095, hemp); Ornaments.Put(m, q => { Fittings.Drum(q, C(0, 0, 0), C(0, 1, 0), .085, .038, .048, OAK, 13, C(.06, .04, .03)); foreach (double y in new[] { .018, .066 }) Fittings.Drum(q, C(0, y - .004, 0), C(0, 1, 0), .008, .0405 + y * .10, .0415 + y * .10, IRON, 13); }, C(-.115, HOLD + .004, .205), 1);

            // the mast in the bench that holds it, its gilded ball, the stays
            m.Stick(new[] { C(0, HOLD - .02, MAST), C(0, .70, MAST), C(0, 1.25, MAST), C(0, TOP, MAST) }, new[] { .0330, .0320, .0270, .0190 }, OAK, t => .95 + .15 * t, 11); Fittings.Drum(m, C(0, SEAT - .002, MAST), C(0, 1, 0), .026, .0480, .0440, DARK, 12); Fittings.Drum(m, C(0, TOP - .150, MAST), C(0, 1, 0), .030, .0245, .0235, IRON, 11); Ornaments.Egg(m, C(0, TOP + .020, MAST), C(.0260, .0240, .0260), C(.86, .55, .12), 10, 7);
            void Stay(double[] a, double[] b) => m.Stick(new[] { a, b }, new[] { .0046, .0046 }, hemp, t => .95, 5); double[] mast = C(0, TOP - .130, MAST); Stay(mast, Up(bow, .055)); foreach (int s in new[] { -1, 1 }) { Stay(mast, Up(FISHER.Skin(.36, 1, s), .012)); Stay(mast, Up(FISHER.Skin(.66, 1, s), .012)); }

            // the sail: laced to the mast, spread on its boom, five bands of cloth; the wind stands in it
            double[] side = C(OUT[2], 0, -OUT[0]); double foot = .500, head = TOP - .190; double[] Cloth(double u, double v)
            {
                double chord = .024 + (REACH - .050) * Math.Pow(1 - v, .92), belly = .115 * Math.Sin(Math.PI * Math.Pow(u, .72)) * Math.Pow(1 - v, .6) * Math.Min(1, .15 + 3.2 * v), y = foot + (head - foot) * v + .030 * u * (1 - v) - .020 * Math.Sin(Math.PI * u) * Math.Pow(1 - v, 6); double r = .036 + u * chord; return C(OUT[0] * r + side[0] * belly, y, MAST + OUT[2] * r + side[2] * belly);
            }
            for (int band = 0; band < 5; band++) { int b = band; Trinkets.Sheet(m, 8, 3, (u, v) => Cloth(u, (b + v) / 5.0), (u, v) => Dim(b % 2 == 1 ? stripe : CLOTH, .93 + .07 * ((int)(u * 8 + .5) & 1)), .80); }
            var leech = new double[13][]; var hem = new double[9][]; for (int k = 0; k < 13; k++) leech[k] = Cloth(1, k / 12.0); for (int k = 0; k < 9; k++) hem[k] = Cloth(k / 8.0, 0); m.Stick(leech, Same(13, .0050), hemp, t => 1, 4); m.Stick(hem, Same(9, .0050), hemp, t => 1, 4);
            for (int k = 0; k < 9; k++) { double v = .02 + .95 * k / 8; var p = Cloth(.01, v); var ring = new double[8][]; for (int i = 0; i < 8; i++) { double w = 2 * Math.PI * i / 7; ring[i] = C(p[0] * .30 + Math.Cos(w) * .0360, p[1] + .004 * Math.Sin(w), MAST + (p[2] - MAST) * .30 + Math.Sin(w) * .0360); } m.Stick(ring, Same(8, .0042), hemp, t => 1.05, 4); }
            for (int k = 1; k < 7; k++) { var p = Cloth(k / 7.0, .10); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(p[0] + s * side[0] * .003, p[1], p[2] + s * side[2] * .003), C(p[0] + s * side[0] * .012, p[1] - .055, p[2] + s * side[2] * .012) }, new[] { .0032, .0026 }, hemp, t => 1.1, 4); }
            double[] Boom(double r, double y) => C(OUT[0] * r, y, MAST + OUT[2] * r); m.Stick(new[] { Boom(.030, foot - .040), Boom(REACH * .5, foot - .034), Boom(REACH + .020, foot - .012) }, new[] { .0180, .0190, .0135 }, OAK, t => 1.1, 8); m.Stick(new[] { Boom(REACH * .62, foot - .040), C(-.300, .400, .400), Up(FISHER.Skin(.70, 1, -1), .012) }, new[] { .0046, .0046, .0046 }, hemp, t => 1, 5);
            Ornaments.Put(m, q => Herds.Pennon(q, C(0, 0, 0), .115, .270, C(.720, .330, .060)), C(0, TOP - .002, MAST), 1, Math.Atan2(OUT[0], OUT[2]));
        }
        static double[] Same(int n, double r) { var a = new double[n]; for (int k = 0; k < n; k++) a[k] = r; return a; }
        static void Ring(Sculpt m, double[] o, double r, double thick) { var at = new double[11][]; for (int k = 0; k < 11; k++) { double w = 2 * Math.PI * k / 10; at[k] = C(o[0] + Math.Cos(w) * r, o[1] + Math.Sin(w) * r, o[2]); } m.Stick(at, Same(11, thick), IRON, t => 1.6, 5); }
    }
}
