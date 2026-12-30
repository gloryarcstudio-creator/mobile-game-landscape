// Step U1153 (Core/Flesh): the deer, the stag and the moose of one skin. Before, their legs stood under the belly like the legs of a table, the neck began with an edge, the moose had a snout as smooth as a pipe.
// Now shoulders and haunches run on into thin legs with knees and hocks, hooves have two claws, the faces have brows, jaws and lips; the moose's upper lip hangs over the lower one, its nostrils are wide.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] SCUT = { .90, .82, .68 }, NOSEPAD = { .022, .016, .014 };
        // ---- the deer of the scenes that keeps its head where it is
        static Sinew[] DeerFore() => Sinews(C2(.0360, .3350, .1100, .0300), C2(.0460, .2850, .1180, .0245), C2(.0500, .2320, .1225, .0180), C2(.0500, .1860, .1230, .0144), C2(.0500, .1600, .1240, .0164), C2(.0500, .1320, .1210, .0112), C2(.0500, .0700, .1200, .0098), C2(.0500, .0460, .1210, .0130), C2(.0500, .0290, .1235, .0114));
        static Sinew[] DeerHind() => Sinews(C2(.0360, .3500, -.1120, .0360), C2(.0460, .2950, -.1090, .0300), C2(.0500, .2440, -.1150, .0215), C2(.0500, .2010, -.1290, .0155), C2(.0500, .1700, -.1370, .0162), C2(.0500, .1400, -.1330, .0118), C2(.0500, .0750, -.1230, .0100), C2(.0500, .0460, -.1200, .0130), C2(.0500, .0290, -.1170, .0114));
        static readonly double[,] DEERNECK = { { .078, .345, .041, .046, .066 }, { .114, .394, .040, .044, .056 }, { .148, .450, .0325, .035, .044 }, { .177, .506, .0275, .030, .033 }, { .196, .547, .0255, .027, .027 }, { .207, .568, .019, .017, .021 } };
        internal static Func<double, double, double, double> DeerField()
        {
            var barrel = Along(new[,] { { -.170, .372, .030, .032, .040 }, { -.134, .364, .054, .056, .068 }, { -.062, .349, .068, .066, .075 }, { .010, .343, .072, .068, .081 }, { .070, .345, .068, .068, .083 }, { .114, .353, .054, .064, .074 }, { .142, .361, .038, .048, .054 } }); var neck = Along(DEERNECK);
            var body = Fourfooted((x, y, z) => { double d = barrel(x, y, z); return z < 0 ? d : Melted(d, neck(x, y, z), .045); }, Sinews(C2(.0260, .3800, -.1420, .0400), C2(.0380, .3200, -.1320, .0370)), DeerHind(), Sinews(C2(.0260, .3650, .1000, .0360), C2(.0380, .3050, .1140, .0310)), DeerFore(), .026, .004);
            var head = HartHead(0, 0); return (x, y, z) => { double d = body(x, y, z); return z < .110 ? d : Melted(d, head(x, y, z), .020); };
        }
        const double EYEY = .5850, EYEZ = .2390;       // between the eyes of the deer's own head
        // the head of a deer; the one that turns by itself sits elsewhere
        static Func<double, double, double, double> HartHead(double up, double on, double size = 1)
        {
            if (size != 1) { var head = HartHead(0, 0); return (x, y, z) => size * head(x / size, (y - EYEY - up) / size + EYEY, (z - EYEZ - on) / size + EYEZ); }      // larger or smaller about the place between its eyes
            Sinew skull = new Sinew(0, .5880, .2050, .0245, 0, .5760, .2380, .0270), face = new Sinew(0, .5760, .2380, .0240, 0, .5500, .3040, .0150), jowl = new Sinew(.0090, .5660, .2170, .0190, .0080, .5550, .2440, .0160), jaw = new Sinew(0, .5500, .2500, .0140, 0, .5365, .3040, .0105), muzzle = new Sinew(0, .5460, .3130, .0145, .0055, .5450, .3150, .0135), chin = new Sinew(0, .5310, .3080, .0085, 0, .5310, .3120, .0085), brow = new Sinew(.0225, .5970, .2230, .0095, .0240, .5880, .2410, .0075);
            return (x, y, z) => { x = Math.Abs(x); y -= up; z -= on; double h = Melted(Melted(skull.Far(x, y, z), face.Far(x, y, z), .012), Melted(jowl.Far(x, y, z), jaw.Far(x, y, z), .016), .016); h = Melted(h, muzzle.Far(x, y, z), .014); h = Melted(h, chin.Far(x, y, z), .007); return Melted(h, brow.Far(x, y, z), .010); };
        }
        static double[] HartCoat(double[] p, double[] n, double end)
        {
            var c = Mix(Mix(ROE, SHANK, .55 * Ease(.80, .99, n[1]) * Ease(.030, .012, Math.Abs(p[0]))), PALE, .85 * Ease(.55, .92, -n[1]) * Ease(.215, .250, p[1])); return Mix(c, SCUT, Ease(end + .030, end + .012, p[2]) * Ease(.50, .72, -n[2]));
        }
        // the colours of the face, told in the places of the deer's own head
        static double[] HartFace(double[] c, double[] p, double[] n, double up, double on)
        {
            double y = p[1] - up, z = p[2] - on; if (y < .515) return c; c = Mix(c, SHANK, .45 * Ease(.4, .9, n[1]) * Ease(.215, .250, z)); c = Mix(c, PALE, .9 * Ease(.35, .85, -n[1])); double front = z - .30 * (y - .545); c = Mix(c, PALE, .60 * Ease(.284, .294, front)); return Mix(c, NOSEPAD, Ease(.3165, .3190, front + .15 * (y - .545)) * Ease(.538, .541, y));
        }
        // eyes with lids and light rims, nostrils, the mouth
        static void HartEyes(Sculpt m, Func<double, double, double, double> field, double up, double on, double eye, double size = 1)
        {
            double[] P(double x, double y, double z) => C(x * size, (y - EYEY) * size + EYEY + up, (z - EYEZ) * size + EYEZ + on);
            foreach (int s in new[] { -1, 1 })
            {
                var e = Skin(field, P(.010 * s, .5850, .2390), C(s, .04, .16)); Orb(m, C(e[0] - .0030 * s, e[1], e[2]), eye * .75, eye, eye * 1.12, y => C(.014, .010, .008), 9, 6); Ball(m, e[0] + eye * .32 * s, e[1] + eye * .42, e[2] + eye * .36, .0021, .0021, .0021, C(.85, .85, .82)); double[] L(double y, double z, double x) => C(e[0] + x * s, e[1] + y * eye, e[2] + z * eye);
                m.Stick(new[] { L(.30, -1.25, -.0008), L(.98, -.42, .0008), L(.98, .42, .0008), L(.28, 1.25, -.0014) }, new[] { .0012, .0024, .0024, .0012 }, SHANK, t => .8, 5);
                var hole = Skin(field, P(.0070 * s, .5480, .3140), C(.62 * s, .20, .76)); Orb(m, C(hole[0], hole[1], hole[2] - .0010 * size), .0026 * size, .0032 * size, .0022 * size, y => C(.004, .003, .003), 7, 5);
                var mouth = new double[7][]; for (int k = 0; k < 7; k++) { double t = k / 6.0; mouth[k] = Skin(field, P(0, .5400 - .0010 * t, .2920 + .0230 * t), C(s * (1 - t), -.02, 1.1 * t * t)); } m.Stick(mouth, new[] { .0003 * size, .0008 * size, .0010 * size, .0010 * size, .0010 * size, .0010 * size, .0010 * size }, NOSEPAD, t => 1.6, 4);
            }
        }
        static void Scut(Sculpt m, double y, double z) { for (int k = 0; k < 11; k++) { double x = (k % 4 - 1.5) * .0055; Lock(m, C(x, y - .004 * (k / 4), z), Sculpt.Unit(C(x * 14, -.95, -.55)), Sculpt.Unit(C(x * 20, .3, -1)), .048 + .012 * Sculpt.Dice(k, 85), .0088, k < 4 ? ROE : SCUT, .85 + .3 * Sculpt.Dice(k, 86), .1, true); } }
        // the ruff under the neck
        static void Ruff(Sculpt m, double[,] rows, Func<double, double, double, double> field, int n, double from, double over, double length, double[] c)
        {
            var neck = new Hide(rows); for (int k = 0; k < n; k++) { double u = from + over * Sculpt.Dice(k, 81), w = -Math.PI / 2 + (Sculpt.Dice(k, 82) - .5) * 1.3; double[] a = neck.At(u, w), g = neck.Out(u, w), p = Skin(field, C(a[0] - g[0] * .012, a[1] - g[1] * .012, a[2] - g[2] * .012), g); Lock(m, C(p[0] - g[0] * .002, p[1] - g[1] * .002, p[2] - g[2] * .002), Sculpt.Unit(C(g[0] * .35, -1, g[2] * .30)), g, length * (1 + .55 * Sculpt.Dice(k, 83)), .0088, c, .8 + .5 * Sculpt.Dice(k, 84), 0); }
        }
        static void Deer(Sculpt m)
        {
            var field = DeerField(); double[] Leggy(double y) => Mix(SHANK, ROE, Ease(.15, .30, y)); double[] Coat(double[] p, double[] n) => p[1] < .30 && Math.Abs(p[0]) > .024 && Math.Abs(p[2]) > .080 ? Leggy(p[1]) : HartFace(Mix(HartCoat(p, n, -.200), PALE, p[2] > .10 && p[1] > .36 ? .6 * Ease(.55, .90, n[2] - n[1]) : 0), p, n, 0, 0);
            const double KNEE = .205; Flesh(m, field, C(-.095, KNEE - .010, -.215), C(.095, .515, .215), .0165, Coat, (p, n) => Open(field, p, n, .036, .70)); Flesh(m, field, C(-.050, .500, .128), C(.050, .630, .345), .0088, Coat, (p, n) => Open(field, p, n, .018, .78));
            Shanks(m, DeerFore(), DeerHind(), .0500, .1255, -.1145, KNEE + .003, .0250, .026, .0086, .004, Leggy, HOOF, .80); HartEyes(m, field, 0, 0, .0082); Ears(m, C(.021, .604, .200), C(.92, .52, -.18), C(.25, -.10, 1), .082, .0205, ROE, C(.66, .50, .37));
            Ruff(m, DEERNECK, field, 34, 1.0, 2.3, .034, Mix(SHANK, ROE, .55)); Scut(m, .408, -.182);
        }
        // ---- the deer whose head turns by itself (it drinks, grazes, looks up): the head with its neck apart
        static Sinew[] StagFore() => Sinews(C2(.0340, .3600, .1500, .0300), C2(.0420, .3050, .1590, .0245), C2(.0450, .2500, .1625, .0182), C2(.0450, .2010, .1630, .0148), C2(.0450, .1740, .1640, .0166), C2(.0450, .1440, .1610, .0114), C2(.0450, .0760, .1600, .0100), C2(.0450, .0480, .1610, .0132), C2(.0450, .0300, .1635, .0116));
        static Sinew[] StagHind() => Sinews(C2(.0340, .3700, -.1520, .0350), C2(.0420, .3150, -.1490, .0295), C2(.0450, .2620, -.1550, .0215), C2(.0450, .2170, -.1700, .0156), C2(.0450, .1840, -.1780, .0163), C2(.0450, .1500, -.1740, .0119), C2(.0450, .0800, -.1630, .0102), C2(.0450, .0480, -.1600, .0132), C2(.0450, .0300, -.1570, .0116));
        internal static Func<double, double, double, double> StagField()
        {
            var barrel = Along(new[,] { { -.212, .394, .026, .030, .038 }, { -.174, .382, .048, .052, .062 }, { -.095, .368, .058, .062, .069 }, { 0, .362, .061, .063, .074 }, { .085, .366, .058, .065, .077 }, { .140, .377, .049, .064, .070 }, { .180, .390, .037, .050, .054 }, { .200, .398, .025, .034, .038 } });
            return Fourfooted(barrel, Sinews(C2(.0240, .3980, -.1820, .0370), C2(.0350, .3400, -.1700, .0350)), StagHind(), Sinews(C2(.0240, .3900, .1400, .0360), C2(.0350, .3300, .1560, .0310)), StagFore(), .026, .004);
        }
        static void StagBody(Sculpt m)
        {
            var field = StagField(); double[] Leggy(double y) => Mix(SHANK, ROE, Ease(.15, .32, y)); double[] Coat(double[] p, double[] n) => p[1] < .315 && Math.Abs(p[0]) > .022 && Math.Abs(p[2]) > .115 ? Leggy(p[1]) : HartCoat(p, n, -.240);
            const double KNEE = .222; Flesh(m, field, C(-.085, KNEE - .010, -.255), C(.085, .470, .245), .0165, Coat, (p, n) => Open(field, p, n, .036, .70)); Shanks(m, StagFore(), StagHind(), .0450, .1655, -.1545, KNEE + .003, .0255, .026, .0088, .004, Leggy, HOOF, .80); Scut(m, .430, -.226);
        }
        const double STAGUP = -.330, STAGON = -.136;
        static void StagHead(Sculpt m)
        {
            double[,] rows = { { -.044, -.045, .034, .042, .062 }, { -.018, .005, .038, .044, .060 }, { .014, .070, .033, .036, .050 }, { .044, .135, .0275, .030, .039 }, { .064, .190, .0255, .027, .030 }, { .076, .222, .0170, .016, .020 } }; var neck = Along(rows); var head = HartHead(STAGUP, STAGON); double Field(double x, double y, double z) => Melted(neck(x, y, z), head(x, y, z), .020);
            double[] Coat(double[] p, double[] n) => HartFace(Mix(Mix(ROE, SHANK, .5 * Ease(.55, .95, n[1] - n[2]) * Ease(.026, .010, Math.Abs(p[0]))), PALE, .5 * Ease(.75, 1.1, n[2] - n[1])), p, n, STAGUP, STAGON);
            Flesh(m, Field, C(-.050, -.118, -.100), C(.050, .182, .100), .0150, Coat); Flesh(m, Field, C(-.050, .168, .010), C(.050, .305, .215), .0088, Coat, (p, n) => Open(Field, p, n, .018, .78)); HartEyes(m, Field, STAGUP, STAGON, .0082); Ears(m, C(.021, .276, .064), C(.92, .52, -.18), C(.25, -.10, 1), .076, .0195, ROE, C(.66, .50, .37));
            Ruff(m, rows, Field, 40, .9, 2.6, .038, Mix(SHANK, ROE, .45));
        }

        // ---- the moose
        static Sinew[] MooseFore() => Sinews(C2(.0450, .4150, .1500, .0420), C2(.0550, .3450, .1580, .0325), C2(.0580, .2820, .1620, .0232), C2(.0580, .2260, .1625, .0188), C2(.0580, .1960, .1640, .0214), C2(.0580, .1600, .1610, .0148), C2(.0580, .0850, .1600, .0130), C2(.0580, .0550, .1610, .0170), C2(.0580, .0340, .1640, .0150));
        static Sinew[] MooseHind() => Sinews(C2(.0450, .4300, -.1520, .0480), C2(.0550, .3600, -.1500, .0385), C2(.0580, .2980, -.1560, .0280), C2(.0580, .2440, -.1720, .0202), C2(.0580, .2100, -.1810, .0210), C2(.0580, .1720, -.1760, .0154), C2(.0580, .0900, -.1630, .0132), C2(.0580, .0550, -.1600, .0170), C2(.0580, .0340, -.1560, .0150));
        internal static Func<double, double, double, double> MooseField()
        {
            var barrel = Along(new[,] { { -.200, .468, .034, .040, .044 }, { -.165, .468, .062, .076, .072 }, { -.090, .466, .076, .092, .088 }, { 0, .466, .081, .104, .101 }, { .066, .470, .080, .128, .113 }, { .112, .474, .072, .144, .118 }, { .154, .478, .062, .126, .112 }, { .186, .482, .046, .088, .088 }, { .208, .485, .030, .052, .054 } });
            return Fourfooted(barrel, Sinews(C2(.0320, .4900, -.1720, .0480), C2(.0450, .4050, -.1620, .0460)), MooseHind(), Sinews(C2(.0300, .5150, .1100, .0460), C2(.0460, .4000, .1500, .0430)), MooseFore(), .034, .005);
        }
        static void MooseBody(Sculpt m)
        {
            var field = MooseField(); double[] Shin(double y) => Mix(STOCKING, BROWN, Ease(.20, .335, y)); double[] Coat(double[] p, double[] n) => p[1] < .345 && Math.Abs(p[0]) > .024 && Math.Abs(p[2]) > .105 ? Shin(p[1]) : Mix(BROWN, UNDER, Math.Max(Ease(.05, .85, -n[1]), .45 * Ease(.03, .15, p[2])));
            const double KNEE = .250; Flesh(m, field, C(-.110, KNEE - .012, -.250), C(.110, .635, .250), .0200, Coat, (p, n) => Open(field, p, n, .045, .70)); Shanks(m, MooseFore(), MooseHind(), .0580, .1660, -.1540, KNEE + .004, .0290, .034, .0108, .005, Shin, HOOF, .98);
            for (int k = 0; k < 34; k++) { double z = .020 + .180 * k / 33; int s = k % 2 == 0 ? 1 : -1; var p = Skin(field, C(0, .500, z), C(s * .10, 1, 0)); Lock(m, p, Sculpt.Unit(C(s * .45, -.12, -1)), Sculpt.Unit(C(s * .6, 1, 0)), .050 + .02 * Sculpt.Dice(k, 61), .0105, UNDER, .95 + .6 * Sculpt.Dice(k, 62), .2); }
            m.Stick(new[] { C(0, .535, -.200), C(0, .515, -.226), C(0, .478, -.234) }, new[] { .015, .015, .007 }, UNDER, t => 1.1);
        }
        static void MooseHead(Sculpt m)
        {
            double[,] rows = { { -.060, -.030, .048, .062, .084 }, { -.025, -.006, .057, .074, .096 }, { .025, .030, .050, .068, .086 }, { .070, .064, .041, .056, .064 }, { .104, .086, .032, .036, .040 } }; var collar = new Hide(rows); var neck = Along(rows);
            Sinew skull = new Sinew(0, .1000, .0820, .0300, 0, .0900, .1240, .0350), face = new Sinew(0, .0900, .1240, .0330, 0, .0160, .2320, .0290), jowl = new Sinew(.0160, .0620, .1080, .0310, .0130, .0450, .1450, .0260), jaw = new Sinew(0, .0400, .1550, .0270, 0, -.0530, .2660, .0170), snout = new Sinew(0, .0060, .2380, .0320, .0060, -.0350, .2920, .0355), lip = new Sinew(.0050, -.0420, .3020, .0330, .0070, -.0700, .3140, .0225), wing = new Sinew(.0220, -.0370, .3140, .0150, .0230, -.0500, .3210, .0140), brow = new Sinew(.0310, .1130, .1130, .0125, .0330, .1000, .1360, .0100);
            double Field(double x, double y, double z)
            {
                x = Math.Abs(x); double h = Melted(Melted(skull.Far(x, y, z), face.Far(x, y, z), .016), Melted(jowl.Far(x, y, z), jaw.Far(x, y, z), .022), .024); h = Melted(h, Melted(snout.Far(x, y, z), lip.Far(x, y, z), .014), .022); h = Melted(h, wing.Far(x, y, z), .012); h = Melted(h, brow.Far(x, y, z), .013); return Melted(h, neck(x, y, z), .030);
            }
            double[] Coat(double[] p, double[] n) { double front = p[2] - .55 * (p[1] + .040); return Mix(Mix(BROWN, UNDER, .7 * Ease(-.2, .9, -n[1])), NOSE, Ease(.235, .300, front) * Ease(.150, .200, p[2])); }
            Flesh(m, Field, C(-.080, -.150, -.150), C(.080, .160, .080), .0190, Coat); Flesh(m, Field, C(-.062, -.110, .062), C(.062, .160, .350), .0110, Coat, (p, n) => Open(Field, p, n, .022, .78));
            foreach (int s in new[] { -1, 1 })
            {
                var e = Skin(Field, C(.012 * s, .0950, .1330), C(s, .05, .10)); Orb(m, C(e[0] - .0030 * s, e[1], e[2]), .0062, .0083, .0090, y => C(.014, .010, .008), 9, 6); Ball(m, e[0] + .0027 * s, e[1] + .0035, e[2] + .0030, .0022, .0022, .0022, C(.85, .85, .82)); m.Stick(new[] { C(e[0] - .0005 * s, e[1] + .0030, e[2] - .0098), C(e[0] + .0010 * s, e[1] + .0081, e[2] - .0035), C(e[0] + .0010 * s, e[1] + .0081, e[2] + .0035), C(e[0] - .0010 * s, e[1] + .0028, e[2] + .0098) }, new[] { .0014, .0026, .0026, .0014 }, UNDER, t => .9, 5);
                var hole = Skin(Field, C(.0150 * s, -.0420, .3120), C(.72 * s, .10, .68)); Orb(m, C(hole[0] - .0010 * s, hole[1], hole[2] - .0020), .0060, .0100, .0058, y => C(.012, .008, .007), 9, 6);
                var mouth = new double[7][]; for (int k = 0; k < 7; k++) { double t = k / 6.0; mouth[k] = Skin(Field, C(0, -.0480 - .0230 * t, .2560 + .0540 * t), C(s * (1 - t), -.10 - .35 * t, .9 * t * t)); } m.Stick(mouth, new[] { .0006, .0015, .0018, .0018, .0018, .0018, .0018 }, C(.030, .020, .016), t => 1, 4);
            }
            Ears(m, C(.030, .118, .078), C(.85, .75, -.25), C(.35, .15, 1), .080, .0190, BROWN, C(.30, .21, .14));
            // the bell under its throat, a ruff along the neck
            for (int k = 0; k < 16; k++) { double w = k * 2.4, r = Sculpt.Dice(k, 63); var g = C(Math.Sin(w), 0, Math.Cos(w)); Lock(m, C(g[0] * .009, .018 - .018 * r, .098 + g[2] * .014), Sculpt.Unit(C(g[0] * .06, -1, -.05)), g, .078 + .032 * Sculpt.Dice(k, 64), .0095, UNDER, .9 + .7 * Sculpt.Dice(k, 65), 0, true); }
            for (int k = 0; k < 26; k++) { double u = .4 + 3.1 * k / 25; int s = k % 2 == 0 ? 1 : -1; var a = collar.At(u, Math.PI / 2 - s * .3); var g = collar.Out(u, Math.PI / 2 - s * .3); var p = Skin(Field, C(a[0] - g[0] * .012, a[1] - g[1] * .012, a[2] - g[2] * .012), g); Lock(m, p, Sculpt.Unit(C(s * .5, -.30, -.75)), Sculpt.Unit(C(s * .7, 1, -.2)), .046, .0100, UNDER, .95 + .6 * Sculpt.Dice(k, 66), .25); }
        }
    }
}
