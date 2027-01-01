// Step U1255: what is needed at the market (Core/Marketlife): scales of brass with two pans on cords, their weights, the goods one by one, a basket for whoever buys, a box to stand on. And the small scene for «Занятия» and «Что нового».
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static double[] Weighbrass(double k = 1) => C(.720 * k, .450 * k, .100 * k);
        // the foot of the scales: a board with brass feet, the column, a little dial for the pointer, which whoever sells looks at (−z)
        static void Weighbase(Sculpt m)
        {
            Beam(m, C(0, .0160, 0), C(.088, .0075, .046), OAKEN, 12550, 1, .4); Beam(m, C(0, .0070, 0), C(.080, .0035, .040), Lit(OAKEN, .7), 12551, 1, .3); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Orb(m, C(a * .072, .0045, b * .034), .0085, .0045, .0085, y => Weighbrass(.9), 10, 5);
            double p = Marketstall.PIVOT; Turn(m, new[,] { { 0, .0220 }, { .0300, .0220 }, { .0310, .0250 }, { .0240, .0290 }, { .0120, .0340 }, { .0078, .0440 }, { .0078, .0900 }, { .0105, .0930 }, { .0105, .0970 }, { .0070, .1000 }, { .0062, p - .014 }, { .0095, p - .010 }, { .0110, p }, { .0095, p + .010 }, { .0050, p + .014 }, { .0070, p + .021 }, { .0058, p + .027 }, { 0, p + .031 } }, 18, (k, w) => k is 7 or 8 or 11 or 12 or 13 ? Weighbrass(1.15) : Weighbrass());
            Posed(m, C(0, p - .078, -.0088), C(0, 0, -1), C(0, 1, 0), q => Turn(q, new[,] { { 0, 0 }, { .0250, 0 }, { .0262, .0016 }, { .0250, .0032 }, { .0222, .0032 }, { .0215, .0024 }, { 0, .0024 } }, 24, (k, w) => k > 4 ? C(.90, .86, .74) : Weighbrass(1.1))); foreach (int s in new[] { -2, -1, 0, 1, 2 }) { double a = s * .42; m.Stick(new[] { C(Math.Sin(a) * .0135, p - .078 - Math.Cos(a) * .0135, -.0118), C(Math.Sin(a) * .0195, p - .078 - Math.Cos(a) * .0195, -.0118) }, new[] { .0011, .0011 }, s == 0 ? C(.66, .10, .05) : C(.10, .09, .08), t => 1, 5); }
        }
        // the beam, its middle at 0: two arms that taper, a hook at each end, the pointer that hangs down before the dial
        static void Weighbeam(Sculpt m)
        {
            double l = Marketstall.ARM; foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(0, .0010, 0), C(s * l * .35, .0085, 0), C(s * l * .75, .0070, 0), C(s * l, 0, 0) }, new[] { .0088, .0074, .0052, .0040 }, Weighbrass(), t => 1, 10); Orb(m, C(s * l, .0005, 0), .0066, .0066, .0066, y => Weighbrass(1.15), 10, 7); m.Stick(new[] { C(s * l, -.003, 0), C(s * l, -.011, 0) }, new[] { .0020, .0020 }, Weighbrass(.8), t => 1, 6); }
            Posed(m, C(0, 0, 0), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { 0, -.0135 }, { .0125, -.0135 }, { .0145, -.0110 }, { .0145, .0110 }, { .0125, .0135 }, { 0, .0135 } }, 18, (k, w) => Weighbrass(1.15))); m.Stick(new[] { C(0, -.006, -.0155), C(0, -.060, -.0155), C(0, -.0940, -.0150) }, new[] { .0026, .0020, .0006 }, C(.62, .09, .05), t => 1, 7);
        }
        // a pan under its hook (0): a ring, three cords, a flat dish
        static void Weighpan(Sculpt m)
        {
            double d = Marketstall.CORD, r = Marketstall.PAN; Orb(m, C(0, -.0140, 0), .0055, .0055, .0055, y => Weighbrass(1.1), 9, 6); for (int k = 0; k < 3; k++) { double w = 2 * Math.PI * k / 3 + Math.PI / 6, c = Math.Cos(w), s = Math.Sin(w); m.Stick(new[] { C(c * .002, -.0150, s * .002), C(c * r * .50, -.0150 - (d - .027) * .5, s * r * .50), C(c * (r - .002), -d + .0125, s * (r - .002)) }, new[] { .0015, .0015, .0015 }, C(.66, .46, .22), t => 1 + .2 * Math.Sin(t * 70), 5); Orb(m, C(c * (r - .0015), -d + .0115, s * (r - .0015)), .0034, .0034, .0034, y => Weighbrass(.9), 7, 5); }
            Turn(m, new[,] { { 0, -d - .0050 }, { .0300, -d - .0045 }, { r - .012, -d - .0010 }, { r - .002, -d + .0080 }, { r, -d + .0120 }, { r - .0016, -d + .0128 }, { r - .0046, -d + .0085 }, { r - .0140, -d + .0012 }, { .0300, -d }, { 0, -d } }, 30, (k, w) => k is 4 or 5 ? Weighbrass(1.25) : k > 5 ? Weighbrass(.92) : Weighbrass(.8));
        }
        // a brass weight: 0 one pound, 1 two, 2 five
        static void Poise(Sculpt m, int nth) { double r = nth == 0 ? .0110 : nth == 1 ? .0145 : .0195, h = nth == 0 ? .0190 : nth == 1 ? .0240 : .0320; Turn(m, new[,] { { 0, 0 }, { r * .90, 0 }, { r, h * .08 }, { r, h * .78 }, { r * .90, h * .88 }, { r * .42, h * .96 }, { r * .30, h * 1.08 }, { r * .52, h * 1.20 }, { r * .54, h * 1.32 }, { r * .34, h * 1.42 }, { 0, h * 1.45 } }, 20, (k, w) => k is 3 or 4 || k > 6 ? Weighbrass(1.15) : Weighbrass()); }

        // ---- the goods, lying on 0
        static void Carrotbunch(Sculpt m)
        {
            double[] root = C(.860, .270, .030), leaf = C(.160, .360, .050); for (int k = 0; k < 3; k++) { double z = (k - 1) * .0165, y = k == 1 ? .0250 : .0105, turn = (k - 1) * .10; var a = C(.022, y, z * .75); double X(double l) => a[0] - l * Math.Cos(turn); double Z(double l) => a[2] + l * Math.Sin(turn); m.Stick(new[] { C(X(-.003), y + .0005, Z(-.003)), C(X(.004), y, Z(.004)), C(X(.022), y - .0005, Z(.022)), C(X(.050), y - .0025, Z(.050)), C(X(.076), y - .0055, Z(.076)) }, new[] { .0060, .0102, .0094, .0060, .0012 }, root, t => 1 + .10 * Math.Sin(t * 60), 9); for (int q = 0; q < 3; q++) { double e = (q - 1) * .50 + (k - 1) * .22, l = .050 + .012 * Sculpt.Dice(k * 3 + q, 1255); m.Stick(new[] { C(.022, y + .001, z * .7), C(.022 + l * .5 * Math.Cos(e), y + .006 + .004 * q, z * .7 + l * .5 * Math.Sin(e)), C(.022 + l * Math.Cos(e), y + .002 + .003 * q, z * .7 + l * Math.Sin(e)) }, new[] { .0022, .0050, .0016 }, leaf, t => .85 + .35 * t, 6); } }
            var tie = new List<double[]>(); for (int k = 0; k <= 10; k++) { double w = 2 * Math.PI * k / 10; tie.Add(C(.026, .0170 + .0165 * Math.Sin(w), .0200 * Math.Cos(w))); } m.Stick(tie, Even(11, .0022), C(.100, .240, .520), t => 1, 5);
        }
        static void Cabbagehead(Sculpt m) => Ornaments.Put(m, q => Festivitiesgreen(q), C(0, 0, 0), Weighing.SIZES[Weighing.CABBAGE] / .040, 0);
        // a firm head, its outer leaves folded close to it
        static void Festivitiesgreen(Sculpt m)
        {
            double[] heart = C(.480, .660, .200), leaf = C(.190, .440, .080); Orb(m, C(0, .042, 0), .0340, .0345, .0340, y => Lit(heart, .85 + .25 * y), 14, 9); for (int ring = 0; ring < 2; ring++) for (int k = 0; k < 5; k++)
            {
                double w0 = 2 * Math.PI * (k + .5 * ring) / 5, high = ring == 0 ? .30 : .62; double[] At(double u, double v) { double w = w0 + (u - .5) * 1.75 * (1 - .35 * v * v), a = -1.25 + (high + 1.15) * v, r = .0375 + .0030 * (1 - ring) + .0050 * v * v + .0012 * Math.Sin(u * 26) * v; return C(Math.Cos(w) * Math.Cos(a) * r, Math.Max(.0010, .040 + Math.Sin(a) * r), Math.Sin(w) * Math.Cos(a) * r); }
                Plate(m, 6, 4, At, (u, v) => .0012, (u, v, side) => { double rib = Math.Exp(-(u - .5) * (u - .5) * 420); return Lit(Mix(leaf, C(.560, .700, .320), rib * .8), .85 + .35 * v); });
            }
        }
        static void Pumpkinround(Sculpt m)
        {
            double r = Weighing.SIZES[Weighing.PUMPKIN]; double[] skin = C(.860, .330, .040); Turn(m, new[,] { { 0, .0030 }, { r * .30, .0010 }, { r * .66, .0040 }, { r * .92, r * .36 }, { r, r * .80 }, { r * .93, r * 1.22 }, { r * .68, r * 1.58 }, { r * .34, r * 1.66 }, { r * .12, r * 1.56 }, { 0, r * 1.54 } }, 40, (k, w) => Lit(skin, .80 + .28 * Math.Abs(Math.Cos(w * 5))), (k, w) => k == 0 || k == 9 ? 1 : .93 + .09 * Math.Sqrt(Math.Abs(Math.Cos(w * 5)))); m.Stick(new[] { C(0, r * 1.50, 0), C(.002, r * 1.72, 0), C(.009, r * 1.94, .002) }, new[] { .0068, .0044, .0050 }, C(.240, .320, .070), t => 1 - .2 * t, 7);
        }
        static void Marketapple(Sculpt m) => Apple(m, C(0, .0205, 0), .0225, C(.800, .080, .040), C(.900, .580, .150), 12560);
        internal static void Stallgood(Sculpt m, int kind) { if (kind == Weighing.APPLE) Marketapple(m); else if (kind == Weighing.CARROT) Carrotbunch(m); else if (kind == Weighing.CABBAGE) Cabbagehead(m); else Pumpkinround(m); }
        static void Marketbasket(Sculpt m) => Basket(m, Bowed(.0410, .0500, 0, .0460), 5, 14, C(.56, .315, .105), WITHYDARK, .0048, .0480, .1060, .0040, 12555);
        // a box for whoever is too small
        static void Marketbox(Sculpt m)
        {
            double w = .084, d = .058, h = Marketstall.STEP; for (int k = 0; k < 3; k++) { double y = .020 + k * .041; foreach (int s in new[] { -1, 1 }) { Beam(m, C(0, y, s * (d - .006)), C(w - .002, .0175, .0055), k == 1 ? PINEWOOD : Lit(PINEWOOD, .9), 12570 + k * 2 + s, 1, .4); Beam(m, C(s * (w - .006), y, 0), C(.0055, .0175, d - .013), Lit(PINEWOOD, .85), 12580 + k * 2 + s, 3, .4); } } for (int k = 0; k < 3; k++) Beam(m, C(0, h - .0065, (k - 1) * .0400), C(w, .0065, .0185), k == 1 ? Lit(HONEYWOOD, 1.25) : Lit(HONEYWOOD, 1.1), 12590 + k, 1, .4); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Beam(m, C(a * (w - .016), h * .46, b * (d - .016)), C(.0065, h * .46, .0065), OAKEN, 12600 + a + 2 * b, 2, .3);
        }
        // a counter with the scales on it: a pumpkin is lighter than five pounds of brass and two pounds more
        static void Toymarket(Sculpt m)
        {
            Toyplanks(m, 1255); Beam(m, C(0, .120, 0), C(.330, .108, .120), C(.020, .300, .290), 12610, 2, .2); foreach (int s in new[] { -1, 1 }) Beam(m, C(s * .318, .120, .004), C(.018, .112, .124), Sailcream(), 12612 + s, 2, .2); Beam(m, C(0, .240, 0), C(.355, .014, .145), HONEYWOOD, 12614, 1, .4); double up = .254, size = 1.45, tilt = .13, l = Marketstall.ARM;
            Ornaments.Put(m, Weighbase, C(0, up, 0), size, Math.PI); Posed(m, C(0, up + Marketstall.PIVOT * size, 0), C(Math.Sin(tilt), Math.Cos(tilt), 0), C(0, 0, 1), q => Ornaments.Put(q, Weighbeam, C(0, 0, 0), size, 0)); foreach (int s in new[] { -1, 1 }) { double x = s * l * size * Math.Cos(tilt), y = up + (Marketstall.PIVOT - s * l * Math.Sin(tilt)) * size; Ornaments.Put(m, Weighpan, C(x, y - .011 * size, 0), size, s * .4); double f = y - (Marketstall.CORD + .011) * size; if (s > 0) { Ornaments.Put(m, Pumpkinround, C(x, f, 0), size, .3); } else { Ornaments.Put(m, q => Poise(q, 2), C(x - .012, f, .010), size, 0); } }
            Ornaments.Put(m, Marketbasket, C(-.215, .012, .215), 1.75, .5); foreach (var p in new[] { C(-.235, .070, .205), C(-.185, .070, .225), C(-.215, .095, .215) }) Ornaments.Put(m, Marketapple, p, 1.55, p[0] * 40); Ornaments.Put(m, Cabbagehead, C(.215, .012, .215), 1.60, .4); Ornaments.Put(m, Carrotbunch, C(.060, .012, .235), 1.50, .5);
        }
    }
}
