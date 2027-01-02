// Step U1267: a jar of the player's jam (Core/Jamming) as a treat. It goes to a household the way the own loaf does (Core/Treatloaf): the jar stands open on the tea table, a heap of small pancakes beside it, and both grow less. Here: how it is
// called, the heap, one pancake in the hand, the jam in the jar; the glass round it is drawn by Runtime/Treats.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Treatloaf
    {
        public const string JAM = "jam:"; public int Jam = -1; public bool Sweet => Jam >= 0;      // which jam it is; −1: a loaf
        public static readonly string[] SWEETS = { "Оладьи с калиновым вареньем", "Оладьи с облепиховым вареньем", "Оладьи с барбарисовым вареньем", "Оладьи с голубичным вареньем" };
        public static string OfJam(int kind, long now) => kind < 0 || kind >= Jamming.KINDS ? null : JAM + kind + "@" + now.ToString(System.Globalization.CultureInfo.InvariantCulture);
        public string Title => Golden ? HONEYED[Honey] : Sweet ? SWEETS[Jam] : Bread.Name;
        // so many of them, in words
        public string Bits(int n) => Golden ? Cakes(n) : !Sweet ? Left(n) : n + " " + (n == 1 ? "оладья" : n < 5 ? "оладьи" : "оладий");
        static readonly string[] SPREAD = { "Какая ягода! К нему мы оладий напечём", "Сладкое, с лета на весь год! Спасибо", "Вот это подарок! Самовар уже кипит", "Пальчики оближешь! Садитесь с нами" };
        public static string Thanks(int which) => SPREAD[Math.Abs(which) % SPREAD.Length];
    }

    public static partial class Herds
    {
        public const double JTJARU = .0490, JTJARW = -.0100, JTGLASS = .50; const double JTU = -.0300, JTW = .0040, JTR = .0225, JTH = .0088;      // from the middle of the place: the jar, its size against those on the cooking table; the plate; a pancake
        // where each of them lies on the plate: to the right, in front, how high, leaning to the right and to the front; the last ones lie on top and go first
        static double[][] Jtheap() => new[] { new[] { -.0195, -.0150, 0, .05, .04 }, new[] { .0185, -.0165, .0004, -.06, .03 }, new[] { .0190, .0170, 0, -.05, -.05 }, new[] { -.0180, .0180, .0008, .06, -.04 }, new[] { -.0120, -.0020, .0086, .10, -.06 }, new[] { .0125, -.0070, .0094, -.12, .05 }, new[] { .0030, .0130, .0100, .03, -.14 }, new[] { .0005, .0010, .0190, .05, .07 } };

        // a small pancake: golden on both sides with darker rings, pale round its edge, never quite round; jam: a spoonful on top of it
        static void Jtcake(Sculpt m, double[] at, double yaw, double leanX, double leanZ, int seed, double[] jam)
        {
            int first = m.Count; double wob = 6.28 * Sculpt.Dice(seed, 911), oval = .05 * Sculpt.Dice(seed, 912); double[] gold = C(.640, .270, .050), light = C(.830, .470, .140), edge = C(.900, .660, .320);
            double Spots(double x, double z) => .5 + .25 * Math.Sin(x * 410 + seed) * Math.Sin(z * 380 + seed * 2.1) + .25 * Math.Sin(x * 190 - z * 240 + seed * 3.7);
            Ornaments.Put(m, q =>
            {
                int n = q.Count; Turn(q, new[,] { { 0, 0 }, { JTR * .84, 0 }, { JTR * .97, JTH * .24 }, { JTR, JTH * .48 }, { JTR * .97, JTH * .74 }, { JTR * .86, JTH * .95 }, { JTR * .70, JTH }, { JTR * .50, JTH * .96 }, { JTR * .26, JTH * .97 }, { 0, JTH } }, 30, (k, w) => { double r = k > 5 ? JTR * (k == 6 ? .70 : k == 7 ? .50 : k == 8 ? .26 : 0) : JTR; return k is > 1 and < 5 ? Lit(edge, k == 3 ? 1.04 : .92) : k < 2 ? Lit(gold, .8) : Mix(k == 5 ? gold : light, gold, (k == 5 ? .2 : .35) + .55 * Spots(r * Math.Sin(w), r * Math.Cos(w))); });
                if (jam != null) Jtdollop(q, jam, seed);
                for (int k = n; k < q.Count; k++) { double a = Math.Atan2(q.Pos[k * 3], q.Pos[k * 3 + 2]), g = 1 + oval * Math.Sin(2 * a + wob) + .018 * Math.Sin(5 * a + wob * 2); q.Pos[k * 3] *= g; q.Pos[k * 3 + 2] *= g; }
            }, at, 1, yaw);
            for (int k = first; k < m.Count; k++) { double x = m.Pos[k * 3] - at[0], z = m.Pos[k * 3 + 2] - at[2], nx = m.Nor[k * 3], ny = m.Nor[k * 3 + 1], nz = m.Nor[k * 3 + 2]; m.Pos[k * 3 + 1] += leanX * x + leanZ * z; nx -= leanX * ny; nz -= leanZ * ny; double l = Math.Sqrt(nx * nx + ny * ny + nz * nz); m.Nor[k * 3] = nx / l; m.Nor[k * 3 + 1] = ny / l; m.Nor[k * 3 + 2] = nz / l; }
        }
        // the jam on it runs over the edge at one side, whole berries in it, the light in it
        static void Jtdollop(Sculpt m, double[] jam, int seed)
        {
            double a = 6.28 * Sculpt.Dice(seed, 921), s = Math.Sin(a), c = Math.Cos(a); Orb(m, C(0, JTH, 0), .0128, .0036, .0122, y => Lit(jam, .85 + .35 * y), 18, 7); Orb(m, C(.0105 * s, JTH * 1.02, .0105 * c), .0068, .0026, .0066, y => Lit(jam, .85 + .35 * y), 14, 6); Orb(m, C(.0168 * s, JTH * .97, .0168 * c), .0050, .0022, .0050, y => Lit(jam, .82 + .35 * y), 12, 6); Orb(m, C((JTR - .0016) * s, JTH * .62, (JTR - .0016) * c), .0034, .0050, .0034, y => Lit(jam, .80 + .35 * y), 10, 7);
            for (int k = 0; k < 4; k++) { double b = a + 1.1 + k * 1.5, r = k == 3 ? .0012 : .0062; Orb(m, C(r * Math.Sin(b), JTH + .0030, r * Math.Cos(b)), .0027, .0024, .0027, y => Lit(jam, 1.15 + .5 * Math.Max(0, y)), 9, 6); } Orb(m, C(-.0052, JTH + .0031, .0048), .0017, .0006, .0011, y => C(.93, .74, .68), 8, 4);
        }
        // what stands on the table with so many of them gone: the plate with the heap, the jam in the jar with its spoon
        public static void Jtplate(Sculpt m, int kind, int gone)
        {
            double[] jam = Jamming.Of(kind, .55), china = C(.90, .87, .80), blue = C(.070, .330, .380);
            Ornaments.Put(m, q => Turn(q, new[,] { { 0, -.0022 }, { .0330, -.0022 }, { .0360, -.0006 }, { .0500, .0040 }, { .0540, .0062 }, { .0545, .0072 }, { .0532, .0078 }, { .0500, .0060 }, { .0480, .0051 }, { .0370, .0016 }, { 0, .0012 } }, 40, (k, w) => k is > 3 and < 8 ? blue : Lit(china, k < 4 ? .86 : 1)), C(JTU, 0, JTW), 1);
            var heap = Jtheap(); for (int k = 0; k < Treatloaf.PIECES - gone && k < heap.Length; k++) { var h = heap[k]; Jtcake(m, C(JTU + h[0], .0014 + h[2], JTW + h[1]), k * 1.9, h[3], h[4], 17 + k, k == 7 || k == 5 || gone > 0 && k == Treatloaf.PIECES - gone - 1 ? jam : null); }
            for (int k = 0; k < 3 * gone; k++) { double a = k * 2.399963, r = .034 * Math.Sqrt(Sculpt.Dice(k, 931)), s = .0008 + .0010 * Sculpt.Dice(k, 932); Orb(m, C(JTU + r * Math.Sin(a), .0016 + s * .4, JTW + r * Math.Cos(a)), s, s * .8, s, y => k % 4 == 0 ? jam : C(.800, .480, .160), 6, 4); } if (gone > 2) Orb(m, C(JTU + .012, .0014, JTW - .010), .0080, .0007, .0055, y => Lit(jam, 1.1), 14, 4);
            double full = .0360 * (1 - .085 * gone); Ornaments.Put(m, q => Turn(q, new[,] { { 0, 0 }, { .0190, 0 }, { .0212, .0020 }, { .0213, full * .55 }, { .0212, full - .0004 }, { .0190, full }, { .0110, full - .0006 }, { 0, full - .0008 } }, 26, (k, w) => Lit(jam, k < 2 ? .6 : k > 4 ? 1.35 : .85 + .55 * Math.Pow(Math.Max(0, Math.Cos(w - .7)), 3))), C(JTJARU, .0016, JTJARW), 1);
            m.Stick(new[] { C(JTJARU - .0050, .0110, JTJARW + .0020), C(JTJARU + .0120, .0520, JTJARW - .0050), C(JTJARU + .0190, .0700, JTJARW - .0080), C(JTJARU + .0215, .0760, JTJARW - .0090) }, new[] { .0014, .0013, .0019, .0012 }, C(.70, .72, .74), t => .85 + .3 * t, 7);
        }
        // one of them in the hands
        public static void Jtpiece(Sculpt m, int kind) => Jtcake(m, C(0, -.0050, 0), 2.1, 0, 0, 24, Jamming.Of(kind, .55));
    }
}
