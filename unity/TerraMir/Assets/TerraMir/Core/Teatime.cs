// Sweets and wind (step U1036), in place of the page's boxes: the ice cream cart with a striped body on spoked wheels, three tubs, waffle cones and an umbrella
// with a scalloped edge; the tea table with a linen cloth, a woven runner, a china pot and cups that the drinkers lift; the bell of bronze under
// a shingled roof between two braced posts; the pinwheel of eight sheets on a turned pole. Everything keeps to the places of the page, where Core/IceCream,
// Core/Tables and Core/WindDecor work.
using System;

namespace TerraMir.Core
{
    // where things of these decorations are
    public static class Teatime
    {
        public const double UMB_X = .05, UMB_Y = 1.09, UMB_R = .420, UMB_LOW = -.160;      // the umbrella's tip over the cart, how wide it is, how far down its edge
        public const double CLOTH = .2740, CUP_X = .118, CUP_Z = .070;                     // the top of the tea table's cloth; where the cups stand on it
        public static readonly double[] TUBS = { -.1780, -.0700, .1620 };                  // the three tubs along the counter: strawberry, vanilla, chocolate
    }

    static partial class Herds
    {
        static readonly double[] CHINA = { .930, .910, .850 }, WAFFLED = { .720, .390, .110 }, WAFFLEDARK = { .420, .190, .045 }, BREWED = { .400, .130, .025 }, BELLBRONZE = { .720, .390, .100 }, SAMOVAR = { .800, .470, .095 }, MINTED = { .400, .690, .620 }, CRUSTY = { .700, .370, .095 };
        static double[] Flavour(int k) => k == 0 ? C(.880, .340, .480) : k == 1 ? C(.950, .860, .640) : C(.250, .098, .038);

