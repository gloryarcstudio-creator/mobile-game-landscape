// Step U1265: what belongs to cooking jam (Core/Jamlife): a copper pan on a trivet over a ring of stones, the table, the jars with their cloths, what is used for it, and the small scene for the page «Занятия».
// What is tinted where it is drawn is white here; what is called of size 1 is scaled there.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const double JAMPAN = .186, JAMRIM = .277, JAMFLOOR = .204, JAMBOARD = .200, JAMJAR = .0400, JAMDEEP = .077, JAMLOW = .0075;      // the pan: how wide within, how high its rim and its floor; the table; a jar: how wide within, how deep, its floor

        static double[] Copper(double k) => C(.66 * k, .235 * k, .095 * k);
        // beaten copper that was scoured bright: small dents, and two gleams down its wall
        static double[] Beaten(double k, double w, int row) { double g = .75 * Math.Pow(Math.Max(0, Math.Cos(w + 2.2)), 26) + .45 * Math.Pow(Math.Max(0, Math.Cos(w + 1.72)), 90) + .40 * Math.Pow(Math.Max(0, Math.Cos(w - 1.1)), 40), dent = .90 + .20 * Sculpt.Dice((int)Math.Round(w * 44 / (2 * Math.PI)) % 44 + row * 53, 12651); return Mix(Copper(k * dent), C(1.0, .66, .42), Math.Min(1, g)); }
        internal static void Jampan(Sculpt m)
        {
            Turn(m, new[,] { { 0, .1880 }, { .1480, .1880 }, { .1700, .1905 }, { .1880, .2030 }, { .1990, .2640 }, { .2100, .2710 }, { .2110, .2750 }, { .2060, .2780 }, { .1965, .2740 }, { .1880, .2640 }, { .1800, .2120 }, { .1640, .2045 }, { .0800, .2040 }, { 0, .2040 } }, 44, (k, w) => k < 3 ? C(.10, .060, .045) : k < 5 ? Beaten(.80, Math.PI - w, k) : k < 8 ? Beaten(1.22, w, k) : k < 11 ? Beaten(.94 - .10 * (k - 8), w, k) : Copper(.86 + .05 * Math.Cos(w * 3 + k)));
            foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(.194 * s, .238, -.046), C(.226 * s, .247, -.044), C(.246 * s, .254, -.022), C(.250 * s, .256, 0), C(.246 * s, .254, .022), C(.226 * s, .247, .044), C(.194 * s, .238, .046) }, new[] { .0068, .0070, .0074, .0078, .0074, .0070, .0068 }, Copper(.80), t => 1, 8); foreach (int z in new[] { -1, 1 }) Orb(m, C(.197 * s, .238, .046 * z), .0060, .0120, .0120, y => Copper(1.15 + .2 * y), 10, 6); }
        }
        // stones in a round, four logs that meet in the middle, an iron ring on three feet
        internal static void Jamhearth(Sculpt m)
        {
            double[] iron = C(.060, .058, .060); for (int k = 0; k < 11; k++) { double a = 2 * Math.PI * (k + .5) / 11, d = Sculpt.Dice(k, 12652), tone = .80 + .35 * d; Cobble(m, C(.252 * Math.Cos(a), .022, .252 * Math.Sin(a)), .058 + .012 * d, .036 + .010 * Sculpt.Dice(k, 12653), .052, C(.34 * tone, .32 * tone, .29 * tone), 1270 + k); }
            for (int k = 0; k < 4; k++) { double a = .5 + k * Math.PI / 2, far = .176; Timber(m, C(Math.Cos(a) * far, .030 + .006 * (k % 2), Math.Sin(a) * far), C(Math.Cos(a) * .018, .046 + .010 * (k % 2), Math.Sin(a) * .018), .0225, .0200, 1284 + k, null, .10, 8); }
            const int ROUND = 30; var at = new double[ROUND + 1][]; var wide = new double[ROUND + 1]; for (int k = 0; k <= ROUND; k++) { double a = 2 * Math.PI * k / ROUND; at[k] = C(.166 * Math.Cos(a), .1795, .166 * Math.Sin(a)); wide[k] = .0078; } m.Stick(at, wide, iron, t => 1.1, 7);
            for (int k = 0; k < 3; k++) { double a = .30 + k * 2 * Math.PI / 3; m.Stick(new[] { C(.166 * Math.Cos(a), .180, .166 * Math.Sin(a)), C(.188 * Math.Cos(a), .090, .188 * Math.Sin(a)), C(.204 * Math.Cos(a), .004, .204 * Math.Sin(a)), C(.220 * Math.Cos(a), .004, .220 * Math.Sin(a)) }, new[] { .0078, .0074, .0074, .0070 }, iron, t => 1, 7); }
        }
        // what glows between the logs
        internal static void Jamember(Sculpt m) { for (int k = 0; k < 15; k++) { double a = k * 2.399963, r = .098 * Math.Sqrt((k + .5) / 15), d = Sculpt.Dice(k, 12654); Orb(m, C(r * Math.Cos(a), .012, r * Math.Sin(a)), .020 + .008 * d, .014 + .006 * d, .019, y => Mix(C(.95, .28, .040), C(.26, .050, .020), .5 - .5 * y), 7, 5); } }

        internal static void Jamtable(Sculpt m)
        {
            double[] wood = C(.50, .300, .140); foreach (int k in new[] { -1, 0, 1 }) Beam(m, C(0, JAMBOARD - .0110, k * .0860), C(.275, .0110, .0420), Lit(wood, 1.05 + .12 * k * k), 1290 + k, 3); foreach (int a in new[] { -1, 1 })
            {
                Beam(m, C(a * .205, JAMBOARD - .0330, 0), C(.0140, .0110, .112), Lit(wood, .85), 1294 + a, 1); foreach (int b in new[] { -1, 1 }) m.Stick(new[] { C(a * .232, 0, b * .120), C(a * .202, JAMBOARD - .030, b * .088) }, new[] { .0125, .0135 }, Lit(wood, .85), t => 1, 7);
            }
        }
        // a stump for the basket: rings on top, bark round it
        internal static void Jamstump(Sculpt m) { Turn(m, new[,] { { 0, 0 }, { .118, 0 }, { .108, .020 }, { .100, .060 }, { .100, .138 }, { .096, .144 }, { .070, .1450 }, { .045, .1448 }, { .020, .1450 }, { 0, .1450 } }, 26, (k, w) => k < 5 ? Lit(C(.200, .125, .070), .80 + .35 * Sculpt.Dice((int)(w * 26 / (2 * Math.PI) + .5) % 26, 12655)) : k % 2 == 0 ? C(.62, .420, .220) : C(.50, .310, .145), (k, w) => k > 0 && k < 5 ? 1 + .045 * Math.Cos(w * 7 + .6) : 1); }

        // long, the bowl at the origin, the handle upwards
        internal static void Jamspoon1(Sculpt m) { double[] c = C(.48, .265, .110); m.Stick(new[] { C(0, .016, 0), C(0, .050, .002), C(0, .230, 0), C(0, .400, 0), C(0, .412, 0) }, new[] { .0085, .0068, .0066, .0078, .0052 }, c, t => .92 + .2 * t, 9); Orb(m, C(0, -.004, 0), .0270, .0330, .0100, y => Lit(c, 1.05 + .10 * y), 14, 9); }
        // the cup at the origin, open upwards; its handle goes up behind it
        internal static void Jamladle(Sculpt m)
        {
            double[] c = Copper(1.05); Turn(m, new[,] { { 0, -.0200 }, { .0150, -.0185 }, { .0260, -.0100 }, { .0305, .0030 }, { .0310, .0110 }, { .0285, .0115 }, { .0270, .0035 }, { .0225, -.0080 }, { .0130, -.0145 }, { 0, -.0155 } }, 22, (k, w) => k > 5 ? Lit(c, .80) : Lit(c, .95 + .12 * Math.Cos(w - .8))); m.Stick(new[] { C(0, .006, -.0290), C(0, .024, -.0400), C(0, .068, -.0900), C(0, .112, -.1460), C(0, .120, -.1600) }, new[] { .0052, .0050, .0052, .0064, .0050 }, C(.30, .150, .065), t => 1.1, 8);
        }
        internal static void Jamsaucer(Sculpt m) => Turn(m, new[,] { { 0, 0 }, { .0260, 0 }, { .0290, .0020 }, { .0440, .0085 }, { .0455, .0100 }, { .0435, .0108 }, { .0280, .0050 }, { .0140, .0042 }, { 0, .0042 } }, 28, (k, w) => k == 4 || k == 5 ? C(.16, .36, .46) : C(.88, .85, .76));
        // a wooden bowl heaped with sugar; the scoop has its mouth toward +z
        internal static void Sugarbowl(Sculpt m) { double[] c = C(.44, .235, .095); Turn(m, new[,] { { 0, 0 }, { .0320, 0 }, { .0350, .0050 }, { .0520, .0260 }, { .0580, .0480 }, { .0565, .0510 }, { .0535, .0500 }, { .0530, .0470 }, { .0400, .0570 }, { .0200, .0660 }, { 0, .0690 } }, 26, (k, w) => k < 7 ? Lit(c, .90 + .10 * Math.Cos(w * 3 + k)) : Lit(C(.93, .91, .87), .94 + .08 * Sculpt.Dice((int)(w * 9) + k * 31, 12656)), (k, w) => k > 7 && k < 10 ? 1 + .05 * Math.Cos(w * 3 + k) : 1); }
        internal static void Sugarscoop(Sculpt m) { double[] c = C(.52, .300, .130); Orb(m, C(0, 0, .0060), .0200, .0110, .0260, y => Lit(c, 1 + .15 * y), 12, 7); Orb(m, C(0, .0085, .0080), .0165, .0100, .0210, y => C(.94, .92, .88), 12, 6); m.Stick(new[] { C(0, .002, -.0180), C(0, .006, -.0700), C(0, .006, -.0780) }, new[] { .0052, .0062, .0040 }, c, t => 1, 7); }
        // sugar on the berries, of size 1
        internal static void Sugarheap(Sculpt m) => Turn(m, new[,] { { 0, -.10 }, { .80, -.10 }, { 1, -.02 }, { .86, .12 }, { .62, .27 }, { .34, .40 }, { .12, .46 }, { 0, .47 } }, 24, (k, w) => Lit(C(1, 1, 1), .90 + .12 * Sculpt.Dice((int)(w * 7) + k * 29, 12657)), (k, w) => k < 2 ? 1 : 1 + .09 * Math.Cos(w * 3 + k * .7) + .05 * Math.Cos(w * 5 - k));
        // what runs from the ladle or the scoop, of size 1, from 0 upwards
        internal static void Jamstream(Sculpt m) => Turn(m, new[,] { { 0, 0 }, { 1, 0 }, { .86, .30 }, { .92, .65 }, { 1.1, 1 }, { 0, 1 } }, 9, (k, w) => Lit(C(1, 1, 1), .88 + .18 * Math.Cos(w - .8)));

        // ---- the jar: glass, seen through (Runtime/JamView); what is in it, of size 1
        internal static void Jamglass(Sculpt m) => Turn(m, new[,] { { 0, 0 }, { .0360, 0 }, { .0425, .0050 }, { .0450, .0160 }, { .0450, .0720 }, { .0430, .0830 }, { .0385, .0910 }, { .0375, .0980 }, { .0405, .0995 }, { .0410, .1040 }, { .0385, .1060 }, { .0350, .1040 }, { .0345, .0900 }, { .0395, .0820 }, { .0415, .0720 }, { .0415, .0140 }, { .0380, .0072 }, { 0, .0070 } }, 30, (k, w) => C(1, 1, 1));
        internal static void Jamfill(Sculpt m) => Turn(m, new[,] { { 0, 0 }, { .90, 0 }, { 1, .06 }, { 1, .97 }, { .97, 1 }, { .60, .985 }, { 0, .98 } }, 26, (k, w) => Lit(C(1, 1, 1), k < 2 ? .7 : k > 3 ? 1.12 : .92 + .30 * Math.Pow(Math.Max(0, Math.Cos(w - .9)), 8)));
        // a cloth over the mouth, tied below the rim; six of them
        internal static void Jamcloth(Sculpt m, int kind)
        {
            const int SIDES = 48; double[] cream = C(.90, .84, .70), a = kind switch { 0 => C(.70, .060, .045), 1 => C(.055, .170, .430), 2 => C(.95, .600, .090), 3 => C(.045, .340, .300), 4 => C(.360, .110, .420), _ => C(.230, .440, .070) };
            double[] Paint(int k, double w)
            {
                int q = (int)Math.Round(w / (2 * Math.PI) * SIDES) % SIDES, r = k - 3; bool across = q / 3 % 2 == 0, along = (r + 20) / 2 % 2 == 0; if (k < 3) return Lit(cream, .6); switch (kind)
                {
                    case 0: return across && along ? a : across || along ? Mix(a, cream, .5) : cream;      // gingham
                    case 1: return q % 8 is 3 or 4 && r % 3 == 1 ? cream : a;      // dots
                    case 2: return across ? a : cream;      // rays
                    case 3: return r % 4 is 0 or 1 ? a : cream;      // rings
                    case 4: return (q + r * 3) % 12 < 6 ? a : Mix(a, cream, .72);      // aslant
                    default: return q % 12 is 5 or 6 or 7 ? r % 5 == 2 ? C(.90, .280, .200) : a : cream;      // sprigs
                }
            }
            Turn(m, new[,] { { 0, .1005 }, { .0340, .1005 }, { .0385, .0960 }, { .0500, .0790 }, { .0555, .0735 }, { .0560, .0755 }, { .0515, .0815 }, { .0465, .0885 }, { .0428, .0945 }, { .0420, .0975 }, { .0438, .1010 }, { .0440, .1050 }, { .0415, .1090 }, { .0360, .1115 }, { .0270, .1130 }, { .0170, .1138 }, { .0080, .1142 }, { 0, .1143 } }, SIDES, Paint, (k, w) => k is > 2 and < 9 ? 1 + .055 * Math.Cos(w * 12) * (k < 7 ? 1 : .4) : 1);
        }
        internal static void Jamribbon(Sculpt m)
        {
            const int ROUND = 28; var at = new double[ROUND + 1][]; var wide = new double[ROUND + 1]; double[] c = C(1, 1, 1); for (int k = 0; k <= ROUND; k++) { double a = 2 * Math.PI * k / ROUND; at[k] = C(.0432 * Math.Cos(a), .0965, .0432 * Math.Sin(a)); wide[k] = .0024; } m.Stick(at, wide, c, t => 1, 6); Orb(m, C(0, .0965, .0470), .0038, .0038, .0034, y => Lit(c, 1.05), 8, 6);
            foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(.001 * s, .0965, .0480), C(.0100 * s, .1030, .0505), C(.0185 * s, .1015, .0500), C(.0180 * s, .0940, .0495), C(.0090 * s, .0935, .0495), C(.001 * s, .0965, .0480) }, new[] { .0016, .0024, .0026, .0026, .0022, .0016 }, c, t => .95, 6); m.Stick(new[] { C(.001 * s, .0960, .0480), C(.0060 * s, .0840, .0540), C(.0095 * s, .0690, .0540), C(.0105 * s, .0670, .0540) }, new[] { .0018, .0024, .0026, .0010 }, c, t => .88, 6); }
        }
        // a small paper on a thread, before the glass
        internal static void Jamlabel(Sculpt m)
        {
            Posed(m, C(0, .0560, .0468), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { 0, 0 }, { .0198, 0 }, { .0205, .0008 }, { .0192, .0016 }, { .0170, .0017 }, { .0165, .0017 }, { 0, .0017 } }, 26, (k, w) => k is > 0 and < 5 ? C(.56, .360, .160) : C(.93, .87, .72))); m.Stick(new[] { C(0, .0740, .0475), C(0, .0850, .0500), C(0, .0955, .0475) }, new[] { .0006, .0006, .0006 }, C(.60, .42, .20), t => 1, 4);
        }

        // ---- on the jam, of size 1
        internal static void Jamfoam(Sculpt m) { double[] white = C(1, 1, 1); Orb(m, C(0, 0, 0), .86, .30, .80, y => Lit(white, .88 + .14 * y), 14, 6); for (int k = 0; k < 11; k++) { double a = k * 2.399963, r = .74 * Math.Sqrt((k + .4) / 11), d = Sculpt.Dice(k, 12658), s = .17 + .15 * d; Orb(m, C(r * Math.Cos(a), .20 - .16 * r, r * Math.Sin(a)), s, s * .85, s, y => Lit(white, .92 + .14 * y), 8, 5); } }
        internal static void Jambubble(Sculpt m) { Orb(m, C(0, 0, 0), 1, .62, 1, y => Lit(C(1, 1, 1), .86 + .22 * y), 14, 8); Orb(m, C(-.36, .46, .34), .17, .09, .12, y => C(2.4, 2.4, 2.4), 7, 4); }

        // the pan on its fire, a jar with a cloth beside it
        internal static void Toyjam(Sculpt m)
        {
            Toylawn(m, 41); Toy(m, "own_jm_hearth", C(-.070, .008, -.030), .90); Toy(m, "own_jm_ember", C(-.070, .010, -.030), .90); Toy(m, "own_jm_pan", C(-.070, .008, -.030), .90); double[] jam = C(.46, .020, .030); Ornaments.Put(m, q => Turn(q, new[,] { { 0, .2145 }, { .1650, .2145 }, { .1650, .2240 }, { .0840, .2270 }, { 0, .2270 } }, 30, (k, w) => Lit(jam, k > 2 ? 1.2 : 1)), C(-.070, .008, -.030), 1, 0);
            for (int k = 0; k < 15; k++) { double a = k * 2.399963, r = .134 * Math.Sqrt((k + .5) / 15); Orb(m, C(-.070 + r * Math.Cos(a), .228, -.030 + r * Math.Sin(a)), .0190, .0170, .0190, y => Lit(C(.72, .040, .030), .80 + .34 * y), 9, 6); }
            Ornaments.Put(m, q => Turn(q, new[,] { { 0, 0 }, { .0560, 0 }, { .0640, .0060 }, { .0665, .0220 }, { .0665, .0980 }, { .0655, .1040 }, { .0610, .1220 }, { .0565, .1400 }, { .0600, .1520 }, { 0, .1530 } }, 28, (k, w) => k is > 1 and < 5 ? Lit(Mix(jam, C(.80, .30, .28), .55 * Math.Pow(Math.Max(0, Math.Cos(w - .7)), 12)), 1.1) : C(.56, .68, .68)), C(.205, .008, .185), 1, 0); Toy(m, "own_jm_cloth0", C(.205, .008, .185), 1.5, .4); Toy(m, "own_jm_ribbon", C(.205, .008, .185), 1.5, .2, 0, 0, C(.90, .62, .12));
        }
    }
}
