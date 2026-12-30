// Step U1156 (Core/Flesh): badger, raccoon, lynx and capybara of one skin, and the leg with toes that hangs from a hip (lynx, raccoon, lion cub, bat-eared fox, baboon). Before: a shingled barrel on posts, a face
// painted on a cone.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // a leg that hangs from its hip: y of its foot, how thick it is above; bent at elbow and wrist, a paw with four toes
        static void Limb(Sculpt m, double foot, double thick, double[] fur, double[] sock, double from, double[] claw, double bend = 0, double top = .012)
        {
            double t = thick; var bone = new[] { new Sinew(0, top - t * .9, 0, t * 1.05, 0, -.20 * foot, -t * .10 + bend * .1, t * 1.10), new Sinew(0, -.20 * foot, -t * .10 + bend * .1, t * 1.10, 0, -.48 * foot, -t * .16 + bend * .3, t * .84), new Sinew(0, -.48 * foot, -t * .16 + bend * .3, t * .84, 0, -.78 * foot, -bend * .4, t * .66), new Sinew(0, -.78 * foot, -bend * .4, t * .66, 0, -foot + t * .55, t * .05, t * .66) }; var pad = new Sinew(0, -foot + t * .42, t * .20, t * .74, 0, -foot + t * .36, t * .78, t * .72); var toe = new Sinew[4]; for (int k = 0; k < 4; k++) { double x = (k - 1.5) * t * .44, z = t * (1.30 + .20 * (1 - Math.Abs(k - 1.5) / 1.5)); toe[k] = new Sinew(x * .8, -foot + t * .34, z - t * .45, t * .31, x, -foot + t * .24, z, t * .27); }
            double Field(double x, double y, double z)
            {
                double d = Far(bone, x, y, z, t * .20); if (y < -foot + t * 2.2) { double p = pad.Far(x, y, z), e = 1e9; foreach (var one in toe) e = Math.Min(e, one.Far(x, y, z)); d = Melted(d, Melted(p, e, t * .10), t * .35); } return Math.Max(d, -(y + foot));
            }
            int first = m.Count; double cell = Math.Max(t * .30, foot / 34); Flesh(m, Field, C(-t * 1.45, -foot - cell * .6, -t * 1.75 - Math.Abs(bend) * .4), C(t * 1.45, top + t * .5, t * 2.05 + Math.Abs(bend) * .4), cell, (p, n) => Mix(fur, sock, Ease(from - .12, from + .12, -p[1] / foot)), (p, n) => .82 + .18 * Ease(-foot, -foot + t * 1.6, p[1])); for (int k = first; k < m.Count; k++) if (m.Pos[k * 3 + 1] < -foot + cell * .22) m.Pos[k * 3 + 1] = -foot;
            if (claw != null) for (int k = 0; k < 4; k++) { double x = (k - 1.5) * t * .44, z = t * (1.52 + .20 * (1 - Math.Abs(k - 1.5) / 1.5)); m.Stick(new[] { C(x, -foot + t * .30, z), C(x * 1.03, -foot + t * .26, z + t * .20), C(x * 1.05, -foot + t * .08, z + t * .42) }, new[] { t * .10, t * .09, t * .03 }, claw, q => 1, 4); }
        }

        // a spot on such a leg: how far down it lies (0 the hip, 1 the sole), which way round
        static void LimbSpot(Sculpt m, double foot, double thick, double down, double round, double size, double[] c)
        {
            double[] F = { 0, .20, .48, .78, 1 }, R = { 1.05, 1.10, .84, .66, .66 }, Z = { 0, -.10, -.16, 0, .05 }; int k = 0; while (k < 3 && F[k + 1] < down) k++; double t = (down - F[k]) / (F[k + 1] - F[k]), r = (R[k] + (R[k + 1] - R[k]) * t) * thick, z = (Z[k] + (Z[k + 1] - Z[k]) * t) * thick; var g = C(Math.Cos(round), 0, Math.Sin(round)); Spot(m, C(g[0] * r, -down * foot, z + g[2] * r), g, size, 1, c);
        }

        // ---- the badger: low, broad, a white face with two black bands, a grizzled back, black legs
        static Sinew[] BadgerFore() => Sinews(C2(.0400, .0920, .0800, .0330), C2(.0540, .0600, .0880, .0255), C2(.0600, .0330, .0900, .0205), C2(.0600, .0190, .0880, .0190));
        static Sinew[] BadgerHind() => Sinews(C2(.0400, .0920, -.0920, .0350), C2(.0540, .0600, -.0960, .0270), C2(.0600, .0330, -.1040, .0205), C2(.0600, .0190, -.1020, .0190));
        internal static Func<double, double, double, double> BadgerField()
        {
            var barrel = Along(new[,] { { -.120, .098, .050, .040, .044 }, { -.080, .103, .070, .050, .052 }, { -.020, .105, .076, .053, .055 }, { .040, .106, .070, .050, .052 }, { .080, .109, .056, .044, .045 }, { .110, .112, .043, .036, .038 } }); Sinew skull = new Sinew(0, .1140, .1220, .0400, 0, .1130, .1500, .0370), cheek = new Sinew(.0200, .1030, .1320, .0290, .0140, .0980, .1620, .0230), snout = new Sinew(0, .1060, .1750, .0270, 0, .0940, .2480, .0150), jaw = new Sinew(0, .0920, .1700, .0190, 0, .0830, .2360, .0100);
            var body = Fourfooted(barrel, Sinews(C2(.0300, .0960, -.1000, .0360), C2(.0480, .0760, -.0960, .0310)), BadgerHind(), Sinews(C2(.0300, .0980, .0720, .0340), C2(.0480, .0740, .0860, .0290)), BadgerFore(), .022, .006); return (x, y, z) => { double d = body(x, y, z); if (z < .05) return d; x = Math.Abs(x); return Melted(d, Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .018), Melted(snout.Far(x, y, z), jaw.Far(x, y, z), .010), .018), .020); };
        }
        static void Badger(Sculpt m)
        {
            var field = BadgerField(); double[] grey = C(.21, .20, .185), light = C(.60, .58, .53), coal = C(.022, .020, .018), white = C(.90, .88, .83);
            // where the bands run: from the ears through the eyes to the nose; past the ears the face ends
            double Band(double[] p) { double x = Math.Abs(p[0]), z = p[2]; if (z < .118) return -.01; double axis = .1120 - .0060 * Ease(.130, .175, z) - .0120 * Ease(.175, .250, z), a = Math.Atan2(p[1] - axis, x), end = Ease(.262, .240, z); return Math.Max(Math.Min(a - .20, .30 + .86 * end - a) * .030, .0775 - p[1]); }
            double[] Coat(double[] p, double[] n) { if (p[2] > .118 && p[1] > .066) return Band(p) > 0 ? coal : white; if (p[1] < .058) return coal; return Mix(grey, coal, Ease(.15, .60, -n[1])); }
            Flesh(m, field, C(-.095, .040, -.180), C(.095, .172, .128), .0145, Coat, (p, n) => Open(field, p, n, .030, .74)); Flesh(m, field, C(-.066, .060, .112), C(.066, .166, .272), .0088, Coat, (p, n) => Open(field, p, n, .016, .84), Band); Paws(m, BadgerFore(), BadgerHind(), .0600, .0880, -.1020, .0480, .0085, .006, y => coal, 1.45, C(.010, .009, .008));
            foreach (int s in new[] { -1, 1 }) foreach (double z in new[] { .0880, -.1020 }) for (int k = 0; k < 4; k++) { double x = .060 * s + (k - 1.5) * .0085; m.Stick(new[] { C(x, .0095, z + .036), C(x, .0085, z + .043), C(x, .0030, z + .050) }, new[] { .0026, .0022, .0008 }, C(.42, .36, .28), t => 1, 4); }
            Shag(m, field, -.135, .100, .098, .110, -.40, 1.50, 260, .038, .0042, p => Mix(Mix(grey, coal, Ease(.090, .064, p[1])), light, .20 + .55 * Sculpt.Dice(p[0] * 90, p[2] * 70)), 221, 1.0, .12);
            Ball(m, 0, .0960, .2625, .0125, .0095, .0080, NOSEY); Peepers(m, field, C(.0100, .1130, .1780), C(.80, .22, .60), .0056, null, 0, coal, .60); Ears(m, C(.0360, .140, .118), C(.70, 1, -.15), C(.4, 0, 1), .024, .0150, coal, C(.32, .28, .26)); foreach (int s in new[] { -1, 1 }) { Ball(m, .0490 * s, .1580, .1145, .0046, .0036, .0034, white); var lip = new double[6][]; for (int k = 0; k < 6; k++) { double t = k / 5.0; lip[k] = Skin(field, C(0, .0900 - .0030 * t, .1980 + .0360 * t), C(s * (1 - t), -.05, 1.1 * t * t)); } m.Stick(lip, new[] { .0004, .0011, .0013, .0013, .0013, .0013 }, C(.050, .030, .026), t => 1, 4); }
            for (int k = 0; k < 16; k++) { double w = k * 2.4; Lock(m, C(Math.Cos(w) * .012, .106 + Math.Sin(w) * .010, -.158), Sculpt.Unit(C(Math.Cos(w) * .35, Math.Sin(w) * .3 - .25, -1)), C(Math.Cos(w), Math.Sin(w), 0), .046, .0080, light, .9 + .2 * Sculpt.Dice(k, 227), .15, true); }
        }

        // ---- the raccoon: body, head, tail and legs are models of their own
        static readonly double[] ASH = { .235, .215, .195 }, FROST = { .56, .53, .48 }, MASK = { .020, .018, .017 };
        internal static Func<double, double, double, double> RaccoonField()
        {
            var barrel = Along(new[,] { { -.064, .080, .036, .036, .036 }, { -.030, .080, .046, .046, .044 }, { .010, .078, .045, .043, .043 }, { .044, .082, .038, .038, .038 }, { .064, .087, .030, .031, .032 } }); Sinew[] haunch = Sinews(C2(.0200, .0820, -.0480, .0280), C2(.0300, .0600, -.0500, .0170)), blade = Sinews(C2(.0180, .0840, .0440, .0230), C2(.0270, .0600, .0480, .0160)); return (x, y, z) => { x = Math.Abs(x); return Melted(barrel(x, y, z), Far(z < 0 ? haunch : blade, x, y, z, .006), .014); };
        }
        static void RaccoonBody(Sculpt m)
        {
            var field = RaccoonField(); double[] belly = C(.44, .40, .35); Flesh(m, field, C(-.060, .034, -.106), C(.060, .132, .102), .0092, (p, n) => Mix(ASH, belly, Ease(.2, .8, -n[1])), (p, n) => Open(field, p, n, .022, .74));
            Shag(m, field, -.076, .080, .070, .086, -.9, 1.52, 300, .027, .0032, p => Mix(ASH, p[1] < .062 ? C(.56, .51, .44) : FROST, .15 + .50 * Sculpt.Dice(p[0] * 190, p[2] * 170)), 231, 1.0, .12);
        }
        internal static Func<double, double, double, double> RaccoonFace()
        {
            Sinew skull = new Sinew(0, .0020, -.0120, .0310, 0, .0020, .0080, .0300), cheek = new Sinew(.0170, -.0060, -.0080, .0230, .0130, -.0100, .0100, .0190), snout = new Sinew(0, -.0040, .0220, .0190, 0, -.0080, .0600, .0085), jaw = new Sinew(0, -.0160, .0200, .0120, 0, -.0160, .0520, .0055), brow = new Sinew(.0120, .0190, .0180, .0080, .0170, .0160, .0190, .0070);
            return (x, y, z) => { x = Math.Abs(x); return Melted(Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .014), Melted(snout.Far(x, y, z), jaw.Far(x, y, z), .007), .014), brow.Far(x, y, z), .010); };
        }
        static void RaccoonHead(Sculpt m)
        {
            var field = RaccoonFace(); double[] pale = C(.80, .77, .71);
            // the mask: a black patch round each eye that runs out over the cheek, between two pale bands; a black line down the nose
            double Mask(double[] p) { double x = Math.Abs(p[0]), y = p[1], z = p[2]; if (z < -.010) return -.01; double lie = y + .55 * (x - .014), patch = .0078 + .0030 * Ease(.012, .026, x) - Math.Abs(lie - .0050); patch = Math.Min(patch, Math.Min(x - .0052, .046 - z)); double line = Math.Min(.0034 - x, Math.Min(y - .000, z - .012)); return Math.Max(patch, line); }
            double[] Coat(double[] p, double[] n) { double x = Math.Abs(p[0]), y = p[1], z = p[2]; if (Mask(p) > 0) return MASK; double front = Ease(-.006, .008, z), lie = y + .55 * (x - .014); return Mix(ASH, pale, front * Math.Max(Ease(.0240, .0200, lie), Ease(.030, .040, z))); }
            Flesh(m, field, C(-.046, -.036, -.046), C(.046, .040, .072), .0058, Coat, (p, n) => Open(field, p, n, .010, .84), Mask); var tip = Skin(field, C(0, -.0050, .0500), C(0, .10, 1)); Ball(m, 0, tip[1], tip[2] - .0010, .0068, .0056, .0052, NOSEY); Peepers(m, field, C(.0060, .0070, .0160), C(.55, .10, 1), .0050, null, 0, MASK, .60); Whiskers(m, .0080, -.0120, .0540, .030, C(.80, .78, .72));
            Ears(m, C(.0225, .0220, -.0080), C(.50, 1, -.05), C(.30, 0, 1), .024, .0125, C(.62, .59, .53), MASK); foreach (int s in new[] { -1, 1 }) { var lip = new double[6][]; for (int k = 0; k < 6; k++) { double t = k / 5.0; lip[k] = Skin(field, C(0, -.0115 - .0010 * t, .0340 + .0160 * t), C(s * (1 - t), -.05, 1.1 * t * t)); } m.Stick(lip, new[] { .0003, .0007, .0008, .0008, .0008, .0008 }, MASK, t => 1, 4); for (int k = 0; k < 14; k++) { double a = -.85 + 1.35 * k / 13; var p = Skin(field, C(0, -.004, -.004), C(s, Math.Sin(a) * .75, 0)); Lock(m, p, Sculpt.Unit(C(s * .65, Math.Sin(a) * .5 - .15, -.85)), C(s * .5, 0, .8), .022, .0056, Mix(FROST, C(.82, .80, .74), Sculpt.Dice(k, 235)), .92 + .15 * Sculpt.Dice(k, 236), .05, true); } }
        }

        // ---- the lynx: spotted, high in the haunch, a ruff at its cheeks, tufts on its ears, a stub of a tail with a black end
        static readonly double[] SAND = { .47, .285, .135 }, SANDPALE = { .80, .71, .57 };
        internal static Func<double, double, double, double> LynxField()
        {
            var barrel = Along(new[,] { { -.060, .095, .025, .026, .028 }, { -.034, .092, .029, .029, .031 }, { .006, .089, .030, .029, .033 }, { .044, .094, .030, .032, .035 }, { .066, .101, .026, .029, .030 } }); Sinew[] haunch = Sinews(C2(.0130, .0980, -.0540, .0230), C2(.0200, .0800, -.0480, .0185)), blade = Sinews(C2(.0130, .0980, .0500, .0210), C2(.0200, .0800, .0520, .0160)); Sinew nape = new Sinew(0, .1020, .0660, .0240, 0, .1150, .0860, .0220), skull = new Sinew(0, .1200, .0880, .0245, 0, .1200, .1010, .0238), cheek = new Sinew(.0125, .1130, .0920, .0165, .0100, .1100, .1060, .0135), muzzle = new Sinew(0, .1130, .1130, .0135, 0, .1085, .1280, .0088), pad = new Sinew(.0052, .1055, .1240, .0072, .0050, .1050, .1290, .0062), chin = new Sinew(0, .0995, .1180, .0062, 0, .0985, .1255, .0050);
            return (x, y, z) => { x = Math.Abs(x); double d = Melted(barrel(x, y, z), Far(z < 0 ? haunch : blade, x, y, z, .006), .012); if (z < .04) return d; double h = Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .011), muzzle.Far(x, y, z), .012); h = Melted(Melted(h, pad.Far(x, y, z), .005), chin.Far(x, y, z), .005); return Melted(d, Melted(nape.Far(x, y, z), h, .012), .014); };
        }
        static void LynxBody(Sculpt m)
        {
            var field = LynxField(); double[] cream = C(.90, .84, .74), dot = C(.085, .048, .026); double[] Coat(double[] p, double[] n) => p[2] > .082 && p[1] > .092 ? Mix(SAND, cream, Math.Max(Ease(.110, .118, p[2]) * Ease(.119, .113, p[1]), Ease(.25, .65, -n[1]))) : Mix(SAND, SANDPALE, Ease(.30, .80, -n[1]));
            Flesh(m, field, C(-.044, .054, -.096), C(.044, .150, .086), .0076, Coat, (p, n) => Open(field, p, n, .016, .74)); Flesh(m, field, C(-.036, .070, .060), C(.036, .152, .142), .0050, Coat, (p, n) => Open(field, p, n, .009, .82)); int at = 0;
            for (int line = 0; line < 5; line++) foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 10; k++, at++) { double z = -.066 + .0142 * k + .0071 * (line % 2) + .004 * (Sculpt.Dice(at, 241) - .5), a = 1.36 - .40 * line + .12 * (Sculpt.Dice(at, 242) - .5); var g = C(Math.Cos(a) * s, Math.Sin(a), 0); var p = Skin(field, C(0, .092, z), g); Spot(m, p, Slope(field, p), .0029 + .0013 * Sculpt.Dice(at, 243), 1.35, dot); }
            m.Stick(new[] { C(0, .104, -.078), C(0, .110, -.098), C(0, .106, -.110) }, new[] { .0095, .0088, .0082 }, SAND, t => 1, 8); m.Stick(new[] { C(0, .1065, -.109), C(0, .101, -.1205) }, new[] { .0086, .0052 }, INK, t => 1, 8);
            var tip = Skin(field, C(0, .1115, .1200), C(0, .05, 1)); Ball(m, 0, tip[1], tip[2] - .0008, .0050, .0038, .0032, C(.36, .13, .10)); Peepers(m, field, C(.0050, .1220, .1060), C(.52, .12, 1), .0056, C(.62, .47, .10), .60, dot); Whiskers(m, .0085, .1050, .1320, .026, C(.93, .90, .84));
            foreach (int s in new[] { -1, 1 })
            {
                var lip = new double[4][]; for (int k = 0; k < 4; k++) lip[k] = Skin(field, C(.0026 * k * s, .1045 - .0012 * k, .1220), C(s * .16 * k, k == 0 ? .30 : -.30, 1)); m.Stick(lip, Even(4, .0007), C(.20, .10, .075), t => 1, 4);
                for (int k = 0; k < 28; k++) { double a = .10 - 1.45 * k / 27, b = Sculpt.Dice(k, 244); var p = Skin(field, C(0, .1160, .0930 - .004 * b), C(s, Math.Sin(a) * .9, 0)); Lock(m, p, Sculpt.Unit(C(s * (.70 + .15 * a), Math.Sin(a) * 1.1 - .15, -.35)), C(s * .3, 0, 1), .025 + .011 * b, .0052, k % 6 == 2 ? C(.12, .075, .045) : C(.86, .79, .66), .90 + .2 * b, .05, true); } for (int k = 0; k < 5; k++) Lock(m, C((.0265 + .0008 * (k - 2)) * s, .1665, .0845), Sculpt.Unit(C(s * (.18 + .07 * (k - 2)), 1, -.14)), C(s * .3, 0, 1), .017 - .002 * Math.Abs(k - 2), .0019, INK, 1, 0, true);
            }
            Ears(m, C(.0190, .1385, .0890), C(.26, 1, -.14), C(.30, 0, 1), .030, .0112, C(.24, .165, .095), C(.88, .80, .68));
        }
        // the way the skin faces at a place
        static double[] Slope(Func<double, double, double, double> field, double[] p) { const double E = .002; return Sculpt.Unit(C(field(p[0] + E, p[1], p[2]) - field(p[0] - E, p[1], p[2]), field(p[0], p[1] + E, p[2]) - field(p[0], p[1] - E, p[2]), field(p[0], p[1], p[2] + E) - field(p[0], p[1], p[2] - E))); }

        // ---- the capybara: a barrel on short legs, a blunt head that turns by itself
        static Sinew[] CapyFore() => Sinews(C2(.0560, .1700, .1150, .0560), C2(.0740, .1150, .1300, .0400), C2(.0800, .0700, .1320, .0290), C2(.0800, .0340, .1290, .0235));
        static Sinew[] CapyHind() => Sinews(C2(.0560, .1700, -.1420, .0640), C2(.0740, .1150, -.1360, .0440), C2(.0800, .0700, -.1500, .0290), C2(.0800, .0340, -.1470, .0235));
        internal static Func<double, double, double, double> CapyField()
        {
            var barrel = Along(new[,] { { -.200, .208, .090, .084, .092 }, { -.140, .213, .122, .108, .114 }, { -.010, .207, .126, .106, .112 }, { .110, .207, .114, .102, .106 }, { .190, .217, .088, .084, .088 }, { .215, .222, .072, .070, .074 } }); return Fourfooted(barrel, Sinews(C2(.0500, .2000, -.1450, .0720), C2(.0700, .1450, -.1400, .0580)), CapyHind(), Sinews(C2(.0500, .2000, .1100, .0600), C2(.0700, .1400, .1260, .0480)), CapyFore(), .030, .008);
        }
        static void Capybara(Sculpt m)
        {
            var field = CapyField(); double[] Coat(double[] p, double[] n) => Mix(Mix(CAPFUR, CAPLIGHT, .5 * Ease(.3, .9, -n[1])), CAPDARK, Ease(.130, .060, p[1])); Flesh(m, field, C(-.160, .062, -.315), C(.160, .345, .305), .0230, Coat, (p, n) => Open(field, p, n, .060, .72)); Paws(m, CapyFore(), CapyHind(), .0800, .1290, -.1470, .0740, .0125, .008, y => Mix(CAPDARK, CAPFUR, Ease(.030, .130, y) * .6), 1.95, C(.050, .022, .014));
            Shag(m, field, -.235, .208, .200, .216, -.55, 1.50, 300, .044, .0050, p => Mix(CAPFUR, Sculpt.Dice(p[0] * 60, p[2] * 40) > .5 ? CAPLIGHT : CAPDARK, .32 * Sculpt.Dice(p[1] * 70, p[2] * 50)), 741, 1.1, .10);
        }
        internal static Func<double, double, double, double> CapyFace()
        {
            Sinew skull = new Sinew(0, .0120, -.0100, .0640, 0, .0140, .0800, .0600), cheek = new Sinew(.0200, -.0020, .0200, .0520, .0140, -.0080, .1000, .0460), nose = new Sinew(.0140, .0080, .1200, .0460, .0130, .0040, .1830, .0360), lip = new Sinew(.0170, -.0180, .1500, .0320, .0150, -.0190, .1870, .0290), jaw = new Sinew(0, -.0330, .0700, .0350, 0, -.0390, .1650, .0200), brow = new Sinew(.0440, .0480, .0780, .0170, .0450, .0470, .1060, .0140);
            return (x, y, z) => { x = Math.Abs(x); return Melted(Melted(Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .030), nose.Far(x, y, z), .030), Melted(lip.Far(x, y, z), jaw.Far(x, y, z), .012), .012), brow.Far(x, y, z), .022); };
        }
        static void CapybaraHead(Sculpt m)
        {
            var field = CapyFace(); double[] dusk = C(.085, .036, .018); Flesh(m, field, C(-.092, -.092, -.076), C(.092, .092, .238), .0135, (p, n) => Mix(Mix(CAPFUR, CAPLIGHT, .4 * Ease(.2, .8, -n[1])), dusk, .92 * Ease(.140, .205, p[2] + .25 * p[1])), (p, n) => Open(field, p, n, .026, .80)); Shag(m, field, -.020, .012, .130, .012, -.6, 1.5, 80, .026, .0042, p => Mix(CAPFUR, CAPLIGHT, .28 * Sculpt.Dice(p[1] * 90, p[2] * 60)), 745, 1.1, .08);
            Peepers(m, field, C(.0300, .0450, .0920), C(1, .18, .20), .0098, null, 0, dusk); foreach (int s in new[] { -1, 1 })
            {
                var hole = Skin(field, C(.0160 * s, .0190, .1700), C(.22 * s, .10, 1)); Orb(m, C(hole[0], hole[1], hole[2] - .0030), .0075, .0062, .0052, y => C(.018, .010, .008), 9, 6);
                var mouth = new double[7][]; for (int k = 0; k < 7; k++) { double t = k / 6.0; mouth[k] = Skin(field, C(0, -.0340 - .0040 * t, .1320 + .0420 * t), C(s * (1 - t), -.05, 1.1 * t * t)); } m.Stick(mouth, new[] { .0008, .0020, .0024, .0024, .0024, .0024, .0024 }, C(.050, .022, .014), t => 1, 4);
            }
            var split = new double[4][]; for (int k = 0; k < 4; k++) split[k] = Skin(field, C(0, .0120 - .0150 * k, .1700), C(0, 0, 1)); m.Stick(split, Even(4, .0018), C(.050, .022, .014), t => 1, 4); Ears(m, C(.0430, .0640, .0040), C(.45, 1, -.35), C(.55, .1, 1), .034, .0150, CAPDARK, C(.33, .19, .12)); Whiskers(m, .0400, -.0080, .2050, .055, C(.10, .050, .028), 4);
        }
    }
}
