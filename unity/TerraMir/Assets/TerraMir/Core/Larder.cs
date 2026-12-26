// Step U910: what the decorations of other seasons need, now that the summer never ends: a head of cabbage, the chopped cabbage in the trough and in the tub, the chopper; a ski, a pole, a piece of track; a pumpkin, green
// and ripe; what a finished basket is filled with. Each stands on y 0 unless it is held in the hands.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Larder
    {
        public static readonly string[] MADE = { "rs_cab_head", "rs_cab_cut", "rs_cab_tub", "rs_cab_knife", "rs_ski_red", "rs_ski_blue", "rs_ski_pole", "rs_ski_track", "rs_pmk_green", "rs_pmk_ripe" };
        public static readonly string[] FILLS = { "rs_bsk_flowers", "rs_bsk_berries", "rs_bsk_apples" };      // Core/Weaving, Ware.F
        public static readonly double[] TROUGH = { -.10, .098, .12 }, TUB = { .20, 0, .06 };                   // the middle of the trough's top, and of the tub's foot
        public const double TUB_HIGH = .300, TUB_FOOT = .130, TUB_RIM = .150;
    }

    public static partial class Herds
    {
        static readonly double[] CHOPPED = { .60, .78, .34 }, CHOPLEAF = { .36, .60, .16 }, SKIRED = { .60, .050, .038 }, SKIBLUE = { .040, .200, .56 }, GOURDLEAF = { .16, .34, .050 }, RIPEGOURD = { .92, .30, .020 }, YOUNGGOURD = { .30, .46, .080 };

        // a tight head in leaves that lie one over another, their edges and veins paler, and a few loose ones under it
        static void CabbageHead(Sculpt m)
        {
            const double R = .058, Y = .054; Orb(m, C(0, Y, 0), R * .97, R * .93, R * .97, y => Lit(CHOPPED, .72 + .2 * y), 14, 9);
            void Leaf(double a, double wide, double from, double to, double off, double curl, double[] c) => Plate(m, 6, 8, (s, t) =>
            {
                double u = 1 - s * 2, w = a + u * wide * Math.Sqrt(Math.Max(0, 1 - Math.Pow(1 - t, 3))) * (1 - .25 * t), p = from + (to - from) * t, edge = Math.Max(Math.Pow(Math.Abs(u), 4), Math.Pow(1 - t, 5)), r = R * (off + curl * edge + .02 * Math.Sin(u * 9) * edge);
                return C(r * Math.Sin(p) * Math.Cos(w), Y + r * .96 * Math.Cos(p), r * Math.Sin(p) * Math.Sin(w));
            }, (s, t) => .0010, (s, t, up) => { double u = Math.Abs(1 - s * 2), vein = u < .12 ? .42 : .16 * Math.Pow(.5 + .5 * Math.Cos((t * 5 - u * 2.4) * Math.PI * 2), 6); return Lit(Mix(c, CHOPPED, Math.Min(1, vein + .35 * Math.Pow(u, 4))), .86 + .2 * (1 - t)); });
            for (int k = 0; k < 5; k++) Leaf(k * 2.513, 1.05, .10 + .07 * k, 2.35, 1.02 + .012 * k, .10, Mix(CHOPLEAF, CHOPPED, .55 - .09 * k)); for (int k = 0; k < 4; k++) Leaf(k * 1.571 + .4, .72, 1.05, 2.75, 1.16, .55, CHOPLEAF);
        }

        // shreds that lie every way on a low dome, rx by rz, high in the middle
        static void Shreds(Sculpt m, double rx, double rz, double high, int n, int seed)
        {
            Orb(m, C(0, 0, 0), rx, high, rz, y => Lit(CHOPPED, .62 + .2 * y), 16, 7);
            for (int k = 0; k < n; k++)
            {
                double a = k * 2.39996 + seed, u = Math.Sqrt((k + .5) / n) * .92, x = rx * u * Math.Cos(a), z = rz * u * Math.Sin(a), y = high * Math.Sqrt(1 - u * u), w = Math.PI * 2 * Sculpt.Dice(k, seed), half = .012 + .010 * Sculpt.Dice(k, seed + 1), dx = Math.Cos(w) * half, dz = Math.Sin(w) * half;
                m.Stick(new[] { C(x - dx, y - .002, z - dz), C(x + dz * .3, y + .006, z - dx * .3), C(x + dx, y - .001, z + dz) }, new[] { .0022, .0030, .0020 }, k % 4 == 0 ? CHOPLEAF : CHOPPED, t => .9 + .3 * Sculpt.Dice(k, seed + 2), 4);
            }
        }
        static void CutCabbage(Sculpt m) => Shreds(m, .150, .074, .046, 64, 9101);
        static void TubCabbage(Sculpt m) => Shreds(m, .126, .126, .030, 60, 9102);

        // the open tub, its lid with the stone that will press on it, the hollow trough: instead of the page's cylinders and boxes
        internal static void CabbageTools(Sculpt m)
        {
            double[] wood = C(.42, .215, .080), dark = C(.235, .125, .046); double R(double t) => Larder.TUB_FOOT + (Larder.TUB_RIM - Larder.TUB_FOOT) * t;
            Ornaments.Put(m, s => { Staves(s, R, 0, Larder.TUB_HIGH, 18, wood, .0110, .022, dark, 9104); foreach (double y in new[] { .055, .245 }) Hoop(s, R, 0, Larder.TUB_HIGH, y, .0105, .0032, WROUGHT); }, C(Larder.TUB[0], 0, Larder.TUB[2]), 1);
            Ornaments.Put(m, s => Planked(s, .128, .004, .020, 5, C(.46, .245, .092), 9105), C(.40, 0, -.22), 1, .5); Orb(m, C(.40, .052, -.22), .058, .036, .050, y => Lit(C(.27, .265, .245), .85 + .25 * y), 14, 8);
            Plate(m, 14, 10, (s, t) => { double x = 1 - s * 2, z = t * 2 - 1, up = Math.Max(Math.Pow(Math.Abs(x), 6), Math.Pow(Math.Abs(z), 3.2)); return C(Larder.TROUGH[0] + .192 * x * (.94 + .06 * up), .078 + .066 * up, Larder.TROUGH[2] + .112 * z * (.86 + .14 * up)); }, (s, t) => .0075, (s, t, up) => up < 0 ? Lit(dark, 1.25) : Lit(wood, .92 + .12 * Math.Sin(t * 40 + s * 3)));
        }

        // held upright: the half moon of its blade below, the crosswise handle on top
        static void CabbageKnife(Sculpt m)
        {
            Plate(m, 10, 3, (s, t) => { double x = s * 2 - 1; return C(x * .056, -.030 + .020 * x * x * (1 - t) + .046 * t, 0); }, (s, t) => .0006 + .0024 * Ease(0, .6, t), (s, t, up) => t < .2 ? KEEN : t < .4 ? BURNISH : Lit(WROUGHT, 1.7));
            Helve(m, C(0, .1300, 0), C(0, .0080, 0), .0066, C(.40, .225, .092)); Helve(m, C(-.0420, .1300, 0), C(.0420, .1300, 0), .0074, C(.46, .275, .115));
        }

        // along z, its tip turned up in front
        static void Ski(Sculpt m, double[] c)
        {
            Plate(m, 2, 14, (s, t) => { double z = -.17 + .345 * t, tip = Math.Max(0, (t - .80) / .20); return C((1 - s * 2) * (.0135 * (1 - .75 * tip * tip) - .0015 * Math.Sin(Math.PI * t)), .0040 + .0340 * tip * tip, z - .006 * tip * tip); }, (s, t) => .0026, (s, t, up) => up < 0 ? C(.72, .66, .50) : Math.Abs(s - .5) < .1 ? Lit(c, 1.6) : t > .44 && t < .60 ? C(.86, .84, .78) : c);
            Beam(m, C(0, .0095, .010), C(.0095, .0042, .024), DARKWOOD, 9103, 1);
        }
        static void RedSki(Sculpt m) => Ski(m, SKIRED);
        static void BlueSki(Sculpt m) => Ski(m, SKIBLUE);
        // a unit long: from its point to its grip (M4.Stick lays it from the snow to the hand)
        static void SkiPole(Sculpt m)
        {
            m.Stick(new[] { C(0, 0, 0), C(0, .06, 0), C(0, .84, 0) }, new[] { .0014, .0036, .0044 }, C(.055, .060, .070), t => 1.1, 7); m.Stick(new[] { C(0, .83, 0), C(0, .90, 0), C(0, 1.02, 0) }, new[] { .0068, .0080, .0074 }, SKIRED, t => .9 + .2 * t, 8);
            for (int k = 0; k < 8; k++) { double a = Math.PI * k / 4, b = Math.PI * (k + 1) / 4; m.Stick(new[] { C(.026 * Math.Cos(a), .100, .026 * Math.Sin(a)), C(.026 * Math.Cos(b), .100, .026 * Math.Sin(b)) }, new[] { .0030, .0030 }, C(.10, .105, .12), t => 1.2, 5); if (k % 2 == 0) m.Stick(new[] { C(0, .112, 0), C(.026 * Math.Cos(a), .100, .026 * Math.Sin(a)) }, new[] { .0022, .0022 }, C(.10, .105, .12), t => 1, 4); }
        }
        // what a ski leaves in the snow: a groove in shade, a unit long
        static void SkiTrack(Sculpt m) { int f = m.Count; double[] up = C(0, 1, 0), c = C(.42, .52, .66); foreach (int z in new[] { -1, 1 }) foreach (int x in new[] { -1, 1 }) m.Corner(C(.0095 * x, 0, .5 * z), up, c, x < 0 ? .86 : 1.1); m.Face(f, f + 2, f + 1); m.Face(f + 1, f + 2, f + 3); }

        // a pumpkin .07 across the middle with its leaves: green stripes while it grows
        static void Gourd(Sculpt m, double[] skin, double[] furrow, double[] stalk)
        {
            const double R = .070; Turn(m, new[,] { { 0, .006 }, { .34 * R, .001 }, { .72 * R, .16 * R }, { .97 * R, .56 * R }, { R, .84 * R }, { .90 * R, 1.18 * R }, { .60 * R, 1.44 * R }, { .26 * R, 1.44 * R }, { 0, 1.34 * R } }, 32, (k, w) => Lit(Mix(skin, furrow, .75 * Math.Pow(.5 - .5 * Math.Cos(w * 8), 3)), .80 + .045 * k), (k, w) => k == 0 || k == 8 ? 1 : 1 - .11 * Math.Pow(.5 - .5 * Math.Cos(w * 8), 2));
            m.Stick(new[] { C(0, 1.30 * R, 0), C(.002, 1.62 * R, .001), C(.012, 1.86 * R, .004) }, new[] { .0115, .0070, .0078 }, stalk, t => .9 + .3 * t, 6);
            for (int k = 0; k < 4; k++) { double a = k * 1.571 + .5; Lock(m, C(.050 * Math.Cos(a), .012, .050 * Math.Sin(a)), Sculpt.Unit(C(Math.Cos(a), .34, Math.Sin(a))), Sculpt.Unit(C(-Math.Cos(a) * .3, 1, -Math.Sin(a) * .3)), .080, .046, GOURDLEAF, 1 + .14 * (k % 2), .35, true); }
        }
        static void GreenGourd(Sculpt m) => Gourd(m, YOUNGGOURD, C(.13, .28, .045), C(.24, .36, .075));
        static void RipeGourd(Sculpt m) => Gourd(m, RIPEGOURD, C(.60, .13, .008), C(.21, .22, .060));

        // ---- what stands in a finished basket: it is .16 high and .084 wide inside its rim
        static void Lining(Sculpt m, double[] c) => Turn(m, new[,] { { .0790, .1460 }, { .0790, .1540 }, { .0520, .1640 }, { 0, .1680 } }, 18, (k, w) => Lit(c, .8 + .25 * Math.Sin(w * 5 + k)));
        static void BasketFlowers(Sculpt m)
        {
            Lining(m, C(.070, .200, .032)); double[][] c = { C(.90, .86, .80), C(.94, .66, .05), C(.80, .20, .34), C(.46, .30, .74) };
            for (int k = 0; k < 13; k++) { double a = k * 2.39996, u = Math.Sqrt((k + .4) / 13), r = .066 * u; var up = Sculpt.Unit(C(Math.Cos(a) * u * .7, 1, Math.Sin(a) * u * .7)); var o = C(r * Math.Cos(a) * 1.05, .204 - .030 * u * u, r * Math.Sin(a) * 1.05); m.Stick(new[] { C(r * .6 * Math.Cos(a), .155, r * .6 * Math.Sin(a)), o }, new[] { .0022, .0018 }, LEAFGREEN, t => 1, 4); Posy(m, o, up, .0195, c[k % 4], k % 4 == 1 ? C(.42, .17, .03) : C(.94, .70, .08), 7); }
            for (int k = 0; k < 9; k++) { double a = k * .698 + .2; Lock(m, C(.066 * Math.Cos(a), .158, .066 * Math.Sin(a)), Sculpt.Unit(C(Math.Cos(a), .8, Math.Sin(a))), Sculpt.Unit(C(-Math.Cos(a) * .8, 1, -Math.Sin(a) * .8)), .044, .020, LEAFGREEN, 1.1, .35, true); }
        }
        static void BasketBerries(Sculpt m)
        {
            Lining(m, C(.34, .014, .020)); for (int k = 0; k < 24; k++) { double a = k * 2.39996, u = Math.Sqrt((k + .3) / 24), r = .068 * u; Strawberry(m, C(r * Math.Cos(a), .186 - .022 * u * u, r * Math.Sin(a)), Sculpt.Unit(C(Math.Cos(a * 1.7), -.35 - .5 * u, Math.Sin(a * 1.7))), .0125, .0200, k, k % 3 == 0); }
        }
        static void BasketApples(Sculpt m)
        {
            Lining(m, C(.22, .075, .020)); for (int k = 0; k < 11; k++) { double a = k * 2.39996 + .4, u = Math.Sqrt((k + .2) / 11), r = .056 * u; Apple(m, C(r * Math.Cos(a), .186 - .020 * u * u, r * Math.Sin(a)), .0225, k % 3 == 1 ? C(.72, .20, .034) : RIPE, k % 3 == 1 ? C(.86, .60, .14) : SUNNYSIDE, 40 + k * 3); }
        }
    }
}
