// Step U1188 (Core/HouseLife): the cat of the house, asleep in a ring on the stove or on the rug, its nose on its paws and its tail round them. The head is a model of its own, twice: with shut eyes, and awake,
// for when somebody strokes it. White, so that it takes the coat it is given (Cats.COL); as large as the cats outside.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // where the head turns on the ring, and how it lies there: to the side and down
        public static readonly double[] CATNAPE = { -.0215, .0370, .0475 }; public const double CATLAID = -2.36, CATDOWN = .40;
        static double[] Curlspot(double deg, double r, double y, double w) { double a = deg * Math.PI / 180; return new[] { r * Math.Cos(a), y, r * Math.Sin(a), w }; }
        static Sinew[] CatRing() => Sinews(Curlspot(-112, .0440, .0340, .0350), Curlspot(-78, .0480, .0390, .0400), Curlspot(-40, .0500, .0385, .0390), Curlspot(0, .0510, .0370, .0375), Curlspot(38, .0500, .0365, .0365), Curlspot(72, .0490, .0365, .0345), Curlspot(100, .0500, .0365, .0300), Curlspot(113, .0525, .0368, .0265));
        static Sinew[] CatBrush() { var at = new double[9][]; for (int k = 0; k < 9; k++) { double t = k / 8.0; at[k] = Curlspot(-118 - 118 * t, .0560 + .0300 * Math.Sin(Math.Min(1, t * 1.5) * Math.PI / 2), .0130 + .0130 * (1 - t) * (1 - t), .0135 - .0045 * t); } return Sinews(at); }

        static void CurledCat(Sculpt m)
        {
            Sinew[] ring = CatRing(), tail = CatBrush(), thigh = Sinews(Curlspot(-92, .0600, .0380, .0300), Curlspot(-62, .0660, .0270, .0250), Curlspot(-84, .0820, .0130, .0125)), arm = Sinews(Curlspot(82, .0560, .0260, .0200), Curlspot(118, .0500, .0130, .0135), Curlspot(152, .0400, .0110, .0115), Curlspot(178, .0330, .0108, .0112)), foot = Sinews(Curlspot(-108, .0500, .0120, .0130), Curlspot(-142, .0420, .0106, .0112), Curlspot(-160, .0390, .0106, .0116));
            double Body(double x, double y, double z) { double d = Far(ring, x, y, z, .020); d = Melted(d, Far(thigh, x, y, z, .012), .012); d = Melted(d, Math.Min(Far(arm, x, y, z, .006), Far(foot, x, y, z, .006)), .006); d = Math.Min(d, Far(tail, x, y, z, .004)); return Math.Max(d, -y); }
            double[] dim = C(.50, .44, .40), pale = C(1, 1, 1), coat = C(.90, .87, .84);
            double[] Fur(double[] p, double[] n)
            {
                if (Far(tail, p[0], p[1], p[2], .004) < .0016) { double a = Math.Atan2(p[2], p[0]) * 180 / Math.PI; a = (-118 - a + 720) % 360; return Mix(coat, dim, a > 106 ? .85 : Ease(.1, .8, Math.Sin(a * .24))); }
                if (Math.Min(Far(arm, p[0], p[1], p[2], .006), Far(foot, p[0], p[1], p[2], .006)) < .0022 && p[1] < .030) return Mix(pale, coat, Ease(.014, .030, p[1]));
                double w = Math.Atan2(p[2], p[0]), out1 = Math.Sqrt(p[0] * p[0] + p[2] * p[2]); double band = Ease(-.1, .8, Math.Sin(w * 8.6 + .8 * Math.Sin(p[1] * 70) + .6)) * Ease(.016, .034, p[1]) * Ease(.026, .046, out1), spine = Ease(.0075, .0030, Math.Abs(out1 - .0640)) * Ease(.45, .8, n[1]); return Mix(Mix(coat, pale, Ease(.034, .018, out1)), dim, Math.Max(band, spine));
            }
            Flesh(m, Body, C(-.105, -.006, -.105), C(.105, .088, .105), .0088, Fur, (p, n) => Open(Body, p, n, .016, .66));
            for (int k = 0; k < m.Count; k++) if (m.Pos[k * 3 + 1] < .0010) m.Pos[k * 3 + 1] = 0;
            foreach (double at in new[] { 184, -164.0 }) for (int t = -1; t <= 1; t += 2) { var a = Curlspot(at + t * 5.5, at > 0 ? .0280 : .0350, .0150, 0); m.Stick(new[] { C(a[0], .0185, a[2]), C(a[0] * 1.06 + .0012, .0120, a[2] * 1.06) }, Even(2, .0008), C(.55, .48, .44), t2 => 1, 3); }
        }

        // the head with a stump of its neck, about the place where it turns; the same as that of the cat outside (Cat)
        static Func<double, double, double, double> CatMug()
        {
            Sinew neck = new Sinew(0, -.0060, -.0050, .0240, 0, .0180, .0160, .0320), skull = new Sinew(0, .0370, .0080, .0385, 0, .0350, .0290, .0400), cheek = new Sinew(.0190, .0200, .0240, .0270, .0170, .0180, .0380, .0220), bridge = new Sinew(0, .0330, .0460, .0220, 0, .0215, .0660, .0100), pad = new Sinew(.0070, .0130, .0610, .0118, .0085, .0130, .0635, .0112), chin = new Sinew(0, .0045, .0560, .0088, 0, .0045, .0585, .0080), brow = new Sinew(.0170, .0530, .0460, .0110, .0300, .0500, .0360, .0100);
            return (x, y, z) => { x = Math.Abs(x); double h = Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .020), bridge.Far(x, y, z), .014); h = Melted(h, brow.Far(x, y, z), .012); h = Melted(h, Math.Min(pad.Far(x, y, z), chin.Far(x, y, z)), .006); return Melted(h, neck.Far(x, y, z), .014); };
        }
        static void CatNod(Sculpt m, bool awake)
        {
            double[] dim = C(.50, .44, .40), pale = C(1, 1, 1), coat = C(.90, .87, .84); var field = CatMug();
            double[] Fur(double[] p, double[] n)
            {
                double x = Math.Abs(p[0]), front = p[2] - .10 * (p[1] - .020); var c = Mix(coat, pale, Math.Max(Ease(.046, .054, front) * Ease(.037, .027, p[1]), Ease(.2, .7, -n[1])));
                double brows = Ease(.046, .052, p[1]) * Ease(.0, .5, Math.Cos(x * 380)), sides = Ease(.024, .030, x) * Ease(.038, .030, p[2]) * .75 * Ease(-.5, 1, Math.Sin((p[1] + .100 + .45 * (p[2] + .040)) * 210 + .8)) * Ease(.008, .014, p[1]); return Mix(c, dim, Math.Max(brows, sides) * Ease(.066, .056, front));
            }
            Flesh(m, field, C(-.062, -.036, -.036), C(.062, .096, .090), .0072, Fur, (p, n) => Open(field, p, n, .012, .82));
            if (awake) Peepers(m, field, C(.0150, .0370, .0300), C(.34, .06, 1), .0096, C(.60, .80, .20), .42, C(.20, .17, .16));
            else foreach (int s in new[] { -1, 1 })      // shut: a line that hangs, with the lashes' corner drawn out
            {
                var lid = new double[6][]; for (int k = 0; k < 6; k++) { double t = k / 5.0; lid[k] = Skin(field, C((.0085 + .0180 * t) * s, .0370 - .0052 * Math.Sin(Math.PI * t) + .0016 * t, .0300), C(.34 * s, .02, 1)); } m.Stick(lid, new[] { .0005, .0011, .0014, .0014, .0011, .0006 }, C(.17, .14, .13), t => 1, 5);
            }
            var nose = Skin(field, C(0, .0200, .0500), C(0, 0, 1)); Ball(m, 0, nose[1] - .0004, nose[2] - .0008, .0052, .0036, .0030, C(.80, .33, .32)); Ears(m, C(.0265, awake ? .063 : .060, .018), awake ? C(.36, 1, -.06) : C(.46, 1, -.12), C(.20, 0, 1), .044, .0205, coat, C(.86, .52, .47));
            foreach (int s in new[] { -1, 1 })
            {
                var lip = new double[5][]; for (int k = 0; k < 5; k++) lip[k] = Skin(field, C(.0040 * k * s, .0125 - .0012 * k, .0500), C(s * .16 * k, k == 0 ? .28 : -.32 + .05 * k, 1)); m.Stick(lip, Even(5, .0009), C(.40, .25, .23), t => 1, 4);
                for (int k = 0; k < 3; k++) { double y = .0165 - .0045 * k; m.Stick(new[] { C(.013 * s, y, .0730), C(.034 * s, y + .003 - .003 * k, .0760), C(.052 * s, y + .004 - .006 * k, .0700) }, new[] { .0007, .0006, .0003 }, pale, t => 1, 3); }
            }
        }
        // the three together, for the eye only: the ring with its head laid on it
        static void SleepingCat(Sculpt m) { CurledCat(m); double c = Math.Cos(CATLAID), s = Math.Sin(CATLAID); Posed(m, CATNAPE, C(s * Math.Sin(CATDOWN), Math.Cos(CATDOWN), c * Math.Sin(CATDOWN)), C(s * Math.Cos(CATDOWN), -Math.Sin(CATDOWN), c * Math.Cos(CATDOWN)), q => CatNod(q, false)); }
    }
}
