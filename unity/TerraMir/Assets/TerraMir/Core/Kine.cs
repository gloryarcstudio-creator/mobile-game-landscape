// Step U1153 (Core/Flesh): the cow and her calf of one skin, like the horses. Before, four tubes stood under a sausage, the neck met the shoulders in a hard line and the hooves were round like a horse's. Now the back is
// straight, the hips stand out, a dewlap hangs under the neck, the udder grows out of the belly; the muzzle is broad and wet, and every foot has two claws. Feet, back and head are where they were.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // a beast on four legs as a field: what melts into its barrel before and behind, then its legs. x is told without its sign: a beast is the same on both sides
        internal static Func<double, double, double, double> Fourfooted(Func<double, double, double, double> trunk, Sinew[] haunch, Sinew[] hind, Sinew[] shoulder, Sinew[] fore, double soft, double joint)
        {
            return (x, y, z) =>
            {
                x = Math.Abs(x); bool back = z < 0; double d = trunk(x, y, z), h = Melted(Far(back ? haunch : shoulder, x, y, z, soft), Far(back ? hind : fore, x, y, z, joint), soft * .8); return Melted(d, h, soft * 1.2);
            };
        }
        static Func<double, double, double, double> Along(double[,] rows) { var hide = new Hide(rows); return new Backbone(hide.Row, rows.GetLength(0)).Far; }
        // how open the skin is to the sky, for its shade: 1 where nothing is near, less in folds
        static double Open(Func<double, double, double, double> field, double[] p, double[] n, double reach, double dark) => dark + (1 - dark) * TerraMath.Clamp(field(p[0] + n[0] * reach, p[1] + n[1] * reach, p[2] + n[2] * reach) / reach, 0, 1);
        // the lower legs in smaller cubes, and a cloven hoof under each: x, z of the feet, how high the hoof is
        static void Shanks(Sculpt m, Sinew[] fore, Sinew[] hind, double x, double zf, double zh, double top, double foot, double wide, double cell, double joint, Func<double, double[]> shin, double[] hoof, double size)
        {
            foreach (int s in new[] { -1, 1 }) for (int e = 0; e < 2; e++)
            {
                var leg = e == 0 ? fore : hind; double z = e == 0 ? zf : zh, a = z, c = z; foreach (var b in leg) b.Reach(top, ref a, ref c); a -= cell; c += cell; Flesh(m, (px, py, pz) => Far(leg, px * s, py, pz, joint), C(x * s - wide, foot, a), C(x * s + wide, top + cell * .6, c), cell, (p, n) => shin(p[1]), (p, n) => .86 + .14 * Ease(foot, foot + .06, p[1])); Cloven(m, x * s, z, hoof, size);
            }
        }
        // two claws side by side, pointed before, a little apart
        static void Cloven(Sculpt m, double x, double z, double[] c, double size)
        {
            const int S = 10; double[,] row = { { .0330, .02, -.0030 }, { .0330, .90, -.0030 }, { .0270, .98, -.0015 }, { .0110, 1.06, .0015 }, { .0015, 1.12, .0030 }, { 0, 1.08, .0030 } }; int n = row.GetLength(0); foreach (int s in new[] { -1, 1 })
            {
                int from = m.Count, first = m.Tri.Count; double[] At(int k, int q) { double w = 2 * Math.PI * q / S, a = Math.Cos(w), b = Math.Sin(w), r = row[k, 1] * size, point = b > 0 ? 1.45 : 1; return C(x + s * (.0118 * size - .0030 * size * Math.Max(0, b)) + a * .0106 * r * (b > 0 ? 1 - .30 * b * b : 1), row[k, 0] * size, z + row[k, 2] * size + b * .0200 * r * point / 1.12); }
                for (int k = 0; k < n; k++) for (int q = 0; q < S; q++) { double w = 2 * Math.PI * q / S; m.Corner(At(k, q), C(Math.Cos(w), k == 0 ? 9 : k == 1 ? 1.2 : .22, Math.Sin(w) * .6), c, k < 2 ? 1.15 : 1); }
                for (int k = 0; k < n - 1; k++) for (int q = 0; q < S; q++) { int a = from + k * S + q, b = from + k * S + (q + 1) % S; m.Lay(a, b, a + S); m.Lay(b, b + S, a + S); } m.Settle(first);
                int sole = m.Corner(C(x + s * .0118 * size, 0, z + .0030 * size), C(0, -1, 0), c, .8), ring = m.Count; for (int q = 0; q < S; q++) { var p = At(n - 1, q); m.Corner(C(p[0], 0, p[2]), C(0, -1, 0), c, .8); } for (int q = 0; q < S; q++) m.Face(sole, ring + q, ring + (q + 1) % S);
            }
        }

        // ---- the cow
        static Sinew[] CowFore() => Sinews(C2(.0560, .2500, .1270, .0440), C2(.0660, .1950, .1310, .0320), C2(.0700, .1480, .1335, .0222), C2(.0700, .1240, .1350, .0238), C2(.0700, .1000, .1330, .0178), C2(.0700, .0580, .1300, .0162), C2(.0700, .0420, .1310, .0204), C2(.0700, .0260, .1350, .0180));
        static Sinew[] CowHind() => Sinews(C2(.0560, .2650, -.1280, .0500), C2(.0660, .2050, -.1290, .0370), C2(.0700, .1560, -.1390, .0240), C2(.0700, .1220, -.1470, .0228), C2(.0700, .1000, -.1420, .0180), C2(.0700, .0580, -.1320, .0166), C2(.0700, .0420, -.1300, .0206), C2(.0700, .0260, -.1260, .0180));
        internal static Func<double, double, double, double> CowField()
        {
            var barrel = Along(new[,] { { -.190, .272, .040, .034, .044 }, { -.165, .264, .066, .062, .074 }, { -.120, .255, .084, .074, .086 }, { -.060, .249, .098, .081, .095 }, { 0, .246, .103, .084, .099 }, { .060, .247, .097, .083, .094 }, { .110, .253, .080, .080, .090 }, { .150, .260, .060, .068, .078 }, { .176, .266, .042, .048, .056 } });
            var neck = Along(new[,] { { .110, .272, .048, .054, .070 }, { .150, .287, .044, .046, .066 }, { .186, .305, .037, .039, .054 }, { .214, .318, .032, .032, .044 } });
            Sinew hook = new Sinew(.0460, .3060, -.1080, .0150, .0560, .2980, -.1180, .0130), pin = new Sinew(.0160, .2920, -.1700, .0260, .0220, .2780, -.1740, .0260), dewlap = new Sinew(0, .1950, .1500, .0140, 0, .2520, .2020, .0090), wither = new Sinew(0, .3080, .0500, .0170, 0, .3080, .1200, .0170), udder = new Sinew(0, .1640, -.1080, .0400, 0, .1620, -.0760, .0370);
            var trunk = new Func<double, double, double, double>((x, y, z) => { double d = barrel(x, y, z); if (z < 0) return Melted(Melted(d, Math.Min(hook.Far(x, y, z), pin.Far(x, y, z)), .045), udder.Far(x, y, z), .018); return Melted(Melted(Melted(d, neck(x, y, z), .045), dewlap.Far(x, y, z), .040), wither.Far(x, y, z), .035); });
            var body = Fourfooted(trunk, Sinews(C2(.0420, .2740, -.1450, .0480), C2(.0540, .2350, -.1400, .0440)), CowHind(), Sinews(C2(.0420, .2780, .1080, .0380), C2(.0540, .2300, .1300, .0390)), CowFore(), .030, .006);
            var head = CowHead(1, 0, 0); return (x, y, z) => { double d = body(x, y, z); return z < .150 ? d : Melted(d, head(x, y, z), .024); };
        }
        // her head, or the calf's, which is smaller (size) and sits elsewhere
        static Func<double, double, double, double> CowHead(double size, double up, double on)
        {
            Sinew skull = new Sinew(0, .3440, .2100, .0260, 0, .3230, .2450, .0330), poll = new Sinew(0, .3560, .2060, .0130, .0190, .3530, .2070, .0120), face = new Sinew(0, .3230, .2450, .0310, 0, .2900, .3040, .0250), jowl = new Sinew(.0130, .3060, .2230, .0260, .0120, .2920, .2520, .0220), jaw = new Sinew(0, .2870, .2620, .0200, 0, .2670, .3100, .0160), muzzle = new Sinew(0, .2800, .3180, .0250, .0130, .2770, .3180, .0220), wing = new Sinew(.0160, .2860, .3250, .0110, .0180, .2820, .3280, .0105), chin = new Sinew(0, .2590, .3130, .0120, .0050, .2590, .3130, .0115), brow = new Sinew(.0290, .3470, .2270, .0110, .0310, .3400, .2440, .0085);
            return (x, y, z) =>
            {
                x = Math.Abs(x) / size; y = (y - up - .300) / size + .300; z = (z - on - .250) / size + .250; double h = Melted(Melted(skull.Far(x, y, z), poll.Far(x, y, z), .018), face.Far(x, y, z), .015); h = Melted(h, Melted(jowl.Far(x, y, z), jaw.Far(x, y, z), .020), .022); h = Melted(h, muzzle.Far(x, y, z), .020); h = Melted(h, Math.Min(wing.Far(x, y, z), chin.Far(x, y, z)), .010); return Melted(h, brow.Far(x, y, z), .012) * size;
            };
        }
        // how deep in one of these patches (at, how large) a place is, below 0 outside
        static double Spotted(double[] p, double[][] patches)
        {
            double deep = -9; foreach (var q in patches) { double x = p[0] - q[0], y = p[1] - q[1], z = p[2] - q[2]; deep = Math.Max(deep, q[3] * (1 + .13 * Math.Sin(p[2] * 95 + q[0] * 60) + .10 * Math.Sin(p[1] * 120 + q[2] * 70)) - Math.Sqrt(x * x + y * y + z * z)); }
            return deep;
        }
        // the white blaze between the eyes, in the places of the cow's head
        static double Blaze(double[] p) => Math.Min(.0150 + .010 * Ease(.325, .350, p[1]) - Math.Abs(p[0]), Math.Min(p[2] - .2080, p[1] - .318 + .555 * (p[2] - .21)));
        static void Cow(Sculpt m)
        {
            var field = CowField(); double[] sock = C(.76, .71, .63);
            // black or not: her patches, the neck and the head, but for the blaze and the nose
            double Black(double[] p) => Math.Min(Math.Max(Spotted(p, PATCH), p[2] + .30 * (p[1] - .290) - .162 + .005 * Math.Sin(p[1] * 80 + p[0] * 60)), Math.Min(-Blaze(p), .302 - (p[2] - .62 * (p[1] - .300))));
            double[] Coat(double[] p, double[] n)
            {
                if (Black(p) > 0) return BLACK; if (p[1] < .155 && Math.Abs(p[0]) > .035 && Math.Abs(p[2]) > .09) return Mix(sock, WHITE, Ease(.03, .12, p[1])); if (p[2] > .16) return Mix(WHITE, PINK, Ease(.298, .306, p[2] - .62 * (p[1] - .300)));
                var c = Mix(WHITE, C(.74, .66, .56), Ease(.21, .155, p[1]) * Ease(.1, .8, -n[1])); return p[2] < 0 ? Mix(c, PINK, Ease(.178, .162, p[1]) * Ease(.058, .048, Math.Sqrt(p[0] * p[0] + (p[2] + .092) * (p[2] + .092) * .62))) : c;
            }
            const double KNEE = .150; Flesh(m, field, C(-.130, KNEE - .012, -.240), C(.130, .372, .192), .0186, Coat, (p, n) => Open(field, p, n, .045, .70), Black); Flesh(m, field, C(-.066, .175, .176), C(.066, .386, .362), .0110, Coat, (p, n) => Open(field, p, n, .022, .78), Black);
            Shanks(m, CowFore(), CowHind(), .0700, .1370, -.1230, KNEE + .004, .0270, .036, .0120, .006, y => Mix(sock, WHITE, Ease(.03, .12, y)), HOOF, 1.0); CowFace(m, field, 1, 0, 0, .0080, BLACK);
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.020 * s, .358, .206), C(.044 * s, .369, .207), C(.061 * s, .386, .213), C(.064 * s, .408, .219) }, new[] { .0100, .0090, .0066, .0018 }, C(.72, .64, .47), t => t > .75 ? .45 : 1, 8);
            Ears(m, C(.034, .345, .206), C(1, -.12, -.22), C(.1, -.25, 1), .058, .0165, BLACK, C(.42, .25, .20));
            for (int k = 0; k < 13; k++) { double x = (k % 5 - 2) * .0055; Lock(m, C(x, .366 + .003 * (k / 5), .206 + .004 * (k / 5)), Sculpt.Unit(C(x * 30 + (Sculpt.Dice(k, 71) - .5) * .8, .10, 1)), Sculpt.Unit(C(x * 10, 1, .45)), .030 + .012 * Sculpt.Dice(k, 72), .0075, WHITE, .92 + .16 * Sculpt.Dice(k, 73), .5, true); }
            foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(.019 * s, .138, -.092 + .018 * e), C(.0205 * s, .124, -.092 + .019 * e), C(.0205 * s, .113, -.092 + .019 * e) }, new[] { .0072, .0060, .0042 }, PINK, t => .92, 6);
        }
        // ---- her calf: long legs, a short body and a large head
        static Sinew[] CalfFore() => Sinews(C2(.0400, .2080, .0880, .0300), C2(.0470, .1700, .0910, .0230), C2(.0500, .1330, .0930, .0165), C2(.0500, .1080, .0945, .0186), C2(.0500, .0860, .0925, .0132), C2(.0500, .0500, .0900, .0120), C2(.0500, .0360, .0910, .0156), C2(.0500, .0220, .0940, .0138));
        static Sinew[] CalfHind() => Sinews(C2(.0400, .2180, -.0880, .0350), C2(.0470, .1800, -.0890, .0270), C2(.0500, .1400, -.0965, .0180), C2(.0500, .1080, -.1030, .0174), C2(.0500, .0860, -.0985, .0134), C2(.0500, .0500, -.0915, .0122), C2(.0500, .0360, -.0900, .0158), C2(.0500, .0220, -.0870, .0138));
        internal static Func<double, double, double, double> CalfField()
        {
            var barrel = Along(new[,] { { -.130, .222, .026, .024, .032 }, { -.112, .218, .046, .044, .052 }, { -.080, .214, .058, .053, .058 }, { -.040, .211, .064, .055, .061 }, { .010, .210, .066, .056, .063 }, { .050, .212, .062, .057, .062 }, { .085, .217, .051, .054, .058 }, { .110, .223, .038, .045, .049 }, { .124, .229, .028, .034, .038 } });
            var neck = Along(new[,] { { .076, .234, .032, .038, .046 }, { .104, .254, .029, .032, .043 }, { .130, .272, .026, .027, .036 }, { .150, .284, .023, .023, .030 } }); var pin = new Sinew(.0140, .2430, -.1180, .0140, .0180, .2310, -.1230, .0140);
            var trunk = new Func<double, double, double, double>((x, y, z) => { double d = barrel(x, y, z); return z < 0 ? Melted(d, pin.Far(x, y, z), .030) : Melted(d, neck(x, y, z), .034); });
            var body = Fourfooted(trunk, Sinews(C2(.0290, .2260, -.0980, .0340), C2(.0390, .1950, -.0950, .0310)), CalfHind(), Sinews(C2(.0290, .2260, .0760, .0280), C2(.0390, .1920, .0900, .0280)), CalfFore(), .022, .005); var head = CowHead(CALF, CALFUP, CALFON); return (x, y, z) => { double d = body(x, y, z); return z < .100 ? d : Melted(d, head(x, y, z), .018); };
        }
        const double CALF = .80, CALFUP = -.018, CALFON = -.078;
        static void Calf(Sculpt m)
        {
            var field = CalfField(); double[] sock = C(.80, .75, .67); double[] Down(double y) => Mix(sock, RUST, Ease(.105, .145, y));
            double[] Cow(double[] p) => C(p[0] / CALF, (p[1] - CALFUP - .300) / CALF + .300, (p[2] - CALFON - .250) / CALF + .250); double White(double[] p) => Math.Max(Spotted(p, SPLASH), Blaze(Cow(p)));
            double[] Coat(double[] p, double[] n)
            {
                if (p[1] < .150 && Math.Abs(p[0]) > .026 && Math.Abs(p[2]) > .062) return Down(p[1]); var q = Cow(p); var c = White(p) > 0 ? WHITE : Mix(RUST, WHITE, Ease(.182, .166, p[1] + .004 * Math.Sin(p[2] * 90)) * Ease(.2, .6, -n[1])); return q[2] < .196 ? c : Mix(c, PINK, Ease(.298, .306, q[2] - .62 * (q[1] - .300)));
            }
            const double KNEE = .128; Flesh(m, field, C(-.088, KNEE - .010, -.170), C(.088, .310, .112), .0155, Coat, (p, n) => Open(field, p, n, .032, .70), White); Flesh(m, field, C(-.056, .160, .100), C(.056, .350, .262), .0098, Coat, (p, n) => Open(field, p, n, .018, .78), White);
            Shanks(m, CalfFore(), CalfHind(), .0500, .0955, -.0855, KNEE + .003, .0220, .028, .0092, .005, Down, HOOF, .80); CowFace(m, field, CALF, CALFUP, CALFON, .0088, C(.10, .035, .014)); Ears(m, C(.028, .318, .137), C(1, .05, -.18), C(.1, -.25, 1), .050, .0155, RUST, C(.52, .30, .22));
            for (int k = 0; k < 9; k++) { double x = (k % 5 - 2) * .0050; Lock(m, C(x, .330 + .003 * (k / 5), .136 + .004 * (k / 5)), Sculpt.Unit(C(x * 30 + (Sculpt.Dice(k, 77) - .5) * .8, .15, 1)), Sculpt.Unit(C(x * 10, 1, .45)), .024 + .010 * Sculpt.Dice(k, 78), .0065, RUST, .95 + .3 * Sculpt.Dice(k, 79), .5, true); }
        }
        // eyes with lids, nostrils and the mouth of a cow (size 1) or of her calf, laid on the skin
        static void CowFace(Sculpt m, Func<double, double, double, double> field, double size, double up, double on, double eye, double[] lid)
        {
            double[] At(double x, double y, double z) => C(x * size, .300 + (y - .300) * size + up, .250 + (z - .250) * size + on);
            foreach (int s in new[] { -1, 1 })
            {
                var e = Skin(field, At(.012 * s, .3340, .2400), C(s, .06, .12)); Orb(m, C(e[0] - .0030 * s, e[1], e[2]), eye * .75, eye, eye * 1.1, y => C(.014, .010, .008), 9, 6); Ball(m, e[0] + eye * .32 * s, e[1] + eye * .42, e[2] + eye * .36, .0022, .0022, .0022, C(.85, .85, .82)); double[] L(double y, double z, double x) => C(e[0] + x * s, e[1] + y * eye, e[2] + z * eye);
                m.Stick(new[] { L(.35, -1.2, -.0005), L(.98, -.42, .0010), L(.98, .42, .0010), L(.32, 1.2, -.0010) }, new[] { .0014, .0026, .0026, .0014 }, lid, t => 1.4, 5);
                var hole = Skin(field, At(.0120 * s, .2830, .3200), C(.62 * s, .22, .76)); Orb(m, C(hole[0], hole[1], hole[2] - .0022), .0062 * size, .0050 * size, .0042 * size, y => C(.10, .035, .030), 8, 5);
                var mouth = new double[8][]; for (int k = 0; k < 8; k++) { double t = k / 7.0; var to = C(s * (1 - t), -.02, 1.1 * t * t); mouth[k] = Skin(field, At(0, .2700 - .0010 * t, .2900 + .0280 * t), to); to = Sculpt.Unit(to); for (int q = 0; q < 3; q++) mouth[k][q] += to[q] * .0002; } m.Stick(mouth, new[] { .0004 * size, .0011 * size, .0015 * size, .0015 * size, .0015 * size, .0015 * size, .0015 * size, .0015 * size }, C(.30, .13, .11), t => 1, 4);
            }
        }
    }
}
