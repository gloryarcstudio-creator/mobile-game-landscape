// Step U1168: the camels of the caravan in one skin (Core/Flesh). The humps grew out of the back like two cones set on a barrel, the thighs were tubes stuck to it, the knees sleeves; now the back rises into its humps, the breast
// runs down into the neck, and the feet have their two broad toes with nails. Where the joints are, and the shape of the back under the rug and the bales, stays as Core/CamelTrain has it.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] CMLDEEP = { .120, .058, .024 };
        // a coat neither one colour nor striped
        static double Dusty(double[] p) => .5 + .5 * Math.Sin(p[2] * 31 + 2.1 * Math.Sin(p[1] * 27) + p[0] * 11);

        internal static Func<double, double, double, double> CamelField(double hump)
        {
            var trunk = Along(new[,] { { -.205, .478, .016, .020, .028 }, { -.187, .478, .050, .050, .060 }, { -.140, .474, .076, .064, .078 }, { -.070, .468, .088, .068, .084 }, { 0, .465, .094, .068, .096 }, { .070, .468, .090, .072, .104 }, { .135, .476, .074, .074, .098 }, { .172, .486, .052, .058, .070 }, { .194, .490, .026, .030, .038 } });
            Sinew haunch = new Sinew(.0400, .4720, -.1380, .0600, .0530, .3960, -.1330, .0400), blade = new Sinew(.0440, .4640, .1150, .0480, .0530, .3900, .1240, .0330), root = new Sinew(0, .4640, .1100, .0800, 0, .4760, .1480, .0510), keel = new Sinew(0, .3900, .0700, .0260, 0, .3820, .1080, .0280);
            Sinew[] Hump(double z, double f) => Sinews(C2(0, .500, z, .0600), C2(f < 0 ? .0040 : -.0030, .532 + .030 * hump, z + .005 * f, .0520), C2(f < 0 ? .0120 : -.0090, .532 + .072 * hump, z + .013 * f, .0370), C2(f < 0 ? .0180 : -.0130, .532 + .104 * hump, z + .018 * f, .0190)); var front = Hump(.084, 1); var rear = Hump(-.105, -1);
            return (x, y, z) =>
            {
                double w = Math.Abs(x), d = Melted(trunk(w, y, z), (z < 0 ? haunch : blade).Far(w, y, z), .030); d = Melted(d, root.Far(w, y, z), .030); d = Melted(d, keel.Far(w, y, z), .024); if (y < .47) return d;
                return Melted(d, Math.Min(Far(front, x, y, z, .012), Far(rear, x, y, z, .012)), .026);
            };
        }
        static void CamelOf(Sculpt m, double hump)
        {
            var field = CamelField(hump); double[] Coat(double[] p, double[] n)
            {
                double top = Ease(.545, .532 + .085 * hump, p[1]), chest = Ease(.09, .15, p[2]) * Ease(.44, .37, p[1]), belly = Ease(-.2, -.9, n[1]) * Ease(.42, .38, p[1]); var c = Mix(CMLSAND, CMLPALE, .28 * Dusty(p) + .30 * belly * Ease(.10, .04, p[2])); c = Mix(c, CMLWOOL, .22 * Ease(.3, 1, n[1]) * Ease(.50, .53, p[1])); return Mix(Mix(c, CMLWOOL, .80 * top), CMLWOOL, .70 * chest);
            }
            Flesh(m, field, C(-.112, .312, -.236), C(.112, .674, .222), .0128, Coat, (p, n) => Open(field, p, n, .040, .74));
            // the wool stands up on the humps and falls over their sides
            foreach (int f in new[] { -1, 1 })
            {
                double z0 = f < 0 ? -.105 : .084; for (int k = 0; k < 74; k++)
                {
                    double q = Sculpt.Dice(k, 9710 + f), w = k * 2.39996, up = (.042 + .072 * q) * hump, lean = up * (f < 0 ? .16 : -.12); var d = C(Math.Cos(w), .30, Math.Sin(w)); var p = Skin(field, C(lean, .532 + up, z0 + up * .15 * f), d); if (Math.Abs(field(p[0], p[1], p[2])) > .002) continue; var g = Slope(field, p);
                    Lock(m, Plus(p, g, -.0012), Sculpt.Unit(C(g[0] * .50, -.80 + .55 * Ease(.6, 1, q), g[2] * .50)), g, (.024 + .014 * Sculpt.Dice(k, 9713)) * (.6 + .4 * hump), .0082, Mix(CMLWOOL, CMLSAND, .42 * (1 - q)), .78 + .46 * Sculpt.Dice(k, 9714), .12);
                }
            }
            // and hangs under the breast and before the shoulders
            for (int k = 0; k < 84; k++)
            {
                double q = Sculpt.Dice(k, 9720), s = k % 2 * 2 - 1, z = .062 + .128 * Sculpt.Dice(k, 9721); var p = Skin(field, C(0, .440, z), C(s * (.15 + 1.0 * q), -1, .25 * Ease(.12, .18, z))); if (Math.Abs(field(p[0], p[1], p[2])) > .002) continue; var g = Slope(field, p);
                Lock(m, Plus(p, g, -.0012), Sculpt.Unit(C(g[0] * .30, -1, g[2] * .25 - .15)), g, .034 * Ease(-.02, .10, z) * (.65 + .6 * Sculpt.Dice(k, 9722)) + .010, .0080, Mix(CMLWOOL, CMLSAND, .35 * q), .78 + .5 * Sculpt.Dice(k, 9723), .08, true);
            }
            m.Stick(new[] { C(0, .494, -.184), C(0, .470, -.212), C(.003, .416, -.220), C(.005, .362, -.216) }, new[] { .0130, .0095, .0066, .0056 }, CMLSAND, t => 1, 8); for (int k = 0; k < 16; k++) { double w = k * 2.4; var g = C(Math.Cos(w), 0, Math.Sin(w)); Lock(m, C(.005 + g[0] * .004, .380 - .014 * (k % 3), -.217 + g[2] * .004), Sculpt.Unit(C(g[0] * .16, -1, g[2] * .16)), g, .044, .0065, CMLWOOL, .8 + .5 * Sculpt.Dice(k, 9736), .05, true); }
        }

        // ---- the neck goes down and forward from the breast and then up to the head, which it carries level
        internal static Func<double, double, double, double> CamelHeadField()
        {
            var neck = Sinews(C2(0, .002, -.030, .0590), C2(0, -.010, .026, .0560), C2(0, -.004, .074, .0450), C2(0, .036, .110, .0370), C2(0, .090, .132, .0310), C2(0, .146, .148, .0278), C2(0, .204, .164, .0262));
            Sinew skull = new Sinew(0, .2260, .1720, .0275, 0, .2200, .2040, .0285), face = new Sinew(0, .2160, .2140, .0245, 0, .1950, .2640, .0195), muzzle = new Sinew(0, .1870, .2820, .0205, 0, .1830, .3040, .0170), cheek = new Sinew(.0140, .2130, .1960, .0215, .0085, .1950, .2440, .0160), lip = new Sinew(.0082, .1810, .3020, .0125, .0078, .1735, .3130, .0100), chin = new Sinew(0, .1700, .2740, .0120, 0, .1630, .3030, .0098), brow = new Sinew(.0215, .2445, .1960, .0080, .0245, .2415, .2180, .0065), crown = new Sinew(0, .2440, .1700, .0170, 0, .2380, .1960, .0180);
            return (x, y, z) =>
            {
                x = Math.Abs(x); double d = y < .260 && z < .23 ? Far(neck, x, y, z, .012) : 9, h = Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .016), face.Far(x, y, z), .016); h = Melted(h, Melted(muzzle.Far(x, y, z), lip.Far(x, y, z), .006), .014); h = Melted(h, chin.Far(x, y, z), .008); h = Melted(Melted(h, brow.Far(x, y, z), .008), crown.Far(x, y, z), .014);
                return Melted(d, h, .020);
            };
        }
        static void CamelHeadOf(Sculpt m, bool calf)
        {
            var field = CamelHeadField(); double[] Coat(double[] p, double[] n)
            {
                double head = Ease(.165, .200, p[1]) * Ease(.140, .175, p[2]), front = Ease(.10, .75, n[2] - .5 * n[1]) * (1 - head) * Ease(-.030, .030, p[2]); var c = Mix(CMLSAND, CMLPALE, .28 * Dusty(p) + .55 * head * Ease(.262, .306, p[2]) + .25 * head * Ease(0, -.8, n[1])); return Mix(Mix(c, CMLWOOL, .30 * head * Ease(.4, 1, n[1]) * Ease(.25, .20, p[2])), CMLWOOL, (calf ? .35 : .78) * front);
            }
            Flesh(m, field, C(-.066, -.074, -.094), C(.066, .222, .206), .0122, Coat, (p, n) => Open(field, p, n, .030, .74), p => p[2] * .55 + p[1] - .268); Flesh(m, field, C(-.044, .130, .118), C(.044, .268, .332), .0074, Coat, (p, n) => Open(field, p, n, .014, .74), p => .268 - p[2] * .55 - p[1]);
            Peepers(m, field, C(.0260, .2320, .2100), C(1, .10, .40), .0072, C(.115, .055, .022), .50, Mix(CMLSAND, CMLDEEP, .55), .70); Dish(m, C(.0190, .2500, .1700), C(.72, .85, -.30), C(.45, .1, 1), .0250, .0092, .0046, Mix(CMLSAND, CMLWOOL, .30), C(.46, .32, .22)); Lips(m, field, .1712, .2900, .036, .003, .0130, .0014, C(.075, .040, .024));
            foreach (int s in new[] { -1, 1 })
            {
                // slit nostrils that it can shut against the sand; the split of the lip; long lashes
                var from = new double[7][]; var way = new double[7][]; var wide = new double[7]; for (int k = 0; k < 7; k++) { double t = k / 6.0; from[k] = C(0, .1960 - .012 * t, .2920 + .012 * t); way[k] = C(s * (.95 - .35 * t), .42 - .12 * t, .55 + .35 * t); wide[k] = .0020 * Math.Sin(Math.PI * (.10 + .84 * t)); } Ribbon(m, field, from, way, wide, C(.028, .016, .011), .0007);
                for (int k = 0; k < 7; k++) { double t = k / 6.0; Lock(m, C((.0300 + .0024 * Math.Sin(Math.PI * t)) * s, .2378 + .0016 * Math.Sin(Math.PI * t), .2050 + .0125 * t), Sculpt.Unit(C(s, .12, .30 + .5 * t)), C(0, 1, 0), .0092, .0026, C(.045, .026, .016), 1, .2, true); }
            }
            { var from = new double[5][]; var way = new double[5][]; var wide = new double[5]; for (int k = 0; k < 5; k++) { double t = k / 4.0; from[k] = C(0, .1800, .3020); way[k] = C(0, .55 - 1.05 * t, 1); wide[k] = .0011; } Ribbon(m, field, from, way, wide, C(.075, .040, .024), .0006); }
            // the tuft between the ears, the mane down the throat
            for (int k = 0; k < 30; k++) { double w = k * 2.39996, r = .018 * Math.Sqrt((k + .5) / 30); var p = Skin(field, C(Math.Cos(w) * r, .2400, .1840 + Math.Sin(w) * r), C(Math.Cos(w) * .3, 1, Math.Sin(w) * .3)); var g = Slope(field, p); Lock(m, Plus(p, g, -.001), Sculpt.Unit(C(g[0] * .5 + Math.Cos(w) * .5, .55, g[2] * .4 + Math.Sin(w) * .5 + .20)), g, calf ? .014 : .022, .0056, CMLWOOL, .82 + .5 * Sculpt.Dice(k, 9746), .30, true); }
            for (int k = 0; k < (calf ? 56 : 96); k++)
            {
                double t = Sculpt.Dice(k, 9741), s = 1.35 * (Sculpt.Dice(k, 9742) - .5); double[] mid = t < .28 ? C(0, .000 - .020 * t / .28, .020 + .050 * t / .28) : t < .60 ? C(0, -.004 + .094 * (t - .28) / .32, .074 + .058 * (t - .28) / .32) : C(0, .090 + .090 * (t - .60) / .40, .132 + .024 * (t - .60) / .40);
                var p = Skin(field, mid, C(s, t < .28 ? -1.6 : t < .60 ? -.75 : -.25, .35 + .75 * t)); if (Math.Abs(field(p[0], p[1], p[2])) > .002) continue; var g = Slope(field, p); Lock(m, Plus(p, g, -.0010), Sculpt.Unit(C(g[0] * .26, -1, g[2] * .16)), g, (calf ? .016 : .040) * (1.05 - .55 * t) * (.65 + .6 * Sculpt.Dice(k, 9743)), .0078, Mix(CMLWOOL, CMLSAND, (calf ? .5 : 0) + .25 * Sculpt.Dice(k, 9744)), .80 + .5 * Sculpt.Dice(k, 9745), .06, true);
            }
            if (calf) return;
            // the halter: round the muzzle, over the nape and along the cheeks
            double[] strap = C(.56, .075, .045); double[] On(double z, double w) { double y = .2260 - .355 * Math.Max(0, z - .204); var p = Skin(field, C(0, y - .10 * (z - .204) , z), C(Math.Cos(w), Math.Sin(w), 0)); return Plus(p, Slope(field, p), .0016); }
            { var ring = new System.Collections.Generic.List<double[]>(); for (int k = 0; k <= 20; k++) ring.Add(On(.2720, 2 * Math.PI * k / 20)); m.Stick(ring, Even(21, .0032), strap, t => 1, 6); var over = new System.Collections.Generic.List<double[]>(); for (int k = 0; k <= 12; k++) { double w = -.25 + (Math.PI + .5) * k / 12; over.Add(On(.1840 - .028 * Math.Max(0, Math.Sin(w)), w)); } m.Stick(over, Even(13, .0032), strap, t => 1, 6); }
            foreach (int s in new[] { -1, 1 }) { double w = s > 0 ? -.10 : Math.PI + .10; var line = new System.Collections.Generic.List<double[]>(); for (int k = 0; k <= 8; k++) line.Add(On(.1840 + .0880 * k / 8, w)); m.Stick(line, Even(9, .0029), strap, t => 1, 5); var o = On(.2720, w); Orb(m, Plus(o, C(s, 0, 0), .0020), .0050, .0050, .0050, y => TASSEL, 8, 5); }
            // and the bell under the neck
            m.Stick(new[] { C(0, -.044, .086), C(0, -.070, .096) }, Even(2, .0028), strap, t => 1, 5); Sized(m, C(0, -.098, .096), 1, 0, 0, q => Turn(q, new[,] { { .0120, .004 }, { .0170, 0 }, { .0160, .0050 }, { .0110, .0160 }, { .0080, .0250 }, { 0, .0290 } }, 14, (k, w) => Lit(TASSEL, .75 + .07 * k)));
        }

        // ---- the legs in two parts, each hanging from its joint
        static void CamelThigh(Sculpt m, Sinew[] bone, bool shaggy)
        {
            double Field(double x, double y, double z) => Far(bone, x, y, z, .004); Flesh(m, Field, C(-.062, -.212, -.066), C(.062, .112, .064), .0105, (p, n) => Mix(Mix(CMLSAND, CMLPALE, .25 * Dusty(p)), CMLWOOL, shaggy ? .55 * Ease(-.110, -.040, p[1]) * Ease(.060, .010, p[1]) : 0), (p, n) => .90 + .10 * Ease(-.18, -.05, p[1]));
            if (shaggy) Tufts(m, Field, C(0, .030, 0), C(0, -.105, .002), 96, .036, .0082, (p, t) => Mix(CMLWOOL, CMLSAND, .45 * (1 - t)), 9751);
        }
        // a knob for a knee with its bald callus, a thin shank, a broad pad that spreads on the sand
        static void CamelShank(Sculpt m, Sinew[] bone, bool fore)
        {
            var toe = new Sinew(.0125, -.1840, .0060, .0140, .0145, -.1890, .0280, .0110); var heel = new Sinew(0, -.1840, -.0060, .0145, 0, -.1840, .0080, .0150); double Field(double x, double y, double z) { double d = Far(bone, x, y, z, .003); if (y < -.13) d = Melted(d, Melted(heel.Far(x, y, z), toe.Far(Math.Abs(x), y, z), .004), .008); return Math.Max(d, -(y + .1970)); }
            Flesh(m, Field, C(-.033, -.206, -.040), C(.033, .036, .044), .0066, (p, n) => { double bald = fore ? Ease(.024, .006, Math.Sqrt(p[0] * p[0] + (p[1] + .004) * (p[1] + .004))) * Ease(.2, .8, n[2]) : 0; return Mix(Mix(Mix(CMLSAND, CMLPALE, .40 * Ease(-.02, -.10, p[1]) + .20 * Dusty(p)), CMLPAD, .60 * bald), CMLPAD, .85 * Ease(-.1885, -.1950, p[1])); }, (p, n) => .84 + .16 * Ease(-.197, -.165, p[1]));
            foreach (int s in new[] { -1, 1 }) Orb(m, C(.0150 * s, -.1880, .0378), .0052, .0044, .0036, y => C(.075, .048, .034), 9, 6); Flattened(m, -.1970);
        }
        static void CamelForearm(Sculpt m) => CamelThigh(m, Sinews(C2(0, .070, -.006, .0300), C2(0, .020, -.002, .0400), C2(0, -.055, .002, .0310), C2(0, -.110, .003, .0245), C2(0, -.160, .001, .0205), C2(0, -.184, 0, .0205)), true);
        static void CamelHam(Sculpt m) => CamelThigh(m, Sinews(C2(0, .062, -.004, .0420), C2(0, .010, -.003, .0500), C2(0, -.050, .001, .0420), C2(0, -.110, .004, .0310), C2(0, -.160, .002, .0245), C2(0, -.184, 0, .0225)), false);
        static void CamelCannon(Sculpt m) => CamelShank(m, Sinews(C2(0, .012, 0, .0200), C2(0, -.008, .002, .0215), C2(0, -.036, .000, .0155), C2(0, -.090, 0, .0125), C2(0, -.146, 0, .0128), C2(0, -.168, .001, .0160), C2(0, -.180, .002, .0170)), true);
        static void CamelHock(Sculpt m) => CamelShank(m, Sinews(C2(0, .010, 0, .0215), C2(0, -.020, -.006, .0185), C2(0, -.052, -.017, .0165), C2(0, -.068, -.019, .0175), C2(0, -.094, -.014, .0135), C2(0, -.146, -.004, .0128), C2(0, -.168, .001, .0158), C2(0, -.180, .002, .0170)), false);
    }
}
