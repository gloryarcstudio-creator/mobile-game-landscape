// Step U1159 (Core/Flesh): the rhinoceros of one skin: folds that lie in the hide itself, a square lip, two horns on their pads.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // a fold: a groove across the hide, deepest where along = 0
        static double Groove(double along, double wide, double deep) => deep * Math.Exp(-along * along / (wide * wide));
        static double RhinoFold(double x, double y, double z)
        {
            double up = y - .300; return Math.Max(Math.Max(Groove(z - .088 - .9 * up * up - .10 * up, .0150, 1), Groove(z + .098 + 1.2 * up * up + .12 * up, .0150, 1)) * Ease(-.115, -.060, up), Math.Max(Groove(z - .176 + .30 * up, .0130, .8) * Ease(-.10, -.02, up), Groove(z - .208 + .34 * up, .0120, .7) * Ease(-.09, -.02, up) * Ease(.095, .060, up)));
        }
        internal static Func<double, double, double, double> RhinoField()
        {
            var trunk = Along(new[,] { { -.170, .300, .100, .100, .104 }, { -.115, .299, .121, .118, .122 }, { -.030, .298, .122, .117, .127 }, { .060, .300, .120, .117, .125 }, { .130, .310, .102, .113, .108 }, { .185, .320, .084, .087, .088 }, { .225, .320, .072, .070, .074 } }); Sinew[] haunch = Sinews(C2(.0560, .3000, -.1560, .0790), C2(.0760, .2500, -.1420, .0660), C2(.0800, .2100, -.1320, .0540)), blade = Sinews(C2(.0560, .3000, .1240, .0760), C2(.0760, .2460, .1300, .0640), C2(.0800, .2100, .1310, .0530));
            return (x, y, z) => { x = Math.Abs(x); return Melted(trunk(x, y, z), Far(z < 0 ? haunch : blade, x, y, z, .012), .030) + .0062 * RhinoFold(x, y, z); };
        }
        static double[] Rhinoed(double[] p, double[] n) => Mix(RGREY, RDUST, Math.Min(1, Math.Max(0, (.45 + .55 * Math.Sin(p[2] * 31 + 2 * Math.Sin(p[1] * 27)) * Math.Sin(p[1] * 23 + p[0] * 19 + 1)) * (.4 + .6 * Ease(-.3, .8, n[1])))));
        static void RhinoBody(Sculpt m)
        {
            var field = RhinoField(); Flesh(m, field, C(-.150, .125, -.285), C(.150, .450, .315), .0155, (p, n) => Mix(Rhinoed(p, n), RLINE, .62 * RhinoFold(p[0], p[1], p[2])), (p, n) => Open(field, p, n, .050, .72));
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 9; k++) { const int N = 8; var from = new double[N][]; var way = new double[N][]; var wide = new double[N]; bool hip = k > 4; double z = hip ? -.150 - .024 * (k - 5) : .052 - .032 * k, a0 = .45 - .5 * Sculpt.Dice(k, 401), a1 = -.75 - .3 * Sculpt.Dice(k, 402); for (int q = 0; q < N; q++) { double t = q / (N - 1.0), a = a0 + (a1 - a0) * t; from[q] = C(0, .300, z + .010 * Math.Sin(t * 3 + k)); way[q] = C(Math.Cos(a) * s, Math.Sin(a), hip ? -.25 * (k - 5) : 0); wide[q] = .0021 * Math.Sin(Math.PI * Math.Min(1, .06 + t * .92)) + .0002; } Ribbon(m, field, from, way, wide, Mix(RLINE, RGREY, .35), .0012); }
            var root = Skin(field, C(0, .335, -.150), C(0, .15, -1)); m.Stick(new[] { C(0, root[1], root[2] + .008), C(0, .318, root[2] - .014), C(0, .268, root[2] - .012), C(0, .242, root[2] - .009) }, new[] { .0125, .0085, .0060, .0045 }, RGREY, t => 1, 7); for (int k = 0; k < 8; k++) { double w = k * 2.4; Lock(m, C(0, .246, root[2] - .009), Sculpt.Unit(C(Math.Cos(w) * .22, -1, Math.Sin(w) * .22)), C(Math.Cos(w), 0, Math.Sin(w)), .030, .0032, INK, 1.2, 0, true); }
        }
        internal static Func<double, double, double, double> RhinoSkull()
        {
            Sinew poll = new Sinew(0, .0040, -.0340, .0640, 0, -.0060, .0200, .0660), cheek = new Sinew(.0280, -.0240, .0060, .0480, .0220, -.0560, .0640, .0400), bridge = new Sinew(0, -.0100, .0500, .0480, 0, -.0760, .1440, .0290), muzzle = new Sinew(.0120, -.0820, .1150, .0320, .0160, -.0980, .1680, .0255), chin = new Sinew(0, -.0780, .0700, .0400, 0, -.1160, .1500, .0200), brow = new Sinew(.0400, .0060, .0700, .0190, .0410, -.0060, .0960, .0150), pad = new Sinew(0, -.0640, .1500, .0290, 0, -.0660, .1540, .0280), low = new Sinew(0, -.0260, .0950, .0240, 0, -.0290, .0990, .0230);
            return (x, y, z) => { x = Math.Abs(x); double h = Melted(Melted(poll.Far(x, y, z), cheek.Far(x, y, z), .026), Melted(Melted(bridge.Far(x, y, z), muzzle.Far(x, y, z), .018), chin.Far(x, y, z), .016), .026); h = Melted(Melted(h, brow.Far(x, y, z), .014), Math.Min(pad.Far(x, y, z), low.Far(x, y, z)), .010); return h + .0040 * Math.Max(Groove(z + .010 + .4 * y, .0085, 1), Groove(z + .044 + .35 * y, .0085, 1)) * Ease(.080, .040, y); };
        }
        static void RhinoHead(Sculpt m)
        {
            var field = RhinoSkull(); double Crease1(double[] p) => Math.Max(Groove(p[2] + .010 + .4 * p[1], .0085, 1), Groove(p[2] + .044 + .35 * p[1], .0085, 1)) * Ease(.080, .040, p[1]); Flesh(m, field, C(-.098, -.158, -.118), C(.098, .088, .212), .0104, (p, n) => Mix(Mix(Rhinoed(p, n), C(.38, .31, .27), .5 * Ease(.140, .186, p[2])), RLINE, .5 * Crease1(p)), (p, n) => Open(field, p, n, .020, .76));
            double[] horn = C(.40, .34, .26); void Horn(double z, double y, double r, double high, double back) => m.Stick(new[] { C(0, y - .010, z), C(0, y + high * .22, z + .005), C(0, y + high * .42, z + .005 - back * .12), C(0, y + high * .62, z + .002 - back * .32), C(0, y + high * .82, z - back * .65), C(0, y + high, z - back * 1.1) }, new[] { r, r * .82, r * .64, r * .45, r * .26, r * .04 }, horn, t => .68 + .48 * t, 12); Horn(.1560, -.0420, .0250, .104, .016); Horn(.0980, -.0080, .0185, .060, .012);
            foreach (var h in new[] { C(.1560, -.0420, .0258), C(.0980, -.0080, .0192) }) for (int k = 0; k < 14; k++) { double w = 2 * Math.PI * k / 14; Lock(m, C(Math.Cos(w) * h[2], h[1] - .010, h[0] + Math.Sin(w) * h[2]), Sculpt.Unit(C(-Math.Cos(w) * .22, 1, -Math.Sin(w) * .22)), C(Math.Cos(w), 0, Math.Sin(w)), .022, .0056, horn, .58 + .2 * Sculpt.Dice(k, 431), 0); }
            Peepers(m, field, C(.0200, -.0140, .0880), C(.94, .14, .26), .0088, null, 0, Mix(RGREY, RDUST, .6)); foreach (int s in new[] { -1, 1 })
            {
                var nose = Skin(field, C(.0120 * s, -.0900, .1600), C(s * .62, .22, .75)); var g = Slope(field, nose); for (int k = 0; k < 2; k++) Ball(m, nose[0] - g[0] * .0046, nose[1] - g[1] * .0046 + .0008 * k, nose[2] - g[2] * .0046, .0070 - .0010 * k, .0080 - .0018 * k, .0070 - .0002 * k, k == 0 ? RLINE : INK);
                var lip = new double[7][]; for (int k = 0; k < 7; k++) { double t = k / 6.0; lip[k] = Skin(field, C(0, -.1050 - .0030 * t, .1000 + .0600 * t), C(s, -.16, 1.6 * t * t)); } m.Stick(lip, new[] { .0006, .0018, .0022, .0022, .0020, .0016, .0008 }, RLINE, t => 1, 4);
                for (int k = 0; k < 4; k++) Lock(m, C((.0610 + .0015 * k) * s, .0900, -.0085), Sculpt.Unit(C(s * (.1 + .2 * k), 1, .1)), C(0, 0, 1), .012, .0018, INK, 1, 0, true);
            }
            Ears(m, C(.0460, .0400, -.0060), C(.34, 1, -.05), C(.35, 0, 1), .056, .0185, RGREY, C(.30, .22, .19));
        }
        static void RhinoLeg(Sculpt m)
        {
            var bone = Sinews(C2(0, .0000, -.004, .0560), C2(0, -.0450, -.002, .0500), C2(0, -.0900, .001, .0425), C2(0, -.1300, .002, .0375), C2(0, -.1620, .003, .0385), C2(0, -.1850, .005, .0420), C2(0, -.2100, .006, .0425)); double Far0(double x, double y, double z) => Math.Max(Far(bone, x, y, z, .004) + .0028 * (Groove(y + .100, .0080, 1) + Groove(y + .128, .0080, 1) + Groove(y + .156, .0080, .8)) * Ease(-.02, .02, z + .02), -.1985 - y);
            int from = m.Count; Flesh(m, Far0, C(-.068, -.2100, -.072), C(.068, .062, .072), .0118, (p, n) => Mix(Rhinoed(p, n), RDUST, .5 * Ease(-.14, -.19, p[1])), (p, n) => .84 + .16 * Ease(-.1985, -.12, p[1])); for (int k = from; k < m.Count; k++) if (m.Pos[k * 3 + 1] < -.1978) m.Pos[k * 3 + 1] = -.1985; Nails(m, -.1852, .006, .0415, .0130, C(.42, .37, .30), 3);
        }
    }
}
