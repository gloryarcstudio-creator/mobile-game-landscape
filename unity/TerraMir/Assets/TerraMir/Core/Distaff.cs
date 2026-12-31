// Step U1031: the spinning wheel, the loom and the workbench. They were boxes, bars and half balls. Now the wheel has a turned rim, ten spokes and a cord to its bobbin, and a cloud of wool on the distaff; the loom has
// a warp of forty threads, two shafts with heddles, treadles and a carved top, and its rugs are woven in colours of their own; the workbench has a screw vise, a pine board between pegs, tools and a birdhouse just
// made, and the shavings are curls. In the models' own space, y up; where the hands go (Core/Handwork) and what Core/Weaving and Core/Workbench move is where the page has it.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // the wheel's middle; the bobbin's; where the thread leaves the wool
        public const double WHEEL_X = .100, WHEEL_Y = .340, WHEEL_Z = .120, BOBBIN_X = .066, BOBBIN_Y = .280, BOBBIN_Z = -.140, WOOL_X = .092, WOOL_Y = .428, WOOL_Z = -.092;
        // the rugs' colours, three each: teal, cream and butter; terracotta; sage; lavender
        public static readonly int[][] RUGS = { new[] { 0x2a8f8c, 0xf4ead2, 0xf0b43c }, new[] { 0xc9694a, 0xf4ead2, 0x2f6f78 }, new[] { 0x7fa866, 0xf4ead2, 0xe9c35a }, new[] { 0x9a7bb8, 0xf4ead2, 0xe8927c } };
        static readonly double[] CARDED = { .880, .820, .690 }, WARPED = { .860, .780, .610 }, SHAVED = { .860, .620, .310 };

        // a turned piece of wood between two places: beads and hollows
        static void Treen(Sculpt m, double[] a, double[] b, double r, double[] c, int sides = 8) { double[] k = { .70, .74, 1.05, .66, .78, .92, 1.0, .92, .76, .64, 1.02, .72 }; var at = new double[k.Length][]; var size = new double[k.Length]; for (int i = 0; i < k.Length; i++) { double t = i == 1 ? .06 : i == 10 ? .94 : (double)i / (k.Length - 1); at[i] = C(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t); size[i] = k[i] * r; } m.Stick(at, size, c, t => .92 + .14 * Math.Sin(t * 9), sides); }
        // a stool on three legs with a round cushion, its top so high
        static void Threelegged(Sculpt q, double top, double[] cushion)
        {
            Turn(q, new[,] { { 0, top - .0260 }, { .0600, top - .0260 }, { .0660, top - .0210 }, { .0660, top - .0130 }, { .0630, top - .0110 }, { .0640, top - .0060 }, { .0560, top - .0005 }, { .0200, top }, { 0, top - .0010 } }, 20, (k, w) => k < 5 ? Lit(HONEYWOOD, .84 + .26 * Sculpt.Dice(Math.Round(w * 1.1), k / 3 + 5)) : Lit(k == 5 ? Mix(cushion, WASHED, .7) : cushion, .95)); for (int k = 0; k < 3; k++) { double w = k * 2.0944 + .5; Treen(q, C(.0660 * Math.Cos(w), 0, .0660 * Math.Sin(w)), C(.0400 * Math.Cos(w), top - .0240, .0400 * Math.Sin(w)), .0105, HONEYWOOD); }
        }
        // a ball of yarn
        static void Clew(Sculpt m, double[] o, double r, double[] c, int seed)
        {
            Orb(m, o, r, r * .94, r, y => Lit(c, .86 + .14 * Math.Sin(y * 900)), 12, 7); for (int k = 0; k < 5; k++) { double a = Sculpt.Dice(k, seed) * 6.28, b = Sculpt.Dice(seed, k) * 3.14, ca = Math.Cos(a), sa = Math.Sin(a), cb = Math.Cos(b), sb = Math.Sin(b); var ring = new double[11][]; for (int i = 0; i < 11; i++) { double w = i * .6283, x = Math.Cos(w), y = Math.Sin(w) * cb, z = Math.Sin(w) * sb; ring[i] = C(o[0] + r * 1.01 * (x * ca - z * sa), o[1] + r * .95 * y, o[2] + r * 1.01 * (x * sa + z * ca)); } m.Stick(ring, Even(11, r * .070), c, t => k % 2 == 0 ? 1.25 : .82, 3); }
        }
        static void Woolbasket(Sculpt m, double x, double z, double size, int seed) => Posed(m, C(x, 0, z), C(0, 1, 0), null, q =>
        {
            Basket(q, Bowed(.0520 * size, .0680 * size, 0, .0660 * size, .04), 5, 15, WITHY, WITHYDARK, .0050 * size, 0, 0, 0, seed); double r = .0310 * size; Clew(q, C(-.0280 * size, .0560 * size, .0120 * size), r, LAGOON, seed + 1); Clew(q, C(.0300 * size, .0560 * size, .0200 * size), r * .95, BUTTERCUP, seed + 2); Clew(q, C(.0040 * size, .0580 * size, -.0310 * size), r, CARDED, seed + 3);
            foreach (int s in new[] { -1, 1 }) q.Stick(new[] { C(s * .0060 * size, .0700 * size, -.0100 * size), C(-s * .0500 * size, .1450 * size, -.0300 * size) }, Even(2, .0022), BURNISH, t => 1.3, 6);
        });

        // ---- the spinning wheel: whoever spins sits at z -.32 and leads the thread from the wool to the bobbin
        internal static void SpinnerTrim(Sculpt m, bool shown, bool wool = true)
        {
            const double X = WHEEL_X; Posed(m, C(0, 0, -.3200), C(0, 1, 0), null, q => Threelegged(q, .1320, LAGOON));
            Beam(m, C(X, .1500, 0), C(.0360, .0130, .2120), HONEYWOOD, 511, 3, .4); foreach (int s in new[] { -1, 1 }) Treen(m, C(X + s * .0560, 0, .2200), C(X + s * .0220, .1420, .1650), .0120, HONEYWOOD); Treen(m, C(X, 0, -.2350), C(X, .1420, -.1700), .0120, HONEYWOOD);
            foreach (int s in new[] { -1, 1 }) { Treen(m, C(X + s * .0360, .1600, WHEEL_Z), C(X + s * .0360, .3800, WHEEL_Z), .0110, HONEYWOOD); Orb(m, C(X + s * .0360, .3880, WHEEL_Z), .0120, .0120, .0120, y => Lit(BUTTERCUP, .8), 9, 6); } m.Stick(new[] { C(X - .0520, WHEEL_Y, WHEEL_Z), C(X + .0520, WHEEL_Y, WHEEL_Z) }, Even(2, .0050), WROUGHT, t => 1.5, 7);
            // the treadle with its cord
            Beam(m, C(X, .0300, .0300), C(.0300, .0055, .0620), HONEYWOOD, 513, 2); m.Stick(new[] { C(X - .0480, .0340, .0750), C(X - .0480, .3380, WHEEL_Z) }, Even(2, .0016), WARPED, t => 1, 4); m.Stick(new[] { C(X - .0500, .0320, .0750), C(X, .0320, .0750) }, Even(2, .0045), HONEYWOOD, t => 1, 6);
            // a crossbar with two posts; between them the bobbin on its spindle, a fork with hooks round it and the whorl for the cord
            m.Stick(new[] { C(.0100, .1740, BOBBIN_Z), C(.1700, .1740, BOBBIN_Z) }, Even(2, .0100), HONEYWOOD, t => .95, 9); foreach (double x in new[] { .0200, .1260 }) { Treen(m, C(x, .1760, BOBBIN_Z), C(x, .3060, BOBBIN_Z), .0090, HONEYWOOD); Orb(m, C(x, .3120, BOBBIN_Z), .0095, .0095, .0095, y => Lit(BUTTERCUP, .8), 8, 5); }
            Posed(m, C(0, BOBBIN_Y, BOBBIN_Z), C(1, 0, 0), C(0, 1, 0), q => { Turn(q, new[,] { { 0, .0080 }, { .0042, .0080 }, { .0040, .0340 }, { .0250, .0340 }, { .0255, .0380 }, { .0080, .0390 }, { .0080, .0930 }, { .0255, .0940 }, { .0250, .0980 }, { .0150, .0980 }, { .0165, .1010 }, { .0125, .1040 }, { .0165, .1070 }, { .0040, .1080 }, { .0036, .1330 }, { 0, .1330 } }, 14, (k, w) => k < 3 || k > 13 ? Lit(BURNISH, 1.2) : k > 8 ? DARKWOOD : HONEYWOOD); });
            foreach (int s in new[] { -1, 1 }) { double z = BOBBIN_Z + s * .0340; m.Stick(new[] { C(.0940, BOBBIN_Y, BOBBIN_Z + s * .0040), C(.0930, BOBBIN_Y, z), C(.0800, BOBBIN_Y, z), C(.0320, BOBBIN_Y, z) }, new[] { .0045, .0050, .0045, .0035 }, HONEYWOOD, t => 1.05, 6); for (int k = 0; k < 4; k++) m.Stick(new[] { C(.0380 + .0120 * k, BOBBIN_Y + .0030, z), C(.0380 + .0120 * k, BOBBIN_Y + .0090, z), C(.0410 + .0120 * k, BOBBIN_Y + .0090, z) }, Even(3, .0010), BURNISH, t => 1.4, 3); }
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(X, WHEEL_Y + s * .1370, WHEEL_Z - .0150), C(X + .0040, BOBBIN_Y + s * .0130, BOBBIN_Z) }, Even(2, .0014), WARPED, t => .95, 4);
            // the distaff with its cloud of wool, a ribbon round it
            m.Stick(new[] { C(.1500, .1740, BOBBIN_Z), C(.1500, .1900, -.1000), C(.1380, .3300, -.0660), C(.1060, .3920, -.0600), C(.1000, .4200, -.0600), C(.1000, .5600, -.0600) }, new[] { .0075, .0080, .0070, .0062, .0060, .0050 }, HONEYWOOD, t => 1, 8); Orb(m, C(.1000, .5640, -.0600), .0090, .0090, .0090, y => Lit(BUTTERCUP, .8), 8, 5);
            Orb(m, C(.1000, .4680, -.0600), .0370, .0560, .0370, y => CARDED, 10, 6); for (int k = 0; k < 17; k++) { double y = 1 - 2 * (k + .5) / 17, r = Math.Sqrt(1 - y * y), w = k * 2.39996, own = Sculpt.Dice(k, 523); Orb(m, C(.1000 + .0330 * r * Math.Cos(w), .4680 + .0500 * y, -.0600 + .0330 * r * Math.Sin(w)), .0200 + .0050 * own, .0180 + .0040 * own, .0200 + .0050 * own, v => Lit(CARDED, .94 + .12 * own), 9, 5); }
            Posed(m, C(.1000, 0, -.0600), C(0, 1, 0), null, q => Turn(q, new[,] { { .0400, .4590 }, { .0525, .4590 }, { .0535, .4660 }, { .0525, .4730 }, { .0400, .4730 } }, 20, (k, w) => Lit(LAGOON, k == 2 ? 1.25 : 1)));
            m.Stick(Bowed2(C(.0930, .4660, -.1150), .0110), Even(9, .0026), LAGOON, t => 1.2, 4);
            if (wool) { Woolbasket(m, -.2400, .0600, 1, 521); Clew(m, C(-.1500, .0230, .1500), .0230, LAGOON, 531); m.Stick(new[] { C(-.1560, .0440, .1420), C(-.1750, .0200, .1150), C(-.1700, .0030, .0900), C(-.1400, .0020, .0800), C(-.1250, .0020, .1050) }, Even(5, .0014), LAGOON, t => 1.1, 4); }
            if (!shown) return; Posed(m, C(X, WHEEL_Y, WHEEL_Z), C(0, 1, 0), C(0, 0, 1), Spinwheel); int from = m.Count; Posed(m, C(BOBBIN_X, BOBBIN_Y, BOBBIN_Z), C(0, 1, 0), C(0, 0, 1), Spinyarn); for (int k = from * 3; k < m.Col.Count; k += 3) for (int i = 0; i < 3; i++) m.Col[k + i] *= CARDED[i];
        }
        // the wheel round its own middle, its axle along x
        internal static void Spinwheel(Sculpt m)
        {
            Posed(m, C(0, 0, 0), C(1, 0, 0), C(0, 1, 0), q => { Turn(q, new[,] { { .1220, -.0090 }, { .1290, -.0115 }, { .1370, -.0100 }, { .1345, -.0025 }, { .1345, .0025 }, { .1370, .0100 }, { .1290, .0115 }, { .1220, .0090 }, { .1220, -.0090 } }, 32, (k, w) => k == 1 || k == 6 ? LAGOON : Lit(HONEYWOOD, (k == 3 || k == 4 ? .55 : .88) + .22 * Sculpt.Dice(Math.Floor(w / 1.0472), 7))); Turn(q, new[,] { { 0, -.0260 }, { .0110, -.0250 }, { .0160, -.0170 }, { .0130, -.0120 }, { .0230, -.0070 }, { .0240, .0070 }, { .0130, .0120 }, { .0160, .0170 }, { .0110, .0250 }, { 0, .0260 } }, 14, (k, w) => k == 4 || k == 5 ? LAGOON : HONEYWOOD); });
            for (int k = 0; k < 10; k++) { double w = 2 * Math.PI * k / 10; double[] At(double r) => C(0, r * Math.Cos(w), r * Math.Sin(w)); m.Stick(new[] { At(.0200), At(.0450), At(.0600), At(.0800), At(.1000), At(.1240) }, new[] { .0045, .0042, .0074, .0045, .0062, .0040 }, HONEYWOOD, t => 1.05, 7); } m.Stick(new[] { C(-.0240, 0, 0), C(-.0300, .0050, 0), C(-.0300, .0280, 0), C(-.0480, .0280, 0) }, new[] { .0040, .0042, .0040, .0045 }, WROUGHT, t => 1.4, 6);
        }
        // the yarn on the bobbin, along x; white: the view gives it its colour
        internal static void Spinyarn(Sculpt m) => Posed(m, C(0, 0, 0), C(1, 0, 0), C(0, 1, 0), q => { const int N = 15; var row = new double[N, 2]; for (int k = 0; k < N; k++) { double u = 2.0 * k / (N - 1) - 1; row[k, 0] = .0120 + .0110 * Math.Pow(Math.Max(0, 1 - Math.Pow(Math.Abs(u), 3)), .7) + (k % 2 == 0 ? .0010 : 0); row[k, 1] = .0270 * u; } Turn(q, row, 14, (k, w) => { double v = k % 2 == 0 ? 1 : .72; return C(v, v, v); }); });
        // a thread, one long along z round its middle: the view stretches it between two places
        internal static void Spinthread(Sculpt m) => m.Stick(new[] { C(0, 0, -.5), C(0, 0, .5) }, Even(2, .0013), CARDED, t => 1, 4);

        // ---- the loom: the weaver on the bench at z .26, the warp rising from the beam at z .12 to the one at z -.36 (Weaving.LoomY)
        internal static void LoomTrim(Sculpt m, bool shown, bool wool = true)
        {
            double Y(double z) => Weaving.LoomY(z); foreach (int s in new[] { -1, 1 })
            {
                double x = s * .2700; Beam(m, C(x, .2080, .1200), C(.0180, .2080, .0180), HONEYWOOD, 541 + s); Beam(m, C(x, .3020, -.3600), C(.0180, .3020, .0180), HONEYWOOD, 544 + s); Beam(m, C(x, .0170, -.1200), C(.0230, .0170, .2850), HONEYWOOD, 547 + s); Batten(m, C(x, Y(-.3500) - .0480, -.3500), C(x, Y(.1050) - .0480, .1050), .0120, .0180, HONEYWOOD, 550 + s); Orb(m, C(x, .6120, -.3600), .0190, .0150, .0190, y => Lit(BUTTERCUP, .8), 10, 6);
                Beam(m, C(s * .3040, .3900, -.1500), C(.0140, .3900, .0170), HONEYWOOD, 553 + s); Batten(m, C(s * .3040, .6500, -.1500), C(s * .2300, .7680, -.1500), .0080, .0080, HONEYWOOD, 556 + s);
            }
            Beam(m, C(0, .1200, -.3600), C(.2540, .0200, .0110), HONEYWOOD, 561); Beam(m, C(0, .7840, -.1500), C(.3300, .0160, .0200), HONEYWOOD, 562);
            // the carved board on top: a wave with a sun in the middle
            Plate(m, 26, 3, (s, t) => { double u = 2 * s - 1; return C(u * .2500, .7980 + t * (.0180 + .0620 * Math.Pow(Math.Cos(u * Math.PI / 2), 1.3) + .0080 * Math.Cos(u * 15.7)), -.1500); }, (s, t) => .0070, (s, t, up) => t > .9 ? Lit(WASHED, .95) : LAGOON); Orb(m, C(0, .8300, -.1420), .0190, .0190, .0050, y => BUTTERCUP, 14, 7); for (int k = 0; k < 9; k++) { double w = Math.PI * k / 8; m.Stick(new[] { C(.0240 * Math.Cos(w), .8300 + .0240 * Math.Sin(w), -.1410), C(.0330 * Math.Cos(w), .8300 + .0330 * Math.Sin(w), -.1410) }, new[] { .0024, .0010 }, BUTTERCUP, t => 1.1, 4); } foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 3; k++) Orb(m, C(s * (.0750 + .0500 * k), .8160 - .0040 * k, -.1420), .0062 - .0008 * k, .0062 - .0008 * k, .0030, y => WASHED, 8, 4);
            // the beam before the weaver, below it the roll that takes the cloth, with its cogwheel
            m.Stick(new[] { C(-.2900, .4000, .1200), C(.2900, .4000, .1200) }, Even(2, .0250), HONEYWOOD, t => .96, 12); m.Stick(new[] { C(-.3000, .2700, .1000), C(.3000, .2700, .1000) }, Even(2, .0130), HONEYWOOD, t => .9, 9); Posed(m, C(0, .2700, .1000), C(1, 0, 0), C(0, 1, 0), q => { Turn(q, new[,] { { .0130, -.2030 }, { .0280, -.2020 }, { .0290, 0 }, { .0280, .2020 }, { .0130, .2030 } }, 18, (k, w) => Lit(WARPED, k == 0 || k == 4 ? .8 : 1)); Turn(q, new[,] { { .0100, .2940 }, { .0330, .2940 }, { .0330, .3020 }, { .0100, .3020 } }, 36, (k, w) => Lit(DARKWOOD, 1.3), (k, w) => k is 1 or 2 && Math.Sin(w * 9) > 0 ? 1.18 : 1); });
            Plate(m, 2, 9, (s, t) => { double a = Math.Min(1, t / .3), b = Math.Max(0, (t - .3) / .7); return C((2 * s - 1) * .2000, .4000 + .0265 * Math.Cos(a * Math.PI / 2) - b * .1300, .1200 + .0265 * Math.Sin(a * Math.PI / 2) - b * .0180); }, (s, t) => .0012, (s, t, up) => t > .55 && t < .72 ? LAGOON : Lit(WARPED, 1.04));
            // the warp on its beam and stretched over the loom
            m.Stick(new[] { C(-.2900, .5600, -.3600), C(.2900, .5600, -.3600) }, Even(2, .0190), HONEYWOOD, t => .92, 10); Posed(m, C(0, .5600, -.3600), C(1, 0, 0), C(0, 1, 0), q => { const int N = 25; var row = new double[N, 2]; for (int k = 0; k < N; k++) { row[k, 0] = k % 2 == 0 ? .0395 : .0375; row[k, 1] = -.2050 + .4100 * k / (N - 1); } Turn(q, row, 16, (k, w) => Lit(WARPED, k % 2 == 0 ? 1.10 : .80)); foreach (int s in new[] { -1, 1 }) Turn(q, new[,] { { .0180, s * .2120 - .0050 }, { .0520, s * .2120 - .0050 }, { .0540, s * .2120 }, { .0520, s * .2120 + .0050 }, { .0180, s * .2120 + .0050 } }, 20, (k, w) => Lit(HONEYWOOD, .95)); });
            for (int k = 0; k <= 40; k++) { double x = -.2000 + .0100 * k, up = k % 2 == 0 ? .0060 : -.0060; m.Stick(new[] { C(x, Y(-.3300) + .0060, -.3300), C(x, Y(-.1500) + up, -.1500), C(x, Y(-.0980) + .0010, -.0980), C(x, Y(.1150) + .0020, .1150) }, Even(4, .0014), k is 1 or 2 or 38 or 39 ? LAGOON : WARPED, t => 1.12, 3); }
            // two shafts with their heddles on a roller, the treadles below
            m.Stick(new[] { C(-.2900, .7380, -.1500), C(.2900, .7380, -.1500) }, Even(2, .0110), HONEYWOOD, t => .92, 9); for (int f = 0; f < 2; f++)
            {
                double z = -.1420 - .0170 * f, up = f == 0 ? .0060 : -.0060; foreach (double y in new[] { .4120, .5900 }) Beam(m, C(0, y + up, z), C(.2250, .0062, .0052), HONEYWOOD, 571 + f + (int)(y * 10), 1); foreach (int s in new[] { -1, 1 }) { Beam(m, C(s * .2200, .5010 + up, z), C(.0050, .0840, .0048), HONEYWOOD, 575 + f + s, 1); m.Stick(new[] { C(s * .1500, .5950 + up, z), C(s * .1500, .7380, -.1500 + (f == 0 ? .0110 : -.0110)) }, Even(2, .0018), WARPED, t => .9, 4); }
                for (int k = f; k <= 40; k += 2) m.Stick(new[] { C(-.2000 + .0100 * k, .4170 + up, z), C(-.2000 + .0100 * k, .5860 + up, z) }, Even(2, .0012), WASHED, t => .92, 3); double tx = f == 0 ? -.0500 : .0500; Batten(m, C(tx, .0700 - .0120 * f, -.3480), C(tx, .0300, .0700), .0170, .0060, HONEYWOOD, 581 + f); m.Stick(new[] { C(tx, .4070 + up, z), C(tx, .0560, z) }, Even(2, .0018), WARPED, t => .9, 4);
            }
            // the bench with a runner, the basket of yarn
            Beam(m, C(0, .1480, .2600), C(.2000, .0110, .0580), HONEYWOOD, 585, 3); foreach (int s in new[] { -1, 1 }) Beam(m, C(s * .1620, .0690, .2600), C(.0110, .0690, .0440), HONEYWOOD, 587 + s); Beam(m, C(0, .0560, .2600), C(.1560, .0130, .0080), HONEYWOOD, 589); foreach (int s in new[] { -1, 1 }) Plate(m, 2, 4, (u, t) => C(s * .0880 * u, .1602, .2600 + (2 * t - 1) * .0595), (u, t) => .0014, (u, t, up) => t < .2 || t > .8 ? WASHED : LAGOON);
            if (wool) Woolbasket(m, -.3850, .3000, .92, 591); if (!shown) return;
            for (int k = 0; k < 8; k++) { double z = Weaving.RowZ(k, 0); int from = m.Count; Posed(m, C(0, Y(z) + .0060, z), C(0, Math.Cos(.284), Math.Sin(.284)), C(0, -Math.Sin(.284), Math.Cos(.284)), Loomstrip); var c = Evening.Lin(RUGS[0][k / 2 % 3]); for (int q = from * 3; q < m.Col.Count; q += 3) for (int i = 0; i < 3; i++) m.Col[q + i] *= c[i]; }
            Posed(m, C(0, Y(-.1000), -.1000), C(0, 1, 0), C(0, 0, 1), Loombeater); Posed(m, C(.1800, .4420, .1200), C(0, 1, 0), C(0, 0, 1), Loomshuttle); Posed(m, C(.4100, .0350, -.0400), C(0, 1, 0), C(0, 0, 1), q => Loomroll(q, 1));
        }
        // the beater with its reed, round the warp's height
        internal static void Loombeater(Sculpt m)
        {
            Beam(m, C(0, .0500, 0), C(.2520, .0110, .0120), HONEYWOOD, 601); Beam(m, C(0, -.0470, 0), C(.2520, .0100, .0110), HONEYWOOD, 602); foreach (int s in new[] { -1, 1 }) Beam(m, C(s * .2500, 0, 0), C(.0100, .0560, .0110), HONEYWOOD, 604 + s); for (int k = 0; k <= 44; k++) m.Stick(new[] { C(-.2200 + .0100 * k, -.0380, 0), C(-.2200 + .0100 * k, .0400, 0) }, Even(2, .0011), BURNISH, t => 1.2, 3);
        }
        internal static void Loomshuttle(Sculpt m)
        {
            Posed(m, C(0, 0, 0), C(1, 0, 0), C(0, 1, 0), q => Turn(q, new[,] { { 0, -.0740 }, { .0035, -.0680 }, { .0090, -.0480 }, { .0125, -.0220 }, { .0130, 0 }, { .0125, .0220 }, { .0090, .0480 }, { .0035, .0680 }, { 0, .0740 } }, 12, (k, w) => k < 2 || k > 6 ? Lit(BURNISH, 1.3) : HONEYWOOD, null, 1.15)); Beam(m, C(0, .0118, 0), C(.0300, .0016, .0090), DARKWOOD, 611, 1); Posed(m, C(0, .0140, 0), C(1, 0, 0), C(0, 1, 0), q => Turn(q, new[,] { { .0020, -.0260 }, { .0060, -.0200 }, { .0075, -.0070 }, { .0068, 0 }, { .0075, .0070 }, { .0060, .0200 }, { .0020, .0260 } }, 9, (k, w) => Lit(CARDED, k % 2 == 0 ? .8 : 1)));
        }
        // a row of the cloth, .019 deep: every other thread darker, like a weave; white: the view gives it its colour
        internal static void Loomstrip(Sculpt m)
        {
            const int N = 40; for (int k = 0; k < N; k++) for (int j = 0; j < 2; j++) { double x0 = -.2030 + .4060 * k / N, x1 = -.2030 + .4060 * (k + 1) / N, z0 = -.0095 + .0095 * j, z1 = z0 + .0095, high = (k + j) % 2 == 0 ? .0046 : .0036, v = (k + j) % 2 == 0 ? 1 : .80; foreach (int s in new[] { 1, -1 }) { int f = m.Count; foreach (var (x, z) in new[] { (x0, z0), (x1, z0), (x1, z1), (x0, z1) }) m.Corner(C(x, s * high, z), C(0, s, 0), C(v, v, v)); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); } }
            foreach (int s in new[] { -1, 1 }) Beam(m, C(s * .2030, 0, 0), C(.0030, .0050, .0088), C(.9, .9, .9), 615, 1); foreach (int s in new[] { -1, 1 }) { int f = m.Count; foreach (var (x, y) in new[] { (-.2030, -.0040), (.2030, -.0040), (.2030, .0040), (-.2030, .0040) }) m.Corner(C(x, y, s * .0095), C(0, 0, s), C(.8, .8, .8)); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }
        }
        // a rug rolled up, along z; which: its colours
        internal static void Loomroll(Sculpt m, int which)
        {
            const double R = .0330, L = .1700; var three = new double[3][]; for (int k = 0; k < 3; k++) three[k] = Evening.Lin(RUGS[which][k]); for (int band = 0; band < 6; band++) { int f = m.Count; const int A = 4; for (int k = 0; k <= A; k++) { double w = 2 * Math.PI * (band + (double)k / A) / 6 + .5, r = R * (.96 + .04 * (band + (double)k / A) / 6); foreach (int e in new[] { -1, 1 }) m.Corner(C(r * Math.Cos(w), r * Math.Sin(w), e * L), C(Math.Cos(w), Math.Sin(w), 0), three[band % 3]); } for (int k = 0; k < A; k++) { int a = f + k * 2; m.Face(a, a + 1, a + 3); m.Face(a, a + 3, a + 2); } }
            foreach (int e in new[] { -1, 1 }) { Posed(m, C(0, 0, e * (L - .0006)), C(0, 0, e), C(0, 1, 0), q => { double[] r = { R * .985, R * .80, R * .80, R * .60, R * .60, R * .40, R * .40, R * .20, R * .20, 0 }; var row = new double[r.Length, 2]; for (int k = 0; k < r.Length; k++) { row[k, 0] = r[k]; row[k, 1] = k * .00002; } Turn(q, row, 14, (k, w) => Lit(three[k / 2 % 3], .85)); }); Posed(m, C(0, 0, e * .0950), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { R * .95, -.0050 }, { R + .0016, -.0048 }, { R + .0024, 0 }, { R + .0016, .0048 }, { R * .95, .0050 } }, 16, (k, w) => WITHY)); }
            for (int k = 0; k < 17; k++) { double z = -L + .0100 + .0200 * k; m.Stick(new[] { C(R * .97 * Math.Cos(.5), R * .97 * Math.Sin(.5), z), C(R * 1.05 * Math.Cos(.15), R * 1.05 * Math.Sin(.15), z + .002), C(R * 1.12 * Math.Cos(-.25), R * 1.12 * Math.Sin(-.25), z) }, new[] { .0018, .0016, .0012 }, WASHED, t => 1, 3); }
        }

        // ---- the workbench: its top at y .22, the board on it up to .2475 (Handwork.BENCH); whoever works stands behind it, at -z
        internal static void BenchTrim(Sculpt m, bool shown)
        {
            for (int k = 0; k < 3; k++) Beam(m, C(0, .1980, -.0800 + .0800 * k), C(.3200, .0220, .0393), HONEYWOOD, 621 + k); foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) { Beam(m, C(s * .2700, .0880, e * .0880), C(.0210, .0880, .0190), HONEYWOOD, 625 + s + 3 * e); } foreach (int e in new[] { -1, 1 }) Beam(m, C(0, .1560, e * .0900), C(.2490, .0180, .0080), HONEYWOOD, 632 + e); foreach (int s in new[] { -1, 1 }) Beam(m, C(s * .2700, .0560, 0), C(.0120, .0140, .0700), HONEYWOOD, 635 + s); for (int k = 0; k < 3; k++) Beam(m, C(0, .0620, -.0560 + .0560 * k), C(.2560, .0060, .0265), PINEWOOD, 637 + k);
            // the pine board between two pegs, holes for more of them
            Beam(m, C(-.0200, .2340, .0160), C(.2480, .0135, .0310), Lit(PINEWOOD, 1.45), 641, 4, .12); foreach (double x in new[] { -.2780, .2380 }) { Beam(m, C(x, .2300, .0160), C(.0075, .0120, .0100), OAKEN, 643, 1); } for (int k = 0; k < 5; k++) Turn2(m, C(-.2600 + .1300 * k, .2203, -.0850), .0062, SOOTY);
            // the vise at the end: a jaw, a screw with its thread, a bar to turn it by
            Beam(m, C(.3480, .1840, 0), C(.0140, .0380, .0800), OAKEN, 645); { var at = new double[17][]; var r = new double[17]; for (int k = 0; k < 17; k++) { at[k] = C(.3560 + .0045 * k, .1760, 0); r[k] = k % 2 == 0 ? .0095 : .0070; } m.Stick(at, r, BURNISH, t => 1.05, 9); } m.Stick(new[] { C(.4260, .1760, 0), C(.4440, .1760, 0) }, Even(2, .0130), WROUGHT, t => 1.5, 10); m.Stick(new[] { C(.4350, .1250, -.0200), C(.4350, .2270, .0200) }, Even(2, .0045), WROUGHT, t => 1.5, 7); foreach (int s in new[] { -1, 1 }) Orb(m, C(.4350, .1760 + s * .0510, s * .0200), .0075, .0075, .0075, y => Lit(WROUGHT, 1.7), 8, 5);
            // on its far side: a square, two chisels, a mallet, a pot of glue, the birdhouse
            Beam(m, C(-.1150, .2215, .0880), C(.0600, .0012, .0095), TINNED, 651, 1); Beam(m, C(-.1690, .2260, .0880), C(.0070, .0055, .0320), OAKEN, 652, 1); for (int k = 0; k < 2; k++) { double z = .0700 + .0260 * k, x = -.0200 + .0120 * k; m.Stick(new[] { C(x, .2290, z), C(x + .0140, .2290, z), C(x + .0400, .2290, z), C(x + .0450, .2280, z) }, new[] { .0060, .0085, .0070, .0050 }, k == 0 ? LAGOON : BUTTERCUP, t => 1, 8); Beam(m, C(x + .0740, .2240, z), C(.0300, .0014, .0055 + .002 * k), BURNISH, 654 + k, 1); }
            m.Stick(new[] { C(.1200, .2270, .1000), C(.2000, .2350, .0840) }, new[] { .0062, .0070 }, HONEYWOOD, t => 1, 8); Posed(m, C(.2120, .2400, .0820), C(-.05, 1, 0), C(.2, 0, 1), q => Beam(q, C(0, 0, 0), C(.0165, .0190, .0300), OAKEN, 657, 2, .35)); Posed(m, C(.2850, .2200, .0850), C(0, 1, 0), null, q => { Turn(q, new[,] { { 0, .0005 }, { .0150, .0005 }, { .0185, .0100 }, { .0180, .0260 }, { .0195, .0300 }, { .0170, .0300 }, { .0155, .0240 }, { 0, .0235 } }, 14, (k, w) => k > 5 ? C(.62, .36, .10) : Lit(C(.440, .165, .070), 1)); q.Stick(new[] { C(.0040, .0240, 0), C(-.0140, .0700, .0060) }, new[] { .0040, .0030 }, PINEWOOD, t => 1, 6); });
            Posed(m, C(-.2720, .2200, .0860), C(0, 1, 0), C(.25, 0, 1), Birdhouse);
            // the saw on its apron, a crate of offcuts under it, curls of wood on the ground
            Posed(m, C(.0100, .1500, .1030), C(-1, 0, 0), C(0, 1, 0), q => { const int N = 30; Plate(q, N, 2, (s, t) => { double wide = .0520 - .0220 * s, tooth = (int)Math.Round(s * N) % 2 == 0 ? .0035 : 0; return C(0, .0400 + .1700 * s, .0140 - (wide - tooth) * t); }, (s, t) => .0011, (s, t, up) => Lit(TINNED, .95 + .2 * t)); Plate(q, 9, 3, (s, t) => { double w = -.6 + s * 4.6, r = .0130 + .0140 * t; return C(0, .0180 - 1.25 * r * Math.Cos(w), -.0080 + r * Math.Sin(w)); }, (s, t) => .0055, (s, t, up) => OAKEN); });
            for (int k = 0; k < 4; k++) Beam(m, C(-.1500 + .0420 * k + .006 * Sculpt.Dice(k, 9), .0820 + .0010 * k, -.0100 + .0300 * Sculpt.Dice(k, 8)), C(.0160, .0140, .0420 + .0140 * Sculpt.Dice(k, 7)), Lit(PINEWOOD, 1.2 + .3 * Sculpt.Dice(k, 6)), 661 + k); Staved(m, C(.1500, .0680, .0100), .0330, .0400, .0560, OAKEN, 667); for (int k = 0; k < 5; k++) { double w = k * 1.3; m.Stick(new[] { C(.1500 + .012 * Math.Cos(w), .0900, .0100 + .012 * Math.Sin(w)), C(.1500 + .030 * Math.Cos(w), .1420 - .006 * k, .0100 + .030 * Math.Sin(w)) }, Even(2, .0060), Lit(PINEWOOD, 1.1 + .1 * k), t => 1, 4); }
            for (int k = 0; k < 17; k++) { double w = k * 2.4, r = .0950 * Math.Sqrt((k + .5) / 17), x = .1400 + r * Math.Cos(w), z = .2050 + r * .85 * Math.Sin(w); Posed(m, C(x, .0140 + .0200 * (1 - r / .0950) + .006 * Sculpt.Dice(k, 4), z), C(Math.Cos(w * 1.7), .35 * Math.Sin(k * 1.9), Math.Sin(w * 1.7)), C(.1, 1, .1), Shavingcurl); }
            if (shown) Posed(m, C(.1200, .2475, .0160), C(0, 1, 0), C(0, 0, 1), Benchplane);
        }
        // a small dark hole in a board's face
        static void Turn2(Sculpt m, double[] o, double r, double[] c) { int mid = m.Corner(o, C(0, 1, 0), c); for (int k = 0; k < 8; k++) m.Corner(C(o[0] + r * Math.Cos(k * .7854), o[1], o[2] + r * Math.Sin(k * .7854)), C(0, 1, 0), c); for (int k = 0; k < 8; k++) m.Face(mid, mid + 1 + (k + 1) % 8, mid + 1 + k); }
        static void Birdhouse(Sculpt m)
        {
            Beam(m, C(0, .0300, 0), C(.0240, .0300, .0220), Lit(PINEWOOD, 1.35), 671, 2, .15); foreach (int e in new[] { -1, 1 }) { int f = m.Count; m.Corner(C(-.0240, .0600, e * .0215), C(0, 0, e), Lit(PINEWOOD, 1.35)); m.Corner(C(.0240, .0600, e * .0215), C(0, 0, e), Lit(PINEWOOD, 1.35)); m.Corner(C(0, .0830, e * .0215), C(0, 0, e), Lit(PINEWOOD, 1.35)); m.Face(f, f + 1, f + 2); } foreach (int s in new[] { -1, 1 }) Posed(m, C(s * .0165, .0740, 0), C(s * .69, .72, 0), C(0, 0, 1), q => Beam(q, C(0, 0, 0), C(.0235, .0028, .0300), LAGOON, 673 + s, 1));
            Posed(m, C(0, .0400, .0222), C(0, 0, 1), C(0, 1, 0), q => Turn2(q, C(0, .0006, 0), .0085, SOOTY)); m.Stick(new[] { C(0, .0240, .0210), C(0, .0240, .0380) }, Even(2, .0025), OAKEN, t => 1.2, 6);
        }
        // the plane, its sole at y 0, going along x
        internal static void Benchplane(Sculpt m)
        {
            Beam(m, C(0, .0190, 0), C(.0680, .0190, .0210), OAKEN, 681, 3, .22); Beam(m, C(.0040, .0383, 0), C(.0120, .0008, .0150), SOOTY, 682, 1); Posed(m, C(.0020, .0520, 0), C(-.55, 1, 0), C(0, 0, 1), q => { Beam(q, C(0, 0, 0), C(.0018, .0290, .0145), BURNISH, 683, 1); Beam(q, C(.0060, -.0060, 0), C(.0040, .0210, .0135), HONEYWOOD, 684, 1); });
            m.Stick(new[] { C(-.0400, .0340, 0), C(-.0360, .0500, 0), C(-.0400, .0680, 0), C(-.0520, .0840, 0) }, new[] { .0110, .0085, .0088, .0070 }, DARKWOOD, t => 1.3, 9); Posed(m, C(.0470, .0370, 0), C(0, 1, 0), null, q => Turn(q, new[,] { { .0085, 0 }, { .0060, .0080 }, { .0110, .0180 }, { .0125, .0260 }, { .0090, .0340 }, { 0, .0360 } }, 12, (k, w) => Lit(DARKWOOD, 1.3)));
        }
        // a shaving: a ribbon of pine rolled up, its axis along z
        internal static void Shavingcurl(Sculpt m)
        {
            const int N = 17; foreach (int s in new[] { 1, -1 }) { int from = m.Count; for (int k = 0; k <= N; k++) { double t = (double)k / N, w = t * 9.2, r = .0310 - .0180 * t; double[] n = C(s * Math.Cos(w), s * Math.Sin(w), 0), c = Lit(SHAVED, (s > 0 ? 1.12 : .82) * (.92 + .16 * (k % 3) / 2.0)); foreach (int e in new[] { -1, 1 }) m.Corner(C(r * Math.Cos(w), r * Math.Sin(w), e * .0070 + .0060 * (t - .5)), n, c); } for (int k = 0; k < N; k++) { int a = from + k * 2; m.Face(a, a + 1, a + 3); m.Face(a, a + 3, a + 2); } }
        }
    }
}
