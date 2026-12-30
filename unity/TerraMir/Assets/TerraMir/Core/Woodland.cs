// Step U807: the small beasts of wood and brook: hedgehog, squirrel, badger, raccoon, lynx, otter, beaver. On the page a hedgehog is a smooth brown ball, a squirrel's tail three balls on one another.
// Here the hedgehog has spines, light in the middle and dark at the root and the point; the squirrel a tail of hair and tufted ears; the badger its striped face and grizzled fur; the raccoon its mask
// and rings; the lynx whiskers of fur at its cheeks. As large as before, and what turns by itself (the raccoon's head, tail and legs, the legs of the lynx) turns about the same points.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // hair over a hide that lies along it, back from the nose: from..till rows, w0..w1 round it. slant: how far it stands off
        static void Pelt(Sculpt m, Hide h, double u0, double u1, double w0, double w1, int n, double length, double wide, Func<double, double, double[]> paint, int seed, double slant = .22, double fall = .15)
        {
            for (int k = 0; k < n; k++)
            {
                double u = u0 + (u1 - u0) * ((k * .7548777 + .3) % 1), w = w0 + (w1 - w0) * ((k * .5698403 + .7) % 1); double[] p = h.At(u, w), g = h.Out(u, w), b = Sculpt.Unit(Sculpt.Less(h.At(Math.Max(0, u - .2), w), h.At(Math.Min(h.N - 1, u + .2), w)));
                Lock(m, Plus(p, g, -.003), Sculpt.Unit(C(b[0] + g[0] * slant + .25 * (Sculpt.Dice(k, seed) - .5), b[1] + g[1] * slant - fall, b[2] + g[2] * slant)), g, length * (.75 + .5 * Sculpt.Dice(k, seed + 1)), wide * (.8 + .4 * Sculpt.Dice(k, seed + 2)), paint(u, w), .88 + .22 * Sculpt.Dice(k, seed + 3), .08);
            }
        }
        static void Whiskers(Sculpt m, double x, double y, double z, double length, double[] c, int n = 3) { foreach (int s in new[] { -1, 1 }) for (int k = 0; k < n; k++) { double up = .10 - .16 * k; m.Stick(new[] { C(x * s, y - .003 * k, z), C((x + length * .55) * s, y - .003 * k + length * up * .6, z + length * .05), C((x + length) * s, y - .003 * k + length * (up - .10), z - length * .16) }, new[] { .0008, .0006, .0003 }, c, t => 1, 3); } }
        // a paw: a low ball with toes in front
        static void Paw(Sculpt m, double x, double z, double r, double[] c, double[] claw, double height = .55) { Ball(m, x, r * height, z, r * .82, r * height, r * 1.15, c); for (int k = -1; k <= 1; k++) { Ball(m, x + k * r * .50, r * .36, z + r * (1.02 - .12 * Math.Abs(k)), r * .30, r * .36, r * .42, c); if (claw != null) m.Stick(new[] { C(x + k * r * .52, r * .40, z + r * 1.30), C(x + k * r * .56, r * .08, z + r * 1.62) }, new[] { r * .11, r * .03 }, claw, t => 1, 4); } }

        // ---- the hedgehog
        static void Spine(Sculpt m, double[] p, double[] d, double length, double wide, double[] root, double[] mid, double[] tip)
        {
            var a = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .9 ? C(0, 1, 0) : C(1, 0, 0))); var b = Rounding.Cross(d, a); int from = m.Count; for (int r = 0; r < 2; r++) for (int k = 0; k < 3; k++) { double w = 2 * Math.PI * k / 3, x = Math.Cos(w), y = Math.Sin(w); var g = C(a[0] * x + b[0] * y, a[1] * x + b[1] * y, a[2] * x + b[2] * y); m.Corner(Plus(Plus(p, d, r == 0 ? 0 : length * .58), g, wide * (r == 0 ? 1 : .78)), C(g[0] + d[0] * .5, g[1] + d[1] * .5, g[2] + d[2] * .5), r == 0 ? root : mid); }
            int end = m.Corner(Plus(p, d, length), d, tip); for (int k = 0; k < 3; k++) { int n = (k + 1) % 3; m.Face(from + k, from + n, from + 3 + k); m.Face(from + n, from + 3 + n, from + 3 + k); m.Face(from + 3 + k, from + 3 + n, end); }
        }
        static void Hedgehog(Sculpt m)
        {
            double[] dark = C(.075, .045, .028), straw = C(.66, .52, .33), face = C(.50, .33, .175), light = C(.72, .57, .38); var h = new Hide(new[,] { { -.074, .042, .020, .020, .020 }, { -.062, .044, .042, .034, .032 }, { -.030, .046, .057, .043, .038 }, { .008, .046, .0590, .044, .038 }, { .042, .046, .049, .037, .036 }, { .062, .046, .036, .028, .031 }, { .074, .045, .026, .021, .025 } });
            h.Draw(m, 18, 2, (u, w) => Math.Sin(w) > -.25 && u < 5.3 ? dark : face); var head = new Hide(new[,] { { .052, .044, .030, .024, .027 }, { .074, .043, .0275, .023, .0225 }, { .096, .040, .0190, .0165, .0160 }, { .114, .040, .0105, .0095, .0095 }, { .127, .043, .0060, .0055, .0055 } }); head.Draw(m, 14, 3, (u, w) => Mix(Mix(light, face, Ease(0, .9, Math.Sin(w))), C(.22, .13, .075), Ease(2.4, 3.8, u) * .6));
            Ball(m, 0, .0455, .1300, .0068, .0062, .0060, NOSEY); Eyes(m, .0170, .0510, .0930, .0050); foreach (int s in new[] { -1, 1 }) { Ball(m, .0225 * s, .0640, .0700, .0088, .0095, .0045, face); Ball(m, .0230 * s, .0640, .0735, .0058, .0065, .0030, C(.30, .18, .11)); Paw(m, .036 * s, .046, .0130, C(.34, .22, .13), C(.10, .07, .05)); Paw(m, .038 * s, -.036, .0135, C(.34, .22, .13), C(.10, .07, .05)); }
            // the spines: rows from the brow to the rump, down to a skirt of coarse hair
            int n = 0; for (int row = 0; row < 15; row++) { double u = 5.55 - 5.35 * row / 14, w0 = -.22 + (row < 2 ? .42 - .2 * row : 0); int count = row < 2 ? 11 : row > 12 ? 13 : 19; for (int k = 0; k < count; k++, n++) { double w = w0 + (Math.PI - 2 * w0) * (k + .5 + .30 * (row % 2 * 2 - 1) + .3 * (Sculpt.Dice(n, 201) - .5)) / count; double[] p = h.At(u, w), g = h.Out(u, w), b = Sculpt.Unit(Sculpt.Less(h.At(Math.Max(0, u - .2), w), h.At(Math.Min(h.N - 1, u + .2), w))); Spine(m, Plus(p, g, -.002), Sculpt.Unit(C(g[0] * .80 + b[0] * .62 + .30 * (Sculpt.Dice(n, 202) - .5), g[1] * .80 + b[1] * .62 + .18 * (Sculpt.Dice(n, 203) - .4), g[2] * .80 + b[2] * .62 + .2 * (Sculpt.Dice(n, 204) - .5))), .0215 + .0060 * Sculpt.Dice(n, 205), .0021, dark, straw, C(.16, .10, .06)); } }
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 30; k++) { double u = .8 + 4.6 * k / 29, w = s > 0 ? -.34 : Math.PI + .34; double[] p = h.At(u, w), g = h.Out(u, w); Lock(m, Plus(p, g, -.002), Sculpt.Unit(C(g[0] * .25, -1, -.45)), g, .017 + .006 * Sculpt.Dice(k, 206), .0042, Mix(face, light, Sculpt.Dice(k, 207)), .9 + .2 * Sculpt.Dice(k, 208), 0); }
        }

        // ---- the squirrel: it crouches on its haunches, its tail along its back and over
        static readonly double[] FLAME = { .52, .125, .024 }, EMBER = { .34, .066, .014 };
        static void Squirrel(Sculpt m)
        {
            var h = new Hide(new[,] { { -.066, .042, .015, .016, .016 }, { -.054, .045, .034, .034, .034 }, { -.024, .050, .0405, .040, .041 }, { .010, .056, .035, .035, .040 }, { .036, .068, .027, .028, .031 }, { .050, .082, .021, .022, .023 } }); h.Draw(m, 16, 3, (u, w) => Mix(FLAME, CHIN, Ease(.40, .75, -Math.Sin(w)) * Ease(.8, 1.8, u)));
            var head = new Hide(new[,] { { .034, .095, .013, .013, .015 }, { .046, .099, .0270, .0245, .0265 }, { .066, .0985, .0315, .0270, .0280 }, { .086, .091, .0245, .0195, .0215 }, { .100, .085, .0150, .0120, .0140 }, { .106, .084, .0085, .0070, .0080 } }); head.Draw(m, 16, 3, (u, w) => Mix(FLAME, CHIN, Ease(.18, .50, -Math.Sin(w) + .25 * Ease(2.6, 4, u) - .1)));
            Ball(m, 0, .0865, .1065, .0052, .0040, .0036, C(.10, .045, .035)); foreach (int s in new[] { -1, 1 }) Ball(m, .0245 * s, .1040, .0760, .0050, .0100, .0112, C(.86, .66, .44)); Eyes(m, .0275, .1040, .0775, .0076); Whiskers(m, .0120, .0850, .0970, .034, C(.20, .10, .06));
            Ears(m, C(.0165, .1190, .0540), C(.30, 1, -.10), C(.35, 0, 1), .030, .0105, EMBER, C(.70, .42, .26)); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 6; k++) Lock(m, C((.0225 + .0010 * (k - 2.5)) * s, .1420, .0512), Sculpt.Unit(C(s * (.25 + .10 * (k - 2.5)), 1, -.35 + .10 * k)), C(s * .5, 0, 1), .021 - .0015 * Math.Abs(k - 2), .0026, EMBER, .95, 0, true);
            foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .0300 * s, .0335, -.0280, .0165, .0290, .0320, FLAME); Paw(m, .0320 * s, .0040, .0115, EMBER, STOCK, .50); Ball(m, .0320 * s, .0065, -.0140, .0095, .0062, .0220, EMBER);
                m.Stick(new[] { C(.0215 * s, .066, .034), C(.0240 * s, .042, .048), C(.0190 * s, .012, .054) }, new[] { .0130, .0092, .0070 }, FLAME, t => 1 - .15 * t, 8); Paw(m, .0185 * s, .0560, .0080, EMBER, STOCK, .5);
            }
            // the tail: up behind the back, its end turned over
            var tail = new Hide(new[,] { { -.056, .040, .010, .010, .010 }, { -.082, .054, .0165, .016, .016 }, { -.101, .088, .0245, .023, .023 }, { -.105, .130, .0290, .027, .027 }, { -.094, .170, .0280, .026, .026 }, { -.074, .200, .0215, .020, .020 }, { -.054, .211, .0110, .010, .010 } }); tail.Draw(m, 12, 3, (u, w) => EMBER);
            for (int k = 0; k < 300; k++) { double u = .4 + 5.5 * ((k * .7548777 + .3) % 1), w = 2 * Math.PI * ((k * .5698403) % 1); double[] p = tail.At(u, w), g = tail.Out(u, w), b = Sculpt.Unit(Sculpt.Less(tail.At(Math.Min(6, u + .2), w), tail.At(Math.Max(0, u - .2), w))); Lock(m, Plus(p, g, -.004), Sculpt.Unit(C(b[0] + g[0] * .75, b[1] + g[1] * .75, b[2] + g[2] * .75)), g, .031 + .010 * Sculpt.Dice(k, 211), .0034, Mix(EMBER, C(.72, .24, .055), Sculpt.Dice(k, 212)), .84 + .34 * Sculpt.Dice(k, 213), 0, k % 4 == 0); }
            for (int k = 0; k < 14; k++) { double x = (k - 6.5) * .0028; Lock(m, C(x, .078 - Math.Abs(x) * .3, .064), Sculpt.Unit(C(x * 14, -1, -.05)), C(x * 14, 0, 1), .024, .0046, CHIN, .92, 0); }
        }

        // ---- the badger: a white face with two black bands, grizzled back, black legs

        // ---- the raccoon: body, head, tail and legs are models of their own
        static void RaccoonTail(Sculpt m)
        {
            double[] Ring(double z) => Math.Sin((z + .010) * 2 * Math.PI / .034) > -.15 && z > -.146 ? C(.50, .46, .40) : MASK; var h = new Hide(new[,] { { -.166, 0, .008, .008, .008 }, { -.146, .001, .0165, .0165, .0165 }, { -.100, .002, .0195, .0195, .0195 }, { -.050, .001, .0170, .0170, .0170 }, { 0, 0, .0125, .0125, .0125 } }); h.Draw(m, 12, 5, (u, w) => Ring(h.At(u, w)[2]));
            for (int k = 0; k < 240; k++) { double u = .15 + 3.6 * ((k * .7548777 + .3) % 1), w = 2 * Math.PI * ((k * .5698403) % 1); double[] p = h.At(u, w), g = h.Out(u, w); Lock(m, Plus(p, g, -.003), Sculpt.Unit(C(g[0] * .38, g[1] * .38, -1)), g, .019, .0032, Ring(p[2] - .006), .86 + .3 * Sculpt.Dice(k, 237), .02); }
        }
        // a leg that hangs from its hip: y of its foot, how thick it is above

        // ---- the lynx: spotted, a ruff at its cheeks, tufts on its ears, a stub of a tail with a black end

        // ---- the otter swims: its trunk lies along the water, its feet trail
        static void Otter(Sculpt m)
        {
            double[] fur = C(.125, .066, .034), wet = C(.075, .038, .020), bib = C(.50, .37, .24); var h = new Hide(new[,] { { -.094, -.002, .020, .016, .017 }, { -.074, 0, .033, .028, .030 }, { -.030, .001, .0425, .036, .037 }, { .018, .002, .0410, .035, .035 }, { .054, .006, .0355, .031, .031 }, { .080, .011, .0330, .028, .029 } });
            h.Draw(m, 18, 3, (u, w) => Mix(Mix(fur, wet, Ease(.4, .95, Math.Sin(w))), bib, Ease(.35, .80, -Math.Sin(w)) * Ease(1.5, 4, u))); Pelt(m, h, .5, 4.8, 0, 2 * Math.PI, 150, .026, .0036, (u, w) => Mix(Mix(fur, C(.20, .115, .062), Sculpt.Dice(u * 5, w * 9)), bib, Ease(.35, .80, -Math.Sin(w)) * Ease(1.5, 4, u)), 251, .05, .02);
            var head = new Hide(new[,] { { .064, .010, .026, .024, .026 }, { .084, .015, .0360, .0285, .0290 }, { .106, .015, .0365, .0265, .0275 }, { .126, .008, .0280, .0185, .0195 }, { .139, .004, .0180, .0125, .0130 }, { .145, .003, .0100, .0075, .0080 } }); head.Draw(m, 18, 3, (u, w) => Mix(fur, bib, Math.Max(Ease(.05, .45, -Math.Sin(w)), Ease(3.2, 4.0, u) * Ease(.6, .1, Math.Sin(w)))));
            Ball(m, 0, .0085, .1455, .0090, .0062, .0046, NOSEY); Eyes(m, .0215, .0290, .1180, .0052); foreach (int s in new[] { -1, 1 }) { Ball(m, .0330 * s, .0300, .0900, .0050, .0072, .0052, wet); foreach (double z in new[] { .052, -.066 }) { m.Stick(new[] { C(.026 * s, -.016, z), C(.034 * s, -.031, z - .004), C(.038 * s, -.036, z - .016) }, new[] { .0135, .0105, .0085 }, wet, t => 1, 8); for (int k = -1; k <= 1; k++) m.Stick(new[] { C(.038 * s, -.036, z - .014), C((.040 + .008 * k) * s, -.038, z - .036) }, new[] { .0052, .0026 }, wet, t => 1.15, 5); } } Whiskers(m, .0120, .0040, .1330, .032, C(.78, .72, .62), 4);
            var tail = new Hide(new[,] { { -.196, .000, .0045, .0035, .0035 }, { -.160, -.004, .0110, .0080, .0080 }, { -.120, -.005, .0180, .0125, .0125 }, { -.080, -.002, .0235, .0180, .0180 } }); tail.Draw(m, 14, 4, (u, w) => Mix(fur, wet, Ease(0, 1, Math.Sin(w))));
        }

        // ---- the beaver
        static void Beaver(Sculpt m)
        {
            double[] fur = C(.215, .094, .036), deep = C(.120, .050, .020), scale = C(.058, .046, .044); var h = new Hide(new[,] { { -.104, .042, .022, .022, .024 }, { -.086, .046, .054, .042, .040 }, { -.044, .054, .0700, .053, .050 }, { .004, .056, .0685, .051, .052 }, { .046, .060, .055, .045, .047 }, { .074, .066, .042, .036, .038 } });
            h.Draw(m, 18, 3, (u, w) => Mix(fur, deep, Ease(.1, .8, -Math.Sin(w)))); Pelt(m, h, .4, 4.9, -.7, Math.PI + .7, 330, .032, .0038, (u, w) => Mix(deep, C(.34, .165, .070), Sculpt.Dice(u * 8, w * 6)), 261, .18, .14);
            var head = new Hide(new[,] { { .056, .068, .032, .028, .032 }, { .078, .074, .0445, .0365, .0400 }, { .104, .075, .0450, .0355, .0390 }, { .128, .068, .0360, .0255, .0300 }, { .144, .064, .0245, .0175, .0210 }, { .152, .063, .0140, .0100, .0120 } }); head.Draw(m, 18, 3, (u, w) => Mix(Mix(fur, C(.32, .175, .085), Ease(2.6, 3.8, u)), deep, .5 * Ease(.2, .9, -Math.Sin(w))));
            Ball(m, 0, .0725, .1535, .0110, .0080, .0056, NOSEY); Eyes(m, .0310, .0890, .1270, .0055); foreach (int s in new[] { -1, 1 }) { Ball(m, .0335 * s, .1080, .0860, .0095, .0105, .0052, deep); Ball(m, .0340 * s, .1080, .0895, .0060, .0068, .0030, C(.30, .17, .10)); } Whiskers(m, .0160, .0600, .1420, .030, C(.12, .07, .04));
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0042 * s, .0520, .1500), C(.0042 * s, .0445, .1535), C(.0042 * s, .0375, .1530) }, new[] { .0044, .0042, .0030 }, C(.88, .56, .14), t => 1.05 - .1 * t, 6);
            foreach (int s in new[] { -1, 1 }) { Paw(m, .044 * s, .052, .0130, deep, C(.08, .06, .05), .6); Ball(m, .046 * s, .0350, -.0420, .0250, .0320, .0360, fur); Paw(m, .050 * s, -.030, .0170, deep, C(.08, .06, .05), .5); }
            // its tail: a flat paddle in scales
            const int A = 9, B = 14; foreach (int up in new[] { 1, -1 }) { int from = m.Count; for (int i = 0; i <= B; i++) for (int k = 0; k <= A; k++) { double t = i / (double)B, x = 2.0 * k / A - 1, half = t < .16 ? .0145 + .0215 * Ease(0, .16, t) : .036 * Math.Sqrt(Math.Max(.0, 1 - Math.Pow(Math.Max(0, (t - .52) / .48), 2.6))), thin = (.0080 - .0045 * t) * Math.Sqrt(Math.Max(0, 1 - x * x)); m.Corner(C(x * Math.Max(.0008, half), .036 - .012 * Ease(0, .5, t) + up * thin, -.092 - .120 * t), C(x * .5, up, 0), scale, (i + k) % 2 == 0 ? .78 : 1.35); } for (int i = 0; i < B; i++) for (int k = 0; k < A; k++) { int a = from + i * (A + 1) + k; m.Face(a, a + 1, a + A + 1); m.Face(a + 1, a + A + 2, a + A + 1); } }
        }
    }
}
