// Step U1238: the flowers of the player's own bed (Core/Ownbed): eight kinds, each in four ages: two leaves over the earth, a tuft, stalks with buds, in bloom. One model is what stands in one of the bed's nine plots. The same
// heads make the nosegay that is cut there. Corollas and leaves are those of the village's beds and shrubs (Core/Flowerbeds, Core/Shrubs).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        sealed class Obkind { public int Heads, Leaves; public double High, Spread, Leaf, Rise; public double[] Petal, Green; }      // Rise: how steeply its leaves stand
        static Obkind[] Obkinds() => new[]
        {
            new Obkind { Heads = 4, High = .125, Spread = .044, Leaves = 58, Leaf = .044, Rise = .5, Petal = C(.860, .090, .180), Green = C(.060, .270, .055) },       // a rose
            new Obkind { Heads = 4, High = .135, Spread = .036, Leaves = 15, Leaf = .108, Rise = 2.6, Petal = C(1, .740, .050), Green = C(.150, .400, .150) },           // a tulip
            new Obkind { Heads = 6, High = .110, Spread = .050, Leaves = 60, Leaf = .034, Rise = .8, Petal = C(1, 1, .970), Green = C(.140, .410, .070) },              // a daisy
            new Obkind { Heads = 4, High = .150, Spread = .046, Leaves = 46, Leaf = .044, Rise = .9, Petal = C(.930, .110, .035), Green = C(.190, .430, .130) },        // a poppy
            new Obkind { Heads = 6, High = .135, Spread = .050, Leaves = 54, Leaf = .046, Rise = 1.9, Petal = C(.095, .230, .850), Green = C(.210, .420, .210) },       // a cornflower
            new Obkind { Heads = 8, High = .090, Spread = .046, Leaves = 60, Leaf = .046, Rise = 2.4, Petal = C(.400, .180, .740), Green = C(.240, .430, .210) },       // lavender
            new Obkind { Heads = 5, High = .085, Spread = .050, Leaves = 64, Leaf = .036, Rise = .7, Petal = C(1, .360, .015), Green = C(.085, .330, .060) },           // a marigold
            new Obkind { Heads = 2, High = .245, Spread = .030, Leaves = 26, Leaf = .070, Rise = .9, Petal = C(1, .700, .020), Green = C(.130, .390, .060) },           // a sunflower
        };

        // one flower that looks along d; size 1: as in the bed
        static void Obhead(Sculpt m, int sort, double[] at, double[] d, double size, int k)
        {
            var c = Obkinds()[sort].Petal; double tone = .92 + .14 * Sculpt.Dice(k, 7411 + sort); c = Lit(c, tone);
            void Heart(double r, double h, double[] own) => Posed(m, at, d, null, q => Turn(q, new[,] { { r, 0 }, { r * .96, h * .55 }, { r * .55, h * .95 }, { 0, h } }, 10, (row, w) => Lit(own, row == 0 ? .70 : .88 + .30 * Sculpt.Dice(Math.Round(w * 10 / 6.2832) + row * 11, k))));
            if (sort == 0) { Shrubs.Bloom(m, Plus(at, d, -.002 * size), d, .0400 * size, 7, Lit(c, .94), Lit(c, .55), .18, k * .7 + .4); Shrubs.Bloom(m, Plus(at, d, .002 * size), d, .0345 * size, 6, Lit(c, 1.06), Lit(c, .55), .48, k * .7 + .9); Bedrose(m, Plus(at, d, .004 * size), d, .0265 * size, Lit(c, 1.12), k); }
            else if (sort == 1) Tulipcup(m, Plus(at, d, -.004), d, .0225 * size, c, k * 1.1);
            else if (sort == 2) { Shrubs.Bloom(m, at, d, .0275 * size, 11, c, C(.900, .860, .620), .10, k * 1.3); Heart(.0088 * size, .0080 * size, C(1, .660, .030)); }
            else if (sort == 3) { Shrubs.Bloom(m, at, d, .0340 * size, 4, c, C(.060, .020, .030), .45, k * 1.1); Shrubs.Bloom(m, Plus(at, d, .003), d, .0290 * size, 4, Lit(c, 1.06), C(.060, .020, .030), .75, k * 1.1 + .785); Heart(.0070 * size, .0120 * size, C(.100, .130, .060)); }
            else if (sort == 4) { Shrubs.Bloom(m, at, d, .0265 * size, 9, c, C(.100, .060, .480), .35, k * 1.3); Shrubs.Bloom(m, Plus(at, d, .004 * size), d, .0165 * size, 7, C(.260, .200, .820), C(.200, .050, .420), .85, k * .8); }
            else if (sort == 5) { var foot = Plus(at, d, -.012); Posed(m, foot, d, null, q => { Turn(q, new[,] { { .0040, 0 }, { .0098, .0100 }, { .0090, .0340 }, { .0062, .0560 }, { 0, .0720 } }, 6, (r, w) => Lit(c, .62 + .10 * r)); for (int n = 0; n < 15; n++) { double y = .0060 + .0042 * n, r = .0094 * (1 - .030 * n), a = n * 2.39996; Shrubs.Bloom(q, C(r * Math.Cos(a) * .8, y, r * Math.Sin(a) * .8), Sculpt.Unit(C(Math.Cos(a), .55, Math.Sin(a))), .0098 * (1 - .02 * n), 3, Lit(c, .88 + .36 * (n % 3) / 2.0), Lit(c, .5), .50, a); } }); }
            else if (sort == 6) { Shrubs.Bloom(m, at, d, .0285 * size, 13, c, Lit(c, .55), .14, k * .9); Shrubs.Bloom(m, Plus(at, d, .004 * size), d, .0235 * size, 11, C(1, .520, .030), Lit(c, .60), .42, k * .9 + .35); Shrubs.Bloom(m, Plus(at, d, .008 * size), d, .0170 * size, 9, C(1, .640, .060), Lit(c, .65), .85, k); }
            else { Shrubs.Bloom(m, at, d, .0560 * size, 15, c, C(.420, .190, .020), .10, k * .7); Shrubs.Bloom(m, Plus(at, d, .004 * size), d, .0480 * size, 13, Lit(c, 1.08), C(.420, .190, .020), .26, k * .7 + .2); Heart(.0240 * size, .0120 * size, C(.160, .070, .022)); }
        }
        // a bud: green, its tip in the flower's colour
        static void Obbud(Sculpt m, int sort, double[] at, double[] d)
        {
            var k = Obkinds()[sort]; double r = sort == 7 ? .0190 : sort == 5 ? .0052 : .0088, h = sort == 5 ? .0480 : r * 2.5; Posed(m, Plus(at, d, -.004), d, null, q => Turn(q, new[,] { { r * .45, 0 }, { r, h * .34 }, { r * .82, h * .66 }, { r * .30, h * .94 }, { 0, h } }, 8, (row, w) => row < 2 ? Lit(k.Green, row == 0 ? .9 : 1.15) : Lit(k.Petal, row == 2 ? .72 : 1)));
        }

        // what stands in one plot: 0, 0, 0 is the earth in its middle; stage 0…3
        internal static void Obplant(Sculpt m, int sort, int stage)
        {
            var f = Obkinds()[sort]; int seed = 7400 + 20 * sort;
            if (stage == 0)
            {
                for (int k = 0; k < 6; k++) { double a = k * 2.39996, r = .020 + .034 * Sculpt.Dice(k, seed), x = r * Math.Cos(a), z = r * Math.Sin(a), high = .012 + .010 * Sculpt.Dice(k, seed + 1), w = k * 1.9; m.Stick(new[] { C(x, -.006, z), C(x, high, z) }, new[] { .0022, .0018 }, C(.300, .560, .140), t => 1, 4); foreach (int s in new[] { -1, 1 }) Crowns.Blade(m, C(x, high - .001, z), Sculpt.Unit(C(s * Math.Cos(w), .55, s * Math.Sin(w))), C(0, 1, 0), .0190 + .006 * Sculpt.Dice(k, seed + 2), C(.260, .560, .110), 1.05); }
                return;
            }
            double grown = stage == 1 ? .62 : 1; int leaves = stage == 1 ? f.Leaves * 2 / 3 : f.Leaves;
            for (int k = 0; k < leaves; k++)
            {
                double a = k * 2.39996, far = f.Spread * (stage == 1 ? .55 : 1) * Math.Sqrt((k + .5) / leaves), x = far * Math.Cos(a), z = far * Math.Sin(a), y = sort == 0 || sort == 7 ? f.High * .62 * grown * Sculpt.Dice(k, seed + 3) * (1 - .6 * far / f.Spread) : 0, turn = a + .9 * (Sculpt.Dice(k, seed + 4) - .5);
                Crowns.Blade(m, C(x * (y > .01 ? .7 : 1), y - .002, z * (y > .01 ? .7 : 1)), Sculpt.Unit(C(Math.Cos(turn), f.Rise * (.75 + .5 * Sculpt.Dice(k, seed + 5)), Math.Sin(turn))), Sculpt.Unit(C(-.25 * Math.Cos(turn), 1, -.25 * Math.Sin(turn))), f.Leaf * (stage == 1 ? .84 : 1) * (.80 + .40 * Sculpt.Dice(k, seed + 6)), Mix(f.Green, C(.300, .560, .110), .5 * Sculpt.Dice(k, seed + 7)), .80 + .34 * Sculpt.Dice(k, seed + 8));
            }
            if (stage == 1) return;
            for (int k = 0; k < f.Heads; k++)
            {
                double a = k * (f.Heads < 5 ? 2 * Math.PI / f.Heads : 2.39996) + .5 * sort, far = f.Heads == 2 ? .022 : k == 0 && f.Heads > 4 ? 0 : f.Spread * (.62 + .30 * Sculpt.Dice(k, seed + 9)), x = far * Math.Cos(a), z = far * Math.Sin(a), high = f.High * (k == 0 ? 1.08 : .84 + .22 * Sculpt.Dice(k, seed + 10)) * (stage == 2 ? .86 : 1) * (sort == 7 && k > 0 ? .74 : 1), lean = .10 + .16 * Sculpt.Dice(k, seed + 11); if (k == 0 && f.Heads > 4) lean = .04;
                var top = C(x + high * lean * Math.Cos(a), high, z + high * lean * Math.Sin(a)); double thick = sort == 7 ? .0058 : sort == 5 ? .0022 : .0034; m.Stick(new[] { C(x, -.008, z), C(x + high * lean * .35 * Math.Cos(a), high * .55, z + high * lean * .35 * Math.Sin(a)), top }, new[] { thick * 1.15, thick, thick * .9 }, Lit(f.Green, 1.25), t => .85 + .25 * t, 5);
                double tilt = sort == 7 ? 1.25 : sort == 1 || sort == 5 ? lean : .30 + .45 * Sculpt.Dice(k, seed + 12); if (k == 0 && f.Heads > 4) tilt = .12; double way = sort == 7 ? .25 * (k == 0 ? 1 : -1) + Math.PI / 2 : a; var d = Sculpt.Unit(C(tilt * Math.Cos(way), 1, tilt * Math.Sin(way))); if (stage == 2) Obbud(m, sort, top, d); else Obhead(m, sort, top, d, sort == 7 && k > 0 ? .80 : 1, k);
            }
        }
        // the bed they stand in: the same frame as the village's other beds, and bare earth with furrows
        internal static void Obbed(Sculpt m, bool wet) { Boardframe(m, BEDHALF, BEDHALF, BEDTOP, 7391); int from = m.Count; Earthbed(m, BEDHALF - .028, BEDHALF - .028, .078, .030, 7393); for (int k = from; k < m.Count; k++) for (int q = 0; q < 3; q++) m.Col[k * 3 + q] *= wet ? q == 0 ? .62 : .66 : q == 0 ? 2.3 : q == 1 ? 2.15 : 1.9; }
        // a crook of iron to hang a lantern from: its foot at 0, 0, 0, the end of the hook at .066, .300
        static void Obhook(Sculpt m) { m.Stick(new[] { C(0, -.020, 0), C(0, .160, 0), C(0, .290, 0), C(.008, .330, 0), C(.032, .346, 0), C(.056, .334, 0), C(.066, .306, 0), C(.070, .296, 0) }, new[] { .0062, .0056, .0050, .0048, .0046, .0044, .0042, .0036 }, WROUGHT, t => 1, 8); Turn(m, new[,] { { .0100, .150 }, { .0125, .156 }, { .0100, .162 } }, 10, (k, w) => Lit(WROUGHT, 1.3)); }
        public static double Obearth(double x, double z) { double u = Math.Max(Math.Abs(x), Math.Abs(z)) / (BEDHALF - .028); return .078 + .030 * (1 - u * u); }

        // a nosegay of the kinds that were cut, in a vase: o the middle of its mouth, rx, rz how far it reaches, high how high it is
        internal static void Obposy(Sculpt m, double[] o, double rx, double rz, double high, string kinds, int seed)
        {
            double[] On(double[] d, double k) => C(o[0] + d[0] * rx * k, o[1] + d[1] * high * k, o[2] + d[2] * rz * k); double[] Way(double y, double a) { double s = Math.Sqrt(Math.Max(0, 1 - y * y)); return C(s * Math.Cos(a), y, s * Math.Sin(a)); }
            for (int k = 0; k < 52; k++) { double a = k * 2.39996, y = k % 9 == 0 ? .05 : 1 - .95 * (k + .5) / 52; var d = Way(y, a); Crowns.Blade(m, On(d, .58 + .20 * Sculpt.Dice(k, seed + 1)), Sculpt.Unit(C(d[0] + .6 * Math.Cos(a + 1.5), .30 + .4 * Sculpt.Dice(k, seed), d[2] + .6 * Math.Sin(a + 1.5))), Sculpt.Unit(C(d[0], d[1] + .3, d[2])), .036 + .020 * Sculpt.Dice(k, seed + 2), Mix(BOXLEAF, C(.260, .520, .090), Sculpt.Dice(k, seed + 3)), .74 + .30 * d[1] + .18 * Sculpt.Dice(k, seed + 4)); }
            var all = new List<int>(); foreach (char q in kinds) if (q >= '0' && q < '8') all.Add(q - '0'); if (all.Count == 0) return; all.Sort((a, b) => (b == 7 ? 2 : b == 5 ? 1 : 0).CompareTo(a == 7 ? 2 : a == 5 ? 1 : 0)); int count = Math.Max(9, all.Count);
            for (int k = 0; k < count; k++) { int sort = all[k % all.Count]; double y = k == 0 ? .96 : .86 - .62 * k / count; var d = Way(y, k * 2.39996 + seed); double far = sort == 5 ? .86 : 1.0; Obhead(m, sort, On(d, far), Sculpt.Unit(C(d[0], d[1] + .35, d[2])), sort == 7 ? .62 : sort == 5 ? .95 : .90, k); }
        }
    }
}
