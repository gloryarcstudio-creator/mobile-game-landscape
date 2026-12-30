// Step U1156 (Core/Flesh): the donkey and the mouflon of one skin, on the horse's and the deer's skulls, and a hoofed leg that hangs from its hip. Before: a barrel with egg-shaped hips on tubes.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // a leg that swings by itself, its hip in 0, 0, 0; rows: how high, how far before, how thick; the last one is the hoof's sole
        static void Stride(Sculpt m, double[,] rows, Func<double, double[]> paint, double[] hoof, bool cloven, double size, Func<double[], double> border = null)
        {
            int n = rows.GetLength(0); double foot = rows[n - 1, 0], top = (cloven ? .0330 : .0380) * size, wide = 0; int last = 0; while (last < n - 1 && rows[last + 1, 0] > foot + top) last++; var joints = new double[last + 2][]; for (int k = 0; k <= last; k++) { joints[k] = C2(0, rows[k, 0], rows[k, 1], rows[k, 2]); wide = Math.Max(wide, rows[k, 2]); }
            joints[last + 1] = C2(0, foot + top * .72, rows[n - 1, 1] * .6, (cloven ? .0160 : .0150) * size); var leg = Sinews(joints); double cell = Math.Max(wide * (border != null ? .28 : .36), -foot / 40); Flesh(m, (x, y, z) => Far(leg, x, y, z, wide * .18), C(-wide * 1.25, foot + top * .72, -wide * 1.8), C(wide * 1.25, rows[0, 0] + wide * 1.3, wide * 1.8), cell, (p, g) => paint(p[1]), null, border);
            int from = m.Count; if (cloven) Cloven(m, 0, rows[n - 1, 1] - .0030 * size, hoof, size); else Hoof(m, 0, rows[n - 1, 1] - .0070 * size, hoof, size); for (int k = from; k < m.Count; k++) m.Pos[k * 3 + 1] += foot;
        }

        // ---- the donkey with its baskets; its cloth lies on the hide it always lay on
        static readonly double[,] OSLHIDE = { { -.181, .267, .026, .030, .036 }, { -.165, .265, .051, .050, .054 }, { -.100, .261, .0630, .057, .064 }, { .000, .255, .0600, .056, .062 }, { .090, .257, .0620, .060, .066 }, { .145, .269, .0510, .054, .058 }, { .181, .286, .0350, .038, .042 } };
        internal static Func<double, double, double, double> DonkeyField()
        {
            var trunk = Along(new[,] { { -.140, .264, .045, .047, .050 }, { -.100, .261, .0600, .054, .061 }, { .000, .255, .0580, .054, .060 }, { .090, .257, .0590, .058, .064 }, { .130, .267, .0510, .054, .058 }, { .155, .280, .0380, .042, .046 } }); Sinew[] haunch = Sinews(C2(.0250, .2700, -.1200, .0420), C2(.0370, .2350, -.1100, .0350), C2(.0400, .1950, -.1000, .0255)), blade = Sinews(C2(.0260, .2720, .1080, .0370), C2(.0370, .2300, .1060, .0320), C2(.0400, .1950, .1000, .0250));
            return (x, y, z) => { x = Math.Abs(x); return Melted(trunk(x, y, z), Far(z < 0 ? haunch : blade, x, y, z, .008), .020); };
        }
        static void DonkeySkin(Sculpt m)
        {
            // the cross on its back: a stripe along the spine, another down both shoulders
            double Cross(double[] p) { double x = Math.Abs(p[0]); if (p[1] < .245) return -.01; double spine = .0062 - x, bar = p[1] > .262 ? .0060 - Math.Abs(p[2] - .1080 - .25 * (.300 - p[1])) : -.01; return Math.Max(p[1] > .28 ? spine : -.01, bar); }
            var field = DonkeyField(); Flesh(m, field, C(-.086, .160, -.210), C(.086, .345, .222), .0135, (p, n) => Cross(p) > 0 ? OSLDARK : Mix(OSLFUR, OSLPALE, Ease(.55, .90, -n[1]) * Ease(.050, .030, Math.Abs(p[0]))), (p, n) => Open(field, p, n, .034, .72), Cross);
        }
        const double OSLSIZE = .90, OSLTILT = .23; static double[] OslPoll() => C(0, .1640, .0800);
        static void DonkeyHead(Sculpt m)
        {
            double[,] rows = { { -.018, -.018, .030, .036, .042 }, { .016, .042, .0275, .033, .037 }, { .048, .100, .0250, .029, .031 }, { .072, .146, .0230, .024, .025 } }; var neck = new Hide(rows); var throat = Along(rows); var skull = EquineSkull(OslPoll(), OSLSIZE, OSLTILT, out var T); double Field(double x, double y, double z) => Melted(skull(x, y, z), throat(x, y, z), .024);
            double[] dusk = C(.085, .072, .066), brow = T(0, .196, .127); double End(double[] p) => (p[2] - brow[2]) * .80 - (p[1] - brow[1]) * .60;       // how far down the face
            double[] Coat(double[] p, double[] n) { double e = End(p); var c = Mix(OSLFUR, OSLPALE, .7 * Ease(.4, .9, -n[1])); if (p[1] < .03 || p[2] < .055) return c; c = Mix(c, OSLPALE, Ease(.044, .066, e)); double y = p[1] - brow[1], z = p[2] - brow[2]; return Mix(c, OSLPALE, Ease(.0190, .0115, Math.Sqrt(y * y + z * z)) * Ease(.014, .020, Math.Abs(p[0]))); }
            Flesh(m, Field, C(-.056, -.075, -.075), C(.056, .080, .110), .0140, Coat); Flesh(m, Field, C(-.050, .058, -.006), C(.050, .216, .248), .0092, Coat, (p, n) => Open(Field, p, n, .016, .80)); EquineFace(m, Field, T, OSLSIZE, dusk);
            // the halter: a band over the nose, a strap up both cheeks, rings where they meet
            var knot = new double[2][]; var band = new double[19][]; for (int k = 0; k <= 18; k++) { double w = 2 * Math.PI * k / 18; double[] a = T(0, .1520, .1950), b = T(Math.Cos(w), .1520 + Math.Sin(w) * .93, .1950 + Math.Sin(w) * .37); var g = Sculpt.Unit(C(b[0] - a[0], b[1] - a[1], b[2] - a[2])); var p = Skin(Field, a, g); band[k] = C(p[0] + g[0] * .0010, p[1] + g[1] * .0010, p[2] + g[2] * .0010); if (k == 0) knot[0] = band[0]; if (k == 9) knot[1] = band[9]; }
            m.Stick(band, Even(19, .0034), OSLRED, t => 1, 6); for (int side = 0; side < 2; side++) { int s = side == 0 ? 1 : -1; var strap = new double[7][]; for (int k = 0; k < 7; k++) { double t = k / 6.0; var a = T(0, .1520 + .0480 * t, .1950 - .1080 * t); var p = Skin(Field, a, C(s, 0, 0)); strap[k] = C(p[0] + .0010 * s, p[1], p[2]); } strap[0] = knot[side]; m.Stick(strap, Even(7, .0030), OSLRED, t => 1, 6); Ball(m, knot[side][0] + .0015 * s, knot[side][1], knot[side][2], .0030, .0056, .0056, C(.75, .56, .16)); }
            Ears(m, C(.0190, .1850, .0720), C(.27, 1, -.02), C(.18, 0, 1), .102, .0195, OSLFUR, C(.55, .45, .39)); for (int k = 0; k < 44; k++) { double u = .1 + 2.9 * k / 43; double[] p = neck.At(u, Math.PI / 2); int s = k % 2 * 2 - 1; Lock(m, C(s * .003, p[1] - .002, p[2] + .003), Sculpt.Unit(C(s * .12, .55, -1)), C(s, .2, 0), .027, .0060, OSLDARK, .9 + .5 * Sculpt.Dice(k, 825), 0, true); }
            var top = Skin(Field, C(0, .150, .078), C(0, 1, 0)); for (int k = 0; k < 9; k++) Lock(m, C((k - 4) * .0022, top[1] - .001, top[2]), Sculpt.Unit(C((k - 4) * .09, .10, 1)), C(0, 1, -.1), .030, .0052, OSLDARK, 1.2, .6, true);
        }

        // ---- the mouflon: a pale saddle on a russet coat, white stockings
        static Sinew[] MflFore() => Sinews(C2(.0220, .2560, .1000, .0310), C2(.0310, .2080, .1070, .0235), C2(.0350, .1600, .1110, .0158), C2(.0350, .1240, .1120, .0132), C2(.0350, .1020, .1125, .0138), C2(.0350, .0700, .1105, .0098), C2(.0350, .0440, .1100, .0094), C2(.0350, .0310, .1110, .0118), C2(.0350, .0200, .1125, .0100));
        static Sinew[] MflHind() => Sinews(C2(.0220, .2600, -.1060, .0350), C2(.0310, .2120, -.1040, .0270), C2(.0350, .1660, -.1080, .0188), C2(.0350, .1370, -.1180, .0140), C2(.0350, .1160, -.1210, .0135), C2(.0350, .0760, -.1155, .0100), C2(.0350, .0450, -.1110, .0094), C2(.0350, .0310, -.1100, .0118), C2(.0350, .0200, -.1080, .0100));
        internal static Func<double, double, double, double> MouflonField()
        {
            var trunk = Along(new[,] { { -.138, .262, .038, .041, .045 }, { -.080, .258, .0500, .053, .056 }, { .000, .256, .0485, .051, .056 }, { .080, .263, .0490, .056, .062 }, { .120, .277, .0400, .048, .054 }, { .142, .290, .0310, .037, .043 } }); return Fourfooted(trunk, Sinews(C2(.0180, .2660, -.1160, .0370), C2(.0270, .2260, -.1080, .0310)), MflHind(), Sinews(C2(.0180, .2660, .0980, .0330), C2(.0270, .2200, .1060, .0270)), MflFore(), .020, .004);
        }
        static void MouflonBody(Sculpt m)
        {
            var field = MouflonField(); double Saddle(double[] p) { double a = Math.Atan2(p[1] - .256, Math.Abs(p[0])), z = (p[2] + .036 + .010 * Math.Sin(a * 5)) / .036, w = (a - .42) / .52; return (1 - Math.Sqrt(z * z + w * w)) * .030; }      // step U1179: hair and not a disc: pale in the middle, ragged and thin towards its rim
            double Pale(double[] p) => Ease(-.004, .017, Saddle(p) + .0045 * Math.Sin(p[1] * 420 + 3 * Math.Sin(p[2] * 95)) * Math.Cos(p[2] * 60));
            double[] Leggy(double y) => Mix(MFLWHITE, Mix(MFLFUR, MFLDARK, .6), Ease(.108, .122, y)); double[] Coat(double[] p, double[] n)
            {
                if (p[1] < .190 && Math.Abs(p[0]) > .014) return Mix(Leggy(p[1]), MFLFUR, Ease(.150, .195, p[1]) * .5); var c = Mix(Mix(MFLFUR, MFLDARK, .55 * Ease(.85, 1, n[1]) + .9 * Ease(.080, .125, p[2]) * Ease(.35, -.25, n[1])), MFLSADDLE, .92 * Pale(p)); return Mix(c, MFLWHITE, Math.Max(Ease(.72, .92, -n[1]) * Ease(.09, .04, p[2]), Ease(.55, .85, -n[2]) * Ease(-.150, -.165, p[2])));
            }
            const double KNEE = .140; Flesh(m, field, C(-.070, KNEE - .012, -.196), C(.070, .345, .198), .0125, Coat, (p, n) => Open(field, p, n, .030, .72)); Shanks(m, MflFore(), MflHind(), .0350, .1140, -.1070, KNEE + .002, .0190, .024, .0076, .004, Leggy, C(.030, .022, .018), .62);
            for (int k = 0; k < 46; k++) { double z = .070 + .085 * Sculpt.Dice(k, 803), w = -Math.PI / 2 + (Sculpt.Dice(k, 804) - .5) * 1.5; var p = Skin(field, C(0, .262, z), C(Math.Cos(w), Math.Sin(w), 0)); if (p[1] < .185) continue; Lock(m, C(p[0], p[1] + .002, p[2]), Sculpt.Unit(C(Math.Cos(w) * .3, -1, -.2)), Sculpt.Unit(C(Math.Cos(w), .1, .7 - 1.4 * Sculpt.Dice(k, 805))), .030, .0056, MFLDARK, .9 + .5 * Sculpt.Dice(k, 806), 0); }
            m.Stick(new[] { C(0, .292, -.160), C(0, .278, -.180), C(0, .262, -.178) }, new[] { .0095, .0085, .0040 }, MFLDARK, t => 1, 6);
        }
        const double MFLUP = -.4400, MFLON = -.0980;
        static void MouflonHead(Sculpt m)
        {
            double[,] rows = { { -.014, -.026, .030, .034, .040 }, { .018, .028, .0275, .031, .036 }, { .048, .080, .0245, .028, .030 }, { .076, .124, .0220, .024, .025 } }; var throat = Along(rows); var skull = HartHead(MFLUP, MFLON); double Field(double x, double y, double z) => Melted(skull(x, y, z), throat(x, y, z), .020);
            double[] Coat(double[] p, double[] n) { if (p[2] < .080 || p[1] < .085) return Mix(MFLFUR, MFLDARK, .85 * Ease(.1, .8, n[2] - n[1] * .4)); double front = p[2] - .30 * (p[1] - .105); return Mix(Mix(MFLFUR, MFLWHITE, Math.Max(Ease(.160, .195, front), .7 * Ease(.4, .9, -n[1]))), INK, .9 * Ease(.2185, .2210, front) * Ease(.098, .101, p[1])); }
            Flesh(m, Field, C(-.050, -.076, -.066), C(.050, .098, .110), .0130, Coat); Flesh(m, Field, C(-.044, .076, .008), C(.044, .184, .246), .0084, Coat, (p, n) => Open(Field, p, n, .015, .80)); HartEyes(m, Field, MFLUP, MFLON, .0076); Ears(m, C(.0280, .1500, .1000), C(1, -.05, -.25), C(0, .2, 1), .032, .0085, MFLFUR, C(.60, .45, .36));
            for (int k = 0; k < 26; k++) { double z = -.010 + .070 * Sculpt.Dice(k, 805), w = (Sculpt.Dice(k, 806) - .5) * 1.4; var p = Skin(Field, C(0, -.020 + 1.7 * (z + .010), z), C(Math.Sin(w), -.45 * Math.Cos(w), .9 * Math.Cos(w))); Lock(m, p, Sculpt.Unit(C(Math.Sin(w) * .4, -1, .10)), Sculpt.Unit(C(Math.Sin(w), .1, 1)), .026, .0052, MFLDARK, .9 + .6 * Sculpt.Dice(k, 807), 0); }
        }
    }
}
