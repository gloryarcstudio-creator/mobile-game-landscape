// Step U814: the last smooth beasts of the land drawn anew: cheetah, caracal, klipspringer, chimpanzee, colobus, pangolin (walking and rolled up), aardvark, porcupine with its quills, hyrax, meerkat, souslik, ground
// squirrel, chipmunk, flying squirrel, pika, sengi, honey badger, jackal, grey seal and monk seal. The small ones share a plan (Beast): a body and a head by rows, hair, eyes, ears, paws; each adds what is its own.
// As large as before, turning about the same points; legs, tails and fins that are models of their own on the page stay so.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        sealed class Beast
        {
            public double[,] Body, Head; public double[] Fur, Belly, Dark, Light;                 // rows from back to front (Hide); the back, the belly, darker and lighter hairs
            public Func<double, double, double[]> Paint, Face; public int Hair = 150; public double Long = .016, Wide = .0030, Slant = .14, Fall = .12; public int Around = 14, Seed = 1301;
            public double[] Eye, Iris, Ring, Nose, Ear, Round, Inner;                             // eye: x, y, z, r; nose: y, z, r; a pointed ear: root x, y, z, how far out, length, half its width; a round one: x, y, z, half its width, height, depth
            public double[][] Legs; public double[] Foot, Claw; public double Low = .55, Beard;   // each leg: x, z, how high it begins, how thick, how large its paw; whiskers
        }
        static Hide Creature(Sculpt m, Beast b)
        {
            double[] In(double u, double w) => Mix(b.Fur, b.Belly, Ease(.30, .80, -Math.Sin(w))); double[] On(double u, double w) => Mix(b.Fur, b.Belly, Ease(.35, .80, -Math.Sin(w))); var paint = b.Paint ?? In; var face = b.Face ?? On; var h = new Hide(b.Body); h.Draw(m, b.Around, 3, paint);
            if (b.Hair > 0) Pelt(m, h, .3, h.N - 1.15, -.55, Math.PI + .55, b.Hair, b.Long, b.Wide, (u, w) => { double d = Sculpt.Dice(u * 7, w * 9); return Mix(paint(u, w), d > .5 ? b.Light ?? b.Belly : b.Dark ?? b.Fur, .45 * Math.Abs(d - .5) * 2); }, b.Seed, b.Slant, b.Fall);
            if (b.Head != null) new Hide(b.Head).Draw(m, b.Around, 3, face); if (b.Nose != null) Orb(m, C(0, b.Nose[0], b.Nose[1]), b.Nose[2], b.Nose[2] * .78, b.Nose[2] * .72, y => C(.035, .024, .022), 9, 6);
            if (b.Eye != null) { if (b.Ring != null) foreach (int s in new[] { -1, 1 }) Orb(m, C((b.Eye[0] - b.Eye[3] * .42) * s, b.Eye[1], b.Eye[2]), b.Eye[3] * .75, b.Eye[3] * 1.55, b.Eye[3] * 1.65, y => b.Ring, 10, 6); if (b.Iris != null) Gaze(m, b.Eye[0], b.Eye[1], b.Eye[2], b.Eye[3], b.Iris, .62, .62); else Eyes(m, b.Eye[0], b.Eye[1], b.Eye[2], b.Eye[3]); }
            if (b.Ear != null) Ears(m, C(b.Ear[0], b.Ear[1], b.Ear[2]), C(b.Ear[3], 1, -.12), C(.42, 0, 1), b.Ear[4], b.Ear[5], b.Dark ?? b.Fur, b.Inner ?? C(.60, .42, .32));
            if (b.Round != null) foreach (int s in new[] { -1, 1 }) { Orb(m, C(b.Round[0] * s, b.Round[1], b.Round[2]), b.Round[3], b.Round[4], b.Round[5], y => b.Dark ?? b.Fur, 10, 7); Orb(m, C(b.Round[0] * s * 1.03, b.Round[1] - b.Round[4] * .08, b.Round[2] + b.Round[5] * .55), b.Round[3] * .70, b.Round[4] * .70, b.Round[5] * .62, y => b.Inner ?? C(.60, .42, .32), 9, 6); }
            if (b.Legs != null) foreach (var l in b.Legs) foreach (int s in new[] { -1, 1 }) { double x = l[0] * s, foot = l[4] * b.Low; m.Stick(new[] { C(x * .82, l[2], l[1]), C(x, foot + .50 * (l[2] - foot), l[1] + .10 * l[4]), C(x, foot, l[1]) }, new[] { l[3] * 1.65, l[3] * 1.10, l[3] * .82 }, b.Fur, t => 1 - .15 * t, 8); Paw(m, x, l[1] + .45 * l[4], l[4], b.Foot ?? b.Fur, b.Claw, b.Low); }
            if (b.Beard > 0 && b.Nose != null) Whiskers(m, b.Nose[2] * 1.3, b.Nose[0] - b.Nose[2] * .4, b.Nose[1] - b.Nose[2] * 1.2, b.Beard, C(.80, .76, .68)); return h;
        }
        // a flipper: flat, from its root to its end, way: across it
        static void Flipper(Sculpt m, double[] a, double[] b, double[] way, double wide, double thick, double[] c, double[] end, double[] claw = null)
        {
            const int R = 7, S = 10; var d = Sculpt.Less(b, a); double l = Math.Sqrt(Rounding.Dot(d, d)); d = Sculpt.Unit(d); var g = Sculpt.Unit(Rounding.Cross(d, way)); way = Rounding.Cross(g, d); int from = m.Count, first = m.Tri.Count;
            for (int k = 0; k < R; k++) { double t = k / (R - 1.0), w = wide * (k == R - 1 ? .42 : .62 + .75 * t - .42 * t * t), h = thick * (1 - .72 * t); for (int q = 0; q < S; q++) { double p = 2 * Math.PI * q / S, x = Math.Cos(p), y = Math.Sin(p); m.Corner(C(a[0] + d[0] * l * t + way[0] * w * x + g[0] * h * y, a[1] + d[1] * l * t + way[1] * w * x + g[1] * h * y, a[2] + d[2] * l * t + way[2] * w * x + g[2] * h * y), Sculpt.Unit(C(way[0] * x / w + g[0] * y / h, way[1] * x / w + g[1] * y / h, way[2] * x / w + g[2] * y / h)), Mix(c, end, t)); } }
            for (int k = 1; k < R; k++) for (int q = 0; q < S; q++) { int e = from + (k - 1) * S + q, f = from + (k - 1) * S + (q + 1) % S; m.Face(e, f, e + S); m.Face(f, f + S, e + S); } int tip = m.Corner(Plus(b, d, .06 * l), d, end); for (int q = 0; q < S; q++) m.Face(from + (R - 1) * S + q, from + (R - 1) * S + (q + 1) % S, tip); m.Light(from, first);
            if (claw != null) for (int k = -2; k <= 2; k++) { var p = Plus(Plus(a, d, l * (.93 - .03 * k * k)), way, wide * .30 * k); p = Plus(p, g, thick * .3); m.Stick(new[] { p, Plus(p, d, l * .10) }, new[] { thick * .22, thick * .05 }, claw, t => 1, 4); }
        }
        // hair hanging from a line on both sides
        static void Fringe(Sculpt m, double[] a, double[] mid, double[] b, int n, double[] d, double length, double wide, double[] c, double[] c2, int seed)
        {
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < n; k++) { double t = (k + .5 * Sculpt.Dice(k, seed)) / n; var p = Mix(Mix(a, mid, t), Mix(mid, b, t), t); Lock(m, C(p[0] * s, p[1] + .004 * (k % 3 - 1), p[2]), Sculpt.Unit(C((d[0] + .20 * (Sculpt.Dice(k, seed + 1) - .5)) * s, d[1], d[2] + .30 * (Sculpt.Dice(k, seed + 2) - .5))), C(s, .15, 0), length * (.75 + .5 * Sculpt.Dice(k, seed + 3)), wide, Mix(c, c2, Sculpt.Dice(k, seed + 4)), 1.05, .10, true); }
        }

        // ---- cats of the savanna
        static readonly double[] CHEETAH = { .72, .455, .130 }, CHTPALE = { .90, .82, .64 }, CARACAL = { .54, .255, .085 }, CRCPALE = { .82, .68, .48 };
        static void CubMantle(Sculpt m) { double[] a = C(.47, .44, .37), b = C(.68, .64, .55); var h = new Hide(new[,] { { -.112, .238, .012, .012, .010 }, { -.080, .240, .0290, .0240, .0120 }, { .000, .243, .0350, .0270, .0140 }, { .080, .246, .0280, .0250, .0120 }, { .112, .250, .0130, .0130, .0100 } }); h.Draw(m, 14, 2, (u, w) => a); Pelt(m, h, .2, 3.8, -.3, Math.PI + .3, 170, .030, .0050, (u, w) => Mix(a, b, Sculpt.Dice(u * 7, w * 9)), 1321, .55, -.05); }
        static readonly double[,] KRKLEG = { { .100, 0, .0165 }, { .078, .001, .0150 }, { .056, .002, .0112 }, { .040, .002, .0098 }, { .024, 0, .0080 }, { .014, .001, .0090 }, { .009, .004, .0105 }, { 0, .006, .0118 } };

        static void KlipspringerHorns(Sculpt m) { foreach (int s in new[] { -1, 1 }) { var at = new List<double[]>(); var wide = new List<double>(); for (int k = 0; k <= 7; k++) { double t = k / 7.0; at.Add(C((.0115 + .0035 * t) * s, .260 + .052 * t, .110 - .003 * t)); wide.Add((k == 7 ? .0006 : .0048 * (1 - .68 * t)) * (k % 2 == 0 && k < 5 ? 1.14 : .94)); } m.Stick(at, wide, C(.040, .032, .026), t => 1 + .8 * t, 7); } }

        // ---- apes and monkeys that sit
        static void ColobusTail(Sculpt m) { double[] a = C(.78, .78, .73), b = C(.93, .93, .90); m.Stick(new[] { C(0, .002, 0), C(0, -.090, .002), C(0, -.180, 0), C(0, -.236, 0) }, new[] { .0075, .0085, .0110, .0040 }, a, t => 1, 7); for (int k = 0; k < 70; k++) { double w = k * 2.4, t = k / 70.0, y = -.030 - .185 * Math.Pow(t, .75); Lock(m, C(Math.Cos(w) * .007, y, Math.Sin(w) * .007), Sculpt.Unit(C(Math.Cos(w) * (.25 + .35 * t), -1, Math.Sin(w) * (.25 + .35 * t))), C(Math.Cos(w), 0, Math.Sin(w)), .030 + .014 * t, .0044 + .0018 * t, Mix(a, b, Sculpt.Dice(k, 1367)), 1.03, 0, true); } }

        // ---- in scales like a fir cone
        static readonly double[] SCALEROOT = { .130, .068, .028 }, SCALETIP = { .44, .265, .130 }, PGLSKIN = { .56, .385, .265 };
        static void PangolinBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.208, .032, .0050, .0045, .0045 }, { -.182, .039, .0160, .0110, .0100 }, { -.124, .052, .0310, .0230, .0190 }, { -.050, .069, .0395, .0340, .0290 }, { .032, .076, .0420, .0400, .0360 }, { .102, .076, .0375, .0365, .0340 }, { .150, .070, .0270, .0255, .0250 }, { .174, .066, .0205, .0190, .0190 } }); h.Draw(m, 18, 2, (u, w) => Math.Sin(w) < -.55 ? PGLSKIN : SCALEROOT);
            Tiles(m, h, .35, 6.75, -.50, Math.PI + .50, 17, 9, (u, w) => SCALEROOT, (u, w) => Mix(SCALETIP, C(.30, .165, .070), .8 * Sculpt.Dice(u * 7, w * 9)), 2.0, .16, 1371);
            var head = new Hide(new[,] { { .164, .066, .0195, .0185, .0185 }, { .184, .066, .0205, .0185, .0185 }, { .210, .060, .0150, .0130, .0135 }, { .234, .054, .0085, .0070, .0075 }, { .247, .052, .0045, .0036, .0040 } }); head.Draw(m, 13, 3, (u, w) => PGLSKIN); Tiles(m, head, .5, 2.9, .35, Math.PI - .35, 5, 5, (u, w) => SCALEROOT, (u, w) => SCALETIP, 1.9, .10, 1373); Eyes(m, .0165, .0685, .2020, .0036); Ball(m, 0, .0520, .2465, .0034, .0030, .0026, C(.055, .035, .028)); foreach (int s in new[] { -1, 1 }) Orb(m, C(.0190 * s, .0720, .1860), .0030, .0060, .0050, y => PGLSKIN, 8, 5);
            foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(.0280 * s, .056, .000), C(.0350 * s, .028, .002), C(.0350 * s, .009, .002) }, new[] { .0175, .0130, .0110 }, SCALEROOT, t => 1.2, 8); Paw(m, .0350 * s, .006, .0112, PGLSKIN, C(.62, .54, .40), .6); m.Stick(new[] { C(.0250 * s, .056, .128), C(.0300 * s, .028, .130), C(.0300 * s, .010, .132) }, new[] { .0145, .0105, .0085 }, SCALEROOT, t => 1.2, 8); for (int k = -1; k <= 1; k++) m.Stick(new[] { C((.0300 + .0060 * k) * s, .0110, .1340), C((.0300 + .0068 * k) * s, .0105, .1480), C((.0300 + .0070 * k) * s, .0010, .1590) }, new[] { .0042, .0034, .0005 }, C(.58, .50, .37), t => 1, 5); for (int k = 0; k < 4; k++) foreach (double z in new[] { .002, .130 }) Tile(m, C((.0465 - (z > .1 ? .0085 : 0)) * s, .046 - .008 * k, z + .004 * (k % 2 * 2 - 1)), C(0, -1, 0), C(s, 0, 0), .014, .0075, SCALEROOT, SCALETIP, .10); }
        }
        // rolled up: only scales
        static void PangolinBall(Sculpt m)
        {
            var h = new Hide(new[,] { { -.090, 0, .016, .016, .016 }, { -.076, 0, .0480, .0480, .0480 }, { -.044, 0, .0800, .0800, .0800 }, { .000, 0, .0920, .0920, .0920 }, { .044, 0, .0800, .0800, .0800 }, { .076, 0, .0480, .0480, .0480 }, { .090, 0, .016, .016, .016 } }); h.Draw(m, 20, 2, (u, w) => SCALEROOT); Tiles(m, h, .2, 5.9, 0, 2 * Math.PI, 11, 15, (u, w) => SCALEROOT, (u, w) => Mix(SCALETIP, C(.30, .165, .070), .8 * Sculpt.Dice(u * 7, w * 9)), 2.0, .14, 1381);
            for (int k = 0; k < 7; k++) { double t = k / 6.0, a = -.9 + 1.5 * t; var p = C(-.020 - .040 * t, Math.Sin(a) * .094, Math.Cos(a) * .094); Tile(m, p, Sculpt.Unit(C(-.35, Math.Cos(a), -Math.Sin(a))), Sculpt.Unit(p), .044, .022 - .012 * t, SCALEROOT, SCALETIP, .10); }       // the tail laid over
        }

        // ---- the porcupine and its quills
        static void PorcupineQuills(Sculpt m)
        {
            double[] ink = C(.030, .022, .020), ivory = C(.88, .85, .78); for (int k = 0; k < 140; k++)
            {
                double t = (k * .7548777 + .2) % 1, a = -1.25 + 2.5 * ((k * .5698403 + .1) % 1), z = .042 - .110 * t; var root = C(Math.Sin(a) * .042, .066 + Math.Cos(a) * .040, z); double up = 1.05 - .55 * t; var d = Sculpt.Unit(C(Math.Sin(a) * (.42 + .20 * Sculpt.Dice(k, 1411)), Math.Cos(a) * up + .10, -.80 - .35 * t)); double l = (.082 + .040 * Math.Sin(Math.PI * Math.Min(1, t * 1.1))) * (.82 + .36 * Sculpt.Dice(k, 1412)) * (Math.Abs(a) > .9 ? .72 : 1);
                m.Stick(new[] { root, Plus(root, d, l * .22), Plus(root, d, l * .30), Plus(root, d, l * .52), Plus(root, d, l * .60), Plus(root, d, l * .80), Plus(root, d, l) }, new[] { .0013, .0017, .0018, .0017, .0016, .0012, .0002 }, ink, q => 1, 3); int from = m.Count - 21; for (int i = Math.Max(0, from); i < m.Count; i++) { double q = Rounding.Dot(Sculpt.Less(C(m.Pos[i * 3], m.Pos[i * 3 + 1], m.Pos[i * 3 + 2]), root), d) / l; if (q < .25 || q > .50 && q < .62 || q > .85) for (int j = 0; j < 3; j++) m.Col[i * 3 + j] = ivory[j]; }
            }
        }
        static void PorcupineLeg(Sculpt m) => Limb(m, .130, .0098, C(.50, .29, .105), C(.68, .50, .30), .80, C(.05, .04, .035));

        // ---- the honey badger: black below, silver above
        static void HoneyBadgerLeg(Sculpt m) => Limb(m, .090, .0150, C(.024, .021, .020), C(.024, .021, .020), .80, C(.62, .56, .46));

        // ---- small ones
        static void GroundSquirrelTail(Sculpt m) { double[] a = C(.42, .36, .29), b = C(.80, .74, .64); var h = new Hide(new[,] { { -.066, 0, .0040, .0030, .0030 }, { -.050, 0, .0080, .0042, .0042 }, { -.024, 0, .0070, .0042, .0042 }, { .000, 0, .0050, .0040, .0040 } }); h.Draw(m, 9, 2, (u, w) => a); for (int k = 0; k < 70; k++) { double t = k / 70.0; int s = k % 2 * 2 - 1; Lock(m, C(.003 * s, .001 * (k % 3 - 1), -.004 - .058 * t), Sculpt.Unit(C(s * .75, .10 * (k % 3 - 1), -.80)), C(0, k % 4 < 2 ? 1 : -1, 0), .018, .0026, Mix(a, b, Sculpt.Dice(k, 1473)), 1.05, .02, true); } }
        // spread over its back for a parasol
        static void GroundSquirrelParasol(Sculpt m) { double[] a = C(.82, .77, .68), dark = C(.075, .052, .034); m.Stick(new[] { C(0, 0, .002), C(0, .002, -.026), C(0, .001, -.052) }, new[] { .0040, .0036, .0012 }, dark, t => 1.2, 6); for (int k = 0; k < 84; k++) { double t = k / 84.0; int s = k % 2 * 2 - 1; double far = .80 - .75 * t * t; foreach (int two in new[] { 0, 1 }) Lock(m, C(.002 * s, .001 * (k % 3 - 1), -.002 - .044 * t), Sculpt.Unit(C(s * far, .06 * (k % 3 - 1), -.55 - .5 * t)), C(0, two == 0 ? 1 : -1, 0), two == 0 ? .0245 : .0170, .0028, two == 0 ? a : dark, 1.05, 0, true); } }
        static void ChipmunkTail(Sculpt m) { double[] a = C(.215, .085, .030), b = C(.60, .40, .20), dark = C(.055, .028, .016); m.Stick(new[] { C(0, .002, 0), C(0, .030, 0), C(0, .058, 0) }, new[] { .0060, .0070, .0030 }, dark, t => 1.3, 7); for (int k = 0; k < 90; k++) { double w = k * 2.4, t = k / 90.0; Lock(m, C(Math.Cos(w) * .005, .004 + .054 * t, Math.Sin(w) * .005), Sculpt.Unit(C(Math.Cos(w) * .62, 1, Math.Sin(w) * .62)), C(Math.Cos(w), -.2, Math.Sin(w)), .018, .0028, k % 3 == 0 ? b : k % 3 == 1 ? a : dark, 1.05, 0, true); } }

        // ---- seals (Core/Rodents)
        static void GreySeal(Sculpt m) => SealOf(m, C(.205, .235, .265), C(.47, .495, .52), C(.085, .100, .118), true, 1521);
        static void MonkSeal(Sculpt m) { int from = m.Count; SealOf(m, C(.190, .168, .145), C(.50, .45, .36), C(.110, .095, .080), false, 1531); Shift(m, from, p => C(p[0] * .74, p[1] * .76 + .002, p[2] * .865)); }
        static void MonkSealFin(Sculpt m) => Flipper(m, C(-.002, 0, 0), C(.046, -.001, .002), C(0, 0, 1), .0125, .0042, C(.135, .120, .104), C(.085, .076, .068), C(.040, .036, .032));
    }
}
