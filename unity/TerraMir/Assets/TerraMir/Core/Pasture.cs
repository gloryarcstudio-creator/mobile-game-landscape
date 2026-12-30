// Step U802: the beasts nearest to the houses, drawn anew like the herds (Core/Herds): cow, sheep (and the shorn one), deer with its antlers, bear, boar and piglet. Each stands on the feet of the
// page's model and is as large; a cow keeps her tail apart (it swings), a deer its antlers (only the stag has them).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // ---- the cow and her calf
        static readonly double[] WHITE = { .88, .85, .78 }, BLACK = { .026, .023, .023 }, PINK = { .78, .43, .36 };
        // her patches: where (across, up, along), how large
        static readonly double[][] PATCH = { C4(.05, .33, -.085, .074), C4(.10, .27, -.055, .056), C4(-.07, .24, -.155, .056), C4(-.10, .29, .045, .062), C4(-.05, .33, .085, .058), C4(.085, .30, .115, .052), C4(.10, .19, .02, .034), C4(-.095, .19, -.03, .030), C4(.02, .34, .010, .026) };
        static double[] C4(double a, double b, double c, double d) => new[] { a, b, c, d };
        static void CowTail(Sculpt m) => Tassel(m, 1, WHITE, BLACK, 1);
        static void CalfTail(Sculpt m) => Tassel(m, .72, RUST, WHITE, .9);
        static void Tassel(Sculpt m, double size, double[] skin, double[] hair, double light)
        {
            double L = size; m.Stick(new[] { C(0, .020 * L, .014 * L), C(0, .006 * L, -.008 * L), C(0, -.050 * L, -.010 * L), C(0, -.110 * L, -.004 * L), C(0, -.150 * L, 0) }, new[] { .0125 * L, .0115 * L, .0085 * L, .0070 * L, .0062 * L }, skin, t => 1, 7);
            for (int k = 0; k < 14; k++) { double w = k * 2.4, y = (.132 + .028 * Sculpt.Dice(k, 74)) * L; var g = C(Math.Cos(w), 0, Math.Sin(w)); Lock(m, C(g[0] * .005, -y, g[2] * .005), Sculpt.Unit(C(g[0] * .22, -1, g[2] * .22)), g, (.058 + .016 * Sculpt.Dice(k, 75)) * L, .0075 * L, hair, light * (hair == BLACK ? 1 + 1.2 * Sculpt.Dice(k, 76) : .85 + .3 * Sculpt.Dice(k, 76)), 0, true); }
        }
        // her calf: red, with a white blaze, white socks and a few white patches; long legs, large eyes
        static readonly double[] RUST = { .34, .108, .037 };
        static readonly double[][] SPLASH = { C4(.055, .245, -.060, .036), C4(.02, .272, -.050, .030), C4(-.060, .225, -.075, .030), C4(-.050, .245, .060, .030), C4(.030, .265, .070, .026) };

        // ---- sheep: wool is a hide of curls, each a round knoll with a dark crease about it
        static readonly double[] FLEECE = { .90, .86, .77 }, CREASE = { .60, .52, .41 }, FACE = { .062, .050, .046 }, LANOLIN = { .80, .71, .59 };
        static void Wool(Sculpt m, Hide h, int around, int steps, int curls, double size, double deep, int seed)
        {
            var at = new List<double[]>(); for (int k = 0; k < curls; k++) at.Add(h.At(.15 + (h.N - 1.3) * ((k * .7548777 + .3) % 1), 2 * Math.PI * ((k * .5698403 + .1 * Sculpt.Dice(k, seed)) % 1)));
            int from = m.Count, first = m.Tri.Count, rings = (h.N - 1) * steps + 1; for (int k = 0; k < rings; k++) for (int q = 0; q < around; q++)
            {
                double u = (double)k / steps, w = 2 * Math.PI * (q + .5 * (k % 2)) / around; double[] p = h.At(u, w), g = h.Out(u, w), mid = null; double near = 1e9; foreach (var c in at) { double x = p[0] - c[0], y = p[1] - c[1], z = p[2] - c[2], d = x * x + y * y + z * z; if (d < near) { near = d; mid = c; } }
                double r = Math.Sqrt(near) / size, up = Math.Max(0, 1 - r * r), end = Math.Min(1, 6.0 * Math.Min(k, rings - 1 - k) / rings), lean = .9 * Math.Min(1, r); var n = C(g[0] + (p[0] - mid[0]) / size * lean, g[1] + (p[1] - mid[1]) / size * lean, g[2] + (p[2] - mid[2]) / size * lean);
                m.Corner(C(p[0] + g[0] * deep * up * end, p[1] + g[1] * deep * up * end, p[2] + g[2] * deep * up * end), Sculpt.Unit(n), Mix(CREASE, FLEECE, .15 + 1.1 * up));
            }
            for (int k = 1; k < rings; k++) for (int q = 0; q < around; q++) { int a = from + (k - 1) * around, b = a + around, n = (q + 1) % around; if (k % 2 == 1) { m.Face(a + q, a + n, b + q); m.Face(a + n, b + n, b + q); } else { m.Face(a + q, a + n, b + n); m.Face(a + q, b + n, b + q); } }
            for (int e = 0; e < 2; e++) { double u = e == 0 ? 0 : h.N - 1; double[] a = h.At(u, 0), b = h.At(u, Math.PI); double z = e == 0 ? -1 : 1; int tip = m.Corner(C(0, a[1], a[2] + z * .3 * Math.Abs(a[0] - b[0]) * .5), C(0, 0, z), FLEECE), ring = from + (e == 0 ? 0 : rings - 1) * around; for (int q = 0; q < around; q++) if (e == 0) m.Face(tip, ring + (q + 1) % around, ring + q); else m.Face(tip, ring + q, ring + (q + 1) % around); }
        }
        static void Sheep(Sculpt m) => Sheep(m, false);
        static void Shorn(Sculpt m) => Sheep(m, true);
        static void Sheep(Sculpt m, bool shorn)
        {
            if (!shorn)
            {
                Wool(m, new Hide(new[,] { { -.174, .204, .030, .032, .036 }, { -.154, .201, .078, .064, .072 }, { -.104, .197, .108, .090, .088 }, { -.030, .195, .117, .101, .094 }, { .040, .198, .113, .099, .092 }, { .092, .206, .095, .087, .080 }, { .126, .218, .068, .068, .062 }, { .146, .226, .038, .040, .042 } }), 38, 5, 120, .032, .0135, 3);
                Wool(m, new Hide(new[,] { { .092, .276, .022, .018, .022 }, { .104, .279, .042, .030, .034 }, { .134, .283, .047, .033, .034 }, { .160, .278, .034, .024, .026 }, { .170, .274, .016, .013, .014 } }), 20, 5, 22, .024, .0095, 5); Wool(m, new Hide(new[,] { { -.206, .178, .010, .010, .014 }, { -.196, .186, .021, .018, .030 }, { -.176, .204, .024, .022, .036 }, { -.160, .214, .018, .016, .026 } }), 14, 4, 9, .020, .0065, 6);
                var face = SheepHead(); Flesh(m, face, C(-.050, .180, .085), C(.050, .290, .250), .0102, (p, n) => Mix(FACE, C(.12, .095, .085), Ease(.190, .220, p[2])), (p, n) => Open(face, p, n, .018, .80)); SheepFace(m, face);
            }
            else
            {
                var field = ShornField(); double Face(double[] p) => p[2] + .55 * (p[1] - .240) - .116; double[] Coat(double[] p, double[] n)
                {
                    if (Face(p) > 0) return Mix(FACE, C(.12, .095, .085), Ease(.190, .220, p[2])); if (p[1] < .150 && Math.Abs(p[0]) > .030 && Math.Abs(p[2]) > .055) return Mix(FACE, LANOLIN, Ease(.128, .138, p[1])); double t = .5 + .5 * Math.Sin(p[2] * 230 + 1.4 * Math.Sin(p[1] * 40)); return Mix(Mix(LANOLIN, C(.92, .85, .74), .45 * t), C(.62, .51, .40), .6 * Ease(.2, 1, -n[1]));      // the rows the shears have left
                }
                Flesh(m, field, C(-.110, .098, -.185), C(.110, .275, .150), .0160, Coat, (p, n) => Open(field, p, n, .036, .72), Face); Flesh(m, field, C(-.056, .172, .100), C(.056, .292, .252), .0100, Coat, (p, n) => Open(field, p, n, .018, .80), Face); SheepFace(m, field);
                Wool(m, new Hide(new[,] { { .096, .262, .014, .012, .014 }, { .106, .265, .030, .022, .024 }, { .132, .270, .033, .024, .024 }, { .150, .268, .012, .010, .012 } }), 14, 4, 12, .020, .0070, 5); Ball(m, 0, .200, -.156, .013, .024, .012, LANOLIN);
            }
            Shanks(m, SheepFore(), SheepHind(), .0550, .0955, -.0845, shorn ? .108 : .125, .0190, .030, .0104, .003, y => FACE, HOOF, .76);
        }

        // ---- deer
        static readonly double[] ROE = { .39, .150, .052 }, PALE = { .74, .56, .38 }, SHANK = { .175, .078, .034 }, HORNY = { .50, .385, .235 };
        static void DeerAntlers(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 })
            {
                double[] V(double x, double y, double z) => C(x * s, y, z); void Tine(double r, params double[][] at) { var wide = new double[at.Length]; for (int k = 0; k < wide.Length; k++) wide[k] = k == wide.Length - 1 ? .0014 : r * (1 - .35 * k / (wide.Length - 1)); m.Stick(at, wide, HORNY, t => .78 + .75 * t * t, 7); }
                Ball(m, .0205 * s, .6085, .197, .0125, .0055, .0125, C(.33, .245, .145));
                m.Stick(new[] { V(.020, .602, .198), V(.034, .632, .186), V(.058, .672, .176), V(.074, .712, .182), V(.077, .748, .196), V(.071, .782, .212) }, new[] { .0102, .0092, .0086, .0078, .0064, .0016 }, HORNY, t => .74 + .7 * t * t, 8);
                Tine(.0066, V(.027, .615, .192), V(.036, .622, .216), V(.041, .640, .238), V(.041, .664, .248)); Tine(.0060, V(.056, .668, .177), V(.068, .676, .200), V(.073, .694, .218)); Tine(.0058, V(.075, .726, .187), V(.092, .744, .184), V(.101, .768, .188)); Tine(.0050, V(.077, .745, .194), V(.081, .766, .182), V(.082, .790, .178));
            }
        }

        // ---- bear
        static readonly double[] URSA = { .180, .084, .036 }, DEEP = { .098, .044, .020 }, SNOUT = { .37, .205, .098 };

        // ---- boar and piglet
        static readonly double[] BOAR = { .088, .054, .036 }, BRISTLE = { .040, .026, .019 }, GRIZZLE = { .20, .135, .092 }, DISC = { .150, .085, .072 }, PIGLET = { .33, .155, .060 }, STRIPE = { .80, .62, .36 };
    }
}
