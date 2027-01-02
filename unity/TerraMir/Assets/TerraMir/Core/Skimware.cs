// Step U1290: ten flat stones of the shore, and what floats out there to throw at: a buoy with a bell, a ring of rope on corks, two casks, the far flag (rules: Core/Skimming, scene: Core/Skimlife).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const double SKWIDE = .034, SKTHICK = .0105, SKHANG = .470;      // half a stone's width, half its thickness; so high over the water the bell of the buoy hangs
        // where grains, veins and holes of a stone are: how near a point is to the nearest of many random points, 0 to 1
        static double Skspeck(double x, double y, double z, double many, int seed) { double a = x * many, b = y * many, c = z * many, best = 9; int i0 = (int)Math.Floor(a), j0 = (int)Math.Floor(b), k0 = (int)Math.Floor(c); for (int i = i0 - 1; i <= i0 + 1; i++) for (int j = j0 - 1; j <= j0 + 1; j++) for (int k = k0 - 1; k <= k0 + 1; k++) { int n = i * 73 + j * 179 + k * 283 + seed; double p = i + Sculpt.Dice(n, 1), q = j + Sculpt.Dice(n, 2), r = k + Sculpt.Dice(n, 3), d = (p - a) * (p - a) + (q - b) * (q - b) + (r - c) * (r - c); if (d < best) best = d; } return Math.Min(1, Math.Sqrt(best)); }

        static double Skin(double d, double full, double none) { double t = Math.Max(0, Math.Min(1, (none - d) / (none - full))); return t * t * (3 - 2 * t); }      // 1 up to full, 0 from none on
        // the colour of a stone at a point of the unit ball; up: how much it looks upward
        static double[] Skhue(int kind, double x, double y, double z)
        {
            double wave = .10 * Math.Sin(5 * x + 3 * z) + .05 * Math.Sin(11 * z - 4 * x), cloud = .5 + .5 * Math.Sin(3.1 * x + 1.7 * Math.Sin(2.3 * z + 1) + 2 * y); switch (kind)
            {
                case 0: { double lay = .5 + .5 * Math.Sin(26 * (y + .25 * wave)); return Lit(C(.155, .190, .235), .82 + .30 * lay * (1 - Math.Abs(y)) + .22 * cloud); }                                          // slate: thin layers at its rim
                case 1: { double a = Math.Abs(x * .86 + z * .5 - .12 + wave * .55), b = Math.Abs(x * .86 + z * .5 + .42 + wave * .4); return Mix(Lit(C(.150, .165, .180), .85 + .35 * cloud), C(.880, .860, .800), Math.Max(Skin(a, .060, .115), .85 * Skin(b, .018, .065))); }      // a white vein right round it, and a thin one
                case 2: { double d = Skspeck(x, y * .5, z, 4.2, 7); return Mix(Lit(C(.800, .765, .725), .84 + .24 * d), C(1, .99, .95), Skin(d, .16, .32)); }                                                                // quartz with sparks
                case 3: { double v = Math.Abs(Math.Sin(2.6 * x - 3.4 * z + 3 * wave)); return Mix(Mix(C(.440, .050, .028), C(.640, .120, .050), cloud), C(.88, .62, .36), Skin(v, .03, .17)); }                                 // jasper, thin yellow lines
                case 4: { double d = Skspeck(x, y * .6, z, 5.2, 31), e = Skspeck(x, y * .6, z, 3.1, 5); return Mix(Mix(Lit(C(.720, .600, .470), .90 + .14 * cloud), C(.330, .180, .120), Skin(e, .15, .27)), C(.075, .058, .052), Skin(d, .22, .36)); }      // granite like a quail's egg
                case 5: { double v = Math.Abs(Math.Sin(3.2 * x + 2.2 * z + 9 * wave)); return Mix(Mix(C(.030, .165, .085), C(.085, .330, .150), cloud), C(.420, .680, .360), Skin(v, .04, .22)); }                               // serpentine
                case 6: { double d = Skspeck(x, y * .6, z, 6.5, 13); return Mix(Lit(C(.062, .064, .074), .8 + .5 * cloud), C(.016, .016, .020), Skin(d, .12, .28)); }                                                         // basalt with small pores
                case 7: return Lit(C(.640, .560, .440), .82 + .30 * cloud + .10 * Math.Sin(17 * y));
                case 8: { double rim = Math.Pow(Math.Max(0, 1 - Math.Abs(y)), 1.5); return Mix(C(.120, .560, .400), C(.480, .880, .700), .25 + .45 * rim + .25 * cloud); }                                        // glass, lighter at its rim
                default: { double d = Skspeck(x, y * .7, z, 2.4, 19); return Mix(Mix(C(.820, .300, .020), C(1, .640, .110), .25 + .6 * cloud + .25 * y), C(.240, .080, .012), Skin(d, .09, .20)); }                             // amber with a little something in it
            }
        }
        // half a stone, round about; no two alike
        static readonly double[][] SKFORM = { new[] { 1.06, .78, .92 }, new[] { 1, 1, .88 }, new[] { .92, 1.18, .90 }, new[] { 1.02, 1.05, .84 }, new[] { .96, 1.22, .92 }, new[] { 1.10, .88, .80 }, new[] { 1.0, 1.05, .96 }, new[] { 1, 1, .92 }, new[] { .94, .92, .74 }, new[] { .88, 1.25, .78 } };
        static void Skstone(Sculpt m, int kind, double size = 1, double[] at = null, double yaw = 0, double lean = 0, int around = 44, int up = 26)
        {
            var q = Wrnew(); var f = SKFORM[kind]; double a = SKWIDE * f[0], b = SKTHICK * f[1], c = SKWIDE * f[2], r1 = Sculpt.Dice(kind, 41) * 6, sharp = kind == 0 ? .62 : kind == 8 ? .74 : .86;
            if (kind == Skimming.HOLED)      /* a hole right through: a ring, thicker on one side */
            {
                const int S = 16; for (int i = 0; i < around; i++) for (int k = 0; k < S; k++) { double w = 2 * Math.PI * i / around, t = 2 * Math.PI * k / S, big = .58 + .07 * Math.Cos(w - .8), thin = .36 + .07 * Math.Cos(w - .8) + .02 * Math.Sin(3 * w), r = big + thin * Math.Cos(t), h = Math.Sin(t) * (.86 + .14 * Math.Cos(w)); double x = Math.Cos(w) * r, z = Math.Sin(w) * r; q.Corner(C(x * a, h * b, z * c), C(Math.Cos(w) * Math.Cos(t), Math.Sin(t) * 1.6, Math.Sin(w) * Math.Cos(t)), Lit(Skhue(kind, x, h, z), r < big - .6 * thin ? .58 : 1)); }
                for (int i = 0; i < around; i++) for (int k = 0; k < S; k++) { int o = i * S + k, p = i * S + (k + 1) % S, n = (i + 1) % around * S; q.Face(o, p, n + k); q.Face(p, n + (k + 1) % S, n + k); } q.Light(0, 0);
            }
            else
            {
                for (int j = 0; j <= up; j++) for (int i = 0; i < around; i++) { double v = Math.PI * (j / (double)up - .5), w = 2 * Math.PI * i / around, y = Math.Sin(v), r = Math.Pow(Math.Cos(v) < 1e-9 ? 0 : Math.Cos(v), sharp), round = 1 + .050 * Math.Sin(2 * w + r1) + .030 * Math.Sin(3 * w + 2 * r1) + .012 * Math.Sin(5 * w); double x = Math.Cos(w) * r * round, z = Math.Sin(w) * r * round, h = y * (1 + .06 * Math.Sin(2 * x + r1) * Math.Cos(1.7 * z)); q.Corner(C(x * a, h * b, z * c), C(x / 1.0, h * 2.6, z), Skhue(kind, x, h, z), .78 + .26 * (y * .5 + .5)); }
                for (int j = 0; j < up; j++) for (int i = 0; i < around; i++) { int o = j * around + i, p = j * around + (i + 1) % around; if (j > 0) q.Face(o, o + around, p); if (j < up - 1) q.Face(p, o + around, p + around); }
            }
            Wrset(m, q, M4.Mul(M4.T(at == null ? 0 : at[0], at == null ? 0 : at[1], at == null ? 0 : at[2]), M4.RY(yaw), M4.RX(lean), M4.S(size, size, size)));
        }
        // the stone as a thing of a collection: leaning on its edge so that one sees its face
        static void Sksample(Sculpt m, int kind) { const double S = 7.6; Skstone(m, kind, S, C(0, SKWIDE * SKFORM[kind][2] * S * .93 + .02, 0), 0, Math.PI / 2 - .30, 100, 64); }
        // a handful of them beside whoever throws
        static void Skpile(Sculpt m) { int[] kind = { 0, 4, 3, 1, 5, 2, 0, 6, 4, 1 }; double[][] at = { C(-.045, .010, .010), C(.030, .011, .034), C(.058, .010, -.022), C(-.008, .009, -.046), C(-.080, .009, -.030), C(.004, .030, .002), C(.046, .027, .006), C(-.040, .027, -.022), C(.098, .009, .022), C(-.030, .009, .066) }; for (int k = 0; k < kind.Length; k++) Skstone(m, kind[k], .96 + .2 * Sculpt.Dice(k, 9), at[k], k * 1.7, .12 * Math.Sin(k * 2.1), 20, 10); }

        // ---- what floats out there; 0 is the water
        static double[] Skteal() => C(.030, .285, .300); static double[] Skcream() => C(.880, .820, .660); static double[] Skcoral() => C(.760, .140, .060);
        static void Skbell(Sculpt m)
        {
            double[] teal = Skteal(), cream = Skcream(), wood = C(.40, .215, .085), brass = C(.800, .520, .140); Turn(m, new[,] { { 0, -.14 }, { .13, -.14 }, { .185, -.06 }, { .200, .0 }, { .205, .050 }, { .195, .085 }, { .165, .100 }, { .060, .104 }, { 0, .104 } }, 32, (k, w) => k < 3 ? Lit(teal, .7) : k == 3 || k == 4 ? cream : k == 5 ? teal : Lit(wood, .9 + .12 * Math.Sin(w * 8)));
            for (int k = 0; k < 4; k++) { double a = k * Math.PI / 2 + Math.PI / 4, x = Math.Cos(a), z = Math.Sin(a); m.Stick(new[] { C(x * .145, .095, z * .145), C(x * .115, .33, z * .115), C(x * .045, .515, z * .045) }, new[] { .0125, .0115, .0105 }, teal, t => .9 + .25 * t, 8); }
            Turn(m, new[,] { { .118, .315 }, { .131, .322 }, { .131, .336 }, { .118, .343 } }, 24, (k, w) => cream); Turn(m, new[,] { { 0, .500 }, { .050, .500 }, { .066, .512 }, { .058, .530 }, { .022, .548 }, { 0, .550 } }, 20, (k, w) => teal); Orb(m, C(0, .572, 0), .026, .028, .026, t => Lit(brass, 1 + .3 * t), 14, 9);
        }
        // the bell itself, hanging from 0
        static void Skding(Sculpt m)
        {
            double[] brass = C(.800, .520, .140), deep = C(.330, .180, .040); m.Stick(new[] { C(0, .032, 0), C(0, -.012, 0) }, Even(2, .0065), deep, t => 1, 7); Turn(m, new[,] { { 0, -.100 }, { .050, -.104 }, { .076, -.118 }, { .084, -.116 }, { .070, -.088 }, { .056, -.050 }, { .046, -.018 }, { .024, -.004 }, { 0, -.002 } }, 28, (k, w) => k < 2 ? deep : k == 2 || k == 3 ? Lit(brass, 1.25) : k == 5 ? Lit(brass, .84) : brass); m.Stick(new[] { C(0, -.06, 0), C(0, -.118, 0) }, new[] { .006, .007 }, deep, t => 1, 7); Orb(m, C(0, -.132, 0), .017, .017, .017, t => deep, 11, 7);
        }
        // a ring of rope, a cork every so far, each second one painted
        static void Skhoop(Sculpt m)
        {
            double R = Skimming.HOOPWIDE; double[] rope = C(.700, .520, .280), dark = C(.400, .260, .110), cork = C(.620, .350, .130), coral = Skcoral(); const int A = 120, S = 8; int f = m.Count; for (int i = 0; i < A; i++) for (int k = 0; k < S; k++) { double w = 2 * Math.PI * i / A, t = 2 * Math.PI * k / S, r = .0165; double nx = Math.Cos(w) * Math.Cos(t), ny = Math.Sin(t), nz = Math.Sin(w) * Math.Cos(t); m.Corner(C(Math.Cos(w) * R + nx * r, .004 + ny * r, Math.Sin(w) * R + nz * r), C(nx, ny, nz), Math.Sin(w * 60 + t * 2) > .1 ? rope : dark); }
            for (int i = 0; i < A; i++) for (int k = 0; k < S; k++) { int o = f + i * S + k, p = f + i * S + (k + 1) % S, n = f + (i + 1) % A * S; m.Face(o, p, n + k); m.Face(p, n + (k + 1) % S, n + k); }
            for (int k = 0; k < 10; k++) { double w = 2 * Math.PI * (k + .5) / 10, x = Math.Cos(w) * R, z = Math.Sin(w) * R; Orb(m, C(x, .010, z), .052, .040, .052, t => k % 2 == 0 ? Lit(coral, .9 + .25 * t) : Math.Abs(t) < .22 ? Skcream() : Lit(cork, .9 + .3 * t), 16, 10); }
        }
        // a cask that stands in the water up to its belly
        static void Skcask(Sculpt m)
        {
            double[] oak = C(.430, .230, .085), iron = C(.070, .072, .082); Turn(m, new[,] { { 0, -.16 }, { .140, -.16 }, { .172, -.03 }, { .176, .04 }, { .177, .045 }, { .176, .085 }, { .172, .095 }, { .158, .205 }, { .161, .208 }, { .153, .250 }, { .146, .262 }, { .132, .262 }, { .130, .246 }, { 0, .246 } }, 36, (k, w) => { double s = w / (2 * Math.PI) * 14, n = s - Math.Floor(s); bool gap = n < .07 || n > .93; return k == 4 || k == 5 || k == 8 || k == 9 ? iron : Lit(oak, (gap && k < 12 ? .55 : .88 + .30 * Sculpt.Dice((int)Math.Floor(s) % 14, 3)) * (k >= 12 ? .8 : 1)); });
            m.Stick(new[] { C(0, .24, 0), C(0, .52, 0) }, new[] { .011, .009 }, oak, t => 1.1, 7); Skpennant(m, C(0, .505, 0), .15, .105, Skteal()); Orb(m, C(0, .528, 0), .016, .016, .016, t => Skcream(), 10, 7);
        }
        static void Skpennant(Sculpt m, double[] top, double length, double high, double[] dye) { foreach (int s in new[] { 1, -1 }) { int f = m.Count; const int N = 8; for (int i = 0; i <= N; i++) { double t = i / (double)N, h = high * (1 - t), z = .016 * Math.Sin(t * 5.5) * t; for (int e = 0; e < 2; e++) m.Corner(C(top[0] + length * t, top[1] - (e == 0 ? h * .02 : h * .98) - .5 * high * t, top[2] + z + s * .0012), C(-.25 * s * Math.Cos(t * 5.5), .15, s), i == 0 || i == 1 ? Skcream() : dye, .9 + .25 * Math.Cos(t * 5.5)); } for (int i = 0; i < N; i++) { int o = f + i * 2; m.Face(o, o + 1, o + 2); m.Face(o + 1, o + 3, o + 2); } } }
        // the far flag on its float
        static void Skflag(Sculpt m)
        {
            double[] coral = Skcoral(), cream = Skcream(), wood = C(.40, .215, .085); Orb(m, C(0, .02, 0), .15, .125, .15, t => Math.Abs(t - .15) < .20 ? cream : Lit(coral, .9 + .2 * t), 26, 20); m.Stick(new[] { C(0, .11, 0), C(0, .98, 0) }, new[] { .015, .011 }, wood, t => 1.05, 8); Turn(m, new[,] { { .050, .130 }, { .052, .146 }, { .020, .170 }, { .013, .172 } }, 16, (k, w) => cream); Skpennant(m, C(0, .955, 0), .40, .24, coral); Orb(m, C(0, .992, 0), .024, .024, .024, t => C(.800, .520, .140), 12, 8);
        }

        // ---- the tile of «Занятия» and the reward of the shelf
        static void Skring(Sculpt m, double x, double z, double r, double high) { double[] foam = C(.90, .97, .96), pale = C(.30, .68, .70); Turn(m, new[,] { { r + .020, .004 }, { r + .008, high * .7 }, { r, high }, { r - .010, high * .6 }, { r - .024, .004 } }, 40, (k, w) => k == 0 || k == 4 ? pale : foam, C(x, .004, z)); }
        static void Toyskim(Sculpt m)
        {
            Toysea(m, 12); Skring(m, -.30, .20, .050, .010); Skring(m, -.135, .10, .070, .011); Skring(m, -.135, .10, .030, .009); Skring(m, .075, -.015, .088, .012); Skring(m, .075, -.015, .045, .012); Skstone(m, 1, 3.3, C(.165, .265, .03), .5, .62, 60, 40);
            foreach (var (x, y, z, r) in new[] { (.10, .075, -.02, .013), (.055, .105, .02, .010), (.125, .125, -.01, .009), (.04, .060, -.05, .011), (.09, .150, .01, .007), (-.11, .055, .11, .009), (-.15, .080, .09, .007) }) Orb(m, C(x, y, z), r * .8, r, r * .8, t => C(.72, .92, .95), 8, 6);
            Toy(m, "own_sk_bell", C(.255, -.004, -.235), .66, .5); Toy(m, "own_sk_ding", C(.255, SKHANG * .66 - .004, -.235), .66, .5, .22);
        }
        // a small tower of stones, one balancing on the other
        static void Trcairn(Sculpt m, double under)
        {
            Trfloor(m, .285, .060, under, 43, 9); int[] kind = { 0, 3, 4, 5, 2, 9 }; double[] size = { 6.6, 5.5, 4.5, 3.5, 2.7, 1.9 }, aside = { 0, .014, -.012, .012, -.008, .003 }, lean = { .02, -.035, .05, -.04, .05, -.06 }; double y = .058; for (int k = 0; k < kind.Length; k++) { double half = SKTHICK * SKFORM[kind[k]][1] * size[k] * (k == 0 ? 1.15 : 1.35), s = size[k]; var q = Wrnew(); Skstone(q, kind[k], 1, null, 0, 0, 52, 30); y += half * .93; Wrset(m, q, M4.Mul(M4.T(aside[k], y, aside[k] * .5), M4.RY(k * 1.3 + .4), M4.RX(lean[k]), M4.S(s, s * (k == 0 ? 1.15 : 1.35), s))); y += half * .93; }
            foreach (var (i, x, z) in new[] { (1, -.215, .12), (6, .20, .145), (8, .145, .205), (4, -.20, -.13), (7, .225, -.07) }) Skstone(m, i, 1.35, C(x, .062 + SKTHICK * 1.2, z), i * 1.1, 0, 26, 14); Trtuft(m, -.265, .17, .10, 5); Trtuft(m, .29, -.02, .08, 9);
        }
    }
}
