// Step U1262: the fish of the far shores (Core/Catch): each lives by one land only, and whoever wants to meet it must sail there. Made like the other fish of the strait (Core/Catchfish): all face +z, larger than life.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        internal static void Farlanded(Sculpt m, int k) { switch (k) { case 0: Gilthead(m); break; case 1: Codfish(m); break; case 2: Salmon1(m); break; case 3: Wolffish(m); break; case 4: Snapper(m); break; case 5: Lumpfish(m); break; case 6: Parrotbeak(m); break; default: Disc8(m); break; } }
        // where the water seethes: fish of three shores leap out of it
        static void Toyshoal(Sculpt m)
        {
            Toysea(m, 23); double[] foam = C(.86, .94, .93); void Ring(double x, double z, double r, double thick) { var p = new double[25][]; for (int k = 0; k <= 24; k++) { double a = 2 * Math.PI * k / 24; p[k] = C(x + r * Math.Cos(a), .010 + .003 * Math.Sin(a * 3), z + r * Math.Sin(a)); } m.Stick(p, Even(25, thick), foam, t => 1, 5); }
            Ring(-.215, .100, .060, .0060); Ring(-.215, .100, .108, .0040); Ring(.220, .120, .062, .0060); Ring(.220, .120, .112, .0040); Ring(.030, -.220, .060, .0050); Toy(m, "own_fsh_20", C(-.020, .300, -.060), 1.50, 1.35, -.50); Toy(m, "own_fsh_16", C(.235, .140, .125), 1.15, 1.25, .88); Toy(m, "own_fsh_21", C(-.235, .110, .130), 1.25, 1.70, -1.05);
            for (int k = 0; k < 16; k++) { double a = k * 2.4, r = .03 + .05 * Sculpt.Dice(k, 1716), x = (k % 2 == 0 ? -.215 : .220) + r * Math.Cos(a), z = (k % 2 == 0 ? .100 : .120) + r * Math.Sin(a), q = .008 + .006 * Sculpt.Dice(k, 1717); Orb(m, C(x, .045 + .085 * Sculpt.Dice(k, 1718), z), q, q * 1.2, q, y => C(.66, .86, .92), 8, 6); }
        }
        static double Bell(double x, double at, double wide) { double d = (x - at) / wide; return Math.Exp(-d * d); }

        // a golden bar between its eyes, a dark patch where the gills end
        static void Gilthead(Sculpt m)
        {
            double[] back = C(.10, .145, .19), side = C(.66, .70, .71), pale = C(.94, .93, .90), dark = C(.026, .030, .042), gold = C(.95, .64, .05), rose = C(.88, .46, .36); var h = Trueborn(.185, .0530, .0240, .22); var skin = Shaded(back, side, pale, -.75, -.30, .22, .82);
            h.Draw(m, 24, 4, (u, w) => { double s = Math.Sin(w); return Mix(Mix(skin(u, w), rose, .45 * Bell(u, 5.55, .42) * Bell(s, -.10, .30)), dark, .90 * Bell(u, 5.35, .32) * Bell(s, .50, .22)); }); foreach (double o in new[] { 0, Math.PI }) Tiles(m, h, 1.2, 5.0, o - .95, o + .95, 11, 13, (u, w) => C(.78, .80, .80), (u, w) => C(.58, .62, .64), 1.4, .010, 1710);
            foreach (double w in new[] { .18, .02, -.14, -.30 }) Lined(m, h, 4.9, w, .9, w * .7, 0, .0022, C(.72, .60, .30), 12, .0009); Lined(m, h, 6.95, .72, 6.72, Math.PI / 2, 0, .0098, gold, 8, .0010);
            var fin = Flat2(C(.34, .37, .42), C(.60, .61, .62)); Caudal(m, 0, -.090, .0086, .050, .050, .058, .56, .0042, (s, t) => t > .86 ? dark : Mix(fin(s, t), rose, .25 * (1 - t)), 9); Ridge(m, h, 5.5, 1.4, 1, .024, t => Math.Max(.35, Math.Pow(Math.Sin(Math.PI * Math.Min(1, .16 + .84 * t)), .5)), .6, (s, t) => Math.Abs(t - .55) < .12 ? gold : fin(s, t), 18); Ridge(m, h, 3.1, 1.3, -1, .020, Sail01, .6, fin, 9);
            Fans(m, .0225, -.012, .034, .0050, .060, .008, .016, .0024, Flat2(C(.72, .50, .42), C(.86, .74, .68)), 6, .012); Fans(m, .0085, -.0510, .026, .0036, .030, .006, .005, .0022, fin, 5, .008); Eyed(m, h, 6.45, .40, .0076, C(.94, .78, .30)); Gills(m, h, 5.72, C(.30, .34, .38)); Mouth(m, h, .62, -.44, C(.40, .30, .28));
        }
        // three sails on its back and a whisker on its chin
        static void Codfish(Sculpt m)
        {
            double[] back = C(.20, .155, .070), side = C(.50, .41, .22), pale = C(.93, .90, .82), spot = C(.24, .15, .055); var h = Trueborn(.225, .0400, .0320, .08, 1.14); h.Draw(m, 22, 4, Shaded(back, side, pale, -.55, -.10, .15, .75));
            for (int k = 0; k < 46; k++) { double u = .7 + 6.1 * ((k * .7549) % 1), w = -.12 + 1.45 * ((k * .5698 + .1) % 1); foreach (double q in new[] { w, Math.PI - w }) Oval(m, h, u, q, .0016 + .0020 * Sculpt.Dice(k, 1711), 1.2, k % 4 == 0 ? C(.66, .54, .30) : spot, .0008); } Lined(m, h, 5.75, .62, 3.4, .22, .10, .0030, pale, 9, .0012); Lined(m, h, 3.4, .22, .3, 0, 0, .0030, pale, 9, .0012);
            var fin = Flat2(C(.30, .22, .10), C(.58, .48, .28)); Caudal(m, 0, -.110, .0080, .036, .036, .044, .06, .0046, fin, 9); Ridge(m, h, 5.5, 4.4, 1, .032, Sail01, .7, fin, 8); Ridge(m, h, 4.1, 2.7, 1, .026, Sail01, .7, fin, 9); Ridge(m, h, 2.4, 1.1, 1, .022, Sail01, .7, fin, 8); Ridge(m, h, 3.5, 2.3, -1, .023, Sail01, .7, fin, 8); Ridge(m, h, 2.1, 1.0, -1, .020, Sail01, .7, fin, 7);
            Fans(m, .0300, -.002, .046, .0056, .044, .012, .014, .0028, fin, 7, .006); Fans(m, .0110, -.0390, .060, .0036, .030, .005, .006, .0024, Flat2(pale, C(.76, .66, .46)), 4, .008); Eyed(m, h, 6.55, .52, .0076, C(.82, .70, .36)); Gills(m, h, 5.75, C(.24, .17, .08)); Mouth(m, h, 1.05, -.40, C(.30, .18, .10));
            m.Stick(new[] { C(0, -.0235, .0930), C(0, -.0330, .0945), C(0, -.0410, .0900), C(0, -.0460, .0840) }, new[] { .0022, .0018, .0013, .0005 }, pale, t => .9, 6);
        }
        // silver from the sea, with the first blush of the river and a hook on its jaw
        static void Salmon1(Sculpt m)
        {
            double[] back = C(.030, .130, .150), side = C(.68, .73, .75), pale = C(.94, .94, .92), ink = C(.020, .030, .036), rose = C(.90, .40, .33); var h = Trueborn(.255, .0440, .0300, -.02); var skin = Shaded(back, side, pale, -.60, -.15, .30, .80); h.Draw(m, 24, 4, (u, w) => Mix(skin(u, w), rose, .46 * Bell(Math.Sin(w), .06, .26) * Ease(.3, 1.6, u) * (1 - .6 * Ease(6, 7.5, u))));
            for (int k = 0; k < 40; k++) { double u = .8 + 6.0 * ((k * .7549 + .2) % 1), w = .32 + 1.10 * ((k * .5698 + .1) % 1); foreach (double q in new[] { w, Math.PI - w }) Oval(m, h, u, q, .0015 + .0013 * Sculpt.Dice(k, 1712), 1, ink, .0008); } foreach (double o in new[] { 0, Math.PI }) Tiles(m, h, 1.0, 5.3, o - .55, o + .45, 7, 17, (u, w) => Mix(C(.80, .83, .84), rose, .30 * Bell(Math.Sin(w), .06, .26)), (u, w) => Mix(C(.64, .69, .71), rose, .35 * Bell(Math.Sin(w), .06, .26)), 1.4, .009, 1713);
            var fin = Flat2(C(.15, .20, .23), C(.42, .47, .50)); Caudal(m, 0, -.125, .0088, .050, .050, .052, .26, .0048, fin, 10); Ridge(m, h, 4.7, 3.5, 1, .032, Sail01, .7, fin, 9); m.Stick(new[] { C(0, h.At(1.75, Math.PI / 2)[1] - .002, h.At(1.75, 0)[2]), C(0, h.At(1.6, Math.PI / 2)[1] + .009, h.At(1.45, 0)[2]), C(0, h.At(1.5, Math.PI / 2)[1] + .0095, h.At(1.25, 0)[2]) }, new[] { .0040, .0036, .0020 }, C(.24, .30, .33), t => 1, 7); Ridge(m, h, 2.4, 1.5, -1, .024, Sail01, .7, fin, 8);
            Fans(m, .0280, -.014, .060, .0050, .044, .009, .012, .0028, fin, 6, .008); Fans(m, .0120, -.0420, -.006, .0040, .030, .006, .006, .0024, Flat2(C(.60, .62, .62), C(.80, .80, .78)), 5, .006); Eyed(m, h, 6.72, .34, .0062, C(.88, .82, .50)); Gills(m, h, 5.95, C(.26, .34, .37)); Mouth(m, h, 1.15, -.28, C(.20, .22, .24)); m.Stick(new[] { C(0, -.0060, .1130), C(0, -.0072, .1250), C(0, -.0035, .1312) }, new[] { .0060, .0046, .0018 }, C(.72, .74, .74), t => 1, 8);
        }
        // long like an eel, in stripes, with teeth for shells
        static void Wolffish(Sculpt m)
        {
            double[] back = C(.105, .150, .195), side = C(.32, .40, .46), pale = C(.70, .75, .76), band = C(.040, .058, .088), ivory = C(.95, .92, .80); var h = new Hide(new[,] { { -.150, .000, .0032, .0080, .0080 }, { -.108, .000, .0080, .0160, .0150 }, { -.050, .000, .0140, .0260, .0240 }, { .008, .000, .0190, .0320, .0300 }, { .052, .000, .0230, .0345, .0330 }, { .084, .000, .0265, .0350, .0330 }, { .108, -.001, .0270, .0315, .0290 }, { .125, -.004, .0220, .0230, .0210 }, { .135, -.007, .0120, .0120, .0110 } }); var skin = Shaded(back, side, pale, -.80, -.45, .10, .70);
            double Striped(double z) => .78 * Math.Pow(Math.Max(0, Math.Sin(z * 205 + .6)), 1.4) * Ease(-.15, -.12, z) * (1 - Ease(.070, .098, z)); h.Draw(m, 24, 5, (u, w) => Mix(skin(u, w), band, Striped(h.At(u, 0)[2]) * Ease(-.85, -.1, Math.Sin(w))));
            Func<double, double, double[]> sail(double z0, double z1) => (s, t) => Mix(Mix(back, side, .25 + .6 * t), band, Striped(z0 + (z1 - z0) * s)); Ridge(m, h, 6.2, .25, 1, .024, t => .55 + .45 * Math.Sin(Math.PI * Math.Min(1, .12 + .80 * t)), .5, sail(.112, -.140), 30, .0042); Ridge(m, h, 3.5, .25, -1, .019, Even01, .5, sail(.030, -.140), 18, .0040); Caudal(m, 0, -.146, .0070, .017, .017, .026, -.30, .0044, Flat2(back, side), 7);
            Fans(m, .0250, -.012, .078, .0090, .046, .026, .022, .0034, Flat2(back, C(.44, .52, .56)), 9, .004); Eyed(m, h, 6.75, .78, .0066, C(.80, .76, .40)); Gills(m, h, 5.65, band); Mouth(m, h, 1.15, -.20, C(.16, .07, .07));
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 4; k++) { double u = 7.72 - .22 * k, w = s > 0 ? -.16 : Math.PI + .16; var p = h.At(u, w); m.Stick(new[] { Plus(p, h.Out(u, w), -.0004), C(p[0] + .0024 * s, p[1] + (k % 2 == 0 ? -.0066 : .0056), p[2] + .0012) }, new[] { .0021, .0005 }, ivory, t => 1, 5); }
        }
        // red all over, with a steep brow
        static void Snapper(Sculpt m)
        {
            double[] back = C(.52, .030, .030), side = C(.83, .140, .100), pale = C(.97, .74, .66), wine = C(.30, .012, .020); var h = Trueborn(.200, .0540, .0280, .30, .86); var skin = Shaded(back, side, pale, -.85, -.35, .15, .80); h.Draw(m, 24, 4, skin);
            foreach (double o in new[] { 0, Math.PI }) Tiles(m, h, 1.0, 5.3, o - .95, o + 1.05, 11, 14, (u, w) => Mix(skin(u, w), C(.98, .62, .50), .50), (u, w) => Mix(skin(u, w), wine, .22), 1.4, .010, 1714); var fin = Flat2(C(.72, .070, .050), C(.95, .36, .20)); Func<double, double, double[]> edged = (s, t) => t > .88 ? wine : fin(s, t);
            Caudal(m, 0, -.098, .0092, .048, .048, .054, .36, .0044, edged, 10); Ridge(m, h, 5.5, 2.9, 1, .031, t => .60 + .40 * Math.Sin(Math.PI * Math.Min(1, t * 1.15)), .55, edged, 13, .0042); Ridge(m, h, 2.8, 1.2, 1, .030, Even01, .7, edged, 9); Ridge(m, h, 2.9, 1.4, -1, .028, Sail01, .7, edged, 8, .0042);
            Fans(m, .0255, -.012, .038, .0054, .062, .010, .018, .0026, fin, 7, .010); Fans(m, .0100, -.0460, .030, .0044, .036, .008, .006, .0026, fin, 5, .010); Eyed(m, h, 6.50, .44, .0086, C(.96, .40, .08)); Gills(m, h, 5.65, wine); Mouth(m, h, .95, -.46, wine);
        }
        // round as a ball, with knobs in rows and a cup under its belly with which it holds on to a rock
        static void Lumpfish(Sculpt m)
        {
            double[] back = C(.155, .235, .270), side = C(.66, .280, .150), pale = C(.95, .52, .22), knob = C(.34, .46, .48); var h = Trueborn(.165, .0560, .0430, .16, .92); var skin = Shaded(back, side, pale, -.75, -.15, .05, .70); h.Draw(m, 24, 4, skin);
            for (int k = 0; k < 7; k++) { double u = 6.0 - .55 * k; var p = h.At(u, Math.PI / 2); double r = .0125 - .0012 * Math.Abs(k - 2.5); Orb(m, C(0, p[1] + .0015, p[2]), .0095, r, .0115, y => back, 12, 8); Orb(m, C(0, p[1] + r + .0008, p[2]), .0038, .0038, .0038, y => knob, 8, 6); }
            foreach (double w in new[] { .98, .42, -.34 }) for (int k = 0; k < 9; k++) { double u = 6.0 - k * .60; foreach (double q in new[] { w, Math.PI - w }) { var p = h.At(u, q); double r = .0042 - .00018 * k; Orb(m, Plus(p, h.Out(u, q), .0006), r, r, r, y => Mix(skin(u, q), knob, w < 0 ? .25 : .7), 8, 6); } }
            var fin = Flat2(C(.68, .26, .12), C(.96, .60, .28)); Caudal(m, 0, -.078, .0110, .030, .030, .040, -.10, .0052, fin, 9); Ridge(m, h, 2.3, 1.0, 1, .024, Even01, .7, fin, 8, .0046); Ridge(m, h, 2.3, 1.0, -1, .022, Even01, .7, fin, 8, .0046); Fans(m, .0390, -.018, .040, .0160, .034, .022, .014, .0040, fin, 9, .004);
            var cup = new double[19][]; for (int k = 0; k <= 18; k++) { double a = 2 * Math.PI * k / 18; cup[k] = C(.0150 * Math.Cos(a), -.0470, .026 + .0165 * Math.Sin(a)); } m.Stick(cup, Even(19, .0042), C(.96, .70, .48), t => 1, 7); Orb(m, C(0, -.0462, .026), .0135, .0035, .0150, y => C(.78, .36, .22), 14, 6); Eyed(m, h, 6.45, .46, .0078, C(.92, .72, .30)); Gills(m, h, 5.45, C(.30, .16, .11)); Mouth(m, h, .55, -.12, C(.34, .12, .09)); foreach (double y in new[] { .0040, -.0040 }) Orb(m, C(0, -.0010 + y, .0810), .0095, .0034, .0042, q => C(.92, .56, .34), 12, 6);
        }
        // a beak instead of teeth; what it bites off the corals becomes white sand
        static void Parrotbeak(Sculpt m)
        {
            double[] back = C(.010, .30, .36), side = C(.030, .56, .54), pale = C(.48, .84, .66), pink = C(.94, .32, .40), yolk = C(.98, .74, .12), blue = C(.020, .18, .62); var h = Trueborn(.205, .0480, .0270, .16); var skin = Shaded(back, side, pale, -.85, -.35, .05, .75); h.Draw(m, 24, 4, skin);
            foreach (double o in new[] { 0, Math.PI }) Tiles(m, h, .9, 5.2, o - 1.05, o + 1.15, 10, 13, (u, w) => Mix(skin(u, w), C(.20, .86, .78), .45), (u, w) => Mix(skin(u, w), pink, .62), 1.45, .012, 1715); foreach (var q in new[] { (7.35, .10, 5.55, .62), (7.35, -.16, 5.5, .02), (7.2, -.55, 5.6, -.60) }) Lined(m, h, q.Item1, q.Item2, q.Item3, q.Item4, .05, .0046, pink, 9, .0010);
            Func<double, double, double[]> fin = (s, t) => t > .84 ? blue : t > .30 && t < .62 ? Mix(pink, yolk, .25) : Mix(side, blue, .25); Caudal(m, 0, -.100, .0110, .046, .046, .048, .30, .0048, (s, t) => Math.Abs(s - .5) > .38 ? pink : fin(s, t), 10); Ridge(m, h, 5.6, 1.2, 1, .022, Even01, .5, fin, 20); Ridge(m, h, 3.3, 1.2, -1, .020, Even01, .5, fin, 11); Fans(m, .0245, -.004, .042, .0070, .042, .015, .018, .0028, Flat2(yolk, pink), 8, .004); Fans(m, .0095, -.0460, .030, .0040, .028, .006, .005, .0024, fin, 5, .008);
            Eyed(m, h, 6.55, .58, .0064, C(.98, .66, .16)); foreach (int s in new[] { -1, 1 }) Orb(m, C(0, -.0008 + .0044 * s, .0990), .0070, .0042, .0074, y => s > 0 ? C(.92, .94, .84) : C(.84, .88, .78), 12, 7); Gills(m, h, 5.6, pink);
        }
        // as flat as a leaf; the false eye by its tail puzzles everybody
        static void Disc8(Sculpt m)
        {
            double[] white = C(.95, .94, .88), yolk = C(.97, .68, .030), ink = C(.016, .014, .020), lilac = C(.50, .42, .58); var h = Trueborn(.140, .0610, .0150, .08); h.Draw(m, 26, 5, (u, w) => { double s = Math.Sin(w), t = Ease(-.5, .5, s * .55 - (u - 4.2) * .34); return Mix(Mix(white, yolk, t), ink, .97 * Ease(6.02, 6.14, u) * (1 - Ease(6.66, 6.78, u))); });
            for (int k = 0; k < 6; k++) { double u = 5.55 - k * .52; Lined(m, h, u, .92 - .05 * k, u - .62, .10, 0, .0024, lilac, 8, .0009); } for (int k = 0; k < 6; k++) { double u = 5.35 - k * .52; Lined(m, h, u, -.06, u - .55, -.80 + .06 * k, 0, .0022, lilac, 8, .0009); } foreach (double q in new[] { .62, Math.PI - .62 }) { Oval(m, h, 1.55, q, .0098, 1, white, .0012); Oval(m, h, 1.55, q, .0074, 1, ink, .0018); }
            m.Stick(new[] { C(0, -.0020, .0600), C(0, -.0030, .0730), C(0, -.0035, .0860), C(0, -.0035, .0900) }, new[] { .0098, .0066, .0042, .0026 }, C(.95, .90, .74), t => 1, 10); m.Stick(new[] { C(-.0030, -.0036, .0890), C(0, -.0036, .0915), C(.0030, -.0036, .0890) }, Even(3, .0009), ink, t => 1, 5);
            Func<double, double, double[]> fin = (s, t) => t > .90 ? ink : t > .80 ? white : yolk; Caudal(m, 0, -.068, .0090, .027, .027, .034, .02, .0040, (s, t) => t > .62 && t < .74 ? ink : t >= .74 ? white : yolk, 9); Ridge(m, h, 5.7, .9, 1, .026, t => .55 + .45 * Math.Sin(Math.PI * Math.Min(1, .15 + .70 * t)), .45, fin, 22); Ridge(m, h, 3.9, .9, -1, .024, t => .55 + .45 * Math.Sin(Math.PI * Math.Min(1, .15 + .70 * t)), .45, fin, 14);
            Fans(m, .0135, -.010, .024, .0040, .030, .010, .014, .0022, Flat2(C(.94, .86, .58), C(.97, .94, .84)), 6, .004); Fans(m, .0050, -.0560, .020, .0034, .030, .005, .004, .0022, Flat2(white, yolk), 4, .010); Eyed(m, h, 6.40, .32, .0066, C(.94, .90, .76)); Gills(m, h, 5.5, C(.70, .60, .44));
        }
    }
}
