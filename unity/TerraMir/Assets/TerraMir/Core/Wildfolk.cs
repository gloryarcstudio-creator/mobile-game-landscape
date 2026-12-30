// Step U810: more beasts drawn anew: baboons, the sea otter, bat-eared foxes, capybara, tapirs, the giant anteater, mouflons, dik-diks, the donkey with its baskets, mongooses, the armadillo.
// On the page they are balls and boxes. Here each has one body from nose to tail, its own coat and face: the baboon's mantle, the anteater's black band edged in white and its great tail, the young
// tapir's dashes, the mouflon's ringed horns, the donkey's cross and woven baskets, the mongoose's bands, the armadillo's plates. As large as before, turning about the same points.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // hair hanging down all round a tail or a brush: n locks along the hide, from its root to its end
        static void Bush(Sculpt m, Hide h, double u0, double u1, int n, double length, double wide, double back, double fall, Func<double, double[]> paint, int seed)
        {
            for (int k = 0; k < n; k++) { double u = u0 + (u1 - u0) * ((k * .7548777 + .3) % 1), w = 2 * Math.PI * ((k * .5698403) % 1); double[] p = h.At(u, w), g = h.Out(u, w), a = Sculpt.Unit(Sculpt.Less(h.At(Math.Min(h.N - 1, u + .2), w), h.At(Math.Max(0, u - .2), w))); Lock(m, Plus(p, g, -.003), Sculpt.Unit(C(a[0] * back + g[0] * .55, a[1] * back + g[1] * .55 - fall, a[2] * back + g[2] * .55)), g, length * (.75 + .5 * Sculpt.Dice(k, seed)), wide, paint(u), .84 + .34 * Sculpt.Dice(k, seed + 1), .05, k % 3 == 0); }
        }
        // cloth laid on a back, off above it, from w0 on one side to w1 on the other
        static void Cloth(Sculpt m, Hide h, double u0, double u1, double w0, double w1, double off, Func<double, double, double[]> paint) { const int A = 8, B = 14; int from = m.Count; for (int i = 0; i <= A; i++) for (int k = 0; k <= B; k++) { double s = (double)i / A, t = (double)k / B, u = u0 + (u1 - u0) * s, w = w0 + (w1 - w0) * t; var g = h.Out(u, w); m.Corner(Plus(h.At(u, w), g, i == 0 || i == A || k == 0 || k == B ? off * .3 : off), g, paint(s, t)); } for (int i = 0; i < A; i++) for (int k = 0; k < B; k++) { int a = from + i * (B + 1) + k; m.Face(a, a + 1, a + B + 1); m.Face(a + 1, a + B + 2, a + B + 1); } }

        // ---- the capybara
        static readonly double[] CAPFUR = { .295, .140, .058 }, CAPDARK = { .175, .078, .032 }, CAPLIGHT = { .46, .255, .120 };

        // ---- the giant anteater
        static void AnteaterTail(Sculpt m)
        {
            var h = new Hide(new[,] { { .010, .000, .034, .034, .034 }, { -.120, .030, .030, .034, .034 }, { -.280, .034, .026, .030, .030 }, { -.440, .010, .020, .024, .024 }, { -.580, -.040, .013, .015, .015 }, { -.650, -.075, .006, .007, .007 } }); h.Draw(m, 10, 3, (u, w) => ATRFUR);
            for (int k = 0; k < 300; k++) { double u = .15 + 4.7 * ((k * .7548777 + .3) % 1), a = 2 * Math.PI * ((k * .5698403) % 1); double[] p = h.At(u, a), g = h.Out(u, a); double under = Ease(.6, -.6, g[1]); Lock(m, Plus(p, g, -.006), Sculpt.Unit(C(g[0] * .30, g[1] * .35 - .55 * under - .06, -.80 + .25 * under)), g, .110 + .060 * under + .03 * Sculpt.Dice(k, 791), .0098, Mix(Mix(ATRFUR, ATRDARK, Sculpt.Dice(k, 792)), ATRLIGHT, .30 * Sculpt.Dice(k, 793)), .85 + .35 * Sculpt.Dice(k, 794), .10, k % 2 == 0); }
        }

        // ---- mouflons
        static readonly double[] MFLFUR = { .285, .110, .042 }, MFLDARK = { .085, .036, .020 }, MFLWHITE = { .84, .79, .70 }, MFLSADDLE = { .70, .60, .47 };
        // the ram's horns, back and round beside his cheeks, ring by ring
        static void MouflonHorns(Sculpt m) { foreach (int s in new[] { -1, 1 }) { var at = new List<double[]>(); var wide = new List<double>(); const int N = 30; for (int k = 0; k <= N; k++) { double t = (double)k / N, a = 1.05 - 5.0 * -t, r = .046 - .010 * t; at.Add(C((.0200 + .050 * Math.Pow(t, .8)) * s, .122 + Math.Sin(a) * r, .082 + Math.Cos(a) * r)); wide.Add((k == N ? .0020 : .0165 * (1 - .72 * t)) * (k % 2 == 0 ? 1.05 : .93)); } m.Stick(at, wide, C(.47, .345, .205), t => (.72 + .35 * t) * (((int)Math.Round(t * N)) % 2 == 0 ? 1.12 : .82), 9); } }

        // ---- dik-diks
        static readonly double[] DKDFUR = { .37, .245, .140 }, DKDGREY = { .33, .275, .215 }, DKDPALE = { .74, .64, .49 };
        static readonly double[,] DKDLEG = { { -.006, 0, .0126 }, { -.020, .001, .0115 }, { -.050, .002, .0070 }, { -.075, .002, .0062 }, { -.095, 0, .0050 }, { -.128, 0, .0046 }, { -.136, .001, .0056 }, { -.139, .001, .0060 }, { -.150, .003, .0075 } };
        static void DikDikHorns(Sculpt m) { foreach (int s in new[] { -1, 1 }) { var at = new List<double[]>(); var wide = new List<double>(); for (int k = 0; k <= 8; k++) { double t = k / 8.0; at.Add(C((.0115 + .003 * t) * s, .024 + .044 * t, .006 - .015 * t)); wide.Add((k == 8 ? .0006 : .0052 * (1 - .75 * t)) * (k % 2 == 0 && k < 6 ? 1.12 : .94)); } m.Stick(at, wide, C(.045, .034, .028), t => 1 + .8 * t, 7); } }

        // ---- the donkey, saddled with two baskets
        static readonly double[] OSLFUR = { .300, .265, .235 }, OSLPALE = { .74, .69, .61 }, OSLDARK = { .070, .058, .052 }, OSLRED = { .58, .070, .050 };
        static void DonkeyBody(Sculpt m)
        {
            var h = new Hide(OSLHIDE); DonkeySkin(m);
            Cloth(m, h, 1.65, 4.05, -.10, Math.PI + .10, .0075, (s, t) => Math.Abs(s - .5) > .32 && Math.Abs(s - .5) < .43 ? C(.88, .53, .055) : Math.Abs(t - .5) > .44 ? C(.88, .53, .055) : Mix(OSLRED, C(.42, .040, .035), .5 + .5 * Math.Sin(t * 60))); foreach (int s in new[] { -1, 1 })
            {
                double W(double a) => s > 0 ? a : Math.PI - a; 
                // a basket, woven, with what the donkey brings
                var b = new Hide(new[,] { { -.005, .213, .0110, .034, .034 }, { -.005, .222, .0175, .043, .043 }, { -.005, .252, .0205, .047, .047 }, { -.005, .288, .0225, .050, .050 } }); int from = m.Count; b.Draw(m, 24, 5, (u, w) => ((int)Math.Floor(u * 5 + .01) + (int)Math.Floor(w * 24 / (2 * Math.PI) / 2)) % 2 == 0 ? C(.50, .300, .095) : C(.33, .185, .055)); Shift(m, from, p => C(p[0] + .080 * s, p[1], p[2]));
                var rim = new List<double[]>(); for (int k = 0; k <= 16; k++) { double a = 2 * Math.PI * k / 16; rim.Add(C(.080 * s + Math.Cos(a) * .0225, .2890, -.005 + Math.Sin(a) * .0500)); } m.Stick(rim, Same(17, .0042), C(.27, .145, .042), t => 1, 6); m.Stick(new[] { C(.0800 * s, .291, -.005), C(.0560 * s, .316, -.005), C(.0200 * s, .326, -.005) }, new[] { .0036, .0036, .0036 }, C(.20, .105, .035), t => 1, 5);
            }
            foreach (int k in new[] { 0, 1, 2, 3, 4, 5 }) { int s = k < 3 ? -1 : 1; double z = -.034 + .029 * (k % 3); double[] c = k % 3 == 0 ? C(.30, .54, .095) : k % 3 == 1 ? C(.66, .050, .040) : C(.82, .33, .030); Orb(m, C(.080 * s, .2960, z), .0145, .0140, .0145, y => c, 10, 7); m.Stick(new[] { C(.080 * s, .3080, z), C(.082 * s, .3150, z + .002) }, new[] { .0014, .0010 }, C(.16, .10, .035), t => 1, 4); }
        }
        static double[] Same(int n, double v) { var a = new double[n]; for (int k = 0; k < n; k++) a[k] = v; return a; }
        static readonly double[,] OSLLEG = { { .020, 0, .0240 }, { -.030, .002, .0205 }, { -.070, .002, .0150 }, { -.095, .003, .0140 }, { -.118, .001, .0105 }, { -.160, 0, .0098 }, { -.176, .002, .0125 }, { -.180, .003, .0135 }, { -.202, .007, .0175 } };
        static void DonkeyTail(Sculpt m) { m.Stick(new[] { C(0, .006, .002), C(0, -.050, -.002), C(0, -.110, 0) }, new[] { .0085, .0060, .0045 }, OSLFUR, t => 1, 6); for (int k = 0; k < 14; k++) { double w = k * 2.4; Lock(m, C(0, -.098 - .001 * k, 0), Sculpt.Unit(C(Math.Cos(w) * .22, -1, Math.Sin(w) * .22)), C(Math.Cos(w), 0, Math.Sin(w)), .036, .0046, OSLDARK, .9 + .5 * Sculpt.Dice(k, 827), 0, true); } }
    }
}
