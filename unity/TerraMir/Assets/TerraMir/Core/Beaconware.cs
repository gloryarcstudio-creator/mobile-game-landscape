// Step U1277: models for the evenings at the lighthouse (Core/Beaconlife): the ships of Core/Beaconing for the shelf «Корабли маяка», each in its colours and with what it carries, and the picture for «Занятия».
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // what lies on the deck of each (own_sr_…)
        public static readonly int[] CARGOAT = { 3, 1, 2, 4, 5, 2, 1, 0 };
        // such a ship under sail; its hull stands on the shelf, size: of the game's own
        static void Sailing(Sculpt m, int kind, double size, double yaw, double low)
        {
            var c = Beaconing.CRAFTS[kind]; var b = new Shipbook { Step = Shipbook.ALL, Side = c.Side, Band = c.Band }; var at = C(-.70 * size * Math.Sin(yaw), low, -.70 * size * Math.Cos(yaw)); void On(string name, double[] o, double[] dye = null) { double x = o[0] * Math.Cos(yaw) + o[2] * Math.Sin(yaw), z = -o[0] * Math.Sin(yaw) + o[2] * Math.Cos(yaw); Toy(m, name, C(at[0] + x * size, at[1] + o[1] * size, at[2] + z * size), size, yaw, 0, 0, dye); }
            double mast = Skiffs.Along(Skiffs.MASTAT); On(b.Model, C(0, 0, 0)); On("own_sy_mast", C(0, 0, 0)); On("own_sy_ropes", C(0, 0, 0)); On("own_sy_sail", C(0, Skiffs.YARDAT, mast + .036), C(.93, .86, .71)); On("own_sy_stripes", C(0, Skiffs.YARDAT, mast + .036), b.Paint(Skiffs.STRAKES - 1)); On("own_sy_pennant", C(0, Skiffs.MASTTOP - .050, mast), b.Paint(Skiffs.STRAKES - 2)); On("own_sr_" + CARGOAT[kind], C(0, 0, 0));
        }
        static void Beaconship(Sculpt m, int kind) => Sailing(m, kind, .52, Math.PI / 2 - .95, 0);

        // a small lighthouse on its rock, its lamp lit, and a ship that has found the way
        static void Toybeacon(Sculpt m)
        {
            Toysea(m, 1277); int first = m.Count; Toy(m, "own_reef_1", C(-.17, -.020, -.08), .46, .7); for (int k = first; k < m.Count; k++) m.Pos[k * 3 + 1] = Math.Max(-.060, m.Pos[k * 3 + 1]);      // its foot ends in the dish
            double[] white = C(.90, .84, .73), red = C(.62, .085, .050), dark = C(.10, .085, .080), lamp = C(1.5, 1.02, .42), roof = C(.055, .300, .320); double x = -.18, z = -.08, y = .115;
            Posed(m, C(x, y, z), C(0, 1, 0), C(0, 0, 1), q =>
            {
                Turn(q, new[,] { { 0, 0 }, { .088, 0 }, { .092, .012 }, { .084, .022 }, { .080, .080 }, { .0785, .082 }, { .073, .160 }, { .0715, .162 }, { .066, .240 }, { .0645, .242 }, { .060, .312 }, { 0, .312 } }, 20, (k, w) => k < 4 ? Lit(C(.42, .38, .34), .9 + .2 * Math.Sin(w * 9)) : k is 5 or 6 or 9 or 10 ? red : white);
                Turn(q, new[,] { { 0, .306 }, { .094, .306 }, { .098, .314 }, { .094, .324 }, { 0, .324 } }, 20, (k, w) => dark); for (int k = 0; k < 10; k++) { double a = k * Math.PI / 5; q.Stick(new[] { C(.089 * Math.Sin(a), .322, .089 * Math.Cos(a)), C(.089 * Math.Sin(a), .362, .089 * Math.Cos(a)) }, new[] { .0034, .0034 }, dark, t => 1, 5); } var ring = new double[21][]; for (int k = 0; k <= 20; k++) ring[k] = C(.089 * Math.Sin(k * Math.PI / 10), .363, .089 * Math.Cos(k * Math.PI / 10)); var thick = new double[21]; for (int k = 0; k < 21; k++) thick[k] = .0042; q.Stick(ring, thick, dark, t => 1, 5);
                Turn(q, new[,] { { 0, .322 }, { .050, .322 }, { .052, .330 }, { .052, .398 }, { .050, .404 }, { 0, .404 } }, 18, (k, w) => lamp, (k, w) => 1); for (int k = 0; k < 6; k++) { double a = k * Math.PI / 3 + .3; q.Stick(new[] { C(.054 * Math.Sin(a), .322, .054 * Math.Cos(a)), C(.054 * Math.Sin(a), .404, .054 * Math.Cos(a)) }, new[] { .0040, .0040 }, dark, t => 1, 5); }
                Turn(q, new[,] { { 0, .400 }, { .072, .400 }, { .074, .406 }, { .052, .436 }, { .026, .462 }, { .008, .478 }, { .010, .490 }, { .006, .500 }, { 0, .502 } }, 18, (k, w) => k < 2 ? dark : k < 6 ? roof : C(.72, .46, .12));
            });
            Sailing(m, 0, .235, Math.PI / 2 - .9, .020 - .385 * .235);
        }
    }
}
