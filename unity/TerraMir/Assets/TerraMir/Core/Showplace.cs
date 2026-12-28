// Step U995: the puppet theatre was a red box with a blue board in it, and most valleys show its back; the stage's backdrop was one red board. Now they are hung with cloth: the theatre has a skirt in
// folds with golden stars, a scalloped valance all round, drapes tied back and a painted scene (a moonlit village), and behind it two curtains one can slip through, patches on them and the chest with
// the other puppets; the stage has a curtain on rings with the sun embroidered on both its sides, and shells with candles at its edge. In the models' own space, y up, z toward those who watch.
// Core/Ornaments calls them and takes the page's boards away (`Goes`). The reds keep to the hue that Core/Dyes paints anew.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] CLOTHRED = { .530, .030, .050 }, NIGHTSKY = { .030, .062, .210 }, BRAID = { .870, .560, .080 }, LINING = { .400, .330, .235 };
        public const double SKIRT = .5480, HEM = .0320;                       // where the theatre's cloth begins and how far from the ground it ends

        // a cloth that hangs in folds between two points of its upper edge; deep: how far the folds stand out at the hem, out: which way is outside
        static void Hung(Sculpt m, double[] a, double[] b, double low, int folds, double deep, double own, Func<double, double, double, double[]> paint, Func<double, double, double> shift = null)
        {
            var d = Sculpt.Less(b, a); double l = Math.Sqrt(d[0] * d[0] + d[2] * d[2]); var o = C(-d[2] / l, 0, d[0] / l); double Fold(double s, double t) => Math.Sin(2 * Math.PI * folds * s + own + .35 * Math.Sin(s * 9 + own)) * (.45 + .55 * t);
            Plate(m, folds * 6, 5, (s, t) => { double r = s + (shift == null ? 0 : shift(s, t)), f = Fold(s, t) * deep; return C(a[0] + d[0] * r + o[0] * f, a[1] + (low - a[1]) * t, a[2] + d[2] * r + o[2] * f); }, (s, t) => .0022, (s, t, up) => paint(s, t, up == 0 ? .9 : .90 + .17 * Fold(s, t) * -up));
        }
        // a strip with a scalloped edge: so many tongues, two colours by turns
        static void Valance(Sculpt m, double[] a, double[] b, int tongues, double high, double[] one, double[] other)
        {
            var d = Sculpt.Less(b, a); Plate(m, tongues * 6, 3, (s, t) => C(a[0] + d[0] * s, a[1] - high * t * (.58 + .42 * Math.Abs(Math.Sin(Math.PI * tongues * s))), a[2] + d[2] * s), (s, t) => .0026, (s, t, up) => t > .84 ? BRAID : Lit((int)Math.Min(tongues - 1, tongues * s) % 2 == 0 ? one : other, .90 + .14 * Math.Abs(Math.Sin(Math.PI * tongues * s))));
        }
        static void Disc(Sculpt m, double[] o, double[] up, double r, double[] c) => Posed(m, o, up, null, q => Turn(q, new[,] { { r, -.0014 }, { r, .0010 }, { r * .90, .0026 }, { 0, .0030 } }, 20, (k, w) => Lit(c, k < 2 ? .85 : 1)));

        internal static void PuppetBooth(Sculpt m)
        {
            const double X = .3080, FRONT = .0290, BACK = -.2640; double[] Red(double s, double t, double lit) => t > .90 ? Lit(BRAID, lit) : Lit(CLOTHRED, lit);
            // the skirt on three sides, its stars
            Hung(m, C(-X + .0060, SKIRT, FRONT), C(X - .0060, SKIRT, FRONT), HEM, 6, .0075, .4, Red); foreach (int s in new[] { -1, 1 }) Hung(m, C(s * X, SKIRT, -.0060 - (s > 0 ? 0 : .2400)), C(s * X, SKIRT, -.0060 - (s > 0 ? .2400 : 0)), HEM, 3, .0060, 1.1, Red);
            Starlet(m, C(0, .3000, FRONT + .0125), C(0, 0, 1), .0860, BRAID); Starlet(m, C(0, .3000, FRONT + .0145), C(0, 0, 1), .0480, C(.93, .85, .62)); foreach (var (x, y, r) in new[] { (-.1950, .4050, .0300), (.1950, .4050, .0300), (-.1950, .1850, .0300), (.1950, .1850, .0300), (0, .4700, .0200), (0, .1400, .0200) }) Starlet(m, C(x, y, FRONT + .0120), C(0, 0, 1), r, BRAID);
            Beam(m, C(0, .5650, .0400), C(.3340, .0130, .0420), C(.34, .180, .070), 5, 3); Beam(m, C(0, .5650, .0835), C(.3340, .0095, .0025), BRAID, 6, 1);      // the shelf
            // the opening: drapes gathered with cords, the valance under the eaves
            foreach (int s in new[] { -1, 1 })
            {
                double Wide(double t) => t < .62 ? .1150 - .0800 * Ease(0, .62, t) : .0350 + .0300 * Ease(.62, 1, t); Plate(m, 13, 9, (u, t) => C(s * (.2930 - Wide(t) * u), .8950 - .3050 * t, FRONT + .0020 + .0062 * Math.Sin(u * 2 * Math.PI * 2.5 + .6) * (t > .5 && t < .72 ? .7 : 1)), (u, t) => .0020, (u, t, up) => Lit(CLOTHRED, .92 + .22 * Math.Sin(u * 2 * Math.PI * 2.5 + .6)));
                Orb(m, C(s * .2760, .8950 - .3050 * .62, FRONT + .0040), .0225, .0085, .0130, y => Lit(BRAID, .85 + .3 * y), 12, 7); m.Stick(new[] { C(s * .2620, .7050, FRONT + .0130), C(s * .2600, .6800, FRONT + .0150), C(s * .2605, .6560, FRONT + .0140) }, new[] { .0032, .0040, .0068 }, BRAID, t => .85 + .3 * t, 7);
            }
            double[] cream = C(.88, .80, .60); Valance(m, C(-.3400, .9480, .0500), C(.3400, .9480, .0500), 7, .0980, CLOTHRED, cream); Valance(m, C(.3400, .9480, -.2900), C(-.3400, .9480, -.2900), 7, .0980, CLOTHRED, cream); foreach (int s in new[] { -1, 1 }) Valance(m, C(s * .3400, .9480, s > 0 ? .0460 : -.2860), C(s * .3400, .9480, s > 0 ? -.2860 : .0460), 3, .0880, CLOTHRED, cream);
            Scene(m);
            // the back: two curtains with a gap between them, held a little open; patches; the chest
            foreach (int s in new[] { -1, 1 })
            {
                double Part(double u, double t) => .16 * Math.Sin(Math.PI * Math.Min(1, t * 1.15)) * (1 - u); var inner = C(s * .0040, SKIRT + .0100, BACK - (s > 0 ? 0 : .0060)); var outer = C(s * X, SKIRT + .0100, BACK);
                if (s > 0) Hung(m, outer, inner, HEM, 4, .0085, .9, Red, (u, t) => -Part(1 - u, t)); else Hung(m, inner, outer, HEM, 4, .0085, .2, Red, Part);
            }
            Patch(m, C(-.2050, .2350, BACK - .0135), .0420, .0460, .12, C(.10, .23, .47), 1); Patch(m, C(.2150, .4100, BACK - .0135), .0370, .0340, -.16, C(.86, .60, .16), 2); Patch(m, C(-.1550, .4550, BACK - .0135), .0260, .0300, -.10, C(.22, .40, .12), 3); Ornaments.Bar(m, C(-.3080, .5620, BACK), C(.3080, .5620, BACK), .0085, C(.30, .155, .060), 8);
            PuppetChest(m, C(.1700, 0, -.3750));
            Plate(m, 8, 4, (s, t) => { double w = .0270 * (1 - s * .999); return C(.0050 + .1050 * s, 1.2150 + .0070 * Math.Sin(s * 5) + w * (1 - 2 * t), -.1200 + .0090 * Math.Sin(s * 6.5)); }, (s, t) => .0016, (s, t, up) => Lit(BRAID, .92 + .14 * Math.Sin(s * 6.5)));      // the pennant
        }

        static void Patch(Sculpt m, double[] o, double hx, double hy, double turn, double[] c, int seed)
        {
            double co = Math.Cos(turn), si = Math.Sin(turn); double[] At(double x, double y, double z) => C(o[0] + x * co - y * si, o[1] + x * si + y * co, o[2] + z); Plate(m, 4, 4, (s, t) => { double x = (s * 2 - 1) * hx, y = (1 - t * 2) * hy; return At(x, y, .0040 * Math.Sin(s * 5 + seed)); }, (s, t) => .0018, (s, t, up) => Lit(c, .90 + .2 * Sculpt.Dice(s * 7 + t * 3, seed)));
            for (int k = 0; k < 12; k++) { double u = (k % 3 - 1) * .62; int side = k / 3; var p = side == 0 ? C(u * hx, hy, 0) : side == 1 ? C(u * hx, -hy, 0) : side == 2 ? C(hx, u * hy, 0) : C(-hx, u * hy, 0); var n = side < 2 ? C(0, 1, 0) : C(1, 0, 0); m.Stick(new[] { At(p[0] - n[0] * .0060, p[1] - n[1] * .0060, -.0065), At(p[0] + n[0] * .0060, p[1] + n[1] * .0060, -.0065) }, new[] { .0013, .0013 }, C(.92, .86, .70), t => 1, 4); }
        }

        // what is painted on the cloth behind the puppets: hills, two houses with light in their windows, firs, the moon and stars; its back is plain lining with a moon that shines through
        static void Scene(Sculpt m)
        {
            const double Z = -.1100; double Hill(double x) => .6350 + .0230 * Math.Sin(x * 13 + .8) + .0100 * Math.Sin(x * 31); Ornaments.Bar(m, C(-.3080, .8800, Z), C(.3080, .8800, Z), .0075, C(.30, .155, .060), 8);
            Plate(m, 30, 18, (s, t) => C(-.2950 + .5900 * s, .8770 - .3170 * t, Z + .0040 * Math.Sin(s * 2 * Math.PI * 5)), (s, t) => .0020, (s, t, up) => { double x = -.2950 + .5900 * s, y = .8770 - .3170 * t; if (up > 0) return Lit(NIGHTSKY, 1.35 + .25 * Math.Sin(s * 2 * Math.PI * 5)); return y < Hill(x) - .030 ? C(.055, .170, .050) : y < Hill(x) ? C(.080, .230, .070) : Lit(Mix(C(.100, .130, .360), NIGHTSKY, Ease(.640, .860, y)), 1 + .08 * Math.Sin(s * 2 * Math.PI * 5)); });
            Disc(m, C(-.1500, .8050, Z + .0065), C(0, 0, 1), .0290, C(.94, .88, .62)); Disc(m, C(-.1390, .8110, Z + .0082), C(0, 0, 1), .0235, Lit(NIGHTSKY, 1.15)); foreach (var (x, y, r) in new[] { (.0450, .8300, .0130), (.1900, .7700, .0140), (-.0400, .7650, .0100), (.1150, .8150, .0085), (-.2300, .7450, .0095), (.2450, .8350, .0090), (-.0700, .8400, .0080), (.0600, .7450, .0080) }) Starlet(m, C(x, y, Z + .0070), C(0, 0, 1), r, C(.95, .78, .28));
            foreach (var (x, y, w, wall, roof) in new[] { (-.1950, .6260, .0300, C(.74, .62, .44), C(.48, .100, .050)), (.1850, .6320, .0340, C(.62, .44, .26), C(.12, .25, .42)) })
            {
                Beam(m, C(x, y, Z + .0100), C(w, w * .72, .0040), wall, 7, 1, .2); Plate(m, 2, 2, (s, t) => C(x + (s * 2 - 1) * w * 1.28 * t, y + w * .72 + w * 1.05 * (1 - t), Z + .0110), (s, t) => .0040, (s, t, up) => roof); foreach (int s in new[] { -1, 1 }) Beam(m, C(x + s * w * .45, y, Z + .0148), C(w * .20, w * .26, .0012), C(.98, .74, .22), 9, 1, .1);
            }
            foreach (var (x, y, h) in new[] { (-.1000, .6050, .0900), (-.0550, .5950, .0700), (.0950, .6000, .1000), (.2600, .6050, .0800), (-.2650, .6000, .0850) }) for (int k = 0; k < 3; k++) { double b = y + h * .27 * k, w = h * (.30 - .07 * k); Plate(m, 2, 2, (s, t) => C(x + (s * 2 - 1) * w * t, b + h * .46 * (1 - t), Z + .0090 + .0014 * k), (s, t) => .0014, (s, t, up) => C(.030, .120 + .02 * k, .052)); }
        }

        // the chest behind the theatre: its lid leans back, a fox and a roll of cloth look out of it
        static void PuppetChest(Sculpt m, double[] o)
        {
            double[] wood = C(.40, .215, .085), blue = C(.09, .24, .42); const double W = .1050, D = .0560, H = .0420; double y = o[1] + H + .0060; foreach (int s in new[] { -1, 1 }) { Beam(m, C(o[0], y, o[2] + s * (D - .0060)), C(W, H, .0060), blue, 11 + s, 2); Beam(m, C(o[0] + s * (W - .0060), y, o[2]), C(.0060, H, D - .0120), blue, 15 + s, 2); } Beam(m, C(o[0], o[1] + .0120, o[2]), C(W - .0080, .0060, D - .0080), Lit(wood, .5), 19, 2);
            foreach (int s in new[] { -1, 1 }) { Beam(m, C(o[0] + s * .0650, y, o[2] - D - .0004), C(.0090, H + .0012, .0020), BRAID, 21 + s, 1); Starlet(m, C(o[0], y, o[2] - D - .0012), C(0, 0, -1), .0230, C(.93, .85, .62)); }
            Posed(m, C(o[0], o[1] + 2 * H + .0060, o[2] + D - .0040), C(0, 1, .42), C(0, -.42, 1), q => { Beam(q, C(0, D * .92, .0040), C(W + .0040, D * .94, .0060), blue, 23, 3); foreach (int s in new[] { -1, 1 }) Beam(q, C(s * .0650, D * .92, -.0030), C(.0085, D * .90, .0020), BRAID, 25 + s, 1); });
            // the fox
            double[] fox = C(.72, .235, .030), pale = C(.92, .84, .70), ink = C(.020, .015, .012); var f = C(o[0] - .0420, o[1] + 2 * H + .0300, o[2] - .0060); Orb(m, f, .0320, .0290, .0290, u => fox, 14, 9); Orb(m, Plus(f, C(0, -.0090, -.0240), 1), .0145, .0110, .0200, u => u > .62 ? fox : pale, 11, 7); Orb(m, Plus(f, C(0, -.0060, -.0440), 1), .0050, .0045, .0045, u => ink, 8, 5);
            foreach (int s in new[] { -1, 1 }) { Orb(m, Plus(f, C(s * .0130, .0060, -.0250), 1), .0036, .0042, .0036, u => ink, 8, 5); Plate(m, 3, 3, (u, t) => Plus(f, C(s * (.0170 + (u * 2 - 1) * .0125 * t), .0480 - .0300 * t, -.0020), 1), (u, t) => .0034, (u, t, up) => t < .34 ? ink : fox); } Orb(m, Plus(f, C(0, -.0340, .0020), 1), .0300, .0170, .0260, u => C(.09, .33, .16), 12, 6);
            // the roll of striped cloth, a rattle
            Posed(m, C(o[0] + .0180, o[1] + 2 * H + .0060, o[2] + .0040), C(1, .28, 0), null, q => Turn(q, new[,] { { 0, 0 }, { .0190, 0 }, { .0210, .0040 }, { .0210, .0200 }, { .0210, .0200 }, { .0210, .0400 }, { .0210, .0400 }, { .0210, .0620 }, { .0210, .0620 }, { .0190, .0800 }, { 0, .0800 } }, 13, (k, w) => k < 1 || k > 9 ? Lit(cream2, .8) : k / 2 % 2 == 0 ? CLOTHRED : cream2));
        }
        static readonly double[] cream2 = { .88, .80, .60 };

        internal const double RODY = .8420, RODZ = -.4700;
        // the stage: a curtain on rings, the sun on both its sides, shells with candles
        internal static void StageCloth(Sculpt m)
        {
            Ornaments.Bar(m, C(-.4300, RODY, RODZ), C(.4300, RODY, RODZ), .0090, C(.30, .155, .060), 9); foreach (int s in new[] { -1, 1 }) Orb(m, C(s * .4400, RODY, RODZ), .0170, .0170, .0170, y => BRAID, 11, 7);
            for (int k = 0; k < 9; k++) { double x = -.3750 + .7500 * k / 8; Posed(m, C(x, RODY, RODZ), C(1, 0, 0), null, q => Turn(q, new[,] { { .0125, -.0030 }, { .0150, 0 }, { .0125, .0030 }, { .0100, 0 }, { .0125, -.0030 } }, 8, (a, w) => BRAID)); }
            Hung(m, C(-.3850, RODY - .0140, RODZ), C(.3850, RODY - .0140, RODZ), .1240, 9, .0068, .3, (s, t, lit) => { double e = Math.Min(s, 1 - s) * .770, u = t * .7040, v = .7040 - u; double q = Math.Min(e, Math.Min(u, v)); return q > .0220 && q < .0480 || v < .0160 ? Lit(BRAID, lit) : Lit(CURTAINTEAL, lit * 1.08); });
            foreach (int s in new[] { 1, -1 }) SunFace(m, C(0, .5300, RODZ + s * .0125), C(0, 0, s)); foreach (int s in new[] { 1, -1 }) foreach (int e in new[] { -1, 1 }) foreach (double y in new[] { .7000, .2900 }) Starlet(m, C(e * .2700, y, RODZ + s * .0115), C(0, 0, s), .0300, BRAID);
            for (int k = 0; k < 4; k++)
            {
                double x = Nooks.FootX(k); Posed(m, C(x, .1120, Nooks.FOOT_Z), C(0, 1, 0), null, q => { Turn(q, new[,] { { .0160, 0 }, { .0185, .0040 }, { .0185, .0040 }, { 0, .0040 } }, 12, (a, w) => C(.58, .40, .14)); Turn(q, new[,] { { .0060, .0040 }, { .0060, .0200 }, { .0040, .0215 }, { 0, .0205 } }, 9, (a, w) => C(.93, .89, .76)); });
                Plate(m, 9, 4, (s, t) => { double a = Math.PI * (s - .5) * .98; return C(x + .0200 * Math.Sin(a), .1150 + .0340 * t * (1 - .18 * Math.Abs(Math.Sin(a)) + .05 * Math.Cos(9 * a)), -.0480 + .0200 * Math.Cos(a)); }, (s, t) => .0014, (s, t, up) => Lit(C(.80, .56, .20), .92 + .2 * Math.Cos(s * 9 * Math.PI)));
            }
        }

        static void SunFace(Sculpt m, double[] o, double[] up) => Posed(m, o, up, C(0, 1, 0), q =>
        {
            for (int k = 0; k < 16; k++) { double a = 2 * Math.PI * k / 16, l = k % 2 == 0 ? .1500 : .1180, w = k % 2 == 0 ? .0210 : .0160; double cs = Math.Cos(a), sn = Math.Sin(a); Plate(q, 2, 3, (s, t) => { double r = .0720 + (l - .0720) * t, e = (s * 2 - 1) * w * (1 - t * .97); return C(cs * r - sn * e, .0010, sn * r + cs * e); }, (s, t) => .0022, (s, t, v) => k % 2 == 0 ? BRAID : C(.86, .36, .050)); }
            Turn(q, new[,] { { .0820, -.0014 }, { .0820, .0030 }, { .0820, .0030 }, { .0720, .0060 }, { .0400, .0110 }, { 0, .0125 } }, 28, (k, w) => k < 4 ? Lit(BRAID, k < 2 ? .85 : 1.05) : C(.95, .70, .16)); double[] ink = C(.30, .080, .020); foreach (int s in new[] { -1, 1 }) { Orb(q, C(s * .0270, .0105, .0170), .0060, .0040, .0085, y => ink, 9, 5); Orb(q, C(s * .0450, .0085, -.0080), .0120, .0030, .0090, y => C(.90, .34, .080), 10, 5); }
            q.Stick(new[] { C(-.0290, .0110, -.0170), C(-.0150, .0125, -.0290), C(0, .0130, -.0330), C(.0150, .0125, -.0290), C(.0290, .0110, -.0170) }, new[] { .0016, .0036, .0042, .0036, .0016 }, ink, t => 1, 6);
        });

        // the explorers' tent: seams along its ridges, a painted hem, a compass rose, ropes to their pegs, a pennant over the poles, a pack and a lantern before it. The page's canvas stays under them:
        // six faces between ridges at every 60 degrees round (-.3, -.15), .78 wide and .95 high.
        internal static void CampTent(Sculpt m)
        {
            const double CX = -.3000, CZ = -.1500, R = .7800, H = .9500; double[] canvas = C(.70, .60, .42), rope = C(.62, .47, .26), teal = C(.040, .245, .270), ochre = C(.62, .235, .055);
            double[] Ridge(int k, double y, double fore = 0) { double a = k * Math.PI / 3, r = R * (1 - y / H) + fore; return C(CX + r * Math.Sin(a), y, CZ + r * Math.Cos(a)); }
            double[] Side(int k, double s, double y, double fore) { var p = Ridge(k, y); var q = Ridge(k + 1, y); double a = (k + .5) * Math.PI / 3, w = R * Math.Cos(Math.PI / 6), l = Math.Sqrt(H * H + w * w); return C(p[0] + (q[0] - p[0]) * s + Math.Sin(a) * H / l * fore, y + w / l * fore, p[2] + (q[2] - p[2]) * s + Math.Cos(a) * H / l * fore); }
            for (int k = 1; k < 6; k++) m.Stick(new[] { Ridge(k, .0100, .0020), Ridge(k, .3200, .0030), Ridge(k, .6400, .0030), Ridge(k, .9100, .0040) }, new[] { .0105, .0095, .0090, .0085 }, canvas, t => .74 + .06 * Math.Sin(t * 60), 6);
            for (int k = 0; k < 6; k++)
            {
                bool left = k == 5, right = k == 0; double s0 = right ? .56 : 0, s1 = left ? .44 : 1; int teeth = (int)Math.Round(9 * (s1 - s0)); double[] On(double s, double t, double fore) => Side(k, s0 + (s1 - s0) * s, .0060 + .1240 * (1 - t), fore);
                Plate(m, teeth * 2, 4, (s, t) => On(s, t, .0060), (s, t) => .0014, (s, t, up) => t > .74 ? teal : t < .12 ? Lit(teal, 1.2) : Lit(canvas, 1.04)); for (int g = 0; g < teeth; g++) Plate(m, 2, 2, (s, t) => On((g + .5 + (s - .5) * .80 * t) / teeth, .20 + .50 * t, .0086), (s, t) => .0008, (s, t, up) => ochre);
            }
            // the rose on the left of the way in: eight points round a ring
            { var o = Side(5, .40, .4300, .0070); double a = 5.5 * Math.PI / 3, w = R * Math.Cos(Math.PI / 6), l = Math.Sqrt(H * H + w * w); var n = C(Math.Sin(a) * H / l, w / l, Math.Cos(a) * H / l); Posed(m, o, n, C(0, 1, 0), q => Rose8(q, .1050, teal, ochre)); }
            // the ropes and their pegs, each with its runner
            for (int k = 1; k < 6; k++)
            {
                var top = Ridge(k, .5200, .0060); var peg = Ridge(k, 0, k > 3 ? .0350 : .0600); var foot = C(peg[0], .0300, peg[2]); var mid = C((top[0] + foot[0]) / 2, (top[1] + foot[1]) / 2 - .0060, (top[2] + foot[2]) / 2); m.Stick(new[] { top, mid, foot }, new[] { .0048, .0048, .0048 }, rope, t => .86 + .2 * Math.Sin(t * 90), 6);
                double sx = Math.Sin(k * Math.PI / 3), sz = Math.Cos(k * Math.PI / 3); Ornaments.Bar(m, C(peg[0] + sx * .0080, -.0100, peg[2] + sz * .0080), C(peg[0] + sx * .0240, .0460, peg[2] + sz * .0240), .0095, C(.34, .180, .070), 7); Orb(m, Mix(mid, foot, .35), .0120, .0120, .0120, y => C(.40, .215, .085), 9, 6); Orb(m, top, .0130, .0130, .0130, y => rope, 9, 6);
            }
            // where the poles meet: a leather cap, their ends, the pennant
            Posed(m, C(CX, .8700, CZ), C(0, 1, 0), null, q => Turn(q, new[,] { { .0880, -.0100 }, { .0900, .0010 }, { .0560, .0420 }, { .0300, .0760 }, { .0230, .1000 }, { .0230, .1000 }, { .0150, .1040 }, { 0, .1040 } }, 18, (k, w) => Lit(C(.34, .170, .065), .85 + .2 * Math.Sin(w * 6) + (k == 0 ? -.2 : 0))));
            for (int k = 0; k < 3; k++) { double a = 1.2 + 2.1 * k; Ornaments.Bar(m, C(CX - Math.Sin(a) * .0060, .9300, CZ - Math.Cos(a) * .0060), C(CX + Math.Sin(a) * .0480, 1.0850 + .0200 * k, CZ + Math.Cos(a) * .0480), .0105, C(.30, .165, .065), 8); }
            Ornaments.Bar(m, C(CX, .9300, CZ), C(CX, 1.3000, CZ), .0095, C(.30, .165, .065), 8); Orb(m, C(CX, 1.3080, CZ), .0160, .0160, .0160, y => BRAID, 10, 7);
            Plate(m, 12, 6, (s, t) => C(CX + .0060 + .2300 * s, 1.2300 + .0090 * Math.Sin(s * 5.5) * s + .0580 * (1 - .92 * s) * (1 - 2 * t), CZ + .0180 * Math.Sin(s * 7) * (.3 + s)), (s, t) => .0017, (s, t, up) => Lit(Math.Abs(t - .5) < .12 ? C(.90, .82, .62) : ochre, .92 + .14 * Math.Cos(s * 7)));
            // before the tent: the pack with its rolled blanket and the lantern, on the crate
            Ornaments.Put(m, TravelPack, C(-.8250, .0480, .3950), 1.30, Math.PI + .25); Ornaments.Put(m, WatchLamp, C(-.6600, .3715, .6300), 1.70, .3);
        }

        // a compass rose laid flat: long points to the four quarters, short ones between them, a ring
        static void Rose8(Sculpt q, double r, double[] one, double[] other)
        {
            Turn(q, new[,] { { r * .74, .0010 }, { r * .74, .0024 }, { r * .66, .0024 }, { r * .66, .0010 } }, 32, (k, w) => one); foreach (int layer in new[] { 0, 1 }) for (int k = 0; k < 4; k++)
            {
                double a = Math.PI / 2 * k + (layer == 0 ? Math.PI / 4 : 0), l = layer == 0 ? r * .62 : r, w = layer == 0 ? r * .15 : r * .19, y = .0030 + .0022 * layer, cs = Math.Cos(a), sn = Math.Sin(a); foreach (int s in new[] { -1, 1 }) Plate(q, 2, 2, (u, t) => { double e = s * w * u * (t < .5 ? t * 2 * .999 + .001 : 1.001 - (t - .5) * 2), d = l * (t < .5 ? t * 2 * .22 : .22 + (t - .5) * 2 * .78); return C(cs * d - sn * e, y, sn * d + cs * e); }, (u, t) => .0011, (u, t, up) => s > 0 ? one : layer == 0 ? C(.88, .80, .60) : other);
            }
            Orb(q, C(0, .0070, 0), r * .10, .0040, r * .10, y => BRAID, 10, 5);
        }
    }
}
