// Step U1259: the carved figures for the bow of the player's boat (Core/Ownboat): one lies in each of the chests that are buried on the shores (Core/Hoards). Each is an animal of the valley, carved and painted, on a scroll that grows out of
// the stem. They stand in the frame of the boat (Core/Skiffs, FERRY), so that one is drawn with the same matrix as the hull.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Figureheads
    {
        public static readonly string[] NAMES = { "Ласточка", "Конь", "Орлица", "Сова", "Северный олень", "Попугай", "Лебедь", "Львица", "Дельфин" };      // in the order of the lands: the home island, then Voyage.LANDS
        public static int Count => NAMES.Length;
        public static string Model(int k) => "own_fh_" + k;
        public static readonly double[] FOOT = { 0, .300, 1.030 };      // the middle of a figure's foot in the frame of the boat
        public const double TALL = .30;
    }

    public static partial class Herds
    {
        static readonly double[] CARVEN = { .395, .190, .068 }, GILDED = { .860, .520, .090 };
        // the scroll: out of the stem under the rail, forwards and up, rolled in at its end; gilt along its back
        static void Bowscroll(Sculpt m, double[] band)
        {
            double tone(double t) => 1 + .05 * Math.Sin(t * 40); var at = new List<double[]>(); var wide = new List<double>(); void To(double y, double z, double r) { at.Add(C(0, y, z)); wide.Add(r); }
            To(.168, .858, .019); To(.192, .905, .024); To(.218, .948, .027); To(.240, .990, .027); To(.256, 1.032, .024); To(.262, 1.072, .020); double cy = .236, cz = 1.076; for (int k = 1; k <= 20; k++) { double a = Math.PI / 2 - k * .42, r = .027 * (1 - k / 24.0) + .003; To(cy + Math.Sin(a) * r, cz + Math.Cos(a) * r, .0155 - .0004 * k); }
            m.Stick(at, wide, CARVEN, tone, 12); foreach (int side in new[] { -1, 1 })
            {
                Orb(m, C(side * .0150, cy, cz), .0100, .0105, .0105, d => GILDED, 12, 8); var leaf = new List<double[]>(); var thin = new List<double>(); for (int k = 0; k <= 10; k++) { double t = k / 10.0; leaf.Add(C(side * (.0225 - .0035 * t), .196 + .062 * Math.Sin(t * 1.5), .900 + .150 * t)); thin.Add(.0048 * Math.Sin(Math.PI * (.12 + .84 * t)) + .0012); }
                m.Stick(leaf, thin, GILDED, t => 1, 7);
            }
            // the foot on which the figure stands, with a painted band
            Ornaments.Put(m, q => Turn(q, new[,] { { .0420, -.0340 }, { .0440, -.0280 }, { .0440, -.0160 }, { .0380, -.0120 }, { .0380, -.0040 }, { .0410, -.0010 }, { .0390, .0020 }, { 0, .0020 } }, 24, (k, w) => k < 3 ? band : k is 4 or 5 ? GILDED : CARVEN), C(0, .290, 1.022), 1);
        }
        // a gilt hoop where a head ends in the wood
        static void Bowhoop(Sculpt m, double[] o, double[] up, double r, double flat) => Posed(m, o, up, C(0, -up[2], up[1]), q => Turn(q, new[,] { { r * .94, -.012 }, { r * 1.06, -.010 }, { r * 1.10, 0 }, { r * 1.06, .010 }, { r * .94, .012 } }, 26, (k, w) => GILDED, null, flat));
        public static void Figurehead(Sculpt m, int nth)
        {
            double[] TEAL = { .022, .290, .315 }, RED = { .500, .085, .040 }, BLUE = { .030, .125, .370 }, CREAM = { .880, .760, .540 }; Bowscroll(m, nth is 0 or 5 ? CREAM : nth is 1 or 7 ? TEAL : nth is 2 or 4 ? RED : nth is 3 ? TEAL : BLUE); const double Y = .290, Z = 1.022; double[] old = { 1.02, .93, .80 };      // the varnish of years
            void Head(string name, double[] at, double size, double yaw, double lean, double roll = 0) => Toy(m, name, at, size, yaw, lean, roll, old); void Post(double[] to, double r) => m.Stick(new[] { C(0, Y - .002, Z), C(0, Y + (to[1] - Y) * .5, Z + (to[2] - Z) * .40), to }, new[] { r * 1.3, r, r * .85 }, CARVEN, t => 1, 10);
            switch (nth)
            {
                case 0: Head("swallow", C(0, Y + .070, Z + .050), 1.30, 0, -.42); Post(C(0, Y + .066, Z + .046), .012); break;
                case 1: Head("own_brn_bayhead", C(0, Y + .070, Z - .012), .70, 0, .16); Bowhoop(m, C(0, Y + .030, Z - .006), C(0, .96, .20), .046, 1.1); break;
                case 2: Head("hpy_body", C(0, Y, Z + .006), .58, 0, .34); Head("hpy_head", C(0, Y + .155, Z + .064), .64, 0, .10); break;
                case 3: Head("owl", C(0, Y + .014, Z + .006), .78, 0, .22); break;
                case 4: Head("own_rdr_bull", C(0, Y + .050, Z + .004), .47, 0, -.42); Bowhoop(m, C(0, Y + .016, Z + .002), C(0, 1, .05), .040, 1); break;
                case 5: Head("mcw_body", C(0, Y + .088, Z + .030), .56, 0, -.80); Head("mcw_fold", C(0, Y + .088, Z + .030), .56, 0, -.80); Post(C(0, Y + .050, Z + .030), .012); break;
                case 6: Head("swan", C(0, Y + .002, Z + .010), .80, 0, .06); break;
                case 7: Head("lns_head", C(0, Y + .088, Z + .020), .62, -Math.PI / 2, 0, .16); m.Stick(new[] { C(0, Y - .002, Z), C(0, Y + .040, Z - .004), C(0, Y + .086, Z + .010) }, new[] { .040, .043, .050 }, C(.560, .310, .105), t => 1, 16); Bowhoop(m, C(0, Y + .020, Z - .002), C(0, 1, 0), .044, 1); break;
                default: Head("dolphin", C(0, Y + .092, Z + .036), .58, 0, -.66); Post(C(0, Y + .066, Z + .030), .014); break;
            }
        }
    }
}
