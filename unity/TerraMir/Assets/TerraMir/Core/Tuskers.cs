// Step U1158 (Core/Flesh): the warthog of one skin, with the warts, the flat snout and the mane of its own.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        internal static Func<double, double, double, double> WarthogField()
        {
            var trunk = Along(new[,] { { -.158, .210, .060, .062, .066 }, { -.110, .204, .078, .080, .082 }, { -.010, .200, .086, .086, .094 }, { .085, .208, .086, .093, .099 }, { .135, .216, .078, .086, .092 }, { .168, .220, .060, .066, .072 } }); Sinew[] haunch = Sinews(C2(.0400, .2060, -.1440, .0560), C2(.0600, .1760, -.1480, .0450), C2(.0650, .1460, -.1500, .0330)), blade = Sinews(C2(.0400, .2060, .1240, .0520), C2(.0600, .1740, .1460, .0420), C2(.0650, .1460, .1500, .0320));
            return (x, y, z) => { x = Math.Abs(x); return Melted(trunk(x, y, z), Far(z < 0 ? haunch : blade, x, y, z, .010), .026); };
        }
        static double[] Mudded(double[] p, double seed) => Mix(WHIDE, WPALE, .28 * Sculpt.Dice(Math.Floor(p[2] * 90) + 31 * Math.Floor(p[1] * 90) + (p[0] > 0 ? 7 : 0), seed));
        static void WarthogBody(Sculpt m)
        {
            var field = WarthogField(); Flesh(m, field, C(-.115, .095, -.235), C(.115, .325, .250), .0145, (p, n) => Mix(Mudded(p, 441), WPALE, .6 * Ease(.2, .9, -n[1])), (p, n) => Open(field, p, n, .040, .74));
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 4; k++) { const int N = 8; var from = new double[N][]; var way = new double[N][]; var wide = new double[N]; for (int q = 0; q < N; q++) { double t = q / (N - 1.0), a = .62 - 1.15 * t; from[q] = C(0, .205, .058 + .026 * k + .010 * Math.Sin(t * 3)); way[q] = C(Math.Cos(a) * s, Math.Sin(a), 0); wide[q] = .0019 * Math.Sin(Math.PI * Math.Min(1, .08 + t * .9)) + .0002; } Ribbon(m, field, from, way, wide, C(.105, .076, .058), .0010); }
            Shag(m, field, -.150, .200, .130, .210, -.5, 1.1, 110, .024, .0016, p => Mix(WHIDE, WHAIR, .55), 445, .9, .22);
            for (int k = 0; k < 130; k++) { double t = k / 129.0, z = .185 - .350 * t, tall = k < 64 ? 1 : 1 - .62 * (k - 64) / 65.0; double[] p = Skin(field, C(0, .200, z), C(0, 1, z > .15 ? .5 * Ease(.15, .185, z) : 0)); int s = k % 2 * 2 - 1; Lock(m, C(s * .006 * Sculpt.Dice(k, 451), p[1] - .004, p[2]), Sculpt.Unit(C(s * (.15 + .75 * Sculpt.Dice(k, 452)), .62, -.75)), C(s, .25, 0), (.062 + .022 * Sculpt.Dice(k, 453)) * tall, .0054, Mix(WHAIR, C(.17, .095, .045), Sculpt.Dice(k, 454)), .9 + .3 * Sculpt.Dice(k, 455), .30, true); }
        }
        internal static Func<double, double, double, double> WarthogSkull()
        {
            Sinew poll = new Sinew(0, -.0020, -.0340, .0600, 0, -.0080, .0300, .0640), cheek = new Sinew(.0300, -.0160, .0050, .0450, .0300, -.0300, .0520, .0400), snout = new Sinew(0, -.0300, .0600, .0520, 0, -.0610, .1780, .0330), side = new Sinew(.0180, -.0430, .0900, .0330, .0140, -.0640, .1800, .0270), jaw = new Sinew(0, -.0560, .0500, .0400, 0, -.0800, .1520, .0200), brow = new Sinew(.0440, .0260, .0560, .0170, .0430, .0180, .0900, .0130), wart = new Sinew(.0640, -.0220, .0820, .0140, .0790, -.0270, .0900, .0110), low = new Sinew(.0440, -.0440, .1420, .0110, .0560, -.0450, .1480, .0080);
            return (x, y, z) => { x = Math.Abs(x); double h = Melted(Melted(poll.Far(x, y, z), cheek.Far(x, y, z), .024), Melted(Melted(snout.Far(x, y, z), side.Far(x, y, z), .016), jaw.Far(x, y, z), .014), .028); return Melted(Melted(h, brow.Far(x, y, z), .014), Math.Min(wart.Far(x, y, z), low.Far(x, y, z)), .008); };
        }
        static void WarthogHead(Sculpt m)
        {
            var field = WarthogSkull(); double[] disc = C(.36, .215, .18); Flesh(m, field, C(-.102, -.118, -.102), C(.102, .072, .222), .0098, (p, n) => { var c = Mix(Mudded(p, 443), WPALE, .4 * Ease(.12, .19, p[2])); return Mix(c, C(.110, .080, .062), .6 * Math.Max(Ease(.066, .080, Math.Abs(p[0])) * Ease(.060, .075, p[2]), Ease(.047, .056, Math.Abs(p[0])) * Ease(.125, .138, p[2]))); }, (p, n) => Open(field, p, n, .018, .76));
            Ball(m, 0, -.0640, .2060, .0400, .0350, .0110, disc); foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .0140 * s, -.0620, .2162, .0062, .0082, .0036, INK); m.Stick(new[] { C(.0360 * s, -.0760, .165), C(.0600 * s, -.0770, .176), C(.0770 * s, -.0560, .182), C(.0780 * s, -.0260, .177), C(.0660 * s, -.0040, .166) }, new[] { .0100, .0096, .0080, .0056, .0014 }, C(.90, .84, .70), t => .84 + .18 * t, 9); m.Stick(new[] { C(.0360 * s, -.0880, .158), C(.0540 * s, -.0810, .166), C(.0640 * s, -.0640, .168) }, new[] { .0066, .0054, .0012 }, C(.88, .80, .64), t => 1, 7);
                var lip = new double[6][]; for (int k = 0; k < 6; k++) { double t = k / 5.0; lip[k] = Skin(field, C(0, -.0680 - .0120 * t, .0800 + .0880 * t), C(s, -.12, .05)); } m.Stick(lip, new[] { .0006, .0018, .0022, .0022, .0018, .0006 }, C(.040, .026, .020), t => 1, 4);
                for (int k = 0; k < 14; k++) { var p = Skin(field, C(0, -.0400 - .0012 * k % .010, .0200 + .0064 * k), C(s, -.42, 0)); Lock(m, C(p[0] - .003 * s, p[1], p[2]), Sculpt.Unit(C(s * (.55 + .2 * Sculpt.Dice(k, 461)), -.62, -.30)), C(s * .5, .8, 0), .036 + .010 * Sculpt.Dice(k, 462), .0042, C(.74, .66, .54), .85 + .3 * Sculpt.Dice(k, 463), .20, true); }
            }
            Peepers(m, field, C(.0200, .0190, .0800), C(.92, .16, .26), .0088, null, 0, WHIDE); Ears(m, C(.0420, .0400, -.0060), C(.62, 1, -.25), C(.30, 0, 1), .056, .0190, WHIDE, C(.30, .20, .165));
            for (int k = 0; k < 36; k++) { int s = k % 2 * 2 - 1; double z = .036 - .0028 * k; var p = Skin(field, C(0, 0, Math.Max(-.050, z)), C(0, 1, 0)); Lock(m, C(s * .012 * Sculpt.Dice(k, 465), p[1] - .004, z), Sculpt.Unit(C(s * (.2 + .7 * Sculpt.Dice(k, 467)), .75, -.70)), C(s, .25, 0), .044 + .012 * Sculpt.Dice(k, 468), .0050, Mix(WHAIR, C(.17, .095, .045), Sculpt.Dice(k, 469)), .9 + .3 * Sculpt.Dice(k, 470), .28, true); }
        }
        static void WarthogLeg(Sculpt m) => Stride(m, WLEG, y => Mix(WHIDE, WPALE, .25 * Ease(-.06, -.12, y)), C(.035, .026, .020), true, .80);
    }
}
