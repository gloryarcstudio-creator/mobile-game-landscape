// Step U1161: the hunters that go in packs, hyenas and wild dogs, each body and each head of one skin: a hyena's back falls from the withers to the croup, a wild dog has a deep chest and a drawn-in belly.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // a round ear like a bowl, open to the front, thicker towards its middle, with a rim of fur round the skin inside; root, up and face for the right side
        static void Dish(Sculpt m, double[] root, double[] up, double[] face, double length, double half, double hollow, double[] c, double[] inner)
        {
            const int ROWS = 9, COLS = 8; foreach (int s in new[] { -1, 1 })
            {
                var t = Sculpt.Unit(C(up[0] * s, up[1], up[2])); var f = C(face[0] * s, face[1], face[2]); double on = Rounding.Dot(f, t); f = Sculpt.Unit(C(f[0] - t[0] * on, f[1] - t[1] * on, f[2] - t[2] * on)); var side = Rounding.Cross(t, f);
                double Wide(double q) => half * (q < .5 ? .66 + .34 * Ease(0, .5, q) : Math.Sqrt(Math.Max(0, 1 - (q - .5) * (q - .5) * 4)));
                double[] At(double q, double u) { double x = Wide(q) * u, z = -hollow * (1 - u * u) * Math.Sin(Math.PI * Math.Min(1, .22 + .70 * q)) + half * .55 * u * u * (1 - q) * (1 - q) - hollow * .5 * q * q; return C(root[0] * s + t[0] * length * q + side[0] * x + f[0] * z, root[1] + t[1] * length * q + side[1] * x + f[1] * z, root[2] + t[2] * length * q + side[2] * x + f[2] * z); }
                double[] Out(double q, double u) { q = Math.Min(q, .97); var a = Sculpt.Less(At(q + .01, u), At(q - .01, u)); var b = Sculpt.Less(At(q, u + .02), At(q, u - .02)); var n = Sculpt.Unit(Rounding.Cross(a, b)); return Rounding.Dot(n, f) < 0 ? C(-n[0], -n[1], -n[2]) : n; }
                for (int back = 0; back < 2; back++)
                {
                    int from = m.Count; for (int i = 0; i <= ROWS; i++) for (int k = 0; k <= COLS; k++)
                    {
                        double q = 1 - Math.Pow(1 - (double)i / ROWS, 1.6), u = 2.0 * k / COLS - 1, rim = Math.Max(Math.Abs(u), (q - .42) / .58); var p = At(q, u); var n = Out(q, u); if (back == 0) { m.Corner(p, n, Mix(inner, c, Ease(.62, .90, rim)), .70 + .30 * Ease(0, .8, Math.Max(rim, q * .8))); continue; }
                        double deep = half * .20 * (1 - u * u) * (1 - Math.Pow(q, 5)), turn = Math.Abs(u) > .99 || q > .99 ? .3 : -1; m.Corner(Plus(p, n, -deep), Sculpt.Unit(C(n[0] * turn + side[0] * u * .6, n[1] * turn + side[1] * u * .6 + .1 * q, n[2] * turn + side[2] * u * .6)), c);
                    }
                    for (int i = 0; i < ROWS; i++) for (int k = 0; k < COLS; k++) { int a = from + i * (COLS + 1) + k, b = a + COLS + 1; if (back == 0) { m.Face(a, a + 1, b); m.Face(a + 1, b + 1, b); } else { m.Face(a, b, a + 1); m.Face(a + 1, b, b + 1); } }
                }
            }
        }
        // an uneven patch of another colour that lies on a skin, so far above it
        static void Splash(Sculpt m, Func<double, double, double, double> field, double[] at, double r, double longer, double[] c, double off, int seed, int round = 11)
        {
            var g = Slope(field, at); var a = Sculpt.Unit(C(-g[0] * g[2], -g[1] * g[2], 1 - g[2] * g[2])); var b = Rounding.Cross(g, a); int mid = -1, from = 0; for (int ring = 0; ring < 3; ring++)
            {
                if (ring == 1) from = m.Count; for (int k = 0; k < (ring == 0 ? 1 : round); k++)
                {
                    double q = 2 * Math.PI * k / round, far = (ring == 0 ? 0 : ring == 1 ? .55 : 1) * r * (.74 + .22 * Math.Sin(q * 2 + seed) + .15 * Math.Sin(q * 3 + seed * 2.3) + .22 * Sculpt.Dice(seed * 13 + k, 603)), u = Math.Cos(q) * far * longer, w = Math.Sin(q) * far; var p = C(at[0] + a[0] * u + b[0] * w, at[1] + a[1] * u + b[1] * w, at[2] + a[2] * u + b[2] * w); double[] n = g;
                    for (int i = 0; i < 4; i++) { n = Slope(field, p); p = Plus(p, n, -field(p[0], p[1], p[2])); } int put = m.Corner(Plus(p, n, off), n, c); if (ring == 0) mid = put;
                }
            }
            for (int k = 0; k < round; k++) { int q = (k + 1) % round; m.Face(mid, from + k, from + q); m.Face(from + k, from + round + k, from + q); m.Face(from + q, from + round + k, from + round + q); }
        }
        // the middle of a trunk at z, where such patches are sought from
        static double Middle(double[,] rows, double z) { int n = rows.GetLength(0), k = 1; while (k < n - 1 && rows[k, 0] < z) k++; double t = TerraMath.Clamp((z - rows[k - 1, 0]) / (rows[k, 0] - rows[k - 1, 0]), 0, 1); return rows[k - 1, 1] + (rows[k, 1] - rows[k - 1, 1]) * t; }

        // ---- the spotted hyena: high withers, a low croup, a strong neck with a short mane, blunt dark muzzle, round ears
        static readonly double[] HYHIDE = { .50, .365, .205 }, HYDARK = { .070, .044, .028 }, HYPALE = { .62, .50, .33 };
        static double[,] HyenaRows() => new[,] { { -.236, .300, .030, .032, .040 }, { -.205, .302, .060, .056, .066 }, { -.130, .308, .080, .080, .086 }, { -.020, .326, .088, .092, .108 }, { .080, .348, .088, .102, .122 }, { .160, .378, .077, .096, .116 }, { .230, .418, .062, .074, .086 }, { .292, .450, .054, .060, .064 } };
        internal static Func<double, double, double, double> HyenaField()
        {
            var trunk = Along(HyenaRows()); Sinew[] haunch = Sinews(C2(.0400, .3200, -.1500, .0680), C2(.0650, .2650, -.1720, .0480), C2(.0700, .2250, -.1780, .0330)), shoulder = Sinews(C2(.0460, .3850, .1400, .0560), C2(.0660, .3250, .1600, .0420), C2(.0700, .2800, .1690, .0310));
            return (x, y, z) => { x = Math.Abs(x); return Melted(trunk(x, y, z), Far(z < 0 ? haunch : shoulder, x, y, z, .010), .034); };
        }
        static void HyenaBody(Sculpt m)
        {
            var rows = HyenaRows(); var field = HyenaField(); Flesh(m, field, C(-.125, .170, -.275), C(.125, .520, .350), .0160, (p, n) => Mix(HYHIDE, HYPALE, Ease(.2, .85, -n[1])), (p, n) => Open(field, p, n, .034, .74)); int o = 0;
            foreach (int s in new[] { -1, 1 }) for (int line = 0; line < 5; line++) for (int k = 0; k < 11; k++, o++) { double z = -.205 + .0405 * k + .020 * (line % 2) + .016 * (Sculpt.Dice(o, 591) - .5), a = 1.12 - .42 * line + .22 * (Sculpt.Dice(o, 592) - .5); if (z > .215 || line == 4 && Math.Abs(z) < .10) continue; var p = Skin(field, C(0, Middle(rows, z), z), C(Math.Cos(a) * s, Math.Sin(a), 0)); Splash(m, field, p, .0115 + .0065 * Sculpt.Dice(o, 593), 1.15, HYDARK, .0009, o, 8); }
            for (int k = 0; k < 84; k++) { double z = .285 - .300 * k / 83; int s = k % 2 * 2 - 1; var p = Skin(field, C(0, Middle(rows, z), z), C(s * (.04 + .20 * Sculpt.Dice(k, 594)), 1, 0)); Lock(m, C(p[0], p[1] - .005, p[2]), Sculpt.Unit(C(s * (.05 + .3 * Sculpt.Dice(k, 595)), 1, -1.05)), C(s, .2, 0), (.030 + .014 * Sculpt.Dice(k, 596)) * (.70 + .30 * Ease(-.015, .10, z)), .0072, Mix(HYDARK, HYHIDE, .35 + .60 * Sculpt.Dice(k, 597)), .9 + .3 * Sculpt.Dice(k, 598), .05, true); }
            m.Stick(new[] { C(0, .325, -.222), C(0, .306, -.254), C(0, .258, -.266) }, new[] { .0150, .0105, .0070 }, HYHIDE, t => 1, 8); for (int k = 0; k < 24; k++) { double w = k * 2.4; Lock(m, C(Math.Cos(w) * .004, .290 - .0020 * k, -.262 + Math.Sin(w) * .004), Sculpt.Unit(C(Math.Cos(w) * .26, -1, Math.Sin(w) * .26)), C(Math.Cos(w), 0, Math.Sin(w)), .046, .0070, HYDARK, .9 + .6 * Sculpt.Dice(k, 599), 0, true); }
        }
        internal static Func<double, double, double, double> HyenaSkull()
        {
            Sinew crown = new Sinew(0, .0040, -.0220, .0640, 0, .0100, .0420, .0610), cheek = new Sinew(.0340, -.0100, .0080, .0450, .0300, -.0200, .0820, .0340), muzzle = new Sinew(0, -.0040, .1000, .0420, 0, -.0160, .2020, .0330), jaw = new Sinew(0, -.0400, .0600, .0300, 0, -.0480, .1820, .0195), flew = new Sinew(.0150, -.0270, .1500, .0215, .0140, -.0290, .1960, .0200), brow = new Sinew(.0320, .0440, .0720, .0190, .0400, .0360, .0960, .0140);
            return (x, y, z) => { x = Math.Abs(x); double h = Melted(Melted(crown.Far(x, y, z), cheek.Far(x, y, z), .026), muzzle.Far(x, y, z), .030); h = Melted(h, jaw.Far(x, y, z), .014); h = Melted(h, flew.Far(x, y, z), .012); return Melted(h, brow.Far(x, y, z), .016); };
        }
        static void HyenaHead(Sculpt m)
        {
            var field = HyenaSkull(); var eye = Skin(field, C(.0280, .0230, .0800), Sculpt.Unit(C(.80, .18, .62))); double Off(double[] p) { double a = Math.Abs(p[0]) - eye[0], b = p[1] - eye[1], c = p[2] - eye[2]; return Math.Sqrt(a * a + b * b + c * c); }
            Flesh(m, field, C(-.095, -.095, -.100), C(.095, .090, .255), .0108, (p, n) => Mix(Mix(HYHIDE, HYPALE, .8 * Ease(.2, .8, -n[1])), HYDARK, Math.Max(.94 * Ease(.112, .172, p[2] - .30 * p[1]), .72 * Ease(.036, .012, Off(p)))), (p, n) => Open(field, p, n, .022, .78));
            var nose = Skin(field, C(0, -.0040, .1950), C(0, .16, 1)); Ball(m, 0, nose[1], nose[2] - .0030, .0200, .0140, .0120, C(.018, .013, .011)); foreach (int s in new[] { -1, 1 }) Ball(m, .0095 * s, nose[1] - .0010, nose[2] + .0058, .0042, .0034, .0034, C(.002, .002, .002));
            Peepers(m, field, C(.0280, .0230, .0800), C(.80, .18, .62), .0125, C(.30, .15, .045), .62, C(.10, .065, .040)); Dish(m, C(.0420, .0480, -.0130), C(.40, 1, -.10), C(.42, 0, 1), .0760, .0360, .0170, C(.27, .185, .105), C(.42, .28, .20));
            foreach (int s in new[] { -1, 1 }) { var lip = new double[8][]; for (int k = 0; k < 8; k++) { double t = k / 7.0; lip[k] = Skin(field, C(0, -.0340 + .0130 * t * t, .2000 - .1050 * t), C(s * Math.Min(1, .05 + 3 * t), -.12 * (1 - t), 1.2 * (1 - t) * (1 - t) * (1 - t))); } m.Stick(lip, new[] { .0010, .0019, .0021, .0021, .0021, .0020, .0016, .0006 }, C(.010, .007, .006), t => 1, 5); }
            for (int k = 0; k < 26; k++) { double z = -.040 + .110 * ((k * .7548777 + .3) % 1), w = .15 + 2.84 * ((k * .5698403 + .7) % 1); var p = Skin(field, C(0, .006, z), C(Math.Cos(w), Math.Sin(w), 0)); if (Off(p) > .034) Splash(m, field, p, .0066 + .0024 * Sculpt.Dice(k, 600), 1.1, HYDARK, .0008, k, 7); }
        }

        // ---- the wild dogs: black, white and sandy patches, each time others along the body
        static readonly double[] DOGTAN = { .47, .270, .085 }, DOGINK = { .032, .024, .018 }, DOGWHITE = { .86, .79, .63 };
        static double[,] WildDogRows() => new[,] { { -.114, .180, .015, .017, .019 }, { -.092, .180, .0290, .031, .033 }, { -.045, .179, .0330, .035, .034 }, { .010, .178, .0350, .038, .043 }, { .060, .181, .0345, .041, .050 }, { .096, .191, .0285, .036, .044 }, { .124, .207, .0225, .028, .031 }, { .142, .217, .0200, .025, .026 } };
        internal static Func<double, double, double, double> WildDogField()
        {
            var trunk = Along(WildDogRows()); Sinew[] haunch = Sinews(C2(.0140, .1860, -.0720, .0300), C2(.0260, .1600, -.0800, .0220), C2(.0300, .1400, -.0800, .0150)), shoulder = Sinews(C2(.0150, .1920, .0660, .0260), C2(.0260, .1640, .0780, .0190), C2(.0300, .1420, .0800, .0140));
            return (x, y, z) => { x = Math.Abs(x); return Melted(trunk(x, y, z), Far(z < 0 ? haunch : shoulder, x, y, z, .005), .016); };
        }
        static void WildDogBody(Sculpt m)
        {
            var rows = WildDogRows(); var field = WildDogField(); Flesh(m, field, C(-.052, .114, -.136), C(.052, .256, .172), .0072, (p, n) => Mix(DOGTAN, DOGINK, Ease(.30, .75, -n[1])), (p, n) => Open(field, p, n, .015, .76));
            for (int k = 0; k < 44; k++) { double z = -.104 + .212 * ((k * .7548777 + .2) % 1), w = -.55 + (Math.PI + 1.1) * ((k * .5698403 + .4) % 1), d = Sculpt.Dice(k, 601); var p = Skin(field, C(0, Middle(rows, z), z), C(Math.Cos(w), Math.Sin(w), 0)); Splash(m, field, p, .0165 + .0120 * Sculpt.Dice(k, 602), 1.30, d < .44 ? DOGINK : d < .74 ? DOGWHITE : C(.66, .46, .18), .0007 + .00005 * k, k, 13); }
        }
        const double DOGUP = .0030, DOGON = .0180, DOGBIG = .96;
        internal static Func<double, double, double, double> WildDogSkull() => DogHead(DOGUP, DOGON, DOGBIG, 1.10);
        static void WildDogHead(Sculpt m)
        {
            var field = WildDogSkull(); double[] sand = C(.70, .50, .24); Flesh(m, field, C(-.047, -.055, -.050), C(.047, .046, .128), .0060, (p, n) => { double x = Math.Abs(p[0]), line = Ease(.0075, .0045, x) * Ease(.0050, .0100, p[1]); return Mix(Mix(DOGTAN, sand, Ease(.0100, .0260, x) * Ease(-.030, .010, p[1])), DOGINK, Math.Max(line, Ease(.0360, .0480, p[2] - .5 * x))); }, (p, n) => Open(field, p, n, .012, .78));
            DogFace(m, field, DOGUP, DOGON, DOGBIG, 1.10, .0068, C(.12, .080, .040)); Dish(m, C(.0190, .0230, -.0050), C(.36, 1, -.08), C(.36, 0, 1), .0560, .0245, .0110, DOGINK, C(.30, .20, .15));
        }
        static void WildDogTail(Sculpt m) { m.Stick(new[] { C(0, .006, .002), C(0, -.040, 0), C(0, -.085, 0) }, new[] { .0100, .0085, .0070 }, DOGTAN, t => 1 - .75 * t, 7); for (int k = 0; k < 40; k++) { double w = k * 2.4, t = k / 39.0; Lock(m, C(Math.Cos(w) * .004, -.022 - .070 * t, Math.Sin(w) * .004), Sculpt.Unit(C(Math.Cos(w) * .36, -1, Math.Sin(w) * .36)), C(Math.Cos(w), 0, Math.Sin(w)), .036, .0060, t < .35 ? DOGINK : DOGWHITE, .9 + .2 * Sculpt.Dice(k, 611), 0, true); } }
    }
}
