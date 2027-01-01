// Step U1240: the hot-air balloon the player flies in (Core/Skyride): what it is made of. A round bag of sixteen gores over a wicker basket with a burner between them. The cloth has one of eight pairs of colours and one of four
// cuts (stripes, zigzag, spiral, checks); each cut is two models, one for each colour, white here and tinted when drawn. The bag is seen from inside, too: who stands in the basket looks up into it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public struct Aircloth
    {
        public const int GORES = 16, ROWS = 12; const double K = 1.2, LIFT = 2.944, TWIST = 5.5, TOOTH = .050; const int WAIST = 5;      // the bag in its own measure is 1.04 wide and reaches from −1.42 to 1.22
        public const double MOUTH = LIFT - 1.42 * K, CROWN = LIFT + 1.22 * K, WIDEST = 1.04 * K, FLOOR = .046, RAIL = .300, HALF = .270, FIRE = .870;      // heights over the underside of the basket: the mouth of the bag, its top; the boards one stands on, the rail; half the basket; where the flame begins
        public static readonly string[] DESIGNS = { "Полосы", "Зигзаг", "Спираль", "Клетка" };
        public int Hue, Design;
        public string Saved => Hue + "," + Design;
        public static Aircloth Read(string s) { var q = (s ?? "").Split(','); var c = new Aircloth { Hue = 0, Design = 0 }; if (q.Length >= 2 && int.TryParse(q[0], out int h) && int.TryParse(q[1], out int d) && h >= 0 && h < Kitecraft.DYES.Length && d >= 0 && d < DESIGNS.Length) { c.Hue = h; c.Design = d; } return c; }
        public int Colour(bool second) => second ? Kitecraft.DYES[Hue].B : Kitecraft.DYES[Hue].A;

        // ---- its shape: v from 0, the mouth, to 1, the top
        public static void Round(double v, out double y, out double r)
        {
            const double W = WAIST / (double)ROWS; const double LOW = -.25; if (v <= W) { double q = Math.Max(0, v) / W; y = -1.42 + (LOW + 1.42) * q; r = .300 + .723 * Math.Pow(Math.Sin(Math.PI / 2 * q), 1.15); }
            else { double from = Math.Asin((LOW + .02) / 1.24), a = from + (Math.PI / 2 - from) * Math.Min(1, (v - W) / (1 - W)); y = -.02 + 1.24 * Math.Sin(a); r = 1.04 * Math.Cos(a); } y = y * K + LIFT; r *= K;
        }
        static double Ease(double a, double b, double x) { double t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }
        // where a corner of the cut lies on the bag: the spiral winds, the zigzag goes up and down by two gores
        static void Warp(int design, ref double u, ref double v) { if (design == 2) u += TWIST * v; else if (design == 1) v += Tooth(u, v); }
        static double Tooth(double u, double v) { double f = ((u / 2) % 1 + 1) % 1; return TOOTH * (1 - 4 * Math.Abs(f - .5)) * Ease(0, .14, v) * (1 - Ease(.80, 1, v)); }
        // which of the two colours a field of the cut has
        public static bool Second(int design, int gore, int row) { switch (design) { case 1: return (row / 2 & 1) == 1; case 2: return (gore / 2 & 1) == 1; case 3: return (gore / 2 + row / 2 & 1) == 1; default: return (gore & 1) == 1; } }
        public static void At(int design, double u, double v, out double w, out double y, out double r) { Warp(design, ref u, ref v); Round(v, out y, out r); w = 2 * Math.PI * u / GORES; }

        // ---- a small picture of it for a button, rows from below; what is not balloon is clear
        public static byte[] Picture(int hue, int design, int wide, int high)
        {
            var to = new byte[wide * high * 4]; var cloth = new Aircloth { Hue = hue, Design = design }; const int SS = 3; double scale = (CROWN + .14) / high; double[] a = Hex(cloth.Colour(false)), b = Hex(cloth.Colour(true)), gold = Hex(0xe0a63a), straw = Hex(0xb98348), dark = Hex(0x7a5a38);
            for (int j = 0; j < high; j++) for (int i = 0; i < wide; i++)
            {
                double red = 0, green = 0, blue = 0, full = 0; for (int q = 0; q < SS * SS; q++)
                {
                    double x = (i + (q % SS + .5) / SS - wide * .5) * scale, y = (j + (q / SS + .5) / SS) * scale - .05; double[] c = null; double light = 1;
                    if (y >= MOUTH && y <= CROWN) { double v = Upward(y); Round(v, out _, out double r); if (Math.Abs(x) <= r) { double s = r < 1e-6 ? 0 : x / r, u = Math.Asin(Math.Max(-1, Math.Min(1, s))) / (2 * Math.PI) * GORES + .5, d = v; if (design == 2) u -= TWIST * v; else if (design == 1) d -= Tooth(u, v); int g = ((int)Math.Floor(u) % GORES + GORES) % GORES; c = v < .055 ? gold : Second(design, g, Math.Max(0, Math.Min(ROWS - 1, (int)(d * ROWS)))) ? b : a; light = .70 + .34 * Math.Sqrt(Math.Max(0, 1 - s * s)) - .10 * s; } }
                    else if (y >= 0 && y < RAIL + .16 && Math.Abs(x) < HALF + .06) { c = y > RAIL + .08 ? dark : straw; light = 1 - .5 * Math.Abs(x); } else if (y >= RAIL && y < MOUTH) { double at = HALF + .02 + (.34 - HALF) * (y - RAIL) / (MOUTH - RAIL); if (Math.Abs(Math.Abs(x) - at) < .035) c = dark; }
                    if (c == null) continue; full++; red += c[0] * light; green += c[1] * light; blue += c[2] * light;
                }
                if (full == 0) continue; int p = (j * wide + i) * 4; to[p] = Byte(red / full); to[p + 1] = Byte(green / full); to[p + 2] = Byte(blue / full); to[p + 3] = Byte(full / (SS * SS));
            }
            return to;
        }
        static double Upward(double y) { double low = 0, high = 1; for (int k = 0; k < 22; k++) { double v = (low + high) / 2; Round(v, out double at, out _); if (at < y) low = v; else high = v; } return (low + high) / 2; }
        static double[] Hex(int c) => new[] { (c >> 16 & 255) / 255.0, (c >> 8 & 255) / 255.0, (c & 255) / 255.0 };
        static byte Byte(double x) => (byte)Math.Max(0, Math.Min(255, Math.Round(x * 255)));
    }

    public static partial class Herds
    {
        // the fields of one colour, white: each from outside and, on the same corners, from inside
        static void Airbag(Sculpt m, int design, bool second)
        {
            const int N = 3, H = 2; var white = C(1, 1, 1); for (int row = 0; row < Aircloth.ROWS; row++) for (int g = 0; g < Aircloth.GORES; g++)
            {
                if (Aircloth.Second(design, g, row) != second) continue; for (int side = 1; side >= -1; side -= 2)
                {
                    int from = m.Count; for (int k = 0; k <= H; k++) for (int i = 0; i <= N; i++)
                    {
                        double u = g + i / (double)N, v = (row + k / (double)H) / Aircloth.ROWS, bulge = Math.Sin(Math.PI * i / N); Aircloth.At(design, u, v, out double w, out double y, out double r); Aircloth.At(design, u, Math.Min(1, v + .012), out _, out double y1, out double r1); Aircloth.At(design, u, Math.Max(0, v - .012), out _, out double y0, out double r0);
                        double belly = 1 + .026 * bulge * Ease(.02, .30, v) * (1 - Ease(.90, 1, v)), bend = .16 * (i / (double)N - .5), dr = r1 - r0, dy = Math.Max(1e-4, y1 - y0); if (v >= .999) { dy = 0; dr = -1; }
                        m.Corner(C(r * belly * Math.Sin(w), y, r * belly * Math.Cos(w)), C(side * dy * Math.Sin(w + bend), -side * dr, side * dy * Math.Cos(w + bend)), white, side > 0 ? .90 + .10 * bulge : .97);
                    }
                    for (int k = 0; k < H; k++) for (int i = 0; i < N; i++) { int a = from + k * (N + 1) + i; bool tip = row == Aircloth.ROWS - 1 && k == H - 1; if (side > 0) { m.Face(a, a + 1, a + N + 1); if (!tip) m.Face(a + 1, a + N + 2, a + N + 1); } else { m.Face(a, a + N + 1, a + 1); if (!tip) m.Face(a + 1, a + N + 1, a + N + 2); } }
                }
            }
        }
        // what has colours of its own: the golden mouth, the belt and the crown of the bag, the ropes, the frame with the burner
        static void Airtrim(Sculpt m)
        {
            double mouth = Aircloth.MOUTH, r0 = .360; Turn(m, new[,] { { r0, mouth - .030 }, { r0 + .014, mouth - .020 }, { r0 + .020, mouth + .030 }, { r0 + .024, mouth + .080 }, { r0 + .012, mouth + .086 }, { r0 - .012, mouth + .030 }, { r0 - .012, mouth - .020 }, { r0, mouth - .030 } }, 32, (k, w) => Lit(GOLDEN, k == 1 ? .88 : 1.08));
            double top = Aircloth.CROWN; Turn(m, new[,] { { .300, top - .040 }, { .302, top - .022 }, { .200, top + .004 }, { .090, top + .020 }, { .050, top + .024 }, { .040, top + .046 }, { 0, top + .056 } }, 24, (k, w) => Lit(GOLDEN, .94 + .04 * k));
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 })
            {
                double b = Aircloth.HALF - .030, f = .168; m.Stick(new[] { C(b * x, .060, b * z), C(b * x, Aircloth.RAIL, b * z), C((b + f) / 2 * x, .560, (b + f) / 2 * z), C(f * x, .770, f * z) }, Even(4, .0100), LEATHER, t => t > .35 ? .92 + .08 * Math.Sin(t * 90) : 1, 7);
                foreach (double off in new[] { -.36, .36 }) { double w = Math.Atan2(x, z) + off; m.Stick(new[] { C(f * x, .768, f * z), C((f * x + r0 * Math.Sin(w)) / 2, (.768 + mouth) / 2, (f * z + r0 * Math.Cos(w)) / 2), C(r0 * Math.Sin(w), mouth, r0 * Math.Cos(w)) }, Even(3, .0058), C(.44, .33, .18), t => .95 + .12 * Math.Sin(t * 70), 5); } Orb(m, C(f * x, .772, f * z), .0165, .0165, .0165, y => BRASSY, 9, 6);
                m.Stick(new[] { C(f * x, .770, f * z), C(.052 * x, .792, .052 * z) }, Even(2, .0075), WROUGHT, t => 1.3, 6);
            }
            foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(-.168, .770, .168 * s), C(.168, .770, .168 * s) }, Even(2, .0095), WROUGHT, t => 1.35, 7); m.Stick(new[] { C(.168 * s, .770, -.168), C(.168 * s, .770, .168) }, Even(2, .0095), WROUGHT, t => 1.35, 7); }
            Turn(m, new[,] { { 0, .744 }, { .050, .746 }, { .064, .760 }, { .066, .800 }, { .056, .812 }, { .048, .842 }, { .056, .866 }, { .047, .866 }, { .038, .836 }, { 0, .830 } }, 18, (k, w) => k >= 7 ? CHARRED : Lit(TIN, k == 2 || k == 3 ? 1.15 : .95)); for (int k = 0; k < 3; k++) Turn(m, new[,] { { .0655, .766 + .013 * k }, { .0715, .770 + .013 * k }, { .0655, .774 + .013 * k } }, 18, (j, w) => Lit(COPPERY(), j == 1 ? 1.2 : .9)); m.Stick(new[] { C(.060, .780, 0), C(.150, .725, -.070), C(.212, .520, -.196), C(.224, .300, -.224) }, Even(4, .0052), COPPERY(), t => 1, 6);
        }
        static double[] COPPERY() => C(.66, .30, .135);
        static void Aircar(Sculpt m)
        {
            double h = Aircloth.HALF; Basket(m, Squared(h, h, .012, Aircloth.RAIL - .012, .07), 7, 26, WITHY, WITHYDARK, .0120, 0, 0, 0, 2801); foreach (int x in new[] { -1, 1 }) { Rail(m, C(-h - .010, Aircloth.RAIL - .002, (h - .004) * x), C(h + .010, Aircloth.RAIL - .002, (h - .004) * x), .0175, .0165, LEATHER, 2803, 1); Rail(m, C((h - .004) * x, Aircloth.RAIL - .001, -h - .008), C((h - .004) * x, Aircloth.RAIL - .001, h + .008), .0165, .0175, LEATHER, 2805, 1); }
            for (int k = 0; k < 6; k++) Beam(m, C(-.200 + .080 * k, .036, 0), C(.0385, .0100, .236), Lit(HONEYWOOD, k % 2 == 0 ? .95 : 1.06), 2807 + k, 2); foreach (int z in new[] { -1, 1 }) Beam(m, C(0, .008, .150 * z), C(.230, .0085, .020), DARKWOOD, 2815 + z, 0);
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) { double a = (h + .034) * x, b = .120 * z; m.Stick(new[] { C(h * x, Aircloth.RAIL + .012, b), C(a, .262, b), C(a, .210, b) }, Even(3, .0042), C(.44, .33, .18), t => 1, 5); Rumple(m, C(a, .150, b), .0360, .0780, .0330, C(.60, .47, .27), x + 2 * z + 7); Turn(m, new[,] { { .0110 + 0, .2200 }, { .0140, .2240 }, { .0110, .2280 } }, 8, (k, w) => C(.44, .33, .18)); }
            Posed(m, C(0, .190, h + .004), C(0, 0, 1), C(0, 1, 0), q => { Turn(q, new[,] { { .066, 0 }, { .066, .006 }, { .058, .010 }, { 0, .010 } }, 24, (k, w) => k < 3 ? Lit(GOLDEN, 1.05) : SIGNCREAM); Starlet(q, C(0, .0125, 0), C(0, 1, 0), .046, ROOMROSE); });
            for (int k = 0; k < 2; k++) m.Stick(Ring(.050, .050, .056 + .014 * k, 14), Even(15, .0075), C(.50, .38, .21), t => .9 + .15 * Math.Sin(t * 80), 6);
        }
    }
}
