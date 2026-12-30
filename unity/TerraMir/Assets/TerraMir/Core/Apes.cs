// Step U1167 (Core/Flesh): the monkeys and the chimpanzee, of one skin each: shoulders that go over into arms, knees drawn up, fingers and toes, a face with a brow, lids and lips. Before: a barrel with balls for its
// thighs, the arms sticks beside it.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // locks round a limb from a to b, lying on the skin and hanging down
        static void Tufts(Sculpt m, Func<double, double, double, double> field, double[] a, double[] b, int n, double length, double wide, Func<double[], double, double[]> paint, int seed, double fall = 1, double lift = .06)
        {
            var d = Sculpt.Unit(Sculpt.Less(b, a)); var e = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .9 ? C(0, 1, 0) : C(0, 0, 1))); var f = Rounding.Cross(d, e);
            for (int k = 0; k < n; k++)
            {
                double t = (k + .5 * Sculpt.Dice(k, seed)) / n, w = k * 2.39996; var g = C(e[0] * Math.Cos(w) + f[0] * Math.Sin(w), e[1] * Math.Cos(w) + f[1] * Math.Sin(w), e[2] * Math.Cos(w) + f[2] * Math.Sin(w)); var p = Skin(field, Mix(a, b, t), g); if (Math.Abs(field(p[0], p[1], p[2])) > .001) continue; var o = Slope(field, p); double q = o[1] * fall;      // down along the skin; short where it slopes
                Lock(m, Plus(p, o, -.0010), Sculpt.Unit(C(d[0] * .5 + o[0] * (q + lift), d[1] * .5 - fall + o[1] * (q + lift), d[2] * .5 + o[2] * (q + lift))), o, length * (.75 + .5 * Sculpt.Dice(k, seed + 1)) * (1 - .5 * Math.Max(0, o[1])), wide, paint(p, Sculpt.Dice(k, seed + 2)), 1, .04, true);
            }
        }
        // four fingers from a palm, bent; at: the knuckles in the middle, on: where they point, side: along the knuckles
        static void Fingers(Sculpt m, double[] at, double[] on, double[] side, double wide, double r, double length, double[] bend, double[] c)
        {
            for (int k = 0; k < 4; k++) { double e = (k - 1.5) / 3, l = length * (1 - .5 * e * e); var p = Plus(at, side, e * wide); var q = Plus(Plus(p, on, l * .55), side, e * wide * .15); var t = Plus(Plus(q, on, l * .30), bend, l * .40); m.Stick(new[] { Plus(p, on, -r), q, t }, new[] { r, r * .95, r * .55 }, c, u => 1, 6); }
        }

        // ---- the chimpanzee sits, its knees drawn up, its hands in its lap
        internal static Func<double, double, double, double> ChimpField()
        {
            var back = Sinews(C2(0, .0480, -.0080, .0480), C2(0, .0920, -.0040, .0490), C2(0, .1360, .0030, .0460), C2(0, .1680, .0060, .0340), C2(0, .1960, .0060, .0310)); Sinew breast = new Sinew(.0120, .1080, .0040, .0420, .0200, .1480, .0060, .0330);
            var arm = Sinews(C2(.0370, .1600, .0040, .0225), C2(.0620, .1120, .0060, .0165), C2(.0420, .0800, .0480, .0118), C2(.0260, .0720, .0620, .0098), C2(.0150, .0700, .0680, .0092)); var leg = Sinews(C2(.0290, .0360, .0040, .0300), C2(.0500, .0620, .0500, .0190), C2(.0450, .0220, .0580, .0125), C2(.0450, .0100, .0590, .0100), C2(.0485, .0078, .0860, .0082));
            Sinew skull = new Sinew(0, .2150, .0020, .0345, 0, .2130, .0170, .0330), brow = new Sinew(0, .2275, .0400, .0058, .0180, .2260, .0370, .0060), cheek = new Sinew(.0150, .2060, .0260, .0170, .0080, .1990, .0400, .0160), lips = new Sinew(.0060, .1990, .0440, .0160, .0040, .1950, .0500, .0135), nose = new Sinew(0, .2150, .0460, .0050, 0, .2060, .0570, .0052);
            return (x, y, z) =>
            {
                x = Math.Abs(x); double d = Melted(Far(back, x, y, z, .012), breast.Far(x, y, z), .020); d = Melted(d, Far(leg, x, y, z, .005), .010); d = Melted(d, Far(arm, x, y, z, .005), .010);
                if (y > .170) { double h = Melted(Melted(skull.Far(x, y, z), Melted(cheek.Far(x, y, z), lips.Far(x, y, z), .008), .010), nose.Far(x, y, z), .005); d = Melted(d, Melted(h, brow.Far(x, y, z), .006), .012); } return Math.Max(d, -y);
            };
        }
        static void TheChimpanzee(Sculpt m)
        {
            double[] fur = C(.022, .018, .016), light = C(.075, .064, .056), skin = C(.36, .225, .150), palm = C(.17, .105, .080); var field = ChimpField();
            // bare are the face from the brow to the chin, the hands and the feet
            double Bare(double[] p) { double x = Math.Abs(p[0]), y = p[1] - .2080, z = p[2]; double face = z > .012 && p[1] > .170 ? .0255 - Math.Sqrt(x * x * 1.05 + y * y * (y > 0 ? 1.30 : .95)) + .0035 * Ease(.012, .004, Math.Abs(x - .011)) * Ease(0, .015, y) : -1; double hand = Math.Min(.0310 - x, Math.Min(z - .0560, .0860 - p[1])), foot = Math.Min(.0165 - p[1], z - .040); return Math.Max(face, Math.Max(p[1] > .055 ? hand : -1, foot)); }
            Flesh(m, field, C(-.084, -.0030, -.062), C(.084, .254, .100), .0090, (p, n) => Bare(p) > 0 ? p[1] > .170 ? Mix(skin, fur, .30 * Ease(.216, .228, p[1]) + .22 * Ease(.4, 1, -n[1])) : palm : Mix(fur, light, .35 * Ease(.2, .9, n[1])), (p, n) => Open(field, p, n, .018, .74) * (.84 + .16 * Ease(0, .020, p[1])), Bare);
            double[] Black(double[] p, double t) => Mix(fur, light, .85 * t); Tufts(m, field, C(0, .165, .000), C(0, .060, -.010), 110, .026, .0046, Black, 1671); foreach (int s in new[] { -1, 1 })
            {
                Tufts(m, field, C(.0400 * s, .1560, .0040), C(.0610 * s, .1160, .0060), 16, .026, .0044, Black, 1674); Tufts(m, field, C(.0610 * s, .1100, .0080), C(.0440 * s, .0830, .0440), 18, .024, .0042, Black, 1677); Tufts(m, field, C(.0320 * s, .0400, .0120), C(.0490 * s, .0600, .0460), 12, .022, .0042, Black, 1680, 1, .02); Tufts(m, field, C(.0500 * s, .0580, .0520), C(.0455 * s, .0300, .0580), 9, .016, .0036, Black, 1683);
                Fingers(m, C(.0120 * s, .0690, .0730), Sculpt.Unit(C(-.55 * s, -.10, .80)), Sculpt.Unit(C(.80 * s, .10, .55)), .0170, .0034, .0165, C(0, .35, -1), palm); m.Stick(new[] { C(.0200 * s, .0780, .0640), C(.0150 * s, .0830, .0690), C(.0090 * s, .0830, .0725) }, new[] { .0040, .0036, .0022 }, palm, t => 1, 6);
                Fingers(m, C(.0490 * s, .0078, .0900), C(.10 * s, 0, .99), C(1, 0, 0), .0150, .0036, .0125, C(0, -.35, 0), palm); m.Stick(new[] { C(.0400 * s, .0075, .0740), C(.0345 * s, .0070, .0830), C(.0335 * s, .0052, .0905) }, new[] { .0046, .0042, .0026 }, palm, t => 1, 6);
                Ball(m, .0040 * s, .2045, .0618, .0021, .0017, .0014, INK); var lip = new double[6][]; for (int k = 0; k < 6; k++) { double t = k / 5.0; lip[k] = Skin(field, C(0, .1925 + .0030 * t * t, .0480), C(s * t * 1.1, -.04, 1 - .75 * t)); } m.Stick(lip, new[] { .0006, .0010, .0011, .0010, .0008, .0003 }, C(.085, .046, .034), t => 1, 4);
            }
            for (int k = 0; k < 52; k++) { double a = k * 2.39996, r = Math.Sqrt((k + .5) / 52); var p = Skin(field, C(0, .2140, .0040), C(Math.Sin(a) * r * 1.6, 1.05 - r * .95, -.10 + Math.Cos(a) * r * 1.2 - (Math.Cos(a) > 0 ? .55 * r : 0))); if (Bare(p) > -.0035) continue; var o = Slope(field, p); Lock(m, Plus(p, o, -.001), Sculpt.Unit(C(o[0] * -.10, -.75 + .55 * o[1], -.75 + .65 * o[2])), o, .0150, .0034, Black(p, .7 * Sculpt.Dice(k, 1691)), 1, .02, true); }
            Peepers(m, field, C(.0108, .2170, .0400), C(.20, 0, 1), .0050, C(.26, .115, .035), .60, C(.115, .068, .048), .72); Dish(m, C(.0330, .2160, .0040), C(1, .28, -.22), C(.25, 0, 1), .0170, .0135, .0050, skin, Mix(skin, fur, .45));
        }

        // ---- the colobus: black, a white fringe round its face and a white mantle down its flanks
        internal static Func<double, double, double, double> ColobusField()
        {
            var back = Sinews(C2(0, .0370, -.0140, .0310), C2(0, .0720, -.0090, .0345), C2(0, .1120, .0020, .0300), C2(0, .1370, .0060, .0225), C2(0, .1580, .0060, .0195)); Sinew breast = new Sinew(.0080, .0800, -.0040, .0290, .0130, .1200, .0040, .0215);
            var arm = Sinews(C2(.0230, .1300, .0060, .0145), C2(.0335, .0900, .0170, .0105), C2(.0300, .0400, .0350, .0076), C2(.0290, .0110, .0370, .0066), C2(.0290, .0062, .0450, .0058)); var leg = Sinews(C2(.0190, .0290, -.0060, .0225), C2(.0330, .0480, .0270, .0125), C2(.0330, .0130, .0050, .0080), C2(.0345, .0068, .0070, .0068), C2(.0365, .0056, .0260, .0056));
            Sinew skull = new Sinew(0, .1715, .0040, .0238, 0, .1700, .0140, .0228), muzzle = new Sinew(0, .1620, .0270, .0128, 0, .1580, .0370, .0092), brow = new Sinew(0, .1785, .0300, .0038, .0125, .1775, .0280, .0040), nose = new Sinew(0, .1700, .0350, .0036, 0, .1640, .0440, .0038);
            return (x, y, z) => { x = Math.Abs(x); double d = Melted(Far(back, x, y, z, .010), breast.Far(x, y, z), .014); d = Melted(d, Far(leg, x, y, z, .004), .008); d = Melted(d, Far(arm, x, y, z, .004), .007); if (y > .140) d = Melted(d, Melted(Melted(Melted(skull.Far(x, y, z), muzzle.Far(x, y, z), .008), nose.Far(x, y, z), .004), brow.Far(x, y, z), .005), .010); return Math.Max(d, -y); };
        }
        static void ColobusBody(Sculpt m)
        {
            double[] ink = C(.017, .016, .016), sheen = C(.060, .056, .055), white = C(.90, .90, .86), dim = C(.76, .76, .71), face = C(.062, .056, .055); var field = ColobusField(); double Mask(double[] p) => p[2] > .014 && p[1] > .145 ? .0178 - Math.Sqrt(p[0] * p[0] * 1.1 + (p[1] - .1665) * (p[1] - .1665)) : -1; double Ring(double[] p) => Math.Abs(Mask(p) + .0046) - .0046;       // the white band round it
            Flesh(m, field, C(-.054, -.0030, -.058), C(.054, .200, .060), .0064, (p, n) => Mask(p) > 0 ? face : Ring(p) < 0 ? white : Mix(ink, sheen, .5 * Ease(.2, .9, n[1])), (p, n) => Open(field, p, n, .013, .74) * (.84 + .16 * Ease(0, .014, p[1])), Ring);
            double[] Black(double[] p, double t) => Mix(ink, sheen, t); Tufts(m, field, C(0, .130, .004), C(0, .040, -.012), 70, .020, .0036, Black, 1701); foreach (int s in new[] { -1, 1 }) { Tufts(m, field, C(.0250 * s, .1240, .0080), C(.0320 * s, .0550, .0290), 16, .015, .0030, Black, 1704); Tufts(m, field, C(.0200 * s, .0320, .0000), C(.0320 * s, .0460, .0240), 9, .015, .0032, Black, 1707, 1, .02); }
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 54; k++)
            {
                double t = k / 53.0, q = .10 + 1.15 * (k * .6180340 % 1); var p = Skin(field, C(0, .1380 - .0940 * t, -.0060 - .0070 * t), C(s * Math.Cos(q), 0, -Math.Sin(q))); var o = Slope(field, p);
                Lock(m, Plus(p, o, -.0015), Sculpt.Unit(C(o[0] * .20 + .06 * s, -1, o[2] * .20 - .04)), o, .0380 + .0120 * Sculpt.Dice(k, 1363) - .012 * t, .0048, Mix(dim, white, .4 + .6 * Sculpt.Dice(k, 1364)), 1.04, .10, true);
            }
            for (int k = 0; k < 60; k++)
            {
                double a = -2.45 + (Math.PI + 1.76) * k / 59, x = Math.Cos(a), y = Math.Sin(a), up = Ease(.1, .8, y), low = Ease(.1, -.6, y); var p = Skin(field, C(0, .1665, .0100), C(x, y, .80 - .12 * (k % 3))); var o = Slope(field, p);
                Lock(m, Plus(p, o, -.001), Sculpt.Unit(C(o[0] * .60 + x * .30, o[1] * .55 - .75 * low, o[2] * .45 - .45 * (1 - low))), o, .0085 + .0040 * (1 - up) + .0085 * low, .0030, k % 3 == 0 ? dim : white, 1.03, .04, true);
            }
            foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .0027 * s, .1625, .0468, .0014, .0012, .0010, INK); var lip = new double[5][]; for (int k = 0; k < 5; k++) { double t = k / 4.0; lip[k] = Skin(field, C(0, .1545 + .0025 * t * t, .0350), C(s * t, -.05, 1 - .7 * t)); } m.Stick(lip, new[] { .0005, .0008, .0008, .0007, .0003 }, C(.018, .014, .014), t => 1, 4);
                Fingers(m, C(.0290 * s, .0050, .0485), C(0, 0, 1), C(1, 0, 0), .0095, .0022, .0095, C(0, -.35, 0), face); Fingers(m, C(.0367 * s, .0046, .0290), C(0, 0, 1), C(1, 0, 0), .0095, .0022, .0095, C(0, -.35, 0), face);
            }
            Peepers(m, field, C(.0082, .1710, .0280), C(.25, 0, 1), .0042, C(.62, .36, .10), .45, C(.030, .026, .026), .72);
        }

        // ---- howlers sit on a bough and hold it with hands and feet; the throat swells under the beard, and the jaw hangs in its own hinge
        internal static Func<double, double, double, double> HowlerField()
        {
            var back = Sinews(C2(0, .0600, -.0080, .0640), C2(0, .1300, -.0050, .0740), C2(0, .2000, .0000, .0700), C2(0, .2550, .0050, .0560), C2(0, .3080, .0080, .0420)); Sinew breast = new Sinew(.0200, .1500, .0060, .0620, .0300, .2180, .0060, .0480);
            var arm = Sinews(C2(.0600, .2420, .0080, .0350), C2(.1060, .1760, .0340, .0250), C2(.1140, .0980, .0660, .0185), C2(.1070, .0420, .0880, .0140), C2(.1050, .0230, .0980, .0135)); var leg = Sinews(C2(.0480, .0480, .0040, .0480), C2(.0880, .0860, .0720, .0280), C2(.0890, .0240, .0680, .0175), C2(.0890, .0010, .0780, .0140), C2(.0900, -.0070, .1040, .0120));
            return (x, y, z) => { x = Math.Abs(x); double d = Melted(Far(back, x, y, z, .020), breast.Far(x, y, z), .030); d = Melted(d, Far(leg, x, y, z, .008), .016); return Melted(d, Far(arm, x, y, z, .007), .014); };
        }
        static void HowlerBody(Sculpt m)
        {
            var field = HowlerField(); double Gold(double[] p) => Ease(.030, .062, Math.Abs(p[0])) * Ease(.050, .100, p[1]) * Ease(.265, .215, p[1]) * Ease(.075, .030, p[2]) * Ease(.112, .092, Math.Abs(p[0]));
            Flesh(m, field, C(-.142, -.026, -.092), C(.142, .358, .126), .0142, (p, n) => p[1] < .012 || p[2] > .088 && p[1] < .050 ? HWLSKIN : Mix(HWLBLACK, HWLGOLD, .75 * Gold(p)), (p, n) => Open(field, p, n, .030, .74));
            double[] Coat(double[] p, double t) => Mix(Mix(HWLBLACK, C(.085, .048, .024), t), HWLGOLD, Gold(p) * (.55 + .45 * t)); Tufts(m, field, C(0, .315, .008), C(0, .070, -.008), 210, .054, .0080, Coat, 951);
            foreach (int s in new[] { -1, 1 })
            {
                Tufts(m, field, C(.0660 * s, .2360, .0100), C(.1050 * s, .1800, .0320), 20, .046, .0074, Coat, 952); Tufts(m, field, C(.1060 * s, .1720, .0350), C(.1120 * s, .0700, .0760), 26, .036, .0064, Coat, 955); Tufts(m, field, C(.0560 * s, .0560, .0160), C(.0860 * s, .0820, .0640), 16, .038, .0066, Coat, 958, 1, .02);
                Fingers(m, C(.1040 * s, .0180, .1060), Sculpt.Unit(C(-.10 * s, -.75, .60)), C(1, 0, 0), .0230, .0058, .0240, C(0, -.6, -1), HWLSKIN); Fingers(m, C(.0900 * s, -.0080, .1100), Sculpt.Unit(C(0, -.45, .90)), C(1, 0, 0), .0220, .0056, .0230, C(0, -1, -.6), HWLSKIN);
            }
        }
        // the hinge of the jaw in the frame of the head
        public const double HINGEY = -.0230, HINGEZ = .0220;
        internal static Func<double, double, double, double> HowlerSkull()
        {
            Sinew nape = new Sinew(0, -.0040, -.0320, .0480, 0, .0060, -.0040, .0560), skull = new Sinew(0, .0130, .0060, .0540, 0, .0090, .0240, .0490), brow = new Sinew(0, .0330, .0540, .0085, .0270, .0300, .0450, .0092), cheek = new Sinew(.0290, .0000, .0300, .0290, .0130, -.0060, .0560, .0210), muzzle = new Sinew(0, -.0040, .0600, .0225, 0, -.0080, .0790, .0165), nose = new Sinew(0, .0150, .0660, .0070, 0, -.0010, .0900, .0080), throat = new Sinew(0, -.0360, -.0140, .0440, 0, -.0640, .0040, .0350);
            return (x, y, z) => { x = Math.Abs(x); double h = Melted(Melted(nape.Far(x, y, z), skull.Far(x, y, z), .018), Melted(cheek.Far(x, y, z), muzzle.Far(x, y, z), .010), .014); h = Melted(Melted(h, nose.Far(x, y, z), .007), brow.Far(x, y, z), .010); if (z > 0) h = Math.Max(h, HINGEY - .0015 - y); return Melted(h, throat.Far(x, y, z), .012); };
        }
        static void HowlerHead(Sculpt m)
        {
            var field = HowlerSkull(); double Face(double[] p) => p[2] > .012 ? Math.Min(.0470 - Math.Sqrt(p[0] * p[0] * 1.25 + (p[1] - .0050) * (p[1] - .0050) * 1.1), p[1] + .0225) : -1; double[] red = C(.30, .040, .036), brown = C(.090, .050, .024);
            Flesh(m, field, C(-.066, -.104, -.086), C(.066, .074, .104), .0096, (p, n) => p[2] > .012 && n[1] < -.8 && p[1] < HINGEY + .003 && Math.Abs(p[0]) < .026 && p[1] > -.030 ? red : Face(p) > 0 ? Mix(HWLSKIN, C(.095, .066, .054), .6 * Ease(.050, .090, p[2])) : HWLBLACK, (p, n) => Open(field, p, n, .018, .74), Face);
            double[] Coat(double[] p, double t) => Mix(HWLBLACK, brown, t); for (int k = 0; k < 120; k++) { double a = k * 2.39996, r = Math.Sqrt((k + .5) / 120); var p = Skin(field, C(0, .0040, -.0040), C(Math.Sin(a) * r * 1.5, .95 - r * 1.25, -.35 + Math.Cos(a) * r * 1.25)); if (Face(p) > -.004 || p[1] < -.030) continue; var o = Slope(field, p); Lock(m, Plus(p, o, -.002), Sculpt.Unit(C(o[0] * .10, -.55 + .55 * o[1], -.75 + .75 * o[2])), o, .0300, .0072, Coat(p, Sculpt.Dice(k, 961)), 1, .05, true); }
            for (int k = 0; k < 62; k++) { double a = k * 2.39996, r = Math.Sqrt((k + .5) / 62); var p = Skin(field, C(0, -.0500, -.0020), C(Math.Sin(a) * r, -1 + r * .75, Math.Cos(a) * r + .15)); var o = Slope(field, p); Lock(m, Plus(p, o, -.002), Sculpt.Unit(C(o[0] * .30, -1, o[2] * .30)), o, .0360, .0070, Coat(p, Sculpt.Dice(k, 963)), 1.05, .04, true); }      // the beard on its throat
            foreach (int s in new[] { -1, 1 }) Ball(m, .0062 * s, -.0024, .0950, .0032, .0026, .0022, C(.005, .004, .004)); Dish(m, C(.0520, .0040, -.0020), C(1, .30, -.20), C(.3, 0, 1), .0170, .0140, .0050, HWLSKIN, C(.10, .070, .058));
            Peepers(m, field, C(.0215, .0180, .0540), C(.22, .02, 1), .0082, C(.42, .20, .055), .55, C(.030, .022, .018), .72);
        }
        // the lower jaw, about its hinge: lips round a red mouth, its beard hanging from it
        static void HowlerJaw(Sculpt m)
        {
            var side = Sinews(C2(.0240, -.0080, .0020, .0130), C2(.0190, -.0100, .0360, .0125), C2(.0070, -.0110, .0540, .0115), C2(0, -.0110, .0550, .0115)); Sinew chin = new Sinew(0, -.0130, .0060, .0150, 0, -.0140, .0480, .0125); Func<double, double, double, double> field = (x, y, z) => { x = Math.Abs(x); return Math.Max(Melted(Far(side, x, y, z, .006), chin.Far(x, y, z), .008), y - .0010 + .0055 * Ease(.0190, .0120, x) * Ease(.054, .044, z)); };
            Flesh(m, field, C(-.044, -.034, -.018), C(.044, .010, .076), .0078, (p, n) => n[1] > .7 && Math.Abs(p[0]) < .0165 && p[2] < .0560 && p[2] > .006 ? C(.34, .045, .040) : HWLSKIN, (p, n) => Open(field, p, n, .010, .80));
            Orb(m, C(0, -.0050, .0300), .0110, .0040, .0190, y => C(.52, .105, .090), 10, 6); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0125 * s, -.0040, .0520), C(.0128 * s, .0055, .0530) }, new[] { .0028, .0005 }, C(.80, .75, .62), t => 1, 5);
            for (int k = 0; k < 30; k++) { double a = k * 2.39996, r = Math.Sqrt((k + .5) / 30); var p = Skin(field, C(0, -.0110, .0260), C(Math.Sin(a) * r * 1.0, -.60, Math.Cos(a) * r * 1.3)); if (p[1] > -.0100) continue; var o = Slope(field, p); Lock(m, Plus(p, o, -.001), Sculpt.Unit(C(o[0] * .3, -1, o[2] * .3 - .15)), o, .0270, .0058, Mix(HWLBLACK, C(.090, .050, .024), Sculpt.Dice(k, 967)), 1.05, .04, true); }
        }

        // ---- capuchins squat, a pale bib over the breast, a dark cap with a peak on the brow
        internal static Func<double, double, double, double> CapuchinField()
        {
            var back = Sinews(C2(0, .0900, -.0100, .0440), C2(0, .1320, -.0060, .0490), C2(0, .1860, .0000, .0440), C2(0, .2220, .0020, .0340), C2(0, .2520, .0040, .0260)); Sinew breast = new Sinew(.0140, .1400, .0040, .0420, .0230, .1960, .0040, .0340), top = new Sinew(.0280, .2230, .0060, .0300, .0700, .2350, .0270, .0205), rump = new Sinew(0, .0840, -.0260, .0260, 0, .0780, -.0560, .0140);
            var leg = Sinews(C2(.0290, .0840, .0000, .0350), C2(.0560, .0920, .0520, .0190), C2(.0510, .0260, .0440, .0115), C2(.0500, .0100, .0420, .0105), C2(.0500, .0080, .0700, .0090));
            return (x, y, z) => { x = Math.Abs(x); double d = Melted(Melted(Far(back, x, y, z, .012), breast.Far(x, y, z), .018), Melted(top.Far(x, y, z), rump.Far(x, y, z), .001), .014); return Math.Max(Melted(d, Far(leg, x, y, z, .005), .011), -y); };
        }
        static double CapuchinBib(double[] p) => Math.Min(Math.Min(.0400 - .0080 * Ease(.170, .120, p[1]) - Math.Abs(p[0]), p[2] - .0120), Math.Min(p[1] - .1050 - .35 * Math.Abs(p[0]), .30 - p[1]));
        static void CapuchinBody(Sculpt m)
        {
            var field = CapuchinField(); double[] Coat(double[] p, double t) => CapuchinBib(p) > 0 ? Mix(KPCPALE, C(.62, .44, .26), .55 * t) : Mix(KPCFUR, KPCDARK, .15 + .55 * t + .5 * Ease(.070, .030, p[1]));
            Flesh(m, field, C(-.098, -.0030, -.076), C(.098, .286, .084), .0104, (p, n) => CapuchinBib(p) > 0 ? KPCPALE : Mix(KPCFUR, KPCDARK, .8 * Ease(.075, .035, p[1])), (p, n) => Open(field, p, n, .022, .74) * (.84 + .16 * Ease(0, .020, p[1])), CapuchinBib);
            Tufts(m, field, C(0, .245, .003), C(0, .090, -.010), 140, .025, .0046, Coat, 941); foreach (int s in new[] { -1, 1 })
            {
                Tufts(m, field, C(.0320 * s, .0860, .0060), C(.0540 * s, .0910, .0460), 12, .020, .0044, Coat, 944, 1, .02); Tufts(m, field, C(.0560 * s, .0840, .0520), C(.0515 * s, .0360, .0455), 10, .016, .0038, Coat, 947);
                Fingers(m, C(.0500 * s, .0080, .0750), C(.10 * s, 0, .99), C(1, 0, 0), .0165, .0036, .0150, C(0, -.35, 0), KPCDARK); m.Stick(new[] { C(.0430 * s, .0080, .0560), C(.0370 * s, .0070, .0650), C(.0360 * s, .0052, .0730) }, new[] { .0046, .0042, .0026 }, KPCDARK, t => 1, 6);
            }
            var at = new[] { C(0, .082, -.030), C(0, .078, -.095), C(0, .096, -.170), C(0, .150, -.245), C(0, .225, -.305), C(0, .305, -.330), C(0, .365, -.318), C(0, .384, -.290), C(0, .362, -.268), C(0, .334, -.274) }; m.Stick(at, new[] { .0140, .0140, .0135, .0130, .0125, .0115, .0105, .0095, .0085, .0060 }, KPCDARK, t => 1.5 - .5 * t, 8); for (int k = 0; k < 54; k++) { double t = k / 54.0 * 8.6; int i = (int)t; var p = Mix(at[i], at[i + 1], t - i); var d = Sculpt.Unit(Sculpt.Less(at[i + 1], at[i])); double w = k * 2.4; var g = Sculpt.Unit(C(Math.Cos(w), -d[2] * Math.Sin(w), d[1] * Math.Sin(w))); Lock(m, Plus(p, g, .009), Sculpt.Unit(Plus(d, g, .35)), g, .024, .0055, Mix(KPCFUR, KPCDARK, t / 8.6), 1, .02, true); }
        }
        static void CapuchinArm(Sculpt m)
        {
            var arm = Sinews(C2(0, -.0030, 0, .0170), C2(0, -.0300, .0010, .0165), C2(0, -.0700, .0030, .0125), C2(0, -.0780, .0030, .0125), C2(0, -.1380, .0020, .0088), C2(0, -.1540, .0030, .0095)); Func<double, double, double, double> field = (x, y, z) => Far(arm, x, y, z, .004); double[] Coat(double[] p, double t) => Mix(KPCFUR, KPCDARK, .2 + .5 * t + .4 * Ease(-.070, -.130, p[1]));
            Flesh(m, field, C(-.024, -.170, -.024), C(.024, .030, .026), .0078, (p, n) => Mix(KPCFUR, KPCDARK, .9 * Ease(-.080, -.135, p[1])), (p, n) => Open(field, p, n, .014, .78)); Tufts(m, field, C(0, -.002, 0), C(0, -.128, .002), 42, .022, .0042, Coat, 942); Fingers(m, C(0, -.1610, .0040), C(0, -1, .10), C(1, 0, 0), .0140, .0033, .0175, C(0, .1, .9), KPCDARK); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0070 * s, -.1500, .0080), C(.0085 * s, -.1590, .0120), C(.0070 * s, -.1660, .0140) }, new[] { .0036, .0033, .0020 }, KPCDARK, t => 1, 5);
        }
        internal static Func<double, double, double, double> CapuchinSkull()
        {
            Sinew neck = new Sinew(0, .0060, -.0040, .0240, 0, .0300, -.0060, .0320), skull = new Sinew(0, .0550, -.0100, .0425, 0, .0540, .0080, .0415), cheek = new Sinew(.0190, .0400, .0180, .0230, .0080, .0340, .0380, .0160), muzzle = new Sinew(0, .0370, .0380, .0170, 0, .0345, .0480, .0115), brow = new Sinew(0, .0675, .0430, .0062, .0180, .0660, .0370, .0066), nose = new Sinew(0, .0560, .0470, .0048, 0, .0430, .0590, .0048);
            return (x, y, z) => { x = Math.Abs(x); double h = Melted(Melted(skull.Far(x, y, z), neck.Far(x, y, z), .016), Melted(cheek.Far(x, y, z), muzzle.Far(x, y, z), .009), .012); return Melted(Melted(h, nose.Far(x, y, z), .005), brow.Far(x, y, z), .006); };
        }
        // the cap: down to the brow in a peak, behind the ears down to the nape
        static double CapuchinCap(double[] p) => p[1] - (.0800 - .0070 * Ease(.012, .0, Math.Abs(p[0])) * Ease(.010, .030, p[2]) - .62 * Math.Max(0, .0100 - p[2]));
        static void CapuchinHead(Sculpt m)
        {
            var field = CapuchinSkull(); double[] face = C(.70, .47, .32); Flesh(m, field, C(-.054, -.022, -.060), C(.054, .106, .072), .0074, (p, n) => CapuchinCap(p) > 0 ? KPCDARK : Mix(Mix(KPCFUR, KPCPALE, Ease(-.012, .010, p[2])), face, .85 * Ease(.024, .036, p[2]) * Ease(.026, .016, Math.Abs(p[0]) - .25 * Math.Max(0, p[1] - .050))), (p, n) => Open(field, p, n, .014, .74), CapuchinCap);
            for (int k = 0; k < 70; k++) { double a = k * 2.39996, r = Math.Sqrt((k + .5) / 70); var p = Skin(field, C(0, .0560, -.0020), C(Math.Sin(a) * r * 1.3, 1.0 - r * .9, -.05 + Math.Cos(a) * r * 1.2)); if (CapuchinCap(p) < .0020) continue; var o = Slope(field, p); Lock(m, Plus(p, o, -.0012), Sculpt.Unit(C(o[0] * .25, o[1] * .55 - .35, -1 + o[2] * .55)), o, .0165, .0042, Mix(KPCDARK, KPCFUR, .5 * Sculpt.Dice(k, 943)), .9, .05, true); }
            foreach (int s in new[] { -1, 1 })
            {
                for (int k = 0; k < 20; k++) { double a = -1.25 + 2.35 * k / 19; var p = Skin(field, C(0, .0480, .0040 + .010 * (k % 2)), C(s, Math.Sin(a) * .9, .02)); if (CapuchinCap(p) > 0) continue; var o = Slope(field, p); Lock(m, Plus(p, o, -.0012), Sculpt.Unit(C(o[0] * .65, o[1] * .4 - .25, -.75)), o, .0170, .0044, k % 3 == 0 ? C(.66, .47, .28) : KPCPALE, .95 + .2 * Sculpt.Dice(k, 945), .06, true); }
                Ball(m, .0034 * s, .0425, .0628, .0018, .0015, .0012, INK); var lip = new double[6][]; for (int k = 0; k < 6; k++) { double t = k / 5.0; lip[k] = Skin(field, C(0, .0290 + .0040 * t * t, .0440), C(s * t * 1.1, -.04, 1 - .7 * t)); } m.Stick(lip, new[] { .0007, .0011, .0012, .0011, .0008, .0003 }, C(.16, .075, .045), t => 1, 4);
            }
            Peepers(m, field, C(.0145, .0550, .0400), C(.22, 0, 1), .0070, C(.20, .085, .030), .66, C(.34, .200, .130), .74); Dish(m, C(.0400, .0530, -.0020), C(1, .28, -.20), C(.25, 0, 1), .0165, .0135, .0050, C(.60, .42, .28), C(.40, .25, .17));
        }

        // ---- the sloth hangs by its hooks and smiles
        internal static Func<double, double, double, double> SlothField()
        {
            var trunk = Along(new[,] { { -.122, -.098, .024, .022, .026 }, { -.100, -.100, .0420, .034, .040 }, { -.040, -.104, .0590, .047, .054 }, { .040, -.103, .0575, .046, .052 }, { .095, -.094, .0410, .034, .038 }, { .120, -.087, .0270, .024, .026 } });
            var limb = Sinews(C2(.0320, -.0920, .0640, .0290), C2(.0620, -.0600, .0790, .0190), C2(.0645, -.0250, .0790, .0150), C2(.0615, -.0060, .0800, .0128)); return (x, y, z) => Melted(trunk(Math.Abs(x), y, z), Far(limb, Math.Abs(x), y, z > 0 ? z : -z, .006), .014);
        }
        static void SlothBody(Sculpt m)
        {
            var field = SlothField();
            var h = new Hide(new[,] { { -.126, -.098, .018, .018, .020 }, { -.104, -.100, .0430, .034, .040 }, { -.040, -.104, .0620, .048, .056 }, { .040, -.103, .0600, .047, .054 }, { .098, -.094, .0410, .034, .038 }, { .124, -.086, .0230, .021, .023 } }); Flesh(m, field, C(-.092, -.166, -.160), C(.092, .012, .156), .0122, (p, n) => Mix(SLOFUR, SLOMOSS, .5 * Ease(.2, .9, -n[1])), (p, n) => Open(field, p, n, .022, .74)); for (int k = 0; k < 230; k++) { double u = .2 + 4.6 * ((k * .7548777 + .3) % 1), w = 2 * Math.PI * ((k * .5698403) % 1); double[] p = h.At(u, w), g = h.Out(u, w); Lock(m, Plus(p, g, -.003), Sculpt.Unit(C(g[0] * .55, -.75 + g[1] * .25, (Sculpt.Dice(k, 971) - .5) * .5)), g, .040, .0062, Mix(Mix(SLOFUR, SLOPALE, Sculpt.Dice(k, 972)), SLOMOSS, .8 * Ease(.4, 1, Sculpt.Dice(k, 973))), .8 + .4 * Sculpt.Dice(k, 974), .06, k % 3 == 0); }
            Pelt(m, h, .3, 4.7, .1, Math.PI - .1, 90, .032, .0062, (u, w) => Mix(Mix(SLOFUR, SLOPALE, Sculpt.Dice(u * 7, w * 9)), SLOMOSS, .7 * Sculpt.Dice(u * 5, w * 3)), 978, .14, .02);
            foreach (int s in new[] { -1, 1 }) foreach (double z in new[] { .080, -.078 }) { var at = new[] { C(.0420 * s, -.0920, z * .85), C(.0640 * s, -.0620, z), C(.0640 * s, -.0250, z), C(.0610 * s, -.0040, z + .002) }; for (int k = 0; k < 20; k++) { double t = k / 20.0 * 2.8, a = k * 2.4; int i = (int)t; var p = Mix(at[i], at[i + 1], t - i); var g = C(Math.Cos(a), 0, Math.Sin(a)); Lock(m, Plus(p, g, .010), Sculpt.Unit(C(g[0] * .35, -1, g[2] * .35)), g, .032, .0056, Mix(SLOFUR, SLOPALE, Sculpt.Dice(k, 975)), 1, .02); } for (int k = -1; k <= 1; k++) m.Stick(new[] { C(.0600 * s, -.0030, z + .009 * k), C(.0570 * s, .0110, z + .010 * k), C(.0400 * s, .0140, z + .010 * k), C(.0310 * s, .0040, z + .010 * k) }, new[] { .0040, .0034, .0026, .0008 }, C(.115, .085, .060), t => 1.2 - .4 * t, 5); }
        }
        internal static Func<double, double, double, double> SlothSkull()
        {
            Sinew skull = new Sinew(0, .0000, -.0100, .0425, 0, -.0010, .0060, .0425), cheek = new Sinew(.0170, -.0080, .0180, .0270, .0080, -.0120, .0330, .0190), muzzle = new Sinew(0, -.0110, .0360, .0170, 0, -.0120, .0460, .0120); return (x, y, z) => { x = Math.Abs(x); return Melted(skull.Far(x, y, z), Melted(cheek.Far(x, y, z), muzzle.Far(x, y, z), .008), .012); };
        }
        static void SlothHead(Sculpt m)
        {
            double[] pale = C(.74, .62, .42), mask = C(.085, .052, .032); var field = SlothSkull(); double Face(double[] p) => p[2] > .006 ? .0380 - Math.Sqrt(p[0] * p[0] + (p[1] + .0040) * (p[1] + .0040) * 1.15) : -1;
            double Stripe(double[] p) { double x = Math.Abs(p[0]), t = Math.Max(0, Math.Min(1, (x - .0120) / .0260)), y = .0020 - .0120 * t; return .0088 - .0025 * t - Math.Sqrt((x - (.0120 + .0260 * t)) * (x - (.0120 + .0260 * t)) + (p[1] - y) * (p[1] - y)); } double Edge(double[] p) => Math.Min(Face(p), -Stripe(p));
            Flesh(m, field, C(-.050, -.050, -.058), C(.050, .050, .066), .0066, (p, n) => Face(p) < 0 ? SLOFUR : Stripe(p) > 0 ? mask : Mix(pale, C(.55, .40, .25), .5 * Ease(.038, .052, p[2])), (p, n) => Open(field, p, n, .014, .76), Edge);
            for (int k = 0; k < 130; k++) { double a = k * 2.39996, r = Math.Sqrt((k + .5) / 130); var p = Skin(field, C(0, 0, -.0020), C(Math.Sin(a) * r * 1.6, Math.Cos(a) * r * 1.6, -1 + r * 1.35)); if (Face(p) > -.0030) continue; var o = Slope(field, p); Lock(m, Plus(p, o, -.0015), Sculpt.Unit(C(o[0] * .45, o[1] * .30 - .45, -.75 + o[2] * .5)), o, .0225, .0052, Mix(SLOFUR, SLOPALE, Sculpt.Dice(k, 977)), 1, .06, true); }
            Orb(m, C(0, -.0085, .0565), .0088, .0062, .0044, y => C(.040, .024, .018), 10, 6); Peepers(m, field, C(.0165, .0020, .0320), C(.30, .05, 1), .0060, null, 0, mask, .70); foreach (int s in new[] { -1, 1 }) { Ball(m, .0032 * s, -.0090, .0604, .0014, .0012, .0010, C(.005, .004, .004)); var lip = new double[7][]; for (int k = 0; k < 7; k++) { double t = k / 6.0; lip[k] = Skin(field, C(0, -.0190 + .0105 * t * t, .0400), C(s * t * 1.15, -.04, 1 - .6 * t)); } m.Stick(lip, new[] { .0008, .0012, .0013, .0013, .0012, .0010, .0004 }, C(.13, .075, .045), t => 1, 4); }
        }
    }
}
