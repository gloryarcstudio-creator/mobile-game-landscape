// Step U1261: what a ship brings when it comes back to the yard it was built on: it lies on the deck between the helmsman and the mast. Crates of apples, casks of fish, sacks of flour, cheeses, rolls of sailcloth, timber.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const int CARGOES = 6;
        // the picture of the news: such a ship under sail
        static void Toyshipback(Sculpt m)
        {
            Toysea(m, 31); const double S = .385, YAW = -Math.PI / 2 + .55; var b = new Shipbook { Step = Shipbook.ALL, Side = 0, Band = 1 }; var at = C(-.70 * S * Math.Sin(YAW), .020 - .385 * S, -.70 * S * Math.Cos(YAW)); void On(string name, double[] o, double[] dye = null) { double x = o[0] * Math.Cos(YAW) + o[2] * Math.Sin(YAW), z = -o[0] * Math.Sin(YAW) + o[2] * Math.Cos(YAW); Toy(m, name, C(at[0] + x * S, at[1] + o[1] * S, at[2] + z * S), S, YAW, 0, 0, dye); }
            double mast = Skiffs.Along(Skiffs.MASTAT); On(b.Model, C(0, 0, 0)); On("own_sy_mast", C(0, 0, 0)); On("own_sy_ropes", C(0, 0, 0)); On("own_sy_sail", C(0, Skiffs.YARDAT, mast + .036), C(.93, .86, .71)); On("own_sy_stripes", C(0, Skiffs.YARDAT, mast + .036), b.Paint(Skiffs.STRAKES - 1)); On("own_sy_pennant", C(0, Skiffs.MASTTOP - .050, mast), b.Paint(Skiffs.STRAKES - 2)); On("own_sr_0", C(0, 0, 0));
        }
        // a whole cheese in its rind
        static void Cheesewheel(Sculpt m, double[] o, double r, double h, double[] c) => Posed(m, o, C(0, 1, 0), C(0, 0, 1), q => Turn(q, new[,] { { 0, 0 }, { r * .90, 0 }, { r, h * .18 }, { r * 1.02, h * .5 }, { r, h * .82 }, { r * .90, h }, { r * .90, h }, { r * .30, h * 1.01 }, { 0, h * 1.01 } }, 20, (k, w) => k > 5 ? Lit(c, 1.12) : Lit(c, k == 3 ? 1.0 : .86)));
        static void Cargo(Sculpt m, int kind)
        {
            double y = Skiffs.Deckat(.27) + .004; const double Z = .345; switch (kind)
            {
                case 0: Fruitcrate(m, C(-.115, y, Z), .12, 12601, C(.760, .090, .040), C(.880, .460, .070), .0245); Fruitcrate(m, C(.100, y, Z + .050), -.10, 12602, C(.420, .560, .090), C(.700, .600, .110), .0245); Crate(m, C(-.010, y + .088, Z + .030), .080, .036, .062, .30, 12603, false); break;
                case 1: foreach (var o in new[] { C(-.130, .070, 1), C(.020, .066, 2), C(.155, .060, 3) }) Garrison.Cask(m, o[0], y, Z + .03 * o[2] - .03, o[1], o[1] * 2.5, o[2] * 7); break;
                case 2: foreach (var o in new[] { C(-.140, 0, 0), C(-.030, .03, 1), C(.085, .01, 2), C(-.080, .115, 3), C(.030, -.095, 4) }) Sack(m, C(o[0], y, Z + o[1]), .054 - .004 * (o[2] % 3), .140 - .012 * (o[2] % 2), 12610 + o[2], Mix(SHEETED, SACKING, .25 * o[2] % 1)); break;
                case 3: Crate(m, C(-.090, y, Z), .110, .030, .085, .06, 12620, false); Cheesewheel(m, C(-.140, y + .061, Z + .005), .056, .046, C(.86, .58, .16)); Cheesewheel(m, C(-.138, y + .108, Z), .050, .040, C(.78, .30, .11)); Cheese(m, C(-.062, y + .061, Z - .030), 1.25, .85, .070, .044, C(.92, .70, .26), 12622); Cheesewheel(m, C(.112, y, Z + .030), .066, .056, C(.90, .66, .24)); Cheesewheel(m, C(.110, y + .057, Z + .028), .052, .042, C(.86, .58, .16)); break;
                case 4: for (int k = 0; k < 5; k++) { double x = k < 3 ? -.105 + .078 * k : -.066 + .078 * (k - 3), up = y + .036 + (k < 3 ? 0 : .064); var c = new[] { C(.90, .84, .70), C(.050, .340, .350), C(.720, .300, .300), C(.88, .64, .22), C(.90, .84, .70) }[k]; ClothRoll(m, C(x, up, Z - .130 + .012 * (k % 2)), C(x, up, Z + .130 + .010 * (k % 3)), .0355, c, CREAM); } break;
                default: for (int k = 0; k < 9; k++) { int row = k < 4 ? 0 : k < 7 ? 1 : 2, i = k < 4 ? k : k < 7 ? k - 4 : k - 7; double r = .0265, x = (i - (3 - row) * .5) * r * 2.05, up = y + r + row * r * 1.76; Timber(m, C(x, up, Z - .165 - .012 * Sculpt.Dice(k, 12630)), C(x, up, Z + .150 + .020 * Sculpt.Dice(k, 12631)), r, r * .95, 12632 + k, null, .10, 7); } break;
            }
        }
    }
}
