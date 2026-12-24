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
        static readonly double[,] CFORE = { { .240, 0, .046 }, { .185, .002, .036 }, { .135, .003, .0265 }, { .103, .004, .0225 }, { .090, .005, .0235 }, { .072, .002, .0185 }, { .046, 0, .0175 }, { .034, .001, .0210 }, { .025, .002, .0200 }, { 0, .007, .0265 } },
            CHIND = { { .255, .010, .052 }, { .200, .010, .044 }, { .152, .004, .031 }, { .118, -.009, .0245 }, { .100, -.013, .0240 }, { .075, -.007, .0190 }, { .046, -.001, .0180 }, { .034, .001, .0210 }, { .025, .002, .0200 }, { 0, .007, .0265 } };
        // her patches: where (across, up, along), how large
        static readonly double[][] PATCH = { C4(.05, .33, -.085, .074), C4(.10, .27, -.055, .056), C4(-.07, .24, -.155, .056), C4(-.10, .29, .045, .062), C4(-.05, .33, .085, .058), C4(.085, .30, .115, .052), C4(.10, .19, .02, .034), C4(-.095, .19, -.03, .030), C4(.02, .34, .010, .026) };
        static double[] C4(double a, double b, double c, double d) => new[] { a, b, c, d };
        static double Patched(double[] p, double[][] patches)
        {
            double on = 0; foreach (var q in patches) { double x = p[0] - q[0], y = p[1] - q[1], z = p[2] - q[2], r = q[3] * (1 + .13 * Math.Sin(p[2] * 95 + q[0] * 60) + .10 * Math.Sin(p[1] * 120 + q[2] * 70)); on = Math.Max(on, 1 - Ease(r - .008, r + .008, Math.Sqrt(x * x + y * y + z * z))); }
            return on;
        }
        static double[] Cowhide(double[] p) => Mix(Mix(WHITE, C(.74, .66, .56), Ease(.21, .155, p[1])), BLACK, Patched(p, PATCH));
        static void Cow(Sculpt m)
        {
            var h = new Hide(new[,] { { -.206, .272, .024, .028, .034 }, { -.192, .268, .064, .060, .070 }, { -.150, .260, .090, .076, .084 }, { -.080, .250, .102, .080, .094 }, { 0, .246, .105, .080, .098 }, { .070, .248, .098, .083, .094 }, { .122, .255, .084, .083, .090 }, { .160, .264, .064, .070, .078 }, { .186, .274, .040, .046, .052 } });
            h.Draw(m, 36, 5, (u, w) => Cowhide(h.At(u, w)));
            var neck = new Hide(new[,] { { .108, .262, .054, .060, .080 }, { .150, .284, .049, .050, .078 }, { .188, .305, .041, .042, .062 }, { .218, .318, .034, .032, .046 } }); neck.Draw(m, 16, 3, (u, w) => Mix(WHITE, BLACK, Ease(.9, 1.3, u + .25 * Math.Sin(w * 3))));
            // the head: black, with a white blaze and a pink nose
            var head = new Hide(new[,] { { .184, .340, .020, .018, .026 }, { .202, .339, .041, .031, .046 }, { .234, .325, .0445, .033, .050 }, { .270, .305, .037, .029, .042 }, { .300, .288, .0355, .029, .036 }, { .325, .275, .0375, .027, .032 }, { .342, .266, .025, .017, .020 } });
            head.Draw(m, 22, 4, (u, w) => Mix(Mix(BLACK, WHITE, Math.Max(Ease(.80, .94, Math.Sin(w)), Ease(2.6, 3.4, u))), PINK, Ease(3.7, 4.5, u)));
            Eyes(m, .0415, .337, .238, .0080); foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .0185 * s, .281, .3385, .0062, .0056, .0050, C(.10, .035, .030)); m.Stick(new[] { C(.022 * s, .360, .204), C(.046 * s, .372, .206), C(.062 * s, .390, .212), C(.064 * s, .410, .218) }, new[] { .0098, .0088, .0066, .0018 }, C(.72, .64, .47), t => t > .75 ? .45 : 1, 8);
                Leg(m, .070 * s, .13, CFORE, y => Mix(C(.76, .71, .63), WHITE, Ease(.03, .12, y)), HOOF); Leg(m, .070 * s, -.13, CHIND, y => s < 0 && y > .17 ? Mix(WHITE, BLACK, Ease(.17, .19, y)) : Mix(C(.76, .71, .63), WHITE, Ease(.03, .12, y)), HOOF);
            }
            Ears(m, C(.034, .347, .205), C(1, -.12, -.22), C(.1, -.25, 1), .058, .0165, BLACK, C(.42, .25, .20));
            for (int k = 0; k < 13; k++) { double x = (k % 5 - 2) * .0055; Lock(m, C(x, .366 + .004 * (k / 5), .206 + .004 * (k / 5)), Sculpt.Unit(C(x * 30 + (Sculpt.Dice(k, 71) - .5) * .8, .10, 1)), Sculpt.Unit(C(x * 10, 1, .45)), .030 + .012 * Sculpt.Dice(k, 72), .0075, WHITE, .92 + .16 * Sculpt.Dice(k, 73), .5, true); }
            // the udder
            Ball(m, 0, .160, -.090, .044, .036, .046, PINK); foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(.020 * s, .134, -.090 + .018 * e), C(.022 * s, .121, -.090 + .019 * e), C(.022 * s, .111, -.090 + .019 * e) }, new[] { .0068, .0058, .0040 }, PINK, t => .92, 6);
        }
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
        static readonly double[,] KFORE = { { .205, 0, .034 }, { .165, .002, .027 }, { .125, .003, .0205 }, { .098, .004, .0178 }, { .086, .005, .0190 }, { .068, .002, .0145 }, { .042, 0, .0138 }, { .030, .001, .0165 }, { .021, .002, .0158 }, { 0, .006, .0205 } },
            KHIND = { { .215, .009, .038 }, { .175, .009, .033 }, { .138, .003, .0235 }, { .108, -.008, .0188 }, { .092, -.011, .0190 }, { .069, -.006, .0150 }, { .042, -.001, .0142 }, { .030, .001, .0165 }, { .021, .002, .0158 }, { 0, .006, .0205 } };
        static void Calf(Sculpt m)
        {
            var h = new Hide(new[,] { { -.138, .222, .018, .020, .024 }, { -.127, .220, .046, .044, .050 }, { -.096, .216, .062, .056, .060 }, { -.045, .212, .069, .057, .063 }, { .010, .211, .070, .056, .064 }, { .055, .214, .066, .058, .063 }, { .090, .220, .056, .056, .060 }, { .114, .228, .042, .048, .052 }, { .130, .236, .027, .032, .036 } });
            h.Draw(m, 30, 4, (u, w) => { var p = h.At(u, w); return Mix(RUST, WHITE, Math.Max(Patched(p, SPLASH), Ease(.182, .164, p[1] + .004 * Math.Sin(p[2] * 90)))); });
            var neck = new Hide(new[,] { { .074, .232, .036, .042, .052 }, { .100, .250, .033, .036, .050 }, { .124, .266, .029, .030, .042 }, { .144, .276, .025, .024, .032 } }); neck.Draw(m, 14, 3, (u, w) => RUST);
            var head = new Hide(new[,] { { .118, .312, .015, .014, .020 }, { .132, .312, .034, .026, .038 }, { .158, .302, .038, .029, .043 }, { .184, .287, .032, .0255, .036 }, { .206, .275, .0295, .024, .030 }, { .226, .266, .0305, .0225, .027 }, { .240, .260, .020, .014, .0165 } });
            head.Draw(m, 20, 3, (u, w) => Mix(Mix(RUST, WHITE, Ease(.86, .95, Math.Sin(w)) * Ease(.9, 1.6, u)), PINK, Ease(3.7, 4.5, u))); Eyes(m, .0355, .308, .166, .0085); Ears(m, C(.028, .318, .134), C(1, .05, -.18), C(.1, -.25, 1), .050, .0155, RUST, C(.52, .30, .22));
            foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .0150 * s, .272, .2365, .0050, .0046, .0042, C(.10, .035, .030)); double[] Sock(double y) => Mix(C(.80, .75, .67), RUST, Ease(.105, .145, y)); Leg(m, .050 * s, .09, KFORE, Sock, HOOF); Leg(m, .050 * s, -.09, KHIND, Sock, HOOF);
            }
            for (int k = 0; k < 9; k++) { double x = (k % 5 - 2) * .0050; Lock(m, C(x, .334, .134 + .004 * (k / 5)), Sculpt.Unit(C(x * 30 + (Sculpt.Dice(k, 77) - .5) * .8, .15, 1)), Sculpt.Unit(C(x * 10, 1, .45)), .024 + .010 * Sculpt.Dice(k, 78), .0065, RUST, .95 + .3 * Sculpt.Dice(k, 79), .5, true); }
        }

        // ---- sheep: wool is a hide of curls, each a round knoll with a dark crease about it
        static readonly double[] FLEECE = { .90, .86, .77 }, CREASE = { .60, .52, .41 }, FACE = { .062, .050, .046 }, LANOLIN = { .80, .71, .59 };
        static readonly double[,] SFORE = { { .175, 0, .032 }, { .135, 0, .026 }, { .102, .001, .0190 }, { .080, .002, .0165 }, { .050, 0, .0135 }, { .034, .001, .0155 }, { .023, .002, .0148 }, { 0, .005, .0190 } };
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
            }
            else
            {
                var h = new Hide(new[,] { { -.150, .196, .026, .026, .030 }, { -.134, .193, .062, .052, .058 }, { -.090, .187, .086, .070, .072 }, { -.020, .183, .094, .074, .078 }, { .045, .186, .089, .074, .076 }, { .088, .196, .073, .068, .068 }, { .116, .212, .051, .054, .056 }, { .140, .228, .036, .038, .042 } });
                h.Draw(m, 22, 4, (u, w) => { double t = .5 + .5 * Math.Sin(u * 11 + .7 * Math.Sin(w * 2)); return Mix(Mix(LANOLIN, C(.92, .85, .74), .45 * t), C(.62, .51, .40), .6 * Ease(.2, 1, -Math.Sin(w))); });   // the rows the shears have left
                Wool(m, new Hide(new[,] { { .096, .262, .014, .012, .014 }, { .106, .265, .030, .022, .024 }, { .132, .270, .033, .024, .024 }, { .150, .268, .012, .010, .012 } }), 14, 4, 12, .020, .0070, 5); Ball(m, 0, .200, -.156, .013, .024, .012, LANOLIN);
            }
            var head = new Hide(new[,] { { .112, .248, .028, .028, .034 }, { .138, .247, .0415, .036, .044 }, { .172, .234, .0385, .032, .042 }, { .202, .217, .029, .025, .032 }, { .223, .205, .0245, .021, .024 }, { .236, .198, .0165, .014, .015 } }); head.Draw(m, 16, 3, (u, w) => Mix(FACE, C(.12, .095, .085), Ease(3.4, 4.6, u)));
            foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .0365 * s, .247, .170, .0050, .0085, .0095, C(.80, .60, .24)); Ball(m, .0400 * s, .247, .1712, .0030, .0036, .0062, C(.012, .010, .010)); Ball(m, .0418 * s, .2505, .1735, .0022, .0022, .0022, C(.92, .92, .90)); Ball(m, .0105 * s, .207, .2345, .0036, .0030, .0036, C(.012, .010, .010));
                Leg(m, .055 * s, .09, SFORE, y => FACE, HOOF); Leg(m, .055 * s, -.09, SFORE, y => FACE, HOOF);
            }
            Ears(m, C(.034, .256, .146), C(1, -.30, -.10), C(0, .15, 1), .050, .0135, FACE, C(.30, .17, .14));
        }

        // ---- deer
        static readonly double[] ROE = { .39, .150, .052 }, PALE = { .74, .56, .38 }, SHANK = { .175, .078, .034 }, HORNY = { .50, .385, .235 };
        static readonly double[,] DFORE = { { .335, .002, .033 }, { .285, .003, .027 }, { .232, .003, .0200 }, { .182, .003, .0160 }, { .160, .004, .0172 }, { .132, .001, .0125 }, { .070, 0, .0112 }, { .046, .001, .0138 }, { .031, .003, .0128 }, { 0, .008, .0185 } },
            DHIND = { { .350, .012, .038 }, { .295, .011, .034 }, { .242, .005, .0245 }, { .198, -.009, .0175 }, { .170, -.017, .0178 }, { .140, -.013, .0132 }, { .075, -.003, .0118 }, { .046, 0, .0140 }, { .031, .003, .0128 }, { 0, .008, .0185 } };
        static void Deer(Sculpt m)
        {
            var h = new Hide(new[,] { { -.190, .376, .018, .022, .026 }, { -.177, .372, .048, .050, .058 }, { -.134, .362, .069, .066, .078 }, { -.062, .347, .077, .068, .078 }, { .010, .341, .078, .069, .082 }, { .070, .343, .073, .073, .086 }, { .114, .352, .061, .072, .080 }, { .146, .364, .045, .056, .062 }, { .164, .372, .027, .033, .038 } });
            h.Draw(m, 20, 4, (u, w) => { double s = Math.Sin(w); return Mix(Mix(Mix(ROE, SHANK, .55 * Ease(.86, .99, s)), PALE, .85 * Ease(.55, .92, -s)), C(.90, .82, .68), Ease(1.45, .85, u) * Ease(.75, .35, s)); });
            var neck = new Hide(new[,] { { .078, .345, .041, .046, .066 }, { .114, .394, .042, .044, .058 }, { .148, .450, .0345, .035, .047 }, { .177, .506, .029, .030, .036 }, { .196, .547, .028, .027, .030 }, { .207, .568, .019, .017, .021 } }); neck.Draw(m, 16, 3, (u, w) => Mix(Mix(ROE, SHANK, .5 * Ease(.85, .99, Math.Sin(w))), PALE, .6 * Ease(.70, .98, -Math.Sin(w))));
            var head = new Hide(new[,] { { .180, .582, .016, .015, .020 }, { .198, .583, .0325, .026, .034 }, { .230, .574, .0350, .027, .037 }, { .262, .561, .0275, .0215, .029 }, { .292, .550, .0205, .0175, .0215 }, { .316, .543, .0185, .0155, .0180 }, { .330, .539, .0120, .0105, .0115 } });
            head.Draw(m, 16, 3, (u, w) => { double s = Math.Sin(w); return Mix(Mix(Mix(ROE, SHANK, .45 * Ease(.6, .95, s) * Ease(1, 2.4, u)), PALE, .9 * Ease(.35, .85, -s)), PALE, .55 * Ease(3.9, 4.4, u) * Ease(5.2, 4.8, u)); });
            Ball(m, 0, .5455, .3285, .0125, .0092, .0085, C(.022, .016, .014)); Eyes(m, .0325, .583, .240, .0088); Ears(m, C(.024, .602, .194), C(.92, .52, -.18), C(.25, -.10, 1), .082, .0205, ROE, C(.66, .50, .37));
            foreach (int s in new[] { -1, 1 }) { Leg(m, .050 * s, .12, DFORE, y => Mix(SHANK, ROE, Ease(.15, .30, y)), HOOF); Leg(m, .050 * s, -.12, DHIND, y => Mix(SHANK, ROE, Ease(.15, .30, y)), HOOF); }
            // the ruff under the neck, the short tail
            for (int k = 0; k < 34; k++) { double u = .35 + 2.9 * Sculpt.Dice(k, 81), w = -Math.PI / 2 + (Sculpt.Dice(k, 82) - .5) * 1.7; double[] p = neck.At(u, w), g = neck.Out(u, w); Lock(m, C(p[0] - g[0] * .003, p[1] - g[1] * .003, p[2] - g[2] * .003), Sculpt.Unit(C(g[0] * .35, -1, g[2] * .30)), g, .034 + .018 * Sculpt.Dice(k, 83), .0088, Mix(SHANK, ROE, .55), .8 + .5 * Sculpt.Dice(k, 84), 0); }
            for (int k = 0; k < 11; k++) { double x = (k % 4 - 1.5) * .0055; Lock(m, C(x, .410 - .004 * (k / 4), -.184), Sculpt.Unit(C(x * 14, -.95, -.55)), Sculpt.Unit(C(x * 20, .3, -1)), .048 + .012 * Sculpt.Dice(k, 85), .0088, k < 4 ? ROE : C(.90, .82, .68), .85 + .3 * Sculpt.Dice(k, 86), .1, true); }
        }
        // the deer whose head turns by itself (it drinks, grazes, looks up): the head with its neck apart
        static readonly double[,] RFORE = { { .358, .002, .031 }, { .305, .003, .0255 }, { .250, .003, .0195 }, { .198, .003, .0160 }, { .174, .004, .0172 }, { .144, .001, .0126 }, { .076, 0, .0114 }, { .048, .001, .0140 }, { .032, .003, .0130 }, { 0, .008, .0188 } },
            RHIND = { { .372, .012, .035 }, { .315, .011, .032 }, { .260, .005, .0240 }, { .214, -.010, .0175 }, { .184, -.018, .0178 }, { .150, -.014, .0133 }, { .080, -.003, .0120 }, { .048, 0, .0142 }, { .032, .003, .0130 }, { 0, .008, .0188 } };
        static void StagBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.232, .398, .016, .020, .024 }, { -.219, .394, .042, .046, .052 }, { -.174, .380, .060, .062, .072 }, { -.095, .366, .066, .064, .072 }, { 0, .360, .066, .064, .075 }, { .085, .364, .063, .070, .080 }, { .140, .376, .055, .072, .076 }, { .182, .392, .042, .058, .060 }, { .206, .402, .024, .034, .036 } });
            h.Draw(m, 20, 4, (u, w) => { double s = Math.Sin(w); return Mix(Mix(Mix(ROE, SHANK, .55 * Ease(.86, .99, s)), PALE, .85 * Ease(.55, .92, -s)), C(.90, .82, .68), Ease(1.45, .85, u) * Ease(.75, .35, s)); });
            foreach (int s in new[] { -1, 1 }) { Leg(m, .045 * s, .16, RFORE, y => Mix(SHANK, ROE, Ease(.15, .32, y)), HOOF); Leg(m, .045 * s, -.16, RHIND, y => Mix(SHANK, ROE, Ease(.15, .32, y)), HOOF); }
            for (int k = 0; k < 11; k++) { double x = (k % 4 - 1.5) * .0055; Lock(m, C(x, .430 - .004 * (k / 4), -.227), Sculpt.Unit(C(x * 14, -.95, -.55)), Sculpt.Unit(C(x * 20, .3, -1)), .048 + .012 * Sculpt.Dice(k, 85), .0088, k < 4 ? ROE : C(.90, .82, .68), .85 + .3 * Sculpt.Dice(k, 86), .1, true); }
        }
        static void StagHead(Sculpt m)
        {
            var neck = new Hide(new[,] { { -.044, -.045, .034, .042, .062 }, { -.018, .005, .038, .044, .060 }, { .014, .070, .033, .036, .050 }, { .044, .135, .0275, .030, .039 }, { .064, .190, .0260, .027, .032 }, { .076, .222, .0170, .016, .020 } }); neck.Draw(m, 16, 3, (u, w) => Mix(Mix(ROE, SHANK, .5 * Ease(.85, .99, Math.Sin(w))), PALE, .5 * Ease(.70, .98, -Math.Sin(w))));
            var head = new Hide(new[,] { { .044, .250, .015, .015, .020 }, { .062, .253, .031, .026, .035 }, { .096, .246, .034, .027, .038 }, { .130, .236, .0275, .0225, .031 }, { .165, .227, .0225, .019, .0245 }, { .198, .220, .0205, .0175, .0205 }, { .214, .216, .0130, .0115, .0130 } });
            head.Draw(m, 16, 3, (u, w) => { double s = Math.Sin(w); return Mix(Mix(Mix(ROE, SHANK, .45 * Ease(.6, .95, s) * Ease(1, 2.4, u)), PALE, .9 * Ease(.35, .85, -s)), PALE, .55 * Ease(3.9, 4.4, u) * Ease(5.2, 4.8, u)); });
            Ball(m, 0, .223, .2125, .0135, .0098, .0090, C(.022, .016, .014)); Eyes(m, .0325, .257, .104, .0088); Ears(m, C(.024, .274, .054), C(.92, .52, -.18), C(.25, -.10, 1), .076, .0195, ROE, C(.66, .50, .37));
            for (int k = 0; k < 40; k++) { double u = .3 + 3.3 * Sculpt.Dice(k, 81), w = -Math.PI / 2 + (Sculpt.Dice(k, 82) - .5) * 1.7; double[] p = neck.At(u, w), g = neck.Out(u, w); Lock(m, C(p[0] - g[0] * .003, p[1] - g[1] * .003, p[2] - g[2] * .003), Sculpt.Unit(C(g[0] * .35, -1, g[2] * .30)), g, .038 + .020 * Sculpt.Dice(k, 83), .0092, Mix(SHANK, ROE, .45), .8 + .5 * Sculpt.Dice(k, 84), 0); }
        }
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
        static readonly double[,] UFORE = { { .200, 0, .060 }, { .155, 0, .053 }, { .115, .002, .046 }, { .080, .002, .041 }, { .056, .002, .040 }, { .042, .005, .041 }, { .029, .011, .044 }, { 0, .018, .048 } };
        static void Bear(Sculpt m)
        {
            var h = new Hide(new[,] { { -.202, .208, .030, .034, .038 }, { -.184, .206, .076, .072, .078 }, { -.134, .206, .104, .092, .096 }, { -.055, .204, .111, .094, .100 }, { .020, .208, .109, .110, .102 }, { .072, .218, .103, .122, .104 }, { .120, .228, .089, .104, .098 }, { .158, .238, .068, .076, .080 }, { .182, .244, .042, .048, .052 } });
            double[] Paint(double u, double w) => Mix(URSA, DEEP, Ease(.15, .95, -Math.Sin(w))); h.Draw(m, 22, 3, Paint);
            var head = new Hide(new[,] { { .112, .264, .056, .056, .066 }, { .154, .275, .073, .066, .076 }, { .204, .281, .0785, .063, .076 }, { .243, .274, .067, .052, .062 }, { .271, .262, .046, .036, .046 }, { .300, .252, .0355, .030, .036 }, { .330, .247, .0325, .027, .030 }, { .349, .246, .0225, .019, .020 } });
            head.Draw(m, 20, 4, (u, w) => Mix(Mix(URSA, DEEP, .8 * Ease(.2, .9, -Math.Sin(w))), SNOUT, Ease(3.5, 4.3, u))); Ball(m, 0, .2625, .347, .0165, .0110, .0110, C(.014, .011, .011)); Eyes(m, .0475, .297, .262, .0090);
            foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .056 * s, .338, .186, .0270, .0265, .0125, URSA); Ball(m, .057 * s, .337, .1945, .0170, .0170, .0070, DEEP);
                for (int k = 0; k < 2; k++)
                {
                    double z = k == 0 ? .11 : -.11; Leg(m, .062 * s, z, UFORE, y => Mix(DEEP, URSA, Ease(.05, .19, y)), DEEP);
                    for (int c = -1; c <= 2; c++) { double x = .062 * s + (c - .5) * .0205; m.Stick(new[] { C(x, .013, z + .058), C(x, .013, z + .070), C(x, .004, z + .079) }, new[] { .0052, .0044, .0014 }, C(.42, .36, .27), t => .9, 5); }
                    for (int q = 0; q < 12; q++) { double w = q * 2.4, y = .075 + .055 * Sculpt.Dice(q, 91); var g = C(Math.Cos(w), 0, Math.Sin(w)); Lock(m, C(.062 * s + g[0] * .040, y + .02, z + g[2] * .044), Sculpt.Unit(C(g[0] * .12, -1, g[2] * .12)), g, .042, .0125, DEEP, 1.05 + .6 * Sculpt.Dice(q, 92), 0); }
                }
                Fur(m, h, .7, 7.2, s > 0 ? -.95 : Math.PI + .95, Math.PI / 2, 120, .040, .0115, Paint, 90 + s, .8); Fur(m, head, .4, 2.6, s > 0 ? -1.1 : Math.PI + 1.1, s > 0 ? .35 : Math.PI - .35, 34, .036, .0110, (u, w) => URSA, 94 + s, .7);
            }
            Ball(m, 0, .246, -.196, .024, .022, .018, DEEP);
        }

        // ---- boar and piglet
        static readonly double[] BOAR = { .088, .054, .036 }, BRISTLE = { .040, .026, .019 }, GRIZZLE = { .20, .135, .092 }, DISC = { .150, .085, .072 }, PIGLET = { .33, .155, .060 }, STRIPE = { .80, .62, .36 };
        static readonly double[,] PFORE = { { .175, 0, .044 }, { .130, 0, .035 }, { .094, .002, .0265 }, { .068, .002, .0215 }, { .046, 0, .0185 }, { .033, .001, .0202 }, { .023, .002, .0192 }, { 0, .007, .0235 } },
            LFORE = { { .104, 0, .026 }, { .078, 0, .021 }, { .057, .001, .0162 }, { .041, .001, .0135 }, { .028, 0, .0120 }, { .020, .001, .0130 }, { .014, .001, .0125 }, { 0, .004, .0152 } };
        static void Boar(Sculpt m)
        {
            var h = new Hide(new[,] { { -.177, .184, .022, .026, .030 }, { -.162, .181, .058, .054, .062 }, { -.112, .177, .079, .073, .082 }, { -.030, .176, .087, .082, .088 }, { .050, .182, .088, .094, .092 }, { .108, .189, .079, .092, .090 }, { .152, .190, .062, .073, .074 }, { .178, .190, .040, .048, .052 } });
            double[] Paint(double u, double w) => Mix(BOAR, BRISTLE, Ease(.3, .95, -Math.Sin(w))); h.Draw(m, 20, 3, Paint);
            var head = new Hide(new[,] { { .112, .192, .050, .058, .064 }, { .156, .193, .062, .058, .068 }, { .204, .186, .0565, .049, .059 }, { .248, .173, .0415, .036, .045 }, { .288, .160, .0325, .0285, .034 }, { .324, .152, .0285, .0255, .029 }, { .342, .149, .0290, .0265, .028 } });
            head.Draw(m, 18, 3, (u, w) => Mix(Mix(BOAR, GRIZZLE, .55 * Ease(2.2, 3.6, u)), BRISTLE, .7 * Ease(.4, .95, -Math.Sin(w)))); Ball(m, 0, .149, .3465, .0300, .0265, .0080, DISC); Eyes(m, .0435, .207, .234, .0070); Ears(m, C(.034, .234, .176), C(.55, 1, -.05), C(.40, -.10, 1), .062, .0205, BRISTLE, C(.17, .095, .070));
            foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .0105 * s, .150, .3535, .0052, .0068, .0030, C(.015, .009, .009)); m.Stick(new[] { C(.028 * s, .134, .302), C(.041 * s, .138, .308), C(.047 * s, .154, .307), C(.044 * s, .172, .300) }, new[] { .0060, .0056, .0044, .0012 }, C(.84, .78, .64), t => 1, 6);
                Leg(m, .050 * s, .10, PFORE, y => BRISTLE, HOOF); Leg(m, .050 * s, -.10, PFORE, y => BRISTLE, HOOF); Fur(m, h, .8, 6.6, s > 0 ? -.8 : Math.PI + .8, Math.PI / 2, 95, .038, .0060, (u, w) => k(u), 110 + s, 1.1); Fur(m, head, .5, 2.6, s > 0 ? -1.1 : Math.PI + 1.1, s > 0 ? .3 : Math.PI - .3, 22, .032, .0065, (u, w) => GRIZZLE, 114 + s, .9);
            }
            double[] k(double u) => Mix(BOAR, GRIZZLE, .35);
            // the mane of bristles along its back, the tail with a tassel
            for (int q = 0; q < 58; q++) { double u = 1.6 + 5.0 * q / 57, r = Sculpt.Dice(q, 101); var p = h.At(u, Math.PI / 2 + (Sculpt.Dice(q, 102) - .5) * .34); Lock(m, C(p[0], p[1] - .004, p[2]), Sculpt.Unit(C((r - .5) * .5, .62, -.8)), Sculpt.Unit(C(q % 2 == 0 ? 1 : -1, .25, .1)), (.034 + .018 * r) * (.6 + .5 * Math.Sin(Math.PI * q / 57)), .0062, BRISTLE, .9 + 1.0 * Sculpt.Dice(q, 103), .2, true); }
            m.Stick(new[] { C(0, .218, -.170), C(0, .212, -.188), C(0, .178, -.196), C(0, .150, -.194) }, new[] { .0085, .0072, .0056, .0048 }, BRISTLE, t => 1.4); for (int q = 0; q < 7; q++) { double w = q * .9; Lock(m, C(Math.Cos(w) * .003, .154, -.194 + Math.Sin(w) * .003), Sculpt.Unit(C(Math.Cos(w) * .2, -1, Math.Sin(w) * .2)), C(Math.Cos(w), 0, Math.Sin(w)), .036, .0052, BRISTLE, 1.2 + .6 * Sculpt.Dice(q, 104), 0); }
        }
        static void Piglet(Sculpt m)
        {
            var h = new Hide(new[,] { { -.115, .108, .014, .017, .020 }, { -.104, .107, .038, .035, .040 }, { -.068, .104, .054, .049, .052 }, { 0, .102, .060, .052, .056 }, { .050, .106, .056, .052, .055 }, { .084, .111, .045, .044, .046 }, { .104, .113, .028, .029, .031 } });
            double[] Striped(double u, double w) { double a = Math.Abs(Math.Atan2(Math.Cos(w), Math.Sin(w))), on = 0; foreach (double at in new[] { .34, .86, 1.38 }) on = Math.Max(on, 1 - Ease(.10, .19, Math.Abs(a - at - .03 * Math.Sin(u * 5 + at * 9)))); return Mix(Mix(PIGLET, C(.55, .36, .19), Ease(.45, .95, -Math.Sin(w))), STRIPE, on * Ease(.5, 1.0, u) * Ease(5.7, 5.2, u)); }
            h.Draw(m, 48, 3, Striped); var head = new Hide(new[,] { { .070, .113, .034, .035, .040 }, { .098, .117, .0415, .038, .043 }, { .130, .113, .0385, .032, .039 }, { .160, .103, .0275, .0235, .029 }, { .188, .096, .0205, .0180, .021 }, { .211, .094, .0185, .0165, .018 }, { .221, .094, .0180, .0160, .017 } });
            head.Draw(m, 16, 3, (u, w) => Mix(PIGLET, C(.46, .25, .12), Ease(3, 4.6, u))); Ball(m, 0, .094, .2225, .0185, .0162, .0050, C(.30, .150, .115)); Eyes(m, .0300, .126, .148, .0062); Ears(m, C(.021, .143, .112), C(.55, 1, -.05), C(.40, -.10, 1), .040, .0140, C(.21, .095, .040), C(.40, .22, .15));
            foreach (int s in new[] { -1, 1 }) { Ball(m, .0062 * s, .0945, .2270, .0032, .0042, .0020, C(.03, .015, .012)); Leg(m, .035 * s, .06, LFORE, y => Mix(C(.17, .080, .034), PIGLET, Ease(.03, .09, y)), HOOF); Leg(m, .035 * s, -.06, LFORE, y => Mix(C(.17, .080, .034), PIGLET, Ease(.03, .09, y)), HOOF); }
            m.Stick(new[] { C(0, .128, -.110), C(0, .124, -.122), C(.002, .104, -.126), C(0, .090, -.122) }, new[] { .0050, .0044, .0034, .0016 }, PIGLET, t => .8);
        }
    }
}
