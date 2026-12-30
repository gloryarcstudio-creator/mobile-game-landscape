// Step U1160 (Core/Flesh): the lioness of one skin: she lies on her side of the haunch, forelegs before her, and yawns. Before: a barrel with egg-shaped thighs, a face put together of balls.
using System;
using System.Linq;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // a great cat's paw on the ground at x, z: a pad and four toes, r = half as wide as the paw
        static Sinew[] PawToes(double x, double z, double r)
        {
            var o = new Sinew[5]; o[0] = new Sinew(x, r * .78, z - r * .30, r * .76, x, r * .62, z + r * .55, r * .68); for (int k = 0; k < 4; k++) { double q = (k - 1.5) * .50, reach = r * (1.24 - .17 * Math.Abs(k - 1.5)); o[k + 1] = new Sinew(x + q * r * .86, r * .50, z + r * .40, r * .36, x + q * r, r * .38, z + reach, r * .33); } return o;
        }
        static double PawFar(Sinew[] paw, double x, double y, double z, double r) { double e = 1e9; for (int k = 1; k < paw.Length; k++) e = Math.Min(e, paw[k].Far(x, y, z)); return Melted(paw[0].Far(x, y, z), e, r * .14); }

        // ---- a great cat's head without its lower jaw: a flat broad brow, a long nose, whisker pads; the roof of the mouth lies at MOUTH
        const double CATMOUTH = -.0280;
        internal static Func<double, double, double, double> CatSkull(bool whole = false)
        {
            Sinew crown = new Sinew(0, .0260, -.0240, .0780, 0, .0380, .0560, .0740), cheek = new Sinew(.0420, .0100, .0200, .0560, .0400, -.0020, .0860, .0440), bridge = new Sinew(0, .0540, .1000, .0520, 0, .0340, .2040, .0310), muzzle = new Sinew(.0170, .0060, .1760, .0380, .0200, .0000, .2200, .0310), brow = new Sinew(.0380, .0780, .0860, .0240, .0440, .0740, .1260, .0190), tip = new Sinew(0, .0240, .2200, .0230, 0, .0210, .2340, .0180);
            return (x, y, z) => { x = Math.Abs(x); double h = Melted(Melted(crown.Far(x, y, z), cheek.Far(x, y, z), .030), Melted(bridge.Far(x, y, z), brow.Far(x, y, z), .016), .026); h = Melted(h, Melted(muzzle.Far(x, y, z), tip.Far(x, y, z), .012), .020); if (whole) return h; double under = CATMOUTH - .9 * Math.Max(0, .112 - z) - y; return Math.Max(h, under); };
        }
        static void CatHead(Sculpt m, double[] fur, double[] pale, double[] deep, double[] iris, bool ears, double[] marks, bool small = false)
        {
            var field = CatSkull(); var whole = CatSkull(true); double[] gum = C(.62, .235, .240), rose = C(.23, .085, .060); var at = Skin(field, C(.0260, .0560, .0960), Sculpt.Unit(C(.62, .24, .74))); double Off(double[] p, double x, double y, double z) { double a = Math.Abs(p[0]) - x, b = p[1] - y, c = p[2] - z; return Math.Sqrt(a * a + b * b + c * c); }
            double[] Coat(double[] p, double[] n)
            {
                if (n[1] < -.80 && p[1] < CATMOUTH + .003 && p[2] > .100) return gum; var c = Mix(fur, deep, .45 * Ease(.6, .95, n[1]) * Ease(.120, .060, p[2])); double low = Ease(.030, -.012, p[1] - .10 * Math.Max(0, p[2] - .10)), snout = Ease(.176, .206, p[2]) * Ease(.040, .018, p[1]);
                c = Mix(c, pale, Math.Max(low, snout)); c = Mix(c, pale, .85 * Math.Max(Ease(.026, .012, Off(p, at[0] + .004, at[1] - .021, at[2] - .002)), .8 * Ease(.022, .010, Off(p, at[0] - .002, at[1] + .025, at[2] - .010)))); return Mix(c, C(.13, .058, .026), .85 * Ease(.0085, .0030, Math.Abs(Off(p, at[0], at[1], at[2]) - .0170)));
            }
            Flesh(m, field, C(-.118, -.100, -.122), C(.118, .128, .268), small ? .0195 : .0127, Coat, (p, n) => Open(field, p, n, .022, .78)); Peepers(m, field, C(.0260, .0560, .0960), C(.62, .24, .74), .0150, iris, .56, C(.13, .058, .026), .58);
            if (!small) foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0215 * s, CATMOUTH + .006, .2190), C(.0225 * s, CATMOUTH - .013, .2230), C(.0215 * s, CATMOUTH - .029, .2200) }, new[] { .0068, .0050, .0008 }, C(.93, .90, .80), t => 1, 7);
            // the nose: broad above, narrow below; a line down to the lip and along it
            Ball(m, 0, .0290, .2455, .0215, .0105, .0105, rose); Ball(m, 0, .0195, .2475, .0125, .0095, .0085, rose); foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .0125 * s, .0265, .2530, .0050, .0036, .0040, INK); var lip = new double[8][]; for (int k = 0; k < 8; k++) { double t = k / 7.0, a = .10 + 1.25 * t; lip[k] = Skin(whole, C(0, -.0040, .200 - .050 * t * t), C(Math.Sin(a) * s, -.62 + .10 * t, Math.Cos(a))); lip[k][1] = Math.Max(lip[k][1], CATMOUTH + .0010); } m.Stick(lip, new[] { .0014, .0020, .0022, .0022, .0022, .0020, .0016, .0006 }, C(.060, .026, .020), t => 1, 5);
                for (int k = 0; k < 9; k++) { var p = Skin(field, C(.018 * s, -.004 + .0085 * (k / 3), .200), C(s * (.34 + .26 * (k % 3)), 0, 1 - .18 * (k % 3))); Spot(m, p, Slope(field, p), .0016, 1, INK); }
                if (ears) { Orb(m, C(.0700 * s, .1060, .0060), .0340, .0430, .0170, y => deep, 14, 9); Orb(m, C(.0710 * s, .1050, .0160), .0250, .0320, .0105, y => C(.62, .43, .27), 12, 8); for (int k = 0; k < 7; k++) Lock(m, C((.0500 + .0042 * k) * s, .0780 + .0026 * k, .0230), Sculpt.Unit(C(s * (.06 + .10 * k), 1, .20)), C(0, 0, 1), .038, .0056, pale, .95, 0, true); }      // round, dark behind, with long hair inside
            }
            if (marks != null) for (int k = 0; k < (small ? 26 : 46); k++) { double z = -.040 + .150 * ((k * .7548777 + .3) % 1), w = -.25 + (Math.PI + .5) * ((k * .5698403 + .7) % 1); var p = Skin(field, C(0, .030, z), C(Math.Cos(w), Math.Sin(w), 0)); if (Off(p, at[0], at[1], at[2]) > .034) Spot(m, p, Slope(field, p), .0062 + .0030 * Sculpt.Dice(k, 501), 1.3, marks); }
            var philtrum = Enumerable.Range(0, 5).Select(k => Skin(whole, C(0, .0080 - .0040 * k, .200), C(0, -.20 * k, 1))).Select(p => C(0, p[1], p[2] + .0012)).ToArray(); m.Stick(philtrum, new[] { .0016, .0018, .0018, .0018, .0014 }, C(.060, .026, .020), t => 1, 5); Whiskers(m, .0420, .0020, .2260, .085, C(.93, .90, .84), 4);
        }
        static void LionessHead(Sculpt m) => CatHead(m, LTAWN, LPALE, LDEEP, C(.66, .40, .070), true, null);

        // ---- her body: chest up, the hind part laid over to one side
        static Sinew[] LionFore() => Sinews(C2(.0860, .1500, .2000, .0640), C2(.0900, .0900, .2200, .0520), C2(.0870, .0520, .3000, .0410), C2(.0820, .0380, .4000, .0340), C2(.0800, .0330, .4900, .0300));
        internal static Func<double, double, double, double> LionessField()
        {
            var trunk = Along(new[,] { { -.360, .108, .066, .066, .070 }, { -.280, .122, .116, .104, .106 }, { -.120, .122, .122, .104, .112 }, { .040, .130, .120, .108, .120 }, { .190, .154, .122, .116, .130 }, { .290, .188, .098, .098, .118 }, { .345, .222, .078, .080, .092 }, { .378, .244, .067, .067, .072 } });
            Sinew near = new Sinew(-.0980, .1300, -.2900, .0800, -.1240, .1100, -.1700, .0680), far = new Sinew(.0800, .1100, -.2900, .0740, .0980, .0900, -.1800, .0600); var fore = LionFore(); var paw = PawToes(.0800, .5120, .0370);
            return (x, y, z) =>
            {
                double d = Melted(trunk(x, y, z), Math.Min(near.Far(x, y, z), far.Far(x, y, z)), .036), ax = Math.Abs(x); if (z > .02) { double leg = Far(fore, ax, y, z, .008); if (z > .44) leg = Melted(leg, PawFar(paw, ax, y, z, .0370), .010); d = z > .30 && y < .10 ? Math.Min(d, leg) : Melted(d, leg, .026); } return Math.Max(d, .0015 - y);
            };
        }
        static void LionessBody(Sculpt m)
        {
            var field = LionessField(); double[] Coat(double[] p, double[] n) { double side = Math.Min(1, Math.Abs(p[0]) / .14), low = p[2] > .30 && p[1] < .09 ? Ease(.46, .53, p[2]) * .8 : Ease(-.10, -.75, n[1] - .10 * side); return Mix(Mix(LTAWN, LDEEP, .55 * Ease(.75, 1, n[1]) * Ease(.10, .16, p[1])), LPALE, low); }
            const double KNEE = .432; Flesh(m, field, C(-.215, -.010, -.450), C(.200, .345, KNEE + .062), .0215, Coat, (p, n) => Open(field, p, n, .045, .74)); foreach (int s in new[] { -1, 1 }) Flesh(m, field, C(.080 * s - .050, -.004, KNEE + .026), C(.080 * s + .050, .090, .580), .0102, Coat, (p, n) => Open(field, p, n, .014, .74));
            // the hind paw that looks out from under her
            var leg = Sinews(C2(-.1500, .0660, -.2500, .0480), C2(-.1800, .0420, -.2050, .0350), C2(-.1950, .0320, -.1450, .0280)); var pad = PawToes(-.1980, -.1250, .0320); double Hind(double x, double y, double z) => Math.Max(Melted(Far(leg, x, y, z, .006), PawFar(pad, x, y, z, .0320), .010), .0015 - y); Flesh(m, Hind, C(-.250, -.004, -.310), C(-.090, .125, -.070), .0104, (p, n) => Mix(LTAWN, LPALE, .8 * Ease(-.150, -.100, p[2])), (p, n) => Open(Hind, p, n, .014, .74));
        }

        // ---- her cubs: a round belly, a big head, spots that fade as they grow up
        internal static Func<double, double, double, double> CubField()
        {
            var trunk = Along(new[,] { { -.236, .290, .046, .048, .058 }, { -.205, .286, .080, .076, .088 }, { -.120, .272, .098, .102, .106 }, { .000, .268, .102, .104, .112 }, { .100, .282, .098, .102, .114 }, { .170, .316, .084, .084, .100 }, { .230, .356, .070, .070, .078 } }); Sinew[] haunch = Sinews(C2(.0420, .2850, -.1450, .0760), C2(.0640, .2250, -.1520, .0520), C2(.0700, .1880, -.1500, .0370)), shoulder = Sinews(C2(.0460, .3000, .1300, .0660), C2(.0650, .2350, .1480, .0470), C2(.0700, .1920, .1500, .0370));
            return (x, y, z) => { x = Math.Abs(x); return Melted(trunk(x, y, z), Far(z < 0 ? haunch : shoulder, x, y, z, .010), .034); };
        }
        // a child's face: a high round skull, a short nose, large dark eyes
        internal static Func<double, double, double, double> CubSkull()
        {
            Sinew crown = new Sinew(0, .0120, -.0100, .0960, 0, .0140, .0260, .0950), cheek = new Sinew(.0420, -.0240, .0220, .0580, .0360, -.0320, .0640, .0480), muzzle = new Sinew(0, -.0200, .0860, .0480, 0, -.0290, .1320, .0360), pad = new Sinew(.0160, -.0390, .1180, .0290, .0170, -.0400, .1390, .0265), chin = new Sinew(0, -.0610, .0800, .0290, 0, -.0640, .1220, .0200);
            return (x, y, z) => { x = Math.Abs(x); double h = Melted(Melted(crown.Far(x, y, z), cheek.Far(x, y, z), .030), muzzle.Far(x, y, z), .030); h = Melted(h, chin.Far(x, y, z), .014); return Melted(h, pad.Far(x, y, z), .010); };
        }
        static void CubHead(Sculpt m)
        {
            var field = CubSkull(); double[] look = C(.46, .14, .88), dark = C(.10, .045, .022); var eye = Skin(field, C(.0420, .0160, .0600), Sculpt.Unit(look)); double Off(double[] p, double up) { double a = Math.Abs(p[0]) - eye[0], b = p[1] - eye[1] - up, c = p[2] - eye[2]; return Math.Sqrt(a * a + b * b + c * c); }
            Flesh(m, field, C(-.125, -.105, -.130), C(.125, .130, .190), .0148, (p, n) => { double low = Ease(-.018, -.052, p[1] - .10 * Math.Max(0, p[2])), snout = Ease(.108, .136, p[2]) * Ease(-.004, -.020, p[1]); return Mix(Mix(LTAWN, LDEEP, .45 * Ease(.6, .95, n[1])), LPALE, Math.Max(Math.Max(low, snout), .8 * Ease(.030, .014, Off(p, .030)))); }, (p, n) => Open(field, p, n, .026, .80));
            Peepers(m, field, C(.0420, .0160, .0600), look, .0212, C(.34, .20, .060), .70, dark, .80); var nose = Skin(field, C(0, -.0130, .1000), C(0, .10, 1)); Ball(m, 0, nose[1], nose[2] - .0020, .0185, .0100, .0090, C(.23, .085, .060)); Ball(m, 0, nose[1] - .0080, nose[2] - .0010, .0100, .0080, .0070, C(.23, .085, .060));
            foreach (int s in new[] { -1, 1 }) { var lip = new double[8][]; for (int k = 0; k < 8; k++) { double t = k / 7.0; lip[k] = Skin(field, C(.002 * s, -.0340 - .0085 * Math.Sin(Math.PI * Math.Min(1, t * 1.15)), .1150 - .035 * t), C(s * 1.25 * t, -.42 * Math.Sin(Math.PI * Math.Min(1, t * 1.2)), 1)); } m.Stick(lip, new[] { .0013, .0016, .0016, .0016, .0016, .0014, .0011, .0005 }, C(.060, .026, .020), t => 1, 5); }
            Dish(m, C(.0600, .0720, -.0080), C(.62, 1, -.10), C(.34, 0, 1), .0700, .0400, .0170, LDEEP, C(.62, .43, .27)); Whiskers(m, .0340, -.0340, .1420, .066, C(.93, .90, .84), 3);
            for (int k = 0; k < 9; k++) { double x = (k % 3 - 1) * .026 + .008 * (k / 3 % 2), z = .010 - .034 * (k / 3); var p = Skin(field, C(x, .02, z), C(0, 1, .25)); Splash(m, field, p, .0062, 1.3, LDEEP, .0010, k, 7); }
        }
        static void LionCub(Sculpt m)
        {
            var field = CubField(); Flesh(m, field, C(-.125, .130, -.300), C(.125, .440, .332), .0208, (p, n) => Mix(Mix(LTAWN, LDEEP, .4 * Ease(.7, 1, n[1])), LPALE, Ease(.15, .80, -n[1])), (p, n) => Open(field, p, n, .040, .76)); int o = 0;
            foreach (int s in new[] { -1, 1 }) for (int line = 0; line < 3; line++) for (int k = 0; k < 7; k++, o++) { double z = -.195 + .052 * k + .026 * (line % 2), a = 1.12 - .48 * line + .15 * (Sculpt.Dice(o, 491) - .5); var p = Skin(field, C(0, .278, z), C(Math.Cos(a) * s, Math.Sin(a), 0)); Splash(m, field, p, .0105 + .004 * Sculpt.Dice(o, 492), 1.25, LDEEP, .0010, o, 8); }
            Placed(m, CubHead, 1, 0, .3920, .2660);
            m.Stick(new[] { C(0, .300, -.225), C(0, .290, -.290), C(0, .245, -.370), C(0, .195, -.435) }, new[] { .0220, .0165, .0130, .0110 }, LTAWN, t => 1, 8); for (int k = 0; k < 14; k++) { double w = k * 2.4; Lock(m, C(Math.Cos(w) * .005, .203, -.426 + Math.Sin(w) * .005), Sculpt.Unit(C(Math.Cos(w) * .25, -.62, -.72 + Math.Sin(w) * .2)), C(Math.Cos(w), Math.Sin(w), 0), .040, .0090, C(.12, .055, .022), .9 + .3 * Sculpt.Dice(k, 495), 0, true); }
        }

        // the lower jaw, apart, so that the mouth can open; shorter than the muzzle, so that a closed mouth hides its teeth
        static void CatJaw(Sculpt m, double[] pale, bool small = false)
        {
            Sinew back = new Sinew(.0400, -.0140, -.0080, .0180, .0300, -.0150, .0660, .0180), front = new Sinew(.0300, -.0150, .0660, .0180, .0120, -.0160, .1010, .0180), floor = new Sinew(0, -.0170, .0000, .0200, 0, -.0170, .0980, .0185); double Whole(double x, double y, double z) { x = Math.Abs(x); return Melted(Math.Min(back.Far(x, y, z), front.Far(x, y, z)), floor.Far(x, y, z), .016); } double Field(double x, double y, double z) => Math.Max(Whole(x, y, z), y - .0010); double[] lip = C(.060, .026, .020);
            Flesh(m, Field, C(-.068, -.046, -.036), C(.068, .010, .130), small ? .0135 : .0092, (p, n) => p[1] > -.0052 ? Mix(lip, C(.55, .13, .13), Ease(-.0070, -.0120, Whole(p[0], p[1], p[2]))) : pale, (p, n) => .84 + .16 * Ease(.4, -.2, n[1]), p => p[1] + .0052); if (small) return; Orb(m, C(0, .0010, .0560), .0220, .0070, .0420, y => C(.74, .24, .24), 12, 6);
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0180 * s, -.002, .0930), C(.0192 * s, .012, .0960), C(.0186 * s, .0225, .0940) }, new[] { .0054, .0040, .0008 }, C(.93, .90, .80), t => 1, 6); for (int k = 0; k < 5; k++) Ball(m, (k - 2) * .0060, .0030, .1060 - Math.Abs(k - 2) * .0014, .0029, .0046, .0025, C(.93, .90, .80));
        }

        // ---- the slender cats of the savanna, each one skin down to the toes: cheetah, serval, caracal
        static Sinew[] LankyFore(double z) => Sinews(C2(.0200, .2100, z - .004, .0215), C2(.0270, .1720, z + .002, .0165), C2(.0300, .1300, z + .004, .0122), C2(.0300, .1000, z + .003, .0106), C2(.0300, .0740, z + .001, .0090), C2(.0300, .0320, z - .001, .0080), C2(.0300, .0160, z, .0088));
        static Sinew[] LankyHind(double z) => Sinews(C2(.0200, .2020, z - .008, .0250), C2(.0270, .1640, z + .004, .0205), C2(.0300, .1260, z + .004, .0142), C2(.0300, .0960, z - .010, .0098), C2(.0300, .0720, z - .016, .0092), C2(.0300, .0320, z - .004, .0079), C2(.0300, .0160, z, .0088));
        internal static Func<double, double, double, double> CheetahField() => Fourfooted(Along(new[,] { { -.112, .203, .0290, .031, .034 }, { -.070, .203, .0350, .037, .040 }, { -.010, .203, .0375, .040, .046 }, { .040, .203, .0380, .042, .051 }, { .084, .209, .0330, .039, .046 }, { .118, .234, .0240, .028, .031 }, { .146, .262, .0205, .023, .025 } }), Sinews(C2(.0160, .2100, -.0980, .0260), C2(.0240, .1720, -.0880, .0230)), LankyHind(-.090), Sinews(C2(.0160, .2120, .0780, .0250), C2(.0240, .1760, .0880, .0190)), LankyFore(.090), .014, .003);
        internal static Func<double, double, double, double> ServalField() => Fourfooted(Along(new[,] { { -.104, .202, .0300, .031, .034 }, { -.060, .200, .0375, .039, .042 }, { .020, .200, .0375, .041, .045 }, { .078, .211, .0325, .037, .043 }, { .116, .236, .0240, .027, .030 }, { .148, .268, .0200, .022, .024 } }), Sinews(C2(.0160, .2080, -.0880, .0265), C2(.0240, .1720, -.0780, .0235)), LankyHind(-.080), Sinews(C2(.0160, .2100, .0700, .0250), C2(.0240, .1760, .0780, .0190)), LankyFore(.080), .014, .003);
        static void Freckled(Sculpt m, Func<double, double, double, double> field, double front, double behind, int lines, int each, double size, double tall, int seed)
        {
            int n = 0; foreach (int s in new[] { -1, 1 }) for (int line = 0; line < lines; line++) for (int k = 0; k < each; k++, n++) { double z = behind + (front - behind) * (k + .5 * (line % 2) + .25 * Sculpt.Dice(n, seed)) / each, a = 1.32 - 1.55 * line / lines + .12 * (Sculpt.Dice(n, seed + 1) - .5); var p = Skin(field, C(0, .200 + .8 * Math.Max(0, z - .085), z), C(Math.Cos(a) * s, Math.Sin(a), 0)); Spot(m, p, Slope(field, p), size + .0019 * Sculpt.Dice(n, seed + 2), tall, JINK); }
            foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) for (int k = 0; k < 4; k++) { double y = .150 - .0230 * k, z = e > 0 ? front - .030 : behind + .020; for (int o = 0; o < 2; o++) { var p = Skin(field, C(.029 * s, y - .008 * o, Along(field, .029 * s, y - .008 * o, z)), C(s, 0, o == 0 ? .7 : -.7)); Spot(m, p, Slope(field, p), size * (.74 - .05 * k), 1.1, JINK); } }
        }
        // the middle of the leg at that height: where the skin is deepest within .03 of z
        static double Along(Func<double, double, double, double> field, double x, double y, double z) { double best = 1e9, at = z; for (int k = -10; k <= 10; k++) { double d = field(x, y, z + .003 * k); if (d < best) { best = d; at = z + .003 * k; } } return at; }
        static void LankyCat(Sculpt m, Func<double, double, double, double> field, double stand, double[] fur, double[] pale, double x = .0300)
        {
            double[] Coat(double[] p, double[] n) => p[1] < .150 ? fur : Mix(fur, pale, Ease(.40, .85, -n[1] + .3 * Ease(.090, .140, p[2]) * Ease(.0, .6, n[2]))); Flesh(m, field, C(-.054, .054, -stand - .056), C(.054, .300, .180), .0135, Coat, (p, n) => Open(field, p, n, .020, .74)); Paws(m, LankyFore(stand), LankyHind(-stand), x, stand, -stand, .0630, .0088, .003, y => Mix(pale, fur, Ease(.012, .030, y)), .78, C(.30, .20, .10));
        }
        static void TheCheetah(Sculpt m)
        {
            var field = CheetahField(); LankyCat(m, field, .090, CHEETAH, CHTPALE); Freckled(m, field, .128, -.124, 5, 8, .0038, 1.15, 1311);
            Placed(m, q => { CatHead(q, CHEETAH, CHTPALE, C(.50, .28, .070), C(.66, .43, .08), false, JINK, true); foreach (int s in new[] { -1, 1 }) { Orb(q, C(.0760 * s, .1200, .0240), .0350, .0380, .0170, y => C(.10, .060, .030), 9, 6); Orb(q, C(.0770 * s, .1180, .0335), .0255, .0275, .0105, y => CHTPALE, 9, 5); q.Stick(new[] { C(.0500 * s, .0560, .1660), C(.0420 * s, .0330, .1960), C(.0480 * s, .0050, .2160), C(.0500 * s, -.0140, .2200) }, new[] { .0042, .0052, .0046, .0020 }, JINK, t => 1, 5); } }, .325, 0, .278, .152); Placed(m, q => CatJaw(q, CHTPALE, true), .325, 0, .2690, .1900);
            Trail(m, new[,] { { -.126, .214, .0125 }, { -.170, .182, .0105 }, { -.222, .148, .0098 }, { -.272, .124, .0100 }, { -.312, .114, .0096 }, { -.330, .112, .0060 } }, (u, w) => u > 4.4 ? CHTPALE : u > 2.9 ? (Math.Sin(u * 2 * Math.PI / .55) > 0 ? JINK : CHTPALE) : Math.Sin(u * 14 + 2 * Math.Round(w * 1.3)) > .78 ? JINK : CHEETAH, 7, 4);
        }
        static void Serval(Sculpt m)
        {
            var field = ServalField(); LankyCat(m, field, .080, SGOLD, JPALE); Freckled(m, field, .124, -.114, 4, 9, .0042, 1.6, 621);
            Placed(m, q => CatHead(q, SGOLD, JPALE, PCORE, C(.62, .47, .12), false, JINK, true), .335, 0, .276, .150); Placed(m, q => CatJaw(q, JPALE, true), .335, 0, .2670, .1890); Ears(m, C(.0165, .3060, .1600), C(.26, 1, -.10), C(.42, 0, 1), .078, .0260, C(.46, .26, .080), C(.84, .72, .55)); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0200 * s, .342, .1500), C(.0340 * s, .344, .1510) }, new[] { .0040, .0030 }, JPALE, t => 1, 5);
            Trail(m, new[,] { { -.122, .216, .0110 }, { -.160, .200, .0095 }, { -.195, .165, .0088 }, { -.215, .138, .0086 }, { -.232, .124, .0052 } }, (u, w) => u > 3.3 || Math.Sin(u * 2 * Math.PI / .62) > .45 ? JINK : SGOLD, 8, 7);
        }
        static Sinew[] CaracalFore() => Sinews(C2(.0160, .1180, .0590, .0215), C2(.0220, .0920, .0640, .0168), C2(.0250, .0680, .0660, .0122), C2(.0250, .0500, .0660, .0108), C2(.0250, .0300, .0650, .0086), C2(.0250, .0160, .0650, .0086));
        static Sinew[] CaracalHind() => Sinews(C2(.0160, .1140, -.0760, .0245), C2(.0220, .0880, -.0640, .0205), C2(.0250, .0660, -.0660, .0142), C2(.0250, .0480, -.0760, .0102), C2(.0250, .0300, -.0740, .0086), C2(.0250, .0160, -.0700, .0086));
        internal static Func<double, double, double, double> CaracalField() => Fourfooted(Along(new[,] { { -.076, .111, .0265, .028, .030 }, { -.036, .110, .0335, .035, .037 }, { .026, .110, .0340, .037, .040 }, { .066, .118, .0295, .034, .038 }, { .090, .136, .0220, .025, .028 }, { .106, .150, .0170, .019, .021 } }), Sinews(C2(.0140, .1160, -.0700, .0240), C2(.0200, .0940, -.0620, .0205)), CaracalHind(), Sinews(C2(.0140, .1180, .0540, .0225), C2(.0200, .0940, .0620, .0180)), CaracalFore(), .012, .003);
        static void TheCaracal(Sculpt m)
        {
            var field = CaracalField(); double[] Coat(double[] p, double[] n) => p[1] < .080 ? CARACAL : Mix(CARACAL, CRCPALE, Ease(.42, .85, -n[1] + .3 * Ease(.064, .100, p[2]) * Ease(.0, .6, n[2]))); Flesh(m, field, C(-.048, .036, -.112), C(.048, .180, .132), .0100, Coat, (p, n) => Open(field, p, n, .018, .74)); Paws(m, CaracalFore(), CaracalHind(), .0250, .0650, -.0700, .0420, .0070, .003, y => Mix(CRCPALE, CARACAL, Ease(.010, .034, y)), .76, C(.30, .16, .08));
            Placed(m, q => CatHead(q, C(.57, .275, .095), CRCPALE, C(.40, .18, .06), C(.42, .50, .16), false, null, true), .315, 0, .149, .092); Placed(m, q => CatJaw(q, CRCPALE, true), .315, 0, .1405, .1285);
            double[] ink = C(.040, .028, .022); Ears(m, C(.0170, .1770, .1000), C(.30, 1, -.10), C(.42, 0, 1), .046, .0150, ink, C(.78, .66, .50)); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 6; k++) Lock(m, C((.0300 + .0008 * (k - 2.5)) * s, .2160, .0958), Sculpt.Unit(C(s * (.24 + .08 * (k - 2.5)), 1, -.40 + .06 * k)), C(s * .5, 0, 1), .027 - .0018 * Math.Abs(k - 2), .0024, ink, 1.1, .04, true);
            Trail(m, new[,] { { -.090, .114, .0115 }, { -.122, .104, .0095 }, { -.150, .096, .0088 }, { -.170, .094, .0060 } }, (u, w) => u > 2.2 ? ink : CARACAL, 8, 4);
        }

        // a rosette on a skin: a dark ring broken in five round a darker middle, dots in it if wanted
        static void RosetteOn(Sculpt m, Func<double, double, double, double> field, double[] p, double r, double[] ring, double[] core, bool dots, int seed)
        {
            double[] g = Slope(field, p), side = Sculpt.Unit(Rounding.Cross(g, C(0, 0, 1))), along = Rounding.Cross(side, g); int Put(double x, double y, double off, double[] c) { double deep = .5 * r + .004; var q = Skin(field, C(p[0] + (along[0] * x + side[0] * y) * r - g[0] * deep, p[1] + (along[1] * x + side[1] * y) * r - g[1] * deep, p[2] + (along[2] * x + side[2] * y) * r - g[2] * deep), g); return m.Corner(C(q[0] + g[0] * off, q[1] + g[1] * off, q[2] + g[2] * off), g, c); }
            int mid = Put(0, 0, .0012, core), from = m.Count; for (int k = 0; k < 8; k++) Put(Math.Cos(k * Math.PI / 4) * .82, Math.Sin(k * Math.PI / 4) * .72, .0010, core); for (int k = 0; k < 8; k++) m.Face(mid, from + k, from + (k + 1) % 8);
            double turn = 6.28 * Sculpt.Dice(seed, 511); for (int k = 0; k < 5; k++) { double at = turn + 2 * Math.PI * (k + .25 * (Sculpt.Dice(seed + k, 512) - .5)) / 5, half = .40 + .16 * Sculpt.Dice(seed + k, 513), inn = .52 + .10 * Sculpt.Dice(seed + k, 514); int q = m.Count; for (int e = -1; e <= 1; e++) { double w = at + e * half, thin = e == 0 ? 0 : .14; Put(Math.Cos(w) * (inn + thin), Math.Sin(w) * (inn + thin) * .88, .0018, ring); Put(Math.Cos(w) * (1.02 - thin), Math.Sin(w) * (1.02 - thin) * .88, .0018, ring); } for (int e = 0; e < 2; e++) { m.Face(q + e * 2, q + e * 2 + 1, q + e * 2 + 2); m.Face(q + e * 2 + 1, q + e * 2 + 3, q + e * 2 + 2); } }
            if (dots) { int q = m.Count; for (int k = 0; k < 5; k++) Put(Math.Cos(k * 1.2566) * .17, Math.Sin(k * 1.2566) * .17, .0020, ring); for (int k = 1; k < 4; k++) m.Face(q, q + k, q + k + 1); }
        }
        // rosettes over a coat from z0 to z1 round its spine, plain spots low down
        static void RosettesOn(Sculpt m, Func<double, double, double, double> field, double spine, double z0, double z1, int along, int down, double r, double[] ring, double[] core, bool dots, int seed)
        {
            int n = 0; for (int i = 0; i < along; i++) for (int k = 0; k < down; k++, n++) { double z = z0 + (z1 - z0) * (i + .5 + .30 * (Sculpt.Dice(n, seed) - .5)) / along, w = -.60 + (Math.PI + 1.20) * (k + (i % 2 == 0 ? .25 : .75) + .22 * (Sculpt.Dice(n, seed + 1) - .5)) / down; var p = Skin(field, C(0, spine, z), C(Math.Cos(w), Math.Sin(w), 0)); double size = r * (.84 + .30 * Sculpt.Dice(n, seed + 2)); if (w > -.10 && w < Math.PI + .10) RosetteOn(m, field, p, size, ring, core, dots && n % 2 == 0, seed + n); else Spot(m, p, Slope(field, p), r * .42, 1.3, ring); }
        }
        internal static Func<double, double, double, double> JaguarField()
        {
            var trunk = Along(new[,] { { -.300, .309, .090, .086, .092 }, { -.245, .306, .118, .108, .112 }, { -.080, .298, .128, .108, .120 }, { .100, .302, .130, .115, .124 }, { .235, .316, .112, .106, .116 }, { .310, .336, .086, .082, .090 }, { .350, .348, .070, .066, .072 } }); Sinew[] haunch = Sinews(C2(.0560, .3080, -.2360, .0860), C2(.0840, .2580, -.2360, .0680), C2(.1000, .2180, -.2400, .0480)), blade = Sinews(C2(.0560, .3080, .2020, .0800), C2(.0840, .2560, .2140, .0620), C2(.1000, .2180, .2200, .0460));
            return (x, y, z) => { x = Math.Abs(x); return Melted(trunk(x, y, z), Far(z < 0 ? haunch : blade, x, y, z, .012), .032); };
        }
        static void JaguarBody(Sculpt m)
        {
            var field = JaguarField(); Flesh(m, field, C(-.172, .150, -.412), C(.172, .456, .440), .0205, (p, n) => Mix(JGOLD, JPALE, Ease(.35, .85, -n[1])), (p, n) => Open(field, p, n, .050, .74)); RosettesOn(m, field, .305, -.350, .345, 11, 8, .0300, JINK, JCORE, true, 571);
            foreach (int s in new[] { -1, 1 }) foreach (double z in new[] { .215, -.238 }) for (int k = 0; k < 2; k++) { double a = 1.2 + k * 2.6; var p = Skin(field, C(.092 * s, .238 + .016 * Math.Sin(a), z + .034 * Math.Cos(a)), C(s, -.10, 0)); Spot(m, p, Slope(field, p), .0118, 1.2, JINK); }
        }
        internal static Func<double, double, double, double> LeopardField()
        {
            var trunk = Along(new[,] { { -.116, .076, .033, .031, .032 }, { -.075, .073, .046, .042, .043 }, { .025, .071, .046, .041, .043 }, { .095, .079, .040, .038, .041 }, { .134, .091, .031, .031, .033 } }); Sinew[] haunch = Sinews(C2(.0240, .0720, -.1000, .0330), C2(.0380, .0580, -.1040, .0250), C2(.0450, .0520, -.1090, .0190)), blade = Sinews(C2(.0240, .0740, .0980, .0310), C2(.0380, .0580, .1050, .0235), C2(.0450, .0520, .1100, .0185));
            return (x, y, z) => { x = Math.Abs(x); return Melted(trunk(x, y, z), Far(z < 0 ? haunch : blade, x, y, z, .006), .014); };
        }
        static void LeopardBody(Sculpt m)
        {
            var field = LeopardField(); Flesh(m, field, C(-.072, .014, -.162), C(.072, .134, .178), .0118, (p, n) => Mix(PGOLD, JPALE, Ease(.35, .85, -n[1])), (p, n) => Open(field, p, n, .022, .74)); RosettesOn(m, field, .074, -.140, .138, 9, 7, .0130, JINK, PCORE, false, 581);
            Placed(m, q => CatHead(q, PGOLD, JPALE, PCORE, C(.62, .55, .16), true, JINK, true), .42, 0, .082, .140);
        }
    }
}