        // ---- the ice cream cart: whoever sells stands at z -.36, whoever buys at z .44; the umbrella opens over (.05, 1.09, 0)
        internal static void CreamTrim(Sculpt m, bool shown)
        {
            // the body: striped boards between round posts, a teal rail above and below
            Beam(m, C(0, .3300, 0), C(.2360, .1260, .1360), WASHED, 1601, 1, .05); foreach (int s in new[] { -1, 1 })
            {
                for (int k = 0; k < 9; k++) Beam(m, C(-.2080 + .0520 * k, .3300, s * .1390), C(.0250, .1180, .0060), k % 2 == 0 ? CHINA : MINTED, 1602 + k + 9 * s, 1, .25); for (int k = 0; k < 5; k++) Beam(m, C(s * .2390, .3300, -.1040 + .0520 * k), C(.0060, .1180, .0250), k % 2 == 0 ? MINTED : CHINA, 1625 + k + 5 * s, 1, .25);
                foreach (double y in new[] { .2080, .4520 }) { Beam(m, C(0, y, s * .1430), C(.2440, .0110, .0110), Lit(LAGOON, 1.5), 1636 + s, 1); Beam(m, C(s * .2430, y, 0), C(.0110, .0110, .1390), Lit(LAGOON, 1.5), 1639 + s, 1); }
                foreach (int e in new[] { -1, 1 }) Turn(m, new[,] { { .0100, .1840 }, { .0155, .1900 }, { .0155, .2250 }, { .0125, .2320 }, { .0125, .4300 }, { .0155, .4370 }, { .0155, .4660 }, { .0100, .4720 } }, 10, (k, w) => k is 0 or 1 or 2 or 5 or 6 or 7 ? GILDING : Lit(LAGOON, 1.5), C(s * .2420, 0, e * .1420));
            }
            // the sign to whoever buys: a cone with three scoops on a round shield with a gilded rim
            Posed(m, C(0, .3300, .1450), C(0, 0, 1), C(0, -1, 0), q => { Turn(q, new[,] { { .0820, 0 }, { .0820, .0060 }, { .0780, .0090 }, { .0720, .0090 }, { .0700, .0060 }, { .0700, .0060 }, { 0, .0060 } }, 28, (k, w) => k < 5 ? GILDING : CHINA); });
            Posed(m, C(0, .3420, .1520), C(0, -1, 0), C(0, 0, 1), q => Turn(q, new[,] { { 0, -.0010 }, { .0280, 0 }, { .0225, .0140 }, { .0165, .0280 }, { .0095, .0440 }, { .0010, .0640 } }, 14, (k, w) => (k + (int)Math.Round(w * 7 / Math.PI)) % 2 == 0 ? WAFFLED : WAFFLEDARK, null, .40)); for (int k = 0; k < 3; k++) Orb(m, C(k == 0 ? -.0170 : k == 1 ? .0170 : 0, k < 2 ? .3520 : .3760, .1540), .0205, .0195, .0110, y => Lit(Flavour(k), .95 + .1 * y), 12, 7);
            // the counter with its tubs, the cones in their stand, wafers in a glass
            Beam(m, C(0, .4840, 0), C(.2700, .0110, .1700), Lit(HONEYWOOD, 1.25), 1645, 5, .4); Beam(m, C(0, .4690, 0), C(.2560, .0060, .1560), Lit(OAKEN, .9), 1646, 1);
            for (int k = 0; k < 3; k++) { var c = Flavour(k); int own = k; Posed(m, C(Teatime.TUBS[k], .4950, .0420), C(0, 1, 0), C(0, 0, 1), q => { Turn(q, new[,] { { .0500, 0 }, { .0520, .0060 }, { .0500, .0095 }, { .0455, .0090 }, { .0440, .0040 } }, 22, (r, w) => Lit(TINNED, r == 2 ? 1.35 : 1.05)); Turn(q, new[,] { { .0445, .0040 }, { .0420, .0100 }, { .0330, .0190 }, { .0190, .0250 }, { 0, .0270 } }, 18, (r, w) => Lit(c, .94 + .12 * Math.Sin(w * 3 + r * 1.7 + own)), (r, w) => 1 + (r is > 0 and < 4 ? .07 * Math.Sin(w * 3 + r * 1.3 + own) : 0)); }); }
            Beam(m, C(.1650, .5080, -.1020), C(.0700, .0130, .0230), Lit(OAKEN, 1.1), 1651, 2); for (int k = 0; k < 3; k++) for (int r = 0; r < 2; r++) Ornaments.Put(m, Waffle, C(.1230 + .0420 * k, .5560 + .0170 * r, -.1020), 1.25, k);
            Turn(m, new[,] { { .0220, .4950 }, { .0240, .4980 }, { .0255, .5450 }, { .0235, .5450 }, { .0225, .5000 }, { 0, .5000 } }, 12, (k, w) => Lit(MINTED, k == 2 ? 1.3 : .9), C(-.2150, 0, -.1050)); for (int k = 0; k < 5; k++) m.Stick(new[] { C(-.2150 + .0060 * Math.Cos(k * 2.4), .5020, -.1050 + .0060 * Math.Sin(k * 2.4)), C(-.2150 + .0190 * Math.Cos(k * 2.4), .5880 - .0050 * (k % 3), -.1050 + .0190 * Math.Sin(k * 2.4)) }, Even(2, .0042), WAFFLED, t => 1.1, 6);
            // the pole wound with two colours, wheels, the leg it rests on, the bar whoever pushes holds
            var rows = new double[26, 2]; for (int k = 0; k < 26; k++) { rows[k, 0] = .0105; rows[k, 1] = .4940 + (Teatime.UMB_Y - .5000) * k / 25; } Turn(m, rows, 10, (k, w) => ((w / (2 * Math.PI) * 2 + k * .20) % 1 + 1) % 1 < .5 ? CHINA : Lit(LAGOON, 1.6), C(Teatime.UMB_X, 0, 0)); Turn(m, new[,] { { .0280, .4950 }, { .0280, .5000 }, { .0170, .5060 }, { .0150, .5200 }, { .0105, .5230 } }, 14, (k, w) => GILDING, C(Teatime.UMB_X, 0, 0));
            m.Stick(new[] { C(.0800, .1400, -.1500), C(.0800, .1400, .1500) }, Even(2, .0120), WROUGHT, t => 1.4, 8); foreach (int s in new[] { -1, 1 }) { Beam(m, C(.0800, .1740, s * .1080), C(.0300, .0260, .0090), Lit(OAKEN, 1.0), 1660 + s); Posed(m, C(.0800, .1400, s * .1650), C(0, 0, s), C(0, 1, 0), q => Cartwheel(q, .1400, CORALINK, 10)); Treen(m, C(-.2050, 0, s * .0900), C(-.1950, .2000, s * .0850), .0130, OAKEN); }
            m.Stick(new[] { C(-.2030, .0550, -.0880), C(-.2030, .0550, .0880) }, Even(2, .0065), OAKEN, t => 1.05, 7); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(-.2360, .3600, s * .1000), C(-.2900, .3560, s * .1000), C(-.3600, .3680, s * .1000), C(-.4180, .3760, s * .1000) }, new[] { .0110, .0120, .0110, .0100 }, HONEYWOOD, t => .95 + .1 * t, 8);
            Posed(m, C(-.4180, .3760, -.1250), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { 0, 0 }, { .0120, .0020 }, { .0150, .0100 }, { .0100, .0180 }, { .0125, .0500 }, { .0130, .1250 }, { .0125, .2000 }, { .0100, .2320 }, { .0150, .2400 }, { .0120, .2480 }, { 0, .2500 } }, 10, (k, w) => k is 1 or 2 or 8 or 9 ? GILDING : Lit(LEATHER, 1.35)));
            if (shown) Ornaments.Put(m, Creamtop, C(Teatime.UMB_X, Teatime.UMB_Y, 0), 1);
        }
        // a spoked wheel round y, its outer side at y > 0
        static void Cartwheel(Sculpt m, double r, double[] c, int spokes)
        {
            Turn(m, new[,] { { r - .0270, -.0110 }, { r - .0040, -.0125 }, { r - .0040, -.0125 }, { r, -.0110 }, { r, .0110 }, { r - .0040, .0125 }, { r - .0040, .0125 }, { r - .0270, .0110 }, { r - .0290, 0 }, { r - .0270, -.0110 } }, 30, (k, w) => k is > 1 and < 6 ? Lit(WROUGHT, 1.5) : Lit(c, k == 7 ? 1.12 : .95));
            for (int k = 0; k < spokes; k++) { double w = 2 * Math.PI * (k + .5) / spokes, co = Math.Cos(w), si = Math.Sin(w); m.Stick(new[] { C(.0200 * co, 0, .0200 * si), C(.0480 * co, 0, .0480 * si), C((r - .0250) * co, 0, (r - .0250) * si) }, new[] { .0060, .0085, .0060 }, c, t => 1.05, 6); }
            Turn(m, new[,] { { .0220, -.0140 }, { .0280, -.0080 }, { .0300, .0100 }, { .0230, .0170 }, { .0170, .0200 }, { .0170, .0200 }, { .0150, .0280 }, { 0, .0310 } }, 14, (k, w) => k < 4 ? Lit(c, .9) : GILDING);
        }
        // the umbrella from its tip down: ten bays that sag between their ribs, a scalloped edge
        internal static void Creamtop(Sculpt m)
        {
            const int N = 10; double[] On(double u, double t, double sag) { double w = 2 * Math.PI * u / N, f = u - Math.Floor(u), hang = Math.Sin(Math.PI * f), r = (.0100 + (Teatime.UMB_R - .0100) * t) * (1 - .035 * hang * t); return C(r * Math.Cos(w), Teatime.UMB_LOW * Math.Pow(t, 1.18) - sag * hang * t * (1.4 - t * .6), r * Math.Sin(w)); }
            for (int g = 0; g < N; g++)
            {
                var c = g % 2 == 0 ? CHINA : Lit(LAGOON, 1.75); int bay = g; Sail(m, 4, 5, (s, t) => On(bay + Math.Min(s, .9999), t, .0160), (s, t) => .0016, (s, t, up) => Lit(c, (up > 0 ? 1.0 : .70) * (.94 + .08 * t)));
                Sail(m, 6, 1, (s, t) => { var e = On(bay + Math.Min(s, .9999), 1, .0160); double drop = t * (.0120 + .0300 * Math.Sin(Math.PI * s)); return C(e[0] * (1 + .02 * t), e[1] - drop, e[2] * (1 + .02 * t)); }, (s, t) => .0014, (s, t, up) => t > .5 ? GILDING : Lit(g % 2 == 0 ? Lit(LAGOON, 1.75) : CHINA, up > 0 ? 1 : .8));
                var rib = new double[4][]; for (int k = 0; k < 4; k++) { var o = On(g, .04 + .94 * k / 3, 0); rib[k] = C(o[0], o[1] - .0050, o[2]); } m.Stick(rib, Even(4, .0030), HONEYWOOD, t => .8, 4);
            }
            Turn(m, new[,] { { .0240, -.0140 }, { .0250, -.0040 }, { .0140, .0040 }, { .0080, .0090 }, { .0150, .0180 }, { .0165, .0260 }, { .0100, .0350 }, { 0, .0380 } }, 12, (k, w) => GILDING);
        }
        // a cone of waffle, its rim at y .024, and one scoop on it
        static void Waffle(Sculpt m) => Turn(m, new[,] { { 0, -.0330 }, { .0055, -.0230 }, { .0092, -.0120 }, { .0128, -.0010 }, { .0164, .0100 }, { .0198, .0210 }, { .0212, .0225 }, { .0212, .0262 }, { .0190, .0268 }, { .0170, .0220 }, { 0, .0200 } }, 14, (k, w) => k > 5 ? Lit(WAFFLED, 1.15) : (k + (int)Math.Round(w * 7 / Math.PI)) % 2 == 0 ? WAFFLED : WAFFLEDARK);
        internal static void Creamcone(Sculpt m) => Waffle(m);
        internal static void Creamscoop(Sculpt m, int kind)
        {
            var c = Flavour(kind); Turn(m, new[,] { { 0, .0190 }, { .0200, .0200 }, { .0275, .0240 }, { .0268, .0290 }, { .0236, .0310 }, { .0250, .0400 }, { .0222, .0530 }, { .0140, .0630 }, { 0, .0668 } }, 16, (k, w) => Lit(c, .92 + .05 * k / 4 + .06 * Math.Sin(w * 4 + k * 1.9)), (k, w) => 1 + (k is 2 or 3 ? .09 * Math.Sin(w * 5 + kind) : .025 * Math.Sin(w * 3 + k * 2.1)));
            for (int k = 0; k < 9; k++) { double w = k * 2.4 + kind, r = .0060 + .0019 * k, y = .0660 - r * r * 34; var a = C(r * Math.Cos(w), y, r * Math.Sin(w)); m.Stick(new[] { a, Plus(a, C(.0046 * Math.Cos(w * 3), .0004, .0046 * Math.Sin(w * 3)), 1) }, Even(2, .0010), k % 3 == 0 ? BUTTERCUP : k % 3 == 1 ? Lit(LAGOON, 2) : kind == 2 ? CHINA : CORALINK, t => 1, 4); }
        }

        // ---- the tea table: whoever drinks sits at x -.32 and .32, the samovar stands at z -.05
        internal static void TeaTrim(Sculpt m, bool cups, bool stools = true)
        {
            foreach (int s in new[] { -1, 1 })
            {
                foreach (int e in new[] { -1, 1 }) Turn(m, new[,] { { .0100, 0 }, { .0150, .0070 }, { .0105, .0190 }, { .0120, .0700 }, { .0165, .1050 }, { .0110, .1240 }, { .0150, .1420 }, { .0150, .2400 } }, 9, (k, w) => Lit(OAKEN, 1.15 + .1 * Math.Sin(w * 2)), C(s * .1500, 0, e * .1200));
                Beam(m, C(s * .1500, .2240, 0), C(.0080, .0160, .1080), OAKEN, 1671 + s, 1); Beam(m, C(0, .2240, s * .1200), C(.1380, .0160, .0080), OAKEN, 1674 + s, 1);
                if (stools) Posed(m, C(s * .3200, 0, 0), C(0, 1, 0), C(s, 0, 0), q => Threelegged(q, .1650, s < 0 ? Lit(LAGOON, 1.5) : BUTTERCUP));
            }
            Beam(m, C(0, .2530, 0), C(.1800, .0130, .1500), HONEYWOOD, 1677, 4, .3);
            // the cloth: its corners hang lower, a band of teal and gold along the hem
            double wide = .1880, deep = .1580, y0 = Teatime.CLOTH; Beam(m, C(0, y0 - .0035, 0), C(wide, .0035, deep), CHINA, 1678, 1, .10);
            for (int side = 0; side < 4; side++)
            {
                double half = side % 2 == 0 ? wide : deep, off = side % 2 == 0 ? deep : wide; int q = side; Sail(m, 14, 4, (s, t) =>
                {
                    double u = s * 2 - 1, fall = t * (.0420 + .0300 * Math.Pow(Math.Abs(u), 3)), a = u * (half + .0040 * t), b = off - .0010 + (.0060 + .0050 * Math.Sin(s * 19 + q)) * t * (1 - Math.Pow(Math.Abs(u), 6)); double y = y0 - .0010 - fall; return q == 0 ? C(a, y, b) : q == 1 ? C(b, y, -a) : q == 2 ? C(-a, y, -b) : C(-b, y, a);
                }, (s, t) => .0012, (s, t, up) => t is > .70 and < .80 ? Lit(LAGOON, 1.6) : t > .80 ? CHINA : Lit(CHINA, .98));
            }
            // the runner across it: teal with gilded edges and a row of lozenges, a fringe at both ends
            const double RUN = .1595, HANG = .0560; double[] Way(double t) { double l = -(RUN + HANG) + 2 * (RUN + HANG) * t, z = Math.Max(-RUN, Math.Min(RUN, l)), over = Math.Max(0, Math.Abs(l) - RUN); return C(0, y0 + .0016 - over, z + Math.Sign(l) * (over > 0 ? .0060 + .0600 * over : 0)); }
            Sail(m, 8, 36, (s, t) => { var o = Way(t); return C(-.0420 + .0840 * s, o[1], o[2]); }, (s, t) => .0009, (s, t, up) => { double u = Math.Abs(s - .5) * 8, v = Math.Abs((t * 9) % 1 - .5) * 6; return u > 3.5 ? GILDING : u > 2.5 ? CORALINK : u + v < 1.7 ? CHINA : u + v < 2.4 ? GILDING : Lit(LAGOON, 1.45); });
            foreach (int e in new[] { -1, 1 }) for (int k = 0; k < 8; k++) { var o = Way(e < 0 ? 0 : 1); double x = -.0370 + .0106 * k; m.Stick(new[] { C(x, o[1] + .0020, o[2]), C(x + .0010 * Math.Sin(k * 2.0), o[1] - .0150, o[2] + e * .0010) }, new[] { .0022, .0034 }, GILDING, t => 1.05, 4); }
            // the samovar with its china pot, a plate of ring rolls, honey in a pot, the saucers
            Ornaments.Put(m, Urn, C(0, y0 + .0016, -.0500), 1); Ornaments.Put(m, Teapot, C(0, y0 + .2064, -.0500), 1, .5);
            Turn(m, new[,] { { .0260, 0 }, { .0280, .0030 }, { .0500, .0070 }, { .0540, .0100 }, { .0500, .0100 }, { .0300, .0050 }, { 0, .0045 } }, 20, (k, w) => k is 3 or 4 ? Lit(LAGOON, 1.6) : CHINA, C(.1130, y0, -.0980)); for (int k = 0; k < 6; k++) { double w = k * 1.2566, r = k < 5 ? .0245 : 0; int own = k; Posed(m, C(.1130 + r * Math.Cos(w), y0 + (k < 5 ? .0130 : .0230), -.0980 + r * Math.Sin(w)), k < 5 ? C(.35 * Math.Cos(w), 1, .35 * Math.Sin(w)) : C(.2, 1, .1), C(0, 0, 1), q => Rollring(q, own)); }
            Posed(m, C(-.1200, y0, -.1000), C(0, 1, 0), C(0, 0, 1), q => { Turn(q, new[,] { { .0170, 0 }, { .0230, .0060 }, { .0255, .0180 }, { .0220, .0320 }, { .0190, .0350 }, { .0215, .0390 }, { .0190, .0400 }, { .0170, .0350 }, { 0, .0340 } }, 14, (k, w) => k == 8 || k == 7 ? C(.880, .480, .050) : k is 2 or 3 ? Lit(CORALINK, .9) : C(.560, .230, .090)); });
            foreach (int s in new[] { -1, 1 }) { Turn(m, new[,] { { .0180, 0 }, { .0200, .0018 }, { .0340, .0050 }, { .0370, .0072 }, { .0340, .0074 }, { .0190, .0032 }, { 0, .0030 } }, 18, (k, w) => k is 3 or 4 ? Lit(LAGOON, 1.6) : CHINA, C(s * Teatime.CUP_X, y0, Teatime.CUP_Z)); if (cups) Ornaments.Put(m, Teacup, C(s * Teatime.CUP_X, y0 + .0032, Teatime.CUP_Z), 1, s > 0 ? 0 : Math.PI); }
        }
        // a cup with tea in it, its foot at y 0, its ear to +x
        internal static void Teacup(Sculpt m)
        {
            Turn(m, new[,] { { .0110, 0 }, { .0120, .0030 }, { .0175, .0080 }, { .0225, .0170 }, { .0245, .0270 }, { .0258, .0290 }, { .0236, .0290 }, { .0215, .0225 }, { .0215, .0225 }, { 0, .0225 } }, 16, (k, w) => k > 7 ? BREWED : k is 4 or 5 or 6 ? Lit(LAGOON, 1.6) : k == 3 && (int)Math.Round(w * 8 / Math.PI) % 4 == 0 ? CORALINK : CHINA);
            m.Stick(new[] { C(.0215, .0220, 0), C(.0300, .0245, 0), C(.0355, .0190, 0), C(.0320, .0110, 0), C(.0190, .0090, 0) }, Even(5, .0026), CHINA, t => 1, 6);
        }
        static void Teapot(Sculpt m)
        {
            Turn(m, new[,] { { .0160, 0 }, { .0190, .0030 }, { .0300, .0120 }, { .0350, .0240 }, { .0330, .0360 }, { .0230, .0450 }, { .0190, .0470 }, { .0200, .0490 }, { .0120, .0540 }, { .0050, .0560 }, { .0070, .0610 }, { .0050, .0650 }, { 0, .0660 } }, 18, (k, w) => k is 0 or 1 or 6 or 7 ? Lit(LAGOON, 1.6) : k > 8 ? GILDING : k == 3 && (int)Math.Round(w * 9 / Math.PI) % 3 == 0 ? CORALINK : CHINA);
            m.Stick(new[] { C(0, .0180, .0300), C(0, .0240, .0460), C(0, .0380, .0540), C(0, .0440, .0610) }, new[] { .0095, .0075, .0050, .0045 }, CHINA, t => 1 - .2 * Math.Max(0, t * 8 - 7), 8); m.Stick(new[] { C(0, .0390, -.0300), C(0, .0440, -.0460), C(0, .0320, -.0560), C(0, .0170, -.0460), C(0, .0140, -.0310) }, Even(5, .0036), Lit(LAGOON, 1.6), t => 1, 7);
        }
        // how bright polished metal is all round, with two windows in it
        static double Polish(double w) => .92 + .42 * Math.Pow(Math.Max(0, Math.Cos(w - 1.05)), 8) + .26 * Math.Pow(Math.Max(0, Math.Cos(w - 2.55)), 12) + .16 * Math.Pow(Math.Max(0, Math.Cos(w - 4.6)), 6) - .16 * Math.Max(0, Math.Cos(w - 3.6));
        // the samovar: a foot on four balls, a fluted body, a ring on top where the pot stands; the tap to +z
        static void Urn(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) Orb(m, C(s * .0340, .0060, e * .0340), .0085, .0070, .0085, y => Lit(SAMOVAR, .9 + 20 * y), 9, 6); Beam(m, C(0, .0135, 0), C(.0450, .0045, .0450), Lit(SAMOVAR, .95), 1691, 1, .5);
            Turn(m, new[,] { { .0400, .0180 }, { .0410, .0230 }, { .0260, .0330 }, { .0220, .0410 }, { .0300, .0480 }, { .0300, .0510 }, { .0420, .0570 }, { .0610, .0760 }, { .0750, .1000 }, { .0820, .1240 }, { .0820, .1240 }, { .0850, .1270 }, { .0850, .1320 }, { .0820, .1350 }, { .0820, .1350 }, { .0790, .1560 }, { .0690, .1700 }, { .0720, .1730 }, { .0720, .1770 }, { .0520, .1840 }, { .0320, .1900 }, { .0290, .1960 }, { .0350, .2010 }, { .0350, .2040 }, { .0270, .2060 }, { .0240, .2050 }, { 0, .2050 } }, 28,
                (k, w) => Lit(k is > 10 and < 13 or 17 or 18 or 22 or 23 ? Lit(GILDING, 1.12) : SAMOVAR, k > 24 ? .6 : Polish(w) * (k is > 6 and < 10 ? .93 + .13 * Math.Cos(w * 14) : 1)));
            for (int k = 0; k < 3; k++) Posed(m, C(.0797 * Math.Sin((k - 1) * .34), .1510 + (k == 1 ? .0030 : 0), .0797 * Math.Cos((k - 1) * .34)), C(Math.Sin((k - 1) * .34), .18, Math.Cos((k - 1) * .34)), C(0, 1, 0), q => Turn(q, new[,] { { .0085, -.0010 }, { .0080, .0016 }, { .0055, .0012 }, { 0, .0022 } }, 10, (r, w) => Lit(GILDING, 1.2)));
            // the tap with its key, the ears with grips of dark wood
            m.Stick(new[] { C(0, .0720, .0540), C(0, .0720, .0840), C(0, .0690, .0980), C(0, .0540, .1010) }, new[] { .0085, .0068, .0066, .0056 }, SAMOVAR, t => .95 + .35 * Math.Max(0, Math.Sin(t * 9)), 9); m.Stick(new[] { C(0, .0740, .0850), C(0, .0900, .0850) }, Even(2, .0040), GILDING, t => 1, 7); m.Stick(new[] { C(-.0130, .0980, .0850), C(-.0100, .0910, .0850), C(.0100, .0910, .0850), C(.0130, .0980, .0850) }, Even(4, .0032), GILDING, t => 1.1, 6); Turn(m, new[,] { { .0110, .0520 }, { .0130, .0540 }, { .0100, .0560 } }, 10, (k, w) => Lit(GILDING, 1), C(0, .0170, .0580));
            foreach (int s in new[] { -1, 1 }) { foreach (double y in new[] { .1130, .1640 }) m.Stick(new[] { C(s * .0720, y, 0), C(s * .0900, y + .0020, 0), C(s * .1000, y + (y < .14 ? .0070 : -.0050), 0) }, new[] { .0062, .0050, .0052 }, SAMOVAR, t => 1.15, 7); Turn(m, new[,] { { 0, .1170 }, { .0060, .1180 }, { .0085, .1260 }, { .0070, .1360 }, { .0085, .1500 }, { .0060, .1590 }, { 0, .1600 } }, 9, (k, w) => Lit(DARKWOOD, 1.2 + .2 * Math.Cos(w)), C(s * .1010, 0, 0)); }
        }
        static void Rollring(Sculpt m, int own) { const int N = 6; var row = new double[N + 1, 2]; for (int k = 0; k <= N; k++) { double a = Math.PI - 2 * Math.PI * k / N; row[k, 0] = .0135 + .0068 * Math.Cos(a); row[k, 1] = -.0062 * Math.Sin(a); } Turn(m, row, 12, (k, w) => Lit(CRUSTY, (k is 2 or 3 or 4 ? 1.15 : .90) * (.92 + .16 * Sculpt.Dice(Math.Round(w * 3) + own * 7, k)))); }

        // ---- the bell: it hangs at y .70, its rope comes down at z .18
        internal static void BellTrim(Sculpt m, bool shown)
        {
            // a threshold of slabs, stones round the feet of both posts
            for (int k = 0; k < 4; k++) Beam(m, C(-.1200 + .0800 * k, .0080 + .0030 * (k % 2), .0060 * (k % 2 * 2 - 1)), C(.0370, .0120, .0900 - .0060 * (k % 3)), Lit(FIELDSTONES[k], 1.15), 1701 + k, 1, .7);
            foreach (int s in new[] { -1, 1 })
            {
                for (int k = 0; k < 6; k++) { double w = k * Math.PI / 3 + .4 * s, own = Sculpt.Dice(k, 1705 + s); Cobble(m, C(s * .2400 + .0520 * Math.Cos(w), .0160, .0580 * Math.Sin(w)), .0310 + .0080 * own, .0260 + .0060 * own, .0290, Lit(FIELDSTONES[(k + s + 4) % 4], .95 + .3 * own), 1710 + k + 9 * s); }
                Beam(m, C(s * .2400, .3750, 0), C(.0230, .3750, .0230), HONEYWOOD, 1731 + s, 3); foreach (double y in new[] { .0750, .6400 }) Beam(m, C(s * .2400, y, 0), C(.0270, .0070, .0270), Lit(LAGOON, 1.5), 1734 + s, 1);
                m.Stick(new[] { C(s * .2250, .5500, 0), C(s * .2020, .6250, 0), C(s * .1450, .6950, 0), C(s * .1200, .7180, 0) }, new[] { .0110, .0145, .0145, .0110 }, OAKEN, t => 1.1, 8);
                Turn2(m, C(s * .2400, .6680, .0234), new[,] { { 0, 0 }, { .0060, 0 }, { .0070, .0010 }, { 0, .0030 } }, WROUGHT);
            }
            Beam(m, C(0, .7380, 0), C(.3100, .0210, .0240), OAKEN, 1737, 3); foreach (int s in new[] { -1, 1 }) Posed(m, C(s * .3100, .7380, 0), C(s, 0, 0), C(0, 1, 0), q => Turn(q, new[,] { { .0160, 0 }, { .0190, .0060 }, { .0130, .0130 }, { .0190, .0230 }, { .0150, .0330 }, { 0, .0370 } }, 12, (k, w) => k > 2 ? CORALINK : GILDING));
            // the roof: rafters, boards, five rows of shingles to a side, carved boards on the gables
            double[] RIDGE = C(0, .8500, 0), EAVE = C(0, .7440, .1580); foreach (int e in new[] { -1, 1 })
            {
                double[] low = C(0, EAVE[1], e * EAVE[2]), run = Sculpt.Less(RIDGE, low); double len = Math.Sqrt(run[1] * run[1] + run[2] * run[2]); run = Sculpt.Unit(run); var up = C(0, Math.Abs(run[2]), -run[1] * Math.Sign(run[2]));
                double[] On(double x, double t, double h) => C(x, low[1] + run[1] * len * t + up[1] * h, low[2] + run[2] * len * t + up[2] * h);
                Posed(m, On(0, .5, -.0060), up, run, q => Beam(q, C(0, 0, 0), C(.3200, .0060, len / 2), Lit(HONEYWOOD, .95), 1741 + e, 4)); foreach (int s in new[] { -1, 1 }) { Posed(m, On(s * .2400, .5, -.0220), up, run, q => Beam(q, C(0, 0, 0), C(.0130, .0110, len / 2), OAKEN, 1744 + s, 1)); }
                Shakes(m, On, -.3300, .3300, 5, 13, k => Lit(LAGOON, 1.05 + .50 * Sculpt.Dice(k, 1747 + e)));
                foreach (int s in new[] { -1, 1 }) { Posed(m, On(s * .3310, .50, .0020), up, run, q => Beam(q, C(0, 0, 0), C(.0060, .0150, len / 2 + .0060), CHINA, 1750 + s, 1)); for (int k = 0; k < 5; k++) { var o = On(s * .3385, .10 + .19 * k, .0010); Posed(m, o, C(s, 0, 0), C(0, 1, 0), q => Turn(q, new[,] { { .0075, -.0020 }, { .0070, .0016 }, { 0, .0024 } }, 8, (r, w) => CORALINK)); } }
            }
            m.Stick(new[] { C(-.3500, .8560, 0), C(0, .8570, 0), C(.3500, .8560, 0) }, Even(3, .0125), HONEYWOOD, t => 1.1, 8); foreach (int s in new[] { -1, 1 }) Orb(m, C(s * .3520, .8560, 0), .0175, .0175, .0175, y => GILDING, 12, 8);
            if (shown) Ornaments.Put(m, Ringer, C(0, WindDecor.BELL_UP, 0), 1);
        }
        // rows of shingles with clipped corners: on(x, t, h) is a point of the slope, t 0 at the eave and 1 at the ridge, h above its boards
        static void Shakes(Sculpt m, Func<double, double, double, double[]> on, double x0, double x1, int rows, int n, Func<int, double[]> paint)
        {
            for (int r = 0; r < rows; r++) for (int k = 0; k < n + r % 2; k++)
                {
                    double step = (x1 - x0) / n, a = Math.Max(x0, x0 + step * (k - .5 * (r % 2)) + .0015), b = Math.Min(x1, x0 + step * (k + 1 - .5 * (r % 2)) - .0015); if (b - a < .010) continue;
                    double t0 = (double)r / rows - .035 - .012 * Sculpt.Dice(k, r), t1 = Math.Min(1, (r + 1.35) / rows), cut = Math.Min(.0130, (b - a) * .28), tc = t0 + .050, thick = .0085; double Up(double t) => .0020 + thick * (t1 - t) / (t1 - t0); var c = paint(k + r * n); double own = .9 + .2 * Sculpt.Dice(r, k);
                    double[][] rim = { on(a, t1, Up(t1)), on(a, tc, Up(tc)), on(a + cut, t0, Up(t0)), on(b - cut, t0, Up(t0)), on(b, tc, Up(tc)), on(b, t1, Up(t1)) }; var up = Sculpt.Unit(Rounding.Cross(Sculpt.Less(rim[4], rim[1]), Sculpt.Less(rim[0], rim[1]))); if (up[1] < 0) up = C(-up[0], -up[1], -up[2]);
                    int f = m.Count; for (int i = 0; i < 6; i++) m.Corner(rim[i], up, c, own * (i is 2 or 3 ? 1.22 : i is 1 or 4 ? 1.08 : .82)); for (int i = 1; i < 5; i++) m.Face(f, f + i, f + i + 1);
                    for (int i = 0; i < 5; i++) { double[] p = rim[i], q = rim[i + 1], g = Rounding.Cross(Sculpt.Less(q, p), up); var mid = Sculpt.Less(C((rim[0][0] + rim[3][0]) / 2, (rim[0][1] + rim[3][1]) / 2, (rim[0][2] + rim[3][2]) / 2), C((p[0] + q[0]) / 2, (p[1] + q[1]) / 2, (p[2] + q[2]) / 2)); if (Rounding.Dot(g, mid) > 0) g = C(-g[0], -g[1], -g[2]); g = Sculpt.Unit(g); int e = m.Count; m.Corner(p, g, c, .75); m.Corner(q, g, c, .75); m.Corner(Plus(p, up, -.0070), g, c, .55); m.Corner(Plus(q, up, -.0070), g, c, .55); m.Face(e, e + 1, e + 2); m.Face(e + 1, e + 3, e + 2); }
                }
        }
        // what swings about y 0: the bell on its headstock, the clapper, the arm and the rope with a woven grip
        internal static void Ringer(Sculpt m)
        {
            Beam(m, C(0, -.0120, 0), C(.0520, .0150, .0150), OAKEN, 1761, 2); foreach (int s in new[] { -1, 1 }) Beam(m, C(s * .0260, -.0140, 0), C(.0050, .0190, .0175), Lit(WROUGHT, 1.3), 1762 + s, 1);
            // from under its crown down the inside to the lip, and up the outside
            Turn(m, new[,] { { 0, -.0480 }, { .0400, -.0520 }, { .0580, -.0900 }, { .0700, -.1500 }, { .0900, -.1900 }, { .1050, -.2130 }, { .1130, -.2120 }, { .1120, -.2060 }, { .1010, -.1920 }, { .0900, -.1740 }, { .0900, -.1740 }, { .0905, -.1690 }, { .0860, -.1660 }, { .0860, -.1660 }, { .0750, -.1400 }, { .0690, -.1100 }, { .0670, -.0810 }, { .0670, -.0810 }, { .0685, -.0770 }, { .0650, -.0740 }, { .0650, -.0740 }, { .0600, -.0560 }, { .0480, -.0420 }, { .0260, -.0330 }, { .0100, -.0280 } }, 24, (k, w) => k < 5 ? Lit(BELLBRONZE, .34) : Lit(k is > 8 and < 13 or > 15 and < 20 ? GILDING : BELLBRONZE, (k < 9 ? 1.14 : 1.0) * Polish(w)));
            for (int k = 0; k < 8; k++) { double w = k * Math.PI / 4; Posed(m, C(.0708 * Math.Cos(w), -.1220, .0708 * Math.Sin(w)), C(Math.Cos(w), .15, Math.Sin(w)), C(0, 1, 0), q => Turn(q, new[,] { { .0090, -.0010 }, { .0080, .0022 }, { 0, .0030 } }, 6, (r, a) => GILDING)); }
            m.Stick(new[] { C(0, -.0500, 0), C(0, -.1900, 0) }, Even(2, .0050), WROUGHT, t => 1.2, 6); Orb(m, C(0, -.2000, 0), .0190, .0230, .0190, y => Lit(WROUGHT, 1.5), 12, 8);
            m.Stick(new[] { C(0, -.0120, .0080), C(0, -.0060, .0900), C(0, -.0100, .1800) }, new[] { .0090, .0080, .0070 }, HONEYWOOD, t => 1.05, 8); Turn2(m, C(0, -.0190, .1780), new[,] { { .0085, 0 }, { .0100, .0040 }, { .0100, .0110 }, { .0085, .0150 } }, HEMPEN);
            var rope = new double[23][]; for (int k = 0; k <= 22; k++) rope[k] = C(.0012 * Math.Cos(k * 1.9), -.0100 - .4000 * k / 22, .1800 + .0012 * Math.Sin(k * 1.9)); m.Stick(rope, Even(23, .0042), HEMPEN, t => 1.05 + .22 * Math.Sin(t * 95), 6);
            const int G = 15; var grip = new double[G, 2]; for (int k = 0; k < G; k++) { double t = k / (G - 1.0); grip[k, 0] = .0040 + .0085 * Math.Pow(Math.Sin(Math.PI * Math.Min(1, .08 + .92 * t)), .6); grip[k, 1] = -.3950 + .1100 * t; } Turn(m, grip, 9, (k, w) => ((w / (2 * Math.PI) * 2 + k * .22) % 1 + 1) % 1 < .5 ? CHINA : k > 9 ? CORALINK : Lit(LAGOON, 1.7), C(0, 0, .1800));
            Orb(m, C(0, -.4130, .1800), .0110, .0120, .0110, y => HEMPEN, 9, 6); for (int k = 0; k < 6; k++) { double w = k * Math.PI / 3; m.Stick(new[] { C(.0030 * Math.Cos(w), -.4200, .1800 + .0030 * Math.Sin(w)), C(.0085 * Math.Cos(w), -.4430, .1800 + .0085 * Math.Sin(w)) }, new[] { .0030, .0036 }, HEMPEN, t => 1.1, 4); }
        }

        // ---- the pinwheel: it turns at y .64 before its pole
        internal static void PinTrim(Sculpt m)
        {
            var rows = new double[30, 2]; for (int k = 0; k < 30; k++) { rows[k, 0] = .0165 - .0050 * k / 29; rows[k, 1] = .0300 + .5950 * k / 29; } Turn(m, rows, 12, (k, w) => ((w / (2 * Math.PI) + k * .115) % 1 + 1) % 1 < .5 ? CHINA : Lit(LAGOON, 1.6));
            Turn(m, new[,] { { .0110, .6200 }, { .0170, .6240 }, { .0170, .6560 }, { .0120, .6620 }, { .0080, .6680 }, { .0150, .6780 }, { .0160, .6860 }, { .0100, .6950 }, { 0, .6980 } }, 12, (k, w) => k < 4 ? OAKEN : GILDING);
            // a round of turf between stones
            Turn(m, new[,] { { .0820, -.0100 }, { .0760, .0160 }, { .0480, .0280 }, { .0160, .0330 } }, 18, (k, w) => Lit(C(.100, .280, .045), .85 + .3 * Sculpt.Dice(Math.Round(w * 3), k)), (k, w) => 1 + .05 * Math.Sin(w * 4 + k)); for (int k = 0; k < 9; k++) { double w = k * 2 * Math.PI / 9, own = Sculpt.Dice(k, 1781); Cobble(m, C(.0850 * Math.Cos(w), .0080, .0850 * Math.Sin(w)), .0280 + .0050 * own, .0180 + .0050 * own, .0250, Lit(FIELDSTONES[k % 4], 1.0 + .3 * own), 1782 + k); }
            for (int k = 0; k < 7; k++) { double w = k * .8976 + .3, r = .0480 + .0120 * (k % 2), h = .0560 + .0160 * Sculpt.Dice(k, 1793); double x = r * Math.Cos(w), z = r * Math.Sin(w); var c = k % 3 == 0 ? CORALINK : k % 3 == 1 ? BUTTERCUP : C(.860, .420, .560); m.Stick(new[] { C(x, .0200, z), C(x * 1.12, h, z * 1.12) }, new[] { .0020, .0014 }, C(.110, .330, .050), t => 1, 4); Posed(m, C(x * 1.12, h, z * 1.12), C(x * 6, 1, z * 6), null, q => { Turn(q, new[,] { { 0, -.0030 }, { .0080, .0000 }, { .0150, .0030 }, { .0110, .0036 }, { .0050, .0030 } }, 12, (i, a) => Lit(c, i == 2 ? 1.1 : .85), (i, a) => i is 2 or 3 ? .82 + .18 * Math.Cos(a * 6) : 1); Orb(q, C(0, .0042, 0), .0048, .0030, .0048, y => GILDING, 7, 4); }); }
        }
        // eight sheets folded to the pin, round z, looking at +z
        internal static void Whirligig(Sculpt m)
        {
            double[][] tint = { Lit(LAGOON, 1.7), BUTTERCUP, CORALINK, C(.860, .420, .560) };
            for (int k = 0; k < 8; k++)
            {
                double w0 = Math.PI / 4 * k + .30, co = Math.Cos(w0), si = Math.Sin(w0); var c = tint[k % 4]; Trinkets.Sheet(m, 6, 6, (u, v) =>
                {
                    double a = -v * .86, len = .188 * u * (1 - .34 * v), curl = Math.Sin(Math.PI / 2 * v), x = Math.Cos(a) * len * (1 - .30 * curl * u), y = Math.Sin(a) * len; return C(co * x - si * y, si * x + co * y, .0060 + .0460 * curl * Math.Sin(Math.PI * Math.Min(1, u * .85)));
                }, (u, v) => u > .86 ? CHINA : Mix(c, CHINA, v * v * .45), .84);
            }
            Posed(m, C(0, 0, -.0130), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { .0090, 0 }, { .0090, .0420 }, { .0200, .0460 }, { .0210, .0520 }, { .0150, .0600 }, { 0, .0640 } }, 14, (k, w) => GILDING));
        }
    }
}
