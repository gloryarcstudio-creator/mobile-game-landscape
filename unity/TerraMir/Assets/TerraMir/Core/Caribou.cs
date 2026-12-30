// Step U1168: the reindeer in one skin (Core/Flesh): the legs come out of the shoulders and the hams, the neck out of the breast with its pale mane, the broad muzzle has lips and nostrils. The joints and the antlers stay as
// Core/Reindeer has them.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        internal static Func<double, double, double, double> ReindeerField()
        {
            var trunk = Along(new[,] { { -.184, .376, .018, .022, .028 }, { -.166, .374, .053, .054, .060 }, { -.122, .368, .072, .066, .070 }, { -.050, .360, .080, .066, .082 }, { .030, .358, .082, .070, .090 }, { .085, .364, .074, .078, .090 }, { .128, .376, .060, .074, .078 }, { .156, .388, .044, .054, .056 }, { .172, .394, .024, .028, .032 } });
            Sinew haunch = new Sinew(.0320, .3760, -.1200, .0560, .0530, .3180, -.1140, .0360), blade = new Sinew(.0360, .3720, .1020, .0480, .0510, .3120, .1160, .0280), root = new Sinew(0, .3800, .1000, .0640, 0, .3920, .1420, .0480), withers = new Sinew(0, .4180, .0900, .0260, 0, .4080, -.0100, .0240), croup = new Sinew(0, .4080, -.0100, .0240, 0, .4000, -.1500, .0240);
            return (x, y, z) => { x = Math.Abs(x); double d = Melted(trunk(x, y, z), (z < 0 ? haunch : blade).Far(x, y, z), .028); d = Melted(d, root.Far(x, y, z), .026); return Melted(d, Math.Min(withers.Far(x, y, z), croup.Far(x, y, z)), .034); };
        }
        static void ReindeerBody(Sculpt m)
        {
            var field = ReindeerField(); double[] Coat(double[] p, double[] n)
            {
                var c = Mix(RDRBROWN, RDRDARK, .20 * Dusty(p) + .50 * Ease(.35, .95, n[1])); c = Mix(c, RDRPALE, .80 * Ease(-.35, -.85, n[1]));
                c = Mix(c, RDRPALE, .60 * Math.Exp(-Math.Pow((p[1] - .336 - .10 * Math.Abs(p[2])) / .013, 2)) * Ease(-.120, -.080, p[2]) * Ease(.110, .080, p[2])); c = Mix(c, RDRMANE, .94 * Ease(.090, .155, p[2] - .25 * (p[1] - .38)) * (1 - Ease(.028, .050, Math.Abs(p[0])) * Ease(.392, .350, p[1]) * Ease(.172, .146, p[2]))); return Mix(c, RDRMANE, Ease(-.150, -.172, p[2]) * Ease(.440, .415, p[1]));
            }
            Flesh(m, field, C(-.098, .244, -.212), C(.098, .462, .206), .0108, Coat, (p, n) => Open(field, p, n, .036, .74));
            // the coat hangs a little under the breast, the mane under the throat; a short white tail
            for (int k = 0; k < 130; k++)
            {
                double q = Sculpt.Dice(k, 9420), s = k % 2 * 2 - 1, z = -.020 + .200 * Sculpt.Dice(k, 9421), front = Ease(.08, .15, z); var p = Skin(field, C(0, .366 + .018 * front, z), C(s * (.10 + (.7 + .9 * front) * q), -1 + .9 * front * q, .55 * front)); if (Math.Abs(field(p[0], p[1], p[2])) > .002) continue; var g = Slope(field, p);
                Lock(m, Plus(p, g, -.0012), Sculpt.Unit(C(g[0] * .22, -1, g[2] * .20 - .22)), g, (.018 + .030 * front) * (.7 + .6 * Sculpt.Dice(k, 9422)), .0078, Mix(RDRPALE, RDRMANE, Ease(.05, .12, z)), .80 + .40 * Sculpt.Dice(k, 9423), .06, true);
            }
            m.Stick(new[] { C(0, .404, -.166), C(0, .396, -.194), C(0, .366, -.203) }, new[] { .015, .0145, .007 }, RDRMANE, t => 1.05, 8); for (int k = 0; k < 18; k++) { double w = k * 2.4; var g = Sculpt.Unit(C(Math.Cos(w), 0, Math.Sin(w))); Lock(m, C(g[0] * .009, .388 - .011 * (k % 3), -.197 + g[2] * .009), Sculpt.Unit(C(g[0] * .20, -1, g[2] * .20 - .1)), g, .026, .0072, RDRMANE, .85 + .3 * Sculpt.Dice(k, 9426), .06, true); }
        }

        // ---- neck, head and antlers, turning about the breast: the neck goes forward and only a little up, as a reindeer carries it
        internal static Func<double, double, double, double> ReindeerHeadField()
        {
            var neck = Along(new[,] { { -.050, -.018, .042, .050, .062 }, { -.010, .000, .052, .057, .076 }, { .050, .034, .046, .050, .068 }, { .110, .076, .0365, .040, .052 }, { .150, .104, .0300, .031, .040 }, { .168, .112, .0230, .022, .030 } });
            Sinew skull = new Sinew(0, .1260, .1420, .0310, 0, .1190, .1680, .0330), face = new Sinew(0, .1120, .1820, .0280, 0, .0840, .2400, .0215), muzzle = new Sinew(0, .0710, .2600, .0225, 0, .0580, .2880, .0205), cheek = new Sinew(.0165, .1080, .1660, .0260, .0100, .0800, .2320, .0185), lip = new Sinew(.0095, .0540, .2860, .0155, .0085, .0475, .3000, .0125), chin = new Sinew(0, .0500, .2560, .0140, 0, .0370, .2900, .0112), brow = new Sinew(.0245, .1400, .1620, .0095, .0275, .1345, .1860, .0080), stub = new Sinew(.0140, .1380, .1420, .0130, .0165, .1500, .1420, .0112);
            return (x, y, z) =>
            {
                x = Math.Abs(x); double d = z < .205 ? neck(x, y, z) : 9; if (z < .070) return d; double h = Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .018), face.Far(x, y, z), .018); h = Melted(h, Melted(muzzle.Far(x, y, z), lip.Far(x, y, z), .008), .016); h = Melted(h, chin.Far(x, y, z), .009);
                return Melted(d, Melted(h, Math.Min(brow.Far(x, y, z), stub.Far(x, y, z)), .010), .022);
            };
        }
        static void ReindeerHead(Sculpt m, double antlers, bool calf)
        {
            var field = ReindeerHeadField(); double[] Coat(double[] p, double[] n)
            {
                double head = Ease(.118, .150, p[2]); var c = Mix(Mix(RDRBROWN, RDRMANE, .94), RDRBROWN, Math.Max(.55 * Ease(.35, .95, n[1]) * Ease(-.02, .06, p[2]), .80 * head)); c = Mix(c, RDRDARK, head * (.15 * Dusty(p) + .60 * Ease(.190, .225, p[2])) * Ease(-.9, -.2, n[1])); c = Mix(c, RDRPALE, .55 * head * Ease(-.45, -.85, n[1]) * Ease(.26, .22, p[2]));
                double eye = Math.Sqrt(Math.Pow(p[1] - .1230, 2) + Math.Pow(p[2] - .1800, 2)); c = Mix(c, RDRPALE, .50 * Ease(.0175, .0115, eye) * Ease(.4, .8, Math.Abs(n[0]))); return Mix(c, C(.47, .43, .38), Ease(.268, .284, p[2]) * Ease(.15, .60, n[2] + .4 * Math.Abs(n[0]) - .5 * n[1] + .35));
            }
            double Cut(double[] p) => p[2] - .5 * (p[1] - .10) - .122; Flesh(m, field, C(-.062, -.088, -.110), C(.062, .176, .150), .0126, Coat, (p, n) => Open(field, p, n, .034, .76), Cut); Flesh(m, field, C(-.054, .016, .076), C(.054, .172, .324), .0084, Coat, (p, n) => Open(field, p, n, .016, .74), p => -Cut(p));
            Peepers(m, field, C(.0310, .1240, .1800), C(1, .10, .34), .0078, C(.085, .045, .022), .50, Mix(RDRDARK, C(.02, .015, .012), .4), .72); Dish(m, C(.0270, .1430, .1330), C(1, .30, -.42), C(.25, .1, 1), .0520, .0170, .0070, RDRBROWN, C(.56, .50, .42)); Lips(m, field, .0455, .2900, .040, .004, .0120, .0015, C(.055, .042, .034));
            foreach (int s in new[] { -1, 1 }) { var from = new double[7][]; var way = new double[7][]; var wide = new double[7]; for (int k = 0; k < 7; k++) { double t = k / 6.0; from[k] = C(0, .0660 - .010 * t, .2820 + .008 * t); way[k] = C(s * (.90 - .42 * t), .42 - .42 * t * t, .62 + .3 * t); wide[k] = .0036 * Math.Sin(Math.PI * (.12 + .80 * t)); } Ribbon(m, field, from, way, wide, C(.012, .010, .009), .0008); }
            // the pale mane under the neck
            for (int k = 0; k < (calf ? 56 : 90); k++)
            {
                double t = (k + .5) / (calf ? 56 : 90), z = -.010 + .125 * t; var p = Skin(field, C(0, .000 + .60 * Math.Max(0, z), z), C(1.5 * (Sculpt.Dice(k * 7, 9451) - .5), -1, -.10)); if (Math.Abs(field(p[0], p[1], p[2])) > .002) continue; var g = Slope(field, p);
                Lock(m, Plus(p, g, -.0012), Sculpt.Unit(C(g[0] * .25, -1, -.30)), g, (calf ? .020 : .048) * (.95 - .35 * t) * (.7 + .6 * Sculpt.Dice(k, 9452)), .0082, RDRMANE, .82 + .36 * Sculpt.Dice(k, 9453), .05, true);
            }
            if (antlers <= 0) { foreach (int s in new[] { -1, 1 }) Ball(m, .0165 * s, .1580, .1420, .0088, .0100, .0088, RDRVELVET); return; }
            Antlers(m, antlers);
        }
    }
}
