// Step U811: who lives by the forest lake and in the crowns above it, drawn anew: scarlet ibises, rheas with their striped chicks, the Nile monitor, capuchins, howlers, toucans, the sloth; and the feather
// grass, whose plumes were pale fans beside green pegs: a tuft of narrow leaves now, with long silky awns that bow over.
// As large as before, turning about the same points (see Core/Herds).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // ---- feather grass (its colour is given by the gusts, so it is nearly white here)
        static void FeatherTuft(Sculpt m)
        {
            for (int k = 0; k < 10; k++) { double a = k * 2.4, t = Sculpt.Dice(k, 901); Lock(m, C(Math.Cos(a) * .008, -.004, Math.Sin(a) * .008), Sculpt.Unit(C(Math.Cos(a) * (.35 + .4 * t), 1, Math.Sin(a) * (.35 + .4 * t))), C(Math.Cos(a), .1, Math.Sin(a)), .085 + .055 * Sculpt.Dice(k, 902), .0042, Mix(C(.36, .42, .15), C(.62, .60, .28), t), 1, .42); }
            for (int k = 0; k < 4; k++)
            {
                double u = (k - 1.5) / 1.5, h = .240 + .040 * Sculpt.Dice(k, 903), far = .150 + .050 * Sculpt.Dice(k, 904); var a = C(u * .010, 0, .002); var b = C(u * .034, h * .62, .012); var c = C(u * .066, h, .062); var d = C(u * .096, h * .93, far * .72); var e = C(u * .112, h * .70, far); var way = Sculpt.Unit(C(1, 0, -u * .25));
                m.Stick(new[] { a, b }, new[] { .0024, .0016 }, C(.60, .60, .30), t => 1 + .25 * t, 3); Quill(m, new[] { b, Mix(b, c, .55), c, d, e }, way, .0080, q => Mix(C(.72, .72, .52), C(1, 1, .96), Ease(0, .5, q)), 0, 1.05);
                // the silk stands off the awn on both sides
                var at = new[] { b, c, d, e }; for (int i = 0; i < 6; i++) { double t = .40 + 2.30 * i / 5; int q = (int)t; var p = Mix(at[q], at[q + 1], t - q); var g = Sculpt.Unit(Sculpt.Less(at[q + 1], at[q])); int s = i % 2 * 2 - 1; Lock(m, p, Sculpt.Unit(C(g[0] + way[0] * s * .34, g[1] + .05, g[2] + way[2] * s * .34)), C(0, 1, -.2), .066, .0072, C(.97, .97, .91), 1.02, .10); }
            }
        }

        // ---- scarlet ibises
        static readonly double[] IBISRED = { .70, .028, .014 }, IBISEDGE = { .98, .105, .050 }, IBISLEG = { .66, .17, .12 };
        static Hide IbisHide() => new Hide(new[,] { { -.150, .246, .012, .010, .012 }, { -.122, .244, .034, .028, .030 }, { -.062, .242, .057, .049, .054 }, { .000, .240, .0640, .056, .060 }, { .056, .244, .0540, .051, .054 }, { .092, .256, .0420, .042, .044 }, { .104, .278, .0315, .031, .033 }, { .102, .300, .0240, .023, .023 } });
        static void IbisBody(Sculpt m, bool flying)
        {
            var h = IbisHide(); var skin = Skinned(m, .010, .0300, 1300, new Husk(h, (u, w) => IBISRED, 4)); Coated(m, skin, h, .5, 6.0, 0, 2 * Math.PI, .0165, 14, (u, w) => IBISRED, (u, w) => IBISEDGE, (u, w) => .7 * Ease(3.6, 5.4, u), 1.9, .045, 911); Rump(m, .244, -.128, .076, .013, .36, 5, u => Mix(IBISRED, IBISEDGE, u));
            if (flying) { foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(.020 * s, .214, -.110), C(.020 * s, .214, -.215), C(.019 * s, .213, -.290) }, new[] { .0090, .0056, .0046 }, IBISLEG, t => 1, 6); foreach (double w in new[] { -.35, 0, .35 }) m.Stick(new[] { C(.019 * s, .213, -.286), C(.019 * s + Math.Sin(w) * .034, .211, -.286 - Math.Cos(w) * .034) }, new[] { .0040, .0016 }, IBISLEG, t => 1, 4); } return; }
            var c = new Coat { Small = IBISRED, Edge = IBISEDGE, Bar = IBISRED, BarEdge = IBISEDGE, Long = IBISRED, Ends = INK }; foreach (int s in new[] { -1, 1 }) Folded(m, C(.066, .262, .078), s, .225, .080, .018, .044, .04, c, 913); Stilts(m, .025, .008, .200, .0050, .042, IBISLEG, IBISRED);
        }
        static void IbisNeck(Sculpt m) { var h = new Hide(new[,] { { -.004, -.012, .0265, .028, .027 }, { .003, .040, .0205, .020, .021 }, { .005, .092, .0165, .016, .0165 }, { .002, .142, .0155, .015, .0155 }, { .002, .176, .0165, .016, .016 } }); h.Draw(m, 12, 3, (u, w) => IBISRED); Tiles(m, h, .2, 3.8, 0, 2 * Math.PI, 8, 8, (u, w) => IBISRED, (u, w) => IBISEDGE, 2.0, .07, 915); }
        static void IbisHead(Sculpt m)
        {
            var h = new Hide(new[,] { { -.024, -.002, .009, .010, .011 }, { -.012, .000, .0195, .019, .020 }, { .010, .002, .0245, .0225, .0235 }, { .032, -.003, .0175, .0145, .0160 }, { .046, -.008, .0110, .0092, .0100 } }); h.Draw(m, 14, 3, (u, w) => Mix(IBISEDGE, C(.70, .20, .17), Ease(2.3, 3.2, u)));
            m.Stick(new[] { C(0, -.0070, .038), C(0, -.0160, .078), C(0, -.0330, .118), C(0, -.0600, .155), C(0, -.0850, .180), C(0, -.1080, .197) }, new[] { .0098, .0082, .0068, .0056, .0042, .0016 }, C(.085, .042, .036), t => 1.7 - 1.1 * t, 8); Gem(m, .0212, .0080, .0160, .0044, C(.10, .030, .025));
        }

        // ---- rheas
        static readonly double[] RHEAGREY = { .185, .155, .115 }, RHEAEDGE = { .40, .355, .275 }, RHEASKIN = { .36, .325, .255 }, RHEADARK = { .036, .028, .023 };
        static void Rhea(Sculpt m)
        {
            var h = new Hide(new[,] { { -.200, .282, .018, .016, .022 }, { -.160, .284, .058, .048, .062 }, { -.085, .288, .0960, .076, .092 }, { .000, .300, .1100, .090, .096 }, { .074, .315, .0940, .077, .084 }, { .112, .350, .0600, .054, .062 }, { .131, .398, .0285, .0270, .0290 }, { .136, .450, .0190, .0182, .0190 }, { .130, .505, .0165, .0160, .0165 }, { .132, .555, .0160, .0155, .0160 }, { .141, .583, .0168, .0160, .0165 } });
            double[] In(double u, double w) => u < 4.6 ? RHEAGREY : Mix(Mix(RHEAGREY, RHEADARK, Ease(5.2, 6.0, u)), RHEASKIN, Ease(6.2, 7.2, u + .25 * Math.Sin(5 * w)) * (1 - .55 * Ease(.75, 1, Math.Sin(w))));
            var head = new Hide(new[,] { { .114, .590, .010, .010, .011 }, { .130, .594, .0200, .0170, .0180 }, { .154, .595, .0230, .0185, .0190 }, { .178, .589, .0165, .0125, .0135 }, { .190, .586, .0125, .0085, .0095 } });
            var skin = Skinned(m, .014, .0160, 2400, new Husk(h, In, 6), new Husk(head, (u, w) => Mix(RHEASKIN, RHEADARK, .8 * Ease(.75, .95, Math.Sin(w))))); Coated(m, skin, h, .5, 5.9, 0, 2 * Math.PI, .0290, 16, In, (u, w) => Mix(RHEAEDGE, RHEADARK, Ease(5.0, 6.0, u)), (u, w) => 0, 2.7, .15, 921);
            // the loose wings: long soft plumes that hang over the flanks and behind
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 15; k++) { double t = k / 14.0, x = s * (.098 - .070 * t * t), y = .325 + .038 * Math.Sin(t * 2.4), z = .050 - .110 * t, l = .125 + .03 * Sculpt.Dice(k, 923 + s); Quill(m, Fowl.Bow(C(x, y, z), C(x + s * .016, y - .014, z - l * .5), C(x * .92, y - .075 - .02 * t, z - l), 5), Sculpt.Unit(C(s * .35, .92, -.25)), .0165, u => Mix(RHEAGREY, k % 3 == 0 ? C(.55, .50, .41) : RHEAEDGE, u), 1.0); }
            var neck = new Hide(new[,] { { .118, .345, .0370, .036, .038 }, { .136, .395, .0240, .023, .024 }, { .136, .450, .0185, .018, .0185 }, { .130, .505, .0165, .016, .0165 }, { .132, .555, .0160, .0155, .016 }, { .142, .585, .0170, .016, .0165 } }); for (int k = 0; k < 30; k++) { double u = 1.0 + 1.7 * Sculpt.Dice(k, 925), w = k * 2.4; Lock(m, neck.At(u, w), Sculpt.Unit(C(Math.Cos(w) * .2, -1, Math.Sin(w) * .2)), neck.Out(u, w), .026, .0060, Mix(RHEADARK, RHEASKIN, Ease(1.0, 2.4, u)), 1.15, .05); }
            var bill = new Hide(new[,] { { .180, .585, .0140, .0075, .0085 }, { .204, .581, .0125, .0052, .0062 }, { .220, .578, .0085, .0032, .0040 }, { .226, .577, .0035, .0016, .0020 } }); bill.Draw(m, 12, 2, (u, w) => Mix(C(.215, .185, .145), C(.10, .085, .065), Ease(.2, -.2, Math.Sin(w)))); Gem(m, .0205, .600, .160, .0062, C(.33, .23, .11));
        }
        static void RheaLeg(Sculpt m) { Placed(m, q => OstrichLeg(q, C(.33, .305, .245)), .440, 0, 0, .006); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.002 * s, -.2150, .008), C(.016 * s, -.2210, .028), C(.021 * s, -.2235, .042) }, new[] { .0060, .0046, .0018 }, C(.33, .305, .245), t => 1, 6); for (int k = 0; k < 16; k++) { double w = k * 2.4; Lock(m, C(Math.Cos(w) * .016, .004 - .0016 * k, Math.Sin(w) * .017), Sculpt.Unit(C(Math.Cos(w) * .22, -1, Math.Sin(w) * .22)), C(Math.Cos(w), 0, Math.Sin(w)), .036, .0085, Mix(RHEAGREY, RHEAEDGE, Sculpt.Dice(k, 927)), 1, .05); } }
        static void RheaChick(Sculpt m)
        {
            double[] down = C(.46, .375, .235), dark = C(.075, .052, .036), leg = C(.30, .27, .21); var h = new Hide(new[,] { { -.068, .088, .012, .012, .013 }, { -.050, .087, .0340, .031, .032 }, { .000, .085, .0490, .043, .042 }, { .040, .092, .0360, .034, .036 }, { .058, .104, .0210, .022, .024 } }); h.Draw(m, 14, 3, (u, w) => Mix(down, C(.66, .60, .46), Ease(.3, .9, -Math.Sin(w)))); Pelt(m, h, .3, 3.8, 0, 2 * Math.PI, 70, .018, .0038, (u, w) => Mix(down, C(.66, .60, .46), Sculpt.Dice(u * 7, w * 9)), 931, .30, .10); foreach (double w in new[] { .55, 1.10, Math.PI / 2, Math.PI - 1.10, Math.PI - .55 }) Streak(m, h, .35, w, 3.6, w, 0, .0062, dark, 9, .0040);
            var neck = new Hide(new[,] { { .046, .106, .0190, .019, .019 }, { .054, .135, .0125, .012, .0125 }, { .054, .165, .0115, .011, .0115 }, { .056, .180, .0130, .012, .0125 } }); neck.Draw(m, 10, 2, (u, w) => Math.Sin(w) > .85 ? dark : down); var head = new Hide(new[,] { { .032, .190, .007, .008, .008 }, { .044, .192, .0175, .0165, .0165 }, { .062, .192, .0205, .0180, .0175 }, { .080, .188, .0125, .0100, .0105 }, { .088, .186, .0070, .0055, .0060 } }); head.Draw(m, 12, 2, (u, w) => Mix(down, dark, .9 * Ease(.86, .98, Math.Sin(w)))); Bill(m, C(0, .1860, .084), C(0, .1840, .106), .0058, C(.16, .135, .100), C(.10, .085, .065)); Gem(m, .0170, .1960, .0700, .0040, C(.10, .07, .05)); Stilts(m, .020, .002, .062, .0040, .026, leg, down);
        }

        // ---- the Nile monitor: black and olive, with bands of yellow spots
        static readonly double[] VRNDARK = { .034, .040, .020 }, VRNOLIVE = { .110, .125, .048 }, VRNGOLD = { .74, .58, .15 };
        static double[] Scaled(double u, double w) => Mix(VRNDARK, VRNOLIVE, Sculpt.Dice(Math.Round(u * 7) * 3.1, Math.Round(w * 6) * 1.7));
        static void MonitorBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.146, .047, .0200, .0180, .0180 }, { -.105, .049, .0380, .0265, .0260 }, { -.040, .051, .0505, .0320, .0310 }, { .030, .051, .0500, .0320, .0310 }, { .090, .053, .0370, .0260, .0270 }, { .140, .058, .0245, .0205, .0225 } }); h.Draw(m, 22, 5, (u, w) => Math.Sin(w) < -.35 ? Mix(C(.60, .51, .22), VRNDARK, Math.Sin(u * 11) > .55 ? .7 : 0) : Scaled(u, w));
            for (int band = 0; band < 8; band++) for (int k = 0; k < 8; k++) { double u = .55 + .56 * band, w = -.15 + (Math.PI + .30) * (k + .5 * (band % 2) + .25) / 8.0; Spot(m, h.At(u, w), h.Out(u, w), band % 2 == 0 ? .0058 : .0036, 1.0, band % 2 == 0 ? VRNGOLD : Mix(VRNGOLD, VRNOLIVE, .3)); }
        }
        static void MonitorHead(Sculpt m)
        {
            var h = new Hide(new[,] { { -.014, -.003, .0225, .0195, .0215 }, { .024, .000, .0215, .0185, .0205 }, { .056, .003, .0265, .0205, .0210 }, { .088, .002, .0230, .0175, .0180 }, { .118, -.002, .0160, .0125, .0135 }, { .146, -.005, .0110, .0080, .0092 }, { .157, -.006, .0050, .0038, .0045 } }); h.Draw(m, 18, 5, (u, w) => Math.Sin(w) < -.30 ? Mix(C(.68, .59, .28), VRNDARK, Math.Sin(u * 9) > .6 ? .75 : 0) : Mix(Scaled(u, w), VRNOLIVE, .5 * Ease(3, 5, u)));
            foreach (double u in new[] { .35, .85, 1.40, 1.95 }) for (int k = 0; k < 5; k++) { double w = .15 + (Math.PI - .30) * (k + .5) / 5; Spot(m, h.At(u, w), h.Out(u, w), .0036, 1, VRNGOLD); } foreach (int s in new[] { -1, 1 }) { Streak(m, h, 2.35, s > 0 ? .40 : Math.PI - .40, 3.5, s > 0 ? .20 : Math.PI - .20, 0, .0036, VRNGOLD, 5); Streak(m, h, 2.5, s > 0 ? -.22 : Math.PI + .22, 5.2, s > 0 ? -.10 : Math.PI + .10, 0, .0014, INK, 10); Orb(m, C(.0210 * s, .0030, .0500), .0035, .0060, .0050, y => INK, 8, 5); Ball(m, .0085 * s, .0000, .1440, .0022, .0024, .0030, INK); }
            Orb(m, C(0, .0135, .0830), .0195, .0060, .0120, y => VRNOLIVE, 12, 6); Gem(m, .0190, .0100, .0870, .0056, C(.82, .55, .08));
        }
        static void MonitorTail(Sculpt m) { Trail(m, new[,] { { .024, .004, .0225 }, { -.050, .003, .0215 }, { -.130, .000, .0180 }, { -.215, -.005, .0135 }, { -.300, -.012, .0095 }, { -.380, -.018, .0058 }, { -.446, -.020, .0018 } }, (u, w) => Math.Sin(u * 7.2) > .62 ? Mix(VRNGOLD, VRNOLIVE, Math.Sin(w) < -.3 ? 0 : .15) : Math.Sin(w) < -.6 ? C(.40, .35, .16) : Scaled(u, w), 12, 7); for (int k = 0; k < 24; k++) { double t = k / 23.0; Lock(m, C(0, .024 - .034 * t, -.010 - .390 * t), Sculpt.Unit(C(0, .55, -1)), C(1, 0, 0), .017, .0060 * (1 - .5 * t), VRNDARK, 1.3, 0, true); } }
        static void MonitorLeg(Sculpt m) { m.Stick(new[] { C(0, .006, 0), C(0, -.018, .003), C(0, -.034, .002), C(0, -.047, .003) }, new[] { .0145, .0120, .0088, .0085 }, VRNOLIVE, t => .8, 9); for (int k = 0; k < 9; k++) { double a = k * 2.4, y = -.004 - .034 * k / 8, r = .0128 - .0040 * k / 8; Spot(m, C(Math.Cos(a) * r, y, .002 + Math.Sin(a) * r), C(Math.Cos(a), 0, Math.Sin(a)), .0024, 1, VRNGOLD); } for (int k = 0; k < 5; k++) { double a = -1.05 + .52 * k, l = .024 + .006 * (2 - Math.Abs(k - 2)) / 2; m.Stick(new[] { C(0, -.0470, .002), C(Math.Sin(a) * l * .6, -.0480, .002 + Math.Cos(a) * l * .6), C(Math.Sin(a) * l, -.0520, .002 + Math.Cos(a) * l), C(Math.Sin(a) * l * 1.22, -.0545, .002 + Math.Cos(a) * l * 1.22) }, new[] { .0050, .0036, .0028, .0006 }, VRNDARK, t => 1.6 - t, 5); } }

        // ---- capuchins
        static readonly double[] KPCFUR = { .150, .070, .032 }, KPCDARK = { .048, .022, .012 }, KPCPALE = { .78, .60, .38 };

        // ---- howlers: black, with a golden mantle over the flanks
        static readonly double[] HWLBLACK = { .026, .016, .012 }, HWLGOLD = { .38, .185, .048 }, HWLSKIN = { .050, .034, .028 };
        static void HowlerTail(Sculpt m) { var at = new[] { C(0, .012, 0), C(0, -.080, -.002), C(0, -.180, -.002), C(0, -.270, .000), C(0, -.350, .014), C(0, -.415, .046), C(0, -.452, .082), C(0, -.462, .104) }; m.Stick(at, new[] { .0230, .0220, .0205, .0190, .0175, .0155, .0130, .0070 }, HWLBLACK, t => 1.2, 9); for (int k = 0; k < 70; k++) { double t = k / 70.0 * 5.6; int i = (int)t; var p = Mix(at[i], at[i + 1], t - i); var d = Sculpt.Unit(Sculpt.Less(at[i + 1], at[i])); double w = k * 2.4; var g = Sculpt.Unit(C(Math.Cos(w), -d[2] * Math.Sin(w), d[1] * Math.Sin(w))); Lock(m, Plus(p, g, .015), Sculpt.Unit(Plus(d, g, .30)), g, .038, .0085, Mix(HWLBLACK, C(.10, .055, .025), Sculpt.Dice(k, 959)), 1.1, .02, true); } }

        // ---- toucans
        static readonly double[] TCNBLACK = { .016, .016, .021 }, TCNSHINE = { .050, .056, .085 }, TCNBIB = { .94, .80, .24 }, TCNRED = { .66, .030, .016 }, TCNFOOT = { .115, .165, .270 };
        static void ToucanBody(Sculpt m)
        {
            var h = new Hide(new[,] { { -.014, .046, .018, .018, .018 }, { -.010, .070, .0360, .034, .036 }, { -.004, .112, .0475, .043, .046 }, { .000, .150, .0440, .041, .044 }, { .003, .184, .0340, .033, .035 }, { .003, .208, .0250, .025, .026 } });
            double[] In(double u, double w) => Mix(Mix(TCNBLACK, TCNBIB, Ease(.10, .35, -Math.Sin(w)) * Ease(2.35, 2.6, u)), TCNRED, Math.Max(Ease(1.0, .7, u) * Ease(-.2, .3, -Math.Sin(w)), Ease(.10, .35, -Math.Sin(w)) * Ease(2.05, 2.2, u) * Ease(2.6, 2.4, u))); var skin = Skinned(m, .010, .0250, 1700, new Husk(h, In, 4)); Coated(m, skin, h, .4, 4.9, 0, 2 * Math.PI, .0125, 14, In, (u, w) => { var c = In(u, w); return c[0] < .1 ? TCNSHINE : Lit(c, 1.18); }, (u, w) => In(u, w)[0] < .1 ? 0 : .35, 1.9, .045, 961);
            foreach (int s in new[] { -1, 1 }) { for (int k = 0; k < 6; k++) { double t = k / 5.0; Quill(m, Fowl.Bow(C((.034 + .012 * t) * s, .166 - .010 * t, -.020 + .018 * t), C((.044 + .010 * t) * s, .112, -.030 + .014 * t), C((.012 + .014 * t) * s, .036 + .010 * t, -.050 + .006 * t), 5), Sculpt.Unit(C(s * .55, 0, .85)), .0135, u => Mix(TCNBLACK, TCNSHINE, u), .6); } m.Stick(new[] { C(.020 * s, .052, .002), C(.024 * s, .022, .006), C(.025 * s, .002, .010) }, new[] { .0150, .0070, .0050 }, TCNBLACK, t => 1, 7); foreach (double a in new[] { -.35, .35, Math.PI - .35, Math.PI + .35 }) m.Stick(new[] { C(.025 * s, .002, .010), C(.025 * s + Math.Sin(a) * .015, -.001, .010 + Math.Cos(a) * .015), C(.025 * s + Math.Sin(a) * .025, -.007, .010 + Math.Cos(a) * .025) }, new[] { .0044, .0038, .0016 }, TCNFOOT, t => 1.1 - .3 * t, 5); }
            for (int k = 0; k < 5; k++) { double u = (k - 2) / 2.0; Quill(m, new[] { C(u * .012, .066, -.034), C(u * .018, .020, -.050 - .002 * Math.Abs(k - 2)), C(u * .024, -.034 + .006 * Math.Abs(u), -.054) }, C(1, 0, 0), .0115, q => Mix(TCNBLACK, TCNSHINE, q), .9); }
        }
        static void ToucanHead(Sculpt m)
        {
            var h = new Hide(new[,] { { -.036, .020, .012, .013, .013 }, { -.025, .021, .0275, .026, .027 }, { .000, .021, .0365, .034, .035 }, { .022, .020, .0300, .030, .030 }, { .036, .019, .0200, .027, .026 } }); h.Draw(m, 16, 3, (u, w) => Mix(TCNBLACK, TCNBIB, Ease(.45, .75, -Math.Sin(w)) * Ease(1.4, 2.2, u))); Tiles(m, h, .5, 2.6, 0, 2 * Math.PI, 5, 11, (u, w) => TCNBLACK, (u, w) => TCNSHINE, 1.9, .06, 965);
            foreach (int s in new[] { -1, 1 }) { Orb(m, C(.0300 * s, .0280, .0140), .0060, .0135, .0135, y => C(.055, .30, .72), 12, 7); Ball(m, .0345 * s, .0285, .0150, .0030, .0068, .0068, C(.93, .42, .03)); } Gem(m, .0360, .0285, .0150, .0040, C(.02, .02, .03));
            var b = new Hide(new[,] { { .026, .018, .0155, .0320, .0310 }, { .054, .022, .0195, .0350, .0350 }, { .092, .023, .0180, .0310, .0330 }, { .130, .016, .0148, .0240, .0270 }, { .162, .005, .0108, .0165, .0195 }, { .188, -.007, .0066, .0090, .0110 }, { .206, -.018, .0020, .0026, .0030 } });
            b.Draw(m, 20, 5, (u, w) => { double up = Math.Sin(w); var c = Mix(Mix(C(.96, .34, .015), C(.98, .66, .05), Ease(.35, .95, up)), C(.80, .16, .012), .6 * Ease(.2, .9, -up)); if (Math.Abs(up + .02) < .10 && u > .4) return C(.16, .055, .015); return Mix(c, TCNBLACK, Math.Max(Ease(.45, .15, u), Ease(3.75, 4.05, u + .35 * up))); });
        }

        // ---- the sloth hangs by its hooks
        static readonly double[] SLOFUR = { .275, .195, .115 }, SLOMOSS = { .195, .205, .095 }, SLOPALE = { .50, .39, .25 };
    }
}
