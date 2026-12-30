// Step U1169: the wolf on the hill and the huskies of the sled in one skin (Core/Flesh). Their legs were smooth tubes stuck into a barrel, the wolf's neck ended in a ball, and both looked with beads. Now shoulders and
// haunches carry the legs, the hocks bend back, the paws have toes, the ruff grows out of the neck. Where the wolf's head turns and where the huskies' legs hang stays as Core/HillWolf and Core/DogTeam have it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] WOLFGREY = { .110, .106, .108 }, WOLFFLANK = { .300, .270, .230 }, WOLFPALE = { .66, .60, .51 };
        static double[] WolfCoat(double up) => up > .15 ? Mix(WOLFFLANK, WOLFGREY, Ease(.15, .75, up)) : Mix(WOLFPALE, WOLFFLANK, Ease(-.75, -.05, up));

        static Sinew[] WolfFore() => Sinews(C2(.0290, .2050, .0790, .0350), C2(.0350, .1600, .0850, .0235), C2(.0355, .1220, .0850, .0168), C2(.0350, .0800, .0900, .0138), C2(.0350, .0520, .0895, .0122), C2(.0350, .0180, .0925, .0126));
        static Sinew[] WolfHind() => Sinews(C2(.0290, .2060, -.0960, .0400), C2(.0360, .1620, -.0890, .0300), C2(.0370, .1260, -.0920, .0196), C2(.0370, .0860, -.1180, .0130), C2(.0365, .0560, -.1160, .0116), C2(.0360, .0180, -.1050, .0124));
        internal static Func<double, double, double, double> WolfField()
        {
            var barrel = Along(new[,] { { -.156, .212, .026, .028, .030 }, { -.128, .210, .0430, .042, .043 }, { -.080, .206, .0500, .047, .046 }, { -.020, .204, .0525, .049, .052 }, { .040, .206, .0560, .054, .065 }, { .090, .214, .0530, .058, .068 }, { .124, .224, .0400, .046, .050 } });
            var neck = Sinews(C2(0, .2260, .0900, .0540), C2(0, .2460, .1290, .0470), C2(0, .2600, .1640, .0370));
            return Fourfooted((x, y, z) => z < 0 ? barrel(x, y, z) : Melted(barrel(x, y, z), Far(neck, x, y, z, .010), .034), Sinews(C2(.0220, .2100, -.1080, .0400), C2(.0310, .1820, -.1000, .0360)), WolfHind(), Sinews(C2(.0220, .2300, .0720, .0360), C2(.0320, .1880, .0820, .0320)), WolfFore(), .026, .003);
        }
        static void WolfBody(Sculpt m)
        {
            var field = WolfField(); double[] Shank(double y) => Mix(WOLFPALE, WOLFFLANK, Ease(.050, .170, y));
            double[] Coat(double[] p, double[] n) => p[1] < .165 && Math.Abs(p[0]) > .018 && n[1] > -.8 ? Shank(p[1]) : Mix(WolfCoat(n[1] + .10 * Math.Sin(p[2] * 46)), WOLFGREY, .55 * Ease(.030, .012, Math.Abs(p[0])) * Ease(.2, .7, n[1]));
            Flesh(m, field, C(-.092, .118, -.206), C(.092, .312, .212), .0128, Coat, (p, n) => Open(field, p, n, .032, .72)); Paws(m, WolfFore(), WolfHind(), .0355, .0910, -.1065, .1360, .0086, .003, Shank, 1.16, C(.34, .29, .24));
            double[] Tone(double[] p) => WolfCoat(Slope(field, p)[1]); Shag(m, field, -.150, .214, .090, .222, -.75, 1.48, 150, .032, .0074, Tone, 9790, .9); Shag(m, field, .062, .226, .156, .262, -1.45, 1.40, 150, .042, .0086, Tone, 9793, .55, .16); Shag(m, field, -.150, .196, -.085, .190, -.9, .5, 34, .030, .0072, Tone, 9799, .45, .12);
            var at = new[] { C(0, .218, -.150), C(0, .206, -.182), C(0, .170, -.208), C(0, .126, -.221), C(0, .086, -.222) }; m.Stick(at, new[] { .0190, .0190, .0205, .0190, .0070 }, WOLFFLANK, t => 1, 9);
            for (int k = 0; k < 92; k++)
            {
                double t = (k + .5) / 92 * 3.8; int i = Math.Min(3, (int)t); double e = t - i, w = k * 2.4; var p = Mix(at[i], at[i + 1], e); var d = Sculpt.Unit(Sculpt.Less(at[i + 1], at[i])); var g = Sculpt.Unit(C(Math.Cos(w), -Math.Sin(w) * d[2], Math.Sin(w) * d[1]));
                Lock(m, Plus(p, g, .012), Sculpt.Unit(C(g[0] * .35 + d[0], g[1] * .35 + d[1], g[2] * .35 + d[2])), g, .036 + .012 * Sculpt.Dice(k, 9795), .0085, t > 3.1 ? WOLFGREY : Mix(WOLFFLANK, WOLFGREY, g[2] < -.2 ? .7 : 0), .85 + .35 * Sculpt.Dice(k, 9796), 0, true);
            }
        }

        const double WOLFUP = .0120, WOLFON = .0300, WOLFBIG = 1.24, WOLFSLIM = .86;
        internal static Func<double, double, double, double> WolfSkull() => DogHead(WOLFUP, WOLFON, WOLFBIG, WOLFSLIM);
        // grey on the crown and down the bridge of the nose, pale round the mouth, on the cheeks and over the eyes
        static double[] Mask(double[] p, double[] n, double up, double on, double size, double[] crown, double[] flank, double[] pale)
        {
            double x = Math.Abs(p[0]) / size, y = (p[1] - up) / size, z = (p[2] - on) / size, cap = Ease(-.006, .014, y - .22 * x + .20 * Math.Min(z, .02)) * Ease(.052, .012, z), bridge = .80 * Ease(.0125, .0050, x) * Ease(.15, .60, n[1]) * Ease(.072, .046, z), brow = Math.Exp(-(Math.Pow((x - .0165) / .0062, 2) + Math.Pow((y - .0215) / .0052, 2))) * Ease(-.004, .010, z);
            return Mix(Mix(pale, flank, .55 * Ease(-.028, .004, y) * Ease(.030, -.010, z)), crown, Math.Max(cap * (1 - .85 * brow), bridge));
        }
        static void WolfHead(Sculpt m)
        {
            var field = WolfSkull(); Flesh(m, field, C(-.066, -.060, -.052), C(.066, .068, .166), .0074, (p, n) => Mask(p, n, WOLFUP, WOLFON, WOLFBIG, WOLFGREY, WOLFFLANK, WOLFPALE), (p, n) => Open(field, p, n, .015, .78));
            DogFace(m, field, WOLFUP, WOLFON, WOLFBIG, WOLFSLIM, .0070, C(.050, .044, .042), C(.42, .215, .022), .76); Ears(m, C(.0275, .0440, .0130), C(.24, 1, -.05), C(.30, .05, 1), .0560, .0205, WOLFGREY, C(.44, .36, .30));
            // the long hair of the cheeks
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 24; k++) { double a = (k * .7548777 + .2) % 1, b = (k * .5698403 + .6) % 1; var p = Skin(field, C(0, WOLFUP - .016 + .034 * a, WOLFON - .030 + .034 * b), C(s, -.25 + .5 * a, -.1)); var g = Slope(field, p); Lock(m, Plus(p, g, -.003), Sculpt.Unit(C(g[0] * .60, g[1] * .3 - .62, -.72)), g, .028 + .010 * Sculpt.Dice(k, 9797), .0072, Mask(p, g, WOLFUP, WOLFON, WOLFBIG, WOLFGREY, WOLFFLANK, WOLFPALE), .85 + .3 * Sculpt.Dice(k, 9798), .05); }
        }

        // ---- the huskies: their legs run, so they are models of their own
        static readonly double[] HUSKYGREY = { .165, .172, .190 }, HUSKYRED = { .37, .185, .085 }, HUSKYWHITE = { .87, .87, .86 }, HARNESS = { .62, .060, .040 };
        const double HUSKYUP = .1980, HUSKYON = .1220, HUSKYBIG = 1.04, HUSKYSLIM = .88;
        internal static Func<double, double, double, double> HuskyField()
        {
            var barrel = Along(new[,] { { -.112, .131, .024, .026, .027 }, { -.088, .129, .0420, .041, .041 }, { -.040, .125, .0490, .045, .047 }, { .010, .125, .0510, .047, .054 }, { .058, .132, .0490, .050, .058 }, { .092, .142, .0380, .043, .045 } }); var neck = Sinews(C2(0, .1500, .0620, .0480), C2(0, .1740, .0900, .0420), C2(0, .1920, .1100, .0350)); var head = DogHead(HUSKYUP, HUSKYON, HUSKYBIG, HUSKYSLIM);
            Sinew haunch = new Sinew(.0240, .1340, -.0800, .0330, .0340, .1160, -.0740, .0215), blade = new Sinew(.0240, .1460, .0620, .0320, .0340, .1140, .0720, .0190);
            return (x, y, z) => { double w = Math.Abs(x), d = Melted(barrel(w, y, z), (z < 0 ? haunch : blade).Far(w, y, z), .024); if (z < 0) return d; d = Melted(d, Far(neck, w, y, z, .010), .030); return z < .05 ? d : Melted(d, head(w, y, z), .018); };
        }
        static void Husky(Sculpt m, double[] coat)
        {
            var field = HuskyField(); double[] Coat(double[] p, double[] n)
            {
                if (p[2] > .096 && p[1] > .160) return Mask(p, n, HUSKYUP, HUSKYON, HUSKYBIG, coat, Mix(coat, HUSKYWHITE, .75), HUSKYWHITE); double low = -.06 + .10 * Math.Sin(p[2] * 40) + .30 * Ease(.050, .100, p[2]); return Mix(HUSKYWHITE, coat, Ease(low - .16, low + .20, n[1] + .5 * (p[1] - .130) / .05 * .4));
            }
            Flesh(m, field, C(-.068, .060, -.150), C(.068, .204, .150), .0126, Coat, (p, n) => Open(field, p, n, .028, .72)); Flesh(m, field, C(-.056, .140, .060), C(.056, .244, .236), .0078, Coat, (p, n) => Open(field, p, n, .015, .80));
            DogFace(m, field, HUSKYUP, HUSKYON, HUSKYBIG, HUSKYSLIM, .0068, Lit(coat, .45), C(.16, .36, .56), .84); Ears(m, C(.0235, .2230, .1070), C(.20, 1, -.02), C(.26, .05, 1), .0480, .0180, coat, C(.52, .42, .38));
            double[] Tone(double[] p) => Coat(p, Slope(field, p)); Shag(m, field, -.108, .132, .040, .136, -.10, 1.45, 72, .024, .0070, Tone, 9600, .95); Shag(m, field, .046, .146, .094, .174, -1.35, 1.35, 70, .030, .0080, Tone, 9611, .55, .14);
            // the harness: round the breast, behind the fore legs, and along the back
            double[] On(double w, double z, double off) { double y = .128 + .12 * Math.Max(0, z); var p = Skin(field, C(0, y, z), C(Math.Cos(w), Math.Sin(w), 0)); return Plus(p, Slope(field, p), off); }
            foreach (double z in new[] { .0780, .0200 }) { var ring = new List<double[]>(); for (int k = 0; k <= 18; k++) { double w = 2 * Math.PI * k / 18; ring.Add(On(w, z - (z > .05 ? .034 : .004) * Math.Sin(w), .0040)); } m.Stick(ring, Even(19, .0050), HARNESS, t => 1.05, 6); }
            foreach (int s in new[] { -1, 1 }) { var line = new List<double[]>(); for (int k = 0; k <= 8; k++) line.Add(On(Math.PI / 2 - s * (.80 - .62 * k / 8), .053 - .160 * k / 8, .0044)); m.Stick(line, Even(9, .0042), HARNESS, t => 1.05, 5); Orb(m, On(Math.PI / 2 - s * .62, .0500, .0110), .0072, .0072, .0072, y => Lit(C(.86, .60, .12), .9 + .4 * y), 9, 6); }
        }
        static void HuskyFore(Sculpt m) => Limb(m, .125, .0150, HUSKYWHITE, HUSKYWHITE, .5, null, .004, .016);
        static void HuskyHind(Sculpt m) => Limb(m, .128, .0158, HUSKYWHITE, HUSKYWHITE, .5, null, .016, .016);
    }
}
