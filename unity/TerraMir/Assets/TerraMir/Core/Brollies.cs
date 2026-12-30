// Step U1134: the residents' umbrellas. The page's one is a cone of eight triangles on a stick. Now the cloth is stretched over eight ribs and hangs in a bow between them, each umbrella has its own pattern (plain with a
// band, panels by turns, a ring of petals), below one sees the ribs and their stays, and the stick ends in a crook. As large as before and where it was: the hand of whoever carries it does not move.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        const int RIBS = 8; const double SHADE = .252, CROWNY = .772;
        // w: round the stick, 0 to 1; r: from the stick to the hem, 0 to 1
        static double[] Domed(double w, double r, double under = 0)
        {
            double a = 2 * Math.PI * w, f = w * RIBS - Math.Floor(w * RIBS), between = Math.Sin(Math.PI * f), wide = SHADE * r * (1 - .075 * between * r * r); return C(.07 + Math.Cos(a) * wide, CROWNY - .112 * Math.Pow(r, 1.75) - .010 * between * Math.Sin(Math.PI * Math.Min(1, r * .9)) + .012 * between * r * r * r - under, .03 + Math.Sin(a) * wide);
        }

        static void Brolly(Sculpt m, int kind)
        {
            int col = Umbrellas.UMB_COL[kind]; var own = Evening.Lin(col); var cloth = C(own[0], own[1], own[2]); double[] pale = Mix(cloth, C(.90, .84, .70), .80), deep = Lit(cloth, .60), wood = C(.24, .125, .055), steel = C(.42, .41, .38);
            double[] Paint(double w, double r)
            {
                int panel = (int)Math.Floor(w * RIBS + 1e-6) % RIBS; double f = w * RIBS - Math.Floor(w * RIBS + 1e-6), seam = 1 - .16 * Math.Pow(Math.Abs(f - .5) * 2, 8); var c = cloth; if (kind % 3 == 0) c = r > .78 && r < .93 ? pale : cloth; else if (kind % 3 == 1) c = panel % 2 == 0 ? cloth : pale; else c = r < .30 + .34 * Math.Sin(Math.PI * f) ? pale : cloth;
                return Lit(c, seam * (.93 + .10 * r));
            }
            const int EACH = 4, ROWS = 8; for (int side = 0; side < 2; side++) for (int p = 0; p < RIBS; p++)      // each panel has its own corners, so that the seams are sharp
            {
                int from = m.Count, first = m.Tri.Count, rows = side == 0 ? ROWS : 4; for (int k = 0; k <= EACH; k++) for (int q = 0; q <= rows; q++)
                {
                    double w = (p + k / (double)EACH) / RIBS, r = side == 0 ? q / (double)rows : 1 - q / (double)rows, inner = Math.Max(1e-4, r); const double E = .004; var g = Sculpt.Unit(Rounding.Cross(Sculpt.Less(Domed(w, inner + E), Domed(w, Math.Max(0, inner - E))), Sculpt.Less(Domed((p + Math.Max(.02, k / (double)EACH - .1)) / RIBS, inner), Domed((p + Math.Min(.98, k / (double)EACH + .1)) / RIBS, inner))));
                    if (g[1] < 0 == (side == 0)) g = C(-g[0], -g[1], -g[2]); m.Corner(Domed(w, r, side * .0022), g, Paint((p + Math.Min(.999, k / (double)EACH)) / RIBS, r), side == 0 ? 1 : .62);
                }
                for (int k = 0; k < EACH; k++) for (int q = 0; q < rows; q++) { int a = from + k * (rows + 1) + q; m.Lay(a, a + 1, a + rows + 1); m.Lay(a + 1, a + rows + 2, a + rows + 1); } m.Settle(first);
            }
            for (int p = 0; p < RIBS; p++)
            {
                double w = p / (double)RIBS; var rib = new double[4][]; for (int k = 0; k < 4; k++) rib[k] = Domed(w, .06 + .95 * k / 3, .0052); m.Stick(rib, Even(4, .0022), steel, t => 1, 4);
                var end = Domed(w, 1, .001); m.Stick(new[] { end, Domed(w, 1.045, .003) }, new[] { .0042, .0034 }, pale, t => 1, 5); m.Stick(new[] { C(.07, .690, .03), Domed(w, .52, .006) }, Even(2, .0016), steel, t => .9, 3);      // a stay from the slide on the stick
            }
            m.Stick(new[] { C(.07, .672, .03), C(.07, .700, .03) }, Even(2, .0115), Lit(wood, 1.5), t => 1, 7);      // the slide
            m.Stick(new[] { C(.07, .764, .03), C(.07, .784, .03), C(.07, .806, .03) }, new[] { .0125, .0070, .0028 }, wood, t => 1.1, 7);
            var stick = new double[13][]; stick[0] = C(.07, .770, .03); stick[1] = C(.07, .50, .03); stick[2] = C(.07, .262, .03); for (int k = 1; k <= 10; k++) { double a = Math.PI * 1.08 * k / 10; stick[2 + k] = C(.07 + .021 * (1 - Math.Cos(a)), .262 - .026 * Math.Sin(a), .03); }
            var thick = new double[13]; for (int k = 0; k < 13; k++) thick[k] = k < 2 ? .0066 : .0086 - .0012 * Math.Max(0, k - 10); m.Stick(stick, thick, wood, t => t < .85 ? 1 : 1.35, 7); m.Stick(new[] { C(.07, .286, .03), C(.07, .276, .03) }, Even(2, .0108), C(.62, .42, .12), t => 1, 7);      // a ring of brass over the crook
        }

        // a hailstone: a lump of milky ice, clearer at its rim. The page's was as large as a dandelion's clock and white like a golf ball
        static void Hailstone(Sculpt m)
        {
            int from = m.Count, first = m.Tri.Count; const int A = 7, U = 5; for (int u = 0; u <= U; u++) for (int k = 0; k < A; k++) { double a = Math.PI * u / U, w = 2 * Math.PI * (k + .5 * (u & 1)) / A; var d = C(Math.Sin(a) * Math.Cos(w), Math.Cos(a), Math.Sin(a) * Math.Sin(w)); double r = .0135 * (.86 + .26 * Sculpt.Dice(u * A + (u == 0 || u == U ? 0 : k), 5521)); m.Corner(C(d[0] * r, d[1] * r, d[2] * r), d, Mix(C(.58, .70, .78), C(.88, .92, .95), .5 + .5 * d[1])); }
            for (int u = 0; u < U; u++) for (int k = 0; k < A; k++) { int a = from + u * A + k, b = from + u * A + (k + 1) % A; m.Lay(a, b, a + A); m.Lay(b, b + A, a + A); } m.Settle(first); m.Light(from, first);
        }
    }
}
